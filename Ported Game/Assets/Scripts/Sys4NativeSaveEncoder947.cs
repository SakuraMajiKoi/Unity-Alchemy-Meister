#nullable enable
using System;
using System.Buffers.Binary;

namespace Kamidori.Scripting
{
// Pure in-memory native type3/20 writer: packet ->payload ->S4SD container.
// Native40D1E0 (payload) and430500 (container). No file, UI, VM or save-gate
// connection; Sys4NativeSaveSlot710.RequireCompleteCandidate stays closed.
// Thread use: no static mutable state (the two CRC tables are never written after
// initialization) and packets are immutable, so concurrent calls are independent.
internal static class Sys4NativeSaveEncoder947
{
    internal const int FramesAt=0x5304,FrameBytes=0x414;
    internal const int RecordStride=0x2e5*4;            //40DDD5 advances0xB94 bytes.
    private const int PrimaryAt=0x34,SecondaryAt=0x4e4;
    private const int RecordAllocationWords=0x2e8,FinalAllocationWords=0x2f1; //40D422..40D43C.
    private static readonly uint[] MsbTable=Table(false),LsbTable=Table(true);

    //40D412 appends four zero bytes, then truncates to whole DWORDs.
    internal static int StringWords(int terminatedBytes)=>checked(terminatedBytes+4)/4;

    // Normal entry point: admitted packet to complete container bytes.
    internal static byte[] Encode(Sys4NativeSavePacket947 packet,Sys4NativeSaveHeader947 header,Keys keys,ReadOnlySpan<byte> appendedHistory)=>Encode(packet,header,keys,appendedHistory,out _);
    internal static byte[] Encode(Sys4NativeSavePacket947 packet,Sys4NativeSaveHeader947 header,Keys keys,ReadOnlySpan<byte> appendedHistory,out byte[] payload)
    {
        if(header==null)throw new ArgumentNullException(nameof(header));
        payload=EncodePayload(packet);var identity=packet.Admission!.GameIdentity.Span;
        Sys4NativeSavePacket947.Require(identity.Slice(0,identity.IndexOf((byte)0)).SequenceEqual(header.GameIdentity),Sys4NativeSaveSection947.GameHeader,"game identity differs from the admitted source");
        return EncodeContainer(payload,header,keys,appendedHistory);
    }
    internal static byte[] EncodePayload(Sys4NativeSavePacket947 packet)
    {
        if(packet==null)throw new ArgumentNullException(nameof(packet));
        Sys4NativeSavePacket947.Require(packet.Admission!=null,Sys4NativeSaveSection947.Header,"bank counts were not checked against an admitted source layout");
        long stringBytes=0;for(int n=0;n<packet.StringCount;n++)stringBytes+=packet.StringBytes(n).Length+1L;
        Sys4NativeSavePacket947.Require(stringBytes<=int.MaxValue-4,Sys4NativeSaveSection947.Strings,"string bank is too large");
        int stringWords=StringWords((int)stringBytes),count=packet.Records.Length;
        long words=(long)packet.Cutoff*0x105+0x53ea+stringWords+FinalAllocationWords+(long)count*RecordAllocationWords;
        for(int bank=0;bank<6;bank++)words+=packet.BankCount(bank);
        long bytes=words*4-8;
        Sys4NativeSavePacket947.Require(bytes<=int.MaxValue-8,Sys4NativeSaveSection947.Allocation,"payload is too large");
        //Zero allocation: every byte not written below is zero in the native
        //corpus or uninitialized by the native writer (padding, tail, bank5).
        var p=new byte[(int)bytes];
        W(p,0,packet.Cutoff);W(p,4,packet.CutoffParent);W(p,8,packet.MusicTrack);
        for(int n=0;n<packet.SoundEffects.Length;n++)W(p,12+n*4,packet.SoundEffects[n]);
        for(int n=0;n<packet.PrimaryResources.Length;n++)
        {var row=packet.PrimaryResources[n];int at=PrimaryAt+n*12;W(p,at,row.Id);W(p,at+4,row.Flag);W(p,at+8,row.OpaqueWord);}
        for(int n=0;n<packet.SecondaryResources.Length;n++)
        {var row=packet.SecondaryResources[n];int at=SecondaryAt+n*20;W(p,at,row.Id);W(p,at+4,row.Parameter);W(p,at+8,row.Flag);W(p,at+12,row.OpaqueWord3);W(p,at+16,row.OpaqueWord4);}
        int cursor=FramesAt;
        foreach(var frame in packet.Frames)
        {
            var returns=frame.ReturnIndices;
            W(p,cursor,frame.Parent);W(p,cursor+4,frame.ScriptId);W(p,cursor+8,returns.Length);
            for(int n=0;n<returns.Length;n++)W(p,cursor+12+n*4,returns[n]);
            if(frame.StoppedAtUnmatchedReturn)W(p,cursor+12+returns.Length*4,-1);
            W(p,cursor+0x40c,frame.BlockIndex);W(p,cursor+0x410,frame.CodeIndex);cursor+=FrameBytes;
        }
        for(int bank=0;bank<6;bank++,cursor+=4)W(p,cursor,packet.BankCount(bank));
        foreach(int value in packet.Integers){W(p,cursor,value);cursor+=4;}
        cursor=Words(p,cursor,packet.FloatBits);
        W(p,cursor,stringWords);cursor+=4;int text=cursor;
        for(int n=0;n<packet.StringCount;n++){var value=packet.StringBytes(n);value.CopyTo(p.AsSpan(text));text+=value.Length+1;}
        cursor+=stringWords*4;
        cursor=Words(p,cursor,packet.IntegerPointers);cursor=Words(p,cursor,packet.StringPointers);cursor+=packet.IgnoredBank5Count*4;
        W(p,cursor,Sys4NativeSavePacket947.RecordWords*4);W(p,cursor+4,count);cursor+=8;
        foreach(var record in packet.Records){W(p,cursor,record.Id);Words(p,cursor+4,record.Words);cursor+=RecordStride;}
        W(p,cursor,packet.Manager4ACAC);W(p,cursor+4,packet.Manager4ACB0);Words(p,cursor+8,packet.CopiedRecord);
        return p;
    }

