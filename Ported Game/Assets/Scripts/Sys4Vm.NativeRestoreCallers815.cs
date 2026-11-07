#nullable enable
using System;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool nativeRestoreCallersStaged815;
    internal int NativeRestoreCallerDepth815=>nativeRestoreCallersStaged815?_externalFrames.Count:0;
    internal static int SavedCallerContinuation848(Sys4Script parent,int savedCallByte,int child,int progress)
    {
        if(parent==null||!parent.TryGetInstruction(savedCallByte,out var call)||call.Opcode!=3||call.ArgumentCount!=1||
            call.Argument(0).Type!=0||call.Argument(0).RawValue!=unchecked((uint)child)||progress!=1+2*call.ArgumentCount)
            throw new InvalidOperationException("Saved caller requires its exact reached literal child call and native dispatch progress.");
        int next=checked(call.ByteOffset+4+call.ArgumentCount*8);
        if(!parent.TryGetInstruction(next,out _))throw new InvalidOperationException("Saved caller decoded continuation is outside its source.");
        return next;
    }
    internal static int SavedCallerContinuation887(Sys4Script parent,int savedCallByte,int child,int progress,Func<uint,int?> readGlobal)
    {
        if(parent==null||readGlobal==null)throw new ArgumentNullException();
        if(!parent.TryGetInstruction(savedCallByte,out var call)||call.Opcode!=3||call.ArgumentCount!=1)
            throw new InvalidOperationException("Saved caller requires its actual one-operand external call.");
        if(call.Argument(0).Type==0)return SavedCallerContinuation848(parent,savedCallByte,child,progress);
        //Selected SYSTEM4@13E0 calls through savedG4F6. Read the actual global
        //owner,never the active child's local aliases or an invented literal.
        if(call.Argument(0).Type!=3||progress!=1+2*call.ArgumentCount)
            throw new InvalidOperationException("Saved dynamic caller form/progress is not admitted: tag="+call.Argument(0).Type+" progress="+progress);
        int? target=readGlobal(call.Argument(0).RawValue);
        if(!target.HasValue||target.Value!=child)
            throw new InvalidOperationException("Saved global caller target is unknown or differs from its saved child source: index="+call.Argument(0).RawValue+" observed="+target+" child="+child);
        int next=checked(call.ByteOffset+4+call.ArgumentCount*8);
        if(!parent.TryGetInstruction(next,out _))throw new InvalidOperationException("Saved dynamic caller continuation is outside its source.");
        return next;
    }
    // Bind the already executed saved-source graph to the canonical ordinary
    // return service. This is construction only; StepFrame stays blocked.
    internal void StageNativeRestoreCallers815(Sys4CanonicalSession session)
    {
        if(nativeRestoreCallersStaged815||nativeRestoreSourceFaulted787||!nativeSaveCandidateIncomplete712||
            !ReferenceEquals(System.Threading.Thread.CurrentThread,integerCaptureThread)||FrameCount!=0||
            PendingNativeLoad713 is not {Pending:false,CompletionWrite59398:true} sequence||
            !NativeRestoreCallbackReturned787||NativeRestoreMarkers806!=sequence.Cutoff+1||
            sequence.StagingParent!=sequence.Cutoff-1||_externalFrames.Count!=0||restoreAuxiliary791.Count!=0||
            NativeHostCallbackActive||NativeHostCallbackQueueCount!=0||nativeRestoreAppendSources802!=null||
            session==null||!ReferenceEquals(session.Core.Vm,this)||session.RestoreDeviceInput788==null||
            _activeNativeContextId!=sequence.Cutoff||_nativeInputSlot!=sequence.Cutoff)
            throw new InvalidOperationException("Saved caller construction requires its complete unused sequential source graph and owning session.");
        if(!_nativeContexts.TryGetValue(sequence.Cutoff,out var active)||!ReferenceEquals(active.Resolved.Script,_activeScript)||
            !ReferenceEquals(active.LocalIntegers,_localIntegers)||!ReferenceEquals(active.LocalFloats,_localFloats)||
            !ReferenceEquals(active.LocalIntegerPointers,_localIntegerPointers)||!ReferenceEquals(active.LocalStrings,_localStrings)||
            !ReferenceEquals(active.LocalStringPointers,_localStringPointers)||!ReferenceEquals(active.ReturnStack,_returnStack)||
            !ReferenceEquals(active.EntryControlState,EntryControlState)||active.SavedResumeByte717!=_instructionPointer)
            throw new InvalidOperationException("Completed saved source lost its active aliases.");
        var callers=new Sys4ExternalFrame[sequence.Cutoff];
        for(int slot=0;slot<=sequence.Cutoff;slot++)
        {
            if(!_nativeContexts.TryGetValue(slot,out var context)||context.NativeLoadParent57FEC!=slot-1||
                !context.Instructions.ContainsKey(context.SavedResumeByte717))
                throw new InvalidOperationException("Saved caller parent/resume is outside the proved sequential source profile.");
            if(slot==sequence.Cutoff)continue;
            var child=_nativeContexts[slot+1];
            int continuation=SavedCallerContinuation887(context.Resolved.Script,context.SavedResumeByte717,child.Resolved.NumericId,context.EntryControlState.Progress,
                index=>TryGetGlobalInteger(index,out int value)?value:(int?)null);
            // Native40F0C0 loaded these source activations. Every script/PC/bank/
            //entry/input value is its existing saved owner; no new local bank.
            //InteractiveMessageWaits is the current canonical host policy, not
            //an invented saved field. Native activation selects only the managed
            //return counter; host-callback flags are unused by this return arm.
            callers[slot]=new Sys4ExternalFrame(context.Resolved.Script,context.Instructions,continuation,
                context.ReturnStack,context.LocalIntegers,context.LocalFloats,context.LocalIntegerPointers,context.LocalStrings,context.LocalStringPointers,
                context.EntryControlState,context.Resolved.NumericId,context.Resolved.LogicalId,slot,true,InteractiveMessageWaits,slot,isRestoredSource815:true,nativeCallByte944:context.SavedResumeByte717);
        }
        try
        {
            using var execution=EnterIntegerCaptureExecution();
            foreach(var caller in callers)_externalFrames.Push(caller);
            MaxExternalScriptDepth=Math.Max(MaxExternalScriptDepth,_externalFrames.Count);
            nativeRestoreCallersStaged815=true;
        }
        catch{FaultNativeRestoreConstruction790();throw;}
    }
}
}
