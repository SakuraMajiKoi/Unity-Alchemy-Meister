#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
//Input-only Town World -> Map Mode -> Town -> Map Mode local-control tour.
internal sealed class CanonicalMap681:IDisposable
{
 private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> stage;private readonly Action<string> capture;private readonly Action<Sys4VmTrace> messages;private readonly RouteTrace trace;
 private CanonicalArenaExchange684? arenaExchange;
 private int arenaExpectedFunds;
 private int arenaAimStep;private long arenaAimMark;
 private int[]? arenaTargets;private int arenaSelected,arenaPageOffers;private bool arenaSelectionPending;
 private RouteTableClick? click;private int phase,passes,worldClicks,selectorClicks,churchClicks,cancelPasses,churchChoices,shopVisits;private int[] point={0,0};private readonly bool startsInMap,continueChurch;private readonly string townTour683;
 internal bool Completed{get;private set;}internal readonly List<string> Events=new();
 internal bool TraceClicks847;
 internal Action<string>? Logged;private void Event(string value){Events.Add(value);Logged?.Invoke(value);}
 internal CanonicalMap681(Sys4Vm vm,Action<Sys4InputSnapshot> stage,Action<string> capture,Action<Sys4VmTrace> messages,bool startsInMap=false,bool continueChurch=false,string townTour683="",Sys4NativeDeviceInput? arenaKeys=null,Sys4NativeRecordRegistry? arenaRegistry=null,IReadOnlyDictionary<int,Sys4ResolvedScript>? arenaScripts=null,bool startsInChurch=false){this.vm=vm;this.stage=stage;this.capture=capture;this.messages=messages;this.startsInMap=startsInMap;this.continueChurch=continueChurch;this.townTour683=townTour683;phase=startsInChurch?4:startsInMap?1:0;trace=new RouteTrace(vm);if(townTour683 is "arena684" or "arena-trace684"){if(arenaKeys==null||arenaRegistry==null||arenaScripts==null)throw new ArgumentException("Arena684 requires canonical diagnostic owners");arenaExchange=new CanonicalArenaExchange684(vm,trace,arenaKeys,arenaRegistry,arenaScripts,stage,capture,Event);}}
 private int G(uint cell)=>vm.TryGetGlobalInteger(cell,out var value)?value:0;
 private int L(uint cell)=>vm.TryGetLocalInteger(cell,out var value)?value:0;
 private static bool Idle(Sys4VmTrace t,string script,int offset)=>t.ActiveScriptName==script&&CanonicalRoutePass570.IsAuthoredShortSleep(t,offset);
 private void World()
 {
  if(++worldClicks>4)throw new InvalidOperationException("Map681 bounded World entry offers exceeded; events="+string.Join(" | ",Events));
  var row=L(0x298);if(row<0)throw new InvalidOperationException("Town World location1 is not displayed");
  var entry=2+row;var next=CanonicalWorkshop674.Point(L,entry,0xB,0xF,0x19F,0x203,0x267);
  //TOWN only recomputes hover after pointer movement. Same source-proven
  //input policy as CanonicalWorkshop674 when returning from an event.
  if(next[0]==point[0]&&next[1]==point[1])next[0]++;point=next;
  click=new RouteTableClick("Map681 Town World",point,entry,1,stage);click.Step(vm,trace,passes);Event("Town World click entry="+entry+" days="+G(0x3697)+" state="+G(0x367A)+" event="+G(0x13EBA2));
 }
 internal void Step(Sys4VmTrace t)
 {
  if(Completed)return;messages(t);
  if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalMovieStack.IsBlockedHostPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
  if(++passes>30000)throw new InvalidOperationException("Map681 bounded transition exceeded phase="+phase+" script="+t.ActiveScriptName+" label="+t.StopLabel+" events="+string.Join(" | ",Events));
  if(click!=null){click.Step(vm,trace,passes);if(click.Complete){if(TraceClicks847)Events.Add("input="+string.Join(";",click.Events));click=null;}return;}
  if(continueChurch&&(phase==4||phase==6)&&Idle(t,"BUNKI.BIN",0xCC8))
  {
   if(!trace.LastCall.TryGetValue(53,out var caller)||++churchChoices>4)throw new InvalidOperationException("Shop682 unproved choice caller");
   var count=G(0x136F85);int row;
   if(caller.ByteOffset==0x1534&&count==1)row=0;
   else if(phase==6&&(caller.ByteOffset==0x82B0||caller.ByteOffset==0x8CF4)&&count==2)row=1;
   else if((caller.ByteOffset==0x428C||caller.ByteOffset==0x4A8C)&&count==2)row=1;
   else throw new InvalidOperationException("Shop682 unproved choice caller="+caller.ByteOffset.ToString("X")+" count="+count);
   var b=0x39u+4*(uint)row;var ox=L(0);var oy=L(1);
   point=new[]{L(0x11+(uint)row)+(L(b)+L(b+1))/2+ox,L(0x25+(uint)row)+(L(b+2)+L(b+3))/2+oy};
   click=new RouteTableClick("Shop682 authored Shop choice",point,row,1,stage,ox,oy);click.Step(vm,trace,passes);Event("Church choice caller="+caller.ByteOffset.ToString("X")+" row="+row+" count="+count);return;
  }
  if(continueChurch&&phase==4&&Idle(t,"TOWN.BIN",0xBAC))
  {
   //SIINIT Yuidora location8 is Church; TOWN2910..292C writes its
   //inverse displayed row at L297[location]. Preserve the authored event.
   if(++churchClicks>4)throw new InvalidOperationException("Shop682 Church offers exceeded");
   var row=L(0x297+8);if(row<0||(G(0x3679+8)&2)==0)throw new InvalidOperationException("Shop682 authored Church event absent");
   var entry=2+row;point=CanonicalWorkshop674.Point(L,entry,0xB,0xF,0x19F,0x203,0x267);
   click=new RouteTableClick("Shop682 Church event",point,entry,1,stage);click.Step(vm,trace,passes);Event("Church event click selector="+G(0x13EBA1+8));foreach(var e in ReplaySceneCatalog.Read(vm,_=>false).PopulatedEntries.Where(e=>e.SceneId==10642))Event("Replay runtime10642 category="+e.Category+" slot="+e.Slot);return;
  }
  if(continueChurch&&phase==4&&Idle(t,"SHOP.BIN",0x1760))
  {
   shopVisits++;
   // Source-only diagnostic: SHINIT's authored eligibility inputs and fixed
   // catalog cells. Preserve missing-cell knownness; never seed Shop stock.
   string Cell708(uint k)=>k.ToString("X")+":"+(vm.TryGetGlobalInteger(k,out var value)?value.ToString():"unwritten");
   Event("Shop708 native catalog visit="+shopVisits+" gates="+string.Join(",",new uint[]{0x7EA49,0xA24,0xF9B,0x1078,0x107A,0x1076,0x1074}.Select(Cell708))+" cells="+string.Join(",",Enumerable.Range(0,34).Select(n=>Cell708(0x3C5B4D+(uint)n))));
   capture(shopVisits==1?"shop682-entry":"shop683-repeat-entry");Event("Shop Mode authored Church entry PASS visit="+shopVisits);phase=5;
  }
  if(continueChurch&&phase==5&&Idle(t,"SHOP.BIN",0x1760))
  {if(++cancelPasses>96)throw new InvalidOperationException("Shop682 bounded cancel exceeded");stage(new Sys4InputSnapshot(true,false,cancelPasses%24>=8&&cancelPasses%24<16,false,point[0],point[1]));return;}
  if(continueChurch&&phase==5&&Idle(t,"TOWN.BIN",0xBAC))
  {capture(shopVisits==1?"shop682-town-return":"shop683-repeat-return");Event("Shop Mode authored cancel/Town return PASS visit="+shopVisits);if(townTour683=="repeat-shop"&&shopVisits<2){phase=4;cancelPasses=0;stage(Sys4InputSnapshot.AvailableIdle);return;}Completed=true;stage(Sys4InputSnapshot.AvailableIdle);trace.Detach();return;}
  if(phase==6&&Idle(t,"TOWN.BIN",0xBAC))
  {var row=L(0x297+9);if(row<0||++churchClicks>2)throw new InvalidOperationException("Town683 Arena location absent or input bound exceeded");var entry=2+row;point=CanonicalWorkshop674.Point(L,entry,0xB,0xF,0x19F,0x203,0x267);click=new RouteTableClick("Town683 Arena",point,entry,1,stage);click.Step(vm,trace,passes);Event("Arena click selector="+G(0x13EBA1+9));return;}
  if(phase==6&&Idle(t,"ARENA.BIN",0x820))
  {
   capture("arena683-entry");Event("Arena menu entry PASS");
   if(townTour683 is "arena684" or "arena-trace684")
   {point=CanonicalWorkshop674.Point(L,6,0,0xCC,4,0x68,0x25C);click=new RouteTableClick("Arena684 first authored match",point,6,2,stage);click.Step(vm,trace,passes);phase=8;return;}
   phase=7;
  }
  if(phase==8&&Idle(t,"ORGANIZE.BIN",0x708))
  {
   if(arenaTargets==null)
   {
    var candidates=Enumerable.Range(1,99).Where(s=>(G(0x63BC1+(uint)s)&3)==3).Select(s=>{var definition=G(0x6383D+(uint)s);var remap=G(0x2B6A94+(uint)definition);var canonical=remap!=0?remap:definition;return new{slot=s,canonical,level=G(0x6432D+(uint)canonical)};}).OrderByDescending(x=>x.level).ThenBy(x=>x.slot).ToArray();
    //ORGANIZE 1F68 authors G7EA40[L423]; native participant count L422.
    var count=L(0x422);if(count<1||count>9||candidates.Length<count)throw new InvalidOperationException("Arena684 participant count differs");
    var arena=G(0x537F9);var cost=G(0x5385E+(uint)arena)==0?G(0x3C57C6+(uint)arena):0;arenaExpectedFunds=Math.Max(-9999999,Math.Min(9999999,G(0x7EA39)-cost));Event("Arena684 authored admission funds="+G(0x7EA39)+" cost="+cost+" expected="+arenaExpectedFunds);
    arenaTargets=candidates.Take(count).Select(x=>x.slot).ToArray();
    Event("Arena684 highest ready roster "+string.Join(";",candidates.Select(x=>x.slot+":"+x.canonical+":"+x.level)));
    capture("arena684-organizer");
   }
   if(arenaSelectionPending)
   {
    if(G(0x7EA40+(uint)arenaSelected)!=arenaTargets[arenaSelected])throw new InvalidOperationException("Arena684 native roster selection did not commit");
    Event("Arena684 selected participant="+arenaSelected+" roster="+arenaTargets[arenaSelected]);arenaSelected++;arenaSelectionPending=false;arenaPageOffers=0;
   }
   if(arenaSelected<arenaTargets.Length)
   {
    if(L(0x423)!=arenaSelected)throw new InvalidOperationException("Arena684 selected deployment slot differs");
    //ORGANIZE 1C08..1C40 maps hit3..8 to G3C5D45; 3D00..3DC4 pages right.
    var row=Enumerable.Range(0,6).Where(i=>G(0x3C5D45+(uint)i)==arenaTargets[arenaSelected]).DefaultIfEmpty(-1).First();
    var entry=row>=0?3+row:1;
    if(row<0&&++arenaPageOffers>G(0x3C5D44))throw new InvalidOperationException("Arena684 target not found in authored pages");
    var next=CanonicalWorkshop674.Point(L,entry,1,5,0x195,0x1F9,0);next[0]+=L(0x425);if(next[0]==point[0]&&next[1]==point[1])next[0]++;point=next;
    Event("Arena684 roster input entry="+entry+" page="+G(0xF3597)+" pages="+G(0x3C5D44)+" target="+arenaTargets[arenaSelected]+" panelX="+L(0x425)+" visible="+string.Join(",",Enumerable.Range(0,6).Select(i=>G(0x3C5D45+(uint)i))));
    click=new RouteTableClick("Arena684 highest roster selection",point,entry,1,stage,L(0x425),0);click.Step(vm,trace,passes);arenaSelectionPending=row>=0;return;
   }
   capture("arena684-highest-roster");Event("Arena684 highest roster selection PASS slots="+string.Join(",",arenaTargets));
   //ORGANIZE hit28, source2354..2400, only admits when L424 is nonzero.
   if(L(0x424)==0)throw new InvalidOperationException("Arena684 Begin Combat remains disabled");
   point=CanonicalWorkshop674.Point(L,28,1,5,0x195,0x1F9,0);point[0]+=L(0x425);click=new RouteTableClick("Arena684 Begin Combat",point,28,1,stage,L(0x425),0);click.Step(vm,trace,passes);phase=9;return;
  }
  if(phase==9&&Idle(t,"AIM.BIN",0x3FC))
  {
   //Mission659: native AIM mouse callback444 samples press then release.
   if(arenaAimStep==0){capture("arena684-mission");stage(new Sys4InputSnapshot(true,false,false,false,point[0],point[1]));arenaAimMark=trace.Count;arenaAimStep=1;}
   else if(arenaAimStep==1&&trace.Since(arenaAimMark,0x108)){stage(new Sys4InputSnapshot(true,true,false,false,point[0],point[1]));arenaAimMark=trace.Count;arenaAimStep=2;}
   else if(arenaAimStep==2&&trace.Since(arenaAimMark,0x108)){stage(new Sys4InputSnapshot(true,false,false,false,point[0],point[1]));arenaAimStep=3;Event("Arena684 mission-panel dismissal input");}
   return;
  }
  if(phase==9&&Idle(t,"FIELD.BIN",0x5284))
  {
   if(G(0x7EA39)!=arenaExpectedFunds)throw new InvalidOperationException("Arena684 authored fee accounting differs");Event("Arena684 authored admission accounting PASS funds="+G(0x7EA39));
   capture("arena684-field-entry");Event("Arena684 highest roster battle entry PASS arena="+G(0x537F9)+" stage="+G(0x378B));if(townTour683=="arena-trace684"){Completed=true;stage(Sys4InputSnapshot.AvailableIdle);trace.Detach();return;}phase=10;return;
  }
  if(phase==10){arenaExchange!.Step(t,passes);if(!arenaExchange.Complete)return;Completed=true;stage(Sys4InputSnapshot.AvailableIdle);trace.Detach();return;
  }

  if(phase==7&&Idle(t,"ARENA.BIN",0x820)){if(++cancelPasses>96)throw new InvalidOperationException("Town683 bounded Arena cancel exceeded");stage(new Sys4InputSnapshot(true,false,cancelPasses%24>=8&&cancelPasses%24<16,false,point[0],point[1]));return;}
  if(phase==7&&Idle(t,"TOWN.BIN",0xBAC)){capture("arena683-town-return");Event("Arena cancel/Town return PASS");Completed=true;stage(Sys4InputSnapshot.AvailableIdle);trace.Detach();return;}
  if(phase==2&&Idle(t,"SELSTAGE.BIN",0x2FC))
  {
   //SELSTAGE3F8 hit table; rows0/1 scroll. Row>=2 invokes29DC;
   //type2 at3338..338C selects Town mode3, not a combat stage.
   if(G(0x13E93C+(uint)G(0x428E))!=2||++selectorClicks>2)throw new InvalidOperationException("Map681 Town selector type/input contract differs");
   point=CanonicalWorkshop674.Point(L,2,0xE,0x12,0x1A2,0x206,0x27F);
   click=new RouteTableClick("Map681 authored Town selector",point,2,1,stage);click.Step(vm,trace,passes);Event("SELSTAGE source-proven Town row2 click");return;
  }
  if((phase==0||phase==2)&&Idle(t,"TOWN.BIN",0xBAC))
  {if(G(0)!=3)throw new InvalidOperationException("Map681 Town mode differs");if(phase==2){capture("map681-town-return");Events.Add("Map Mode authored Town return PASS");if(townTour683 is "arena" or "arena684" or "arena-trace684"){phase=6;return;}if(continueChurch){phase=4;return;}if(startsInMap){Completed=true;stage(Sys4InputSnapshot.AvailableIdle);trace.Detach();return;}phase=3;}World();return;}
  if((phase==0||phase==1||phase==3)&&Idle(t,"ALLMAP.BIN",0x1CB0))
  {
   if(G(0)!=2)throw new InvalidOperationException("Map681 ALLMAP mode differs");
   capture(phase==3?"map681-ready":"map681-entry");Events.Add("Map Mode interactive ALLMAP entry PASS days="+G(0x3697));
   if(phase==3){Completed=true;stage(Sys4InputSnapshot.AvailableIdle);trace.Detach();return;}
   //ALLMAP319C subtracts three control rows; inverse row is written by
   //377C at L4DE[region]. Native hit test1F54 owns the same rectangle table.
   var row=L(0x4DE+1);var entry=3+row;
   if(row<0||row>=G(0x13E871)||G(0x13E80D+(uint)row)!=1)throw new InvalidOperationException("Map681 authored Town region inverse row absent");
   point=CanonicalWorkshop674.Point(L,entry,0xD,0x11,0x1A1,0x205,0x27F);
   click=new RouteTableClick("Map681 Town region",point,entry,1,stage);click.Step(vm,trace,passes);Events.Add("Map Mode Town region click row="+row+" entry="+entry);phase=2;
  }
 }
 public void Dispose(){arenaExchange?.Dispose();if(!Completed)trace.Detach();}
}
}
