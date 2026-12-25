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
    OriginalArchive,
    Patch,          // external Ported Game/Patch/<name> folder
    AppendLoose,    // loose file in an external Ported Game/Append/<name> folder
    AppendArchive   // entry of a mounted append index (S4AC .AAI)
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
    // 966: an archive of the base installation; its open handles are kept for the next read.
    private readonly bool _keepArchiveOpen966;
    public string Provenance => Offset == 0
        ? $"{SourceKind}: {SourcePath}"
        : $"{SourceKind}: {SourcePath} @ 0x{Offset:X}";

    internal VfsEntry(string logicalId, VfsSourceKind sourceKind, string sourcePath, long offset, int length,
        (long Length,long LastWriteTicks)? sourceFileStamp=null, bool keepArchiveOpen966=false)
    {
        LogicalId = logicalId;
        SourceKind = sourceKind;
        SourcePath = sourcePath;
        Offset = offset;
        Length = length;
        SourceFileStamp=sourceFileStamp;
        _keepArchiveOpen966=keepArchiveOpen966&&sourceFileStamp!=null;
    }

    // 672D diagnostic: whole-entry bytes read (any thread), sampled by the frame journal to attribute managed heap growth.
    public static long DiagnosticBytesRead;
    // Opt-in metadata-only probe. Normal hosts leave this null; no bytes or
    // decoded content are supplied and existing VFS/source guards still run.
    internal static Action<VfsEntry>? DiagnosticReadObserver850;
    // 963: whole-entry bytes that several loads of one process read again. Bounded; the key is the exact entry with the
    // file length and write time of this resolution, so a changed file is read again. The array is shared: never write to it.
    private const long SharedBytesBound963=192L<<20;private static long sharedBytes963;
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<(string Path,long Offset,int Length,long FileLength,long Ticks),byte[]> shared963=new();
    // The identity under which anything made from this entry's bytes may be kept; null without file metadata.
    internal (string Path,long Offset,int Length,long FileLength,long Ticks)? Identity963=>SourceFileStamp is {} s?(SourcePath,Offset,Length,s.Length,s.LastWriteTicks):null;
    internal static long SharedBytes963=>System.Threading.Interlocked.Read(ref sharedBytes963);
    internal static void ForgetShared963(){shared963.Clear();System.Threading.Interlocked.Exchange(ref sharedBytes963,0);}
    internal byte[] ReadSharedBytes963()
    {
        if(SourceFileStamp is not {} stamp||DiagnosticReadObserver850!=null)return ReadAllBytes();
        var key=(SourcePath,Offset,Length,stamp.Length,stamp.LastWriteTicks);
        if(shared963.TryGetValue(key,out var known))return known;
        var bytes=ReadAllBytes();
        if(System.Threading.Interlocked.Add(ref sharedBytes963,Length)<=SharedBytesBound963&&shared963.TryAdd(key,bytes))return bytes;
        System.Threading.Interlocked.Add(ref sharedBytes963,-Length);return bytes;
    }
    public byte[] ReadAllBytes()
    {
        System.Threading.Interlocked.Add(ref DiagnosticBytesRead, Length);
        DiagnosticReadObserver850?.Invoke(this);
        var bytes = new byte[Length];
        if (_keepArchiveOpen966)
        {
            var lease = VfsArchiveHandles966.Rent(SourcePath, SourceFileStamp!.Value);
            var complete = false;
            try { Fill(lease.Stream, bytes); complete = true; }
            finally { VfsArchiveHandles966.Return(lease, complete); }
            return bytes;
        }
        using var stream = new FileStream(SourcePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        Fill(stream, bytes);
        return bytes;
    }
    private void Fill(FileStream stream, byte[] bytes)
    {
        stream.Position = Offset;
        var read = 0;
        while (read < bytes.Length)
        {
            var count = stream.Read(bytes, read, bytes.Length - read);
            if (count == 0)
                throw new EndOfStreamException($"Short VFS read for {LogicalId}: {read}/{Length} bytes.");
            read += count;
        }
    }
}

