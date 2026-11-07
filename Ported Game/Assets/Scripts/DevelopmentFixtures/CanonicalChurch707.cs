#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// After native full Enhance completion: authored cancel -> Workshop -> Town ->
// Church introduction -> Shop -> Town -> repeat Church/Shop -> Town. Input only.
internal sealed class CanonicalChurch707:IDisposable
{
 private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> input;private readonly Action<string> capture;private readonly Action<Sys4VmTrace> messages;
 private CanonicalMap681? tour;private int passes,rightPasses;private bool studio;private readonly int initialMoney;
 internal readonly List<string> Events=new();internal Action<string>? Logged;internal bool Completed{get;private set;}
 internal CanonicalChurch707(Sys4Vm vm,Action<Sys4InputSnapshot> input,Action<string> capture,Action<Sys4VmTrace> messages){this.vm=vm;this.input=input;this.capture=capture;this.messages=messages;initialMoney=vm.TryGetGlobalInteger(0x7EA39,out var m)?m:throw new InvalidOperationException("Church707 requires money owner");}
 private void Event(string s){Events.Add(s);Logged?.Invoke(s);}
 internal void Step(Sys4VmTrace t)
 {
  if(Completed)return;
  if(tour!=null){tour.Step(t);if(tour.Completed){if(!vm.TryGetGlobalInteger(0x7EA39,out var money)||money!=initialMoney)throw new InvalidOperationException("Church707 cancel routes changed money");Event("Church707 low-funds full Enhance/Town/repeat Church/Shop PASS funds="+money);Completed=true;tour.Dispose();}return;}
  messages(t);if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalMovieStack.IsBlockedHostPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
  if(++passes>20000)throw new InvalidOperationException("Church707 authored return bound script="+t.ActiveScriptName);
  if(t.ActiveScriptName=="TOWN.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0xBAC))
  {input(Sys4InputSnapshot.AvailableIdle);Event("Church707 Workshop to Town PASS studio="+studio+" funds="+initialMoney);tour=new CanonicalMap681(vm,input,capture,messages,continueChurch:true,townTour683:"repeat-shop",startsInChurch:true);tour.Logged=Event;return;}
  if(t.ActiveScriptName=="ENHANCE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0x17C4)||t.ActiveScriptName=="STUDIO.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0x10C0))
  {if(t.ActiveScriptName=="STUDIO.BIN")studio=true;bool down=++rightPasses%24>=8&&rightPasses%24<16;input(new Sys4InputSnapshot(true,false,down,false,0,0));}
 }
 public void Dispose(){tour?.Dispose();}
}
}
