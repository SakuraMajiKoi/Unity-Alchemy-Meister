using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class Opcode707Tests
{
 internal static void Run(string root,string output)
 {
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var header=Sys4ScriptParser.Parse(vfs.ReadAllBytes("ENHANCE.BIN")).Header;
  int checks=0;void Check(bool b,string why){checks++;if(!b)throw new Exception("Opcode707 "+why);}
  Sys4Argument A(uint type,uint v)=>new(type,v);
  Sys4Script Make(bool invalid=false)
  {
   var rows=new List<Sys4Instruction>();int at=60;
   void Add(uint op,params Sys4Argument[] args){rows.Add(new Sys4Instruction(at,op,"numeric-fixture",args));at+=4+args.Length*8;}
   Add(0x55,A(3,1),A(0,7));Add(0x50,A(3,2),A(3,1),A(0,5));if(invalid)Add(uint.MaxValue);else Add(2);return new Sys4Script(header,rows,at);
  }
  var folder=Path.Combine(output,"counters");Directory.CreateDirectory(folder);var audit=new Sys4OpcodeAudit707(folder);
  var observed=new Sys4Vm{OpcodeAudit707=audit};var baseline=new Sys4Vm();var script=Make();
  // Explicit synthetic existing-cell case: first insertion can correctly fall
  // back before a dense buffer exists, which does not exercise kernel telemetry.
  foreach(var vm in new[]{observed,baseline}){vm.SetGlobalInteger(0,0);vm.SetGlobalInteger(1,0);vm.SetGlobalInteger(2,0);}
  var x=observed.Run(script);var y=baseline.Run(script);
  Check(x.StopReason==y.StopReason,"same terminal reason");Check(observed.CaptureGlobalDataSnapshot().Integers.SequenceEqual(baseline.CaptureGlobalDataSnapshot().Integers),"same values/presence/insertion order");
  Check(observed.NativeIntegerInstructionCount==baseline.NativeIntegerInstructionCount,"kernel instruction path unchanged");Check(Sys4NativeIntegerKernel.Available&&observed.NativeIntegerInstructionCount==2,"actual native kernel retained available="+Sys4NativeIntegerKernel.Available+" instructions="+observed.NativeIntegerInstructionCount+" calls="+observed.NativeIntegerCallCount);
  audit.Flush();var first=File.ReadAllBytes(Path.Combine(folder,"opcode707-0001.json"));var d=JsonDocument.Parse(first).RootElement;
  Check(d.GetProperty("managedSucceeded").GetProperty("002").GetInt64()==1,"managed return success counted");Check(d.GetProperty("kernelInstructions").GetInt64()==2,"kernel aggregate actual count");
  Check(d.GetProperty("kernelEntryLowerBounds").GetProperty("055").GetInt64()==1,"entry lower bound only");Check(!d.GetProperty("managedSucceeded").TryGetProperty("050",out _),"kernel internal arithmetic not invented as managed coverage");
  var refused=new Sys4Vm{OpcodeAudit707=audit};Check(refused.Run(Make(true)).StopReason==Sys4VmStopReason.UnsupportedOpcode,"unsupported terminal retained");audit.Flush();
  Check(File.ReadAllBytes(Path.Combine(folder,"opcode707-0001.json")).SequenceEqual(first),"prior snapshot immutable");
  var last=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(folder,"opcode707-0002.json"))).RootElement;
  Check(last.GetProperty("managedRefused").GetProperty("FFFFFFFF").GetInt64()==1,"refused opcode retained");Check(!last.GetProperty("managedSucceeded").TryGetProperty("FFFFFFFF",out _),"refusal not success");
  File.WriteAllText(Path.Combine(output,"opcode-policy.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Synthetic canonical-VM telemetry parity/refusal/lower-bound/immutable-snapshot tests; actual native integer kernel required. No source-script execution, graphics, game state injection or native semantics acceptance."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