    // Transform keys. Native draws three CRT rand values (430552..430590) from
    // 558368, the generator opcode60 also uses, so a native save advances the
    // game RNG. The caller supplies the draws; no hidden RNG here.
    internal readonly struct Keys
    {
        internal readonly uint Xor;internal readonly ushort Divisor;
        internal Keys(uint xor,ushort divisor)
        {Sys4NativeSavePacket947.Require((divisor&1)!=0,Sys4NativeSaveSection947.Container,"pair divisor must be odd");Xor=xor;Divisor=divisor;}
        internal static Keys FromNativeDraws(int first,int second,int third)
        {
            Sys4NativeSavePacket947.Require((uint)first<=0x7fff&&(uint)second<=0x7fff&&(uint)third<=0x7fff,Sys4NativeSaveSection947.Container,"CRT rand value exceeds 0x7FFF");
            return new Keys(((uint)first<<16)+(uint)second,(ushort)(third|1));
        }
    }
    // appendedHistory is the separate opaque stream that follows the native
    // container (450E90, after430500 succeeds). It is not part of the packet.
    internal static byte[] EncodeContainer(ReadOnlySpan<byte> payload,Sys4NativeSaveHeader947 header,Keys keys,ReadOnlySpan<byte> appendedHistory)=>
        EncodeContainer(payload,header,keys,appendedHistory,null);
    // 963: checksums and compression depend on the payload alone, so a caller may
    // have them ready before the header and the keys exist.
    internal static byte[] Pack963(ReadOnlySpan<byte> payload)
    {
        var expanded=new byte[payload.Length+8];payload.CopyTo(expanded.AsSpan(8));
        W(expanded,0,Crc(payload,false));W(expanded,4,Crc(payload,true));return Compress(expanded);
    }
    // packed: null, or Pack963 of exactly this payload.
    internal static byte[] EncodeContainer(ReadOnlySpan<byte> payload,Sys4NativeSaveHeader947 header,Keys keys,ReadOnlySpan<byte> appendedHistory,byte[]? packed)
    {
        if(header==null)throw new ArgumentNullException(nameof(header));
        Sys4NativeSavePacket947.Require((keys.Divisor&1)!=0,Sys4NativeSaveSection947.Container,"pair divisor must be odd");
        Sys4NativeSavePacket947.Require(payload.Length>0&&(payload.Length&3)==0,Sys4NativeSaveSection947.Container,"payload is not a whole number of DWORDs");
        //Encoded bytes are at most twice the raw transport.
        Sys4NativeSavePacket947.Require((long)payload.Length*2+appendedHistory.Length+0x1000<=int.MaxValue,Sys4NativeSaveSection947.Container,"container is too large");
        int expanded=payload.Length+8;byte[] stored=packed??Pack963(payload);
        //Reader42FAF2 takes equal lengths as raw storage. Whether and how the
        //native writer stores raw is unproved, and no corpus file does.
        Sys4NativeSavePacket947.Require(stored.Length<expanded,Sys4NativeSaveSection947.Container,"incompressible payload needs the unproved native raw-storage form");
        int words=stored.Length/4+13; //43074B..430751; the slack after the stream is uninitialized natively.
        var transport=new byte[words*4];
        W(transport,0,(uint)expanded);W(transport,4,(uint)expanded);W(transport,8,(uint)stored.Length);stored.AsSpan().CopyTo(transport.AsSpan(12));
        const int Body=Sys4NativeSaveContainer710.HeaderBytes;
        var file=new byte[Body+words*8+appendedHistory.Length];
        header.Write(file.AsSpan(0,0x124),expanded);
        uint xor=keys.Xor,divisorState=keys.Divisor;
        for(int n=0;n<words;n++)
        {
            uint word=Sys4NativeSaveContainer710.U(transport,n*4)^xor,divisor=divisorState&0xffff;
            W(file,Body+n*8,(word>>16)*divisor);W(file,Body+n*8+4,(word&0xffff)*divisor);
            xor=unchecked(xor+0x0b0b0b0b);divisorState=unchecked(divisorState+0xb02);
        }
        var body=file.AsSpan(Body,words*8);
        W(file,0x124,(uint)words*2);W(file,0x128,Crc(body,false));W(file,0x12c,Crc(body,true));W(file,0x130,keys.Xor);W(file,0x134,(uint)keys.Divisor);
        appendedHistory.CopyTo(file.AsSpan(Body+words*8));
        return file;
    }

