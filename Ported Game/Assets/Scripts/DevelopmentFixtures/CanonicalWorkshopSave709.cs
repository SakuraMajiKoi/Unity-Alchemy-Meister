#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Input-only Workshop System -> Save/Load listing, all pages, denied slots and
// modes, then authored cancel back to Studio. No commit or state file write.
internal sealed class CanonicalWorkshopSave709:IDisposable
{
 private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> stage;private readonly Action<string> capture;
 private readonly Func<int> publications,denials,queries;private readonly RouteTrace trace;
 private readonly Action<Sys4Script,Sys4Instruction> observe;private int studioPublication=-1,systemPublication=-1,savePublication=-1;
 private RouteTableClick? click;private int phase,passes,round,page,denied,originalPage,publication;private long mark;private int[] pointer={0,0};
 private bool pagePending;private int pageQueries,deniedPage;
 private static readonly int[] forbiddenEntries={0,31,32,33,34};
 internal readonly List<string> Events=new();internal Action<string>? Logged;internal bool Completed{get;private set;}
 private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Save709: "+why);}
 internal static void ValidateSources(Sys4Script studio,Sys4Script system)
 {
  Require(Sys4CanonicalScriptClosure.LiteralCall(studio,0x2B98)==17576,"Studio System literal child");
  Require(studio.TryGetInstruction(0x15AC,out var studioHit)&&studioHit.Opcode==0x12E&&studioHit.Arguments.Select(x=>x.Type).All(x=>x==9)&&studioHit.Arguments.Select(x=>x.RawValue).SequenceEqual(new uint[]{0x8A5,0,0x8A0,0x8A1,0xCC,4,0x68,0x25C}),"Studio main menu hit table");
  Require(Sys4CanonicalScriptClosure.LiteralCall(system,0xF84)==17529&&Sys4CanonicalScriptClosure.LiteralCall(system,0xFE8)==17529,"System Save and Load children");
  foreach(var p in new[]{(at:0xF70,mode:0),(at:0xFD4,mode:1)})
   Require(system.TryGetInstruction(p.at,out var i)&&i.Opcode==0x55&&i.Argument(0).Type==3&&i.Argument(0).RawValue==0xFD40F&&i.Argument(1).Type==0&&i.Argument(1).RawValue==p.mode,"System authored Save/Load mode");
  Require(system.TryGetInstruction(0x2BC,out var hit)&&hit.Opcode==0x12E&&hit.Arguments.Select(x=>x.Type).All(x=>x==9)&&hit.Arguments.Select(x=>x.RawValue).SequenceEqual(new uint[]{0x3F5,1,0x3ED,0x3EE,5,0x195,0x1F9,0}),"System hit table");
 }
 internal CanonicalWorkshopSave709(Sys4Vm vm,Sys4Script studio,Sys4Script system,Sys4Script save,Action<Sys4InputSnapshot> stage,Action<string> capture,Func<int> publications,Func<int> denials,Func<int> queries)
 {
  this.vm=vm;this.stage=stage;this.capture=capture;this.publications=publications;this.denials=denials;this.queries=queries;trace=new RouteTrace(vm);
  // ManagedInstruction observes20C before execution. Wait for a later completed
  // publication, as the existing663 driver does; C8 alone can precede the first
  // frame of a newly entered screen.
  observe=(source,i)=>{if(i.Opcode!=0x20C)return;if(ReferenceEquals(source,studio))studioPublication=publications();else if(ReferenceEquals(source,system))systemPublication=publications();else if(ReferenceEquals(source,save))savePublication=publications();};
  vm.ManagedInstruction+=observe;
 }
 private int L(uint k)=>vm.TryGetLocalInteger(k,out var v)?v:0;
 private int G(uint k)=>vm.TryGetGlobalInteger(k,out var v)?v:0;
 private void Event(string s){Events.Add(s);Logged?.Invoke(s);}
 private static bool Idle(Sys4VmTrace t,string name,int offset)=>t.ActiveScriptName==name&&CanonicalRoutePass570.IsAuthoredShortSleep(t,offset);
 private bool Studio(Sys4VmTrace t)=>Idle(t,"STUDIO.BIN",0x10C0);
 private bool System(Sys4VmTrace t)=>Idle(t,"STUDIO5.BIN",0x1C8);
 private bool Save(Sys4VmTrace t)=>Idle(t,"SAVE.BIN",0xB0C);
 private void Click(int entry,int kind)
 {
  pointer=kind==0?CanonicalWorkshop674.Point(L,entry,0,0xCC,4,0x68,0x25C):kind==1?CanonicalWorkshop674.Point(L,entry,1,5,0x195,0x1F9,0):CanonicalWorkshop674.Point(L,entry,7,0x6F,0x0B,0x3D,0x137);
  click=new RouteTableClick("Save709 phase"+phase+" row"+entry,pointer,entry,1,stage);publication=publications();mark=trace.Count;click.Step(vm,trace,passes,false);
  if(kind==2&&entry>=10&&entry<=30){pagePending=true;pageQueries=queries();}
 }
 private void Census(string name)
 {
  var cutoff=vm.NativeSaveBoundary709.RequireCutoff(vm.NativeInputSlot);
  Event(name+" "+vm.SaveBoundaryCensus709()+" eligibleCutoff="+cutoff);
 }
 private void EmptyRows(){Require(Enumerable.Range(0,10).All(i=>L((uint)(0x272+i))==1),"all10 slots missing on page"+G(0x4F1));}
 internal void Begin(Sys4VmTrace t)
 {Require(Studio(t),"begin at Studio idle");Census("Studio");capture("save709-workshop");phase=1;Click(4,0);}
 private void Close(int next)
 {publication=publications();stage(new Sys4InputSnapshot(true,false,false,false,pointer[0],pointer[1]));mark=trace.Count;phase=next;}
 private bool Published(int observed)=>observed>=publication&&publications()>observed;
 internal void Step(Sys4VmTrace t)
 {
  if(Completed)return;
  if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalMovieStack.IsBlockedHostPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
  Require(++passes<=60000,"bounded route phase="+phase+" script="+t.ActiveScriptName);
  if(click!=null){click.Step(vm,trace,passes);if(!click.Complete)return;click=null;mark=trace.Count;}
  switch(phase)
  {
   case 1:
    if(System(t)&&Published(systemPublication)){capture("save709-system");phase=2;Click(round,1);}break;
   case 2:
    if(Save(t)&&Published(savePublication))
    {
     Require(G(0xFD40F)==round&&queries()>=10,"authored Save/Load mode and listing");EmptyRows();Census(round==0?"Save":"Load");
     capture(round==0?"save709-save":"save709-load");originalPage=G(0x4F1);page=0;pagePending=false;phase=3;
    }break;
   case 3:
    if(Save(t))
    {
     if(page<21){if(G(0x4F1)==page){if(pagePending&&(queries()<pageQueries+10||publications()<=publication))break;pagePending=false;EmptyRows();Event("page PASS mode="+round+" page="+page);page++;}else if(!pagePending)Click(10+page,2);}
     else{page=0;phase=4;}
    }break;
   case 4:
    if(Save(t))
    {
     if(page<forbiddenEntries.Length){denied=denials();deniedPage=G(0x4F1);phase=5;Click(forbiddenEntries[page],2);}
     else if(G(0x4F1)!=originalPage)Click(10+originalPage,2);
     else Close(6);
    }break;
   case 5:
    if(Save(t)){Require(denials()>denied&&G(0x4F1)==deniedPage&&G(0xFD40F)==round,"slot/mode gesture denied entry="+forbiddenEntries[page]);EmptyRows();Event("denied PASS mode="+round+" entry="+forbiddenEntries[page]);page++;phase=4;}break;
   case 6:
    if(Save(t)&&trace.Since(mark,0x108)){stage(new Sys4InputSnapshot(true,false,true,false,pointer[0],pointer[1]));mark=trace.Count;phase=7;}break;
   case 7:
    if(trace.Since(mark,0x108)){stage(new Sys4InputSnapshot(true,false,false,false,pointer[0],pointer[1]));mark=trace.Count;phase=8;}break;
   case 8:
    if(System(t)&&Published(systemPublication))
    {
     Event("listing cancel clean System return PASS mode="+round);
     if(round==0){round=1;phase=2;Click(round,1);}else Close(9);
    }break;
   case 9:
    if(System(t)&&trace.Since(mark,0x108)){stage(new Sys4InputSnapshot(true,false,true,false,pointer[0],pointer[1]));mark=trace.Count;phase=10;}break;
   case 10:
    if(trace.Since(mark,0x108)){stage(new Sys4InputSnapshot(true,false,false,false,pointer[0],pointer[1]));mark=trace.Count;phase=11;}break;
   case 11:
    if(Studio(t)&&Published(studioPublication)){Census("returned Studio");capture("save709-return");Event("Workshop System Save/Load all42 pages,10 denied gestures and clean return PASS; no persistence enabled");Completed=true;Dispose();}break;
  }
 }
 public void Dispose(){trace.Detach();vm.ManagedInstruction-=observe;}
}
}
