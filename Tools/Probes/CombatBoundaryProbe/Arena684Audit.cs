using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Arena684Audit
{
 internal static void Run(string root,string output)
 {
  Directory.CreateDirectory(output);var raw=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));var vfs=Sys4CanonicalRegisteredSources.Read(raw).Guard(raw);
  foreach(var name in new[]{"ARENA.BIN","ORGANIZE.BIN","BUNKI.BIN","UNITECH.BIN","FIELD.BIN"})
  {
   var bytes=vfs.ReadAllBytes(name);var patch=Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch",name);var readable=File.Exists(patch)?patch:Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1",name);
   if(name=="UNITECH.BIN")readable=Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched",name);
   if(!SHA256.HashData(bytes).SequenceEqual(SHA256.HashData(File.ReadAllBytes(readable))))throw new Exception("Arena684 effective/Readable mismatch "+name);
   var script=Sys4ScriptParser.Parse(bytes);File.WriteAllText(Path.Combine(output,name+".numeric.json"),JsonSerializer.Serialize(new{sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),instructions=script.Instructions.Select(i=>new{at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})})}));
  }
  Console.WriteLine("Arena684 effective/Readable numeric audit PASS; string operands redacted");
 }
}
