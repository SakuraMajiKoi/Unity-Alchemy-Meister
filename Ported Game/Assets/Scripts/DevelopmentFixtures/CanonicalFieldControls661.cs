#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Explicit owned diagnostic only. FIELD left-click focus handlers (effective FIELD 0c93c681…):
// 16 Control 0xA4D4 / 17 Element 0xA614 / 18 None 0xA754: G[4F9A6] bits1/2 → (G&6)=2/4/0, DRAWMINIMAP when bit8 clear;
// 19 minus 0xA894: toggle G[4F9A6] bit8 (0x100), DRAWMINIMAP + redraw subroutines; 20 minimap 0xA994: cell
// ((x-20)/10,(y-85)/10) clamped to G[4287]/G[4288] → view scroll A465; 21 quit 0xABD0: SBUNKI17466 "End this
// search?" Yes/No (G[1372D8]=7 → right release picks the last option, No); 9 turn 0x9A60: per-unit reset then
// 8F9D turn advance. Staged mouse input through the guarded path is the sole mutation.
internal sealed class CanonicalFieldControls661:IDisposable
{
    internal enum Stage{NotStarted,Click,AwaitField,AwaitQuitDialog,QuitIdle,QuitPress,QuitRelease,Complete}
    private readonly (int Focus,string Name,int Expect)[] steps={(17,"element",4),(18,"none",0),(16,"control",2),(19,"minus-toggle",-1),(19,"minus-restore",-1),(20,"minimap",-1),(9,"turn",-1)};
    // 661B: quit (entry21) is authored-disabled on the first map: FIELD 0x10318/0x103F0 write L[FF8] (entry21 left)=2000 when
    // G[4A6D][378B]==0&&G[14C4E4][378B]==0&&G[537F8]==0, or G[428E]==-1&&59<=G[428F]<=61. Asserted, not clicked.
    private readonly Sys4Vm vm;private readonly Sys4ResolvedScript field,sbunki;
    private readonly Action<Sys4InputSnapshot> stage;private readonly Func<int> publications;private readonly Action<string> capture;
    private readonly RouteTrace trace;private readonly Action<Sys4Script,Sys4Instruction> observe;private readonly Sys4Instruction fieldDraw,sbunkiDraw;
    private RouteTableClick? click;private int step,passes,clickPublication,fieldPublication=-1,sbunkiPublication=-1;private long mark;
    private int[] point=Array.Empty<int>();private int[] lastPoint=Array.Empty<int>();private int minimapBefore,quitBefore;
    private Sys4GlobalDataSnapshot? before;private string rngBefore="";private bool disposed;
    internal Stage Current{get;private set;}
    internal bool Completed=>Current==Stage.Complete;
    internal string DiagnosticStage=>"Controls/"+(step<steps.Length?steps[step].Name:"done")+"/"+Current;
    internal readonly List<string> Events=new();
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Controls661: "+why);}
    internal static void ValidateSource(Sys4ResolvedScript field,Sys4ResolvedScript sbunki)
    {
        Require(field.NumericId==17735&&sbunki.NumericId==17466,"exact FIELD/SBUNKI identities");
        foreach(var (focus,at) in new[]{(9,0x9A60),(16,0xA4D4),(17,0xA614),(18,0xA754),(19,0xA894),(20,0xA994),(21,0xABD0)})
            Require(field.Script.TryGetInstruction(at,out var i)&&i.Opcode==0x5A&&i.Argument(1).Type==9&&i.Argument(1).RawValue==0x2F57&&i.Argument(2).Type==0&&i.Argument(2).RawValue==(uint)focus,"FIELD focus"+focus+" compare");
        bool Bit(int at,uint op,uint bit)=>field.Script.TryGetInstruction(at,out var i)&&i.Opcode==op&&i.Argument(0).Type==3&&i.Argument(0).RawValue==0x4F9A6&&i.Argument(1).RawValue==bit;
        Require(Bit(0xA580,0x135,1)&&Bit(0xA594,0x136,2)&&Bit(0xA6C0,0x136,1)&&Bit(0xA6D4,0x135,2)&&Bit(0xA800,0x136,1)&&Bit(0xA814,0x136,2)&&Bit(0xA924,0x136,8)&&Bit(0xA944,0x135,8),"display-mode and minimap bit writes");
        Require(field.Script.TryGetInstruction(0xAC34,out var mode)&&mode.Opcode==0x55&&mode.Argument(0).RawValue==0x1372D8&&mode.Argument(1).RawValue==7,"quit dialog mode 7 (right release cancels)");
        Require(field.Script.Instructions.Count(i=>i.Opcode==3&&i.Argument(0).Type==0&&i.Argument(0).RawValue==17466&&i.ByteOffset is 0xADB4 or 0xAF78)==2,"quit SBUNKI calls");
        Require(field.Script.TryGetInstruction(0x10318,out var q1)&&q1.Opcode==0x55&&q1.Argument(0).Type==9&&q1.Argument(0).RawValue==0xFF8&&q1.Argument(1).RawValue==2000&&field.Script.TryGetInstruction(0x103F0,out var q2)&&q2.Opcode==0x55&&q2.Argument(0).RawValue==0xFF8&&q2.Argument(1).RawValue==2000,"quit entry21 authored disable writes");
        Require(field.Script.TryGetInstruction(0x31528,out var draw)&&draw.Opcode==0x20C,"FIELD publication contract");
        Require(sbunki.Script.TryGetInstruction(0xCA8,out var wait)&&wait.Opcode==0xC8&&sbunki.Script.Instructions.Count(i=>i.Opcode==0xC8)==1,"SBUNKI single loop sleep1 at 0xCA8");
        Require(sbunki.Script.TryGetInstruction(0xDBC,out var cancel)&&cancel.Opcode==0x56&&cancel.Argument(1).RawValue==0x1372D8&&cancel.Argument(2).RawValue==4,"SBUNKI right release gated on G[1372D8]&4");
        Require(sbunki.Script.Instructions.Count(i=>i.Opcode==0x20C)>=1,"SBUNKI publication");
    }
    // 661C: turn advance enters the authored turn event (scenario dialogue); advanceMessages applies the same development
    // reveal/message-wait clicks as fast-start initialization (native queued left edges), only during the turn step.
    private readonly Action<Sys4VmTrace> advanceMessages;private readonly Func<string> messageCounts;
    // 661D: the turn-2 event SC2500 (11684) offers the tutorial through BUNKI53 at 0x30D8 (rows "Please teach me." / "No, that's okay.").
    // The diagnostic declines (row1), the shortest authored path back to FIELD. Same BUNKI hit contract as CanonicalFieldBattleRoute:
    // 0x12E over rects L[39+4r], origins L[11+r]/L[25+r], hit point = cursor - window origin L[0]/L[1]. Any other BUNKI site fails closed.
    private int bunkiStage;private int[] bunkiPoint=Array.Empty<int>(),bunkiOffset=Array.Empty<int>();private long bunkiMark;private int bunkiRounds;
    private int L0(uint i)=>vm.TryGetLocalInteger(i,out var v)?v:0;
    internal CanonicalFieldControls661(Sys4Vm vm,Sys4ResolvedScript field,Sys4ResolvedScript sbunki,Action<Sys4InputSnapshot> stage,Func<int> publications,Action<string> capture,Action<Sys4VmTrace> advanceMessages,Func<string> messageCounts)
    {
        ValidateSource(field,sbunki);this.advanceMessages=advanceMessages;this.messageCounts=messageCounts;
        this.vm=vm;this.field=field;this.sbunki=sbunki;this.stage=stage;this.publications=publications;this.capture=capture;
        field.Script.TryGetInstruction(0x31528,out fieldDraw!);
        var sbDraws=new HashSet<Sys4Instruction>(sbunki.Script.Instructions.Where(i=>i.Opcode==0x20C));sbunkiDraw=sbDraws.First();
        trace=new RouteTrace(vm);
        observe=(source,instruction)=>{if(instruction.Opcode!=0x20C)return;if(ReferenceEquals(instruction,fieldDraw))fieldPublication=publications();else if(sbDraws.Contains(instruction))sbunkiPublication=publications();};
        vm.ManagedInstruction+=observe;
    }
    private int G(uint key)=>vm.TryGetGlobalInteger(key,out var value)?value:0;
    private string Rng()=>vm.RandomState+"/"+vm.RandomModuloCount+"/"+vm.RandomPhase+"/"+vm.LastRandomValue;
    private bool AtField(Sys4VmTrace pass)=>vm.IsExecutingScript(field.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x5284);
    private bool AtSbunki(Sys4VmTrace pass)=>vm.IsExecutingScript(sbunki.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0xCA8);
    internal void Begin(Sys4VmTrace pass){Require(Current==Stage.NotStarted&&!disposed&&AtField(pass),"one-shot begin at controllable FIELD");
        Require(vm.TryGetLocalInteger(0xFF8,out var quitLeft)&&quitLeft==2000,"quit entry21 authored-disabled (L[FF8]=2000)");Events.Add("quit-entry21-authored-disabled L[FF8]=2000 G537F8="+G(0x537F8));Events.Add("initial mode="+(G(0x4F9A6)&6)+" minimapBit="+(G(0x4F9A6)&0x100)+" rng="+Rng());Start();}
    private void Start()
    {
        var (focus,name,_)=steps[step];
        before=vm.CaptureGlobalDataSnapshot();rngBefore=Rng();minimapBefore=G(0x4F9A6)&0x100;quitBefore=G(0x2A2DDF);
        point=CanonicalPartyEntry623.ReadFieldPoint(vm,focus);
        // FIELD hit-tests only on cursor movement (0x5664); an unmoved repeat shifts one pixel, still verified as the same entry.
        if(lastPoint.Length==2&&lastPoint[0]==point[0]&&lastPoint[1]==point[1])point=new[]{point[0]+1,point[1]};
        lastPoint=point;
        click=new RouteTableClick("Controls661 "+name,point,focus,1,stage);clickPublication=publications();mark=trace.Count;
        Events.Add(name+":live-FIELD-focus"+focus+":"+point[0]+","+point[1]);Current=Stage.Click;click.Step(vm,trace,passes,false);
    }
    internal void Step(Sys4VmTrace pass)
    {
        Require(!disposed&&!Completed&&Current!=Stage.NotStarted,"active diagnostic required");
        Require(pass.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal VM");
        if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(pass)||Sys4CanonicalMovieStack.IsBlockedHostPass(pass)||CanonicalRoutePass570.IsEmptyShortSleepPoll(pass))return;
        var (focus,name,expect)=steps[step];
        if(focus==9&&Current==Stage.AwaitField){advanceMessages(pass);if(TurnBunki(pass))return;}
        Require(++passes<=(focus==9?200000:60000),"bounded diagnostic pass budget");
        switch(Current)
        {
            case Stage.Click:
                click!.Step(vm,trace,passes);
                if(click.Complete)Current=focus==21?Stage.AwaitQuitDialog:Stage.AwaitField;
                break;
            case Stage.AwaitQuitDialog:
                if(AtSbunki(pass)&&sbunkiPublication>=clickPublication&&publications()>sbunkiPublication)
                {Events.Add(name+":authored-SBUNKI-published");capture("controls-quit-dialog");stage(new Sys4InputSnapshot(true,false,false,false,point[0],point[1]));mark=trace.Count;Current=Stage.QuitIdle;}
                break;
            case Stage.QuitIdle:if(AtSbunki(pass)&&trace.Since(mark,0x108)){stage(new Sys4InputSnapshot(true,false,true,false,point[0],point[1]));mark=trace.Count;Current=Stage.QuitPress;}break;
            case Stage.QuitPress:if(trace.Since(mark,0x108)){stage(new Sys4InputSnapshot(true,false,false,false,point[0],point[1]));mark=trace.Count;clickPublication=publications();Current=Stage.QuitRelease;}break;
            case Stage.QuitRelease:if(trace.Since(mark,0x108)){Events.Add(name+":right-release-sampled");Current=Stage.AwaitField;}break;
            case Stage.AwaitField:
                if(AtField(pass)&&fieldPublication>=clickPublication&&publications()>fieldPublication)
                {
                    var mode=G(0x4F9A6)&6;var minimap=G(0x4F9A6)&0x100;
                    if(expect>=0)Require(mode==expect,name+" display mode "+mode+" expected "+expect);
                    if(name=="minus-toggle")Require(minimap!=minimapBefore,"minus toggles minimap bit");
                    if(name=="minus-restore")Require(minimap!=minimapBefore,"second minus restores minimap bit");
                    if(focus==21)Require(G(0x2A2DDF)==quitBefore,"cancelled quit leaves search-end flag unchanged");
                    var diff=CanonicalInfo660.Diff(before!,vm.CaptureGlobalDataSnapshot());var materialized=diff.Where(k=>k.EndsWith(":->0")).ToList();var changed=diff.Except(materialized).ToList();
                    Events.Add(name+":returned-FIELD mode="+mode+" minimapBit="+minimap+(focus==20&&vm.TryGetLocalInteger(0x2F77,out var cx)&&vm.TryGetLocalInteger(0x2F78,out var cy)?" cell="+cx+","+cy:"")+
                        (focus==21?" G1372D8="+G(0x1372D8)+" G137131="+G(0x137131)+" G2A2DDF="+G(0x2A2DDF):"")+(focus==9?" messageClicks="+messageCounts()+" bunkiRounds="+bunkiRounds:"")+
                        " unwrittenToZero="+materialized.Count+" valueChanges="+changed.Count+(changed.Count==0?"":" keys="+string.Join(",",changed.Take(64))+(changed.Count>64?",…":""))+" rngUnchanged="+(Rng()==rngBefore));
                    capture("controls-"+name);
                    if(++step<steps.Length)Start();else{Current=Stage.Complete;Dispose();}
                }
                break;
        }
    }
    private bool TurnBunki(Sys4VmTrace pass)
    {
        var at=pass.ActiveScriptName=="BUNKI.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0xCC8);
        if(bunkiStage==4&&pass.ActiveScriptName!="BUNKI.BIN")bunkiStage=0;
        if(!at||bunkiStage==4)return false;
        const int row=1;
        switch(bunkiStage)
        {
            case 0:
                Require(trace.LastCall.TryGetValue(53,out var caller)&&caller.ByteOffset==0x30D8&&caller.Opcode==3&&caller.Argument(0).Type==0&&caller.Argument(0).RawValue==53,"turn event BUNKI caller is the SC2500 tutorial offer at 0x30D8");
                Require(G(0x136F85)==2,"tutorial offer has two rows");
                vm.InputState.ReadPosition(out var bx,out var by);stage(new Sys4InputSnapshot(true,false,false,false,bx+7,by+7));bunkiMark=trace.Count;bunkiStage=1;bunkiRounds++;Events.Add("turn:SC2500-tutorial-offer-BUNKI");capture("controls-turn-tutorial-offer");break;
            case 1:
                if(trace.Since(bunkiMark,0x12E))
                {
                    var r=new[]{L0(0x39+4*row),L0(0x3A+4*row),L0(0x3B+4*row),L0(0x3C+4*row),L0(0x11+row),L0(0x25+row)};bunkiOffset=new[]{L0(0),L0(1)};
                    bunkiPoint=new[]{r[4]+(r[0]+r[1])/2+bunkiOffset[0],r[5]+(r[2]+r[3])/2+bunkiOffset[1]};
                    stage(new Sys4InputSnapshot(true,false,false,false,bunkiPoint[0],bunkiPoint[1]));bunkiMark=trace.Count;bunkiStage=2;
                }
                break;
            case 2:
                if(trace.Since(bunkiMark,0x12E)&&vm.LastRectangleHitX==bunkiPoint[0]-bunkiOffset[0]&&vm.LastRectangleHitY==bunkiPoint[1]-bunkiOffset[1])
                {Require(vm.LastRectangleHitResult==row,"BUNKI reports row1 (decline) under the cursor; got "+vm.LastRectangleHitResult);stage(new Sys4InputSnapshot(true,true,false,false,bunkiPoint[0],bunkiPoint[1]));bunkiMark=trace.Count;bunkiStage=3;}
                break;
            case 3:
                if(trace.Since(bunkiMark,0x108)){stage(new Sys4InputSnapshot(true,false,false,false,bunkiPoint[0],bunkiPoint[1]));bunkiStage=4;Events.Add("turn:declined-tutorial-row1");}
                break;
        }
        return true;
    }
    public void Dispose(){if(disposed)return;vm.ManagedInstruction-=observe;trace.Detach();disposed=true;}
}
}