// 966: open read handles of the base installation's archives. Opening costs about 0.2 ms, reading a small entry about
// 0.02 ms. One handle serves one reader at a time, so parallel readers never share a file position. Loose, patch and mod
// files and external append archives are not kept: a user may edit those while the game runs. Others may still delete or
// replace an archive (FileShare.Delete); every resolution carries the file's current length and write time, and handles of
// another version are not used for it. Kept handles end with the process.
internal static class VfsArchiveHandles966
{
    internal const int IdlePerArchive = 8; // host bound; further handles close after their read
    internal sealed class Archive
    {
        internal readonly string Path;
        internal readonly (long Length,long LastWriteTicks) Stamp;
        internal readonly Stack<FileStream> Idle = new();
        internal Archive(string path, (long,long) stamp) { Path = path; Stamp = stamp; }
    }
    internal readonly struct Lease
    {
        internal readonly FileStream Stream;
        internal readonly Archive? Owner; // null: this handle is closed after its read
        internal Lease(FileStream stream, Archive? owner) { Stream = stream; Owner = owner; }
    }
    private static readonly Dictionary<string,Archive> archives = new(StringComparer.OrdinalIgnoreCase);
    internal static long Opened { get; private set; }
    internal static int IdleHandles { get { lock (archives) { var n = 0; foreach (var a in archives.Values) n += a.Idle.Count; return n; } } }

    internal static Lease Rent(string path, (long Length,long LastWriteTicks) stamp)
    {
        lock (archives)
            if (archives.TryGetValue(path, out var known) && known.Stamp == stamp && known.Idle.Count > 0)
                return new Lease(known.Idle.Pop(), known);
        // Unbuffered: whole entries are read directly into their array.
        var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete, 1);
        try
        {
            // The same version before and after opening is the version that was opened.
            var current = stream.Length == stamp.Length && File.GetLastWriteTimeUtc(path).Ticks == stamp.LastWriteTicks;
            lock (archives)
            {
                Opened++;
                if (!current) return new Lease(stream, null);
                if (!archives.TryGetValue(path, out var known) || known.Stamp != stamp)
                {
                    if (known != null) Close(known);
                    archives[path] = known = new Archive(path, stamp);
                }
                return new Lease(stream, known);
            }
        }
        catch { stream.Dispose(); throw; }
    }

    internal static void Return(Lease lease, bool complete)
    {
        if (complete && lease.Owner is { } owner)
            lock (archives)
                if (owner.Idle.Count < IdlePerArchive && archives.TryGetValue(owner.Path, out var known) && ReferenceEquals(known, owner))
                {
                    owner.Idle.Push(lease.Stream);
                    return;
                }
        lease.Stream.Dispose();
    }

    // Closes every idle handle; one in use closes after its read.
    internal static void ReleaseAll()
    {
        lock (archives) { foreach (var a in archives.Values) Close(a); archives.Clear(); }
    }
    private static void Close(Archive archive) { while (archive.Idle.Count > 0) archive.Idle.Pop().Dispose(); }
}

public interface IReadOnlyVfs
{
    bool TryResolve(string logicalId, out VfsEntry entry);
    VfsEntry Resolve(string logicalId);
    VfsEntry ResolveNumeric(int sourceId);
    byte[] ReadAllBytes(string logicalId);
}

// Catalogue-only queries never resolve overrides or open an asset. Canonical
// source admission uses this to identify logical aliases before asset lookup.
public interface IReadOnlyVfsResourceCatalog
{
    string GetNumericLogicalId(int sourceId);
    bool HasActiveAppendLayers { get; }
}

// 668: the append namespaces actually mounted (native mount table engine+0x3028+ns*4, scanned 1..255 by opcode 0x143), ascending.
public interface IReadOnlyVfsAppendMounts
{
    IReadOnlyList<int> MountedAppendNamespaces { get; }
}

