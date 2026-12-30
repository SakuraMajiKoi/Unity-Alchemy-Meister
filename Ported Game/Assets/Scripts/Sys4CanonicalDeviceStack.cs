#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{

// C3 gate-3 owner chain, slice 2 (Doc/ProductionActivationInventory.md step 4): the canonical device and target stack on top of
// Sys4CanonicalSessionCore, in the construction order the canonical startup route proves:
// owned 1024x576 window/device parameters -> target raster with the device backbuffer and its selected projection -> sprite raster host ->
// record raster host -> private surface writer/copier -> render targets bound to the backbuffer -> surface creation -> device profile ->
// created render-target source 70002 -> scratch bootstrap (70036/70037/70038) with selected destinations -> type0 queue host and worker ->
// prepared range host -> range pass -> target transition. Host-specific evidence hooks (frame readback before Present, timing,
// transition reports) are injected; the native Present itself is owned here. No fixture behaviour lives here.
internal sealed class Sys4CanonicalDeviceStack : IDisposable
{
    internal const int Width = 1024, Height = 576;
    internal const ulong BackbufferKey = 1, CreatedSourceKey = 70002, Scratch36 = 70036, Scratch37 = 70037, Scratch38 = 70038;

    internal Sys4PreparedTargetRaster Raster { get; }
    internal Sys4PreparedTargetRaster.TargetToken InitialTarget { get; }
    internal uint[] Projection { get; }
    internal Sys4PreparedSpriteRasterHost Sprite { get; }
    internal Sys4PreparedRecordRasterHost Host { get; }
    internal Sys4PreparedNativeSurfaceWriter Writer { get; }
    internal Sys4PreparedNativeRenderTargets Targets { get; }
    internal Sys4PreparedNativeSurfaceCreation Creator { get; }
    internal Sys4NativeDeviceProfile Profile { get; }
    internal Sys4PreparedType0QueueHost QueueHost { get; }
    internal Sys4NativeDeviceSceneState Device { get; }
    internal Sys4NativeType0QueueWorker Worker { get; }
    internal Sys4PreparedRangeRenderHost RangeHost { get; }
    internal Sys4NativeRangeRenderPass Range { get; }
    internal Sys4NativeTargetTransition Transition { get; }

    // Evidence/timing hooks around the owned native Present (both optional): readback runs before Present, presented receives its elapsed ticks.
    internal sealed class PresentHooks
    {
        internal Action? BeforePresent;
        internal Action<long, long>? Presented; // (beforePresentTicks, presentTicks)
    }

    private Sys4CanonicalDeviceStack(Sys4PreparedTargetRaster raster, Sys4PreparedTargetRaster.TargetToken initialTarget, uint[] projection, Sys4PreparedSpriteRasterHost sprite,
        Sys4PreparedRecordRasterHost host, Sys4PreparedNativeSurfaceWriter writer, Sys4PreparedNativeRenderTargets targets, Sys4PreparedNativeSurfaceCreation creator,
        Sys4NativeDeviceProfile profile, Sys4PreparedType0QueueHost queueHost, Sys4NativeDeviceSceneState device, Sys4NativeType0QueueWorker worker,
        Sys4PreparedRangeRenderHost rangeHost, Sys4NativeRangeRenderPass range, Sys4NativeTargetTransition transition)
    {
        Raster = raster; InitialTarget = initialTarget; Projection = projection; Sprite = sprite; Host = host; Writer = writer; Targets = targets; Creator = creator;
        Profile = profile; QueueHost = queueHost; Device = device; Worker = worker; RangeHost = rangeHost; Range = range; Transition = transition;
    }

