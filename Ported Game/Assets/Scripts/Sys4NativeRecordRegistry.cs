#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
internal interface ISys4PreparedNativeRecordDrawHost
{
    bool IsOwnedBy(Sys4NativeGraphicsWaitState manager,Sys4NativeRecordMatrices copiedRecord);
    bool Draw(int id);
}
//484B40 ensure and4864E0 copied raw ownership. Actual setter/draw producer remains required.
internal sealed partial class Sys4NativeRecordRegistry
{
    private readonly Sys4NativeGraphicsWaitState manager;
    private readonly Dictionary<int,Sys4NativeRecordMatrices> records=new Dictionary<int,Sys4NativeRecordMatrices>();
    private readonly List<int> orderedIds=new List<int>();
    private readonly uint[] transfer=new uint[185];
    private readonly uint[] beforeDraw=new uint[185];
    private bool drawing,faulted;
    internal readonly Sys4NativeRecordMatrices CopiedRecord;
    internal readonly Sys4NativeSurfaceGeometryRegistry Surfaces;
    internal Sys4NativeRecordRegistry(Sys4NativeGraphicsWaitState manager):this(manager,null){}
    private void RequireUsable()
    {if(faulted)throw new InvalidOperationException("Native registry requires retirement after unproved draw exception/mutation.");}
    internal bool IsOwnedBy(Sys4NativeGraphicsWaitState owner)=>ReferenceEquals(manager,owner);
    internal bool CopiedDrawActive=>drawing&&!faulted;
    internal bool RotationCommandsPrepared {get;private set;}
    internal void PrepareRotationCommands()
    {
        RequireMutation();if(manager.ManagerPassActive)throw new InvalidOperationException("Native rotation preparation must precede active manager work.");
        if(RotationCommandsPrepared)return;
        Sys4NativeRotationMath.Prepare();RotationCommandsPrepared=true;
    }
    internal int StructuralRevision {get;private set;}
    internal int Count=>orderedIds.Count;
    internal int IdAt(int index)=>orderedIds[index];
    private void Insert(int id,Sys4NativeRecordMatrices record)
    {records.Add(id,record);var at=orderedIds.BinarySearch(id);orderedIds.Insert(~at,id);StructuralRevision=unchecked(StructuralRevision+1);}
    internal Sys4NativeRecordMatrices RequireExisting(int id)
    {RequireUsable();if(!records.TryGetValue(id,out var record))throw new InvalidOperationException("Native direct record lookup requires proved existing slot.");return record;}
    internal bool TryGetExisting(int id,out Sys4NativeRecordMatrices record){RequireUsable();return records.TryGetValue(id,out record!);}
    internal Sys4NativeRecordMatrices EnsureForCommand(int id)
    {
        RequireUsable();if(drawing)throw new InvalidOperationException("Native record mutation during copied draw requires separate recovery.");
        if(records.TryGetValue(id,out var record))return record;
        Sys4NativeRecordInitializer.ResetWords(transfer);record=new Sys4NativeRecordMatrices(manager,transfer);Insert(id,record);manager.MarkCommandCreated();return record;
    }
    internal void AddRetainedForSetup(int id,uint[] retainedWords)
    {
        RequireUsable();if(drawing||records.ContainsKey(id))throw new InvalidOperationException("Retained native setup requires new unbound slot.");
        Insert(id,new Sys4NativeRecordMatrices(manager,retainedWords));
    }
    private void RequireMutation()
    {RequireUsable();if(drawing)throw new InvalidOperationException("Native structural record mutation during copied draw requires separate recovery.");}
    internal void ResetForCommand()
    {RequireMutation();records.Clear();orderedIds.Clear();StructuralRevision=unchecked(StructuralRevision+1);manager.ResetRecordManager();}
    internal bool EraseForCommand(int id)
    {
        RequireMutation();if(!records.Remove(id))return false;
        orderedIds.RemoveAt(orderedIds.BinarySearch(id));StructuralRevision=unchecked(StructuralRevision+1);manager.MarkCommandCreated();return true;
    }
    internal void EraseRangeForCommand(int first,int count)
    {
        RequireMutation();if(count<=1){EraseForCommand(first);return;}
        EraseRangeForOwner(first,count);
    }
    //4843C0 is the counted range helper. Unlike opcode1F7's4202A0
    //wrapper it does not turn an empty/negative count into single-key erase.
    //The signed endpoint still uses native unchecked addition.
    internal void EraseRangeForOwner(int first,int count)
    {
        RequireMutation();
        var end=unchecked(first+count);if(first>=end)return;
        //843C0 has no per-missing-key side effects. Visit existing signed keys only.
        var at=orderedIds.BinarySearch(first);if(at<0)at=~at;
        var stop=at;while(stop<orderedIds.Count&&orderedIds[stop]<end)stop++;
        if(stop==at)return;
        for(var n=at;n<stop;n++)records.Remove(orderedIds[n]);
        orderedIds.RemoveRange(at,stop-at);StructuralRevision=unchecked(StructuralRevision+1);manager.MarkCommandCreated();
    }
    internal int QueryActiveSource(int id)
    {
        RequireUsable();return records.TryGetValue(id,out var record)&&(record.Word(0)&1)!=0?unchecked((int)record.Word(4)):-1;
    }
    // 42B010 reads VM+4AF9C+source*20 without an index guard. For source=-1
    // this aliases VM+4AF88, within the SAME copied raw record whose base is
    // VM+4ACB4 (40DF12/410AC6): offset2D4. Read its current word, never a
    // fabricated missing-source default. Other out-of-bank aliases unadmitted.
    internal bool TryReadSourceIdentity945(int source,out int identity)
    {
        RequireUsable();
        if(source==-1){identity=unchecked((int)CopiedRecord.Word(0x2D4));return true;}
        return Surfaces.TryReadResourceIdentity(source,out identity);
    }
    internal uint QueryColor(int id)
    {RequireUsable();return records.TryGetValue(id,out var record)?record.Word(0x60):0xffffffffu;}
    internal void ReadVector(int id,bool position,out uint x,out uint y,out uint z)
    {
        RequireUsable();x=y=z=0;if(!records.TryGetValue(id,out var record))return;
        var at=position?0x24:0x18;x=record.Word(at);y=record.Word(at+4);z=record.Word(at+8);
    }
    //00484510 (0x227): current axis+1EC..1F4 and degrees+204 of an existing record;004522B0 creates nothing and the active bit is not tested.
    internal bool TryReadRotation(int id,out uint x,out uint y,out uint z,out uint degrees)
    {
        x=y=z=degrees=0;if(!TryGetExisting(id,out var record))return false;
        x=record.Word(0x1ec);y=record.Word(0x1f0);z=record.Word(0x1f4);degrees=record.Word(0x204);return true;
    }
    internal bool CopyForCommand(int source,int destination)
    {
        RequireMutation();if(!records.TryGetValue(source,out var record))return false;
        var target=EnsureForCommand(destination);record.CopyWordsTo(transfer);target.RestoreRetainedWords(transfer);
        manager.MarkCommandCreated();return true;
    }
    internal void SwapForCommand(int first,int second)
    {
        RequireMutation();var hasFirst=records.TryGetValue(first,out var a);var hasSecond=records.TryGetValue(second,out var b);
        if(hasFirst&&hasSecond)
        {
            a!.CopyWordsTo(transfer);b!.CopyWordsTo(beforeDraw);
            a.RestoreRetainedWords(beforeDraw);b.RestoreRetainedWords(transfer);
        }
        else if(hasFirst||hasSecond)
        {
            var from=hasFirst?first:second;var to=hasFirst?second:first;
            (hasFirst?a:b)!.CopyWordsTo(transfer);
            // Native inserts a payload copy; never rekeys the managed record object.
            Insert(to,new Sys4NativeRecordMatrices(manager,transfer));EraseForCommand(from);
        }
        manager.MarkCommandCreated();
    }
    internal bool DrawCopied(int id,ISys4PreparedNativeRecordDrawHost host)
    {
        RequireUsable();if(drawing)throw new InvalidOperationException("Native copied record draw cannot reenter.");
        if(host==null||!host.IsOwnedBy(manager,CopiedRecord))throw new InvalidOperationException("Native copied draw requires matching manager/record host.");
        var stored=RequireExisting(id);if((stored.Word(0)&1)==0)return false;
        stored.CopyWordsTo(transfer);Array.Copy(transfer,beforeDraw,185);CopiedRecord.RestoreRetainedWords(transfer);drawing=true;
        try
        {
            // Native ignores47DAC0 boolean, then resolves slot again and copies185 back.
            var result=host.Draw(id);
            if(!RequireExisting(id).RetainedWordsEqual(beforeDraw))throw new InvalidOperationException("Native registry mutation during copied draw requires separate recovery.");
            CopiedRecord.CopyWordsTo(transfer);RequireExisting(id).RestoreRetainedWords(transfer);return result;
        }
        catch{faulted=true;throw;}
        finally{drawing=false;}
    }
}
}
