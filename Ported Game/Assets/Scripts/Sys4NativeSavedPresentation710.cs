#nullable enable
using System;
using System.IO;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
//40D1E0/40FAA0 type3 record framing. Native record width is bytes for
//memcpy, but DWORDs for advancing the file cursor. Padding stays opaque.
//This is a saved-data model, not resource preparation or live adoption.
internal sealed class Sys4NativeSavedPresentation710
{
    internal readonly struct Record
    {
        internal readonly int Id;internal readonly ReadOnlyMemory<byte> Raw;
        internal Record(int id,ReadOnlyMemory<byte> raw){Id=id;Raw=raw;}
        internal uint[] CopyWords()
        {
            var words=new uint[185];
            for(int n=0;n<words.Length;n++)words[n]=Sys4NativeSaveContainer710.U(Raw.Span,n*4);
            return words;
        }
    }
    internal readonly Record[] Records;
    internal readonly uint Manager4ACAC,Manager4ACB0;
    internal readonly ReadOnlyMemory<byte> CopiedRecord,AllocationTail;
    private Sys4NativeSavedPresentation710(Record[] records,uint first,uint second,ReadOnlyMemory<byte> copied,ReadOnlyMemory<byte> tail)
    {Records=records;Manager4ACAC=first;Manager4ACB0=second;CopiedRecord=copied;AllocationTail=tail;}
    internal static Sys4NativeSavedPresentation710 Read(Sys4NativeSaveSlot710 slot)
    {
        var payload=slot.Container.Payload;int at=checked(slot.RecordHeaderOffset+8);
        var records=new Record[slot.RecordCount];var ids=new HashSet<int>();
        for(int n=0;n<records.Length;n++)
        {
            int id=unchecked((int)Sys4NativeSaveContainer710.U(payload.Span,at));
            if(!ids.Add(id))throw new InvalidDataException("Duplicate saved graphics record refused.");
            records[n]=new Record(id,payload.Slice(at+4,0x2e4));
            at=checked(at+0x2e5*4);
        }
        uint first=Sys4NativeSaveContainer710.U(payload.Span,at),second=Sys4NativeSaveContainer710.U(payload.Span,at+4);
        var copied=payload.Slice(at+8,0x2e4);
        //Native advances0x2E4 DWORDs after copying0x2E4 bytes, including
        //the final copied record. Keep padding/slack as original bytes.
        int end=checked(at+8+0x2e4*4);
        if(end>payload.Length)throw new InvalidDataException("Saved graphics manager extent exceeds payload.");
        return new Sys4NativeSavedPresentation710(records,first,second,copied,payload.Slice(end));
    }
}
}
