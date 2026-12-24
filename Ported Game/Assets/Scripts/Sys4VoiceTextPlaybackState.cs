#nullable enable

namespace Kamidori.Scripting
{

// Offset-qualified mirror of native voice/text playback fields used by opcodes 0x1BC/0x1BF.
public sealed class Sys4VoiceTextPlaybackState
{
    private ISys4NativePcmSound? canonicalSoundReceiver786;
    internal bool HasCanonicalSoundReceiver786=>canonicalSoundReceiver786!=null;
    internal bool HasSoundReceiver786=>HasCanonicalSoundReceiver786||NativeField14908!=0;
    internal bool IsCanonicalSoundReceiver786(ISys4NativePcmSound receiver)=>ReferenceEquals(canonicalSoundReceiver786,receiver);
    // A typed Sound receiver, never an invented numeric native pointer. The
    // private Sound constructor supplies this exact same channel owner.
    internal void AttachCanonicalSoundReceiver786(ISys4NativePcmSound receiver)
    {
        if(receiver==null||canonicalSoundReceiver786!=null||ResetCount!=0)
            throw new System.InvalidOperationException("Voice Sound receiver requires its fresh explicit owner.");
        canonicalSoundReceiver786=receiver;
    }
    public int NativeField14908 { get; private set; }
    public int NativeField14934 { get; private set; }
    public int NativeField14930 { get; private set; }
    public int NativeField14918 { get; private set; }
    public int NativeField7209C { get; private set; }
    public int NativeField720A0 { get; private set; }
    public int NativeField7208C { get; private set; }
    internal void CompleteNativeAutoVoice()=>NativeField7208C=0; //004118FE before timer restart.
    public int NativeField72094 { get; private set; }
    public int NativeField72098 { get; private set; }
    public int NativeField72098SetCount { get; private set; }
    public int ResetCount { get; private set; }
    public int Channel12CleanupRequestCount { get; private set; }
    public int Channel12CleanupCount { get; private set; }
    public int ActivityGateCount { get; private set; }
    public int ActivityWholeFieldClearCount { get; private set; }
    public int ActivityTargetWriteCount { get; private set; }
    public int ActivityTargetPreserveCount { get; private set; }
    public int PendingPlaybackCompletionCount { get; private set; }
    public int NativeField14914 { get; set; }
    public int NativeField72090 { get; private set; }
    public int NativeFieldA5050 { get; set; }
    public int VoiceRequestCount { get; private set; }
    public int VoiceDirectPlayCount { get; private set; }
    public int VoicePendingStoreCount { get; private set; }
    public int VoiceSourceToggleCount { get; private set; }
    public int VoiceSourceWholeClearCount { get; private set; }
    public int VoiceSourceHighBitSetCount { get; private set; }
    public int VoiceAutoMessageMarkCount { get; private set; }
    public int VoiceFadeActivationCount { get; private set; }

    public void SetNativeFields(int field14908, int field14934, int field7209C, int field720A0, int field7208C)
    {
        NativeField14908 = field14908;
        NativeField14934 = field14934;
        NativeField7209C = field7209C;
        NativeField720A0 = field720A0;
        NativeField7208C = field7208C;
    }

    public void SetActivityFields(int field72098, int field72094)
    {
        NativeField72098 = field72098;
        NativeField72094 = field72094;
    }

    internal void ClearDelayedPlaybackFlags()
    {
        if ((unchecked((uint)NativeField14934) & 0x10001u) != 0)
            NativeField14934 = 0; // 00490100 clears whole field, not just matching bits.
    }

