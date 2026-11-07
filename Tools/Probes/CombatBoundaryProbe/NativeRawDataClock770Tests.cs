using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeRawDataClock770Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);int checks=0,cases=0;
        void Check(bool value,string why){checks++;if(!value)throw new InvalidOperationException("Raw Data clock770: "+why);}
        void Reject(Action action,string why)
        {
            bool refused=false;try{action();}catch(Exception e)when(e is InvalidDataException or ArgumentException or InvalidOperationException or EndOfStreamException){refused=true;}
            Check(refused,why);
        }
        byte[] Write(WorkspaceHostClockJournal journal,int input)
        {
            using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,Encoding.UTF8,true))journal.Write(writer,input);return bytes.ToArray();
        }
        WorkspaceHostClockJournal Read(byte[] bytes,int input)
        {using var reader=new BinaryReader(new MemoryStream(bytes));return WorkspaceHostClockJournal.Read(reader,input);}
        foreach(uint origin in new uint[]{0,999,1999,uint.MaxValue-5,uint.MaxValue})
        {
            uint physical=origin;int calls=0,index=2;
            var (journal,clock)=WorkspaceHostClockJournal.RecordRaw770(index,0,Sys4RawClockSource770.SyntheticTest,()=>{calls++;return physical;},_=>throw new InvalidOperationException("Unexpected sleep"));
            var binding=clock.Bind(()=>index);var raw=(ISys4RecordedRawHostClock770)binding;var timer=new Sys4TimerState();timer.AttachNativeClock(binding);
            Check(raw.RawSource770==Sys4RawClockSource770.SyntheticTest,"synthetic source never claims native provenance");
            physical=unchecked(origin+1);uint init=timer.ObserveNativeDataRaw770(Sys4DataClockOperation770.Initialization);
            Check(init==physical&&timer.VirtualTimeMilliseconds==1&&clock.NativeSample==physical,"initialization retains raw epoch and advances the same VM clock");
            if(origin==1999)Check(init/1000==2&&timer.VirtualTimeMilliseconds/1000==0,"native unsigned seconds cannot use normalized time");
            physical=unchecked(origin+4);Check(binding.Observe(Sys4ClockOperation.Manager)==4,"normalized manager interleaves on the same owner");
            physical=unchecked(origin+9);uint complete=timer.ObserveNativeDataRaw770(Sys4DataClockOperation770.Completion);
            Check(complete==physical&&timer.VirtualTimeMilliseconds==9,"completion crosses fractional/wrap boundaries without epoch inference");
            physical=unchecked(origin+10);uint save=timer.ObserveNativeDataRaw770(Sys4DataClockOperation770.Save);
            Check(save==physical&&timer.VirtualTimeMilliseconds==10&&calls==5&&journal.Count==4,"one anchor plus exactly one sample per operation");
            var bytes=Write(journal,index);Check(bytes[0]==2&&bytes[1]==(byte)Sys4RawClockSource770.SyntheticTest,"raw journal version/source explicit");
            var restored=Read(bytes,index);var replay=restored.Replay();var replayBinding=replay.Bind(()=>index);var replayTimer=new Sys4TimerState();replayTimer.AttachNativeClock(replayBinding);
            Reject(()=>replayTimer.ObserveNativeDataRaw770(Sys4DataClockOperation770.Save),"replay rejects wrong raw operation before consuming expected initialization");
            Check(replayTimer.ObserveNativeDataRaw770(Sys4DataClockOperation770.Initialization)==init,"raw initialization serializes exactly");
            Check(replayBinding.Observe(Sys4ClockOperation.Manager)==4,"mixed normalized observation order persists");
            Check(replayTimer.ObserveNativeDataRaw770(Sys4DataClockOperation770.Completion)==complete,"raw completion serializes exactly");
            Check(replayTimer.ObserveNativeDataRaw770(Sys4DataClockOperation770.Save)==save&&replayTimer.VirtualTimeMilliseconds==10,"raw save and VM clock replay independently of host");
            replay.RequireConsumed();Check(calls==5,"replay performs no host query");
            var before=Write(journal,index);int beforeCalls=calls;
            Reject(()=>clock.ObserveRaw770(index,(WorkspaceHostClockJournal.Purpose)0),"raw API refuses normalized purpose");
            Reject(()=>clock.ObserveRaw770(index-1,WorkspaceHostClockJournal.Purpose.DataSave770),"raw API refuses regressed ordinal");
            Reject(()=>replay.Resume(index,()=>{calls++;return 123;},_=>{}),"raw journal cannot resume from arbitrary source/rebase");
            Check(calls==beforeCalls&&before.SequenceEqual(Write(journal,index)),"invalid raw operations/resume do not query host or publish observations");
            foreach(byte source in new byte[]{0,3,255}){var bad=(byte[])bytes.Clone();bad[1]=source;Reject(()=>Read(bad,index),"unknown/unavailable v2 source refused");}
            var rebased=(byte[])bytes.Clone();rebased[26]=(byte)WorkspaceHostClockJournal.Purpose.Rebase;Reject(()=>Read(rebased,index),"raw profile cannot import an unproved rebase");
            for(int length=0;length<bytes.Length;length++)Reject(()=>Read(bytes[..length],index),"truncated raw record refused");
            clock.StopRecordingForDevelopmentLive();Reject(()=>timer.ObserveNativeDataRaw770(Sys4DataClockOperation770.Save),"detached development clock loses raw recording permission");
            Check(calls==5,"detached raw refusal precedes host query");Reject(()=>Write(journal,index),"detached raw journal cannot save");cases++;
        }
        // Independent policy1 byte oracle. Raw support must not silently alter
        // existing journal bytes, normalized replay or existing resume policy.
        uint tick=1999;int legacyCalls=0;
        var legacy=WorkspaceHostClockJournal.Record(2,7,()=>{legacyCalls++;return tick;},_=>{});tick=2000;
        Check(legacy.Clock.Observe(2,WorkspaceHostClockJournal.Purpose.Manager)==8,"legacy normalized output retained");
        using var golden=new MemoryStream();using(var w=new BinaryWriter(golden,Encoding.UTF8,true))
        {w.Write((byte)1);w.Write(2);w.Write((uint)1999);w.Write((ulong)7);w.Write(1);w.Write(2);w.Write((byte)WorkspaceHostClockJournal.Purpose.Manager);w.Write((uint)2000);}
        Check(Write(legacy.Journal,2).SequenceEqual(golden.ToArray()),"default policy1 bytes remain exact");
        var unavailable=(ISys4RecordedRawHostClock770)legacy.Clock.Bind(()=>2);Check(unavailable.RawSource770==Sys4RawClockSource770.Unavailable,"legacy last raw sample does not create provenance");
        Reject(()=>unavailable.ObserveRaw770(Sys4DataClockOperation770.Save),"legacy raw observation unavailable");Check(legacyCalls==2&&legacy.Journal.Count==1,"legacy refusal has no sample/record side effect");
        var forged=golden.ToArray();forged[25]=(byte)WorkspaceHostClockJournal.Purpose.DataSave770;Reject(()=>Read(forged,2),"policy1 cannot contain raw Data purpose");
        var legacyReplay=Read(golden.ToArray(),2).Replay();legacyReplay.Observe(2,WorkspaceHostClockJournal.Purpose.Manager);legacyReplay.RequireConsumed();
        Check(legacyReplay.Resume(2,()=>3000,_=>{}).Time==8,"legacy resume/rebase remains supported");
        foreach(var source in new[]{Sys4RawClockSource770.Unavailable,(Sys4RawClockSource770)3})
            Reject(()=>WorkspaceHostClockJournal.RecordRaw770(0,0,source,()=>{legacyCalls++;return 0;},_=>{}),"unadmitted raw source rejected before anchor sample");
        Check(legacyCalls==2,"source refusal never queries host");
        var emptyTimer=new Sys4TimerState();Reject(()=>emptyTimer.ObserveNativeDataRaw770(Sys4DataClockOperation770.Save),"timer cannot synthesize absent raw owner");
        // Actual owned WinMM host/journal component integration, never original
        // execution. Test deadlines are tooling limits, not native timings.
        var nativeHost=new Sys4NativeTimingHost();bool retired=false;WorkspaceHostClockJournal? nativeJournal=null;WorkspaceHostClockJournal.Clock? nativeClock=null;
        try
        {
            Check(nativeHost.Ready.Wait(TimeSpan.FromSeconds(10)),"owned timing worker ready within tooling deadline");
            var native=nativeHost.RecordRawData770(0,0);var nativeBinding=(ISys4RecordedRawHostClock770)native.Clock.Bind(()=>0);
            nativeJournal=native.Journal;nativeClock=native.Clock;
            Check(nativeBinding.RawSource770==Sys4RawClockSource770.NativeWinmmTimeGetTime,"native factory identifies exact owned WinMM source");
            uint observed=nativeBinding.ObserveRaw770(Sys4DataClockOperation770.Save);
            Check(observed==native.Clock.NativeSample&&native.Journal.Count==1,"actual raw sample shares recorded owner");
            var nativeReplay=Read(Write(native.Journal,0),0).Replay();
            Check(nativeReplay.ObserveRaw770(0,WorkspaceHostClockJournal.Purpose.DataSave770)==observed,"actual raw DWORD roundtrips/replays without resampling");nativeReplay.RequireConsumed();
        }
        finally{retired=nativeHost.RetireAsync().Wait(TimeSpan.FromSeconds(10));Check(retired,"owned timing worker retired");}
        Check(nativeJournal!=null&&nativeClock!=null,"completed native component retains exact owner for retirement test");
        var beforeRetired=Write(nativeJournal!,0);var timeBeforeRetired=nativeClock!.Time;var sampleBeforeRetired=nativeClock.NativeSample;
        Reject(()=>nativeClock.ObserveRaw770(0,WorkspaceHostClockJournal.Purpose.DataSave770),"retired native raw source refuses before sampling/publication");
        Check(beforeRetired.SequenceEqual(Write(nativeJournal!,0))&&nativeClock.Time==timeBeforeRetired&&nativeClock.NativeSample==sampleBeforeRetired,"retired raw refusal preserves journal,raw sample and virtual clock");
        Reject(()=>nativeHost.RecordRawData770(0,0),"retired native host cannot create another raw journal");
        File.WriteAllText(Path.Combine(output,"raw-data-clock770.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_RAW_DATA_CLOCK770",checks,cases,ownedTimingWorkerRetired=retired,
            scope="Synthetic epoch/fraction/wrap/mixed-order/serialization/refusal tests plus actual owned WinMM host/journal component roundtrip. Policy1 byte identity/resume preserved;opt-in raw policy2 rejects arbitrary resume. No nativeData408/40C/410installation,fullcandidate/clockownerjoin,rawresume,originalsaveadoption/resumedgameplay/Unity/performance/writer acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS raw-data-clock770 checks={checks} cases={cases} ownedWorkerRetired={retired}");
    }
}
