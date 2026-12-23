#nullable enable
using System;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
//Input-only selected-slot probe. Default arm deliberately verifies row denial;
//admitted arm reaches the unchanged1A1effect guard. No source/global injection.
internal sealed class CanonicalTitleLoad736:IDisposable
{
    private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> input;private readonly RouteTrace trace;
    private readonly Sys4CanonicalDevelopmentInput guard;private readonly bool deny;
    private readonly int selectedSlot837;
    private readonly Action<string> log;private RouteTableClick? click;private int phase,passes,denials;private bool complete;
    internal CanonicalTitleLoad736(Sys4Vm vm,Sys4CanonicalDevelopmentInput guard,Action<Sys4InputSnapshot> input,bool deny,Action<string> log,int selectedSlot837=Sys4CanonicalLoadCaller736.SafeTownSlot)
    {CanonicalInputTimes963.Title();this.vm=vm;this.guard=guard;this.input=CanonicalInputTimes963.Watch(input);this.deny=deny;this.log=log;this.selectedSlot837=selectedSlot837;if(!Sys4CanonicalLoadCaller736.AdmittedSlot837(selectedSlot837))throw new ArgumentException("Unadmitted test slot.");trace=new RouteTrace(vm);}
    private int L(uint k)=>vm.TryGetLocalInteger(k,out int value)?value:Sys4CanonicalDevelopmentInput.SaveUnwrittenZero(k)?0:throw new InvalidOperationException("Load736missinggeometry "+k.ToString("X"));
    private void Click(int entry)
    {var point=CanonicalWorkshop674.Point(L,entry,7,0x6f,0x0b,0x3d,0x137);click=new RouteTableClick("Load736row"+entry,point,entry,1,input);click.Step(vm,trace,passes,false);}
    private void SelectRow873(int page)
    {
        if(page!=Sys4CanonicalLoadCaller736.Page873(selectedSlot837)||L(checked(0x15Cu+(uint)selectedSlot837))!=selectedSlot837)
            throw new InvalidOperationException("Load736live page/row-to-slot mapping differs from the selected profile.");
        log("CANONICAL_TITLE_LOAD873_PAGE page="+page+" row="+Sys4CanonicalLoadCaller736.Row873(selectedSlot837)+" slot="+selectedSlot837+" guarded=True");
        phase=2;Click(Sys4CanonicalLoadCaller736.Row873(selectedSlot837));
    }
    internal void Observe(Sys4VmTrace t,bool published)
    {
        if(complete||!published||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalMovieStack.IsBlockedHostPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
        passes++;
        if(!guard.SaveInputBound736)throw new InvalidOperationException("TitleSAVEinputguard not prebound");
        bool idle=t.ActiveScriptName=="SAVE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0xb0c);
        if(phase==0&&idle)
        {
            if(!vm.TryGetGlobalInteger(0x4f1,out int page))throw new InvalidOperationException("Load736pageunavailable");
            denials=guard.DeniedGestures;
            int wanted=Sys4CanonicalLoadCaller736.Page873(selectedSlot837);
            if(page!=wanted){phase=1;Click(Sys4CanonicalDevelopmentInput.SaveFirstPage+wanted);}else SelectRow873(page);
        }
        else if(click!=null&&!click.Complete)click.Step(vm,trace,passes);
        else if(phase==1&&idle)
        {
            if(!vm.TryGetGlobalInteger(0x4f1,out int page)||page!=Sys4CanonicalLoadCaller736.Page873(selectedSlot837))throw new InvalidOperationException("Load736selected page unavailable");
            SelectRow873(page);
        }
        else if(phase==2&&idle&&deny&&guard.DeniedGestures>denials)
        {complete=true;log("CANONICAL_TITLE_LOAD736_DEFAULT_DENIED count="+(guard.DeniedGestures-denials)+" bound=True guarded=True shippingLoad=False");Dispose();}
        else if(phase==2&&!deny&&t.ActiveScriptName=="SBUNKI.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0xca8))
        {
            if(!vm.TryGetGlobalInteger(0x137130,out int count)||count<2)throw new InvalidOperationException("Load736authored confirmation rows missing.");
            //Use the VM's canonical integer-bank reader, including native
            //unwritten-cell semantics. TryGet reports explicit writes only.
            int C(uint k)=>vm.ReadReplayOperand698(new Sys4Argument(9,k));
            // Same authored SBUNKI row0/table/window-origin contract as671.
            var point=new[]{C(0x11)+(C(0x39)+C(0x3a))/2+C(0),C(0x25)+(C(0x3b)+C(0x3c))/2+C(1)};
            log("CANONICAL_TITLE_LOAD736_CONFIRM rows="+count+" row=0 guarded=True");phase=3;
            click=new RouteTableClick("Load736confirmation",point,0,1,input,C(0),C(1));click.Step(vm,trace,passes,false);
        }
        if(passes>5000)throw new InvalidOperationException("Load736inputroute did not reach caller/refusal within5000passes");
    }
    public void Dispose()=>trace.Detach();
}
}
