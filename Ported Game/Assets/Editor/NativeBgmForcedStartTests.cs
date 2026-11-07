using System;
using System.IO;
using Kamidori.Scripting;

internal static class NativeBgmForcedStartTests
{
    private sealed class Backend:ISys4NativeBgmFadeBackend
    {
        internal int Starts,Stops,Applies,Track,Mode,Base=10000,Physical=10000;internal bool Playing;
        public int ReadStoredBaseVolume()=>Base;
        public void SetBaseAndPhysicalVolume(int value){Base=Physical=value;}
        public void StoreBaseVolume(int value)=>Base=value;
        public void ApplyPhysicalVolume(int value){Physical=value;Applies++;}
        public void Start(int track,int mode){Starts++;Track=track;Mode=mode;Playing=true;}
        public bool IsPlaying()=>Playing;
        public void Stop(){Stops++;Playing=false;}
    }
    internal static void Run(string output)
    {
        var checks=0;void Check(bool condition,string message){checks++;if(!condition)throw new InvalidOperationException("Native B9: "+message);}
        var backend=new Backend();var fade=new Sys4NativeBgmFade(backend);
        fade.ForcePlay(36,0);fade.Start(4000,1);fade.Advance(49);
        Check(fade.Progress==50&&fade.SourceFactor==10000&&fade.TargetFactor==4000&&backend.Physical==7000,"authored prior fade establishes known progress/factors/gain");
        fade.ForcePlay(36,0);Check(backend.Starts==2&&fade.SourceFactor==10000&&fade.TargetFactor==10000&&fade.Control410==0&&fade.Progress==50&&fade.Step==1,"same B9 always restarts/resets factors410, preserves418/41C");
        Check(backend.Physical==7000&&backend.Applies==1,"forced helper does not invent a separate physical gain command");
        backend.Playing=false;fade.ForcePlay(36,0);Check(backend.Starts==3&&backend.Playing,"finished one-shot restarts same retained identity");
        fade.ForcePlay(0,0);Check(backend.Starts==4&&backend.Track==36&&fade.DesiredTrack==36,"zero operand uses retained track");
        var emptyBackend=new Backend();var emptyFade=new Sys4NativeBgmFade(emptyBackend);emptyFade.ForcePlay(0,0);
        Check(emptyBackend.Starts==0&&emptyBackend.Stops==1&&emptyFade.DesiredTrack==0&&emptyFade.LoopMode==0,"zero without retained track stops, not fabricated playback");
        fade.Play(36,1);fade.Start(4000,1);fade.Advance(49);var startsBefore=backend.Starts;fade.Play(36,1);
        Check(backend.Starts==startsBefore&&fade.TargetFactor==4000&&fade.Progress==50,"BF/469E90 equal nonzero track/mode reuses and preserves factors");
        var headerBytes=new byte[60];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(headerBytes,0);headerBytes[32]=28;var header=Sys4Header.Parse(headerBytes);
        foreach(var opcode in new uint[]{0xb7,0xb9,0xbf})
        foreach(var canonical in new[]{false,true})
        foreach(var invalid in new[]{false,true})
        {
            var operand=new Sys4Argument(invalid?0xfeu:0u,36);
            var script=new Sys4Script(header,new[]{new Sys4Instruction(60,opcode,"numeric-bgm",new[]{operand}),new Sys4Instruction(72,2,"exit",Array.Empty<Sys4Argument>())},76);
            var vm=new Sys4Vm();vm.EnableNativeInputBankShadow();vm.StartRootScript(script,"NUMERIC_BGM.BIN");if(canonical)vm.InitializeNativeInitialRootRun();
            var physical=new Backend();vm.AudioState.AttachNativeBgmBackend(physical,vm.TransitionState,()=>1000u);
            var mode=opcode==0xb9?0:1;vm.AudioState.PlayBgm(36,mode);vm.AudioState.NativeBgm!.Start(4000,1);vm.AudioState.NativeBgm.Advance(49);
            vm.TransitionState.SetNativeControlFlag(0x200);var played=vm.StepFrame();
            Check(played.StopReason==(invalid?Sys4VmStopReason.InvalidOperand:Sys4VmStopReason.Completed),"exact operand error/termination boundary");
            Check(((vm.NativeHostFlagsA5198&0x200)!=0)==(invalid&&!canonical),"canonical prior fade completes before operand error; legacy fixture retains its policy");
            Check(vm.EntryControlState.Progress==(invalid&&!canonical?0:3),"native progress precedes operand evaluation");
            var forced=canonical&&!invalid&&(opcode==0xb7||opcode==0xb9);
            Check(physical.Starts==(forced?2:1)&&vm.AudioState.BgmBackendStartCount==(forced?2:1),"native B7/B9 force same-track backend start, BF retains reuse");
            Check(vm.AudioState.NativeBgm.TargetFactor==(forced?10000:4000)&&vm.AudioState.NativeBgm.SourceFactor==(invalid&&!canonical?10000:forced?10000:4000),"factors reflect fade completion before force/reuse/error");
            Check(vm.AudioState.NativeBgm.Progress==(invalid&&!canonical?50:100),"forced play preserves known completed fade progress");
        }
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output,"native-bgm-forced364-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"scope\":\"Native B7/B9 forced helper versus BF reuse, progress/fade-before-operand order and explicit legacy fixture distinction.724corrects historical364B7 expectation from pinned41E350/46A1F0. Pure fake-backend contracts only; no physical PCM/native TITLE/audio/save/production/gameplay acceptance.\"}");
    }
}
