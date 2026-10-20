#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// Existing route phases16..17, staged pointer input and queued native device
// edges remain distinct. Owns only its ManagedInstruction subscription.
internal sealed class CanonicalFieldArrival586:IDisposable
{
    internal enum Stage { NotStarted, Fade, Continuation, Complete, Failed }
    private readonly Sys4Vm vm;
    private readonly Sys4ResolvedScript aim;
    private readonly Action<Sys4InputSnapshot> stageInput;
    internal CanonicalMessageInput586 Messages{get;}
    private readonly Func<uint> flags;
    private readonly Func<int> frames;
    private bool disposed,subscribed;
    private int lastFrame,presentations;
    internal Stage Current{get;private set;}
    internal bool Completed=>Current==Stage.Complete;
    internal bool AimPressed{get;private set;}internal bool AimLatched{get;private set;}internal bool AimReleased{get;private set;}
    internal int AimPolls{get;private set;}internal int MessageWaits=>Messages.Waits;internal int MessageClicks=>Messages.Clicks;
    internal int ContinuationPasses{get;private set;}
    internal int PassiveNarrativePolls{get;private set;}
    internal bool SubscriptionActive=>subscribed;
    internal readonly List<string> Events=new();
    internal CanonicalFieldArrival586(Sys4Vm vm,Sys4ResolvedScript aim,Action<Sys4InputSnapshot> stageInput,Action<bool> queueLeftEdge,
        Func<uint>? flags=null,Func<int>? transitionFrames=null,int firstMessagePendingPasses=40,int laterMessagePendingPasses=2)
    {
        this.vm=vm??throw new ArgumentNullException(nameof(vm));this.aim=aim??throw new ArgumentNullException(nameof(aim));
        this.stageInput=stageInput??throw new ArgumentNullException(nameof(stageInput));Messages=new CanonicalMessageInput586(down=>{queueLeftEdge(down);Events.Add(down?"message-edge-down":"message-edge-up");},firstMessagePendingPasses,laterMessagePendingPasses);
        if(queueLeftEdge==null)throw new ArgumentNullException(nameof(queueLeftEdge));
        Require(aim.NumericId==17524,"prepared AIM resource17524 required");
        Require(!Sys4Vm.IsNativeIntegerKernelOpcode(0x135),"AIM latch must be observed on managed path");
        this.flags=flags??(()=>vm.NativeHostFlagsA5198);frames=transitionFrames??(()=>vm.NativeTargetTransition?.FrameCount??throw new InvalidOperationException("Native transition owner required."));
    }
    private static void Require(bool value,string message){if(!value)throw new InvalidOperationException("FieldArrival586: "+message);}
    internal void BeginFromStartRequest(CanonicalGameStartRoute585 start,Sys4VmTrace trace)
    {
        Require(!disposed&&Current==Stage.NotStarted,"controller start is one-shot or disposed");Current=Stage.Failed;
        Require(start!=null&&start.Completed&&start.IsOwnedByVm(vm),"sameVM completed Start controller required");
        Require(trace.ActiveScriptName=="GAMESTART.BIN"&&trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopLabel=="native-transition-requested"&&trace.StopOpcode==0x24&&trace.StopByteOffset==0x67ac,"exact Start transition request required");
        lastFrame=frames();vm.ManagedInstruction+=ObserveInstruction;subscribed=true;Current=Stage.Fade;Events.Add("start-fade-requested");
    }
    private void ObserveInstruction(Sys4Script script,Sys4Instruction instruction)
    {
        if(disposed||Current!=Stage.Continuation||!AimPressed||AimReleased||AimLatched)return;
        if(ReferenceEquals(script,aim.Script)&&instruction.Opcode==0x135&&instruction.ByteOffset is 0x488 or 0x538&&
            aim.Script.TryGetInstruction(instruction.ByteOffset,out var actual)&&ReferenceEquals(actual,instruction))
        {AimLatched=true;Events.Add("aim-instruction-latched");}
    }
    internal bool Step(Sys4VmTrace trace)
    {
        if(Completed)return true;
        Require(!disposed&&Current is not (Stage.NotStarted or Stage.Failed),"controller unavailable or failed");
        try{return StepCore(trace);}catch{Current=Stage.Failed;Detach();throw;}
    }
    private bool StepCore(Sys4VmTrace trace)
    {
        Require(trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal trace");
        if(CanonicalRoutePass570.IsEmptyShortSleepPoll(trace)||Sys4CanonicalMovieStack.IsBlockedHostPass(trace))return false;
        if(Current==Stage.Fade)
        {
            var value=frames();Require(value>=lastFrame,"transition frame epoch changed");presentations+=value-lastFrame;lastFrame=value;
            // Historical2000paced-pass bound becomes observed presentations;
            // caller retains elapsed/host ceilings, this is not native timing.
            Require(presentations<=2000,"fade presentation guard exceeded");
            if((flags()&8)==0){Current=Stage.Continuation;Events.Add("start-fade-complete");}
            return false;
        }
        if(CanonicalRoutePass570.IsPassiveNarrativePoll(trace)){PassiveNarrativePolls++;return false;}
        Require(++ContinuationPasses<=40000,"FIELD continuation administrative guard exceeded");
        // Existing message fixture profile: first prompt40pending host passes,
        // later prompts2. These are injected input choices, not native durations.
        Messages.Observe(trace);
        if(trace.ActiveScriptName=="AIM.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,0x3fc)&&!AimReleased)
        {
            AimPolls++;vm.InputState.ReadPosition(out var x,out var y);
            if(!AimPressed){stageInput(new Sys4InputSnapshot(true,true,false,false,x,y));AimPressed=true;Events.Add("aim-press-staged");}
            else if(AimLatched){stageInput(new Sys4InputSnapshot(true,false,false,false,x,y));AimReleased=true;Events.Add("aim-release-staged");}
            else Require(AimPolls<=2000,"AIM latch guard exceeded");
        }
        if(AimReleased&&trace.ActiveScriptName=="FIELD.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,0x5284))
        {Current=Stage.Complete;Detach();Events.Add("field-arrived");return true;}
        return false;
    }
    private void Detach(){if(!subscribed)return;vm.ManagedInstruction-=ObserveInstruction;subscribed=false;}
    public void Dispose(){if(disposed)return;disposed=true;Detach();}
}
}
