using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace DeskMates {
    public enum Phase { Unknown, Working, Done, Idle, NeedsInput, Approval, Interrupted, Error }
    public sealed class Session {
        public string Id = "", Provider = "", Title = "", Directory = "", LogPath = "", Evidence = "";
        // Claude only: registry values used to find the window that hosts the session.
        public string Name = "", Entrypoint = "";
        // Claude only (0.3.4): a background session ("kind": "bg") and its job id, the id `claude attach` takes.
        public string Job = "";
        public bool Background, Unwatched;
        // Claude only (0.3.6): messages between sessions. Pipe = this session's message address ("messagingSocketPath");
        // AltPipe = the address of a background job merged into this desk. PeerKey/PeerName/PeerAt = who it last
        // messaged or heard from, and when. Partner = the Key of the desk it is talking with right now ("" = none).
        public string Pipe = "", AltPipe = "", PeerKey = "", PeerName = "", Partner = "";
        public DateTime PeerAt = DateTime.MinValue;
        // 0.3.6: every desk it is talking with (a Claude session can hand work to several Codex runs); Partner = the latest.
        public List<string> Partners = new List<string>();
        // 0.3.6: every name this desk has had while the app watched it (a new session starts with a generated name and is
        // renamed after its title soon after), its remote id ("session_…"), its session id. A message names whatever was current.
        public List<string> Aliases = new List<string>();
        public string Bridge = "";
        // 0.3.6: Codex only — "exec" for a run started by a command (a subcontract), and when it started.
        // Claude only — when it last ran a Codex subcontract command.
        public string Source = "";
        public DateTime Started = DateTime.MinValue, SubcontractAt = DateTime.MinValue;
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
        // 0.3.6 (measured with Claude Code 2.1.349 ~ 2.1.353): a message sent to another session is a SendMessage tool call
        // whose "to" is that session's name or address; a message received starts with this tag.
        static readonly Regex PeerTag = new Regex("<cross-session-message\\b[^>]*>");
        static readonly Regex PeerFrom = new Regex("\\bfrom=\"([^\"]*)\"");
        static readonly Regex PeerFromName = new Regex("\\bfrom-name=\"([^\"]*)\"");
        // 0.3.6: a shell command that starts a Codex run: "codex exec …" (codex, codex.cmd, codex.exe) or python running the
        // team's batch tool. Reading the tool's file (Get-Content, grep …) does not count.
        static readonly Regex SubcontractCommand = new Regex("(\\bcodex(\\.cmd|\\.exe)?[\"']?\\s+exec\\b|\\bpython[0-9.]*(\\.exe)?[\"']?\\s[^\\r\\n|;&]*codex_illust_batch\\.py)", RegexOptions.IgnoreCase);
        void Peer(string key,string name,DateTime time) {
            if (time != DateTime.MinValue && time < Value.PeerAt) return;
            Value.PeerKey = key ?? ""; Value.PeerName = name ?? "";
            if (time != DateTime.MinValue) Value.PeerAt = time;
        }
        // Only the head of a user record is looked at, and only for the tag: never the message itself.
        static string UserHead(Dictionary<string, object> d) {
            object content = Json.Get(Json.Obj(d,"message"),"content");
            string text = content as string;
            if (text == null) {
                var parts = content as object[];
                var first = parts == null ? null : parts.OfType<Dictionary<string, object>>().FirstOrDefault(p => Json.Text(p,"type") == "text");
                text = first == null ? "" : Json.Text(first,"text");
            }
            return text.Length > 300 ? text.Substring(0,300) : text;
        }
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
                    Value.Id = Json.Text(p,"id"); Value.Directory = Json.Text(p,"cwd");
                    // 0.3.6 (Codex 0.179.0): a run started by "codex exec" says source "exec" (originator "codex_exec").
                    Value.Source = Json.Text(p,"source"); if (Value.Source.Length == 0 && Json.Text(p,"originator") == "codex_exec") Value.Source = "exec";
                    Value.Started = Json.Time(p,"timestamp"); if (Value.Started == DateTime.MinValue) Value.Started = time;
                    return;
                }
                if (type == "turn_context" && Value.Directory.Length == 0) Value.Directory = Json.Text(p,"cwd");
                if (type == "event_msg") {
                    if (sub == "task_started") { inputCall = ""; Set(Phase.Working,L10n.T("ev.codex_started"),time); }
                    else if (sub == "task_complete") { inputCall = ""; Set(Phase.Done,L10n.T("ev.codex_complete"),time); }
                    else if (sub == "turn_aborted") { inputCall = ""; Set(Phase.Interrupted,L10n.T("ev.codex_aborted"),time); }
                    else if (sub == "error") Set(Phase.Error,L10n.T("ev.codex_error"),time);
                }
                if (type == "response_item") {
                    if (sub == "function_call" || sub == "custom_tool_call") {
                        string name = Json.Text(p,"name");
                        if (name == "request_user_input" || name.EndsWith(".request_user_input", StringComparison.Ordinal)) {
                            inputCall = Json.Text(p,"call_id"); Set(Phase.NeedsInput,L10n.T("ev.codex_input"),time);
                        } else if (inputCall.Length == 0) Set(Phase.Working,L10n.T("ev.codex_toolcall"),time);
                    } else if (sub == "function_call_output" || sub == "custom_tool_call_output") {
                        if (inputCall.Length > 0 && Json.Text(p,"call_id") == inputCall) inputCall = "";
                        if (inputCall.Length == 0) Set(Phase.Working,L10n.T("ev.codex_tooloutput"),time);
                    } else if (sub == "reasoning" && inputCall.Length == 0) Set(Phase.Working,L10n.T("ev.codex_reasoning"),time);
                    // Never inspect tool arguments, message text, or an arbitrary 'approval' substring.
                }
            } else {
                if (Json.Text(d,"isSidechain") == "True") return;
                string id = Json.Text(d,"sessionId"); if (id.Length > 0) Value.Id = id;
                string cwd = Json.Text(d,"cwd"); if (cwd.Length > 0) Value.Directory = cwd;
                if (type == "ai-title") { Value.Title = Json.Text(d,"aiTitle"); return; }
                if (type == "custom-title") { Value.Title = Json.Text(d,"customTitle"); return; }
                if (type == "assistant") {
                    foreach (var c in Json.Items(Json.Obj(d,"message"),"content")) {
                        if (Json.Text(c,"type") != "tool_use") continue;
                        string tool = Json.Text(c,"name");
                        if (tool == "SendMessage") {
                            string to = Json.Text(Json.Obj(c,"input"),"to");
                            if (to.Length > 0) Peer(to,"",time);
                        } else if ((tool == "Bash" || tool == "PowerShell") && time != DateTime.MinValue && time > Value.SubcontractAt
                            && SubcontractCommand.IsMatch(Json.Text(Json.Obj(c,"input"),"command"))) {
                            Value.SubcontractAt = time; // only whether it starts a Codex run; the command itself is not kept
                        }
                    }
                }
                if (type == "user") {
                    var tag = PeerTag.Match(UserHead(d));
                    if (tag.Success && tag.Index < 120) {
                        var from = PeerFrom.Match(tag.Value); var name = PeerFromName.Match(tag.Value);
                        Peer(from.Success ? from.Groups[1].Value : "",name.Success ? name.Groups[1].Value : "",time);
                    }
                    Set(Phase.Working,L10n.T("ev.claude_user"),time);
                }
                if (type == "assistant") {
                    var msg = Json.Obj(d,"message"); string stop = Json.Text(msg,"stop_reason");
                    if (stop == "end_turn") Set(Phase.Done,L10n.T("ev.claude_end"),time);
                    else if (stop == "tool_use") Set(Phase.Working,L10n.T("ev.claude_tool"),time);
                    else Set(Phase.Working,L10n.T("ev.claude_reply"),time);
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
        public bool HealthBad; // true while the last scan could not read some records
        public DateTime Scanned;
        sealed class Cached { public long Length; public DateTime Write; public Session Value; }
        readonly Dictionary<string,Cached> cache = new Dictionary<string,Cached>(StringComparer.OrdinalIgnoreCase);
        readonly Dictionary<string,string> titles = new Dictionary<string,string>();
        List<string> codexPaths = new List<string>();
        DateTime discovered = DateTime.MinValue;
        public Monitor(string codex, string claude) { CodexRoot=codex; ClaudeRoot=claude; }
        // Evidence text is cached per log file; after a language change the cache is emptied so it is written again.
        volatile bool resetRequested;
        public void ResetCache() { resetRequested=true; } // cleared by the next Scan on its own thread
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
        static bool IsTrue(Dictionary<string,object> d,string k) { return Json.Text(d,k).Equals("True",StringComparison.OrdinalIgnoreCase); }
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
            if (resetRequested) { resetRequested=false; cache.Clear(); discovered=DateTime.MinValue; }
            var result = new List<Session>(); int errors=0;
            var codexDesks = new List<Session>();
            try { if ((now-discovered).TotalSeconds>=20) Discover(now); } catch { errors++; }
            foreach(string path in codexPaths) {
                try {
                    var s=Read(path,"Codex"); string title;
                    if(titles.TryGetValue(s.Id,out title)) s.Title=title;
                    // Logs do not prove a Codex process is still alive. Age the state explicitly.
                    if (s.State==Phase.Working && (now-s.Updated).TotalMinutes>5) {
                        s.State=Phase.Unknown; s.Evidence=L10n.T("ev.stale_working");
                    }
                    if (s.State==Phase.Done && (now-s.Updated).TotalMinutes>3) s.State=Phase.Idle;
                    if (s.State==Phase.NeedsInput && (now-s.Updated).TotalMinutes>30) {
                        s.State=Phase.Unknown; s.Evidence=L10n.T("ev.stale_input");
                    }
                    FillTitle(s); result.Add(s); codexDesks.Add(s);
                } catch { errors++; }
            }
            string projects=Path.Combine(ClaudeRoot,"projects");
            string[] projectDirs=Directory.Exists(projects) ? Directory.GetDirectories(projects) : new string[0];
            var claude=new List<Session>();
            var jobs=new Dictionary<string,Session>(StringComparer.OrdinalIgnoreCase);
            var parked=new List<KeyValuePair<Session,string>>();
            foreach(string path in Files(Path.Combine(ClaudeRoot,"sessions"),"*.json",SearchOption.TopDirectoryOnly)) {
                try {
                    var registry=Json.Parse(LogReader.SharedText(path));
                    if(!ProcessMatches(registry)) continue;
                    // 0.3.3: Claude Code keeps spare background processes ready for the next job ("spare": true).
                    // They hold no conversation, so they are not sessions (measured with Claude Code 2.1.352).
                    if(IsTrue(registry,"spare")) continue;
                    string id=Json.Text(registry,"sessionId");
                    if(id.Length==0 || id.IndexOfAny(Path.GetInvalidFileNameChars())>=0) continue;
                    string log=projectDirs.Select(p=>Path.Combine(p,id+".jsonl")).FirstOrDefault(File.Exists);
                    var s=log==null ? new Session { Id=id, Provider="Claude" } : Read(log,"Claude");
                    s.Id=id; s.LiveProcess=true; s.Directory=Json.Text(registry,"cwd");
                    int pid; if(Int32.TryParse(Json.Text(registry,"pid"),out pid)) s.Pid=pid;
                    s.Name=Json.Text(registry,"name"); s.Entrypoint=Json.Text(registry,"entrypoint");
                    string job=Json.Text(registry,"jobId");
                    s.Job=job; s.Background=Json.Text(registry,"kind")=="bg"; s.Unwatched=IsTrue(registry,"unwatched");
                    s.Pipe=Json.Text(registry,"messagingSocketPath"); s.Bridge=Json.Text(registry,"bridgeSessionId");
                    // 0.3.3: before the log has a title, the registry name is the session name; a bare job id is not.
                    if(s.Title.Length==0 && s.Name.Length>0 && !s.Name.Equals(job,StringComparison.OrdinalIgnoreCase)
                        && !id.StartsWith(s.Name,StringComparison.OrdinalIgnoreCase)) s.Title=s.Name;
                    if(job.Length>0) jobs[job]=s;
                    string parkedJob=Json.Text(registry,"parkedJobId");
                    if(parkedJob.Length>0) parked.Add(new KeyValuePair<Session,string>(s,parkedJob));
                    string status=Json.Text(registry,"status");
                    if(status=="idle") {
                        s.State=s.State==Phase.Done && (now-s.Updated).TotalMinutes<3 ? Phase.Done : Phase.Idle;
                        s.Evidence=L10n.T("ev.claude_idle");
                    } else if(status=="busy" || status=="working" || status=="running") {
                        s.State=Phase.Working; s.Evidence=L10n.F("ev.claude_status",status);
                    } else if(status=="shell") {
                        // 0.3.5: the reply has ended while a command Claude started in the background (run_in_background)
                        // is still running. Claude Code wakes the session when it ends: busy -> shell -> busy -> idle
                        // (measured with Claude Code 2.1.353), so the session is still at work, not waiting for the user.
                        s.State=Phase.Working; s.Evidence=L10n.T("ev.claude_shell");
                    } else if(status=="waiting") {
                        // 0.3.2: Claude Code writes status "waiting" with a fixed reason while its prompt is open
                        // (measured with Claude Code 2.1.346): "permission prompt" = allow/deny a tool, "input needed" = a question.
                        string reason=Json.Text(registry,"waitingFor");
                        if(reason=="permission prompt") { s.State=Phase.Approval; s.Evidence=L10n.T("ev.claude_permission"); }
                        else if(reason=="input needed") { s.State=Phase.NeedsInput; s.Evidence=L10n.T("ev.claude_input"); }
                        else { s.State=Phase.NeedsInput; s.Evidence=L10n.F("ev.claude_waiting",reason.Length>0?reason:status); }
                    } else {
                        s.State=Phase.Unknown; s.Evidence=L10n.F("ev.claude_unknown",status);
                    }
                    long updated; if(Int64.TryParse(Json.Text(registry,"statusUpdatedAt"),out updated)) s.Updated=new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddMilliseconds(updated);
                    claude.Add(s);
                } catch { errors++; }
            }
            // 0.3.3: a terminal session sent to the background names the job that carries on its conversation
            // ("parkedJobId"). The job has no window of its own, and the terminal stays idle while it shows the job.
            // One desk: the job's state and title, the terminal's window for the click.
            foreach(var pair in parked) {
                Session host=pair.Key, job;
                if(!jobs.TryGetValue(pair.Value,out job) || ReferenceEquals(job,host)) continue;
                host.State=job.State; host.Evidence=job.Evidence; host.Updated=job.Updated;
                if(job.Title.Length>0) host.Title=job.Title;
                // 0.3.6: the job carries on the conversation, so its messages and its address belong to this desk too.
                host.AltPipe=job.Pipe; // a new list: the host's list may be shared with the cached log reading
                host.Aliases=host.Aliases.Concat(new[]{ job.Name, job.Title, job.Id, job.Bridge }.Where(n=>!String.IsNullOrEmpty(n))).ToList();
                if(job.PeerAt>host.PeerAt) { host.PeerKey=job.PeerKey; host.PeerName=job.PeerName; host.PeerAt=job.PeerAt; }
                claude.Remove(job);
            }
            // 0.3.4: a background session that nobody is attached to ("unwatched": true; the flag goes away while a
            // `claude attach` terminal shows it and comes back when that terminal closes) leaves its desk while it waits idle.
            // It is still running, so it sits down again when it works, asks for permission or input, or has just finished.
            claude.RemoveAll(IsHiddenJob);
            foreach(var s in claude) FillTitle(s);
            Remember(claude);
            Pair(claude,now);
            Subcontracts(claude,codexDesks,now);
            result.AddRange(claude);
            Scanned=now;
            HealthBad=errors>0; Health=errors>0 ? L10n.F("health.errors",errors) : L10n.T("health.ok");
            return result.OrderBy(s=>Rank(s.State)).ThenByDescending(s=>s.LiveProcess).ThenByDescending(s=>s.Updated).Take(48).ToList();
        }
        public static bool IsHiddenJob(Session s) { return s.Background && s.Unwatched && s.State==Phase.Idle; }

        // 0.3.6: two desks talk while either has messaged the other in the last TalkSeconds.
        // A message names its target by session name ("to": "<name>", sometimes "<name> [ref]") or by address
        // ("uds:<messagingSocketPath>"); a received message names its sender's address and name.
        public const int TalkSeconds = 120;
        static readonly Regex RefSuffix = new Regex("^(.*\\S)\\s+\\[[0-9A-Za-z]+\\]$");
        static string PlainName(string s) { s=(s??"").Trim(); var m=RefSuffix.Match(s); return m.Success?m.Groups[1].Value:s; }
        static string PipeOf(string s) {
            s=(s??"").Trim(); if(s.StartsWith("uds:",StringComparison.OrdinalIgnoreCase)) s=s.Substring(4);
            return s.Replace('/','\\').TrimEnd('\\').ToLowerInvariant();
        }
        // Names seen per live desk, kept while the app runs (Scan runs on one thread at a time).
        readonly Dictionary<string,HashSet<string>> seenNames=new Dictionary<string,HashSet<string>>();
        void Remember(List<Session> desks) {
            var live=new HashSet<string>();
            foreach(var s in desks) {
                live.Add(s.Key);
                HashSet<string> names; if(!seenNames.TryGetValue(s.Key,out names)) seenNames[s.Key]=names=new HashSet<string>();
                foreach(string n in new[]{ s.Name,s.Title,s.Bridge }.Concat(s.Aliases)) if(!String.IsNullOrEmpty(n)) names.Add(PlainName(n));
                s.Aliases=names.ToList();
            }
            foreach(var k in seenNames.Keys.Where(k=>!live.Contains(k)).ToList()) seenNames.Remove(k);
        }
        static bool NameMatches(Session t,string n) {
            n=PlainName(n);
            if(n.Length==0) return false;
            if(n==PlainName(t.Name) || n==t.Title || t.Aliases.Contains(n)) return true;
            // a session id, whole or its first 8 or more characters, or the remote id
            return (n.Length>=8 && t.Id.StartsWith(n,StringComparison.OrdinalIgnoreCase)) || (t.Bridge.Length>0 && n.Equals(t.Bridge,StringComparison.OrdinalIgnoreCase));
        }
        public static bool Addresses(Session t,string key,string name) {
            if((key??"").StartsWith("uds:",StringComparison.OrdinalIgnoreCase)) {
                string p=PipeOf(key);
                if(p.Length>0 && (p==PipeOf(t.Pipe) || p==PipeOf(t.AltPipe))) return true;
            } else if(NameMatches(t,key)) return true;
            return !String.IsNullOrEmpty(name) && NameMatches(t,name);
        }
        public static void Pair(List<Session> sessions,DateTime now) {
            var since=new Dictionary<string,DateTime>();
            foreach(var s in sessions) { s.Partner=""; s.Partners=new List<string>(); } // a new list: cached copies share the old one
            foreach(var s in sessions) {
                if(s.PeerAt==DateTime.MinValue || (now-s.PeerAt).TotalSeconds>TalkSeconds) continue;
                var t=sessions.FirstOrDefault(x=>!ReferenceEquals(x,s) && Addresses(x,s.PeerKey,s.PeerName));
                if(t==null) continue; // a subagent, or a session that is not on a desk
                Link(s,t,s.PeerAt,since); Link(t,s,s.PeerAt,since);
            }
        }
        static void Link(Session a,Session b,DateTime at,Dictionary<string,DateTime> since) {
            if(!a.Partners.Contains(b.Key)) a.Partners.Add(b.Key);
            DateTime old; if(since.TryGetValue(a.Key,out old) && old>=at) return;
            since[a.Key]=at; a.Partner=b.Key;
        }
        // 0.3.6: a Codex run started by a command ("exec") belongs to the Claude session that ran a Codex command last
        // before it started (within an hour). They talk while the run works and for TalkSeconds after its last record.
        // Finished runs leave ~/.codex/sessions for archived_sessions, so their desks go away on their own.
        public static void Subcontracts(List<Session> claude,List<Session> codex,DateTime now) {
            var since=new Dictionary<string,DateTime>();
            foreach(var c in codex) { c.Partner=""; c.Partners=new List<string>(); }
            foreach(var s in claude) since[s.Key]=s.Partner.Length>0?s.PeerAt:DateTime.MinValue;
            foreach(var c in codex) {
                if(c.Source!="exec" || c.Started==DateTime.MinValue) continue;
                bool live=c.State==Phase.Working || c.State==Phase.NeedsInput || (now-c.Updated).TotalSeconds<=TalkSeconds;
                if(!live) continue;
                Session boss=null;
                foreach(var s in claude) {
                    if(s.SubcontractAt==DateTime.MinValue || s.SubcontractAt>c.Started.AddSeconds(5) || (c.Started-s.SubcontractAt).TotalMinutes>60) continue;
                    if(boss==null || s.SubcontractAt>boss.SubcontractAt) boss=s;
                }
                if(boss==null) continue;
                DateTime at=c.Updated>c.Started?c.Updated:c.Started;
                Link(boss,c,at,since); Link(c,boss,at,since);
            }
        }
        public static int Rank(Phase state) { return state==Phase.NeedsInput || state==Phase.Approval ? 0 : state==Phase.Working ? 1 : state==Phase.Done ? 2 : 3; }
        static void FillTitle(Session s) {
            if(s.Title.Length==0) s.Title=s.Directory.Length>0 ? Path.GetFileName(s.Directory.TrimEnd('\\','/')) : L10n.T("session.untitled");
            if(s.Title.Length>160) s.Title=s.Title.Substring(0,160);
        }
        public static List<Session> DemoSessions() {
            return new List<Session> {
                new Session { Id="demo-1",Provider="Claude",Title=L10n.T("demo.title.1"),State=Phase.Working,Demo=true,Evidence=L10n.T("demo.evidence") },
                new Session { Id="demo-2",Provider="Codex",Title=L10n.T("demo.title.2"),State=Phase.Done,Demo=true,Evidence=L10n.T("demo.evidence") },
                new Session { Id="demo-3",Provider="Codex",Title=L10n.T("demo.title.3"),State=Phase.Idle,Demo=true,Evidence=L10n.T("demo.evidence") },
                // Only Claude Code permission prompts are detected (0.3.2), so the permission preview is a Claude session.
                new Session { Id="demo-4",Provider="Claude",Title=L10n.T("demo.title.4"),State=Phase.Approval,Demo=true,Evidence=L10n.T("demo.evidence_approval") },
                // 0.3.6: desks 5 and 6 are messaging each other (only Claude Code sessions message each other).
                new Session { Id="demo-5",Provider="Claude",Title=L10n.T("demo.title.5"),State=Phase.Done,Demo=true,Evidence=L10n.T("demo.evidence"),Partner="Claude:demo-6" },
                new Session { Id="demo-6",Provider="Claude",Title=L10n.T("demo.title.6"),State=Phase.Working,Demo=true,Evidence=L10n.T("demo.evidence"),Partner="Claude:demo-5" }
            };
        }
    }
}
