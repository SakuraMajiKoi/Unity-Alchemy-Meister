#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Explicit owned diagnostic only. Info is FIELD focus12 (eq L[2F57],12 at 0xA294) → SE13381,
// 0xB5(1), call-script INFO17528 at 0xA2EC. INFO calls CHECKCONTRACT, sets G[FD431]=0, then
// dispatches pages INFO1..8 (17656..17663) by G[FD431] (0xA1/0xA2/0xA3) until it is negative.
// Each page: hit table L[0]/L[5+4i]/L[195+i]/L[1F9+i]; left release on entry e<8 different from
// G[FD431] writes G[FD431]=G[FD432]=e and leaves the page; right release writes G[FD431]=-1.
// Staged mouse input through the guarded path is the sole mutation.
internal sealed class CanonicalInfo660:IDisposable
{
    internal enum Stage{NotStarted,Click,AwaitPage,SelectClick,AwaitSelect,TabClick,CloseIdle,ClosePress,CloseRelease,AwaitField,Complete}
    internal const int Focus=12,Info=17528;
    internal static readonly int[] Pages={17656,17657,17658,17659,17660,17661,17662,17663};
    // Loop sleep1 byte offsets (loop head get-input + jcc L[3F4]).
    internal static readonly int[] PageWaits={0x768,0x5D0,0xB18,0x894,0x734,0x858,0x768,0x768};
    // First-map known rows (hit entry 10+row; INFO1 0x68A: list index = page*23 + entry - 10) and their
    // authored description scripts: mission1 → FAMES15634, skill row13 → SKMES17046, Wilfred → CIMES13702, first term → VIMES17450.
    // 660E: unknown first rows/cards of Quest/Item/Recipe/Monster (Description 0) must republish without a terminal.
    private static readonly (int Page,int Row,int Description)[] Selections={(0,0,15634),(1,0,0),(2,0,0),(3,0,0),(4,0,0),(5,13,17046),(6,0,13702),(7,0,17450)};
    private readonly Dictionary<int,Sys4Script> descriptions=new();    private readonly Sys4Vm vm;private readonly Sys4ResolvedScript field;private readonly Sys4ResolvedScript[] pages;private readonly Sys4Script info;
    private readonly Action<Sys4InputSnapshot> stage;private readonly Func<int> publications;private readonly Action<string> capture;
    private readonly RouteTrace trace;private readonly Action<Sys4Script,Sys4Instruction> observe;
    private readonly Sys4Instruction fieldCall;private readonly Sys4Instruction fieldDraw;
    private RouteTableClick? click;private int page,passes,clickPublication,pagePublication=-1,fieldPublication=-1,returnPublication;private long mark;
    private int[] closePoint=Array.Empty<int>();
    private Sys4GlobalDataSnapshot? baseline;private string baselineRng="";private bool disposed;
    internal Stage Current{get;private set;}
    internal bool Completed=>Current==Stage.Complete;
    internal string DiagnosticStage=>"Info/page"+page+"/"+Current;
    internal readonly List<string> Events=new();
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Info660: "+why);}
    internal static void ValidateSource(Sys4ResolvedScript field,Sys4ResolvedScript info,IReadOnlyList<Sys4ResolvedScript> pages)
    {
        Require(field.NumericId==17735&&info.NumericId==Info&&pages.Count==8,"exact FIELD/INFO identities");
        Require(field.Script.TryGetInstruction(0xA294,out var focus)&&focus.Opcode==0x5A&&focus.ArgumentCount==3&&focus.Argument(1).Type==9&&focus.Argument(1).RawValue==0x2F57&&focus.Argument(2).Type==0&&focus.Argument(2).RawValue==Focus,"FIELD Info focus12 source contract");
        Require(field.Script.TryGetInstruction(0xA2EC,out var call)&&call.Opcode==3&&call.Argument(0).Type==0&&call.Argument(0).RawValue==Info,"FIELD Info authored call");
        Require(field.Script.TryGetInstruction(0x31528,out var draw)&&draw.Opcode==0x20C,"FIELD return publication contract");
        var calls=info.Script.Instructions.Where(i=>i.Opcode==3).Select(i=>(int)i.Argument(0).RawValue).ToArray();
        Require(calls.SequenceEqual(new[]{17470}.Concat(Pages)),"INFO calls CHECKCONTRACT then pages 1..8");
        Require(info.Script.Instructions.Count(i=>i.Opcode==0xA2)==8&&info.Script.Instructions.Count(i=>i.Opcode==0xA3&&i.Argument(0).Type==3&&i.Argument(0).RawValue==0xFD431)==1,"INFO dispatches eight pages on G[FD431]");
        for(var p=0;p<8;p++)
        {
            var s=pages[p].Script;Require(pages[p].NumericId==Pages[p],"page identity "+p);
            Require(s.TryGetInstruction(PageWaits[p],out var wait)&&wait.Opcode==0xC8&&wait.Argument(0).RawValue==1&&s.Instructions.Count(i=>i.Opcode==0xC8)==1,"page"+p+" single loop sleep1");
            var hits=s.Instructions.Where(i=>i.Opcode==0x12E).ToArray();
            Require(hits.Length==1&&hits[0].ArgumentCount==8&&new uint[]{5,0x195,0x1F9,0}.Select((v,k)=>hits[0].Argument(4+k).Type==9&&hits[0].Argument(4+k).RawValue==v).All(x=>x),"page"+p+" FELLOW-layout hit table");
            Require(s.Instructions.Count(i=>i.Opcode==0x55&&i.Argument(0).Type==3&&i.Argument(0).RawValue==0xFD431&&i.Argument(1).Type==9)==1,"page"+p+" single tab write G[FD431]=local");
            Require(s.Instructions.Count(i=>i.Opcode==0x51&&i.Argument(0).Type==3&&i.Argument(0).RawValue==0xFD431&&i.Argument(1).RawValue==0&&i.Argument(2).RawValue==1)==1,"page"+p+" single close write G[FD431]=-1");
            Require(s.Instructions.Count(i=>i.Opcode==0x20C)==1,"page"+p+" single callback publication");
        }
    }
    internal CanonicalInfo660(Sys4Vm vm,Sys4ResolvedScript field,Sys4ResolvedScript info,IReadOnlyList<Sys4ResolvedScript> pages,Func<int,Sys4ResolvedScript?> script,Action<Sys4InputSnapshot> stage,Func<int> publications,Action<string> capture)
    {
        ValidateSource(field,info,pages);
        foreach(var sel in Selections.Where(x=>x.Description!=0)){var d=script(sel.Description);Require(d!=null&&d.NumericId==sel.Description,"prepared description script "+sel.Description);descriptions[sel.Description]=d!.Script;}
        this.vm=vm;this.field=field;this.info=info.Script;this.pages=pages.ToArray();this.stage=stage;this.publications=publications;this.capture=capture;
        field.Script.TryGetInstruction(0xA2EC,out fieldCall!);field.Script.TryGetInstruction(0x31528,out fieldDraw!);
        var pageDraws=this.pages.Select(x=>x.Script.Instructions.Single(i=>i.Opcode==0x20C)).ToArray();
        trace=new RouteTrace(vm);
        // 660B: only the awaited page's own callback publication counts; the previous page publishes once more on the tab release.
        observe=(source,instruction)=>{if(instruction.Opcode==0x20C){if(ReferenceEquals(instruction,pageDraws[page]))pagePublication=publications();else if(ReferenceEquals(instruction,fieldDraw))fieldPublication=publications();}};
        vm.ManagedInstruction+=observe;
    }
    private int G(uint key)=>vm.TryGetGlobalInteger(key,out var value)?value:0;
    private string Rng()=>vm.RandomState+"/"+vm.RandomModuloCount+"/"+vm.RandomPhase+"/"+vm.LastRandomValue;
    // Pages leave hit-test insets L[1..4] unwritten; their 0x12E reads use ValueOrZero (same as FELLOW).
    private int Geometry(uint index)
    {
        if(vm.TryGetLocalInteger(index,out var value))return value;
        Require(index>=1&&index<=4,"authored page geometry cell missing: "+index);
        return 0;
    }
    private bool AtField(Sys4VmTrace pass)=>vm.IsExecutingScript(field.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x5284);
    private bool AtPage(Sys4VmTrace pass)=>vm.IsExecutingScript(pages[page].Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,PageWaits[page]);
    internal void Begin(Sys4VmTrace pass)
    {
        Require(Current==Stage.NotStarted&&!disposed&&AtField(pass),"one-shot begin at controllable FIELD");
        baseline=vm.CaptureGlobalDataSnapshot();baselineRng=Rng();
        var point=CanonicalPartyEntry623.ReadFieldPoint(vm,Focus);
        click=new RouteTableClick("Info660 FIELD",point,Focus,1,stage);clickPublication=publications();mark=trace.Count;
        Events.Add("live-FIELD-Info12:"+point[0]+","+point[1]+" rng="+baselineRng);
        Current=Stage.Click;click.Step(vm,trace,passes,false);
    }
    internal void Step(Sys4VmTrace pass)
    {
        Require(!disposed&&!Completed&&Current!=Stage.NotStarted,"active diagnostic required");
        Require(pass.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal VM");
        if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(pass)||Sys4CanonicalMovieStack.IsBlockedHostPass(pass)||CanonicalRoutePass570.IsEmptyShortSleepPoll(pass))return;
        Require(++passes<=40000,"bounded diagnostic pass budget");
        switch(Current)
        {
            case Stage.Click:
                click!.Step(vm,trace,passes);
                if(click.Complete){Events.AddRange(click.Events.Select(e=>"page"+page+":"+e));Current=Stage.AwaitPage;}
                break;
            case Stage.AwaitPage:
                if(AtPage(pass)&&pagePublication>=clickPublication&&publications()>pagePublication)
                {
                    if(page==0)Require(trace.LastCall.TryGetValue(Info,out var actual)&&ReferenceEquals(actual,fieldCall),"INFO entered through exact FIELD Info call");
                    Require(trace.Ran(pages[page].Script,mark)&&G(0xFD431)==page,"page"+page+" executed for G[FD431]");
                    Events.Add("page"+page+":authored-page-published:"+pages[page].NumericId);capture("info-page-"+page);
                    if(Selections.Any(x=>x.Page==page)){var sel=Selections.Single(x=>x.Page==page);StartSelect(sel.Row);break;}
                    NextOrClose();
                }
                break;
            case Stage.SelectClick:
                click!.Step(vm,trace,passes);
                if(click.Complete){Events.AddRange(click.Events.Select(e=>"page"+page+":select:"+e));Current=Stage.AwaitSelect;}
                break;
            case Stage.AwaitSelect:
                {
                    var sel=Selections.Single(x=>x.Page==page);
                    if(AtPage(pass)&&(sel.Description==0||trace.Ran(descriptions[sel.Description],mark))&&pagePublication>=clickPublication&&publications()>pagePublication)
                    {
                        Events.Add("page"+page+(sel.Description==0?":row-selected-republished":":authored-description-ran:"+sel.Description));capture("info-page-"+page+"-selected");NextOrClose();
                    }
                }
                break;
            case Stage.TabClick:
                click!.Step(vm,trace,passes);
                if(click.Complete){Events.AddRange(click.Events.Select(e=>"page"+page+":"+e));Current=Stage.AwaitPage;}
                break;
            case Stage.CloseIdle:if(AtPage(pass)&&trace.Since(mark,0x108)){stage(new Sys4InputSnapshot(true,false,true,false,closePoint[0],closePoint[1]));mark=trace.Count;Current=Stage.ClosePress;}break;
            case Stage.ClosePress:if(trace.Since(mark,0x108)){stage(new Sys4InputSnapshot(true,false,false,false,closePoint[0],closePoint[1]));mark=trace.Count;returnPublication=publications();Current=Stage.CloseRelease;}break;
            case Stage.CloseRelease:if(trace.Since(mark,0x108)){Events.Add("page"+page+":right-release-sampled");Current=Stage.AwaitField;}break;
            case Stage.AwaitField:
                if(AtField(pass)&&fieldPublication>=returnPublication&&publications()>fieldPublication)FinishField();
                break;
        }
    }
    private void StartSelect(int row)
    {
        var entry=10+row;var point=CanonicalPartySmoke652.Point(Geometry,entry);
        click=new RouteTableClick("Info660 page"+page+" row"+row,point,entry,1,stage);clickPublication=publications();mark=trace.Count;Current=Stage.SelectClick;click.Step(vm,trace,passes,false);
    }
    private void NextOrClose()
    {
        if(page<7)
        {
            page++;pagePublication=-1;var point=CanonicalPartySmoke652.Point(Geometry,page);
            click=new RouteTableClick("Info660 tab"+page,point,page,1,stage);clickPublication=publications();mark=trace.Count;Current=Stage.TabClick;click.Step(vm,trace,passes,false);
        }
        else
        {
            // Close point: any position; reuse the last clicked point (cursor stays put).
            closePoint=CanonicalPartySmoke652.Point(Geometry,page);
            stage(new Sys4InputSnapshot(true,false,false,false,closePoint[0],closePoint[1]));mark=trace.Count;Current=Stage.CloseIdle;
        }
    }
    private void FinishField()
    {
        var after=vm.CaptureGlobalDataSnapshot();var diff=Diff(baseline!,after);
        // Unwritten→0 cells equal the ValueOrZero reads before them (authored 0x1A3 current-data restores); list only the rest.
        var materialized=diff.Where(k=>k.EndsWith(":->0")).ToList();var changed=diff.Except(materialized).ToList();
        Events.Add("authored-Info-right-close-returned-FIELD FD431="+G(0xFD431)+" globalsChanged="+diff.Count+" unwrittenToZero="+materialized.Count+
            (materialized.Count==0?"":" zeroRanges="+Ranges(materialized))+" valueChanges="+changed.Count+(changed.Count==0?"":" keys="+string.Join(",",changed))+" rngUnchanged="+(Rng()==baselineRng));
        capture("info-field-return");Current=Stage.Complete;Dispose();
    }
    internal static string Ranges(IEnumerable<string> keys)
    {
        var cells=keys.Select(k=>Convert.ToUInt32(k.Substring(1,k.IndexOf(':')-1),16)).OrderBy(x=>x).ToList();var parts=new List<string>();
        for(var i=0;i<cells.Count;){var j=i;while(j+1<cells.Count&&cells[j+1]-cells[j]<=4)j++;parts.Add(cells[i].ToString("X")+".."+cells[j].ToString("X")+"#"+(j-i+1));i=j+1;}
        return string.Join(",",parts);
    }
    internal static List<string> Diff(Sys4GlobalDataSnapshot a,Sys4GlobalDataSnapshot b)
    {
        var keys=new List<string>();
        foreach(var k in a.Integers.Keys.Union(b.Integers.Keys).OrderBy(x=>x))
            if(!a.Integers.TryGetValue(k,out var x)||!b.Integers.TryGetValue(k,out var y)||x!=y)keys.Add("i"+k.ToString("X")+(a.Integers.TryGetValue(k,out var o)?":"+o:":-")+">"+(b.Integers.TryGetValue(k,out var n)?n.ToString():"-"));
        foreach(var k in a.Floats.Keys.Union(b.Floats.Keys).OrderBy(x=>x))
            if(!a.Floats.TryGetValue(k,out var x)||!b.Floats.TryGetValue(k,out var y)||BitConverter.SingleToInt32Bits(x)!=BitConverter.SingleToInt32Bits(y))keys.Add("f"+k.ToString("X"));
        foreach(var k in a.Strings.Keys.Union(b.Strings.Keys).OrderBy(x=>x))
            if(!a.Strings.TryGetValue(k,out var x)||!b.Strings.TryGetValue(k,out var y)||!string.Equals(x,y,StringComparison.Ordinal))keys.Add("s"+k.ToString("X"));
        return keys;
    }
    public void Dispose(){if(disposed)return;vm.ManagedInstruction-=observe;trace.Detach();disposed=true;}
}
}
