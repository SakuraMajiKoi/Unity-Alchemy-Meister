#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    internal Sys4NativeInitializationResult718 RunNativeRestoreShared790(Sys4CanonicalSession session,int instructionLimit,int maximumEraseSpan,bool admitted=false)
    {
        if(!admitted)RunNativeSaveInitialization718(instructionLimit<0?instructionLimit:0);
        using var execution=EnterIntegerCaptureExecution();int executed=0;
        Sys4NativeInitializationResult718 Stop(Sys4NativeInitializationStop718 reason,uint op)=>new(reason,executed,_instructionPointer,op);
        while(executed<instructionLimit)
        {
            var prior=RunNativeRestoreResources789(session,instructionLimit-executed,maximumEraseSpan,true);executed+=prior.Executed;
            if(prior.Stop!=Sys4NativeInitializationStop718.UnadmittedOpcode||prior.Opcode is not (0x1a2 or 0x1a3 or 0x1a9 or 0x1aa))return Stop(prior.Stop,prior.Opcode);
            var at=_instructionsByOffset![_instructionPointer];
            if(!NativeSavedSharedBound762)return Stop(Sys4NativeInitializationStop718.UnadmittedConfiguration,at.Opcode);
            bool text=at.Opcode is 0x1a9 or 0x1aa;
            bool known=at.ArgumentCount==1&&(text?at.Argument(0).Type==5&&_globalStrings.ContainsKey(at.Argument(0).RawValue):
                KnownScalarDestination718(at.Argument(0))&&TryResolveIntegerAddress(at.Argument(0),out var address,out _)&&address.IsGlobal);
            if(!known)
                return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            int next=checked(at.ByteOffset+12);
            if(!_instructionsByOffset.ContainsKey(next))return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,at.Opcode);
            try
            {
                string? error;bool ok=text?TryCurrentDataStringInstruction(_activeScript!,at,out error):
                    at.Opcode==0x1a3?TryRestoreCurrentDataInteger(at,out error):TryStoreCurrentDataInteger(at,out error);
                if(!ok)throw new InvalidOperationException("Admitted shared-map handler refused: "+error);
                _instructionPointer=next;_nativeContexts[_nativeInputSlot].SavedResumeByte717=next;
                executed++;NativeInitializationInstructions718++;
            }
            catch{FaultNativeRestoreConstruction790();throw;}
        }
        return Stop(Sys4NativeInitializationStop718.Budget,_instructionsByOffset!.TryGetValue(_instructionPointer,out var current)?current.Opcode:0);
    }
}
}
