#nullable enable
using System;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    //Knowledge metadata for explicitly admitted restoration writes only. Values
    //remain in the existing TextState/TransitionState owners. Unwritten managed
    //defaults are not evidence of native field values or complete host state.
    internal bool NativeRestoreSkipSettingsKnown719 {get;private set;}
    internal bool NativeRestoreTimerArmKnown719 {get;private set;}
    internal uint NativeRestoreHostFlagsKnownMask719 {get;private set;}
    internal long NativeStateInitializationInstructions719 {get;private set;}
    internal bool TryReadNativeRestoreHostFlags719(uint requiredMask,out uint value)
    {
        value=0;
        if(!nativeSaveCandidateIncomplete712||(NativeRestoreHostFlagsKnownMask719&requiredMask)!=requiredMask)return false;
        value=NativeHostFlagsA5198&requiredMask;return true;
    }

    //0041D250 direct scalar setter. The normal path keeps its separate legacy
    //mouse-region observation; restoration admits these native writes only.
    private void ApplyNativeSkipValue719(int value)
    {
        EntryControlState.SetProgress(3);
        TextState.NativeField13DC=value;TextState.NativeField59388=value;
        if(value!=0)TextState.NativeField71F20=1;
        else TransitionState.ClearNativeControlFlag(0x08000000u);
    }

    internal Sys4NativeInitializationResult718 RunNativeSaveInitialization719(int instructionLimit,bool admitted=false)
    {
        //Reuse the718 ownership/thread/phase/budget admission before acquiring
        //the outer capture lease. Nested scalar leases never run host events.
        if(!admitted){var validation=RunNativeSaveInitialization718(instructionLimit<0?instructionLimit:0);if(instructionLimit==0)return validation;}
        using var execution=EnterIntegerCaptureExecution();
        int executed=0;
        Sys4NativeInitializationResult718 Stop(Sys4NativeInitializationStop718 reason,uint opcode)=>
            new(reason,executed,_instructionPointer,opcode);
        while(executed<instructionLimit)
        {
            var scalar=RunNativeSaveInitialization718(instructionLimit-executed);executed+=scalar.Executed;
            if(scalar.Stop!=Sys4NativeInitializationStop718.UnadmittedOpcode||scalar.Opcode!=0x88)
                return Stop(scalar.Stop,scalar.Opcode);
            var instruction=_instructionsByOffset![_instructionPointer];
            if(instruction.ArgumentCount!=1||!KnownScalarRead718(instruction.Argument(0),out int value))
                return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,0x88);
            int next=checked(instruction.ByteOffset+12);
            if(!_instructionsByOffset.ContainsKey(next))return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,0x88);
            ApplyNativeSkipValue719(value);
            NativeRestoreSkipSettingsKnown719=true;
            if(value!=0)NativeRestoreTimerArmKnown719=true;
            else NativeRestoreHostFlagsKnownMask719|=0x08000000u;
            _instructionPointer=next;_nativeContexts[_nativeInputSlot].SavedResumeByte717=next;
            executed++;NativeInitializationInstructions718++;NativeStateInitializationInstructions719++;
        }
        uint opcode=_instructionsByOffset!.TryGetValue(_instructionPointer,out var current)?current.Opcode:0;
        return Stop(Sys4NativeInitializationStop718.Budget,opcode);
    }
}
}
