#nullable enable
using System;

namespace Kamidori.Scripting
{
// SYS4433 00405200/00405190/00407CE0/00468010. No Unity gain approximation.
public static class Sys4MovieAudioPolicy
{
    public static int SelectCategory(int flags, Func<int> readDependency)
    {
        if ((flags & 0x10000) != 0) return 0;
        if ((flags & 0x20000) != 0) return 1;
        if ((flags & 0x40000) != 0) return 2;
        if ((flags & 0x80000) != 0) return 3;
        return readDependency();
    }

    public static bool IsEnabled(int category, Func<string, int> readConfiguration)
    {
        switch (category)
        {
            case 1: return readConfiguration("sound.Music") >= 0;
            case 2: return readConfiguration("sound.SE") != 0;
            case 3: return readConfiguration("sound.Voice") != 0;
            case 4: return readConfiguration("sound.Movie") != 0;
            default: return false;
        }
    }

    // Caller supplies BGM owner's current volume, not a configuration slider guess.
    public static int CategoryVolume(int category, Func<int, int> readOwnerVolume) =>
        category >= 1 && category <= 4 ? readOwnerVolume(category) : 0;

    public static int ScaleVolume(int categoryVolume, int masterVolume) =>
        unchecked(categoryVolume * masterVolume) / 10000;

    public static bool TryAttenuation(int volume, out int attenuation)
    {
        attenuation = 0;
        // Native negative logarithm/CRT recovery remains unproved.
        if (volume < 0) return false;
        attenuation = volume == 0 ? -10000 :
            (int)Math.Truncate((Math.Log(volume) * 14.427 - 132.88) * 100.0);
        return true; // Deliberately no clamp: backend may reject out-of-range value.
    }

    // Sound0048ACD0 uses the same signed integer scale/log/CRT attenuation
    // contract as movie00468010. Unity consumes amplitude, not that native
    // perceptual-volume integer. A rejected DirectSound range preserves gain.
    public static bool TryMixerAmplitude(int master,int category,bool enabled,out float gain)
    {
        gain=0;
        if(!enabled)return true;
        if(!TryAttenuation(ScaleVolume(category,master),out var attenuation)||
            attenuation < -10000 || attenuation > 0)return false;
        gain=attenuation==-10000?0f:(float)Math.Pow(10.0,attenuation/2000.0);
        return true;
    }
}

// Prepared service only. Callback submits backend work; must not block display.
// Native loader, config propagation and movie opcodes are not wired here.
public sealed class Sys4PreparedMovieAudio
{
    private readonly Sys4MovieState _movies;
    private readonly Sys4MovieRecord _owner;
    private readonly long _sourceEpoch;
    // Native IBasicAudio +448 is separate from movie-position interface +414.
    private readonly Action<int>? _submitAttenuation;

    public Sys4PreparedMovieAudio(Sys4MovieState movies, Sys4MovieRecord owner,
        Action<int>? submitAttenuation)
    {
        _movies = movies;
        _owner = owner;
        _sourceEpoch = owner.SourceEpoch;
        _submitAttenuation = submitAttenuation;
        if (!IsCurrent) throw new InvalidOperationException("Movie audio owner is not current.");
    }

    public bool IsCurrent => _movies.IsCurrentSource(_owner, _sourceEpoch);
    public int SurfaceId => _owner.SurfaceId;
    internal bool MatchesSource(Sys4MovieState movies,Sys4MovieRecord owner,long epoch) =>
        ReferenceEquals(_movies,movies)&&ReferenceEquals(_owner,owner)&&_sourceEpoch==epoch;

    public bool Configure(int flags, Func<int> readDependency,
        Func<string, int> readConfiguration, Func<int> readMasterVolume,
        Func<int, int> readOwnerVolume)
    {
        if (!IsCurrent) return false;
        var enableCategory = Sys4MovieAudioPolicy.SelectCategory(flags, readDependency);
        if (!SetEnabled(Sys4MovieAudioPolicy.IsEnabled(enableCategory, readConfiguration))) return false;
        var master = readMasterVolume();
        var volumeCategory = Sys4MovieAudioPolicy.SelectCategory(flags, readDependency);
        var categoryVolume = Sys4MovieAudioPolicy.CategoryVolume(volumeCategory, readOwnerVolume);
        return SetVolume(Sys4MovieAudioPolicy.ScaleVolume(categoryVolume, master));
    }

    public bool SetEnabled(bool enabled)
    {
        if (!IsCurrent) return false;
        _owner.SoundEnabled = enabled;
        Apply(enabled ? _owner.RequestedSoundVolume : 0);
        return true;
    }

    public bool SetVolume(int requestedVolume)
    {
        if (!IsCurrent) return false;
        _owner.RequestedSoundVolume = requestedVolume; // Native store precedes apply.
        if (_owner.SoundEnabled) Apply(requestedVolume);
        return true;
    }

    private void Apply(int volume)
    {
        if (!Sys4MovieAudioPolicy.TryAttenuation(volume, out var attenuation))
            throw new NotSupportedException("Negative movie volume CRT recovery is unproved.");
        _submitAttenuation?.Invoke(attenuation);
    }
}
}
