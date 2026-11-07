#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// Input-only diagnostic to the real TITLE item1 -> SAVE path. Stops at the
// unchanged SAVE effect guard; no row selection, thumbnail decode or load commit.
internal sealed class CanonicalTitleLoad734
{
    private readonly Sys4CanonicalBootstrapClient client;
    private readonly Action<Sys4InputSnapshot> stageInput;
    private int stage,callback,x,y;
    private static void Require(bool yes,string why)
    {if(!yes)throw new InvalidOperationException("Title load734: "+why);}
    internal static void ValidateSource(Sys4Script title)
    {
        bool Is(int at,uint opcode,int arg,uint tag,uint value)=>title.TryGetInstruction(at,out var i)&&i.Opcode==opcode&&i.Argument(arg).Type==tag&&i.Argument(arg).RawValue==value;
        Require(Is(0xd04,0xa2,0,0,1)&&Is(0xd04,0xa2,1,0,892),"TITLE item1 case target892");
        Require(Is(0xe58,0x55,0,3,0xfd40f)&&Is(0xe58,0x55,1,0,1),"authored load mode");
        Require(Is(0xe6c,3,0,0,17529),"authored SAVE child");
    }
    internal CanonicalTitleLoad734(Sys4CanonicalBootstrapClient client,Action<Sys4InputSnapshot> input)
    {
        this.client=client;stageInput=input;
        ValidateSource(client.Inputs.Title??throw new InvalidOperationException("Title source required"));
    }
    internal void Observe(Sys4VmTrace trace)
    {
        Require(trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal before guarded SAVE boundary");
        if(stage==3||Sys4CanonicalMovieStack.IsBlockedHostPass(trace)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace)||CanonicalRoutePass570.IsEmptyShortSleepPoll(trace))return;
        if(trace.ActiveScriptName!="TITLE.BIN"||!CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052))return;
        var vm=client.Prepared.Core.Vm;
        int L(uint key)=>vm.TryGetLocalInteger(key,out int value)?value:throw new InvalidOperationException("Title load734 missing local");
        if(stage==0)
        {
            for(uint n=0x24;n<0x28;n++)Require(!vm.TryGetLocalInteger(n,out _),"authored insets remain unwritten");
            // Same native six-entry rectangle arrays as verified688, item1.
            x=L(1)+(L(0x20)+L(0x21))/2;y=L(7)+(L(0x22)+L(0x23))/2;
            callback=vm.TimerState.CallbackDispatchCount;stageInput(new Sys4InputSnapshot(true,false,false,false,x,y));stage=1;return;
        }
        if(vm.TimerState.CallbackDispatchCount<=callback)return;
        Require(L(0x31)==1&&L(0x32)==1,"native item1 pointer/hover");
        if(stage==1)
        {
            Require(L(0x35)==0,"buttons initially up");callback=vm.TimerState.CallbackDispatchCount;
            stageInput(new Sys4InputSnapshot(true,true,false,false,x,y));stage=2;return;
        }
        Require((L(0x35)&1)==1,"native press latch");stageInput(new Sys4InputSnapshot(true,false,false,false,x,y));stage=3;
    }
}
}
