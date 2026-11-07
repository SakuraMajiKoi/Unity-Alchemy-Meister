#nullable enable
using System;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    internal bool NativeRestoreFaulted817=>nativeRestoreSourceFaulted787;
    internal void RequireNativeRestoreMovieFrame817(Sys4CanonicalSession session)
    {
        if(!nativeSaveCandidateIncomplete712||nativeRestoreSourceFaulted787||!nativeRestoreCallersStaged815||
            !ReferenceEquals(System.Threading.Thread.CurrentThread,integerCaptureThread)||FrameCount!=0||
            PendingNativeLoad713 is not {Pending:false,CompletionWrite59398:true,Cutoff:1}||NativeRestoreMarkers806!=2||
            _activeNativeContextId!=1||_nativeInputSlot!=1||_externalFrames.Count!=1||restoreAuxiliary791.Count!=0||
            NativeHostCallbackActive||NativeHostCallbackQueueCount!=0||MovieRuntime!=null||nativeDirectMovies!=null||
            nativeModalMovies!=null||nativeModalStartPending||(NativeHostFlagsA5198&0x2000u)!=0||
            !TimerState.NativeClockEnabled||_nativeInputHost is not ISys4NativeFlaggedInputHost||_nativeInputCallbacks==null||
            session==null||!ReferenceEquals(session.Core.Vm,this)||session.Device==null||session.Frames==null||
            !ReferenceEquals(session.Device.Range.NativeRecordRegistry,session.Core.Registry)||!OwnsNativeSourceTable(session.Core.Registry.Surfaces)||
            !_instructionsByOffset!.TryGetValue(_instructionPointer,out var next)||next.Opcode!=0x71)
            throw new InvalidOperationException("Restore nonmovie frame requires completed witnessed private source/input/clock/device/caller owners with no modal transfer.");
        var name=_nativeContexts[1].Resolved.LogicalId;
        if(!name.Equals("ALLMAP.BIN",StringComparison.OrdinalIgnoreCase)&&!name.Equals("TOWN.BIN",StringComparison.OrdinalIgnoreCase)&&
            !(name.Equals(session.RestoreStorySource907,StringComparison.OrdinalIgnoreCase)&&TryGetGlobalInteger(0,out int storyMode892)&&storyMode892==Sys4CanonicalStoryRestoreProfile891.Mode&&session.RestoreStoryPrepared899)&&
            !(name.Equals("STUDIO.BIN",StringComparison.OrdinalIgnoreCase)&&TryGetGlobalInteger(0,out int studioMode)&&studioMode==Sys4CanonicalRestoreModes837.Workshop871&&session.RestoreModeImagesPrepared823)&&
            !(name.Equals("FIELD.BIN",StringComparison.OrdinalIgnoreCase)&&TryGetGlobalInteger(0,out int fieldMode)&&fieldMode==Sys4CanonicalRestoreModes837.Field855&&session.MapImages is {MapPrepared:true}))
            throw new NotSupportedException("Restore frame-only movie profile requires an evidenced no-modal mode/source/preparation route.");
    }
}
}
