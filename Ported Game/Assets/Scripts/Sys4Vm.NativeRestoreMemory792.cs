#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    // Each entered source has a fresh local pointer bank, including saved
    // sources. Only authored address assignments are known; saved/global raw
    // pointer words remain unadmitted and raw zero never becomes cell zero.
    private bool TryNativeRestoreLocalBank807(out Sys4NativeLocalBanks714 local)
    {
        local=null!;
        if(NativeRestoreAuxiliaryActive791())local=restoreAuxiliary791.Peek().Locals;
        else if(NativeSavedCallbackStaged717)local=NativeSavedCallbackLocals717!;
        else if(nativeSavedActivation717.HasValue&&PendingNativeLoad713!=null&&PendingNativeLoad713.IsCurrentActivation(nativeSavedActivation717.Value))
            local=nativeSavedActivation717.Value.Frame.LocalBanks714!;
        return local!=null&&ReferenceEquals(local.IntegerPointers,_localIntegerPointers)&&ReferenceEquals(local.StringPointers,_localStringPointers)&&ReferenceEquals(local.Entry,EntryControlState);
    }
    private bool TryKnownNativeLocalPointer792(Sys4Argument argument,out Sys4IntegerAddress address)
    {
        address=default;
        return argument.Type==12&&TryNativeRestoreLocalBank807(out var local)&&
            argument.RawValue<(uint)local.Count(3)&&
            _localIntegerPointers.TryGetValue(argument.RawValue,out address)&&
            (address.IsGlobal?_globalIntegers:_localIntegers).TryGetValue(address.Index,out _);
    }
    private bool TryKnownNativeAddress792(Sys4Argument argument,out Sys4IntegerAddress address)
    {
        address=default;
        if(argument.Type==12)return TryKnownNativeLocalPointer792(argument,out address);
        if(argument.Type is not (3 or 9)||!KnownScalarDestination718(argument))return false;
        address=new Sys4IntegerAddress(argument.Type==3,argument.RawValue);return true;
    }
    private bool TryKnownNativeStringAddress811(Sys4Argument argument,out Sys4StringAddress address)
    {
        address=default;
        if(argument.Type is 5 or 11)address=new Sys4StringAddress(argument.Type==5,argument.RawValue);
        else if(argument.Type!=14||!TryNativeRestoreLocalBank807(out var local)||argument.RawValue>=(uint)local.Count(5)||
            !_localStringPointers.TryGetValue(argument.RawValue,out address))return false;
        return (address.IsGlobal?_globalStrings:_localStrings).ContainsKey(address.Index);
    }
    private bool KnownNativeRestoreText811(Sys4Argument argument)=>argument.Type==2?
        _activeScript!.TryGetDataString(argument.RawValue,out _):TryKnownNativeStringAddress811(argument,out _);
    // Executes one preflighted memory/string operation. Its caller resumes the
    // existing scalar/control chain between operations; no second VM dispatch.
    private Sys4NativeInitializationResult718 RunNativeRestoreMemory792(int instructions,int maximumSpan)
    {
        var at=_instructionsByOffset![_instructionPointer];
        Sys4NativeInitializationResult718 Refuse(Sys4NativeInitializationStop718 stop)=>new(stop,0,_instructionPointer,at.Opcode);
        if(instructions==0)return Refuse(Sys4NativeInitializationStop718.Budget);
        int count=at.Opcode==0x12c?5:at.Opcode==0x12f?4:at.Opcode is 0x61 or 0x1b0 or 0x13f or 0x2d8?3:at.Opcode is 0x1a5 or 0x1cb?1:2;
        if(at.ArgumentCount!=count)return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        int next=checked(at.ByteOffset+4+count*8);
        if(!_instructionsByOffset.ContainsKey(next))return Refuse(Sys4NativeInitializationStop718.UnadmittedContinuation);
        if(at.Opcode==0x63)
        {
            if(!TryNativeRestoreLocalBank807(out var local))return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
            var destination=at.Argument(0);var source=at.Argument(1);
            bool known=source.Type is 5 or 11 or 14?
                destination.Type==14&&destination.RawValue<(uint)local.Count(5)&&TryKnownNativeStringAddress811(source,out _):
                destination.Type==12&&destination.RawValue<(uint)local.Count(3)&&TryKnownNativeAddress792(source,out _);
            if(!known)return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        }
        else if(at.Opcode==0x2d8)
        {
            if(!TryKnownNativeAddress792(at.Argument(0),out var address)||!KnownScalarRead718(at.Argument(1),out _)||
                !KnownScalarRead718(at.Argument(2),out int length)||length<0||length>maximumSpan)
                return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
            var cells=address.IsGlobal?_globalIntegers:_localIntegers;
            for(int index=0;index<length;index++)if(!cells.TryGetValue(address.Offset(index).Index,out _))return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        }
        else if(at.Opcode==0x12f)
        {
            if(!KnownScalarRead718(at.Argument(3),out int length)||length<0||length>maximumSpan||
                !TryKnownNativeAddress792(at.Argument(0),out var output)||!TryKnownNativeAddress792(at.Argument(1),out var first)||
                !TryKnownNativeAddress792(at.Argument(2),out var second)||!SortRangesAreDisjoint(output,first,length)||!SortRangesAreDisjoint(output,second,length))
                return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
            for(int index=0;index<Math.Max(1,length);index++)
            {
                if(!(output.IsGlobal?_globalIntegers:_localIntegers).TryGetValue(output.Offset(index).Index,out _)||
                    !(first.IsGlobal?_globalIntegers:_localIntegers).TryGetValue(first.Offset(index).Index,out _)||
                    !(second.IsGlobal?_globalIntegers:_localIntegers).TryGetValue(second.Offset(index).Index,out _))
                    return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
            }
        }
        else if(at.Opcode is 0x135 or 0x136 or 0x13f)
        {
            //42A560/42A5D0/42A7F0: unsigned bit bound before the
            //side-effect-free scalar source; marker5/7 and canonical writer.
            if(!KnownScalarDestination718(at.Argument(0))||!KnownScalarRead718(at.Argument(count-1),out int bit)||(uint)bit>=32||
                !KnownScalarRead718(at.Argument(at.Opcode==0x13f?1:0),out _))
                return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        }
        else if(at.Opcode==0x1a5)
        {
            var source=at.Argument(0);
            bool readable=KnownNativeRestoreText811(source);
            if(!readable||nativeFontCommands==null)return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        }
        else if(at.Opcode==0x1a6)
        {
            //427DA0: resolve operand2,strlen>>1,write operand1. Only
            //known strings/pointers are admitted; presentation guards never
            //replace these VM values. Numeric-string conversion is not admitted.
            if(!KnownScalarDestination718(at.Argument(0))||!KnownNativeRestoreText811(at.Argument(1)))
                return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        }
        else if(at.Opcode==0x1cb)
        {
            if(!TextState.Configuration720.RestoreReadTextSkipKnown)return Refuse(Sys4NativeInitializationStop718.UnadmittedConfiguration);
            if(!KnownScalarDestination718(at.Argument(0)))return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        }
        else if(at.Opcode==0x2de)
        {
            var source=at.Argument(1);
            bool readable=KnownNativeRestoreText811(source);
            if(!KnownScalarDestination718(at.Argument(0))||!readable||nativeFontCatalogCommands==null)
                return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        }
        else if(at.Opcode==0x192)
        {
            var destination=at.Argument(0);var source=at.Argument(1);
            bool writable=TryKnownNativeStringAddress811(destination,out _);
            bool readable=KnownNativeRestoreText811(source);
            if(!writable||!readable)return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        }
        else if(at.Opcode is 0x61 or 0x12c)
        {
            var destination=at.Argument(0);
            int offset;
            if(at.Opcode==0x12c)
            {
                if(!KnownScalarRead718(at.Argument(3),out int row)||!KnownScalarRead718(at.Argument(2),out int stride)||!KnownScalarRead718(at.Argument(4),out int column))
                    return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
                offset=unchecked(row*stride+column);
            }
            else if(!KnownScalarRead718(at.Argument(2),out offset))return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
            if(!TryNativeRestoreLocalBank807(out var local))return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
            if(at.Argument(1).Type is 5 or 11 or 14)
            {
                if(destination.Type!=14||destination.RawValue>=(uint)local.Count(5)||!TryKnownNativeStringAddress811(at.Argument(1),out var basis))
                    return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
                var address=basis.Offset(offset);
                if(!(address.IsGlobal?_globalStrings:_localStrings).ContainsKey(address.Index))return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
            }
            else
            {
                if(destination.Type!=12||destination.RawValue>=(uint)local.Count(3)||!TryKnownNativeAddress792(at.Argument(1),out var basis))
                    return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
                var address=basis.Offset(offset);
                if(!(address.IsGlobal?_globalIntegers:_localIntegers).TryGetValue(address.Index,out _))return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
            }
        }
        else if(at.Opcode==0x1b0)
        {
            if(!KnownScalarRead718(at.Argument(2),out int length)||length<0||length>maximumSpan||
                !TryKnownNativeAddress792(at.Argument(0),out var source)||!TryKnownNativeAddress792(at.Argument(1),out var destination))
                return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
            if(source.IsGlobal==destination.IsGlobal&&source.Index!=destination.Index&&
                (long)source.Index<(long)destination.Index+length&&(long)destination.Index<(long)source.Index+length)
                return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand); // Native memcpy overlap remains unadmitted.
            var from=source.IsGlobal?_globalIntegers:_localIntegers;var into=destination.IsGlobal?_globalIntegers:_localIntegers;
            for(int i=0;i<length;i++)if(!from.TryGetValue(unchecked(source.Index+(uint)i),out _)||!into.TryGetValue(unchecked(destination.Index+(uint)i),out _))
                return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        }
        else if(at.Opcode==0x64)
        {
            if(!TryKnownNativeAddress792(at.Argument(0),out var address)||!KnownScalarRead718(at.Argument(1),out int word)||
                !_activeScript!.TryGetDataArray(unchecked((uint)word),out var array)||array.Values.Count>maximumSpan)
                return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
            var cells=address.IsGlobal?_globalIntegers:_localIntegers;
            for(int i=0;i<array.Values.Count;i++)if(!cells.TryGetValue(unchecked(address.Index+(uint)i),out _))return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        }
        else
        {
            if(!TryKnownNativeAddress792(at.Argument(0),out var address)||!KnownScalarRead718(at.Argument(1),out int length)||length<0||length>maximumSpan)
                return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
            var cells=address.IsGlobal?_globalIntegers:_localIntegers;
            for(int i=0;i<length;i++)if(!cells.TryGetValue(unchecked(address.Index+(uint)i),out _))return Refuse(Sys4NativeInitializationStop718.UnadmittedOperand);
        }
        try
        {
            string? error;EntryControlState.SetProgress(1+2*count);
            bool ok=at.Opcode==0x63?TryCopyIntegerPointer(at,out error):
                at.Opcode==0x2d8?TryFillIntegerBlock(at,out error):
                at.Opcode==0x12f?TrySortIndicesByPairKey(at,out error):
                at.Opcode is 0x135 or 0x136 or 0x13f?TryBitOperation(at,out error):
                at.Opcode==0x1a5?TryNativeFontSelectionInstruction(_nativeRangeRenderPass!.NativeRecordRegistry!,_activeScript!,at,out error):
                at.Opcode==0x1a6?TryTextRuntimeInstruction(_activeScript!,at,out error):
                at.Opcode==0x1cb?TryReadTextSkipConfigurationInstruction(at,out error):
                at.Opcode==0x2de?TryNativeFontCatalogInstruction(_nativeRangeRenderPass!.NativeRecordRegistry!,_activeScript!,at,out error):
                at.Opcode==0x192?TryAssignString(_activeScript!,at,out error):
                at.Opcode==0x64?TryCopyInlineIntegerArray(_activeScript!,at,out error):
                at.Opcode==0x12c?TryIndexPointer2D(at,out error):
                at.Opcode==0x1b0?TryCopyIntegerBlock(at,out error):
                at.Opcode==0x61?TryIndexPointer(at,false,out error):TryZeroIntegerBlock(at,out error);
            if(!ok)throw new InvalidOperationException("Admitted restored memory operation refused: "+error);
            _instructionPointer=next;_nativeContexts[_nativeInputSlot].SavedResumeByte717=next;NativeInitializationInstructions718++;
            return new Sys4NativeInitializationResult718(Sys4NativeInitializationStop718.Budget,1,next,_instructionsByOffset[next].Opcode);
        }
        catch{FaultNativeRestoreConstruction790();throw;}
    }
}
}
