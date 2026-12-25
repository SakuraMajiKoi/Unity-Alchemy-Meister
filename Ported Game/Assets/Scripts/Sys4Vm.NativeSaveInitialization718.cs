#nullable enable
using System;

namespace Kamidori.Scripting
{
internal enum Sys4NativeInitializationStop718
{
    Budget, UnadmittedOpcode, UnadmittedOperand, NativeFaultBoundary, UnadmittedContinuation,
    ReturnBoundary, MarkerBoundary, UnadmittedConfiguration, UnadmittedGraphics,
    UnadmittedRecordOwner, UnadmittedRecordRange, UnadmittedAudio, SequenceComplete806
}
internal readonly struct Sys4NativeInitializationResult718
{
    internal readonly Sys4NativeInitializationStop718 Stop;
    internal readonly int Executed,ByteOffset;
    internal readonly uint Opcode;
    internal Sys4NativeInitializationResult718(Sys4NativeInitializationStop718 stop,int executed,int at,uint opcode)
    {Stop=stop;Executed=executed;ByteOffset=at;Opcode=opcode;}
}
public sealed partial class Sys4Vm
{
    internal long NativeInitializationInstructions718 {get;private set;}

    //Explicit restoration-only admission, not StepFrame or a normal executor.
    //Only effect-free direct scalar reads and known existing destinations are
    //admitted. No source lookup, event, host/manager/input/audio/clock pass,
    //pointer/vector/conversion operation, control transfer or adoption runs.
    // 968: the layers above (719-723, 784-790) descend through one another for every run of plain integer instructions and each asked
    // this same admission again on unchanged state. A layer called from another layer's loop is `admitted`: the caller holds the lease, and
    // the innermost call below still makes the whole admission before the first instruction. A layer that is about to refuse for its own
    // reason asks first, so the refusal that is reported stays the same one.
    internal Sys4NativeInitializationResult718 RunNativeSaveInitialization718(int instructionLimit)
    {
        if(nativeRestoreSourceFaulted787)throw new InvalidOperationException("Faulted restored source owner cannot execute.");
        bool auxiliary=false; // without an external frame it is never active
        if(!nativeSaveCandidateIncomplete712||PendingNativeLoad713==null||
            !ReferenceEquals(System.Threading.Thread.CurrentThread,integerCaptureThread)||
            _activeScript==null||_instructionsByOffset==null||_externalFrames.Count!=0&&!(auxiliary=NativeRestoreAuxiliaryActive791())||
            !_activeNativeContextId.HasValue||_activeNativeContextId.Value!=_nativeInputSlot||
            !_nativeContexts.TryGetValue(_nativeInputSlot,out var context)||
            !ReferenceEquals(_activeScript,context.Resolved.Script)||
            !ReferenceEquals(_localIntegers,context.LocalIntegers)||
            !ReferenceEquals(_returnStack,context.ReturnStack)||
            !ReferenceEquals(EntryControlState,context.EntryControlState))
            throw new InvalidOperationException("Restoration initialization requires its owned blocked source/context.");
        if(NativeSavedCallbackStaged717)
        {
            if(PendingNativeLoad713.CurrentPhase!=Sys4NativeLoadSequence713.Phase.Callback||
                _nativeInputSlot!=0||context.NativeLoadParent57FEC!=-11||NativeSavedCallbackLocals717==null)
                throw new InvalidOperationException("Restoration callback initialization phase differs.");
        }
        else if(!auxiliary&&(!nativeSavedActivation717.HasValue||!PendingNativeLoad713.IsCurrentActivation(nativeSavedActivation717.Value)||
            !ReferenceEquals(_localIntegers,nativeSavedActivation717.Value.Frame.Owner.LocalIntegers)||
            !ReferenceEquals(_returnStack,nativeSavedActivation717.Value.Frame.Owner.Returns)||
            !ReferenceEquals(EntryControlState,nativeSavedActivation717.Value.Frame.LocalBanks714!.Entry)))
            throw new InvalidOperationException("Restoration saved-frame initialization phase differs.");
        if(instructionLimit<0)throw new ArgumentOutOfRangeException(nameof(instructionLimit));
        using var execution=EnterIntegerCaptureExecution();
        int executed=0;
        Sys4NativeInitializationResult718 Stop(Sys4NativeInitializationStop718 reason,uint opcode)=>
            new(reason,executed,_instructionPointer,opcode);
        while(executed<instructionLimit)
        {
            if(!_instructionsByOffset.TryGetValue(_instructionPointer,out var instruction))
                return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,0);
            if(instruction.Opcode==2)return Stop(Sys4NativeInitializationStop718.ReturnBoundary,2);
            if(instruction.Opcode==0xae)return Stop(Sys4NativeInitializationStop718.MarkerBoundary,0xae);
            if(instruction.Opcode<0x50||instruction.Opcode>0x5f)
                return Stop(Sys4NativeInitializationStop718.UnadmittedOpcode,instruction.Opcode);
            int count=instruction.Opcode==0x55?2:3;
            if(instruction.ArgumentCount!=count||!KnownScalarDestination718(instruction.Argument(0)))
                return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,instruction.Opcode);
            //The native binary reader order is3,2. All admitted reads here are
            //side-effect-free; the shared managed value handler may reread them.
            int right=0;
            if(count==3&&!KnownScalarRead718(instruction.Argument(2),out right))
                return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,instruction.Opcode);
            if(!KnownScalarRead718(instruction.Argument(1),out int left))
                return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,instruction.Opcode);
            if(instruction.Opcode is 0x53 or 0x54&&
                (right==0||left==int.MinValue&&right==-1))
                return Stop(Sys4NativeInitializationStop718.NativeFaultBoundary,instruction.Opcode);
            int next=checked(instruction.ByteOffset+4+count*8);
            if(!_instructionsByOffset.ContainsKey(next))
                return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,instruction.Opcode);
            //4273C0 assignment marker5; other050–05F markers7. Preflight
            //does not emulate a native fault: unsupported routes stop BEFORE
            //the instruction, including before this progress write.
            EntryControlState.SetProgress(count==2?5:7);
            if(!TryExecuteIntegerKernel(_activeScript,instruction,out var error))
                throw new InvalidOperationException("Admitted scalar initialization handler refused: "+error);
            _instructionPointer=next;context.SavedResumeByte717=next;
            executed++;NativeInitializationInstructions718++;
        }
        uint stopped=_instructionsByOffset.TryGetValue(_instructionPointer,out var current)?current.Opcode:0;
        return Stop(Sys4NativeInitializationStop718.Budget,stopped);
    }

    private bool KnownScalarDestination718(Sys4Argument argument)=>argument.Type switch
    {
        3=>_globalIntegers.TryGetValue(argument.RawValue,out _),
        9=>_localIntegers.TryGetValue(argument.RawValue,out _),
        12=>TryKnownNativeLocalPointer792(argument,out _),
        _=>false
    };
    private bool KnownScalarRead718(Sys4Argument argument,out int value)
    {
        if(argument.Type==0){value=unchecked((int)argument.RawValue);return true;}
        if(argument.Type==3)return _globalIntegers.TryGetValue(argument.RawValue,out value);
        if(argument.Type==9)return _localIntegers.TryGetValue(argument.RawValue,out value);
        if(argument.Type==12&&TryKnownNativeLocalPointer792(argument,out var pointer))
            return (pointer.IsGlobal?_globalIntegers:_localIntegers).TryGetValue(pointer.Index,out value);
        value=0;return false;
    }
}
}
