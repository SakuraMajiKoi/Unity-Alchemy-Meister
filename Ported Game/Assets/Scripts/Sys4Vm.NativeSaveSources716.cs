#nullable enable
using System;
using System.IO;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    // Diagnostic access to the actual staged context, not a second source/PC
    // projection. The readonly incomplete-candidate guard remains mandatory.
    internal Sys4ResolvedScript? NativeSavedSource716(int slot)=>
        nativeSaveCandidateIncomplete712&&_nativeContexts.TryGetValue(slot,out var context)
            ?context.Resolved:null;
    internal int NativeSavedInstructionByte716=>_instructionPointer;
    internal int? NativeSavedCodeWord716(int slot)=>
        nativeSaveCandidateIncomplete712&&_nativeContexts.TryGetValue(slot,out var context)
            ?context.SavedCodeWord58010716:null;
    internal (int Parent,int ReturnCount,int FirstHistory,int LastHistory)? NativeSavedContextFields716(int slot)=>
        nativeSaveCandidateIncomplete712&&_nativeContexts.TryGetValue(slot,out var context)
            ?(context.NativeLoadParent57FEC,context.NativeRestoreFlag59524,context.NativeFirstHistory71F30,context.NativeLastHistory71FD0):null;

    internal Sys4ResolvedScript StageNativeSaveSourceAliases716(
        Sys4NativeLoadSequence713.Activation activation,IReadOnlyVfsResourceCatalog catalog,ReadOnlySpan<byte> source)
    {
        // Caller must admit content before resolving bytes. This method performs
        // no VFS lookup. It accepts only this sequence's current source-bound
        // activation; parsing, identity and allocation all precede mutation.
        if(!nativeSaveCandidateIncomplete712||PendingNativeLoad713==null||
            !PendingNativeLoad713.IsCurrentActivation(activation)||
            (uint)activation.Slot>=Sys4NativeInputCallbacks.ContextCount||
            activation.Frame.LocalBanks714==null||_externalFrames.Count!=0||
            _nativeContexts.ContainsKey(activation.Slot))
            throw new InvalidOperationException("Native saved source requires an unstaged current blocked activation.");
        var context=PrepareNativeSavedContext717(activation,catalog,source);
        PublishNativeSavedContext717(activation,context);
        return context.Resolved;
    }

    //Pure preparation also supports a sequence-owned preview. Only the checked
    //staging entry points may commit the sequence and publish these aliases.
    private Sys4NativeContext PrepareNativeSavedContext717(
        Sys4NativeLoadSequence713.Activation activation,IReadOnlyVfsResourceCatalog catalog,ReadOnlySpan<byte> source)
    {
        if(catalog==null)throw new ArgumentNullException(nameof(catalog));
        //Trusted host catalogue metadata only: no caller-provided name, asset
        //resolution or override lookup. Full source/catalog admission is still
        //a prerequisite of future session adoption, not established here.
        string logicalId=catalog.GetNumericLogicalId(unchecked((int)activation.Frame.Owner.ScriptId));
        if(string.IsNullOrWhiteSpace(logicalId)||logicalId.EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Native saved source catalogue identity is unavailable or quarantined.");
        byte[] snapshot=source.ToArray();
        activation.Frame.Boundaries.RequireSource(snapshot);
        var script=Sys4ScriptParser.Parse(snapshot);
        if(!script.TryGetInstruction(activation.EntryByte,out _))
            throw new InvalidDataException("Native saved source has no canonical entry instruction.");
        var resolved=new Sys4ResolvedScript(unchecked((int)activation.Frame.Owner.ScriptId),logicalId,script);
        var local=activation.Frame.LocalBanks714??throw new InvalidOperationException("Native saved source lacks local banks.");
        var context=new Sys4NativeContext(resolved)
        {
            //Not a consumed preload occurrence. Ordinary activation/lifecycle
            //integration remains unadmitted; the candidate cannot execute.
            NativeLoadParent57FEC=activation.Parent,
            //40F454 restores saved return count to59524; this historical member
            //name does not imply a Boolean. Fresh40E6B0 histories stay -1.
            NativeRestoreFlag59524=activation.Frame.Owner.Returns.Count,
            NativeFirstHistory71F30=-1,NativeLastHistory71FD0=-1,
            ReturnStack=activation.Frame.Owner.Returns,LocalIntegers=activation.Frame.Owner.LocalIntegers,
            LocalFloats=local.Floats,LocalIntegerPointers=local.IntegerPointers,
            LocalStrings=local.Strings,LocalStringPointers=local.StringPointers,
            EntryControlState=local.Entry,
            SavedCodeWord58010716=activation.Frame.CodeWord.HasValue?checked((int)activation.Frame.CodeWord.Value):-1
        };
        return context;
    }

    private void PublishNativeSavedContext717(Sys4NativeLoadSequence713.Activation activation,Sys4NativeContext context)
    {
        //40F3F7/40F439 restore raw footer WORD addresses, independently. They
        //are not entry-control First/Second targets and not saved byte PCs.
        int block=activation.Frame.BlockWord.HasValue?checked((int)activation.Frame.BlockWord.Value):-1;
        _nativeInputCallbacks?.DisposeContext(activation.Slot); //40E6B0->40E380 entering source bank only.
        _nativeContexts[activation.Slot]=context;
        StageNativeSaveValueAliases714(activation);
        nativeContextBlockWord5800C[activation.Slot]=block;
        _activeScript=context.Resolved.Script;_instructionsByOffset=context.Instructions;
        _activeScriptId=context.Resolved.NumericId;_activeScriptName=context.Resolved.LogicalId;
        _activeNativeContextId=activation.Slot;_instructionPointer=activation.EntryByte;
        context.SavedResumeByte717=activation.EntryByte;
        nativeSavedActivation717=activation;
        _completed=false;
        //No StepFrame, callback execution, marker redirect, input-host pass,
        //manager/resource initialization or active-session adoption is admitted.
    }
}
}
