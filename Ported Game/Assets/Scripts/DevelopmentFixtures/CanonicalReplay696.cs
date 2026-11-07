#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Canonical authored input only. Safe shell composed/checked in memory; never
// save/view collection pixels, extract words, sync audio or select an entry.
internal sealed class CanonicalReplay696
{
 private readonly Sys4CanonicalBootstrapClient client;private readonly Action<Sys4InputSnapshot> input;private readonly CanonicalRoom689 entry;private readonly Action<string> log;private readonly Func<int> publications;
 private int stage,last=-1,passes,x,y,callback,publicationBefore,neutralCallback=-1;internal bool Completed{get;private set;}internal readonly List<string> Events=new();
 internal CanonicalReplay696(Sys4CanonicalBootstrapClient client,Action<Sys4InputSnapshot> input,Func<int> publications,Action<string> log){this.client=client;this.input=input;this.publications=publications;this.log=log;entry=new CanonicalRoom689(client,input,false,log);}
 private Sys4Vm Vm=>client.Prepared.Core.Vm;
 private int L(uint n)=>Vm.TryGetLocalInteger(n,out var v)?v:0;
 private void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Replay696 stage="+stage+": "+why);}
 private void Send(bool left=false,bool right=false){callback=Vm.TimerState.CallbackDispatchCount;input(new Sys4InputSnapshot(true,left,right,false,x,y));}
 internal void Observe(Sys4VmTrace t)
 {
  if(Completed)return;if(!entry.Completed){entry.Observe(t);if(!entry.Completed)return;Events.AddRange(entry.Events);}
  Require(t.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal");
  if(Vm.NativeHostCallbackActive||Sys4CanonicalMovieStack.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
  if(stage!=last){last=stage;passes=0;log("REPLAY696_STAGE stage="+stage+" script="+t.ActiveScriptId+" at="+t.StopByteOffset.ToString("X"));}
  Require(++passes<=10000,"bounded input wait exceeded script="+t.ActiveScriptId+" at="+t.StopByteOffset.ToString("X"));
  bool Idle(string name,int at)=>t.ActiveScriptName==name&&CanonicalRoutePass570.IsAuthoredShortSleep(t,at);
  var guard=client.Prepared.Replay696??throw new InvalidOperationException("Replay guard absent");
  if(stage==0){if(!Idle("ROOM.BIN",0x67C))return;x=L(0xC)+(L(0x5F)+L(0x60))/2;y=L(0x34)+(L(0x61)+L(0x62))/2;Send();stage=1;return;}
  if(stage is 1 or 2)
  {
   if(!Idle("ROOM.BIN",0x67C)||Vm.TimerState.CallbackDispatchCount<=callback)return;Require(L(0x105)==1,"authored Replay hover1");
   if(stage==1){Send(left:true);stage=2;return;}Require((L(6)&1)!=0,"native Room press latch");publicationBefore=publications();Send();stage=3;return;
  }
  if(stage==3)
  {
   if(!Idle("HMODE.BIN",0x75C))return;
   if(neutralCallback<0){neutralCallback=guard.RawMouseSamples;return;}
   if(guard.RawMouseSamples<=neutralCallback||publications()<=publicationBefore+2||client.Game.CanonicalWorkPending)return;
   Require(guard.Guarded&&guard.Entries==1&&guard.QuarantinedResolves>0&&guard.HeaderBytes>0,"retained origin and metadata-backed black leases");
   Require(Vm.AudioState.SuppressVoicePresentationRequests&&client.Prepared.Host.BlackenedRecords693>0,"voice suppression and black physical draws");
   // Proven pre-decode exclusion guarantees this memory-only framebuffer has
   // safe chrome plus opaque black destinations. Inspect numeric centers only.
   var pixels=new byte[1024*576*4];client.Prepared.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,pixels);var checkedCenters=0;
   for(int id=CollectionShellPresentationPolicy.EntryLayerBase;id<CollectionShellPresentationPolicy.EntryLayerBase+CollectionShellPresentationPolicy.ReplayEntryLayerCount;id++)
   {
    if(client.Prepared.Core.Registry.QueryActiveSource(id)<0)continue;
    var record=client.Prepared.Core.Registry.RequireExisting(id);float F(int at)=>BitConverter.Int32BitsToSingle(unchecked((int)record.Word(at)));
    var cx=(int)F(0x24)+(unchecked((int)record.Word(0x10))-unchecked((int)record.Word(8)))/2;
    var cy=(int)F(0x28)+(unchecked((int)record.Word(0x14))-unchecked((int)record.Word(12)))/2;
    Require(cx>=0&&cx<1024&&cy>=0&&cy<576,"authored black rectangle center in viewport");var p=(cy*1024+cx)*4;
    Require(pixels[p]==0&&pixels[p+1]==0&&pixels[p+2]==0&&pixels[p+3]==255,"protected destination center opaque black id="+id+" at="+cx+","+cy+" rgba="+pixels[p]+","+pixels[p+1]+","+pixels[p+2]+","+pixels[p+3]);checkedCenters++;
   }
   Require(checkedCenters==CollectionShellPresentationPolicy.ReplayEntryLayerCount,"all8 protected entries checked");
   if(client.Prepared.Core.Registry.QueryActiveSource(2000)>=0)
   {
    var r=client.Prepared.Core.Registry.RequireExisting(2000);int left=(int)BitConverter.Int32BitsToSingle(unchecked((int)r.Word(0x24))),top=(int)BitConverter.Int32BitsToSingle(unchecked((int)r.Word(0x28)));
    int right=left+unchecked((int)r.Word(0x10))-unchecked((int)r.Word(8)),bottom=top+unchecked((int)r.Word(0x14))-unchecked((int)r.Word(12));
    int px=(Math.Max(0,left)+Math.Min(1024,right))/2,py=(Math.Max(0,top)+Math.Min(576,bottom))/2;Require(px>=0&&px<1024&&py>=0&&py<576,"optional presentation center visible");var at=(py*1024+px)*4;
    Require(pixels[at]==0&&pixels[at+1]==0&&pixels[at+2]==0&&pixels[at+3]==255,"optional presentation opaque black");Events.Add("Replay696 optional presentation black center PASS");
   }
   Events.Add("Replay696 initial shell all8 opaque black centers PASS; numeric metadata only, no frame export");Send(right:true);stage=4;return;
  }
  if(stage==4){if(!Idle("ROOM.BIN",0x67C)&&(!Idle("HMODE.BIN",0x75C)||(L(5)&2)==0))return;Send();stage=5;return;}
  if(stage==5)
  {
   if(!Idle("ROOM.BIN",0x67C))return;Require(!guard.Guarded&&guard.Returns==1&&!Vm.AudioState.SuppressVoicePresentationRequests,"clean Room return releases origin/voice");
   Events.Add("Replay696 authored right cancel clean ROOM return PASS");Completed=true;
  }
 }
}
}
