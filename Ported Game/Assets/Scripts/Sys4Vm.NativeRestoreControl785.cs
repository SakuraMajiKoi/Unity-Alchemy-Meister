#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool nativeRestoreVoiceResetBound785,nativeRestoreControlFaulted785;
    // Only the observed zero14908 branch is admitted: it performs no voice
    // backend cleanup/read. Present receivers require their own owner join.
    internal void BindNativeRestoreVoiceReset785(int observed14908)
    {
        RunNativeSaveInitialization718(0);
        if(VoiceTextPlaybackState.HasCanonicalSoundReceiver786||nativeRestoreVoiceResetBound785||NativeInitializationInstructions718!=0||observed14908!=0||
            VoiceTextPlaybackState.NativeField14908!=observed14908)
            throw new InvalidOperationException("Restore voice reset requires its unused observed absent-receiver branch.");
        using var execution=EnterIntegerCaptureExecution();nativeRestoreVoiceResetBound785=true;
    }
    internal Sys4NativeInitializationResult718 RunNativeRestoreControl785(int instructionLimit,int maximumEraseSpan,bool admitted=false)
    {
        if(!admitted||maximumEraseSpan<0||nativeRestoreControlFaulted785)RunNativeSaveInitialization718(instructionLimit<0?instructionLimit:0);
        if(maximumEraseSpan<0)throw new ArgumentOutOfRangeException(nameof(maximumEraseSpan));
        if(nativeRestoreControlFaulted785)throw new InvalidOperationException("Faulted restore control cannot retry.");
        using var execution=EnterIntegerCaptureExecution();int executed=0;
        Sys4NativeInitializationResult718 Stop(Sys4NativeInitializationStop718 reason,uint op)=>new(reason,executed,_instructionPointer,op);
        while(executed<instructionLimit)
        {
            var prior=RunNativeRestoreMusic784(instructionLimit-executed,maximumEraseSpan,true);executed+=prior.Executed;
            if(prior.Stop!=Sys4NativeInitializationStop718.UnadmittedOpcode)return Stop(prior.Stop,prior.Opcode);
            var at=_instructionsByOffset![_instructionPointer];int? branch=null;
            int next=checked(at.ByteOffset+4+at.ArgumentCount*8);
            bool control=at.Opcode is 0xa0 or 0x8c or 0x8f or 5;
            if(control)
            {
                int count=at.Opcode==0xa0?3:at.Opcode==5?0:1;
                if(at.ArgumentCount!=count)return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
                if(at.Opcode==5)
                {
                    if(_returnStack.Count==0)return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
                    branch=_returnStack.NativeItems[_returnStack.Count-1];
                    if(!_instructionsByOffset.ContainsKey(branch.Value))return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,at.Opcode);
                }
                else
                {
                if(at.Opcode==0x8f&&_returnStack.Count>=256)return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
                int word=-1;
                {
                    int operand=0;
                    if(at.Opcode==0xa0)
                    {
                        if(!KnownScalarRead718(at.Argument(0),out int condition))return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
                        operand=condition!=0?1:2;
                    }
                    if(!KnownScalarRead718(at.Argument(operand),out word))return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
                    if(word!=-1)branch=unchecked(0x3c+word*4);
                }
                if(!_instructionsByOffset.ContainsKey(branch??next))
                    return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,at.Opcode);
                }
            }
            else if(at.Opcode is 0x1cf or 0xb6)
            {
                if(at.ArgumentCount!=1||!KnownScalarRead718(at.Argument(0),out _))return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
                if(at.Opcode==0xb6&&(nativeRestoreSound784==null||nativeRestoreSound784.Retired729||
                    !NativeSavedSeReloadAttempted729||!ReferenceEquals(nativeRestoreSound784.Se,AudioState.NativeSavedSeManager729)))
                    return Stop(Sys4NativeInitializationStop718.UnadmittedAudio,at.Opcode);
            }
            else if(at.Opcode==0x1bf)
            {
                //4173F0: pure72098/72094 activity gate, no voice backend query.
                if(at.ArgumentCount!=0)return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            }
            else if(at.Opcode==0x1bc)
            {
                if(at.ArgumentCount!=0)return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
                bool ownedReceiver=VoiceTextPlaybackState.HasCanonicalSoundReceiver786&&nativeRestoreSound784!=null&&
                    !nativeRestoreSound784.Retired729&&VoiceTextPlaybackState.IsCanonicalSoundReceiver786(nativeRestoreSound784.PcmSound);
                if(!ownedReceiver&&(!nativeRestoreVoiceResetBound785||VoiceTextPlaybackState.NativeField14908!=0))
                    return Stop(Sys4NativeInitializationStop718.UnadmittedAudio,at.Opcode);
            }
            else return Stop(prior.Stop,prior.Opcode);
            if(!control&&!_instructionsByOffset.ContainsKey(next))return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,at.Opcode);
            try
            {
                if(control)
                {
                    // Native A0 publishes7 then0 on a taken target; existing
                    // canonical handler supplies selected-operand/stack/counters.
                    EntryControlState.SetProgress(at.Opcode==0xa0?7:at.Opcode==5?1:3);
                    if(!TryExecuteInstruction(_activeScript!,at,out int? actual,out var error))throw new InvalidOperationException(error);
                    if(actual!=branch)throw new InvalidOperationException("Restoration branch preflight/handler diverged.");
                    if(actual.HasValue){next=actual.Value;EntryControlState.SetProgress(0);}
                    if(at.Opcode is 0x8f or 5)_nativeContexts[_nativeInputSlot].NativeRestoreFlag59524=_returnStack.Count;
                }
                else
                {
                    string? error;bool ok=at.Opcode==0xb6?TryAudioInstruction(at,out error):TryVoiceTextPlaybackInstruction(at,out error);
                    if(!ok)throw new InvalidOperationException(error);
                }
                _instructionPointer=next;_nativeContexts[_nativeInputSlot].SavedResumeByte717=next;
                executed++;NativeInitializationInstructions718++;
            }
            catch{nativeRestoreControlFaulted785=true;throw;}
        }
        return Stop(Sys4NativeInitializationStop718.Budget,_instructionsByOffset!.TryGetValue(_instructionPointer,out var current)?current.Opcode:0);
    }
}
}
