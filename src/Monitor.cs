using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace DeskMates {
    public enum Phase { Unknown, Working, Done, Idle, NeedsInput, Approval, Interrupted, Error }
    public sealed class Session {
        public string Id = "", Provider = "", Title = "", Directory = "", LogPath = "", Evidence = "";
        // Claude only: registry values used to find the window that hosts the session.
        public string Name = "", Entrypoint = "";
        public int Pid;
        public Phase State = Phase.Unknown;
        public DateTime Updated = DateTime.MinValue;
        public bool LiveProcess, Demo;
        public Session Copy() { return (Session)MemberwiseClone(); }
        public string Key { get { return Provider + ":" + Id; } }
    }
    public static class Json {
        public static Dictionary<string, object> Parse(string s) {
            return new JavaScriptSerializer { MaxJsonLength = 16 * 1024 * 1024, RecursionLimit = 128 }.DeserializeObject(s) as Dictionary<string, object>;
        }
        public static object Get(Dictionary<string, object> d, string k) { object v; return d != null && d.TryGetValue(k, out v) ? v : null; }
        public static string Text(Dictionary<string, object> d, string k) { object v = Get(d, k); return v == null ? "" : Convert.ToString(v, CultureInfo.InvariantCulture); }
        public static Dictionary<string, object> Obj(Dictionary<string, object> d, string k) { return Get(d,k) as Dictionary<string, object>; }
        public static IEnumerable<Dictionary<string, object>> Items(Dictionary<string, object> d, string k) {
            object[] items = Get(d,k) as object[];
            return items == null ? Enumerable.Empty<Dictionary<string, object>>() : items.OfType<Dictionary<string, object>>();
        }
        public static DateTime Time(Dictionary<string, object> d, string k) {
            DateTimeOffset t; return DateTimeOffset.TryParse(Text(d,k), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out t) ? t.UtcDateTime : DateTime.MinValue;
        }
    }
    public sealed class Transcript {
        public Session Value;
        string inputCall = "";
        public Transcript(string provider) { Value = new Session { Provider = provider }; }
        void Set(Phase state, string evidence, DateTime time) {
            Value.State = state; Value.Evidence = evidence;
            if (time != DateTime.MinValue) Value.Updated = time;
        }
        public void Feed(string line) {
            Dictionary<string, object> d;
            try { d = Json.Parse(line); } catch (ArgumentException) { return; } catch (InvalidOperationException) { return; }
            if (d == null) return;
            string type = Json.Text(d,"type"); DateTime time = Json.Time(d,"timestamp");
            if (Value.Provider == "Codex") {
                var p = Json.Obj(d,"payload"); string sub = Json.Text(p,"type");
                if (type == "session_meta") {
                    Value.Id = Json.Text(p,"id"); Value.Directory = Json.Text(p,"cwd"); return;
                }
                if (type == "turn_context" && Value.Directory.Length == 0) Value.Directory = Json.Text(p,"cwd");
                if (type == "event_msg") {
                    if (sub == "task_started") { inputCall = ""; Set(Phase.Working,"작업 시작 이벤트를 확인했습니다.",time); }
                    else if (sub == "task_complete") { inputCall = ""; Set(Phase.Done,"작업 완료 이벤트를 확인했습니다.",time); }
                    else if (sub == "turn_aborted") { inputCall = ""; Set(Phase.Interrupted,"작업 중단 이벤트를 확인했습니다.",time); }
                    else if (sub == "error") Set(Phase.Error,"오류 이벤트를 확인했습니다. 원래 세션에서 확인해 주세요.",time);
                }
                if (type == "response_item") {
                    if (sub == "function_call" || sub == "custom_tool_call") {
                        string name = Json.Text(p,"name");
                        if (name == "request_user_input" || name.EndsWith(".request_user_input", StringComparison.Ordinal)) {
                            inputCall = Json.Text(p,"call_id"); Set(Phase.NeedsInput,"사용자 입력 도구의 응답을 기다리고 있습니다.",time);
                        } else if (inputCall.Length == 0) Set(Phase.Working,"최근 도구 호출을 확인했습니다.",time);
                    } else if (sub == "function_call_output" || sub == "custom_tool_call_output") {
                        if (inputCall.Length > 0 && Json.Text(p,"call_id") == inputCall) inputCall = "";
                        if (inputCall.Length == 0) Set(Phase.Working,"도구 결과를 받고 작업을 이어가고 있습니다.",time);
                    } else if (sub == "reasoning" && inputCall.Length == 0) Set(Phase.Working,"최근 추론 이벤트를 확인했습니다.",time);
                    // Never inspect tool arguments, message text, or an arbitrary 'approval' substring.
                }
            } else {
                if (Json.Text(d,"isSidechain") == "True") return;
                string id = Json.Text(d,"sessionId"); if (id.Length > 0) Value.Id = id;
                string cwd = Json.Text(d,"cwd"); if (cwd.Length > 0) Value.Directory = cwd;
                if (type == "ai-title") { Value.Title = Json.Text(d,"aiTitle"); return; }
                if (type == "custom-title") { Value.Title = Json.Text(d,"customTitle"); return; }
                if (type == "user") Set(Phase.Working,"최근 입력 또는 도구 결과를 확인했습니다.",time);
                if (type == "assistant") {
                    var msg = Json.Obj(d,"message"); string stop = Json.Text(msg,"stop_reason");
                    if (stop == "end_turn") Set(Phase.Done,"응답 종료를 확인했습니다. 다음 입력을 기다립니다.",time);
                    else if (stop == "tool_use") Set(Phase.Working,"도구를 사용하는 중입니다.",time);
                    else Set(Phase.Working,"최근 응답 생성 기록을 확인했습니다.",time);
                }
            }
        }
    }
    public static class LogReader {
        public static List<string> Tail(string path, int bytes) {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) {
                long start = Math.Max(0,stream.Length-bytes); stream.Position = start;
                using (var reader = new StreamReader(stream, Encoding.UTF8, true)) {
                    if (start > 0) reader.ReadLine();
                    string content = reader.ReadToEnd();
                    // A writer can be halfway through a record; only consume newline-terminated records.
                    int end = content.LastIndexOf('\n');
                    return end < 0 ? new List<string>() : content.Substring(0,end).Split('\n').ToList();
                }
            }
        }
        public static string First(string path) {
            using (var s = new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite | FileShare.Delete))
            using (var r = new StreamReader(s,Encoding.UTF8,true)) { return r.ReadLine() ?? ""; }
        }
        public static string SharedText(string path) {
            using (var s = new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite | FileShare.Delete))
            using (var r = new StreamReader(s,Encoding.UTF8,true)) { return r.ReadToEnd(); }
        }
    }
    public sealed class Monitor {
        public string CodexRoot, ClaudeRoot;
        public string Health = "";
        public DateTime Scanned;
        sealed class Cached { public long Length; public DateTime Write; public Session Value; }
        readonly Dictionary<string,Cached> cache = new Dictionary<string,Cached>(StringComparer.OrdinalIgnoreCase);
        readonly Dictionary<string,string> titles = new Dictionary<string,string>();
        List<string> codexPaths = new List<string>();
        DateTime discovered = DateTime.MinValue;
        public Monitor(string codex, string claude) { CodexRoot=codex; ClaudeRoot=claude; }
        Session Read(string path, string provider) {
            var info = new FileInfo(path); Cached c;
            if (cache.TryGetValue(path,out c) && c.Length == info.Length && c.Write == info.LastWriteTimeUtc) return c.Value.Copy();
            var t = new Transcript(provider);
            if (provider == "Codex") t.Feed(LogReader.First(path));
            foreach (string line in LogReader.Tail(path,1024*1024)) t.Feed(line);
            t.Value.LogPath=path;
            if (t.Value.Id.Length == 0) t.Value.Id=Path.GetFileNameWithoutExtension(path);
            cache[path]=new Cached { Length=info.Length,Write=info.LastWriteTimeUtc,Value=t.Value.Copy() };
            return t.Value;
        }
        static IEnumerable<string> Files(string root,string pattern,SearchOption depth) {
            if (!Directory.Exists(root)) return new string[0];
            try { return Directory.GetFiles(root,pattern,depth); } catch (IOException) { return new string[0]; } catch (UnauthorizedAccessException) { return new string[0]; }
        }
        static bool ProcessMatches(Dictionary<string,object> registry) {
            int pid; if (!Int32.TryParse(Json.Text(registry,"pid"),out pid)) return false;
            try {
                using (var p = Process.GetProcessById(pid)) {
                    if (p.HasExited) return false;
                    long expected;
                    if (Int64.TryParse(Json.Text(registry,"procStart"),out expected)) {
                        return p.StartTime.ToUniversalTime().ToFileTimeUtc() == expected;
                    }
                    return p.ProcessName.IndexOf("claude",StringComparison.OrdinalIgnoreCase)>=0;
                }
            } catch { return false; }
        }
        void Discover(DateTime now) {
            codexPaths=Files(Path.Combine(CodexRoot,"sessions"),"*.jsonl",SearchOption.AllDirectories)
                .Select(p=>new FileInfo(p)).Where(f=>f.LastWriteTimeUtc>now.AddHours(-48))
                .OrderByDescending(f=>f.LastWriteTimeUtc).Take(48).Select(f=>f.FullName).ToList();
            string index=Path.Combine(CodexRoot,"session_index.jsonl");
            if (File.Exists(index)) foreach(string line in LogReader.Tail(index,512*1024)) {
                try { var d=Json.Parse(line); string id=Json.Text(d,"id"); if(id.Length>0) titles[id]=Json.Text(d,"thread_name"); } catch (ArgumentException) { }
            }
            discovered=now;
            var keep=new HashSet<string>(codexPaths,StringComparer.OrdinalIgnoreCase);
            foreach(var key in cache.Keys.ToList()) if (!keep.Contains(key) && !key.StartsWith(ClaudeRoot,StringComparison.OrdinalIgnoreCase)) cache.Remove(key);
        }
        public List<Session> Scan(DateTime now) {
            var result = new List<Session>(); int errors=0;
            try { if ((now-discovered).TotalSeconds>=20) Discover(now); } catch { errors++; }
            foreach(string path in codexPaths) {
                try {
                    var s=Read(path,"Codex"); string title;
                    if(titles.TryGetValue(s.Id,out title)) s.Title=title;
                    // Logs do not prove a Codex process is still alive. Age the state explicitly.
                    if (s.State==Phase.Working && (now-s.Updated).TotalMinutes>5) {
                        s.State=Phase.Unknown; s.Evidence="5분 넘게 새 작업 기록이 없습니다. 실행 여부는 확인되지 않았습니다.";
                    }
                    if (s.State==Phase.Done && (now-s.Updated).TotalMinutes>3) s.State=Phase.Idle;
                    if (s.State==Phase.NeedsInput && (now-s.Updated).TotalMinutes>30) {
                        s.State=Phase.Unknown; s.Evidence="입력 요청 기록 이후 30분 동안 새 기록이 없습니다. 원래 세션을 확인해 주세요.";
                    }
                    FillTitle(s); result.Add(s);
                } catch { errors++; }
            }
            string projects=Path.Combine(ClaudeRoot,"projects");
            string[] projectDirs=Directory.Exists(projects) ? Directory.GetDirectories(projects) : new string[0];
            foreach(string path in Files(Path.Combine(ClaudeRoot,"sessions"),"*.json",SearchOption.TopDirectoryOnly)) {
                try {
                    var registry=Json.Parse(LogReader.SharedText(path));
                    if(!ProcessMatches(registry)) continue;
                    string id=Json.Text(registry,"sessionId");
                    if(id.Length==0 || id.IndexOfAny(Path.GetInvalidFileNameChars())>=0) continue;
                    string log=projectDirs.Select(p=>Path.Combine(p,id+".jsonl")).FirstOrDefault(File.Exists);
                    var s=log==null ? new Session { Id=id, Provider="Claude" } : Read(log,"Claude");
                    s.Id=id; s.LiveProcess=true; s.Directory=Json.Text(registry,"cwd");
                    int pid; if(Int32.TryParse(Json.Text(registry,"pid"),out pid)) s.Pid=pid;
                    s.Name=Json.Text(registry,"name"); s.Entrypoint=Json.Text(registry,"entrypoint");
                    string status=Json.Text(registry,"status");
                    if(status=="idle") {
                        s.State=s.State==Phase.Done && (now-s.Updated).TotalMinutes<3 ? Phase.Done : Phase.Idle;
                        s.Evidence="실행 중인 Claude 프로세스와 idle 상태를 확인했습니다.";
                    } else if(status=="busy" || status=="working" || status=="running") {
                        s.State=Phase.Working; s.Evidence="실행 중인 Claude 프로세스의 상태: "+status;
                    } else {
                        s.State=Phase.Unknown; s.Evidence="현재 상태 값을 해석하지 못했습니다: "+status;
                    }
                    long updated; if(Int64.TryParse(Json.Text(registry,"statusUpdatedAt"),out updated)) s.Updated=new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddMilliseconds(updated);
                    FillTitle(s); result.Add(s);
                } catch { errors++; }
            }
            Scanned=now;
            Health=errors>0 ? errors+"개 기록을 읽지 못했습니다. 다음 갱신 때 다시 확인합니다." : "로컬 상태를 3초마다 확인합니다.";
            return result.OrderBy(s=>Rank(s.State)).ThenByDescending(s=>s.LiveProcess).ThenByDescending(s=>s.Updated).Take(48).ToList();
        }
        public static int Rank(Phase state) { return state==Phase.NeedsInput || state==Phase.Approval ? 0 : state==Phase.Working ? 1 : state==Phase.Done ? 2 : 3; }
        static void FillTitle(Session s) {
            if(s.Title.Length==0) s.Title=s.Directory.Length>0 ? Path.GetFileName(s.Directory.TrimEnd('\\','/')) : "이름 없는 세션";
            if(s.Title.Length>160) s.Title=s.Title.Substring(0,160);
        }
        public static List<Session> DemoSessions() {
            return new List<Session> {
                new Session { Id="demo-1",Provider="Claude",Title="전투 데이터 정리",State=Phase.Working,Demo=true,Evidence="동작 미리보기입니다. 실제 세션 상태가 아닙니다." },
                new Session { Id="demo-2",Provider="Codex",Title="데스크톱 위젯 만들기",State=Phase.Done,Demo=true,Evidence="동작 미리보기입니다. 실제 세션 상태가 아닙니다." },
                new Session { Id="demo-3",Provider="Claude",Title="다음 작업 기다리기",State=Phase.Idle,Demo=true,Evidence="동작 미리보기입니다. 실제 세션 상태가 아닙니다." },
                new Session { Id="demo-4",Provider="Codex",Title="프로젝트 권한 확인",State=Phase.Approval,Demo=true,Evidence="승인 대기 표현의 미리보기입니다. 실제 승인 감지는 아직 연결하지 않았습니다." },
                new Session { Id="demo-5",Provider="Claude",Title="회의록 요약하기",State=Phase.Done,Demo=true,Evidence="동작 미리보기입니다. 실제 세션 상태가 아닙니다." },
                new Session { Id="demo-6",Provider="Codex",Title="빌드 오류 고치기",State=Phase.Working,Demo=true,Evidence="동작 미리보기입니다. 실제 세션 상태가 아닙니다." }
            };
        }
    }
}
