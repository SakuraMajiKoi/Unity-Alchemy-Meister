#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEngine;
using UnityEngine.Networking;

namespace Kamidori.Runtime
{

// Unity backend for the engine-neutral SYS4 audio state. Voice/SFX IDs are native
// zero-based SYS4INI ordinals. BGM opcode operands are decimal track numbers and
// resolve as BGM###.OGG (TITLE.BIN 0x24 => decimal 36 => BGM036.OGG).
public sealed class Sys4AudioPresenter : MonoBehaviour
{
    private readonly Dictionary<string, AudioClip> _clips = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<int, int> _sfxRequestSerials = new();
    private readonly int[] _sfxLoadTokens = new int[13];
    private readonly int[] _standaloneSfxLoadTokens = new int[13];
    private AudioSource[] _sfx = Array.Empty<AudioSource>();
    private AudioSource[] _standaloneSfx = Array.Empty<AudioSource>();
    private AudioSource? _bgm;
    private AudioSource? _voice;
    private IReadOnlyVfs? _vfs;
    private Sys4Vm? _vm;
    private Sys4Vm? _sfxOnlyVm;
    private readonly Dictionary<int, int> _configurationSfxRequestSerials = new();
    private int _configurationBgmRequestCount;
    private int _configurationVoiceRequestCount;
    private string _configurationMixerSignature = "";
    private int _bgmRequestCount;
    private int _voiceRequestCount;
    private int _bgmLoadToken;
    private int _voiceLoadToken;

    public int SuccessfulDecodeCount { get; private set; }
    public int PlaybackStartCount { get; private set; }
    public int DecodeFailureCount { get; private set; }
    public int VoiceLoadScheduleCount { get; private set; }
    private static readonly Func<int> preparationToken=()=>0;
    public string? LastPreparationError {get;private set;}
    public IEnumerator PrepareCurrentBattle(GameSession session)
    {
        LastPreparationError=null;
        Sys4Vm? vm=null;IReadOnlyList<int> sources=Array.Empty<int>(),bgmTracks=Array.Empty<int>();
        try
        {
            if(_vfs==null||_bgm==null||_voice==null)throw new InvalidOperationException("Audio presenter is not initialized.");
            vm=session.Prologue?.Vm??throw new InvalidOperationException("Audio preparation requires active game.");
            sources=session.CurrentBattleSoundSources();
            bgmTracks=session.CurrentBattleBgmTracks();
        }
        catch(Exception failure){LastPreparationError=failure.Message;}
        if(LastPreparationError!=null)yield break;
        var failures=DecodeFailureCount;
        var starts=PlaybackStartCount;var random=vm!.RandomState;var draws=vm.RandomModuloCount;
        foreach(var bgm in bgmTracks)
        {
            if(LastPreparationError!=null)yield break;
            yield return ObservePreparation(LoadAndPlay(bgm,_bgm!,false,"BGM",0,preparationToken,prepareOnly:true));
        }
        foreach(var id in sources)
        {
            if(LastPreparationError!=null)yield break;
            yield return ObservePreparation(LoadAndPlay(id,_voice!,false,"PCM",0,preparationToken,prepareOnly:true));
        }
        if(DecodeFailureCount!=failures)LastPreparationError="Battle audio preparation failed.";
        if(PlaybackStartCount!=starts||vm.RandomState!=random||vm.RandomModuloCount!=draws)
            LastPreparationError="Audio readiness changed playback or gameplay RNG.";
    }
    private IEnumerator ObservePreparation(IEnumerator work)
    {
        while(LastPreparationError==null)
        {
            object? next=null;var more=false;
            try{more=work.MoveNext();if(more)next=work.Current;}
            catch(Exception failure){LastPreparationError=failure.Message;}
            if(!more||LastPreparationError!=null)break;
            yield return next;
        }
        (work as IDisposable)?.Dispose();
    }

    public void Initialize(IReadOnlyVfs vfs)
    {
        _vfs = vfs ?? throw new ArgumentNullException(nameof(vfs));
        _bgm = CreateSource("SYS4 BGM");
        _voice = CreateSource("SYS4 Voice");
        _sfx = new AudioSource[13];
        _standaloneSfx = new AudioSource[13];
        for (var channel = 0; channel < _sfx.Length; channel++)
        {
            _sfx[channel] = CreateSource($"SYS4 SFX {channel}");
            _standaloneSfx[channel] = CreateSource($"SYS4 Host SFX {channel}");
        }
        if (FindFirstObjectByType<AudioListener>() == null)
            gameObject.AddComponent<AudioListener>();
    }

