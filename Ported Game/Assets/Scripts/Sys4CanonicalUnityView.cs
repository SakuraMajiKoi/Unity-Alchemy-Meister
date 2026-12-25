#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
using UnityEngine;

namespace Kamidori.Runtime
{
// Production-side consumer of an explicitly prepared canonical GameSession.
// Bootstrap supplies window-local input and owns authentic startup preparation;
// this component never creates a VM, loads a checkpoint or injects legacy input.
internal sealed class Sys4CanonicalUnityView : MonoBehaviour
{
    private GameSession? session;
    private Sys4CanonicalUnityPresenter? presenter;
    private Func<Sys4InputSnapshot>? capture;
    private Action? sampleHostInput;
    private Action<GameTickResult>? stopped;
    private Action<Sys4CanonicalUnityView>? observed;
    private bool running,stopped964;
    private bool observeCost932;
    private bool retirementStarted,retired;
    private Exception? retirementFailure;
    private static readonly List<Sys4CanonicalUnityView> failedRetirements=new();
    internal bool IsRunning=>running;
    internal bool DevelopmentInitializing{get;set;}
    internal Func<bool>? HoldStart966{get;set;} // Sys4StartOverlap966.Early and Hold, for a start with its disclaimer
    internal bool ShowOpening966{get;set;} // a Title start shows its own pictures from the first one on, not the preparation text
    internal int HostUpdates {get;private set;}
    internal int UpdateAttempts {get;private set;}
    internal bool LastUpdateFailed {get;private set;}
    internal GameTickResult? LastTick {get;private set;}
    internal double LastUpdateMilliseconds {get;private set;}
    internal double MaximumUpdateMilliseconds {get;private set;}
    internal double LastVmMilliseconds {get;private set;}
    internal double LastFrameMilliseconds {get;private set;}
    internal Sys4CanonicalFrameHost.GatedResult? LastFrameGate {get;private set;}
    // 669W: complete native host passes run in the last Update (more than one only after timed-branch dispatch yields that presented nothing).
    internal int LastHostPasses {get;private set;}
    internal const double MaximumPassMilliseconds=12.0;
    internal bool RetirementCompleted=>retired;
    internal Exception? RetirementFailure=>retirementFailure;

