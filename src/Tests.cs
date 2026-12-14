using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace DeskMates {
    public static class Tests {
        static readonly List<string> results=new List<string>();
        static int failed;
        static void Check(bool condition,string name) { results.Add((condition?"PASS ":"FAIL ")+name); if(!condition) failed++; }
        static string Event(string type) { return "{\"timestamp\":\"2026-11-13T04:00:00Z\",\"type\":\"event_msg\",\"payload\":{\"type\":\""+type+"\"}}"; }
        static string Call(string type,string name,string id) { return "{\"timestamp\":\"2026-11-13T04:00:01Z\",\"type\":\"response_item\",\"payload\":{\"type\":\""+type+"\",\"name\":\""+name+"\",\"call_id\":\""+id+"\"}}"; }
        public static int Run(string report) {
            results.Clear(); failed=0;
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
            Check(Navigator.CodexLink("01a167b3-54d2-73a3-ba52-7518af49ac6a")=="codex://threads/01a167b3-54d2-73a3-ba52-7518af49ac6a","Codex thread opens by deep link");
            Check(Navigator.CodexLink("fixture")=="" && Navigator.CodexLink("../01a167b3")=="" && Navigator.CodexLink(null)=="","Malformed Codex ids never become links");
            string registryDir=Path.Combine(claude,"sessions"); Directory.CreateDirectory(registryDir);
            using(var me=System.Diagnostics.Process.GetCurrentProcess()) {
                File.WriteAllText(Path.Combine(registryDir,me.Id+".json"),"{\"pid\":"+me.Id+",\"sessionId\":\"fixture-claude\",\"cwd\":\"C:\\\\work\\\\demo\",\"procStart\":\""+me.StartTime.ToUniversalTime().ToFileTimeUtc()+"\",\"name\":\"테스트 이름\",\"entrypoint\":\"cli\",\"status\":\"idle\"}",new UTF8Encoding(false));
                var found=new Monitor(codex,claude).Scan(DateTime.UtcNow).FirstOrDefault(x=>x.Provider=="Claude");
                Check(found!=null && found.Pid==me.Id && found.Name=="테스트 이름" && found.Entrypoint=="cli" && found.LiveProcess,"Claude registry fields reach the session");
            }
            Check(Navigator.Open(new Session { Provider="Claude",Demo=true })=="","Preview sessions never navigate");
            Check(Navigator.Open(new Session { Provider="Claude",Pid=0 }).Length>0,"Missing Claude pid gives a message instead of a jump");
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
            results.Add("TOTAL "+(results.Count-failed)+" passed, "+failed+" failed");
            File.WriteAllLines(report,results,Encoding.UTF8); return failed==0?0:1;
        }
    }
}
