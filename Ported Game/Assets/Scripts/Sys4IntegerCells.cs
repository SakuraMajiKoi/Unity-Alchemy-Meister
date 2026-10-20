#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Kamidori.Scripting
{
// Authoritative cells, not a cache of a second integer store. Capacity and
// fast-range cap affect allocation only; every uint address remains valid.
internal sealed partial class Sys4IntegerCells : IEnumerable<KeyValuePair<uint, int>>
{
    private const uint FastRange = 1u << 24;
    private int[] _values = Array.Empty<int>();
    private byte[] _present = Array.Empty<byte>();
    internal int[] NativeValues => _values;
    internal byte[] NativePresence => _present;
    internal void AppendNativeKey(uint key)
    {
        if(key>=(uint)_values.Length||_present[key]==0)
            throw new InvalidOperationException("Invalid owned integer insertion journal.");
        _keys.Add(key);
    }
    private readonly Dictionary<uint, int> _high = new();
    private readonly List<uint> _keys = new();
    public int Count => _keys.Count;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int ValueOrZero(uint key)
    {
        if(key<(uint)_values.Length)return _values[key];
        return key>=FastRange&&_high.TryGetValue(key,out var value)?value:0;
    }
    public int this[uint key]
    {
        get => TryGetValue(key, out var value) ? value : throw new KeyNotFoundException();
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Set(key, value);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetValue(uint key, out int value)
    {
        if (key >= FastRange) return _high.TryGetValue(key, out value);
        if (key < (uint)_values.Length)
        {
            value = _values[key];
            return _present[key]!=0;
        }
        value = 0;
        return false;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Set(uint key, int value)
    {
        if(key<(uint)_values.Length&&_present[key]!=0)
        {_values[key]=value;return;}
        SetNewOrSparse(key,value);
    }
    private void SetNewOrSparse(uint key,int value)
    {
        if (key >= FastRange)
        {
            if (!_high.ContainsKey(key)) _keys.Add(key);
            _high[key] = value;
            return;
        }
        if (key >= (uint)_values.Length)
        {
            var capacity=Math.Max(64,_values.Length);
            while(key>=(uint)capacity)capacity=checked(capacity*2);
            Array.Resize(ref _values,capacity);
            Array.Resize(ref _present,capacity);
        }
        if (_present[key]==0)
        {
            _present[key] = 1;
            _keys.Add(key);
        }
        _values[key] = value;
    }
    internal void FillRange(uint first,int count,int value)
    {
        if(count<0)throw new ArgumentOutOfRangeException(nameof(count));
        if(count==0)return;
        var end=(ulong)first+(uint)count;
        // Sparse addresses and uint wrapping retain the scalar store contract.
        if(end>FastRange)
        {
            for(var index=0;index<count;index++)Set(unchecked(first+(uint)index),value);
            return;
        }
        if(end>(ulong)_values.Length)
        {
            var capacity=Math.Max(64,_values.Length);
            while(end>(ulong)capacity)capacity=checked(capacity*2);
            Array.Resize(ref _values,capacity);
            Array.Resize(ref _present,capacity);
        }
        var last=(int)end;
        for(var index=(int)first;index<last;index++)
            if(_present[index]==0){_present[index]=1;_keys.Add((uint)index);}
        _values.AsSpan((int)first,count).Fill(value);
    }
    public IEnumerator<KeyValuePair<uint, int>> GetEnumerator()
    {
        foreach (var key in _keys)
        {
            TryGetValue(key, out var value);
            yield return new KeyValuePair<uint, int>(key, value);
        }
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
}
