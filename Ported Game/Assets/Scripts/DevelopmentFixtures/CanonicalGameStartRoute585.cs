#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// Pure continuation of the existing CanonicalSessionUnityProbe phases13..15.
// Capability callback must install the SAME prepared session Creator/Keys policy.
// Input sink stages the next GameSession snapshot. No tick/present/clock owner.
internal sealed class CanonicalGameStartRoute585
{
    internal enum Stage { NotStarted, Hover, Press, Release, Complete, Failed }
    private readonly Sys4Vm vm;
    private readonly Action<Sys4InputSnapshot> stageInput;
    private readonly Action enableCreation;
    private readonly Func<int> callbacks;
    private readonly Func<uint> flags;
    private readonly int callbackLimit,releaseLimit;
    private int callbackMark,waits;
    internal Stage Current{get;private set;}
    internal int X{get;private set;}internal int Y{get;private set;}
    internal bool Completed=>Current==Stage.Complete;
    internal bool IsOwnedByVm(Sys4Vm candidate)=>ReferenceEquals(vm,candidate);
    internal int LastCallbackCount{get;private set;}
    internal int ReleaseCallbackMark{get;private set;}
    internal int ReleaseCallbackWaits{get;private set;}
    internal int ReleaseTransitionWaits{get;private set;}
    internal readonly List<string> Events=new();
    internal CanonicalGameStartRoute585(Sys4Vm vm,Action<Sys4InputSnapshot> stageInput,Action enableCreation,
        int callbackPassLimit,int releasePassLimit,Func<int>? callbacks=null,Func<uint>? flags=null)
    {
        this.vm=vm??throw new ArgumentNullException(nameof(vm));this.stageInput=stageInput??throw new ArgumentNullException(nameof(stageInput));
        this.enableCreation=enableCreation??throw new ArgumentNullException(nameof(enableCreation));
        if(callbackPassLimit<=0||releasePassLimit<=0)throw new ArgumentOutOfRangeException(nameof(callbackPassLimit));
        callbackLimit=callbackPassLimit;releaseLimit=releasePassLimit;this.callbacks=callbacks??(()=>vm.TimerState.CallbackDispatchCount);this.flags=flags??(()=>vm.NativeHostFlagsA5198);
    }
    private static void Require(bool value,string message){if(!value)throw new InvalidOperationException("GameStart585: "+message);}
    private int L(uint i)=>vm.TryGetLocalInteger(i,out var value)?value:throw new InvalidOperationException("Required GAMESTART local unavailable: "+i.ToString("X"));
    // Existing authored menu inset/latch reads use initialized-bank zero for
    // unwritten locals (same Lz/Z policy as the verified route fixture).
    private int Z(uint i)=>vm.TryGetLocalInteger(i,out var value)?value:0;
    private void Input(bool down)=>stageInput(new Sys4InputSnapshot(true,down,false,false,X,Y));
    internal void BeginFromVerifiedMenu(CanonicalStartupRoute583 startup,Sys4VmTrace trace)
    {
        Require(Current==Stage.NotStarted,"controller start is one-shot");Current=Stage.Failed;
        Require(startup!=null&&startup.Completed&&startup.IsOwnedByVm(vm),"same VM completed startup controller required");
        Require(trace.ActiveScriptName=="GAMESTART.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,0xc34)&&flags()==0,"verified GAMESTART menu boundary required");
        Require(!vm.InputState.PhysicalLeftButtonDown&&!vm.InputState.PhysicalRightButtonDown&&vm.InputState.HeldActionMask==0,"all buttons/actions must be up");
        var count=L(0);Require(count==37,"authored37item menu required");
        var ins=new[]{Z(1),Z(2),Z(3),Z(4)};
        int R(int i)=>L((uint)(5+i));int PX(int i)=>L((uint)(0x195+i));int PY(int i)=>L((uint)(0x1f9+i));
        X=PX(0)+((R(0)-ins[1])+(R(1)-ins[0]))/2;Y=PY(0)+((R(2)-ins[3])+(R(3)-ins[2]))/2;
        bool Inside(int i)=>X-PX(i)>=R(4*i)-ins[1]&&X-PX(i)<=R(4*i+1)-ins[0]&&Y-PY(i)>=R(4*i+2)-ins[3]&&Y-PY(i)<=R(4*i+3)-ins[2];
        Require(Inside(0),"derived point must hit Start");for(int i=1;i<count;i++)Require(!Inside(i),"Start point overlaps another entry");
        enableCreation();Events.Add("same-session-creation-enabled");LastCallbackCount=callbackMark=callbacks();Input(false);Current=Stage.Hover;Events.Add("start-hover-staged");
    }
    internal bool Step(Sys4VmTrace trace)
    {
        if(Completed)return true;
        Require(Current is not (Stage.NotStarted or Stage.Failed),"controller unavailable or previously failed");
        try{return StepCore(trace);}catch{Current=Stage.Failed;throw;}
    }
    private bool StepCore(Sys4VmTrace trace)
    {
        Require(trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal trace");
        if(CanonicalRoutePass570.IsEmptyShortSleepPoll(trace)||Sys4CanonicalMovieStack.IsBlockedHostPass(trace))return false;
        Require(trace.ActiveScriptName=="GAMESTART.BIN","selection must stay in GAMESTART");
        LastCallbackCount=callbacks();
        if(Current is Stage.Hover or Stage.Press)
        {
            if(LastCallbackCount==callbackMark){Require(++waits<=callbackLimit,"callback administrative pass guard exceeded");return false;}
            if(Current==Stage.Hover)
            {
                Require(Z(0x3f5)==0&&Z(0x3ed)==X&&Z(0x3ee)==Y&&Z(0x3f4)==0,"authored Start hover latch required");
                callbackMark=LastCallbackCount;waits=0;Input(true);Current=Stage.Press;Events.Add("start-press-staged");return false;
            }
            Require((Z(0x3f2)&1)==1&&Z(0x3f4)==0,"authored Start press latch required");
            ReleaseCallbackMark=LastCallbackCount;Input(false);Current=Stage.Release;Events.Add("start-release-staged");return false;
        }
        if(trace.StopLabel!="native-transition-requested")
        {
            // Await the next native callback separately from the postcallback
            // transition guard.16unpaced authored1ms waits need not deliver a
            // mouse callback with its authored50ms interval. Neither bound is
            // native duration evidence; old paced phase15gate stays separate.
            if(LastCallbackCount==ReleaseCallbackMark&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,0xc34))
                Require(++ReleaseCallbackWaits<=callbackLimit,"release callback administrative pass guard exceeded");
            else Require(++ReleaseTransitionWaits<=releaseLimit,"release administrative pass guard exceeded");
            return false;
        }
        Require(trace.StopOpcode==0x24&&trace.StopByteOffset==0x67ac,"authored Start transition0x24@67AC required");
        Require(Z(0x3f4)==1&&Z(0x3f7)==0,"authored Start release latch required");
        Current=Stage.Complete;Events.Add("start-transition-requested");return true;
    }
}
}
