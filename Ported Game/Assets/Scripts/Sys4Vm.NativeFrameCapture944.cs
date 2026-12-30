#nullable enable
using System;
using System.IO;
using System.Linq;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    // First scoped capture admission: an already restored, complete, idle Town
    // owner whose active context is the authored cutoff. This does not admit
    // SAVE's child context/19E, producers, writer IO or candidate adoption.
    internal Sys4NativeSaveSlot710.Frame[] CaptureQuiescentNativeFrames944()
    {
        using var capture=EnterOwnerCapture();
        int cutoff=NativeSaveBoundary709.RequireCutoff(_nativeInputSlot);
        if(!nativeSaveCandidateIncomplete712||!nativeRestoreCallersStaged815||FrameCount==0||
            PendingNativeLoad713 is not {Pending:false,CompletionWrite59398:true}||
            !TryGetGlobalInteger(0,out int mode)||mode!=Kamidori.Runtime.Sys4CanonicalRestoreModes837.Town||
            !string.Equals(_activeScriptName,Kamidori.Runtime.Sys4CanonicalRestoreModes837.Source855(mode),StringComparison.OrdinalIgnoreCase)||
            (uint)cutoff>=(uint)nativeContextBlockWord5800C.Length||_activeNativeContextId!=cutoff||
            NativeHostCallbackActive||NativeHostCallbackQueueCount!=0||RenderState.AtomicUpdateDepth!=0||NativeHostField635D8!=0)
            throw new InvalidOperationException("Native frame capture requires its quiescent cutoff, without pending host work.");
        return CollectNativeFrames945(cutoff);
    }
    // 964: the context record of a script that a running opcode 3 loads, for a
    // session continued from a save (its saved contexts are records already), and for
    // one that the player started (974: its root is a record from the first call on).
    // Native 419F90 passes its own slot as the load parent (41A026) and selects
    // the next slot (41A02D); the loader 40E6B0 stores that parent in 57FEC
    // (40E775), clears 59524 (40E782) and both history ends (40E796, 40E7A3) and
    // starts with fresh locals. The block word lives in its own table, which the
    // dispose before this call set to -1 (40E48C). Null, so no save: a caller
    // without a record itself, or a slot that a preloaded context still holds.
    private Sys4NativeContext? RecordLiveCall964(Sys4ResolvedScript resolved,int parent)
    {
        if(!SaveContexts974||_nativeInputCallbacks==null||_activeNativeContextId!=parent||_nativeInputSlot!=parent+1||
            _nativeInputSlot>=Sys4NativeInputCallbacks.ContextCount||_nativeContexts.ContainsKey(_nativeInputSlot))return null;
        var record=new Sys4NativeContext(resolved){LiveCall964=true,NativeLoadParent57FEC=parent,NativeRestoreFlag59524=0,NativeFirstHistory71F30=-1,NativeLastHistory71FD0=-1};
        _nativeContexts.Add(_nativeInputSlot,record);return record;
    }
    // A saved caller, or the opcode 3 that loaded the recorded child above it.
    // A context entered by opcode 8 or by the host has no such call.
    private bool ProvedCaller964(Sys4ExternalFrame caller,int slot)=>caller.IsRestoredSource815||
        !caller.IsNativeActivation&&!caller.IsNativeHostCallback&&caller.NativeInputSlot==slot&&
        _nativeContexts.TryGetValue(slot+1,out var child)&&child.LiveCall964&&child.NativeLoadParent57FEC==slot;
    // The enclosing admission/capture interval is owned by the caller. Only
    // ancestors with a proved call instruction are admitted.
    private Sys4NativeSaveSlot710.Frame[] CollectNativeFrames945(int cutoff,bool authoredCutoff945=false)
    {
        var callers=_externalFrames.ToArray();var result=new Sys4NativeSaveSlot710.Frame[checked(cutoff+1)];
        for(int slot=0;slot<=cutoff;slot++)
        {
            if(!_nativeContexts.TryGetValue(slot,out var context)||context.NativeLoadParent57FEC!=slot-1||(uint)slot>=(uint)nativeContextBlockWord5800C.Length)
                throw new InvalidOperationException("Native frame capture is outside the proved sequential owner chain.");
            int? resume=null;
            if(slot<cutoff||_activeNativeContextId!=cutoff)
            {
                var matches=callers.Where(f=>f.NativeContextId==slot&&(f.ScriptId==context.Resolved.NumericId||FreshRootFrame974(f,slot))&&ReferenceEquals(f.Script,context.Resolved.Script)).ToArray();
                if(matches.Length!=1)throw new InvalidOperationException("Native caller source/identity is unavailable or ambiguous.");
                var caller=matches[0];
                if(slot<cutoff&&(!ProvedCaller964(caller,slot)||!caller.NativeCallByte944.HasValue||
                    !caller.Script.TryGetInstruction(caller.NativeCallByte944.Value,out var call)||call.Opcode!=3||call.ArgumentCount!=1||
                    checked(call.ByteOffset+4+call.ArgumentCount*8)!=caller.ResumeOffset))
                    throw new InvalidOperationException("Native caller lacks its separately authenticated callsite and decoded continuation.");
                if(!ReferenceEquals(caller.LocalIntegers,context.LocalIntegers)||!ReferenceEquals(caller.LocalFloats,context.LocalFloats)||
                    !ReferenceEquals(caller.LocalStrings,context.LocalStrings)||!ReferenceEquals(caller.LocalIntegerPointers,context.LocalIntegerPointers)||
                    !ReferenceEquals(caller.LocalStringPointers,context.LocalStringPointers)||!ReferenceEquals(caller.ReturnStack,context.ReturnStack)||!ReferenceEquals(caller.EntryControlState,context.EntryControlState))
                    throw new InvalidOperationException("Native caller lost its canonical value-owner aliases.");
                resume=slot<cutoff?caller.NativeCallByte944.Value:null;
            }
            else if(!ReferenceEquals(_activeScript,context.Resolved.Script)||!ReferenceEquals(_localIntegers,context.LocalIntegers)||
                !ReferenceEquals(_localFloats,context.LocalFloats)||!ReferenceEquals(_localStrings,context.LocalStrings)||
                !ReferenceEquals(_localIntegerPointers,context.LocalIntegerPointers)||!ReferenceEquals(_localStringPointers,context.LocalStringPointers)||
                !ReferenceEquals(_returnStack,context.ReturnStack)||!ReferenceEquals(EntryControlState,context.EntryControlState))
                throw new InvalidOperationException("Active native frame lost its source/value aliases.");
            result[slot]=authoredCutoff945&&slot==cutoff
                ?Sys4NativeFrameCapture944.EncodeAuthoredCutoff945(context.Resolved.Script,context.NativeLoadParent57FEC,unchecked((uint)context.Resolved.NumericId),nativeContextBlockWord5800C[slot],context.ReturnStack.NativeItems.AsSpan(0,context.ReturnStack.Count))
                :Sys4NativeFrameCapture944.Encode(context.Resolved.Script,context.NativeLoadParent57FEC,unchecked((uint)context.Resolved.NumericId),
                    nativeContextBlockWord5800C[slot],resume,context.ReturnStack.NativeItems.AsSpan(0,context.ReturnStack.Count),slot==cutoff);
        }
        return result;
    }
}
}
