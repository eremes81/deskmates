using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("작은 작업실 설치")]
[assembly: AssemblyProduct("작은 작업실 · DeskMates")]
[assembly: AssemblyVersion("0.3.0.0")]
[assembly: AssemblyFileVersion("0.3.0.0")]
[assembly: AssemblyInformationalVersion("0.3.0")]

namespace DeskMatesSetup {
    // Per-user installer: no administrator rights, nothing outside the user's profile and HKCU.
    //   Setup.exe                         install with a small dialog
    //   Setup.exe /quiet [--desktop] [--autostart] [--no-launch]
    //   Uninstall.exe /uninstall [/quiet]  (the installer copies itself as Uninstall.exe)
    //   --test-root <dir>                  redirect every location for automated checks
    static class Setup {
        const string AppName = "작은 작업실", ExeName = "DeskMates.exe", UninstallerName = "Uninstall.exe";
        const string Version = "0.3.0", KeyName = "DeskMates", LinkName = "작은 작업실.lnk";
        static string programs, startMenu, desktop, startup, uninstallRoot, settingsKey, testRoot;
        static bool quiet;

        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        [STAThread] static int Main(string[] args) {
            bool uninstall = Has(args, "/uninstall"), wantDesktop = Has(args, "--desktop"), wantAuto = Has(args, "--autostart"), launch = !Has(args, "--no-launch");
            quiet = Has(args, "/quiet");
            int t = Array.IndexOf(args, "--test-root"); if (t >= 0 && t + 1 < args.Length) testRoot = Path.GetFullPath(args[t + 1]);
            Resolve();
            if (!quiet) { SetProcessDPIAware(); Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); }
            try {
                if (uninstall) return Uninstall();
                if (!quiet) {
                    using (var f = new SetupForm(programs, File.Exists(Path.Combine(desktop, LinkName)) || !Installed(), File.Exists(Path.Combine(startup, LinkName)))) {
                        if (f.ShowDialog() != DialogResult.OK) return 2;
                        wantDesktop = f.Desktop; wantAuto = f.AutoStart; launch = f.Launch;
                    }
                }
                return Install(wantDesktop, wantAuto, launch);
            } catch (Exception e) {
                Report("작업을 끝내지 못했습니다.\n\n" + e.Message, true);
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

        static bool Installed() { return File.Exists(Path.Combine(programs, ExeName)); }

        static int Install(bool wantDesktop, bool wantAuto, bool launch) {
            if (!CloseRunning(false)) return 2;
            Directory.CreateDirectory(programs);
            string exe = Path.Combine(programs, ExeName), uninstaller = Path.Combine(programs, UninstallerName);
            using (Stream payload = Assembly.GetExecutingAssembly().GetManifestResourceStream(ExeName)) {
                if (payload == null) throw new InvalidOperationException("설치 파일 안에 " + ExeName + " 가 없습니다.");
                string temp = exe + ".new";
                using (var o = new FileStream(temp, FileMode.Create, FileAccess.Write)) payload.CopyTo(o);
                if (File.Exists(exe)) File.Delete(exe);
                File.Move(temp, exe);
            }
            string self = Application.ExecutablePath;
            if (!String.Equals(Path.GetFullPath(self), Path.GetFullPath(uninstaller), StringComparison.OrdinalIgnoreCase)) File.Copy(self, uninstaller, true);

            Link(Path.Combine(startMenu, LinkName), exe);
            if (wantDesktop) Link(Path.Combine(desktop, LinkName), exe); else Delete(Path.Combine(desktop, LinkName));
            if (wantAuto) Link(Path.Combine(startup, LinkName), exe); else Delete(Path.Combine(startup, LinkName));

            string extra = testRoot == null ? "" : " --test-root \"" + testRoot + "\"";
            using (var k = Registry.CurrentUser.CreateSubKey(uninstallRoot + "\\" + KeyName)) {
                k.SetValue("DisplayName", AppName + " (DeskMates)");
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
            else Report(AppName + " 설치를 마쳤습니다.\n시작 메뉴에서 「" + AppName + "」을 찾아 실행할 수 있습니다.", false);
            return 0;
        }

        static int Uninstall() {
            if (!quiet && MessageBox.Show(AppName + "을 제거할까요?\n설정(창 위치 · 인원 수)도 함께 지웁니다.", AppName + " 제거", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return 2;
            if (!CloseRunning(true)) return 2;
            foreach (string d in new[] { startMenu, desktop, startup }) Delete(Path.Combine(d, LinkName));
            Registry.CurrentUser.DeleteSubKeyTree(uninstallRoot + "\\" + KeyName, false);
            Registry.CurrentUser.DeleteSubKeyTree(settingsKey, false);
            Delete(Path.Combine(programs, ExeName));
            string self = Path.GetFullPath(Application.ExecutablePath);
            if (self.StartsWith(Path.GetFullPath(programs) + "\\", StringComparison.OrdinalIgnoreCase)) {
                // A running program cannot delete itself: remove the folder a moment after this process exits.
                var psi = new ProcessStartInfo("cmd.exe", "/c ping -n 3 127.0.0.1 >nul & rmdir /s /q \"" + programs + "\"") { CreateNoWindow = true, UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden };
                using (Process.Start(psi)) { }
            } else if (Directory.Exists(programs)) Directory.Delete(programs, true);
            Report(AppName + "을 제거했습니다.", false);
            return 0;
        }

        // Install closes every DeskMates (both versions share one single-instance lock);
        // uninstall closes only the copy that runs from the install folder.
        static bool CloseRunning(bool installedOnly) {
            var running = Process.GetProcessesByName("DeskMates").Where(p => !installedOnly || FromInstallFolder(p)).ToList();
            if (running.Count == 0) return true;
            if (!quiet && MessageBox.Show("실행 중인 " + AppName + "을 닫고 계속할까요?", AppName, MessageBoxButtons.OKCancel, MessageBoxIcon.Information) != DialogResult.OK) return false;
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
                    t.InvokeMember("Description", BindingFlags.SetProperty, null, link, new object[] { "Claude Code와 Codex 세션 상태를 보여 주는 위젯" });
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
        public bool Desktop { get { return desktop.Checked; } }
        public bool AutoStart { get { return auto.Checked; } }
        public bool Launch { get { return launch.Checked; } }
        float k = 1;
        int S(float v) { return (int)Math.Round(v * k); }

        public SetupForm(string folder, bool desktopDefault, bool autoDefault) {
            using (var g = CreateGraphics()) k = g.DpiX / 96f;
            Text = "작은 작업실 0.3 설치"; FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen; AutoScaleMode = AutoScaleMode.None; BackColor = Color.White;
            Font = new Font("맑은 고딕", 9f); ClientSize = new Size(S(440), S(286));
            Icon icon = null; try { icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); Icon = icon; } catch (Exception) { }
            if (icon != null) {
                var pic = new PictureBox { Bounds = new Rectangle(S(20), S(18), S(48), S(48)), SizeMode = PictureBoxSizeMode.Zoom };
                try { using (var big = new Icon(icon, 48, 48)) pic.Image = big.ToBitmap(); } catch (Exception) { pic.Image = icon.ToBitmap(); }
                Controls.Add(pic);
            }
            Controls.Add(new Label { Text = "작은 작업실 · DeskMates 0.3", Font = new Font("맑은 고딕", 13f, FontStyle.Bold), Bounds = new Rectangle(S(80), S(18), S(340), S(28)) });
            Controls.Add(new Label { Text = "Claude Code와 Codex 세션을 책상에 앉은 캐릭터로 보여 주는 위젯입니다.", ForeColor = Color.FromArgb(70, 80, 90), Bounds = new Rectangle(S(80), S(48), S(350), S(36)) });
            Controls.Add(new Label { Text = "설치 위치: " + folder, ForeColor = Color.FromArgb(110, 120, 130), AutoEllipsis = true, Bounds = new Rectangle(S(20), S(92), S(400), S(20)) });
            Controls.Add(new Label { Text = "관리자 권한 없이 이 사용자 계정에만 설치합니다. 시작 메뉴에 바로 가기를 만듭니다.", ForeColor = Color.FromArgb(110, 120, 130), Bounds = new Rectangle(S(20), S(112), S(400), S(34)) });
            desktop = new CheckBox { Text = "바탕화면에 바로 가기 만들기", Checked = desktopDefault, Bounds = new Rectangle(S(24), S(152), S(380), S(24)) };
            auto = new CheckBox { Text = "Windows를 시작할 때 자동으로 실행", Checked = autoDefault, Bounds = new Rectangle(S(24), S(178), S(380), S(24)) };
            launch = new CheckBox { Text = "설치가 끝나면 바로 실행", Checked = true, Bounds = new Rectangle(S(24), S(204), S(380), S(24)) };
            Controls.Add(desktop); Controls.Add(auto); Controls.Add(launch);
            var ok = new Button { Text = "설치", DialogResult = DialogResult.OK, Bounds = new Rectangle(S(238), S(242), S(90), S(30)) };
            var cancel = new Button { Text = "취소", DialogResult = DialogResult.Cancel, Bounds = new Rectangle(S(336), S(242), S(90), S(30)) };
            Controls.Add(ok); Controls.Add(cancel); AcceptButton = ok; CancelButton = cancel;
        }
    }
}
