#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool nativeInitialRootRunKnown;
    private int nativeInitialRootRun5927C;
    //413E50 writes5927C=1 before the first root is loaded. Engine lifetime, not a script global.
    internal void InitializeNativeInitialRootRun()
    {
        if(nativeInitialRootRunKnown||_nativeInputCallbacks==null||_nativeInputSlot!=0||_cumulativeExecuted!=0||_externalFrames.Count!=0||_activeNativeContextId.HasValue||EngineResetRequested)
            throw new InvalidOperationException("Pristine native engine entry owner required.");
        nativeInitialRootRun5927C=1;nativeInitialRootRunKnown=true;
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
