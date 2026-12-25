#nullable enable
using System;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private Sys4NativeSaveGraphics722? nativeSaveGraphics722;
    internal long NativeGraphicsInitializationInstructions722 {get;private set;}
    internal Sys4NativeSaveGraphics722 BindCanonicalRestoreGraphics788(Sys4CanonicalSessionCore core,Sys4CanonicalDeviceStack device)
    {
        RunNativeSaveInitialization718(0);
        if(nativeSaveGraphics722!=null||NativeInitializationInstructions718!=0)
            throw new InvalidOperationException("Restore graphics adapter must precede callback execution.");
        using var execution=EnterIntegerCaptureExecution();
        return nativeSaveGraphics722=Sys4NativeSaveGraphics722.FromCanonical788(this,core,device);
    }
    internal Sys4NativeSaveGraphics722 CreateNativeSaveDevelopmentGraphics722(Sys4NativeDeviceParameters parameters,int explicitMode48C)
    {
        RunNativeSaveInitialization718(0);
        if(nativeSaveGraphics722!=null||_nativeRangeRenderPass!=null||_nativeGraphicsWaitHost!=null)
            throw new InvalidOperationException("Restore graphics must be freshly owned, without an existing presentation host.");
        using var execution=EnterIntegerCaptureExecution();
        var prepared=Sys4NativeSaveGraphics722.CreateDevelopmentModeZero(this,parameters,explicitMode48C);
        nativeSaveGraphics722=prepared;return prepared;
    }
    internal Sys4NativeInitializationResult718 RunNativeSaveInitialization722(int instructionLimit,bool admitted=false)
    {
        if(!admitted){var validation=RunNativeSaveInitialization718(instructionLimit<0?instructionLimit:0);if(instructionLimit==0)return validation;}
        using var execution=EnterIntegerCaptureExecution();int executed=0;
        Sys4NativeInitializationResult718 Stop(Sys4NativeInitializationStop718 reason,uint opcode)=>new(reason,executed,_instructionPointer,opcode);
        while(executed<instructionLimit)
        {
            var previous=RunNativeSaveInitialization721(instructionLimit-executed,true);executed+=previous.Executed;
            if(previous.Stop!=Sys4NativeInitializationStop718.UnadmittedOpcode||previous.Opcode is not (0x20d or 0x20e))return Stop(previous.Stop,previous.Opcode);
            var instruction=_instructionsByOffset![_instructionPointer];int count=instruction.Opcode==0x20d?1:0;
            if(instruction.ArgumentCount!=count)return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,instruction.Opcode);
            int operand=0;
            if(count!=0&&!KnownScalarRead718(instruction.Argument(0),out operand))return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,instruction.Opcode);
            int next=checked(instruction.ByteOffset+4+count*8);
            if(!_instructionsByOffset.ContainsKey(next))return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,instruction.Opcode);
            var graphics=nativeSaveGraphics722;
            if(graphics==null||!(count==1?graphics.CanSelect(operand):graphics.CanClear))return Stop(Sys4NativeInitializationStop718.UnadmittedGraphics,instruction.Opcode);
            EntryControlState.SetProgress(count==1?3:1);
            if(count==1)graphics.SelectBackbuffer(operand);else graphics.ClearBackbuffer();
            _instructionPointer=next;_nativeContexts[_nativeInputSlot].SavedResumeByte717=next;
            executed++;NativeInitializationInstructions718++;NativeGraphicsInitializationInstructions722++;
        }
        uint opcode=_instructionsByOffset!.TryGetValue(_instructionPointer,out var current)?current.Opcode:0;
        return Stop(Sys4NativeInitializationStop718.Budget,opcode);
    }
}
}
