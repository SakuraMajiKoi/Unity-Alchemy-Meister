#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Explicit owned diagnostic only (663 listing-only Save/Load). FIELD focus13 (Save, G[FD40F]=0) and focus14 (Load,
// G[FD40F]=1) call SAVE17529. Inside SAVE the staged input goes through the production development guard
// (Sys4CanonicalDevelopmentInput): page tabs and right click reach the script, a row click must be denied. The
// read-only 0x1A0 owner lists the workspace save root; every slot row must report status 1 (no file). Every
// changed page is restored by its own tab; right click returns FIELD.
internal sealed class CanonicalSave663:IDisposable
{
    internal const int Save=17529,SaveFocus=13,LoadFocus=14,LoopSleep=0xB0C,Publication=0x8024;
    internal enum Stage{NotStarted,Click,Await,CloseIdle,ClosePress,CloseRelease,AwaitField,Complete}
    private sealed class Op{internal readonly string Name;internal readonly int Entry;internal readonly bool Denied;internal readonly Func<string?> Check;internal Op(string name,int entry,bool denied,Func<string?> check){Name=name;Entry=entry;Denied=denied;Check=check;}}
    private readonly Sys4Vm vm;private readonly Sys4ResolvedScript field,save;
    private readonly Action<Sys4InputSnapshot> stage;private readonly Func<int> publications,denials,listingQueries;private readonly Action<string> capture;
    private readonly RouteTrace trace;private readonly Action<Sys4Script,Sys4Instruction> observe;
    private readonly Sys4Instruction fieldDraw,saveDraw;
    private readonly List<Op> steps=new();private Op? step;private int stepIndex=-1,round;
    private RouteTableClick? click;private int passes,clickPublication,savePublication=-1,fieldPublication=-1,returnPublication,denialsBefore,originalPage,otherPage;private long mark;
    private Sys4GlobalDataSnapshot? baseline;private string baselineRng="";private bool disposed;
    internal Stage Current{get;private set;}
    internal bool Completed=>Current==Stage.Complete;
    internal string DiagnosticStage=>"Save/round"+round+"/"+(step?.Name??"-")+"/"+Current;
    internal readonly List<string> Events=new();
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Save663: "+why);}
    internal CanonicalSave663(Sys4Vm vm,Sys4ResolvedScript field,Sys4ResolvedScript save,Action<Sys4InputSnapshot> stage,Func<int> publications,Func<int> denials,Func<int> listingQueries,Action<string> capture)
    {
        Sys4CanonicalSaveListingGuard.ValidateSource(field.Script,save);
        Require(save.Script.TryGetInstruction(LoopSleep,out var sleep)&&sleep.Opcode==0xC8&&save.Script.TryGetInstruction(Publication,out saveDraw!)&&saveDraw.Opcode==0x20C,"SAVE loop/publication contract");
        Require(field.Script.TryGetInstruction(0x31528,out fieldDraw!)&&fieldDraw.Opcode==0x20C,"FIELD publication contract");
        this.vm=vm;this.field=field;this.save=save;this.stage=stage;this.publications=publications;this.denials=denials;this.listingQueries=listingQueries;this.capture=capture;
        trace=new RouteTrace(vm);
        observe=(source,instruction)=>{if(ReferenceEquals(instruction,saveDraw))savePublication=publications();else if(ReferenceEquals(instruction,fieldDraw))fieldPublication=publications();};
        vm.ManagedInstruction+=observe;
    }
    private int G(uint key)=>vm.TryGetGlobalInteger(key,out var value)?value:0;
    private int L(uint key){Require(vm.TryGetLocalInteger(key,out var value),"SAVE local "+key.ToString("X")+" written");return value;}
    private string Rng()=>vm.RandomState+"/"+vm.RandomModuloCount+"/"+vm.RandomPhase+"/"+vm.LastRandomValue;
    private bool AtField(Sys4VmTrace pass)=>vm.IsExecutingScript(field.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x5284);
    private bool AtSave(Sys4VmTrace pass)=>vm.IsExecutingScript(save.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,LoopSleep);
    // Rows 0..9 on the shown page: slot flag table L[272+i] holds the 0x1A0 status (1 = no file).
    private string? RowsEmpty()=>Enumerable.Range(0,10).All(i=>L((uint)(0x272+i))==1)?null:"row statuses "+string.Join(",",Enumerable.Range(0,10).Select(i=>L((uint)(0x272+i))))+" (expected 1 = no file)";
    // Centre of authored hit entry i (same geometry and insets as 0x12E at 0xCB8).
    private int[] Point(int i)
    {
        int I(uint k)=>vm.TryGetLocalInteger(k,out var v)?v:Sys4CanonicalDevelopmentInput.SaveUnwrittenZero(k)?0:throw new InvalidOperationException("Save663: SAVE hit table cell "+k.ToString("X"));
        Require(i>=0&&i<I(0x137),"entry inside the SAVE hit table");uint r=(uint)(0x6F+4*i);
        long left=(long)I((uint)(0x0B+i))+I(r)-I(8),right=(long)I((uint)(0x0B+i))+I(r+1)-I(7),top=(long)I((uint)(0x3D+i))+I(r+2)-I(10),bottom=(long)I((uint)(0x3D+i))+I(r+3)-I(9);
        Require(left<=right&&top<=bottom,"nonempty SAVE rectangle "+i);
        return new[]{checked((int)(left+(right-left)/2)),checked((int)(top+(bottom-top)/2))};
    }
    internal void Begin(Sys4VmTrace pass)
    {
        Require(Current==Stage.NotStarted&&!disposed&&AtField(pass),"one-shot begin at controllable FIELD");
        BeginRound(0);
    }
    private void BeginRound(int value)
    {
        round=value;var focus=round==0?SaveFocus:LoadFocus;var mode=round==0?0:1;var prefix=round==0?"save":"load";
        baseline=vm.CaptureGlobalDataSnapshot();baselineRng=Rng();steps.Clear();
        var point=CanonicalPartyEntry623.ReadFieldPoint(vm,focus);
        steps.Add(new Op(prefix+"-open",-1,false,()=>{
            if(G(0xFD40F)!=mode)return "G[FD40F]="+G(0xFD40F)+" != "+mode;
            if(listingQueries()<10)return "read-only listing not queried";
            originalPage=G(0x4F1);otherPage=originalPage==1?2:1;return RowsEmpty();}));
        steps.Add(new Op(prefix+"-page",-2,false,()=>G(0x4F1)==otherPage?RowsEmpty():"G[4F1]="+G(0x4F1)+" != "+otherPage));
        steps.Add(new Op(prefix+"-row-denied",0,true,()=>denials()>denialsBefore&&G(0x4F1)==otherPage&&G(0xFD40F)==mode?RowsEmpty():"row click not denied: denials "+denialsBefore+"->"+denials()+" page "+G(0x4F1)));
        steps.Add(new Op(prefix+"-page-restore",-3,false,()=>G(0x4F1)==originalPage?RowsEmpty():"page not restored"));
        Events.Add("live-FIELD-"+prefix+focus+":"+point[0]+","+point[1]+" rng="+baselineRng+" G4F1="+G(0x4F1)+" G4290="+G(0x4290));
        Start(0,point);
    }
    private void Start(int index,int[]? fieldPoint=null)
    {
        stepIndex=index;step=steps[index];
        var entry=step.Entry==-1?(round==0?SaveFocus:LoadFocus):step.Entry==-2?10+otherPage:step.Entry==-3?10+originalPage:step.Entry;
        var point=fieldPoint??Point(entry);
        click=new RouteTableClick("Save663 "+step.Name,point,entry,1,stage);clickPublication=publications();denialsBefore=denials();mark=trace.Count;
        Current=Stage.Click;click.Step(vm,trace,passes,false);
    }
    internal void Step(Sys4VmTrace pass)
    {
        Require(!disposed&&!Completed&&Current!=Stage.NotStarted,"active diagnostic required");
        Require(pass.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal VM");
        if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(pass)||Sys4CanonicalMovieStack.IsBlockedHostPass(pass)||CanonicalRoutePass570.IsEmptyShortSleepPoll(pass))return;
        Require(++passes<=60000,"bounded diagnostic pass budget");
        switch(Current)
        {
            case Stage.Click:
                click!.Step(vm,trace,passes);
                if(click.Complete){Events.AddRange(click.Events.Select(e=>step!.Name+":"+e));Current=Stage.Await;}
                break;
            case Stage.Await:
                // A denied row click must not change the page; only its hover redraw may publish.
                if(AtSave(pass)&&(step!.Denied||savePublication>=clickPublication&&publications()>savePublication))
                {
                    var problem=step.Check();Require(problem==null,step.Name+": "+problem);
                    Events.Add(step.Name+":published page="+G(0x4F1)+" mode="+G(0xFD40F)+" denials="+denials()+" listingQueries="+listingQueries());
                    capture(step.Name);
                    if(stepIndex+1<steps.Count)Start(stepIndex+1);
                    else{stage(new Sys4InputSnapshot(true,false,false,false,Point(10+originalPage)[0],Point(10+originalPage)[1]));mark=trace.Count;Current=Stage.CloseIdle;}
                }
                break;
            case Stage.CloseIdle:if(AtSave(pass)&&trace.Since(mark,0x108)){var p=Point(10+originalPage);stage(new Sys4InputSnapshot(true,false,true,false,p[0],p[1]));mark=trace.Count;Current=Stage.ClosePress;}break;
            case Stage.ClosePress:if(trace.Since(mark,0x108)){var p=Point(10+originalPage);stage(new Sys4InputSnapshot(true,false,false,false,p[0],p[1]));mark=trace.Count;returnPublication=publications();Current=Stage.CloseRelease;}break;
            case Stage.CloseRelease:if(trace.Since(mark,0x108)){Events.Add((round==0?"save":"load")+":right-release-sampled");Current=Stage.AwaitField;}break;
            case Stage.AwaitField:
                if(AtField(pass)&&fieldPublication>=returnPublication&&publications()>fieldPublication)FinishField();
                break;
        }
    }
    private void FinishField()
    {
        var after=vm.CaptureGlobalDataSnapshot();var diff=CanonicalInfo660.Diff(baseline!,after);
        var materialized=diff.Where(k=>k.EndsWith(":->0")).ToList();var changed=diff.Except(materialized).ToList();
        var prefix=round==0?"save":"load";
        Events.Add("authored-"+prefix+"-right-close-returned-FIELD FD40F="+G(0xFD40F)+" G4F1="+G(0x4F1)+" G4290="+G(0x4290)+" globalsChanged="+diff.Count+" unwrittenToZero="+materialized.Count+
            (materialized.Count==0?"":" zeroRanges="+CanonicalInfo660.Ranges(materialized))+" valueChanges="+changed.Count+(changed.Count==0?"":" keys="+string.Join(",",changed))+" rngUnchanged="+(Rng()==baselineRng));
        capture(prefix+"-field-return");
        if(round==0){BeginRound(1);return;}
        Current=Stage.Complete;Dispose();
    }
    public void Dispose(){if(disposed)return;vm.ManagedInstruction-=observe;trace.Detach();disposed=true;}
}
}
