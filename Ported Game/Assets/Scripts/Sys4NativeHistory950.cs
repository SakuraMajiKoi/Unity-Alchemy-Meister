#nullable enable
using System;
using System.IO;

namespace Kamidori.Scripting
{
// The message names a structural reason only; never text, a name or a voice.
internal static class Sys4NativeHistoryRefusal950
{
    internal const string Prefix="Native message history refused; ";
    internal static InvalidDataException Because(string reason)=>new InvalidDataException(Prefix+reason);
}

// Immutable message history of one numbered save: the block after the S4SD
// container. Native writer450E90, reader457B30 (57B92..57D9E). Text stays opaque
// CP932 bytes: possibly from protected scenes, so it is never decoded here.
// EVIDENCE LIMIT: 450E90 has no admitted listing. The format is proved by the
// reader and by exact rebuilds of the corpus; that the writer stores both live
// vectors unfiltered and without a cap is inferred.
internal sealed class Sys4NativeHistory950
{
    internal const int SlotCount=10; //44EE10 allocates ten layouts;457A10 indexes D44 by slot.
    private const int GroupBytes=8,RecordBytes=0x2c,HeaderBytes=12;
    internal const uint MessageStart=1;

    internal readonly struct Group
    {
        internal readonly int Slot,RecordIndex; //D34 entry; the index may equal or exceed the record count.
        internal Group(int slot,int recordIndex){Slot=slot;RecordIndex=recordIndex;}
    }
    // D24 record without its inline string object, in saved word order.
    internal sealed class Record
    {
        private readonly byte[] text;
        internal readonly int Slot,Left,Top,Right,Bottom,Effect,Size;internal readonly uint Word550,Word554,Word558,Flags;
        internal ReadOnlySpan<byte> Text=>text; //No terminator.
        internal Record(int slot,int left,int top,int right,int bottom,uint word550,uint word554,uint word558,int effect,int size,uint flags,ReadOnlySpan<byte> text)
        {
            RequireSlot(slot);Require(text.IndexOf((byte)0)<0,"a record string contains a terminator");
            Slot=slot;Left=left;Top=top;Right=right;Bottom=bottom;Word550=word550;Word554=word554;Word558=word558;Effect=effect;Size=size;Flags=flags;this.text=text.ToArray();
        }
    }
    private readonly Group[] groups;private readonly Record[] records;
    internal ReadOnlySpan<Group> Groups=>groups;
    internal ReadOnlySpan<Record> Records=>records;
    internal Sys4NativeHistory950(ReadOnlySpan<Group> groups,ReadOnlySpan<Record> records)
    {
        foreach(var group in groups){RequireSlot(group.Slot);Require(group.RecordIndex>=0,"a group index is negative");}
        foreach(var record in records)Require(record!=null,"a record is absent");
        this.groups=groups.ToArray();this.records=records.ToArray();
    }

    //457CC5..457D9E: after appending, the loader removes records from the end up
    //to and including the last message start. Groups are not trimmed.
    internal Sys4NativeHistory950 AfterNativeLoad()
    {
        int count=records.Length;
        while(count>0&&(records[--count].Flags&MessageStart)==0){}
        return new Sys4NativeHistory950(groups,records.AsSpan(0,count));
    }

    internal static Sys4NativeHistory950 Read(ReadOnlySpan<byte> trailer,int maximumBytes)
    {
        // Native457B9A/457BA7 logs and returns before its clear, so the previous
        // session's messages would survive the load. That is deliberately refused.
        Require(trailer.Length>0,"the trailer is absent; native would keep the previous session's history");
        Require(trailer.Length>HeaderBytes,"the trailer header is truncated");
        uint expandedBytes=U(trailer,0),stored=U(trailer,8);
        Require(expandedBytes==U(trailer,4),"the two expanded lengths differ");
        Require(stored==(uint)(trailer.Length-HeaderBytes),"the stored length differs from the trailer extent");
        //One LZSS flag byte and eight two-byte matches produce at most144 bytes.
        Require(expandedBytes>=16&&expandedBytes<=maximumBytes&&expandedBytes<=(long)stored*9,"the expanded length is invalid");
        var source=trailer.Slice(HeaderBytes);
        byte[] expanded;
        if(stored==expandedBytes)expanded=source.ToArray(); //42FAF2.
        else
        {
            try{expanded=Sys4NativeSaveContainer710.Expand(source,(int)expandedBytes);}
            catch(InvalidDataException){throw Sys4NativeHistoryRefusal950.Because("the compressed stream is damaged");}
        }
        return Parse(expanded);
    }
    private static Sys4NativeHistory950 Parse(ReadOnlySpan<byte> p)
    {
        int at=0;
        int groupCount=Count(p,ref at,GroupBytes,"group");var groups=new Group[groupCount];
        for(int n=0;n<groupCount;n++,at+=GroupBytes)groups[n]=new Group(I(p,at),I(p,at+4));
        int recordCount=Count(p,ref at,RecordBytes,"record"),recordsAt=at;at+=recordCount*RecordBytes;
        int words=Count(p,ref at,4,"string word");
        Require(at+words*4==p.Length,"bytes follow the string block");
        var text=p.Slice(at).ToArray();for(int n=0;n<text.Length;n++)text[n]^=0xff; //457CA7 inverts each word.
        var records=new Record[recordCount];int cursor=0;
        for(int n=0,row=recordsAt;n<recordCount;n++,row+=RecordBytes)
        {
            int length=text.AsSpan(cursor).IndexOf((byte)0);
            Require(length>=0,"a record string is unterminated");
            records[n]=new Record(I(p,row),I(p,row+4),I(p,row+8),I(p,row+12),I(p,row+16),U(p,row+20),U(p,row+24),U(p,row+28),I(p,row+32),I(p,row+36),U(p,row+40),text.AsSpan(cursor,length));
            cursor+=length+1;
        }
        //The remaining1..4 bytes are uninitialized native heap; no reader uses them.
        Require(words==Words(cursor),"the string word count differs from the native rule");
        return new Sys4NativeHistory950(groups,records);
    }

