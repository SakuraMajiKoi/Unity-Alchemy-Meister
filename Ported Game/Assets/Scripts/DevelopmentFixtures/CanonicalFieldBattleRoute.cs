#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// Milestone 538: the probe's --native-field-turns527 continuation chain (NativeJoinedRawBinding, milestones 523/526/527/528), from the first controllable FIELD wait
// through the tutorial move, the BUNKI choices, the SELBOMB command menus, the keyboard approach and later player turns, the SELACT Engage click, the first battle,
// MES/REWARD dismissal, to the FIELD selection wait after the battle. The rules and their order are the probe's; every choice is a test input taken from the live
// script state (FIELD/SELBOMB/SELACT/BUNKI locals and participant globals), never a constant. Paths the probe route does not take (the 0x086 drag, the mouse approach
// click) fail closed. Pass numbers n are the host's counted route passes (blocked movie host-work passes excluded, as in the probe).
internal sealed class CanonicalFieldBattleRoute
{
    private readonly Sys4Vm vm;private readonly RouteTrace trace;private readonly Sys4NativeDeviceInput keys;private readonly Dictionary<string,Sys4Script> scripts;
    private readonly Action<Sys4InputSnapshot> applySnapshot;
    private readonly bool countPassiveWaits;
    internal readonly List<string> Events=new();internal readonly List<string> Plans=new();
    // Tutorial move (fieldStage 1..5), BUNKI (bunkiStage 0..4), first actor select/command menu, keyboard approach, later turns, battle.
    private int fieldStage,fieldTarget=-1,fieldPasses,fieldClicks;private long fieldMark;private int[]? fieldPoint;
    private int bunkiStage,bunkiPasses,bunkiRow,bunkiDiagnostic;private long bunkiMark;private bool bunkiLeft;private Sys4Instruction? bunkiLastCaller;private int[]? bunkiPoint,bunkiOffset;
    internal readonly List<string> BunkiRows=new();internal int BunkiRounds;
    private RouteTableClick? selectDriver,menuDriver,engage;private int[]? battleTarget;
    private RouteFieldKeys? keyDriver,turnDriver;private RouteKeySequence? turnSelect,mesDismiss,rewardDismiss;private RouteMenuFocus? laterFocus;
    internal readonly List<RouteFieldKeys> KeyDrivers=new();internal readonly List<RouteKeySequence> TurnSelects=new(),MesDismissals=new(),RewardDismissals=new();internal readonly List<RouteMenuFocus> LaterFocus=new();
    private int keyTurns,afterKeyPasses,selactWaitPasses;private long turnMark=-1;
    internal int BattlePass{get;private set;}=-1;internal int BattleAt{get;private set;}=-1;internal string BattleStop="";internal int FieldReturnPass{get;private set;}=-1;
    internal int KeyTurns=>keyTurns;internal RouteTableClick? Engage=>engage;
    // 543 forecast-cancel variant (opt-in): at the first SELACT forecast, release the right button instead of clicking Engage. SELACT@0x5D4 reads 0x108; bit 2
    // pressed then released jumps to its cancel path (label_49B: allowed when G428A bit0 is clear and G60CAE[G538C2]==1; SE 13380; local 3F5=1, no engage
    // bit G428A|=4). The route then ends at the FIELD selection wait 0xC8@0x5284 without BTL.
    internal bool CancelForecast{get;set;}
    private int cancelStage,cancelPasses;private long cancelMark=-1,cancelPressMark=-1;private int[]? cancelPoint;
    internal int CancelReturnPass{get;private set;}=-1;internal bool CancelSe{get;private set;}internal string CancelConditions="";
    private const int KeyRouteStopAfterPasses=60000; // the probe's --native-field-turns527 bound

