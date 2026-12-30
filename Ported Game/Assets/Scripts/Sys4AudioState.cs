#nullable enable
using System.Collections.Generic;

namespace Kamidori.Scripting
{

public sealed class Sys4AudioChannel
{
    public int ChannelId { get; }
    public int SoundId { get; internal set; }
    public bool IsPlaying { get; internal set; }
    public int RestartCount { get; internal set; }
    public int PlaybackRequestSerial { get; internal set; }
    public int LoopMode { get; internal set; }
    public bool HasPendingBackendState { get; internal set; }

    internal Sys4AudioChannel(int channelId, int soundId)
    {
        ChannelId = channelId;
        SoundId = soundId;
        IsPlaying = false; // 0xB4 loads buffer; 0xB5/0xBA/0x2BF starts it.
    }
}

// Engine-neutral mirror of native 13-channel sound-effect table. Unity audio consumes events later.
public sealed class Sys4AudioState
{
    public Sys4DelayedChannelState DelayedChannels { get; } = new();
    private readonly Dictionary<int, Sys4AudioChannel> _channels = new();
    private readonly int[] _nativeVolumeBanks = new int[5];
    private readonly int[] _nativeEnableBanks = new int[5];
    private int _playbackRequestSerial;
    private Sys4NativeBgmFade? _nativeBgm;
    private ISys4NativeSoundPlayingQuery? nativeSoundPlaying;
    internal bool NativeSoundPlayingAttached=>nativeSoundPlaying!=null;
    internal bool NativeSoundPlayingRecorded=>nativeSoundPlaying is ISys4RecordedNativeSoundPlayingQuery;
    internal void AttachNativeSoundPlaying(ISys4NativeSoundPlayingQuery query)
    {
        if(query==null||nativeSoundPlaying!=null)
            throw new System.InvalidOperationException("Native sound query requires a fresh explicit owner.");
        nativeSoundPlaying=query;
    }
    private ISys4NativeSeOwner? nativeSe;
    internal bool NativeSeAttached=>nativeSe!=null;
    internal bool NativeSavedSeIdentitiesKnown729 {get;private set;}
    internal Sys4NativeSeManager? NativeSavedSeManager729=>NativeSavedSeIdentitiesKnown729?nativeSe as Sys4NativeSeManager:null;
    internal Sys4NativeSeManager? NativeSeManager974=>nativeSe as Sys4NativeSeManager;
    //Fresh blocked candidate only: one canonical SE owner, initially unbound.
    //Raw saved IDs are known; caller buffers/backend/config are not inferred.
    internal void RestoreNativeSavedSeIdentities729(System.ReadOnlySpan<int> identities)
    {
        if(nativeSe!=null||NativeSavedSeIdentitiesKnown729||_channels.Count!=0||PlayCount!=0||
            nativeSoundPlaying!=null||nativeSettings!=null||_nativeBgm!=null)
            throw new System.InvalidOperationException("Saved SE identities require a fresh unbound audio graph.");
        var owner=new Sys4NativeSeManager();owner.RestoreSavedIdentities728(identities);
        nativeSe=owner;NativeSavedSeIdentitiesKnown729=true;
    }
    // Canonical native SE owner (engine+1401C). Mirror counts remain engine-neutral.
    internal void AttachNativeSe(ISys4NativeSeOwner owner)
    {
        if(owner==null||nativeSe!=null)
            throw new System.InvalidOperationException("Native SE requires a fresh explicit owner.");
        nativeSe=owner;
    }
    private ISys4NativeSoundSettings? nativeSettings;
    internal bool NativeSoundSettingsAttached738=>nativeSettings!=null;
    internal Sys4NativeSoundPreferenceSnapshot923 CaptureNativeSoundPreferences923(int maximumBytes)=>
        Sys4NativeSoundPreferenceSnapshot923.Capture(nativeSettings,maximumBytes);
    internal void RequireNativeSoundPreferencesUnchanged923(Sys4NativeSoundPreferenceSnapshot923 snapshot)=>snapshot.RequireUnchanged(nativeSettings);
    // 662: canonical 0xC6/0x1BA native setting dispatch on the shared Sound owner.
    internal void AttachNativeSoundSettings(ISys4NativeSoundSettings owner)
    {
        if(owner==null||nativeSettings!=null)
            throw new System.InvalidOperationException("Native sound settings require a fresh explicit owner.");
        nativeSettings=owner;
    }
    internal void ValidateNativeSoundSave()
    {
        if(nativeSoundPlaying!=null||nativeSe!=null)
            throw new System.NotSupportedException("Native Sound producer/channel persistence is not implemented.");
    }
    private ISys4NativeBgmFadeBackend? _nativeBgmBackend;
    private Sys4NativeBgmFadeManager? _nativeBgmManager;
    private System.Func<uint>? _nativeBgmClock;
    internal Sys4NativeBgmFade? NativeBgm=>_nativeBgm;
    // Only the VM's guarded execution-boundary observation calls this method.
    // Immutable managed fields only; no backend or clock effects.
    internal Sys4NativeBgmFadeManager.Snapshot730 CaptureNativeLoadCaller737()=>
        (_nativeBgmManager??throw new System.InvalidOperationException("Caller music manager is unbound.")).CaptureForCandidate730();
    internal bool NativeSavedMusicTrackKnown724 {get;private set;}
    private int nativeSavedMusicIdentity785;
    internal int NativeSavedMusicIdentity785=>NativeSavedMusicTrackKnown724?nativeSavedMusicIdentity785:
        throw new System.InvalidOperationException("No admitted saved music identity.");
    internal bool ObservedLoadCallerBound750 {get;private set;}
    // A diagnostic proposed graph, not a native knownness or execution permit.
    internal void BindObservedLoadCaller750(Sys4NativeBgmFadeManager.Snapshot730 snapshot,
        ISys4NativeBgmFadeBackend backend,Sys4TransitionState flags,System.Func<uint> clock)
    {
        if(snapshot==null||backend==null||clock==null||flags==null)throw new System.ArgumentNullException();
        if(ObservedLoadCallerBound750||!NativeSavedMusicTrackKnown724||!NativeSavedSeIdentitiesKnown729||
            !NativeSoundSettingsAttached738||!NativeSoundPlayingAttached||_nativeBgm!=null||_nativeBgmManager!=null||_nativeBgmClock!=null||
            BgmPlayRequestCount!=0)
            throw new System.InvalidOperationException("Observed caller binding requires the prepared private canonical audio owner.");
        var graph=Sys4NativeBgmFadeManager.CreateObservedBinding750(snapshot,backend,flags,BgmSoundId);
        _nativeBgm=graph.Fade;_nativeBgmManager=graph.Manager;_nativeBgmBackend=backend;_nativeBgmClock=clock;
        ObservedLoadCallerBound750=true;MirrorNativeBgm();
    }
    //Only called while constructing a new unpublished blocked save candidate.
    //This restores40C, not loop/fade/config/backend/clock knownness or playback.
    internal void RestoreNativeSavedMusicTrack724(int track)
    {
        if(NativeSavedMusicTrackKnown724||_nativeBgm!=null||BgmPlayRequestCount!=0)
            throw new System.InvalidOperationException("Saved music requires a fresh unbound audio owner.");
        BgmSoundId=track;nativeSavedMusicIdentity785=track;NativeSavedMusicTrackKnown724=true;
    }
    internal void AttachNativeBgmBackend(ISys4NativeBgmFadeBackend backend,Sys4TransitionState flags,System.Func<uint> clock)
    {
        if(_nativeBgm!=null)throw new System.InvalidOperationException("Native BGM backend already attached.");
        if(clock==null)throw new System.ArgumentNullException(nameof(clock));
        _nativeBgm=new Sys4NativeBgmFade(backend){DesiredTrack=BgmSoundId,LoopMode=BgmLoopMode};
        _nativeBgmBackend=backend;
        _nativeBgmManager=new Sys4NativeBgmFadeManager(_nativeBgm,flags);_nativeBgmClock=clock;
    }
    private void MirrorNativeBgm()
    {
        BgmSoundId=_nativeBgm!.DesiredTrack;BgmLoopMode=_nativeBgm.LoopMode;
        BgmFadeProgress=_nativeBgm.Progress;BgmFadeStep=_nativeBgm.Step;
        LastBgmAppliedVolume=_nativeBgm.LastAppliedPhysicalVolume;
    }
    internal void PollNativeBgm(System.Func<bool> voiceEnded,int field72094,int field72098)
    {
        if(_nativeBgmManager==null)return;
        _nativeBgmManager.TryBeginVoiceRestoration(voiceEnded,field72094,field72098,_nativeBgmClock!);
        _nativeBgmManager.Advance(_nativeBgmClock!);MirrorNativeBgm();
    }

