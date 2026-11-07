#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Opt-in input-only exercise of authored controls. No dialogue capture or text log.
internal sealed class CanonicalVisualNovel679:IDisposable
{
 private readonly Sys4Vm vm;private readonly Sys4NativeDeviceInput device;private readonly Action<Sys4InputSnapshot> stage;
 private readonly Func<Sys4Script,string> name;private readonly Action<Sys4Script,Sys4Instruction> observer;
 private readonly Dictionary<string,Sys4Script> scripts=new(StringComparer.OrdinalIgnoreCase);
 private int phase,passes,autoBefore,skipBefore,hideBefore,historyBefore,hideFirstBefore,hideSecondBefore;private int[] point={0,0};
 private bool holdHide,holdBacklog;
 private string messageBeforeBacklog680="";
 //Effective HIDEWIN89d13260: neutral FB10 clearsL13. Physical left uses
 //the earlier raw path:1348 latchesL4 bit0,13A4 clears it AFTER release,
 //13B8 setsL5=1. Holding left never reaches the FF keyboard callbacks.
 private const uint HideReleaseGate=13,HidePressLatch=4;
 //Effective HISTORY89a68c55:12E writesL613 hover;108/135/136 useL610
 //as the press latch. Raw right-button bit2 must be released before cancel.
 private const uint HistoryHover=613,HistoryPressLatch=610;
 internal bool Completed{get;private set;}internal readonly List<string> Events=new();
 internal CanonicalVisualNovel679(Sys4Vm vm,Sys4NativeDeviceInput device,Action<Sys4InputSnapshot> stage,Func<Sys4Script,string> name)
 {
  this.vm=vm;this.device=device;this.stage=stage;this.name=name;
  observer=(s,i)=>{var n=name(s);if(!scripts.ContainsKey(n))scripts.Add(n,s);};vm.ManagedInstruction+=observer;
 }
 private void Select(Sys4VmTrace t,uint opcode,uint? externalResource=null)
 {
  if(!scripts.TryGetValue(t.ActiveScriptName,out var script)||!vm.MouseRegionState.LifecycleLatch)throw new InvalidOperationException("VN679 authored region owner absent");
  //SC0000 has a separate dynamic region sharing the HISTORY call. Select
  //the literal authored button rectangle, rather than that other gesture.
  bool LiteralButton(Sys4MouseRegion r)=>script.Instructions.Any(i=>i.Opcode==0x90&&i.ArgumentCount==7&&i.Arguments.All(a=>a.Type==0)&&i.Argument(6).RawValue==unchecked((uint)r.TertiaryTargetWordOffset)&&unchecked((int)i.Argument(0).RawValue)==r.X&&unchecked((int)i.Argument(1).RawValue)==r.Y&&unchecked((int)(i.Argument(0).RawValue+i.Argument(2).RawValue))==r.Right&&unchecked((int)(i.Argument(1).RawValue+i.Argument(3).RawValue))==r.Bottom);
  bool Matches(Sys4MouseRegion r)=>(!externalResource.HasValue||LiteralButton(r))&&script.Instructions.Where(i=>i.ByteOffset>=Sys4Header.Size+r.TertiaryTargetWordOffset*4).TakeWhile(i=>i.Opcode!=5).Any(i=>i.Opcode==opcode&&(!externalResource.HasValue||i.ArgumentCount==1&&i.Argument(0).Type==0&&i.Argument(0).RawValue==externalResource.Value));
  var matches=vm.MouseRegionState.Regions.Where(Matches).ToArray();
  if(matches.Length!=1)throw new InvalidOperationException("VN679 control selection opcode="+opcode.ToString("X")+" resource="+externalResource+" matches="+matches.Length+" events="+string.Join(" | ",Events));
  var r=matches[0];point=new[]{r.X+(r.Right-r.X)/2,r.Y+(r.Bottom-r.Y)/2};
 }
 private void Click(){stage(new Sys4InputSnapshot(true,false,false,false,point[0],point[1]));device.QueueMouseMessage(0,true);device.QueueMouseMessage(0,false);}
 private void StageButtons()
 {
  //The snapshot feeds VM pointer/button opcodes; FF polls the distinct raw
  //device. Live window input samples both; this isolated driver must too.
  device.CaptureMouseLevels(holdHide,holdBacklog,false);
  stage(new Sys4InputSnapshot(isAvailable:true,physicalLeftButtonDown:holdHide,physicalRightButtonDown:holdBacklog,swapMouseButtons:false,cursorX:point[0],cursorY:point[1]));
 }
 private void OutsideHistoryRectangles()
 {
  //HISTORY12E@A18: boundsL0, rectanglesL204, X originsL4,
  //Y originsL104, countL604. Native unwritten integer cells read zero.
  int L(uint cell)=>vm.TryGetLocalInteger(cell,out var v)?v:0;
  var count=L(604);if(count<=0)throw new InvalidOperationException("HISTORY rectangle table absent");
  var left=int.MaxValue;var top=int.MaxValue;
  for(uint n=0;n<count;n++)
  {left=Math.Min(left,checked(L(204+4*n)-L(1)+L(4+n)));top=Math.Min(top,checked(L(206+4*n)-L(3)+L(104+n)));}
  point=new[]{checked(left-1),checked(top-1)};
 }
 internal bool Observe(Sys4VmTrace t)
 {
  if(Completed)return false;
  if(phase==0)
  {
   if(t.ActiveScriptName!="SC1020.BIN"||t.StopLabel!="native-message-wait-pending")return false;
   if(vm.NativeField59390!=0||vm.TextState.NativeField59388!=0)throw new InvalidOperationException("VN679 requires authored initial Auto/all-skip off");
   Select(t,0x1b7);autoBefore=vm.NativeAutoMessageCompletions;phase=1;Events.Add("Auto authored rectangle selected");
  }
  if(++passes>18000)throw new InvalidOperationException("VN679 exceeded bound phase="+phase+" script="+t.ActiveScriptName+" label="+t.StopLabel+" first="+vm.ControlTransferState.FirstRouteCount+"/"+hideFirstBefore+" second="+vm.ControlTransferState.SecondRouteCount+"/"+hideSecondBefore+" count="+vm.InputState.NativeActionCount+" mouseBinding="+device.MouseBinding(0)+" rawButtons="+vm.InputState.ReadButtonMask()+" latch="+(vm.TryGetLocalInteger(HidePressLatch,out var latch)?latch:-1)+" events="+string.Join(" | ",Events));
  if(phase==10&&t.ActiveScriptName=="SC1020.BIN")holdBacklog=false;
  StageButtons();
  if(phase==1&&t.StopLabel=="native-message-wait-pending"){Click();phase=2;return true;}
  if(phase==2&&vm.NativeField59390!=0&&vm.NativeAutoMessageCompletions>autoBefore&&t.StopLabel=="native-message-wait-pending")
  {Events.Add("Auto callback on and autonomous message completion PASS count="+(vm.NativeAutoMessageCompletions-autoBefore));Select(t,0x1b7);Click();phase=3;return true;}
  if(phase==3&&vm.NativeField59390==0&&t.StopLabel=="native-message-wait-pending")
  {Events.Add("Auto authored callback off PASS");Select(t,0x199);hideBefore=vm.ControlTransferState.CompletionCount;hideFirstBefore=vm.ControlTransferState.FirstRouteCount;hideSecondBefore=vm.ControlTransferState.SecondRouteCount;Click();phase=4;return true;}
  if(phase==4&&vm.ControlTransferState.FirstRouteCount>hideFirstBefore&&t.ActiveScriptName=="HIDEWIN.BIN"&&vm.TryGetLocalInteger(HideReleaseGate,out var released)&&released==0&&t.StopLabel=="native-short-sleep-completed")
  {Events.Add("Hide first route and native short sleep completed in "+t.ActiveScriptName+"; message wait suspended flags="+vm.NativeHostFlagsA5198.ToString("X8"));holdHide=true;StageButtons();phase=5;return true;}
  if(phase==5&&holdHide&&t.ActiveScriptName=="HIDEWIN.BIN"&&vm.TryGetLocalInteger(HidePressLatch,out var hidePress)&&(hidePress&1)!=0)
  {holdHide=false;StageButtons();Events.Add("Hide native left-button press latch reached; release staged");return true;}
  if(phase==5&&!holdHide&&vm.ControlTransferState.CompletionCount>hideBefore&&t.StopLabel=="native-message-wait-pending")
  {Events.Add("Hide return completed through07C and message rearmed PASS");Select(t,0x88);skipBefore=vm.NativeMessageWaitSkips;Click();phase=6;return true;}
  if(phase==6&&vm.TextState.NativeField59388!=0&&vm.NativeMessageWaitSkips>skipBefore)
  {
   Events.Add("All-text fast-forward authored88 and automatic message skip PASS count="+(vm.NativeMessageWaitSkips-skipBefore));
   // Ordinary message area: native configured CancelMesSkipOnClick handles the next local click.
   point=new[]{0,0};stage(new Sys4InputSnapshot(true,false,false,false,0,0));Click();phase=7;return true;
  }
  if(phase==7&&vm.TextState.NativeField59388==0&&vm.TextState.NativeField13DC==0)
  {Events.Add("All-text fast-forward local click cancel PASS; no held key");phase=8;}
  if(phase==8&&t.StopLabel=="native-message-wait-pending")
  {Select(t,3,0x34);messageBeforeBacklog680=vm.NativeAdvText!.InspectCurrentMessageRecords680();Events.Add("Backlog original message numeric records680 "+messageBeforeBacklog680);historyBefore=vm.NativeAdvText!.HistoryRenderCount;Click();phase=9;return true;}
  if(phase==9&&t.ActiveScriptName=="HISTORY.BIN"&&vm.NativeAdvText!.HistoryRenderCount>historyBefore&&t.StopLabel=="native-short-sleep-completed")
  {Events.Add("Backlog authored HISTORY entry and native retained history render PASS count="+(vm.NativeAdvText.HistoryRenderCount-historyBefore));OutsideHistoryRectangles();StageButtons();phase=11;return true;}
  if(phase==11&&t.ActiveScriptName=="HISTORY.BIN"&&vm.TryGetLocalInteger(HistoryHover,out var hover)&&hover==-1&&vm.LastRectangleHitResult==-1&&vm.LastRectangleHitX==point[0]&&vm.LastRectangleHitY==point[1]&&t.StopLabel=="native-short-sleep-completed")
  {Events.Add("Backlog outside point derived from authored rectangles; native no-hit PASS");holdBacklog=true;StageButtons();phase=10;return true;}
  if(phase==10&&holdBacklog&&t.ActiveScriptName=="HISTORY.BIN"&&vm.TryGetLocalInteger(HistoryPressLatch,out var press)&&(press&2)!=0)
  {holdBacklog=false;StageButtons();Events.Add("Backlog native right-button press latch reached; release staged");return true;}
  if(phase==10&&t.ActiveScriptName=="SC1020.BIN"&&t.StopLabel=="native-message-wait-pending")
  {holdBacklog=false;stage(new Sys4InputSnapshot(true,false,false,false,point[0],point[1]));var after=vm.NativeAdvText!.InspectCurrentMessageRecords680();if(after!=messageBeforeBacklog680)throw new InvalidOperationException("Backlog680 message records differ before="+messageBeforeBacklog680+" after="+after);Events.Add("Backlog680 original message numeric records equal PASS");Events.Add("Backlog authored cancel and original message return PASS; RNG draws="+vm.RandomModuloCount);Completed=true;stage(Sys4InputSnapshot.AvailableIdle);vm.ManagedInstruction-=observer;return false;}
  return true;
 }
 public void Dispose(){device.CaptureMouseLevels(false,false,false);vm.ManagedInstruction-=observer;}
}
}
