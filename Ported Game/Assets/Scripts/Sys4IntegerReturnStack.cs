#nullable enable
using System;
using System.Runtime.CompilerServices;

namespace Kamidori.Scripting
{
// Authoritative local return stack. Native SYS4 bounds calls at 256 entries;
// every managed push checks that same limit before writing this owned array.
internal sealed class Sys4IntegerReturnStack
{
    internal const int NativeCapacity=256;
    internal int[] NativeItems { get; } = new int[NativeCapacity];
    internal int Count { get; private set; }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Push(int offset)
    {
        if(Count==NativeItems.Length)throw new InvalidOperationException("Return stack capacity exceeded.");
        NativeItems[Count++]=offset;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal int Pop()
    {
        if(Count==0)throw new InvalidOperationException("Stack empty.");
        return NativeItems[--Count];
    }
    internal void Clear()=>Count=0;
    internal void ApplyNativeCount(int count)
    {
        if((uint)count>(uint)NativeItems.Length)throw new InvalidOperationException("Invalid owned native return depth.");
        Count=count;
    }
}
}
