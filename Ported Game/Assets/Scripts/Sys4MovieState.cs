#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{

// Retained movie objects (ctx+56E60), distinct from canonical surfaces (ctx+54E2C).
// C2b proves query/rate and backend lifecycle interfaces. Authored movie-load/start
// opcodes and Unity decoding remain unsupported until their complete contracts close.
public sealed class Sys4MovieRecord
{
    public int SurfaceId { get; }
    public int ResourceId { get; internal set; }
    public bool BackendInterfaceAvailable { get; internal set; }
    // Managed publication epoch, not a recovered native field or graph clock.
    public long SourceEpoch { get; internal set; }
    public bool IsRetired { get; internal set; }
    public double? PlaybackRate { get; internal set; }
    public bool IsPlaying { get; internal set; }
    //004693E0 initializes424/428/42C/430.440 is assigned by Run, not the
    //constructor; an uninitialized retained flags word remains unknown here.
    internal bool NativePendingStart424 {get;set;}
    internal uint NativeDelay428 {get;set;}
    internal uint NativeStart42C {get;set;}
    internal int NativeScheduledFlags430 {get;set;}
    internal int? NativeRetainedFlags440 {get;set;}
    // Native constructor 00469536/+46C and 00469540/+470. Requested state,
    // not an assertion that the backend accepted attenuation or audible output.
    public int RequestedSoundVolume { get; internal set; } = 10000;
    public bool SoundEnabled { get; internal set; } = true;

    internal Sys4MovieRecord(int surfaceId, int resourceId, bool backendInterfaceAvailable)
    {
        SurfaceId = surfaceId;
        ResourceId = resourceId;
        BackendInterfaceAvailable = backendInterfaceAvailable;
    }
}

public sealed class Sys4MovieState
{
    private readonly Dictionary<int, Sys4MovieRecord> _movies = new();
    private readonly Sys4RenderState _renderer;
    private long _nextSourceEpoch;
    public IReadOnlyDictionary<int, Sys4MovieRecord> Movies => _movies;
    public int RateRequestCount { get; private set; }
    public int RetirementCount { get; private set; }
    //Native context9F6EC gates the ascending manager scan. Load opcodes set1;
    //scan clears first, then sets1 for every present slot before Run/EOF.
    //Retirement does not clear it retroactively within that pass.
    internal int NativePresence9F6EC {get;private set;}
    internal void MarkNativePresence()=>NativePresence9F6EC=1;
    internal void ClearNativePresenceForScan()=>NativePresence9F6EC=0;
    internal void ValidatePreparedNativeOwners(IReadOnlyList<Sys4PreparedMovieLifecycle> owners)
    {
        //Ascending distinct slots are already validated by the manager. Count
        //matching current entries in one pass: complete bank coverage without
        //interface enumeration boxing or quadratic searches over1000 slots.
        var currentCount=0;
        for(var index=0;index<owners.Count;index++)
        {
            var owner=owners[index];if(!owner.IsCurrent)continue;
            if(!_movies.TryGetValue(owner.SurfaceId,out var record)||!owner.MatchesSource(this,record,record.SourceEpoch))
                throw new InvalidOperationException("Native movie scan has a foreign prepared bank owner.");
            currentCount++;
        }
        if(currentCount!=_movies.Count)throw new InvalidOperationException("Native movie scan has an unprepared retained bank owner.");
    }

    internal Sys4MovieState(Sys4RenderState renderer) => _renderer = renderer;
    public bool TryGet(int surfaceId, out Sys4MovieRecord movie) => _movies.TryGetValue(surfaceId, out movie!);

    public Sys4MovieRecord EnsureOwner(int surfaceId)
    {
        if (!_movies.TryGetValue(surfaceId, out var movie))
        {
            movie = new Sys4MovieRecord(surfaceId, 0, false);
            _movies.Add(surfaceId, movie);
        }
        return movie;
    }

    // Called only after a real backend has prepared the movie interface and its
    // destination surface. Numeric tests substitute that explicit backend boundary.
    public Sys4MovieRecord BindPreparedMovie(int surfaceId, int resourceId, bool backendInterfaceAvailable)
    {
        if (!_renderer.TryGetTexture(surfaceId, out _))
            throw new InvalidOperationException("Movie destination surface is absent.");
        return BindPreparedOwner(surfaceId,resourceId,backendInterfaceAvailable);
    }
    //Called by the VM only after its canonical raw source table validates the destination.
    internal Sys4MovieRecord BindPreparedCanonicalMovie(int surfaceId,int resourceId,bool backendInterfaceAvailable)
        =>BindPreparedOwner(surfaceId,resourceId,backendInterfaceAvailable);
    private Sys4MovieRecord BindPreparedOwner(int surfaceId,int resourceId,bool backendInterfaceAvailable)
    {
        var epoch = checked(_nextSourceEpoch + 1);
        if (!_movies.TryGetValue(surfaceId, out var movie))
        {
            movie = new Sys4MovieRecord(surfaceId, resourceId, backendInterfaceAvailable);
            _movies.Add(surfaceId, movie);
        }
        // 00421D60 allocates only an absent owner; 004695B0 assigns its new
        // resource without calling stop/cleanup. Do not invent a flag/rate reset.
        movie.ResourceId = resourceId;
        movie.BackendInterfaceAvailable = backendInterfaceAvailable;
        movie.SourceEpoch = epoch;
        _nextSourceEpoch = epoch;
        return movie;
    }

    public bool IsCurrentSource(Sys4MovieRecord owner, long sourceEpoch) =>
        !owner.IsRetired && owner.SourceEpoch == sourceEpoch &&
        _movies.TryGetValue(owner.SurfaceId, out var current) && ReferenceEquals(owner, current);

    // Async backend callbacks must carry the captured owner and source epoch.
    // ID-only methods below remain synchronous VM/service boundaries.
    public bool BeginBackendPlayback(Sys4MovieRecord owner, long sourceEpoch) =>
        IsCurrentSource(owner, sourceEpoch) && BeginBackendPlayback(owner.SurfaceId);

    public bool StopBackendPlayback(Sys4MovieRecord owner, long sourceEpoch)
    {
        if (!IsCurrentSource(owner, sourceEpoch)) return false;
        StopBackendPlayback(owner.SurfaceId);
        return true;
    }

    public bool SetPlaybackRate(int surfaceId, int signedPercent)
    {
        if (!_movies.TryGetValue(surfaceId, out var movie)) return true;
        if (!movie.BackendInterfaceAvailable) return false;
        // SYS4433 00576CD0 contains IEEE-754 double 100.0.
        movie.PlaybackRate = (double)signedPercent / 100.0;
        RateRequestCount++;
        return true;
    }

    public bool BeginBackendPlayback(int surfaceId)
    {
        if (!_movies.TryGetValue(surfaceId, out var movie) || !movie.BackendInterfaceAvailable) return false;
        movie.IsPlaying = true;
        _renderer.SetSurfaceMovieStatus(surfaceId, 1); // 004689C0.
        return true;
    }

    public void StopBackendPlayback(int surfaceId)
    {
        if (!_movies.TryGetValue(surfaceId, out var movie)) return;
        movie.IsPlaying = false;
        _renderer.SetSurfaceMovieStatus(surfaceId, 0); // 00468A10 / 00469330.
    }

    public void Retire(int surfaceId)
    {
        if (!_movies.TryGetValue(surfaceId, out var movie)) return;
        StopBackendPlayback(surfaceId);
        movie.IsRetired = true;
        movie.BackendInterfaceAvailable = false;
        _movies.Remove(surfaceId);
        RetirementCount++;
    }
}
}
