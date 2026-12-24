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
    // ATTRIBUTION: the main loop is an adaptation of LZSS.C by Haruhiko Okumura
    // (1989), and the match choice is the one of its binary search trees. The
    // workspace holds no copy of that file or of its terms; confirming them
    // before redistribution is an open item.
    // EVIDENCE LIMIT: native compressor42F810 has no admitted listing. That this
    // matcher makes the same choices rests on equal streams for the331 corpus
    // files (191 distinct), the0xD430-byte native object (43065C) and the
    // zero-filled ring of reader42FB13, not on native code.
    // 964: a sorted list instead of the trees, with the same choice. A tree (one
    // per first byte) is fixed by two things: the order of its18-byte keys and an
    // age for every node, because no node is ever younger than its parent:
    // - an inserted node becomes a leaf, so it gets the youngest age;
    // - a node that replaces an equal key takes its place, so it takes its age;
    // - a removed node with two children gives its place, so its age, to the
    //   greatest key of its left subtree, its neighbour in the list. With fewer
    //   children the subtree moves up and no age changes. It has a left (right)
    //   child exactly when the neighbour before (after) it is in the same tree
    //   and younger, because of two neighbours one is above the other.
    // The search took the first node of its path with the longest common prefix.
    // The nodes with that prefix are consecutive keys, the path meets the topmost
    // of them first, and that is the oldest. NativeSavePlainLzss947 keeps the
    // trees for the tests.
    private struct Node964
    {
        internal int Before,After; //Neighbours in key order; Before is -1 outside the list.
        internal int Age;          //Smaller is older.
        internal int Common;       //Equal leading bytes of this key and the key After.
    }
    private const int Ring=4096,Longest=18,Shortest=3,End=Ring; //End closes the list on both sides.
    internal static byte[] Compress(byte[] source)
    {
        var text=new byte[Ring+Longest-1];var nodes=new Node964[Ring+1];var recent=new ushort[0x10100];
        for(int n=0;n<Ring;n++)nodes[n].Before=-1;
        nodes[End].Before=nodes[End].After=End;
        var output=new byte[checked(source.Length+source.Length/8+2)];int written=1,flagAt=0,mask=1,read=0,age=0;
        int tail=0,head=Ring-Longest,ahead=Math.Min(Longest,source.Length);
        Array.Copy(source,0,text,head,ahead);read=ahead;
        for(int n=1;n<=Longest;n++)Insert(nodes,text,recent,head-n,-1,age++);
        int equal=Insert(nodes,text,recent,head,-1,age++); //The node with the same key that head replaced, or -1.
        while(ahead>0)
        {
            if(mask==0x100){flagAt=written++;mask=1;}
            int length,matchAt=equal;
            if(equal>=0)length=Longest;
            else
            {
                int before=nodes[nodes[head].Before].Common,after=nodes[head].Common,oldest=int.MaxValue;length=Math.Max(before,after);
                if(length>=Shortest)
                {
                    for(int at=head;before>=length;){at=nodes[at].Before;ref var node=ref nodes[at];if(node.Age<oldest){oldest=node.Age;matchAt=at;}before=nodes[node.Before].Common;}
                    for(int at=head;after>=length;){at=nodes[at].After;ref var node=ref nodes[at];if(node.Age<oldest){oldest=node.Age;matchAt=at;}after=node.Common;}
                }
            }
            if(length>ahead)length=ahead;
            if(length<Shortest){length=1;output[flagAt]|=(byte)mask;output[written++]=text[head];}
            else{output[written++]=(byte)matchAt;output[written++]=(byte)((matchAt>>4&0xf0)|(length-Shortest));}
            mask<<=1;
            // Inside a run of one byte every node replaces the one before it. When
            // the next bytes continue the run, only the last of these moves counts.
            if(length==Longest&&equal==((head-1)&(Ring-1))&&source.Length-read>=Longest)
            {
                byte value=text[head];int same=0;while(same<Longest&&source[read+same]==value)same++;
                if(same==Longest)
                {
                    for(int n=0;n<Longest;n++){Remove(nodes,tail);text[tail]=value;if(tail<Longest-1)text[tail+Ring]=value;tail=(tail+1)&(Ring-1);}
                    read+=Longest;int last=head;head=(head+Longest)&(Ring-1);Replace(nodes,text,recent,last,head);equal=(head-1)&(Ring-1);continue;
                }
            }
            for(int n=0;n<length;n++)
            {
                Remove(nodes,tail);
                bool more=read<source.Length;
                if(more){byte value=source[read++];text[tail]=value;if(tail<Longest-1)text[tail+Ring]=value;}
                tail=(tail+1)&(Ring-1);head=(head+1)&(Ring-1);
                if(more||--ahead>0)equal=Insert(nodes,text,recent,head,equal,age++);
            }
        }
        Array.Resize(ref output,written);return output;
    }
    private static void Remove(Node964[] nodes,int at)
    {
        ref var node=ref nodes[at];int before=node.Before;if(before<0)return;
        ref var left=ref nodes[before];ref var right=ref nodes[node.After];
        if(left.Common>0&&node.Common>0&&left.Age>node.Age&&right.Age>node.Age)left.Age=node.Age;
        left.After=node.After;right.Before=before;if(node.Common<left.Common)left.Common=node.Common;node.Before=-1;
    }
    // Puts the key at head into the list. Returns the node with the same key that
    // it replaced, or -1. equal: what the call for the position before returned.
    // The place is found from the neighbours of the position before: two keys that
    // share n bytes are followed by keys that share n-1 and have the same order.
    private static int Insert(Node964[] nodes,byte[] text,ushort[] recent,int head,int equal,int age)
    {
        int at=-1,common=0;bool forward=true; //Key at is before (forward) or after key head and shares common bytes.
        if(equal>=0&&nodes[equal=(equal+1)&(Ring-1)].Before>=0)
        {
            int difference=text[head+Longest-1]-text[equal+Longest-1];
            if(difference==0){Replace(nodes,text,recent,equal,head);return equal;}
            at=equal;common=Longest-1;forward=difference>0;
        }
        else
        {
            ref var last=ref nodes[(head-1)&(Ring-1)];
            if(last.Before>=0)
            {
                int before=nodes[last.Before].Common,after=last.Common;
                int left=before>1?(last.Before+1)&(Ring-1):End,right=after>1?(last.After+1)&(Ring-1):End;
                if(left!=End&&nodes[left].Before<0)left=End;
                if(right!=End&&nodes[right].Before<0)right=End;
                if(left!=End&&(right==End||before>=after)){at=left;common=before-1;}
                else if(right!=End){at=right;common=after-1;forward=false;}
            }
            if(at<0)
            {
                at=Start(nodes,text,recent,head);
                if(at!=End)
                {
                    while(common<Longest&&text[at+common]==text[head+common])common++;
                    if(common==Longest){Replace(nodes,text,recent,at,head);return at;}
                    forward=text[at+common]<text[head+common];
                }
            }
        }
        // Keys that share more with key at than head does are on the same side of head.
        int lower,upper,lowerCommon,upperCommon;
        if(forward)while(true)
        {
            int shared=nodes[at].Common,next=nodes[at].After;
            if(shared<common||next==End){lower=at;upper=next;lowerCommon=common;upperCommon=shared;break;}
            if(shared==common)
            {
                while(common<Longest&&text[next+common]==text[head+common])common++;
                if(common==Longest){Replace(nodes,text,recent,next,head);return next;}
                if(text[next+common]>text[head+common]){lower=at;upper=next;lowerCommon=shared;upperCommon=common;break;}
            }
            at=next;
        }
        else while(true)
        {
            int next=nodes[at].Before,shared=nodes[next].Common;
            if(shared<common||next==End){lower=next;upper=at;lowerCommon=shared;upperCommon=common;break;}
            if(shared==common)
            {
                while(common<Longest&&text[next+common]==text[head+common])common++;
                if(common==Longest){Replace(nodes,text,recent,next,head);return next;}
                if(text[next+common]<text[head+common]){lower=next;upper=at;lowerCommon=common;upperCommon=shared;break;}
            }
            at=next;
        }
        ref var node=ref nodes[head];node.Before=lower;node.After=upper;node.Common=upperCommon;node.Age=age;
        nodes[lower].After=head;nodes[lower].Common=lowerCommon;nodes[upper].Before=head;
        Remember(text,recent,head);return -1;
    }
    private static void Replace(Node964[] nodes,byte[] text,ushort[] recent,int old,int head)
    {
        ref var node=ref nodes[old];nodes[node.Before].After=head;nodes[node.After].Before=head;nodes[head]=node;node.Before=-1;
        Remember(text,recent,head);
    }
    // recent: one more than the last position with these two bytes, then with this first byte; 0 for none.
    private static void Remember(byte[] text,ushort[] recent,int head)
    {int first=text[head];recent[first<<8|text[head+1]]=recent[0x10000+first]=(ushort)(head+1);}
    // Any node near the place of a key whose neighbours are not known.
    private static int Start(Node964[] nodes,byte[] text,ushort[] recent,int head)
    {
        int first=text[head],second=text[head+1],at=recent[first<<8|second]-1;
        if(at>=0&&nodes[at].Before>=0&&text[at]==first&&text[at+1]==second)return at;
        for(int n=first;n>=0;n--){at=recent[0x10000+n]-1;if(at>=0&&nodes[at].Before>=0&&text[at]==n)return at;}
        return End;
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
