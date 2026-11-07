#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// 670 automatic Debug Map play (development fixture, opt-in --canonical-field-debug-autoplay <category> all|leader). FIELD's own AI plays the
// party: a participant acts in the phase G4FDCB equal to its category G60CAE[id] (FIELD phase scan @0x91E5); category 1 is the human side, the
// only one gated out of the automatic battle-routine sequence (FIELD @0x8CAD..0x8CD0). Each human phase the driver
//  1. deploys one more party unit through the game's own UI while fewer than DeployTarget are on the map: an empty Select Unit slot (FIELD entry),
//     a FELLOW unit card, FELLOW's Deploy button (entry 51), then a placement square next to the deployment gate (screen centre after Deploy);
//  2. moves every category-1 participant to the requested AI category and gives it the rule rows of an opponent that uses movement method 6;
//  3. clicks turn end (FIELD entry 9).
// Otherwise it only acknowledges authored messages (ADV, MES.BIN boxes) and engages SELACT defence prompts. Development state injection and
// staged input only: never a default, never a save. Every step fails closed when the expected native state does not follow.
internal sealed class CanonicalDebugAutoPlay670:IDisposable
{
    private const uint Category=0x60CAE,Phase=0x4FDCB,Active=0x53C16,RuleRow=0x61ED8,RuleMethods=0x14D09E;
    private const int DeployTarget=4,ScreenCentreX=512,ScreenCentreY=288,CellPitch=80;
    // FELLOW deploy list (generated map, initial page): unit cards are entries 9..14 (two rows of three). Entry 11 is the deployed leader and
    // entry 10 a level-1 unit, so the queue deploys 9, 12, 13, 14. Success is verified by a new active participant, never assumed.
    private static readonly int[] CardQueue={9,12,13,14};
    private enum Deploy{None,SlotClick,FellowWait,CardClick,DeployClick,PlaceWait,PlaceClick,PlaceVerify,CancelMoveOut,CancelHeld,CancelReturn}
    private readonly Sys4Vm vm;private readonly Sys4ResolvedScript field;private readonly Action<Sys4InputSnapshot> stage;
    private readonly Action<string> capture;private readonly Action<Sys4VmTrace> advanceMessages;private readonly RouteTrace trace;private readonly int category,turnLimit;private readonly bool keepLeader;
    private RouteTableClick? click,selact;
    private int captures,mesStep,mesPasses,mesBoxes,passes,turns,battles,selacts,idle,lastPhase=-1,lastProgressPass,donor=-1;
    private bool inBattle,started,sawOtherScript;
    private Deploy deploy;private long cancelMark;private int deployFailures,deployPasses,cardIndex,placeCandidate,activeBefore;private List<int[]> placeCandidates=new();
    private int[] lastPoint={-1,-1};
    internal bool Completed{get;private set;}
    internal string Outcome{get;private set;}="running";
    internal readonly List<string> Events=new();
    internal Action<string>? Logged{get;set;}
    private void Event(string e){Events.Add(e);Logged?.Invoke(e);}
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("AutoPlay670: "+why);}
    internal CanonicalDebugAutoPlay670(Sys4Vm vm,Sys4ResolvedScript field,int category,int turnLimit,bool keepLeader,Action<Sys4InputSnapshot> stage,Action<string> capture,Action<Sys4VmTrace> advanceMessages)
    {
        Require(field.NumericId==17735,"FIELD identity");Require(category is 0 or >=2 and <=4,"category must be 0, 2, 3 or 4 (1 is the human side)");Require(turnLimit>0,"turn limit");
        this.vm=vm;this.field=field;this.category=category;this.turnLimit=turnLimit;this.keepLeader=keepLeader;this.stage=stage;this.capture=capture;this.advanceMessages=advanceMessages;trace=new RouteTrace(vm);
    }
    private int G(uint key)=>vm.TryGetGlobalInteger(key,out var value)?value:0;
    private int Lz(uint i)=>vm.TryGetLocalInteger(i,out var v)?v:0;
    private bool AtField(Sys4VmTrace pass)=>vm.IsExecutingScript(field.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x5284);
    private bool IsActive(int id)=>(G(Active+(uint)id)&1)!=0;
    // Party participants are 1..9 (spawned opponents use 10..48, RecordSpawnSlot.md); a party member stays a party member after its category moves.
    private int ActiveParty(){var n=0;for(var id=1;id<=9;id++)if(IsActive(id))n++;return n;}
    internal void Begin(Sys4VmTrace pass)
    {
        Require(!started&&AtField(pass),"one-shot begin at controllable FIELD");started=true;
        // 670G: MVRTN 0x4482 reads the participant's rule row G61ED8[p*3+G320B]; party rows are unwritten (row 0, empty list), so the AI only
        // ends their action. AI party members copy the three rule rows of the first active category-2 participant whose method list
        // G14D09E[row*50+entry] (0 ends it) contains movement method 6 (RTN_M006, nearest opponent).
        for(var id=1;id<=49&&donor<0;id++)
        {
            if(!IsActive(id)||G(Category+(uint)id)!=2)continue;
            var row=G(RuleRow+(uint)id*3);
            for(var e=0;e<50;e++){var m=G(RuleMethods+(uint)(row*50+e));if(m==0)break;if(m==6){donor=id;break;}}
        }
        Require(donor>0,"an active opponent whose rule row lists movement method 6");
        Event("ready party="+ActiveParty()+" donor="+donor+" ruleRow="+G(RuleRow+(uint)donor*3)+" phase="+G(Phase));capture("autoplay-ready");
        HumanPhase();
    }
    // One human phase: deploy if wanted (continues in StepDeploy), otherwise hand the party to the AI and end the turn.
    private void HumanPhase()
    {
        if(ActiveParty()<DeployTarget&&cardIndex<CardQueue.Length&&ActiveParty()<9){StartDeploy();return;}
        HandToAi();ClickTurnEnd();
    }
    private void HandToAi()
    {
        var moved=new List<int>();var kept=-1;
        for(var id=1;id<=49;id++)
        {
            if(!IsActive(id)||G(Category+(uint)id)!=1)continue;
            // 670C: keepLeader leaves the lowest category-1 participant human (it then only waits).
            if(keepLeader&&kept<0&&id==1){kept=id;continue;}
            vm.SetGlobalInteger(Category+(uint)id,category);
            for(var k=0u;k<3;k++)vm.SetGlobalInteger(RuleRow+(uint)id*3+k,G(RuleRow+(uint)donor*3+k));
            moved.Add(id);
        }
        if(moved.Count>0)Event("party-to-ai 1->"+category+" ids="+string.Join(",",moved)+(kept>0?" kept="+kept:""));
    }
    private void ClickField(string label,int entry,int[] p)
    {
        // FIELD hit-tests (0x12E) only after the cursor moves: a click on the point the cursor already rests on would never be hit-tested (and the
        // resting cursor opens FIELD's hover help), so a repeated point moves by one pixel, as in the 666 driver.
        if(p[0]==lastPoint[0]&&p[1]==lastPoint[1])p=new[]{p[0]+1,p[1]};lastPoint=p;
        click=new RouteTableClick("AutoPlay670 "+label,p,entry,1,stage);click.Step(vm,trace,passes,false);
    }
    private void ClickTurnEnd()
    {
        turns++;sawOtherScript=false;idle=0;lastProgressPass=passes;
        var p=CanonicalPartyEntry623.ReadFieldPoint(vm,9);
        Event("turn-"+turns+"-end-click party="+ActiveParty()+" phase="+G(Phase));capture("autoplay-turnclick-"+turns);ClickField("turn",9,p);
    }
    // FIELD hit table (count L[2EE4], rectangles L[FA4+4i], origins L[4+i]/L[7D4+i], insets L0..L3 unwritten-zero): the entry containing a point.
    private int FieldEntryAt(int x,int y)
    {
        var count=Lz(0x2EE4);
        for(var e=0;e<count;e++)
        {
            var r=0xFA4u+(uint)e*4;if(Lz(r+1)<=Lz(r)||Lz(r+3)<=Lz(r+2))continue;
            var dx=x-Lz(4+(uint)e);var dy=y-Lz(0x7D4+(uint)e);
            if(dx>=Lz(r)-Lz(1)&&dx<=Lz(r+1)-Lz(0)&&dy>=Lz(r+2)-Lz(3)&&dy<=Lz(r+3)-Lz(2))return e;
        }
        return -1;
    }
    private static int FellowLocal(Sys4Vm vm,uint i)=>vm.TryGetLocalInteger(i,out var v)?v:0;
    private void StartDeploy()
    {
        // Bottom bar: deployed party first, then the empty Select Unit slots; the first empty slot is at slot index = deployed count.
        var party=ActiveParty();var slot=FieldEntryAt(40+60*party,526);
        Require(slot==party,"the first empty Select Unit slot is FIELD entry "+party+" (got "+slot+")");
        activeBefore=party;deploy=Deploy.SlotClick;deployPasses=0;Event("deploy-start slot="+slot+" card="+CardQueue[cardIndex]);
        ClickField("deploy slot",slot,CanonicalPartyEntry623.ReadFieldPoint(vm,slot));
    }
    private void StepDeploy(Sys4VmTrace pass)
    {
        Require(++deployPasses<=6000,"deployment step "+deploy+" did not advance within 6000 passes");
        switch(deploy)
        {
            case Deploy.SlotClick:deploy=Deploy.FellowWait;deployPasses=0;break;
            case Deploy.FellowWait:
                if(pass.ActiveScriptName=="FELLOW.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0xEC0)&&deployPasses>=60)
                {
                    var card=CardQueue[cardIndex++];var c=CanonicalPartySmoke652.Point(i=>FellowLocal(vm,i),card);
                    click=new RouteTableClick("AutoPlay670 card",c,card,1,stage);click.Step(vm,trace,passes,false);deploy=Deploy.CardClick;deployPasses=0;
                }
                break;
            case Deploy.CardClick:
            {
                // FELLOW entry 51 (24,53)-(233,111): Deploy for the selected card.
                var d=CanonicalPartySmoke652.Point(i=>FellowLocal(vm,i),51);
                click=new RouteTableClick("AutoPlay670 deploy button",d,51,1,stage);click.Step(vm,trace,passes,false);deploy=Deploy.DeployClick;deployPasses=0;break;
            }
            case Deploy.DeployClick:deploy=Deploy.PlaceWait;deployPasses=0;break;
            case Deploy.PlaceWait:
                // FELLOW refuses some deployments (the Deploy button stays inactive, e.g. Command cost 32 over the remaining 6): when FELLOW is still
                // idle 600 passes after the Deploy click, back out with FELLOW's own cancel (CanonicalPartySmoke652 parent cancel: cursor outside the
                // hit table, its 0x12E reports -1, right press held until FELLOW latches L[3F2] bit 2, release) and carry on with the turn.
                if(pass.ActiveScriptName=="FELLOW.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0xEC0)&&deployPasses>=600)
                {
                    deployFailures++;Event("deploy-refused card="+CardQueue[cardIndex-1]+" failures="+deployFailures);capture("autoplay-deploy-refused-"+deployFailures);
                    Outside(false);cancelMark=trace.Count;deploy=Deploy.CancelMoveOut;deployPasses=0;break;
                }
                if(!AtField(pass)||deployPasses<60)break;
                capture("autoplay-deploy-"+cardIndex);
                // Placement squares surround the deployment gate, which FIELD centres after Deploy: candidate cells are the FIELD entries one cell
                // pitch below, left, right and above the centre cell, tried in that order until a new participant is active.
                placeCandidates.Clear();
                foreach(var (dx,dy) in new[]{(0,CellPitch),(-CellPitch,0),(CellPitch,0),(0,-CellPitch)})
                {var e=FieldEntryAt(ScreenCentreX+dx,ScreenCentreY+dy);if(e>=0)placeCandidates.Add(new[]{e,ScreenCentreX+dx,ScreenCentreY+dy});}
                Require(placeCandidates.Count>0,"placement cells around the screen centre");placeCandidate=0;PlaceNext();break;
            case Deploy.PlaceClick:deploy=Deploy.PlaceVerify;deployPasses=0;break;
            case Deploy.CancelMoveOut:
                if(trace.Since(cancelMark,0x12E)&&vm.LastRectangleHitX==Sys4InputState.UnavailableCoordinate&&vm.LastRectangleHitY==Sys4InputState.UnavailableCoordinate&&vm.LastRectangleHitResult==-1)
                {Outside(true);deploy=Deploy.CancelHeld;deployPasses=0;}
                break;
            case Deploy.CancelHeld:
                if(pass.ActiveScriptName=="FELLOW.BIN"&&(Lz(0x3F2)&2)!=0){Outside(false);deploy=Deploy.CancelReturn;deployPasses=0;}
                break;
            case Deploy.CancelReturn:
                if(!AtField(pass)||deployPasses<60)break;
                Event("deploy-cancelled party="+ActiveParty());deploy=Deploy.None;HandToAi();ClickTurnEnd();break;
            case Deploy.PlaceVerify:
                if(!AtField(pass)||deployPasses<60)break;
                if(ActiveParty()>activeBefore){Event("deployed party="+ActiveParty()+" via entry "+placeCandidates[placeCandidate][0]);deploy=Deploy.None;HandToAi();ClickTurnEnd();break;}
                placeCandidate++;Require(placeCandidate<placeCandidates.Count,"no placement candidate deployed the unit");PlaceNext();break;
        }
    }
    private void Outside(bool right)=>stage(new Sys4InputSnapshot(true,false,right,false,Sys4InputState.UnavailableCoordinate,Sys4InputState.UnavailableCoordinate));
    private void PlaceNext()
    {
        var c=placeCandidates[placeCandidate];Event("deploy-place entry="+c[0]+" at "+c[1]+","+c[2]);
        ClickField("place",c[0],CanonicalPartyEntry623.ReadFieldPoint(vm,c[0]));deploy=Deploy.PlaceClick;deployPasses=0;
    }
    private void Finish(string outcome){if(Completed)return;Outcome=outcome;Completed=true;Event("complete "+outcome+" turns="+turns+" battles="+battles+" selact="+selacts+" party="+ActiveParty());capture("autoplay-"+outcome);trace.Detach();}
    internal void Step(Sys4VmTrace pass)
    {
        try{StepCore(pass);}
        catch{try{if(click!=null)Event("click-log "+string.Join(" ",click.Events));capture("autoplay-failure");}catch{}throw;}
    }
    private void StepCore(Sys4VmTrace pass)
    {
        if(Completed)return;Require(started,"begin first");
        if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(pass)||Sys4CanonicalMovieStack.IsBlockedHostPass(pass)||CanonicalRoutePass570.IsEmptyShortSleepPoll(pass))return;
        passes++;
        // Progress bound: 20,000 consecutive passes without a new phase, battle, deployment step or turn end is a stall to report.
        Require(passes-lastProgressPass<=20000,"no progress for 20000 passes (script "+pass.ActiveScriptName+" offset 0x"+pass.StopByteOffset.ToString("X")+" "+pass.StopLabel+")");
        var phase=G(Phase);if(phase!=lastPhase){lastPhase=phase;lastProgressPass=passes;Event("phase "+phase+" script="+pass.ActiveScriptName);if(turns<=2)capture("autoplay-"+(++captures)+"-t"+turns+"-p"+phase);}
        if(click!=null){click.Step(vm,trace,passes);if(click.Complete)click=null;lastProgressPass=passes;return;}
        if(deploy!=Deploy.None){lastProgressPass=passes;StepDeploy(pass);return;}
        advanceMessages(pass);
        if(selact!=null){selact.Step(vm,trace,passes);if(selact.Complete){selact=null;Event("selact-engaged");}return;}
        if(pass.ActiveScriptName=="SELACT.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x58C)&&vm.TryGetLocalInteger(1,out var options)&&options>0&&vm.TryGetLocalInteger(7,out var r1)&&r1>0)
        {
            int L(uint i)=>vm.TryGetLocalInteger(i,out var v)?v:throw new InvalidOperationException("AutoPlay670: SELACT local "+i.ToString("X")+" unwritten");
            var e0=new[]{L(6),L(7),L(8),L(9),L(0x196),L(0x1FA)};Require(e0[1]>e0[0]&&e0[3]>e0[2],"SELACT option 0 is a hittable rectangle");
            selacts++;selact=new RouteTableClick("AutoPlay670 SELACT engage",new[]{e0[4]+(e0[0]+e0[1])/2,e0[5]+(e0[2]+e0[3])/2},0,1,stage);Event("selact-"+selacts+" options="+options);
            selact.Step(vm,trace,passes,false);return;
        }
        // MES.BIN modal box (archive MES.BIN, loop 0x1534..0x1554: sleep(1) until local 8): its 16 ms mouse callback (0x109/0x108 at 0x1590/0x15A4)
        // closes on a left press then release after it has sampled no button held (bit 2 of local 6 at 0x17EC). Staged input: released, pressed,
        // released, each held for 8 passes so the 16 ms callback samples it.
        if(pass.ActiveScriptName=="MES.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x1548))
        {
            if(mesStep==0){mesBoxes++;Event("mes-box-"+mesBoxes+" turn="+turns+" phase="+G(Phase));}
            if(++mesPasses>=8){mesPasses=0;mesStep++;}
            var down=mesStep%3==1;stage(new Sys4InputSnapshot(true,down,false,false,ScreenCentreX,ScreenCentreY));lastPoint=new[]{ScreenCentreX,ScreenCentreY};
            Require(mesStep<30,"MES box did not close after 10 clicks");return;
        }
        if(mesStep!=0){mesStep=0;mesPasses=0;stage(new Sys4InputSnapshot(true,false,false,false,ScreenCentreX,ScreenCentreY));lastProgressPass=passes;}
        if(pass.ActiveScriptName=="BTL.BIN"&&!inBattle){inBattle=true;battles++;lastProgressPass=passes;Event("battle-"+battles+" phase="+phase);if(battles<=3)capture("autoplay-battle-"+battles);}
        if(pass.ActiveScriptName=="FIELD.BIN")inBattle=false;
        if(pass.ActiveScriptId==11911){Finish("game-over");return;}
        if(!AtField(pass)){sawOtherScript=true;idle=0;return;}
        // FIELD idle after other work: the human phase waits for the player. 600 idle passes without other work also count as a waiting turn.
        if(!sawOtherScript&&++idle<600)return;
        if(turns>=turnLimit){Finish("turn-limit");return;}
        HumanPhase();
    }
    public void Dispose(){if(!Completed)trace.Detach();}
}
}
