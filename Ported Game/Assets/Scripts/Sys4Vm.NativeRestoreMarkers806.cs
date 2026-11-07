#nullable enable
using System;
using Kamidori.Runtime;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    internal int NativeRestoreMarkers806{get;private set;}
    internal string NativeRestoreActiveSource857=>_activeScriptName;
    internal Sys4NativeLoadSequence713.MarkerResult ExecuteNativeRestoreMarker806(IReadOnlyVfsResourceCatalog catalog,Func<uint,ReadOnlyMemory<byte>> resolve)
    {
        RunNativeSaveInitialization718(0);
        if(!NativeRestoreCallbackReturned787||restoreAuxiliary791.Count!=0||_externalFrames.Count!=0||
            NativeHostCallbackActive||NativeHostCallbackQueueCount!=0||nativeRestoreAppendSources802!=null||
            !TimerState.NativeClockEnabled||nativeRestoreSound784==null||nativeRestoreSound784.Retired729||
            !_instructionsByOffset!.TryGetValue(_instructionPointer,out var at)||at.Opcode!=0xae||at.ArgumentCount!=0)
            throw new InvalidOperationException("Restoration marker requires its actual reached saved-source AE and current private owners.");
        int next=checked(at.ByteOffset+4);
        if(!_instructionsByOffset.ContainsKey(next))throw new InvalidOperationException("Restoration marker continuation is not an instruction.");
        try
        {
            Sys4NativeLoadSequence713.MarkerResult result;
            using(var execution=EnterIntegerCaptureExecution())
            {result=StageNativeSaveMarker717(next,catalog,resolve);NativeInitializationInstructions718++;}
            //416F10 enters each next saved source via40F0C0. Only that
            //source-entry path completes Data/431090, outside the VM lease.
            if(result.Next.HasValue)CompleteNativeDataClock773();
            NativeRestoreMarkers806++;return result;
        }
        catch{FaultNativeRestoreConstruction790();throw;}
    }
    // This driver crosses only actually reached saved-source AE boundaries.
    // Sequence completion remains a blocked candidate, never a frame/adoption permit.
    internal Sys4NativeInitializationResult718 RunNativeRestoreSequence806(Sys4CanonicalSession session,Sys4NativeLoadPreparation733 preparation,int limit,int maximumSpan)
    {
        if(nativeRestoreSourceFaulted787||!nativeSaveCandidateIncomplete712||PendingNativeLoad713==null||limit<0||
            preparation==null||!ReferenceEquals(preparation.Candidate,this))throw new InvalidOperationException("Unusable restoration sequence owner.");
        int executed=0;
        while(PendingNativeLoad713.Pending)
        {
            var result=RunNativeRestoreCalls791(session,preparation,limit-executed,maximumSpan);executed+=result.Executed;
            if(result.Stop!=Sys4NativeInitializationStop718.MarkerBoundary||executed==limit)
                return new Sys4NativeInitializationResult718(result.Stop,executed,result.ByteOffset,result.Opcode);
            preparation.CompleteMarker806();executed++;
        }
        return new Sys4NativeInitializationResult718(Sys4NativeInitializationStop718.SequenceComplete806,executed,_instructionPointer,
            _instructionsByOffset!.TryGetValue(_instructionPointer,out var current)?current.Opcode:0);
    }
}
}
