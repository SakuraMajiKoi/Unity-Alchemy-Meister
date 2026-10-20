#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// Pure fixture continuation of CanonicalSessionUnityProbe phases8..12, starting
// at the already verified exclusive TITLE item0 hover. It never ticks, presents,
// changes VM state or advances time. The caller stages next input for GameSession.
internal sealed class CanonicalStartupRoute583
{
    internal enum Stage { NotStarted, TitlePress, TitleRelease, Transition, GameStartIdle, Complete }
    private readonly Sys4Vm vm;
    private readonly Action<Sys4InputSnapshot> stageInput;
    private readonly Func<int> callbacks,transitionFrames;
    private readonly Func<uint> flags;
    private readonly int callbackPassLimit;
    private readonly int menuIdlePasses;
    private int x,y,callbackMark,callbackWaits,lastTransitionFrame,transitionPresentations;
    internal Stage Current{get;private set;}
    internal int GameStartIdlePasses{get;private set;}
    internal readonly List<string> Events=new();
    internal bool Completed=>Current==Stage.Complete;
    internal bool IsOwnedByVm(Sys4Vm candidate)=>ReferenceEquals(vm,candidate);

    // Administrative callback count is explicit: the old paced Editor used64;
    // the existing table-click fixture uses4000. Neither is native timing.
    internal CanonicalStartupRoute583(Sys4Vm vm,Action<Sys4InputSnapshot> stageInput,int callbackPassLimit,
        Func<int>? callbacks=null,Func<uint>? flags=null,Func<int>? transitionFrames=null,int menuIdlePasses=64)
    {
        this.vm=vm??throw new ArgumentNullException(nameof(vm));
        this.stageInput=stageInput??throw new ArgumentNullException(nameof(stageInput));
        if(callbackPassLimit<=0)throw new ArgumentOutOfRangeException(nameof(callbackPassLimit));
        if(menuIdlePasses<=0)throw new ArgumentOutOfRangeException(nameof(menuIdlePasses));
        this.callbackPassLimit=callbackPassLimit;this.menuIdlePasses=menuIdlePasses;
        this.callbacks=callbacks??(()=>vm.TimerState.CallbackDispatchCount);
        this.flags=flags??(()=>vm.NativeHostFlagsA5198);
        this.transitionFrames=transitionFrames??(()=>vm.NativeTargetTransition?.FrameCount??throw new InvalidOperationException("Native transition owner required."));
    }
    private static void Require(bool value,string message){if(!value)throw new InvalidOperationException("Startup583: "+message);}
    private int L(uint index)=>vm.TryGetLocalInteger(index,out var value)?value:throw new InvalidOperationException("Required authored local unavailable: "+index.ToString("X"));
    private void Input(bool down)=>stageInput(new Sys4InputSnapshot(true,down,false,false,x,y));
    private static bool TitleWait(Sys4VmTrace trace)=>trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052);
    internal void BeginFromVerifiedTitleHover(Sys4VmTrace trace,int x,int y)
    {
        Require(Current==Stage.NotStarted,"controller start is one-shot");Require(TitleWait(trace),"verified TITLE idle hover boundary required");
        Require(L(0x31)==0&&L(0x32)==0&&L(0x33)==0&&L(0x35)==0&&L(0x39)==x&&L(0x3a)==y,"verified item0 hover locals required");
        Require(!vm.InputState.PhysicalLeftButtonDown&&!vm.InputState.PhysicalRightButtonDown&&vm.InputState.HeldActionMask==0,"hover begins with all buttons/actions up");
        this.x=x;this.y=y;callbackMark=callbacks();Input(true);Current=Stage.TitlePress;Events.Add("title-press-staged");
    }
    internal bool Step(Sys4VmTrace trace)
    {
        if(Completed)return true;
        Require(Current!=Stage.NotStarted,"controller must begin at verified hover");
        Require(trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal VM trace: "+trace.StopReason+":"+trace.StopLabel);
        if(CanonicalRoutePass570.IsEmptyShortSleepPoll(trace)||Sys4CanonicalMovieStack.IsBlockedHostPass(trace))return false;
        switch(Current)
        {
            case Stage.TitlePress:
                Require(TitleWait(trace),"press callback must stay in authored TITLE idle loop");
                if(callbacks()==callbackMark){WaitCallback();return false;}
                Require((L(0x35)&1)==1&&L(0x31)==0,"authored TITLE press latch required");
                callbackMark=callbacks();callbackWaits=0;Input(false);Current=Stage.TitleRelease;Events.Add("title-release-staged");return false;
            case Stage.TitleRelease:
                if(CanonicalRoutePass570.IsMenuCallbackWait(trace,callbacks()-callbackMark,1052))
                {Require(TitleWait(trace),"release callback wait must remain in TITLE");WaitCallback();return false;}
                Require(trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopLabel=="native-transition-requested"&&trace.StopOpcode==0x25&&trace.StopByteOffset==0xac8&&trace.ActiveScriptName=="GAMESTART.BIN"&&trace.ExternalScriptDepth==2,"authored GAMESTART transition0x25@AC8/depth2 required");
                lastTransitionFrame=transitionFrames();Current=Stage.Transition;Events.Add("gamestart-transition-requested");return false;
            case Stage.Transition:
                var frames=transitionFrames();Require(frames>=lastTransitionFrame,"transition owner frame epoch changed");
                transitionPresentations+=frames-lastTransitionFrame;lastTransitionFrame=frames;
                // Count observed transition presentations, not unpaced polling.
                // Existing phase11guard400 retained;90s/host-pass guards belong to caller.
                Require(transitionPresentations<=400,"transition presentation guard exceeded");
                if((flags()&8)==0){Current=Stage.GameStartIdle;Events.Add("gamestart-transition-complete");}
                return false;
            case Stage.GameStartIdle:
                Require(trace.ActiveScriptName=="GAMESTART.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,0xc34),"authored GAMESTART idle0xC34 required");
                Require(flags()==0,"GAMESTART idle host flags must be clear");
                if(++GameStartIdlePasses==menuIdlePasses)
                {Require(flags()==0,"GAMESTART idle host flags must be clear");Current=Stage.Complete;Events.Add("gamestart-menu-idle"+menuIdlePasses);return true;}
                return false;
            default:throw new InvalidOperationException("Unexpected startup fixture stage.");
        }
    }
    private void WaitCallback(){if(++callbackWaits>callbackPassLimit)throw new InvalidOperationException("Startup583 callback administrative pass guard exceeded.");}
}
}
