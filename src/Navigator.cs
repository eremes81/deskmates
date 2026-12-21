using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Automation;

namespace DeskMates {
    // Brings the window that hosts a session to the front, or opens the session in its app.
    // Read-only toward Claude and Codex: it never writes to their files or sends input to a session. The one change it
    // can ask for (0.3.7, the "close the sessions too" button) is Codex archiving finished threads with its own command.
    public static class Navigator {
        static readonly Regex ThreadId = new Regex("^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$", RegexOptions.IgnoreCase);
        // Job ids measured with Claude Code 2.1.352 · 2.1.353 are 8 hex digits. Only plain characters are allowed,
        // because the id becomes a command line argument.
        static readonly Regex JobName = new Regex("^[A-Za-z0-9_-]{1,64}$");
        static readonly Regex AttachArgs = new Regex("claude(?:\\.exe)?\"?\\s+attach\\s+(?:\"([^\"]*)\"|([^\\s\"]+))(?=\\s|$)", RegexOptions.IgnoreCase);
        // AttachConsole is one per process: the window lookup and the tab naming take turns.
        static readonly object consoleLock = new object();

        public sealed class Win { public IntPtr Handle; public int Pid; public string Title = ""; }

        public static string Open(Session s) {
            if (s == null || s.Demo) return "";
            if (s.Provider == "Codex") return OpenCodex(s);
            return FocusClaude(s);
        }

        public static string Hint(Session s) {
            if (s == null || s.Demo) return "";
            if (s.Provider == "Codex") return L10n.T("nav.hint.codex");
            return IsDetachedJob(s) ? L10n.T("nav.hint.claude_bg") : L10n.T("nav.hint.claude");
        }

        // 0.3.4: a Claude Code background session runs under a hidden pseudo console and never owns a window.
        // A terminal session that was sent to the background is merged with its job by Monitor and is not one of these.
        public static bool IsDetachedJob(Session s) {
            return s != null && s.Provider == "Claude" && s.Background && JobName.IsMatch(s.Job ?? "");
        }

        // True when a command line is `claude attach <job>` (or the session's full name) for this job.
        public static bool IsAttachCommand(string commandLine, string job, string name) {
            if (String.IsNullOrEmpty(commandLine) || String.IsNullOrEmpty(job)) return false;
            var m = AttachArgs.Match(commandLine);
            if (!m.Success) return false;
            string target = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
            return target.Equals(job, StringComparison.OrdinalIgnoreCase) || (!String.IsNullOrEmpty(name) && target == name);
        }

        // The terminal tab opened for a background session carries its job id, so the tab can be picked again.
        public static string TabTitle(Session s) {
            string title = (s.Title ?? "").Replace('\r', ' ').Replace('\n', ' ').Trim();
            if (title.Length == 0 || title.Equals(s.Job, StringComparison.OrdinalIgnoreCase)) return s.Job;
            if (title.Length > 80) title = title.Substring(0, 80);
            return title + " · " + s.Job;
        }

        public static string CodexLink(string id) {
            return id != null && ThreadId.IsMatch(id) ? "codex://threads/" + id : "";
        }

        // 0.3.7: the Codex command line tool, for archiving (codex.exe or the npm codex.cmd on PATH, then %APPDATA%\npm).
        public static string FindCodexCommand() {
            var dirs = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';').Select(d => d.Trim().Trim('"')).Where(d => d.Length > 0).ToList();
            string roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            if (roaming.Length > 0) dirs.Add(Path.Combine(roaming, "npm"));
            foreach (string dir in dirs)
                foreach (string name in new[] { "codex.exe", "codex.cmd" }) {
                    try { string path = Path.Combine(dir, name); if (File.Exists(path)) return path; } catch (ArgumentException) { }
                }
            return "";
        }

