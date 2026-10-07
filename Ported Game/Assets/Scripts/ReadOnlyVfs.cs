#nullable enable
using System;
using System.Collections.Generic;
using System.IO;

namespace Kamidori.Vfs
{

public enum VfsSourceKind
{
    Mod,
    Remaster,
    OriginalLoose,
    OriginalArchive
}

public sealed class VfsEntry
{
    public string LogicalId { get; }
    public VfsSourceKind SourceKind { get; }
    public string SourcePath { get; }
    public long Offset { get; }
    public int Length { get; }
    // Fresh metadata from this resolution, not a retained numeric-ID cache.
    internal (long Length,long LastWriteTicks)? SourceFileStamp { get; }
    public string Provenance => Offset == 0
        ? $"{SourceKind}: {SourcePath}"
        : $"{SourceKind}: {SourcePath} @ 0x{Offset:X}";

    internal VfsEntry(string logicalId, VfsSourceKind sourceKind, string sourcePath, long offset, int length,
        (long Length,long LastWriteTicks)? sourceFileStamp=null)
    {
        LogicalId = logicalId;
        SourceKind = sourceKind;
        SourcePath = sourcePath;
        Offset = offset;
        Length = length;
        SourceFileStamp=sourceFileStamp;
    }

    public byte[] ReadAllBytes()
    {
        var bytes = new byte[Length];
        using var stream = new FileStream(SourcePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        stream.Position = Offset;
        var read = 0;
        while (read < bytes.Length)
        {
            var count = stream.Read(bytes, read, bytes.Length - read);
            if (count == 0)
                throw new EndOfStreamException($"Short VFS read for {LogicalId}: {read}/{Length} bytes.");
            read += count;
        }
        return bytes;
    }
}

public interface IReadOnlyVfs
{
    bool TryResolve(string logicalId, out VfsEntry entry);
    VfsEntry Resolve(string logicalId);
    VfsEntry ResolveNumeric(int sourceId);
    byte[] ReadAllBytes(string logicalId);
}

public sealed class LegacyGameVfs : IReadOnlyVfs
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<(string Root,string Relative),string> _safePaths=new();
    private readonly string _gameDataRoot;
    private readonly string _modsRoot;
    private readonly string _remasterRoot;
    private readonly IReadOnlyDictionary<string, Sys4Entry> _archiveEntries;
    private readonly IReadOnlyList<Sys4Entry> _archiveEntriesByOrdinal;
    private readonly IReadOnlyList<string> _archives;
    private readonly int _archiveEntryCount;

    public string GameDataRoot => _gameDataRoot;
    public int ArchiveCount => _archives.Count;
    public int ArchiveEntryCount => _archiveEntryCount;
    public int UniqueArchiveEntryCount => _archiveEntries.Count;

    public LegacyGameVfs(string gameDataRoot, string modsRoot, string remasterRoot)
    {
        _gameDataRoot = Path.GetFullPath(gameDataRoot);
        _modsRoot = Path.GetFullPath(modsRoot);
        _remasterRoot = Path.GetFullPath(remasterRoot);

        var indexPath = Path.Combine(_gameDataRoot, "SYS4INI.BIN");
        if (!File.Exists(indexPath))
        {
            _archiveEntries = new Dictionary<string, Sys4Entry>(StringComparer.OrdinalIgnoreCase);
            _archiveEntriesByOrdinal = Array.Empty<Sys4Entry>();
            _archives = Array.Empty<string>();
            _archiveEntryCount = 0;
            return;
        }

        var index = Sys4IndexReader.Read(File.ReadAllBytes(indexPath));
        _archives = index.Archives;
        _archiveEntriesByOrdinal = index.Entries;
        _archiveEntryCount = index.Entries.Count;
        var entries = new Dictionary<string, Sys4Entry>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in index.Entries)
            entries[Normalize(entry.Name)] = entry;
        _archiveEntries = entries;
    }

    public bool TryResolve(string logicalId, out VfsEntry entry)
    {
        var normalized = Normalize(logicalId);
        if (TryResolveLoose(normalized, out entry))
            return true;

        if (_archiveEntries.TryGetValue(normalized, out var archived))
        {
            entry = ResolveArchiveEntry(normalized, archived);
            return true;
        }

        entry = null!;
        return false;
    }

    public VfsEntry Resolve(string logicalId) => TryResolve(logicalId, out var entry)
        ? entry
        : throw new FileNotFoundException($"VFS logical ID not found: {Normalize(logicalId)}");

