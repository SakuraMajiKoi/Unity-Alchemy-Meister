#nullable enable
using System;

namespace Kamidori.Scripting
{
//Owned input snapshot, not an independently mutable gameplay registry. Native
//40FAA0 copies these rows/copy/scalars before publishing CALLBACK_LOAD.
internal sealed class Sys4NativeSavedRecords723
{
    internal const int RecordWords=0x2e4/sizeof(uint);
    private readonly int[] ids;
    private readonly uint[][] rows;
    private readonly uint[] copied;
    private readonly byte[] tail;
    internal readonly uint Manager4ACAC,Manager4ACB0;
    internal readonly int SnapshotBytes;
    internal int Count=>ids.Length;
    private Sys4NativeSavedRecords723(Sys4NativeSavedPresentation710 input,int bytes)
    {
        ids=new int[input.Records.Length];rows=new uint[ids.Length][];
        for(int n=0;n<ids.Length;n++){ids[n]=input.Records[n].Id;rows[n]=input.Records[n].CopyWords();}
        copied=new uint[RecordWords];for(int n=0;n<copied.Length;n++)copied[n]=Sys4NativeSaveContainer710.U(input.CopiedRecord.Span,n*sizeof(uint));
        tail=input.AllocationTail.ToArray();Manager4ACAC=input.Manager4ACAC;Manager4ACB0=input.Manager4ACB0;SnapshotBytes=bytes;
    }
    internal static Sys4NativeSavedRecords723 Prepare(Sys4NativeSaveSlot710 slot,int maximumBytes)
    {
        if(slot==null)throw new ArgumentNullException(nameof(slot));
        if(maximumBytes<0)throw new ArgumentOutOfRangeException(nameof(maximumBytes));
        long minimum=(long)slot.RecordCount*(sizeof(int)+RecordWords*sizeof(uint))+RecordWords*sizeof(uint)+2*sizeof(uint);
        if(minimum>maximumBytes)throw new ArgumentOutOfRangeException(nameof(maximumBytes),"Saved record snapshot exceeds byte budget.");
        var input=Sys4NativeSavedPresentation710.Read(slot);long total=minimum+input.AllocationTail.Length;
        if(total>maximumBytes)throw new ArgumentOutOfRangeException(nameof(maximumBytes),"Saved record tail exceeds byte budget.");
        return new Sys4NativeSavedRecords723(input,checked((int)total));
    }
    internal int IdAt(int index)=>ids[index];
    internal void CopyRow(int index,Span<uint> destination)
    {if(destination.Length!=RecordWords)throw new ArgumentException("Complete native row required.");rows[index].AsSpan().CopyTo(destination);}
    internal void CopyCopiedRecord(Span<uint> destination)
    {if(destination.Length!=RecordWords)throw new ArgumentException("Complete native copied record required.");copied.AsSpan().CopyTo(destination);}
    internal byte[] CopyOpaqueTail()=>tail.AsSpan().ToArray();
}

internal sealed class Sys4NativeSavedRecordGraph723
{
    internal readonly Sys4NativeGraphicsWaitState Manager;
    internal readonly Sys4NativeRecordRegistry Registry;
    internal readonly Sys4NativeSavedRecords723 Input;
    internal bool DirtyKnown {get;private set;}
    internal Sys4NativeSavedRecordGraph723(Sys4TransitionState state,Sys4NativeSavedRecords723 input)
    {
        Input=input;Manager=new Sys4NativeGraphicsWaitState(state);
        Registry=Sys4NativeRecordRegistry.CreateNativeSaved723(Manager,input);
        Registry.Surfaces.InitializeFreshNativeOwnership();
    }
    internal bool CanMutate=>Registry.NativeSavedRecordSetBound723&&!Manager.ManagerPassActive&&!Registry.CopiedDrawActive;
    internal void Erase(int first,int count)
    {
        if(!CanMutate)throw new InvalidOperationException("Saved record initialization requires inactive owned registry.");
        int before=Registry.Count;Registry.EraseRangeForCommand(first,count);
        if(Registry.Count!=before)DirtyKnown=true; //4843A6 writes1 only on a hit.
    }
}
}
