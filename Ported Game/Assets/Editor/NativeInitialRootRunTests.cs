using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeInitialRootRunTests
{
 internal static void Run(string root,string output)
 {
  var header=Sys4Header.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/OpcodeCensus/Corpus/Archive/SYSTEM4.BIN")));
  var checks=0;void Check(bool yes,string why){checks++;if(!yes)throw new InvalidOperationException("Native initial root run: "+why);}
  foreach(var pair in new[]{("LOGO.BIN",25),("OP.BIN",8)}){
   var bytes=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/OpcodeCensus/Corpus/Archive",pair.Item1));
   Check(bytes.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1",pair.Item1))),"effective opening script equals immutable Readable bytes");
   var parsed=Sys4ScriptParser.Parse(bytes);Check(parsed.Instructions.Count==pair.Item2,"complete opening script framing matches Readable census");
   foreach(var command in parsed.Instructions){if(command.Opcode is 0x20f or 0x210 or 0x211)Check(command.ArgumentCount==(command.Opcode==0x20f?3:1),"native movie family arity is structural only");}
  }
  var vm=new Sys4Vm();vm.EnableNativeInputBankShadow();vm.InitializeNativeInitialRootRun();var rng=vm.RandomState;
  Sys4VmTrace Run(uint op,params Sys4Argument[] args){vm.StartRootScript(new Sys4Script(header,new[]{new Sys4Instruction(60,op,"entry-query-fixture",args)},64+args.Length*8),"ENTRY_QUERY_FIXTURE.BIN");return vm.StepFrame(1);}
  Check(vm.TryReadNativeInitialRootRun(out var initial)&&initial==1,"native constructor flag owned before execution");
  var duplicate=false;try{vm.InitializeNativeInitialRootRun();}catch(InvalidOperationException){duplicate=true;}Check(duplicate,"engine owner cannot be reinitialized");
  foreach(var outputOperand in new[]{new Sys4Argument(3,77),new Sys4Argument(9,77)}){
   Check(Run(0x130,outputOperand).FrameExecutedInstructionCount==1&&vm.EntryControlState.Progress==3,"native query writes resolved output at progress3");
   Check(outputOperand.Type==3?vm.TryGetGlobalInteger(77,out var value)&&value==1:vm.TryGetLocalInteger(77,out var local)&&local==1,"global/local destination equals native flag");
  }
  Check(Run(0x130,new Sys4Argument(0,0)).StopReason==Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==3&&vm.TryReadNativeInitialRootRun(out initial)&&initial==1,"invalid destination preserves flag after native progress publication");
  Check(Run(0x130).StopReason==Sys4VmStopReason.InvalidOperand,"malformed query rejects");
  Check(Run(9).StopReason==Sys4VmStopReason.InvalidOperand&&!vm.EngineResetRequested&&vm.EngineResetRequestCount==0&&vm.TryReadNativeInitialRootRun(out initial)&&initial==1,"unrecovered full reset cannot use legacy teardown or clear only flag");
  var absent=new Sys4Vm();absent.StartRootScript(new Sys4Script(header,new[]{new Sys4Instruction(60,0x130,"unowned-entry-query",new[]{new Sys4Argument(3,77)})},72),"UNOWNED_ENTRY_QUERY.BIN");Check(absent.StepFrame(1).StopReason==Sys4VmStopReason.UnsupportedOpcode&&!absent.TryGetGlobalInteger(77,out _),"uninitialized owner stays unsupported");
  var late=new Sys4Vm();late.EnableNativeInputBankShadow();late.StartRootScript(new Sys4Script(header,new[]{new Sys4Instruction(60,2,"complete",Array.Empty<Sys4Argument>())},64),"LATE_ENTRY_FIXTURE.BIN");late.StepFrame(1);var rejected=false;try{late.InitializeNativeInitialRootRun();}catch(InvalidOperationException){rejected=true;}Check(rejected,"late attachment cannot overwrite engine lifetime");
  Check(vm.RandomState==rng&&vm.NativeInputSlot==0,"query/error/fixture root restart preserve RNG/caller and native flag");
  File.WriteAllText(Path.Combine(output,"native-initial-root-run352-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"scope\":\"Constructor1/query/output/progress/lifetime and guarded incomplete reset; no complete reset/load/factory/native timing acceptance\"}");
 }
}
