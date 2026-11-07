using System.Reflection;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class RawClockLifetime775Tests
{
    private sealed class Lease:IDisposable
    {
        private readonly IDisposable inner;private readonly Action beforeRelease;
        internal Lease(IDisposable inner,Action beforeRelease){this.inner=inner;this.beforeRelease=beforeRelease;}
        public void Dispose(){try{beforeRelease();}finally{inner.Dispose();}}
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("Raw lifetime775: "+why);}
        void Reject(Action action,string why)
        {bool rejected=false;try{action();}catch(Exception e)when(e is InvalidOperationException or ArgumentException or InvalidDataException){rejected=true;}Check(rejected,why);}
        var host=new Sys4NativeTimingHost();bool retired=false;int samples=0,leases=0,releases=0;uint tick=1999;
        WorkspaceHostClockJournal? journal=null;WorkspaceHostClockJournal.Clock? clock=null;
        int expectedCount=0;uint expectedRaw=tick;ulong expectedTime=0;bool fail=false;
        try
        {
            Check(host.Ready.Wait(TimeSpan.FromSeconds(10)),"owned host ready");
            Func<IDisposable> acquire=()=>
            {
                var held=host.AcquireRawObservation775();leases++;
                return new Lease(held,()=>
                {
                    releases++;
                    if(journal!=null&&clock!=null)
                    {
                        Check(journal.Count==expectedCount&&clock.NativeSample==expectedRaw&&clock.Time==expectedTime,"record and both clock mirrors published before host lease ends");
                        Reject(()=>host.RetireAsync(),"retirement cannot reenter before observation publication lease ends");
                    }
                });
            };
            var recorded=WorkspaceHostClockJournal.RecordRaw770(0,0,Sys4RawClockSource770.SyntheticTest,()=>
            {
                samples++;
                Reject(()=>{using var nested=host.AcquireRawObservation775();},"nested observation rejected");
                Reject(()=>host.RetireAsync(),"sample callback cannot retire host reentrantly");
                if(fail)throw new InvalidOperationException("Synthetic failed clock query");
                return tick;
            },_=>throw new InvalidOperationException("Unexpected sleep"),observationLease775:acquire);
            journal=recorded.Journal;clock=recorded.Clock;
            Check(leases==1&&releases==1&&samples==1&&journal.Count==0,"initial anchor and factory publication have one complete host lease");
            foreach(var operation in new[]{WorkspaceHostClockJournal.Purpose.DataInitialization770,WorkspaceHostClockJournal.Purpose.DataCompletion770,WorkspaceHostClockJournal.Purpose.DataSave770})
            {
                tick+=1001;expectedCount++;expectedRaw=tick;expectedTime=tick-1999u;
                Check(clock.ObserveRaw770(0,operation)==tick,"raw result unchanged under lease");
            }
            tick++;expectedCount++;expectedRaw=tick;expectedTime=tick-1999u;
            Check(clock.Observe(0,WorkspaceHostClockJournal.Purpose.Manager)==expectedTime,"normalized observation in raw profile shares full publication lease");
            int before=leases;Reject(()=>clock.ObserveRaw770(0,WorkspaceHostClockJournal.Purpose.Manager),"wrong purpose rejected");
            Reject(()=>clock.ObserveRaw770(-1,WorkspaceHostClockJournal.Purpose.DataSave770),"regressed input rejected");
            Check(leases==before,"preflight rejection does not acquire host lease");
            fail=true;Reject(()=>clock.ObserveRaw770(0,WorkspaceHostClockJournal.Purpose.DataSave770),"sample exception propagates");fail=false;
            Check(leases==releases&&journal.Count==expectedCount,"exception releases host lease without publishing row");
            using(var lease=host.AcquireRawObservation775())
            {
                Exception? wrong=null;Task.Run(()=>{try{lease.Dispose();}catch(Exception e){wrong=e;}}).GetAwaiter().GetResult();
                Check(wrong is InvalidOperationException,"lease rejects another thread without releasing owner lock");
                Reject(()=>host.RetireAsync(),"wrong-thread disposal did not remove active lease");
            }
            tick++;expectedCount++;expectedRaw=tick;expectedTime=tick-1999u;
            Check(clock.ObserveRaw770(0,WorkspaceHostClockJournal.Purpose.DataSave770)==tick,"sample after exception uses released host gate");
        }
        finally{retired=host.RetireAsync().Wait(TimeSpan.FromSeconds(10));Check(retired,"owned host retired");}
        int samplesBefore=samples;Reject(()=>clock!.ObserveRaw770(0,WorkspaceHostClockJournal.Purpose.DataSave770),"retired raw observation refused at lease admission");
        Reject(()=>clock!.Observe(0,WorkspaceHostClockJournal.Purpose.Manager),"retired normalized raw-profile sample refused");
        Check(samples==samplesBefore&&leases==releases,"retirement refusal queries nothing and leaks no lease");

        // Controlled overlap uses the same actual host gate. A nonblocking
        // Monitor check proves it is held by the sample thread; no sleep-based
        // scheduling assumption is needed to admit the retire attempt.
        var concurrentHost=new Sys4NativeTimingHost();using var entered=new ManualResetEventSlim();using var release=new ManualResetEventSlim();using var retireEntered=new ManualResetEventSlim();
        Task<uint>? observation=null;Task? retirement=null;bool overlap=false;
        try
        {
            Check(concurrentHost.Ready.Wait(TimeSpan.FromSeconds(10)),"second owned host ready");int count=0;
            var concurrent=WorkspaceHostClockJournal.RecordRaw770(0,0,Sys4RawClockSource770.SyntheticTest,()=>
            {
                if(++count>1){entered.Set();if(!release.Wait(TimeSpan.FromSeconds(10)))throw new TimeoutException("Fixture release deadline");}
                return (uint)(count*1000);
            },_=>{},observationLease775:concurrentHost.AcquireRawObservation775);
            observation=Task.Run(()=>concurrent.Clock.ObserveRaw770(0,WorkspaceHostClockJournal.Purpose.DataSave770));
            Check(entered.Wait(TimeSpan.FromSeconds(10)),"query reached controlled overlap boundary");
            var gate=typeof(Sys4NativeTimingHost).GetField("gate",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(concurrentHost)!;
            bool heldByObservation=!Monitor.TryEnter(gate);if(!heldByObservation)Monitor.Exit(gate);
            Check(heldByObservation,"actual retirement gate is held while sample is in flight");
            retirement=Task.Run(()=>{retireEntered.Set();return concurrentHost.RetireAsync();});
            Check(retireEntered.Wait(TimeSpan.FromSeconds(10)),"retirement attempt admitted while gate held");
            Check(!retirement.IsCompleted,"retirement cannot complete with outstanding observation lease");
            release.Set();Check(observation.Wait(TimeSpan.FromSeconds(10))&&observation.Result==2000,"observation finishes after release");
            Check(retirement.Wait(TimeSpan.FromSeconds(10)),"retirement finishes after observation publication");
            Check(concurrent.Journal.Count==1&&concurrent.Clock.NativeSample==2000&&concurrent.Clock.Time==1000,"retired host has fully published admitted observation");overlap=true;
        }
        finally
        {
            release.Set();if(observation!=null)observation.Wait(TimeSpan.FromSeconds(10));
            Check(concurrentHost.RetireAsync().Wait(TimeSpan.FromSeconds(10)),"overlap host retired during teardown");
        }
        File.WriteAllText(Path.Combine(output,"raw-clock-lifetime775.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_RAW_CLOCK_LIFETIME775",checks,retired,controlledOverlap=overlap,
            scope="Same host-gate lease encloses raw-profile anchor/query/journal/Clock.Time/NativeSample publication;actual owned host gate/worker retirement, controlled synthetic query overlap, reentry/cross-thread/failure/refusal. Synthetic callbacks stay SyntheticTest;actual WinMM factory covered separately by770 regressions. Not full VM/Data/TimerState publication,all journal producers,privatecandidate install/adoption,OS native timing parity,Unity/gameplay/save/performance acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS raw-clock-lifetime775 checks={checks} overlap={overlap}");
    }
}
