#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// 666 Debug Field Map reproduction of the user's 665D reports, through the guarded staged-input path only:
//  1. drag: press on a point no FIELD table entry contains (authored 0x12E result -1), move >2 px in two sampled steps, release. FIELD's mouse
//     callback (0x149F) starts drag-scroll at 0x332A (0x086 resource cursor 17475) and ends it at 0x3349 (0x087); the camera G[4291]/G[4292] moves.
//  2. hover: move onto the first map-cell entry past the HUD entries (L[5338]) and require FIELD's own 0x12E to report it (alignment is then
//     checked on the captured frame).
//  3. turn: click focus 9 (turn end), acknowledge authored messages, and require FIELD idle again after the enemy phase with movie loads observed.
internal sealed class CanonicalDebugMap666:IDisposable
{
    internal enum Stage{NotStarted,DragMove,DragPress,DragStep1,DragStep2,DragRelease,DragSettle,Hover,TurnClick,TurnAwait,Complete}
    private readonly Sys4Vm vm;private readonly Sys4ResolvedScript field;private readonly Action<Sys4InputSnapshot> stage;private readonly Func<int> publications,movieLoads;
    private readonly Action<string> capture;private readonly Action<Sys4VmTrace> advanceMessages;private readonly RouteTrace trace;
    private RouteTableClick? click;private long mark;private int turnIdle,selactRounds,battles;private bool sawOtherScript,inBattle,sawGameOver;
    internal bool ContinueThroughBattle{get;set;}private RouteTableClick? selact;private int passes,x,y,clickPublication,loadsBefore,cursorBefore,configuredBefore,camX,camY,hoverEntry=-1;
    internal Stage Current{get;private set;}
    internal bool Completed=>Current==Stage.Complete;
    internal string DiagnosticStage=>"DebugMap666/"+Current;
    internal readonly List<string> Events=new();
    internal Action<string>? Logged{get;set;}
    private void Event(string e){Events.Add(e);Logged?.Invoke(e);}
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("DebugMap666: "+why);}
    internal CanonicalDebugMap666(Sys4Vm vm,Sys4ResolvedScript field,Action<Sys4InputSnapshot> stage,Func<int> publications,Func<int> movieLoads,Action<string> capture,Action<Sys4VmTrace> advanceMessages)
    {
        Require(field.NumericId==17735,"FIELD identity");
        foreach(var (at,op) in new[]{(0xCD44,0x86),(0xCD74,0x87)})Require(field.Script.TryGetInstruction(at,out var i)&&i.Opcode==op,"FIELD drag cursor site 0x"+at.ToString("X"));
        this.vm=vm;this.field=field;this.stage=stage;this.publications=publications;this.movieLoads=movieLoads;this.capture=capture;this.advanceMessages=advanceMessages;trace=new RouteTrace(vm);
    }
    private int G(uint key)=>vm.TryGetGlobalInteger(key,out var value)?value:0;
    private int L(uint i)=>vm.TryGetLocalInteger(i,out var v)?v:throw new InvalidOperationException("DebugMap666: FIELD local "+i.ToString("X")+" unwritten");
    private int Lz(uint i)=>vm.TryGetLocalInteger(i,out var v)?v:0; // FIELD insets L[0..3] are authored unwritten-zero
    private bool AtField(Sys4VmTrace pass)=>vm.IsExecutingScript(field.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x5284);
    private void Snap(bool down,int px,int py)=>stage(new Sys4InputSnapshot(true,down,false,false,px,py));
    // FIELD 0x12E at 0x51FC/0x5628: rectangles L[FA4+4i], X origins L[4+i], Y origins L[7D4+i], insets L[0..3], count L[2EE4].
    private bool Inside(int i,int px,int py)
    {
        var r=0xFA4u+(uint)i*4;var dx=px-L(4+(uint)i);var dy=py-L(0x7D4+(uint)i);
        return dx>=L(r)-Lz(1)&&dx<=L(r+1)-Lz(0)&&dy>=L(r+2)-Lz(3)&&dy<=L(r+3)-Lz(2);
    }
    private bool Empty(int px,int py){var count=L(0x2EE4);for(var i=0;i<count;i++)if(Inside(i,px,py))return false;return true;}
    internal void Begin(Sys4VmTrace pass)
    {
        Require(Current==Stage.NotStarted&&AtField(pass),"one-shot begin at controllable FIELD");
        capture("debugmap-ready");
        Event("ready camera="+G(0x4291)+","+G(0x4292)+" zoom="+G(0x4299)+" entries="+L(0x2EE4)+" hud="+L(0x5338));
        for(var py=200;py<=420&&x==0;py+=20)for(var px=600;px<=820;px+=20)if(Empty(px,py)&&Empty(px+60,py)){x=px;y=py;break;}
        Require(x!=0,"an empty map point exists");
        camX=G(0x4291);camY=G(0x4292);cursorBefore=vm.InputState.ResourceCursorApplyCount;configuredBefore=vm.InputState.ConfiguredCursorApplyCount;
        Snap(false,x,y);mark=trace.Count;Current=Stage.DragMove;Event("drag-start-point "+x+","+y);
    }
    internal void Step(Sys4VmTrace pass)
    {
        Require(!Completed&&Current!=Stage.NotStarted,"active diagnostic required");
        if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(pass)||Sys4CanonicalMovieStack.IsBlockedHostPass(pass)||CanonicalRoutePass570.IsEmptyShortSleepPoll(pass))return;
        Require(++passes<=200000,"bounded diagnostic pass budget");
        switch(Current)
        {
            case Stage.DragMove:
                if(trace.Since(mark,0x12e)&&vm.LastRectangleHitX==x&&vm.LastRectangleHitY==y)
                {Require(vm.LastRectangleHitResult==-1,"drag point hits entry "+vm.LastRectangleHitResult);Snap(true,x,y);mark=trace.Count;Current=Stage.DragPress;}
                break;
            case Stage.DragPress:if(trace.Since(mark,0x108)){Snap(true,x+30,y);mark=trace.Count;Current=Stage.DragStep1;}break;
            case Stage.DragStep1:if(trace.Since(mark,0x109)){Snap(true,x+60,y);mark=trace.Count;Current=Stage.DragStep2;}break;
            case Stage.DragStep2:
                if(trace.Since(mark,0x109))
                {
                    Require(vm.InputState.ResourceCursorApplyCount==cursorBefore+1&&vm.InputState.ActiveResourceCursor==17475,"drag start applied resource cursor 17475 (0x086)");
                    Event("drag-started cursor=17475 camera="+G(0x4291)+","+G(0x4292));capture("debugmap-dragging");
                    Snap(false,x+60,y);mark=trace.Count;Current=Stage.DragRelease;
                }
                break;
            case Stage.DragRelease:
                if(trace.Since(mark,0x108))
                {
                    Require(vm.InputState.ConfiguredCursorApplyCount>configuredBefore&&vm.InputState.ActiveResourceCursor==0,"drag end restored the configured cursor (0x087)");
                    Require(G(0x4291)!=camX||G(0x4292)!=camY,"drag moved the camera");
                    Event("drag-ended camera="+camX+","+camY+"->"+G(0x4291)+","+G(0x4292));mark=trace.Count;Current=Stage.DragSettle;
                }
                break;
            case Stage.DragSettle:
                if(!AtField(pass))break;
                capture("debugmap-dragged");
                var count=L(0x2EE4);var hud=L(0x5338);
                for(var e=hud;e<count&&hoverEntry<0;e++){var r=0xFA4u+(uint)e*4;if(L(r+1)>L(r)&&L(r+3)>L(r+2))hoverEntry=e;}
                if(hoverEntry>=0){var p=CanonicalPartyEntry623.ReadFieldPoint(vm,hoverEntry);x=p[0];y=p[1];Snap(false,x,y);mark=trace.Count;Current=Stage.Hover;Event("hover-entry "+hoverEntry+" at "+x+","+y+" entries="+count);}
                else{Event("no nonempty map entries past the HUD at idle (entries="+count+")");StartTurn();}
                break;
            case Stage.Hover:
                if(trace.Since(mark,0x12e)&&vm.LastRectangleHitX==x&&vm.LastRectangleHitY==y)
                {
                    Require(vm.LastRectangleHitResult==hoverEntry,"hover reports entry "+vm.LastRectangleHitResult+" instead of "+hoverEntry);
                    if(!AtField(pass))break;
                    Event("hover-hit "+hoverEntry+" focus="+Lz(0x2F57));capture("debugmap-hover");StartTurn();
                }
                break;
            case Stage.TurnClick:
                click!.Step(vm,trace,passes);if(click.Complete){Current=Stage.TurnAwait;Event("turn-clicked");}
                break;
            case Stage.TurnAwait:
                advanceMessages(pass);
                // Enemy attacks ask the defender for a response in SELACT (forecast idle 0xC8@0x58C); like the verified 527 route, click option 0
                // (Engage) on SELACT's 0x12E table (rects L[6+4k], origins L[196+k]/L[1FA+k], count L[1]) once its options are laid out.
                if(selact!=null){selact.Step(vm,trace,passes);if(selact.Complete){selact=null;Event("selact-engaged");}break;}
                if(pass.ActiveScriptName=="SELACT.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(pass,0x58C)&&Lz(1)>0&&Lz(7)>0)
                {
                    var e0=new[]{L(6),L(7),L(8),L(9),L(0x196),L(0x1FA)};Require(e0[1]>e0[0]&&e0[3]>e0[2],"SELACT option 0 is a hittable rectangle");
                    selactRounds++;if(selactRounds==1)capture("debugmap-selact");
                    selact=new RouteTableClick("DebugMap666 SELACT engage",new[]{e0[4]+(e0[0]+e0[1])/2,e0[5]+(e0[2]+e0[3])/2},0,1,stage);Event("selact-"+selactRounds+" options="+Lz(1));
                    selact.Step(vm,trace,passes,false);break;
                }
                // The diagnostic ends at the first enemy-initiated battle: its authored outcome on this debug state can be game over (SC5300 -> 0x009 engine
                // reset), which the canonical runtime does not restart (fail-closed). Battle presentation itself is outside this diagnostic.
                if(pass.ActiveScriptName=="BTL.BIN"&&!inBattle)
                {
                    inBattle=true;battles++;Event("battle-"+battles+"-entered movieLoads="+loadsBefore+"->"+movieLoads()+" selact="+selactRounds);capture("debugmap-battle-"+battles);
                    if(!ContinueThroughBattle){Current=Stage.Complete;Dispose();break;}
                }
                // 667 game-over diagnostic: keep acknowledging authored messages through battles; a native 0x009 engine reset ends this session.
                if(ContinueThroughBattle&&pass.ActiveScriptId==11911&&!sawGameOver){sawGameOver=true;Event("game-over-scenario SC5300");}
                if(pass.ActiveScriptName=="FIELD.BIN")inBattle=false;
                if(!AtField(pass)){turnIdle=0;sawOtherScript=true;break;}
                if(publications()>clickPublication&&sawOtherScript&&(movieLoads()>loadsBefore||++turnIdle>=600))
                {
                    Event("turn-returned movieLoads="+loadsBefore+"->"+movieLoads()+" selact="+selactRounds+" battles="+battles);capture("debugmap-turn2");Current=Stage.Complete;Dispose();
                }
                break;
        }
    }
    private void StartTurn()
    {
        var p=CanonicalPartyEntry623.ReadFieldPoint(vm,9);if(p[0]==x&&p[1]==y)p=new[]{p[0]+1,p[1]};x=p[0];y=p[1];
        loadsBefore=movieLoads();clickPublication=publications();
        click=new RouteTableClick("DebugMap666 turn",p,9,1,stage);Current=Stage.TurnClick;Event("turn-click "+p[0]+","+p[1]);click.Step(vm,trace,passes,false);
    }
    public void Dispose(){trace.Detach();}
}
}
