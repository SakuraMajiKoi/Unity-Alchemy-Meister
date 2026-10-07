using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class ReadableReferenceAudit
{
    internal static void Run(string root,IReadOnlyVfs vfs,string output)
    {
        var directory=Path.Combine(root,"Doc","Readable_BIN_Files");
        if(!Directory.Exists(directory))return;
        string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes));
        using var manifest=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(directory,"_bin_conversion_manifest.json")));
        var entries=manifest.RootElement.GetProperty("files").EnumerateArray().ToArray();
        var comparisons=new List<object>();
        foreach(var name in new[]{"BTL.BIN","BTANINIT.BIN","CALCDMG.BIN","COMMITBTL.BIN","ADDEXP.BIN","REWARD.BIN","ADDITEM.BIN","FIELD.BIN","DRAWCH.BIN","DRAWCHP.BIN","SC4500.BIN"})
        {
            var effective=vfs.ReadAllBytes(name);var effectiveHash=Hash(effective);
            foreach(var entry in entries)
            {
                var relative=entry.GetProperty("source").GetString()!;
                if(!string.Equals(Path.GetFileName(relative),name,StringComparison.OrdinalIgnoreCase))continue;
                var source=File.ReadAllBytes(Path.Combine(directory,relative));var sha=Hash(source);
                if(!sha.Equals(entry.GetProperty("source_sha256").GetString(),StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Readable reference source differs from conversion manifest: "+relative);
                var parsed=Sys4ScriptParser.Parse(source);
                comparisons.Add(new{source=relative,sha256=sha,effectiveSha256=effectiveHash,
                    matchesEffective=sha==effectiveHash,instructions=parsed.Instructions.Count});
            }
        }
        File.WriteAllText(Path.Combine(output,"readable-reference-audit.json"),JsonSerializer.Serialize(new{
            status="PASS",manifestSha256=Hash(File.ReadAllBytes(Path.Combine(directory,"_bin_conversion_manifest.json"))),
            opcodeMetadataSha256=Hash(File.ReadAllBytes(Path.Combine(directory,"_bin_conversion_opcodes.json"))),
            expectedBinFiles=manifest.RootElement.GetProperty("expected_bin_files").GetInt32(),comparisons
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