    internal CanonicalFieldBattleRoute(Sys4Vm vm,RouteTrace trace,Sys4NativeDeviceInput keys,IEnumerable<Sys4ResolvedScript> closure,Action<Sys4InputSnapshot>? applySnapshot=null,bool countPassiveWaits=true)
    {
        this.vm=vm;this.trace=trace;this.keys=keys;scripts=new Dictionary<string,Sys4Script>(StringComparer.Ordinal);
        this.applySnapshot=applySnapshot??vm.InputState.ApplyHostSnapshot;
        this.countPassiveWaits=countPassiveWaits;
        foreach(var r in closure)if(!scripts.ContainsKey(r.LogicalId))scripts.Add(r.LogicalId,r.Script);
    }
    private bool Ran(string name,long from)=>scripts.TryGetValue(name,out var s)&&trace.Ran(s,from);
    private int L0(int k)=>vm.TryGetLocalInteger((uint)k,out var v)?v:0;
    private int Lm(int k)=>vm.TryGetLocalInteger((uint)k,out var v)?v:int.MinValue;
    private int G0(uint g)=>vm.TryGetGlobalInteger(g,out var v)?v:0;
    private int Gm(uint g)=>vm.TryGetGlobalInteger(g,out var v)?v:int.MinValue;
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("FIELD battle route: "+why);}
    private int[] ActorCell(Sys4Vm v){int Gv(uint g)=>v.TryGetGlobalInteger(g,out var gv)?gv:int.MinValue;var a0=Gv(0x538C2);return new[]{Gv(0x60CE0u+(uint)a0),Gv(0x60D12u+(uint)a0)};}
    // Participants (G53C16[i] bit0 active, G60CAE[i] side, G60CE0/G60D12 cell): enemies are active participants on another side than the actor.
    private int[][] Foes(Func<uint,int> g,int actor)=>Enumerable.Range(0,50).Where(i=>i!=actor&&(g(0x53C16u+(uint)i)&1)!=0&&g(0x60CAEu+(uint)i)!=g(0x60CAEu+(uint)actor))
        .Select(i=>new[]{i,g(0x60CE0u+(uint)i),g(0x60D12u+(uint)i)}).ToArray();
    private int[][] Table(Func<int,int> l,int count)=>Enumerable.Range(0,Math.Max(0,Math.Min(count,256))).Select(q=>new[]{l(0xFA4+4*q),l(0xFA4+4*q+1),l(0xFA4+4*q+2),l(0xFA4+4*q+3),l(4+q),l(0x7D4+q)}).ToArray();

    // One counted route pass; returns true once the FIELD selection wait after the battle's REWARD is reached.
    internal bool Step(Sys4VmTrace s,int n)
    {
        bool countAdministrativePass=countPassiveWaits||!CanonicalRoutePass570.IsPassiveNarrativePoll(s);
        bool At(string script,int offset)=>s.ActiveScriptName==script&&s.StopOpcode==0xc8&&s.StopByteOffset==offset;
        {var lastMove=turnDriver??keyDriver;if(lastMove!=null&&lastMove.Complete&&lastMove.ConfirmTraceIndex>=0)turnMark=lastMove.ConfirmTraceIndex;else if(lastMove!=null)turnMark=-1;}
        if(BattlePass<0&&s.ActiveScriptName=="BTL.BIN"){BattlePass=n;BattleAt=s.StopByteOffset;BattleStop=s.StopReason+":"+s.StopLabel;Events.Add(n+":battle:"+BattleAt.ToString("X")+":"+BattleStop);}
        if(BattlePass>=0)
        {
            if(RewardDismissals.Count>0&&At("FIELD.BIN",0x5284)){FieldReturnPass=n;Events.Add(n+":field-return:after"+(n-BattlePass));return true;}
            if(n-BattlePass>=30000)throw new InvalidOperationException("FIELD return not reached within 30000 passes after BTL entry");
        }
        // Tutorial move: the FIELD 0x12E entry directly below the unit cell (entry 22), from FIELD's rectangles 0xFA4, offsets 4/0x7D4, count 0x2EE4.
        if(fieldStage==0&&At("FIELD.BIN",0x5284))
        {
            var rects=Table(L0,L0(0x2EE4));Require(rects.Length>23,"FIELD hit table holds the unit cell entry 22");var u=rects[22];
            var below=Enumerable.Range(0,rects.Length).Where(q=>rects[q][4]==u[4]&&rects[q][5]==u[5]+(u[3]-u[2])&&rects[q][1]-rects[q][0]==u[1]-u[0]).ToArray();
            Require(below.Length==1,"exactly one table entry directly below the unit cell: "+string.Join(",",below));fieldTarget=below[0];var t=rects[fieldTarget];
            fieldPoint=new[]{t[4]+(t[0]+t[1])/2,t[5]+(t[2]+t[3])/2};applySnapshot(new Sys4InputSnapshot(true,false,false,false,fieldPoint[0],fieldPoint[1]));
            fieldMark=trace.Count;fieldStage=1;Events.Add(n+":tutorial-move:"+fieldTarget+":"+fieldPoint[0]+","+fieldPoint[1]);return false;
        }
        selectDriver?.Step(vm,trace,n,countAdministrativePass);
        // SELBOMB command menu (0xC8@0x8C0): rects local 5, offsets 0x195/0x1F9, count local 0; rows 8.. are commands (type 0x414[k], disabled 0x418[k]); click row 8 (type 0).
        if(selectDriver!=null&&selectDriver.Complete&&menuDriver==null&&At("SELBOMB.BIN",0x8C0))
        {
            var mc=L0(0);var mt=Enumerable.Range(0,Math.Max(0,Math.Min(mc,64))).Select(q=>new[]{L0(5+4*q),L0(5+4*q+1),L0(5+4*q+2),L0(5+4*q+3),L0(0x195+q),L0(0x1F9+q)}).ToArray();
            var cmdCount=L0(0x417);var cmdTypes=Enumerable.Range(0,Math.Max(0,Math.Min(cmdCount,3))).Select(k=>new[]{L0(0x414+k),L0(0x418+k)}).ToArray();
            Require(mc>8&&cmdCount>=1&&cmdTypes[0][0]==0&&cmdTypes[0][1]==0&&mt[8][0]<mt[8][1]&&mt[8][2]<mt[8][3],"SELBOMB first command row is the enabled hittable type-0 command");
            var r8=mt[8];menuDriver=new RouteTableClick("SELBOMB command",new[]{r8[4]+(r8[0]+r8[1])/2,r8[5]+(r8[2]+r8[3])/2},8,1,applySnapshot);Plans.Add(n+":selbomb:count"+mc+":cmds"+cmdCount);
        }
        menuDriver?.Step(vm,trace,n,countAdministrativePass);
        if(keyDriver!=null&&!keyDriver.Complete)keyDriver.Step(vm,trace,n,countAdministrativePass);
        else if(laterFocus!=null&&!laterFocus.Complete)laterFocus.Step(vm,trace,n,countAdministrativePass);
        else if(menuDriver!=null&&menuDriver.Complete&&turnSelect!=null&&(laterFocus==null||laterFocus.Complete)&&LaterFocus.Count<3&&At("SELBOMB.BIN",0x8C0)&&Lm(0x3FB)==0)
        {
            var cc=L0(0x417);var rows=Enumerable.Range(0,Math.Max(0,Math.Min(cc,3))).Select(k=>new[]{k,L0(0x414+k),L0(0x418+k)}).ToArray();
            var pick=rows.Where(r=>r[2]==0&&r[1]==0).Select(r=>r[0]).DefaultIfEmpty(rows.Where(r=>r[2]==0).Select(r=>r[0]).DefaultIfEmpty(-1).First()).First();
            Plans.Add(n+":selbomb-later:rows"+string.Join("/",rows.Select(r=>string.Join(",",r)))+":pick"+pick);
            if(pick<0)throw new InvalidOperationException("SELBOMB later menu has no enabled command row");
            laterFocus=new RouteMenuFocus("SELBOMB later command",8+pick,0x3F9,0x3FB,keys);LaterFocus.Add(laterFocus);return false;
        }
        else if(rewardDismiss!=null&&!rewardDismiss.Complete)rewardDismiss.Step(vm,trace,n,countAdministrativePass);
        // REWARD.BIN result wait (0xC8@0x344): Enter (action 4) acts while lock local 0x269 is 0.
        else if(At("REWARD.BIN",0x344)&&RewardDismissals.Count<8){rewardDismiss=new RouteKeySequence("REWARD dismiss "+RewardDismissals.Count,new[]{4},keys,0x269);RewardDismissals.Add(rewardDismiss);return false;}
        else if(mesDismiss!=null&&!mesDismiss.Complete)mesDismiss.Step(vm,trace,n,countAdministrativePass);
        // MES.BIN message box (0xC8@0x1548): Enter while its lock local 7 is 0.
        else if(At("MES.BIN",0x1548)){mesDismiss=new RouteKeySequence("MES dismiss "+MesDismissals.Count,new[]{4},keys,0x7);MesDismissals.Add(mesDismiss);return false;}
        else if(turnSelect!=null&&!turnSelect.Complete)turnSelect.Step(vm,trace,n,countAdministrativePass);
        else if(engage!=null&&!engage.Complete)engage.Step(vm,trace,n,countAdministrativePass);
        else if(CancelForecast&&cancelStage==3)
        {
            if(BattlePass>=0)throw new InvalidOperationException("forecast cancel entered BTL");
            if(At("FIELD.BIN",0x5284)){CancelReturnPass=n;CancelSe=trace.Since(cancelPressMark,0xb4);Events.Add(n+":cancel-return:se"+CancelSe);return true;}
            if(countAdministrativePass&&++cancelPasses>3000)throw new InvalidOperationException("FIELD selection wait not reached within 3000 passes after the forecast cancel ("+CancelConditions+")");
        }
        else if(CancelForecast&&cancelStage>0)
        {
            if(countAdministrativePass&&++cancelPasses>4000)throw new InvalidOperationException("forecast cancel stage "+cancelStage+" not advanced within 4000 passes");
            void Snap(bool right)=>applySnapshot(new Sys4InputSnapshot(true,false,right,false,cancelPoint![0],cancelPoint[1]));
            if(cancelStage==1&&trace.Since(cancelMark,0x108)){Snap(false);cancelMark=trace.Count;cancelStage=2;Events.Add(n+":cancel-release");}
            else if(cancelStage==2&&trace.Since(cancelMark,0x108)){cancelStage=3;cancelPasses=0;Events.Add(n+":cancel-read");}
        }
        // SELACT attack forecast (0xC8@0x58C): wait until its options are laid out (count local 1, rects local 6..), then click option 0 (Engage) on its 0x12E table.
        else if(engage==null&&At("SELACT.BIN",0x58C)&&!(vm.TryGetLocalInteger(1,out var sc)&&sc>0&&vm.TryGetLocalInteger(7,out var r0)&&r0>0))
        {if(countAdministrativePass&&++selactWaitPasses>6000)throw new InvalidOperationException("SELACT options never laid out (count local 1, rects local 6..) within 6000 passes");}
        else if(engage==null&&At("SELACT.BIN",0x58C))
        {
            var cnt=Lm(1);var rects=Enumerable.Range(0,Math.Max(0,Math.Min(cnt,16))).Select(k=>new[]{Lm(6+4*k),Lm(7+4*k),Lm(8+4*k),Lm(9+4*k),Lm(0x196+k),Lm(0x1FA+k)}).ToArray();
            Require(cnt>=1&&rects[0][1]>rects[0][0]&&rects[0][3]>rects[0][2],"SELACT option 0 (Engage) is a hittable 0x12E rectangle");
            var e0=rects[0];
            if(CancelForecast)
            {   // press the right button over option 0 (no left button), released after SELACT's next 0x108 read
                cancelPoint=new[]{e0[4]+(e0[0]+e0[1])/2,e0[5]+(e0[2]+e0[3])/2};var actor=Gm(0x538C2);
                CancelConditions="G428A="+Gm(0x428A)+":G60CAE[actor"+actor+"]="+(actor<0?int.MinValue:Gm(0x60CAEu+(uint)actor));
                applySnapshot(new Sys4InputSnapshot(true,false,true,false,cancelPoint[0],cancelPoint[1]));cancelMark=cancelPressMark=trace.Count;cancelStage=1;
                Plans.Add(n+":selact-cancel:count"+cnt+":"+CancelConditions);return false;
            }
            engage=new RouteTableClick("SELACT engage",new[]{e0[4]+(e0[0]+e0[1])/2,e0[5]+(e0[2]+e0[3])/2},0,1,applySnapshot);Plans.Add(n+":selact:count"+cnt+":waited"+selactWaitPasses);return false;
        }
        else if(turnDriver!=null&&!turnDriver.Complete)turnDriver.Step(vm,trace,n,countAdministrativePass);
        // A later player turn: FIELD back at its selection wait after STAGEROUND ran since the last accepted move. Space then Enter selects the actor.
        else if(BattleAt<0&&keyTurns<6&&At("FIELD.BIN",0x5284)&&keyDriver!=null&&keyDriver.Complete&&(turnSelect==null||turnDriver!=null&&turnDriver.Complete)&&Ran("STAGEROUND.BIN",turnMark))
        {turnSelect=new RouteKeySequence("FIELD select turn "+(keyTurns+2),new[]{5,4},keys);TurnSelects.Add(turnSelect);turnDriver=null;afterKeyPasses=0;return false;}
        else if(BattleAt<0&&turnSelect!=null&&turnSelect.Complete&&turnDriver==null&&At("FIELD.BIN",0x5284))
        {
            Require((Gm(0x428A)&0x1F00)==0,"FIELD movement mode 0 for the 0x483B destination rule (turn "+(keyTurns+2)+")");
            var act=Gm(0x538C2);var ac=new[]{Gm(0x60CE0u+(uint)act),Gm(0x60D12u+(uint)act)};var foes=Foes(Gm,act);
            int FoeD(int[] c)=>foes.Length==0?int.MaxValue:foes.Min(f=>Math.Abs(f[1]-c[0])+Math.Abs(f[2]-c[1]));
            var me=MapEntries(Lm);var tg=me.Where(t=>!(t.c[0]==ac[0]&&t.c[1]==ac[1])&&(Lm(0x40CD+t.c[1]*27+t.c[0])&15)!=0).OrderBy(t=>FoeD(t.c)).ThenBy(t=>t.q).ToArray();
            Plans.Add(n+":turn"+(keyTurns+2)+":actor"+ac[0]+","+ac[1]+":targets"+string.Join("/",tg.Select(t=>t.q+"@"+t.c[0]+","+t.c[1]+"d"+FoeD(t.c))));
            if(tg.Length==0)throw new InvalidOperationException("turn "+(keyTurns+2)+": no reachable destination");
            turnDriver=new RouteFieldKeys("FIELD key turn "+(keyTurns+2),tg.Select(t=>t.q).ToArray(),me.ToDictionary(t=>t.q,t=>t.c),keys,ActorCell);
            turnDriver.attackEntered=from=>Ran("SELACT.BIN",from);
            KeyDrivers.Add(turnDriver);keyTurns++;afterKeyPasses=0;return false;
        }
        else if(keyDriver!=null&&countAdministrativePass&&++afterKeyPasses>KeyRouteStopAfterPasses)throw new InvalidOperationException("route bound: "+KeyRouteStopAfterPasses+" passes without a route action after the keyboard approach");
        else if(keyDriver==null&&menuDriver!=null&&menuDriver.Complete&&battleTarget!=null&&At("FIELD.BIN",0x5284))
        {
            // FIELD rebuilt its 0x12E table for the selected actor: destinations adjacent to an enemy, hittable or HUD-clipped (height <= 0).
            var ra=L0(0x2EE4);var act=G0(0x538C2);var ta=Table(L0,ra);var foesA=Foes(G0,act);
            var ax=G0(0x60CE0u+(uint)act);var ay=G0(0x60D12u+(uint)act);var u0=ta[22];var cell=u0[1]-u0[0];
            int[] CellA(int[] r)=>new[]{ax+(r[4]-u0[4])/cell,ay+(r[5]-u0[5])/cell};
            bool OnGrid(int q)=>ta[q][1]-ta[q][0]==cell&&(ta[q][4]-u0[4])%cell==0&&(ta[q][5]-u0[5])%cell==0;
            bool NextToFoe(int[] c)=>foesA.Any(f=>Math.Abs(f[1]-c[0])+Math.Abs(f[2]-c[1])==1);
            var candA=Enumerable.Range(0,ta.Length).Where(q=>ta[q][3]>ta[q][2]&&OnGrid(q)).Where(q=>{var c=CellA(ta[q]);return !(c[0]==ax&&c[1]==ay)&&NextToFoe(c);}).ToArray();
            var clipped=Enumerable.Range(0,ta.Length).Where(q=>OnGrid(q)&&ta[q][3]<=ta[q][2]).Where(q=>NextToFoe(CellA(ta[q]))).ToArray();
            Plans.Add(n+":approach:hittable"+candA.Length+":clipped"+clipped.Length);
            // 526 keyboard approach (the probe's FieldKeyboardApproach): FIELD's own cursor path; the drag (0x086) and the mouse approach click are not this route.
            Require(candA.Length==0&&clipped.Length>0,"approach state is the 526 keyboard case (no hittable enemy-adjacent cell, a clipped one)");
            Require((G0(0x428A)&0x1F00)==0,"FIELD movement mode 0 (G428A&0x1F00==0) for the 0x483B destination rule");
            int Nib(int[] c)=>L0(0x40CD+c[1]*27+c[0])&15;int FoeDist(int[] c)=>foesA.Min(f=>Math.Abs(f[1]-c[0])+Math.Abs(f[2]-c[1]));
            var mapEntries=MapEntries(Lm);
            var keyTargets=mapEntries.Where(t=>!(t.c[0]==ax&&t.c[1]==ay)&&Nib(t.c)!=0).OrderBy(t=>FoeDist(t.c)).ThenBy(t=>t.q).Select(t=>t.q).ToArray();
            Plans.Add(n+":key-approach:"+string.Join("/",keyTargets.Select(q=>q+"d"+FoeDist(mapEntries.First(t=>t.q==q).c))));
            keyDriver=new RouteFieldKeys("FIELD key approach",keyTargets,mapEntries.ToDictionary(t=>t.q,t=>t.c),keys,ActorCell);KeyDrivers.Add(keyDriver);return false;
        }
        // 595: retain the original first-entry observation mark while the
        // tutorial finishes. Its initial BUNKI table query need not recur when
        // the pointer is unchanged. Initial priming emits no snapshot; movement
        // and press/release still wait for tutorial completion below.
        if(fieldStage is >=1 and <=4&&BunkiRounds==0&&bunkiStage==0&&At("BUNKI.BIN",0xCC8))BeginBunki();
        // 593: finish tutorial release/readback before staging BUNKI input.
        // Both predicates can become true in one host pass; a deferred sink
        // has only one next GameSession input boundary. No native wait changes.
        if(fieldStage is >=1 and <=4)
        {
            if(countAdministrativePass&&++fieldPasses>4000)throw new InvalidOperationException("FIELD destination click stage "+fieldStage+" not advanced within 4000 passes");
            if(fieldStage==1&&trace.Since(fieldMark,0x12e))
            {
                Require(vm.LastRectangleHitResult==fieldTarget&&vm.LastRectangleHitX==fieldPoint![0]&&vm.LastRectangleHitY==fieldPoint[1],"FIELD 0x12E reports the target entry "+fieldTarget+" for the moved cursor (got "+vm.LastRectangleHitResult+")");
                applySnapshot(new Sys4InputSnapshot(true,true,false,false,fieldPoint[0],fieldPoint[1]));fieldMark=trace.Count;fieldStage=2;Events.Add(n+":tutorial-press:"+(fieldClicks+1));
            }
            else if(fieldStage==2&&trace.Since(fieldMark,0x108)){applySnapshot(new Sys4InputSnapshot(true,false,false,false,fieldPoint![0],fieldPoint[1]));fieldMark=trace.Count;fieldStage=3;fieldClicks++;Events.Add(n+":tutorial-release:"+fieldClicks);}
            else if(fieldStage==3&&trace.Since(fieldMark,0x108))
            {
                if(fieldClicks<2){applySnapshot(new Sys4InputSnapshot(true,true,false,false,fieldPoint![0],fieldPoint[1]));fieldMark=trace.Count;fieldStage=2;Events.Add(n+":tutorial-press:"+(fieldClicks+1));}
                else{fieldStage=5;Events.Add(n+":tutorial-done:"+s.ActiveScriptName+":"+s.StopByteOffset.ToString("X"));}
            }
            if(fieldStage!=5)return false;
        }
        // BUNKI choice (0xC8@0xCC8; 0x12E over rects local 0x39, offsets 0x11/0x25, count G136F85; hit point = cursor - window origin locals 0/1). Row 0, except when the
        // same call-script BUNKI (resource 53) site asks again right after its previous round, then row 1. Later rounds nudge the cursor after BUNKI's own 0x10A warp.
        if(bunkiStage>=4&&s.ActiveScriptName!="BUNKI.BIN")bunkiLeft=true;
        if(bunkiStage>=4&&bunkiLeft&&At("BUNKI.BIN",0xCC8))
        {
            BunkiRounds++;bunkiStage=0;bunkiPasses=0;bunkiLeft=false;bunkiDiagnostic=0;
            trace.LastCall.TryGetValue(53,out var caller);bunkiRow=caller!=null&&ReferenceEquals(caller,bunkiLastCaller)?1:0;bunkiLastCaller=caller;
            BunkiRows.Add(BunkiRounds+":"+(caller?.ByteOffset??-1)+":"+bunkiRow);
        }
        if(At("BUNKI.BIN",0xCC8)&&bunkiStage<4)
        {
            if(countAdministrativePass&&++bunkiPasses>4000)throw new InvalidOperationException("BUNKI choice stage "+bunkiStage+" not advanced within 4000 passes");
            if(bunkiStage==0)BeginBunki();
            else if(bunkiStage==1&&trace.Since(bunkiMark,0x12e))
            {
                Require(Gm(0x136F85)>=1,"BUNKI choice table holds a row");
                var r=new[]{L0(0x39+4*bunkiRow),L0(0x3A+4*bunkiRow),L0(0x3B+4*bunkiRow),L0(0x3C+4*bunkiRow),L0(0x11+bunkiRow),L0(0x25+bunkiRow)};var dx=L0(0);var dy=L0(1);bunkiOffset=new[]{dx,dy};
                bunkiPoint=new[]{r[4]+(r[0]+r[1])/2+dx,r[5]+(r[2]+r[3])/2+dy};
                applySnapshot(new Sys4InputSnapshot(true,false,false,false,bunkiPoint[0],bunkiPoint[1]));bunkiMark=trace.Count;bunkiStage=2;Events.Add(n+":bunki-move:"+bunkiRow);
            }
            // The probe samples 12 diagnostic passes at stage 2 before testing the hit (its bunkiTrace); kept so the press lands on the same pass index.
            if(bunkiStage==2&&bunkiDiagnostic<12)bunkiDiagnostic++;
            else if(bunkiStage==2&&trace.Since(bunkiMark,0x12e)&&vm.LastRectangleHitX==bunkiPoint![0]-bunkiOffset![0]&&vm.LastRectangleHitY==bunkiPoint[1]-bunkiOffset[1])
            {
                Require(vm.LastRectangleHitResult==bunkiRow,"BUNKI 0x12E reports row "+bunkiRow+" for the moved cursor (got "+vm.LastRectangleHitResult+")");
                applySnapshot(new Sys4InputSnapshot(true,true,false,false,bunkiPoint[0],bunkiPoint[1]));bunkiMark=trace.Count;bunkiStage=3;Events.Add(n+":bunki-press");
            }
            else if(bunkiStage==3&&trace.Since(bunkiMark,0x108)){applySnapshot(new Sys4InputSnapshot(true,false,false,false,bunkiPoint![0],bunkiPoint[1]));bunkiStage=4;Events.Add(n+":bunki-release");}
        }
        // After the tutorial, the BUNKI choice and the enemy phase (STAGEROUND ran since the choice): select the actor (entry 22) and plan an enemy-adjacent destination.
        if(fieldStage==5&&bunkiStage==4&&At("FIELD.BIN",0x5284)&&Ran("STAGEROUND.BIN",bunkiMark)&&selectDriver==null)
        {
            var tab=Table(L0,L0(0x2EE4));var actor=G0(0x538C2);var foes=Foes(G0,actor);
            var u=tab[22];var ax=G0(0x60CE0u+(uint)actor);var ay=G0(0x60D12u+(uint)actor);var cell=u[1]-u[0];
            int[] CellOf(int[] r)=>new[]{ax+(r[4]-u[4])/cell,ay+(r[5]-u[5])/cell};
            var cands=Enumerable.Range(23,Math.Max(0,tab.Length-23)).Where(q=>tab[q][3]>tab[q][2]&&tab[q][1]-tab[q][0]==cell&&(tab[q][4]-u[4])%cell==0&&(tab[q][5]-u[5])%cell==0)
                .Where(q=>{var c=CellOf(tab[q]);return foes.Any(f=>Math.Abs(f[1]-c[0])+Math.Abs(f[2]-c[1])==1);}).ToArray();
            Require(cands.Length>0,"a hittable destination adjacent to an enemy exists");
            var t=tab[cands[0]];selectDriver=new RouteTableClick("FIELD select actor",new[]{u[4]+(u[0]+u[1])/2,u[5]+(u[2]+u[3])/2},22,1,applySnapshot);battleTarget=new[]{t[4]+(t[0]+t[1])/2,t[5]+Math.Min(t[3],t[1]-t[0])/2,cands[0]};
            Plans.Add(n+":select-actor:actor"+ax+","+ay+":cands"+string.Join(",",cands));
        }
        return false;
    }

    private void BeginBunki()
    {
        vm.InputState.ReadPosition(out var bx,out var by);bunkiMark=trace.Count;bunkiStage=1;
        if(BunkiRounds>0)applySnapshot(new Sys4InputSnapshot(true,false,false,false,bx+7,by+7));
        if(BunkiRounds==0)BunkiRows.Add("0:"+(trace.LastCall.TryGetValue(53,out var c0)?c0.ByteOffset:-1)+":0");
    }

    // FIELD's own entry cells: map entries [local 0x5338, local 0x2EE4), entry q -> local 0x4B68[q] -> cell (local 0x467F[k], local 0x48F0[k]).
    private (int q,int[] c)[] MapEntries(Func<int,int> l)=>Enumerable.Range(l(0x5338),Math.Max(0,l(0x2EE4)-l(0x5338)))
        .Select(q=>{var k2=l(0x4B68+q);return (q,c:k2<0?null:new[]{l(0x467F+k2),l(0x48F0+k2)});}).Where(t=>t.c!=null).Select(t=>(t.q,t.c!)).ToArray();
}
}
