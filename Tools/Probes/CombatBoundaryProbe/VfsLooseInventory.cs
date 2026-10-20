using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Vfs;

// Read-only inventory of loose files under Ported Game/Original Game, classified against the SYS4INI archive table:
// override (same logical name as an archive entry: byte-identical or different), loose-only (no archive entry), or engine/host file.
// Used to define the English-patch layer for the mod configuration. Reads bytes only; writes only the output JSON.
internal static class VfsLooseInventory
{
    internal static void Run(string root, string output)
    {
        var data = Path.Combine(root, "Ported Game/Original Game");
        var vfs = new LegacyGameVfs(data, Path.Combine(output, "no-mods"), Path.Combine(output, "no-remaster"));
        var index = Sys4IndexReader.Read(File.ReadAllBytes(Path.Combine(data, "SYS4INI.BIN")));
        var archived = new Dictionary<string, Sys4Entry>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in index.Entries) archived[e.Name.Replace('\\', '/')] = e;
        var rows = new List<object>();
        foreach (var path in Directory.EnumerateFiles(data, "*", SearchOption.AllDirectories).OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
        {
            var rel = Path.GetRelativePath(data, path).Replace('\\', '/');
            var logical = rel.StartsWith("patch/", StringComparison.OrdinalIgnoreCase) ? rel[6..] : rel;
            if (logical.EndsWith(".aroduc", StringComparison.OrdinalIgnoreCase)) logical = logical[..^7];
            string kind; bool? identical = null;
            if (archived.TryGetValue(logical, out var entry))
            {
                kind = "override";
                var archive = Path.Combine(data, index.Archives[entry.ArchiveIndex]);
                var bytes = new byte[entry.Length];
                using (var s = File.OpenRead(archive)) { s.Position = entry.Offset; s.ReadExactly(bytes); }
                identical = bytes.AsSpan().SequenceEqual(File.ReadAllBytes(path));
            }
            else kind = "loose-only";
            rows.Add(new { rel, logical, kind, identical, bytes = new FileInfo(path).Length, sha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))) });
        }
        var summary = rows.GroupBy(r => (string)r.GetType().GetProperty("kind")!.GetValue(r)! + "/" + ((string)r.GetType().GetProperty("rel")!.GetValue(r)!).Split('/')[0].Equals("patch", StringComparison.OrdinalIgnoreCase) + "/" + (r.GetType().GetProperty("identical")!.GetValue(r)?.ToString() ?? "n/a"))
            .ToDictionary(g => g.Key, g => g.Count());
        File.WriteAllText(Path.Combine(output, "vfs-loose-inventory.json"), JsonSerializer.Serialize(new { archives = index.Archives, archiveEntries = index.Entries.Count, summary, rows }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine("loose files " + rows.Count + ": " + string.Join(", ", summary.Select(kv => kv.Key + "=" + kv.Value)));
    }
}
