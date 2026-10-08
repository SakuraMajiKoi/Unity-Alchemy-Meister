using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeScriptPreloadTests
{
 internal static void Run(string root,string output,Sys4Vm vm)
 {
  var header=Sys4Header.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/OpcodeCensus/Corpus/Archive/SYSTEM4.BIN")));
  var checks=0;void Check(bool yes,string why){checks++;if(!yes)throw new InvalidOperationException("Native script preload: "+why);}
  Sys4Argument L(int value)=>new Sys4Argument(0,unchecked((uint)value));
  //Explicit synthetic fixture resource, not an original asset identifier.
  const int resource=349000,slot=39;
  var body=new Sys4Script(header,new[]{new Sys4Instruction(60,0x50,"fixture-local-increment",new[]{new Sys4Argument(9,0),new Sys4Argument(9,0),L(1)}),new Sys4Instruction(88,5,"fixture-return",Array.Empty<Sys4Argument>())},92);
  var resolved=new Sys4ResolvedScript(resource,"PRELOAD_LOCAL_FIXTURE.BIN",body);
  var debuggerCalls=0;
  vm.AttachNativeScriptPreloader(new Sys4NativeScriptLoadGuard(Sys4NativeConstructorRandom.Prepare(1000),()=>{debuggerCalls++;return 0;}));
  vm.PrepareNativeScriptPreload(slot,resolved);vm.PrepareNativeScriptPreload(slot,resolved);
  Sys4VmTrace Run(uint op,params Sys4Argument[] args){var end=64+8*args.Length;vm.StartRootScript(new Sys4Script(header,new[]{new Sys4Instruction(60,op,"preload-fixture",args),new Sys4Instruction(end,2,"fixture-complete",Array.Empty<Sys4Argument>())},end+4),"PRELOAD_FIXTURE.BIN");return vm.StepFrame(10);}
  var rng=vm.RandomState;var calls=debuggerCalls;var previousActivations=vm.NativeContextActivationCount;var previousReturns=vm.NativeContextReturnCount;
  Check(Run(6).StopReason==Sys4VmStopReason.InvalidOperand&&debuggerCalls==calls,"malformed preload rejects before debugger query");
  var first=Run(6,new Sys4Argument(12,0),L(slot));var both=Run(6,new Sys4Argument(12,0),new Sys4Argument(13,0));
  Check(first.StopReason==Sys4VmStopReason.InvalidOperand&&both.StopLabel==first.StopLabel&&vm.EntryControlState.Progress==5,"resource read precedes context read after native guard/progress5");
  Check(Run(6,L(resource),L(40)).StopReason==Sys4VmStopReason.InvalidOperand&&vm.NativePreloadCount==0,"native upper slot rejection before allocation; partial failure owner remains scoped");
  foreach(var target in new[]{-1,0})Check(Run(6,L(resource),L(target)).StopReason==Sys4VmStopReason.UnsupportedOpcode&&vm.NativePreloadCount==0,"unrecovered negative/active-slot replacement remains unsupported");
  Check(Run(6,L(resource+1),L(slot)).StopReason==Sys4VmStopReason.UnsupportedOpcode&&vm.NativePreloadCount==0,"unprepared resource cannot invoke active resolver/allocation");
  var unloaded=Run(8,L(38));Check(unloaded.StopReason==Sys4VmStopReason.InvalidOperand&&unloaded.StopLabel.Contains("10005")&&vm.EntryControlState.Progress==3&&vm.NativeInputSlot==0,"native8 unloaded slot rejects before lazy resolution and restores caller");
  Check(Run(6,L(resource),L(slot)).StopReason==Sys4VmStopReason.Completed&&vm.NativePreloadCount==1&&vm.NativeInputSlot==0&&vm.NativeContextActivationCount==previousActivations,"preload returns caller without executing body");
  Check(vm.TryReadPreloadedContext(slot,out var id,out var parent,out var progress,out var restore,out var historyFirst,out var historyLast)&&id==resource&&parent==0&&progress==0&&restore==0&&historyFirst==-1&&historyLast==-1,"native load metadata exactly initialized");
  Check(!vm.TryReadPreloadedLocalInteger(slot,0,out _),"new bank has no authored writes");
  for(var count=1;count<=2;count++){
   var trace=Run(8,L(slot));Check(trace.StopReason==Sys4VmStopReason.Completed&&trace.FrameExecutedInstructionCount==4&&vm.NativeInputSlot==0&&vm.ActiveNativeContextId==null,"loaded context activation/return without lazy resolver");
   Check(vm.TryReadPreloadedLocalInteger(slot,0,out var value)&&value==count,"native8 restarts PC while retaining local bank");
  }
  Check(vm.NativeInputCallbacks.Register(slot,5,60),"fixture callback in loaded slot");
  Check(Run(6,L(resource),L(slot)).StopReason==Sys4VmStopReason.Completed&&vm.NativePreloadCount==2&&!vm.TryReadPreloadedLocalInteger(slot,0,out _)&&vm.NativeInputCallbacks.Target(slot,5)==-1,"replacement consumes fresh bank and native callback disposal");
  Check(Run(8,L(slot)).StopReason==Sys4VmStopReason.Completed&&vm.TryReadPreloadedLocalInteger(slot,0,out var replaced)&&replaced==1,"replacement starts clean decoded-zero local bank");
  Check(Run(6,L(resource),L(slot)).StopReason==Sys4VmStopReason.UnsupportedOpcode&&vm.NativePreloadCount==2,"exhausted context occurrence pool cannot allocate fallback");
  Check(vm.RandomState==rng&&vm.NativeInputSlot==0&&vm.NativeContextReturnCount==previousReturns+3&&vm.NativeContextActivationCount==previousActivations+3,"loader/activation/return preserve game RNG and caller owner");
  File.WriteAllText(Path.Combine(output,"native-script-preload349-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"loads\":2,\"activations\":3,\"returns\":3,\"scope\":\"Synthetic same-VM prepared load/local persistence/replacement/callback/error guards; incomplete native failure/active-negative-slot/full boot/save/timing/gameplay ownership\"}");
 }
}