    public void Synchronize(Sys4Vm? vm, RegisteredSceneSafetyPolicy? safetyPolicy = null,
        bool muteVoiceForOpaqueShell = false)
    {
        if (_vfs == null || _bgm == null || _voice == null || vm == null)
            return;
        if (!ReferenceEquals(_vm, vm))
            Bind(vm);

        var audio = vm.AudioState;
        ApplyConfigurationMixer(audio,false);
        var muteVoice = muteVoiceForOpaqueShell || safetyPolicy?.ShouldMuteVoice(vm) == true;
        if (muteVoice && _voice.isPlaying)
            _voice.Stop();
        if (audio.BgmPlayRequestCount != _bgmRequestCount)
        {
            _bgmRequestCount = audio.BgmPlayRequestCount;
            _bgmLoadToken++;
            if (audio.BgmSoundId == 0)
                _bgm.Stop();
            else
                StartCoroutine(LoadAndPlay(audio.BgmSoundId, _bgm, audio.BgmLoopMode != 0,
                    "BGM", _bgmLoadToken, () => _bgmLoadToken));
        }
        if (audio.VoicePlayRequestCount != _voiceRequestCount)
        {
            _voiceRequestCount = audio.VoicePlayRequestCount;
            _voiceLoadToken++;
            _voice.Stop();
            if (!muteVoice && !audio.LastVoiceRequestSuppressed)
            {
                VoiceLoadScheduleCount++;
                StartCoroutine(LoadAndPlay(audio.VoiceSoundId, _voice, audio.VoiceLoopMode != 0,
                    "VOICE", _voiceLoadToken, () => _voiceLoadToken));
            }
        }

        for (var channel = 0; channel < _sfx.Length; channel++)
        {
            if (!audio.TryGetChannel(channel, out var state))
            {
                _sfx[channel].Stop();
                _sfxRequestSerials.Remove(channel);
                continue;
            }
            _sfxRequestSerials.TryGetValue(channel, out var observedRequest);
            if (state.PlaybackRequestSerial == observedRequest)
                continue;
            _sfxRequestSerials[channel] = state.PlaybackRequestSerial;
            _sfxLoadTokens[channel]++;
            _sfx[channel].Stop();
            StartCoroutine(LoadAndPlay(state.SoundId, _sfx[channel], state.LoopMode != 0,
                $"SFX[{channel}]", _sfxLoadTokens[channel], () => _sfxLoadTokens[channel], channel, state.IsPlaying));
        }
    }

    public void StopAll()
    {
        _bgmLoadToken++;
        _voiceLoadToken++;
        _bgm?.Stop();
        _voice?.Stop();
        for (var channel = 0; channel < _sfx.Length; channel++)
        {
            _sfxLoadTokens[channel]++;
            _standaloneSfxLoadTokens[channel]++;
            _sfx[channel].Stop();
            _standaloneSfx[channel].Stop();
        }
    }

    // CONFIG inherits TITLE's BGM but owns its SFX channels. Observe only those
    // script requests so binding CONFIG cannot stop the still-playing title track.
    public void SynchronizeSfxOnly(Sys4Vm? vm)
    {
        if (_vfs == null || vm == null)
            return;
        if (!ReferenceEquals(_sfxOnlyVm, vm))
        {
            _sfxOnlyVm = vm;
            _configurationSfxRequestSerials.Clear();
        }
        for (var channel = 0; channel < _sfx.Length; channel++)
        {
            if (!vm.AudioState.TryGetChannel(channel, out var state))
                continue;
            _configurationSfxRequestSerials.TryGetValue(channel, out var observedRequest);
            if (state.PlaybackRequestSerial == observedRequest)
                continue;
            _configurationSfxRequestSerials[channel] = state.PlaybackRequestSerial;
            _sfxLoadTokens[channel]++;
            _sfx[channel].Stop();
            StartCoroutine(LoadAndPlay(state.SoundId, _sfx[channel], state.LoopMode != 0,
                $"CONFIG-SFX[{channel}]", _sfxLoadTokens[channel], () => _sfxLoadTokens[channel], channel, state.IsPlaying));
        }
    }

