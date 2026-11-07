#nullable enable
using System;
using System.Threading;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    // Native46F690 constructs VM+49F24 independently of ADV layout creation.
    internal Sys4NativeReadTextDb NativeReadText764 {get;}=new Sys4NativeReadTextDb();
    private bool nativeReadTextBindingAttempted764;
    internal bool NativeSavedReadTextBound764 {get;private set;}
    internal Sys4NativeReadTextDb.Snapshot764 CaptureNativeLoadReadText764(Sys4Script source,Sys4Instruction instruction,int maximumLogicalBytes)
    {
        CaptureNativeLoadCaller737(source,instruction);
        return NativeReadText764.Capture764(maximumLogicalBytes);
    }
    internal void RequireNativeLoadReadTextUnchanged764(Sys4Script source,Sys4Instruction instruction,Sys4NativeReadTextDb.Snapshot764 snapshot)
    {
        CaptureNativeLoadCaller737(source,instruction);
        if(snapshot==null||!snapshot.Matches(NativeReadText764))
            throw new InvalidOperationException("Private load changed the observed caller read-text state.");
    }
    internal void BindNativeSavedReadText764(Sys4NativeReadTextDb.Snapshot764 snapshot)
    {
        if(snapshot==null)throw new ArgumentNullException(nameof(snapshot));
        if(!nativeSaveCandidateIncomplete712||!ReferenceEquals(Thread.CurrentThread,integerCaptureThread)||
            !NativeSavedCallbackStaged717||NativeInitializationInstructions718!=0||NativeSavedSeReloadAttempted729||
            nativeReadTextBindingAttempted764||nativeAdvLayouts!=null)
            throw new InvalidOperationException("Read-text restoration requires its fresh blocked callback candidate before layouts.");
        RunNativeSaveInitialization718(0);
        using var execution=EnterIntegerCaptureExecution();nativeReadTextBindingAttempted764=true;
        snapshot.CopyToFresh(NativeReadText764);NativeSavedReadTextBound764=true;
    }
}
}
