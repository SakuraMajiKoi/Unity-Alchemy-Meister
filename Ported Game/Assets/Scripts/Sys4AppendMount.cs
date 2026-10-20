#nullable enable
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Kamidori.Vfs
{

// One mounted append index (S4AC `.AAI`). Native mount scanner 0044E840 enumerates the `.AAI` files and stores each mount at
// engine+0x3028 + namespace*4, using the namespace word at header offset 0x108 (APPEND03.AAI: 3); native resolver 0044EAB0
// splits a namespaced ID into the top-byte namespace and a low-24-bit local entry index (Doc/SaveFormat.md, Doc/Plan.md).
// The entry table has the same layout as SYS4INI.BIN; its archive names resolve next to the index file.
public sealed class Sys4AppendMount
{
    public const int NamespaceOffset = 0x108;

    public string IndexPath { get; }
    public string Directory { get; }
    public int Namespace { get; }
    internal Sys4Index Index { get; }
    private readonly Dictionary<string, Sys4Entry> _byName;

    public int EntryCount => Index.Entries.Count;
    public IReadOnlyList<string> Archives => Index.Archives;
    public IEnumerable<string> EntryNames { get { foreach (var entry in Index.Entries) yield return entry.Name; } }

    private Sys4AppendMount(string indexPath, int @namespace, Sys4Index index)
    {
        IndexPath = indexPath; Directory = Path.GetDirectoryName(indexPath)!; Namespace = @namespace; Index = index;
        _byName = new Dictionary<string, Sys4Entry>(StringComparer.OrdinalIgnoreCase);
        // Same rule as the SYS4INI name map: a later duplicate name replaces an earlier one. Native name lookup order inside
        // one mount is not recovered; numeric (namespaced) resolution keeps the exact ordinal.
        foreach (var entry in index.Entries) _byName[entry.Name] = entry;
    }

    public static bool IsAppendIndex(byte[] data) =>
        data.Length >= NamespaceOffset + 4 && Encoding.ASCII.GetString(data, 0, 4) == "S4AC";

    public static Sys4AppendMount Read(string indexPath)
    {
        var full = Path.GetFullPath(indexPath);
        var data = File.ReadAllBytes(full);
        if (!IsAppendIndex(data)) throw new InvalidDataException($"Not an S4AC append index: {full}");
        var ns = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(NamespaceOffset, 4));
        // Native mounts use slots 1..255 (opcode 0x143 scans 1..255); slot 0 is the base index.
        if (ns is < 1 or > 255) throw new InvalidDataException($"Append index namespace {ns} outside 1..255: {full}");
        return new Sys4AppendMount(full, ns, Sys4IndexReader.Read(data));
    }

    internal bool TryGet(string name, out Sys4Entry entry) => _byName.TryGetValue(name, out entry!);
    internal Sys4Entry EntryAt(int localIndex) => localIndex >= 0 && localIndex < Index.Entries.Count
        ? Index.Entries[localIndex]
        : throw new FileNotFoundException($"Append namespace {Namespace} local index {localIndex} outside its entry table ({Index.Entries.Count}).");
}
}
