#nullable enable
using System;
using System.Threading;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool nativeSharedBindingAttempted762;
    internal bool NativeSavedSharedBound762 {get;private set;}
    internal int NativeSharedIntegerCount762=>_currentDataIntegers.Count;
    internal int NativeSharedStringCount762=>_currentDataStrings.Count;
    internal bool TryReadNativeSharedInteger762(uint index,out int value)=>_currentDataIntegers.TryGetValue(index,out value);
    internal bool TryReadNativeSharedString762(uint index,out string value)=>_currentDataStrings.TryGetValue(index,out value!);
    // Read-only complete-map observation; does not capture, install or mutate.
    internal bool MatchesNativeSharedSnapshot932(Sys4NativeSharedSnapshot762 snapshot)=>
        snapshot!=null&&snapshot.Matches(_currentDataIntegers,_currentDataStrings);

    internal Sys4NativeSharedSnapshot762 CaptureNativeLoadShared762(Sys4Script source,Sys4Instruction instruction,int maximumBytes)
    {
        CaptureNativeLoadCaller737(source,instruction); // Existing execution/thread/source/1A1 identity gate; no clock/backend call.
        return Sys4NativeSharedSnapshot762.Capture(_currentDataIntegers,_currentDataStrings,maximumBytes);
    }

    internal void RequireNativeLoadSharedUnchanged762(Sys4Script source,Sys4Instruction instruction,Sys4NativeSharedSnapshot762 snapshot)
    {
        CaptureNativeLoadCaller737(source,instruction);
        if(snapshot==null||!snapshot.Matches(_currentDataIntegers,_currentDataStrings))
            throw new InvalidOperationException("Private load changed the observed caller shared maps.");
    }

    // One-shot initialization of the same canonical maps used by 1A2/1A3 and
    // 1A9/1AA. Does not apply values to numbered globals. A partial allocation
    // failure is terminal for this private candidate; it grants no retry/adoption.
    internal void BindNativeSavedShared762(Sys4NativeSharedSnapshot762 snapshot)
    {
        if(snapshot==null)throw new ArgumentNullException(nameof(snapshot));
        if(!nativeSaveCandidateIncomplete712||!ReferenceEquals(Thread.CurrentThread,integerCaptureThread)||
            !NativeSavedCallbackStaged717||NativeInitializationInstructions718!=0||NativeSavedSeReloadAttempted729||
            nativeSharedBindingAttempted762||_currentDataIntegers.Count!=0||_currentDataStrings.Count!=0)
            throw new InvalidOperationException("Shared restoration requires its fresh blocked callback candidate.");
        RunNativeSaveInitialization718(0);
        using var execution=EnterIntegerCaptureExecution();
        nativeSharedBindingAttempted762=true;
        snapshot.CopyToFresh(_currentDataIntegers,_currentDataStrings);
        NativeSavedSharedBound762=true;
    }
}
}
