#nullable enable
using System;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    internal bool NativeRestoreMessageResetKnown721 {get;private set;}
    internal long NativeControlInitializationInstructions721 {get;private set;}
    private void ApplyNativeMessageControlReset721()
    {
        EntryControlState.SetProgress(1);
        TransitionState.ClearNativeControlFlag(0x08000000u);
        TextState.NativeField13DC=0;TextState.NativeField5938C=0;TextState.NativeField71F28=0;
    }
    internal Sys4NativeInitializationResult718 RunNativeSaveInitialization721(int instructionLimit,bool admitted=false)
    {
        if(!admitted){var validation=RunNativeSaveInitialization718(instructionLimit<0?instructionLimit:0);if(instructionLimit==0)return validation;}
        using var execution=EnterIntegerCaptureExecution();int executed=0;
        Sys4NativeInitializationResult718 Stop(Sys4NativeInitializationStop718 reason,uint opcode)=>new(reason,executed,_instructionPointer,opcode);
        while(executed<instructionLimit)
        {
            var previous=RunNativeSaveInitialization720(instructionLimit-executed,true);executed+=previous.Executed;
            if(previous.Stop!=Sys4NativeInitializationStop718.UnadmittedOpcode||previous.Opcode is not (0x19b or 0x1a7 or 0x1a8))return Stop(previous.Stop,previous.Opcode);
            var instruction=_instructionsByOffset![_instructionPointer];int count=instruction.Opcode==0x1a7?1:0;
            if(instruction.ArgumentCount!=count)return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,instruction.Opcode);
            int next=checked(instruction.ByteOffset+4+count*8);
            if(!_instructionsByOffset.ContainsKey(next))return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,instruction.Opcode);
            if(instruction.Opcode==0x19b)
            {
                ApplyNativeMessageControlReset721();NativeRestoreMessageResetKnown721=true;
                NativeRestoreHostFlagsKnownMask719|=0x08000000u;
            }
            else EntryControlState.SetProgress(instruction.Opcode==0x1a7?3:1);
            //416DB0 never reads1A7's catalog operand. Do not resolve its text,
            //call the legacy comment observer, or dispatch any host service.
            _instructionPointer=next;_nativeContexts[_nativeInputSlot].SavedResumeByte717=next;
            executed++;NativeInitializationInstructions718++;NativeControlInitializationInstructions721++;
        }
        uint opcode=_instructionsByOffset!.TryGetValue(_instructionPointer,out var current)?current.Opcode:0;
        return Stop(Sys4NativeInitializationStop718.Budget,opcode);
    }
}
}
