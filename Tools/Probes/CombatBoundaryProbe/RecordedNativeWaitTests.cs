using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class RecordedNativeWaitTests
{
    internal static void RunSaveGuard(GameSession session,IReadOnlyVfs vfs,string output)
    {
        var timer=session.Prologue!.Vm.TimerState;
        var (_,clock)=WorkspaceHostClockJournal.Record(session.RecordedInputs.Count,timer.VirtualTimeMilliseconds,
            ()=>0u,_=>throw new Exception("save guard sleep"));
        timer.AttachNativeClock(clock.Bind(()=>session.RecordedInputs.Count));
        var path=Path.Combine(WorkspaceSaveService.SaveDirectory,"NATIVE_TIMING_UNINTEGRATED_PROBE.KPS");
        if(File.Exists(path)||File.Exists(path+".tmp")||File.Exists(path+".bak"))
            throw new InvalidOperationException("Save guard fixture path already exists.");
        var rejected=false;
        try{WorkspaceSaveService.Save(session,vfs,path);}
        catch(InvalidOperationException exception)when(exception.Message.Contains("versioned workspace save journal"))
        {rejected=true;}
        if(!rejected||File.Exists(path)||File.Exists(path+".tmp")||File.Exists(path+".bak"))
            throw new InvalidOperationException("Unintegrated timing policy must fail before save writes.");
        File.WriteAllText(Path.Combine(output,"recorded-native-clock-save-guard.txt"),
            "PASS: unintegrated native timing cannot create a legacy save, temporary file or backup; default/v1-v4 unchanged.\n");
    }
    internal static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Recorded native wait: "+name);}
        static Sys4Argument Lit(int value)=>new(0,unchecked((uint)value));
        Sys4Script Script(Sys4Argument duration)=>new(header,new[]{
            new Sys4Instruction(60,0xC8,"sleep",new[]{duration}),
            new Sys4Instruction(72,0x55,"move",new[]{new Sys4Argument(3,7),Lit(42)}),
            new Sys4Instruction(92,2,"end",Array.Empty<Sys4Argument>())},96);
        Sys4Vm Vm(Sys4Script script,ulong origin)
        {var vm=new Sys4Vm();vm.Start(script);vm.TimerState.AdvanceHostTime((uint)origin);return vm;}
        foreach(var hz in new[]{30,60,120,240})
        foreach(var hostOrigin in new[]{1000u,uint.MaxValue-7})
        {
            const ulong virtualOrigin=136531;
            var script=Script(Lit(16));var vm=Vm(script,virtualOrigin);
            var physical=hostOrigin;var input=0;var hostCalls=0;var sleeps=new List<uint>();
            var (journal,clock)=WorkspaceHostClockJournal.Record(0,virtualOrigin,
                ()=>{hostCalls++;return physical;},ms=>{sleeps.Add(ms);physical=unchecked(physical+ms);});
            vm.TimerState.AttachNativeClock(clock.Bind(()=>input));
            vm.AudioState.Play(123,1);
            Check(vm.AudioState.DelayedChannels.Schedule(1,0,5,out _),"delayed manager work scheduled");
            vm.NativeHostFlagsA5198=0x400;
            var random=vm.RandomState;
            var trace=vm.StepFrame(10);
            Check(trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopOpcode==0xC8&&
                vm.TimerState.VirtualTimeMilliseconds==virtualOrigin&&vm.TimerState.NativeSleepPending,
                "C8 creates deadline without pre-advancing time");
            Check(vm.NativeHostFlagsA5198==0x401&&vm.EntryControlState.Progress==3,"shared wait flag and native progress");
            var passes=1;
            for(input=1;input<20;input++)
            {
                physical=unchecked(hostOrigin+(uint)(input*1000/hz));
                trace=vm.StepFrame(10);passes++;
                Check(!vm.TryGetGlobalInteger(7,out _)&&trace.FrameExecutedInstructionCount==0,
                    "pending and completion passes execute no later instruction");
                if(!vm.TimerState.NativeSleepPending)break;
                Check(vm.NativeHostFlagsA5198==0x401&&trace.StopLabel=="native-wait-pending",
                    "pending retains origin instruction and flag");
            }
            Check(input<20&&unchecked(physical-hostOrigin)>=16,"all host rates respect authored duration");
            Check(trace.StopLabel=="native-wait-completed"&&vm.NativeHostFlagsA5198==0x400,
                "completion retains unrelated flags and services another manager pass");
            Check(!vm.AudioState.DelayedChannels.HasPendingWork&&vm.AudioState.QueryChannelPlaying(1),
                "reached audio manager continues during wait");
            input++;
            trace=vm.StepFrame(10);passes++;
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TryGetGlobalInteger(7,out var value)&&value==42,
                "following instruction executes after completed deadline");
            Check(vm.TimerState.VirtualTimeMilliseconds==virtualOrigin+unchecked(physical-hostOrigin)&&
                vm.RandomState==random&&vm.RandomModuloCount==0,"actual elapsed and RNG preserved");
            Check(sleeps.All(ms=>ms is >=1 and <=4),"only authored completion tails requested");
            var callsBeforeReplay=hostCalls;
            using var bytes=new MemoryStream();
            using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))journal.Write(writer,input);
            bytes.Position=0;
            WorkspaceHostClockJournal restored;
            using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))restored=WorkspaceHostClockJournal.Read(reader,input);
            var replayClock=restored.Replay();var replayVm=Vm(script,virtualOrigin);var replayInput=0;
            replayVm.TimerState.AttachNativeClock(replayClock.Bind(()=>replayInput));
            replayVm.AudioState.Play(123,1);replayVm.AudioState.DelayedChannels.Schedule(1,0,5,out _);
            replayVm.NativeHostFlagsA5198=0x400;
            for(replayInput=0;replayInput<passes;replayInput++)replayVm.StepFrame(10);
            replayClock.RequireConsumed();
            Check(replayVm.TryGetGlobalInteger(7,out value)&&value==42&&replayVm.TimerState.VirtualTimeMilliseconds==vm.TimerState.VirtualTimeMilliseconds&&
                replayVm.RandomState==vm.RandomState&&replayVm.NativeHostFlagsA5198==vm.NativeHostFlagsA5198&&
                replayVm.AudioState.DelayedChannels.DispatchCount==vm.AudioState.DelayedChannels.DispatchCount,
                "fresh serialized replay matches VM, clock, managers and RNG");
            Check(hostCalls==callsBeforeReplay,"fresh replay performs no physical clock calls");
        }
        for(var duration=0;duration<10;duration++)
        {
            var physical=1000u;var input=0;var sleeps=new List<uint>();
            var (_,clock)=WorkspaceHostClockJournal.Record(0,99,()=>physical,ms=>
                {sleeps.Add(ms);physical+=ms+1;}); // Actual scheduling may oversleep.
            var vm=Vm(Script(Lit(duration)),99);vm.TimerState.AttachNativeClock(clock.Bind(()=>input));
            var trace=vm.StepFrame(10);
            Check(trace.StopReason==Sys4VmStopReason.StepLimit&&trace.StopLabel=="native-short-sleep-completed"&&
                !vm.TimerState.NativeSleepPending&&vm.TimerState.VirtualTimeMilliseconds==99&&sleeps.SequenceEqual(new[]{(uint)duration}),
                "short sleep is an actual request, not a displayed-frame boundary");
            input++;trace=vm.StepFrame(10);
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TimerState.VirtualTimeMilliseconds==100u+(uint)duration,
                "next sample includes actual oversleep once");
        }
        foreach(var skip in new[]{false,true})
        {
            var vm=Vm(Script(new Sys4Argument(1,0)),0);
            var (_,clock)=WorkspaceHostClockJournal.Record(0,0,()=>123u,_=>throw new Exception("suppressed sleep"));
            vm.TimerState.AttachNativeClock(clock.Bind(()=>0));
            vm.TimerState.WaitsSuppressed=!skip;
            vm.NativeHostFlagsA5198=skip?0x08000000u:0;
            var trace=vm.StepFrame(10);
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.EntryControlState.Progress==3&&
                vm.TimerState.SuppressedSleepCount==1&&vm.TimerState.SleepRequestCount==0,
                "suppression precedes invalid operand evaluation");
        }
        foreach(var duration in new[]{-1,int.MinValue})
        {
            var vm=Vm(Script(Lit(duration)),0);
            var (_,clock)=WorkspaceHostClockJournal.Record(0,0,()=>0u,_=>throw new Exception("unsupported sleep"));
            vm.TimerState.AttachNativeClock(clock.Bind(()=>0));
            Check(vm.StepFrame(10).StopReason==Sys4VmStopReason.InvalidOperand&&vm.TimerState.SleepRequestCount==0,
                "unsupported DWORD cancellation fails before host action");
        }
        // A fixed host clock proves that pure budget continuation invents no ms.
        var instructions=Enumerable.Range(0,700).Select(n=>new Sys4Instruction(60+n*20,0x55,"move",
            new[]{new Sys4Argument(3,7),Lit(n)})).ToList();
        instructions.Add(new Sys4Instruction(14060,2,"end",Array.Empty<Sys4Argument>()));
        var sliced=Vm(new Sys4Script(header,instructions,14064),25);
        var (_,fixedClock)=WorkspaceHostClockJournal.Record(0,25,()=>0u,_=>throw new Exception("budget sleep"));
        sliced.TimerState.AttachNativeClock(fixedClock.Bind(()=>0));
        while(sliced.StepFrame(100).StopReason==Sys4VmStopReason.StepLimit)
            Check(sliced.TimerState.VirtualTimeMilliseconds==25,"budget slices consume no invented time");
        Check(sliced.TimerState.VirtualTimeMilliseconds==25&&sliced.TryGetGlobalInteger(7,out var final)&&final==699,
            "fixed clock burst completes exact final state");
        File.WriteAllText(Path.Combine(output,"recorded-native-wait-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,rates=new[]{30,60,120,240},realHostSleeps=0,productionActivated=false,
            saveV5Integrated=false,legacyPolicy="unchanged",callbackPolicy="separate signed interval owner"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
