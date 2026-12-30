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

    internal static readonly Sys4NativeWindowGeometry CanonicalWindowGeometry = new Sys4NativeWindowGeometry(1, 0, 0, 0, 1, 1);
    internal static Sys4CanonicalSessionCore Create(Sys4Script system4, string rootName, bool initialRootRun, bool freshDescriptors, RangeHostFactory rangeHost, int initialRootRunValue = 1, Sys4NativeSharedStartup767? sharedStartup767 = null, Sys4NativeSharedProfile952? sharedProfile952 = null)
    {
        if (system4 == null) throw new ArgumentNullException(nameof(system4));
        if (rangeHost == null) throw new ArgumentNullException(nameof(rangeHost));
        var vm = new Sys4Vm();
        if(sharedStartup767!=null&&sharedProfile952!=null)throw new ArgumentException("One shared start owner only.",nameof(sharedProfile952));
        if(sharedStartup767!=null)vm.BindNativeSharedStartup767(sharedStartup767);
        if(sharedProfile952!=null){vm.BindNativeSharedProfile952(sharedProfile952);vm.AdmitFreshSaves974(sharedProfile952);}
        vm.OpcodeAudit707=Sys4OpcodeAudit707.AttachFromCommandLine(); vm.EnableNativeInputBankShadow(); vm.StartRootScript(system4, rootName);
        if (initialRootRun) vm.InitializeNativeInitialRootRun(initialRootRunValue);
        var manager = new Sys4NativeGraphicsWaitState(vm.TransitionState);
        var registry = new Sys4NativeRecordRegistry(manager); registry.PrepareRotationCommands();
        var sources = registry.Surfaces; sources.InitializeFreshNativeOwnership();
        if (freshDescriptors) sources.InitializeFreshNativeDescriptors();
        var state = new Sys4NativeConfiguredViewState(manager);
        return CreateOwners(vm,manager,registry,state,rangeHost,false);
    }

    // Construction only. Reuse the candidate's actual saved VM/record owners;
    // never start SYSTEM4 again or replace restored banks with startup defaults.
    // The VM remains incomplete and cannot execute ordinary frames or be adopted.
    internal static Sys4CanonicalSessionCore CreateNativeRestore783(Sys4Vm candidate,RangeHostFactory rangeHost)
        =>CreateNativeRestore788(candidate,rangeHost,null);
    internal static Sys4CanonicalSessionCore CreateNativeRestore788(Sys4Vm candidate,RangeHostFactory rangeHost,uint[]? observedMatrix)
    {
        if(candidate==null||rangeHost==null)throw new ArgumentNullException();
        if(observedMatrix!=null&&observedMatrix.Length!=16)throw new ArgumentException("Complete witnessed configured matrix required.");
        var saved=candidate.ClaimNativeRestoreCore783();
        saved.Registry.PrepareRotationCommands();
        var state=Sys4NativeConfiguredViewState.FromSaved783(saved.Manager,saved.Input);
        return CreateOwners(candidate,saved.Manager,saved.Registry,state,rangeHost,true,observedMatrix);
    }

    private static Sys4CanonicalSessionCore CreateOwners(Sys4Vm vm,Sys4NativeGraphicsWaitState manager,
        Sys4NativeRecordRegistry registry,Sys4NativeConfiguredViewState state,RangeHostFactory rangeHost,bool restored,uint[]? observedMatrix=null)
    {
        var identity = new uint[16]; for (var n = 0; n < 16; n++) identity[n] = n % 5 == 0 ? 0x3f800000u : 0;
        // 666: the configured view scales/rotates about its record pivot (0x229 writes it; FIELD's camera), adjusted by native 79170 window reads.
        // A constant zero pivot only coincided with native at scale 1; FIELD's zoom (G[4299]) then drew the map offset from its own hit-test origins.
        // Window geometry is the canonical device stack's (flag1/mode0, zero offsets, unit factors), so the adjusted pivot is the record pivot.
        Sys4PreparedWindowPivotHost? pivot = null;
        Func<Sys4NativeAdjustedPivot> adjust=() => (pivot ?? throw new InvalidOperationException("Configured view pivot owner not attached.")).AdjustConfiguredView();
        var view = restored ? observedMatrix==null?Sys4PreparedConfiguredViewHost.CreatePendingRestore783(state,manager,adjust):new Sys4PreparedConfiguredViewHost(state,manager,observedMatrix,adjust)
            : new Sys4PreparedConfiguredViewHost(state, manager, identity, adjust);
        var host = rangeHost(view, manager, state, registry) ?? throw new InvalidOperationException("Range host factory returned null");
        pivot = new Sys4PreparedWindowPivotHost(state, manager, () => host.OuterCompositeB61C, () => host.SelectedTargetB548, () => CanonicalWindowGeometry);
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
