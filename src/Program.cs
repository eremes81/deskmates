using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

[assembly: AssemblyTitle("작은 작업실 · DeskMates")]
[assembly: AssemblyDescription("Claude Code와 Codex 세션 상태를 책상에 앉은 캐릭터로 보여 주는 위젯")]
[assembly: AssemblyProduct("작은 작업실 · DeskMates")]
[assembly: AssemblyVersion("0.3.7.0")]
[assembly: AssemblyFileVersion("0.3.7.0")]
[assembly: AssemblyInformationalVersion("0.3.7")]

namespace DeskMates {
    public static class Program {
        public static string WindowTitle { get { return L10n.T("app.window_title"); } }
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string cls, string title);
        [STAThread] public static int Main(string[] args) {
            // Language: --lang <code> (tests, snapshots) > the saved choice > the Windows display language.
            var prefs=Settings.Load(); int li=Array.IndexOf(args,"--lang");
            L10n.Set(li>=0 && li+1<args.Length ? args[li+1] : (L10n.Supported(prefs.Language) ? prefs.Language : L10n.Detect()));
            string home=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string codex=Environment.GetEnvironmentVariable("CODEX_HOME"); if(String.IsNullOrEmpty(codex)) codex=Path.Combine(home,".codex");
            string claude=Environment.GetEnvironmentVariable("CLAUDE_CONFIG_DIR"); if(String.IsNullOrEmpty(claude)) claude=Path.Combine(home,".claude");
            var monitor=new Monitor(codex,claude);
            if(args.Length>0 && args[0]=="--self-test") return Tests.Run(args.Length>1?args[1]:"test-results.txt");
            if(args.Length>1 && args[0]=="--diagnose") {
                var sessions=monitor.Scan(DateTime.UtcNow);
                var safe=sessions.Select(s=>new { provider=s.Provider,state=s.State.ToString(),liveProcess=s.LiveProcess,pid=s.Pid,entrypoint=s.Entrypoint,link=s.Provider=="Codex"?Navigator.CodexLink(s.Id):"",evidence=s.Evidence }).ToArray();
                File.WriteAllText(args[1],new JavaScriptSerializer().Serialize(new { scannedUtc=monitor.Scanned,health=monitor.Health,sessions=safe })); return 0;
            }
            if(args.Length>2 && args[0]=="--locate") {
                int pid; File.WriteAllText(args[2],Int32.TryParse(args[1],out pid)?Navigator.Describe(pid,args.Length>3?args[3]:""):L10n.T("diag.bad_pid")); return 0;
            }
            // Diagnostic (0.3.4): DeskMates.exe --open <session id start | job id> <file> does what a click on that desk does.
            if(args.Length>2 && args[0]=="--open") {
                string want=args[1];
                var target=want.Length<4 ? null : monitor.Scan(DateTime.UtcNow).FirstOrDefault(s=>s.Id.StartsWith(want,StringComparison.OrdinalIgnoreCase) || s.Job.Equals(want,StringComparison.OrdinalIgnoreCase));
                File.WriteAllText(args[2],target==null?L10n.T("diag.no_session"):Navigator.Open(target)); return 0;
            }
            // Diagnostic (0.3.7): DeskMates.exe --archive-codex <thread id> <file> archives one Codex thread the way the
            // "close the sessions too" button does, and writes the codex command used and the result.
            if(args.Length>2 && args[0]=="--archive-codex") {
                string codexCommand=Navigator.FindCodexCommand();
                File.WriteAllText(args[2],"codex: "+(codexCommand.Length>0?codexCommand:"(not found)")+"\narchived: "+Navigator.ArchiveCodex(codexCommand,args[1])+"\n"); return 0;
            }
            SetProcessDPIAware(); Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            try {
                if(args.Length>2 && args[0]=="--ui-test") return StudioWindow.RunUiTest(monitor,args[1],args[2]);
                if(args.Length>1 && args[0]=="--snapshot") {
                    // --snapshot <file> [desks in a row] [rows] (0.3.7: rows)
                    int desks=4, deskRows=1; if(args.Length>2) Int32.TryParse(args[2],out desks); if(args.Length>3) Int32.TryParse(args[3],out deskRows);
                    using(var w=new StudioWindow(monitor,true,new Settings(),false)) w.SavePreview(args[1],desks,deskRows); return 0;
                }
                bool created; using(var mutex=new Mutex(true,"Local\\DeskMatesPrototype",out created)) {
                    if(!created) {
                        // A second launch (start menu, desktop icon) brings the running window forward instead.
                        IntPtr h=IntPtr.Zero;
                        foreach(string title in L10n.AllOf("app.window_title")) { h=FindWindow(null,title); if(h!=IntPtr.Zero) break; }
                        if(h!=IntPtr.Zero) Navigator.Activate(h);
                        else MessageBox.Show(L10n.T("app.already_running"),L10n.T("app.title"));
                        return 0;
                    }
                    Application.Run(new StudioWindow(monitor,args.Contains("--demo")));
                }
                return 0;
            } catch(Exception e) { MessageBox.Show(L10n.T("app.open_failed")+"\n\n"+e.Message,L10n.T("app.title")); return 1; }
        }
    }
}
