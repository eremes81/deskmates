using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;
using DeskMates;

[assembly: AssemblyTitle("DeskMates Setup")]
[assembly: AssemblyProduct("작은 작업실 · DeskMates")]
[assembly: AssemblyVersion("0.3.2.0")]
[assembly: AssemblyFileVersion("0.3.2.0")]
[assembly: AssemblyInformationalVersion("0.3.2")]

namespace DeskMatesSetup {
    // Per-user installer: no administrator rights, nothing outside the user's profile and HKCU.
    //   Setup.exe                         install with a small dialog (the language is chosen at the top)
    //   Setup.exe /quiet [--desktop] [--autostart] [--no-launch] [--lang <code>]
    //   Uninstall.exe /uninstall [/quiet]  (the installer copies itself as Uninstall.exe)
    //   --test-root <dir>                  redirect every location for automated checks
    static class Setup {
        const string ExeName = "DeskMates.exe", UninstallerName = "Uninstall.exe", Version = "0.3.2", KeyName = "DeskMates";
        static string programs, startMenu, desktop, startup, uninstallRoot, settingsKey, testRoot;
        static bool quiet;

        static string AppName { get { return L10n.T("app.title"); } }
        static string LinkName { get { return L10n.T("setup.link_name") + ".lnk"; } }

        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        [STAThread] static int Main(string[] args) {
            bool uninstall = Has(args, "/uninstall"), wantDesktop = Has(args, "--desktop"), wantAuto = Has(args, "--autostart"), launch = !Has(args, "--no-launch");
            quiet = Has(args, "/quiet");
            int t = Array.IndexOf(args, "--test-root"); if (t >= 0 && t + 1 < args.Length) testRoot = Path.GetFullPath(args[t + 1]);
            Resolve();
            // Language: --lang > the language saved by an earlier install > the Windows display language.
            int li = Array.IndexOf(args, "--lang");
            string saved = SavedLanguage();
            L10n.Set(li >= 0 && li + 1 < args.Length ? args[li + 1] : (L10n.Supported(saved) ? saved : L10n.Detect()));
            if (!quiet) { SetProcessDPIAware(); Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); }
            int snap = Array.IndexOf(args, "--snapshot");
            if (snap >= 0 && snap + 1 < args.Length) {
                // Setup.exe --snapshot <png> [--lang <code>]: draws the dialog off screen for the README, installs nothing.
                Application.EnableVisualStyles();
                using (var f = new SetupForm("%LOCALAPPDATA%\\Programs\\DeskMates", Version, true, false)) { // no personal path in public pictures
                    f.StartPosition = FormStartPosition.Manual; f.Location = new Point(-6000, -6000); f.ShowInTaskbar = false;
                    f.Show(); Application.DoEvents();
                    using (var bmp = new Bitmap(f.Width, f.Height)) { f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height)); bmp.Save(args[snap + 1], System.Drawing.Imaging.ImageFormat.Png); }
                    f.Close();
                }
                return 0;
            }
            try {
                if (uninstall) return Uninstall();
                if (!quiet) {
                    bool desktopNow = AnyLink(desktop), autoNow = AnyLink(startup);
                    using (var f = new SetupForm(programs, Version, desktopNow || !Installed(), autoNow)) {
                        if (f.ShowDialog() != DialogResult.OK) return 2;
                        wantDesktop = f.Desktop; wantAuto = f.AutoStart; launch = f.Launch;
                    }
                }
                return Install(wantDesktop, wantAuto, launch);
            } catch (Exception e) {
                Report(L10n.T("setup.failed") + "\n\n" + e.Message, true);
                return 1;
            }
        }

        static bool Has(string[] args, string flag) { return args.Any(a => String.Equals(a, flag, StringComparison.OrdinalIgnoreCase)); }

        static void Resolve() {
            if (testRoot == null) {
                programs = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "DeskMates");
                startMenu = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
                desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                uninstallRoot = @"Software\Microsoft\Windows\CurrentVersion\Uninstall";
                settingsKey = @"Software\DeskMates";
            } else {
                programs = Path.Combine(testRoot, "Programs", "DeskMates");
                startMenu = Path.Combine(testRoot, "StartMenu"); desktop = Path.Combine(testRoot, "Desktop"); startup = Path.Combine(testRoot, "Startup");
                foreach (string d in new[] { startMenu, desktop, startup }) Directory.CreateDirectory(d);
                uninstallRoot = @"Software\DeskMatesInstallerTest\Uninstall";
                settingsKey = @"Software\DeskMatesInstallerTest\Settings";
            }
        }

        static string SavedLanguage() {
            try { using (var k = Registry.CurrentUser.OpenSubKey(settingsKey)) return k == null ? null : k.GetValue("Language") as string; }
            catch (Exception) { return null; }
        }

        static bool Installed() { return File.Exists(Path.Combine(programs, ExeName)); }

        // The shortcut is named after the chosen language ("작은 작업실" or "DeskMates"); every known name is cleaned up.
        static bool AnyLink(string folder) { return L10n.AllOf("setup.link_name").Any(n => File.Exists(Path.Combine(folder, n + ".lnk"))); }
        static void DeleteLinks(string folder) { foreach (string n in L10n.AllOf("setup.link_name")) Delete(Path.Combine(folder, n + ".lnk")); }

        static int Install(bool wantDesktop, bool wantAuto, bool launch) {
            if (!CloseRunning(false)) return 2;
            Directory.CreateDirectory(programs);
            string exe = Path.Combine(programs, ExeName), uninstaller = Path.Combine(programs, UninstallerName);
            using (Stream payload = Assembly.GetExecutingAssembly().GetManifestResourceStream(ExeName)) {
                if (payload == null) throw new InvalidOperationException(L10n.F("setup.payload_missing", ExeName));
                string temp = exe + ".new";
                using (var o = new FileStream(temp, FileMode.Create, FileAccess.Write)) payload.CopyTo(o);
                if (File.Exists(exe)) File.Delete(exe);
                File.Move(temp, exe);
            }
            string self = Application.ExecutablePath;
            if (!String.Equals(Path.GetFullPath(self), Path.GetFullPath(uninstaller), StringComparison.OrdinalIgnoreCase)) File.Copy(self, uninstaller, true);

            foreach (string d in new[] { startMenu, desktop, startup }) DeleteLinks(d);
            Link(Path.Combine(startMenu, LinkName), exe);
            if (wantDesktop) Link(Path.Combine(desktop, LinkName), exe);
            if (wantAuto) Link(Path.Combine(startup, LinkName), exe);

            using (var k = Registry.CurrentUser.CreateSubKey(settingsKey)) k.SetValue("Language", L10n.Lang, RegistryValueKind.String);

            string extra = testRoot == null ? "" : " --test-root \"" + testRoot + "\"";
            using (var k = Registry.CurrentUser.CreateSubKey(uninstallRoot + "\\" + KeyName)) {
                k.SetValue("DisplayName", L10n.T("setup.display_name"));
                k.SetValue("DisplayVersion", Version);
                k.SetValue("DisplayIcon", exe + ",0");
                k.SetValue("Publisher", "DeskMates");
                k.SetValue("InstallLocation", programs);
                k.SetValue("InstallDate", DateTime.Now.ToString("yyyyMMdd"));
                k.SetValue("UninstallString", "\"" + uninstaller + "\" /uninstall" + extra);
                k.SetValue("QuietUninstallString", "\"" + uninstaller + "\" /uninstall /quiet" + extra);
                k.SetValue("NoModify", 1, RegistryValueKind.DWord);
                k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                long bytes = new FileInfo(exe).Length + new FileInfo(uninstaller).Length;
                k.SetValue("EstimatedSize", (int)Math.Max(1, bytes / 1024), RegistryValueKind.DWord);
            }
            if (launch) using (Process.Start(new ProcessStartInfo(exe) { WorkingDirectory = programs, UseShellExecute = true })) { }
            else Report(L10n.F("setup.done", AppName), false);
            return 0;
        }

        static int Uninstall() {
            if (!quiet && MessageBox.Show(L10n.F("setup.uninstall_ask", AppName), L10n.F("setup.uninstall_title", AppName), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return 2;
            if (!CloseRunning(true)) return 2;
            foreach (string d in new[] { startMenu, desktop, startup }) DeleteLinks(d);
            Registry.CurrentUser.DeleteSubKeyTree(uninstallRoot + "\\" + KeyName, false);
            Registry.CurrentUser.DeleteSubKeyTree(settingsKey, false);
            Delete(Path.Combine(programs, ExeName));
            string self = Path.GetFullPath(Application.ExecutablePath);
            if (self.StartsWith(Path.GetFullPath(programs) + "\\", StringComparison.OrdinalIgnoreCase)) {
                // A running program cannot delete itself: remove the folder a moment after this process exits.
                var psi = new ProcessStartInfo("cmd.exe", "/c ping -n 3 127.0.0.1 >nul & rmdir /s /q \"" + programs + "\"") { CreateNoWindow = true, UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden };
                using (Process.Start(psi)) { }
            } else if (Directory.Exists(programs)) Directory.Delete(programs, true);
            Report(L10n.F("setup.uninstall_done", AppName), false);
            return 0;
        }

        // Install closes every DeskMates (both versions share one single-instance lock);
        // uninstall closes only the copy that runs from the install folder.
        static bool CloseRunning(bool installedOnly) {
            var running = Process.GetProcessesByName("DeskMates").Where(p => !installedOnly || FromInstallFolder(p)).ToList();
            if (running.Count == 0) return true;
            if (!quiet && MessageBox.Show(L10n.F("setup.close_running", AppName), AppName, MessageBoxButtons.OKCancel, MessageBoxIcon.Information) != DialogResult.OK) return false;
            foreach (var p in running) {
                try {
                    if (!p.HasExited) { p.CloseMainWindow(); if (!p.WaitForExit(4000)) { p.Kill(); p.WaitForExit(4000); } }
                } catch (Exception) { } finally { p.Dispose(); }
            }
            return true;
        }

        static bool FromInstallFolder(Process p) {
            try { return p.MainModule.FileName.StartsWith(Path.GetFullPath(programs) + "\\", StringComparison.OrdinalIgnoreCase); }
            catch (Exception) { return false; }
        }

        static void Link(string path, string target) {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            object shell = Activator.CreateInstance(shellType);
            try {
                object link = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { path });
                try {
                    Type t = link.GetType();
                    t.InvokeMember("TargetPath", BindingFlags.SetProperty, null, link, new object[] { target });
                    t.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, link, new object[] { Path.GetDirectoryName(target) });
                    t.InvokeMember("IconLocation", BindingFlags.SetProperty, null, link, new object[] { target + ",0" });
                    t.InvokeMember("Description", BindingFlags.SetProperty, null, link, new object[] { L10n.T("app.description") });
                    t.InvokeMember("Save", BindingFlags.InvokeMethod, null, link, null);
                } finally { Marshal.FinalReleaseComObject(link); }
            } finally { Marshal.FinalReleaseComObject(shell); }
        }

        static void Delete(string path) { if (File.Exists(path)) File.Delete(path); }

        static void Report(string text, bool error) {
            if (quiet) { if (error) Console.Error.WriteLine(text); return; }
            MessageBox.Show(text, AppName, MessageBoxButtons.OK, error ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }
    }

    sealed class SetupForm : Form {
        readonly CheckBox desktop, auto, launch;
        readonly Label heading, blurb, location, peruser, languageLabel;
        readonly ComboBox language;
        readonly Button ok, cancel;
        readonly string folder, version;
        public bool Desktop { get { return desktop.Checked; } }
        public bool AutoStart { get { return auto.Checked; } }
        public bool Launch { get { return launch.Checked; } }
        float k = 1;
        int S(float v) { return (int)Math.Round(v * k); }

        public SetupForm(string folder, string version, bool desktopDefault, bool autoDefault) {
            this.folder = folder; this.version = version;
            using (var g = CreateGraphics()) k = g.DpiX / 96f;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen; AutoScaleMode = AutoScaleMode.None; BackColor = Color.White;
            ClientSize = new Size(S(460), S(322));
            Icon icon = null; try { icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); Icon = icon; } catch (Exception) { }
            if (icon != null) {
                var pic = new PictureBox { Bounds = new Rectangle(S(20), S(54), S(48), S(48)), SizeMode = PictureBoxSizeMode.Zoom };
                try { using (var big = new Icon(icon, 48, 48)) pic.Image = big.ToBitmap(); } catch (Exception) { pic.Image = icon.ToBitmap(); }
                Controls.Add(pic);
            }
            // Language picker on top: the whole dialog switches as soon as another language is chosen.
            languageLabel = new Label { TextAlign = ContentAlignment.MiddleRight, Bounds = new Rectangle(S(160), S(14), S(110), S(24)) };
            language = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new Rectangle(S(278), S(14), S(162), S(24)) };
            foreach (string code in L10n.Languages) language.Items.Add(L10n.NameOf(code));
            language.SelectedIndex = Math.Max(0, Array.IndexOf(L10n.Languages, L10n.Lang));
            language.SelectedIndexChanged += (s, e) => { L10n.Set(L10n.Languages[language.SelectedIndex]); ApplyTexts(); };
            heading = new Label { Bounds = new Rectangle(S(80), S(54), S(360), S(28)) };
            blurb = new Label { ForeColor = Color.FromArgb(70, 80, 90), Bounds = new Rectangle(S(80), S(84), S(366), S(38)) };
            location = new Label { ForeColor = Color.FromArgb(110, 120, 130), AutoEllipsis = true, Bounds = new Rectangle(S(20), S(128), S(420), S(20)) };
            peruser = new Label { ForeColor = Color.FromArgb(110, 120, 130), Bounds = new Rectangle(S(20), S(148), S(420), S(36)) };
            desktop = new CheckBox { Checked = desktopDefault, Bounds = new Rectangle(S(24), S(190), S(410), S(24)) };
            auto = new CheckBox { Checked = autoDefault, Bounds = new Rectangle(S(24), S(216), S(410), S(24)) };
            launch = new CheckBox { Checked = true, Bounds = new Rectangle(S(24), S(242), S(410), S(24)) };
            ok = new Button { DialogResult = DialogResult.OK, Bounds = new Rectangle(S(242), S(280), S(98), S(30)) };
            cancel = new Button { DialogResult = DialogResult.Cancel, Bounds = new Rectangle(S(348), S(280), S(98), S(30)) };
            Controls.AddRange(new Control[] { languageLabel, language, heading, blurb, location, peruser, desktop, auto, launch, ok, cancel });
            AcceptButton = ok; CancelButton = cancel;
            ApplyTexts();
        }

        void ApplyTexts() {
            Font = new Font(L10n.FontName, 9f);
            heading.Font = new Font(L10n.FontName, 13f, FontStyle.Bold);
            Text = L10n.F("setup.window_title", version);
            languageLabel.Text = L10n.T("setup.language");
            heading.Text = L10n.F("setup.heading", version);
            blurb.Text = L10n.T("setup.blurb");
            location.Text = L10n.F("setup.location", folder);
            peruser.Text = L10n.T("setup.peruser");
            desktop.Text = L10n.T("setup.desktop");
            auto.Text = L10n.T("setup.autostart");
            launch.Text = L10n.T("setup.launch");
            ok.Text = L10n.T("setup.install");
            cancel.Text = L10n.T("setup.cancel");
        }
    }
}