    // 0x1D5, 00417430: the next 0xC4 voice is a silent one. The whole word is written; 0xC4 turns 1 into 0x10001 and that into 0.
    internal void MuteNextVoice1D5()=>NativeField14934=1;
    // Sound+56C is the gain bypass word (+53C+4*channel) of channel 12: a silent voice keeps gain 0 against later volume changes.
    internal int NativeSoundField56C965 {get;private set;}
    // 00490003..00490070, after the load and before the start: a set low bit of 14934 plays the voice with gain 0.
    private bool ApplyVoiceGain965(int resourceId,int loopMode)
    {
        NativeField14930=resourceId;NativeField14918=loopMode;
        bool silent=(NativeField14934&1)!=0;var receiver=canonicalSoundReceiver786;var bypass=receiver as ISys4NativeChannelGainBypass965;
        NativeSoundField56C965=0;bypass?.SetGainBypass(12,0);
        if(bypass!=null)receiver!.ApplyChannelVolume(12,silent?0:receiver.ReadChannelBaseVolume(12));
        if(silent){NativeSoundField56C965=1;bypass?.SetGainBypass(12,1);}
        return silent;
    }
    // 0048FF60 opens the voice resource only with voice enabled (+414).
    internal System.Action<int>? Opened952;
    internal bool DispatchIndexedVoice(int resourceId, int loopMode, bool suppressPresentation, Sys4AudioState audio)
    {
        // 0048FF60 returns 1 without state writes if either manager pointer is null.
        if (!audio.VoiceBackendAvailable || !audio.VoiceIndexAvailable) return true;
        if (NativeField14914 != 0) Opened952?.Invoke(resourceId);
        var silent = ApplyVoiceGain965(resourceId, loopMode);
        if (NativeField14914 != 0) audio.PlayVoice(resourceId, loopMode, suppressPresentation || silent);
        return true;
    }

    internal void ApplyDelayedPlaybackActivity()
    {
        if (NativeField14914 != 0) NativeField7208C = 1;
        ApplyActivityGate(); // 00411A40 follows a nonzero 00490100 result.
    }

    public void SetNativeField72098(int value)
    {
        NativeField72098 = value;
        NativeField72098SetCount++;
    }

    public void ApplyActivityGate()
    {
        ActivityGateCount++;
        if ((unchecked((uint)NativeField72098) & 0x10000) != 0)
        {
            NativeField72098 = 0;
            ActivityWholeFieldClearCount++;
        }
        if ((NativeField72098 & 1) == 0)
        {
            NativeField72094 = 1;
            ActivityTargetWriteCount++;
        }
        else
        {
            ActivityTargetPreserveCount++;
        }
    }

    public bool CompletePendingPlayback()
    {
        if (NativeField7209C == 0)
            return false;
        NativeField7209C = 0;
        PendingPlaybackCompletionCount++;
        return true;
    }

    public void Reset(Sys4AudioState audioState)
    {
        if(canonicalSoundReceiver786!=null)
        {
            Channel12CleanupRequestCount++;canonicalSoundReceiver786.StopChannel(12);Channel12CleanupCount++;
        }
        else if (NativeField14908 != 0)
        {
            Channel12CleanupRequestCount++;
            if (audioState.TryGetChannel(12, out _))
            {
                audioState.Stop(12);
                Channel12CleanupCount++;
            }
        }
        NativeField14934 = 0;
        NativeField7209C = 0;
        NativeField720A0 = 0;
        NativeField7208C = 0;
        ResetCount++;
    }

    public void BeginVoice(int voiceId, bool textSkipActive, Sys4AudioState audioState,
        Sys4TransitionState transitionState)
    {
        VoiceRequestCount++;
        VoiceSourceToggleCount++;
        if ((unchecked((uint)NativeField14934) & 0x10000) != 0)
        {
            NativeField14934 = 0;
            VoiceSourceWholeClearCount++;
        }
        else if ((NativeField14934 & 1) != 0)
        {
            NativeField14934 |= 0x10000;
            VoiceSourceHighBitSetCount++;
        }

        if (audioState.TryBeginVoicePlaybackFade(NativeField72098, transitionState.NativeControlFlags))
        {
            transitionState.SetNativeControlFlag(0x4000);
            NativeField72090 = NativeFieldA5050;
            NativeField72094 = 0;
            VoiceFadeActivationCount++;
        }

        NativeField720A0 = 0;
        if (textSkipActive)
        {
            NativeField7209C = voiceId;
            VoicePendingStoreCount++;
        }
        else
        {
            NativeField7209C = 0;
            if (NativeField14914 != 0 && audioState.VoiceBackendAvailable && audioState.VoiceIndexAvailable) Opened952?.Invoke(voiceId);
            var silent = audioState.VoiceBackendAvailable && audioState.VoiceIndexAvailable && ApplyVoiceGain965(voiceId, 0); // 0041E727: 0048FF60.
            audioState.PlayVoice(voiceId, 0, silent);
            VoiceDirectPlayCount++;
        }

        if (NativeField14914 != 0)
        {
            NativeField7208C = 1;
            VoiceAutoMessageMarkCount++;
        }
    }
}
}
