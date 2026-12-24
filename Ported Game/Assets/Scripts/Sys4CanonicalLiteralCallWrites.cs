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
    {var made=new Sys4CanonicalLiteralCallWrites();foreach(var resolved in snapshot)made.Index(resolved.Script);return made;}
    private Write[] Index(Sys4Script script)
    {
        if(scripts.TryGetValue(script,out var writes))return writes;
        var found=new List<Write>();
        foreach(var i in script.Instructions)
        {
            InstructionsIndexed++;
            if(i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0&&Sys4CanonicalScriptClosure.LiteralResource(i.Argument(1).RawValue))
                found.Add(new Write(i.Argument(0).RawValue,unchecked((int)i.Argument(1).RawValue)));
        }
        writes=found.ToArray();scripts.Add(script,writes);LiteralWritesIndexed+=writes.Length;return writes;
    }
    internal void Append(IReadOnlyList<Sys4ResolvedScript> snapshot,uint first,Queue<int> pending)
    {
        Queries++;var end=unchecked(first+4096u); // existing uint interval, including wrap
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
