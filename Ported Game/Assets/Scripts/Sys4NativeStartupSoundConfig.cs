#nullable enable
using System;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
// First-run stored sound configuration read by 00415A20 (no persisted values).
// 00471270 registers sound:Music=0, sound:Voice=1, sound:SE=1 and, through the
// "sound:Volume%d" loop, sound:Volume0..4=-1. The authored settings parser maps
// NOSETMUSIC n (n!=0) to sound:Music=n-1 (00473B5A-00473BAC). Persisted values
// (00472530) are not modelled and their order relative to the parser is
// unassessed, so this owner only represents a first run.
internal sealed class Sys4NativeStartupSoundConfig
{
    internal const int PcmMusicSelector = 2; // music base [+434+4*2] = 0x540 PCM backend (0046DD50).
    internal int Music { get; }
    internal int? NoSetMusic { get; }
    internal int Voice { get; } = 1;
    internal int Se { get; } = 1;
    internal int[] Volume { get; } = { -1, -1, -1, -1, -1 };
    internal bool CompleteStoredInput725 {get;}
    internal int StoredSound725 {get;}
    internal Sys4NativeSoundInput724? StoredInput923 {get;private set;}
    private readonly int[]? storedVolumes725;
    internal int StoredVolume725(int bank)=>storedVolumes725==null?throw new InvalidOperationException("Stored input is unbound."):storedVolumes725[bank];

    private Sys4NativeStartupSoundConfig(int? noSetMusic)
    {
        NoSetMusic = noSetMusic;
        Music = noSetMusic is int n && n != 0 ? unchecked(n - 1) : 0;
    }

    internal static Sys4NativeStartupSoundConfig ResolveFirstRun(byte[] sys4ini)
    {
        if (sys4ini == null) throw new ArgumentNullException(nameof(sys4ini));
        return new Sys4NativeStartupSoundConfig(Sys4IndexReader.ReadStartupInteger(sys4ini, "NOSETMUSIC"));
    }

    private Sys4NativeStartupSoundConfig(int sound,int music,int se,int voice,int[] volumes)
    {
        StoredSound725=sound;Music=music;Se=se;Voice=voice;
        Array.Copy(volumes,Volume,Volume.Length);storedVolumes725=(int[])volumes.Clone();CompleteStoredInput725=true;
    }
    //An explicit complete stored-input projection, NOT a guessed merge with
    //authored defaults or proof of persistence/parser ordering. Missing keys
    //refuse before any host allocation or owner mutation.
    internal static Sys4NativeStartupSoundConfig FromCompleteStoredInput725(Sys4NativeSoundInput724 input)
    {
        if(input==null)throw new ArgumentNullException(nameof(input));
        int Read(string key)=>input.TryRead(key,out int value)?value:throw new InvalidOperationException("Incomplete stored sound startup input: "+key);
        int sound=Read("Sound"),music=Read("Music"),se=Read("SE"),voice=Read("Voice");
        var volumes=new int[5];for(int n=0;n<volumes.Length;n++)volumes[n]=Read("Volume"+n);
        return new Sys4NativeStartupSoundConfig(sound,music,se,voice,volumes){StoredInput923=input};
    }

    // 00469DB0 stores sound:Music at music base +408; every music operation then
    // dispatches through [+434+4*sel] (Sys4NativeMusicBackends). Startup supports only the PCM
    // selector; the MCI CD-audio (sel0, 00404100) and sel1 (004663A0) backends reject. The shared
    // null backend (sel<0) is reached later through 004083C0 Music Off.
    internal Sys4NativeMusicBackends SelectMusicBackend(ISys4NativeBgmFadeBackend pcm)
    {
        if (pcm == null) throw new ArgumentNullException(nameof(pcm));
        if (Music != PcmMusicSelector) throw new NotSupportedException("Native music backend " + Music + " is not implemented.");
        return new Sys4NativeMusicBackends(pcm, Music);
    }

    // 00415A20: SE (+14430) and voice (+14914) enables are stored value != 0.
    internal int SeEnabled414 => Se != 0 ? 1 : 0;
    internal int VoiceEnabled414 => Voice != 0 ? 1 : 0;
    // Volume0 < 0 skips 0048B2B0; Sound+530 keeps its constructor value.
    internal bool AppliesMasterVolume => Volume[0] >= 0;
}
}
