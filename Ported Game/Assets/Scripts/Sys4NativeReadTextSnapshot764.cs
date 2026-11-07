#nullable enable
using System;
using System.Collections.Generic;
using System.IO;

namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeReadTextDb
{
    // Full observed managed state, including stale queue slots used by native
    // compaction. This does not certify native uninitialized allocation bytes.
    internal sealed class Snapshot764
    {
        private readonly (int Script,int Index,int Count)[] entries;
        private readonly Dictionary<uint,int[]> records;
        private readonly int head,count,high,cursor,compactions,growths,drained;
        internal int ScriptCount=>records.Count;
        internal int QueueCount=>count;
        internal int Capacity=>entries.Length;
        private Snapshot764(Sys4NativeReadTextDb db)
        {
            entries=((int Script,int Index,int Count)[])db.queue.Clone();
            records=new Dictionary<uint,int[]>(db.flags.Count);
            foreach(var pair in db.flags)records.Add(pair.Key,(int[])pair.Value.Clone());
            head=db.Head460;count=db.Count464;high=db.High470;cursor=db.Cursor474;
            compactions=db.CompactionCount;growths=db.GrowthCount;drained=db.DrainedCount;
        }
        internal bool Matches(Sys4NativeReadTextDb db)
        {
            if(db.Head460!=head||db.Count464!=count||db.High470!=high||db.Cursor474!=cursor||
                db.CompactionCount!=compactions||db.GrowthCount!=growths||db.DrainedCount!=drained||
                db.queue.Length!=entries.Length||db.flags.Count!=records.Count)return false;
            for(int i=0;i<entries.Length;i++)if(!db.queue[i].Equals(entries[i]))return false;
            foreach(var pair in records)
            {
                if(!db.flags.TryGetValue(pair.Key,out int[]? values)||values.Length!=pair.Value.Length)return false;
                for(int i=0;i<values.Length;i++)if(values[i]!=pair.Value[i])return false;
            }
            return true;
        }
        internal void CopyToFresh(Sys4NativeReadTextDb db)
        {
            if(db.flags.Count!=0||db.Head460!=0||db.Count464!=0||db.High470!=0||db.Cursor474!=0||
                db.CompactionCount!=0||db.GrowthCount!=0||db.DrainedCount!=0||db.queue.Length!=Growth)
                throw new InvalidOperationException("Read-text snapshot requires its fresh canonical database.");
            // Never alias snapshot/caller arrays. A partial allocation failure
            // is terminal at the VM binding gate, not a fresh retry permit.
            var restored=((int Script,int Index,int Count)[])entries.Clone();
            foreach(var pair in records)db.flags.Add(pair.Key,(int[])pair.Value.Clone());
            db.queue=restored;db.Head460=head;db.Count464=count;db.High470=high;db.Cursor474=cursor;
            db.CompactionCount=compactions;db.GrowthCount=growths;db.DrainedCount=drained;
        }
        internal static Snapshot764 Capture(Sys4NativeReadTextDb db,int maximumLogicalBytes)
        {
            if(maximumLogicalBytes<0)throw new ArgumentOutOfRangeException(nameof(maximumLogicalBytes));
            if(db.Head460<0||db.Count464<db.Head460||db.Count464>db.queue.Length||db.High470<0||db.High470>db.Count464)
                throw new InvalidDataException("Invalid observed read-text queue geometry.");
            // Host logical budget: queue triples, keys/array lengths and nine
            // scalar/count words. CLR collection/object overhead is excluded.
            long bytes=(long)db.queue.Length*3*sizeof(int)+(long)db.flags.Count*2*sizeof(int)+9*sizeof(int);
            foreach(var pair in db.flags)bytes+=(long)pair.Value.Length*sizeof(int);
            if(bytes>maximumLogicalBytes)throw new InvalidDataException("Read-text snapshot exceeds its logical byte budget.");
            return new Snapshot764(db);
        }
    }
    internal Snapshot764 Capture764(int maximumLogicalBytes)=>Snapshot764.Capture(this,maximumLogicalBytes);
}
}
