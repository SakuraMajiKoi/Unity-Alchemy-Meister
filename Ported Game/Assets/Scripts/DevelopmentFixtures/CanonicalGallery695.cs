#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Canonical authored input only. Safe shell composed/checked in memory; never
// save/view collection pixels, extract words or synchronize voices.
internal sealed class CanonicalGallery695
{
 private readonly Sys4CanonicalBootstrapClient client;private readonly Action<Sys4InputSnapshot> input;private readonly CanonicalRoom689 entry;private readonly Action<string> log;private readonly Func<int> publications;private readonly Sys4NativeDeviceInput device;
 private readonly CanonicalGalleryClothing704? clothing704;
 private int navigation,initialPage,pageCount,initialCategory,categoryCount,navSample,panIndex,panBefore,panExpected,panCallback;private bool panReleased;
 private static readonly int[] PanActions={0,2,3,1};private int panWrites,panWritesBefore;private readonly Action<Sys4Script,Sys4Instruction> panObserver;private readonly bool originalKernel;
 private int firstResource,firstRow,fullPublication,fullSamples;private int stage,last=-1,passes,x,y,callback,publicationBefore,neutralCallback=-1;internal bool Completed{get;private set;}internal readonly List<string> Events=new();
 internal CanonicalGallery695(Sys4CanonicalBootstrapClient client,Action<Sys4InputSnapshot> input,Func<int> publications,Sys4NativeDeviceInput device,Action<string> log,bool clothingBatch704=false){this.client=client;this.input=input;this.publications=publications;this.device=device;this.log=log;if(clothingBatch704)clothing704=new CanonicalGalleryClothing704(client,input,publications,message=>{Events.Add(message);log(message);});entry=new CanonicalRoom689(client,input,false,log);panObserver=ObserveGalleryInstruction;originalKernel=Vm.UseNativeIntegerKernel;Vm.ManagedInstruction+=panObserver;}
 private void ObserveGalleryInstruction(Sys4Script script,Sys4Instruction i)
 {
  if(!ReferenceEquals(script,client.Prepared.Closure[17716].Script))return;
  if((i.Opcode==0x50||i.Opcode==0x51)&&i.ArgumentCount==3&&i.Argument(0).Type==9&&(i.Argument(0).RawValue==0x285||i.Argument(0).RawValue==0x286)&&i.Argument(2).Type==0&&i.Argument(2).RawValue==4)panWrites++;
  if(i.Opcode==0x1F9&&stage==10)
  {
   var cell=unchecked(0x103E7Eu+(uint)L(0x27C)*100+(uint)L(0x27D));Vm.TryGetGlobalInteger(cell,out var thumb);
   log("GALLERY695_LOAD at="+i.ByteOffset.ToString("X")+" navigation="+navigation+" category="+L(0x27C)+" position="+L(0x27D)+" thumbnailCell="+cell+" thumbnail="+thumb+" page="+L(0x27F)+" selection="+L(0x270));
  }
 }
 private Sys4Vm Vm=>client.Prepared.Core.Vm;
 private int L(uint n)=>Vm.TryGetLocalInteger(n,out var v)?v:0;
 private void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Gallery695 stage="+stage+": "+why);}
 private void Send(bool left=false,bool right=false,int action=-1,int wheel=0)
 {
  callback=Vm.TimerState.CallbackDispatchCount;
  int key=-1;for(int k=0;k<256;k++)if(action>=0&&device.VirtualKeyBinding(k)==action){key=k;break;}
  Require(action<0||key>=0,"authored native action has a bound virtual key");
  device.CaptureVirtualKeyLevels(k=>k==key);if(key>=0)device.QueueKeyDown(key,false);
  input(new Sys4InputSnapshot(true,left,right,false,x,y,wheelDelta:wheel));
 }
 private bool NavigateShell()
 {
  var raw=client.Prepared.Gallery693!.RawMouseSamples;
  if(navigation==0){initialPage=L(0x27F);pageCount=L(0x281);initialCategory=L(0x30FDB);categoryCount=L(0x30FDA);Require(pageCount>1&&categoryCount>1,"actual catalog supports page/category wrap");Send(action:3);navigation=1;return false;}
  if(navigation==1){if(L(0x27F)==initialPage)return false;Require(L(0x27F)==(initialPage+pageCount-1)%pageCount&&L(0x270)==3,"Left native previous page/column3");Send();navSample=raw;navigation=2;return false;}
  if(navigation==2){if(raw<=navSample||client.Game.CanonicalWorkPending)return false;Send(action:1);navigation=3;return false;}
  if(navigation==3){if(L(0x27F)!=initialPage)return false;Require(L(0x270)==0,"Right restores first page/column0");Events.Add("Gallery695 page Left/Right wrap PASS count="+pageCount);Send();navSample=raw;navigation=4;return false;}
  if(navigation==4){if(raw<=navSample||client.Game.CanonicalWorkPending)return false;Send(wheel:1);navigation=5;return false;}
  if(navigation==5){Send();navigation=6;return false;}
  if(navigation==6){if(L(0x30FDB)==initialCategory||client.Game.CanonicalWorkPending)return false;Require(L(0x30FDB)==(initialCategory+categoryCount-1)%categoryCount,"wheel previous-category wrap");CheckPresentation();navSample=raw;navigation=7;return false;}
  if(navigation==7){if(raw<=navSample||client.Game.CanonicalWorkPending)return false;Send(wheel:-1);navigation=8;return false;}
  if(navigation==8){Send();navigation=9;return false;}
  if(navigation==9){if(L(0x30FDB)!=initialCategory||client.Game.CanonicalWorkPending)return false;Events.Add("Gallery695 wheel category backward/forward PASS count="+categoryCount);Send();navSample=raw;navigation=10;return false;}
  return raw>navSample&&L(0x270)==0&&!client.Game.CanonicalWorkPending;
 }
 private void CheckPresentation()
 {
  Require(client.Prepared.Core.Registry.QueryActiveSource(2000)>=0,"native optional presentation record2000 active");
  Require(Vm.TryGetGlobalInteger(0xFD41B,out var source)&&source==50332358,"pinned category16 optional source");
  Require(client.Prepared.Cold!.Images!.ExcludedPixelSource693?.Invoke(source)==true,"optional source excluded before pixel decode");
  var record=client.Prepared.Core.Registry.RequireExisting(2000);
  int left=(int)BitConverter.Int32BitsToSingle(unchecked((int)record.Word(0x24))),top=(int)BitConverter.Int32BitsToSingle(unchecked((int)record.Word(0x28)));
  int right=left+unchecked((int)record.Word(0x10))-unchecked((int)record.Word(8)),bottom=top+unchecked((int)record.Word(0x14))-unchecked((int)record.Word(12));
  var px=(Math.Max(0,left)+Math.Min(1024,right))/2;var py=(Math.Max(0,top)+Math.Min(576,bottom))/2;Require(px>=0&&px<1024&&py>=0&&py<576,"presentation visible center");
  var pixels=new byte[1024*576*4];client.Prepared.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,pixels);var at=(py*1024+px)*4;
  Require(pixels[at]==0&&pixels[at+1]==0&&pixels[at+2]==0&&pixels[at+3]==255,"optional presentation opaque black in memory");
  Events.Add("Gallery695 optional presentation50332358 header-backed/black destination PASS");
 }
 private bool Pan()
 {
  if(panIndex==PanActions.Length){Vm.UseNativeIntegerKernel=originalKernel;return true;}
  int action=PanActions[panIndex];uint cell=action==0||action==2?0x286u:0x285u;
  if(panCallback==0)
  {
   panBefore=L(cell);int bound=Math.Min(0,(cell==0x285?1024:576)-L(cell==0x285?0x264u:0x265u));
   panExpected=action==0||action==3?Math.Min(panBefore+4,0):Math.Max(panBefore-4,bound);
   // Diagnostic only: native integer blocks deliberately bypass this event.
   // Observe the real authored arithmetic on the managed path for these four
   // callbacks; restore the prior optimization before next/Cancel/handoff.
   Vm.UseNativeIntegerKernel=false;panWritesBefore=panWrites;Send(action:action);panCallback=Vm.TimerState.CallbackDispatchCount+1;panReleased=false;return false;
  }
  if(!panReleased)
  {
   if(panWrites<=panWritesBefore)return false;
   Send();panReleased=true;navSample=client.Prepared.Gallery693!.RawMouseSamples;return false;
  }
  if(client.Prepared.Gallery693!.RawMouseSamples<=navSample||client.Game.CanonicalWorkPending)return false;
  Require(panWrites==panWritesBefore+1&&L(cell)==panExpected,"native pan action="+action+" writes="+(panWrites-panWritesBefore)+" before="+panBefore+" actual="+L(cell)+" expected="+panExpected);
  Events.Add("Gallery695 pan action="+action+" delta="+(L(cell)-panBefore)+" bounds PASS");panIndex++;panCallback=0;return false;
 }
 internal void Observe(Sys4VmTrace t)
 {
  if(Completed)return;if(!entry.Completed){entry.Observe(t);if(!entry.Completed)return;Events.AddRange(entry.Events);}
  Require(t.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal");
  // Wheel is an edge in the host snapshot: release on the next host
  // observation even while the native category rebuild is pending.
  if(stage==10&&(navigation==5||navigation==8)){Send();navigation++;return;}
  if(stage==18){clothing704!.Observe(t);if(clothing704.Completed){var first704=client.Prepared.Core.Registry.RequireExisting(CollectionShellPresentationPolicy.EntryLayerBase);x=(int)BitConverter.Int32BitsToSingle(unchecked((int)first704.Word(0x24)))+(unchecked((int)first704.Word(0x10))-unchecked((int)first704.Word(8)))/2;y=(int)BitConverter.Int32BitsToSingle(unchecked((int)first704.Word(0x28)))+(unchecked((int)first704.Word(0x14))-unchecked((int)first704.Word(12)))/2;Send();neutralCallback=client.Prepared.Gallery693!.RawMouseSamples;stage=10;}return;}
  if(Vm.NativeHostCallbackActive||Sys4CanonicalMovieStack.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
  if(stage!=last){last=stage;passes=0;log("GALLERY695_STAGE stage="+stage+" script="+t.ActiveScriptId+" at="+t.StopByteOffset.ToString("X"));}
  Require(++passes<=10000,"bounded input wait exceeded script="+t.ActiveScriptId+" at="+t.StopByteOffset.ToString("X")+" publications="+publications()+" baseline="+fullPublication+" raw="+client.Prepared.Gallery693!.RawMouseSamples+" baselineRaw="+fullSamples);
  bool Idle(string name,int at)=>t.ActiveScriptName==name&&CanonicalRoutePass570.IsAuthoredShortSleep(t,at);
  var guard=client.Prepared.Gallery693??throw new InvalidOperationException("Gallery guard absent");
  if(stage==0){if(!Idle("ROOM.BIN",0x67C))return;x=L(0xB)+(L(0x5B)+L(0x5C))/2;y=L(0x33)+(L(0x5D)+L(0x5E))/2;Send();stage=1;return;}
  if(stage is 1 or 2)
  {
   if(!Idle("ROOM.BIN",0x67C)||Vm.TimerState.CallbackDispatchCount<=callback)return;Require(L(0x105)==0,"authored Gallery hover0");
   if(stage==1){Send(left:true);stage=2;return;}Require((L(6)&1)!=0,"native Room press latch");publicationBefore=publications();Send();stage=3;return;
  }
  if(stage==3)
  {
   if(!Idle("CGMODE.BIN",0x9D8))return;
   if(neutralCallback<0){neutralCallback=guard.RawMouseSamples;return;}
   if(guard.RawMouseSamples<=neutralCallback||publications()<=publicationBefore+2||client.Game.CanonicalWorkPending)return;
   Require(guard.Guarded&&guard.Entries==1&&guard.QuarantinedResolves>0&&guard.HeaderBytes>0,"retained origin and metadata-backed black leases");
   Require(Vm.AudioState.SuppressVoicePresentationRequests&&client.Prepared.Host.BlackenedRecords693>0,"voice suppression and black physical draws");
   // Proven pre-decode exclusion guarantees this memory-only framebuffer has
   // safe chrome plus opaque black destinations. Inspect numeric centers only.
   var pixels=new byte[1024*576*4];client.Prepared.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,pixels);var checkedCenters=0;
   for(int id=CollectionShellPresentationPolicy.EntryLayerBase;id<CollectionShellPresentationPolicy.EntryLayerBase+CollectionShellPresentationPolicy.GalleryEntryLayerCount;id++)
   {
    if(client.Prepared.Core.Registry.QueryActiveSource(id)<0)continue;
    var record=client.Prepared.Core.Registry.RequireExisting(id);float F(int at)=>BitConverter.Int32BitsToSingle(unchecked((int)record.Word(at)));
    var cx=(int)F(0x24)+(unchecked((int)record.Word(0x10))-unchecked((int)record.Word(8)))/2;
    var cy=(int)F(0x28)+(unchecked((int)record.Word(0x14))-unchecked((int)record.Word(12)))/2;
    Require(cx>=0&&cx<1024&&cy>=0&&cy<576,"authored black rectangle center in viewport");var p=(cy*1024+cx)*4;
    Require(pixels[p]==0&&pixels[p+1]==0&&pixels[p+2]==0&&pixels[p+3]==255,"protected destination center opaque black id="+id+" at="+cx+","+cy+" rgba="+pixels[p]+","+pixels[p+1]+","+pixels[p+2]+","+pixels[p+3]);checkedCenters++;
   }
   Require(checkedCenters==CollectionShellPresentationPolicy.GalleryEntryLayerCount,"all16 protected entries checked");
   Events.Add("Gallery695 initial shell all16 opaque black centers PASS; numeric metadata only, no frame export");
   var first=client.Prepared.Core.Registry.RequireExisting(CollectionShellPresentationPolicy.EntryLayerBase);
   x=(int)BitConverter.Int32BitsToSingle(unchecked((int)first.Word(0x24)))+(unchecked((int)first.Word(0x10))-unchecked((int)first.Word(8)))/2;
   y=(int)BitConverter.Int32BitsToSingle(unchecked((int)first.Word(0x28)))+(unchecked((int)first.Word(0x14))-unchecked((int)first.Word(12)))/2;
   neutralCallback=guard.RawMouseSamples;Send();stage=clothing704!=null?18:10;return;
  }
  if(stage==10)
  {
   if(!Idle("CGMODE.BIN",0x9D8)||guard.RawMouseSamples<=neutralCallback||(navigation==0&&L(0x270)!=0))return;
   if(navigation==0)Require(client.Prepared.Core.Registry.QueryActiveSource(0x9C4)>=0,"native first-cell highlight");
   if(!NavigateShell())return;
   fullPublication=publications();Send(action:4);stage=11;return;
  }
  if(stage==11)
  {
   // Full viewer's own C8(0) wait and native callback state, not a host timer.
   if(!Idle("CGMODE.BIN",0x4A84))return;
   Send();fullSamples=guard.RawMouseSamples;stage=12;return;
  }
  if(stage==12||stage==15)
  {
   if(!Idle("CGMODE.BIN",0x4A84)||publications()<=fullPublication||guard.RawMouseSamples<=fullSamples||client.Game.CanonicalWorkPending)return;
   Require(guard.Guarded&&Vm.AudioState.SuppressVoicePresentationRequests,"viewer origin/voice retained");
   Require(client.Prepared.Core.Registry.QueryActiveSource(0x15F90)>=0,"authored full-display record");
   Require(Vm.TryGetGlobalInteger(0xFD41B,out var resource),"authored viewer resource");
   var row=L(0x283);var w=L(0x264);var h=L(0x265);
   Require(w>0&&h>0,"header dimensions reach native viewer");
   Require(L(0x285)>=Math.Min(0,1024-w)&&L(0x285)<=0&&L(0x286)>=Math.Min(0,576-h)&&L(0x286)<=0,"authored pan bounds");
   if(stage==12&&!Pan())return;
   var bytes=new byte[1024*576*4];client.Prepared.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,bytes);
   var record=client.Prepared.Core.Registry.RequireExisting(0x15F90);
   var left=(int)BitConverter.Int32BitsToSingle(unchecked((int)record.Word(0x24)));
   var top=(int)BitConverter.Int32BitsToSingle(unchecked((int)record.Word(0x28)));
   var right=left+unchecked((int)record.Word(0x10))-unchecked((int)record.Word(8));
   var bottom=top+unchecked((int)record.Word(0x14))-unchecked((int)record.Word(12));
   var cx=(Math.Max(0,left)+Math.Min(1024,right))/2;var cy=(Math.Max(0,top)+Math.Min(576,bottom))/2;
   Require(cx>=0&&cx<1024&&cy>=0&&cy<576,"full visible intersection");var at=(cy*1024+cx)*4;
   Require(bytes[at]==0&&bytes[at+1]==0&&bytes[at+2]==0&&bytes[at+3]==255,"full viewer opaque black center");
   Events.Add("Gallery695 full viewer opaque PASS row="+row+" resource="+resource+" dimensions="+w+"x"+h);
   if(stage==12){firstResource=resource;firstRow=row;fullPublication=publications();Send(action:4);stage=13;return;}
   Require(resource!=firstResource||row!=firstRow,"Confirm advanced authored catalog entry");
   Send(right:true);stage=16;return;
  }
  if(stage==13)
  {
   if(t.ActiveScriptName!="CGMODE.BIN"||(L(2)!=3&&(!Vm.TryGetGlobalInteger(0xFD41B,out var changedResource)||(changedResource==firstResource&&L(0x283)==firstRow))))return;
   Send();stage=14;return;
  }
  if(stage==14)
  {
   if(!Idle("CGMODE.BIN",0x4A84)||!Vm.TryGetGlobalInteger(0xFD41B,out var nextResource)||(nextResource==firstResource&&L(0x283)==firstRow))return;
   fullSamples=guard.RawMouseSamples;stage=15;return;
  }
  if(stage==16)
  {
   // CGMODE5514..55BC: raw right-down arms L26D bit1. Its
   // release clears that latch, then invokes the native Cancel callback.
   if(!Idle("CGMODE.BIN",0x9D8)&&!(Idle("CGMODE.BIN",0x4A84)&&(L(0x26D)&2)!=0))return;
   Send();stage=17;return;
  }
  if(stage==17)
  {
   if(!Idle("CGMODE.BIN",0x9D8)||client.Game.CanonicalWorkPending)return;
   Require(client.Prepared.Core.Registry.QueryActiveSource(0x15F90)<0,"full viewer invalidated on native Cancel");
   Events.Add("Gallery695 Confirm next entry and Cancel to shell PASS");Send(right:true);stage=4;return;
  }
  if(stage==4){if(!Idle("ROOM.BIN",0x67C)&&(!Idle("CGMODE.BIN",0x9D8)||(L(5)&2)==0))return;Send();stage=5;return;}
  if(stage==5)
  {
   if(!Idle("ROOM.BIN",0x67C))return;Require(!guard.Guarded&&guard.Returns==1&&!Vm.AudioState.SuppressVoicePresentationRequests,"clean Room return releases origin/voice");
   Require(Vm.UseNativeIntegerKernel==originalKernel,"pan diagnostic restored native integer optimization");Events.Add("Gallery695 authored right cancel clean ROOM return PASS");Vm.ManagedInstruction-=panObserver;Completed=true;
  }
 }
}
}
