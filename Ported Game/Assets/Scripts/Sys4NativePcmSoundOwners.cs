#nullable enable
using System;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
// One resolved archive resource (0044EAB0 result) read through the effective VFS.
internal sealed class Sys4NativePcmResource : ISys4NativeResourceHandle
{
    private readonly byte[] bytes;
    private int position;
    internal int SourceId { get; }
    internal string LogicalId { get; }
    internal int Length => bytes.Length;
    internal int Reads { get; private set; }
    internal int Closes { get; private set; }
    internal Sys4NativePcmResource(int sourceId, string logicalId, byte[] bytes)
    { SourceId = sourceId; LogicalId = logicalId; this.bytes = bytes ?? throw new ArgumentNullException(nameof(bytes)); }
    public uint Seek(int distance, int origin)
    {
        long target = origin == 0 ? distance : origin == 1 ? (long)position + distance : origin == 2 ? (long)bytes.Length + distance : -1;
        if (target < 0 || target > bytes.Length) throw new NotSupportedException("Uncaptured native resource seek outside its entry.");
        position = (int)target; return (uint)position;
    }
    public bool Read(byte[] destination, int count, out uint bytesRead)
    {
        int n = Math.Min(count, bytes.Length - position);
        Buffer.BlockCopy(bytes, position, destination, 0, n); position += n; Reads++; bytesRead = (uint)n; return true;
    }
    public bool Close() { Closes++; return true; }
    // A new handle over the same bytes at position 0 (independent read state for prepared-stream recording, 535).
    internal Sys4NativePcmResource CopyFresh() => new Sys4NativePcmResource(SourceId, LogicalId, bytes);
    internal byte[] SharedBytes => bytes; // read-only sharing with the catalog's prepared-byte retention (539)
}

// 0044EAB0 with ECX=resource manager (PCM+53C/SE+40C). Its auxiliary argument
// (PCM+408 music control, SE+410 context) is used only on the namespaced path.
// Plain IDs index zero-based archive rows; out-of-range plain IDs throw natively
// and namespaced IDs use an unrecovered output argument, so both reject here.
internal sealed class Sys4NativeVfsPcmCatalog : ISys4NativePcmCatalog
{
    private readonly IReadOnlyVfs vfs;
    internal Sys4NativeVfsPcmCatalog(IReadOnlyVfs vfs) { this.vfs = vfs ?? throw new ArgumentNullException(nameof(vfs)); }
    internal static long ResolveTicks; // Stopwatch ticks reading resolved resource bytes; measurement only (535)
    internal object ResourceManager => vfs;
    // 539 eligible preparation: bytes read while preparing (outside frames) are retained per plain table word and served to the later in-frame resolution of the
    // same word when the VFS still resolves it to the same logical entry (the read-only VFS cannot change bytes in a session). Same resource identity and bytes as a
    // fresh read; only the disk read leaves the frame (539B: a cold 24 ms ReadAllBytes inside an adopted BGM start).
    private readonly System.Collections.Generic.Dictionary<uint, (string LogicalId, byte[] Bytes)> retained = new();
    internal int RetainedHits { get; private set; }
    internal void Retain(object? tableWord, Sys4NativePcmResource resource) { if (tableWord is uint word && resource != null) retained[word] = (resource.LogicalId, resource.SharedBytes); }
    // 543: setup-time read of a plain resource the SE manager resolves by its operand (0xB4 literal sound IDs); same identity check at use.
    internal bool RetainResource(int id)
    {
        if (id < 0 || retained.ContainsKey(unchecked((uint)id))) return false;
        VfsEntry entry;try { entry = vfs.ResolveNumeric(id); } catch (System.IO.FileNotFoundException) { return false; }
        retained[unchecked((uint)id)] = (entry.LogicalId, entry.ReadAllBytes()); return true;
    }
    internal Sys4NativePcmResource Read964(uint word)
    { var entry = vfs.ResolveNumeric(unchecked((int)word)); return new Sys4NativePcmResource(unchecked((int)word), entry.LogicalId, entry.ReadAllBytes()); }
    public object Resolve(object? musicControl, object? tableWord, ref int temporaryMode)
    {
        if (!(tableWord is uint word)) throw new NotSupportedException("PCM table word provenance is not a raw native word.");
        // 0044EAB0: a nonzero high byte selects the mounted append archive ([+3028+4*n], absent: throws) and 00401410 reads entry
        // id&FFFFFF of its table (-1: throws). ResolveNumeric does exactly that; the append stories name their voices this way.
        VfsEntry entry;
        try { entry = vfs.ResolveNumeric(unchecked((int)word)); }
        catch (System.IO.FileNotFoundException e) { throw new NotSupportedException("Native resource resolver throws for ID " + word.ToString("X8") + ".", e); }
        var began = System.Diagnostics.Stopwatch.GetTimestamp(); byte[] bytes;
        if (retained.TryGetValue(word, out var kept) && kept.LogicalId == entry.LogicalId) { bytes = kept.Bytes; RetainedHits++; } else bytes = entry.ReadAllBytes();
        System.Threading.Interlocked.Add(ref ResolveTicks, System.Diagnostics.Stopwatch.GetTimestamp() - began); // diagnostic accounting (535)
        return new Sys4NativePcmResource(unchecked((int)word), entry.LogicalId, bytes);
    }
}