        // 0.3.7: archives one finished Codex thread with Codex's own command, so its thread list and state stay in step
        // (this app never moves or edits Codex files itself). Measured with codex-cli 0.179.0: "codex archive <id>"
        // answers in under a second with exit code 0, and the log moves from sessions to archived_sessions.
        // "codex unarchive <id>" brings it back. Only a plain thread id becomes an argument.
        public static bool ArchiveCodex(string codex, string id) {
            if (string.IsNullOrEmpty(codex) || CodexLink(id).Length == 0 || !File.Exists(codex)) return false;
            bool script = codex.EndsWith(".cmd", StringComparison.OrdinalIgnoreCase);
            var start = new ProcessStartInfo(script ? Path.Combine(Environment.SystemDirectory, "cmd.exe") : codex,
                script ? "/d /s /c \"\"" + codex + "\" archive " + id + "\"" : "archive " + id) {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true
            };
            try {
                using (var p = Process.Start(start)) {
                    p.OutputDataReceived += (s, e) => { }; p.ErrorDataReceived += (s, e) => { };
                    p.BeginOutputReadLine(); p.BeginErrorReadLine();
                    if (!p.WaitForExit(60000)) { try { p.Kill(); } catch (InvalidOperationException) { } catch (Win32Exception) { } return false; }
                    return p.ExitCode == 0;
                }
            } catch (Win32Exception) { return false; } catch (InvalidOperationException) { return false; }
        }

        static string OpenCodex(Session s) {
            string link = CodexLink(s.Id);
            if (link.Length == 0) return L10n.T("nav.codex.bad_id");
            try {
                using (Process.Start(new ProcessStartInfo(link) { UseShellExecute = true })) { }
                return L10n.T("nav.codex.opening");
            } catch (Win32Exception) {
                return L10n.T("nav.codex.fail_install");
            } catch (InvalidOperationException) {
                return L10n.T("nav.codex.fail");
            }
        }

        static string FocusClaude(Session s) {
            // The process tree of a background session leads to Claude Code's daemon, not to a window the user opened,
            // so the window search below would jump to an unrelated window or to none.
            if (IsDetachedJob(s)) return OpenJob(s);
            if (s.Pid <= 0) return L10n.T("nav.claude.no_pid");
            string how;
            IntPtr w = FindWindowFor(s.Pid, Hints(s), out how);
            if (w == IntPtr.Zero) return L10n.F("nav.claude.no_window", s.Directory);
            string tab = "";
            bool terminal = how == "terminal";
            if (terminal) SelectTerminalTab(w, TabHints(s), true, out tab);
            Activate(w);
            if (terminal && tab.Length > 0) return L10n.T("nav.moved.tab");
            if (terminal) return L10n.T("nav.moved.terminal_notab");
            if (how == "title") return L10n.T("nav.moved.title");
            return L10n.F("nav.moved.app", how.StartsWith("app:") ? how.Substring(4) : how);
        }

        // Opens a background session the way Claude Code offers it: `claude attach <job>` in a terminal.
        // A terminal already attached to it is brought forward instead of opening a second one.
        // The new console goes to the Windows default terminal, which keeps the user's rights:
        // `wt.exe new-tab` would follow the default profile, and that can be set to run as administrator.
        static string OpenJob(Session s) {
            var hints = new List<string> { s.Job };
            foreach (string h in TabHints(s)) if (!hints.Contains(h)) hints.Add(h);
            foreach (int client in AttachClients(s.Job, s.Name)) {
                IntPtr w = ConsoleHost(client);
                if (w == IntPtr.Zero) continue;
                string tab;
                bool picked = SelectTerminalTab(w, hints, true, out tab);
                Activate(w);
                return picked ? L10n.T("nav.moved.tab") : L10n.T("nav.moved.terminal_notab");
            }
            string exe = ImagePath(s.Pid);
            if (!Path.GetFileName(exe).Equals("claude.exe", StringComparison.OrdinalIgnoreCase)) exe = "claude";
            var start = new ProcessStartInfo(exe, "attach " + s.Job) { UseShellExecute = true };
            if (!String.IsNullOrEmpty(s.Directory) && Directory.Exists(s.Directory)) start.WorkingDirectory = s.Directory;
            try {
                using (var p = Process.Start(start)) {
                    if (p != null) {
                        int pid = p.Id; string title = TabTitle(s);
                        new Thread(() => NameConsole(pid, title)) { IsBackground = false, Name = "DeskMates tab title" }.Start();
                    }
                }
            } catch (Win32Exception) {
                return L10n.F("nav.claude.attach_fail", s.Job);
            } catch (InvalidOperationException) {
                return L10n.F("nav.claude.attach_fail", s.Job);
            }
            return L10n.T("nav.claude.attaching");
        }

