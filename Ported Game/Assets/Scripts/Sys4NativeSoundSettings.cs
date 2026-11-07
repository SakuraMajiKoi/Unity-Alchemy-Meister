#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
// 662: native sound-setting dispatch on the shared Sound owner, attached only by the canonical session.
// 0xC6 FUN_0041E760(bank,value) and 0x1BA FUN_0041E910(bank,value); evidence in
// Tools/Artifacts/OpcodeBatch/native-sc0000-next-c2/opcode-0C6.txt, native-config3-audio/*.txt,
// native-sc0000-next-1bc/opcode-1BA.txt, CombatC2g2/NativeCallers/function-004083c0/408460/4084f0/408570.txt
// and the 662 trusted Ghidra export of 0048B2B0.
internal interface ISys4NativeSoundSettings
{
    void SetVolume(int bank, int value);
    void SetEnabled(int bank, int value);
    int QueryMusicEnabled();
    int StoredMusic { get; }
    int? StoredMusicVolume { get; }
    void CaptureMusicVolume(int value);
}

internal sealed class Sys4NativeSoundSettings : ISys4NativeSoundSettings
{
    private readonly Sys4NativeSoundBankProtocol protocol;
    private readonly ISys4NativePcmSound sound;
    private readonly Sys4NativeSeManager se;
    private readonly Sys4VoiceTextPlaybackState voice;
    private readonly Func<int> currentMovies;
    private readonly Func<uint> hostFlagsA5198;
    private readonly Sys4NativeMusicBackends? music;
    private readonly Func<Sys4NativeBgmFade?> bgm;
    // Stored "sound_Music" (00471270 first run, NOSETMUSIC-mapped); the music base +408 selector starts equal (00469DB0).
    public int StoredMusic { get; private set; }
    // Stored "sound_Volume1": native 0xC5 (004291D0) reads the stored configuration, not the music backend.
    // The first-run stored value (00471270 registers -1) and its getter handling are unrecovered, so the
    // value is known only once 0xC6 writes it or, before the first Music Off, from the PCM stored base.
    private readonly int?[] storedVolumes923=new int?[5]; // C5/C6 native banks0..4.
    public int? StoredMusicVolume => storedVolumes923[1];
    public void CaptureMusicVolume(int value) => storedVolumes923[1] ??= value;
    internal bool TryReadStoredVolume923(int bank,out int value)
    {
        value=0;
        if(unchecked((uint)bank)>=storedVolumes923.Length||!storedVolumes923[bank].HasValue)return false;
        value=storedVolumes923[bank]!.Value;return true;
    }
    // Engine +72080/+72084/+72088 category volumes. Their pre-write values are not recovered; only the
    // movie propagation reads them, which this owner refuses while any movie is current.
    internal int? SeVolume72080 { get; private set; }
    internal int? VoiceVolume72084 { get; private set; }
    internal int? MovieVolume72088 { get; private set; }
    // Values the native writes through the stored-configuration interface (+A4B78 vtable+0xC). Kept in memory only:
    // disk-backed system configuration remains PP3 and nothing is persisted.
    internal readonly List<(string Key, int Value)> StoredWrites = new();

    internal Sys4NativeSoundSettings(Sys4NativeSoundBankProtocol protocol, ISys4NativePcmSound sound, Sys4NativeSeManager se,
        Sys4VoiceTextPlaybackState voice, Func<int> currentMovies, Func<uint> hostFlagsA5198, int musicSelector,
        Sys4NativeMusicBackends? music, Func<Sys4NativeBgmFade?> bgm)
    {
        this.protocol = protocol ?? throw new ArgumentNullException(nameof(protocol));
        this.sound = sound ?? throw new ArgumentNullException(nameof(sound));
        this.se = se ?? throw new ArgumentNullException(nameof(se));
        this.voice = voice ?? throw new ArgumentNullException(nameof(voice));
        this.currentMovies = currentMovies ?? throw new ArgumentNullException(nameof(currentMovies));
        this.hostFlagsA5198 = hostFlagsA5198 ?? throw new ArgumentNullException(nameof(hostFlagsA5198));
        StoredMusic = musicSelector;
        this.music = music;
        this.bgm = bgm ?? throw new ArgumentNullException(nameof(bgm));
    }

    // 00406F80/004087E0/00406AC0 visit the ctx+56E60 movie bank and, under A5198 bit 0x2000, the dependent
    // movie sound. The canonical session has no movie-bank propagation owner attached, so require none current.
    private void RequireNoMovieAudio(string what)
    {
        if (currentMovies() != 0 || (hostFlagsA5198() & 0x2000) != 0)
            throw new NotSupportedException("Native " + what + " with a current movie needs ctx+56E60 movie propagation, not attached here.");
    }

    public void SetVolume(int bank, int value)
    {
        if(unchecked((uint)bank)>=5)throw new NotSupportedException("Native 0xC6 bank " + bank + " reports an error.");
        StoredWrites.Add(("sound_Volume"+bank,value));
        storedVolumes923[bank]=value;
        ApplyVolumeOwners725(bank,value);
    }
    private void ApplyVolumeOwners725(int bank,int value)
    {
        switch (bank)
        {
            case 0: // "sound_Volume0", 004087E0: movie/dependent propagation, then Sound 0048B2B0.
                RequireNoMovieAudio("master volume");
                protocol.SetMasterVolume(value);
                return;
            case 1: // "sound_Volume1", 004087B0: 00406F80(v,1) then music 00469DF0 (routed by Sys4AudioState's BGM backend).
                RequireNoMovieAudio("music volume");
                return;
            case 2: // "sound_Volume2", 00407C40: 00406F80(v,2), +72080=v, Sound 0048B2F0(i,v) for i=0..9.
                RequireNoMovieAudio("SE volume");
                SeVolume72080 = value;
                for (var channel = 0; channel < 10; channel++) sound.SetChannelVolume(channel, value);
                return;
            case 3: // "sound_Volume3": 00406F80(v,3), +72084=v, Sound 0048B2F0(12,v).
                RequireNoMovieAudio("voice volume");
                VoiceVolume72084 = value;
                sound.SetChannelVolume(12, value);
                return;
            case 4: // "sound_Volume4": 00406F80(v,4), +72088=v. No authored CONFIG site; kept exact for other callers.
                RequireNoMovieAudio("movie volume");
                MovieVolume72088 = value;
                return;
            default:
                throw new NotSupportedException("Native 0xC6 bank " + bank + " reports an error.");
        }
    }

