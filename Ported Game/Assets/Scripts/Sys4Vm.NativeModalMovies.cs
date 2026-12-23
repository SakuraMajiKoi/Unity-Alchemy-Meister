#nullable enable
using System;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private ISys4NativeDirectMovieRuntime? nativeDirectMovies;
    private Sys4NativeModalMoviePass? nativeModalMovies;
    private bool nativeModalStartPending;
    private int nativeModalStartOffset;

    //Explicit fresh constructor route only. No legacy checkpoint promotion,
    //journal-wrapper fallback or inferred legacy56E5C pointer is accepted.
    internal void AttachNativeModalMovieRuntime(ISys4NativeDirectMovieRuntime runtime)
    {
        if(nativeDirectMovies!=null||runtime==null||!ReferenceEquals(MovieRuntime,runtime)||
            !nativeInitialRootRunKnown||!TimerState.NativeClockEnabled||
            _nativeInputHost is not ISys4NativeFlaggedInputHost input||_nativeInputCallbacks==null||
            _nativeRangeRenderPass?.NativeRecordRegistry?.Surfaces is not {} sources||
            !sources.SourceSetupAllowed||!OwnsNativeSourceTable(sources)||
            _externalFrames.Count!=0||_activeNativeContextId.HasValue||
            (NativeHostFlagsA5198&0x2000)!=0||MovieRuntime is ISys4MovieHostWork {HasPendingHostWork:true})
            throw new InvalidOperationException("Native modal movies require fresh same VM/source/recorded input/clock/backend root owners.");
        runtime.ValidateModalBank();nativeDirectMovies=runtime;
        nativeModalMovies=new Sys4NativeModalMoviePass(runtime,input,_nativeInputCallbacks,TimerState.SleepNativeModalZero);
    }

    private Sys4VmTrace? CompleteNativeModalStart()
    {
        if(!nativeModalStartPending)return null;
        RequireNativeModalRuntime();
        if(!nativeDirectMovies!.CompleteNativeDirectStart())
            return Trace(_activeScript!,0,Sys4VmStopReason.Waiting,0x20F,nativeModalStartOffset,"native-modal-Run-acknowledgment");
        TransitionState.SetNativeControlFlag(0x2000);nativeModalStartPending=false;
        return null;
    }
    private void RequireNativeModalRuntime()
    {
        if(!ReferenceEquals(MovieRuntime,nativeDirectMovies))
            throw new InvalidOperationException("Native modal movie backend owner changed.");
    }
    private Sys4VmTrace? PollNativeModalMovies(int executed)
    {
        if(nativeModalMovies==null||(NativeHostFlagsA5198&0x2000)==0||NativeHostField635D8!=0)return null;
        RequireNativeModalRuntime();
        //Preserve the completed manager's local768 during async cancellation.
        var pending=!nativeModalMovies.Active&&nativeDirectMovies!.QueryNativeGraphicsWaitPending();
        var complete=nativeModalMovies.Advance(NativeHostFlagsA5198,NativeHostField635D8,true,pending,out var flags,out var serviced);
        if(!complete)return Trace(_activeScript!,executed,Sys4VmStopReason.Waiting,0x20F,nativeModalStartOffset,"native-modal-cancellation");
        if(serviced)
        {
            if((flags&0x2000)!=0)TransitionState.SetNativeControlFlag(0x2000);
            else TransitionState.ClearNativeControlFlag(0x2000);
            //Native modal branch goes to next outer manager iteration, even on
            //the final pass. It cannot execute caller's next script instruction.
            return Trace(_activeScript!,executed,Sys4VmStopReason.Waiting,0x20F,nativeModalStartOffset,"native-modal-manager-pass");
        }
        return null;
    }
    private bool TryNativeModalMovieInstruction(Sys4Instruction instruction,out string? error)
    {
        error=null;if(nativeDirectMovies==null)return false;
        RequireNativeModalRuntime();
        if(instruction.ArgumentCount!=3){error="Native20F expects three operands.";return false;}
        EntryControlState.SetProgress(7);
        var slot=Read(instruction.Argument(1),out error);if(error!=null)return false;
        RenderState.MovieState.EnsureOwner(slot);
        if(!nativeDirectMovies.OwnsCanonicalDestination(this,_nativeRangeRenderPass!.NativeRecordRegistry!.Surfaces,slot))
        {error="Native20F canonical movie destination absent.";return false;}
        var resource=Read(instruction.Argument(0),out error);if(error!=null)return false;
        MovieRuntime!.Load(resource,slot);MarkNativeResourceOpen952(resource);
        var flags=Read(instruction.Argument(2),out error);if(error!=null)return false;
        MovieRuntime.Configure(slot,flags,AudioState);
        nativeDirectMovies.SubmitNativeDirectStart(slot,flags);
        nativeModalStartOffset=instruction.ByteOffset;nativeModalStartPending=true;
        return true;
    }
}
}
