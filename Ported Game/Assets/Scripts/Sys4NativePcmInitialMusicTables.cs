#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
// Fresh MusicBase0046AC10 packed vector is empty;0046A4B0 appends the
// authored index vector to518. Dynamic packed-table opcode owners remain
// separate and must not reuse this immutable initial-table capability.
internal sealed class Sys4NativePcmInitialMusicTables : ISys4NativePcmMusicTables
{
    private readonly uint[] words;
    internal Sys4NativePcmInitialMusicTables(IReadOnlyList<uint> authoredWords)
    {
        if(authoredWords==null)throw new ArgumentNullException(nameof(authoredWords));
        words=new uint[authoredWords.Count];
        for(var i=0;i<words.Length;i++)words[i]=authoredWords[i];
    }
    public uint FlatCount => (uint)words.Length;
    public uint PackedBankCount => 0;
    public object? ReadFlatWord(uint index) => words[checked((int)index)];
    public uint ReadPackedCount(uint bank) => throw new NotSupportedException("Fresh native music has no packed bank owner.");
    public object? ReadPackedAllocationWord(uint bank,uint index) => throw new NotSupportedException("Fresh native music has no packed allocation owner.");
}
}
