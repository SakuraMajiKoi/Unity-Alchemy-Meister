#nullable enable
using System;
using System.Threading.Tasks;
using Kamidori.Runtime;

namespace Kamidori.Scripting
{
// Post-preparation coordinator. Not a native loader or a VM opcode handler.
// Run completion is acknowledged on the host thread; COM never blocks display.
public sealed class Sys4PreparedMovieLifecycle
{
    private readonly Sys4RenderState renderer;
    private readonly Sys4MovieRecord owner;
    private readonly long sourceEpoch;
    private readonly Sys4MovieSurfaceBinding? binding;
    private readonly Sys4PreparedNativeMoviePicture? canonicalPicture;
    internal Action? ServiceNativePicture { get; set; }
    private readonly Func<Task<int>> startBackend;
    private readonly Func<Task> retireBackend;
    private bool retiring;
    private Task? retirement;
    private Task<int>? startCompletion;
    private int startingFlags;
    private Task<bool>? nativeEffects;
    private NativeEffectPass? nativeEffectPass;
    private sealed class NativeEffectPass
    {
        internal readonly Func<double,Task> Seek;
        internal readonly TaskCompletionSource<bool> Completion=new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal Task<double>? Stop;
        internal Task? SeekCompletion;
        internal TaskCompletionSource<bool>? RunSubmitted;
        internal int Stage;
        internal NativeEffectPass(Func<double,Task> seek)=>Seek=seek;
        internal Task? Pending(Task<int>? run)=>Stage switch
            {1=>Stop,2=>SeekCompletion,3=>RunSubmitted!=null&&!RunSubmitted.Task.IsCompleted?RunSubmitted.Task:run,_=>null};
    }
    public Task<bool>? NativeEffectsCompletion=>nativeEffects;
    public bool NativeEffectsPending=>nativeEffects is {IsCompleted:false};
    public bool Starting { get; private set; }
    public Task<int>? StartCompletion => startCompletion;
    public int? CompletedRunHresult { get; private set; }
    public bool PendingStart { get=>owner.NativePendingStart424; private set=>owner.NativePendingStart424=value; }
    public uint StartMilliseconds { get=>owner.NativeStart42C; private set=>owner.NativeStart42C=value; }
    public uint DelayMilliseconds { get=>owner.NativeDelay428; private set=>owner.NativeDelay428=value; }
    public int ScheduledFlags { get=>owner.NativeScheduledFlags430; private set=>owner.NativeScheduledFlags430=value; }
    public int? RetainedFlags { get=>owner.NativeRetainedFlags440; private set=>owner.NativeRetainedFlags440=value; }
    public bool IsCurrent => !retiring && renderer.MovieState.IsCurrentSource(owner,sourceEpoch) &&
        (canonicalPicture!=null?canonicalPicture.IsCurrent:renderer.IsMoviePixelBindingCurrent(binding!));
    internal bool ConsumeNativeNewPicture()=>IsCurrent&&canonicalPicture!=null&&canonicalPicture.ConsumeNewPicture();
    internal bool QueryNativeCopyInterlocked()=>IsCurrent&&canonicalPicture!=null&&canonicalPicture.QueryCopyInterlocked();
    public Task? Retirement => retirement;
    public int SurfaceId => owner.SurfaceId;
    internal bool IsPlaying => owner.IsPlaying;
    internal bool QueryNativeGraphicsWaitPending()
    {
        if(!IsCurrent)return false;
        if(Starting)throw new InvalidOperationException("Native movie wait query cannot cross outstanding Run acknowledgment.");
        var flags=PendingStart?ScheduledFlags:RetainedFlags??
            throw new NotSupportedException("Native movie retained flags are unknown before scheduling or Run.");
        return (flags&5)==4; //00404EC0, distinct from43C IsPlaying.
    }
    internal bool MatchesAudio(Sys4PreparedMovieAudio audio) => audio.MatchesSource(renderer.MovieState,owner,sourceEpoch);
    internal bool MatchesSource(Sys4MovieState movies,Sys4MovieRecord candidate,long epoch) =>
        ReferenceEquals(renderer.MovieState,movies)&&ReferenceEquals(owner,candidate)&&sourceEpoch==epoch;

