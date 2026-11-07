#nullable enable
using System;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Reuses583 native TITLE item0 input/transition/menu-idle controller. No raw
// globals, PC redirects, map binding, helper execution or scene admission.
internal sealed class CanonicalSharedMenu926
{
    //925 exact GAMESTART source/Readable/native1A3 contracts; semantic ending
    //names deliberately remain unknown. These are authored metadata roles.
    internal const uint MenuGateC=0x320C,MenuValueD=0x320D,CarryoverGate=0x320E,SelectionMask=0x320F,SecondarySelectionMask=0x321E,CurrentMenuMask=0x3D401F;
    private readonly Sys4CanonicalBootstrapClient client;
    private readonly Action<Sys4InputSnapshot> input;
    private CanonicalStartupRoute583? route;
    private CanonicalSharedOptions927? options927;
    private readonly Func<int> publications;
    internal System.Collections.Generic.IReadOnlyList<string> OptionEvents927=>options927?.Events??throw new InvalidOperationException("Option proof not started.");
    private int stage,x,y,callback;
    internal bool Completed{get;private set;}
    internal int StoredC{get;private set;}
    internal int StoredD{get;private set;}
    internal int StoredE{get;private set;}
    internal int StoredMask{get;private set;}
    internal int CallerMask{get;private set;}
    internal int ExpectedE=> (unchecked((uint)StoredMask)&~unchecked((uint)CallerMask))!=0?0:StoredE;
    internal CanonicalSharedMenu926(Sys4CanonicalBootstrapClient client,Action<Sys4InputSnapshot> input,Func<int> publications)
    {this.client=client??throw new ArgumentNullException(nameof(client));this.input=input??throw new ArgumentNullException(nameof(input));this.publications=publications??throw new ArgumentNullException(nameof(publications));}
    private static void Require(bool value,string why){if(!value)throw new InvalidOperationException("Shared926: "+why);}
    internal void Observe(Sys4VmTrace trace)
    {
        if(Completed)return;
        var vm=client.Prepared.Core.Vm;
        if(route!=null)
        {
            if(!route.Completed&&!route.Step(trace))return;
            options927??=new CanonicalSharedOptions927(vm,input,publications);
            options927.Observe(trace);if(!options927.Completed)return;
            int Global(uint key)=>vm.TryGetGlobalInteger(key,out int value)?value:throw new InvalidOperationException("Shared926 missing observed global "+key.ToString("X"));
            Require(Global(MenuGateC)==StoredC&&Global(MenuValueD)==StoredD&&Global(CarryoverGate)==ExpectedE,"authored original shared values and mask gate");
            Require(Global(CurrentMenuMask)==CallerMask,"authored current mask restored after shared comparison");
            Require(Global(SelectionMask)==0&&Global(SecondarySelectionMask)==0,"authored fresh menu selection masks");
            Require(Shared(MenuGateC)==StoredC&&Shared(MenuValueD)==StoredD&&Shared(CarryoverGate)==StoredE&&Shared(CurrentMenuMask)==StoredMask,"menu application preserves selected shared records");
            Require(client.Game.HasCanonicalSession,"same canonical live session"); // Unity observer separately requires a complete owned frame.
            Completed=true;return;
        }
        if(trace.ActiveScriptName!="TITLE.BIN"||!CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052))return;
        if(CanonicalRoutePass570.IsEmptyShortSleepPoll(trace)||Sys4CanonicalMovieStack.IsBlockedHostPass(trace)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace))return;
        int L(uint key)=>vm.TryGetLocalInteger(key,out int value)?value:throw new InvalidOperationException("Shared926 missing authored Title local");
        if(stage==0)
        {
            for(uint n=0x24;n<0x28;n++)Require(!vm.TryGetLocalInteger(n,out _),"authored Title insets remain unwritten");
            StoredC=Shared(MenuGateC);StoredD=Shared(MenuValueD);StoredE=Shared(CarryoverGate);StoredMask=Shared(CurrentMenuMask);
            Require(vm.TryGetGlobalInteger(CurrentMenuMask,out int current),"current menu mask known before1A3");CallerMask=current;
            // Same six-entry0/6 rectangle arrays as688/734; native item0.
            x=L(0)+(L(0x20)+L(0x21))/2;y=L(6)+(L(0x22)+L(0x23))/2;
            callback=vm.TimerState.CallbackDispatchCount;input(new Sys4InputSnapshot(true,false,false,false,x,y));stage=1;return;
        }
        if(vm.TimerState.CallbackDispatchCount<=callback)return;
        route=new CanonicalStartupRoute583(vm,input,4000);
        route.BeginFromVerifiedTitleHover(trace,x,y);
    }
    private int Shared(uint key)=>client.Prepared.Core.Vm.TryReadNativeSharedInteger762(key,out int value)?value:throw new InvalidOperationException("Shared926 missing original metadata key "+key.ToString("X"));
}
}
