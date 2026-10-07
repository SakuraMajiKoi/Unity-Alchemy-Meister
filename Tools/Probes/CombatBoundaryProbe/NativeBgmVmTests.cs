using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeBgmVmTests
{
    private sealed class Backend : ISys4NativeBgmFadeBackend
    {
        internal int Base=7500,Physical=7500,Calls,Starts,Stops;internal bool Playing=true;
        public int ReadStoredBaseVolume(){Calls++;return Base;}
        public void SetBaseAndPhysicalVolume(int volume){Calls++;Base=Physical=volume;}
        public void StoreBaseVolume(int volume){Calls++;Base=volume;}
        public void ApplyPhysicalVolume(int volume){Calls++;Physical=volume;}
        public void Start(int soundId,int loopMode){Calls++;Starts++;Playing=true;}
        public bool IsPlaying(){Calls++;return Playing;}
        public void Stop(){Calls++;Stops++;Playing=false;}
    }
    internal static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native BGM VM: "+name);}
        static Sys4Argument L(int value)=>new(0,unchecked((uint)value));
        foreach(var target in new[]{0,5000})
        {
            var script=new Sys4Script(header,new[]{
                new Sys4Instruction(60,0xB7,"play",new[]{L(29)}),
                new Sys4Instruction(72,0xC2,"fade",new[]{L(target),L(1000)}),
                new Sys4Instruction(92,0xB7,"restart-retained",new[]{L(0)}),
                new Sys4Instruction(104,0xB8,"stop",Array.Empty<Sys4Argument>()),
                new Sys4Instruction(108,2,"end",Array.Empty<Sys4Argument>())},112);
            uint host=1000;var backend=new Backend();var voiceQueries=0;
            var (journal,clock)=WorkspaceHostClockJournal.Record(0,0,()=>host,_=>throw new Exception("unexpected sleep"));
            Sys4Vm Make(WorkspaceHostClockJournal.Clock source)
            {
                var vm=new Sys4Vm();vm.StartRootScript(script,"BGM_TEST.BIN");
                vm.TimerState.AttachNativeClock(source.Bind(()=>0));
                vm.AttachNativeBgmBackend(source.BindBgm(()=>0,backend),
                    ()=>source.VoiceEnded(0,()=>{voiceQueries++;return true;}));
                return vm;
            }
            var vm=Make(clock);vm.StepFrame(1);
            Check(backend.Starts==1&&vm.AudioState.BgmSoundId==29,"actual VM B7 backend start");
            vm.StepFrame(1);
            Check((vm.NativeHostFlagsA5198&0x200)!=0&&vm.AudioState.BgmSoundId==(target==0?0:29),"actual VM C2 desired track and native200");
            host=1010;vm.StepFrame(0);
            Check(vm.AudioState.BgmFadeProgress==0&&backend.Physical==7500,"actual VM strict deadline equality leaves gain untouched");
            host=1011;vm.StepFrame(0);
            Check(vm.AudioState.BgmFadeProgress==1&&backend.Physical==(target==0?7425:7462)&&backend.Base==7500,"actual VM manager first tick applies exact gain");
            Check(vm.AudioState.TryGetNativeVolumeBank(1,out var stored)&&stored==7500,
                "native music getter aliases recorded stored base, not stale logical bank or faded physical gain");
            host=2001;vm.StepFrame(0);
            Check(vm.AudioState.BgmFadeProgress==100&&(vm.NativeHostFlagsA5198&0x200)==0&&
                backend.Physical==(target==0?0:3750)&&backend.Stops==(target==0?1:0),"actual VM manager completion and native stop");
            vm.StepFrame(1);
            Check(backend.Starts==(target==0?1:2)&&vm.AudioState.BgmSoundId==(target==0?0:29),"actual VM zero retained-track request");
            vm.StepFrame(1);
            Check(!backend.Playing&&vm.AudioState.BgmSoundId==0&&backend.Base==7500,"actual VM B8 stops rather than just clears fade flag");
            var calls=backend.Calls;
            using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))journal.Write(writer,0);
            bytes.Position=0;WorkspaceHostClockJournal loaded;
            using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))loaded=WorkspaceHostClockJournal.Read(reader,0);
            var replay=loaded.Replay();var restored=Make(replay);
            restored.StepFrame(1);restored.StepFrame(1);restored.StepFrame(0);restored.StepFrame(0);
            Check(restored.AudioState.TryGetNativeVolumeBank(1,out var replayStored)&&replayStored==7500,
                "fresh replay base getter consumes exact backend observation without physical query");
            restored.StepFrame(0);restored.StepFrame(1);restored.StepFrame(1);replay.RequireConsumed();
            Check(restored.AudioState.BgmSoundId==vm.AudioState.BgmSoundId&&
                restored.AudioState.BgmFadeProgress==vm.AudioState.BgmFadeProgress&&
                restored.AudioState.LastBgmAppliedVolume==vm.AudioState.LastBgmAppliedVolume&&
                restored.NativeHostFlagsA5198==vm.NativeHostFlagsA5198&&restored.TimerState.VirtualTimeMilliseconds==vm.TimerState.VirtualTimeMilliseconds&&
                backend.Calls==calls&&voiceQueries==0,"fresh actual-VM serialized replay matches audio/time/flags without host audio effects");
        }
        {
            uint host=1000;var backend=new Backend();
            var (journal,clock)=WorkspaceHostClockJournal.Record(0,0,()=>host,_=>throw new Exception("unexpected sleep"));
            Sys4AudioState Make(WorkspaceHostClockJournal.Clock source)
            {
                var state=new Sys4AudioState();state.AttachNativeBgmBackend(source.BindBgm(()=>0,backend),
                    new Sys4TransitionState(),()=>0);return state;
            }
            var state=Make(clock);
            Check(!state.TrySetNativeVolumeBank(5,100)&&backend.Calls==0,"invalid bank rejects before backend effect");
            Check(state.TrySetNativeVolumeBank(1,6000)&&backend.Base==6000&&backend.Physical==6000,
                "native normal music setter updates both stored and physical base");
            state.NativeBgm!.ApplyPhysicalVolume(3000);
            Check(state.TryGetNativeVolumeBank(1,out var stored)&&stored==6000&&backend.Physical==3000,
                "fade update retains configured stored base");
            Check(state.TrySetNativeVolumeBank(1,5000)&&backend.Base==5000&&backend.Physical==5000,
                "explicit normal setter applies gain even after prior fade");
            var calls=backend.Calls;
            using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))journal.Write(writer,0);
            bytes.Position=0;WorkspaceHostClockJournal loaded;
            using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))loaded=WorkspaceHostClockJournal.Read(reader,0);
            var replay=loaded.Replay();var restored=Make(replay);
            restored.TrySetNativeVolumeBank(1,6000);restored.NativeBgm!.ApplyPhysicalVolume(3000);
            Check(restored.TryGetNativeVolumeBank(1,out var read)&&read==6000,"replay preserves stored/physical distinction");
            restored.TrySetNativeVolumeBank(1,5000);replay.RequireConsumed();
            Check(backend.Calls==calls&&restored.VolumeBankWriteCount==state.VolumeBankWriteCount,
                "native base setter/getter replay performs zero physical backend calls");
        }
        var unrecorded=new Sys4Vm();
        try{unrecorded.AttachNativeBgmBackend(new Backend(),()=>true);throw new Exception("unrecorded backend accepted");}
        catch(InvalidOperationException){checks++;}
        File.WriteAllText(Path.Combine(output,"native-bgm-vm-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,
            scope="actual VM B7/C2/B8 with recorded backend, strict periodic gain, retained track-zero restart, stop and device-free fresh replay",
            remaining="instruction-level reached manager scheduling, physical Unity PCM/voice owner and versioned GameSession migration"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
