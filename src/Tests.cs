using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace DeskMates {
    public static class Tests {
        static readonly List<string> results=new List<string>();
        static int failed;
        static string Holes(string s) { return String.Join(",",System.Text.RegularExpressions.Regex.Matches(s,"\\{[0-9]+\\}").Cast<System.Text.RegularExpressions.Match>().Select(m=>m.Value).Distinct().OrderBy(x=>x)); }
        static void Check(bool condition,string name) { results.Add((condition?"PASS ":"FAIL ")+name); if(!condition) failed++; }
        static string Event(string type) { return "{\"timestamp\":\"2026-11-13T04:00:00Z\",\"type\":\"event_msg\",\"payload\":{\"type\":\""+type+"\"}}"; }
        static string Call(string type,string name,string id) { return "{\"timestamp\":\"2026-11-13T04:00:01Z\",\"type\":\"response_item\",\"payload\":{\"type\":\""+type+"\",\"name\":\""+name+"\",\"call_id\":\""+id+"\"}}"; }
        public static int Run(string report) {
            results.Clear(); failed=0;
            L10n.Set("ko"); // the regression checks below compare Korean messages
            var c=new Transcript("Codex");
            c.Feed(Event("task_started")); Check(c.Value.State==Phase.Working,"Codex task start");
            c.Feed(Event("task_complete")); Check(c.Value.State==Phase.Done,"Codex explicit completion");
            c.Feed("{\"type\":\"response_item\",\"payload\":{\"type\":\"message\",\"content\":\"approval request task_started\"}}");
            Check(c.Value.State==Phase.Done,"Message text cannot spoof status");
            c.Feed(Event("task_started")); c.Feed(Call("function_call","functions.request_user_input","wait-1"));
            Check(c.Value.State==Phase.NeedsInput,"Blocking input waits");
            c.Feed(Call("function_call_output","","other")); Check(c.Value.State==Phase.NeedsInput,"Unrelated result does not clear input wait");
            c.Feed(Call("function_call_output","","wait-1")); Check(c.Value.State==Phase.Working,"Matching result clears input wait");
            c.Feed(Call("function_call","functions.request_user_input_async","async-1")); Check(c.Value.State==Phase.Working,"Optional asynchronous question does not block");
            c.Feed(Event("turn_aborted")); Check(c.Value.State==Phase.Interrupted,"Interrupted turn is not completion");
            c.Feed("{\"incomplete\":"); c.Feed("null"); Check(c.Value.State==Phase.Interrupted,"Malformed records do not replace state");
            c.Feed(Event("task_started")); Check(c.Value.State==Phase.Working,"Restart after interruption");
            c.Feed(Event("error")); Check(c.Value.State==Phase.Error,"Explicit error is visible");
            var a=new Transcript("Claude");
            a.Feed("{\"type\":\"assistant\",\"message\":{\"stop_reason\":\"tool_use\"}}"); Check(a.Value.State==Phase.Working,"Claude tool use");
            a.Feed("{\"type\":\"assistant\",\"message\":{\"stop_reason\":\"end_turn\"}}"); Check(a.Value.State==Phase.Done,"Claude response completion");
            a.Feed("{\"type\":\"user\",\"isSidechain\":true}"); Check(a.Value.State==Phase.Done,"Sidechain does not change parent state");
            a.Feed("{\"type\":\"ai-title\",\"aiTitle\":\"테스트 세션\"}"); Check(a.Value.Title=="테스트 세션" && a.Value.State==Phase.Done,"Title metadata does not change state");
            a.Feed("{\"type\":\"api-request-blob\",\"message\":{\"stop_reason\":\"tool_use\"}}"); Check(a.Value.State==Phase.Done,"Serialized request history does not become live activity");
            // 0.3.6: messages between sessions, as Claude Code 2.1.349 ~ 2.1.353 writes them. Only who and when are kept.
            var talk=new Transcript("Claude");
            talk.Feed(@"{""type"":""assistant"",""timestamp"":""2026-12-21T03:00:00Z"",""message"":{""stop_reason"":""tool_use"",""content"":[{""type"":""tool_use"",""name"":""SendMessage"",""input"":{""to"":""회의록 정리"",""summary"":""요약"",""message"":""본문""}}]}}");
            Check(talk.Value.PeerKey=="회의록 정리" && talk.Value.PeerAt==new DateTime(2026,12,21,3,0,0,DateTimeKind.Utc) && talk.Value.State==Phase.Working,"A message sent to another session records who and when");
            talk.Feed(@"{""type"":""user"",""timestamp"":""2026-12-21T03:01:00Z"",""message"":{""role"":""user"",""content"":""Another Claude session sent a message: <cross-session-message from=\""uds:\\\\.\\pipe\\LOCAL\\cc-msg-abc\"" from-name=\""빌드 고치기\"" from-mode=\""bypass\"">안녕</cross-session-message>""}}");
            Check(talk.Value.PeerKey==@"uds:\\.\pipe\LOCAL\cc-msg-abc" && talk.Value.PeerName=="빌드 고치기" && talk.Value.PeerAt==new DateTime(2026,12,21,3,1,0,DateTimeKind.Utc),"A message received from another session records its address and name");
            talk.Feed(@"{""type"":""user"",""timestamp"":""2026-12-21T03:02:00Z"",""message"":{""role"":""user"",""content"":[{""type"":""text"",""text"":""이 꼴을 설명하는 긴 글입니다. 앞부분이 길어서 태그가 한참 뒤에 나옵니다. 앞부분이 길어서 태그가 한참 뒤에 나옵니다. 앞부분이 길어서 태그가 한참 뒤에 나옵니다. 앞부분이 길어서 태그가 한참 뒤에 나옵니다. 앞부분이 길어서 태그가 한참 뒤에 나옵니다. 앞부분이 길어서 태그가 한참 뒤에 나옵니다. <cross-session-message from=\""uds:x\"" from-name=\""인용\"">""}]}}");
            Check(talk.Value.PeerName=="빌드 고치기","A quoted tag deep inside a user message is not a received message");
            // 0.3.6: a shell command that starts a Codex run marks a subcontract (only the time is kept).
            Func<string,string,DateTime> ordered=(tool,command)=>{
                var t=new Transcript("Claude");
                t.Feed("{\"type\":\"assistant\",\"timestamp\":\"2026-12-21T03:59:00Z\",\"message\":{\"stop_reason\":\"tool_use\",\"content\":[{\"type\":\"tool_use\",\"name\":\""+tool+"\",\"input\":{\"command\":\""+command+"\"}}]}}");
                return t.Value.SubcontractAt;
            };
            Check(ordered("Bash","python workspace/scripts/codex_illust_batch.py --root work --parallel 3 talk_1")!=DateTime.MinValue
                && ordered("PowerShell","& codex.cmd exec --skip-git-repo-check -C . --sandbox workspace-write")!=DateTime.MinValue,"Starting a Codex run from a shell is a subcontract");
            Check(ordered("Bash","codex --version")==DateTime.MinValue && ordered("Bash","grep codex_illust notes.md")==DateTime.MinValue && ordered("Read","codex exec")==DateTime.MinValue
                && ordered("PowerShell","Get-Content 'D:/work/scripts/codex_illust_batch.py' -TotalCount 60")==DateTime.MinValue,"Other commands that mention codex are not");
            var run=new Transcript("Codex");
            run.Feed("{\"timestamp\":\"2026-12-21T03:59:07Z\",\"type\":\"session_meta\",\"payload\":{\"id\":\"run-1\",\"timestamp\":\"2026-12-21T03:59:04Z\",\"cwd\":\"C:/work/talk_1\",\"originator\":\"codex_exec\",\"source\":\"exec\"}}");
            Check(run.Value.Source=="exec" && run.Value.Started==new DateTime(2026,12,21,3,59,4,DateTimeKind.Utc),"A Codex run started by a command is told apart, with its start time");
            string root=Path.Combine(Path.GetDirectoryName(Path.GetFullPath(report)),"fixtures-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            string path=Path.Combine(root,"tail.jsonl");
            File.WriteAllText(path,"{\"text\":\"한글\"}\n{\"partial\":",new UTF8Encoding(false));
            var lines=LogReader.Tail(path,10000); Check(lines.Count==1 && lines[0].Contains("한글"),"Tail ignores incomplete final record and preserves UTF-8");
            File.AppendAllText(path,"true}\n",new UTF8Encoding(false)); Check(LogReader.Tail(path,10000).Count==2,"Completed append is read on next scan");
            string codex=Path.Combine(root,"codex"), claude=Path.Combine(root,"claude");
            Directory.CreateDirectory(Path.Combine(codex,"sessions")); Directory.CreateDirectory(claude);
            string log=Path.Combine(codex,"sessions","rollout.jsonl");
            File.WriteAllText(log,"{\"type\":\"session_meta\",\"payload\":{\"id\":\"fixture\",\"cwd\":\"C:/test\"}}\n"+Event("task_started")+"\n");
            var m=new Monitor(codex,claude); var s=m.Scan(DateTime.UtcNow);
            Check(s.Count==1 && s[0].State==Phase.Unknown,"Old running log is shown as unconfirmed");
            File.AppendAllText(log,Event("task_complete")+"\n"); s=m.Scan(DateTime.UtcNow);
            Check(s.Count==1 && s[0].State==Phase.Idle,"File growth invalidates cache and old completion becomes idle");
            Check(!s[0].LiveProcess,"Codex log does not assert a live process");
            Check(new Monitor(Path.Combine(root,"missing-codex"),Path.Combine(root,"missing-claude")).Scan(DateTime.UtcNow).Count==0,"Missing providers are an empty state");
            Check(StudioWindow.LogicalWidthFor(4)==920,"Four desks keep the 0.1 width");
            Check(StudioWindow.SlotsForWidth(920,1f,12)==4,"Width 920 shows four desks");
            Check(StudioWindow.SlotsForWidth(1140,1f,12)==5,"One more desk width adds one seat");
            Check(StudioWindow.SlotsForWidth(1240,1f,12)==5 && StudioWindow.SlotsForWidth(1260,1f,12)==6,"Drag width snaps to the nearest desk");
            Check(StudioWindow.SlotsForWidth(736,0.8f,12)==4,"Compact size keeps the desk count");
            Check(StudioWindow.SlotsForWidth(300,1f,12)==3,"Never fewer than three desks");
            Check(StudioWindow.SlotsForWidth(5000,1f,6)==6,"Screen width caps the desk count");
            Check(StudioWindow.MaxSlotsFor(1920,1f)==8 && StudioWindow.MaxSlotsFor(1920,0.8f)==10,"Full HD fits eight desks, ten when compact");
            // 0.3.7: twelve desks was a fixed cap; now only the screen width limits a row. More sessions wrap onto rows.
            Check(StudioWindow.MaxSlotsFor(2560,0.8f)==14 && StudioWindow.MaxSlotsFor(3840,1f)==17,"A wide screen fits more than twelve desks in a row");
            Check(StudioWindow.LogicalHeightFor(1,false)==430 && StudioWindow.LogicalHeightFor(1,true)==355 && StudioWindow.LogicalHeightFor(2,false)==730
                && StudioWindow.LogicalHeightFor(3,true)==955,"One row keeps the 0.3.6 height and each more row adds 300");
            Check(StudioWindow.RowsFor(14,12,2)==2 && StudioWindow.RowsFor(12,12,2)==1 && StudioWindow.RowsFor(0,12,2)==1
                && StudioWindow.RowsFor(40,12,3)==3 && StudioWindow.RowsFor(14,12,1)==1,"Rows follow the sessions, up to the most rows");
            Check(StudioWindow.RowsForHeight(730,1f,false,6)==2 && StudioWindow.RowsForHeight(524,0.8f,true,6)==2 && StudioWindow.RowsForHeight(900,1f,false,6)==3
                && StudioWindow.RowsForHeight(2000,1f,false,2)==2 && StudioWindow.RowsForHeight(300,1f,false,6)==1,"Dragged height snaps to whole rows");
            Check(StudioWindow.MaxRowsFor(1392,0.8f,true)==5 && StudioWindow.MaxRowsFor(1032,1f,false)==3 && StudioWindow.MaxRowsFor(400,1f,false)==1,"The screen height limits the rows");
            Check(StudioWindow.Facing(0,2,12)==1 && StudioWindow.Facing(2,0,12)==-1 && StudioWindow.Facing(14,1,12)==-1 && StudioWindow.Facing(1,14,12)==1
                && StudioWindow.Facing(13,1,12)==-1 && StudioWindow.Facing(1,13,12)==1,"Partners turn toward each other by column, also across rows");
            // 0.3.7: the two clear buttons ("목록에서 지우기" · "세션까지 닫기") take finished Codex sessions that wait.
            Func<string,Phase,Session> mk=(p,st)=>new Session { Id="01a29771-0bff-7163-98ac-104dfee9e13c",Provider=p,State=st };
            Check(StudioWindow.IsClearable(mk("Codex",Phase.Idle)) && !StudioWindow.IsClearable(mk("Codex",Phase.Done)) && !StudioWindow.IsClearable(mk("Codex",Phase.Working))
                && !StudioWindow.IsClearable(mk("Codex",Phase.Interrupted)) && !StudioWindow.IsClearable(mk("Codex",Phase.NeedsInput)) && !StudioWindow.IsClearable(mk("Claude",Phase.Idle)),
                "Only finished Codex sessions that wait can be cleared");
            var clearedAt=new DateTime(2026,12,21,7,0,0,DateTimeKind.Utc);
            var same=mk("Codex",Phase.Idle); same.Updated=clearedAt; var newer=mk("Codex",Phase.Idle); newer.Updated=clearedAt.AddSeconds(1);
            var clearedList=new Dictionary<string,DateTime> { { same.Key,clearedAt } };
            Check(StudioWindow.StaysCleared(same,clearedList) && !StudioWindow.StaysCleared(newer,clearedList) && !StudioWindow.StaysCleared(mk("Claude",Phase.Idle),clearedList),
                "A cleared session stays off the list until it updates again");
            string[] savedList=Settings.FormatCleared(new Dictionary<string,DateTime> { { "Codex:a",clearedAt },{ "Codex:old",clearedAt.AddDays(-4) } },clearedAt.AddHours(1));
            var readBack=Settings.ParseCleared(savedList.Concat(new[] { "broken","x\tnot-a-number",null }).ToArray());
            Check(savedList.Length==1 && readBack.Count==1 && readBack["Codex:a"]==clearedAt,"The cleared list is saved, old entries drop out and broken lines are skipped");
            string cmdExe=Path.Combine(Environment.SystemDirectory,"cmd.exe");
            Check(!Navigator.ArchiveCodex(Path.Combine(root,"missing","codex.cmd"),"01a29771-0bff-7163-98ac-104dfee9e13c") && !Navigator.ArchiveCodex(cmdExe,"../x")
                && !Navigator.ArchiveCodex(cmdExe,null) && !Navigator.ArchiveCodex("","01a29771-0bff-7163-98ac-104dfee9e13c"),"Archiving needs the codex command and a plain thread id");
            Check(Navigator.CodexLink("01a167b3-54d2-73a3-ba52-7518af49ac6a")=="codex://threads/01a167b3-54d2-73a3-ba52-7518af49ac6a","Codex thread opens by deep link");
            Check(Navigator.CodexLink("fixture")=="" && Navigator.CodexLink("../01a167b3")=="" && Navigator.CodexLink(null)=="","Malformed Codex ids never become links");
            string registryDir=Path.Combine(claude,"sessions"); Directory.CreateDirectory(registryDir);
            using(var me=System.Diagnostics.Process.GetCurrentProcess()) {
                File.WriteAllText(Path.Combine(registryDir,me.Id+".json"),"{\"pid\":"+me.Id+",\"sessionId\":\"fixture-claude\",\"cwd\":\"C:\\\\work\\\\demo\",\"procStart\":\""+me.StartTime.ToUniversalTime().ToFileTimeUtc()+"\",\"name\":\"테스트 이름\",\"entrypoint\":\"cli\",\"status\":\"idle\"}",new UTF8Encoding(false));
                var found=new Monitor(codex,claude).Scan(DateTime.UtcNow).FirstOrDefault(x=>x.Provider=="Claude");
                Check(found!=null && found.Pid==me.Id && found.Name=="테스트 이름" && found.Entrypoint=="cli" && found.LiveProcess,"Claude registry fields reach the session");
                Check(found!=null && found.Title=="테스트 이름","Registry name titles a session whose log has no title yet");
                // 0.3.2: an open permission prompt or question is written as status "waiting" with a reason.
                Func<string,Session> waiting=reason=>{
                    File.WriteAllText(Path.Combine(registryDir,me.Id+".json"),"{\"pid\":"+me.Id+",\"sessionId\":\"fixture-claude\",\"cwd\":\"C:\\\\work\\\\demo\",\"procStart\":\""+me.StartTime.ToUniversalTime().ToFileTimeUtc()+"\",\"status\":\"waiting\""+(reason==null?"":",\"waitingFor\":\""+reason+"\"")+"}",new UTF8Encoding(false));
                    return new Monitor(codex,claude).Scan(DateTime.UtcNow).FirstOrDefault(x=>x.Provider=="Claude");
                };
                var asked=waiting("permission prompt");
                Check(asked!=null && asked.State==Phase.Approval && asked.Evidence==L10n.T("ev.claude_permission"),"Claude permission prompt becomes the permission request state");
                var question=waiting("input needed");
                Check(question!=null && question.State==Phase.NeedsInput && question.Evidence==L10n.T("ev.claude_input"),"Claude question waits for input, not permission");
                var other=waiting("something new");
                Check(other!=null && other.State==Phase.NeedsInput && other.Evidence.Contains("something new"),"An unknown waiting reason still asks for the user and shows the reason");
                var bare=waiting(null);
                Check(bare!=null && bare.State==Phase.NeedsInput,"Waiting without a reason asks for the user");
                Check(Monitor.Rank(Phase.Approval)<Monitor.Rank(Phase.Working),"Permission requests come first on the desks");
                // 0.3.3: spare background processes, a terminal session parked into a background job (Claude Code 2.1.352 records).
                File.Delete(Path.Combine(registryDir,me.Id+".json"));
                string procStart=me.StartTime.ToUniversalTime().ToFileTimeUtc().ToString();
                Func<string,string,string> entry=(file,body)=>{
                    string p=Path.Combine(registryDir,file+".json");
                    File.WriteAllText(p,"{\"pid\":"+me.Id+",\"procStart\":\""+procStart+"\",\"cwd\":\"C:\\\\work\\\\demo\",\"entrypoint\":\"cli\","+body+"}",new UTF8Encoding(false));
                    return p;
                };
                Func<List<Session>> desks=()=>new Monitor(codex,claude).Scan(DateTime.UtcNow).Where(x=>x.Provider=="Claude").ToList();
                string spare=entry("spare","\"sessionId\":\"06110dc7-0000-4000-8000-000000000000\",\"kind\":\"bg\",\"name\":\"06110dc7\",\"jobId\":\"06110dc7\",\"spare\":true,\"unwatched\":true,\"status\":\"idle\"");
                Check(desks().Count==0,"A spare background process is not a session");
                string hostBody="\"sessionId\":\"a4b04547-0000-4000-8000-000000000000\",\"kind\":\"interactive\",\"name\":\"회의록 정리\",\"status\":\"idle\",\"statusUpdatedAt\":1797567210169,\"parkedJobId\":\"f7a4a1cd\"";
                string host=entry("host",hostBody);
                string job=entry("job","\"sessionId\":\"f7a4a1cd-0000-4000-8000-000000000000\",\"kind\":\"bg\",\"name\":\"회의록 정리\",\"jobId\":\"f7a4a1cd\",\"status\":\"busy\",\"statusUpdatedAt\":1797567880824");
                var merged=desks();
                Check(merged.Count==1 && merged[0].Id.StartsWith("a4b04547") && merged[0].State==Phase.Working && merged[0].Title=="회의록 정리","A terminal session parked into a background job is one desk with the job's state");
                // 0.3.4: the merged desk still jumps to the terminal; only a job left without its terminal opens with claude attach.
                Check(merged.Count==1 && !Navigator.IsDetachedJob(merged[0]) && Navigator.Hint(merged[0])==L10n.T("nav.hint.claude"),"A merged desk keeps jumping to its terminal");
                File.Delete(host);
                var alone=desks();
                Check(alone.Count==1 && alone[0].Id.StartsWith("f7a4a1cd") && alone[0].State==Phase.Working,"A background job whose terminal closed keeps its own desk");
                Check(alone.Count==1 && alone[0].Background && alone[0].Job=="f7a4a1cd" && Navigator.IsDetachedJob(alone[0]) && Navigator.Hint(alone[0])==L10n.T("nav.hint.claude_bg"),"A background job without its terminal is opened in a terminal, not searched for a window");
                // 0.3.4: "unwatched" (Claude Code 2.1.353) is written while no `claude attach` terminal shows the job.
                Func<string,string,List<Session>> jobAs=(status,extra)=>{
                    entry("job","\"sessionId\":\"f7a4a1cd-0000-4000-8000-000000000000\",\"kind\":\"bg\",\"name\":\"회의록 정리\",\"jobId\":\"f7a4a1cd\",\"status\":\""+status+"\""+extra);
                    return desks();
                };
                Check(jobAs("idle",",\"unwatched\":true").Count==0,"An idle background session nobody is attached to leaves its desk");
                Check(jobAs("busy",",\"unwatched\":true").Count==1 && jobAs("waiting",",\"waitingFor\":\"permission prompt\",\"unwatched\":true").Count==1,"A background session nobody is attached to sits down again when it works or asks");
                Check(jobAs("idle","").Count==1,"An idle background session shown in an attached terminal keeps its desk");
                // 0.3.5: status "shell" = the reply ended while a command started in the background still runs (busy -> shell -> busy -> idle).
                var shellJob=jobAs("shell",",\"unwatched\":true");
                Check(shellJob.Count==1 && shellJob[0].State==Phase.Working && shellJob[0].Evidence==L10n.T("ev.claude_shell"),"A background session waiting on its own background command is at work, even when nobody watches it");
                string shellHost=entry("shellhost","\"sessionId\":\"5e110000-0000-4000-8000-000000000000\",\"kind\":\"interactive\",\"name\":\"셸 대기\",\"status\":\"shell\"");
                var withShell=desks().FirstOrDefault(x=>x.Id.StartsWith("5e110000"));
                Check(withShell!=null && withShell.State==Phase.Working && withShell.Evidence==L10n.T("ev.claude_shell"),"A terminal session waiting on its background command is at work, not unknown");
                File.Delete(shellHost);
                string jobLogDir=Path.Combine(claude,"projects","fixture-project"); Directory.CreateDirectory(jobLogDir);
                string jobLog=Path.Combine(jobLogDir,"f7a4a1cd-0000-4000-8000-000000000000.jsonl");
                File.WriteAllText(jobLog,"{\"type\":\"assistant\",\"timestamp\":\""+DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ",System.Globalization.CultureInfo.InvariantCulture)+"\",\"message\":{\"stop_reason\":\"end_turn\"}}\n",new UTF8Encoding(false));
                var justDone=jobAs("idle",",\"unwatched\":true");
                Check(justDone.Count==1 && justDone[0].State==Phase.Done,"A background session nobody is attached to raises its hand for a while after it finishes");
                File.Delete(jobLog);
                entry("job","\"sessionId\":\"f7a4a1cd-0000-4000-8000-000000000000\",\"kind\":\"bg\",\"name\":\"f7a4a1cd\",\"jobId\":\"f7a4a1cd\",\"status\":\"busy\"");
                alone=desks();
                Check(alone.Count==1 && alone[0].Title=="demo","A bare job id is not used as a title");
                File.Delete(job); entry("host",hostBody);
                var back=desks();
                Check(back.Count==1 && back[0].Id.StartsWith("a4b04547") && back[0].State==Phase.Idle,"After the background job ends the terminal session shows its own state");
                // 0.3.6: two live sessions that messaged each other in the last two minutes talk on their desks.
                string ga=entry("talk-a",@"""sessionId"":""11110000-0000-4000-8000-000000000000"",""kind"":""interactive"",""name"":""세션 가"",""status"":""busy"",""messagingSocketPath"":""\\\\.\\pipe\\LOCAL\\cc-msg-aaa""");
                string gb=entry("talk-b",@"""sessionId"":""22220000-0000-4000-8000-000000000000"",""kind"":""interactive"",""name"":""세션 나"",""status"":""idle"",""messagingSocketPath"":""\\\\.\\pipe\\LOCAL\\cc-msg-bbb""");
                string talkDir=Path.Combine(claude,"projects","fixture-talk"); Directory.CreateDirectory(talkDir);
                string logA=Path.Combine(talkDir,"11110000-0000-4000-8000-000000000000.jsonl"), logB=Path.Combine(talkDir,"22220000-0000-4000-8000-000000000000.jsonl");
                Func<DateTime,string> stamp=t=>t.ToString("yyyy-MM-ddTHH:mm:ss.fffZ",System.Globalization.CultureInfo.InvariantCulture);
                Func<DateTime,string,string> sent=(t,to)=>@"{""type"":""assistant"",""timestamp"":"""+stamp(t)+@""",""message"":{""stop_reason"":""tool_use"",""content"":[{""type"":""tool_use"",""name"":""SendMessage"",""input"":{""to"":"""+to+@""",""message"":""m""}}]}}"+"\n";
                Func<string,Session> desk=id=>desks().FirstOrDefault(x=>x.Id.StartsWith(id));
                File.WriteAllText(logA,sent(DateTime.UtcNow,"세션 나"),new UTF8Encoding(false));
                Session da=desk("11110000"), db=desk("22220000");
                Check(da!=null && db!=null && da.Partner==db.Key && db.Partner==da.Key,"A message to another session's name pairs both desks");
                File.WriteAllText(logA,sent(DateTime.UtcNow.AddMinutes(-10),"세션 나"),new UTF8Encoding(false));
                Check(desk("11110000").Partner=="" && desk("22220000").Partner=="","A message older than two minutes no longer pairs the desks");
                File.WriteAllText(logA,sent(DateTime.UtcNow,"a1b2c3d4e5f6a7b8c"),new UTF8Encoding(false));
                Check(desk("11110000").Partner=="","A message to a subagent pairs nothing");
                File.WriteAllText(logA,sent(DateTime.UtcNow.AddMinutes(-10),"세션 나"),new UTF8Encoding(false));
                File.WriteAllText(logB,@"{""type"":""user"",""timestamp"":"""+stamp(DateTime.UtcNow)+@""",""message"":{""role"":""user"",""content"":""Another Claude session sent a message: <cross-session-message from=\""uds:\\\\.\\pipe\\LOCAL\\cc-msg-aaa\"" from-name=\""옛 이름\"" from-mode=\""bypass\"">m</cross-session-message>""}}"+"\n",new UTF8Encoding(false));
                da=desk("11110000"); db=desk("22220000");
                Check(da!=null && db!=null && db.Partner==da.Key && da.Partner==db.Key,"A received message pairs the desks by the sender's address even when its name changed");
                // A new session starts with a generated name and is renamed after its title; a message sent to the old name still counts.
                File.Delete(logB);
                var watcher=new Monitor(codex,claude);
                entry("talk-b",@"""sessionId"":""22220000-0000-4000-8000-000000000000"",""kind"":""interactive"",""name"":""desk-pc-fizzy-kernighan"",""nameSource"":""derived"",""status"":""idle"",""bridgeSessionId"":""session_01TestBridge"",""messagingSocketPath"":""\\\\.\\pipe\\LOCAL\\cc-msg-bbb""");
                watcher.Scan(DateTime.UtcNow);
                entry("talk-b",@"""sessionId"":""22220000-0000-4000-8000-000000000000"",""kind"":""interactive"",""name"":""시험 답장 세션"",""nameSource"":""auto"",""status"":""idle"",""bridgeSessionId"":""session_01TestBridge"",""messagingSocketPath"":""\\\\.\\pipe\\LOCAL\\cc-msg-bbb""");
                File.WriteAllText(logA,sent(DateTime.UtcNow,"desk-pc-fizzy-kernighan"),new UTF8Encoding(false));
                var renamed=watcher.Scan(DateTime.UtcNow);
                Session ra=renamed.FirstOrDefault(x=>x.Id.StartsWith("11110000")), rb=renamed.FirstOrDefault(x=>x.Id.StartsWith("22220000"));
                Check(ra!=null && rb!=null && ra.Partner==rb.Key && rb.Partner==ra.Key,"A message to the name a session had before it was renamed still pairs the desks");
                File.WriteAllText(logA,sent(DateTime.UtcNow,"22220000-0000-4000-8000-000000000000"),new UTF8Encoding(false));
                bool byId=desk("11110000").Partner==desk("22220000").Key;
                File.WriteAllText(logA,sent(DateTime.UtcNow,"session_01TestBridge"),new UTF8Encoding(false));
                Check(byId && desk("11110000").Partner==desk("22220000").Key,"A message to the session id or the remote id pairs the desks too");
                foreach(string f in new[] { ga,gb,logA,logB }) File.Delete(f);
                // 0.3.6: a Claude session that just started Codex runs talks with each run while it works.
                string bossReg=entry("boss",@"""sessionId"":""33330000-0000-4000-8000-000000000000"",""kind"":""interactive"",""name"":""하청 주는 세션"",""status"":""busy""");
                string bossLog=Path.Combine(talkDir,"33330000-0000-4000-8000-000000000000.jsonl");
                Func<DateTime,string,string> shell=(t,command)=>@"{""type"":""assistant"",""timestamp"":"""+stamp(t)+@""",""message"":{""stop_reason"":""tool_use"",""content"":[{""type"":""tool_use"",""name"":""Bash"",""input"":{""command"":"""+command+@"""}}]}}"+"\n";
                string runDir=Path.Combine(codex,"sessions","2026","12","21"); Directory.CreateDirectory(runDir);
                Func<string,DateTime,string,string> codexRun=(id,started,source)=>{
                    string p=Path.Combine(runDir,"rollout-"+id+".jsonl");
                    File.WriteAllText(p,"{\"timestamp\":\""+stamp(started)+"\",\"type\":\"session_meta\",\"payload\":{\"id\":\""+id+"\",\"timestamp\":\""+stamp(started)+"\",\"cwd\":\"C:/work/"+id+"\",\"source\":\""+source+"\"}}\n"
                        +"{\"timestamp\":\""+stamp(started.AddSeconds(5))+"\",\"type\":\"event_msg\",\"payload\":{\"type\":\"task_started\"}}\n",new UTF8Encoding(false));
                    return p;
                };
                File.WriteAllText(bossLog,shell(DateTime.UtcNow.AddMinutes(-3),"python workspace/scripts/codex_illust_batch.py --root work talk_1 talk_2"),new UTF8Encoding(false));
                string run1=codexRun("run-one",DateTime.UtcNow.AddMinutes(-2),"exec"), run2=codexRun("run-two",DateTime.UtcNow.AddMinutes(-2),"exec"), app=codexRun("app-thread",DateTime.UtcNow.AddMinutes(-2),"vscode");
                Func<string,Session> any=id=>new Monitor(codex,claude).Scan(DateTime.UtcNow).FirstOrDefault(x=>x.Id.StartsWith(id));
                var all=new Monitor(codex,claude).Scan(DateTime.UtcNow);
                Session boss=all.FirstOrDefault(x=>x.Id.StartsWith("33330000")), r1=all.FirstOrDefault(x=>x.Id=="run-one"), r2=all.FirstOrDefault(x=>x.Id=="run-two"), thread=all.FirstOrDefault(x=>x.Id=="app-thread");
                Check(boss!=null && r1!=null && r2!=null && boss.Partners.Contains(r1.Key) && boss.Partners.Contains(r2.Key) && r1.Partner==boss.Key && r2.Partner==boss.Key,"A Claude session that started Codex runs is joined to each run");
                Check(thread!=null && thread.Partner=="" && !boss.Partners.Contains(thread.Key),"A Codex app thread is not anyone's subcontract");
                File.WriteAllText(bossLog,shell(DateTime.UtcNow,"python workspace/scripts/codex_illust_batch.py --root work talk_3"),new UTF8Encoding(false));
                Check(any("run-one").Partner=="","A run that started before the command is not its subcontract");
                foreach(string f in new[] { bossReg,bossLog,run1,run2,app }) File.Delete(f);
                foreach(string f in new[] { spare,host,job }) File.Delete(f);
            }
            Check(Navigator.Open(new Session { Provider="Claude",Demo=true })=="","Preview sessions never navigate");
            Check(Navigator.Open(new Session { Provider="Claude",Pid=0 }).Length>0,"Missing Claude pid gives a message instead of a jump");
            // 0.3.4: command lines measured with Claude Code 2.1.353 (attach client, the job's pseudo console host).
            Check(Navigator.IsAttachCommand("\"C:\\Users\\x\\.local\\bin\\claude.exe\" attach f7a4a1cd","f7a4a1cd","")
                && Navigator.IsAttachCommand("C:\\Users\\x\\.local\\bin\\claude.exe attach F7A4A1CD ","f7a4a1cd","")
                && Navigator.IsAttachCommand("claude attach \"회의록 정리\"","f7a4a1cd","회의록 정리"),"A terminal attached to the job is recognised by its command line");
            Check(!Navigator.IsAttachCommand("C:\\x\\claude.exe --bg-pty-host \\\\.\\pipe\\cc-daemon-1-pty-f7a4a1cd 97 28 -- C:\\x\\claude.exe --session-id f7a4a1cd-1 --fork-session","f7a4a1cd","")
                && !Navigator.IsAttachCommand("claude.exe attach f7a4a1cd0","f7a4a1cd","") && !Navigator.IsAttachCommand("claude.exe attach other","f7a4a1cd","회의록")
                && !Navigator.IsAttachCommand(null,"f7a4a1cd","") && !Navigator.IsAttachCommand("claude.exe attach f7a4a1cd",null,""),"Other Claude processes and other jobs are not taken for the attached terminal");
            Check(!Navigator.IsDetachedJob(new Session { Provider="Claude",Background=true,Job="f7a4 & calc" }) && !Navigator.IsDetachedJob(new Session { Provider="Claude",Background=true,Job="\"x\"" })
                && !Navigator.IsDetachedJob(new Session { Provider="Claude",Background=true,Job="" }) && !Navigator.IsDetachedJob(new Session { Provider="Claude",Background=false,Job="f7a4a1cd" })
                && !Navigator.IsDetachedJob(new Session { Provider="Codex",Background=true,Job="f7a4a1cd" }),"Only a plain job id of a Claude background session becomes a command argument");
            Check(Navigator.TabTitle(new Session { Title="회의록 정리",Job="f7a4a1cd" })=="회의록 정리 · f7a4a1cd" && Navigator.TabTitle(new Session { Title="",Job="f7a4a1cd" })=="f7a4a1cd"
                && Navigator.TabTitle(new Session { Title="둘\n줄",Job="f7a4a1cd" })=="둘 줄 · f7a4a1cd","The terminal tab opened for a background session carries its job id");
            var rng=new Random(7);
            Check(StudioWindow.PickCharacter(rng,12,new HashSet<int>(Enumerable.Range(0,11)))==11,"A new session takes the only free character");
            int anyFace=StudioWindow.PickCharacter(rng,12,new HashSet<int>(Enumerable.Range(0,12)));
            Check(anyFace>=0 && anyFace<12,"When every character is on screen the pick is still a valid character");
            var taken=new HashSet<int>(); for(int i=0;i<12;i++) taken.Add(StudioWindow.PickCharacter(rng,12,taken));
            Check(taken.Count==12,"Twelve sessions get twelve different characters");
            var reached=new HashSet<int>(); for(int i=0;i<600;i++) reached.Add(StudioWindow.PickCharacter(rng,12,new HashSet<int>()));
            Check(reached.Count==12,"Random choice reaches every character");
            var firsts=new HashSet<int>(); for(int i=0;i<40;i++) firsts.Add(StudioWindow.PickCharacter(new Random(1000+i),12,new HashSet<int>()));
            Check(firsts.Count>=6,"Different runs start with different characters");
            Check(StudioWindow.RowFor(Phase.Approval,0,0,true)==3 && StudioWindow.RowFor(Phase.Approval,6,0,true)==4 && StudioWindow.RowFor(Phase.Approval,12,0,true)==3,"Permission request swaps its two frames");
            Check(StudioWindow.RowFor(Phase.Approval,6,0,false)==3 && StudioWindow.RowFor(Phase.Approval,7,0,false)==3,"Permission request holds still when Windows animations are off");
            Check(StudioWindow.RowFor(Phase.Approval,0,0,true)!=StudioWindow.RowFor(Phase.Approval,0,1,true),"Neighbouring permission requests do not wave in lockstep");
            Check(StudioWindow.RowFor(Phase.Working,6,0,true)==0 && StudioWindow.RowFor(Phase.Done,6,0,true)==1 && StudioWindow.RowFor(Phase.NeedsInput,6,0,true)==1 && StudioWindow.RowFor(Phase.Idle,6,0,true)==2 && StudioWindow.RowFor(Phase.Unknown,6,0,true)==0,"Other states keep their 0.3 poses");
            // 0.3.6: chatting turns toward the partner's side; a permission prompt or a question still shows its own pose.
            Check(StudioWindow.PoseRow(Phase.Working,0,0,true,-1)==StudioWindow.RowTalkLeft && StudioWindow.PoseRow(Phase.Done,0,0,true,1)==StudioWindow.RowTalkRight
                && StudioWindow.PoseRow(Phase.Idle,0,0,true,1)==StudioWindow.RowTalkRight,"A desk talking to its left or right neighbour turns that way");
            Check(StudioWindow.PoseRow(Phase.Approval,0,0,true,1)==StudioWindow.RowFor(Phase.Approval,0,0,true) && StudioWindow.PoseRow(Phase.NeedsInput,0,0,true,-1)==StudioWindow.RowHand
                && StudioWindow.PoseRow(Phase.Working,0,0,true,0)==StudioWindow.RowWork,"Waiting for the user wins over chatting, and no partner keeps the usual pose");
            var row3=new List<Session> { new Session { Id="x",Provider="Claude",Partner="Claude:z" }, new Session { Id="y",Provider="Claude" }, new Session { Id="z",Provider="Claude",Partner="Claude:x" } };
            var pairs=StudioWindow.TalkPairs(row3);
            Check(pairs.Count==1 && pairs[0].Key==0 && pairs[0].Value==2 && StudioWindow.TalkPairs(new List<Session> { new Session { Id="x",Provider="Claude",Partner="Claude:gone" } }).Count==0,"Desks on the same page are joined once; a partner on another page is not");
            System.Drawing.RectangleF leftBubble=StudioWindow.ChatBubbleRect(240,-1), rightBubble=StudioWindow.ChatBubbleRect(240,1);
            Check(leftBubble.Right<240+110 && rightBubble.Left>240+110 && leftBubble.Left>=240 && rightBubble.Right<=240+StudioWindow.SlotWidth,"The speech bubble sits on the partner's side, inside its own desk");
            var demoPair=Monitor.DemoSessions();
            Check(demoPair[4].Partner==demoPair[5].Key && demoPair[5].Partner==demoPair[4].Key,"The motion preview shows desks 5 and 6 chatting");
            using(var sheetStream=typeof(Tests).Assembly.GetManifestResourceStream("DeskMates.assets.characters.png"))
            using(var sheet=sheetStream==null?null:System.Drawing.Image.FromStream(sheetStream)) {
                bool square=sheet!=null && sheet.Height%StudioWindow.AtlasRows==0 && sheet.Width%(sheet.Height/StudioWindow.AtlasRows)==0;
                // 0.3.7: eight more characters (all girls), 12 -> 20
                Check(square && StudioWindow.CharacterCount(sheet.Width,sheet.Height)==20,"Embedded sheet has 20 characters in seven rows of square cells"+(sheet==null?" (missing)":" ("+sheet.Width+"x"+sheet.Height+")"));
            }
            Check(L10n.Table.Count>=100,"Translation table loads from the embedded file");
            var missingText=L10n.Table.Where(kv=>L10n.Languages.Any(l=>!kv.Value.ContainsKey(l) || String.IsNullOrEmpty(kv.Value[l]))).Select(kv=>kv.Key).ToList();
            Check(missingText.Count==0,"Every text exists in all seven languages"+(missingText.Count>0?" (missing: "+String.Join(", ",missingText.Take(5))+")":""));
            var holeMismatch=L10n.Table.Where(kv=>kv.Value.ContainsKey("ko") && L10n.Languages.Any(l=>kv.Value.ContainsKey(l) && Holes(kv.Value[l])!=Holes(kv.Value["ko"]))).Select(kv=>kv.Key).ToList();
            Check(holeMismatch.Count==0,"Placeholders match the Korean text in every language"+(holeMismatch.Count>0?" ("+String.Join(", ",holeMismatch.Take(5))+")":""));
            Check(L10n.Normalize("ko-KR")=="ko" && L10n.Normalize("ja-JP")=="ja" && L10n.Normalize("th-TH")=="th" && L10n.Normalize("id-ID")=="id" && L10n.Normalize("en-US")=="en" && L10n.Normalize("en-GB")=="en","Windows display languages map to the app languages");
            Check(L10n.Normalize("zh-CN")=="zh-Hans" && L10n.Normalize("zh-SG")=="zh-Hans" && L10n.Normalize("zh-Hans")=="zh-Hans" && L10n.Normalize("zh-TW")=="zh-Hant" && L10n.Normalize("zh-HK")=="zh-Hant" && L10n.Normalize("zh-Hant-TW")=="zh-Hant","Chinese picks simplified or traditional by region");
            Check(L10n.Normalize("fr-FR")=="en" && L10n.Normalize("")=="en" && L10n.Normalize(null)=="en","Other languages fall back to English");
            L10n.Set("en"); bool enOk=L10n.T("phase.done")=="Done" && L10n.F("ui.count.recent",3)=="Recent sessions: 3";
            L10n.Set("th"); bool thOk=L10n.T("setup.install")=="ติดตั้ง";
            L10n.Set("zh-Hant"); bool hantOk=L10n.T("ui.size.small")=="縮小";
            L10n.Set("xx"); bool unknownOk=L10n.Lang=="en";
            L10n.Set("ko");
            Check(enOk && thOk && hantOk && unknownOk,"Switching language changes the text, unknown codes become English");
            Check(L10n.T("no.such.key")=="no.such.key","A missing text shows its key instead of crashing");
            Check(L10n.AllOf("app.window_title").Count()>=2 && L10n.AllOf("setup.link_name").Contains("작은 작업실") && L10n.AllOf("setup.link_name").Contains("DeskMates"),"Window titles and shortcut names of every language can be found again");
            Check(L10n.Languages.All(l=>L10n.NameOf(l)!=l),"Every language shows its own name in the menu");
            results.Add("TOTAL "+(results.Count-failed)+" passed, "+failed+" failed");
            File.WriteAllLines(report,results,Encoding.UTF8); return failed==0?0:1;
        }
    }
}
