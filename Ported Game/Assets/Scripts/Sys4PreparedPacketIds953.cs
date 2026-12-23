#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
// 953: packet id by (font node, CP932 code). Every node of a party text region
// holds nearly the same few hundred characters, so one column per character
// and one row per node replaces a hash entry per pair. Ids start at 1.
internal sealed class Sys4PreparedPacketIds953:IEnumerable<KeyValuePair<(int Node,uint Character),int>>
{
    private const int CodeCount=65536,FirstColumns=64; // CP932 packed code domain; host growth step
    private readonly int[] columns=new int[CodeCount]; // 0 marks a character without a column
    private uint[] codes=new uint[FirstColumns];
    private int[]?[] rows=Array.Empty<int[]?>();
    private int used=1; // column 0 is never assigned
    internal int Count{get;private set;}
    internal IEnumerable<(int Node,uint Character)> Keys{get{foreach(var pair in this)yield return pair.Key;}}
    internal bool ContainsKey((int Node,uint Character) key)=>Find(key.Node,key.Character)!=0;
    internal int Find(int node,uint code)
    {
        if(code>=CodeCount||(uint)node>=(uint)rows.Length)return 0;
        int column=columns[code];var row=rows[node];
        return row!=null&&column<row.Length?row[column]:0; // column 0 always holds 0
    }
    internal int this[(int Node,uint Character) key]{get{int id=Find(key.Node,key.Character);return id!=0?id:throw new KeyNotFoundException("Glyph packet is not prepared.");}}
    internal void Add((int Node,uint Character) key,int id)
    {
        if(key.Node<0||key.Character>=CodeCount||id<=0)throw new ArgumentOutOfRangeException(nameof(key));
        int column=columns[key.Character];
        if(column==0)
        {
            if(used==codes.Length)Array.Resize(ref codes,used*2);
            columns[key.Character]=column=used;codes[used++]=key.Character;
        }
        if(key.Node>=rows.Length)Array.Resize(ref rows,Math.Max(key.Node+1,rows.Length*2));
        var row=rows[key.Node]??=new int[codes.Length];
        if(column>=row.Length){Array.Resize(ref row,codes.Length);rows[key.Node]=row;}
        if(row[column]!=0)throw new ArgumentException("Glyph packet is already prepared.");
        row[column]=id;Count++;
    }
    public IEnumerator<KeyValuePair<(int Node,uint Character),int>> GetEnumerator()
    {
        for(int node=0;node<rows.Length;node++)if(rows[node] is {} row)
            for(int column=1;column<row.Length;column++)if(row[column]!=0)
                yield return new KeyValuePair<(int,uint),int>((node,codes[column]),row[column]);
    }
    IEnumerator IEnumerable.GetEnumerator()=>GetEnumerator();
}
}