    public Sys4AudioState()
    {
        // SYS4433 Sound0048A620: master+530 and channel gains=10000;
        // engine00413E50@00414298: SE/voice/movie gains=10000.
        // Initialized PCM music uses Sound channel11's same default gain.
        // Reg00471270: sound.Music=0 (PCM enabled), SE/Voice/Movie=1.
        for(var bank=0;bank<_nativeVolumeBanks.Length;bank++)_nativeVolumeBanks[bank]=10000;
        for(var bank=2;bank<_nativeEnableBanks.Length;bank++)_nativeEnableBanks[bank]=1;
    }

    public int PlayCount { get; private set; }
    public int RestartCount { get; private set; }
    public int StopCount { get; private set; }
    public int IgnoredControlCount { get; private set; }
    public int LoopRestartCount { get; private set; }
    public int PendingBackendClearCount { get; private set; }
    public int LastRestartChannel { get; private set; } = -1;
    public int LastRestartLoopMode { get; private set; } = -1;
    public bool SoundBackendAvailable { get; set; } = true;
    public bool SoundControlAvailable { get; set; } = true;
    public int BgmResetCount { get; private set; }
    public int BgmFadeCompletionCount { get; private set; }
    public int BgmPlayRequestCount { get; private set; }
    public int BgmBackendStartCount { get; private set; }
    public int BgmReuseCount { get; private set; }
    public int BgmStopCount { get; private set; }
    public int BgmVolumeApplyCount { get; private set; }
    public int BgmSoundId { get; private set; }
    public int BgmLoopMode { get; private set; }
    public int BgmFadeProgress { get; private set; }
    public int BgmFadeStep { get; set; } = 1;
    public int BgmFadeRequestCount { get; private set; }
    public int BgmFadeForcedCompletionCount { get; private set; }
    public int BgmFadeTargetVolume { get; private set; }
    public int BgmFadeRawDuration { get; private set; }
    public int BgmFadeDurationTicks { get; private set; }
    public int LastBgmFadeAdvanceTicks { get; private set; } = -1;
    public int LastBgmAppliedVolume { get; private set; } = -1;
    public bool VoiceBackendAvailable { get; set; } = true;
    public bool VoiceIndexAvailable { get; set; } = true;
    public bool VoiceFadeBackendAvailable { get; set; } = true;
    public int VoicePlayRequestCount { get; private set; }
    public int VoiceBackendStartCount { get; private set; }
    public int VoiceIgnoredBackendCount { get; private set; }
    public int VoiceSoundId { get; private set; }
    public int VoiceLoopMode { get; private set; }
    public bool SuppressVoicePresentationRequests { get; set; }
    public bool LastVoiceRequestSuppressed { get; private set; }
    public int VoiceFadeRequestCount { get; private set; }
    public int LastVoiceFadeTargetVolume { get; private set; } = -1;
    public int KeepMusicVolume { get; set; }
    public int MusicFadeOnVoicePlaying { get; set; } = 1;
    public int MusicFadeOnVoicePlayingVolume { get; set; } = 50;
    public int ActiveChannelCount => _channels.Count;
    public int ChannelPlayingQueryCount { get; private set; }
    public int VolumeBankWriteCount { get; private set; }
    public int EnableBankWriteCount { get; private set; }

