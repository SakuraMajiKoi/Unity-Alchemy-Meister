#nullable enable
using System;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    internal const string NativeLoadHandoffLabel834="verified-native-load-handoff834";
    private Sys4CanonicalRestoreOutcome834? nativeLoadHandoff834;
    internal bool NativeLoadHandoffPending834=>nativeLoadHandoff834!=null;
    internal bool OwnsNativeLoadHandoff834(Sys4CanonicalRestoreOutcome834 outcome)=>ReferenceEquals(nativeLoadHandoff834,outcome);
    // The existing pre-1A1 execution/source/thread boundary is mandatory.
    // Default dispatch is unchanged;only an explicit verified private candidate
    // may pause this caller before its unimplemented load effects.
    internal void RequestNativeLoadHandoff834(Sys4NativeLoadBoundary737 boundary,Sys4CanonicalRestoreOutcome834 outcome)
    {
        if(boundary==null||outcome==null)throw new ArgumentNullException();
        boundary.RequireCaller834(this);outcome.RequireReady();
        if(nativeLoadHandoff834!=null||!ReferenceEquals(boundary.Preparation,outcome.Client.Preparation834))
            throw new InvalidOperationException("Duplicate or foreign native load handover.");
        nativeLoadHandoff834=outcome;
    }
    private Sys4VmTrace? PollNativeLoadHandoff834(int executed)
    {
        if(nativeLoadHandoff834==null)return null;
        return Trace(_activeScript!,executed,Sys4VmStopReason.Waiting,0x1a1,_instructionPointer,NativeLoadHandoffLabel834);
    }
}
}
