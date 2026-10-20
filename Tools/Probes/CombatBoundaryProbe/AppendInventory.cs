using System.Text.Json;
using Kamidori.Vfs;

// Read-only inventory of the mounted append indexes (S4AC .AAI) in a game folder and of the loose `$n$` files against them:
// per loose file whether its name is an entry of the namespace-n mount and whether its bytes equal that entry. Also records
// name overlap between append entries and the base SYS4INI table. Reads bytes only; writes only the output JSON.
internal static class AppendInventory
{
    internal static void Run(string data, string output)
    {
        var baseNames = new HashSet<string>(Sys4IndexReader.Read(File.ReadAllBytes(Path.Combine(data, "SYS4INI.BIN"))).Entries.Select(e => e.Name), StringComparer.OrdinalIgnoreCase);
        var mounts = Directory.EnumerateFiles(data, "*.AAI", SearchOption.TopDirectoryOnly).OrderBy(p => p, StringComparer.OrdinalIgnoreCase).Select(Sys4AppendMount.Read).ToArray();
        byte[] EntryBytes(Sys4AppendMount m, Sys4Entry e)
        {
            var bytes = new byte[e.Length];
            using var s = File.OpenRead(Path.Combine(m.Directory, m.Archives[e.ArchiveIndex])); s.Position = e.Offset; s.ReadExactly(bytes); return bytes;
        }
        var mountRows = mounts.Select(m => new
        {
            index = Path.GetFileName(m.IndexPath), m.Namespace, entries = m.EntryCount, archives = m.Archives,
            prefixed = m.EntryNames.Count(n => n.StartsWith($"${m.Namespace}$", StringComparison.Ordinal)),
            otherNames = m.EntryNames.Where(n => !n.StartsWith($"${m.Namespace}$", StringComparison.Ordinal)).Take(10).ToArray(),
            alsoInBase = m.EntryNames.Count(baseNames.Contains),
            firstEntry = m.EntryCount > 0 ? m.EntryNames.First() : null,
            extensions = m.EntryNames.GroupBy(n => Path.GetExtension(n).ToUpperInvariant()).ToDictionary(g => g.Key, g => g.Count())
        }).ToArray();
        var loose = new List<object>(); int identical = 0, different = 0, notInMount = 0, noMount = 0;
        foreach (var path in Directory.EnumerateFiles(data, "$*", SearchOption.TopDirectoryOnly).OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
        {
            var name = Path.GetFileName(path); string state;
            var mount = name.Length > 3 && name[2] == '$' && char.IsDigit(name[1]) ? mounts.FirstOrDefault(m => m.Namespace == name[1] - '0') : null;
            if (mount == null) { state = "no-mount"; noMount++; }
            else if (!mount.TryGet(name, out var entry)) { state = "not-in-mount"; notInMount++; }
            else if (EntryBytes(mount, entry).AsSpan().SequenceEqual(File.ReadAllBytes(path))) { state = "identical"; identical++; }
            else { state = "different"; different++; }
            loose.Add(new { name, state });
        }
        var patchShadowsAppend = Directory.Exists(Path.Combine(data, "patch"))
            ? Directory.EnumerateFiles(Path.Combine(data, "patch"), "*", SearchOption.AllDirectories).Count(p => mounts.Any(m => m.TryGet(Path.GetFileName(p), out _)))
            : 0;
        File.WriteAllText(Path.Combine(output, "append-inventory.json"), JsonSerializer.Serialize(new
        {
            source = data, mounts = mountRows, looseDollar = new { identical, different, notInMount, noMount, files = loose }, patchShadowsAppend,
            scope = "Read-only S4AC header/entry-table and byte comparison; no native execution"
        }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"append mounts={mounts.Length} ({string.Join(",", mountRows.Select(m => $"ns{m.Namespace}:{m.entries}"))}) loose$ identical={identical} different={different} notInMount={notInMount} noMount={noMount} patchShadowsAppend={patchShadowsAppend}");
    }
}
