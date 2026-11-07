#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Opt-in input-only Arena diagnostic. Reuses the source-proven FIELD keyboard,
// SELBOMB type0 and SELACT Engage contracts of CanonicalFieldBattleRoute.
internal sealed class CanonicalArenaExchange684:IDisposable
{
 private readonly Sys4Vm vm;private readonly RouteTrace trace;private readonly Sys4NativeDeviceInput keys;private readonly Sys4NativeRecordRegistry registry;
 private readonly Action<Sys4InputSnapshot> stage;private readonly Action<string> capture,log;private readonly Dictionary<Sys4Script,int> scriptIds=new();
 private readonly List<int> choiceIds=new();private int revision=-1,commands;private string lastChoice="";private bool selactSeen,sawBattle,disposed;private int state;private RouteTableClick? click;private RouteFieldKeys? move;private RouteKeySequence? select,reward,mes;
 private readonly HashSet<int> inputTrace708=new();private readonly HashSet<string> callTrace708=new();private int selectEvents708;private bool selectedTrace708,autoCommand708;private readonly Sys4Script commandSource708;private readonly uint autoCommandGlobal708;
 internal bool Complete{get;private set;}
 internal CanonicalArenaExchange684(Sys4Vm vm,RouteTrace trace,Sys4NativeDeviceInput keys,Sys4NativeRecordRegistry registry,IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Action<Sys4InputSnapshot> stage,Action<string> capture,Action<string> log)
 {
  this.vm=vm;this.trace=trace;this.keys=keys;this.registry=registry;this.stage=stage;this.capture=capture;this.log=log;
  foreach(var pair in scripts)scriptIds[pair.Value.Script]=pair.Key;
  commandSource708=scripts.Values.Single(s=>s.LogicalId=="SELBOMB.BIN").Script;
  if(!commandSource708.TryGetInstruction(0x128,out var auto708)||auto708.Opcode!=0x55||auto708.ArgumentCount!=2||auto708.Argument(0).Type!=3||auto708.Argument(1).Type!=0||auto708.Argument(1).RawValue!=0||!commandSource708.TryGetInstruction(0x39E8,out var cleanup708)||cleanup708.Opcode!=0x1F7)
   throw new InvalidOperationException("Arena708 authored SELBOMB sole-command selection contract changed");
  autoCommandGlobal708=auto708.Argument(0).RawValue;
  vm.ManagedInstruction+=Observe;
 }
 private int G(uint k)=>vm.TryGetGlobalInteger(k,out var v)?v:0;
 private int L(int k)=>vm.TryGetLocalInteger((uint)k,out var v)?v:0;
 private void Observe(Sys4Script source,Sys4Instruction i)
 {
  //128 is integer-kernel work, invisible to ManagedInstruction. Observe its
  //non-kernel cleanup destination with the actual authored entry predicate
  //and committed command value; never disable the kernel for this fixture.
  if(state>0&&ReferenceEquals(source,commandSource708)&&i.ByteOffset==0x39E8&&L(0x413)==0&&(L(0x417)<=1||L(0x417)==2&&L(0x415)==6)&&vm.TryGetGlobalInteger(autoCommandGlobal708,out var autoValue708)&&autoValue708==0)
  {
   if(L(0x417)<1||L(0x414)!=0||L(0x418)!=0)throw new InvalidOperationException("Arena708 auto-selected command is not enabled Move/Attack");
   autoCommand708=true;log("Arena708 authored sole-command auto-selection global="+autoCommandGlobal708.ToString("X")+" commandCount="+L(0x417)+" type="+L(0x414));
  }
  if(state>0&&i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0&&callTrace708.Add((scriptIds.TryGetValue(source,out var site708)?site708:-1)+":"+i.ByteOffset))
   log("Arena708 literal call source="+(scriptIds.TryGetValue(source,out var caller708)?caller708:-1)+" at="+i.ByteOffset.ToString("X")+" resource="+i.Argument(0).RawValue+" mode="+G(0x428A));
  if(state==1&&scriptIds.TryGetValue(source,out var inputScript708)&&inputScript708==17735&&
     (i.Opcode is 0x108 or 0x109 or 0x10D or 0xFF or 0x100 or 0x12E or 0x135 or 0x136)&&inputTrace708.Add(i.ByteOffset))
  {
   vm.InputState.ReadPosition(out var x708,out var y708);
   log("Arena708 input at="+i.ByteOffset.ToString("X")+" op="+i.Opcode.ToString("X")+" locals="+string.Join(",",Enumerable.Range(0x2F49,0x13).Select(k=>k.ToString("X")+":"+L(k)))+" pointer="+x708+","+y708+" snapshotLeft="+vm.InputState.PhysicalLeftButtonDown+" held="+keys.ReadHeldActionMask()+" raw="+keys.ReadRawMouseHeldMask()+" actionCount="+vm.InputState.NativeActionCount+" pending="+vm.NativeInputCallbacks?.PendingMask);
  }
  if(i.Opcode!=0x20C)return;
  if(revision!=registry.StructuralRevision)
  {
   revision=registry.StructuralRevision;choiceIds.Clear();
   for(var n=0;n<registry.Count;n++){var id=registry.IdAt(n);if(id>=60100)break;if(id>=60000)choiceIds.Add(id);}
  }
  // BUNKI2F1C erases60000/100. Numeric flags/source only, including fill records.
  var cells=string.Join(";",choiceIds.Select(id=>{var r=registry.RequireExisting(id);return id+":"+r.Word(0).ToString("X")+":"+r.Word(4);}));
  var sid=scriptIds.TryGetValue(source,out var id0)?id0:-1;var signature=sid+":"+cells;
  if(signature!=lastChoice){lastChoice=signature;log("Arena684 choice records before20C observedUtc="+DateTime.UtcNow.ToString("O")+" script="+sid+" offset="+i.ByteOffset.ToString("X")+" records="+cells);}
 }
 internal void Step(Sys4VmTrace t,int passes)
 {
  bool At(string s,int o)=>t.ActiveScriptName==s&&CanonicalRoutePass570.IsAuthoredShortSleep(t,o);
  if(t.ActiveScriptName=="BTL.BIN"&&!sawBattle){sawBattle=true;log("Arena684 actual BTL entry");}
  if(sawBattle&&At("FIELD.BIN",0x5284)){capture("arena684-exchange-return");log("Arena684 exchange FIELD return PASS");Complete=true;Dispose();return;}
  if(t.ActiveScriptName=="SELACT.BIN")selactSeen=true;
  if(click!=null){click.Step(vm,trace,passes);if(click.Complete)click=null;return;}
  if(select!=null&&!select.Complete){select.Step(vm,trace,passes);for(;selectEvents708<select.Events.Count;selectEvents708++)log("Arena708 key "+select.Events[selectEvents708]);return;}
  if(reward!=null&&!reward.Complete){reward.Step(vm,trace,passes);return;}
  if(At("REWARD.BIN",0x344)){reward=new RouteKeySequence("Arena684 reward dismissal",new[]{4},keys,0x269);reward.Step(vm,trace,passes);return;}
  if(mes!=null&&!mes.Complete){mes.Step(vm,trace,passes);return;}
  if(At("MES.BIN",0x1548)){mes=new RouteKeySequence("Arena684 message dismissal",new[]{4},keys,7);mes.Step(vm,trace,passes);return;}
  if(move!=null&&!move.Complete){move.Step(vm,trace,passes);return;}
  if(At("SELACT.BIN",0x58C)&&L(1)>0&&L(7)>L(6))
  {
   var p=new[]{L(0x196)+(L(6)+L(7))/2,L(0x1FA)+(L(8)+L(9))/2};click=new RouteTableClick("Arena684 SELACT Engage",p,0,1,stage);click.Step(vm,trace,passes);return;
  }
  if(sawBattle)return;
  if(At("SELBOMB.BIN",0x8C0)&&state==1)
  {
   if(L(0x417)<1||L(0x414)!=0||L(0x418)!=0)throw new InvalidOperationException("Arena684 first SELBOMB command is not enabled type0");
   var p=CanonicalWorkshop674.Point(k=>L((int)k),8,1,5,0x195,0x1F9,0);click=new RouteTableClick("Arena684 Move/Attack",p,8,1,stage);click.Step(vm,trace,passes);state=2;return;
  }
  if(!At("FIELD.BIN",0x5284))return;
  if(state==1&&select?.Complete==true&&autoCommand708)
  {
   if(!vm.TryGetGlobalInteger(autoCommandGlobal708,out var command708)||command708!=0)throw new InvalidOperationException("Arena708 auto-selected command did not commit");
   state=2;log("Arena708 authored command0 returned directly to FIELD; no menu wait required");
  }
  if(state==1&&select?.Complete==true&&!selectedTrace708)
  {
   selectedTrace708=true;var selected708=G(0x538C2);var x708=G(0x60CE0+(uint)selected708);var y708=G(0x60D12+(uint)selected708);
   log("Arena708 after keys mode="+G(0x428A)+" actor="+selected708+" grid="+L(0x40CD+y708*27+x708)+" actorFlags="+G(0x53C16+(uint)selected708)+" side="+G(0x60CAE+(uint)selected708)+" lock="+L(0x2F5A)+" focus="+L(0x2F57)+" ready="+L(0x2F60));
  }
  if(state==2)
  {
   if((G(0x428A)&0x1F00)!=0)throw new InvalidOperationException("Arena684 unsupported FIELD movement mode");
   var actor=G(0x538C2);var ax=G(0x60CE0+(uint)actor);var ay=G(0x60D12+(uint)actor);
   var foes=Enumerable.Range(0,50).Where(i=>i!=actor&&(G(0x53C16+(uint)i)&1)!=0&&G(0x60CAE+(uint)i)!=G(0x60CAE+(uint)actor)).Select(i=>new[]{G(0x60CE0+(uint)i),G(0x60D12+(uint)i)}).ToArray();
   if(foes.Length==0)throw new InvalidOperationException("Arena684 no active opposing participant");
   var entries=Enumerable.Range(L(0x5338),Math.Max(0,L(0x2EE4)-L(0x5338))).Select(q=>new{q,k=L(0x4B68+q)}).Where(x=>x.k>=0).Select(x=>new{x.q,c=new[]{L(0x467F+x.k),L(0x48F0+x.k)}}).ToArray();
   var targets=entries.Where(x=>(x.c[0]!=ax||x.c[1]!=ay)&&(L(0x40CD+x.c[1]*27+x.c[0])&15)!=0).OrderBy(x=>foes.Min(f=>Math.Abs(f[0]-x.c[0])+Math.Abs(f[1]-x.c[1]))).ThenBy(x=>x.q).Select(x=>x.q).ToArray();
   if(targets.Length==0)throw new InvalidOperationException("Arena684 no native reachable movement/attack target");
   selactSeen=false;move=new RouteFieldKeys("Arena684 approach",targets,entries.ToDictionary(x=>x.q,x=>x.c),keys,v=>{var a=G(0x538C2);return new[]{G(0x60CE0+(uint)a),G(0x60D12+(uint)a)};});move.attackEntered=_=>selactSeen;state=3;log("Arena684 approach actor="+actor+" at="+ax+","+ay+" targets="+string.Join(",",targets));return;
  }
  if(state==0||state==3&&move!=null&&move.Complete)
  {
   if(++commands>12)throw new InvalidOperationException("Arena684 bounded twelve actor commands without BTL");
   // FIELD inverse hit mapping, same source contract as MapEntries in the
   // canonical battle route. Entry22 is tutorial-specific, not universal.
   var actor=G(0x538C2);var ax=G(0x60CE0+(uint)actor);var ay=G(0x60D12+(uint)actor);
   var hits=Enumerable.Range(L(0x5338),Math.Max(0,L(0x2EE4)-L(0x5338))).Where(q=>{var k=L(0x4B68+q);return k>=0&&L(0x467F+k)==ax&&L(0x48F0+k)==ay;}).ToArray();
   var hasLock=vm.TryGetLocalInteger(0x2F5A,out var inputLock);log("Arena684 actor selection actor="+actor+" at="+ax+","+ay+" hits="+string.Join(",",hits)+" first="+L(0x5338)+" count="+L(0x2EE4)+" mode="+G(0x428A)+" lock="+(hasLock?inputLock.ToString():"unwritten")+" focus="+L(0x2F57)+" keyPolls="+keys.HeldPollCount+" edges="+keys.QueuedKeyboardEdges);
   if(hits.Length!=1)throw new InvalidOperationException("Arena684 focused actor lacks one inverse FIELD hit");
   // FIELD 5D7C dispatches keyboard actions. Action5 (6A6C) selects the
   // next authored actor; action4 (6BAC) confirms it. The existing native
   // battle route uses this pair after every STAGEROUND. RouteKeySequence
   // waits for FIELD's own 2F5A release before pressing either action.
   // A pointer move at the initial lock1 boundary can instead begin map drag.
   autoCommand708=false;selectedTrace708=false;selectEvents708=0;select=new RouteKeySequence("Arena708 native actor selection",new[]{5,4},keys,freshHeldPoll:true);
   select.Step(vm,trace,passes);state=1;log("Arena684 actor command="+commands+" actor="+actor+" selection=authored-keyboard");

  }
 }
 public void Dispose(){if(disposed)return;disposed=true;vm.ManagedInstruction-=Observe;keys.CaptureVirtualKeyLevels(_=>false);}
}
}
