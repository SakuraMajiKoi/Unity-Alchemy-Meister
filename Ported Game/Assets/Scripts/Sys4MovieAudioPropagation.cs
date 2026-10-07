#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace Kamidori.Scripting
{
// Prepared ctx+56E60 movie-bank portion of 00406AC0/00406F80/004087E0.
// Singleton video, ordinary mixer and VM configuration dispatch are separate.
public sealed class Sys4MovieAudioPropagation
{
    public readonly struct Flags
    {
        public readonly bool Pending;
        public readonly int Scheduled, Retained;
        public Flags(bool pending, int scheduled, int retained)
        { Pending = pending; Scheduled = scheduled; Retained = retained; }
        public int Effective => Pending ? Scheduled : Retained;
    }

    public sealed class Entry
    {
        public readonly Sys4PreparedMovieAudio Audio;
        public readonly Func<Flags> ReadFlags;
        private readonly Sys4PreparedMovieLifecycle? lifecycle;
        public Entry(Sys4PreparedMovieAudio audio, Func<Flags> readFlags)
        { Audio = audio; ReadFlags = readFlags; }
        public Entry(Sys4PreparedMovieAudio audio, Sys4PreparedMovieLifecycle lifecycle)
        {
            if(!lifecycle.MatchesAudio(audio))throw new ArgumentException("Movie audio/lifecycle sources differ.");
            Audio=audio;this.lifecycle=lifecycle;
            ReadFlags=()=>lifecycle.TryReadAudioFlags(out var flags)?flags:
                throw new InvalidOperationException("Movie audio flags are unavailable before completed Run.");
        }
        internal bool BlocksUpdates => Audio.IsCurrent && lifecycle!=null && lifecycle.IsCurrent && lifecycle.Starting;
    }

    private readonly Entry[] _entries;
    private readonly Queue<Func<int>> deferred = new Queue<Func<int>>();
    public int DeferredUpdateCount => deferred.Count;
    private bool Blocked => _entries.Any(e=>e.BlocksUpdates);
    private bool Defer(Func<int> operation)
    {
        if(!Blocked&&deferred.Count==0)return false;
        if(deferred.Count>=64)throw new InvalidOperationException("Prepared audio update queue is full.");
        deferred.Enqueue(operation);return true;
    }
    // Host thread after lifecycle acknowledgment. Preserve whole-bank ordering.
    public int DrainDeferredUpdates()
    {
        var changed=0;
        while(deferred.Count>0&&!Blocked)changed+=deferred.Dequeue()();
        return changed;
    }
    public Sys4MovieAudioPropagation(IEnumerable<Entry> entries)
    {
        _entries = entries.OrderBy(e => e.Audio.SurfaceId).ToArray();
        // Native loop is exactly 1000 slots. Reject unsupported host registration.
        if (_entries.Any(e => e.Audio.SurfaceId < 0 || e.Audio.SurfaceId >= 1000) ||
            _entries.Select(e => e.Audio.SurfaceId).Distinct().Count() != _entries.Length)
            throw new ArgumentException("Prepared movie bank requires unique slots 0..999.");
    }

    public int UpdateEnabled(int category, int rawEnabled, Func<int> readDependency)
    {
        if(Defer(()=>ApplyEnabled(category,rawEnabled,readDependency)))return 0;
        return ApplyEnabled(category,rawEnabled,readDependency);
    }
    private int ApplyEnabled(int category,int rawEnabled,Func<int> readDependency)
    {
        var changed = 0;
        foreach (var entry in _entries)
            if (entry.Audio.IsCurrent &&
                Sys4MovieAudioPolicy.SelectCategory(entry.ReadFlags().Effective, readDependency) == category &&
                entry.Audio.SetEnabled(rawEnabled != 0)) changed++;
        return changed;
    }

    public int UpdateCategoryVolume(int category, int newVolume, Func<int> readMaster,
        Func<int> readDependency)
    {
        if(Defer(()=>ApplyCategoryVolume(category,newVolume,readMaster,readDependency)))return 0;
        return ApplyCategoryVolume(category,newVolume,readMaster,readDependency);
    }
    private int ApplyCategoryVolume(int category,int newVolume,Func<int> readMaster,Func<int> readDependency)
    {
        var changed = 0;
        foreach (var entry in _entries)
            if (entry.Audio.IsCurrent &&
                Sys4MovieAudioPolicy.SelectCategory(entry.ReadFlags().Effective, readDependency) == category &&
                entry.Audio.SetVolume(Sys4MovieAudioPolicy.ScaleVolume(newVolume, readMaster()))) changed++;
        return changed;
    }

    public int UpdateMasterVolume(int newMaster, Func<int> readDependency,
        Func<int, int> readOwnerVolume)
    {
        if(Defer(()=>ApplyMasterVolume(newMaster,readDependency,readOwnerVolume)))return 0;
        return ApplyMasterVolume(newMaster,readDependency,readOwnerVolume);
    }
    private int ApplyMasterVolume(int newMaster,Func<int> readDependency,Func<int,int> readOwnerVolume)
    {
        var changed = 0;
        foreach (var entry in _entries)
        {
            if (!entry.Audio.IsCurrent) continue;
            var category = Sys4MovieAudioPolicy.SelectCategory(entry.ReadFlags().Effective, readDependency);
            var volume = Sys4MovieAudioPolicy.CategoryVolume(category, readOwnerVolume);
            if (entry.Audio.SetVolume(Sys4MovieAudioPolicy.ScaleVolume(volume, newMaster))) changed++;
        }
        return changed;
    }
}
}
