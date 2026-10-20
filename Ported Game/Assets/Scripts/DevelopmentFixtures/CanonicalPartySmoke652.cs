#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Explicit owned diagnostic only. All mutations are ordinary staged mouse input;
// scripts retain unit/items/state ownership. No default/user autoplay is installed.
internal sealed class CanonicalPartySmoke652:IDisposable
{
    internal enum Stage{NotStarted,Entry,StatusClick,StatusArrival,StatusMoveOut,StatusCancelHeld,ParentReturn,CategoryClick,CategoryPublication,Actions,ParentMoveOut,ParentCancelHeld,FieldReturn,Complete}
    private readonly Sys4Vm vm;private readonly Sys4ResolvedScript field,fellow,status;
    private readonly Action<Sys4InputSnapshot> stageInput;private readonly Func<int> publications;private readonly Action<string> capture;
    private readonly CanonicalPartyEntry623 entry;private readonly CanonicalPartyPresentation628 parentPresentation;
    private readonly RouteTrace trace;private readonly Action<Sys4Script,Sys4Instruction> observe;
    private RouteTableClick? click;private int passes,category,clickPublication,statusPublication=-1,fieldPublication=-1,returnPublication,parentCommandBaseline;private long moveMark;
    private bool disposed;
    private readonly bool verifyActions;private bool postActionsStatus;private CanonicalPartyActions654? actions;
    internal Stage Current{get;private set;}
    internal bool Completed=>Current==Stage.Complete;
    internal string DiagnosticStage=>Current==Stage.Actions?"Actions/"+actions?.State:Current.ToString();
    internal readonly List<string> Events=new();
    internal CanonicalPartySmoke652(Sys4Vm vm,Sys4ResolvedScript field,Sys4ResolvedScript fellow,Sys4ResolvedScript status,
        Action<Sys4InputSnapshot> stageInput,Func<int> publications,Action<string> capture,bool verifyActions=false)
    {
        this.vm=vm;this.field=field;this.fellow=fellow;this.status=status;this.stageInput=stageInput;this.publications=publications;this.capture=capture;
        this.verifyActions=verifyActions;
        Require(field.NumericId==17735&&fellow.NumericId==17527&&status.NumericId==17507,"exact script identities");
        Require(status.Script.TryGetInstruction(0x9BC,out var draw)&&draw.Opcode==0x20C&&status.Script.TryGetInstruction(0x998,out var wait)&&wait.Opcode==0xC8,"Status complete-frame/input contract");
        Require(fellow.Script.TryGetInstruction(0x80C8,out var call)&&call.Opcode==3&&call.ArgumentCount==1&&call.Argument(0).Type==0&&call.Argument(0).RawValue==17507,"authored Status call");
        Require(field.Script.TryGetInstruction(0x31528,out var fieldDraw)&&fieldDraw.Opcode==0x20C,"FIELD return publication contract");
        entry=new CanonicalPartyEntry623(vm,field,fellow,stageInput);parentPresentation=new CanonicalPartyPresentation628(fellow);trace=new RouteTrace(vm);
        observe=(source,instruction)=>{parentPresentation.Observe(source,instruction,publications());if(ReferenceEquals(source,status.Script)&&ReferenceEquals(instruction,draw))statusPublication=publications();if(ReferenceEquals(source,field.Script)&&ReferenceEquals(instruction,fieldDraw))fieldPublication=publications();};
        vm.ManagedInstruction+=observe;
    }
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("PartySmoke652: "+why);}
    // FELLOW/FELLOWSTATUS leave only the four hit-test insets unwritten.
    // Their12E reads use ValueOrZero. Clicked rectangle/origin cells are authored.
    private int Geometry(uint index)
    {
        if(vm.TryGetLocalInteger(index,out var value))return value;
        Require(index>=1&&index<=4,"authored geometry cell missing: "+index);
        return 0;
    }
    // Native bit-test reads of not-yet-written cancel latches use ValueOrZero.
    private int L(uint index)=>vm.TryGetLocalInteger(index,out var v)?v:0;
    private int GlobalValueOrZero(uint index)=>vm.TryGetGlobalInteger(index,out var value)?value:0;
    private bool Parent(Sys4VmTrace pass)=>vm.IsExecutingScript(fellow.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0xEC0)&&parentPresentation.IsPublished(pass,publications());
    private bool Child(Sys4VmTrace pass)=>vm.IsExecutingScript(status.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x998)&&statusPublication>=0&&publications()>statusPublication;
    internal static int[] Point(Func<uint,int> local,int index)
    {
        Require(index>=0&&index<local(0),"menu index inside authored hit table");uint i=(uint)index,r=5+4*i;
        long left=(long)local(0x195+i)+local(r)-local(2),right=(long)local(0x195+i)+local(r+1)-local(1);
        long top=(long)local(0x1F9+i)+local(r+2)-local(4),bottom=(long)local(0x1F9+i)+local(r+3)-local(3);
        Require(left<=right&&top<=bottom,"nonempty authored hit rectangle");
        return new[]{checked((int)(left+(right-left)/2)),checked((int)(top+(bottom-top)/2))};
    }
    private void Click(int index,Stage next)
    {click=new RouteTableClick("PartySmoke652 "+index,Point(Geometry,index),index,1,stageInput);clickPublication=publications();Current=next;click.Step(vm,trace,passes,false);}
    private void Outside(bool right)=>stageInput(new Sys4InputSnapshot(true,false,right,false,Sys4InputState.UnavailableCoordinate,Sys4InputState.UnavailableCoordinate));
    private void MoveOut(Stage next){Outside(false);moveMark=trace.Count;Current=next;}
    private bool OutsideAcknowledged()=>trace.Since(moveMark,0x12E)&&vm.LastRectangleHitX==Sys4InputState.UnavailableCoordinate&&vm.LastRectangleHitY==Sys4InputState.UnavailableCoordinate&&vm.LastRectangleHitResult==-1;
    internal void Begin(Sys4VmTrace pass){Require(Current==Stage.NotStarted&&!disposed,"one-shot begin");entry.Begin(pass);Current=Stage.Entry;}
    internal void Step(Sys4VmTrace pass)
    {
        Require(!disposed&&!Completed&&Current!=Stage.NotStarted,"active diagnostic required");
        Require(pass.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal VM");
        if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(pass)||Sys4CanonicalMovieStack.IsBlockedHostPass(pass)||CanonicalRoutePass570.IsEmptyShortSleepPoll(pass))return;
        Require(++passes<=20000,"bounded diagnostic pass budget");
        switch(Current)
        {
            case Stage.Entry:
                if(entry.Step(pass)&&Parent(pass)){Events.Add("authored-Party-published");capture("party-entry");Click(52,Stage.StatusClick);}break;
            case Stage.StatusClick:
                click!.Step(vm,trace,passes);if(click.Complete)Current=Stage.StatusArrival;break;
            case Stage.StatusArrival:
                if(Child(pass))
                {Require(trace.LastCall.TryGetValue(17507,out var actual)&&fellow.Script.TryGetInstruction(0x80C8,out var expected)&&ReferenceEquals(actual,expected),"Status entered through exact Party call");Events.Add(postActionsStatus?"authored-Status-after-actions-published":"authored-Status-published");capture(postActionsStatus?"party-status-after-actions":"party-status");MoveOut(Stage.StatusMoveOut);}break;
            case Stage.StatusMoveOut:
                if(Child(pass)&&OutsideAcknowledged()){Outside(true);Current=Stage.StatusCancelHeld;}break;
            case Stage.StatusCancelHeld:
                if(Child(pass)&&(L(0x3F9)&2)!=0){Outside(false);returnPublication=publications();parentCommandBaseline=parentPresentation.CommandsObserved;Current=Stage.ParentReturn;}break;
            case Stage.ParentReturn:
                if(Parent(pass)&&parentPresentation.CommandsObserved>parentCommandBaseline&&publications()>returnPublication)
                {if(postActionsStatus){Events.Add("Status-after-actions-cancel-returned-Party");MoveOut(Stage.ParentMoveOut);}else{Events.Add("Status-cancel-returned-Party");category=0;Click(15,Stage.CategoryClick);}}break;
            case Stage.CategoryClick:
                click!.Step(vm,trace,passes);if(click.Complete){parentCommandBaseline=parentPresentation.CommandsObserved;Current=Stage.CategoryPublication;}break;
            case Stage.CategoryPublication:
                if(Parent(pass)&&parentPresentation.CommandsObserved>parentCommandBaseline&&publications()>clickPublication&&GlobalValueOrZero(0xF3599)==category&&GlobalValueOrZero(0xF359A)==0)
                {
                    Events.Add("category-published:"+category);capture("party-category-"+category);
                    if(++category<8)Click(15+category,Stage.CategoryClick);
                    else if(verifyActions)
                    {actions=new CanonicalPartyActions654(vm,fellow,trace,stageInput,Geometry,()=>parentPresentation.CommandsObserved,publications,Parent,capture,Events);actions.Begin(passes);Current=Stage.Actions;}
                    else MoveOut(Stage.ParentMoveOut);
                }break;
            case Stage.Actions:
                actions!.Step(pass,passes);if(actions.Completed){actions.Dispose();postActionsStatus=true;statusPublication=-1;Click(52,Stage.StatusClick);}break;
            case Stage.ParentMoveOut:
                if(Parent(pass)&&OutsideAcknowledged()){Outside(true);Current=Stage.ParentCancelHeld;}break;
            case Stage.ParentCancelHeld:
                if(Parent(pass)&&(L(0x3F2)&2)!=0){Outside(false);returnPublication=publications();Current=Stage.FieldReturn;}break;
            case Stage.FieldReturn:
                if(vm.IsExecutingScript(field.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x5284)&&fieldPublication>=returnPublication&&publications()>fieldPublication)
                {Events.Add("authored-Party-cancel-returned-FIELD");capture("field-return");Current=Stage.Complete;Dispose();}break;
        }
    }
    public void Dispose(){if(disposed)return;actions?.Dispose();entry.Dispose();vm.ManagedInstruction-=observe;trace.Detach();disposed=true;}
}
}
