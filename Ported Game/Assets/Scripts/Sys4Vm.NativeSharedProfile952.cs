#nullable enable
using System;
using System.Threading;
using Kamidori.Runtime;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool nativeSharedProfileAttempted952,nativeSavedProfile952;
    // Null in a session that was not started with a shared profile; such a
    // session can run, but its shared files are refused by name when saving.
    internal Sys4NativeCatalogUse952? NativeCatalogUse952{get;private set;}
    // The files behind the live shared state: at start, then after each own save.
    internal Sys4NativeSharedOrigin952? NativeSharedOrigin952{get;private set;}

    // Before the root script, on the construction thread. Order of 40CBB0:
    // shared maps, catalog flags, read text. Failure is terminal for this VM.
    internal void BindNativeSharedProfile952(Sys4NativeSharedProfile952 profile)
    {
        if(profile==null)throw new ArgumentNullException(nameof(profile));
        if(nativeSharedProfileAttempted952||nativeSharedStartupAttempted767||_activeScript!=null||nativeSaveCandidateIncomplete712||
            !ReferenceEquals(Thread.CurrentThread,integerCaptureThread)||_currentDataIntegers.Count!=0||_currentDataStrings.Count!=0)
            throw new InvalidOperationException("A shared start profile requires its fresh canonical VM.");
        profile.Claim();nativeSharedProfileAttempted952=true;
        if(profile.Maps!=null)BindNativeSharedStartup767(profile.Maps);
        using var lease=EnterOwnerCapture();
        profile.CopyRunningMapsToFresh(_currentDataIntegers,_currentDataStrings);profile.CopyReadTextToFresh(NativeReadText764);NativeCatalogUse952=profile.Catalog;NativeSharedOrigin952=profile.Origin;
    }
    // For the session that replaces this one after opcode 009. Null: no profile.
    internal Sys4NativeSharedProfile952? CaptureNativeSharedRestart952(int maximumBytes)
    {
        RequireRunning964();using var lease=EnterOwnerCapture();if(NativeCatalogUse952==null||NativeSharedOrigin952==null)return null;
        var next=Sys4NativeSharedProfile952.FromRunning(Sys4NativeSharedSnapshot762.Capture(_currentDataIntegers,_currentDataStrings,maximumBytes),
            NativeCatalogUse952.Copy(),NativeReadText764.Capture764(maximumBytes),NativeSharedOrigin952);
        next.SoundIdentities974=SaveSoundIdentities974();return next;
    }
    // The database, its key and the file origin belong to the process, not to
    // the slot: a loaded candidate continues with an independent copy. The load
    // itself (40FAA0) opens CALLBACK_LOAD, the script of every saved frame and
    // each saved image marked for reload; the sounds are marked where they load.
    internal void BindNativeSavedProfile952(Sys4Vm caller,Sys4NativeLoadPreparation733 preparation)
    {
        if(caller==null||preparation==null||ReferenceEquals(caller,this)||!ReferenceEquals(preparation.Candidate,this))throw new InvalidOperationException("Foreign shared profile candidate.");
        if(nativeSharedProfileAttempted952||!nativeSaveCandidateIncomplete712||!NativeSavedCallbackStaged717||NativeInitializationInstructions718!=0||NativeSavedSeReloadAttempted729)
            throw new InvalidOperationException("Shared profile restoration requires its fresh blocked callback candidate.");
        nativeSharedProfileAttempted952=true;if(caller.NativeCatalogUse952==null)return;
        nativeSavedProfile952=true;NativeCatalogUse952=caller.NativeCatalogUse952.Copy();NativeSharedOrigin952=caller.NativeSharedOrigin952;
        foreach(var source in preparation.Sources)MarkNativeResourceOpen952(unchecked((int)source.Id));
        foreach(var row in preparation.SavedResources764.SecondaryRecords)if(row.Reload)MarkNativeResourceOpen952(row.Id);
    }
    // 44EAB0. Called where the authored command opens the resource, never while
    // the port prepares or decodes it in advance.
    private void MarkNativeResourceOpen952(int id)=>NativeCatalogUse952?.Mark(id);
    internal void AttachNativeSoundOpens952(Sys4NativeSeManager? se,ISys4NativeBgmFadeBackend? music)
    {
        if(se!=null)se.Opened952=MarkNativeResourceOpen952;
        if(music is Sys4NativeMusicBackends set)music=set.Pcm952;
        if(music is Sys4NativePcmBgmBackend pcm)pcm.Opened952=MarkNativeResourceOpen952;
        VoiceTextPlaybackState.Opened952=MarkNativeResourceOpen952;
    }
    // On the game thread, with the outcome Saved of a request that this live
    // state produced. Later saves of this process then replace exactly that file.
    internal void AcceptNativeSharedSave952(string sharedSha256,string readTextSha256)
    {
        using var lease=EnterOwnerCapture();
        if(NativeSharedOrigin952==null)throw new InvalidOperationException("No shared profile is bound.");
        NativeSharedOrigin952=Sys4NativeSharedOrigin952.AfterSave(sharedSha256,readTextSha256);
    }
}
}
