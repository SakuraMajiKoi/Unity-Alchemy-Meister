#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Kamidori.Scripting
{
// 974: a fresh owner whose cells 0..cells-1 are all present, in this order, with the saved words first and zeros behind them.
// The result is the same as FillRange(0,cells,0) followed by one Set per saved word; only the work is done in blocks.
internal sealed partial class Sys4IntegerCells
{
    internal static bool DiagnosticSingle974; // tests and measurements: word by word, as before
    // Null: not a case for blocks; the caller goes word by word.
    internal static Sys4IntegerCells? Dense974(int cells,ReadOnlySpan<byte> words)
    {
        if(DiagnosticSingle974||cells<=0||(uint)cells>FastRange||(words.Length&3)!=0||words.Length/4>cells||!BitConverter.IsLittleEndian)return null;
        var result=new Sys4IntegerCells();
        int capacity=64;while(cells>capacity)capacity=checked(capacity*2);
        result._values=new int[capacity];result._present=new byte[capacity];
        words.CopyTo(MemoryMarshal.AsBytes(result._values.AsSpan()));
        result._present.AsSpan(0,cells).Fill(1);result._keys.AddRange(new Ascending974(cells));
        return result;
    }
    // 0..count-1, written directly into the list's own array.
    private sealed class Ascending974:ICollection<uint>
    {
        private readonly int count;internal Ascending974(int count){this.count=count;}
        public int Count=>count;public bool IsReadOnly=>true;
        public void CopyTo(uint[] array,int at){var to=array.AsSpan(at,count);for(int n=0;n<to.Length;n++)to[n]=(uint)n;}
        public IEnumerator<uint> GetEnumerator(){for(int n=0;n<count;n++)yield return (uint)n;}
        IEnumerator IEnumerable.GetEnumerator()=>GetEnumerator();
        public bool Contains(uint item)=>item<(uint)count;
        public void Add(uint item)=>throw new NotSupportedException();public void Clear()=>throw new NotSupportedException();public bool Remove(uint item)=>throw new NotSupportedException();
    }
}
}