    public Sys4PreparedMovieLifecycle(Sys4RenderState renderer,Sys4MovieRecord owner,
        Sys4MovieSurfaceBinding binding,Action startBackend,Func<Task> retireBackend)
        : this(renderer,owner,binding,Synchronous(startBackend),retireBackend) { }

    private static Func<Task<int>> Synchronous(Action callback)
    {
        if(callback==null)throw new ArgumentNullException(nameof(callback));
        // This overload requires a genuinely synchronous completed backend call.
        return ()=>{callback();return Task.FromResult(0);};
    }

    public Sys4PreparedMovieLifecycle(Sys4RenderState renderer,Sys4MovieRecord owner,
        Sys4MovieSurfaceBinding binding,Func<Task<int>> startBackend,Func<Task> retireBackend)
    {
        this.renderer=renderer??throw new ArgumentNullException(nameof(renderer));
        this.owner=owner??throw new ArgumentNullException(nameof(owner));
        this.binding=binding??throw new ArgumentNullException(nameof(binding));
        this.startBackend=startBackend??throw new ArgumentNullException(nameof(startBackend));
        this.retireBackend=retireBackend??throw new ArgumentNullException(nameof(retireBackend));
        sourceEpoch=owner.SourceEpoch;
        if(owner.SurfaceId!=binding.Key.SurfaceId||owner.ResourceId!=binding.Key.ResourceId||!IsCurrent)
            throw new InvalidOperationException("Prepared movie owner/pixel source differs.");
    }

    internal Sys4PreparedMovieLifecycle(Sys4RenderState renderer,Sys4MovieRecord owner,
        Sys4PreparedNativeMoviePicture picture,Func<Task<int>> startBackend,Func<Task> retireBackend)
    {
        this.renderer=renderer??throw new ArgumentNullException(nameof(renderer));
        this.owner=owner??throw new ArgumentNullException(nameof(owner));
        canonicalPicture=picture??throw new ArgumentNullException(nameof(picture));
        this.startBackend=startBackend??throw new ArgumentNullException(nameof(startBackend));
        this.retireBackend=retireBackend??throw new ArgumentNullException(nameof(retireBackend));
        sourceEpoch=owner.SourceEpoch;
        if(!picture.MatchesSource(renderer.MovieState,owner,sourceEpoch)||!IsCurrent)
            throw new InvalidOperationException("Canonical movie lifecycle requires same captured picture/source owner.");
    }

    public bool Schedule(int flags,int rawDelay)
    {
        if(!IsCurrent)return false;
        if(NativeEffectsPending)throw new InvalidOperationException("Movie schedule cannot interleave native effect completion.");
        if(Starting)throw new InvalidOperationException("Movie Run acknowledgment is outstanding.");
        // Loop restart requires native Stop/Seek/Run, not an EOF deletion.
        if((flags&1)!=0)throw new NotSupportedException("Prepared movie loop restart is not implemented.");
        ScheduledFlags=flags;DelayMilliseconds=unchecked((uint)rawDelay);
        StartMilliseconds=0;PendingStart=true;return true; // 00467FE0.
    }

    public bool AdvanceStart(uint now,bool hostEligible,bool completeOnCaller=true)
    {
        if(!IsCurrent||!PendingStart||!hostEligible)return false;
        if(NativeEffectsPending)throw new InvalidOperationException("Movie manager cannot interleave native effect completion.");
        if(StartMilliseconds==0)StartMilliseconds=now;
        if(unchecked(now-StartMilliseconds)<DelayMilliseconds)return false;
        var flags=ScheduledFlags;
        PendingStart=false; // 00468AF0 clears pending before backend Run.
        return SubmitBackendStart(flags,completeOnCaller);
    }

    //004689C0 called directly by20F. Unlike00468AF0 this does not
    //initialize a delay clock or consume retained pending-start424.
    //Caller supplies the backend Run operation; no modal VM routing implied.
    internal bool SubmitNativeDirectStart(int flags)
    {
        if(!IsCurrent)return false;
        if(NativeEffectsPending||Starting)
            throw new InvalidOperationException("Direct native movie Run requires no outstanding host operation.");
        return SubmitBackendStart(flags,false);
    }

    private bool SubmitBackendStart(int flags,bool completeOnCaller)
    {
        if(!owner.BackendInterfaceAvailable)return false;
        startingFlags=flags;Starting=true;CompletedRunHresult=null;
        try{startCompletion=startBackend()??throw new InvalidOperationException("Backend Run returned no task.");}
        catch(Exception error){startCompletion=Task.FromException<int>(error);throw;}
        if(completeOnCaller)CompleteStart();
        return IsCurrent; // Accepted submission; completion may still be pending.
    }

