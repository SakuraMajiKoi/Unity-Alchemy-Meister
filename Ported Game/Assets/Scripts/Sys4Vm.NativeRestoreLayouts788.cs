#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool nativeRestoreLayoutsFaulted788;
    internal Sys4NativeInitializationResult718 RunNativeRestoreLayouts788(int instructionLimit,int maximumEraseSpan)
    {
        RunNativeSaveInitialization718(instructionLimit<0?instructionLimit:0);
        if(maximumEraseSpan<0)throw new ArgumentOutOfRangeException(nameof(maximumEraseSpan));
        if(nativeRestoreLayoutsFaulted788)throw new InvalidOperationException("Faulted restored layout cannot retry.");
        using var execution=EnterIntegerCaptureExecution();int executed=0;
        Sys4NativeInitializationResult718 Stop(Sys4NativeInitializationStop718 reason,uint op)=>new(reason,executed,_instructionPointer,op);
        while(executed<instructionLimit)
        {
            var prior=RunNativeRestoreState786(instructionLimit-executed,maximumEraseSpan);executed+=prior.Executed;
            if(prior.Stop!=Sys4NativeInitializationStop718.UnadmittedOpcode||prior.Opcode is not (0x21b or 0x70 or 0x71 or 0x85))return Stop(prior.Stop,prior.Opcode);
            var at=_instructionsByOffset![_instructionPointer];int count=at.Opcode==0x70?5:at.Opcode==0x85?0:1;
            if(at.ArgumentCount!=count)return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            var values=new int[count];
            for(int i=count-1;i>=0;i--)if(!KnownScalarRead718(at.Argument(i),out values[i]))return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            int next=checked(at.ByteOffset+4+count*8);
            if(!_instructionsByOffset.ContainsKey(next))return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,at.Opcode);
            if(at.Opcode!=0x21b)
            {
                if(!NativeRestoreCallerBound788||nativeAdvLayouts==null||!nativeAdvLayouts.FreshBlockOwnership||
                    _nativeRangeRenderPass?.NativeRecordRegistry==null||_nativeInputCallbacks==null||_nativeInputShadowInvalid)
                    return Stop(Sys4NativeInitializationStop718.UnadmittedGraphics,at.Opcode);
                if(at.Opcode==0x85)
                {
                    if(nativeAdvLayouts.TextHistoryCount!=0)return Stop(Sys4NativeInitializationStop718.UnadmittedGraphics,at.Opcode);
                }
                else
                {
                    int slot=values[0]==0?nativeAdvLayouts.CurrentSlot:values[0];
                    if((uint)slot>=10||at.Opcode==0x70&&(values[1]<=0||values[2]<=0||values[1]>=8388608||values[2]>=8388608))
                        return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
                }
            }
            try
            {
                if(at.Opcode==0x85)
                {EntryControlState.SetProgress(1);nativeAdvLayouts!.ClearEmptyTextHistory811();RenderQueueCommitCount++;}
                else
                {
                    string? error;bool ok=at.Opcode==0x21b?TrySceneControlInstruction(at,out error):
                        at.Opcode==0x70?TryNativeAdvLayout(at,out error):TryNativeAdvReset(at,out error);
                    if(!ok)throw new InvalidOperationException("Admitted restore layout refused: "+error);
                }
                _instructionPointer=next;_nativeContexts[_nativeInputSlot].SavedResumeByte717=next;
                executed++;NativeInitializationInstructions718++;
            }
            catch{nativeRestoreLayoutsFaulted788=true;FaultNativeRestoreConstruction790();throw;}
        }
        return Stop(Sys4NativeInitializationStop718.Budget,_instructionsByOffset!.TryGetValue(_instructionPointer,out var current)?current.Opcode:0);
    }
}
}