    public void SeedCurrentBgm(int soundId, int loopMode)
    {
        BgmSoundId = soundId;
        BgmLoopMode = loopMode;
    }

    public bool TrySetNativeVolumeBank(int bank, int value)
    {
        if (unchecked((uint)bank) >= _nativeVolumeBanks.Length)
            return false;
        // 0041E760: per-bank native setter (movie propagation precedes the bank1 music setter).
        nativeSettings?.SetVolume(bank, value);
        // PCM0046DEA0 routes the normal base setter to Sound channel11.
        // This deliberately applies physical gain as well; fade-only updates
        // use the distinct backend ApplyPhysicalVolume operation.
        // Canonical music base (direct or journal-bound): 00469DF0 sets the paired backend, then the current one.
        if(bank==1&&_nativeBgmBackend is ISys4NativePairedMusicVolume {HasPairedVolume:true} paired)paired.SetPairedVolume(value);
        if(bank==1&&_nativeBgmBackend!=null)_nativeBgmBackend.SetBaseAndPhysicalVolume(value);
        _nativeVolumeBanks[bank] = value;
        VolumeBankWriteCount++;
        return true;
    }

    public bool TryGetNativeVolumeBank(int bank, out int value)
    {
        if (unchecked((uint)bank) >= _nativeVolumeBanks.Length)
        {
            value = 0;
            return false;
        }
        // PCM0046DF00 reads stored Sound+528, never the last ducked gain.
        // Keep the observation in the attached ordered backend journal.
        // C5 (004291D0) queries the same stored configuration for every bank.
        // Known imported/C6 values win; unrecovered first-run defaults retain
        // the existing fallback rather than inventing stored values.
        value = nativeSettings is Sys4NativeSoundSettings settings&&settings.TryReadStoredVolume923(bank,out int known)?known
            :bank==1&&nativeSettings?.StoredMusicVolume is int stored?stored
            :bank==1&&_nativeBgmBackend!=null?_nativeBgmBackend.ReadStoredBaseVolume():_nativeVolumeBanks[bank];
        return true;
    }

