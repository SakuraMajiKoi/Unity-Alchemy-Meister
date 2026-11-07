#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Input-only TITLE2 -> ROOM; optional Music selection/cancel -> ROOM4 -> TITLE.
// No ROOM/collection/scenario framebuffer, text or voice export.
internal sealed class CanonicalRoom689
{
 private readonly Sys4CanonicalBootstrapClient client;private readonly Action<Sys4InputSnapshot> input;private readonly bool music;private readonly Action<string> log;
 private int stage,callback,x,y,lastLogged=-1;
 internal readonly List<string> Events=new();
 internal bool Completed{get;private set;}
 internal bool AwaitingReturnReset{get;private set;}
 internal void CompleteTitleReset(){Require(AwaitingReturnReset,"expected authored Return reset");Events.Add("ROOM Return engine reset reached fresh TITLE; Music tour PASS");Completed=true;}
 internal string DiagnosticStage=>stage.ToString();
 internal CanonicalRoom689(Sys4CanonicalBootstrapClient c,Action<Sys4InputSnapshot> send,bool tour,Action<string> logged){client=c;input=send;music=tour;log=logged;}
 private void Require(bool value,string why){if(!value)throw new InvalidOperationException("Room689 stage"+stage+": "+why);}
 private Sys4Vm Vm=>client.Prepared.Core.Vm;
 private int L(uint n)=>Vm.TryGetLocalInteger(n,out var v)?v:throw new InvalidOperationException("Room689 local missing "+n.ToString("X"));
 private void Send(bool left=false,bool right=false){callback=Vm.TimerState.CallbackDispatchCount;input(new Sys4InputSnapshot(true,left,right,false,x,y));}
 private void Center(uint xs,uint ys,uint rect,int index){var k=(uint)index;x=L(xs+k)+(L(rect+4*k)+L(rect+4*k+1))/2;y=L(ys+k)+(L(rect+4*k+2)+L(rect+4*k+3))/2;}
 internal void Observe(Sys4VmTrace trace)
 {
  if(Completed)return;
  if(stage==14&&trace.StopOpcode==9&&trace.ActiveScriptId==17739&&trace.StopByteOffset==0x1A28&&trace.StopLabel=="native-engine-reset")
  {AwaitingReturnReset=true;Events.Add("ROOM Return requested authored9 at1A28");return;}
  if(stage!=lastLogged){lastLogged=stage;var vm=Vm;vm.TryGetLocalInteger(0x144,out var selected);vm.TryGetLocalInteger(0x14F,out var playing);vm.TryGetLocalInteger(0x141,out var latch);vm.TryGetGlobalInteger(0x136F53,out var track);log("ROOM689_STAGE stage="+stage+" script="+trace.ActiveScriptId+" at="+trace.StopByteOffset.ToString("X")+" selected144="+selected+" playing14F="+playing+" latch141="+latch+" track0="+track+" callbackActive="+vm.NativeHostCallbackActive);}
  Require(trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal VM");
  if(Vm.NativeHostCallbackActive||Sys4CanonicalMovieStack.IsBlockedHostPass(trace)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace)||CanonicalRoutePass570.IsEmptyShortSleepPoll(trace))return;
  bool Idle(string name,int at)=>trace.ActiveScriptName==name&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,at);
  bool NewCallback()=>Vm.TimerState.CallbackDispatchCount>callback;
  if(stage<3)
  {
   if(!Idle("TITLE.BIN",1052))return;
   if(stage==0){Center(0,6,0xC,2);Send();stage=1;return;}
   if(!NewCallback())return;Require(L(0x31)==2,"TITLE hover selection2");
   if(stage==1){Send(left:true);stage=2;return;}
   Require((L(0x35)&1)==1,"TITLE native press latch");Send();Events.Add("TITLE selection2 native release");stage=3;return;
  }
  if(stage==3)
  {
   if(!Idle("ROOM.BIN",0x67C))return;
   Require(L(0xFB)==5,"ROOM five authored buttons");Events.Add("ROOM overview idle; five authored controls");
   if(!music){Completed=true;return;}
   Center(0xB,0x33,0x5B,2);Send();stage=4;return;
  }
  if(stage is 4 or 5)
  {
   if(!Idle("ROOM.BIN",0x67C)||!NewCallback())return;Require(L(0x105)==2,"ROOM Music hover");
   if(stage==4){Send(left:true);stage=5;return;}
   Require((L(6)&1)==1,"ROOM native press latch");Send();stage=6;return;
  }
  if(stage==6)
  {
   if(!Idle("MMODE.BIN",0x1120))return;
   Require(Vm.TryGetGlobalInteger(0x136F52,out var count)&&count>0,"Music compact catalog populated");
   Require(Vm.TryGetGlobalInteger(0x136F53,out var firstTrack)&&firstTrack>0,"Music compact first track is authored nonzero");
   Events.Add("MMODE compact count="+count);Center(0xB,0x3D,0x6F,0);Send();stage=7;return;
  }
  if(stage is 7 or 8)
  {
   if(!Idle("MMODE.BIN",0x1120)||!NewCallback())return;Require(L(0x142)==0,"Music first-row hover");
   if(stage==7){Send(left:true);stage=8;return;}
   //0x108 samples buttons before callback0x1450 sets the authored bit. Wait
   //for that bit and complete callback, rather than releasing on the sample.
   if((L(0x141)&1)==0)return;
   Require((L(6)&1)==1,"Music held mouse after authored press latch");Send();stage=9;return;
  }
  if(stage==9)
  {
   if(!Idle("MMODE.BIN",0x1120)||L(0x14F)!=0)return;
   Require(Vm.TryGetGlobalInteger(0x136F53,out var track),"Music compact first track");Events.Add("MMODE authored selected row0 track="+track);
   Send(right:true);stage=10;return;
  }
  if(stage==10){if(!Idle("MMODE.BIN",0x1120)||!NewCallback())return;Send();stage=11;return;}
  if(stage==11){if(!Idle("ROOM.BIN",0x67C))return;Events.Add("MMODE right cancel returned ROOM");Center(0xB,0x33,0x5B,4);Send();stage=12;return;}
  if(stage is 12 or 13)
  {
   if(!Idle("ROOM.BIN",0x67C)||!NewCallback())return;Require(L(0x105)==4,"ROOM Return hover");
   if(stage==12){Send(left:true);stage=13;return;}Require((L(6)&1)==1,"ROOM Return press latch");Send();stage=14;return;
  }
  if(stage==14&&Idle("TITLE.BIN",1052)){Events.Add("ROOM Return reached TITLE; Music tour PASS");Completed=true;}
 }
}
}
