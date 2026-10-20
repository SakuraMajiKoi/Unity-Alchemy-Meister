#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kamidori.Runtime
{
// Explicit frontend handoff, not default activation or a replacement bootstrap.
// The caller supplies the shared bootstrap and proven window/input capabilities.
// Failed preparation/retirement latches authority; never fall back to another VM.
[DisallowMultipleComponent]
internal sealed class Sys4CanonicalUnityActivation : MonoBehaviour, IDisposable
{
    internal sealed class Prepared
    {
        internal readonly GameSession Game;
        internal readonly Sys4CanonicalUnityPresenter Presenter;
        internal readonly IDisposable Client;
        internal readonly Func<Kamidori.Scripting.Sys4InputSnapshot> Capture;
        internal readonly Action ReleaseBorrowed;
        internal readonly Action<GameTickResult> Stopped;
        internal readonly Action<Sys4CanonicalUnityView>? Updated;
        internal readonly Action? SampleInput;
        internal Prepared(GameSession game,Sys4CanonicalUnityPresenter presenter,IDisposable client,
            Func<Kamidori.Scripting.Sys4InputSnapshot> capture,Action releaseBorrowed,Action<GameTickResult> stopped,
            Action<Sys4CanonicalUnityView>? updated=null,Action? sampleInput=null)
        {
            Game=game??throw new ArgumentNullException(nameof(game));
            Presenter=presenter??throw new ArgumentNullException(nameof(presenter));
            Client=client??throw new ArgumentNullException(nameof(client));
            Capture=capture??throw new ArgumentNullException(nameof(capture));
            ReleaseBorrowed=releaseBorrowed??throw new ArgumentNullException(nameof(releaseBorrowed));
            Stopped=stopped??throw new ArgumentNullException(nameof(stopped));
            Updated=updated;SampleInput=sampleInput;
            if(!game.HasCanonicalSession)throw new InvalidOperationException("Prepared canonical ownership is required.");
        }
    }
    private static readonly List<Sys4CanonicalUnityActivation> retainedFailures=new();
    private Prepared? prepared;
    private Sys4CanonicalUnityView? view;
    private Action? resumeLegacy;
    private bool initialized,retired;
    internal bool HoldsFrontendAuthority {get;private set;}
    internal Exception? Failure {get;private set;}
    internal Sys4CanonicalUnityView? View=>view;
    internal GameSession? Game=>prepared?.Game;

    // One-shot even after successful retirement. A new activation needs a fresh
    // object/session/input epoch. Factory owns partial setup on throw, including
    // retaining borrowed dependencies for BootstrapClient.IncompleteRetirement.
    internal void Initialize(Action suspendLegacy,Func<Prepared> prepare,Action resume)
    {
        if(initialized)throw new InvalidOperationException("Canonical activation is one-shot.");
        if(suspendLegacy==null||prepare==null||resume==null)throw new ArgumentNullException("Explicit authority and preparation callbacks are required.");
        if(GetComponent<Sys4CanonicalUnityView>()!=null)throw new InvalidOperationException("A canonical view already owns this object.");
        initialized=true;resumeLegacy=resume;HoldsFrontendAuthority=true;
        try
        {
            suspendLegacy(); // before assets, native construction or input ownership
            prepared=prepare()??throw new InvalidOperationException("Canonical preparation returned no owners.");
            view=gameObject.AddComponent<Sys4CanonicalUnityView>();view.enabled=false;
            view.Attach(prepared.Game,prepared.Presenter,prepared.Capture,prepared.Stopped,prepared.Updated,prepared.SampleInput);
            view.enabled=true;
        }
        catch(Exception failure){Latch(failure);throw;}
    }
    private void Latch(Exception failure)
    {
        Failure=failure;if(view!=null)view.enabled=false;
        // Retain even if Unity destroys the component. No automatic teardown
        // retry, borrowed dependency release or legacy fallback on failure.
        retainedFailures.Add(this);
    }
    public void Dispose()
    {
        if(!initialized||retired)return;
        if(Failure!=null)throw new InvalidOperationException("Canonical activation previously failed; ownership remains retained.",Failure);
        try
        {
            if(view!=null){view.enabled=false;view.Release();}
            else if(prepared!=null){prepared.Game.EndCanonicalSession();prepared.Presenter.Dispose();}
            prepared?.Client.Dispose(); // shared client remains the sole native retirement owner
            prepared?.ReleaseBorrowed(); // only after graph/Sound/presenter have retired
            resumeLegacy!();
            retired=true;HoldsFrontendAuthority=false;prepared=null;resumeLegacy=null;
        }
        catch(Exception failure){Latch(failure);throw;}
    }
    private void OnDestroy()
    {
        // A prior failed attempt is already retained; do not retry it on destroy.
        if(Failure!=null)return;
        try{Dispose();}catch(Exception failure){Debug.LogException(failure);}
    }
}
}
#endif
