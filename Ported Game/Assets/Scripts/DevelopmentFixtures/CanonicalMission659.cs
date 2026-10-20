#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Explicit owned diagnostic only. Mission is FIELD focus11 (eq L[2F57],11 at 0xA218)
// → SE13381, 0xB5(1), call-script AIM17524 at 0xA270 → FIELD 0x1752 → 0x3329.
// AIM re-entry (0x534D5==0) draws surface 42, loops get-input/sleep1 at 0x3FC and
// closes on a left (local5 bit0) or right (bit1) press-then-release sampled by
// 0x108 in its mouse callback. Staged mouse input is the sole mutation path.
internal sealed class CanonicalMission659:IDisposable
{
    internal enum Stage{NotStarted,Click,AwaitAim,Idle,Press,Release,AwaitField,Complete}
    private const int Focus=11,Aim=17524;
    private readonly Sys4Vm vm;private readonly Sys4ResolvedScript field,aim;
    private readonly Action<Sys4InputSnapshot> stage;private readonly Func<int> publications;private readonly Action<string> capture;
    private readonly RouteTrace trace;private readonly Action<Sys4Script,Sys4Instruction> observe;
    private readonly Sys4Instruction call;
    private RouteTableClick? click;private int[] point=Array.Empty<int>();
    private int round,passes,clickPublication,aimPublication=-1,fieldPublication=-1,returnPublication;private long mark,aimMark;
    private Sys4GlobalDataSnapshot? baseline;private string baselineRng="";
    private bool disposed;
    internal Stage Current{get;private set;}
    internal bool Completed=>Current==Stage.Complete;
    internal string DiagnosticStage=>"Mission"+round+"/"+Current;
    internal readonly List<string> Events=new();
    // Round 0 closes with the left button, round 1 with the right button: both authored AIM close paths.
    private bool RightClose=>round==1;
    internal CanonicalMission659(Sys4Vm vm,Sys4ResolvedScript field,Sys4ResolvedScript aim,Action<Sys4InputSnapshot> stage,Func<int> publications,Action<string> capture)
    {
        this.vm=vm;this.field=field;this.aim=aim;this.stage=stage;this.publications=publications;this.capture=capture;
        var contracts=ValidateSource(field,aim);call=contracts.Call;var draw=contracts.AimDraw;var fieldDraw=contracts.FieldDraw;
        trace=new RouteTrace(vm);
        observe=(source,instruction)=>{if(ReferenceEquals(source,aim.Script)&&ReferenceEquals(instruction,draw))aimPublication=publications();if(ReferenceEquals(source,field.Script)&&ReferenceEquals(instruction,fieldDraw))fieldPublication=publications();};
        vm.ManagedInstruction+=observe;
    }
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Mission659: "+why);}
    internal readonly struct Source{internal readonly Sys4Instruction Call,AimDraw,FieldDraw;internal Source(Sys4Instruction c,Sys4Instruction a,Sys4Instruction f){Call=c;AimDraw=a;FieldDraw=f;}}
    // Byte offsets on effective FIELD 0c93c681…/AIM 1dfb864d…; headless probe --mission659 checks the same contracts.
    internal static Source ValidateSource(Sys4ResolvedScript field,Sys4ResolvedScript aim)
    {
        Require(field.NumericId==17735&&aim.NumericId==Aim,"exact FIELD/AIM resource identity");
        Require(field.Script.TryGetInstruction(0xA218,out var focus)&&focus.Opcode==0x5A&&focus.ArgumentCount==3&&focus.Argument(1).Type==9&&focus.Argument(1).RawValue==0x2F57&&focus.Argument(2).Type==0&&focus.Argument(2).RawValue==Focus,"FIELD Mission focus11 source contract");
        Require(field.Script.TryGetInstruction(0xA270,out var call)&&call.Opcode==3&&call.ArgumentCount==1&&call.Argument(0).Type==0&&call.Argument(0).RawValue==Aim,"FIELD Mission authored AIM call");
        Require(aim.Script.TryGetInstruction(0x3FC,out var wait)&&wait.Opcode==0xC8&&wait.Argument(0).RawValue==1,"AIM input-loop wait contract");
        Require(aim.Script.TryGetInstruction(0x420,out var draw)&&draw.Opcode==0x20C,"AIM callback publication contract");
        Require(aim.Script.TryGetInstruction(0x444,out var buttons)&&buttons.Opcode==0x108,"AIM button sample contract");
        Require(aim.Script.TryGetInstruction(0x1ACC,out var close)&&close.Opcode==0xA0&&close.Argument(0).RawValue==0x534D5,"AIM close first-show branch contract");
        Require(field.Script.TryGetInstruction(0x31528,out var fieldDraw)&&fieldDraw.Opcode==0x20C,"FIELD return publication contract");
        return new Source(call,draw,fieldDraw);
    }
    private int G(uint key)=>vm.TryGetGlobalInteger(key,out var value)?value:0;
    private string Rng()=>vm.RandomState+"/"+vm.RandomModuloCount+"/"+vm.RandomPhase+"/"+vm.LastRandomValue;
    private bool AtField(Sys4VmTrace pass)=>vm.IsExecutingScript(field.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x5284);
    private bool AtAim(Sys4VmTrace pass)=>vm.IsExecutingScript(aim.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x3FC);
    private void Snap(bool down)=>stage(new Sys4InputSnapshot(true,down&&!RightClose,down&&RightClose,false,point[0],point[1]));
    internal void Begin(Sys4VmTrace pass){Require(Current==Stage.NotStarted&&!disposed,"one-shot begin");Start(pass);}
    private void Start(Sys4VmTrace pass)
    {
        Require(AtField(pass),"actual controllable FIELD boundary required");
        // Authored precondition: startup AIM cleared its first-show flag at 0x6FF, so re-entry takes the no-fade path.
        Require(G(0x534D5)==0,"AIM first-show flag cleared by startup AIM");
        baseline=vm.CaptureGlobalDataSnapshot();baselineRng=Rng();
        point=CanonicalPartyEntry623.ReadFieldPoint(vm,Focus);
        // 659B: FIELD hit-tests on loop entry (0x51F8) and otherwise only in its cursor-move
        // handler (0x5664). Round1 starts where round0 released, so it moves one pixel to
        // produce an observable authored hit-test; RouteTableClick still requires entry11.
        if(round>0)point=new[]{point[0]+1,point[1]};
        click=new RouteTableClick("Mission659 round"+round,point,Focus,1,stage);clickPublication=publications();aimMark=trace.Count;
        Events.Add("round"+round+":live-FIELD-Mission11:"+point[0]+","+point[1]+" rng="+baselineRng);
        Current=Stage.Click;click.Step(vm,trace,passes,false);
    }
    internal void Step(Sys4VmTrace pass)
    {
        Require(!disposed&&!Completed&&Current!=Stage.NotStarted,"active diagnostic required");
        Require(pass.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal VM");
        if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(pass)||Sys4CanonicalMovieStack.IsBlockedHostPass(pass)||CanonicalRoutePass570.IsEmptyShortSleepPoll(pass))return;
        Require(++passes<=20000,"bounded diagnostic pass budget");
        switch(Current)
        {
            case Stage.Click:
                click!.Step(vm,trace,passes);if(click.Complete){Events.AddRange(click.Events.Select(e=>"round"+round+":"+e));Current=Stage.AwaitAim;}break;
            case Stage.AwaitAim:
                if(AtAim(pass)&&aimPublication>=clickPublication&&publications()>aimPublication)
                {
                    Require(trace.LastCall.TryGetValue(Aim,out var actual)&&ReferenceEquals(actual,call),"AIM entered through exact FIELD Mission call");
                    Require(trace.Ran(aim.Script,aimMark),"prepared AIM executed");
                    Events.Add("round"+round+":authored-AIM-published");capture("mission-"+round);
                    Snap(false);mark=trace.Count;Current=Stage.Idle;
                }
                break;
            case Stage.Idle:if(AtAim(pass)&&trace.Since(mark,0x108)){Snap(true);mark=trace.Count;Current=Stage.Press;}break;
            case Stage.Press:if(trace.Since(mark,0x108)){Snap(false);mark=trace.Count;returnPublication=publications();Current=Stage.Release;}break;
            case Stage.Release:if(trace.Since(mark,0x108)){Events.Add("round"+round+":"+(RightClose?"right":"left")+"-release-sampled");Current=Stage.AwaitField;}break;
            case Stage.AwaitField:
                if(AtField(pass)&&fieldPublication>=returnPublication&&publications()>fieldPublication)
                {
                    var after=vm.CaptureGlobalDataSnapshot();var diff=Diff(baseline!,after);var rng=Rng();
                    Events.Add("round"+round+":authored-AIM-"+(RightClose?"right":"left")+"-close-returned-FIELD globalsChanged="+diff.Count+(diff.Count==0?"":" keys="+string.Join(",",diff.Take(32)))+" rngUnchanged="+(rng==baselineRng));
                    capture("mission-"+round+"-field-return");
                    if(++round<2)Start(pass);else{Current=Stage.Complete;Dispose();}
                }
                break;
        }
    }
    // Numeric keys only; no string content is recorded.
    private static List<string> Diff(Sys4GlobalDataSnapshot a,Sys4GlobalDataSnapshot b)
    {
        var keys=new List<string>();
        foreach(var k in a.Integers.Keys.Union(b.Integers.Keys).OrderBy(x=>x))
            if(!a.Integers.TryGetValue(k,out var x)||!b.Integers.TryGetValue(k,out var y)||x!=y)keys.Add("i"+k.ToString("X"));
        foreach(var k in a.Floats.Keys.Union(b.Floats.Keys).OrderBy(x=>x))
            if(!a.Floats.TryGetValue(k,out var x)||!b.Floats.TryGetValue(k,out var y)||BitConverter.SingleToInt32Bits(x)!=BitConverter.SingleToInt32Bits(y))keys.Add("f"+k.ToString("X"));
        foreach(var k in a.Strings.Keys.Union(b.Strings.Keys).OrderBy(x=>x))
            if(!a.Strings.TryGetValue(k,out var x)||!b.Strings.TryGetValue(k,out var y)||!string.Equals(x,y,StringComparison.Ordinal))keys.Add("s"+k.ToString("X"));
        return keys;
    }
    public void Dispose(){if(disposed)return;vm.ManagedInstruction-=observe;trace.Detach();disposed=true;}
}
}
