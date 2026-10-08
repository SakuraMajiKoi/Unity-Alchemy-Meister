using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Kamidori.Legacy;
internal static class NativeStartupParserRecovery
{
 internal static void Run(string workspace,string destination)
 {
  var root=Path.GetFullPath(workspace);var output=Path.GetFullPath(destination);if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||Directory.Exists(output))throw new InvalidOperationException("Fresh workspace evidence required");Directory.CreateDirectory(output);
  var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  using var audit=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeStartup324Dependencies/repeat-0/native-startup-instructions324.json")));
  var checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("Native startup parser: "+why);}
  var reports=new List<object>();
  foreach(var fact in audit.RootElement.GetProperty("scripts").EnumerateArray()){
   var name=fact.GetProperty("script").GetString()!;var data=vfs.ReadAllBytes(name);var digest=Convert.ToHexString(SHA256.HashData(data));Check(digest==fact.GetProperty("effective").GetProperty("sha256").GetString(),"exact effective324 identity");
   var script=Sys4ScriptParser.Parse(data);Check(script.Instructions.Count==fact.GetProperty("instructionCount").GetInt32()&&script.InstructionDataEnd==fact.GetProperty("instructionEnd").GetInt32(),"full structural instruction framing");
   foreach(var i in script.Instructions){Check(Sys4Header.ReadU32(data,i.ByteOffset)==i.Opcode,"actual opcode word");for(var n=0;n<i.ArgumentCount;n++)Check(Sys4Header.ReadU32(data,i.ByteOffset+4+8*n)==i.Arguments[n].Type&&Sys4Header.ReadU32(data,i.ByteOffset+8+8*n)==i.Arguments[n].RawValue,"all exact operand words");}
   var layouts=script.Instructions.Where(i=>i.Opcode==0x70).ToArray();foreach(var i in layouts)Check(i.ArgumentCount==5&&i.Label=="define-adv-text-layout","native70 structural interface");
   reports.Add(new{script=name,sha256=digest,instructions=script.Instructions.Count,end=script.InstructionDataEnd,layoutCount=layouts.Length});
   if(name=="SYSTEM4.BIN"){
    var vm=new Sys4Vm();vm.StartRootScript(script,name);var trace=vm.StepFrame(1000);Check(trace.StopReason==Sys4VmStopReason.UnsupportedOpcode&&trace.StopOpcode==0x70&&trace.StopByteOffset==112,"exact native ADV runtime remains honest unsupported gate after native1CA recovery");
    var first=layouts[0];Check(first.ByteOffset==112,"actual first unrecovered ADV owner");
   }
  }
  File.WriteAllText(Path.Combine(output,"native-startup-parser333.json"),JsonSerializer.Serialize(new{status="PASS_NATIVE_STARTUP_STRUCTURAL_PARSE",checks,reports,scope="Complete effective SYSTEM4 and patched TITLE structural framing/all operand words agree with independent324 audit. Native70 arity5 parsed; runtime ADV owner remains unsupported, no native execution or clock/producer adoption."}));
 }
}