// Declares that resolution and entry reads may run on several threads at once.
public interface IReadOnlyVfsConcurrentReads953
{
    bool ConcurrentReads953 { get; }
}

// One synchronous preparation may ask that each file's metadata is read once and
// then kept until the returned scope ends. Later resolutions are fresh again.
public interface IReadOnlyVfsFileStamps953
{
    IDisposable? KeepFileStamps953();
}

public sealed class LegacyGameVfs : IReadOnlyVfs, IReadOnlyVfsResourceCatalog, IReadOnlyVfsAppendMounts, IReadOnlyVfsConcurrentReads953, IReadOnlyVfsFileStamps953
{
    // Immutable tables, concurrent path caches and per-object file stamps.
    public bool ConcurrentReads953 => true;
    private readonly System.Collections.Concurrent.ConcurrentDictionary<(string Root,string Relative),string> _safePaths=new();
    private readonly string _gameDataRoot;
    private readonly IReadOnlyList<VfsLayer> _layers;
    private readonly string _remasterRoot;
    private readonly bool _builtInPatch;
    private readonly bool _gateAppendNames;
    private readonly Dictionary<int, Sys4AppendMount> _mounts = new();
    private readonly IReadOnlyDictionary<string, Sys4Entry> _archiveEntries;
    private readonly IReadOnlyList<Sys4Entry> _archiveEntriesByOrdinal;
    private readonly IReadOnlyList<string> _archives;
    private readonly int _archiveEntryCount;

    public string GameDataRoot => _gameDataRoot;
    public int ArchiveCount => _archives.Count;
    public int ArchiveEntryCount => _archiveEntryCount;
    public int UniqueArchiveEntryCount => _archiveEntries.Count;
    public bool HasActiveAppendLayers => _mounts.Count!=0 || System.Linq.Enumerable.Any(_layers,l=>l.Kind==VfsLayerKind.Append);
    public IReadOnlyList<int> MountedAppendNamespaces => System.Linq.Enumerable.ToArray(System.Linq.Enumerable.OrderBy(_mounts.Keys, k => k));
    internal int AppendEntryCount952(int ns)=>_mounts[ns].EntryCount;
    public string GetNumericLogicalId(int sourceId)
    {
        var ns=unchecked((uint)sourceId)>>24;
        if(ns!=0)
        {
            // Native namespaced ID (resolver 0044EAB0): catalogue name of the exact mounted local entry.
            if(!_mounts.TryGetValue((int)ns,out var mount))throw new FileNotFoundException($"Numeric resource 0x{sourceId:X8}: append namespace {ns} is not mounted.");
            return Normalize(mount.EntryAt(sourceId&0x00FFFFFF).Name);
        }
        if(sourceId<0||sourceId>=_archiveEntriesByOrdinal.Count)throw new FileNotFoundException("Numeric resource is outside the base catalogue.");
        return Normalize(_archiveEntriesByOrdinal[sourceId].Name);
    }

    // Enabled layers: Append, Patch and Mod entries in priority order inside each kind (first wins).
    public IReadOnlyList<VfsLayer> Layers => _layers;
    public string LayerSummary
    {
        get
        {
            string Kind(VfsLayerKind kind) => string.Join(",", System.Linq.Enumerable.Select(System.Linq.Enumerable.Where(_layers, l => l.Kind == kind), l => l.Id));
            return $"append=[{Kind(VfsLayerKind.Append)}] patch=[{Kind(VfsLayerKind.Patch)}] mods=[{Kind(VfsLayerKind.Mod)}]";
        }
    }

