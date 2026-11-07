using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Stock708Audit
{
 internal static void Run(string root,string output)
 {
  Directory.CreateDirectory(output);
  var raw=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var vfs=Sys4CanonicalRegisteredSources.Read(raw).Guard(raw);
  foreach(var name in new[]{"SHINIT.BIN","SHOP.BIN","DEBUGAM.BIN","DEBUGMAP.BIN","INIT2.BIN","TOWN.BIN","SELBOMB.BIN"})
  {
   var bytes=vfs.ReadAllBytes(name);var script=Sys4ScriptParser.Parse(bytes);
   var sha=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
   File.WriteAllText(Path.Combine(output,name+".numeric.json"),JsonSerializer.Serialize(new{sha256=sha,instructions=script.Instructions.Select(i=>new{at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})})}));
   Console.WriteLine(name+" "+sha+" instructions="+script.Instructions.Count);
  }
  // Execute only this numeric initializer in isolated VMs. The test inputs
  // derive from its minimum authored rank gate and DEBUGAM's literal value;
  // none are written to a live development session.
  var init=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SHINIT.BIN"));
  var debug=Sys4ScriptParser.Parse(vfs.ReadAllBytes("DEBUGAM.BIN"));
  var gates=init.Instructions.Where(i=>i.Opcode==0x5F&&i.Argument(1).Type==3&&i.Argument(1).RawValue==0x7EA49).ToArray();
  var minimum=gates.Min(i=>(int)i.Argument(2).RawValue);
  var full=debug.Instructions.Single(i=>i.Opcode==0x55&&i.Argument(0).Type==3&&i.Argument(0).RawValue==0x7EA49);
  var writes=init.Instructions.Where(i=>i.Opcode==0x55&&i.Argument(0).Type==3).Select(i=>(uint)i.Argument(0).RawValue).ToArray();
  var cases=new List<object>();
  foreach(var value in new[]{minimum-1,(int)full.Argument(1).RawValue})
  {
   var vm=new Sys4Vm();vm.SetGlobalInteger(0x7EA49,value);
   var trace=vm.Run(init);
   if(trace.StopReason!=Sys4VmStopReason.Completed)throw new Exception("SHINIT isolated initializer did not complete");
   var populated=writes.Where(k=>vm.TryGetGlobalInteger(k,out var item)&&item!=0).ToArray();
   if(populated.Length!=(value<minimum?0:gates.Length))throw new Exception("SHINIT authored eligibility mismatch");
   cases.Add(new{gateValue=value,populated=populated.Length,cells=populated.Select(k=>{vm.TryGetGlobalInteger(k,out var item);return new{cell=k,item};})});
  }
  File.WriteAllText(Path.Combine(output,"stock-gates.json"),JsonSerializer.Serialize(new{status="PASS",checks=4,minimum,debugMapFull=(int)full.Argument(1).RawValue,cases,scope="Isolated effective numeric SHINIT execution only; live Workshop Shop gate value and initializer reachability remain separate."}));
  File.WriteAllText(Path.Combine(output,"stock-source.json"),JsonSerializer.Serialize(new{status="PASS",scope="Effective guarded base VFS numeric metadata only; strings redacted, no script execution or asset decoding. Appended SHINIT variants require separate namespace identity."}));
 }
}
