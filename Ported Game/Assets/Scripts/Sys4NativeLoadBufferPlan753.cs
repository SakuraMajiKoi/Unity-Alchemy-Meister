#nullable enable
using System;
using System.Collections.Generic;
using System.IO;

namespace Kamidori.Scripting
{
// Numeric40FAA0 mode3 buffer preflight, before candidate/resource construction.
// Extents/owner classes only: no native addresses, allocation, effects or adoption.
// 409D50 creates independent bank allocations with randomized prefix space and
// publishes interior aliases; actual allocator/alias validity remains separate.
internal sealed class Sys4NativeLoadBufferPlan753
{
    internal readonly struct Copy
    {
        internal readonly uint Site;
        internal readonly int SourceOffset,Bytes,Repetitions;
        internal readonly string Destination;
        internal Copy(uint site,int source,int bytes,int repetitions,string destination)
        {Site=site;SourceOffset=source;Bytes=bytes;Repetitions=repetitions;Destination=destination;}
    }
    private readonly Copy[] copies;
    internal ReadOnlySpan<Copy> Copies=>copies;
    internal readonly long RuntimeBankBytes;
    internal readonly int StringClearElements,InlineBytes,GraphicsCopyBytes;
    private Sys4NativeLoadBufferPlan753(List<Copy> rows,long bankBytes,int strings,int inlineBytes)
    {copies=rows.ToArray();RuntimeBankBytes=bankBytes;StringClearElements=strings;InlineBytes=inlineBytes;GraphicsCopyBytes=0x2e4;}

    internal static Sys4NativeLoadBufferPlan753 Prepare(Sys4NativeSaveSlot710 slot,
        Sys4NativeGameAdmission711 admission,int maximumBytes)
    {
        if(slot==null||admission==null)throw new ArgumentNullException();
        if(maximumBytes<0)throw new ArgumentOutOfRangeException(nameof(maximumBytes));
        admission.RequireSlot(slot);
        if(slot.BankCounts.Length!=6||slot.BankOffsets.Length!=6)
            throw new InvalidDataException("Native load requires six bank extents.");
        var payload=slot.Container.Payload.Span;
        int payloadLength=payload.Length;
        if(payload.Length>maximumBytes)throw new InvalidDataException("Native load payload exceeds host budget.");
        int Range(long offset,long length)
        {
            if(offset<0||length<0||offset>payloadLength||length>payloadLength-offset||length>maximumBytes)
                throw new InvalidDataException("Native load buffer exceeds admitted source extent.");
            return checked((int)offset);
        }
        long inline=0x5718L+(long)slot.Cutoff*0x414;
        Range(0,inline);
        // Protect the first explicitly named music cellA5038. This is a narrow
        // proven-field exclusion, not the complete VM/scratch allocation size.
        if(slot.Cutoff<0||0x8e110L+inline>0xa5038L)
            throw new InvalidDataException("Native load inline scratch exceeds reviewed music exclusion.");
        Range(inline,24);
        var cells=new long[6];long runtimeBytes=0;
        for(int bank=0;bank<6;bank++)
        {
            cells[bank]=(long)admission.RuntimeBound(bank)+1;
            if(cells[bank]>int.MaxValue||slot.BankCounts[bank]<0||slot.BankCounts[bank]>cells[bank])
                throw new InvalidDataException("Native load bank exceeds runtime suffix capacity.");
            // Native strings use1C-byte objects; other banks use DWORDs.
            runtimeBytes=checked(runtimeBytes+cells[bank]*(bank==2?0x1c:4));
            if(runtimeBytes>maximumBytes)throw new InvalidDataException("Native load banks exceed aggregate host byte budget.");
            if(Sys4NativeSaveContainer710.U(payload,checked((int)inline+bank*4))!=(uint)slot.BankCounts[bank])
                throw new InvalidDataException("Native bank metadata differs from immutable payload.");
        }
        long at=inline+24;
        for(int bank=0;bank<2;bank++)
        {
            Range(at,(long)slot.BankCounts[bank]*4);
            if(slot.BankOffsets[bank]!=at)throw new InvalidDataException("Native bank source offset mismatch.");
            at+=(long)slot.BankCounts[bank]*4;
        }
        Range(at,4);
        if(Sys4NativeSaveContainer710.U(payload,(int)at)!=(uint)slot.StringWords||slot.StringWords<0)
            throw new InvalidDataException("Native string extent metadata differs from payload.");
        at+=4;
        if(slot.BankOffsets[2]!=at)throw new InvalidDataException("Native string source offset mismatch.");
        Range(at,(long)slot.StringWords*4);at+=(long)slot.StringWords*4;
        for(int bank=3;bank<6;bank++)
        {
            Range(at,(long)slot.BankCounts[bank]*4);
            if(slot.BankOffsets[bank]!=at)throw new InvalidDataException("Native bank source offset mismatch.");
            at+=(long)slot.BankCounts[bank]*4;
        }
        Range(at,8);
        if(slot.RecordHeaderOffset!=at||Sys4NativeSaveContainer710.U(payload,(int)at)!=0x2e4||
            Sys4NativeSaveContainer710.U(payload,(int)at+4)!=(uint)slot.RecordCount||slot.RecordCount<0)
            throw new InvalidDataException("Native graphics-copy metadata mismatch.");
        //410A38copies2E4 BYTES into EBP-41C, but advances the source by
        //2E4 DWORDS; record IDs add one DWORD. Never tighten this stride.
        long copied=at+8+(long)slot.RecordCount*0x2e5*4+8;
        Range(at+8,(long)slot.RecordCount*0x2e5*4+8+0x2e4*4);
        Range(copied,0x2e4);
        var rows=new List<Copy>(13);
        uint[] clears={0x4106bd,0x4106d8,0,0x41078f,0x4107ab,0x4107c7};
        uint[] loads={0x410822,0x410851,0,0x41090b,0x41093b,0};
        for(int bank=0;bank<6;bank++)
        {
            if(clears[bank]!=0)rows.Add(new Copy(clears[bank],-1,checked((int)(cells[bank]*4)),1,"bank"+bank));
            if(loads[bank]!=0)rows.Add(new Copy(loads[bank],slot.BankOffsets[bank],checked(slot.BankCounts[bank]*4),1,"bank"+bank));
        }
        //Valid CString length<FFFFFFFF makes41073D's memmove length zero;
        //the following length/terminator stores clear each live string. Its
        //existing pointer/capacity validity is not inferred from saved strings.
        rows.Add(new Copy(0x41073d,-1,0,checked((int)cells[2]),"caller CString"));
        rows.Add(new Copy(0x4107ef,0,checked((int)inline),1,"VM+8E110"));
        rows.Add(new Copy(0x410a38,checked((int)at+12),0x2e4,slot.RecordCount,"stack EBP-41C"));
        rows.Add(new Copy(0x410ae7,checked((int)copied),0x2e4,1,"VM+4ACB4"));
        rows.Sort((a,b)=>a.Site.CompareTo(b.Site));
        return new Sys4NativeLoadBufferPlan753(rows,runtimeBytes,checked((int)cells[2]),checked((int)inline));
    }
}
}