// ISys4NativePcmSound over the shared physical Sound: 0048B2F0/0048ACD0 gain,
// 0048AF80 load, 0048AAE0/AB80 start/stop and 0048ABF0 query.
internal sealed class Sys4NativeDirectSoundPcmSound : ISys4NativePcmSound, ISys4NativeSoundUnload, ISys4NativeChannelGainBypass965
{
    private readonly Sys4NativeSoundBankProtocol protocol;
    private readonly Sys4NativeDirectSoundBank bank;
    private readonly Sys4NativeOggSoundFactory factory;
    private readonly Action<string> diagnostic;
    internal Sys4NativeDirectSoundPcmSound(Sys4NativeSoundBankProtocol protocol, Sys4NativeDirectSoundBank bank, Sys4NativeOggSoundFactory factory, Action<string> diagnostic)
    {
        this.diagnostic = diagnostic ?? throw new ArgumentNullException(nameof(diagnostic));
        this.protocol = protocol ?? throw new ArgumentNullException(nameof(protocol));
        this.bank = bank ?? throw new ArgumentNullException(nameof(bank));
        this.factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }
    // Optional owned-host diagnostic: null result means before Load, otherwise its actual returned result.
    // No source reads, clock samples or allocations occur here when the observer is absent.
    internal Action<int,Sys4NativePcmResource,int?>? ObserveLoad;
    public int Query(int channel) => protocol.Query(channel);
    public int ReadChannelBaseVolume(int channel) => protocol.ReadBaseVolume(channel);
    public void StoreChannelBaseVolume(int channel, int volume) => protocol.StoreBaseVolume(channel, volume);
    public int SetChannelVolume(int channel, int volume) => protocol.SetBaseAndPhysicalVolume(channel, volume);
    public int ApplyChannelVolume(int channel, int volume) => bank.ApplyVolume(channel, volume);
    public int LoadChannel(int channel, object catalog, object resolvedSource)
    {
        var resource = resolvedSource as Sys4NativePcmResource ?? throw new NotSupportedException("PCM source is not a resolved native resource.");
        factory.ResourceLength = () => resource.Length;
        // 0044ED50 on a closed entry logs and returns0.
        var cursor = new Sys4NativeResourceCursor(resource, 0, () => diagnostic("Sound:InvalidResourceClose"));
        ObserveLoad?.Invoke(channel, resource, null);
        var result = protocol.Load(channel, cursor, factory);
        ObserveLoad?.Invoke(channel, resource, result);
        return result;
    }
    public int StartChannel(int channel, int mode) => protocol.Start(channel, mode);
    public int StopChannel(int channel) => protocol.Stop(channel);
    public int UnloadChannel(int channel) => protocol.Unload(channel); //0048ADA0.
    public void SetGainBypass(int channel, int value) => protocol.SetGainBypass(channel, value);
}
}
