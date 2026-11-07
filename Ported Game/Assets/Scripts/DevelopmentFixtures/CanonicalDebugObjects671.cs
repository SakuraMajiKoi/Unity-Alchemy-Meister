#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// 671 object tour on the generated debug map (development fixture, opt-in --canonical-field-debug-objects; layer built with objects=tour,
// withdraw=title, Doc/DebugFieldGenerator.md §671). The leader is moved by the game's own mouse path, one move per human phase:
//  1. click the leader's map entry (FIELD table, entries [L5338, L2EE4) -> cell L467F/L48F0[L4B68[q]]);
//  2. SELBOMB command menu (0xC8@0x8C0, rows 8.. of its 0x12E table, types L414[k], disabled L418[k]): the enabled type-0 row;
//  3. at FIELD's selection wait the destination entry: the planned object cell when it is offered (low nibble of L40CD[y*27+x] != 0),
//     otherwise the offered cell nearest to it;
//  4. objects act on arrival (FIELD 0x732B: CHECKOBJ, kind handler, use count G37305[stage*50+slot], SCJUMP context 5); MES boxes are
//     acknowledged, the after-move SELBOMB menu takes its type-0 row, then turn end (FIELD entry 9).
// Every human phase records the leader's HP/SP/FS, the object rows and the material counters; each planned visit is judged against the
// authored rule it exercises. After the tour: withdraw (FIELD entry 21 -> SBUNKI row 0), the DIG reward (REWARD.BIN, Enter) and the generated
// arrival hook's engine reset to the title. Development state is never written; input is staged through Sys4InputSnapshot and the
// native device keys only. Every step is bounded and fails closed.
internal sealed class CanonicalDebugObjects671:IDisposable
{
    internal sealed class Visit
    {
        internal readonly string Name;internal readonly int Slot,X,Y,Command;internal readonly Func<Snapshot,Snapshot,string?> Judge;
        // Command: the SELBOMB row type taken if FIELD offers its command menu after the move (0 = end the action; 1 = capture, SELBOMB 0x88D).
        internal Visit(string name,int slot,int x,int y,Func<Snapshot,Snapshot,string?> judge,int command=0){Name=name;Slot=slot;X=x;Y=y;Judge=judge;Command=command;}
    }
    internal sealed class Snapshot
    {
        internal int Turn,X,Y,Participants;internal int[] Resource=new int[3],Maximum=new int[3];internal int[] Uses=new int[50],Flags=new int[50],Kinds=new int[50];
        internal int[] Materials=new int[200];internal int Skill36,Owner46,Earth;
        internal string Text()=>"turn="+Turn+" at="+X+","+Y+" earth="+Earth+" hp/sp/fs="+string.Join("/",Resource)+" max="+string.Join("/",Maximum)+" participants="+Participants;
    }
    private const uint Category=0x60CAE,Phase=0x4FDCB,Active=0x53C16,CellX=0x60CE0,CellY=0x60D12,Current=0x545DA,Maxima=0x54062,Uses=0x37305,
        ObjectFlags=0x2A2D63,ObjectKind=0x1404AA,Materials=0x5340B,Skills=0x548C8,Stage=0x378B,RewardPool=0x3C9CD1,RewardAttempts=0x3CAC71;
    private enum TourStep{Idle,SelectClick,SelectWait,MenuClick,MoveWait,MoveClick,Arrive,AfterMenuClick,Settle,TurnClick,QuitClick,QuitWait,QuitAnswer,Exit,Done}
    private readonly Sys4Vm vm;private readonly Sys4ResolvedScript field;private readonly Action<Sys4InputSnapshot> stage;private readonly Sys4NativeDeviceInput keys;
    private readonly Action<string> capture;private readonly Action<Sys4VmTrace> advanceMessages;private readonly RouteTrace trace;
    private readonly List<Visit> visits=new();private readonly List<(int,int)> strikes=new();private int clears,visitAt,leader=-1,passes,stepPasses,turns,lastPhase=-1,mesStep,mesPasses,captures,arriveIdle,rewards,visitTurns,selacts;private bool phaseLeft;private readonly string mode;private RouteTableClick? selact;
    private TourStep step;private RouteTableClick? click;private RouteKeySequence? key;private Snapshot? before,phaseStart;private int[] lastPoint={-1,-1};
    internal bool Completed{get;private set;}
    internal string Outcome{get;private set;}="running";
    internal readonly List<string> Events=new();
    internal readonly List<string> Failures=new();
    internal Action<string>? Logged{get;set;}
    private void Event(string e){Events.Add(e);Logged?.Invoke(e);}
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Objects671: "+why);}
    internal CanonicalDebugObjects671(Sys4Vm vm,Sys4ResolvedScript field,string mode,Action<Sys4InputSnapshot> stage,Sys4NativeDeviceInput keys,Action<string> capture,Action<Sys4VmTrace> advanceMessages)
    {
        Require(field.NumericId==17735,"FIELD identity");Require(mode is "tour" or "mission" or "mission-town" or "rounds" or "rounds-class" or "rounds-lightning","mode tour|mission|rounds|rounds-class|rounds-lightning");this.mode=mode;
        this.vm=vm;this.field=field;this.stage=stage;this.keys=keys;this.capture=capture;this.advanceMessages=advanceMessages;trace=new RouteTrace(vm);
        // The tour (Tools/DebugField/build.py TOUR and the kept stage-35 rows). Each judge returns null on success or the failed rule.
        string? Used(Snapshot a,Snapshot b,int slot,int n)=>b.Uses[slot]-a.Uses[slot]==n?null:"use count of slot "+slot+" changed by "+(b.Uses[slot]-a.Uses[slot])+", expected "+n;
        if(mode.StartsWith("rounds"))return;   // 671I per-turn map script: three human phases end untouched, each phase start is logged (Earth rank, HP/SP/FS)
        if(mode.StartsWith("mission",StringComparison.Ordinal))
        {
            // 671I mission hidden-base (Tools/DebugField/build.py MISSION_*): the trigger reveals the hidden room and ADDEN spawns its guard;
            // capturing the base (victory target G14041D) wins, then STAGECLEAR/DIG and the arrival hook's reset to the title.
            visits.Add(new Visit("invisible-trigger",45,3,17,(a,b)=>Used(a,b,45,1)??(b.Participants==a.Participants+1?null:"participants "+a.Participants+"->"+b.Participants+", expected one spawned guard")));
            visits.Add(new Visit("hidden-base-capture",46,1,18,(a,b)=>b.Owner46==1?null:"base occupancy "+b.Owner46+", expected 1 (captured)",1));
            return;
        }
        visits.Add(new Visit("harvest",41,10,6,(a,b)=>Used(a,b,41,1)??(b.Materials[2]-a.Materials[2]==5?null:"G5340B[2] changed by "+(b.Materials[2]-a.Materials[2])+", expected +5 (payload 2)")));
        visits.Add(new Visit("eu-card",43,9,6,(a,b)=>Used(a,b,43,1)));
        visits.Add(new Visit("portal-seal",12,9,4,(a,b)=>(a.Flags[12]&4)==0?"portal not active (flag bit 4) before the visit":(b.Flags[12]&4)==0?null:"portal flag bit 4 still set: "+b.Flags[12]));
        // 671J: every move spends FS (observed 500/100/100 -> 500/100/97), so the leader never arrives at full gauges; an at-full refusal is not
        // reachable in-player and is not judged. Both feathers are judged on a damaged leader: kind 15 (no use limit) twice, kind 16 (limit 1) once
        // and then refused on the revisit.
        string? Heals(Snapshot a,Snapshot b,int slot,string what)=>!a.Resource.Zip(a.Maximum,(r,m)=>r<m).Any()?"leader not damaged before the visit (nothing to heal)":
            Used(a,b,slot,1)??(b.Resource.SequenceEqual(b.Maximum)?null:what+" did not restore every gauge: "+string.Join("/",b.Resource)+" of "+string.Join("/",b.Maximum));
        visits.Add(new Visit("white-feather-heal",39,12,6,(a,b)=>Heals(a,b,39,"white feather")));
        visits.Add(new Visit("spikes",44,17,6,(a,b)=>Used(a,b,44,1)??(b.Resource[0]-a.Resource[0]==-2||a.Resource[0]<=2&&b.Resource[0]==1?null:"HP changed by "+(b.Resource[0]-a.Resource[0])+", expected -2")));
        visits.Add(new Visit("excavation",42,16,6,(a,b)=>a.Skill36!=0?Used(a,b,42,1)??(b.Materials[190]-a.Materials[190]==7?null:"G5340B[190] changed by "+(b.Materials[190]-a.Materials[190])+", expected +7")
            :Used(a,b,42,0)??(b.Materials[190]==a.Materials[190]?null:"materials changed although the excavation skill 36 is missing")));
        visits.Add(new Visit("white-feather-again",39,12,6,(a,b)=>Heals(a,b,39,"white feather (second use)")));
        visits.Add(new Visit("spikes-again",44,17,6,(a,b)=>Used(a,b,44,1)));
        visits.Add(new Visit("red-feather",40,14,6,(a,b)=>Heals(a,b,40,"red feather")));
        visits.Add(new Visit("red-feather-gone",40,14,6,(a,b)=>Used(a,b,40,0)??(b.Resource.SequenceEqual(a.Resource)||b.Resource.Zip(a.Resource,(x,y)=>x<=y).All(t=>t)?null:"gauges rose on the spent red feather")));
        visits.Add(new Visit("magic-card",24,13,7,(a,b)=>Used(a,b,24,1)));
    }
    private int G(uint key)=>vm.TryGetGlobalInteger(key,out var value)?value:0;
    private int Lz(uint i)=>vm.TryGetLocalInteger(i,out var v)?v:0;
    private bool AtField(Sys4VmTrace pass)=>vm.IsExecutingScript(field.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x5284);
    private static bool At(Sys4VmTrace pass,string script,int offset)=>pass.ActiveScriptName==script&&pass.StopOpcode==0xC8&&pass.StopByteOffset==offset;
    private Snapshot Take()
    {
        var s=new Snapshot{Turn=turns,X=G(CellX+(uint)leader),Y=G(CellY+(uint)leader),Skill36=G(Skills+(uint)(leader*1000+36))};
        for(var c=0;c<3;c++){s.Resource[c]=G(Current+(uint)(leader*3+c));s.Maximum[c]=G(Maxima+(uint)(leader*14+10+c));}
        var st=G(Stage);
        for(var k=0;k<50;k++){s.Uses[k]=G(Uses+(uint)(st*50+k));s.Flags[k]=G(ObjectFlags+(uint)k);s.Kinds[k]=G(ObjectKind+(uint)k);}
        for(var t=0;t<200;t++)s.Materials[t]=G(Materials+(uint)t);
        s.Owner46=G(0x43655+(uint)(st*50+46));s.Earth=G(0x53D42+(uint)(leader*8+2));
        for(var p=1;p<50;p++)if((G(Active+(uint)p)&1)!=0)s.Participants++;
        return s;
    }
    private string Diff(Snapshot a,Snapshot b)
    {
        var parts=new List<string>();
        if(!a.Resource.SequenceEqual(b.Resource))parts.Add("hp/sp/fs "+string.Join("/",a.Resource)+"->"+string.Join("/",b.Resource));
        if(a.Participants!=b.Participants)parts.Add("participants "+a.Participants+"->"+b.Participants);
        for(var k=1;k<50;k++){if(a.Uses[k]!=b.Uses[k])parts.Add("uses["+k+"] "+a.Uses[k]+"->"+b.Uses[k]);if(a.Flags[k]!=b.Flags[k])parts.Add("flags["+k+"] "+a.Flags[k]+"->"+b.Flags[k]);if(a.Kinds[k]!=b.Kinds[k])parts.Add("kind["+k+"] "+a.Kinds[k]+"->"+b.Kinds[k]);}
        for(var t=0;t<200;t++)if(a.Materials[t]!=b.Materials[t])parts.Add("materials["+t+"] "+a.Materials[t]+"->"+b.Materials[t]);
        return parts.Count==0?"no change":string.Join("; ",parts);
    }
    // FIELD's own map entries with their cells (the 526/538 rule): entry q -> L4B68[q] -> (L467F[k], L48F0[k]).
    private (int q,int x,int y)[] MapEntries()=>Enumerable.Range(Lz(0x5338),Math.Max(0,Lz(0x2EE4)-Lz(0x5338)))
        .Select(q=>{var k=vm.TryGetLocalInteger(0x4B68+(uint)q,out var v)?v:-1;return (q,x:k<0?int.MinValue:Lz(0x467F+(uint)k),y:k<0?int.MinValue:Lz(0x48F0+(uint)k));})
        .Where(t=>t.x!=int.MinValue).ToArray();
    private bool Hittable(int q){var r=0xFA4u+(uint)q*4;return Lz(r+1)>Lz(r)&&Lz(r+3)>Lz(r+2);}
    // 671L: a map entry whose click point lies inside an earlier hittable entry (a FIELD control such as entry 20 drawn over the scrolled map)
    // is reported as that entry by 0x12E (671K failure); such destinations are not clicked.
    private bool Covered(int q)
    {
        var p=CanonicalPartyEntry623.ReadFieldPoint(vm,q);
        for(var u=0;u<q;u++)
        {
            if(!Hittable(u))continue;var r=0xFA4u+(uint)u*4;int ox=Lz(4+(uint)u),oy=Lz(0x7D4+(uint)u);
            if(p[0]>=ox+Lz(r)&&p[0]<ox+Lz(r+1)&&p[1]>=oy+Lz(r+2)&&p[1]<oy+Lz(r+3))return true;
        }
        return false;
    }
    private void ClickField(string label,int entry)
    {
        var p=CanonicalPartyEntry623.ReadFieldPoint(vm,entry);
        if(p[0]==lastPoint[0]&&p[1]==lastPoint[1])p=new[]{p[0]+1,p[1]};lastPoint=p;   // FIELD hit-tests only after the cursor moves (670)
        click=new RouteTableClick("Objects671 "+label,p,entry,1,stage);click.Step(vm,trace,passes,false);
    }
    private void ClickSelbomb(string label,int type=0)
    {
        int L(uint i)=>Lz(i);var count=Lz(0x417);
        var rows=Enumerable.Range(0,Math.Max(0,Math.Min(count,8))).Select(k=>(k,type:Lz(0x414+(uint)k),off:Lz(0x418+(uint)k))).ToArray();
        var pick=rows.Where(r=>r.type==type&&r.off==0).Select(r=>r.k).DefaultIfEmpty(-1).First();
        Event(label+" rows="+string.Join(",",rows.Select(r=>r.type+(r.off!=0?"x":"")))+" want="+type+" pick="+pick);
        Require(pick>=0,label+": SELBOMB offers no enabled type-"+type+" row");
        var p=CanonicalPartySmoke652.Point(L,8+pick);lastPoint=p;
        click=new RouteTableClick("Objects671 "+label,p,8+pick,1,stage);click.Step(vm,trace,passes,false);
    }
    internal void Begin(Sys4VmTrace pass)
    {
        Require(AtField(pass),"begin at controllable FIELD");
        // Party participants are 1..9 (670); at the first controllable FIELD wait the deployed leader's category cell may still be unwritten.
        for(var id=1;id<=9&&leader<0;id++)if((G(Active+(uint)id)&1)!=0)leader=id;
        Require(leader>0,"an active party participant (ids 1..9)");
        foreach(var v in visits)Require(G(ObjectKind+(uint)v.Slot)!=0&&G(0x140446+(uint)v.Slot)==v.X&&G(0x140478+(uint)v.Slot)==v.Y,"tour object "+v.Name+" at slot "+v.Slot+" ("+v.X+","+v.Y+")");
        phaseStart=Take();Event("ready leader="+leader+" category="+G(Category+(uint)leader)+" "+phaseStart.Text()+" skill36="+phaseStart.Skill36+" stage="+G(Stage));capture("objects-ready");
        StartTurn();
    }
    // 671I (671I run): at a human phase FIELD has already selected the only unit and offers its destinations (L40CD nibbles); a click on the leader
    // opens SELBOMB, whose type-0 row ends the action. So the turn is a direct destination click; the select click is only a fallback.
    private void StartTurn()
    {
        if(mode.StartsWith("rounds"))
        {
            // 671K judgement of the leader's HP from the previous round (SP/FS are only logged). HP also regenerates at phase start (671J: 430 -> 363,
            // i.e. +3 then -70; the source of the +3 is not recovered), so a rule's loss L is accepted as a drop in [L-10, L], or the HP floor;
            // no rule means no drop:
            // rounds = APPEND03 Earth rule (rank G53D42[p*8+2] < 8: -70); rounds-class = APPEND02 2.0 rule (rows y < 10, column-6 rank < 9,
            // definition class G2B5EDC[G53BB2[p]] != 8, unit != 44: -40, -50 when G4F9A7 >= 90). HP floor G2A2DA4.
            var now=Take();
            if(turns>0&&before!=null)
            {
                int loss;
                if(mode=="rounds-lightning")
                {
                    // 672: a strike sets HP/SP/FS to 1/0/0; otherwise only regeneration. Last strike cell G2A2DE0/1 logged (three per phase).
                    var struck=now.Resource[0]==1&&now.Resource[1]==0&&now.Resource[2]==0;var drop2=before.Resource[0]-now.Resource[0];
                    var onCell=strikes.Contains((now.X,now.Y));var targets=strikes.Count(c=>c!=(now.X,now.Y));
                    var ok2=(struck||drop2<=0)&&targets>=2;   // three strikes per phase; FIELD's own focus on the leader cell is excluded (onCell is logged only)
                    if(!ok2)Failures.Add("round "+turns+": HP "+before.Resource[0]+"->"+now.Resource[0]+" strikes "+string.Join(" ",strikes));
                    Event("round-judge "+turns+" "+(ok2?"PASS":"FAIL")+(struck?" struck 1/0/0":" not struck")+" look-targets="+string.Join(" ",strikes.Select(c=>c.Item1+","+c.Item2))+" at="+now.X+","+now.Y+(onCell?" (a target was the leader cell)":""));
                    strikes.Clear();
                    if(turns<3){before=now;Event("round "+(turns+1)+" "+before.Text());EndTurn();return;}StartQuit();return;
                }
                if(mode=="rounds")loss=G(0x53D42+(uint)leader*8+2)<8?70:0;
                else{var unit=G(0x53BB2+(uint)leader);loss=G(CellY+(uint)leader)<10&&unit!=44&&G(0x53D42+(uint)leader*8+6)<9&&G(0x2B5EDC+(uint)unit)!=8?(G(0x4F9A7)>=90?50:40):0;}
                var drop=before.Resource[0]-now.Resource[0];
                var ok=loss==0?drop<=0:drop>=loss-10&&drop<=loss||now.Resource[0]==G(0x2A2DA4);
                if(!ok)Failures.Add("round "+turns+": HP "+before.Resource[0]+"->"+now.Resource[0]+", expected a drop of "+(loss==0?"0":(loss-10)+".."+loss));
                Event("round-judge "+turns+" "+(ok?"PASS":"FAIL")+" loss="+loss+" HP "+before.Resource[0]+"->"+now.Resource[0]+" drop="+drop+" class="+G(0x2B5EDC+(uint)G(0x53BB2+(uint)leader))+" col6="+G(0x53D42+(uint)leader*8+6)+" mean="+G(0x4F9A7));
            }
            if(turns<3){before=now;Event("round "+(turns+1)+" "+before.Text());EndTurn();return;}StartQuit();return;
        }
        if(visitAt<visits.Count&&++visitTurns>10){Failures.Add(visits[visitAt].Name+": not reached within 10 turns");Event("visit "+visits[visitAt].Name+" FAIL not reached within 10 turns");visitAt++;visitTurns=1;}
        if(visitAt>=visits.Count){if(mode.StartsWith("mission",StringComparison.Ordinal)){Finish("mission-not-achieved");return;}StartQuit();return;}
        before=Take();Event("turn-"+(turns+1)+" target="+visits[visitAt].Name+" "+before.Text());
        if(Offered().Length>0){PlanMove();return;}
        var a=MapEntries().Where(t=>t.x==G(CellX+(uint)leader)&&t.y==G(CellY+(uint)leader)&&Hittable(t.q)).Select(t=>t.q).DefaultIfEmpty(-1).First();
        Require(a>=0,"the leader's cell is a hittable FIELD map entry");
        Event("no destination offered; selecting the leader entry="+a);ClickField("select",a);step=TourStep.SelectClick;stepPasses=0;
    }
    private (int q,int x,int y)[] Offered()
    {
        var lx=G(CellX+(uint)leader);var ly=G(CellY+(uint)leader);
        int Nib(int x,int y)=>Lz(0x40CD+(uint)(y*27+x))&15;
        return MapEntries().Where(t=>!(t.x==lx&&t.y==ly)&&Nib(t.x,t.y)!=0&&Hittable(t.q)).ToArray();
    }
    private void StartQuit()
    {
        Event("tour-complete failures="+Failures.Count+(Failures.Count==0?"":" ["+string.Join(" | ",Failures)+"]"));capture("objects-tour-complete");
        Require(Lz(0x2EE4)>21&&Hittable(21),"FIELD quit entry 21 is enabled (withdraw=title layer writes G537F8=1)");
        ClickField("quit",21);step=TourStep.QuitClick;stepPasses=0;
    }
    private void Finish(string outcome){if(Completed)return;Outcome=outcome;Completed=true;Event("complete "+outcome+" visits="+visitAt+"/"+visits.Count+" failures="+Failures.Count);if(outcome!="mission-town")capture("objects-"+outcome);trace.Detach();}
    internal void Step(Sys4VmTrace pass)
    {
        try{StepCore(pass);}
        catch{try{if(click!=null)Event("click-log "+string.Join(" ",click.Events));capture("objects-failure");}catch{}throw;}
    }
    private void StepCore(Sys4VmTrace pass)
    {
        if(Completed)return;
        if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(pass)||Sys4CanonicalMovieStack.IsBlockedHostPass(pass)||CanonicalRoutePass570.IsEmptyShortSleepPoll(pass))return;
        passes++;Require(++stepPasses<=30000,"step "+step+" did not advance within 30000 passes (script "+pass.ActiveScriptName+" offset 0x"+pass.StopByteOffset.ToString("X")+" "+pass.StopLabel+")");
        if(vm.EngineResetRequested)
        {
            Event("engine-reset requested by "+pass.ActiveScriptName+" id="+pass.ActiveScriptId+" offset=0x"+pass.StopByteOffset.ToString("X"));
            if(mode.StartsWith("mission",StringComparison.Ordinal)&&visitAt<visits.Count&&visits[visitAt].Command==1){var after=Take();Event("visit "+visits[visitAt].Name+" "+(after.Owner46==1?"PASS":"FAIL base occupancy "+after.Owner46)+" (victory exit, then the reset)");if(after.Owner46!=1)Failures.Add("capture: occupancy "+after.Owner46);visitAt++;}
            // 671L: the tour gathered materials (harvest/excavation), so its withdraw must show DIG's REWARD before the reset.
            if(mode=="tour"&&rewards==0)Failures.Add("withdraw reset without a REWARD (gathered drops not awarded)");
            Finish(mode.StartsWith("mission",StringComparison.Ordinal)?"mission-victory-reset":"withdraw-reset");return;
        }
        if(mode=="mission-town"&&pass.ActiveScriptName=="TOWN.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0xBAC))
        {
            Require(G(0)==3&&G(0x43655+(uint)(G(Stage)*50+46))==1,"authored victory reached town with captured Home Base");
            visitAt=visits.Count;Finish("mission-town");return;
        }
        var phase=G(Phase);if(phase!=lastPhase){lastPhase=phase;stepPasses=0;Event("phase "+phase+" script="+pass.ActiveScriptName);}
        if(pass.ActiveScriptName=="BTL.BIN")stepPasses=0;
        // 672C: lightning evidence: each strike scrolls LOOK.BIN to its cell (G2A2DE0/1); record distinct targets per phase start.
        if(mode=="rounds-lightning"&&pass.ActiveScriptName=="LOOK.BIN"){var cell=(G(0x2A2DE0),G(0x2A2DE1));if(strikes.Count==0||strikes[strikes.Count-1]!=cell)strikes.Add(cell);}
        if(click!=null){click.Step(vm,trace,passes,false);if(click.Complete){click=null;Advance(pass);}return;}
        if(key!=null){key.Step(vm,trace,passes,false);if(key.Complete){key=null;Event("key done");}return;}
        // MES.BIN boxes (670 rule: released, pressed, released, 8 passes each at 0xC8@0x1548).
        if(pass.ActiveScriptName=="MES.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x1548))
        {
            if(mesStep==0)Event("mes-box step="+step);
            if(++mesPasses>=8){mesPasses=0;mesStep++;}
            stage(new Sys4InputSnapshot(true,mesStep%3==1,false,false,512,288));lastPoint=new[]{512,288};Require(mesStep<30,"MES box did not close");return;
        }
        if(mesStep!=0){mesStep=0;mesPasses=0;stage(new Sys4InputSnapshot(true,false,false,false,512,288));}
        advanceMessages(pass);
        // REWARD.BIN result wait (0xC8@0x344; the DIG reward after withdraw): record the pool, then Enter while its lock L269 is 0 (538 route).
        if(At(pass,"REWARD.BIN",0x344)&&Lz(0x269)==0)
        {
            var pool=Enumerable.Range(0,2000).Where(i=>G(RewardPool+(uint)i)!=0).Select(i=>i+"x"+G(RewardPool+(uint)i)).ToArray();
            Require(++rewards<=4,"REWARD did not close after 4 Enter presses");
            Event("reward attempts="+G(RewardAttempts)+" items="+string.Join(",",pool));if(rewards==1)capture("objects-reward");
            key=new RouteKeySequence("Objects671 REWARD",new[]{4},keys,0x269);key.Step(vm,trace,passes,false);step=TourStep.Exit;stepPasses=0;return;
        }
        // STAGECLEAR.BIN banner wait (0xC8@0xCC0 loops until L7 is 1/2): joy callbacks 4/7 continue once its lock L8 is 0 (callback 10 clears it),
        // the REWARD pattern. Enter (action 4).
        if(At(pass,"STAGECLEAR.BIN",0xCC0)&&Lz(8)==0)
        {
            Require(++clears<=4,"STAGECLEAR did not close after 4 Enter presses");
            Event("stage-clear banner");if(clears==1)capture("objects-stageclear");
            key=new RouteKeySequence("Objects671 STAGECLEAR",new[]{4},keys,8);key.Step(vm,trace,passes,false);stepPasses=0;return;
        }
        if(pass.ActiveScriptId==11911){Failures.Add("game over during the tour");Finish("game-over");return;}
        // SELACT defence prompt when an enemy attacks the leader (670 rule: engage on option 0 of its 0x12E table).
        if(selact!=null){selact.Step(vm,trace,passes,false);if(selact.Complete){selact=null;Event("selact-engaged");}return;}
        if(pass.ActiveScriptName=="SELACT.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x58C)&&vm.TryGetLocalInteger(1,out var options)&&options>0&&vm.TryGetLocalInteger(7,out var r1)&&r1>0)
        {
            var e0=new[]{Lz(6),Lz(7),Lz(8),Lz(9),Lz(0x196),Lz(0x1FA)};Require(e0[1]>e0[0]&&e0[3]>e0[2],"SELACT option 0 is a hittable rectangle");
            selacts++;selact=new RouteTableClick("Objects671 SELACT engage",new[]{e0[4]+(e0[0]+e0[1])/2,e0[5]+(e0[2]+e0[3])/2},0,1,stage);Event("selact-"+selacts+" options="+options);
            selact.Step(vm,trace,passes,false);return;
        }
        switch(step)
        {
            case TourStep.SelectWait:
                if(At(pass,"SELBOMB.BIN",0x8C0)&&Lz(0x3FB)==0){ClickSelbomb("select-menu");step=TourStep.MenuClick;stepPasses=0;}
                else if(AtField(pass)&&stepPasses>60)PlanMove();
                break;
            case TourStep.MoveWait:if(AtField(pass)&&stepPasses>30)PlanMove();break;
            case TourStep.Arrive:
            case TourStep.Settle:
                if(step==TourStep.Arrive&&At(pass,"SELBOMB.BIN",0x8C0)&&Lz(0x3FB)==0){ClickSelbomb("after-move-menu",visitAt<visits.Count?visits[visitAt].Command:0);step=TourStep.AfterMenuClick;stepPasses=0;}
                else if(G(Phase)!=1){Judge();phaseLeft=true;step=TourStep.Idle;stepPasses=0;}
                else if(AtField(pass)&&++arriveIdle>600){Event("after-move idle in the human phase; ending the turn");Judge();EndTurn();}
                break;
            case TourStep.Idle:
                if(G(Phase)!=1)phaseLeft=true;
                if(phaseLeft&&AtField(pass)&&G(Phase)==1&&stepPasses>120){phaseLeft=false;var now=Take();Event("phase-start "+now.Text()+" since-last: "+Diff(phaseStart!,now));phaseStart=now;StartTurn();}
                break;
            case TourStep.QuitWait:
                if(At(pass,"SBUNKI.BIN",0xCA8)&&stepPasses>30)
                {
                    // SBUNKI 0x12E: rows L39.., origins L11/L25, count G137130; hit point = cursor - window origin (L0, L1). Row 0 is yes.
                    Require(G(0x137130)>=2,"SBUNKI offers yes/no");
                    var p=new[]{Lz(0x11)+(Lz(0x39)+Lz(0x3A))/2+Lz(0),Lz(0x25)+(Lz(0x3B)+Lz(0x3C))/2+Lz(1)};
                    Event("withdraw-confirm rows="+G(0x137130)+" at "+p[0]+","+p[1]+" G537F8="+G(0x537F8));
                    click=new RouteTableClick("Objects671 SBUNKI yes",p,0,1,stage,Lz(0),Lz(1));click.Step(vm,trace,passes,false);step=TourStep.QuitAnswer;stepPasses=0;
                }
                break;
            case TourStep.Exit:break;   // REWARD, then ALLMAP/TOWN arrival and the generated hook's engine reset
        }
    }
    private void Advance(Sys4VmTrace pass)
    {
        switch(step)
        {
            case TourStep.SelectClick:step=TourStep.SelectWait;stepPasses=0;break;
            case TourStep.MenuClick:step=TourStep.MoveWait;stepPasses=0;break;
            case TourStep.MoveClick:step=TourStep.Arrive;stepPasses=0;arriveIdle=0;break;
            case TourStep.AfterMenuClick:step=TourStep.Settle;stepPasses=0;arriveIdle=0;break;
            case TourStep.TurnClick:step=TourStep.Idle;stepPasses=0;break;
            case TourStep.QuitClick:step=TourStep.QuitWait;stepPasses=0;break;
            case TourStep.QuitAnswer:Event("withdraw-yes");step=TourStep.Exit;stepPasses=0;break;
        }
    }
    private void PlanMove()
    {
        var v=visits[visitAt];var lx=G(CellX+(uint)leader);var ly=G(CellY+(uint)leader);
        var occupied=new HashSet<(int,int)>(Enumerable.Range(1,49).Where(i=>i!=leader&&(G(Active+(uint)i)&1)!=0).Select(i=>(G(CellX+(uint)i),G(CellY+(uint)i))));
        var offered=Offered().Where(t=>!Covered(t.q)&&!occupied.Contains((t.x,t.y))).ToArray();
        // A revisit of the cell the leader stands on: step off to the nearest offered cell first (the visit stays planned).
        var dist=PathDistances(v.X,v.Y);int D(int x,int y)=>dist[y*27+x];
        var target=lx==v.X&&ly==v.Y?offered.OrderBy(t=>Math.Abs(t.x-lx)+Math.Abs(t.y-ly)).ThenBy(t=>t.q).Select(t=>(int?)t.q).FirstOrDefault()
            :offered.Where(t=>D(t.x,t.y)<D(lx,ly)||D(lx,ly)==int.MaxValue&&D(t.x,t.y)<int.MaxValue).OrderBy(t=>D(t.x,t.y)).ThenBy(t=>t.q).Select(t=>(int?)t.q).FirstOrDefault();
        Event("plan "+v.Name+" from "+lx+","+ly+" offered="+offered.Length+" pick="+(target?.ToString()??"none")+(target is {} q?" cell="+string.Join(",",offered.Where(t=>t.q==q).Select(t=>t.x+","+t.y)):""));
        if(target==null){Event("no closer cell offered; ending the turn");EndTurn();return;}
        ClickField("move",target.Value);step=TourStep.MoveClick;stepPasses=0;
    }
    // Driver navigation only (no native claim): breadth-first step counts to the visit cell over the working land grid G4FDE5 (53-wide doubled
    // coordinates). Neighbours join when the intervening edge cell is nonzero and the endpoint class G2A3561[id] is nonzero (the CALCSCOPE/
    // AdjacentSupport adjacency rule). Class 3 (hidden) cells stay admitted: a revealed room keeps its class and FIELD gates it by exploration
    // bits (671K failure: the revealed room was refused); moves are still chosen only among FIELD's offered cells. Unreachable cells stay int.MaxValue.
    private int[] PathDistances(int tx,int ty)
    {
        var d=Enumerable.Repeat(int.MaxValue,27*27).ToArray();var q=new Queue<(int x,int y)>();d[ty*27+tx]=0;q.Enqueue((tx,ty));
        // 671M: cells held by another active participant (G53C16 bit 1, ids 1..49) are not paths (671L: a tie led onto the guard's cell = attack).
        var held=new HashSet<int>(Enumerable.Range(1,49).Where(i=>i!=leader&&(G(Active+(uint)i)&1)!=0).Select(i=>G(CellY+(uint)i)*27+G(CellX+(uint)i)));
        bool Open(int x,int y){var c=G(0x2A3561+(uint)G(0x4FDE5+(uint)(2*y*53+2*x)));return c!=0&&!held.Contains(y*27+x);}
        while(q.Count>0)
        {
            var (x,y)=q.Dequeue();
            foreach(var (dx,dy) in new[]{(0,1),(-1,0),(0,-1),(1,0)})
            {
                int nx=x+dx,ny=y+dy;if(nx<0||ny<0||nx>=27||ny>=27||d[ny*27+nx]!=int.MaxValue)continue;
                if(G(0x4FDE5+(uint)((2*y+dy)*53+2*x+dx))==0||!Open(nx,ny))continue;
                d[ny*27+nx]=d[y*27+x]+1;q.Enqueue((nx,ny));
            }
        }
        return d;
    }
    private void Judge()
    {
        var v=visits[visitAt];var after=Take();
        if(after.X!=v.X||after.Y!=v.Y){Event("moved toward "+v.Name+" now "+after.X+","+after.Y+" ("+Diff(before!,after)+")");return;}
        var failure=v.Judge(before!,after);
        Event("visit "+v.Name+" slot="+v.Slot+" "+(failure==null?"PASS":"FAIL "+failure)+" :: "+Diff(before!,after));
        if(failure!=null)Failures.Add(v.Name+": "+failure);
        if(captures<14)capture("objects-visit-"+(++captures)+"-"+v.Name);
        visitAt++;visitTurns=0;
    }
    private void EndTurn()
    {
        turns++;Require(turns<=40,"tour exceeded 40 turns");
        Require(Lz(0x2EE4)>9,"FIELD turn-end entry 9");ClickField("turn",9);step=TourStep.TurnClick;stepPasses=0;
    }
    public void Dispose(){if(!Completed)trace.Detach();}
}
}
