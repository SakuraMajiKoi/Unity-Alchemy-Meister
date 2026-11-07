#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool nativeInitialRootRunKnown;
    private int nativeInitialRootRun5927C;
    //413E50 writes5927C=1 before the first root is loaded. Engine lifetime, not a script global.
    // 667: value 0 is the post-0x009 restart (00423B90 clears VM+5927C); fresh process start is 1.
    internal void InitializeNativeInitialRootRun(int value=1)
    {
        if(nativeInitialRootRunKnown||_nativeInputCallbacks==null||_nativeInputSlot!=0||_cumulativeExecuted!=0||_externalFrames.Count!=0||_activeNativeContextId.HasValue||EngineResetRequested)
            throw new InvalidOperationException("Pristine native engine entry owner required.");
        if(value is not (0 or 1))throw new ArgumentOutOfRangeException(nameof(value));nativeInitialRootRun5927C=value;nativeInitialRootRunKnown=true;
    }
    internal bool TryReadNativeInitialRootRun(out int value){value=nativeInitialRootRun5927C;return nativeInitialRootRunKnown;}
    private bool TryNativeInitialRootRunInstruction(Sys4Instruction instruction,out string? error)
    {
        error=null;
        if(instruction.ArgumentCount!=1){error="Native initial-root-run query expects one output.";return false;}
        if(!nativeInitialRootRunKnown)return false;
        EntryControlState.SetProgress(3);
        return TryWrite(instruction.Argument(0),nativeInitialRootRun5927C,ref error);
    }
}
}
