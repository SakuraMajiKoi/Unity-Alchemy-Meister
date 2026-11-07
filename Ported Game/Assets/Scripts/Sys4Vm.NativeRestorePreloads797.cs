#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private Sys4NativeInitializationResult718 RunNativeRestorePreload797(Sys4NativeLoadPreparation733 preparation,int instructions)
    {
        var at=_instructionsByOffset![_instructionPointer];
        Sys4NativeInitializationResult718 Refuse(Sys4NativeInitializationStop718 stop)=>new(stop,0,_instructionPointer,at.Opcode);
        if(instructions==0)return Refuse(Sys4NativeInitializationStop718.Budget);
        if(at.Opcode!=6||at.ArgumentCount!=2||!KnownScalarRead718(at.Argument(0),out int resource)||!KnownScalarRead718(at.Argument(1),out int slot))
            return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        if(nativeScriptLoadGuard==null)return Refuse(Sys4NativeInitializationStop718.UnadmittedConfiguration);
        int next=checked(at.ByteOffset+20);
        if(!_instructionsByOffset.ContainsKey(next))return Refuse(Sys4NativeInitializationStop718.UnadmittedContinuation);
        // First selected source profile: unused inactive retained slots only.
        // Active-slot replacement/auxiliary preloads keep the default refusal.
        if((uint)slot>=Sys4NativeInputCallbacks.ContextCount||slot==_nativeInputSlot||_nativeContexts.ContainsKey(slot)||_externalFrames.Count!=0)
            return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        try
        {
            EntryControlState.SetProgress(5);
            if(!nativeScriptLoadGuard.Check())throw new InvalidOperationException("Native script preload guard rejected (exception0)");
            var source=preparation.PrepareRuntimeSupport797(resource);var local=source.CreateLocals();
            var integers=new Sys4IntegerCells();integers.FillRange(0,local.Count(0),0);
            var context=new Sys4NativeContext(source.Resolved){LocalIntegers=integers,LocalFloats=local.Floats,LocalIntegerPointers=local.IntegerPointers,
                LocalStrings=local.Strings,LocalStringPointers=local.StringPointers,EntryControlState=local.Entry,SavedResumeByte717=Sys4Header.Size};
            var key=(slot,resource);
            if(!nativePreloadOccurrences.TryGetValue(key,out var pool))nativePreloadOccurrences.Add(key,pool=new Queue<Sys4NativeContext>());
            pool.Enqueue(context);
            if(!TryConsumeNativePreload798(resource,slot,out var error))throw new InvalidOperationException("Admitted retained preload refused: "+error);
            _instructionPointer=next;_nativeContexts[_nativeInputSlot].SavedResumeByte717=next;NativeInitializationInstructions718++;
            return new Sys4NativeInitializationResult718(Sys4NativeInitializationStop718.Budget,1,next,_instructionsByOffset[next].Opcode);
        }
        catch{FaultNativeRestoreConstruction790();throw;}
    }
}
}
