#nullable enable
using System;

namespace Kamidori.Scripting
{
// Identified shared Sound and catalog owners. Implementations must retain
// native load replacement/readiness and physical gain semantics themselves.
internal interface ISys4NativePcmSound : ISys4NativeSoundPlayingQuery
{
    int ReadChannelBaseVolume(int channel);
    void StoreChannelBaseVolume(int channel, int volume);
    int SetChannelVolume(int channel, int volume);
    int ApplyChannelVolume(int channel, int volume);
    int LoadChannel(int channel, object catalog, object resolvedSource);
    int StartChannel(int channel, int mode);
    int StopChannel(int channel);
}

// The Sound owner's gain bypass words +53C (00490023/00490040 write the one of channel 12).
internal interface ISys4NativeChannelGainBypass965
{
    void SetGainBypass(int channel, int value);
}

internal interface ISys4NativePcmMusicTables
{
    uint FlatCount { get; }
    uint PackedBankCount { get; }
    object? ReadFlatWord(uint index);
    uint ReadPackedCount(uint bank);
    // Native checks index-1, but reads index, including one-past logical end.
    // Only a separately proven allocation word may satisfy that final read.
    // Uncaptured words must throw, never clamp or substitute index-1.
    object? ReadPackedAllocationWord(uint bank, uint index);
}

internal interface ISys4NativePcmCatalog
{
    object Resolve(object? musicControl, object? tableWord, ref int temporaryMode);
}

// PCM0057EA34 / 0046DE80, 0046DF70 and the recovered volume/query slots.
// This is an explicit owner adapter, not a physical backend or save format.
internal sealed class Sys4NativePcmBgmBackend : ISys4NativeBgmFadeBackend
{
    private readonly ISys4NativePcmMusicTables tables;
    private ISys4NativePcmSound? sound;
    private ISys4NativePcmCatalog? catalog;
    internal object? MusicControl408 { get; set; }
    internal Action<int>? Opened952; // 0044EAB0 marks the table's resource as used; preparation does not.
    internal int Mode40C { get; private set; } // MusicBase0046AC10: zero.
    internal int LastStartResult { get; private set; }
    internal Sys4NativePcmBgmBackend(ISys4NativePcmMusicTables tables)
    { this.tables = tables ?? throw new ArgumentNullException(nameof(tables)); }

    //0046DE80 copies both bindings; rebinding is an authored operation.
    internal void Bind(ISys4NativePcmSound? sound, ISys4NativePcmCatalog? catalog)
    { this.sound = sound; this.catalog = catalog; }
    public int ReadStoredBaseVolume() => sound?.ReadChannelBaseVolume(11) ?? 1;
    public void StoreBaseVolume(int volume) => sound?.StoreChannelBaseVolume(11, volume);
    public void SetBaseAndPhysicalVolume(int volume) => sound?.SetChannelVolume(11, volume);
    public void ApplyPhysicalVolume(int volume) => sound?.ApplyChannelVolume(11, volume);
    public bool IsPlaying() => (sound?.Query(11) ?? 0) != 0;
    public void Stop() => sound?.StopChannel(11);
    public void Start(int soundId, int loopMode) => LastStartResult = StartOwned(soundId, loopMode);

    // Side-effect-free resolution of a flat sound ID exactly as StartOwned performs it (535 prepared streams); null where StartOwned would not load a plain resource.
    internal Sys4NativePcmResource? ResolveForPreparation(int soundId)
    {
        if (sound == null || catalog == null) return null;
        var selection = unchecked((uint)soundId);
        if ((selection & 0xff000000u) != 0 || selection < 2 || tables.FlatCount <= selection - 2) return null;
        var temporaryMode = 0; var word = tables.ReadFlatWord(selection - 2);
        var resource = catalog.Resolve(MusicControl408, word, ref temporaryMode) as Sys4NativePcmResource;
        if (resource != null && catalog is Sys4NativeVfsPcmCatalog vfsCatalog) vfsCatalog.Retain(word, resource); // 539: the later in-frame resolve reuses these bytes
        return resource;
    }

    // 964: the same in two halves. This one reads the table; the returned read runs on any thread; Retain964 is for the owning thread again.
    internal Func<Sys4NativePcmResource>? ReadForPreparation964(int soundId)
    {
        if (sound == null || !(catalog is Sys4NativeVfsPcmCatalog vfsCatalog)) return null;
        var selection = unchecked((uint)soundId);
        if ((selection & 0xff000000u) != 0 || selection < 2 || tables.FlatCount <= selection - 2) return null;
        return tables.ReadFlatWord(selection - 2) is uint word && (word & 0xff000000u) == 0 ? () => vfsCatalog.Read964(word) : null;
    }
    internal void Retain964(Sys4NativePcmResource resource) => (catalog as Sys4NativeVfsPcmCatalog)?.Retain(unchecked((uint)resource.SourceId), resource);

    internal int StartOwned(int soundId, int mode)
    {
        // Successful absent-owner return is not a playback observation.
        if (sound == null || catalog == null) return 1;
        var selection = unchecked((uint)soundId);
        object? word;
        if ((selection & 0xff000000u) == 0)
        {
            if (selection < 2) return 0;
            var index = selection - 2;
            if (tables.FlatCount <= index) return 0;
            word = tables.ReadFlatWord(index); // No native null guard here.
        }
        else
        {
            var bank = soundId >> 24; // Native SAR, not unsigned top byte.
            if (bank < 1 || tables.PackedBankCount <= unchecked((uint)(bank - 1))) return 0;
            var index = selection & 0xffffffu;
            if (index < 1 || tables.ReadPackedCount((uint)(bank - 1)) <= index - 1) return 0;
            word = tables.ReadPackedAllocationWord((uint)(bank - 1), index);
            if (word == null) return 0;
        }
        Mode40C = mode;
        // Resolver output points at stack argument, not retained field40C.
        var temporaryMode = mode;
        var resolved = catalog.Resolve(MusicControl408, word, ref temporaryMode);
        if (word is uint opened) Opened952?.Invoke(unchecked((int)opened));
        if (sound.LoadChannel(11, catalog, resolved) == 0) return 0;
        return sound.StartChannel(11, Mode40C);
    }
}
}