    // Ownership transfers only after validation. Input capture is borrowed;
    // GameSession's explicit owner boundary retires native input/audio/device.
    internal void Attach(GameSession prepared,Sys4CanonicalUnityPresenter publication,
        Func<Sys4InputSnapshot> captureInput,Action<GameTickResult> onStopped,
        Action<Sys4CanonicalUnityView>? onUpdated=null,Action? sampleInput=null)
    {
        if(retirementStarted)throw new InvalidOperationException("Unity canonical view retirement has already started.");
        if(session!=null)throw new InvalidOperationException("Unity canonical view already owns a session.");
        if(prepared==null||!prepared.HasCanonicalSession)throw new InvalidOperationException("An active canonical GameSession is required.");
        if(publication==null)throw new ArgumentNullException(nameof(publication));
        if(captureInput==null)throw new ArgumentNullException(nameof(captureInput));
        if(onStopped==null)throw new ArgumentNullException(nameof(onStopped));
        session=prepared;presenter=publication;capture=captureInput;sampleHostInput=sampleInput;stopped=onStopped;observed=onUpdated;running=true;
        observeCost932=Array.IndexOf(Environment.GetCommandLineArgs(),Sys4CanonicalSecondLoadRequest932.Flag)>=0;
    }
    private void Update()
    {
        if(!running)return;
        if(HoldStart966!=null)
        {
            // 966: the disclaimer's wait has ended and the start is not complete, or its next pass is not due: no pass, no input; the last picture stays.
            bool held;
            try{held=HoldStart966();}
            catch(Exception failure){running=false;LastUpdateFailed=true;Stop964(failure);throw;}
            if(held)return;
        }
        var started=System.Diagnostics.Stopwatch.GetTimestamp();
        // Snapshot the borrowed diagnostic observer for this entered Update.
        // A stopped callback may release the view before finally executes.
        var observe=observed;UpdateAttempts++;LastTick=null;LastFrameGate=null;LastUpdateFailed=false;
        Exception? updateFailure=null;
        try
        {
            LastVmMilliseconds=LastFrameMilliseconds=0;
            // Sample window-local pointer/wheel each host Update, including VM
            // budget continuations. Capture consumes buffered wheel only when
            // the canonical owner admits a new input ordinal.
            sampleHostInput?.Invoke();
            var publishedBefore=presenter!.Publication.PublishedFrames;LastHostPasses=0;
            GameTickResult tick;
            while(true)
            {
                var passStarted=System.Diagnostics.Stopwatch.GetTimestamp();
                tick=session!.Tick(session.CanonicalWorkPending?default:capture!());LastTick=tick;HostUpdates++;LastHostPasses++;
                if(tick.Trace.StopLabel==Sys4Vm.NativeLoadHandoffLabel834)running=false; // verified host handover;no further old-session input
                var vmDone=System.Diagnostics.Stopwatch.GetTimestamp();
                LastVmMilliseconds+=(vmDone-passStarted)*1000.0/System.Diagnostics.Stopwatch.Frequency;
                // A budget refusal performs no VM pass and cannot re-present the old
                // pass. Otherwise use the exact GameSession frame boundary proved555.
                if(tick.Status!=GameTickStatus.FrameLimitReached&&!session.CanonicalWorkPending&&
                    tick.Trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit or Sys4VmStopReason.Completed)
                {
                    LastFrameGate=session.PresentCanonicalFrame();
                    LastFrameMilliseconds+=(System.Diagnostics.Stopwatch.GetTimestamp()-vmDone)*1000.0/System.Diagnostics.Stopwatch.Frequency;
                }
                if(tick.Status!=GameTickStatus.Advanced)break;
                // 669W: after the timed-branch manager's post-dispatch Sleep(0) native 00411A40 starts its next complete host pass at once (no
                // vsync, no wait); only a Present blocks on the refresh. Run the next complete pass (VM pass + frame procedure) in this Update while
                // nothing was presented, so 2 ms timed-branch records are evaluated at native cadence instead of one per Unity frame. A pass that
                // presents (0x20C or the gate) ends the Update: the next pass starts after this frame is shown, as a native Present would block.
                // MaximumPassMilliseconds only bounds host scheduling when the host is already behind; the remaining passes run next Update.
                if(!session.CanonicalTimedBranchDispatchYield||presenter.Publication.PublishedFrames!=publishedBefore||
                    (System.Diagnostics.Stopwatch.GetTimestamp()-started)*1000.0/System.Diagnostics.Stopwatch.Frequency>=MaximumPassMilliseconds)break;
            }
            // Opcode 001 ends the engine (Doc/TitleOpcodeAudit.md): the window closes, which is no error.
            if(tick.Trace.StopReason==Sys4VmStopReason.EngineTermination){running=false;Application.Quit();}
            else if(tick.Status!=GameTickStatus.Advanced){running=false;stopped!(tick);}
        }
        catch(Exception failure){updateFailure=failure;running=false;LastUpdateFailed=true;Stop964(failure);throw;}
        finally
        {
            LastUpdateMilliseconds=(System.Diagnostics.Stopwatch.GetTimestamp()-started)*1000.0/System.Diagnostics.Stopwatch.Frequency;
            MaximumUpdateMilliseconds=Math.Max(MaximumUpdateMilliseconds,LastUpdateMilliseconds);
            // Metadata only after complete timing; callers must not treat this
            // as ownership of resources or native timing/pixel acceptance.
            long observerStarted932=observeCost932?System.Diagnostics.Stopwatch.GetTimestamp():0;
            try{observe?.Invoke(this);}
            catch(Exception diagnosticFailure)
            {
                running=false;LastUpdateFailed=true;Stop964(updateFailure??diagnosticFailure);
                if(updateFailure!=null)throw new AggregateException("Canonical Update and diagnostic observer both failed.",updateFailure,diagnosticFailure);
                throw;
            }
            finally
            {
                if(observeCost932)
                {
                    double ms=(System.Diagnostics.Stopwatch.GetTimestamp()-observerStarted932)*1000.0/System.Diagnostics.Stopwatch.Frequency;
                    if(ms>16.67&&LastTick.HasValue)
                        Debug.Log("CANONICAL_OBSERVER932 milliseconds="+ms.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+
                            " source="+LastTick.Value.Trace.ActiveScriptName+" byte="+LastTick.Value.Trace.StopByteOffset+
                            " postFrameObserver=True diagnostic=True guarded=True");
                }
            }
        }
    }
    // The session ends here for good and the player is told. The caller rethrows:
    // Unity logs the whole exception, once. A broken notice must not replace it.
    private void Stop964(Exception cause)
    {
        if(stopped964)return;stopped964=true;
        try{Sys4SessionStopView964.Show(Sys4SessionStop964.Latch(session?.ActiveVm,cause));}
        catch(Exception notice){Debug.LogWarning("CANONICAL_STOP964 notice failed: "+notice.GetType().Name);}
    }
    private void OnGUI()
    {
        if(session==null)return;
        var prior=GUI.color;
        try
        {
            GUI.color=Color.white;
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.blackTexture,ScaleMode.StretchToFill,false);
            if(DevelopmentInitializing&&!ShowOpening966){GUI.Label(new Rect(20,20,500,40),"Preparing FIELD development session…");return;}
            var frame=presenter!.CurrentFrame;if(frame==null)return;
            var scale=Mathf.Min((float)Screen.width/frame.width,(float)Screen.height/frame.height);
            var width=frame.width*scale;var height=frame.height*scale;
            GUI.DrawTexture(new Rect((Screen.width-width)*0.5f,(Screen.height-height)*0.5f,width,height),frame,ScaleMode.StretchToFill,false);
        }
        finally{GUI.color=prior;}
    }
    internal void Release()
    {
        running=false;if(session==null)return;
        if(retirementStarted)
        {
            if(retirementFailure!=null)throw new InvalidOperationException("Unity canonical view retirement previously failed; ownership remains retained.",retirementFailure);
            if(!retired)throw new InvalidOperationException("Unity canonical view retirement is still in progress.");
            return;
        }
        retirementStarted=true;
        try
        {
            session.EndCanonicalSession(); // a failed owner remains attached/rooted.
            presenter!.Dispose();session=null;presenter=null;capture=null;sampleHostInput=null;stopped=null;observed=null;retired=true;
        }
        catch(Exception failure)
        {
            retirementFailure=failure;failedRetirements.Add(this);throw;
        }
    }
    private void OnDestroy()
    {
        if(retirementFailure!=null)return; // already retained; never retry teardown.
        try{Release();}
        catch(Exception e)
        {
            // Keep failed ownership reachable rather than abandon live native
            // callbacks/resources after Unity destroys this component.
            failedRetirements.Add(this);Debug.LogException(e);
        }
    }
}
}
#endif