    public bool TrySetNativeEnableBank(int bank, int value)
    {
        if (bank is < 1 or > 4)
            return false;
        // 663B: before the first Music Off, keep the PCM stored base as the stored sound_Volume1 stand-in.
        if(bank==1&&value==0&&nativeSettings is {StoredMusicVolume:null,StoredMusic:>=0}&&_nativeBgmBackend!=null)
            nativeSettings.CaptureMusicVolume(_nativeBgmBackend.ReadStoredBaseVolume());
        nativeSettings?.SetEnabled(bank, value); // 0041E910.
        _nativeEnableBanks[bank] = value;
        EnableBankWriteCount++;
        return true;
    }

    // Stored sound_Music selector (movie category1 enable is selector>=0), canonical settings only.
    internal bool TryGetNativeStoredMusic(out int value)
    {
        value = nativeSettings?.StoredMusic ?? 0;
        return nativeSettings != null;
    }

    public bool TryGetNativeEnableBank(int bank, out int value)
    {
        if (bank is < 1 or > 4)
        {
            value = 0;
            return false;
        }
        value = bank == 1 && nativeSettings != null ? nativeSettings.QueryMusicEnabled() : _nativeEnableBanks[bank];
        return true;
    }

    public bool Play(int soundId, int channelId)
    {
        if (!IsValidChannel(channelId))
            return false;
        nativeSe?.Load(channelId, soundId); //0041E250→0048A0E0.
        _channels[channelId] = new Sys4AudioChannel(channelId, soundId)
        {
            PlaybackRequestSerial = ++_playbackRequestSerial
        };
        PlayCount++;
        return true;
    }

