#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace Kamidori.Vfs
{

public enum VfsLayerKind { Append, Patch, Mod }

// One enabled content layer. Built-in layers live inside the game folder (Original Game/Kamidori): its APPENDnn.AAI mounts
// and its loose patch files. External layers are folders under Ported Game/Append, Ported Game/Patch or Ported Game/Mods
// and carry an info.ini naming the games they apply to.
public sealed class VfsLayer
{
    public string Id { get; }
    public VfsLayerKind Kind { get; }
    public bool BuiltIn { get; }
    public string Root { get; }
    public IReadOnlyList<Sys4AppendMount> Mounts { get; }

    public VfsLayer(string id, VfsLayerKind kind, bool builtIn, string root, IReadOnlyList<Sys4AppendMount>? mounts = null)
    {
        Id = id; Kind = kind; BuiltIn = builtIn; Root = Path.GetFullPath(root); Mounts = mounts ?? Array.Empty<Sys4AppendMount>();
        if (kind != VfsLayerKind.Append && Mounts.Count != 0) throw new ArgumentException("Only append layers mount indexes.", nameof(mounts));
    }
}

// User layer configuration: `Ported Game/config.ini`, edited by hand or with `Ported Game/config.py`.
//
//   [General]
//   Enabled = true              ; master switch: false loads the base game only (no Append, Patch or Mods layer)
//   [Append]                    ; loaded first; Original:<INDEX> = APPENDnn.AAI inside Original Game/Kamidori
//   Original:APPEND01 = true
//   [Patch]                     ; loaded over Append; Original:Patch = the loose patch files inside Original Game/Kamidori
//   Original:Patch = true
//   [Mods]                      ; loaded over Patch
//   SomeMod = true              ; within a section, earlier lines take priority over later ones
//
// Only listed layers that are true load. A missing file means the defaults: every built-in append and the built-in patch, no
// external layer (the installation as shipped). Malformed lines, unknown sections/keys, duplicates, unsafe names, missing or
// foreign layers, an append namespace mounted twice and a layer that is a byte copy of another enabled layer are errors.
public sealed class PortLayerConfiguration
{
    public const string FileName = "config.ini";
    public const string InfoFileName = "info.ini";
    public const string GameId = "Kamidori";
    public const string OriginalDirectoryName = "Original Game";
    public const string BuiltInPrefix = "Original:";
    public const string BuiltInPatchName = BuiltInPrefix + "Patch";
    public static readonly IReadOnlyDictionary<VfsLayerKind, string> DirectoryNames = new Dictionary<VfsLayerKind, string>
        { [VfsLayerKind.Append] = "Append", [VfsLayerKind.Patch] = "Patch", [VfsLayerKind.Mod] = "Mods" };

    public bool Enabled { get; }
    public bool IsDefault { get; }
    public IReadOnlyDictionary<VfsLayerKind, IReadOnlyList<(string Name, bool Enabled)>> Entries { get; }
    public string? SourcePath { get; }

    private PortLayerConfiguration(bool enabled, bool isDefault, IReadOnlyDictionary<VfsLayerKind, IReadOnlyList<(string, bool)>> entries, string? sourcePath)
    { Enabled = enabled; IsDefault = isDefault; Entries = entries; SourcePath = sourcePath; }

    public static PortLayerConfiguration Default { get; } = new(true, true, EmptyEntries(), null);

    private static Dictionary<VfsLayerKind, IReadOnlyList<(string, bool)>> EmptyEntries() => new()
        { [VfsLayerKind.Append] = Array.Empty<(string, bool)>(), [VfsLayerKind.Patch] = Array.Empty<(string, bool)>(), [VfsLayerKind.Mod] = Array.Empty<(string, bool)>() };

    public static string GameDataDirectory(string contentRoot) => Path.Combine(contentRoot, OriginalDirectoryName, GameId);

    public static PortLayerConfiguration Load(string contentRoot)
    {
        var path = Path.Combine(contentRoot, FileName);
        return File.Exists(path) ? Parse(File.ReadAllLines(path), path) : Default;
    }

    public static PortLayerConfiguration Parse(IEnumerable<string> lines, string? sourcePath = null)
    {
        var enabled = true;
        var lists = new Dictionary<VfsLayerKind, List<(string, bool)>> { [VfsLayerKind.Append] = new(), [VfsLayerKind.Patch] = new(), [VfsLayerKind.Mod] = new() };
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string? section = null; VfsLayerKind? kind = null; var lineNumber = 0;
        foreach (var raw in lines)
        {
            lineNumber++;
            var line = raw.Trim();
            if (line.Length == 0 || line[0] is ';' or '#') continue;
            string Where() => $"{sourcePath ?? FileName} line {lineNumber}";
            if (line[0] == '[')
            {
                if (line[line.Length - 1] != ']') throw new InvalidDataException($"{Where()}: malformed section header");
                section = line.Substring(1, line.Length - 2).Trim();
                kind = section.ToLowerInvariant() switch
                {
                    "general" => null,
                    "append" => VfsLayerKind.Append,
                    "patch" => VfsLayerKind.Patch,
                    "mods" => VfsLayerKind.Mod,
                    _ => throw new InvalidDataException($"{Where()}: unknown section [{section}]")
                };
                continue;
            }
            var eq = line.IndexOf('=');
            if (eq <= 0) throw new InvalidDataException($"{Where()}: expected key = value");
            var key = line.Substring(0, eq).Trim(); var value = StripComment(line.Substring(eq + 1)).Trim();
            if (section == null) throw new InvalidDataException($"{Where()}: key outside a section");
            if (!TryBool(value, out var flag)) throw new InvalidDataException($"{Where()}: '{value}' is not true/false");
            if (kind == null)
            {
                if (key.Equals("Enabled", StringComparison.OrdinalIgnoreCase)) enabled = flag;
                else throw new InvalidDataException($"{Where()}: unknown key '{key}' in [General]");
                continue;
            }
            ValidateLayerName(kind.Value, key, Where());
            if (!seen.Add(kind + "/" + key)) throw new InvalidDataException($"{Where()}: '{key}' listed twice in [{section}]");
            lists[kind.Value].Add((key, flag));
        }
        return new PortLayerConfiguration(enabled, false, lists.ToDictionary(p => p.Key, p => (IReadOnlyList<(string, bool)>)p.Value), sourcePath);
    }

    // Enabled layers per kind in priority order (first wins), validated. Empty when the master switch is off.
    public IReadOnlyList<VfsLayer> ActiveLayers(string contentRoot, string gameDataRoot)
    {
        var result = new List<VfsLayer>();
        if (!Enabled) return result;
        var builtInAppends = BuiltInAppendIndexes(gameDataRoot);
        foreach (VfsLayerKind kind in new[] { VfsLayerKind.Append, VfsLayerKind.Patch, VfsLayerKind.Mod })
        {
            IEnumerable<(string Name, bool Enabled)> entries = Entries[kind];
            if (IsDefault)
                entries = kind == VfsLayerKind.Append ? builtInAppends.Keys.Select(k => (BuiltInPrefix + k, true))
                    : kind == VfsLayerKind.Patch ? new[] { (BuiltInPatchName, true) } : Array.Empty<(string, bool)>();
            foreach (var (name, on) in entries)
                if (on) result.Add(BuildLayer(kind, name, contentRoot, gameDataRoot, builtInAppends));
        }
        RejectDoubleLoading(result, gameDataRoot);
        return result;
    }

    private static VfsLayer BuildLayer(VfsLayerKind kind, string name, string contentRoot, string gameDataRoot, IReadOnlyDictionary<string, string> builtInAppends)
    {
        if (name.StartsWith(BuiltInPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var local = name.Substring(BuiltInPrefix.Length);
            if (kind == VfsLayerKind.Patch) return new VfsLayer(BuiltInPatchName, kind, true, gameDataRoot);
            if (!builtInAppends.TryGetValue(local, out var index))
                throw new FileNotFoundException($"Enabled built-in append '{name}' has no {local}.AAI in {gameDataRoot} (disable it in {FileName} or run config.py sync)");
            return new VfsLayer(BuiltInPrefix + Path.GetFileNameWithoutExtension(index), kind, true, gameDataRoot, new[] { Sys4AppendMount.Read(index) });
        }
        var root = Path.Combine(contentRoot, DirectoryNames[kind], name);
        if (!Directory.Exists(root)) throw new DirectoryNotFoundException($"Enabled {DirectoryNames[kind]} folder is missing: {root} (disable it in {FileName} or run config.py sync)");
        var games = ReadInfoGames(Path.Combine(root, InfoFileName));
        if (!games.Contains(GameId, StringComparer.OrdinalIgnoreCase))
            throw new InvalidDataException($"{Path.Combine(root, InfoFileName)} does not list game '{GameId}' (Games = {string.Join(", ", games)})");
        var mounts = kind == VfsLayerKind.Append
            ? AppendIndexFiles(root).Select(Sys4AppendMount.Read).ToArray()
            : Array.Empty<Sys4AppendMount>();
        return new VfsLayer(name, kind, false, root, mounts);
    }

    // `info.ini` of an external layer: [Info] with a required comma-separated `Games` list (Original Game subfolder names).
    // Other keys (Name, Version, Author, Description...) are informational and not interpreted by the port.
    public static IReadOnlyList<string> ReadInfoGames(string infoPath)
    {
        if (!File.Exists(infoPath)) throw new FileNotFoundException($"Layer has no {InfoFileName} naming the games it applies to: {infoPath}", infoPath);
        string? section = null; IReadOnlyList<string>? games = null; var lineNumber = 0;
        foreach (var raw in File.ReadAllLines(infoPath))
        {
            lineNumber++;
            var line = raw.Trim();
            if (line.Length == 0 || line[0] is ';' or '#') continue;
            if (line[0] == '[')
            {
                if (line[line.Length - 1] != ']') throw new InvalidDataException($"{infoPath} line {lineNumber}: malformed section header");
                section = line.Substring(1, line.Length - 2).Trim();
                continue;
            }
            var eq = line.IndexOf('=');
            if (eq <= 0) throw new InvalidDataException($"{infoPath} line {lineNumber}: expected key = value");
            if (section == null || !section.Equals("Info", StringComparison.OrdinalIgnoreCase)) continue;
            if (!line.Substring(0, eq).Trim().Equals("Games", StringComparison.OrdinalIgnoreCase)) continue;
            if (games != null) throw new InvalidDataException($"{infoPath} line {lineNumber}: Games listed twice");
            games = StripComment(line.Substring(eq + 1)).Split(',').Select(g => g.Trim()).Where(g => g.Length > 0).ToArray();
        }
        if (games == null || games.Count == 0) throw new InvalidDataException($"{infoPath}: [Info] Games = <game,...> is required");
        return games;
    }

    // Built-in append indexes: top-level S4AC *.AAI files in the game folder, by file stem (upper case as on disk).
    public static IReadOnlyDictionary<string, string> BuiltInAppendIndexes(string gameDataRoot)
    {
        var result = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var path in AppendIndexFiles(gameDataRoot)) result[Path.GetFileNameWithoutExtension(path)] = path;
        return result;
    }

    private static IEnumerable<string> AppendIndexFiles(string directory) => Directory.Exists(directory)
        ? Directory.EnumerateFiles(directory, "*.AAI", SearchOption.TopDirectoryOnly).OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
        : Enumerable.Empty<string>();

    // Double loading: one native namespace may be mounted once, and no enabled layer may be a byte copy of another.
    private static void RejectDoubleLoading(IReadOnlyList<VfsLayer> layers, string gameDataRoot)
    {
        var namespaces = new Dictionary<int, VfsLayer>();
        foreach (var layer in layers)
            foreach (var mount in layer.Mounts)
            {
                if (namespaces.TryGetValue(mount.Namespace, out var other))
                    throw new InvalidDataException($"Append namespace {mount.Namespace} is mounted twice: '{other.Id}' and '{layer.Id}' ({mount.IndexPath}); enable only one");
                namespaces[mount.Namespace] = layer;
            }
        var external = layers.Where(l => !l.BuiltIn).ToArray();
        if (external.Length == 0) return;
        var fingerprints = layers.Select(l => (Layer: l, Files: LayerFiles(l, gameDataRoot))).ToArray();
        for (var i = 0; i < fingerprints.Length; i++)
            for (var j = i + 1; j < fingerprints.Length; j++)
                if ((!fingerprints[i].Layer.BuiltIn || !fingerprints[j].Layer.BuiltIn) && SameContent(fingerprints[i].Files, fingerprints[j].Files))
                    throw new InvalidDataException($"'{fingerprints[j].Layer.Id}' is a copy of '{fingerprints[i].Layer.Id}' ({fingerprints[i].Files.Count} identical files); enable only one");
    }

    // The files a layer contributes, keyed by path relative to its root (lower-case, '/'). The built-in patch is the loose
    // files of the game folder that are not base-install files (BuiltInPatchFiles); a built-in append is its index + archives.
    public static IReadOnlyDictionary<string, string> LayerFiles(VfsLayer layer, string gameDataRoot)
    {
        var files = new SortedDictionary<string, string>(StringComparer.Ordinal);
        if (layer.BuiltIn && layer.Kind == VfsLayerKind.Patch)
            foreach (var path in BuiltInPatchFiles(gameDataRoot)) files[Relative(gameDataRoot, path)] = path;
        else if (layer.BuiltIn)
            foreach (var mount in layer.Mounts)
            {
                files[Relative(gameDataRoot, mount.IndexPath)] = mount.IndexPath;
                foreach (var archive in mount.Archives) files[archive.Replace('\\', '/').ToLowerInvariant()] = Path.Combine(mount.Directory, archive);
            }
        else
            foreach (var path in Directory.EnumerateFiles(layer.Root, "*", SearchOption.AllDirectories))
            {
                var relative = Relative(layer.Root, path);
                if (relative != InfoFileName) files[relative] = path;
            }
        return files;
    }

    // Loose patch files of the game folder: everything under patch/, *.aroduc, $n$ files, and root files that replace a base
    // archive entry. Remaining root files (age.exe, *.ALF, *.AAI, SYS4INI.BIN, SYS4RK.BIN, README...) are the installation.
    public static IReadOnlyList<string> BuiltInPatchFiles(string gameDataRoot)
    {
        var index = Path.Combine(gameDataRoot, "SYS4INI.BIN");
        var baseNames = File.Exists(index)
            ? new HashSet<string>(Sys4IndexReader.Read(File.ReadAllBytes(index)).Entries.Select(e => e.Name), StringComparer.OrdinalIgnoreCase)
            : new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<string>();
        foreach (var path in Directory.EnumerateFiles(gameDataRoot, "*", SearchOption.AllDirectories).OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
        {
            var relative = Relative(gameDataRoot, path);
            if (relative.StartsWith("patch/", StringComparison.Ordinal) || (relative.IndexOf('/') < 0 && IsPatchRootFile(Path.GetFileName(path), baseNames))) result.Add(path);
        }
        return result;
    }

    internal static bool IsPatchRootFile(string name, ISet<string> baseNames) =>
        name.EndsWith(".aroduc", StringComparison.OrdinalIgnoreCase) || LegacyGameVfs.AppendNamespaceOf(name) > 0 || baseNames.Contains(name);

    private static bool SameContent(IReadOnlyDictionary<string, string> a, IReadOnlyDictionary<string, string> b)
    {
        if (a.Count == 0 || a.Count != b.Count) return false;
        foreach (var pair in a)
            if (!b.TryGetValue(pair.Key, out var other) || new FileInfo(pair.Value).Length != new FileInfo(other).Length) return false;
        using var sha = SHA256.Create();
        byte[] Hash(string p) { using var stream = File.OpenRead(p); return sha.ComputeHash(stream); }
        foreach (var pair in a)
            if (!Hash(pair.Value).AsSpan().SequenceEqual(Hash(b[pair.Key]))) return false;
        return true;
    }

    private static string Relative(string root, string path) => Path.GetRelativePath(root, path).Replace('\\', '/').ToLowerInvariant();

    private static string StripComment(string value)
    {
        var cut = value.IndexOfAny(new[] { ';', '#' });
        return cut < 0 ? value : value.Substring(0, cut);
    }

    private static bool TryBool(string value, out bool flag)
    {
        switch (value.ToLowerInvariant())
        {
            case "true": case "1": case "yes": case "on": flag = true; return true;
            case "false": case "0": case "no": case "off": flag = false; return true;
            default: flag = false; return false;
        }
    }

    private static void ValidateLayerName(VfsLayerKind kind, string name, string where)
    {
        if (name.StartsWith(BuiltInPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var local = name.Substring(BuiltInPrefix.Length);
            var ok = kind switch
            {
                VfsLayerKind.Patch => local.Equals("Patch", StringComparison.OrdinalIgnoreCase),
                VfsLayerKind.Append => IsPlainName(local),
                _ => false
            };
            if (!ok) throw new InvalidDataException($"{where}: '{name}' is not a built-in {DirectoryNames[kind]} layer");
            return;
        }
        if (!IsPlainName(name)) throw new InvalidDataException($"{where}: '{name}' is not a plain folder name inside {DirectoryNames[kind]}");
    }

    private static bool IsPlainName(string name) =>
        name.Length > 0 && name != "." && name != ".." && name.IndexOfAny(new[] { '/', '\\', ':' }) < 0 &&
        name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 && !name.EndsWith(".", StringComparison.Ordinal) && !name.EndsWith(" ", StringComparison.Ordinal);
}
}
