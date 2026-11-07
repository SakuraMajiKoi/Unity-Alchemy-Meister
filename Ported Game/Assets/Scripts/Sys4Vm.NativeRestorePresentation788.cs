#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    // Separate restore-context attachment. Ordinary root promotion guards stay
    // unchanged. No manager/input/audio pass or normal frame executes here.
    internal void AttachNativeRestorePresentation788(Sys4CanonicalSessionCore core,Sys4CanonicalDeviceStack device,
        Sys4PreparedGraphicsWaitHost wait,ISys4RecordedHostClock clock,ISys4NativeDeviceInputHost input)
    {
        RunNativeSaveInitialization718(0);
        if(!NativeRestoreCallerBound788||NativeInitializationInstructions718!=0||core==null||device==null||wait==null||input==null||
            !ReferenceEquals(core.Vm,this)||!ReferenceEquals(core.Registry,nativeSavedRecordGraph723?.Registry)||
            !ReferenceEquals(device.Range.NativeRecordRegistry,core.Registry)||!device.Range.IsOwnedBy(RenderState,core.Manager)||
            !ReferenceEquals(device.Range.ConfiguredViewState,core.ViewState)||!core.Queue.IsOwnedBy(TransitionState)||
            !core.Queue.IsOwnedBy(core.Manager)||!ReferenceEquals(wait.GraphicsState,core.Manager)||
            _nativeInputCallbacks==null||_nativeInputHost!=null||TimerState.NativeClockEnabled||AudioState.NativeBgm!=null||
            _nativeGraphicsWaitHost!=null||_nativeSurfaceTransitionQueue!=null||_nativeRangeRenderPass!=null||_nativeVoiceEnded!=null||
            _activeNativeContextId!=0||_nativeInputSlot!=0||(NativeHostFlagsA5198&8)!=0)
            throw new InvalidOperationException("Restore presentation requires its exact unused canonical owner graph.");
        TimerState.ValidateNativeClockOrigin(clock);
        using var execution=EnterIntegerCaptureExecution();
        TimerState.AttachNativeClock(clock);
        _nativeInputHost=input;_nativeGraphicsWaitHost=wait;
        _nativeSurfaceTransitionQueue=core.Queue;
        _nativePrepareTransitionTarget=surface=>Sys4NativeQueueTargetPreparation.Prepare(core.Registry.Surfaces,surface);
        _nativeRangeRenderPass=device.Range;_nativeConfiguredViewState=core.ViewState;
        _nativeVoiceEnded=()=>!AudioState.QueryChannelPlaying(12);
        AttachNativeTargetTransition(device.Transition);
    }
}
}