    public void Restart(int channelId, int loopMode = 0)
    {
        if(nativeSe!=null){nativeSe.Start(channelId,loopMode);return;} //0041E290→0048A1A0.
        if (!SoundBackendAvailable || !SoundControlAvailable || !IsValidChannel(channelId) ||
            !_channels.TryGetValue(channelId, out var channel))
        {
            IgnoredControlCount++;
            return;
        }
        if (channel.HasPendingBackendState)
        {
            channel.HasPendingBackendState = false;
            PendingBackendClearCount++;
        }
        channel.IsPlaying = true;
        channel.LoopMode = loopMode;
        channel.PlaybackRequestSerial = ++_playbackRequestSerial;
        channel.RestartCount++;
        RestartCount++;
        if (loopMode != 0)
            LoopRestartCount++;
        LastRestartChannel = channelId;
        LastRestartLoopMode = loopMode;
    }

    public bool MarkPendingBackendState(int channelId)
    {
        if (!_channels.TryGetValue(channelId, out var channel))
            return false;
        channel.HasPendingBackendState = true;
        return true;
    }

    public void Stop(int channelId)
    {
        if(nativeSe!=null){nativeSe.Stop(channelId);_channels.Remove(channelId);StopCount++;return;} //0041E2D0→0048A1D0.
        if (!IsValidChannel(channelId))
        {
            IgnoredControlCount++;
            return;
        }
        _channels.Remove(channelId);
        StopCount++;
    }

    public bool TryGetChannel(int channelId, out Sys4AudioChannel channel) =>
        _channels.TryGetValue(channelId, out channel!);

    internal int QueryChannelLoops968(int channelId)=>(nativeSoundPlaying as ISys4NativeSoundLoopQuery968??
        throw new System.NotSupportedException("The loop count of a voice requires the recorded Sound channel owner.")).QueryLoops968(channelId);

    public bool QueryChannelPlaying(int channelId)
    {
        ChannelPlayingQueryCount++;
        if(nativeSoundPlaying!=null)return nativeSoundPlaying.Query(channelId)!=0;
        if (!SoundBackendAvailable || !SoundControlAvailable || !IsValidChannel(channelId))
            return false;
        return _channels.TryGetValue(channelId, out var channel) && channel.IsPlaying;
    }

    public void ResetBgm(bool completedPendingFade)
    {
        BgmResetCount++;
        if (completedPendingFade)
            AdvanceBgmFade(100);
        if(_nativeBgm!=null){_nativeBgm.Stop();MirrorNativeBgm();}
    }

    public void AdvanceBgmFade(int ticks)
    {
        LastBgmFadeAdvanceTicks = ticks;
        if(_nativeBgm!=null)
        {
            if(!_nativeBgm.Advance(ticks))BgmFadeCompletionCount++;
            MirrorNativeBgm();return;
        }
        BgmFadeProgress = System.Math.Min(100,
            unchecked(BgmFadeProgress + unchecked((ticks + 1) * BgmFadeStep)));
        if (BgmFadeProgress >= 100)
            BgmFadeCompletionCount++;
    }

    public void StartBgmFade(int targetVolume, int rawDuration, bool effectsSuppressed)
    {
        BgmFadeRequestCount++;
        BgmFadeTargetVolume = targetVolume;
        BgmFadeRawDuration = rawDuration;
        BgmFadeProgress = 0;
        if(_nativeBgmManager!=null)
        {
            BgmFadeDurationTicks=effectsSuppressed?rawDuration:rawDuration<1000?rawDuration/10:rawDuration/100;
            _nativeBgmManager.StartAuthored(targetVolume,rawDuration,_nativeBgmClock!);
            if(effectsSuppressed){BgmFadeForcedCompletionCount++;LastBgmFadeAdvanceTicks=100;}
            MirrorNativeBgm();return;
        }
        if (effectsSuppressed)
        {
            BgmFadeDurationTicks = rawDuration;
            BgmFadeStep = rawDuration;
            AdvanceBgmFade(100);
            BgmFadeForcedCompletionCount++;
            return;
        }

        BgmFadeDurationTicks = rawDuration < 1000 ? rawDuration / 10 : rawDuration / 100;
        BgmFadeStep = rawDuration < 1000 ? 10 : 1;
    }

