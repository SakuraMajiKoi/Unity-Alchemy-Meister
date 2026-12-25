#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool nativeRestoreStateFaulted786;
    internal Sys4NativeInitializationResult718 RunNativeRestoreState786(int instructionLimit,int maximumEraseSpan,bool admitted=false)
    {
        if(!admitted||maximumEraseSpan<0||nativeRestoreStateFaulted786)RunNativeSaveInitialization718(instructionLimit<0?instructionLimit:0);
        if(maximumEraseSpan<0)throw new ArgumentOutOfRangeException(nameof(maximumEraseSpan));
        if(nativeRestoreStateFaulted786)throw new InvalidOperationException("Faulted restore state cannot retry.");
        using var execution=EnterIntegerCaptureExecution();int executed=0;
        Sys4NativeInitializationResult718 Stop(Sys4NativeInitializationStop718 reason,uint op)=>new(reason,executed,_instructionPointer,op);
        while(executed<instructionLimit)
        {
            var prior=RunNativeRestoreControl785(instructionLimit-executed,maximumEraseSpan,true);executed+=prior.Executed;
            if(prior.Stop!=Sys4NativeInitializationStop718.UnadmittedOpcode||prior.Opcode is not (0x1bb or 0x80 or 0x1ad or 0x137 or 0x131 or 0x1b6 or 0x19a or 0x1cb or 0x243 or 0x101 or 0x19c or 0x258 or 0x259 or 0x7b or 0x90 or 0x97 or 0x93 or 0x94))return Stop(prior.Stop,prior.Opcode);
            var at=_instructionsByOffset![_instructionPointer];
            int count=at.Opcode is 0x1ad or 0x243 or 0x101 or 0x19c or 0x259 or 0x93 or 0x94?0:at.Opcode==0x90?7:at.Opcode==0x97?5:at.Opcode is 0x258 or 0x7b?2:1;
            if(at.ArgumentCount!=count)
                return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            if(at.Opcode==0x101&&(_nativeInputCallbacks==null||_nativeInputHost==null))return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            if(at.Opcode==0x19c&&(!NativeRestoreMessageCloseKnown884||!NativeRestoreSkipSettingsKnown719||!NativeRestoreMessageResetKnown721))
                return Stop(Sys4NativeInitializationStop718.UnadmittedConfiguration,at.Opcode);
            if(at.Opcode==0x258&&(!KnownScalarRead718(at.Argument(1),out _)||!KnownScalarRead718(at.Argument(0),out _)))
                return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            if(at.Opcode==0x7b&&(!KnownScalarRead718(at.Argument(0),out _)||!KnownScalarRead718(at.Argument(1),out _)))
                return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            if(at.Opcode is 0x90 or 0x97)
            {
                for(int n=0;n<count;n++)if(!KnownScalarRead718(at.Argument(n),out int value)||at.Opcode==0x90&&n>=4&&!IsStoredTargetValid(value,out _))
                    return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            }
            if(at.Opcode is 0x90 or 0x97 or 0x93 or 0x94&&(!NativeRestoreMouseResetKnown886||at.Opcode==0x94&&!NativeRestorePointerKnown886))
                return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            if(at.Opcode is 0x131 or 0x1b6 or 0x19a or 0x1cb)
            {
                bool known=at.Opcode==0x131?NativeRestoreMessageAlphaKnown882:at.Opcode==0x1b6?NativeRestoreHost59390Known883:
                    at.Opcode==0x19a?NativeRestoreSkipSettingsKnown719:TextState.Configuration720.RestoreReadTextSkipKnown;
                if(!known)return Stop(Sys4NativeInitializationStop718.UnadmittedConfiguration,at.Opcode);
                if(!KnownScalarDestination718(at.Argument(0)))return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            }
            else if(count==1&&(!KnownScalarRead718(at.Argument(0),out int value)||at.Opcode==0x1bb&&value is not (0 or 1)||at.Opcode==0x137&&(uint)value>10))
                return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            int next=checked(at.ByteOffset+4+count*8);
            if(!_instructionsByOffset.ContainsKey(next))return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,at.Opcode);
            try
            {
                string? error;
                if(at.Opcode is 0x90 or 0x97 or 0x93 or 0x94)EntryControlState.SetProgress(1+2*count);
                bool ok=at.Opcode is 0x90 or 0x97 or 0x93 or 0x94?TryMouseRegionInstruction(at,out error):
                    at.Opcode==0x101?TryInputCallbackInstruction(at,out _,out error):at.Opcode==0x19c?TryMessageControlLifecycle(at,out error):
                    at.Opcode is 0x258 or 0x259?TrySceneSlotInstruction(at,out error):
                    at.Opcode==0x1b6?TryNativeField59390Instruction(at,out error):at.Opcode==0x19a?TryReadMouseRegionControlInstruction(at,out error):
                    at.Opcode==0x1cb?TryReadTextSkipConfigurationInstruction(at,out error):at.Opcode==0x243?TrySceneAuxiliaryInstruction(at,out error):
                    at.Opcode==0x131?TryGetMessageWindowAlpha(at,out error):at.Opcode==0x137?TryResetNativeIndexedOwner881(at,out error):at.Opcode is 0x1ad or 0x7b?TryEntryControlInstruction(at,out _,out error):
                    at.Opcode==0x1bb?TryNativeAdvHistoryFlag(at,out error):TrySetInterfaceModeInstruction(at,out error);
                if(!ok)throw new InvalidOperationException(error);
                _instructionPointer=next;_nativeContexts[_nativeInputSlot].SavedResumeByte717=next;
                executed++;NativeInitializationInstructions718++;
            }
            catch{nativeRestoreStateFaulted786=true;throw;}
        }
        return Stop(Sys4NativeInitializationStop718.Budget,_instructionsByOffset!.TryGetValue(_instructionPointer,out var current)?current.Opcode:0);
    }
}
}
