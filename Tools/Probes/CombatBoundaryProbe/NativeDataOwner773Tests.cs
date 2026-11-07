using System.Buffers.Binary;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeDataOwner773Tests
{
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);int checks=0,cases=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("Data owner773: "+why);}
        void Reject(Action action,string why)
        {bool refused=false;try{action();}catch(InvalidOperationException){refused=true;}Check(refused,why);}
        // Inspection at the synchronous raw-call boundary is test-only. A VM
        // callback must not evade the existing owner lease via public reentry.
        uint? Field(Sys4Vm vm,string name)=>(uint?)typeof(Sys4Vm).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(vm);
        byte[] Packet(WorkspaceHostClockJournal j)
        {using var s=new MemoryStream();using(var w=new BinaryWriter(s,Encoding.UTF8,true))j.Write(w,0);return s.ToArray();}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var admission=Sys4NativeGameAdmission711.FromIndex(vfs.Resolve("SYS4INI.BIN").ReadAllBytes());
        const int Budget=64*1024*1024;
        string path=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE05.DAT");
        byte[] bytes=File.ReadAllBytes(path);var seed=Sys4NativeSaveContainer710.Read(bytes,Budget);
        Sys4Vm Candidate(uint loaded)
        {
            byte[] header=seed.Header.ToArray(),expanded=new byte[seed.Payload.Length+8];seed.Payload.Span.CopyTo(expanded.AsSpan(8));
            BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(0x118),loaded);
            var slot=Sys4NativeSaveSlot710.Read(new(header,expanded,Array.Empty<byte>(),3,20));
            return Sys4Vm.CreateNativeSaveCandidate712(slot,admission,Budget/4,Budget/4,Budget);
        }
        uint[] ticks={0,1,999,1000,1001,1999,0x7fffffff,0x80000000,uint.MaxValue};
        foreach(uint tick in ticks)
        {
            var vm=new Sys4Vm();vm.SetCurrentDataInteger(1,123);int calls=0;bool during=false;
            var initial=vm.CaptureNativeDataClock773();Check(initial==(null,null,null,false),"fresh clock fields remain unknown");
            Reject(vm.InitializeNativeDataClock773,"missing raw capability refuses");Check(vm.CaptureNativeDataClock773()==initial,"missing capability preserves unknown fields");
            var (journal,clock)=WorkspaceHostClockJournal.RecordRaw770(0,0,Sys4RawClockSource770.SyntheticTest,()=>
            {
                calls++;
                if(during)
                {
                    Check(Field(vm,"nativeDataAccumulatedSeconds773")==0&&Field(vm,"nativeDataReaderSeconds773")==0,"native zero stores precede raw observation");
                    Check(Field(vm,"nativeDataEpochSeconds773")==null,"epoch unpublished before observation");
                    Reject(()=>vm.CaptureNativeDataClock773(),"raw callback cannot reenter canonical capture");
                }
                return tick;
            },_=>throw new InvalidOperationException("Unexpected sleep"));
            vm.TimerState.AttachNativeClock(clock.Bind(()=>0));during=true;vm.InitializeNativeDataClock773();during=false;
            Check(vm.CaptureNativeDataClock773()==(tick/1000,0u,0u,false)&&calls==2&&journal.Count==1,"native reset arithmetic and one fresh recorded observation");
            int before=calls;Reject(vm.InitializeNativeDataClock773,"no repeated initialization");Check(calls==before,"repeat refusal precedes raw call");
            Check(vm.FrameCount==0&&vm.TimerState.VirtualTimeMilliseconds==0,"no frame or guessed virtual advancement");cases++;
            var replacement=WorkspaceHostClockJournal.RecordRaw770(0,0,Sys4RawClockSource770.SyntheticTest,()=>1999,_=>{});
            vm.TimerState.AttachNativeClock(replacement.Clock.Bind(()=>0));var pinned=vm.CaptureNativeDataClock773();
            Reject(vm.CompleteNativeDataClock773,"different raw owner cannot complete existing epoch");
            Reject(()=>vm.ObserveNativeDataSaveSeconds773(),"different raw owner cannot serialize existing epoch");
            Check(vm.CaptureNativeDataClock773()==pinned&&replacement.Journal.Count==0,"owner replacement refusal precedes mutation/sample publication");
        }
        foreach(uint loaded in new uint[]{0,1,0x7fffffff,0x80000000,uint.MaxValue})
        foreach(uint tick in ticks)
        {
            var vm=Candidate(loaded);var other=Candidate(loaded);var staged=vm.CaptureNativeDataClock773();
            Check(staged==(null,null,loaded,false),"numbered header stages410 only, preserving full DWORD");
            Reject(()=>vm.ObserveNativeDataSaveSeconds773(),"staged reader alone cannot save");
            int calls=0;uint physical=tick;bool complete=false;
            var (journal,clock)=WorkspaceHostClockJournal.RecordRaw770(0,0,Sys4RawClockSource770.SyntheticTest,()=>
            {
                calls++;
                if(complete)Check(Field(vm,"nativeDataAccumulatedSeconds773")==loaded&&Field(vm,"nativeDataEpochSeconds773")==null,"completion copies loaded time before fresh observation");
                return physical;
            },_=>throw new InvalidOperationException("Unexpected sleep"));
            vm.TimerState.AttachNativeClock(clock.Bind(()=>0));complete=true;vm.CompleteNativeDataClock773();complete=false;
            var completed=vm.CaptureNativeDataClock773();Check(completed==(tick/1000,loaded,loaded,false),"normal native completion fields");
            Check(other.CaptureNativeDataClock773()==staged,"candidate fields and clocks independent");
            physical=unchecked(tick+1001);uint result=vm.ObserveNativeDataSaveSeconds773();
            Check(result==unchecked(physical/1000+loaded-tick/1000),"writer DWORD wrap and quantization matches native expression");
            Check(vm.CaptureNativeDataClock773()==completed&&calls==3&&journal.Count==2,"save observation changes journal only");
            var packet=Packet(journal);WorkspaceHostClockJournal restored;
            using(var r=new BinaryReader(new MemoryStream(packet)))restored=WorkspaceHostClockJournal.Read(r,0);
            var replay=restored.Replay();var replayVm=Candidate(loaded);replayVm.TimerState.AttachNativeClock(replay.Bind(()=>0));
            replayVm.CompleteNativeDataClock773();Check(replayVm.ObserveNativeDataSaveSeconds773()==result&&replayVm.CaptureNativeDataClock773()==completed,"same canonical bookkeeping replays without host");replay.RequireConsumed();
            Reject(()=>vm.StepFrame(),"blocked candidate remains blocked");Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes),"immutable input unchanged");cases++;
        }
        var failed=Candidate(17);int samples=0;
        var failClock=WorkspaceHostClockJournal.RecordRaw770(0,0,Sys4RawClockSource770.SyntheticTest,()=>{if(++samples>1)throw new InvalidOperationException("Synthetic raw observation failure");return 1999;},_=>{});
        failed.TimerState.AttachNativeClock(failClock.Clock.Bind(()=>0));Reject(failed.CompleteNativeDataClock773,"sample failure retained");
        Check(failed.CaptureNativeDataClock773()==(null,17u,17u,true),"failed completion retains store ordering and terminal fault, no epoch");
        Reject(failed.CompleteNativeDataClock773,"fault cannot retry");Check(samples==2&&failClock.Journal.Count==0,"failed observation never published");
        Exception? workerError=null;Task.Run(()=>{try{failed.CaptureNativeDataClock773();}catch(Exception e){workerError=e;}}).GetAwaiter().GetResult();Check(workerError is InvalidOperationException,"canonical construction-thread ownership enforced");
        File.WriteAllText(Path.Combine(output,"data-owner773.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_CANONICAL_DATA_OWNER773",checks,cases,
            scope="VM-owned408/40C/410 knownness, immutable numbered header staging, native arithmetic/order, opt-in raw journal/replay/refusal/fault/thread ownership. No source-entry activation, native constructor timing parity, candidate clock installation, full snapshot persistence/adoption/writes/Unity/resumed gameplay/performance acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS data-owner773 checks={checks} cases={cases}");
    }
}
