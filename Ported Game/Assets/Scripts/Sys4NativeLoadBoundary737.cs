#nullable enable
using System;
using Kamidori.Scripting;
using Kamidori.Vfs;

namespace Kamidori.Runtime
{
// Private preparation associated with a concrete, still blocked load caller.
// The observation is NOT a native preservation certificate. Diagnostic750 may
// bind observed audio separately; B7 remains refused pending native contracts.
internal sealed class Sys4NativeLoadBoundary737
{
    internal Sys4NativeLoadPreparation733 Preparation {get;}
    internal Sys4NativeBgmFadeManager.Snapshot730 CallerAudio {get;}
    private readonly Sys4Vm caller;
    private readonly Sys4Script source;
    private readonly Sys4Instruction instruction;
    private readonly uint rng,flags;
    private readonly int inputSlot;
    private readonly long frames;
    private readonly int voice14908;
    internal Sys4NativeRestoreCaller788 Runtime788{get;}
    private readonly Sys4NativeDeviceInput? callerDevice788;
    private readonly Sys4PreparedConfiguredViewHost? callerView788;
    private readonly Sys4NativeSharedSnapshot762 shared;
    private readonly Sys4NativeReadTextDb.Snapshot764 readText;
    private readonly Sys4NativeSoundPreferenceSnapshot923 preferences923;
    private readonly Sys4NativeCatalogUse952? catalog952; //Independent copy of the caller's set at the load.
    private Sys4NativeLoadBoundary737(Sys4Vm vm,Sys4Script script,Sys4Instruction at,
        Sys4NativeBgmFadeManager.Snapshot730 snapshot,Sys4NativeLoadPreparation733 preparation,
        uint random,uint hostFlags,int slot,long frameCount,Sys4NativeSharedSnapshot762 sharedSnapshot,Sys4NativeReadTextDb.Snapshot764 readTextSnapshot,int observedVoice14908,
        Sys4NativeRestoreCaller788 runtime,Sys4NativeDeviceInput? device,Sys4PreparedConfiguredViewHost? view,Sys4NativeSoundPreferenceSnapshot923 preferences)
    {
        caller=vm;source=script;instruction=at;CallerAudio=snapshot;Preparation=preparation;
        rng=random;flags=hostFlags;inputSlot=slot;frames=frameCount;
        shared=sharedSnapshot;
        readText=readTextSnapshot;
        preferences923=preferences;
        voice14908=observedVoice14908;
        Runtime788=runtime;callerDevice788=device;callerView788=view;
        catalog952=vm.NativeCatalogUse952?.Copy();
    }
    internal static Sys4NativeLoadBoundary737 Prepare(Sys4Vm caller,Sys4Script source,Sys4Instruction at,
        IReadOnlyVfs vfs,ReadOnlySpan<byte> dat,ReadOnlySpan<byte> ini,int maximumBytes,int maximumSourceBytes,
        Sys4NativeDeviceInput? device788=null,Sys4PreparedConfiguredViewHost? view788=null,int admittedSlot837=Sys4CanonicalLoadCaller736.SafeTownSlot,
        Sys4CanonicalLoadAdmission946? admission946=null)
    {
        if(caller==null||source==null||at==null)throw new ArgumentNullException();
        var observed=caller.CaptureNativeLoadCaller737(source,at);
        // Freeze the whole existing observation scope before any VFS/preparation
        // callback. Capturing these after Prepare would hide an intervening write.
        uint random=caller.RandomState,hostFlags=caller.NativeHostFlagsA5198;
        int input=caller.NativeInputSlot;long frameCount=caller.FrameCount;
        int voice14908=caller.VoiceTextPlaybackState.NativeField14908;
        var runtime=caller.CaptureNativeRestoreCaller788(source,at,device788,view788,maximumBytes);
        var shared=caller.CaptureNativeLoadShared762(source,at,maximumBytes);
        var readText=caller.CaptureNativeLoadReadText764(source,at,maximumBytes);
        var preferences=caller.AudioState.CaptureNativeSoundPreferences923(maximumBytes);
        // Without an inspected admission only the hash-pinned fixtures qualify.
        if(!(admission946==null?Sys4CanonicalLoadCaller736.PinnedSlot(admittedSlot837):Sys4CanonicalLoadCaller736.AdmittedSlot837(admittedSlot837))||!Sys4CanonicalLoadCaller736.LoadContext(caller,admittedSlot837)||
            !caller.TryGetLocalInteger(0x13b,out int slot)||slot!=admittedSlot837)
            throw new InvalidOperationException("Private diagnostic requires its admitted Title Load slot.");
        admission946?.RequireInput(admittedSlot837,dat,ini);
        Sys4GdiFontFacts953.CheckAhead972(); // 972: beside the preparation of the save; the client's first scope takes it
        int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
        var prepared=Sys4NativeLoadPreparation733.Prepare(vfs,dat,ini,Arity,maximumBytes,maximumSourceBytes,preferences,admission946==null?null:admission946.RequireFrames);
        if(admission946!=null&&Sys4CanonicalLoadAdmission946.CheckSources(prepared)!=admission946.Mode)
            throw new InvalidOperationException("Slot946 prepared mode differs from its inspection.");
        prepared.Candidate.BindNativeSavedShared762(shared);
        prepared.Candidate.BindNativeSavedReadText764(readText);
        prepared.Candidate.BindNativeSavedProfile952(caller,prepared);
        var boundary=new Sys4NativeLoadBoundary737(caller,source,at,observed,prepared,random,hostFlags,input,frameCount,shared,readText,voice14908,runtime,device788,view788,preferences);
        boundary.RequireCallerUnchanged(); // Refuse before publishing a changed observation.
        return boundary;
    }
    // Scope: these captured managed fields only, not a full active-session hash.
    internal void BindPrivateRestoreMusic784(Sys4CanonicalSoundHost sound)
    {
        RequireCallerUnchanged();
        Preparation.Candidate.BindNativeRestoreMusic784(CallerAudio,sound);
        RequireCallerUnchanged();
    }
    internal void BindPrivateRestoreVoiceReset785()
    {
        RequireCallerUnchanged();
        Preparation.Candidate.BindNativeRestoreVoiceReset785(voice14908);
        RequireCallerUnchanged();
    }
    internal void RequireCallerUnchanged()
    {
        var now=caller.CaptureNativeLoadCaller737(source,instruction);
        if(caller.VoiceTextPlaybackState.NativeField14908!=voice14908||caller.RandomState!=rng||caller.NativeHostFlagsA5198!=flags||caller.NativeInputSlot!=inputSlot||caller.FrameCount!=frames||
            !Equal(CallerAudio,now))throw new InvalidOperationException("Private load changed the observed caller state.");
        caller.RequireNativeLoadSharedUnchanged762(source,instruction,shared);
        caller.RequireNativeLoadReadTextUnchanged764(source,instruction,readText);
        caller.AudioState.RequireNativeSoundPreferencesUnchanged923(preferences923);
        if(catalog952!=null&&!catalog952.Matches(caller.NativeCatalogUse952!))throw new InvalidOperationException("Private load changed the observed caller catalog flags.");
        caller.RequireNativeRestoreCallerUnchanged788(Runtime788,source,instruction,callerDevice788,callerView788);
    }
    internal void RequireCaller834(Sys4Vm owner)
    {if(!ReferenceEquals(owner,caller))throw new InvalidOperationException("Foreign load caller cannot request handover.");RequireCallerUnchanged();}
    internal static bool Equal(Sys4NativeBgmFadeManager.Snapshot730 a,Sys4NativeBgmFadeManager.Snapshot730 b)
    {
        var x=a.Fade;var y=b.Fade;var t=a.Timer;var u=b.Timer;
        return ReferenceEquals(x.SourceBackend,y.SourceBackend)&&a.ControlFlags==b.ControlFlags&&
            x.SourceFactor==y.SourceFactor&&x.TargetFactor==y.TargetFactor&&x.Progress==y.Progress&&x.Step==y.Step&&
            x.DesiredTrack==y.DesiredTrack&&x.LoopMode==y.LoopMode&&x.Control410==y.Control410&&x.LastAppliedPhysicalVolume==y.LastAppliedPhysicalVolume&&
            t.Origin==u.Origin&&t.Duration==u.Duration&&t.NextTick==u.NextTick&&t.Elapsed==u.Elapsed&&t.Lateness==u.Lateness&&t.Disabled==u.Disabled;
    }
}
}
