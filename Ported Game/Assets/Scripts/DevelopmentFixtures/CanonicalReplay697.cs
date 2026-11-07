#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Canonical authored input only. Safe shell composed/checked in memory; never
// save/view collection pixels, extract words, sync audio or select an entry.
internal sealed class CanonicalReplay697
{
 private readonly Sys4CanonicalBootstrapClient client;private readonly Action<Sys4InputSnapshot> input;private readonly CanonicalRoom689 entry;private readonly Action<string> log;private readonly Func<int> publications;
 private readonly Sys4NativeDeviceInput device;private int navigation,navSample,initialPage,pageCount,initialCategory,categoryCount,visited;
 private int stage,last=-1,passes,x,y,callback,publicationBefore,neutralCallback=-1;internal bool Completed{get;private set;}internal readonly List<string> Events=new();
 internal CanonicalReplay697(Sys4CanonicalBootstrapClient client,Action<Sys4InputSnapshot> input,Func<int> publications,Sys4NativeDeviceInput device,Action<string> log){this.device=device;this.client=client;this.input=input;this.publications=publications;this.log=log;entry=new CanonicalRoom689(client,input,false,log);}
 private Sys4Vm Vm=>client.Prepared.Core.Vm;
 private int L(uint n)=>Vm.TryGetLocalInteger(n,out var v)?v:0;
 private void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Replay697 stage="+stage+": "+why);}
 private void Send(bool left=false,bool right=false,int action=-1,int wheel=0)
 {
  callback=Vm.TimerState.CallbackDispatchCount;int key=-1;for(int k=0;k<256;k++)if(action>=0&&device.VirtualKeyBinding(k)==action){key=k;break;}
  Require(action<0||key>=0,"native action has authored virtual-key binding");device.CaptureVirtualKeyLevels(k=>k==key);if(key>=0)device.QueueKeyDown(key,false);
  input(new Sys4InputSnapshot(true,left,right,false,x,y,wheelDelta:wheel));
 }
 private bool Navigate()
 {
  var raw=client.Prepared.Replay696!.RawMouseSamples;
  if(navigation==0){initialPage=L(0x152);pageCount=L(0x154);initialCategory=L(0x552);categoryCount=L(0x551);Require(pageCount>1&&categoryCount>1,"catalog admits page/category wrap");Send(action:3);navigation=1;return false;}
  if(navigation==1){if(L(0x152)==initialPage)return false;Require(L(0x152)==(initialPage+pageCount-1)%pageCount,"authored previous-page wrap");Send();navSample=raw;navigation=2;return false;}
  if(navigation==2){if(raw<=navSample||client.Game.CanonicalWorkPending)return false;Send(action:1);navigation=3;return false;}
  if(navigation==3){if(L(0x152)!=initialPage)return false;Events.Add("Replay697 Left/Right page wrap PASS count="+pageCount);Send();navSample=raw;navigation=4;return false;}
  if(navigation==4){if(raw<=navSample||client.Game.CanonicalWorkPending)return false;Send(wheel:1);navigation=5;return false;}
  if(navigation==6)
  {
   int expected=(initialCategory+categoryCount-((visited+1)%categoryCount))%categoryCount;
   if(L(0x552)!=expected||client.Game.CanonicalWorkPending||raw<=navSample)return false;
   Require(L(0x152)==0&&L(0x154)>0,"category rebuild resets to valid first page");
   Require(Vm.AudioState.SuppressVoicePresentationRequests&&client.Prepared.Replay696!.Guarded,"retained category origin/voice");
   Events.Add("Replay697 category index="+L(0x552)+" pages="+L(0x154)+" rebuilt under retained guard");visited++;
   if(visited<categoryCount){Send();navSample=raw;navigation=4;return false;}
   Events.Add("Replay697 all-category backward cycle PASS count="+categoryCount);Send();navSample=raw;navigation=7;return false;
  }
  if(navigation==7){if(raw<=navSample||client.Game.CanonicalWorkPending)return false;Send(wheel:-1);navigation=8;return false;}
  if(navigation==9){if(L(0x552)!=(initialCategory+1)%categoryCount||client.Game.CanonicalWorkPending||raw<=navSample)return false;Send();navSample=raw;navigation=10;return false;}
  if(navigation==10){if(raw<=navSample||client.Game.CanonicalWorkPending)return false;Send(wheel:1);navigation=11;return false;}
  if(navigation==12){if(L(0x552)!=initialCategory||client.Game.CanonicalWorkPending||raw<=navSample)return false;Events.Add("Replay697 wheel both directions and initial category restored PASS");Send();return true;}
  return false;
 }
 internal void Observe(Sys4VmTrace t)
 {
  if(Completed)return;if(!entry.Completed){entry.Observe(t);if(!entry.Completed)return;Events.AddRange(entry.Events);}
  if(stage==10&&(navigation==5||navigation==8||navigation==11)){Send();navigation++;return;}
  Require(t.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal");
  if(Vm.NativeHostCallbackActive||Sys4CanonicalMovieStack.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
  if(stage!=last){last=stage;passes=0;log("REPLAY697_STAGE stage="+stage+" script="+t.ActiveScriptId+" at="+t.StopByteOffset.ToString("X"));}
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
    Require(pixels[at]==0&&pixels[at+1]==0&&pixels[at+2]==0&&pixels[at+3]==255,"optional presentation opaque black");Events.Add("Replay697 optional presentation black center PASS");
   }
   Events.Add("Replay697 initial shell all8 opaque black centers PASS; numeric metadata only, no frame export");
   var first=client.Prepared.Core.Registry.RequireExisting(CollectionShellPresentationPolicy.EntryLayerBase);
   x=(int)BitConverter.Int32BitsToSingle(unchecked((int)first.Word(0x24)))+(unchecked((int)first.Word(0x10))-unchecked((int)first.Word(8)))/2;
   y=(int)BitConverter.Int32BitsToSingle(unchecked((int)first.Word(0x28)))+(unchecked((int)first.Word(0x14))-unchecked((int)first.Word(12)))/2;
   Send();neutralCallback=guard.RawMouseSamples;stage=10;return;
  }
  if(stage==10){if(!Idle("HMODE.BIN",0x75C)||guard.RawMouseSamples<=neutralCallback||client.Game.CanonicalWorkPending)return;if(!Navigate())return;Send(right:true);stage=4;return;}
  if(stage==4){if(!Idle("ROOM.BIN",0x67C)&&(!Idle("HMODE.BIN",0x75C)||(L(5)&2)==0))return;Send();stage=5;return;}
  if(stage==5)
  {
   if(!Idle("ROOM.BIN",0x67C))return;Require(!guard.Guarded&&guard.Returns==1&&!Vm.AudioState.SuppressVoicePresentationRequests,"clean Room return releases origin/voice");
   Events.Add("Replay697 authored right cancel clean ROOM return PASS");Completed=true;
  }
 }
}
}
