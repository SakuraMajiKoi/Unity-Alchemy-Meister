using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeSkipVmTests
{
    internal static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native skip VM: "+name);}
        static Sys4Argument L(int value)=>new(0,unchecked((uint)value));
        static Sys4Argument G(uint value)=>new(3,value);
        var script=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x55,"first",new[]{G(1),L(1)}),
            new Sys4Instruction(80,0x55,"second",new[]{G(2),L(2)}),
            new Sys4Instruction(100,2,"end",Array.Empty<Sys4Argument>())},104);
        var callback=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x55,"settings",new[]{G(3),L(3)}),
            new Sys4Instruction(80,2,"end",Array.Empty<Sys4Argument>())},84);
        foreach(var originalSetting in new[]{1,2})foreach(var rereadSetting in new[]{1,2})
        {
            var physical=new Sys4NativeDeviceInput(true,false);
            var (journal,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new Exception("unexpected sleep"));
            var setting=originalSetting;var registryWrites=0;var settingsReads=0;
            Sys4Vm Make(WorkspaceHostClockJournal.Clock owner)
            {
                var vm=new Sys4Vm();vm.StartRootScript(script,"SKIP_TEST.BIN");
                vm.TimerState.AttachNativeClock(owner.Bind(()=>0));vm.AttachNativeInputHost(owner.BindInput(()=>0,physical));
                vm.AttachNativeSkipInputPolicy(()=>{settingsReads++;return setting;},()=>42,
                    ()=>{registryWrites++;setting=rereadSetting;});
                vm.ExternalScriptResolver=id=>new Sys4ResolvedScript(id,"CALLBACK_SETTING.BIN",callback);
                vm.NativeHostFlagsA5198=0x08000000;vm.TextState.SetNativeField7207C(1);
                vm.TextState.ReadTextSkipEnabled=true;vm.TextState.NativeField59388=7;
                return vm;
            }
            var vm=Make(clock);vm.StepFrame(1);
            Check(vm.NativeInputCallbacks!.NativeField71F28==1&&vm.TryGetGlobalInteger(1,out var first)&&first==1,
                "neutral phase1 executes exactly one instruction");
            physical.CaptureKeyboard(16,256);vm.StepFrame(1);
            Check(vm.NativeInputCallbacks.NativeField71F28==2&&vm.TryGetGlobalInteger(2,out var second)&&second==2&&
                physical.QueuedKeyboardEdges==256,"confirm phase2 strips action but preserves queued keyboard edge");
            physical.CaptureKeyboard(0,0);var releaseTrace=vm.StepFrame(1);
            Check(registryWrites==1&&settingsReads==4&&vm.TextState.NativeField59388==0&&
                !vm.TextState.ReadTextSkipEnabled&&vm.NativeInputCallbacks.NativeField71F28==0&&
                physical.QueuedKeyboardEdges==0&&physical.EdgePollCount==1,"release flushes once then clears registry and rereads setting");
            if(rereadSetting==2)
            {
                Check(releaseTrace.ActiveScriptName=="CALLBACK_SETTING.BIN"&&vm.NativeHostCallbackActive&&
                    vm.TryGetGlobalInteger(3,out var third)&&third==3&&!vm.EngineTerminationRequested,
                    "reread2 replaces original instruction with reserved37 callback");
                vm.StepFrame(1);Check(!vm.NativeHostCallbackActive&&vm.NativeInputSlot==0,"callback sentinel returns to original PC");
                Check(vm.StepFrame(1).StopReason==Sys4VmStopReason.Completed,"original end executes once after callback return");
            }
            else Check(releaseTrace.StopReason==Sys4VmStopReason.Completed&&!vm.NativeHostCallbackActive,
                "reread1 resumes original instruction without settings callback");
            var polls=physical.HeldPollCount;var edges=physical.EdgePollCount;
            using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))journal.Write(writer,0);
            bytes.Position=0;WorkspaceHostClockJournal loaded;
            using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))loaded=WorkspaceHostClockJournal.Read(reader,0);
            setting=originalSetting;registryWrites=0;settingsReads=0;
            var replay=loaded.Replay();var restored=Make(replay);
            restored.StepFrame(1);restored.StepFrame(1);restored.StepFrame(1);
            if(rereadSetting==2){restored.StepFrame(1);restored.StepFrame(1);}
            replay.RequireConsumed();
            Check(restored.NativeInputCallbacks!.NativeField71F28==vm.NativeInputCallbacks.NativeField71F28&&
                restored.NativeHostFlagsA5198==vm.NativeHostFlagsA5198&&registryWrites==1&&settingsReads==4&&
                physical.HeldPollCount==polls&&physical.EdgePollCount==edges,
                "fresh actual-VM replay preserves phase/flags/registry/callback without physical input polls");
        }
        foreach(var playbackEnabled in new[]{0,1})
        {
            var physical=new Sys4NativeDeviceInput(false,false);var (_,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>{});
            var vm=new Sys4Vm();vm.StartRootScript(script,"SKIP_TEST.BIN");vm.TimerState.AttachNativeClock(clock.Bind(()=>0));
            vm.AttachNativeInputHost(clock.BindInput(()=>0,physical));vm.AttachNativeSkipInputPolicy(()=>0,()=>42,()=>{});
            vm.VoiceTextPlaybackState.SetNativeFields(0,0,73,2,0);vm.NativeHostFlagsA5198=0x08000000;
            vm.VoiceTextPlaybackState.NativeField14914=playbackEnabled;
            vm.StepFrame(1);
            Check((vm.NativeHostFlagsA5198&0x08000000)==0&&vm.VoiceTextPlaybackState.NativeField14930==73&&
                vm.VoiceTextPlaybackState.NativeField14918==2&&vm.AudioState.VoiceSoundId==(playbackEnabled==0?0:73)&&
                vm.VoiceTextPlaybackState.NativeField7209C==0,
                "unforced absent skip action restarts pending voice before instruction");
            var polls=physical.HeldPollCount;vm.StepFrame(1);
            Check(physical.HeldPollCount==polls,"direct non-skip instruction does not poll flagged family");
        }
        File.WriteAllText(Path.Combine(output,"native-skip-vm-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,
            scope="actual instruction-by-instruction skip phase/cancel, ordered physical flush, registry reread, reserved37 callback replacement and fresh serialized replay",
            remaining="reached post-instruction mouse-region managers, physical live capture, actual voice backend and GameSession/save migration"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
