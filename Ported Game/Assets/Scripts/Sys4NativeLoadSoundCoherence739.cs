#nullable enable
using System;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
// A narrow development admission check, not a general configuration merge or
// native audio-preservation certificate. Never apply disk gains over a changed
// caller silently. Only explicitly supplied complete supported profiles pass.
internal static class Sys4NativeLoadSoundCoherence739
{
    // Validate the immutable input actually parsed by private preparation,
    // rather than only the earlier caller startup input. Both reads can be
    // individually valid while referring to different settings snapshots.
    internal static void RequirePrepared740(Sys4Vm vm,Sys4CanonicalSoundHost sound,Sys4NativeLoadPreparation733 preparation)
    {
        if(preparation==null)throw new ArgumentNullException(nameof(preparation));
        if(ReferenceEquals(vm,preparation.Candidate)||preparation.PrefixAttempted||preparation.StoredSoundAttempted738||
            preparation.Candidate.NativeInitializationInstructions718!=0||preparation.Candidate.NativeSavedSeReloadAttempted729)
            throw new InvalidOperationException("Prepared Sound admission requires a fresh private candidate before device setup.");
        RequireExact923(vm,sound,preparation.SoundInput);
    }
    internal static void Require(Sys4Vm vm,Sys4CanonicalSoundHost sound,Sys4NativeSoundInput724 input)
    {
        if(vm==null||input==null)throw new ArgumentNullException();
        // Complete input plus witnessed native C6/1BA writes, never raw
        // physical-channel values promoted into global preferences.
        var current=vm.AudioState.CaptureNativeSoundPreferences923(int.MaxValue).Apply(input);
        RequireExact923(vm,sound,current);
    }
    private static void RequireExact923(Sys4Vm vm,Sys4CanonicalSoundHost sound,Sys4NativeSoundInput724 input)
    {
        if(vm==null||sound==null||input==null)throw new ArgumentNullException();
        var expected=Sys4NativeStartupSoundConfig.FromCompleteStoredInput725(input);
        if(sound.Retired729||!sound.StoredBootInput726||sound.Music is not Sys4NativeMusicBackends music||
            music.Selector408!=expected.Music||sound.Se.Enabled414!=expected.SeEnabled414||vm.VoiceTextPlaybackState.NativeField14914!=expected.VoiceEnabled414)
            throw new InvalidOperationException("Load caller Sound profile differs from the explicit stored input.");
        int Read(string key)=>input.TryRead(key,out int value)?value:throw new InvalidOperationException("Missing stored gain.");
        if(Read("Volume0")<0||Read("Volume1")<0||Read("Volume2")<0||Read("Volume3")<0||Read("Volume4")>=0)
            throw new NotSupportedException("Coherence739 admits only the explicit original complete non-movie gain profile.");
        if(sound.Protocol.Master530!=Read("Volume0")||sound.Protocol.ReadBaseVolume(11)!=Read("Volume1")||
            music.Null.ReadStoredBaseVolume()!=Read("Volume1")||sound.Protocol.ReadBaseVolume(12)!=Read("Volume3"))
            throw new InvalidOperationException("Load caller gain changed; private reconstruction cannot substitute INI gains.");
        for(int channel=0;channel<10;channel++)if(sound.Protocol.ReadBaseVolume(channel)!=Read("Volume2"))
            throw new InvalidOperationException("Load caller SE gain changed; private reconstruction cannot substitute INI gains.");
    }
}
}