    private bool storedStartupApplied725;
    internal Sys4NativeSoundInput724? StoredInput923 {get;private set;}
    //00415A20 re-applies nonnegative stored volumes in0..4 order without C6
    //configuration writes. Uses this SAME Sound/SE/voice/music owner graph.
    //Only explicit stored-input setup, inactive movie and enabled PCM profile
    //are admitted. Caller still must prove boot/preferences/merge provenance.
    internal void ApplyStoredStartup725(Sys4NativeStartupSoundConfig input)
    {
        if(input==null||!input.CompleteStoredInput725||storedStartupApplied725||StoredWrites.Count!=0)
            throw new InvalidOperationException("Fresh complete stored sound startup required.");
        if(input.StoredSound725!=1||music==null||input.Music!=Sys4NativeStartupSoundConfig.PcmMusicSelector||music.Selector408!=input.Music||StoredMusic!=input.Music)
            throw new NotSupportedException("Stored startup requires the existing enabled PCM profile.");
        RequireNoMovieAudio("stored startup");
        if(bgm()!=null)throw new InvalidOperationException("Stored startup must precede music facade attachment.");
        for(int channel=0;channel<Sys4NativeSoundBankProtocol.ChannelCount;channel++)
            if(protocol.ReadKnownChannel(channel)!=null||protocol.ReadCounter(channel)!=0||protocol.ReadPendingSeek(channel)!=0)
                throw new InvalidOperationException("Stored startup requires an inactive fresh Sound channel graph.");
        storedStartupApplied725=true; //never retry a partially applied host operation
        StoredInput923=input.StoredInput923;
        se.Enabled414=input.SeEnabled414;voice.NativeField14914=input.VoiceEnabled414;
        // Preserve raw stored values, including negative sentinel values; the
        // native startup skips their physical propagation, not their C5 cells.
        for(int bank=0;bank<input.Volume.Length;bank++)storedVolumes923[bank]=input.StoredVolume725(bank);
        for(int bank=0;bank<input.Volume.Length;bank++)
        {
            int value=input.StoredVolume725(bank);if(value<0)continue;
            ApplyVolumeOwners725(bank,value);
            if(bank==1){music.SetPairedVolume(value);music.SetBaseAndPhysicalVolume(value);}
        }
    }

    // 0xC7 FUN_00429300 bank1: stored sound_Music >= 0 ? 1 : 0 (other banks: stored value != 0).
    public int QueryMusicEnabled() => StoredMusic >= 0 ? 1 : 0;
    public void SetEnabled(int bank, int value)
    {
        switch (bank)
        {
            case 1: // 004083C0 (CombatC2g2/NativeCallers/function-004083c0.txt).
            {
                if (value != 0 ? StoredMusic >= 0 : StoredMusic < 0) return; // already in the requested state: return 1.
                var fade = bgm();
                if (music == null || fade == null) throw new NotSupportedException("Native music enable requires the canonical music base.");
                RequireNoMovieAudio("music enable"); // 00406AC0(1,value) movie propagation is not attached.
                var selector = value != 0 ? StoredMusic + 3 : StoredMusic - 3;
                StoredMusic = selector;
                StoredWrites.Add(("sound_Music", selector));
                var desired = fade.DesiredTrack; // +A5038 (music base +40C) saved before 00469DC0 clears it.
                fade.Stop();                     // 00469DC0 on the previous backend.
                fade.DesiredTrack = desired;
                music.Selector408 = selector;    // +A5034.
                fade.ForcePlay(0, fade.LoopMode); // 0046A1F0(0,+A5040): restart the retained track on the new backend.
                return;
            }
            case 2: // 00408460: SE manager +414.
                if ((value != 0 ? 1 : 0) == se.Enabled414) return;
                RequireNoMovieAudio("SE enable");
                if (se.Enabled414 == 0) se.Enabled414 = 1;
                else
                {
                    if (se.SoundBound408) for (var channel = 0; channel < 10; channel++) sound.StopChannel(channel); // 0048AB80.
                    se.Enabled414 = 0;
                }
                StoredWrites.Add(("sound_SE", se.Enabled414));
                return;
            case 3: // 004084F0: voice +14914; disabling stops channel 12 when voice +14908 is bound.
                if ((value != 0 ? 1 : 0) == (voice.NativeField14914 != 0 ? 1 : 0)) return;
                RequireNoMovieAudio("voice enable");
                if (voice.NativeField14914 == 0) voice.NativeField14914 = 1;
                else
                {
                    if (voice.HasSoundReceiver786) sound.StopChannel(12);
                    voice.NativeField14914 = 0;
                }
                StoredWrites.Add(("sound_Voice", voice.NativeField14914));
                return;
            case 4: // 00408570 compares the stored sound_Movie, whose first-run value is not registered by 00471270.
                throw new NotSupportedException("Native movie enable needs the unrecovered stored sound_Movie value.");
            default:
                throw new NotSupportedException("Native 0x1BA bank " + bank + " reports an error.");
        }
    }
}
}