    // Host-thread polling only. A completed HRESULT failure is still native Run
    // completion; a task fault/cancel is a research transport error and surfaces.
    public bool CompleteStart()
        =>!NativeEffectsPending&&CompleteBackendStart();

    private bool CompleteBackendStart()
    {
        if(!Starting||startCompletion==null||!startCompletion.IsCompleted)return false;
        var result=startCompletion.GetAwaiter().GetResult();
        Starting=false;
        if(!IsCurrent)return false;
        CompletedRunHresult=result;RetainedFlags=startingFlags;
        var begun=renderer.MovieState.BeginBackendPlayback(owner,sourceEpoch);
        if(begun&&canonicalPicture!=null&&!canonicalPicture.SetMovieStatus(1))
            throw new InvalidOperationException("Canonical Run destination movie status owner unavailable.");
        return begun;
    }

    //00469350. Host holds its mutation barrier through this entire operation.
    //Fresh Stop query and seek are backend operations, not a cached duration
    //or fabricated EOF. Native pending Run bypasses its scheduled delay.
    public Task<bool> CompleteNativeEffects(Action setRequestedVolumeZero,
        Func<Task<double>> queryStop,Func<double,Task> seek)
    {
        if(setRequestedVolumeZero==null||queryStop==null||seek==null)throw new ArgumentNullException();
        if(!IsCurrent)return Task.FromResult(false);
        if(Starting||NativeEffectsPending)throw new InvalidOperationException("Native movie operation is already pending.");
        var effect=QueryNativeGraphicsWaitPending();
        var pass=new NativeEffectPass(seek);nativeEffectPass=pass;
        nativeEffects=pass.Completion.Task; // Published before a reentrant backend callback.
        try
        {
            if(effect)
            {
                setRequestedVolumeZero(); //00468B40(0): requested46C=0; enabled470 unchanged.
                if(!IsCurrent){pass.Completion.TrySetResult(false);return nativeEffects;}
                pass.Stop=queryStop()??throw new InvalidOperationException("Backend Stop query returned no task.");
                pass.Stage=1;
            }
            AdvanceNativeEffects();
        }
        catch(Exception error){pass.Completion.TrySetException(error);}
        return nativeEffects;
    }

    // Host-thread polling. Immediate replies continue within this same pass;
    // background tasks never publish canonical playing/surface/owner state.
    public bool AdvanceNativeEffects()
    {
        var pass=nativeEffectPass;
        if(pass==null||pass.Completion.Task.IsCompleted)return false;
        try
        {
            var pending=pass.Pending(startCompletion);
            if(pending!=null&&!pending.IsCompleted)return false;
            pending?.GetAwaiter().GetResult();
            if(!IsCurrent){pass.Completion.TrySetResult(false);return true;}
            if(pass.Stage==1)
            {
                var stop=pass.Stop!.GetAwaiter().GetResult();
                //Native double constant0057E218, no clamp or integer-ms conversion.
                const double NativeEffectEndTailSeconds=0.001;
                pass.SeekCompletion=pass.Seek(stop-NativeEffectEndTailSeconds)??
                    throw new InvalidOperationException("Backend seek returned no task.");
                pass.Stage=2;
            }
            if(pass.Stage==2)
            {
                if(!pass.SeekCompletion!.IsCompleted)return false;
                pass.SeekCompletion.GetAwaiter().GetResult();pass.Stage=0;
            }
            if(pass.Stage==0&&PendingStart)
            {
                var flags=ScheduledFlags;PendingStart=false;
                pass.Stage=3;pass.RunSubmitted=new(TaskCreationOptions.RunContinuationsAsynchronously);
                try
                {
                    SubmitBackendStart(flags,false);
                    if(!Starting)pass.Stage=0;
                }
                finally{pass.RunSubmitted.TrySetResult(true);}
            }
            if(pass.Stage==3)
            {
                if(!startCompletion!.IsCompleted)return false;
                CompleteBackendStart();
            }
            pass.Completion.TrySetResult(IsCurrent);return true;
        }
        catch(Exception error){pass.Completion.TrySetException(error);return true;}
    }