    // CONFIG inherits TITLE's live BGM, then CONFIG3 can replace/restore it and
    // audition native BGM/SFX/voice IDs. Volume is native master*category/10000,
    // normalized once more for Unity's 0..1 AudioSource range.
    public void SynchronizeConfiguration(Sys4Vm? vm)
    {
        if (_vfs == null || _bgm == null || _voice == null || vm == null)
            return;
        if (!ReferenceEquals(_sfxOnlyVm, vm))
        {
            _sfxOnlyVm = vm;
            _configurationSfxRequestSerials.Clear();
            _configurationBgmRequestCount = 0;
            _configurationVoiceRequestCount = 0;
            _configurationMixerSignature = "";
        }

        ApplyConfigurationMixer(vm.AudioState);
        var audio = vm.AudioState;
        if (audio.BgmPlayRequestCount != _configurationBgmRequestCount)
        {
            _configurationBgmRequestCount = audio.BgmPlayRequestCount;
            _bgmLoadToken++;
            if (audio.BgmSoundId == 0)
                _bgm.Stop();
            else
                StartCoroutine(LoadAndPlay(audio.BgmSoundId, _bgm, audio.BgmLoopMode != 0,
                    "BGM", _bgmLoadToken, () => _bgmLoadToken));
        }
        if (audio.VoicePlayRequestCount != _configurationVoiceRequestCount)
        {
            _configurationVoiceRequestCount = audio.VoicePlayRequestCount;
            _voiceLoadToken++;
            _voice.Stop();
            StartCoroutine(LoadAndPlay(audio.VoiceSoundId, _voice, audio.VoiceLoopMode != 0,
                "VOICE", _voiceLoadToken, () => _voiceLoadToken));
        }

        SynchronizeSfxOnly(vm);
    }

    private void ApplyConfigurationMixer(Sys4AudioState audio,bool logConfiguration=true)
    {
        audio.TryGetNativeVolumeBank(0, out var master);
        audio.TryGetNativeVolumeBank(1, out var music);
        audio.TryGetNativeVolumeBank(2, out var effects);
        audio.TryGetNativeVolumeBank(3, out var voice);
        audio.TryGetNativeEnableBank(1, out var musicEnabled);
        audio.TryGetNativeEnableBank(2, out var effectsEnabled);
        audio.TryGetNativeEnableBank(3, out var voiceEnabled);

        // sound.Music is a native mode: >=0 is enabled, including default PCM0.
        if(Sys4MovieAudioPolicy.TryMixerAmplitude(master,music,musicEnabled>=0,out var musicGain))
            _bgm!.volume=musicGain;
        if(Sys4MovieAudioPolicy.TryMixerAmplitude(master,voice,voiceEnabled!=0,out var voiceGain))
            _voice!.volume=voiceGain;
        if(Sys4MovieAudioPolicy.TryMixerAmplitude(master,effects,effectsEnabled!=0,out var effectsVolume))
            for(var channel=0;channel<_sfx.Length;channel++)_sfx[channel].volume=effectsVolume;
        if(!logConfiguration)return;
        var signature = $"{master}:{music}:{effects}:{voice}:{musicEnabled}:{effectsEnabled}:{voiceEnabled}";
        if (signature != _configurationMixerSignature)
        {
            _configurationMixerSignature = signature;
            Debug.Log($"CONFIGURATION_AUDIO_MIXER master={master} music={music} effects={effects} voice={voice} " +
                      $"music_on={musicEnabled} effects_on={effectsEnabled} voice_on={voiceEnabled} " +
                      $"bgm_gain={_bgm!.volume:F4} sfx_gain={_sfx[0].volume:F4} voice_gain={_voice!.volume:F4}");
        }
    }

    // TITLE.BIN opcode 0xB9 requests BGM track 0x24 (decimal 36). The title host uses
    // this entry point until TITLE.BIN itself owns the complete menu loop.
    public void PlayStandaloneBgm(int soundId, bool loop)
    {
        if (_vfs == null || _bgm == null)
            throw new InvalidOperationException("Audio presenter is not initialized.");
        _bgmLoadToken++;
        _bgm.Stop();
        StartCoroutine(LoadAndPlay(soundId, _bgm, loop, "BGM", _bgmLoadToken,
            () => _bgmLoadToken));
    }

    // TITLE.BIN loads ordinal 0x3443 into channels 1/2, restarts channel 2 on
    // selection changes, then replaces/restarts channel 1 with ordinal 0x44F0
    // on activation. Keep those native channel identities while the managed
    // title host owns the menu loop.
    public void PlayStandaloneSfx(int soundId, int channel, bool loop = false)
    {
        if (_vfs == null || channel < 0 || channel >= _sfx.Length)
            throw new ArgumentOutOfRangeException(nameof(channel));
        _standaloneSfxLoadTokens[channel]++;
        StartCoroutine(LoadAndPlay(soundId, _standaloneSfx[channel], loop,
            $"HOST-SFX[{channel}]", _standaloneSfxLoadTokens[channel],
            () => _standaloneSfxLoadTokens[channel]));
    }

