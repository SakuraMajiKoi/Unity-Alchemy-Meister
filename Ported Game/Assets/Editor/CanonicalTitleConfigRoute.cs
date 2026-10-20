using Kamidori.Runtime.Fixtures;
#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;

namespace Kamidori.Editor
{
// Milestone 544: the combat-animation preference set through the game's own option screen, as a player does it. From the TITLE idle loop: TITLE item3 (hover,
// press, release through the 50 ms mouse callback; TITLE's 0x12E table) -> label_3C5 call-script CONFIG.BIN (inside the release callback) -> CONFIG tab 0 calls
// CONFIG1 -> CONFIG1's idle sleep(1)@0x67C. CONFIG1 item 11 (its 0x12E table: rects local 5+4i, origins local 0x195+i/0x1F9+i, insets local 1..4, count local 0)
// released with the left button dispatches label_5D8: bit-set G321D bit0 @0x17D4, 0x1A2 store-current-data @0x17E8 (BTL@0x3054 reads that bit; INITCONFIG's
// default is 0 = animations on). A right-button release takes label_4AD (SE 13380, G FD431=-1, exit); CONFIG exits to TITLE (local 0x36=2 -> label_44) and its idle
// sleep(1)@1052. Every point is computed from the live script tables and verified by the VM's own hit result before a press; no desktop input.
internal sealed class CanonicalTitleConfigRoute
{
    internal const int TitleConfigItem=3,AnimationOffItem=11,TitleIdleSleep=1052,ConfigIdleSleep=0x67C;internal const uint Preference=0x321D;
    private readonly Sys4Vm vm;private readonly RouteTrace trace;
    private int stage,passes;private long mark;private int[] point=Array.Empty<int>();
    internal readonly List<string> Events=new();
    internal int EnterPass=-1,StorePass=-1,ReturnPass=-1,PreferenceBefore=int.MinValue,PreferenceAfter=int.MinValue,StoredValue=int.MinValue,CurrentDataValue=int.MinValue;
    internal bool TitleHoverOk,ItemHoverOk,SelectSe,ExitSe;internal string TitlePoint="",ItemPoint="";

