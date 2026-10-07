using System.Text.Json;
using Kamidori.Scripting;

internal static class DelayedChannelContractTests
{
    public static void Run(Sys4Header header,string output)
    {
        var cases=0;
        void Check(bool condition,string message) { cases++; if(!condition) throw new InvalidOperationException(message); }
        var audio = new Sys4AudioState();
        var scheduler=audio.DelayedChannels;
        audio.Play(77,3);
        Check(audio.TryGetChannel(3,out var loaded) && !loaded.IsPlaying && audio.RestartCount==0,
            "Channel load prematurely starts playback.");
        Check(scheduler.Schedule(3,0,400,out _) && !audio.QueryChannelPlaying(3),"Scheduling starts playback early.");
        scheduler.Advance(100,audio);
        scheduler.Advance(499,audio);
        Check(!audio.QueryChannelPlaying(3) && scheduler.HasPendingWork,"Delayed channel started before threshold.");
        scheduler.Advance(500,audio);
        Check(audio.QueryChannelPlaying(3) && audio.RestartCount==1 && !scheduler.HasPendingWork && scheduler.DispatchCount==1,
            "Delayed restart threshold differs.");
        scheduler.Advance(501,audio);
        Check(audio.RestartCount==1,"Channel restarted twice.");
        scheduler.Schedule(3,1,10,out _);
        scheduler.Advance(510,audio);
        scheduler.Schedule(3,0,20,out _);
        scheduler.Advance(511,audio);
        scheduler.Advance(530,audio);
        Check(audio.RestartCount==1 && scheduler.GetSlot(3).Start==511,"Replacement retained old clock.");
        scheduler.Advance(531,audio);
        Check(audio.RestartCount==2 && audio.LastRestartLoopMode==0,"Replacement retained old loop mode.");
        foreach(var channel in new[]{0,9}) {
            audio.Play(80+channel,channel);
            Check(scheduler.Schedule(channel,1,0,out _),"Valid scheduling boundary rejected.");
        }
        scheduler.Advance(540,audio);
        Check(scheduler.LastDispatchChannels.SequenceEqual(new[]{0,9}) && audio.LastRestartChannel==9,
            "Channel service order differs.");
        foreach(var channel in new[]{10,12,int.MaxValue})
            Check(scheduler.Schedule(channel,0,0,out _) && !scheduler.HasPendingWork,"Native upper rejection scheduled work.");
        Check(!scheduler.Schedule(-1,0,0,out var error) && error!=null,"Unproved negative memory write accepted.");
        scheduler.Schedule(3,1,5,out _);
        scheduler.Advance(uint.MaxValue-2,audio);
        var before=audio.RestartCount;
        scheduler.Advance(1,audio);
        Check(audio.RestartCount==before,"Wraparound fired early.");
        scheduler.Advance(2,audio);
        Check(audio.RestartCount==before+1,"Wraparound threshold missed.");
        scheduler.Schedule(3,0,1,out _);
        scheduler.Advance(0,audio);
        scheduler.Advance(10,audio);
        Check(scheduler.GetSlot(3).Start==10 && scheduler.GetSlot(3).Active,"Zero sentinel was replaced by separate started flag.");
        var slots=scheduler.CaptureSlots();
        var resumedAudio=new Sys4AudioState();
        resumedAudio.Play(77,3);
        resumedAudio.DelayedChannels.RestoreSlots(slots,scheduler.HasPendingWork);
        resumedAudio.DelayedChannels.Advance(11,resumedAudio);
        scheduler.Advance(11,audio);
        Check(resumedAudio.RestartCount==1 && !resumedAudio.DelayedChannels.HasPendingWork && !scheduler.HasPendingWork,
            "Pending channel snapshot continuation differs.");
        scheduler.Schedule(3,1,10,out _);
        scheduler.Advance(20,audio);
        audio.Stop(3);
        Check(scheduler.GetSlot(3).Active,"Channel unload incorrectly cancels native pending restart.");
        audio.Play(99,3);
        scheduler.Advance(30,audio);
        Check(audio.TryGetChannel(3,out var replacement) && replacement.SoundId==99 && replacement.IsPlaying && replacement.LoopMode==1,
            "Pending restart captured old sound identity instead of channel ownership.");
        scheduler.Schedule(3,0,0,out _);
        audio.Stop(3);
        before=audio.RestartCount;
        scheduler.Advance(31,audio);
        Check(audio.RestartCount==before && !scheduler.HasPendingWork,"Missing channel creates sound or retains due work.");
        audio.Play(100,3);
        audio.SoundControlAvailable=false;
        scheduler.Schedule(3,0,0,out _);
        scheduler.Advance(32,audio);
        Check(!audio.QueryChannelPlaying(3) && !scheduler.HasPendingWork,"Disabled control starts channel.");
        scheduler.Schedule(3,0,-1,out _);
        scheduler.Advance(1,audio);
        scheduler.Advance(uint.MaxValue,audio);
        Check(scheduler.HasPendingWork,"Signed negative delay fired as immediate.");
        scheduler.Advance(0,audio);
        Check(!scheduler.HasPendingWork,"Unsigned maximal delay failed to dispatch.");

        static Sys4Argument Literal(int value)=>new(0,unchecked((uint)value));
        Sys4Script Script(params Sys4Argument[] args)=>new(header,new[]{
            new Sys4Instruction(60,0x2BF,"schedule",args),new Sys4Instruction(88,2,"return",Array.Empty<Sys4Argument>())},92);
        var vm=new Sys4Vm();
        vm.AudioState.Play(101,3);
        vm.Start(Script(Literal(3),Literal(1),Literal(0)));
        vm.StepFrame();
        Check(vm.AudioState.DelayedChannels.HasPendingWork && !vm.AudioState.QueryChannelPlaying(3) && vm.EntryControlState.Progress==7,
            "VM schedule starts inside instruction.");
        vm.NativeHostField635D8=1;
        vm.StepFrame();
        Check(!vm.AudioState.QueryChannelPlaying(3),"Suspended host services channel.");
        vm.NativeHostFlagsA5198=0x400;
        vm.StepFrame();
        Check(vm.AudioState.QueryChannelPlaying(3) && vm.AudioState.LastRestartLoopMode==1,"Host override failed channel dispatch.");
        var trace=vm.Run(Script(new Sys4Argument(97,0),new Sys4Argument(98,0),new Sys4Argument(99,0)));
        Check(trace.StopReason==Sys4VmStopReason.InvalidOperand && trace.StopLabel.Contains("0x63"),"Channel operands not read 3 first.");
        trace=vm.Run(Script(new Sys4Argument(97,0),new Sys4Argument(98,0),Literal(0)));
        Check(trace.StopReason==Sys4VmStopReason.InvalidOperand && trace.StopLabel.Contains("0x62"),"Channel operands not read 2 before 1.");
        trace=vm.Run(Script(Literal(10),Literal(0),Literal(0)));
        Check(trace.StopReason==Sys4VmStopReason.Completed && vm.AudioState.DelayedChannels.UpperBoundRejectedCount==1,
            "Opcode failed instead of ignoring native upper-bound return.");
        File.WriteAllText(Path.Combine(output,"delayed-channel-contracts.json"),JsonSerializer.Serialize(new{status="PASS",cases},
            new JsonSerializerOptions{WriteIndented=true}));
    }
}
