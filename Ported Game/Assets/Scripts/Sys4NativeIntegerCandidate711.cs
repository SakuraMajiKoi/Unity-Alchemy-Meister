#nullable enable
using System;
using System.IO;

namespace Kamidori.Scripting
{
// Native40FAA0 format3 clears bound+1 raw words, then copies saved logical
// values. Its callers4287A0 (428890..4288DC) and428A70 (428B70..428BBC)
// encode EVERY word only after load returns. Sys4IntegerCells stores logical
// values, so its fresh candidate has saved values followed by known zeros.
// This proves one owner only; pointer/local banks and session adoption remain
// separate. Never merge into an existing live owner or infer a fresh RNG key.
internal static class Sys4NativeIntegerCandidate711
{
    internal static Sys4IntegerCells Create(Sys4NativeSaveSlot710 slot,
        Sys4NativeGameAdmission711 admission,int maximumCells)
    {
        admission.RequireSlot(slot);
        long cells=(long)admission.RuntimeBound(0)+1;
        if(maximumCells<0||cells>maximumCells||cells>int.MaxValue)
            throw new InvalidDataException("Native integer candidate exceeds the caller allocation budget.");
        if(slot.BankCounts[0]<=cells&&Sys4IntegerCells.Dense974((int)cells,slot.IntegerWords974()) is {} whole)return whole; // the same cells in one piece
        var result=new Sys4IntegerCells();
        result.FillRange(0,(int)cells,0);
        for(uint index=0;index<(uint)slot.BankCounts[0];index++)
            result[index]=slot.Integer(index);
        return result;
    }
}
}