    // The adapter display query needs a complete throwaway device. Its answer is
    // kept only while the OS reports exactly the same current display mode, and
    // Create compares it with the new device's own answer.
    private static readonly object display953 = new();
    private static byte[]? displayMode953; private static Sys4NativeWindowSize displaySize953; private static uint displayFormat953;
    internal static bool DiagnosticOriginal953; internal static int DisplayQueries953 { get; private set; }
    [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint = "EnumDisplaySettingsW", ExactSpelling = true)]
    private static extern int EnumDisplaySettings(IntPtr device, int mode, byte[] result);
    private static byte[]? CurrentDisplayMode953()
    { var mode = new byte[220]; mode[68] = 220; return EnumDisplaySettings(IntPtr.Zero, -1, mode) != 0 ? mode : null; }
    private static Sys4NativeWindowSize AdapterDisplay953(out uint format)
    {
        lock (display953)
        {
            var mode = DiagnosticOriginal953 ? null : CurrentDisplayMode953();
            if (mode != null && displayMode953 != null && mode.AsSpan().SequenceEqual(displayMode953)) { format = displayFormat953; return displaySize953; }
            displayMode953 = null; DisplayQueries953++;
            // 964: a query begun for another mode, or one that failed, does not answer this call.
            if (query964 != null && (mode == null || !query964.BeganIn(mode))) ReleaseQuery964();
            query964 ??= new Query964(); Sys4NativeWindowSize adapter; byte[]? after;
            try { adapter = query964.Answer(out format, out after); } catch { ReleaseQuery964(); throw; }
            if (mode == null) after = null; // a mode change during the query is not kept
            if (after != null && mode.AsSpan().SequenceEqual(after)) { displayMode953 = after; displaySize953 = adapter; displayFormat953 = format; }
            return adapter;
        }
    }
    // 964: the throwaway device lives on its own short thread until the real one exists. With no device left Windows unloads the graphics
    // driver and the real device loads it again (about 0.3 s); the engine keeps one device and one Direct3D object. A start may begin the
    // query early, beside its other setup. Same query, same answer, same comparison with the real device.
    private static Query964? query964;
    internal static void QueryAhead964() { lock (display953) if (!DiagnosticOriginal953 && displayMode953 == null) query964 ??= new Query964(); }
    private static void ReleaseQuery964() { lock (display953) { query964?.Release(); query964 = null; } }
    private sealed class Query964
    {
        private readonly System.Threading.ManualResetEventSlim release = new();
        private readonly System.Threading.Tasks.TaskCompletionSource<(Sys4NativeWindowSize, byte[]?, uint)> answer = new();
        private readonly byte[]? before = CurrentDisplayMode953();
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern int PeekMessageW(byte[] message, IntPtr window, uint first, uint last, uint remove);
        internal bool BeganIn(byte[] mode) => before != null && mode.AsSpan().SequenceEqual(before);
        internal Query964() => new System.Threading.Thread(Run) { IsBackground = true, Name = "display query 964" }.Start();
        private void Run()
        {
            try
            {
                using var query = new Sys4PreparedTargetRaster();
                var adapter = query.CaptureAdapterDisplayForSetup(out var format);
                answer.SetResult((adapter, CurrentDisplayMode953(), format));
                // The device's hidden window belongs to this thread: messages sent to it are answered while it waits (30 s at most).
                var message = new byte[64]; for (var n = 0; n < 1500 && !release.Wait(20); n++) PeekMessageW(message, IntPtr.Zero, 0, 0, 0);
            }
            catch (Exception failure) { answer.TrySetException(failure); }
        }
        internal Sys4NativeWindowSize Answer(out uint format, out byte[]? after) { Sys4NativeWindowSize size; (size, after, format) = answer.Task.GetAwaiter().GetResult(); return size; }
        internal void Release() => release.Set();
    }
    private static bool DisplayUnchanged953(Sys4PreparedTargetRaster raster)
    {
        var size = raster.CaptureAdapterDisplayForSetup(out var format);
        lock (display953)
        {
            if (displayMode953 == null || size.Width == displaySize953.Width && size.Height == displaySize953.Height && format == displayFormat953) return true;
            displayMode953 = null; return false;
        }
    }

    // Owned virtual-window profile (1024x576, native preference defaults 1,1,1,0,0,0, single precision): display selection is never consulted.
    internal static Sys4NativeDeviceParameters QueryParameters()
    {
        var adapter = AdapterDisplay953(out var adapterFormat);
        var window = Sys4NativeWindowInitialization.Initialize(Width, Height, new Sys4NativeWindowPreferences(1, 1, 1, 0, 0, 0), Sys4NativeWindowPrecision.Single24, () => adapter,
            _ => throw new InvalidOperationException("Owned virtual-window profile bypasses display selection"));
        return new Sys4NativeDeviceParameters(window, adapter, adapterFormat, 0);
    }

    internal static Sys4CanonicalDeviceStack Create(Sys4CanonicalSessionCore core, Sys4NativeDeviceParameters parameters, Action<string> transitionReports, PresentHooks? hooks = null,bool nativeType3=false,byte[]? alpha201=null,byte[]? blur203=null)
    {
        if (core == null) throw new ArgumentNullException(nameof(core));
        if (transitionReports == null) throw new ArgumentNullException(nameof(transitionReports));
        var vm = core.Vm; var manager = core.Manager; var registry = core.Registry; var sources = registry.Surfaces; var view = core.View; var queue = core.Queue; var state = core.ViewState;
        var identity = new uint[16]; for (var n = 0; n < 16; n++) identity[n] = n % 5 == 0 ? 0x3f800000u : 0;
        var raster = Sys4PreparedTargetRaster.CreateCanonical971(parameters, 1, 0);
        if (!DisplayUnchanged953(raster)) { raster.Dispose(); raster = Sys4PreparedTargetRaster.CreateCanonical971(QueryParameters(), 1, 0); }
        ReleaseQuery964();
        try
        {
            var projection = (uint[])identity.Clone();
            var initialTarget = raster.PrepareDeviceBackbufferForSetup(1); raster.SelectNativeTarget(BackbufferKey, initialTarget); raster.CaptureSelectedProjectionForSetup(1, initialTarget, projection);
            // Host CPU quad preallocation only: native D3DX sprite batches grow and the native submit chunks at 4096 quads, so any capacity >= the per-Begin quad count is
            // equivalent; FIELD map/object frames exceed the opening's 16. Exceeding 4096 fails closed.
            var sprite = new Sys4PreparedSpriteRasterHost(raster, 1, initialTarget, projection, 4096, 10, identity, true);
            sprite.PrepareSelectedDestinationForSetup(BackbufferKey, initialTarget);
            Sys4PreparedNativeRenderTargets? targets = null;
            var host = new Sys4PreparedRecordRasterHost(registry, manager, view, sprite, _ => new Sys4NativeSpriteDrawFacts(1,
                targets!.SelectedSourceId ?? throw new InvalidOperationException("Opening target ownership lost"), 0, 0, false, false, new Sys4NativeWindowGeometry(1, 0, 0, 0, 1, 1), identity, identity, identity, identity));
            var writer = new Sys4PreparedNativeSurfaceWriter(sources, host, raster); sources.PrepareWriter(writer); sources.PrepareCopier(writer); // same private writer owns 0x207 copies
            targets = new Sys4PreparedNativeRenderTargets(sources, host, raster); targets.BindBackbufferForSetup(1, initialTarget);
            var creator = new Sys4PreparedNativeSurfaceCreation(sources, host, raster, writer, targets); sources.PrepareCreator(creator);
            if (initialTarget.Width != Width || initialTarget.Height != Height) throw new InvalidOperationException("Canonical device requires the owned 1024x576 backbuffer.");
            var profile = raster.CaptureNativeDeviceProfileForSetup(raster.CaptureDeviceDisplayFormatForSetup());
            if (!profile.OpaqueCapability464 || initialTarget.BackbufferFormat != 22) throw new InvalidOperationException("Canonical device requires the native X8 backbuffer format and opaque capability.");
            raster.PrepareCreatedRenderTargetSource32(CreatedSourceKey, Width, Height, 2, profile.OpaqueCapability464);
            // First-run configuration registry47181C registers display:PixelShader=-1;
            //4067BB..4067D0 passes that stored request to481D70. Other profiles retain their historical forced0.
            var requestedShader=nativeType3?-1:0;
            var plan = new Sys4NativeTargetBootstrap(profile, requestedShader, Width, Height, initialTarget.Width, initialTarget.Height, 0);
            if(nativeType3&&plan.ShaderLevelB614!=2)throw new NotSupportedException("Development type3 currently requires native shader2; CPU fallback remains unsupported.");
            new Sys4PreparedNativeScratchBootstrap(sources, host, raster, targets, creator, plan, profile.OpaqueCapability464, Scratch36, Scratch37, Scratch38).Initialize();
            foreach (var targetKey in new[] { Scratch36, Scratch37 }) { var token = raster.PreparedTarget(targetKey); raster.SelectNativeTarget(targetKey, token); sprite.PrepareSelectedDestinationForSetup(targetKey, token); }
            targets.SelectCurrent(-1);
            var outer = new uint[48]; for (var n = 0; n < 48; n++) outer[n] = n % 16 % 5 == 0 ? 0x3f800000u : 0;
            var initialization = new Sys4NativeQueueInitialization(0, false); var matrix = new Sys4NativeOuterMatrixState(outer, new uint[48], 0, 0, 0);
            var targetMap = new Dictionary<int, ulong> { { -1, BackbufferKey }, { 36, Scratch36 }, { 37, Scratch37 } };
            var effects=new Dictionary<int,ulong>();
            if(nativeType3)
            {
                // Development-only identity-pinned user-supplied PE resource payloads; never shipped as source assets.
                raster.PrepareFade(201,2,alpha201??throw new InvalidOperationException("Native201 payload missing from development host."));
                raster.PrepareAuxiliary(203,blur203??throw new InvalidOperationException("Native203 payload missing from development host."));
                effects.Add(201,201);effects.Add(203,203);queue.EnableType3(alpha201,blur203);
            }
            var queueHost = new Sys4PreparedType0QueueHost(raster, queue, initialization, matrix, targetMap, effects, -1, plan.ShaderLevelB614, 0, 0, (id, configured) => host.DrawForQueue(id, configured), state, manager, registry, targets);
            var device = new Sys4NativeDeviceSceneState(0, 0, 0);
            var worker = new Sys4NativeType0QueueWorker(vm.RenderState, registry, queue, device, manager, queueHost);
            var rangeHost = new Sys4PreparedRangeRenderHost(queueHost, worker, queue, initialization, manager, 1, 0, 0, registry, host,
                () => throw new InvalidOperationException("Unprepared opening overlay"), () => throw new InvalidOperationException("Unprepared window38 publication"),
                () =>
                {
                    var t0 = System.Diagnostics.Stopwatch.GetTimestamp(); hooks?.BeforePresent?.Invoke(); var t1 = System.Diagnostics.Stopwatch.GetTimestamp();
                    if (raster.PresentDeviceBackbuffer() < 0) throw new InvalidOperationException("Owned canonical Present failed");
                    var t2 = System.Diagnostics.Stopwatch.GetTimestamp(); hooks?.Presented?.Invoke(t1 - t0, t2 - t1);
                    Sys4RasterTiming.BeforePresentTicks += t1 - t0; Sys4RasterTiming.PresentTicks += t2 - t1; Sys4RasterTiming.Presents++;
                }, view);
            var range = new Sys4NativeRangeRenderPass(vm.RenderState, registry, device, manager, rangeHost);
            var transition = new Sys4NativeTargetTransition(new Sys4PreparedTargetTransitionHost(range, rangeHost, device, host, 1, transitionReports), Width, Height);
            return new Sys4CanonicalDeviceStack(raster, initialTarget, projection, sprite, host, writer, targets, creator, profile, queueHost, device, worker, rangeHost, range, transition);
        }
        catch { raster.Dispose(); throw; }
    }

    // 971: the player is asked whether to load: the next session's device begins, with the pictures that a load prepares.
    internal static void PrepareNext971(Sys4CanonicalSession running)
    {
        Sys4CanonicalLoadFade974.Watch(running);
        try
        {
            if (running.Device is not { } device) return; Func<Sys4RasterDevices971.Picture[]> plan;
            if (device.Raster.Pictures971 is { } same) plan = () => same;
            else { var scripts = new Dictionary<int, Sys4ResolvedScript>(running.Closure); var division = running.Cold.Images!.Division; plan = () => Sys4CanonicalLoadAhead965.PlanPictures971(scripts, division); } // the Title prepares none of them
            Sys4RasterDevices971.Prepare(QueryParameters(), 1, 0, running.Vfs, running, plan);
        }
        catch (Exception e) when (e is not OutOfMemoryException) { Sys4HostNotice964.Write("DEVICE971_FAILED part=begin reason=" + e.GetBaseException().Message); } // the load makes its own
    }

    public void Dispose() => Raster.Dispose();
}

}
