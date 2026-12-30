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
    private static readonly uint[] MsbTables963=Tables963(MsbTable,false),LsbTables963=Tables963(LsbTable,true);
    // Entry k*256+n: byte n followed by k zero bytes.
    private static uint[] Tables963(uint[] one,bool reflected)
    {
        var all=new uint[2048];Array.Copy(one,all,256);
        for(int n=256;n<2048;n++){uint v=all[n-256];all[n]=reflected?(v>>8)^one[v&255]:(v<<8)^one[v>>24];}
        return all;
    }
    // 963: 42FD60 and42FDB0 over the same bytes; 974: eight bytes a step.
    internal static void Checksums963(ReadOnlySpan<byte> bytes,out uint msb,out uint lsb)
    {
        uint a=uint.MaxValue,b=uint.MaxValue;var m=MsbTables963;var l=LsbTables963;
        var words=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,uint>(bytes);
        if(!BitConverter.IsLittleEndian)words=default;
        words=words.Slice(0,words.Length&~1);
        for(int n=0;n<words.Length;n+=2)
        {
            // The first word meets the state, the second only follows it: its lowest byte is the first of the four.
            uint word=words[n],next=words[n+1];b^=word;
            a=m[1792+(int)((a>>24)^(word&255))]^m[1536+(int)((a>>16&255)^(word>>8&255))]^m[1280+(int)((a>>8&255)^(word>>16&255))]^m[1024+(int)((a&255)^(word>>24))]^
                m[768+(int)(next&255)]^m[512+(int)(next>>8&255)]^m[256+(int)(next>>16&255)]^m[(int)(next>>24)];
            b=l[1792+(int)(b&255)]^l[1536+(int)(b>>8&255)]^l[1280+(int)(b>>16&255)]^l[1024+(int)(b>>24)]^
                l[768+(int)(next&255)]^l[512+(int)(next>>8&255)]^l[256+(int)(next>>16&255)]^l[(int)(next>>24)];
        }
        foreach(byte value in bytes.Slice(words.Length*4)){a=(a<<8)^m[(int)((a>>24)^value)];b=(b>>8)^l[(int)((b^value)&255)];}
        msb=~a;lsb=~b;
    }
    internal sealed class Document
    {
        internal readonly ReadOnlyMemory<byte> Header,Payload,Trailer;
        internal readonly uint Version,Subtype;
        internal Document(byte[] header,byte[] expanded,byte[] trailer,uint version,uint subtype)
        {Header=header;Payload=expanded.AsMemory(8);Trailer=trailer;Version=version;Subtype=subtype;}
    }
    // 966: a load reads the same numbered and shared file several times: when its row is pressed, on trial and in the load command. The last
    // decoded files stay with their complete input bytes; the same bytes give the same document. Only for readers that never write into
    // the payload. A refusal is never kept.
    private const int Kept966=3; // numbered file, shared file, its backup
    private static readonly System.Collections.Generic.LinkedList<(byte[] File,int Budget,Document Document)> kept966=new();
    internal static int KeptHits966; // diagnostic
    internal static Document ReadKept966(ReadOnlySpan<byte> file,int maximumExpandedBytes)
    {
        lock(kept966)
            for(var node=kept966.First;node!=null;node=node.Next)
                if(node.Value.Budget==maximumExpandedBytes&&file.SequenceEqual(node.Value.File)){kept966.Remove(node);kept966.AddFirst(node);KeptHits966++;return node.Value.Document;}
        var own=file.ToArray();var document=Read(own,maximumExpandedBytes);
        Keep974(own,maximumExpandedBytes,document);
        return document;
    }
    // 974: a document that a helper read from exactly these bytes with this budget.
    internal static void Keep974(byte[] own,int maximumExpandedBytes,Document document)
    {lock(kept966){kept966.AddFirst((own,maximumExpandedBytes,document));if(kept966.Count>Kept966)kept966.RemoveLast();}}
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
            if(divisor==0)throw new InvalidDataException("Native pair division is invalid.");
            uint first=high/divisor,second=low/divisor;
            if(first*divisor!=high||second*divisor!=low) // 974: a remainder, without dividing again
                throw new InvalidDataException("Native pair division is invalid.");
            uint word=unchecked(first*0x10000+second)^xor;
            transport[target]=(byte)word;transport[target+1]=(byte)(word>>8);transport[target+2]=(byte)(word>>16);transport[target+3]=(byte)(word>>24);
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
        else expanded=Expand974(transport,12,12+(int)sourceBytes,(int)expandedBytes);
        Check(expanded.AsSpan(8),U(expanded,0),U(expanded,4));
        return new Document(file.Slice(0,0x124).ToArray(),expanded,file.Slice((int)end).ToArray(),version,subtype);
    }
    internal static byte[] Expand(ReadOnlySpan<byte> source,int length)=>Expand974(source.ToArray(),0,source.Length,length);
    // 974: no copy of the ring. Its cursor starts at0xFEE and moves with the output, so ring byte i was written 1 to 4096 output bytes ago
    // or not at all. 42FB13 zeroes only0xFEE bytes. Do not invent the remaining initial dictionary bytes; references to those before a
    // write fail closed.
    private static byte[] Expand974(byte[] source,int input,int end,int length)
    {
        var output=new byte[length];int at=0;uint flags=0;
        while(input<end&&at<length)
        {
            flags>>=1;
            if((flags&0x100)==0)flags=(uint)(source[input++]|0xff00);
            if((flags&1)!=0)
            {
                if(input>=end)throw new InvalidDataException("Truncated native literal.");
                output[at++]=source[input++];
            }
            else
            {
                if(end-input<2)throw new InvalidDataException("Truncated native match.");
                int first=source[input++],second=source[input++],read=first|((second&0xf0)<<4),count=(second&15)+3;
                if(count>length-at)throw new InvalidDataException("Native match exceeds output extent.");
                int from=at-1-((0xfee+at-read-1)&0xfff),stop=at+count;
                for(;from<0&&at<stop;from++,read++,at++) // before the first output byte: the zeroed start, already zero in the output
                    if((read&0xfff)>=0xfee)throw new InvalidDataException("Native match needs unproved initial dictionary bytes.");
                while(at<stop)output[at++]=output[from++];
            }
        }
        if(input!=end||at!=length)throw new InvalidDataException("Native decompression did not consume exact extents.");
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
        Checksums963(bytes,out uint msb,out uint lsb);
        if(msb!=expectedMsb||lsb!=expectedLsb)throw new InvalidDataException("Native save CRC mismatch.");
    }
}
}
