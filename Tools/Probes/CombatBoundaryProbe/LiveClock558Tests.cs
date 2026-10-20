using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class LiveClock558Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool yes,string name){checks++;if(!yes)throw new InvalidOperationException("LiveClock558: "+name);}
        var calls=new List<string>();var sampleCalls=0;var now=1000u;
        var recorded=WorkspaceHostClockJournal.Record(0,77,()=>{sampleCalls++;return now;},ms=>calls.Add("short:"+ms),()=>true,ms=>calls.Add("tail:"+ms),ms=>calls.Add("modal:"+ms),ms=>calls.Add("manager:"+ms));
        var bound=recorded.Clock.Bind(()=>0);
        var ops=new[]{(Sys4ClockOperation.ShortSleep,0),(Sys4ClockOperation.ShortSleep,9),(Sys4ClockOperation.CompletionTail,2),(Sys4ClockOperation.ModalSleep,0),(Sys4ClockOperation.TimedBranchSleep,0),(Sys4ClockOperation.TimedBranchSleep,9),(Sys4ClockOperation.TimedBranchSleep,16),(Sys4ClockOperation.TimedBranchSleep,49)};
        foreach(var (op,ms) in ops)bound.Sleep(op,ms);
        Check(calls.SequenceEqual(new[]{"short:0","short:9","tail:2","modal:0","manager:0","manager:9","manager:16","manager:49"}),"same duration routed by purpose, including synchronous manager9 versus authored short9");
        Check(sampleCalls==1&&bound.Time==77,"sleep callbacks do not sample/advance clock");
        using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))recorded.Journal.Write(writer,0);
        bytes.Position=0;WorkspaceHostClockJournal fresh;using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))fresh=WorkspaceHostClockJournal.Read(reader,0);
        var replay=fresh.Replay();var replayBound=replay.Bind(()=>0);var before=calls.Count;
        foreach(var (op,ms) in ops)replayBound.Sleep(op,ms);replay.RequireConsumed(0);
        Check(calls.Count==before&&replayBound.Time==77,"binary replay consumes unchanged tags/durations without host calls");
        var resumeCalls=new List<string>();now=9000;
        var resumed=replay.Resume(0,()=>now,ms=>resumeCalls.Add("short:"+ms),()=>true,ms=>resumeCalls.Add("tail:"+ms),ms=>resumeCalls.Add("modal:"+ms),ms=>resumeCalls.Add("manager:"+ms));
        foreach(var (op,ms) in ops)resumed.Bind(()=>0).Sleep(op,ms);
        Check(resumeCalls.SequenceEqual(calls)&&resumed.Time==77,"resume keeps distinct callbacks and excludes paused time");
        var old=new List<uint>();var legacy=WorkspaceHostClockJournal.Record(0,0,()=>0u,old.Add);
        foreach(var (op,ms) in ops)legacy.Clock.Bind(()=>0).Sleep(op,ms);
        Check(old.SequenceEqual(ops.Select(x=>(uint)x.Item2)),"omitted callbacks preserve exact legacy duration-only fallback");
        var blocking=new List<int>();var host=new Sys4NativeTimingHost(blocking.Add);
        try
        {
            Check(host.Ready.Wait(3000),"real short-sleep worker becomes ready at loading boundary");
            var live=host.Record(0,1234);var liveBound=live.Clock.Bind(()=>0);
            liveBound.Sleep(Sys4ClockOperation.ModalSleep,0);liveBound.Sleep(Sys4ClockOperation.TimedBranchSleep,9);liveBound.Sleep(Sys4ClockOperation.TimedBranchSleep,16);liveBound.Sleep(Sys4ClockOperation.TimedBranchSleep,49);liveBound.Sleep(Sys4ClockOperation.CompletionTail,2);
            Check(blocking.SequenceEqual(new[]{0,9,16,49,2})&&host.ShortSleepCompleted(),"modal/manager/tail invoke synchronous callbacks and never occupy async worker");
            foreach(var duration in new[]{0,1})
            {
                liveBound.Sleep(Sys4ClockOperation.ShortSleep,duration);
                Check(SpinWait.SpinUntil(host.ShortSleepCompleted,3000)&&liveBound.ShortSleepCompleted(),"real authored worker request completes without synchronous callback");
            }
            Check(blocking.Count==5&&liveBound.Time==1234,"async worker separate; actual host samples only on explicit observation");
            var retired=host.RetireAsync();Check(retired.Wait(3000),"real worker joins owned retirement");
            foreach(Action operation in new Action[]{()=>host.SleepModal(0),()=>host.SleepTimedBranch(16),()=>host.Record(0,0)})
            {var rejected=false;try{operation();}catch(InvalidOperationException){rejected=true;}Check(rejected,"retired live host cannot sleep/create journal");}
        }
        finally{if(!host.RetireAsync().Wait(3000))throw new TimeoutException("LiveClock558 owned worker retirement timed out");}
        File.WriteAllText(Path.Combine(output,"live-clock558.json"),JsonSerializer.Serialize(new{status="PASS",checks,publicWinmmClockRead=true,actualShortSleepWorker=true,blockingSleepsInjected=true,scope="Purpose-specific short/modal/manager/tail dispatch; legacy fallback, binary replay/resume and real owned worker readiness/zero-and1ms request/retirement. Injected synchronous sleep callback; no native live cadence, performance, Unity or production bootstrap acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} live clock adapter checks");
    }
}
