#nullable enable
using System;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Input only: Workshop/System/Save/page0/empty row0/authored confirmation.
internal sealed class CanonicalSaveCapture945:IDisposable
{
    private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> input;private readonly Func<int> publications;
    private readonly RouteTrace trace;private RouteTableClick? click;private int phase,passes,mark;
    internal bool Reached {get;private set;}
    internal CanonicalSaveCapture945(Sys4CanonicalSession session,Action<Sys4InputSnapshot> input,Func<int> publications)
    {vm=session.Core.Vm;this.input=input;this.publications=publications;trace=new RouteTrace(vm);
     CanonicalWorkshopSave709.ValidateSources(session.Closure[17736].Script,session.Closure[17576].Script);}
    private int L(uint key)=>vm.TryGetLocalInteger(key,out int n)?n:vm.ReadReplayOperand698(new Sys4Argument(9,key));
    private void Click(int entry,int kind)
    {
        var point=kind==0?CanonicalWorkshop674.Point(L,entry,0,0xCC,4,0x68,0x25C):kind==1?CanonicalWorkshop674.Point(L,entry,1,5,0x195,0x1F9,0):CanonicalWorkshop674.Point(L,entry,7,0x6F,0x0B,0x3D,0x137);
        click=new RouteTableClick("Save945 phase"+phase,point,entry,1,input);mark=publications();click.Step(vm,trace,passes,false);
    }
    internal void Step(Sys4VmTrace t)
    {
        if(t.StopLabel==Sys4Vm.NativeSaveCaptureLabel945){Reached=true;return;}
        if(Reached||Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
        if(++passes>10000)throw new InvalidOperationException("Save945 bounded input did not reach command phase="+phase);
        if(click!=null&&!click.Complete){click.Step(vm,trace,passes);return;}
        bool Idle(string source,int at)=>t.ActiveScriptName==source&&CanonicalRoutePass570.IsAuthoredShortSleep(t,at)&&publications()>mark;
        if(phase==0&&Idle("STUDIO.BIN",0x10C0)){phase=1;Click(4,0);}
        else if(phase==1&&Idle("STUDIO5.BIN",0x1C8)){phase=2;Click(0,1);}
        else if(phase==2&&Idle("SAVE.BIN",0xB0C))
        {
            if(!vm.TryGetGlobalInteger(0x4F1,out int page))throw new InvalidOperationException("Save945 page unavailable.");
            if(page!=0){Click(10,2);return;}
            if(L(0x15C)!=0||L(0x272)!=1)throw new InvalidOperationException("Save945 selected row is not authored empty slot0.");
            phase=3;Click(0,2);
        }
        else if(phase==3&&Idle("SBUNKI.BIN",0xCA8))
        {
            var point=new[]{L(0x11)+(L(0x39)+L(0x3A))/2+L(0),L(0x25)+(L(0x3B)+L(0x3C))/2+L(1)};
            phase=4;click=new RouteTableClick("Save945 confirmation",point,0,1,input,L(0),L(1));mark=publications();click.Step(vm,trace,passes,false);
        }
    }
    public void Dispose()=>trace.Detach();
}
}
