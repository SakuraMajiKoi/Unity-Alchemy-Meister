#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
//Only authored input: TITLE2 -> ROOM3 -> opaque BUNKI wait -> RMB -> ROOM.
//No Appendix capture, text extraction, choices or audio synchronization.
internal sealed class CanonicalAppendix691
{
 private readonly Sys4CanonicalBootstrapClient client;private readonly Action<Sys4InputSnapshot> input;private readonly CanonicalRoom689 entry;
 private int stage,callback,x,y,lastStage=-1,stagePasses;private readonly Action<string> log;internal bool Completed{get;private set;}internal readonly List<string> Events=new();
 internal CanonicalAppendix691(Sys4CanonicalBootstrapClient client,Action<Sys4InputSnapshot> send,Action<string> log){this.client=client;input=send;this.log=log;entry=new CanonicalRoom689(client,send,false,log);}
 private Sys4Vm Vm=>client.Prepared.Core.Vm;
 private void Require(bool yes,string why){if(!yes)throw new InvalidOperationException("Appendix691 stage"+stage+": "+why);}
 private int L(uint n)=>Vm.TryGetLocalInteger(n,out var v)?v:throw new InvalidOperationException("Appendix691 missing local "+n.ToString("X"));
 private void Send(bool left=false,bool right=false){callback=Vm.TimerState.CallbackDispatchCount;input(new Sys4InputSnapshot(true,left,right,false,x,y));}
 internal void Observe(Sys4VmTrace trace)
 {
  if(Completed)return;
  if(!entry.Completed){entry.Observe(trace);if(!entry.Completed)return;Events.AddRange(entry.Events);}
  Require(trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal VM");
  if(Vm.NativeHostCallbackActive||Sys4CanonicalMovieStack.IsBlockedHostPass(trace)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace)||CanonicalRoutePass570.IsEmptyShortSleepPoll(trace))return;
  if(stage!=lastStage){lastStage=stage;stagePasses=0;log("APPENDIX691_STAGE stage="+stage+" script="+trace.ActiveScriptId+" at="+trace.StopByteOffset.ToString("X")+" callbacks="+Vm.TimerState.CallbackDispatchCount);}
  Require(++stagePasses<=10000,"bounded input stage exceeded script="+trace.ActiveScriptId+" at="+trace.StopByteOffset.ToString("X")+" callbacks="+Vm.TimerState.CallbackDispatchCount+" mouse4="+(Vm.TryGetLocalInteger(4,out var raw)?raw:-1));
  bool Idle(string name,int at)=>trace.ActiveScriptName==name&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,at);
  var guard=client.Prepared.Appendix691??throw new InvalidOperationException("Appendix691 guard not attached");
  if(stage==0)
  {
   if(!Idle("ROOM.BIN",0x67C))return;
   const uint index=3;x=L(0xB+index)+(L(0x5B+4*index)+L(0x5C+4*index))/2;y=L(0x33+index)+(L(0x5D+4*index)+L(0x5E+4*index))/2;
   Send();stage=1;return;
  }
  if(stage is 1 or 2)
  {
   if(!Idle("ROOM.BIN",0x67C)||Vm.TimerState.CallbackDispatchCount<=callback)return;
   Require(L(0x105)==3,"authored Appendix hover3");
   if(stage==1){Send(left:true);stage=2;return;}
   Require((L(6)&1)==1,"ROOM native press latch");Send();stage=3;return;
  }
  if(stage==3)
  {
   if(!Idle("BUNKI.BIN",0xCC8))return;
   //BUNKI11FC..1250 arms bit2 of L0B only after sampling neither button.
   //A right gesture sent at the very first wait can precede that sample;
   //DDC..E14 deliberately ignores cancellation until the neutral arm exists.
   if((L(0xB)&4)==0)return;
   Require(AppendixPresentationPolicy.IsActive(Vm)&&guard.Guarded&&guard.Entries==1,"origin guard retained in BUNKI child");
   Require(Vm.AudioState.SuppressVoicePresentationRequests,"origin voice suppression active");
   Require(guard.HasBackgroundProvenance&&guard.Captures>0&&guard.BlackCaptures==0,"known-background publication only provenance="+guard.HasBackgroundProvenance+" captures="+guard.Captures+" black="+guard.BlackCaptures);
   Require(client.Prepared.Host.SuppressedPhysicalRecords691>0,"unclassified native record submissions excluded");
   Events.Add("Appendix first BUNKI wait; background-only capture, record exclusion and voice-origin guard PASS");
   Send(right:true);stage=4;return;
  }
  //Matched BUNKI:108@D2C samples raw mouse into L4 in its16ms callback.
  //Wait for the script's actual held-right sample before releasing, rather
  //than a host callback counter that need not describe that input sample.
  if(stage==4){if(!Idle("BUNKI.BIN",0xCC8)||(L(4)&2)==0)return;Send();stage=5;return;}
  if(stage==5)
  {
   if(!Idle("ROOM.BIN",0x67C))return;
   Require(!guard.Guarded&&guard.Returns==1&&!AppendixPresentationPolicy.IsActive(Vm),"clean ROOM return releases retained guard");
   Require(!Vm.AudioState.SuppressVoicePresentationRequests,"voice origin cleared after return");
   Events.Add("Appendix authored RMB returned ROOM; guard release after clean idle PASS");Completed=true;
  }
 }
}
}
