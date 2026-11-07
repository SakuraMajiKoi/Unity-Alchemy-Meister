#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
//VM+49F24 read-text database (46F690 constructor). Queue<READTEXTDB_BUFFER> at +458 holds
//12-byte {script,index,count} marks: buffer45C,head460,count464,capacity468=0x100,growth46C=0x100,
//high-water470 and the 46E410 search cursor474, all zero at construction.
//Per-script flags are keyed by wsprintf ".%8.8x" of the script word (injective over DWORD).
internal sealed partial class Sys4NativeReadTextDb
{
    private (int Script,int Index,int Count)[] queue=new (int,int,int)[0x100];
    private const int Growth=0x100;
    private readonly Dictionary<uint,int[]> flags=new Dictionary<uint,int[]>();
    internal int Head460 {get;private set;}
    internal int Count464 {get;private set;}
    internal int Capacity468=>queue.Length;
    internal int High470 {get;private set;}
    internal int Cursor474 {get;private set;}
    internal int CompactionCount {get;private set;}
    internal int GrowthCount {get;private set;}
    internal int DrainedCount {get;private set;}
    internal int ScriptCount=>flags.Count;
    internal (int Script,int Index,int Count) Entry(int index)=>(uint)index<(uint)Count464?queue[index]:throw new ArgumentOutOfRangeException(nameof(index));
    //Probe/inspection returns a copy; production queries never clone the array.
    internal int[]? FlagsFor(int script)=>flags.TryGetValue(unchecked((uint)script),out var f)?(int[])f.Clone():null;

    //0046EBA0: a negative index, absent script or index>=stored length returns0;
    //otherwise return the stored DWORD without normalizing it to a boolean.
    internal int Query(int script,int index)
    {
        if(index<0||!flags.TryGetValue(unchecked((uint)script),out var f)||index>=f.Length)return 0;
        return f[index];
    }
    //Shared tails of 0041C410,0041C620 and0041C780. 59388 preserves an old
    //7207C only on an enabled setting with an unread block; disabling clears it.
    internal static (uint Flags,int Match) ResolveSkipState(bool enabled,int read,int field59388,uint flags,int match)
    {
        if(enabled&&read!=0)return (flags|0x08000000u,1);
        return (flags,enabled&&field59388!=0?match:0);
    }

    //0046E410: circular search from cursor474 % count;the cursor stays on the hit.
    internal int FindBlock(int value,IReadOnlyList<int> table,int count)
    {
        if(count<1)return -1;
        if(count>table.Count)throw new NotSupportedException("Native read-text table count exceeds the loaded footer table");
        var start=Cursor474%count;Cursor474=start;
        do
        {
            var at=Cursor474;
            if(table[at]==value)return at;
            Cursor474=(at+1)%count;
        }while(Cursor474!=start);
        return -1;
    }
    //0046E6D0 -> 0046E530 enqueue.
    internal void Enqueue(int script,int index,int count)
    {
        if(Capacity468<=Count464+2)
        {
            if(Head460<1)
            {
                var grown=new (int,int,int)[checked(Capacity468+Growth)];Array.Copy(queue,grown,queue.Length);queue=grown;GrowthCount++;
            }
            else
            {
                //Native memcpy moves (count-head+1) entries (one stale slot past count).
                Array.Copy(queue,Head460,queue,0,Count464-Head460+1);
                Count464-=Head460;High470-=Head460;if(High470<0)High470=0;Head460=0;CompactionCount++;
            }
        }
        queue[Count464]=(script,index,count);Count464++;
    }
    //0046FB90 (0x71 @0041C6B4): mark every queued entry; entries stay until compaction.
    internal void Drain()
    {
        while(Head460<Count464)
        {
            var e=queue[Head460];Head460++;if(High470<Head460)High470=Head460;
            Mark(e.Script,e.Index,e.Count);DrainedCount++;
        }
    }
    //0046F750: 0<=index<count;new script gets int[count] zeros;an existing array with
    //length<=index is reallocated to count, copying old data when oldLength<=count.
    private void Mark(int script,int index,int count)
    {
        if(index<0||index>=count)return;
        var key=unchecked((uint)script);
        if(!flags.TryGetValue(key,out var f)){f=new int[count];flags.Add(key,f);}
        else if(f.Length<=index)
        {
            var grown=new int[count];if(f.Length<=count)Array.Copy(f,grown,f.Length);f=grown;flags[key]=f;
        }
        f[index]=1;
    }
}
}
