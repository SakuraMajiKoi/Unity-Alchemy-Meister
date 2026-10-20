#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Kamidori.Scripting
{
// One authoritative pointer store. Small indices avoid hashing; unrestricted
// uint indices retain sparse fallback. Capacity is an allocation choice only.
internal sealed partial class Sys4IntegerPointers
{
    private const uint FastRange=4096;
    [StructLayout(LayoutKind.Sequential)]
    internal struct Entry {internal uint Present,Global,Index;}
    private Entry[] entries=Array.Empty<Entry>();
    internal Entry[] NativeEntries => entries;
    private readonly Dictionary<uint,Sys4IntegerAddress> high=new();
    public Sys4IntegerAddress this[uint key]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set
        {
            if(key<(uint)entries.Length)
            {entries[key]=new Entry{Present=1,Global=value.IsGlobal?1u:0u,Index=value.Index};return;}
            SetNewOrSparse(key,value);
        }
    }
    private void SetNewOrSparse(uint key,Sys4IntegerAddress value)
    {
        if(key>=FastRange){high[key]=value;return;}
        Array.Resize(ref entries,Math.Min((int)FastRange,Math.Max((int)key+1,Math.Max(4,entries.Length*2))));
        entries[key]=new Entry{Present=1,Global=value.IsGlobal?1u:0u,Index=value.Index};
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetValue(uint key,out Sys4IntegerAddress value)
    {
        if(key<(uint)entries.Length&&entries[key].Present!=0)
        {value=new Sys4IntegerAddress(entries[key].Global!=0,entries[key].Index);return true;}
        if(key>=FastRange)return high.TryGetValue(key,out value);
        value=default;return false;
    }
}
}
