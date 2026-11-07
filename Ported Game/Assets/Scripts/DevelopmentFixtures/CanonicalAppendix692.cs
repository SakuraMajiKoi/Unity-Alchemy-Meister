#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Isolated canonical input tour. Values are selected from native choice tables;
// no VM variables, choice results, protected text or media are injected/exported.
internal sealed class CanonicalAppendix692
{
 private readonly Sys4CanonicalBootstrapClient client;private readonly Action<Sys4InputSnapshot> input;private readonly Action<string> log;private readonly CanonicalRoom689 entry;
 private readonly CanonicalMessageInput586 messages;private readonly CanonicalDevelopmentReveal651 reveal;private readonly Sys4NativeDeviceInput device;
 private int stage,lastStage=-1,passes,visit,choice,x,y,callback,selected,resultsBefore;
 // First visit explicit top Cancel. Second repeats1, takes2, explicit nested Cancel.
 // Third takes2 and cancels via RMB. Extra initial1 choices follow the legacy oracle.
 private static readonly int[][] Routes={new[]{0},new[]{1,1,1,1,2,0},new[]{1,1,2}};
 internal bool Completed{get;private set;}internal readonly List<string> Events=new();
 private Sys4Vm Vm=>client.Prepared.Core.Vm;
 internal CanonicalAppendix692(Sys4CanonicalBootstrapClient client,Action<Sys4InputSnapshot> send,Sys4NativeDeviceInput device,Action<string> log)
 {this.client=client;input=send;this.device=device;this.log=log;entry=new CanonicalRoom689(client,send,false,log);messages=new CanonicalMessageInput586(down=>device.QueueMouseMessage(0,down));reveal=new CanonicalDevelopmentReveal651(down=>device.QueueMouseMessage(0,down));Require(!Vm.GlobalIntegerWriteProbeIndex.HasValue,"probe owner available");Vm.GlobalIntegerWriteProbeIndex=0x136F86;}
 private void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Appendix692 visit="+visit+" choice="+choice+" stage="+stage+": "+why);}
 private int L(uint n)=>Vm.TryGetLocalInteger(n,out var v)?v:0; // native unwritten integer cells are zero
 private int G(uint n)=>Vm.TryGetGlobalInteger(n,out var v)?v:0;
 private void Send(bool left=false,bool right=false){callback=Vm.TimerState.CallbackDispatchCount;input(new Sys4InputSnapshot(true,left,right,false,x,y));}
 private int ResultCount=>Vm.GlobalIntegerWriteProbeValues.Count(v=>v>=0);
 internal void Observe(Sys4VmTrace trace)
 {
  if(Completed)return;
  if(!entry.Completed){entry.Observe(trace);if(!entry.Completed)return;Events.AddRange(entry.Events);}
  Require(trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal VM");
  if(Vm.NativeHostCallbackActive||Sys4CanonicalMovieStack.IsBlockedHostPass(trace)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace)||CanonicalRoutePass570.IsEmptyShortSleepPoll(trace))return;
  if(stage!=lastStage){lastStage=stage;passes=0;log("APPENDIX692_STAGE visit="+visit+" choice="+choice+" stage="+stage+" script="+trace.ActiveScriptId+" at="+trace.StopByteOffset.ToString("X"));}
  Require(++passes<=10000,"bounded stage exceeded script="+trace.ActiveScriptId+" at="+trace.StopByteOffset.ToString("X")+" resultWrites="+string.Join(",",Vm.GlobalIntegerWriteProbeValues));
  bool Idle(string name,int at)=>trace.ActiveScriptName==name&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,at);
  var guard=client.Prepared.Appendix691??throw new InvalidOperationException("Appendix692 guard missing");
  if(AppendixPresentationPolicy.IsActive(Vm))
  {
   Require(guard.Guarded&&guard.HasBackgroundProvenance&&guard.BlackCaptures==0,"guard/provenance retained");
   Require(Vm.AudioState.SuppressVoicePresentationRequests,"origin voice suppression retained");
   if(Vm.NativeAdvText is Sys4NativeAdvText adv)reveal.Observe(trace.StopLabel,trace.StopOpcode,adv.TimedShowCount,adv.Native59394,Vm.NativeHostFlagsA5198,device.MouseBinding(0));messages.Observe(trace);
  }
  if(stage==0)
  {
   if(!Idle("ROOM.BIN",0x67C))return;
   const uint index=3;x=L(0xB+index)+(L(0x5B+4*index)+L(0x5C+4*index))/2;y=L(0x33+index)+(L(0x5D+4*index)+L(0x5E+4*index))/2;Send();stage=1;return;
  }
  if(stage is 1 or 2)
  {
   if(!Idle("ROOM.BIN",0x67C)||Vm.TimerState.CallbackDispatchCount<=callback)return;
   Require(L(0x105)==3,"authored Room hover3");
   if(stage==1){Send(left:true);stage=2;return;}
   Require((L(6)&1)!=0,"native Room press latch");Send();stage=3;return;
  }
  if(stage==3)
  {
   if(!Idle("BUNKI.BIN",0xCC8)||(L(0xB)&4)==0)return;
   Require(guard.Entries==visit+1&&guard.Captures>0&&client.Prepared.Host.SuppressedPhysicalRecords691>0,"canonical guarded publication");
   if(choice==Routes[visit].Length){Require(visit==2,"only last visit RMB");Send(right:true);stage=9;return;}
   int target=Routes[visit][choice],count=G(0x136F85);Require(count>0&&count<=20,"bounded authored choice count");
   selected=-1;for(int i=0;i<count;i++)if(G(0x136F87+(uint)i)==target){selected=i;break;}
   Require(selected>=0,"requested opaque result exists target="+target+" count="+count);
   if(target==0)Require(selected==count-1,"Cancel is final authored entry");
   uint row=(uint)selected;
   x=L(0x11+row)+(L(0x39+4*row)+L(0x3A+4*row))/2+L(0);
   y=L(0x25+row)+(L(0x3B+4*row)+L(0x3C+4*row))/2+L(1);
   resultsBefore=ResultCount;Send();stage=6;return;
  }
  if(stage==6)
  {
   if(!Idle("BUNKI.BIN",0xCC8)||Vm.TimerState.CallbackDispatchCount<=callback)return;
   if(Vm.LastRectangleHitX!=x-L(0)||Vm.LastRectangleHitY!=y-L(1))return;
   Require(Vm.LastRectangleHitResult==selected,"authored hit table matches opaque row");Send(left:true);stage=7;return;
  }
  if(stage==7){if(!Idle("BUNKI.BIN",0xCC8)||(L(4)&1)==0)return;Send();stage=8;return;}
  if(stage==8)
  {
   if(ResultCount<=resultsBefore)return;
   int actual=Vm.GlobalIntegerWriteProbeValues.Last(v=>v>=0),expected=Routes[visit][choice];Require(actual==expected,"native result differs expected="+expected+" actual="+actual);
   Events.Add("Appendix692 visit="+visit+" selection="+choice+" native result="+actual+" PASS");choice++;stage=actual==0?5:3;return;
  }
  if(stage==9){if(!Idle("BUNKI.BIN",0xCC8)||(L(4)&2)==0)return;Send();stage=5;return;}
  if(stage==5)
  {
   if(!Idle("ROOM.BIN",0x67C))return;
   Require(!guard.Guarded&&guard.Returns==visit+1&&!AppendixPresentationPolicy.IsActive(Vm)&&!Vm.AudioState.SuppressVoicePresentationRequests,"clean Room return releases origin");
   Events.Add("Appendix692 clean ROOM return visit="+visit+" PASS");
   visit++;choice=0;stage=0;
   if(visit==Routes.Length){Events.Add("Appendix692 opaque outcomes/repeat/top and nested Cancel/RMB PASS; numeric writes="+string.Join(",",Vm.GlobalIntegerWriteProbeValues));Vm.GlobalIntegerWriteProbeIndex=null;Send();Completed=true;}
  }
 }
}
}