        static List<int> AttachClients(string job, string name) {
            var list = new List<int>();
            try {
                using (var query = new ManagementObjectSearcher("SELECT ProcessId, CommandLine FROM Win32_Process WHERE Name = 'claude.exe'"))
                using (var items = query.Get()) {
                    foreach (ManagementBaseObject o in items) {
                        using (o) {
                            if (IsAttachCommand(o["CommandLine"] as string, job, name)) list.Add(Convert.ToInt32(o["ProcessId"]));
                        }
                    }
                }
            } catch (ManagementException) {
            } catch (COMException) {
            } catch (UnauthorizedAccessException) { }
            return list;
        }

        // `claude attach` leaves the tab titled with the program path. Name it after the session, twice:
        // once as soon as the console exists, and again a moment later in case the program set its own title meanwhile.
        static void NameConsole(int pid, string title) {
            bool named = false;
            for (int i = 0; i < 40 && !named; i++) {
                Thread.Sleep(100);
                named = SetTitleOf(pid, title);
            }
            if (!named) return;
            Thread.Sleep(1500);
            SetTitleOf(pid, title);
        }

        static bool SetTitleOf(int pid, string title) {
            lock (consoleLock) {
                FreeConsole();
                if (!AttachConsole((uint)pid)) return false;
                try {
                    SetConsoleCtrlHandler(IntPtr.Zero, true);
                    return SetConsoleTitle(title);
                } finally {
                    FreeConsole();
                    SetConsoleCtrlHandler(IntPtr.Zero, false);
                }
            }
        }