    // Flat single mods root (logical files directly inside it): the historical layout used by probes and tests. Equivalent to
    // one mod layer plus the built-in patch, with no append mounts and no append-name gating (loose $n$ files still resolve).
    public LegacyGameVfs(string gameDataRoot, string modsRoot, string remasterRoot)
        : this(gameDataRoot, new[] { new VfsLayer("", VfsLayerKind.Mod, false, modsRoot), new VfsLayer(PortLayerConfiguration.BuiltInPatchName, VfsLayerKind.Patch, true, gameDataRoot) },
            remasterRoot, gateAppendNames: false) { }

    // 668 canonical development layout with the shipped installation's appends: the flat mods root and the built-in patch as above, plus
    // every built-in APPENDnn.AAI mount (PortLayerConfiguration defaults), independent of the user's config.ini. `$n$` names are gated by mount.
    public static LegacyGameVfs WithBuiltInAppends(string gameDataRoot, string modsRoot, string remasterRoot, IReadOnlyList<VfsLayer>? generated = null)
    {
        // 669: generated debug-field layers (a mod root above the flat mods root, and generated append mounts) come first in their kinds.
        var layers = new List<VfsLayer>();
        if (generated != null) layers.AddRange(generated);
        layers.Add(new VfsLayer("", VfsLayerKind.Mod, false, modsRoot));
        layers.AddRange(PortLayerConfiguration.Default.ActiveLayers(Path.GetDirectoryName(Path.GetFullPath(gameDataRoot))!, gameDataRoot));
        return new LegacyGameVfs(gameDataRoot, layers, remasterRoot);
    }