    public bool TryReadAudioFlags(out Sys4MovieAudioPropagation.Flags flags)
    {
        flags=default;
        if(!IsCurrent||Starting)return false;
        if(PendingStart){flags=new Sys4MovieAudioPropagation.Flags(true,ScheduledFlags,0);return true;}
        if(!RetainedFlags.HasValue)return false;
        flags=new Sys4MovieAudioPropagation.Flags(false,ScheduledFlags,RetainedFlags.Value);return true;
    }

    public bool Publish(Sys4PreparedMovieFrames.Identity key,byte[] pixels) =>
        IsCurrent && (canonicalPicture!=null?canonicalPicture.PublishRgb24(key,pixels):renderer.PublishMoviePixels(binding!,key,pixels));

    // Caller supplies a completed backend query. Never fabricate EOF from a
    // host duration, or use an unqueried Starting snapshot as fresh VM metadata.
    public bool ObserveNonloopPosition(double currentSeconds,double stopSeconds)
    {
        if(!IsCurrent||Starting||!owner.IsPlaying||!RetainedFlags.HasValue)return false;
        if(double.IsNaN(currentSeconds)||double.IsInfinity(currentSeconds)||
           double.IsNaN(stopSeconds)||double.IsInfinity(stopSeconds))
            throw new NotSupportedException("Nonfinite native movie position requires separate recovery.");
        if(currentSeconds<stopSeconds)return false;
        Retire(RetainedFlags.Value);return true;
    }

    // Explicit caller supplies the already reviewed pixel retirement policy.
    // A stale coordinator only retires its own backend; newer state is untouched.
    public Task Retire(int retainedNativeFlags)
        =>RetireCore(retainedNativeFlags,true);
    //004204E0 and creation/load siblings stop/destroy movie before source;
    //they do not run manager EOF's47F960 pixel-clear branch.
    internal Task DetachForSourceRelease()=>RetireCore(0,false);
    private Task RetireCore(int retainedNativeFlags,bool retirePixels)
    {
        if(retirement!=null)return retirement;
        var current=IsCurrent;retiring=true;
        if(current)PendingStart=false;
        if(current)
        {
            if(canonicalPicture!=null)
            {
                if(!(retirePixels?canonicalPicture.RetirePixels(retainedNativeFlags):canonicalPicture.SetMovieStatus(0)))
                    throw new InvalidOperationException("Canonical native movie EOF fill owner unavailable.");
            }
            else renderer.RetireMoviePixels(binding!,retainedNativeFlags);
            renderer.MovieState.Retire(owner.SurfaceId);
        }
        var completion=new TaskCompletionSource<object?>(TaskCreationOptions.RunContinuationsAsynchronously);
        retirement=completion.Task; // Install before a potentially reentrant delegate.
        try{_ = FinishRetirement(RetireAfterNativeEffects(),completion);}
        catch(Exception error){completion.TrySetException(error);}
        return retirement;
    }

    private async Task RetireAfterNativeEffects()
    {
        // Canonical owner is already retired. Let a submitted backend operation
        // finish before returning its lease; stale work submits no next command.
        Exception? failure=null;
        if(nativeEffects!=null)
        {
            if(nativeEffectPass is {} pass&&!nativeEffects.IsCompleted)
            {
                // Already retired: wait only for the command already submitted,
                // then retire the lease. No new query/seek/Run or host publication.
                try
                {
                    if(pass.RunSubmitted!=null)await pass.RunSubmitted.Task.ConfigureAwait(false);
                    if(pass.Pending(startCompletion) is {} pending)await pending.ConfigureAwait(false);
                    pass.Completion.TrySetResult(false);
                }
                catch(Exception error){pass.Completion.TrySetException(error);}
            }
            try{await nativeEffects.ConfigureAwait(false);}catch(Exception error){failure=error;}
        }
        await (retireBackend()??throw new InvalidOperationException("Backend retirement returned no task.")).ConfigureAwait(false);
        if(failure!=null)throw failure;
    }

    private static async Task FinishRetirement(Task backend,TaskCompletionSource<object?> completion)
    {
        try{await backend.ConfigureAwait(false);completion.TrySetResult(null);}
        catch(OperationCanceledException){completion.TrySetCanceled();}
        catch(Exception error){completion.TrySetException(error);}
    }
}
}
