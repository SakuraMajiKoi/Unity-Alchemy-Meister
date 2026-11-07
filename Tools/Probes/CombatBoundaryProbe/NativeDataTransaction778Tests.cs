using System.Reflection;
using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeDataTransaction778Tests
{
    private sealed class Lease:IDisposable
    {
        private readonly IDisposable inner;private readonly Action beforeRelease;
        internal Lease(IDisposable inner,Action beforeRelease){this.inner=inner;this.beforeRelease=beforeRelease;}
        public void Dispose(){try{beforeRelease();}finally{inner.Dispose();}}
    }
    private sealed class OldRawClock:ISys4RecordedHostClock,ISys4RecordedRawHostClock770
    {
        public ulong Time=>0;public Sys4RawClockSource770 RawSource770=>Sys4RawClockSource770.SyntheticTest;
        public uint ObserveRaw770(Sys4DataClockOperation770 op)=>throw new Exception("Old capability must not query");
        public uint Observe(Sys4ClockOperation op)=>throw new Exception("No query");
        public void Sleep(Sys4ClockOperation op,int ms)=>throw new Exception("No sleep");
        public bool ShortSleepCompleted()=>throw new Exception("No query");
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);int checks=0,cases=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("Data transaction778: "+why);}
        void Reject(Action action,string why)
        {bool rejected=false;try{action();}catch(Exception e)when(e is InvalidOperationException or ArgumentException or InvalidDataException){rejected=true;}Check(rejected,why);}
        object? Field(Sys4Vm vm,string n)=>typeof(Sys4Vm).GetField(n,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(vm);
        (uint?,uint?,uint?,bool) State(Sys4Vm vm)=>((uint?)Field(vm,"nativeDataEpochSeconds773"),(uint?)Field(vm,"nativeDataAccumulatedSeconds773"),(uint?)Field(vm,"nativeDataReaderSeconds773"),(bool)Field(vm,"nativeDataClockFaulted773")!);
        // Test-only staged reader. Authentic numbered-header admission is tested
        // separately by773 on this same binary, not claimed from reflection.
        Sys4Vm Staged()
        {var v=new Sys4Vm();typeof(Sys4Vm).GetField("nativeDataReaderSeconds773",BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(v,(uint?)17u);return v;}
        byte[] Packet(WorkspaceHostClockJournal j)
        {using var s=new MemoryStream();using(var w=new BinaryWriter(s,Encoding.UTF8,true))j.Write(w,0);return s.ToArray();}
        var host=new Sys4NativeTimingHost();Action? inQuery=null,onRelease=null;int queries=0,leases=0,releases=0;uint tick=1000;
        WorkspaceHostClockJournal? journal=null;WorkspaceHostClockJournal.Clock? clock=null;
        try
        {
            Check(host.Ready.Wait(TimeSpan.FromSeconds(10)),"owned host ready");
            var record=WorkspaceHostClockJournal.RecordRaw770(0,0,Sys4RawClockSource770.SyntheticTest,()=>
            {queries++;inQuery?.Invoke();return tick;},_=>{},observationLease775:()=>
            {var held=host.AcquireRawObservation775();leases++;return new Lease(held,()=>{releases++;onRelease?.Invoke();});});
            journal=record.Journal;clock=record.Clock;
            var vm=new Sys4Vm();vm.TimerState.AttachNativeClock(clock.Bind(()=>0));tick=2999;
            inQuery=()=>
            {
                Check(State(vm)==(null,0u,0u,false),"initialization pre-stores occur before physical sample");
                Reject(()=>clock.Observe(0,WorkspaceHostClockJournal.Purpose.Manager),"sample cannot reenter normalized clock");
                Reject(()=>host.RetireAsync(),"sample cannot retire host");
            };
            onRelease=()=>
            {
                Check(State(vm)==(2u,0u,0u,false),"Data epoch published before host lease release");
                Check(vm.TimerState.VirtualTimeMilliseconds==1999&&clock.Time==1999&&clock.NativeSample==2999&&journal.Count==1,"VM and clock mirrors plus journal published within lease");
                Reject(()=>host.RetireAsync(),"retirement refused through final Data publication");
            };
            vm.InitializeNativeDataClock773();inQuery=null;onRelease=null;cases++;
            var loaded=Staged();loaded.TimerState.AdvanceHostTime((uint)clock.Time);loaded.TimerState.AttachNativeClock(clock.Bind(()=>0));tick=4000;
            inQuery=()=>Check(State(loaded)==(null,17u,17u,false),"completion copies reader before sample");
            onRelease=()=>Check(State(loaded)==(4u,17u,17u,false)&&loaded.TimerState.VirtualTimeMilliseconds==3000&&journal.Count==2,"completion and mirror before lease release");
            loaded.CompleteNativeDataClock773();inQuery=null;onRelease=null;cases++;
            tick=6001;onRelease=()=>Check(State(loaded)==(4u,17u,17u,false)&&loaded.TimerState.VirtualTimeMilliseconds==5001&&journal.Count==3,"save sample mirror published inside lease without Data mutation");
            Check(loaded.ObserveNativeDataSaveSeconds773()==19,"save calculation unchanged");onRelease=null;cases++;

            var failed=Staged();failed.TimerState.AdvanceHostTime((uint)clock.Time);failed.TimerState.AttachNativeClock(clock.Bind(()=>0));int count=journal.Count;
            var expected=new InvalidOperationException("Controlled query failure778");
            inQuery=()=>throw expected;
            onRelease=()=>Check(State(failed)==(null,17u,17u,true)&&journal.Count==count&&failed.TimerState.VirtualTimeMilliseconds==5001,"query failure poisons Data inside lease;no row/mirror advance");
            Exception? caught=null;try{failed.CompleteNativeDataClock773();}catch(Exception e){caught=e;}
            Check(ReferenceEquals(caught,expected),"original sample exception retained");inQuery=null;onRelease=null;int before=queries;Reject(failed.CompleteNativeDataClock773,"fault is terminal");Check(queries==before,"no query after fault");cases++;

            var swapped=Staged();swapped.TimerState.AdvanceHostTime((uint)clock.Time);swapped.TimerState.AttachNativeClock(clock.Bind(()=>0));
            var replacement=WorkspaceHostClockJournal.RecordRaw770(0,clock.Time,Sys4RawClockSource770.SyntheticTest,()=>9000,_=>{});
            inQuery=()=>swapped.TimerState.AttachNativeClock(replacement.Clock.Bind(()=>0));
            onRelease=()=>Check(State(swapped)==(null,17u,17u,true)&&swapped.TimerState.VirtualTimeMilliseconds==5001&&replacement.Journal.Count==0,"owner swap faults inside lease and does not publish epoch/mirror from replacement");
            tick=7000;Reject(swapped.CompleteNativeDataClock773,"owner swap rejected after native query");inQuery=null;onRelease=null;Check(journal.Count==count+1,"already recorded sample retained;no false rollback");cases++;

            var bound=(ISys4RecordedRawDataTransaction778)clock.Bind(()=>0);bool faulted=false;int published=0;
            onRelease=()=>Check(faulted&&published==0,"pre-sample callback fault visible before release");
            Reject(()=>bound.ObserveData778(Sys4DataClockOperation770.Save,()=>throw new InvalidOperationException("before"),(_,_)=>published++,()=>faulted=true),"pre-sample failure retained");onRelease=null;cases++;
            faulted=false;tick=8000;
            onRelease=()=>Check(faulted&&clock.NativeSample==8000,"post-record publication fault visible inside lease");
            Reject(()=>bound.ObserveData778(Sys4DataClockOperation770.Save,()=>{},(_,_)=>throw new InvalidOperationException("publish"),()=>faulted=true),"post-record failure retained");onRelease=null;cases++;
            bound.ObserveData778(Sys4DataClockOperation770.Save,()=>
            {
                Reject(()=>bound.ObserveRaw770(Sys4DataClockOperation770.Save),"nested raw call rejected before query");
                Reject(()=>clock.Sleep(0,WorkspaceHostClockJournal.Purpose.ModalSleep,0),"nested sleep rejected");
                Reject(clock.StopRecordingForDevelopmentLive,"cannot detach during publication");
            },(_,_)=>{},()=>throw new Exception("No failure expected"));cases++;
            Check(leases==releases,"all leases released exactly once");
        }
        finally{inQuery=null;onRelease=null;Check(host.RetireAsync().Wait(TimeSpan.FromSeconds(10)),"owned host retired");}

        var retired=new Sys4Vm();retired.TimerState.AdvanceHostTime((uint)clock!.Time);retired.TimerState.AttachNativeClock(clock.Bind(()=>0));var initial=State(retired);int prior=queries;
        Reject(retired.InitializeNativeDataClock773,"retired host refuses before native pre-stores");Check(State(retired)==initial&&queries==prior,"retired admission does not mutate or poison Data");cases++;
        var old=new Sys4Vm();old.TimerState.AttachNativeClock(new OldRawClock());Reject(old.InitializeNativeDataClock773,"raw-only capability is insufficient");Check(State(old)==(null,null,null,false),"old capability refusal preserves unknowns");cases++;

        int input=0;var raw=WorkspaceHostClockJournal.RecordRaw770(0,0,Sys4RawClockSource770.SyntheticTest,()=>1000,_=>{});
        raw.Clock.ObserveRaw770(0,WorkspaceHostClockJournal.Purpose.DataCompletion770);
        WorkspaceHostClockJournal copy;using(var reader=new BinaryReader(new MemoryStream(Packet(raw.Journal))))copy=WorkspaceHostClockJournal.Read(reader,0);
        var replay=copy.Replay();var rvm=Staged();rvm.TimerState.AttachNativeClock(replay.Bind(()=>input));initial=State(rvm);input=1;
        Reject(rvm.CompleteNativeDataClock773,"wrong replay input refused before stores");Check(State(rvm)==initial&&rvm.TimerState.VirtualTimeMilliseconds==0,"wrong input does not mutate/fault/consume");input=0;
        var rb=(ISys4RecordedRawDataTransaction778)replay.Bind(()=>0);int callbacks=0;
        Reject(()=>rb.ObserveData778(Sys4DataClockOperation770.Save,()=>callbacks++,(_,_)=>callbacks++,()=>callbacks++),"wrong replay purpose preflight");Check(callbacks==0,"replay mismatch invokes no callbacks");
        rvm.CompleteNativeDataClock773();replay.RequireConsumed();Check(State(rvm)==(1u,17u,17u,false),"correct replay consumes preserved row once");cases++;
        File.WriteAllText(Path.Combine(output,"data-transaction778.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_DATA_TRANSACTION778",checks,cases,queries,leases,releases,
            scope="Same owned host gate encloses native pre-stores,query,journal/clock/TimerState/Data publication and terminal fault. Synthetic tick source remains SyntheticTest. Replay preflight/reentry/owner-swap/refusal verified. Clock remains single-owner protocol,not general concurrent callback API;no source-entry/privateclock/adoption/persistence/Unity/resumed gameplay/performance acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS data-transaction778 checks={checks} cases={cases}");
    }
}