    // LZSS with a4096-byte ring,18-byte maximum and3-byte minimum match.
    // ATTRIBUTION: Insert, Remove and the main loop are an adaptation of LZSS.C
    // by Haruhiko Okumura (1989). The workspace holds no copy of that file or of
    // its terms; confirming them before redistribution is an open item.
    // EVIDENCE LIMIT: native compressor42F810 has no admitted listing. That this
    // matcher makes the same choices rests on equal streams for the331 corpus
    // files (191 distinct), the0xD430-byte native object (43065C) and the
    // zero-filled ring of reader42FB13, not on native code.
    // 963: every node keeps its18 bytes as big-endian words, taken when it is
    // inserted. They cannot change while it is in the tree: text[tail] is written
    // only after node tail was removed, and only nodes from tail-17 on, which are
    // inserted later, cover that byte. One word comparison then gives the same
    // direction, and the same "longer than the best so far", as byte by byte.
    // The visited nodes, their order and the chosen match are unchanged.
    private struct Node963{internal ulong First,Second;internal int Left,Right;internal ushort Last;}
    internal static byte[] Compress(byte[] source)
    {
        const int Ring=4096,Longest=18,Shortest=3,Nil=Ring;
        var text=new byte[Ring+Longest-1];
        var tree=new Node963[Ring+257];var parent=new int[Ring+1];
        for(int n=Ring+1;n<tree.Length;n++)tree[n].Right=Nil;
        for(int n=0;n<Ring;n++)parent[n]=Nil;
        int matchAt=0,matchLength=0;
        void Insert(int node)
        {
            ulong first=BinaryPrimitives.ReadUInt64BigEndian(text.AsSpan(node,8)),second=BinaryPrimitives.ReadUInt64BigEndian(text.AsSpan(node+8,8));
            ushort last=BinaryPrimitives.ReadUInt16BigEndian(text.AsSpan(node+16,2));
            int at=Ring+1+text[node],best=0,next;
            tree[node].First=first;tree[node].Second=second;tree[node].Last=last;tree[node].Left=tree[node].Right=Nil;
            next=tree[at].Right;if(next==Nil){tree[at].Right=node;parent[node]=at;matchLength=0;return;}
            while(true)
            {
                at=next;ref var other=ref tree[at];bool larger;ulong difference=first^other.First;
                if(difference!=0)
                {
                    larger=first>other.First;
                    if(best<8&&(best==0||difference>>(56-8*best)==0))
                    {int length=best;while(difference>>(56-8*length)==0)length++;if(length>best){best=length;matchAt=at;}}
                }
                else
                {
                    int length;difference=second^other.Second;
                    if(difference!=0){larger=second>other.Second;length=8;while(difference>>(120-8*length)==0)length++;}
                    else if(last!=other.Last){larger=last>other.Last;length=(last>>8)==(other.Last>>8)?17:16;}
                    else{matchAt=at;matchLength=Longest;Replace(at,node);return;}
                    if(length>best){best=length;matchAt=at;}
                }
                next=larger?other.Right:other.Left;
                if(next==Nil){if(larger)other.Right=node;else other.Left=node;parent[node]=at;matchLength=best;return;}
            }
        }
        void Replace(int at,int node)
        {
            int up=parent[at],l=tree[at].Left,g=tree[at].Right;
            parent[node]=up;tree[node].Left=l;tree[node].Right=g;parent[l]=node;parent[g]=node;
            if(tree[up].Right==at)tree[up].Right=node;else tree[up].Left=node;
            parent[at]=Nil;
        }
        void Remove(int node)
        {
            if(parent[node]==Nil)return;
            int next,l=tree[node].Left,g=tree[node].Right;
            if(g==Nil)next=l;
            else if(l==Nil)next=g;
            else
            {
                next=l;
                if(tree[next].Right!=Nil)
                {
                    do next=tree[next].Right;while(tree[next].Right!=Nil);
                    int inner=tree[next].Left;tree[parent[next]].Right=inner;parent[inner]=parent[next];tree[next].Left=l;parent[l]=next;
                }
                tree[next].Right=g;parent[g]=next;
            }
            int up=parent[node];parent[next]=up;
            if(tree[up].Right==node)tree[up].Right=next;else tree[up].Left=next;
            parent[node]=Nil;
        }
        var output=new byte[checked(source.Length+source.Length/8+2)];int written=1,flagAt=0,mask=1,read=0;
        int tail=0,head=Ring-Longest,ahead=Math.Min(Longest,source.Length);
        Array.Copy(source,0,text,head,ahead);read=ahead;
        int run=ahead>0?1:0;for(int n=1;n<ahead;n++)run=source[n]==source[n-1]?run+1:1; //Equal bytes ending at source[read-1].
        for(int n=1;n<=Longest;n++)Insert(head-n);
        Insert(head);
        while(ahead>0)
        {
            if(mask==0x100){flagAt=written++;mask=1;}
            if(matchLength>ahead)matchLength=ahead;
            if(matchLength<Shortest){matchLength=1;output[flagAt]|=(byte)mask;output[written++]=text[head];}
            else{output[written++]=(byte)matchAt;output[written++]=(byte)((matchAt>>4&0xf0)|(matchLength-Shortest));}
            mask<<=1;int used=matchLength;
            for(int n=0;n<used;n++)
            {
                Remove(tail);
                bool more=read<source.Length;
                if(more)
                {
                    byte value=source[read];run=value==source[read-1]?run+1:1;read++;
                    text[tail]=value;if(tail<Longest-1)text[tail+Ring]=value;
                }
                tail=(tail+1)&(Ring-1);head=(head+1)&(Ring-1);
                // The19 bytes from head-1 on are equal, so the node inserted just
                // before has the same18-byte key. The tree never holds two equal
                // keys, so the full search would end there with a longest match.
                if(more&&run>Longest)
                {
                    int before=(head-1)&(Ring-1);tree[head].First=tree[before].First;tree[head].Second=tree[before].Second;tree[head].Last=tree[before].Last;
                    matchAt=before;matchLength=Longest;Replace(before,head);
                }
                else if(more||--ahead>0)Insert(head);
            }
        }
        Array.Resize(ref output,written);return output;
    }
    internal static void W(Span<byte> bytes,int at,uint value)=>BinaryPrimitives.WriteUInt32LittleEndian(bytes.Slice(at,4),value);
    private static void W(Span<byte> bytes,int at,int value)=>BinaryPrimitives.WriteInt32LittleEndian(bytes.Slice(at,4),value);
    private static int Words(Span<byte> bytes,int at,ReadOnlySpan<uint> values)
    {foreach(uint value in values){W(bytes,at,value);at+=4;}return at;}
    private static uint[] Table(bool reflected)
    {
        var table=new uint[256];
        for(uint n=0;n<256;n++)
        {
            uint value=reflected?n:n<<24;
            for(int bit=0;bit<8;bit++)value=reflected?((value&1)!=0?(value>>1)^0xedb88320:value>>1):((value&0x80000000)!=0?(value<<1)^0x04c11db7:value<<1);
            table[n]=value;
        }
        return table;
    }
    private static uint Crc(ReadOnlySpan<byte> bytes,bool reflected) //42FD60/42FDB0.
    {
        uint value=uint.MaxValue;
        if(reflected)foreach(byte b in bytes)value=(value>>8)^LsbTable[(value^b)&255];
        else foreach(byte b in bytes)value=(value<<8)^MsbTable[(value>>24)^b];
        return ~value;
    }
}
}
