using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Enhance705Audit
{
 internal static void Run(string root,string output)
 {
  var raw=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var admission=Sys4CanonicalRegisteredSources.Read(raw);var vfs=admission.Guard(raw);
  var report=new List<object>();
  foreach(var name in new[]{"STUDIO.BIN","STUDIO1.BIN","STUDIO2.BIN","STUDIO3.BIN","STUDIO4.BIN","STUDIO5.BIN","ENHANCE.BIN","SELGEM.BIN","SELSEWUP.BIN","COINIT.BIN","AFINIT.BIN","CALCARM.BIN","SETARMSTATE.BIN"})
  {
   var e=vfs.Resolve(name);var bytes=e.ReadAllBytes();var hash=Convert.ToHexString(SHA256.HashData(bytes));var sc=Sys4ScriptParser.Parse(bytes);
   var matches=Directory.EnumerateFiles(Path.Combine(root,"Doc/Readable_BIN_Files"),name,SearchOption.AllDirectories).Select(p=>new{path=Path.GetRelativePath(root,p).Replace('\\','/'),sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)))}).ToArray();
   if(!matches.Any(x=>x.sha256==hash))throw new Exception("Effective/Readable mismatch: "+name);
   var calls=sc.Instructions.Where(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>new{at=i.ByteOffset,id=i.Argument(0).RawValue,name=raw.GetNumericLogicalId(unchecked((int)i.Argument(0).RawValue))}).ToArray();
   var data=new{name,sha256=hash,readable=matches,instructions=sc.Instructions.Select(i=>new{at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})}),calls,scope="Numeric UI/control/table metadata only. String operands redacted; no scene, media, voices, original process or writes to reference files."};
   File.WriteAllText(Path.Combine(output,name+".numeric.json"),JsonSerializer.Serialize(data));report.Add(new{name,sha256=hash,instructions=sc.Instructions.Count,calls});
  }
  File.WriteAllText(Path.Combine(output,"source-index.json"),JsonSerializer.Serialize(new{status="PASS_METADATA_ONLY",scripts=report},new JsonSerializerOptions{WriteIndented=true}));
 }
}
