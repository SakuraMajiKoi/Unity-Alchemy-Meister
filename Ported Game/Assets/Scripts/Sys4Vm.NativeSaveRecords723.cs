#nullable enable
using System;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private readonly Sys4NativeSavedRecordGraph723? nativeSavedRecordGraph723;
    internal Sys4NativeSavedRecordGraph723? NativeSavedRecordGraph723=>nativeSavedRecordGraph723;
    internal long NativeRecordInitializationInstructions723 {get;private set;}
    internal static Sys4Vm CreateNativeSaveCandidate723(Sys4NativeSaveSlot710 slot,
        Sys4NativeGameAdmission711 admission,int maximumIntegerCells,int maximumOtherCells,
        int maximumStringBytes,int maximumLocalNativeWords,int maximumSavedPresentationBytes,
        Func<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)> resolve)
    {
        var records=Sys4NativeSavedRecords723.Prepare(slot,maximumSavedPresentationBytes);
        return CreateNativeSaveCandidate714Core723(slot,admission,maximumIntegerCells,maximumOtherCells,maximumStringBytes,maximumLocalNativeWords,resolve,records);
    }
    internal Sys4NativeInitializationResult718 RunNativeSaveInitialization723(int instructionLimit,int maximumEraseSpan,bool admitted=false)
    {
        if(!admitted||maximumEraseSpan<0)
        {
            var validation=RunNativeSaveInitialization718(instructionLimit<0?instructionLimit:0);
            if(maximumEraseSpan<0)throw new ArgumentOutOfRangeException(nameof(maximumEraseSpan));
            if(instructionLimit==0)return validation;
        }
        using var execution=EnterIntegerCaptureExecution();int executed=0;
        Sys4NativeInitializationResult718 Stop(Sys4NativeInitializationStop718 reason,uint opcode)=>new(reason,executed,_instructionPointer,opcode);
        while(executed<instructionLimit)
        {
            var previous=RunNativeSaveInitialization722(instructionLimit-executed,true);executed+=previous.Executed;
            if(previous.Stop!=Sys4NativeInitializationStop718.UnadmittedOpcode||previous.Opcode!=0x1f7)return Stop(previous.Stop,previous.Opcode);
            var instruction=_instructionsByOffset![_instructionPointer];
            //4202A0 reads count2 before first1. Only effect-free known direct
            //integers are admitted; unsupported input stops before marker5.
            if(instruction.ArgumentCount!=2||!KnownScalarRead718(instruction.Argument(1),out int count)||!KnownScalarRead718(instruction.Argument(0),out int first))
                return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,0x1f7);
            int next=checked(instruction.ByteOffset+20);
            if(!_instructionsByOffset.ContainsKey(next))return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,0x1f7);
            var graph=nativeSavedRecordGraph723;
            if(graph==null||!graph.CanMutate)return Stop(Sys4NativeInitializationStop718.UnadmittedRecordOwner,0x1f7);
            int end=unchecked(first+count);long span=count<=1?1:first<end?(long)end-first:0;
            if(span>maximumEraseSpan)return Stop(Sys4NativeInitializationStop718.UnadmittedRecordRange,0x1f7);
            EntryControlState.SetProgress(5);graph.Erase(first,count);
            _instructionPointer=next;_nativeContexts[_nativeInputSlot].SavedResumeByte717=next;
            executed++;NativeInitializationInstructions718++;NativeRecordInitializationInstructions723++;
        }
        uint opcode=_instructionsByOffset!.TryGetValue(_instructionPointer,out var current)?current.Opcode:0;
        return Stop(Sys4NativeInitializationStop718.Budget,opcode);
    }
}
}
