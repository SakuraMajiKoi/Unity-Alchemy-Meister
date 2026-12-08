#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Kamidori.Scripting
{
// Only owners reachable from native global banks and contexts0..cutoff enter
// the value packet. SAVE/System children and their private tables are omitted.
internal static class Sys4ValueOwnerCutoff945
{
    private sealed class Tables<T> where T:class
    {
        private readonly T[] source;internal readonly List<T> Values=new();
        internal Tables(T[] source){this.source=source;}
        internal int Map(int index)
        {
            if((uint)index>=(uint)source.Length)throw new InvalidDataException("Cutoff value owner is absent.");
            var owner=source[index];int result=Values.FindIndex(v=>ReferenceEquals(v,owner));
            if(result<0){result=Values.Count;Values.Add(owner);}return result;
        }
    }
    internal static Sys4ValueOwnerCheckpoint.Graph Project(Sys4ValueOwnerCheckpoint.Graph graph,int cutoff,int? nativeCutoffReturnCount=null)
    {
        if(graph==null||cutoff<0||cutoff>=Sys4NativeInputCallbacks.ContextCount)throw new InvalidDataException("Invalid value capture cutoff.");
        var original=graph.Integer;
        var cells=new Tables<Sys4IntegerCells>(original.Cells);var pointers=new Tables<Sys4IntegerPointers>(original.Pointers);var returns=new Tables<Sys4IntegerReturnStack>(original.Returns);
        Sys4IntegerOwnerCheckpoint.Role I(Sys4IntegerOwnerCheckpoint.Role r)=>new(cells.Map(r.Cells),pointers.Map(r.Pointers),returns.Map(r.Returns));
        var gc=cells.Map(original.GlobalCells);var gp=pointers.Map(original.GlobalPointers);
        var ic=new KeyValuePair<int,Sys4IntegerOwnerCheckpoint.Role>[cutoff+1];
        var floats=new Tables<Dictionary<uint,float>>(graph.Floats);var strings=new Tables<Dictionary<uint,string>>(graph.Strings);var sp=new Tables<Dictionary<uint,Sys4StringAddress>>(graph.Pointers);
        Sys4ValueOwnerCheckpoint.Role V(Sys4ValueOwnerCheckpoint.Role r)=>new(floats.Map(r.Floats),strings.Map(r.Strings),sp.Map(r.Pointers));
        var global=V(graph.Global);var vc=new KeyValuePair<int,Sys4ValueOwnerCheckpoint.Role>[cutoff+1];
        for(int slot=0;slot<=cutoff;slot++)
        {
            var ir=original.Contexts.Where(x=>x.Key==slot).ToArray();var vr=graph.Contexts.Where(x=>x.Key==slot).ToArray();
            if(ir.Length!=1||vr.Length!=1)throw new InvalidDataException("Cutoff requires one canonical integer/value context per slot.");
            ic[slot]=new(slot,I(ir[0].Value));vc[slot]=new(slot,V(vr[0].Value));
        }
        if(nativeCutoffReturnCount.HasValue)
        {
            int id=ic[cutoff].Value.Returns;var live=returns.Values[id];int count=nativeCutoffReturnCount.Value;
            if(count<0||count>live.Count)throw new InvalidDataException("Native cutoff cannot add return values.");
            if(count!=live.Count)
            {
                if(ic.Take(cutoff).Any(x=>x.Value.Returns==id))throw new InvalidDataException("Native cutoff return normalization cannot change an ancestor alias.");
                var captured=new Sys4IntegerReturnStack();Array.Copy(live.NativeItems,captured.NativeItems,live.NativeItems.Length);captured.ApplyNativeCount(count);returns.Values[id]=captured;
            }
        }
        var integer=new Sys4IntegerOwnerCheckpoint.Graph(cells.Values.ToArray(),pointers.Values.ToArray(),returns.Values.ToArray(),gc,gp,ic[cutoff].Value,
            ic.Take(cutoff).Reverse().Select(x=>x.Value).ToArray(),ic,cutoff);
        return new Sys4ValueOwnerCheckpoint.Graph(integer,floats.Values.ToArray(),strings.Values.ToArray(),sp.Values.ToArray(),global,vc[cutoff].Value,
            vc.Take(cutoff).Reverse().Select(x=>x.Value).ToArray(),vc);
    }
}
}
