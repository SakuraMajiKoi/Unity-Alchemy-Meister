using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// Input only, Town -> right click (TOWN@E84..EAC) -> MENU54 -> tab2 of FELLOW17527
// -> SAVE17529 -> page0 -> empty row0 -> authored confirmation. MENU@360 maps
// selection2 to its Save branch @3BC, which sets G[FD40F]=0 and calls SAVE.
internal sealed class TownSaveRoute954:IDisposable
{
    private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> input;private readonly Func<int> publications;private readonly RouteTrace trace;
    private RouteTableClick? click;private int phase,passes,mark,held;
    internal bool Reached{get;private set;}
    internal TownSaveRoute954(Sys4CanonicalSession session,Action<Sys4InputSnapshot> input,Func<int> publications)
    {
        vm=session.Core.Vm;this.input=input;this.publications=publications;trace=new RouteTrace(vm);
        var menu=session.Closure[54].Script;
        bool Is(int at,uint op,int arg,uint type,uint value)=>menu.TryGetInstruction(at,out var i)&&i.Opcode==op&&i.ArgumentCount>arg&&i.Argument(arg).Type==type&&i.Argument(arg).RawValue==value;
        if(!Is(0x2FC,0xA2,0,0,2)||!Is(0x2FC,0xA2,1,0,224)||!Is(0x3BC,0x55,0,3,0xFD40F)||!Is(0x3BC,0x55,1,0,0)||!Is(0x3D0,3,0,0,17529))
            throw new InvalidOperationException("Town954: the MENU Save branch differs.");
    }
    private int L(uint key)=>vm.TryGetLocalInteger(key,out int n)?n:vm.ReadReplayOperand698(new Sys4Argument(9,key));
    private void Click(string why,int[] point,int entry,int ox=0,int oy=0)
    {click=new RouteTableClick("Town954 "+why,point,entry,1,input,ox,oy);mark=publications();click.Step(vm,trace,passes,false);}
    internal void Step(Sys4VmTrace t)
    {
        if(t.StopLabel==Sys4Vm.NativeSaveCaptureLabel945){Reached=true;return;}
        if(Reached||Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
        if(++passes>10000)throw new InvalidOperationException("Town954 did not reach the save command, phase="+phase+" at "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X"));
        if(click!=null&&!click.Complete){click.Step(vm,trace,passes);return;}
        bool Idle(string source,int at)=>t.ActiveScriptName==source&&CanonicalRoutePass570.IsAuthoredShortSleep(t,at)&&publications()>mark;
        if(phase==0&&t.ActiveScriptName=="TOWN.BIN")
        {held++;input(new Sys4InputSnapshot(true,false,held%24>=8&&held%24<16,false,4,4));return;}
        if(phase==0&&Idle("FELLOW.BIN",0xEC0)){phase=1;Click("Save tab",CanonicalWorkshop674.Point(L,2,1,5,0x195,0x1F9,0),2);}
        else if(phase==1&&Idle("SAVE.BIN",0xB0C))
        {
            if(!vm.TryGetGlobalInteger(0x4F1,out int page))throw new InvalidOperationException("Town954 page is not known.");
            if(page!=0){Click("page 0",CanonicalWorkshop674.Point(L,10,7,0x6F,0x0B,0x3D,0x137),10);return;}
            if(L(0x15C)!=0||L(0x272)!=1)throw new InvalidOperationException("Town954 row 0 is not the empty slot 0.");
            phase=2;Click("row 0",CanonicalWorkshop674.Point(L,0,7,0x6F,0x0B,0x3D,0x137),0);
        }
        else if(phase==2&&Idle("SBUNKI.BIN",0xCA8))
        {phase=3;Click("confirmation",new[]{L(0x11)+(L(0x39)+L(0x3A))/2+L(0),L(0x25)+(L(0x3B)+L(0x3C))/2+L(1)},0,L(0),L(1));}
    }
    public void Dispose()=>trace.Detach();
}
