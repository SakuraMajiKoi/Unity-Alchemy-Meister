#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Kamidori.Scripting
{
// Authoritative membership: compact bitmap for ordinary layer IDs, sparse
// fallback for every other signed ID. Enumeration preserves first insertion.
internal sealed class Sys4IntegerSet : IEnumerable<int>
{
    private const uint FastRange=1u<<20;
    private ulong[] bits=Array.Empty<ulong>();
    private readonly HashSet<int> sparse=new();
    private readonly List<int> keys=new();
    public int Count=>keys.Count;
    public Sys4IntegerSet(){}
    public Sys4IntegerSet(IEnumerable<int> source){foreach(var key in source)Add(key);}
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Add(int key)
    {
        var index=unchecked((uint)key)>>6;var mask=1UL<<(key&63);
        if(index<(uint)bits.Length)
        {
            if((bits[index]&mask)!=0)return false;
            bits[index]|=mask;keys.Add(key);return true;
        }
        return AddOutside(key,index,mask);
    }
    private bool AddOutside(int key,uint index,ulong mask)
    {
        if(unchecked((uint)key)>=FastRange)
        {if(!sparse.Add(key))return false;keys.Add(key);return true;}
        var capacity=Math.Max(1,bits.Length);
        while(index>=(uint)capacity)capacity*=2;
        Array.Resize(ref bits,capacity);bits[index]|=mask;keys.Add(key);return true;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Contains(int key)
    {
        var index=unchecked((uint)key)>>6;
        return index<(uint)bits.Length?(bits[index]&(1UL<<(key&63)))!=0:
            unchecked((uint)key)>=FastRange&&sparse.Contains(key);
    }
    public void Clear(){Array.Clear(bits,0,bits.Length);sparse.Clear();keys.Clear();}
    // Repeated renderer retirements often cover already present IDs. Check
    // whole bitmap words, preserving per-ID insertion order for new members.
    public void AddRange(int first,int count)
    {
        if(count<=0)return;
        if(first<0 || (ulong)(uint)first+(uint)count>FastRange)
        {
            for(var offset=0;offset<count;offset++)Add(unchecked(first+offset));
            return;
        }
        var end=first+count;
        for(var key=first;key<end;)
        {
            var last=Math.Min(end,(key|63)+1);
            var mask=(ulong.MaxValue<<(key&63))&
                (last%64==0?ulong.MaxValue:(1UL<<(last&63))-1);
            var index=key>>6;
            if(index<bits.Length&&(bits[index]&mask)==mask){key=last;continue;}
            while(key<last)Add(key++);
        }
    }
    public IEnumerator<int> GetEnumerator()=>keys.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator()=>GetEnumerator();
}
}
