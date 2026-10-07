using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class RecordedNativeCallbackTests
{
    internal static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Recorded native callback: "+name);}
        static Sys4Argument Lit(int value)=>new(0,unchecked((uint)value));
        foreach(var duration in new[]{int.MinValue,-1,0,1,16,int.MaxValue})
        foreach(var elapsed in new[]{0u,1u,15u,16u,17u,0x80000000u,uint.MaxValue})
        foreach(var skip in new[]{false,true})
        foreach(var target in new[]{-1,7})
        {
            var physical=uint.MaxValue-9;
            var (_,clock)=WorkspaceHostClockJournal.Record(0,0xfffffff0,()=>physical,_=>throw new Exception("callback tail"));
            var timer=new Sys4TimerState();timer.AdvanceHostTime(0xfffffff0);timer.AttachNativeClock(clock.Bind(()=>0));
            timer.RegisterCallback(duration,target);
            physical=unchecked(physical+elapsed);
            var due=(duration==0?1:duration)<=unchecked((int)elapsed)||skip;
            var dispatched=timer.TryDispatchNativeCallback(skip,out var actualTarget);
            Check(dispatched==(due&&target!=-1)&&actualTarget==target,"signed interval/equality/skip/absent target");
            Check(timer.NativeCallbackOrigin==unchecked(0xfffffff0u+(due?elapsed:0u)),
                "origin resets when due, including absent target");
            Check(timer.CallbackDispatchCount==(due&&target!=-1?1:0),"branch count excludes absent target");
        }
        var script=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0xCC,"register",new[]{Lit(16),Lit(7)}),
            new Sys4Instruction(80,0xCD,"dispatch",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(84,2,"end",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(88,0x55,"move",new[]{new Sys4Argument(3,7),Lit(42)}),
            new Sys4Instruction(108,5,"return",Array.Empty<Sys4Argument>())},112);
        var physicalNow=1000u;var input=0;var calls=0;
        var (journal,recording)=WorkspaceHostClockJournal.Record(0,99,()=>{calls++;return physicalNow;},_=>throw new Exception("callback sleep"));
        var vm=new Sys4Vm();vm.StartRootScript(script,"CALLBACK.BIN");vm.TimerState.AdvanceHostTime(99);
        vm.TimerState.AttachNativeClock(recording.Bind(()=>input));
        vm.StepFrame(1);
        Check(vm.EntryControlState.Progress==5&&vm.TimerState.CallbackTargetWordOffset==7,"CC stores target, owner and progress");
        physicalNow+=16;input++;
        vm.StepFrame(1);
        Check(vm.EntryControlState.Progress==0&&vm.TimerState.CallbackDispatchCount==1,"CD equality branches with native progress");
        input++;
        var trace=vm.StepFrame(10);
        Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TryGetGlobalInteger(7,out var value)&&value==42&&
            trace.SubroutineCallCount==1&&trace.ReturnCount==1,"callback returns to following instruction");
        using var bytes=new MemoryStream();
        using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))journal.Write(writer,input);
        bytes.Position=0;
        WorkspaceHostClockJournal fresh;
        using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))fresh=WorkspaceHostClockJournal.Read(reader,input);
        var replayClock=fresh.Replay();var replay=new Sys4Vm();replay.StartRootScript(script,"CALLBACK.BIN");
        replay.TimerState.AdvanceHostTime(99);var replayInput=0;replay.TimerState.AttachNativeClock(replayClock.Bind(()=>replayInput));
        var beforeReplay=calls;
        replay.StepFrame(1);replayInput++;replay.StepFrame(1);replayInput++;var replayTrace=replay.StepFrame(10);
        replayClock.RequireConsumed();
        Check(calls==beforeReplay&&replay.TryGetGlobalInteger(7,out value)&&value==42&&
            replayTrace.ResumeByteOffset==trace.ResumeByteOffset&&replay.TimerState.VirtualTimeMilliseconds==vm.TimerState.VirtualTimeMilliseconds,
            "fresh callback replay has no host calls and exact clock/state");
        // Native owner check occurs only when a non-absent due target branches.
        vm=new Sys4Vm();vm.StartRootScript(script,"CALLBACK.BIN");
        var (_,ownerClock)=WorkspaceHostClockJournal.Record(0,0,()=>physicalNow,_=>throw new Exception("owner sleep"));
        vm.TimerState.AttachNativeClock(ownerClock.Bind(()=>0));vm.StepFrame(1);
        physicalNow+=16;
        var other=new Sys4Script(header,new[]{new Sys4Instruction(60,0xCD,"dispatch",Array.Empty<Sys4Argument>())},64);
        vm.StartRootScript(other,"OTHER.BIN");trace=vm.StepFrame(1);
        Check(trace.StopReason==Sys4VmStopReason.InvalidOperand&&trace.StopLabel.Contains("10007")&&
            vm.TimerState.NativeCallbackOrigin==16,"different resource owner fails after resetting origin");
        // Target/owner evaluation precedes duration evaluation in CC.
        var invalid=new Sys4Script(header,new[]{new Sys4Instruction(60,0xCC,"register",
            new[]{new Sys4Argument(1,0),Lit(9)})},80);
        vm=new Sys4Vm();vm.Start(invalid);
        var (_,invalidClock)=WorkspaceHostClockJournal.Record(0,0,()=>0u,_=>throw new Exception("invalid callback sleep"));
        vm.TimerState.AttachNativeClock(invalidClock.Bind(()=>0));trace=vm.StepFrame(1);
        Check(trace.StopReason==Sys4VmStopReason.InvalidOperand&&vm.TimerState.CallbackTargetWordOffset==9&&
            vm.TimerState.CallbackRegistrationCount==0&&vm.EntryControlState.Progress==5,
            "invalid duration retains preceding target/progress effects");
        File.WriteAllText(Path.Combine(output,"recorded-native-callback-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,saveV5Integrated=false,
            ownerIdentity="normalized VFS logical resource",managerInputOverride=false,
            nativeEvidence="0041F060/00418810/NativeCallbackOwner131",legacyPolicy="unchanged"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
