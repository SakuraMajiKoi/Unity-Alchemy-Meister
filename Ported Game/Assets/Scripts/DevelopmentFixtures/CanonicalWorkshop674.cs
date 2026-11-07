#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Opt-in input-only test: town days -> Home/event -> Workshop Mode -> authored right return.
// No state injection and no scenario/choice capture. Last authored BUNKI row is an explicit fixture input policy.
internal sealed class CanonicalWorkshop674:IDisposable
{
    private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> stage;private readonly Action<string> capture;
    private readonly Func<int> publications;private readonly Action<Sys4VmTrace> messages;private readonly RouteTrace trace;
    private RouteTableClick? click;private int passes,phase,expectedDays=-1,checks,homeClicks,choices;private long mark;private int[] point={0,0};
    private int mesPasses,receiptPasses;private string? lastScript;
    private readonly bool stopAtStudio;private int homePublication;
    internal bool Completed{get;private set;}internal readonly List<string> Events=new();internal Action<string>? Logged;
    internal CanonicalWorkshop674(Sys4Vm vm,Action<Sys4InputSnapshot> stage,Action<string> capture,Func<int> publications,Action<Sys4VmTrace> messages,bool stopAtStudio=false)
    {this.vm=vm;this.stage=stage;this.capture=capture;this.publications=publications;this.messages=messages;this.stopAtStudio=stopAtStudio;trace=new RouteTrace(vm);}
    private void Event(string e){Events.Add(e);Logged?.Invoke(e);}
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Workshop674: "+why);}
    private int G(uint g)=>vm.TryGetGlobalInteger(g,out var v)?v:0;
    private int L(uint g)=>vm.TryGetLocalInteger(g,out var v)?v:0;
    private static bool Idle(Sys4VmTrace t,string script,int offset)=>t.ActiveScriptName==script&&CanonicalRoutePass570.IsAuthoredShortSleep(t,offset);
    internal static int[] Point(Func<uint,int> l,int index,uint bounds,uint rectangles,uint xs,uint ys,uint count)
    {
        Require(index>=0&&index<l(count),"entry is inside native rectangle table");var k=(uint)index;var b=rectangles+4*k;
        var left=l(xs+k)+l(b)-l(bounds+1);var right=l(xs+k)+l(b+1)-l(bounds);
        var top=l(ys+k)+l(b+2)-l(bounds+3);var bottom=l(ys+k)+l(b+3)-l(bounds+2);
        Require(right>left&&bottom>top,"native hit rectangle is nonempty");return new[]{left+(right-left)/2,top+(bottom-top)/2};
    }
    private void Click(int entry,bool town,string why)
    {
        var next=town?Point(L,entry,0xB,0xF,0x19F,0x203,0x267):Point(L,entry,7,0x39,0x11,0x25,0x3F);
        if(next.SequenceEqual(point))next[0]++; // TOWN samples hits only after pointer movement (same rule as Field Mode671).
        point=next;
        click=new RouteTableClick("Workshop674 "+why,point,entry,1,stage);click.Step(vm,trace,passes);Event("click "+why+" entry="+entry);
    }
    internal void Begin(Sys4VmTrace t)
    {Require(Idle(t,"TOWN.BIN",0xBAC)&&G(0)==3,"begin at town input boundary");Event("begin days="+G(0x3697)+" publications="+publications());}
    internal void Step(Sys4VmTrace t)
    {
        if(Completed)return;
        messages(t);
        if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalMovieStack.IsBlockedHostPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
        Require(++passes<100000,"input route exceeded bounded passes");
        if(lastScript!=t.ActiveScriptName){lastScript=t.ActiveScriptName;Event("script="+lastScript+" mode="+G(0)+" selector="+G(0xFEC10));}
        if(t.ActiveScriptName=="MES.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0x1548))
        {mesPasses++;stage(new Sys4InputSnapshot(true,mesPasses%24>=8&&mesPasses%24<16,false,false,point[0],point[1]));return;}
        mesPasses=0;
        if(Idle(t,"RECEIPT.BIN",0x2AC)||Idle(t,"SHOWSETTLE.BIN",0x7FC))
        {
            // RECEIPT300..3A4 ->6C8 sets close latchL7. SHOWSETTLE854..930 sets latchL3;
            // its settlement mutations precede presentation, so this is acknowledgment, not rollback.
            Require(++receiptPasses<20000,"bounded receipt acknowledgment");
            var down=receiptPasses%24>=8&&receiptPasses%24<16;
            stage(new Sys4InputSnapshot(true,false,down,false,point[0],point[1]));
            if(receiptPasses%24==8)Event(t.ActiveScriptName+"-ack right-release");return;
        }
        receiptPasses=0;
        if(click!=null){click.Step(vm,trace,passes);if(click.Complete)click=null;return;}
        if(Idle(t,"BUNKI.BIN",0xCC8))
        {
            var count=G(0x136F85);Require(count>0&&count<=20,"BUNKI has bounded authored rows");
            var row=count-1;var b=0x39u+4*(uint)row;var ox=L(0);var oy=L(1);
            point=new[]{L(0x11+(uint)row)+(L(b)+L(b+1))/2+ox,L(0x25+(uint)row)+(L(b+2)+L(b+3))/2+oy};
            click=new RouteTableClick("Workshop674 authored last choice",point,row,1,stage,ox,oy);click.Step(vm,trace,passes);
            choices++;Require(choices<=8,"bounded choice path");Event("choice row="+row+" count="+count+" caller="+(trace.LastCall.TryGetValue(53,out var c)?c.ByteOffset.ToString("X"):"unknown"));return;
        }
        if(phase<=2&&Idle(t,"TOWN.BIN",0xBAC))
        {
            var days=G(0x3697);
            if(expectedDays>=0){Require(days==expectedDays,"day control expected "+expectedDays+" got "+days);Event("days="+days);expectedDays=-1;checks++;}
            if(phase==0&&days<30)
            {
                var entry=checks==0?0:days<=27?1:0;expectedDays=days+1+2*entry;Click(entry,true,"advance-days");return;
            }
            if(phase==0){Require(days==30,"elapsed reached exactly30");capture("workshop674-days30");phase=1;expectedDays=30;Click(0,true,"disabled-day-control");return;}
            if(phase==1){Require(days==30,"disabled day control leaves elapsed unchanged");phase=2;Event("day30-disabled PASS");}
            if(phase==2)
            {
                var row=L(0x297+2);Require(row>=0,"Home is in town display list");Require(++homeClicks<=3,"bounded Home event offers");
                homePublication=publications();Event("home state="+G(0x3679+2)+" event="+G(0x13EBA1+2));Click(2+row,true,"Home");return;
            }
        }
        if(phase==2&&Idle(t,"STUDIO.BIN",0x10C0))
        {
            if(vm.TimerState.HasYieldRequest||vm.TimerState.NativeSleepPending||vm.TimerState.NativeShortSleepPending||vm.NativeHostCallbackActive)return;
            Require(publications()>homePublication,"Workshop boundary has a new complete publication after Home selection");
            Require(G(0)==6,"authored Workshop Mode6");capture("workshop674-studio");Event("studio-entry PASS days="+G(0x3697)+" choices="+choices);
            if(stopAtStudio){Completed=true;trace.Detach();return;}
            // STUDIO's rectangle table, entry5: authored town return command (branch2E04).
            point=Point(L,5,0,0xCC,4,0x68,0x25C);stage(new Sys4InputSnapshot(true,false,false,false,point[0],point[1]));mark=trace.Count;phase=3;return;
        }
        if(phase==3&&Idle(t,"STUDIO.BIN",0x10C0)&&trace.Since(mark,0x12E))
        {
            Require(vm.LastRectangleHitResult==5&&L(0x8A5)==L(0x57D)+5,"Studio hover selects native return control");Event("studio-hover PASS");
            stage(new Sys4InputSnapshot(true,false,true,false,point[0],point[1]));mark=trace.Count;phase=4;return;
        }
        if(phase==4&&trace.Since(mark,0x108))
        {stage(new Sys4InputSnapshot(true,false,false,false,point[0],point[1]));phase=5;return;}
        if(phase==5&&Idle(t,"TOWN.BIN",0xBAC))
        {Require(G(0)==3,"authored return to town");Event("town-return PASS days="+G(0x3697));capture("workshop674-return");Completed=true;trace.Detach();}
    }
    public void Dispose(){if(!Completed)trace.Detach();}
}
}
