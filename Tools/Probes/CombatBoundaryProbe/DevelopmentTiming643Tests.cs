using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class DevelopmentTiming643Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("DevelopmentTiming643: "+why);}
        void Reject(Action action,string why){var rejected=false;try{action();}catch(InvalidOperationException){rejected=true;}catch(ArgumentException){rejected=true;}Check(rejected,why);}
        foreach(var origin in new[]{0ul,(ulong)uint.MaxValue-8})
        {
            uint raw=uint.MaxValue-4;var sleeps=0;var complete=true;
            var policy=new Sys4CanonicalDevelopmentTiming(new(7,16,true,"synthetic development timing test"),()=>raw,_=>sleeps++,()=>complete,_=>sleeps++,_=>sleeps++,_=>sleeps++);
            var (journal,clock)=policy.Record(0,origin);var bound=clock.Bind(()=>0);var timer=new Sys4TimerState();timer.AdvanceHostTime(checked((uint)origin));timer.AttachNativeClock(bound);
            policy.BeginInitializationPass(false,false);timer.BeginNativeHostPass();Check(timer.VirtualTimeMilliseconds==origin+16,"one accelerated initialization pass");
            policy.BeginInitializationPass(true,false);policy.BeginInitializationPass(false,true);timer.BeginNativeHostPass();Check(timer.VirtualTimeMilliseconds==origin+16,"budget continuation and asynchronous host poll do not age clock");
            timer.RequestSleep(2);Check(!timer.NativeShortSleepPending&&sleeps==0,"accelerated short sleep completes without physical worker");
            Reject(()=>policy.CompleteInitialization(timer),"pending yield blocks live handoff");timer.TakeYieldRequest();timer.BeginNativeHostPass();Check(timer.VirtualTimeMilliseconds==origin+18,"short sleep interval accounted once");
            bound.Sleep(Sys4ClockOperation.ModalSleep,0);timer.BeginNativeHostPass();Check(timer.VirtualTimeMilliseconds==origin+18,"modal zero sleep preserves time");
            bound.Sleep(Sys4ClockOperation.CompletionTail,3);bound.Sleep(Sys4ClockOperation.TimedBranchSleep,4);timer.BeginNativeHostPass();Check(timer.VirtualTimeMilliseconds==origin+25&&sleeps==0,"tail and timed sleeps retain requested virtual durations");
            var other=new Sys4TimerState();var (_,otherClock)=WorkspaceHostClockJournal.Record(0,0,()=>0u,_=>{});other.AttachNativeClock(otherClock.Bind(()=>0));Reject(()=>policy.CompleteInitialization(other),"wrong idle timer cannot release initialization policy");
            var before=bound.Observe(Sys4ClockOperation.Manager);policy.CompleteInitialization(timer);var after=bound.Observe(Sys4ClockOperation.Manager);Check(before==after&&!policy.IsInitializing&&!policy.IsAccelerated,"continuous timestamp and same binding at live handoff");
            raw=unchecked(raw+7);timer.BeginNativeHostPass();Check(timer.VirtualTimeMilliseconds==origin+32,"live time advances across physical DWORD wrap");
            var retained=journal.Count;for(var n=0;n<4_000_010;n++)bound.Observe(Sys4ClockOperation.Manager);Check(journal.Count==retained,"persistent development play does not reach diagnostic observation cap");
            Reject(()=>journal.Replay(),"unrecorded live continuation cannot masquerade as replay");using(var memory=new MemoryStream())using(var writer=new BinaryWriter(memory)){Reject(()=>journal.Write(writer,0),"unrecorded live state cannot save");Check(memory.Length==0,"saving refusal precedes bytes");}
            complete=false;timer.RequestSleep(2);Check(timer.NativeShortSleepPending&&sleeps==1,"live short sleep delegates to normal host");complete=true;Check(timer.PollNativeShortSleep(),"live completion polls normal host");timer.TakeYieldRequest();
            Reject(()=>policy.BeginInitializationPass(false,false),"driver cannot advance after handoff");Reject(()=>policy.CompleteInitialization(timer),"handoff one-shot");
        }
        uint physical=100;var forwarded=new List<uint>();
        var reference=new Sys4CanonicalDevelopmentTiming(new(7,16,false,"canonical route comparison with real test clock"),()=>physical,forwarded.Add,()=>false,forwarded.Add,forwarded.Add,forwarded.Add);
        var (_,referenceClock)=reference.Record(0,0);var rb=referenceClock.Bind(()=>0);reference.BeginInitializationPass(false,false);Check(rb.Observe(Sys4ClockOperation.Manager)==0,"reference route does not synthesize pass time");physical+=20;Check(rb.Observe(Sys4ClockOperation.Manager)==20,"reference route uses live host delta");rb.Sleep(Sys4ClockOperation.ShortSleep,2);rb.Sleep(Sys4ClockOperation.CompletionTail,1);rb.Sleep(Sys4ClockOperation.ModalSleep,0);rb.Sleep(Sys4ClockOperation.TimedBranchSleep,3);Check(forwarded.SequenceEqual(new uint[]{2,1,0,3}),"reference forwards all authored sleep kinds");
        foreach(var accelerate in new[]{false,true})
        {
            uint now=100;var policy=new Sys4CanonicalDevelopmentTiming(new(0,16,accelerate,"Unrecorded development comparison",recordInitializationObservations:false),()=>now,_=>{},()=>true,_=>{},_=>{},_=>{});
            var (journal,clock)=policy.Record(0,0);var bound=clock.Bind(()=>0);var timer=new Sys4TimerState();timer.AttachNativeClock(bound);
            policy.BeginInitializationPass(false,false);timer.BeginNativeHostPass();var before=timer.VirtualTimeMilliseconds;
            for(var n=0;n<4_000_010;n++)bound.Observe(Sys4ClockOperation.Manager);
            Check(journal.Count==0,"unrecorded initialization has no diagnostic capacity limit");
            policy.CompleteInitialization(timer);Check(bound.Observe(Sys4ClockOperation.Manager)==before,"unrecorded initialization handoff preserves continuous clock");
            now+=7;timer.BeginNativeHostPass();Check(timer.VirtualTimeMilliseconds==before+7,"unrecorded initialization delegates normal live time");
            Reject(()=>journal.Replay(),"unrecorded development initialization cannot become replay");
            Reject(()=>policy.CompleteInitialization(timer),"unrecorded handoff remains one-shot");
        }
        Reject(()=>new Sys4CanonicalDevelopmentProfile(0,uint.MaxValue,true,"invalid"),"unsupported signed elapsed step rejected");
        File.WriteAllText(Path.Combine(output,"development-timing643.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Explicit canonical development clock, same recorded binding, synthetic/real continuity and wraps, sleep delegation, wrong/pending owner refusal, non-recording live lifetime and save/replay refusal. No legacy checkpoint, rendered FIELD, gameplay equivalence or native/C3 acceptance."}));
        Console.WriteLine($"PASS {checks} canonical development timing checks");
    }
}
