#nullable enable
using System;

namespace Kamidori.Scripting
{
// Opcode-facing SE owner seam used by Sys4AudioState when canonical native SE is attached.
internal interface ISys4NativeSeOwner
{
    int Load(int channel, int soundId);   // 0048A0E0 via 0xB4.
    int Start(int channel, int mode);     // 0048A1A0 via 0xB5 (mode0) / 0xBA (mode1).
    int Stop(int channel);                // 0048A1D0 via 0xB6.
    int ReadIdentity(int channel);        // SE+4BC[channel].
}

// Native SE manager (engine+1401C): constructor 00489FB0 zeroes +408/+40C/+410 and
// the 13-entry identity table +4BC, sets enable +414=1. 00415A20 binds it through
// 0048A0B0(context410, sound408, resourceManager40C). 0044EAB0 runs on the resource
// manager (+40C) with +410 as its auxiliary argument; 0048AF80 runs on Sound (+408).
internal sealed class Sys4NativeSeManager : ISys4NativeSeOwner
{
    internal const int SavedReloadChannelCount728=10; //0048A200@48A24B.
    private readonly int[] identity4BC = new int[Sys4NativeSoundBankProtocol.ChannelCount];
    private readonly bool[] written974 = new bool[Sys4NativeSoundBankProtocol.ChannelCount]; // By a command of this session.
    internal bool Written974(int channel) => written974[channel];
    private ISys4NativePcmSound? sound408;
    private ISys4NativePcmCatalog? resources40C;
    private object? context410;
    internal Action<int>? Opened952; // 0044EAB0 marks the resource as used in the file database.
    internal int Enabled414 { get; set; } = 1; // 00489FB0; later writers unassessed.
    internal bool Bound => sound408 != null && resources40C != null;
    internal bool SoundBound408 => sound408 != null; // engine+14424 as tested by 00408460.
    internal bool HasAnyBinding729=>sound408!=null||resources40C!=null||context410!=null;

    //0048A0B0: +408=sound, +40C=resource manager, +410=context.
    internal void Bind(object? context, ISys4NativePcmSound? sound, ISys4NativePcmCatalog? resources)
    { context410 = context; sound408 = sound; resources40C = resources; }

    public int ReadIdentity(int channel)
    {
        if ((uint)channel >= Sys4NativeSoundBankProtocol.ChannelCount) throw new NotSupportedException("Uncaptured SE identity index.");
        return identity4BC[channel];
    }

    //40FAA0 copies all ten identities before0048A200 reloads positive IDs.
    //This differs from opcode B4: nonpositive saved IDs do NOT unload buffers,
    //enable414 is not consulted, and the load return value is not inspected.
    //No VM/load binding until caller-buffer ownership and adoption are proven.
    internal void RestoreSavedIdentities728(ReadOnlySpan<int> identities)
    {
        if(identities.Length!=SavedReloadChannelCount728)
            throw new ArgumentException("Native saved SE requires exactly ten identities.",nameof(identities));
        identities.CopyTo(identity4BC);
        if(sound408==null||resources40C==null)return;
        for(int channel=0;channel<SavedReloadChannelCount728;channel++)
        {
            int saved=identity4BC[channel];
            if(saved<=0)continue;
            int temporary=saved;
            var resource=resources40C.Resolve(context410,unchecked((uint)saved),ref temporary);Opened952?.Invoke(saved);
            sound408.LoadChannel(channel,resources40C,resource);
        }
    }

    //0048A0E0(channel,soundId): unbound returns1 without identity change. Load
    // failure closes the resource and throws natively; managed rejects instead.
    public int Load(int channel, int soundId)
    {
        if (sound408 == null || resources40C == null) return 1;
        int temporary = soundId; // 0044EAB0 output argument aliases the stack operand.
        var resource = resources40C.Resolve(context410, unchecked((uint)soundId), ref temporary); Opened952?.Invoke(soundId);
        if (sound408.LoadChannel(channel, resources40C, resource) != 1)
        {
            (resource as ISys4NativeResourceHandle)?.Close();
            throw new NotSupportedException("Native SE load failure throws after closing its resource.");
        }
        written974[channel] = true;
        identity4BC[channel] = soundId; // Native stores the original operand value.
        return 1;
    }

    //0048A1A0: requires Sound and enable414, then 0048AAE0(channel,mode).
    public int Start(int channel, int mode) => sound408 != null && Enabled414 != 0 ? sound408.StartChannel(channel, mode) : 1;

    //0048A1D0: with Sound, 0048ADA0 unload then identity clear;returns1.
    public int Stop(int channel)
    {
        if (sound408 == null) return 1;
        if (!(sound408 is ISys4NativeSoundUnload unload)) throw new NotSupportedException("SE stop requires the native unload owner.");
        unload.UnloadChannel(channel);
        written974[channel] = true;
        identity4BC[channel] = 0;
        return 1;
    }
}

internal interface ISys4NativeSoundUnload { int UnloadChannel(int channel); } // 0048ADA0.
}
