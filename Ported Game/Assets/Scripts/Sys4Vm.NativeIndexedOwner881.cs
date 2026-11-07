#nullable enable
using System;
namespace Kamidori.Scripting
{
// Successful reset contract only:41F980 ->407840. Native buffer contents are
// undefined after allocation; CLR zero bytes never become known native words.
// Sibling operations/growth and native allocation failures remain unadmitted.
internal sealed class Sys4NativeIndexedIntegerOwner881
{
    internal const int InitialBound=256; //407840+4/+8;1024-byte buffer request.
    private int[]? buffer=new int[InitialBound];
    private bool[]? known=new bool[InitialBound];
    internal int Bound4=>InitialBound;
    internal int Increment8=>InitialBound;
    internal int Top10=>-1; //407840 writesFFFFFFFF;reset has no inserted cells.
    internal bool Retired{get;private set;}
    internal bool TryReadBuffer(int cell,out int value)
    {
        if(Retired)throw new InvalidOperationException("Indexed owner is retired.");
        if((uint)cell>=InitialBound)throw new ArgumentOutOfRangeException(nameof(cell));
        value=0;if(!known![cell])return false;value=buffer![cell];return true;
    }
    internal void Retire(){if(Retired)return;buffer=null;known=null;Retired=true;}
}
public sealed partial class Sys4Vm
{
    private readonly Sys4NativeIndexedIntegerOwner881?[] nativeIndexedOwners881=new Sys4NativeIndexedIntegerOwner881?[11]; //41F9CA unsigned<=10.
    private bool nativeIndexedOwnersRetired881;
    internal int NativeIndexedOwnerResets881{get;private set;}
    internal Sys4NativeIndexedIntegerOwner881? ReadNativeIndexedOwner881(int index)
    {
        if((uint)index>=nativeIndexedOwners881.Length)throw new ArgumentOutOfRangeException(nameof(index));
        return nativeIndexedOwners881[index]; //null means no managed owner established.
    }
    internal void RetireNativeIndexedOwners881()
    {
        if(nativeIndexedOwnersRetired881)return;
        foreach(var owner in nativeIndexedOwners881)owner?.Retire();
        nativeIndexedOwnersRetired881=true;
    }
    private bool TryResetNativeIndexedOwner881(Sys4Instruction instruction,out string? error)
    {
        error=null;
        if(instruction.ArgumentCount!=1){error="Indexed owner reset requires one operand.";return false;}
        if(nativeIndexedOwnersRetired881){error="Indexed owner bank is retired.";return false;}
        EntryControlState.SetProgress(3); //41F9B4 precedes the single4198D0read.
        int index=Read(instruction.Argument(0),out error);if(error!=null)return false;
        if((uint)index>=nativeIndexedOwners881.Length){error="Indexed owner reset is outside native0..10.";return false;}
        //Native destroys the previous owner before allocating/publishing a new
        //one. Clear the retired reference before a possible allocation failure.
        nativeIndexedOwners881[index]?.Retire();nativeIndexedOwners881[index]=null;
        nativeIndexedOwners881[index]=new Sys4NativeIndexedIntegerOwner881();
        NativeIndexedOwnerResets881++;return true;
    }
}
}
