#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
// 669P exact memo for pure host-side float routines (VM<->native presentation boundary): a result is reused only for a bit-identical input word
// sequence (full key comparison after the 64-bit hash), so outputs, exceptions and order are unchanged. Verify (opt-in diagnostic,
// --canonical-verify-exact-caches) recomputes on every hit and fails closed on any difference. Bounded: cleared when the limit is reached.
internal sealed class Sys4ExactWordMemo
{
    internal static bool Verify;
    private sealed class Entry { internal uint[] Key = Array.Empty<uint>(); internal uint[] Value = Array.Empty<uint>(); }
    private readonly Dictionary<ulong, Entry> entries = new();
    private readonly int limit;
    private readonly string name;
    internal long Hits, Misses, Verified;
    internal Sys4ExactWordMemo(string name, int limit) { this.name = name; this.limit = limit; }

    internal static ulong Hash(uint[] words, int length)
    {
        var hash = 14695981039346656037UL;
        for (var n = 0; n < length; n++) hash = (hash ^ words[n]) * 1099511628211UL;
        return hash ^ (ulong)length;
    }

    // The stored value for exactly key[0..length), or null.
    internal uint[]? Find(uint[] key, int length, ulong hash)
    {
        if (!entries.TryGetValue(hash, out var entry) || entry.Key.Length != length) return null;
        for (var n = 0; n < length; n++) if (entry.Key[n] != key[n]) return null;
        Hits++;
        return entry.Value;
    }

    internal void Store(uint[] key, int length, ulong hash, uint[] value, int valueOffset, int valueLength)
    {
        Misses++;
        if (entries.Count >= limit) entries.Clear();
        var entry = new Entry { Key = new uint[length], Value = new uint[valueLength] };
        Array.Copy(key, entry.Key, length); Array.Copy(value, valueOffset, entry.Value, 0, valueLength);
        entries[hash] = entry;
    }

    internal void RequireSame(uint[] stored, uint[] computed, int computedOffset, int length)
    {
        for (var n = 0; n < length; n++)
            if (stored[n] != computed[computedOffset + n])
                throw new InvalidOperationException("Exact memo " + name + " differs from recomputation at word " + n + ".");
        Verified++;
    }
}
}
