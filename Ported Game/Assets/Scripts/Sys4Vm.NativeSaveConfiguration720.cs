#nullable enable
using System;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    internal long NativeConfigurationInitializationInstructions720 {get;private set;}
    internal void BindNativeSaveSettings720(ReadOnlySpan<byte> bytes,int maximumBytes)
    {
        RunNativeSaveInitialization718(0); //owned blocked source/phase/thread
        using var execution=EnterIntegerCaptureExecution();
        TextState.Configuration720.BindInput(bytes,maximumBytes);
    }

    //472330's existing registered key path forwards an unchanged integer to
    //42DD80. The native branch does not dirty/flush an INI or refresh ADV state.
    //Constructor4719F7 registers this key. Missing-key/error/heap paths are not
    //admitted; this is a closed single-key reconstruction slice.
    private void ApplyNativeReadTextSkipValue720(int value)=>TextState.Configuration720.SetReadTextSkip(value);

    internal Sys4NativeInitializationResult718 RunNativeSaveInitialization720(int instructionLimit,bool admitted=false)
    {
        if(!admitted){var validation=RunNativeSaveInitialization718(instructionLimit<0?instructionLimit:0);if(instructionLimit==0)return validation;}
        using var execution=EnterIntegerCaptureExecution();
        int executed=0;
        Sys4NativeInitializationResult718 Stop(Sys4NativeInitializationStop718 reason,uint opcode)=>
            new(reason,executed,_instructionPointer,opcode);
        while(executed<instructionLimit)
        {
            var previous=RunNativeSaveInitialization719(instructionLimit-executed,true);executed+=previous.Executed;
            if(previous.Stop!=Sys4NativeInitializationStop718.UnadmittedOpcode||previous.Opcode!=0x1ca)
                return Stop(previous.Stop,previous.Opcode);
            var instruction=_instructionsByOffset![_instructionPointer];
            if(!TextState.Configuration720.RestoreInputBound)
                return Stop(Sys4NativeInitializationStop718.UnadmittedConfiguration,0x1ca);
            if(instruction.ArgumentCount!=1||!KnownScalarRead718(instruction.Argument(0),out int value))
                return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,0x1ca);
            int next=checked(instruction.ByteOffset+12);
            if(!_instructionsByOffset.ContainsKey(next))return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,0x1ca);
            EntryControlState.SetProgress(3);
            ApplyNativeReadTextSkipValue720(value);
            //Knownness describes the authored overwrite, not the untouched INI
            //entries, normal lifecycle or completeness of a configuration owner.
            TextState.Configuration720.MarkRestoreReadTextSkipKnown();
            _instructionPointer=next;_nativeContexts[_nativeInputSlot].SavedResumeByte717=next;
            executed++;NativeInitializationInstructions718++;NativeConfigurationInitializationInstructions720++;
        }
        uint opcode=_instructionsByOffset!.TryGetValue(_instructionPointer,out var current)?current.Opcode:0;
        return Stop(Sys4NativeInitializationStop718.Budget,opcode);
    }
}
}