    private void Bind(Sys4Vm vm)
    {
        // Native TITLE channels can finish across the script handoff. Retire VM-owned
        // buses without cutting off the title activation sound.
        _bgmLoadToken++;
        _voiceLoadToken++;
        _bgm?.Stop();
        _voice?.Stop();
        for (var channel = 0; channel < _sfx.Length; channel++)
        {
            _sfxLoadTokens[channel]++;
            _sfx[channel].Stop();
        }
        _vm = vm;
        _bgmRequestCount = 0;
        _voiceRequestCount = 0;
        _sfxRequestSerials.Clear();
    }

    private AudioSource CreateSource(string sourceName)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.name = sourceName;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = 1f;
        return source;
    }

    private IEnumerator LoadAndPlay(int soundId, AudioSource source, bool loop, string bus,
        int token, Func<int> currentToken, int sfxChannel = -1, bool startPlayback = true,bool prepareOnly=false)
    {
        VfsEntry entry;
        try
        {
            entry = bus == "BGM"
                ? _vfs!.Resolve($"BGM{soundId:D3}.OGG")
                : _vfs!.ResolveNumeric(soundId);
        }
        catch (Exception exception) when (exception is IOException or ArgumentException)
        {
            LogFailure(bus, soundId, exception.Message);
            yield break;
        }

        var cacheKey = $"{entry.SourceKind}:{entry.SourcePath}:{entry.LogicalId}:{entry.Offset}:{entry.Length}:{entry.SourceFileStamp}";
        if (!_clips.TryGetValue(cacheKey, out var clip) || clip == null)
        {
            byte[] bytes;
            try
            {
                bytes = entry.ReadAllBytes();
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                LogFailure(bus, soundId, exception.Message);
                yield break;
            }
            if (!TryGetAudioType(bytes, out var audioType, out var extension))
            {
                LogFailure(bus, soundId, $"unsupported header for {entry.LogicalId}");
                yield break;
            }

            if (audioType == AudioType.WAV && TryDecodePcm16Wav(bytes, entry.LogicalId, out clip))
            {
                // Native PCM buffers become playable during the request itself. Keep that timing;
                // UnityWebRequest's filesystem path can take seconds and miss short-lived channels.
            }
            else
            {
                var cacheDirectory = Path.Combine(Application.temporaryCachePath, "KamidoriAudio");
                Directory.CreateDirectory(cacheDirectory);
                // Same ordinal/length can refer to changed VFS bytes. A content
                // identity prevents stale temporary Ogg decode after overrides.
                string contentHash;
                using(var hash=System.Security.Cryptography.SHA256.Create())
                    contentHash=BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-","");
                var cachePath = Path.Combine(cacheDirectory, $"{contentHash}.{extension}");
                if (!File.Exists(cachePath) || new FileInfo(cachePath).Length != bytes.Length)
                    File.WriteAllBytes(cachePath, bytes);
                using var request = UnityWebRequestMultimedia.GetAudioClip(new Uri(cachePath).AbsoluteUri, audioType);
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success)
                {
                    LogFailure(bus, soundId, $"{entry.LogicalId}: {request.error}");
                    yield break;
                }
                clip = DownloadHandlerAudioClip.GetContent(request);
                clip.name = entry.LogicalId;
            }
            _clips[cacheKey] = clip;
            SuccessfulDecodeCount++;
            Debug.Log($"AUDIO_DECODED bus={bus} id=0x{soundId:X} logical={entry.LogicalId} channels={clip.channels} frequency={clip.frequency} samples={clip.samples} provenance={entry.Provenance}");
        }

        // Preparation never stops a current source, binds a clip, or starts
        // playback. Only immutable decoded cache becomes ready for requests.
        if(prepareOnly)yield break;

