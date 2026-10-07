using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Console-only dependency discovery. Blocking preparation/query/Run is deliberate
// here and must never become Unity's display-thread integration policy.
internal sealed class AnimatedMovieResearchRuntime : ISys4MovieRuntime, IDisposable
{
    private sealed record Entry(Sys4NativeMovieBridgeProbe Bridge, Sys4MovieSurfaceBinding Binding,
        Sys4PreparedMovieLifecycle Lifecycle, byte[] Pixels);
    private readonly Sys4Vm vm;
    private readonly IReadOnlyVfs vfs;
    private readonly string worker, output;
    private readonly Dictionary<int, Entry> entries = new();
    private readonly List<object> observations = new();
    private readonly Stopwatch wall = Stopwatch.StartNew();
    private long lastFrame = -1;
    internal AnimatedMovieResearchRuntime(Sys4Vm vm, IReadOnlyVfs vfs, string worker, string output)
    { this.vm = vm; this.vfs = vfs; this.worker = worker; this.output = output; }
    public void Load(int resourceId, int surfaceId)
    {
        if (entries.TryGetValue(surfaceId, out var old))
        {
            if (old.Lifecycle.IsCurrent)
                throw new NotSupportedException("Actual animated route reloads a live movie owner; recover native reload before continuing.");
            old.Lifecycle.Retirement?.GetAwaiter().GetResult(); entries.Remove(surfaceId);
        }
        var source = vfs.ResolveNumeric(resourceId); var bytes = source.ReadAllBytes();
        var binding = vm.RenderState.BindMoviePixelSource(surfaceId, source.LogicalId,
            Convert.ToHexString(SHA256.HashData(bytes)), resourceId);
        var bridge = Sys4NativeMovieBridgeProbe.PrepareRuntimeAsync(worker, binding.Key, bytes,
            CancellationToken.None).GetAwaiter().GetResult();
        var owner = vm.RenderState.MovieState.BindPreparedMovie(surfaceId, resourceId, true);
        var lifecycle = new Sys4PreparedMovieLifecycle(vm.RenderState, owner, binding,
            () => Task.FromResult(bridge.StartCompletedAsync(binding.Key, 0).GetAwaiter().GetResult()),
            bridge.RetireAsync);
        var pixels = new byte[checked(binding.Key.Width * binding.Key.Height * 4)];
        if (!bridge.CopyPreroll(binding.Key, pixels, out var ticks) || !lifecycle.Publish(binding.Key, pixels))
            throw new InvalidOperationException("Actual movie preroll did not publish to canonical surface.");
        entries.Add(surfaceId, new(bridge, binding, lifecycle, pixels));
        observations.Add(new { operation = "load", resourceId, surfaceId, binding.Key,
            prerollTicks = ticks, virtualMs = vm.TimerState.VirtualTimeMilliseconds, wallMs = wall.Elapsed.TotalMilliseconds });
    }
    public void Configure(int surfaceId, int flags, Sys4AudioState audio)
    {
        // This discovery harness stays muted. Production audio policy is separate.
        var entry = entries[surfaceId];
        var gain = entry.Bridge.ControlAsync(entry.Binding.Key, 11, -10000).GetAwaiter().GetResult();
        observations.Add(new { operation = "research-mute", surfaceId, flags, gain.AttenuationAfter });
    }
    public void Schedule(int surfaceId, int flags, int rawDelay)
    {
        if (!entries[surfaceId].Lifecycle.Schedule(flags, rawDelay)) throw new InvalidOperationException("Stale movie schedule.");
        observations.Add(new { operation = "schedule", surfaceId, flags, rawDelay, virtualMs = vm.TimerState.VirtualTimeMilliseconds });
    }
    private Sys4NativeMovieBridgeProbe.ControlReply Query(int surfaceId)
        => entries[surfaceId].Bridge.ControlAsync(entries[surfaceId].Binding.Key, 0).GetAwaiter().GetResult();
    public double QueryCurrentSeconds(int surfaceId) => Query(surfaceId).Current;
    public double QueryStopSeconds(int surfaceId)
    {
        var reply = Query(surfaceId);
        observations.Add(new { operation = "query-stop", surfaceId, reply.Stop, reply.Current });
        return reply.Stop;
    }
    public void Update(uint clock, bool startEligible)
    {
        // Pace only new authored clock values. Instruction-budget continuation
        // must neither wait nor age playback by another display frame.
        if (clock != lastFrame) { Thread.Sleep(16); lastFrame = clock; }
        foreach (var pair in entries)
        {
            var entry = pair.Value;
            if (!entry.Lifecycle.IsCurrent)
            {
                if (entry.Lifecycle.Retirement == null) entry.Lifecycle.Retire(0);
                continue;
            }
            if (entry.Lifecycle.AdvanceStart(clock, startEligible))
                observations.Add(new { operation = "run-complete", surfaceId = pair.Key, clock,
                    entry.Lifecycle.CompletedRunHresult, wallMs = wall.Elapsed.TotalMilliseconds });
            entry.Lifecycle.CompleteStart();
            if (entry.Bridge.CopyLatest(entry.Binding.Key, entry.Pixels, out var sequence, out var ticks))
                entry.Lifecycle.Publish(entry.Binding.Key, entry.Pixels);
            if (vm.RenderState.MovieState.TryGet(pair.Key, out var owner) && owner.IsPlaying)
            {
                var reply = Query(pair.Key);
                if (entry.Lifecycle.ObserveNonloopPosition(reply.Current, reply.Stop))
                    observations.Add(new { operation = "eof", surfaceId = pair.Key, clock, sequence, ticks,
                        reply.Current, reply.Stop, wallMs = wall.Elapsed.TotalMilliseconds });
            }
        }
    }
    public void Dispose()
    {
        foreach (var entry in entries.Values)
            (entry.Lifecycle.Retirement ?? entry.Lifecycle.Retire(0)).GetAwaiter().GetResult();
        File.WriteAllText(Path.Combine(output, "animated-movie-observations.json"),
            JsonSerializer.Serialize(observations, new JsonSerializerOptions { WriteIndented = true }));
    }
}
