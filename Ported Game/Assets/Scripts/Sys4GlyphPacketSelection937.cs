#nullable enable
using System.Collections;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
// Mutable append selection stays with the packet pool. Published maps never
// change, so each profile retains its exact selection until explicit refresh.
internal sealed class Sys4GlyphPacketSelection937
{
    internal sealed class Snapshot:IReadOnlyDictionary<uint,int>
    {
        private readonly Dictionary<uint,int> values;
        internal Snapshot(Dictionary<uint,int> source){values=new Dictionary<uint,int>(source);}
        public int Count=>values.Count;
        public int this[uint key]=>values[key];
        public IEnumerable<uint> Keys=>values.Keys;
        public IEnumerable<int> Values=>values.Values;
        public bool ContainsKey(uint key)=>values.ContainsKey(key);
        public bool TryGetValue(uint key,out int value)=>values.TryGetValue(key,out value);
        public Dictionary<uint,int>.Enumerator GetEnumerator()=>values.GetEnumerator();
        IEnumerator<KeyValuePair<uint,int>> IEnumerable<KeyValuePair<uint,int>>.GetEnumerator()=>values.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator()=>values.GetEnumerator();
    }
    private readonly Dictionary<uint,int> selected=new();
    private Snapshot? current;
    internal int SnapshotBuilds{get;private set;}
    internal void Set(uint character,int packet)
    {
        if(selected.TryGetValue(character,out var prior)&&prior==packet)return;
        selected[character]=packet;current=null;
    }
    internal Snapshot Capture()
    {
        if(current==null){current=new Snapshot(selected);SnapshotBuilds++;}
        return current;
    }
}
}
