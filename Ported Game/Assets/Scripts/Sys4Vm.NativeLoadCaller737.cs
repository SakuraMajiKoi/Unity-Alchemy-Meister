#nullable enable
using System;
using System.Threading;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    // Diagnostic observation while ManagedInstruction holds the execution
    // lease. EnterOwnerCapture would incorrectly attempt a second lease here.
    // This never samples a backend, a clock or a voice, and grants no load permit.
    internal Sys4NativeBgmFadeManager.Snapshot730 CaptureNativeLoadCaller737(Sys4Script source,Sys4Instruction instruction)
    {
        if(!ReferenceEquals(Thread.CurrentThread,integerCaptureThread)||
            Volatile.Read(ref integerCaptureExecution)<=0||
            !IsExecutingScript(source)||_instructionsByOffset==null||
            !_instructionsByOffset.TryGetValue(_instructionPointer,out var current)||!ReferenceEquals(current,instruction)||
            instruction.Opcode!=0x1a1||instruction.ByteOffset!=0x2d28||instruction.ArgumentCount!=2||
            instruction.Argument(0).Type!=9||instruction.Argument(0).RawValue!=4||
            instruction.Argument(1).Type!=9||instruction.Argument(1).RawValue!=0x13b)
            throw new InvalidOperationException("Caller observation requires the owning execution thread at the pinned pre-load instruction.");
        return AudioState.CaptureNativeLoadCaller737();
    }
}
}
