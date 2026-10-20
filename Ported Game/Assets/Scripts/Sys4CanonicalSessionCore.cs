#nullable enable
using System;

namespace Kamidori.Scripting
{

// C3 gate-3 owner chain, first slice: the deterministic canonical-startup core shared by the probe and (later) GameSession.
// Construction order is the one the canonical startup route proves (Doc/ProductionActivationInventory.md steps 1-2):
// VM root start (+ optional native initial root run), manager, record registry with rotation commands, fresh source ownership
// (+ optional fresh descriptors), configured view state/host with the identity matrix, the range pass over the injected
// range host, the surface-transition queue and the graphics-wait host. Host-specific seams stay injected: the range host
// (presentation), and the clock/input/BGM bindings passed to AttachPresentation. No fixture behaviour lives here.
internal sealed class Sys4CanonicalSessionCore
{
    internal Sys4Vm Vm { get; }
    internal Sys4NativeGraphicsWaitState Manager { get; }
    internal Sys4NativeRecordRegistry Registry { get; }
    internal Sys4NativeConfiguredViewState ViewState { get; }
    internal Sys4PreparedConfiguredViewHost View { get; }
    internal ISys4NativeRangeRenderHost RangeHost { get; }
    internal Sys4NativeRangeRenderPass Range { get; }
    internal Sys4NativeSurfaceTransitionQueue Queue { get; }
    internal Sys4PreparedGraphicsWaitHost Wait { get; }

    private Sys4CanonicalSessionCore(Sys4Vm vm, Sys4NativeGraphicsWaitState manager, Sys4NativeRecordRegistry registry, Sys4NativeConfiguredViewState viewState,
        Sys4PreparedConfiguredViewHost view, ISys4NativeRangeRenderHost rangeHost, Sys4NativeRangeRenderPass range, Sys4NativeSurfaceTransitionQueue queue, Sys4PreparedGraphicsWaitHost wait)
    { Vm = vm; Manager = manager; Registry = registry; ViewState = viewState; View = view; RangeHost = rangeHost; Range = range; Queue = queue; Wait = wait; }

    internal delegate ISys4NativeRangeRenderHost RangeHostFactory(Sys4PreparedConfiguredViewHost view, Sys4NativeGraphicsWaitState manager, Sys4NativeConfiguredViewState state, Sys4NativeRecordRegistry registry);

    internal static Sys4CanonicalSessionCore Create(Sys4Script system4, string rootName, bool initialRootRun, bool freshDescriptors, RangeHostFactory rangeHost)
    {
        if (system4 == null) throw new ArgumentNullException(nameof(system4));
        if (rangeHost == null) throw new ArgumentNullException(nameof(rangeHost));
        var vm = new Sys4Vm(); vm.EnableNativeInputBankShadow(); vm.StartRootScript(system4, rootName);
        if (initialRootRun) vm.InitializeNativeInitialRootRun();
        var manager = new Sys4NativeGraphicsWaitState(vm.TransitionState);
        var registry = new Sys4NativeRecordRegistry(manager); registry.PrepareRotationCommands();
        var sources = registry.Surfaces; sources.InitializeFreshNativeOwnership();
        if (freshDescriptors) sources.InitializeFreshNativeDescriptors();
        var state = new Sys4NativeConfiguredViewState(manager);
        var identity = new uint[16]; for (var n = 0; n < 16; n++) identity[n] = n % 5 == 0 ? 0x3f800000u : 0;
        var view = new Sys4PreparedConfiguredViewHost(state, manager, identity, () => new Sys4NativeAdjustedPivot(0, 0, 0));
        var host = rangeHost(view, manager, state, registry) ?? throw new InvalidOperationException("Range host factory returned null");
        var range = new Sys4NativeRangeRenderPass(vm.RenderState, registry, new Sys4NativeDeviceSceneState(0, 0, 0), manager, host);
        var queue = new Sys4NativeSurfaceTransitionQueue(manager);
        var wait = new Sys4PreparedGraphicsWaitHost(vm, manager, range, () => 0);
        return new Sys4CanonicalSessionCore(vm, manager, registry, state, view, host, range, queue, wait);
    }

    // Binds the recorded native presentation with host-supplied seams (clock journal binding, input, BGM backend).
    internal void AttachPresentation(ISys4RecordedHostClock clock, ISys4NativeFlaggedInputHost input, ISys4NativeBgmFadeBackend bgm) =>
        Vm.AttachRecordedNativePresentation(clock, input, bgm, () => true, Wait, Queue, _ => { }, Range);
}
}