        if (token != currentToken())
        {
            if (!startPlayback) yield break; // Superseded preparation cannot own a later restart.
            // Loading can outlive several native restarts of the same looping channel. The newest
            // desired state still owns this exact sound, so satisfy it from the completed decode.
            // A removed/replaced channel remains cancelled.
            if (sfxChannel < 0 || _vm == null ||
                !_vm.AudioState.TryGetChannel(sfxChannel, out var currentSfx) ||
                !currentSfx.IsPlaying || currentSfx.SoundId != soundId)
                yield break;
            loop = currentSfx.LoopMode != 0;
        }
        source.Stop();
        source.clip = clip;
        source.loop = loop;
        if (!startPlayback)
        {
            Debug.Log($"AUDIO_PREPARED bus={bus} id=0x{soundId:X} logical={entry.LogicalId}");
            yield break;
        }
        source.Play();
        PlaybackStartCount++;
        Debug.Log($"AUDIO_PLAY bus={bus} id=0x{soundId:X} logical={entry.LogicalId} loop={loop} length={clip.length:F3}");
        yield return null;
        Debug.Log($"AUDIO_PLAYBACK_STATE bus={bus} id=0x{soundId:X} playing={source.isPlaying} samples={source.timeSamples}");
    }

    private void LogFailure(string bus, int soundId, string reason)
    {
        DecodeFailureCount++;
        Debug.LogError($"AUDIO_DECODE_FAILED bus={bus} id=0x{soundId:X} reason={reason}");
    }

    private static bool TryGetAudioType(byte[] bytes, out AudioType audioType, out string extension)
    {
        if (bytes.Length >= 4 && bytes[0] == (byte)'O' && bytes[1] == (byte)'g' &&
            bytes[2] == (byte)'g' && bytes[3] == (byte)'S')
        {
            audioType = AudioType.OGGVORBIS;
            extension = "ogg";
            return true;
        }
        if (bytes.Length >= 12 && bytes[0] == (byte)'R' && bytes[1] == (byte)'I' &&
            bytes[2] == (byte)'F' && bytes[3] == (byte)'F' && bytes[8] == (byte)'W' &&
            bytes[9] == (byte)'A' && bytes[10] == (byte)'V' && bytes[11] == (byte)'E')
        {
            audioType = AudioType.WAV;
            extension = "wav";
            return true;
        }
        audioType = AudioType.UNKNOWN;
        extension = "bin";
        return false;
    }

    private static bool TryDecodePcm16Wav(byte[] bytes, string clipName, out AudioClip clip)
    {
        clip = null!;
        if (bytes.Length < 44)
            return false;
        var channels = 0;
        var sampleRate = 0;
        var bitsPerSample = 0;
        var audioFormat = 0;
        var dataOffset = -1;
        var dataLength = 0;
        var cursor = 12;
        while (cursor + 8 <= bytes.Length)
        {
            var chunkSize = BitConverter.ToInt32(bytes, cursor + 4);
            if (chunkSize < 0 || cursor + 8L + chunkSize > bytes.Length)
                return false;
            if (bytes[cursor] == (byte)'f' && bytes[cursor + 1] == (byte)'m' &&
                bytes[cursor + 2] == (byte)'t' && bytes[cursor + 3] == (byte)' ' && chunkSize >= 16)
            {
                audioFormat = BitConverter.ToUInt16(bytes, cursor + 8);
                channels = BitConverter.ToUInt16(bytes, cursor + 10);
                sampleRate = BitConverter.ToInt32(bytes, cursor + 12);
                bitsPerSample = BitConverter.ToUInt16(bytes, cursor + 22);
            }
            else if (bytes[cursor] == (byte)'d' && bytes[cursor + 1] == (byte)'a' &&
                     bytes[cursor + 2] == (byte)'t' && bytes[cursor + 3] == (byte)'a')
            {
                dataOffset = cursor + 8;
                dataLength = chunkSize;
                break;
            }
            cursor = checked(cursor + 8 + chunkSize + (chunkSize & 1));
        }
        if (audioFormat != 1 || channels is < 1 or > 8 || sampleRate <= 0 ||
            bitsPerSample != 16 || dataOffset < 0)
            return false;
        var sampleValueCount = dataLength / 2;
        var frameCount = sampleValueCount / channels;
        if (frameCount <= 0)
            return false;
        var samples = new float[checked(frameCount * channels)];
        for (var index = 0; index < samples.Length; index++)
            samples[index] = BitConverter.ToInt16(bytes, dataOffset + index * 2) / 32768f;
        clip = AudioClip.Create(clipName, frameCount, channels, sampleRate, false);
        if (!clip.SetData(samples, 0))
        {
            Destroy(clip);
            clip = null!;
            return false;
        }
        return true;
    }

    private void OnDestroy()
    {
        StopAll();
        foreach (var clip in _clips.Values)
            if (clip != null)
                Destroy(clip);
        _clips.Clear();
    }
}
}