    // Configured layout (PortLayerConfiguration.ActiveLayers). Lookup order for a logical name:
    //   Mods (list order) -> Remaster -> Patch (list order) -> Append (list order: external loose files, then its mounts) ->
    //   base-install loose files -> SYS4INI archives.
    // With gateAppendNames, a `$n$` name resolves only while an enabled append mounts namespace n, so disabling an append also
    // hides every patch or mod file for it.
    public LegacyGameVfs(string gameDataRoot, IReadOnlyList<VfsLayer> layers, string remasterRoot, bool gateAppendNames = true)
    {
        _gameDataRoot = Path.GetFullPath(gameDataRoot);
        _layers = layers;
        _remasterRoot = Path.GetFullPath(remasterRoot);
        _gateAppendNames = gateAppendNames;
        foreach (var layer in layers)
        {
            if (layer.Kind == VfsLayerKind.Patch && layer.BuiltIn) _builtInPatch = true;
            foreach (var mount in layer.Mounts)
            {
                if (_mounts.ContainsKey(mount.Namespace))
                    throw new InvalidDataException($"Append namespace {mount.Namespace} is mounted twice ({mount.IndexPath}).");
                _mounts[mount.Namespace] = mount;
            }
        }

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
        if (TryResolveOverrides(normalized, out entry))
            return true;

        if (_archiveEntries.TryGetValue(normalized, out var archived))
        {
            entry = ResolveArchiveEntry(normalized, archived, _gameDataRoot, _archives, VfsSourceKind.OriginalArchive);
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
    // Native resolver 0044EAB0 splits every numeric ID: a nonzero top byte selects the mounted append namespace (ResolveNamespaced).
    public VfsEntry ResolveNumeric(int sourceId)
    {
        if ((unchecked((uint)sourceId) >> 24) != 0) return ResolveNamespaced(unchecked((uint)sourceId));
        if (sourceId < 0 || sourceId >= _archiveEntriesByOrdinal.Count)
            throw new FileNotFoundException($"VFS numeric source ID outside archive table: 0x{sourceId:X}");
        var archived = _archiveEntriesByOrdinal[sourceId];
        var normalized = Normalize(archived.Name);
        return TryResolveOverrides(normalized, out var loose)
            ? loose
            : ResolveArchiveEntry(normalized, archived, _gameDataRoot, _archives, VfsSourceKind.OriginalArchive);
    }

    // Native namespaced ID (resolver 0044EAB0): top byte = mount namespace, low 24 bits = local entry index; namespace 0 is the
    // base table. Name overrides above the mount still win, as for ResolveNumeric; otherwise the exact local entry is used.
    public VfsEntry ResolveNamespaced(uint id)
    {
        var ns = (int)(id >> 24); var local = (int)(id & 0x00FFFFFFu);
        if (ns == 0) return ResolveNumeric(local);
        if (!_mounts.TryGetValue(ns, out var mount))
            throw new FileNotFoundException($"VFS namespaced ID 0x{id:X8}: append namespace {ns} is not mounted.");
        var mounted = mount.EntryAt(local);
        var normalized = Normalize(mounted.Name);
        if (TryResolveOverrides(normalized, out var entry) && entry.SourceKind != VfsSourceKind.AppendArchive)
            return entry;
        return ResolveArchiveEntry(normalized, mounted, mount.Directory, mount.Archives, VfsSourceKind.AppendArchive);
    }

    public byte[] ReadAllBytes(string logicalId) => Resolve(logicalId).ReadAllBytes();

    // `$n$NAME` names belong to append namespace n (APPENDnn.AAI entry names carry the prefix); 0 for every other name.
    public static int AppendNamespaceOf(string name)
    {
        if (name.Length < 4 || name[0] != '$') return 0;
        var close = name.IndexOf('$', 1);
        if (close < 2 || close > 4) return 0;
        var value = 0;
        for (var i = 1; i < close; i++) { if (name[i] < '0' || name[i] > '9') return 0; value = value * 10 + name[i] - '0'; }
        return value is >= 1 and <= 255 ? value : 0;
    }

    // Every layer except the SYS4INI archive table.
    private bool TryResolveOverrides(string normalized, out VfsEntry entry)
    {
        entry = null!;
        var ns = AppendNamespaceOf(normalized);
        if (_gateAppendNames && ns > 0 && !_mounts.ContainsKey(ns))
            return false;
        foreach (var layer in _layers)
            if (layer.Kind == VfsLayerKind.Mod && TryLoose(layer.Root, normalized, VfsSourceKind.Mod, out entry))
                return true;
        if (TryLoose(_remasterRoot, normalized, VfsSourceKind.Remaster, out entry))
            return true;
        foreach (var layer in _layers)
            if (layer.Kind == VfsLayerKind.Patch)
                foreach (var relativePath in PatchCandidates(normalized))
                    if (TryLoose(layer.Root, relativePath, layer.BuiltIn ? VfsSourceKind.OriginalLoose : VfsSourceKind.Patch, out entry, normalized))
                        return true;
        foreach (var layer in _layers)
        {
            if (layer.Kind != VfsLayerKind.Append) continue;
            if (!layer.BuiltIn && TryLoose(layer.Root, normalized, VfsSourceKind.AppendLoose, out entry))
                return true;
            foreach (var mount in layer.Mounts)
                if (mount.TryGet(normalized, out var mounted))
                {
                    entry = ResolveArchiveEntry(normalized, mounted, mount.Directory, mount.Archives, VfsSourceKind.AppendArchive);
                    return true;
                }
        }
        // Built-in patch disabled: base-install loose files only. The built-in patch is patch/, *.aroduc, $n$ files and root
        // files that replace a base archive entry (PortLayerConfiguration.BuiltInPatchFiles); files such as SYS4RK.BIN remain.
        if (!_builtInPatch && !_archiveEntries.ContainsKey(normalized) && ns == 0 && normalized.IndexOf('/') < 0 &&
            !normalized.EndsWith(".aroduc", StringComparison.OrdinalIgnoreCase) &&
            TryLoose(_gameDataRoot, normalized, VfsSourceKind.OriginalLoose, out entry, normalized))
            return true;
        entry = null!;
        return false;
    }

    private VfsEntry ResolveArchiveEntry(string normalized, Sys4Entry archived, string directory, IReadOnlyList<string> archives, VfsSourceKind kind)
    {
        var archivePath = CachedSafePath(directory, archives[archived.ArchiveIndex]);
        var file=FreshFileStamp(archivePath);
        if (!file.Exists)
            throw new FileNotFoundException($"Archive for {normalized} is missing.", archivePath);
        var archiveLength = file.Length;
        if (archived.Offset < 0 || archived.Length < 0 || archived.Offset + archived.Length > archiveLength)
            throw new InvalidDataException($"Archive range outside file for {normalized}.");
        return new VfsEntry(normalized, kind, archivePath, archived.Offset, archived.Length,
            (archiveLength,file.LastWriteTicks), string.Equals(directory, _gameDataRoot, StringComparison.OrdinalIgnoreCase));
    }

    // Patch folders (built-in and external) use the installed patch layout. 670 (user decision 2026-10-21): no *.aroduc tier. Native
    // age.exe/agerc.dll contain no "aroduc" name in any encoding, so the engine never opens those files; the installer's
    // patch/SO009.AGF.aroduc (2011) lacks the Move label that native draws from patch/SO009.AGF (user screenshot, failure 668E).
    private static IEnumerable<string> PatchCandidates(string normalized)
    {
        yield return $"patch/{normalized}";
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
    private volatile System.Collections.Concurrent.ConcurrentDictionary<string,(bool Exists,long Length,long LastWriteTicks)>? _keptStamps953;
    // 963: inside such a scope most questions are about override files that do not exist. One listing per folder answers
    // them; a listed file still has its own metadata read. Unusual names are asked directly.
    private volatile System.Collections.Concurrent.ConcurrentDictionary<string,Lazy<HashSet<string>>>? _listings963;
    private static bool PlainName963(string path,int from)
    {
        for(int n=from;n<path.Length;n++)if(path[n]<=' '||path[n]>'}'||path[n] is ':' or '*' or '?' or '"' or '<' or '>' or '|')return false;
        return from>0&&from<path.Length&&path[path.Length-1]!='.';
    }
    private static HashSet<string> List963(string folder)
    {
        var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try{foreach(var file in Directory.EnumerateFiles(folder))names.Add(Path.GetFileName(file));}
        catch(DirectoryNotFoundException){}
        return names;
    }
    private bool Absent963(string path)
    {
        var listings=_listings963;if(listings==null)return false;
        int at=path.LastIndexOf(Path.DirectorySeparatorChar)+1;if(at<4||!PlainName963(path,at))return false; // '~' is above '}': short names are asked directly
        return !listings.GetOrAdd(path.Substring(0,at-1),folder=>new Lazy<HashSet<string>>(()=>List963(folder))).Value.Contains(path.Substring(at));
    }
    private sealed class StampScope953:IDisposable
    {
        private readonly LegacyGameVfs owner;
        internal StampScope953(LegacyGameVfs owner){this.owner=owner;}
        public void Dispose(){owner._keptStamps953=null;owner._listings963=null;}
    }
    public IDisposable? KeepFileStamps953()
    {
        if(_keptStamps953!=null)return null; // an outer scope owns them
        _listings963=new System.Collections.Concurrent.ConcurrentDictionary<string,Lazy<HashSet<string>>>(StringComparer.Ordinal);
        _keptStamps953=new System.Collections.Concurrent.ConcurrentDictionary<string,(bool,long,long)>(StringComparer.Ordinal);return new StampScope953(this);
    }
    private (bool Exists,long Length,long LastWriteTicks) FreshFileStamp(string path)
    {
        var kept=_keptStamps953;if(kept==null)return ReadFileStamp953(path);
        if(!kept.TryGetValue(path,out var stamp))kept.TryAdd(path,stamp=Absent963(path)?default:ReadFileStamp953(path));
        return stamp;
    }
    private (bool Exists,long Length,long LastWriteTicks) ReadFileStamp953(string path)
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

    internal static string Normalize(string logicalId)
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
