using System.Text.Json;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class Replay698Audit
{
 internal static void Run(string root,string output)
 {
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var id=0x432E;var e=vfs.ResolveNumeric(id);var bytes=e.ReadAllBytes();var s=Sys4ScriptParser.Parse(bytes);
  // Control metadata only: never read strings, source-image pixels or voices.
  var counts=s.Instructions.GroupBy(i=>i.Opcode).ToDictionary(g=>g.Key.ToString("X"),g=>g.Count());
  var calls=s.Instructions.Where(i=>i.Opcode==3).Select(i=>new{offset=i.ByteOffset,type=i.Argument(0).Type,value=i.Argument(0).RawValue}).ToArray();
  var images=s.Instructions.Where(i=>i.Opcode==0x1F9).Select(i=>new{offset=i.ByteOffset,args=i.Arguments.Select(a=>new{type=a.Type,value=a.RawValue}).ToArray()}).ToArray();
  File.WriteAllText(Path.Combine(output,"replay-control.json"),JsonSerializer.Serialize(new{status="PASS_METADATA_ONLY",id,sha256=Convert.ToHexString(SHA256.HashData(bytes)),counts,calls,images,scope="First maintained registered scene numeric control metadata only. No text extraction, media read, execution or safety/native acceptance."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
