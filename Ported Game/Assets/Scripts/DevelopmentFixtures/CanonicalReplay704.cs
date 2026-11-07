#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Canonical authored input only. Safe shell composed/checked in memory; never
// save/view collection pixels, extract words or sync audio. Complete audited catalog; no protected output export.
internal sealed class CanonicalReplay704
{
 private readonly Sys4CanonicalBootstrapClient client;private readonly Action<Sys4InputSnapshot> input;private readonly CanonicalRoom689 entry;private readonly Action<string> log;private readonly Func<int> publications;
 private readonly Sys4NativeDeviceInput device;private int acknowledgements,ackBefore;private bool keyDown,checkedPublication;
 private readonly List<ReplaySceneEntry> routes704;private int navPhase704,navOld704,navIndex704;private bool navCategory704;
 private ReplaySceneEntry Target704=>routes704[visit-1];private int Index704=>(Target704.Slot-1)%CollectionShellPresentationPolicy.ReplayEntryLayerCount;private int Expected704=>Target704.SceneId;
 private int visit=1,skipPhase,skipBefore,skipLast,sceneBefore,textBefore,capturesBefore;private int stage,last=-1,passes,x,y,callback,publicationBefore,neutralCallback=-1;internal bool Completed{get;private set;}internal readonly List<string> Events=new();
 private readonly Action<Sys4Script,Sys4Instruction> releaseObserver;
 internal CanonicalReplay704(Sys4CanonicalBootstrapClient client,Action<Sys4InputSnapshot> input,Func<int> publications,Sys4NativeDeviceInput device,Action<string> log)
 {
  this.device=device;this.client=client;this.input=input;this.publications=publications;this.log=log;entry=new CanonicalRoom689(client,input,false,log);
  // One host Update can execute the entire held-skip route. Release at the
  // next managed instruction after a proved skip, before another0x72 can arm.
  // This changes only the injected device level, never VM state or control flow.
  releaseObserver=(s,i)=>{if(stage==12&&skipPhase==1&&Vm.NativeMessageWaitSkips>skipBefore){skipPhase=2;skipLast=Vm.NativeMessageWaitSkips;passes=0;Send();Note("Replay704 held native Ctrl action advanced PASS visit="+visit+" skips="+(skipLast-skipBefore));}};
  Vm.ManagedInstruction+=releaseObserver;
  routes704=ReplaySceneCatalog.Read(Vm,id=>Vm.ResourceExistsResolver?.Invoke(id)==true).SelectableEntries.OrderBy(e=>e.Category).ThenBy(e=>e.Slot).ToList();
  Require(routes704.Count==Sys4ReplayAdmission704.Entries.Count&&routes704.All(e=>Sys4ReplayAdmission704.MatchesEntry(e.Category,e.Slot,e.SceneId)),"live catalog matches complete reviewed roots");
  routes704.Add(routes704[0]);
 }
 private void Note(string message){Events.Add(message);log(message);}
 private Sys4Vm Vm=>client.Prepared.Core.Vm;
 private int guardSamples()=>client.Prepared.Replay696!.RawMouseSamples;
 private void PointAt(int id)
 {
  var r=client.Prepared.Core.Registry.RequireExisting(id);
  x=(int)BitConverter.Int32BitsToSingle(unchecked((int)r.Word(0x24)))+(unchecked((int)r.Word(0x10))-unchecked((int)r.Word(8)))/2;
  y=(int)BitConverter.Int32BitsToSingle(unchecked((int)r.Word(0x28)))+(unchecked((int)r.Word(0x14))-unchecked((int)r.Word(12)))/2;
 }
 private int L(uint n)=>Vm.TryGetLocalInteger(n,out var v)?v:0;
 private void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Replay704 stage="+stage+": "+why);}
 private void Send(bool left=false,bool right=false,int action=-1,bool heldSkip=false,int wheel=0)
 {
  callback=Vm.TimerState.CallbackDispatchCount;int key=-1;for(int k=0;k<256;k++)if(action>=0&&device.VirtualKeyBinding(k)==action){key=k;break;}
  Require(action<0||key>=0,"native action has authored virtual-key binding");device.CaptureVirtualKeyLevels(k=>k==key);if(key>=0)device.QueueKeyDown(key,false);if(heldSkip)device.CaptureKeyboard(0x40,0x40); // One native action6 key-down plus held level, as Workshop678; no OS input.
  input(new Sys4InputSnapshot(true,left,right,false,x,y,wheelDelta:wheel));
 }
 internal void Observe(Sys4VmTrace t)
 {
  if(Completed)return;if(stage==20&&navPhase704==1){Send();neutralCallback=guardSamples();navPhase704=2;return;}if(!entry.Completed){entry.Observe(t);if(!entry.Completed)return;Events.AddRange(entry.Events);}
  Require(t.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"unexpected terminal");
  var playback=client.Prepared.ReplayPlayback698??throw new InvalidOperationException("Replay producer protection absent");
  Require(!playback.UserPresentation700,"agent Replay fixture must retain quarantine");
  if(stage==11&&t.ActiveScriptId==Expected704)
  {
   Require(Vm.LastExternalCallYieldScriptId==Expected704&&(playback.SceneInstructions==sceneBefore||playback.EntryYieldProven),"yield before first child opcode; observer="+t.StopLabel+" childInstructions="+playback.SceneInstructions);
   Require(playback.Protected&&Vm.AudioState.SuppressVoicePresentationRequests&&playback.SourceReads==visit,"guarded source/voice entry");
   Note("Replay704 registered entry yielded before first opcode PASS root="+Expected704.ToString("X")+" visit="+visit);Send();stage=12;return;
  }
  if(stage==12)
  {
   if(keyDown&&Vm.NativeMessageWaitCompletions>ackBefore){Require(Vm.NativeMessageWaitCompletions==ackBefore+1,"one native acknowledgement per edge");acknowledgements++;passes=0;if(acknowledgements%64==0)log("REPLAY704_PROGRESS acknowledgements="+acknowledgements+" instructions="+playback.SceneInstructions);Send();keyDown=false;}
   if(playback.Protected)
   {
    Require(Vm.AudioState.SuppressVoicePresentationRequests&&client.Prepared.Host.SuppressPhysicalRecords691?.Invoke()==true,"retained protected origin and physical exclusion");
    if(skipPhase==3){if(Vm.NativeMessageWaitSkips>skipLast){skipLast=Vm.NativeMessageWaitSkips;passes=0;}if(t.StopLabel=="native-message-wait-pending")Require(++passes<=10000,"held skip no-progress bound root="+Expected704.ToString("X")+" script="+t.ActiveScriptId+" at="+t.StopByteOffset.ToString("X"));return;}
    if(t.StopLabel=="native-message-wait-pending"&&!keyDown)
    {
     if(!checkedPublication)
     {
      Require(Vm.OpaqueNativeTextReads698>textBefore&&playback.Captures>capturesBefore,"fresh production ID-only producer and black publication exercised");
      var black=new byte[1024*576*4];Require(playback.TryCapture(black),"same production pre-readback guard");
      for(int n=0;n<black.Length;n+=4)Require(black[n]==0&&black[n+1]==0&&black[n+2]==0&&black[n+3]==255,"opaque publication bytes");
      checkedPublication=true;Note("Replay704 first native message ID-only/black publication/voice PASS");
     }
     if(skipPhase==0){skipBefore=Vm.NativeMessageWaitSkips;skipLast=skipBefore;Send(heldSkip:true);skipPhase=1;return;}
     if(skipPhase==2)
     {
      Require(Vm.NativeMessageWaitSkips==skipLast,"released held action no longer skips messages");
      Note("Replay704 held skip release rearmed native wait PASS visit="+visit);
      ackBefore=Vm.NativeMessageWaitCompletions;Send(action:4);keyDown=true;skipPhase=4;return;
     }
     if(skipPhase==4){Require(acknowledgements>=visit,"native Confirm works after held skip release");Send(heldSkip:true);skipPhase=3;}

    }
   }
   else if(t.ActiveScriptName=="HMODE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0x75C)&&!client.Game.CanonicalWorkPending)
   {
    Require(checkedPublication&&acknowledgements>=visit&&!keyDown&&playback.Policy.Returns==visit&&skipPhase==3&&Vm.NativeMessageWaitSkips>skipBefore,"authored scene completed with native input and released scene origin visit="+visit+" phase="+skipPhase+" acks="+acknowledgements+" skips="+Vm.NativeMessageWaitSkips+" returns="+playback.Policy.Returns+" keyDown="+keyDown);
    Note("Replay704 opaque native progression returned HMODE PASS acknowledgements="+acknowledgements+" instructions="+playback.SceneInstructions+" imagePreparations="+playback.ImagePreparations+" textReads="+Vm.OpaqueNativeTextReads698);
    Send();Require(!device.SkipActive,"held-only skip did not latch global skip");
    if(visit<routes704.Count){visit++;skipPhase=0;checkedPublication=false;sceneBefore=playback.SceneInstructions;textBefore=Vm.OpaqueNativeTextReads698;capturesBefore=playback.Captures;Send();neutralCallback=guardSamples();navPhase704=0;stage=20;Note("Replay704 clean menu repeated-entry boundary PASS");return;}
    Send(right:true);stage=4;return;
   }
  }
  if(t.StopLabel=="native-transition-pending"||Vm.NativeHostCallbackActive||Sys4CanonicalMovieStack.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
  if(stage!=last){last=stage;passes=0;log("REPLAY704_STAGE stage="+stage+" script="+t.ActiveScriptId+" at="+t.StopByteOffset.ToString("X"));}
  Require(++passes<=10000,"bounded input wait exceeded script="+t.ActiveScriptId+" at="+t.StopByteOffset.ToString("X")+" skipPhase="+skipPhase+" skips="+Vm.NativeMessageWaitSkips+" acknowledgements="+acknowledgements+" hover="+L(0x143)+" raw="+guardSamples()+" baseline="+neutralCallback+" nav="+navPhase704+" category="+L(0x14F)+" page="+L(0x152)+" pages="+L(0x154)+" target="+Target704.Category+"/"+Target704.Slot+" work="+client.Game.CanonicalWorkPending);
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
    Require(pixels[at]==0&&pixels[at+1]==0&&pixels[at+2]==0&&pixels[at+3]==255,"optional presentation opaque black");Note("Replay704 optional presentation black center PASS");
   }
   Note("Replay704 initial shell all8 opaque black centers PASS; numeric metadata only, no frame export");
   var first=client.Prepared.Core.Registry.RequireExisting(CollectionShellPresentationPolicy.EntryLayerBase);
   x=(int)BitConverter.Int32BitsToSingle(unchecked((int)first.Word(0x24)))+(unchecked((int)first.Word(0x10))-unchecked((int)first.Word(8)))/2;
   y=(int)BitConverter.Int32BitsToSingle(unchecked((int)first.Word(0x28)))+(unchecked((int)first.Word(0x14))-unchecked((int)first.Word(12)))/2;
   Send();neutralCallback=guard.RawMouseSamples;stage=20;return;
  }
  if(stage==20)
  {
   if(!Idle("HMODE.BIN",0x75C)||client.Game.CanonicalWorkPending||guard.RawMouseSamples<=neutralCallback)return;
   if(navPhase704==2){if(L(0x552)==navOld704)return;navPhase704=0;}
   if(navPhase704==4){if(L(0x143)!=navIndex704)return;Send(left:true);navPhase704=5;return;}
   if(navPhase704==5){if((L(5)&1)==0)return;Send();neutralCallback=guard.RawMouseSamples;navPhase704=6;return;}
   if(navPhase704==6){if(L(0x152)==navOld704)return;navPhase704=0;}
   if(L(0x541u+(uint)L(0x552))!=Target704.Category){navCategory704=true;navOld704=L(0x552);Send(wheel:-1);navPhase704=1;return;}
   var page=(Target704.Slot-1)/CollectionShellPresentationPolicy.ReplayEntryLayerCount;
   if(L(0x152)!=page)
   {
    navCategory704=false;navOld704=L(0x152);
    // HMODE21B4..2224: page = pageCount-1-(hoverIndex-8).
    // Exact12E@868 geometry: boundsL6, rectanglesL110, originsL10/L60.
    navIndex704=8+L(0x154)-1-page;Require(navIndex704>=8&&navIndex704<14,"authored page button index");
    uint k=(uint)navIndex704,b=110+k*4;
    var left=L(10+k)+L(b)-L(7);var right=L(10+k)+L(b+1)-L(6);
    var pageTop=L(60+k)+L(b+2)-L(9);var bottom=L(60+k)+L(b+3)-L(8);
    Require(left<=right&&pageTop<=bottom,"native page hit rectangle");x=left+(right-left)/2;y=pageTop+(bottom-pageTop)/2;
    Send();neutralCallback=guard.RawMouseSamples;navPhase704=4;return;
   }
   PointAt(CollectionShellPresentationPolicy.EntryLayerBase+Index704);
   var target=client.Prepared.Core.Registry.RequireExisting(CollectionShellPresentationPolicy.EntryLayerBase+Index704);
   // A deliberate neutral input derived from the authored rectangle and
   // native viewport top: above the target, inside the client viewport.
   var top=(int)BitConverter.Int32BitsToSingle(unchecked((int)target.Word(0x28)));Require(top>0,"authored thumbnail below viewport top");y=top/2;
   Send();neutralCallback=guard.RawMouseSamples;stage=13;return;
  }
  if(stage==13){if(!Idle("HMODE.BIN",0x75C)||guard.RawMouseSamples<=neutralCallback||client.Game.CanonicalWorkPending)return;PointAt(CollectionShellPresentationPolicy.EntryLayerBase+Index704);Send();neutralCallback=guard.RawMouseSamples;stage=10;return;}
  if(stage==10){if(!Idle("HMODE.BIN",0x75C)||guard.RawMouseSamples<=neutralCallback||L(0x143)!=Index704||client.Game.CanonicalWorkPending)return;Send(action:4);stage=11;return;}
  if(stage==4){if(!Idle("ROOM.BIN",0x67C)&&(!Idle("HMODE.BIN",0x75C)||(L(5)&2)==0))return;Send();stage=5;return;}
  if(stage==5)
  {
   if(!Idle("ROOM.BIN",0x67C))return;Require(!guard.Guarded&&guard.Returns==1&&!Vm.AudioState.SuppressVoicePresentationRequests,"clean Room return releases origin/voice");
   Note("Replay704 complete catalog plus first-entry repeat held skip/release/Confirm clean ROOM return PASS");Vm.ManagedInstruction-=releaseObserver;Completed=true;
  }
 }
}
}
