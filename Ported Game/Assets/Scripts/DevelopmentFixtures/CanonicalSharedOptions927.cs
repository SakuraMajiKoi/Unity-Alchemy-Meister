#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Normal GAMESTART input only. Authored37-entry geometry/latches reused585;
// source925 maps entries5..16 to320F and17..36 to321E by pair/bit index.
internal sealed class CanonicalSharedOptions927
{
    private readonly Sys4Vm vm;
    private readonly Action<Sys4InputSnapshot> input;
    private readonly Func<int> publications;
    private int operation,stage,x,y,callback,publication;
    private static readonly (int Entry,uint Key,int Expected)[] Operations={
        (17,CanonicalSharedMenu926.SecondarySelectionMask,1),(18,CanonicalSharedMenu926.SecondarySelectionMask,0),
        (11,CanonicalSharedMenu926.SelectionMask,8),(12,CanonicalSharedMenu926.SelectionMask,0)};
    internal readonly List<string> Events=new();
    internal bool Completed=>operation==Operations.Length;
    internal CanonicalSharedOptions927(Sys4Vm vm,Action<Sys4InputSnapshot> input,Func<int> publications)
    {this.vm=vm;this.input=input;this.publications=publications;}
    private static void Require(bool value,string why){if(!value)throw new InvalidOperationException("Shared927: "+why);}
    private int L(uint key)=>vm.TryGetLocalInteger(key,out int value)?value:throw new InvalidOperationException("Shared927 missing authored geometry/latch");
    private int Z(uint key)=>vm.TryGetLocalInteger(key,out int value)?value:0; //585 native initialized-bank inset/latch policy.
    private void Input(bool down)=>input(new Sys4InputSnapshot(true,down,false,false,x,y));
    internal void Observe(Sys4VmTrace trace)
    {
        if(Completed)return;
        Require(trace.ActiveScriptName=="GAMESTART.BIN","options must remain in unprotected menu");
        if(Sys4CanonicalMovieStack.IsBlockedHostPass(trace)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace)||CanonicalRoutePass570.IsEmptyShortSleepPoll(trace))return;
        if(!CanonicalRoutePass570.IsAuthoredShortSleep(trace,0xC34)||vm.NativeHostFlagsA5198!=0)return;
        var action=Operations[operation];
        if(stage==0)
        {
            Require(L(0)==37,"authored menu width");
            var ins=new[]{Z(1),Z(2),Z(3),Z(4)};
            int R(int i)=>L((uint)(5+i));int PX(int i)=>L((uint)(0x195+i));int PY(int i)=>L((uint)(0x1F9+i));
            x=PX(action.Entry)+((R(4*action.Entry)-ins[1])+(R(4*action.Entry+1)-ins[0]))/2;
            y=PY(action.Entry)+((R(4*action.Entry+2)-ins[3])+(R(4*action.Entry+3)-ins[2]))/2;
            bool Inside(int i)=>x-PX(i)>=R(4*i)-ins[1]&&x-PX(i)<=R(4*i+1)-ins[0]&&y-PY(i)>=R(4*i+2)-ins[3]&&y-PY(i)<=R(4*i+3)-ins[2];
            Require(Inside(action.Entry),"derived native point");for(int i=0;i<37;i++)if(i!=action.Entry)Require(!Inside(i),"exclusive native point");
            callback=vm.TimerState.CallbackDispatchCount;publication=publications();Input(false);stage=1;return;
        }
        if(vm.TimerState.CallbackDispatchCount<=callback)return;
        if(stage==1)
        {
            Require(Z(0x3F5)==action.Entry&&Z(0x3ED)==x&&Z(0x3EE)==y&&Z(0x3F4)==0,"native option hover");
            callback=vm.TimerState.CallbackDispatchCount;Input(true);stage=2;return;
        }
        if(stage==2)
        {
            //3F4 is an action latch(0/1/2), not the selected item.585's
            //Start entry0 obscured that distinction; source AFC/1930/1A14.
            Require((Z(0x3F2)&1)==1&&Z(0x3F4)==0,"native option press bits="+Z(0x3F2)+" action="+Z(0x3F4)+" entry="+action.Entry);
            callback=vm.TimerState.CallbackDispatchCount;Input(false);stage=3;return;
        }
        if(publications()<=publication)return;
        Require(vm.TryGetGlobalInteger(action.Key,out int value)&&value==action.Expected,"authored option bit and fresh publication");
        Events.Add("entry="+action.Entry+" key="+action.Key.ToString("X")+" expected="+action.Expected+" actual="+value+" publications="+publications()+" normalInput=True");
        operation++;stage=0;
    }
}
}
