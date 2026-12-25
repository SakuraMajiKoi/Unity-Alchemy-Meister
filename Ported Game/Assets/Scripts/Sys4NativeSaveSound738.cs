#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Private device setup only. The explicit development mode0 graph owns no
// movie playback during boot. Once boot finishes, unknown engine/movie state
// refuses further setting propagation. This is not a restored VM flag owner,
// native load-preservation certificate, B7 permit or adoption capability.
internal sealed class Sys4NativeSaveSound738
{
    internal Sys4CanonicalSoundHost Sound {get;}
    internal Sys4NativeSoundSettings Settings {get;}
    internal Sys4NativeStartupSoundConfig Input {get;}
    private bool booting=true;
    private readonly Sys4Vm owner817;
    private Sys4CanonicalSession? restoredSession817;
    private Sys4CanonicalSession LiveRuntime817()=>restoredSession817 is {} session&&session.RestoreMovieFrameLive817&&!Sound.Retired729?
        session:throw new NotSupportedException("Restored settings require their live validated movie-frame/session owner.");
    private int BootMovieCount()=>booting?0:LiveRuntime817().Movies!.Runtime.CurrentPlaybackCount;
    private uint BootFlags()=>booting?0u:LiveRuntime817().Core.Vm.NativeHostFlagsA5198;
    internal void BindRestoreRuntime817(Sys4CanonicalSession session)
    {
        if(booting||restoredSession817!=null||session==null||!ReferenceEquals(session.Core.Vm,owner817)||!session.RestoreMovieFrameLive817||Sound.Retired729)
            throw new InvalidOperationException("Stored Sound runtime requires its exact unused live restored owner.");
        restoredSession817=session;
    }

    internal static void Validate(Sys4Vm vm,Sys4CanonicalSoundHost sound,Sys4NativeSoundInput724 input,Sys4NativeSaveGraphics722 graphics)
    {
        if(vm==null||sound==null||input==null||graphics==null)throw new ArgumentNullException();
        if(!vm.NativeSaveCandidateIncomplete712||vm.NativeInitializationInstructions718!=0||vm.NativeSavedSeReloadAttempted729||
            sound.Retired729||!sound.StoredBootInput726||!ReferenceEquals(sound.Se,vm.AudioState.NativeSavedSeManager729)||
            vm.AudioState.NativeSoundSettingsAttached738||vm.AudioState.NativeSoundPlayingAttached||vm.AudioState.NativeBgm!=null||
            !graphics.Live||!ReferenceEquals(graphics.Registry,vm.NativeSavedRecordGraph723?.Registry))
            throw new InvalidOperationException("Stored Sound setup requires fresh private candidate/Sound/graphics owners before reload or callback.");
        var expected=Sys4NativeSoundPreferences.FromCompleteStoredInput726(input);var actual=sound.BootPreferences726;
        if(actual.Sound!=expected.Sound||actual.UseDirectSound!=expected.UseDirectSound||actual.UseDirectSoundEmuration!=expected.UseDirectSoundEmuration||actual.CooperativeLevel!=expected.CooperativeLevel)
            throw new InvalidOperationException("Private Sound boot preferences differ from this candidate's immutable input.");
        var profile=Sys4NativeStartupSoundConfig.FromCompleteStoredInput725(input);
        if(profile.StoredSound725!=1||profile.Music!=sound.Config.Music||sound.Music is not Sys4NativeMusicBackends music||music.Selector408!=profile.Music)
            throw new NotSupportedException("Private stored Sound requires the verified matching enabled PCM selector.");
    }
    internal static Sys4NativeSaveSound738 Create(Sys4Vm vm,Sys4CanonicalSoundHost sound,Sys4NativeSoundInput724 input,Sys4NativeSaveGraphics722 graphics,
        ISys4RecordedNativeSoundPlayingQuery? recorded788=null)
    {Validate(vm,sound,input,graphics);return new Sys4NativeSaveSound738(vm,sound,input,recorded788);}
    private Sys4NativeSaveSound738(Sys4Vm vm,Sys4CanonicalSoundHost sound,Sys4NativeSoundInput724 input,ISys4RecordedNativeSoundPlayingQuery? recorded788)
    {
        owner817=vm;Sound=sound;Input=Sys4NativeStartupSoundConfig.FromCompleteStoredInput725(input);
        vm.VoiceTextPlaybackState.AttachCanonicalSoundReceiver786(sound.PcmSound);vm.VoiceTextPlaybackState.AttachNativeVoice968(sound.Voice968);
        Settings=new Sys4NativeSoundSettings(sound.Protocol,sound.PcmSound,sound.Se,vm.VoiceTextPlaybackState,
            BootMovieCount,BootFlags,Input.Music,sound.Music as Sys4NativeMusicBackends,()=>vm.AudioState.NativeBgm);
        try
        {
            Settings.ApplyStoredStartup725(Input);
            vm.AudioState.AttachNativeSoundSettings(Settings);
            vm.AudioState.AttachNativeSoundPlaying(recorded788??(ISys4NativeSoundPlayingQuery)sound.Protocol);
        }
        finally{booting=false;}
    }
}
}