    // DELIBERATE DIVERGENCE: native leaves the1..4 padding bytes, and Size of a
    // new voice or metadata record, uninitialized. Both are written as zero. A
    // Size word that came from a file is kept, as the native vector keeps it.
    // originalPadding only lets a test reproduce a native file exactly.
    internal byte[] Write(ReadOnlySpan<byte> originalPadding=default)
    {
        long textBytes=0;foreach(var record in records)textBytes+=record.Text.Length+1L;
        long total=12+(long)groups.Length*GroupBytes+(long)records.Length*RecordBytes+(textBytes/4+1)*4;
        Require(total<=int.MaxValue/2,"the history is too large");
        int words=Words((int)textBytes),padding=words*4-(int)textBytes;
        Require(originalPadding.Length==0||originalPadding.Length==padding,"the supplied padding has the wrong length");
        var p=new byte[(int)total];int at=0;
        W(p,ref at,groups.Length);
        foreach(var group in groups){W(p,ref at,group.Slot);W(p,ref at,group.RecordIndex);}
        W(p,ref at,records.Length);
        foreach(var r in records)
        {
            W(p,ref at,r.Slot);W(p,ref at,r.Left);W(p,ref at,r.Top);W(p,ref at,r.Right);W(p,ref at,r.Bottom);
            W(p,ref at,r.Word550);W(p,ref at,r.Word554);W(p,ref at,r.Word558);W(p,ref at,r.Effect);W(p,ref at,r.Size);W(p,ref at,r.Flags);
        }
        W(p,ref at,words);int textAt=at;
        foreach(var r in records){r.Text.CopyTo(p.AsSpan(at));at+=r.Text.Length+1;}
        originalPadding.CopyTo(p.AsSpan(at));
        for(int n=textAt;n<p.Length;n++)p[n]^=0xff;
        byte[] stored=Sys4NativeSaveEncoder947.Compress(p);
        //The reader accepts raw storage, but whether42F810 makes it is unproved.
        Require(stored.Length<p.Length,"incompressible history needs the unproved native raw-storage form");
        var file=new byte[HeaderBytes+stored.Length];int header=0;
        W(file,ref header,p.Length);W(file,ref header,p.Length);W(file,ref header,stored.Length);stored.CopyTo(file,HeaderBytes);
        return file;
    }
    private static int Words(int textBytes)=>textBytes/4+1; //Exact for all corpus trailers.
    private static int Count(ReadOnlySpan<byte> p,ref int at,int stride,string name)
    {
        Require(p.Length-at>=4,"the "+name+" count is truncated");
        int count=I(p,at);at+=4;
        Require(count>=0&&(long)count*stride<=p.Length-at,"the "+name+" count exceeds the block");
        return count;
    }
    private static uint U(ReadOnlySpan<byte> p,int at)=>Sys4NativeSaveContainer710.U(p,at);
    private static int I(ReadOnlySpan<byte> p,int at)=>unchecked((int)U(p,at));
    private static void W(byte[] p,ref int at,int value)=>W(p,ref at,unchecked((uint)value));
    private static void W(byte[] p,ref int at,uint value)
    {System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(p.AsSpan(at,4),value);at+=4;}
    private static void RequireSlot(int slot)=>Require((uint)slot<SlotCount,"a layout slot is outside the ten native slots");
    internal static void Require(bool ok,string reason){if(!ok)throw Sys4NativeHistoryRefusal950.Because(reason);}
}
}