    internal CanonicalTitleConfigRoute(Sys4Vm vm,RouteTrace trace){this.vm=vm;this.trace=trace;}
    private int L0(int k)=>vm.TryGetLocalInteger((uint)k,out var v)?v:0;
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("TITLE CONFIG route: "+why);}
    private void Snap(bool left,bool right)=>vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,left,right,false,point[0],point[1]));

    // One counted pass (s: its trace, n: pass number); returns true once TITLE's idle sleep is reached again after CONFIG returned.
    internal bool Step(Sys4VmTrace s,int n)
    {
        bool At(string script,int offset)=>s.ActiveScriptName==script&&s.StopOpcode==0xc8&&s.StopByteOffset==offset;
        if(++passes>4000)throw new InvalidOperationException("TITLE CONFIG route stage "+stage+" not advanced within 4000 passes");
        switch(stage)
        {
            case 0:
            {   // TITLE 0x12E (label_189): rects local 0x0C+4i, origins local i / 6+i, insets local 0x24..0x27 (unwritten, read as zero), 6 items.
                Require(At("TITLE.BIN",TitleIdleSleep),"starts in the TITLE idle loop");
                var h=Enumerable.Range(0,0x28).Select(L0).ToArray();var i=TitleConfigItem;
                var x=h[i]+((h[0x0C+4*i]-h[0x25])+(h[0x0D+4*i]-h[0x24]))/2;var y=h[6+i]+((h[0x0E+4*i]-h[0x27])+(h[0x0F+4*i]-h[0x26]))/2;
                bool Inside(int k)=>x-h[k]>=h[0x0C+4*k]-h[0x25]&&x-h[k]<=h[0x0D+4*k]-h[0x24]&&y-h[6+k]>=h[0x0E+4*k]-h[0x27]&&y-h[6+k]<=h[0x0F+4*k]-h[0x26];
                Require(Inside(i)&&!Enumerable.Range(0,i).Any(Inside),"TITLE point lies inside item3 and no earlier item (never protected item2)");
                point=new[]{x,y};TitlePoint=x+","+y;PreferenceBefore=vm.TryGetGlobalInteger(Preference,out var p0)?p0:0;
                Snap(false,false);mark=trace.Count;stage=1;passes=0;Events.Add(n+":title-hover:"+TitlePoint);return false;
            }
            case 1: // hover: TITLE's callback hit-tests item3 at the point
                if(trace.Since(mark,0x12e)&&vm.LastRectangleHitX==point[0]&&vm.LastRectangleHitY==point[1])
                {   Require(vm.LastRectangleHitResult==TitleConfigItem,"TITLE 0x12E reports item3 (got "+vm.LastRectangleHitResult+")");TitleHoverOk=true;
                    Snap(true,false);mark=trace.Count;stage=2;passes=0;Events.Add(n+":title-press");}
                return false;
            case 2: // press latched by the next 0x108 read; release
                if(trace.Since(mark,0x108)){Snap(false,false);mark=trace.Count;stage=3;passes=0;Events.Add(n+":title-release");}
                return false;
            case 3: // the release callback calls CONFIG.BIN; CONFIG tab 0 runs CONFIG1 to its idle sleep
                if(!At("CONFIG1.BIN",ConfigIdleSleep))return false;
                {
                    EnterPass=n;var count=L0(0);var k=AnimationOffItem;Require(count>k,"CONFIG1 table holds item 11 (count "+count+")");
                    int Left(int q)=>L0(5+4*q)-L0(2);int Right(int q)=>L0(6+4*q)-L0(1);int Top(int q)=>L0(7+4*q)-L0(4);int Bottom(int q)=>L0(8+4*q)-L0(3);
                    var x=L0(0x195+k)+(Left(k)+Right(k))/2;var y=L0(0x1F9+k)+(Top(k)+Bottom(k))/2;
                    bool Inside(int q){var lx=x-L0(0x195+q);var ly=y-L0(0x1F9+q);return lx>=Left(q)&&lx<=Right(q)&&ly>=Top(q)&&ly<=Bottom(q);}
                    Require(Inside(k)&&!Enumerable.Range(0,k).Any(Inside),"CONFIG1 point lies inside item 11 and no earlier item");
                    point=new[]{x,y};ItemPoint=x+","+y;Snap(false,false);mark=trace.Count;stage=4;passes=0;Events.Add(n+":config1:"+s.ExternalScriptDepth+":item-hover:"+ItemPoint);
                }
                return false;
            case 4: // CONFIG1's callback (label_19B) hit-tests item 11 at the point
                if(trace.Since(mark,0x12e)&&vm.LastRectangleHitX==point[0]&&vm.LastRectangleHitY==point[1])
                {   Require(vm.LastRectangleHitResult==AnimationOffItem,"CONFIG1 0x12E reports item 11 (got "+vm.LastRectangleHitResult+")");ItemHoverOk=true;
                    Snap(true,false);mark=trace.Count;stage=5;passes=0;Events.Add(n+":item-press");}
                return false;
            case 5:
                if(trace.Since(mark,0x108)){Snap(false,false);mark=trace.Count;stage=6;passes=0;Events.Add(n+":item-release");}
                return false;
            case 6: // release dispatch (label_4C2 -> label_5D8): bit-set G321D bit0, 0x1A2 store
                if(trace.Since(mark,0x1a2)&&vm.LastCurrentDataStoreIndex==Preference)
                {   StorePass=n;StoredValue=vm.LastCurrentDataStoreValue;PreferenceAfter=vm.TryGetGlobalInteger(Preference,out var p1)?p1:int.MinValue;SelectSe=trace.Since(mark,0xb4);
                    CurrentDataValue=vm.CapturePreferenceGlobalDataSnapshot().Integers.TryGetValue(Preference,out var cd)?cd:int.MinValue;
                    Snap(false,true);mark=trace.Count;stage=7;passes=0;Events.Add(n+":stored:"+StoredValue+":right-press");}
                return false;
            case 7:
                if(trace.Since(mark,0x108)){Snap(false,false);mark=trace.Count;stage=8;passes=0;Events.Add(n+":right-release");}
                return false;
            case 8: // label_4AD (SE 13380), CONFIG1/CONFIG exit, TITLE label_44 to its idle sleep
                if(!At("TITLE.BIN",TitleIdleSleep))return false;
                ExitSe=trace.Since(mark,0xb4);ReturnPass=n;stage=9;Events.Add(n+":title-return:depth"+s.ExternalScriptDepth);return true;
        }
        return stage==9;
    }
}
}
