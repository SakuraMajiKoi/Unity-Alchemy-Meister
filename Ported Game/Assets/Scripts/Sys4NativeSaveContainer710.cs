#nullable enable
using System;
using System.Buffers.Binary;
using System.IO;

namespace Kamidori.Scripting
{
// Read-only S4SD 3.20 transport. This does not deserialize/adopt gameplay owners.
// Native evidence: 4309C0 (framing/CRCs),42FEF0 (division),42FAE0 (LZSS),
// 42FDB0/42FD60 and42FC30/42FCC0 (the two CRC tables).
internal static class Sys4NativeSaveContainer710
{
    internal const int HeaderBytes=0x138;
    private static readonly uint[] MsbTable=Table(false),LsbTable=Table(true);
    internal sealed class Document
    {
        internal readonly ReadOnlyMemory<byte> Header,Payload,Trailer;
        internal readonly uint Version,Subtype;
        internal Document(byte[] header,byte[] expanded,byte[] trailer,uint version,uint subtype)
        {Header=header;Payload=expanded.AsMemory(8);Trailer=trailer;Version=version;Subtype=subtype;}
    }
    internal static Document Read(ReadOnlySpan<byte> file,int maximumExpandedBytes)
    {
        if(maximumExpandedBytes<8)throw new ArgumentOutOfRangeException(nameof(maximumExpandedBytes));
        if(file.Length<HeaderBytes||U(file,0)!=0x44533453)
            throw new InvalidDataException("Native save is not a complete S4SD header.");
        uint version=U(file,0x11c),subtype=U(file,0x120);
        if(version!=3||subtype!=20)throw new InvalidDataException("Unreviewed native save version.");
        uint words=U(file,0x124);
        long end=HeaderBytes+(long)words*4;
        if((words&1)!=0||end>file.Length)throw new InvalidDataException("Encoded save extent is invalid.");
        var encoded=file.Slice(HeaderBytes,(int)(end-HeaderBytes));
        Check(encoded,U(file,0x128),U(file,0x12c));
        // The pair transform halves the input size. Bound all allocations before
        // allocation, including the outer transport rather than just expansion.
        if(encoded.Length/2>maximumExpandedBytes)throw new InvalidDataException("Native transport exceeds caller budget.");
        var transport=new byte[encoded.Length/2];
        uint xor=U(file,0x130),divisorState=U(file,0x134);
        for(int source=0,target=0;source<encoded.Length;source+=8,target+=4)
        {
            uint divisor=divisorState&0xffff,high=U(encoded,source),low=U(encoded,source+4);
            if(divisor==0||high%divisor!=0||low%divisor!=0)
                throw new InvalidDataException("Native pair division is invalid.");
            uint word=unchecked((high/divisor)*0x10000+low/divisor)^xor;
            BinaryPrimitives.WriteUInt32LittleEndian(transport.AsSpan(target,4),word);
            xor=unchecked(xor+0x0b0b0b0b);divisorState=unchecked(divisorState+0xb02);
        }
        if(transport.Length<12)throw new InvalidDataException("Missing native compression header.");
        uint rawBytes=U(transport,0),expandedBytes=U(transport,4),sourceBytes=U(transport,8);
        if(sourceBytes>transport.Length-12||expandedBytes>maximumExpandedBytes||expandedBytes<8||(expandedBytes&3)!=0)
            throw new InvalidDataException("Native expansion extent is invalid.");
        var sourceBlock=transport.AsSpan(12,(int)sourceBytes);
        byte[] expanded;
        if(sourceBytes==rawBytes)
        {
            if(sourceBytes!=expandedBytes)throw new InvalidDataException("Native raw length differs from expanded length.");
            expanded=sourceBlock.ToArray();
        }
        else expanded=Expand(sourceBlock,(int)expandedBytes);
        Check(expanded.AsSpan(8),U(expanded,0),U(expanded,4));
        return new Document(file.Slice(0,0x124).ToArray(),expanded,file.Slice((int)end).ToArray(),version,subtype);
    }
    private static byte[] Expand(ReadOnlySpan<byte> source,int length)
    {
        var ring=new byte[0x1000];var known=new bool[0x1000];
        // 42FB13 zeroes only0xFEE bytes. Do not invent the remaining initial
        // dictionary bytes; references to those before a write fail closed.
        for(int n=0;n<0xfee;n++)known[n]=true;
        var output=new byte[length];int input=0,at=0,cursor=0xfee;uint flags=0;
        while(input<source.Length&&at<length)
        {
            flags>>=1;
            if((flags&0x100)==0)flags=(uint)(source[input++]|0xff00);
            if((flags&1)!=0)
            {
                if(input>=source.Length)throw new InvalidDataException("Truncated native literal.");
                byte value=source[input++];output[at++]=value;ring[cursor]=value;known[cursor]=true;cursor=(cursor+1)&0xfff;
            }
            else
            {
                if(source.Length-input<2)throw new InvalidDataException("Truncated native match.");
                int first=source[input++],second=source[input++],read=first|((second&0xf0)<<4),count=(second&15)+3;
                if(count>length-at)throw new InvalidDataException("Native match exceeds output extent.");
                for(int n=0;n<count;n++)
                {
                    int index=(read+n)&0xfff;
                    if(!known[index])throw new InvalidDataException("Native match needs unproved initial dictionary bytes.");
                    byte value=ring[index];output[at++]=value;ring[cursor]=value;known[cursor]=true;cursor=(cursor+1)&0xfff;
                }
            }
        }
        if(input!=source.Length||at!=length)throw new InvalidDataException("Native decompression did not consume exact extents.");
        return output;
    }
    internal static uint U(ReadOnlySpan<byte> bytes,int offset)=>BinaryPrimitives.ReadUInt32LittleEndian(bytes.Slice(offset,4));
    private static uint[] Table(bool reflected)
    {
        var table=new uint[256];
        for(uint i=0;i<256;i++)
        {
            uint value=reflected?i:i<<24;
            for(int bit=0;bit<8;bit++)value=reflected?((value&1)!=0?(value>>1)^0xedb88320:value>>1):((value&0x80000000)!=0?(value<<1)^0x04c11db7:value<<1);
            table[i]=value;
        }
        return table;
    }
    private static void Check(ReadOnlySpan<byte> bytes,uint expectedMsb,uint expectedLsb)
    {
        uint msb=uint.MaxValue,lsb=uint.MaxValue;
        foreach(byte value in bytes){msb=(msb<<8)^MsbTable[(msb>>24)^value];lsb=(lsb>>8)^LsbTable[(lsb^value)&255];}
        if(~msb!=expectedMsb||~lsb!=expectedLsb)throw new InvalidDataException("Native save CRC mismatch.");
    }
}
}