        static string ImagePath(int pid) {
            if (pid <= 0) return "";
            IntPtr h = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, (uint)pid);
            if (h == IntPtr.Zero) return "";
            try {
                var sb = new StringBuilder(1024); int size = sb.Capacity;
                return QueryFullProcessImageName(h, 0, sb, ref size) ? sb.ToString(0, size) : "";
            } finally { CloseHandle(h); }
        }

        static List<string> Hints(Session s) {
            var list = new List<string>();
            foreach (string h in new[] { s.Name, s.Title, LastFolder(s.Directory) })
                if (!String.IsNullOrEmpty(h) && h.Trim().Length >= 2 && !list.Contains(h.Trim())) list.Add(h.Trim());
            return list;
        }

        // Claude Code names the terminal tab after the session. The folder name is left out on purpose:
        // a short folder name such as "com" would also match a tab called "Command Prompt".
        static List<string> TabHints(Session s) {
            var list = new List<string>();
            foreach (string h in new[] { s.Name, s.Title })
                if (!String.IsNullOrEmpty(h) && h.Trim().Length >= 2 && !list.Contains(h.Trim())) list.Add(h.Trim());
            return list;
        }

        // Windows Terminal hosts several sessions in one window. Select the tab whose title carries the session name.
        public static bool SelectTerminalTab(IntPtr window, IList<string> hints, bool apply, out string matched) {
            matched = "";
            if (hints.Count == 0) return false;
            try {
                var root = AutomationElement.FromHandle(window);
                var tabs = root.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.TabItem));
                foreach (string h in hints) {
                    foreach (AutomationElement tab in tabs) {
                        string name = tab.Current.Name ?? "";
                        if (name.IndexOf(h, StringComparison.OrdinalIgnoreCase) < 0) continue;
                        matched = name;
                        object pattern;
                        if (apply && tab.TryGetCurrentPattern(SelectionItemPattern.Pattern, out pattern)) ((SelectionItemPattern)pattern).Select();
                        return true;
                    }
                }
            } catch (Exception) { }
            return false;
        }

        static string LastFolder(string dir) {
            if (String.IsNullOrEmpty(dir)) return "";
            try { return Path.GetFileName(dir.TrimEnd('\\', '/')); } catch (ArgumentException) { return ""; }
        }

        // 1) the terminal that owns the session's console (Windows Terminal, classic console),
        // 2) the nearest ancestor process that owns a window (VS Code, the Claude desktop app),
        // 3) a terminal-like window whose title carries the session name.
        public static IntPtr FindWindowFor(int pid, IList<string> hints, out string how) {
            how = "";
            var windows = TopWindows();
            IntPtr console = ConsoleHost(pid);
            if (console != IntPtr.Zero) { how = "terminal"; return console; }

            Dictionary<int, string> names;
            var parents = ProcessTree(out names);
            int current = pid; var seen = new HashSet<int>();
            for (int depth = 0; depth < 16 && current > 0 && seen.Add(current); depth++) {
                string name; names.TryGetValue(current, out name); name = name ?? "";
                if (current != pid) {
                    if (name.Equals("explorer.exe", StringComparison.OrdinalIgnoreCase) || name.Equals("services.exe", StringComparison.OrdinalIgnoreCase)) break;
                    int self = Process.GetCurrentProcess().Id;
                    var own = windows.Where(x => x.Pid == current && x.Pid != self).ToList();
                    if (own.Count > 0) { how = "app:" + Friendly(name); return Best(own, hints).Handle; }
                }
                int parent; if (!parents.TryGetValue(current, out parent) || parent == current) break;
                current = parent;
            }

            if (hints.Count > 0 && hints[0].Length >= 2) {
                var terminals = new[] { "windowsterminal.exe", "code.exe", "cursor.exe", "conhost.exe", "openconsole.exe", "wezterm-gui.exe", "alacritty.exe", "tabby.exe", "hyper.exe", "claude.exe" };
                var titled = windows.Where(x => {
                    string n; names.TryGetValue(x.Pid, out n);
                    return n != null && terminals.Contains(n.ToLowerInvariant()) && x.Title.IndexOf(hints[0], StringComparison.OrdinalIgnoreCase) >= 0;
                }).ToList();
                if (titled.Count > 0) { how = "title"; return titled[0].Handle; }
            }
            return IntPtr.Zero;
        }

        static string Friendly(string exe) {
            string n = exe.ToLowerInvariant();
            if (n == "code.exe") return "VS Code";
            if (n == "cursor.exe") return "Cursor";
            if (n == "claude.exe") return L10n.T("nav.app.claude");
            if (n == "windowsterminal.exe") return L10n.T("nav.app.terminal");
            return Path.GetFileNameWithoutExtension(exe);
        }

        static Win Best(List<Win> own, IList<string> hints) {
            foreach (string h in hints) {
                var hit = own.FirstOrDefault(x => x.Title.IndexOf(h, StringComparison.OrdinalIgnoreCase) >= 0);
                if (hit != null) return hit;
            }
            return own[0]; // EnumWindows walks the z-order from the top: the most recently used window first.
        }

        // A console process hosted by Windows Terminal gets a hidden pseudo console window that is owned by
        // the terminal window. A classic console window is the visible window itself.
        static IntPtr ConsoleHost(int pid) {
            lock (consoleLock) {
                IntPtr found = IntPtr.Zero;
                FreeConsole();
                if (!AttachConsole((uint)pid)) return IntPtr.Zero;
                try {
                    SetConsoleCtrlHandler(IntPtr.Zero, true);
                    IntPtr con = GetConsoleWindow();
                    if (con != IntPtr.Zero) {
                        foreach (IntPtr candidate in new[] { GetAncestor(con, GA_ROOTOWNER), GetWindow(con, GW_OWNER), con }) {
                            if (candidate != IntPtr.Zero && IsWindowVisible(candidate)) { found = candidate; break; }
                        }
                    }
                } finally {
                    FreeConsole();
                    SetConsoleCtrlHandler(IntPtr.Zero, false);
                }
                return found;
            }
        }

        public static List<Win> TopWindows() {
            var list = new List<Win>();
            EnumWindows((h, l) => {
                if (!IsWindowVisible(h)) return true;
                int len = GetWindowTextLength(h); if (len <= 0) return true;
                long ex = GetWindowLong(h, GWL_EXSTYLE);
                if ((ex & WS_EX_TOOLWINDOW) != 0) return true;
                var sb = new StringBuilder(len + 1); GetWindowText(h, sb, sb.Capacity);
                uint p; GetWindowThreadProcessId(h, out p);
                list.Add(new Win { Handle = h, Pid = (int)p, Title = sb.ToString() });
                return true;
            }, IntPtr.Zero);
            return list;
        }

        public static Dictionary<int, int> ProcessTree(out Dictionary<int, string> names) {
            var parents = new Dictionary<int, int>(); names = new Dictionary<int, string>();
            IntPtr snap = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
            if (snap == IntPtr.Zero || snap == new IntPtr(-1)) return parents;
            try {
                var e = new PROCESSENTRY32 { dwSize = (uint)Marshal.SizeOf(typeof(PROCESSENTRY32)) };
                if (Process32FirstW(snap, ref e)) {
                    do { parents[(int)e.th32ProcessID] = (int)e.th32ParentProcessID; names[(int)e.th32ProcessID] = e.szExeFile ?? ""; }
                    while (Process32NextW(snap, ref e));
                }
            } finally { CloseHandle(snap); }
            return parents;
        }

        public static void Activate(IntPtr hwnd) {
            if (IsIconic(hwnd)) ShowWindow(hwnd, SW_RESTORE);
            if (!SetForegroundWindow(hwnd)) {
                uint ignored;
                uint target = GetWindowThreadProcessId(GetForegroundWindow(), out ignored), me = GetCurrentThreadId();
                if (target != 0 && target != me && AttachThreadInput(me, target, true)) {
                    SetForegroundWindow(hwnd);
                    AttachThreadInput(me, target, false);
                }
            }
            BringWindowToTop(hwnd);
        }

        // Diagnostic: DeskMates.exe --locate <pid> <file>
        public static string Describe(int pid, string name) {
            var hints = new List<string>(); if (!String.IsNullOrEmpty(name)) hints.Add(name);
            string how; IntPtr w = FindWindowFor(pid, hints, out how);
            if (w == IntPtr.Zero) return "pid=" + pid + " window=none";
            string tab; SelectTerminalTab(w, hints, false, out tab);
            var sb = new StringBuilder(512); GetWindowText(w, sb, sb.Capacity); uint owner; GetWindowThreadProcessId(w, out owner);
            Dictionary<int, string> names; ProcessTree(out names); string exe; names.TryGetValue((int)owner, out exe);
            return "pid=" + pid + " window=0x" + w.ToInt64().ToString("X") + " how=" + how + " owner=" + exe + "(" + owner + ") title=" + sb + " tab=" + (tab.Length > 0 ? tab : "(none)");
        }

        const uint TH32CS_SNAPPROCESS = 0x2, PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
        const int GA_ROOTOWNER = 3, GW_OWNER = 4, SW_RESTORE = 9, GWL_EXSTYLE = -20;
        const long WS_EX_TOOLWINDOW = 0x80;
        delegate bool EnumProc(IntPtr hwnd, IntPtr lparam);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct PROCESSENTRY32 {
            public uint dwSize, cntUsage, th32ProcessID; public IntPtr th32DefaultHeapID;
            public uint th32ModuleID, cntThreads, th32ParentProcessID; public int pcPriClassBase; public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string szExeFile;
        }

        [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr CreateToolhelp32Snapshot(uint flags, uint pid);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern bool Process32FirstW(IntPtr snap, ref PROCESSENTRY32 e);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern bool Process32NextW(IntPtr snap, ref PROCESSENTRY32 e);
        [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
        [DllImport("kernel32.dll", SetLastError = true)] static extern bool AttachConsole(uint pid);
        [DllImport("kernel32.dll")] static extern bool FreeConsole();
        [DllImport("kernel32.dll")] static extern IntPtr GetConsoleWindow();
        [DllImport("kernel32.dll")] static extern bool SetConsoleCtrlHandler(IntPtr handler, bool add);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "SetConsoleTitleW")] static extern bool SetConsoleTitle(string title);
        [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "QueryFullProcessImageNameW")] static extern bool QueryFullProcessImageName(IntPtr process, uint flags, StringBuilder name, ref int size);
        [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
        [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc proc, IntPtr lparam);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowTextLength(IntPtr h);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder text, int max);
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] static extern int GetWindowLong(IntPtr h, int index);
        [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr h, int flags);
        [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, int cmd);
        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int cmd);
        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
        [DllImport("user32.dll")] static extern bool BringWindowToTop(IntPtr h);
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern bool AttachThreadInput(uint attach, uint to, bool on);
    }
}
