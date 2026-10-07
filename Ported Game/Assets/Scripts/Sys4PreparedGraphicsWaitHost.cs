#nullable enable
using System;

namespace Kamidori.Scripting
{
//00411A40 graphics-wait/skip tail. Physical frame/view/window ownership stays
//with captured range host; movie replies go through VM's recorded runtime.
internal sealed class Sys4PreparedGraphicsWaitHost : ISys4NativeGraphicsOwnerHost
{
    private readonly Sys4Vm vm;
    private readonly Sys4NativeRangeRenderPass frame;
    private readonly Func<int> readSkip;
    public Sys4NativeGraphicsWaitState GraphicsState {get;}
    internal Sys4PreparedGraphicsWaitHost(Sys4Vm vm,Sys4NativeGraphicsWaitState manager,Sys4NativeRangeRenderPass frame,Func<int> readSkip)
    {
        this.vm=vm??throw new ArgumentNullException(nameof(vm));
        GraphicsState=manager??throw new ArgumentNullException(nameof(manager));
        this.frame=frame??throw new ArgumentNullException(nameof(frame));
        this.readSkip=readSkip??throw new ArgumentNullException(nameof(readSkip));
        if(!manager.IsOwnedBy(vm.TransitionState)||!frame.IsOwnedBy(vm.RenderState,manager))
            throw new InvalidOperationException("Prepared graphics wait requires one VM record/transition/manager owner.");
    }
    private ISys4NativeMovieEffectsRuntime? Movies()
    {
        if(vm.MovieRuntime is ISys4RecordedNativeMovieEffectsRuntime movies&&
            (movies.NativeGraphicsWaitEnabled||vm.RenderState.MovieState.Movies.Count==0))return movies;
        if(vm.MovieRuntime==null&&vm.RenderState.MovieState.Movies.Count==0)return null;
        throw new InvalidOperationException("Prepared graphics wait requires recorded native movie policy.");
    }
    public bool QueryGraphicsPending()=>GraphicsState.QueryPending();
    public bool QueryMoviesPending()=>Movies()?.QueryNativeGraphicsWaitPending()??false;
    public int ReadEffectSkipOnClick()=>readSkip();
    public void RequestForceCompletion()=>GraphicsState.RequestForceCompletion();
    public void UpdateForcedManagers()
    {
        //Native force path calls full draw directly, bypassing ordinary gates.
        //A failed Begin retains force, but still reaches scheduler cancellation.
        frame.ExecuteFrame(GraphicsState.ClockB56C);
        vm.AudioState.DelayedChannels.CancelAll();
        vm.DelayedVoiceState.Cancel();
    }
    public void CompleteMovieEffects()
    {
        if(vm.RenderState.MovieState.Movies.Count==0)return; //Native empty ascending bank.
        Movies()!.BeginNativeEffectCompletion();
    }
}
}