    // Native SYS4 plain resource IDs are zero-based SYS4INI entry-table ordinals.
    // Preserve that exact entry: resolving its name through the unique-name map
    // can select a later duplicate from another archive. Explicit overrides still
    // win by logical name, matching the port's mod/translation policy.
    public VfsEntry ResolveNumeric(int sourceId)
    {
        if (sourceId < 0 || sourceId >= _archiveEntriesByOrdinal.Count)
            throw new FileNotFoundException($"VFS numeric source ID outside archive table: 0x{sourceId:X}");
        var archived = _archiveEntriesByOrdinal[sourceId];
        var normalized = Normalize(archived.Name);
        return TryResolveLoose(normalized, out var loose)
            ? loose
            : ResolveArchiveEntry(normalized, archived);
    }

    public byte[] ReadAllBytes(string logicalId) => Resolve(logicalId).ReadAllBytes();

    private bool TryResolveLoose(string normalized, out VfsEntry entry)
    {
        if (TryLoose(_modsRoot, normalized, VfsSourceKind.Mod, out entry) ||
            TryLoose(_remasterRoot, normalized, VfsSourceKind.Remaster, out entry))
            return true;
        foreach (var relativePath in OriginalLooseCandidates(normalized))
            if (TryLoose(_gameDataRoot, relativePath, VfsSourceKind.OriginalLoose, out entry, normalized))
                return true;
        entry = null!;
        return false;
    }

    private VfsEntry ResolveArchiveEntry(string normalized, Sys4Entry archived)
    {
        var archivePath = CachedSafePath(_gameDataRoot, _archives[archived.ArchiveIndex]);
        var file=FreshFileStamp(archivePath);
        if (!file.Exists)
            throw new FileNotFoundException($"Archive for {normalized} is missing.", archivePath);
        var archiveLength = file.Length;
        if (archived.Offset < 0 || archived.Length < 0 || archived.Offset + archived.Length > archiveLength)
            throw new InvalidDataException($"Archive range outside file for {normalized}.");
        return new VfsEntry(normalized, VfsSourceKind.OriginalArchive, archivePath, archived.Offset, archived.Length,
            (archiveLength,file.LastWriteTicks));
    }

    private static IEnumerable<string> OriginalLooseCandidates(string normalized)
    {
        yield return $"patch/{normalized}.aroduc";
        yield return $"patch/{normalized}";
        yield return $"{normalized}.aroduc";
        yield return normalized;
    }

    private bool TryLoose(string root, string relativePath, VfsSourceKind kind, out VfsEntry entry,
        string? logicalId = null)
    {
        var path = CachedSafePath(root, relativePath);
        var file=FreshFileStamp(path);
        if (file.Exists)
        {
            var length = file.Length;
            if (length > int.MaxValue)
                throw new NotSupportedException($"Loose VFS file exceeds 2 GiB: {path}");
            entry = new VfsEntry(logicalId ?? relativePath, kind, path, 0, (int)length,
                (length,file.LastWriteTicks));
            return true;
        }
        entry = null!;
        return false;
    }

    private static string SafePath(string root, string relativePath)
    {
        var fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var fullPath = Path.GetFullPath(Path.Combine(fullRoot, relativePath.Replace('/', Path.DirectorySeparatorChar)));
        if (!fullPath.StartsWith(fullRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"VFS path escapes root: {relativePath}", nameof(relativePath));
        return fullPath;
    }

    // Cache validated FileInfo path objects only, NEVER metadata. Refresh under
    // the object's lock on EACH resolution, retaining override/mtime/deletion
    // freshness while avoiding repeated absolute-path normalization/allocation.
    private const int FileInfoPathCapacity=4096; // bounded private path storage
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string,FileInfo> _fileInfoPaths=new(StringComparer.Ordinal);
    private (bool Exists,long Length,long LastWriteTicks) FreshFileStamp(string path)
    {
        if(!_fileInfoPaths.TryGetValue(path,out var file))
        {
            if(_fileInfoPaths.Count>=FileInfoPathCapacity)_fileInfoPaths.Clear();
            file=_fileInfoPaths.GetOrAdd(path,value=>new FileInfo(value));
        }
        lock(file)
        {
            file.Refresh();
            return file.Exists?(true,file.Length,file.LastWriteTimeUtc.Ticks):default;
        }
    }

    // Cache only validated path arithmetic. File existence, priority and file
    // metadata remain fresh on every resolution, including newly added mods.
    private string CachedSafePath(string root,string relativePath)
        => _safePaths.GetOrAdd((root,relativePath),key=>SafePath(key.Root,key.Relative));

    private static string Normalize(string logicalId)
    {
        if (string.IsNullOrWhiteSpace(logicalId))
            throw new ArgumentException("VFS logical ID cannot be empty.", nameof(logicalId));
        var normalized = logicalId.Replace('\\', '/').TrimStart('/');
        if (normalized.Contains("..", StringComparison.Ordinal))
            throw new ArgumentException($"VFS logical ID contains traversal: {logicalId}", nameof(logicalId));
        return normalized;
    }
}
}
