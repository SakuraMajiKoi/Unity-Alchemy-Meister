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
    // The enclosing admission/capture interval is owned by the caller. Only
    // restored source-authenticated ancestors are admitted, as before.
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
                var matches=callers.Where(f=>f.NativeContextId==slot&&f.ScriptId==context.Resolved.NumericId&&ReferenceEquals(f.Script,context.Resolved.Script)).ToArray();
                if(matches.Length!=1)throw new InvalidOperationException("Native caller source/identity is unavailable or ambiguous.");
                var caller=matches[0];
                if(slot<cutoff&&(!caller.IsRestoredSource815||!caller.NativeCallByte944.HasValue||
                    !caller.Script.TryGetInstruction(caller.NativeCallByte944.Value,out var call)||call.Opcode!=3||call.ArgumentCount!=1||
                    checked(call.ByteOffset+4+call.ArgumentCount*8)!=caller.ResumeOffset))
                    throw new InvalidOperationException("Native restored caller lacks its separately authenticated callsite and decoded continuation.");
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
