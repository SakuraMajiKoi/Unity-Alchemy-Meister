using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

if(args.Length!=2)throw new ArgumentException("workspace and fresh result directory required");
var root=Path.GetFullPath(args[0]);var output=Path.GetFullPath(args[1]);
if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||!Directory.Exists(output)||Directory.EnumerateFileSystemEntries(output).Any())throw new InvalidOperationException("Fresh empty workspace result directory required");
string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
var entry=vfs.Resolve("BTL.BIN");var bytes=entry.ReadAllBytes();var hash=Hash(bytes);
var script=Sys4ScriptParser.Parse(bytes);
var directory=Path.Combine(root,"Doc/Readable_BIN_Files");
var manifestBytes=File.ReadAllBytes(Path.Combine(directory,"_bin_conversion_manifest.json"));
using var manifest=JsonDocument.Parse(manifestBytes);
var references=new List<object>();var matched=false;
foreach(var item in manifest.RootElement.GetProperty("files").EnumerateArray())
{
    var relative=item.GetProperty("source").GetString()!;
    if(!string.Equals(Path.GetFileName(relative),"BTL.BIN",StringComparison.OrdinalIgnoreCase))continue;
    var reference=File.ReadAllBytes(Path.Combine(directory,relative));var sha=Hash(reference);
    if(!sha.Equals(item.GetProperty("source_sha256").GetString(),StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("BTL reference differs from conversion manifest");
    var same=sha==hash;matched|=same;references.Add(new{source=relative,sha256=sha,matchesEffective=same});
}
if(!matched)throw new InvalidDataException("Current effective BTL has no verified Readable identity");
// Numeric metadata only; no string tables, messages, imagery or instruction execution.
var numeric=script.Instructions.Where(i=>i.Opcode is 0x50 or 0x53 or 0x55 or 0xD0 or 0xD3 or 0xD4 or 0xD5 or 0xC8)
    .Where(i=>i.ByteOffset>=0x13F00&&i.ByteOffset<=0x14100||i.Arguments.Any(x=>x.RawValue==0x1002||x.RawValue==0x101D||x.RawValue==0x101E))
    .Select(i=>new{byteOffset=i.ByteOffset,opcode=i.Opcode,arguments=i.Arguments.Select(x=>new{type=x.Type,rawValue=x.RawValue}).ToArray()}).ToArray();
if(Hash(entry.ReadAllBytes())!=hash)throw new InvalidDataException("Effective BTL changed during inspection");
using(var f=new FileStream(Path.Combine(output,"result.json"),FileMode.CreateNew,FileAccess.Write))JsonSerializer.Serialize(f,new{
    status="PASS",scope="Current effective VFS resolution and selected numeric metadata only, not historical-run identity, full dependency analysis, native behavior or execution proof",
    source=new{entry.LogicalId,kind=entry.SourceKind.ToString(),path=Path.GetRelativePath(root,entry.SourcePath).Replace('\\','/'),entry.Offset,entry.Length,sha256=hash},
    vfsProfile="Exact three-root LegacyGameVfs used by canonical editor driver; current state only",manifestSha256=Hash(manifestBytes),references,instructionCount=script.Instructions.Count,numeric,
    unknowns="Old reports lack actual parsed input hash; these bytes cannot be retroactively attributed to them. Scalar references alone do not establish participant dependence. Authored schedule-to-presented-event and actual dispatch/timer observations remain required."
},new JsonSerializerOptions{WriteIndented=true});
Console.WriteLine($"PASS current BTL identity; {numeric.Length} selected numeric instructions, no VM execution");
