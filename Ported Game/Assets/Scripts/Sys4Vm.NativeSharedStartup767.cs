#nullable enable
using System;
using System.Threading;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool nativeSharedStartupAttempted767;
    internal bool NativeSharedStartupBound767 {get;private set;}
    // An immutable preparation input from this same canonical owner. No shared
    // dictionary/iterator escapes and no numbered global or map is modified.
    internal string[] CaptureNativeSharedText768(int maximumLogicalBytes)
    {
        if(maximumLogicalBytes<0)throw new ArgumentOutOfRangeException(nameof(maximumLogicalBytes));
        using var lease=EnterOwnerCapture();return ReadNativeSharedText965(maximumLogicalBytes);
    }
    // The same copy for a host hook between two instructions of this VM, on its thread: no instruction is writing the strings then.
    internal string[] ReadNativeSharedText965(int maximumLogicalBytes)
    {
        if(!ReferenceEquals(Thread.CurrentThread,integerCaptureThread))throw new InvalidOperationException("Shared text capture requires the construction thread.");
        RequireNativeSharedStartupUsable767();
        long bytes=0;
        foreach(var value in _currentDataStrings.Values)
        {
            if(value==null)throw new InvalidOperationException("Canonical shared string is invalid.");
            bytes+=(long)value.Length*sizeof(char);
            if(bytes>maximumLogicalBytes)throw new InvalidOperationException("Shared text planning exceeds caller budget.");
        }
        var result=new string[_currentDataStrings.Count];int at=0;
        foreach(var value in _currentDataStrings.Values)result[at++]=value;
        return result;
    }
    private void RequireNativeSharedStartupUsable767()
    {
        if(nativeSharedStartupAttempted767&&!NativeSharedStartupBound767)
            throw new InvalidOperationException("Failed shared startup cannot execute or replace its root.");
    }

    // Before any root is installed/executed, on the construction thread, with
    // the same empty dictionaries later used by1A2/1A3/1A9/1AA. No numbered
    // global mutation. Failure after binding begins is terminal for this VM.
    internal void BindNativeSharedStartup767(Sys4NativeSharedStartup767 prepared)
    {
        if(prepared==null)throw new ArgumentNullException(nameof(prepared));
        if(!ReferenceEquals(Thread.CurrentThread,integerCaptureThread)||_activeScript!=null||
            nativeSaveCandidateIncomplete712||nativeSharedStartupAttempted767||
            _currentDataIntegers.Count!=0||_currentDataStrings.Count!=0)
            throw new InvalidOperationException("Shared startup requires its fresh canonical VM.");
        using var lease=EnterOwnerCapture();
        nativeSharedStartupAttempted767=true;
        prepared.CopyToFresh(_currentDataIntegers,_currentDataStrings);
        if(!prepared.Matches(_currentDataIntegers,_currentDataStrings))
            throw new InvalidOperationException("Shared startup verification failed.");
        NativeSharedStartupBound767=true;
    }
}
}
