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
}

// 0044EAB0 with ECX=resource manager (PCM+53C/SE+40C). Its auxiliary argument
// (PCM+408 music control, SE+410 context) is used only on the namespaced path.
// Plain IDs index zero-based archive rows; out-of-range plain IDs throw natively
// and namespaced IDs use an unrecovered output argument, so both reject here.
internal sealed class Sys4NativeVfsPcmCatalog : ISys4NativePcmCatalog
{
    private readonly IReadOnlyVfs vfs;
    internal Sys4NativeVfsPcmCatalog(IReadOnlyVfs vfs) { this.vfs = vfs ?? throw new ArgumentNullException(nameof(vfs)); }
    internal object ResourceManager => vfs;
    public object Resolve(object? musicControl, object? tableWord, ref int temporaryMode)
    {
        if (!(tableWord is uint word)) throw new NotSupportedException("PCM table word provenance is not a raw native word.");
        if ((word & 0xff000000u) != 0) throw new NotSupportedException("Namespaced native resource resolution is not recovered.");
        VfsEntry entry;
        try { entry = vfs.ResolveNumeric(unchecked((int)word)); }
        catch (System.IO.FileNotFoundException e) { throw new NotSupportedException("Native resource resolver throws for this plain ID.", e); }
        return new Sys4NativePcmResource(unchecked((int)word), entry.LogicalId, entry.ReadAllBytes());
    }
}

// ISys4NativePcmSound over the shared physical Sound: 0048B2F0/0048ACD0 gain,
// 0048AF80 load, 0048AAE0/AB80 start/stop and 0048ABF0 query.
internal sealed class Sys4NativeDirectSoundPcmSound : ISys4NativePcmSound, ISys4NativeSoundUnload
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
        return protocol.Load(channel, cursor, factory);
    }
    public int StartChannel(int channel, int mode) => protocol.Start(channel, mode);
    public int StopChannel(int channel) => protocol.Stop(channel);
    public int UnloadChannel(int channel) => protocol.Unload(channel); //0048ADA0.
}
}
