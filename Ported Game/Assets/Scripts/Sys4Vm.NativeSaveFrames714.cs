#nullable enable
using System;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    internal int? NativeSavedValueSlot714 {get;private set;}
    // Value aliases only, inside an already-blocked fresh candidate. No source,
    // script PC, native context/return scheduler, input host or session is
    // activated. Pointer meanings remain unresolved, never cell0.715 admits
    // only the verified fresh empty string values, not raw record padding.
    internal void StageNativeSaveValueAliases714(Sys4NativeLoadSequence713.Activation activation)
    {
        if(!nativeSaveCandidateIncomplete712||PendingNativeLoad713==null||
            !PendingNativeLoad713.IsCurrentActivation(activation))
            throw new InvalidOperationException("Native saved value aliases require this blocked candidate's current activation.");
        var local=activation.Frame.LocalBanks714??
            throw new InvalidOperationException("Native saved frame lacks the prepared local-bank subset.");
        _localIntegers=activation.Frame.Owner.LocalIntegers;
        _returnStack=activation.Frame.Owner.Returns;
        _localFloats=local.Floats;_localIntegerPointers=local.IntegerPointers;
        _localStrings=local.Strings;_localStringPointers=local.StringPointers;
        EntryControlState=local.Entry;
        // Entry progress0 is native fresh40E6B0, and this aliases the logical
        // selected slot only. No callbacks or input-host pass can run.
        _nativeInputSlot=activation.Slot;NativeSavedValueSlot714=activation.Slot;
    }
}
}
