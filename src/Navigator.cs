using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Automation;

namespace DeskMates {
    // Brings the window that hosts a session to the front, or opens the session in its app.
    // Read-only toward Claude and Codex: it never writes to their files or sends input to a session.
    public static class Navigator {
        static readonly Regex ThreadId = new Regex("^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$", RegexOptions.IgnoreCase);

        public sealed class Win { public IntPtr Handle; public int Pid; public string Title = ""; }

        public static string Open(Session s) {
            if (s == null || s.Demo) return "";
            if (s.Provider == "Codex") return OpenCodex(s);
            return FocusClaude(s);
        }

        public static string Hint(Session s) {
            if (s == null || s.Demo) return "";
            return s.Provider == "Codex" ? L10n.T("nav.hint.codex") : L10n.T("nav.hint.claude");
        }

        public static string CodexLink(string id) {
            return id != null && ThreadId.IsMatch(id) ? "codex://threads/" + id : "";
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

        const uint TH32CS_SNAPPROCESS = 0x2;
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
