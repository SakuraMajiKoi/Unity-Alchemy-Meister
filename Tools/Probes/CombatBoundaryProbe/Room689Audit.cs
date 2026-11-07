using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class Room689Audit
{
 internal static void Run(string root,string output)
 {
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var names=new[]{"ROOM.BIN","CGMODE.BIN","HMODE.BIN","MMODE.BIN","HOSOKU.BIN","EUSHMES.BIN"};
  foreach(var name in names)
  {
   var e=vfs.Resolve(name);var bytes=e.ReadAllBytes();var sha=Convert.ToHexString(SHA256.HashData(bytes));
   var matches=Directory.EnumerateFiles(Path.Combine(root,"Doc/Readable_BIN_Files"),"*",SearchOption.AllDirectories).Where(p=>Path.GetFileName(p).Equals(name,StringComparison.OrdinalIgnoreCase)).Select(p=>new{path=Path.GetRelativePath(root,p).Replace('\\','/'),sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)))}).ToArray();
   var sc=Sys4ScriptParser.Parse(bytes);
   File.WriteAllText(Path.Combine(output,name+".json"),JsonSerializer.Serialize(new{name,e.LogicalId,e.SourcePath,e.Offset,sha256=sha,readable=matches,readableMatch=matches.Any(x=>x.sha256==sha),instructions=sc.Instructions.Select(i=>new{at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})}),calls=sc.Instructions.Where(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>new{at=i.ByteOffset,id=i.Argument(0).RawValue,name=((IReadOnlyVfsResourceCatalog)vfs).GetNumericLogicalId(unchecked((int)i.Argument(0).RawValue))}),scope="Numeric metadata only; string operands redacted; no child/media reads or scene output"}));
   if(!matches.Any(x=>x.sha256==sha))throw new Exception("Room689 effective/Readable identity mismatch: "+name);
   Console.WriteLine(name+" numeric/Readable identity PASS "+sc.Instructions.Count+" instructions");
  }
 }
}
