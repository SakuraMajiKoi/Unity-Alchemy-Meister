#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Production input only: Workshop command2 -> Sale -> native Enhance tab2.
// No stock, enhancement flags, skill, money or VM instruction writes.
internal sealed class CanonicalEnhance705:IDisposable
{
 private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> input;private readonly Action<string> capture;private readonly Func<int> publications;private readonly RouteTrace trace;
 private readonly Action<Sys4Script,Sys4Instruction> presentObserver;private int boardPublication=-1;
 private RouteTableClick? click;private int phase,passes,publicationBefore;private int[] point={0,0};
 internal readonly List<string> Events=new();internal Action<string>? Logged;internal bool Completed{get;private set;}
 internal CanonicalEnhance705(Sys4Vm vm,Action<Sys4InputSnapshot> input,Action<string> capture,Func<int> publications,Sys4Script enhance){this.vm=vm;this.input=input;this.capture=capture;this.publications=publications;trace=new RouteTrace(vm);presentObserver=(script,i)=>{if(ReferenceEquals(script,enhance)&&i.ByteOffset==0x17E8&&i.Opcode==0x20C&&boardPublication<0)boardPublication=publications();};vm.ManagedInstruction+=presentObserver;}
 private int L(uint c)=>vm.TryGetLocalInteger(c,out var v)?v:0;
 private int G(uint c)=>vm.TryGetGlobalInteger(c,out var v)?v:0;
 private void Event(string s){Events.Add(s);Logged?.Invoke(s);}
 private bool Idle(Sys4VmTrace t,string name,int pc)=>t.ActiveScriptName==name&&CanonicalRoutePass570.IsAuthoredShortSleep(t,pc);
 private void Click(int id,bool studio)
 {
  point=studio?CanonicalWorkshop674.Point(L,id,0,0xCC,4,0x68,0x25C):CanonicalWorkshop674.Point(L,id,1,5,405,505,0);
  click=new RouteTableClick("Enhance705 "+id,point,id,1,input);click.Step(vm,trace,passes);Event("native click entry="+id+" studio="+studio);
 }
 internal void Begin(Sys4VmTrace t){if(!Idle(t,"STUDIO.BIN",0x10C0)||G(0)!=6)throw new InvalidOperationException("Enhance705 requires canonical Workshop boundary");publicationBefore=publications();Click(2,true);}
 internal void Step(Sys4VmTrace t)
 {
  if(Completed)return;
  if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalMovieStack.IsBlockedHostPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
  if(++passes>50000)throw new InvalidOperationException("Enhance705 no progress phase="+phase+" script="+t.ActiveScriptName+" at="+t.StopByteOffset.ToString("X"));
  if(click!=null){click.Step(vm,trace,passes);if(click.Complete)click=null;return;}
  if(phase==0&&Idle(t,"SALE.BIN",0xC2C)){if(publications()<=publicationBefore)return;publicationBefore=publications();phase=1;Click(2,false);return;}
  if(phase==1&&Idle(t,"ENHANCE.BIN",0x17C4))
  {
   if(boardPublication<0||publications()<=boardPublication||vm.NativeHostCallbackActive||vm.TimerState.HasYieldRequest||vm.TimerState.NativeSleepPending||vm.TimerState.NativeShortSleepPending)return;
   int cloth=G(0x2D2846);if(cloth<=0||cloth>=2000||G(0x2DD428+(uint)cloth)!=2)throw new InvalidOperationException("Enhance705 selected clothing lacks authored type2");
   int unlocked=0;for(uint i=0;i<225;i++)if((G(0x82100+(uint)cloth*225+i)&1)!=0)unlocked++;
   Event("Enhance705 native board ready PASS clothing="+cloth+" unlocked="+unlocked+" last="+G(0xF1E10+(uint)cloth)+" money="+G(0x7EA39));capture("enhance705-board");Completed=true;Dispose();
  }
 }
 public void Dispose(){trace.Detach();vm.ManagedInstruction-=presentObserver;}
}
}
