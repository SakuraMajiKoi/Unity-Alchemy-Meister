#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Opt-in known-source research adapter. Command8 is a stopped/muted experiment,
// not a production gain setter. Backend readback never replaces requested state.
public sealed class Sys4PreparedMovieAudioWorkerProbe
{
    private readonly object _gate = new object();
    private readonly Sys4NativeMovieBridgeProbe _bridge;
    private readonly Sys4PreparedMovieFrames.Identity _key;
    private readonly List<Task<Sys4NativeMovieBridgeProbe.ControlReply>> _pending = new();
    private Sys4NativeMovieBridgeProbe.ControlReply? _last;
    private int _lastSerial;
    public Sys4PreparedMovieAudio Audio { get; }
    public int RequestCount { get; private set; }
    public Sys4NativeMovieBridgeProbe.ControlReply? LastCompletedReply
    // Owner dictionary belongs to host thread; background observer never reads it.
    { get { if (!Audio.IsCurrent) return null; lock (_gate) return _last?.PlaybackPass == _bridge.PlaybackPass ? _last : null; } }

    public Sys4PreparedMovieAudioWorkerProbe(Sys4MovieState movies, Sys4MovieRecord owner,
        Sys4NativeMovieBridgeProbe bridge, Sys4PreparedMovieFrames.Identity key)
    {
        if (owner.SurfaceId != key.SurfaceId || owner.ResourceId != key.ResourceId ||
            !movies.IsCurrentSource(owner, owner.SourceEpoch))
            throw new InvalidOperationException("Prepared audio worker source differs.");
        _bridge = bridge; _key = key;
        Audio = new Sys4PreparedMovieAudio(movies, owner, Submit);
    }

    private void Submit(int attenuation)
    {
        lock (_gate)
        {
            if (!Audio.IsCurrent || _pending.Count >= 64)
                throw new InvalidOperationException("Prepared audio request is stale or full.");
            var request = _bridge.ControlAsync(_key, 8, attenuation);
            RequestCount++;
            _pending.Add(Observe(request, RequestCount));
        }
    }

    private async Task<Sys4NativeMovieBridgeProbe.ControlReply> Observe(
        Task<Sys4NativeMovieBridgeProbe.ControlReply> request, int serial)
    {
        var reply = await request.ConfigureAwait(false);
        lock (_gate) if (serial > _lastSerial) { _lastSerial = serial; _last = reply; }
        return reply; // HRESULT is evidence, not a native script exception.
    }

    // Caller awaits off display thread/coroutine; submission never joins backend.
    public async Task<Sys4NativeMovieBridgeProbe.ControlReply[]> DrainAsync()
    {
        Task<Sys4NativeMovieBridgeProbe.ControlReply>[] pending;
        lock (_gate) pending = _pending.ToArray();
        try { return await Task.WhenAll(pending).ConfigureAwait(false); }
        finally { lock (_gate) foreach (var request in pending) _pending.Remove(request); }
    }
}
}