    public void PlayBgm(int soundId, int loopMode)
        =>PlayBgmOwned(soundId,loopMode,false);
    internal void PlayNativeBgmOnce(int soundId)
    {
        if(_nativeBgm==null)throw new System.InvalidOperationException("Native B9 requires explicit BGM owner.");
        PlayBgmOwned(soundId,0,true);
    }
    internal void PlayNativeBgmLoop724(int soundId)
    {
        if(_nativeBgm==null)throw new System.InvalidOperationException("Native B7 requires explicit BGM owner.");
        PlayBgmOwned(soundId,1,true);
    }
    private void PlayBgmOwned(int soundId,int loopMode,bool force)
    {
        BgmPlayRequestCount++;
        if(_nativeBgm!=null)
        {
            var reused=!force&&soundId!=0&&_nativeBgm.DesiredTrack==soundId&&_nativeBgm.LoopMode==loopMode;
            var stopped=soundId==0&&_nativeBgm.DesiredTrack==0;
            if(force)_nativeBgm.ForcePlay(soundId,loopMode);else _nativeBgm.Play(soundId,loopMode);MirrorNativeBgm();
            if(reused)BgmReuseCount++;else if(stopped)BgmStopCount++;else BgmBackendStartCount++;
            return;
        }
        if (soundId != 0 && BgmSoundId == soundId && BgmLoopMode == loopMode)
        {
            BgmReuseCount++;
            return;
        }

        BgmLoopMode = loopMode;
        if (soundId == 0 && BgmSoundId == 0)
        {
            BgmStopCount++;
            return;
        }
        if (soundId != 0)
            BgmSoundId = soundId;
        BgmBackendStartCount++;
    }

    public void ApplyVoiceFadeVolumePolicy(int nativeField72094)
    {
        if (KeepMusicVolume != 1 || MusicFadeOnVoicePlaying != 1 || nativeField72094 != 0)
            return;
        LastBgmAppliedVolume = unchecked(MusicFadeOnVoicePlayingVolume * 100);
        _nativeBgm?.ApplyPhysicalVolume(LastBgmAppliedVolume);
        BgmVolumeApplyCount++;
    }

    public bool TryBeginVoicePlaybackFade(int nativeField72098, uint controlFlags)
    {
        if (!VoiceFadeBackendAvailable || MusicFadeOnVoicePlaying == 0 ||
            (controlFlags & 0x200) != 0 || (nativeField72098 & 1) != 0)
            return false;
        var target = unchecked(MusicFadeOnVoicePlayingVolume * 100);
        if (target == 0)
            target = 100;
        LastVoiceFadeTargetVolume = target;
        VoiceFadeRequestCount++;
        if(_nativeBgm!=null)
        {
            _nativeBgm.Start(target,10);AdvanceBgmFade(100);return true;
        }
        StartBgmFade(target, 10, false);
        AdvanceBgmFade(100);
        return true;
    }

    public void PlayVoice(int soundId, int loopMode, bool suppressPresentation = false)
    {
        VoicePlayRequestCount++;
        LastVoiceRequestSuppressed = SuppressVoicePresentationRequests || suppressPresentation;
        if (!VoiceBackendAvailable)
        {
            VoiceIgnoredBackendCount++;
            return;
        }
        VoiceSoundId = soundId;
        VoiceLoopMode = loopMode;
        VoiceBackendStartCount++;
    }

    private static bool IsValidChannel(int channelId) => unchecked((uint)channelId) < 13;
}
}
