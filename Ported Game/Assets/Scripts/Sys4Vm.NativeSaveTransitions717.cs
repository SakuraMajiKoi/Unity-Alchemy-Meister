#nullable enable
using System;
using System.IO;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private Sys4NativeLoadSequence713.Activation? nativeSavedActivation717;
    internal Sys4NativeLocalBanks714? NativeSavedCallbackLocals717 {get;private set;}
    internal bool NativeSavedCallbackStaged717 {get;private set;}
    internal int? NativeSavedResumeByte717(int slot)=>
        nativeSaveCandidateIncomplete712&&_nativeContexts.TryGetValue(slot,out var context)?context.SavedResumeByte717:null;

    private static string RequireSavedSourceName717(IReadOnlyVfsResourceCatalog catalog,int id)
    {
        if(catalog==null)throw new ArgumentNullException(nameof(catalog));
        string name=catalog.GetNumericLogicalId(id);
        if(string.IsNullOrWhiteSpace(name)||name.EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Native load source is unavailable or quarantined.");
        return name;
    }

    //Control staging only: no script instruction or authored side effect runs.
    //40FAA0 loads CALLBACK_LOAD in selected slot0 with parent-11, then returns
    //to its caller for integer encoding before later interpreter execution.
    internal void StageNativeSaveCallback717(int callbackId,IReadOnlyVfsResourceCatalog catalog,
        ReadOnlySpan<byte> source,Sys4NativeInstructionBoundaries711 boundaries,int maximumNativeWords)
    {
        if(!nativeSaveCandidateIncomplete712||PendingNativeLoad713==null||
            PendingNativeLoad713.CurrentPhase!=Sys4NativeLoadSequence713.Phase.Prepared||
            _activeScript!=null||_nativeContexts.Count!=0||_externalFrames.Count!=0||NativeSavedCallbackStaged717)
            throw new InvalidOperationException("Native load callback requires a pristine blocked candidate.");
        string name=RequireSavedSourceName717(catalog,callbackId);
        if(!string.Equals(name,"CALLBACK_LOAD.BIN",StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Native load callback catalogue identity differs.");
        byte[] snapshot=source.ToArray();boundaries.RequireSource(snapshot);
        var locals=Sys4NativeLocalBanks714.Create(snapshot,boundaries,maximumNativeWords);
        var script=Sys4ScriptParser.Parse(snapshot);
        if(!script.TryGetInstruction(0x3c,out _))throw new InvalidDataException("Native load callback lacks its source entry.");
        var integers=new Sys4IntegerCells();integers.FillRange(0,locals.Count(0),0);
        var context=new Sys4NativeContext(new Sys4ResolvedScript(callbackId,name,script))
        {
            NativeLoadParent57FEC=-11,NativeRestoreFlag59524=0,
            NativeFirstHistory71F30=-1,NativeLastHistory71FD0=-1,
            LocalIntegers=integers,LocalFloats=locals.Floats,LocalIntegerPointers=locals.IntegerPointers,
            LocalStrings=locals.Strings,LocalStringPointers=locals.StringPointers,EntryControlState=locals.Entry,
            SavedResumeByte717=0x3c
        };
        _nativeContexts.EnsureCapacity(1);
        PendingNativeLoad713.BeginCallback();
        _nativeContexts[0]=context;
        _activeScript=script;_instructionsByOffset=context.Instructions;
        _activeScriptId=callbackId;_activeScriptName=name;_activeNativeContextId=0;
        _nativeInputSlot=0;_instructionPointer=0x3c;_completed=false;
        _localIntegers=context.LocalIntegers;_localFloats=context.LocalFloats;
        _localIntegerPointers=context.LocalIntegerPointers;_localStrings=context.LocalStrings;
        _localStringPointers=context.LocalStringPointers;_returnStack=context.ReturnStack;EntryControlState=context.EntryControlState;
        nativeContextBlockWord5800C[0]=-1;NativeSavedCallbackLocals717=locals;NativeSavedCallbackStaged717=true;
    }

    //Same numerical parent-11 -> parent-1/source-entry transition as418360.
    //Calling this staging API does not prove the callback reached its return.
    internal Sys4NativeLoadSequence713.Activation StageNativeSaveCallbackReturn717(
        IReadOnlyVfsResourceCatalog catalog,Func<uint,ReadOnlyMemory<byte>> resolve)
    {
        if(!nativeSaveCandidateIncomplete712||PendingNativeLoad713==null||!NativeSavedCallbackStaged717||
            _activeNativeContextId!=0||_nativeInputSlot!=0||_externalFrames.Count!=0||
            !_nativeContexts.TryGetValue(0,out var callback)||!ReferenceEquals(_activeScript,callback.Resolved.Script)||
            !ReferenceEquals(_returnStack,callback.ReturnStack)||_returnStack.Count!=0)
            throw new InvalidOperationException("Native load callback return requires the current staged callback.");
        if(resolve==null)throw new ArgumentNullException(nameof(resolve));
        var next=PendingNativeLoad713.PreviewCallbackReturn717(callback.NativeLoadParent57FEC);
        RequireSavedSourceName717(catalog,unchecked((int)next.Frame.Owner.ScriptId)); //Before VFS resolution.
        var context=PrepareNativeSavedContext717(next,catalog,resolve(next.Frame.Owner.ScriptId).Span);
        PendingNativeLoad713.ReturnFromCallback(callback.NativeLoadParent57FEC);
        PublishNativeSavedContext717(next,context);NativeSavedCallbackStaged717=false;NativeSavedCallbackLocals717=null;
        return next;
    }

    //Joins the already-proved713 marker control result to the actual canonical
    //owners. This is explicitly staged; authored initialization is not skipped
    //on any runnable path, because the incomplete candidate cannot StepFrame.
    internal Sys4NativeLoadSequence713.MarkerResult StageNativeSaveMarker717(int continuationByte,
        IReadOnlyVfsResourceCatalog catalog,Func<uint,ReadOnlyMemory<byte>> resolve)
    {
        if(!nativeSaveCandidateIncomplete712||PendingNativeLoad713==null||NativeSavedCallbackStaged717||
            !nativeSavedActivation717.HasValue||!PendingNativeLoad713.IsCurrentActivation(nativeSavedActivation717.Value)||
            _nativeInputSlot!=nativeSavedActivation717.Value.Slot||_activeNativeContextId!=_nativeInputSlot||
            !_nativeContexts.TryGetValue(_nativeInputSlot,out var current)||!ReferenceEquals(_activeScript,current.Resolved.Script)||
            !ReferenceEquals(EntryControlState,current.EntryControlState)||_externalFrames.Count!=0)
            throw new InvalidOperationException("Native load marker requires its current blocked saved-source binding.");
        var result=PendingNativeLoad713.PreviewMarker717(_nativeInputSlot,continuationByte);
        Sys4NativeContext? next=null;
        if(result.Next.HasValue)
        {
            if(resolve==null)throw new ArgumentNullException(nameof(resolve));
            var activation=result.Next.Value;
            if(_nativeContexts.ContainsKey(activation.Slot))throw new InvalidOperationException("Native next saved context already exists.");
            RequireSavedSourceName717(catalog,unchecked((int)activation.Frame.Owner.ScriptId)); //Before VFS resolution.
            next=PrepareNativeSavedContext717(activation,catalog,resolve(activation.Frame.Owner.ScriptId).Span);
            _nativeContexts.EnsureCapacity(_nativeContexts.Count+1);
        }
        //No fallible source preparation remains after sequence mutation.
        PendingNativeLoad713.ResumeAtMarker(_nativeInputSlot,continuationByte);
        current.EntryControlState.SetProgress(result.Progress);current.SavedResumeByte717=result.ResumeByte;
        if(result.UpdatedBlockWord.HasValue)nativeContextBlockWord5800C[result.Slot]=checked((int)result.UpdatedBlockWord.Value);
        if(result.UpdatedCodeWord.HasValue)current.SavedCodeWord58010716=checked((int)result.UpdatedCodeWord.Value);
        _instructionPointer=result.ResumeByte;
        if(result.Next.HasValue)PublishNativeSavedContext717(result.Next.Value,next!);
        return result;
    }
}
}
