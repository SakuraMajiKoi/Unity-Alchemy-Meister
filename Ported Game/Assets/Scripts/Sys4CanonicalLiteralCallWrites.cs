#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
// Per-load, immutable-script literal facts only. Each query still receives the
// CURRENT closure snapshot; source admission/resolution are never memoized.
internal sealed class Sys4CanonicalLiteralCallWrites
{
    private readonly struct Write
    {
        internal readonly uint Global;internal readonly int Resource;
        internal Write(uint global,int resource){Global=global;Resource=resource;}
    }
    private readonly Dictionary<Sys4Script,Write[]> scripts=new();
    internal int Queries {get;private set;}
    internal int ScriptsIndexed=>scripts.Count;
    internal long InstructionsIndexed {get;private set;}
    internal long LiteralWritesIndexed {get;private set;}
    // 964: a restored session does this part for its known scripts ahead, on a worker, once.
    internal static Sys4CanonicalLiteralCallWrites Of(IReadOnlyList<Sys4ResolvedScript> snapshot)
    {var made=new Sys4CanonicalLiteralCallWrites();var row=new Sys4ResolvedScript[snapshot.Count];for(int n=0;n<row.Length;n++)row[n]=snapshot[n];made.Row(row);return made;}
    private Write[] Index(Sys4Script script)
    {
        if(scripts.TryGetValue(script,out var writes))return writes;
        var found=new List<Write>();InstructionsIndexed+=script.Instructions.Count;
        foreach(var i in Sys4ScriptSources953.Plan968(script).LiteralWrites) // 0x55 global <- literal, in instruction order
        {
            if(Sys4CanonicalScriptClosure.LiteralResource(i.Argument(1).RawValue))
                found.Add(new Write(i.Argument(0).RawValue,unchecked((int)i.Argument(1).RawValue)));
        }
        writes=found.ToArray();scripts.Add(script,writes);LiteralWritesIndexed+=writes.Length;return writes;
    }
    // 971: SC0510 asks 152 times about the same 386 scripts (17 ms). The writes of an array by blocks of 4096 globals, so
    // that a query sees at most two of them, each in the order of the scripts and instructions. 972: an array that begins with the
    // scripts of the last one (a closure only grows) adds its new ones.
    private Sys4ResolvedScript[]? row;private int order;private readonly Dictionary<uint,Block> blocks=new Dictionary<uint,Block>();
    private sealed class Block{internal int Count;internal int[] Order=new int[16];internal Write[] Writes=new Write[16];}
    private void Row(Sys4ResolvedScript[] snapshot)
    {
        int same=0,had=row?.Length??0;while(same<had&&same<snapshot.Length&&ReferenceEquals(row![same].Script,snapshot[same].Script))same++;
        if(same<had){blocks.Clear();order=same=0;}
        for(int n=same;n<snapshot.Length;n++)foreach(var write in Index(snapshot[n].Script))
        {
            if(!blocks.TryGetValue(write.Global>>12,out var block))blocks.Add(write.Global>>12,block=new Block());
            if(block.Count==block.Order.Length){Array.Resize(ref block.Order,block.Count*4);Array.Resize(ref block.Writes,block.Count*4);}
            block.Order[block.Count]=order++;block.Writes[block.Count++]=write;
        }
        row=snapshot;
    }
    // An array that is passed again must not have been changed.
    internal void Append(IReadOnlyList<Sys4ResolvedScript> snapshot,uint first,Queue<int> pending)
    {
        Queries++;var end=unchecked(first+4096u); // existing uint interval, including wrap
        if(snapshot is Sys4ResolvedScript[] array)
        {
            if(!ReferenceEquals(array,row))Row(array);if(end<first)return; // the interval wraps: no write lies in it
            blocks.TryGetValue(first>>12,out var low);blocks.TryGetValue((first>>12)+1,out var high);int l=0,h=0,lows=low?.Count??0,highs=high?.Count??0;
            while(l<lows||h<highs)
            {
                var write=h>=highs||l<lows&&low!.Order[l]<high!.Order[h]?low!.Writes[l++]:high!.Writes[h++];
                if(write.Global>=first&&write.Global<end)pending.Enqueue(write.Resource);
            }
            return;
        }
        foreach(var resolved in snapshot)
        {
            var script=resolved.Script;
            var writes=Index(script);
            // Preserve snapshot/script/instruction order and duplicate enqueues.
            foreach(var write in writes)if(write.Global>=first&&write.Global<end)pending.Enqueue(write.Resource);
        }
    }
}
}
