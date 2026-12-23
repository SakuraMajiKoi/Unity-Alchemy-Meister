#nullable enable
using System;

namespace Kamidori.Scripting
{
internal enum Sys4NativeSaveSection947
{
    Header,SoundEffects,PrimaryResources,SecondaryResources,Frames,Integers,Floats,Strings,
    PointerBanks,IgnoredBank5,Records,CopiedRecord,Allocation,GameHeader,Container
}
// Every refusal names its section and reason. Never contains saved text.
internal sealed class Sys4NativeSaveRefusal947:InvalidOperationException
{
    internal readonly Sys4NativeSaveSection947 Section;
    internal readonly string Reason;
    internal Sys4NativeSaveRefusal947(Sys4NativeSaveSection947 section,string reason):base("Native save packet refused; "+section+": "+reason)
    {Section=section;Reason=reason;}
}

// Complete typed content of one native type3/20 numbered-save payload. Native
// writer40D1E0@40DA53..40DF20, reader40FAA0. This is the shared contract between
// a live-session producer and Sys4NativeSaveEncoder947; it owns copies of all
// input and grants no file write, session adoption or shipping-save permission.
// Derived fields are not stored, so they cannot disagree with their source:
// cutoff (frames-1), cutoff parent, bank counts, string words, record header.
internal sealed class Sys4NativeSavePacket947
{
    internal const int SoundEffectCount=10;     //40DA94 ECX=0xA.
    internal const int PrimaryCount=100;        //40DAAD 0x12C DWORDs, 3 per row.
    internal const int SecondaryCount=1000;     //40DAB2 0x4E20 bytes,20 per row.
    internal const int ReturnCapacity=256;      //40DC1E 0x100 DWORDs per context.
    internal const int RecordWords=185;         //40DDB8 ECX=0xB9.
    // The writer clears and fills a fixed0xF624-byte scratch area (40DA5C):
    //0x5304+40*0x414, ending exactly at the cutoff field VM+9D734. Script
    // preload refuses context slots>=0x28 (41A14A). The type3 loader copies
    // cutoff*0x414 bytes with no bound (4107D8..4107EF), so more would corrupt it.
    internal const int MaximumFrames=40;

    internal sealed class Frame
    {
        private readonly int[] returns;
        internal readonly int Parent,BlockIndex,CodeIndex;
        internal readonly uint ScriptId;
        // Native40DB32 stores-1 in the next return slot BEFORE searching the
        // return footer. When no entry matches, it stops: the count excludes
        // the slot but its-1 stays in the saved bytes. True therefore means
        // "the live return stack was deeper than its encodable prefix". This
        // is the only unused return-stack content the native writer can make.
        internal readonly bool StoppedAtUnmatchedReturn;
        internal ReadOnlySpan<int> ReturnIndices=>returns;
        internal Frame(int parent,uint scriptId,ReadOnlySpan<int> returnIndices,int blockIndex,int codeIndex,bool stoppedAtUnmatchedReturn)
        {Parent=parent;ScriptId=scriptId;returns=returnIndices.ToArray();BlockIndex=blockIndex;CodeIndex=codeIndex;StoppedAtUnmatchedReturn=stoppedAtUnmatchedReturn;}
    }
    internal sealed class Record
    {
        private readonly uint[] words;
        internal readonly int Id;
        internal ReadOnlySpan<uint> Words=>words;
        internal Record(int id,ReadOnlySpan<uint> rawWords){Id=id;words=rawWords.ToArray();}
    }

    private readonly int[] soundEffects,integers;
    private readonly Sys4NativeSaveResources764.Primary[] primary;
    private readonly Sys4NativeSaveResources764.Secondary[] secondary;
    private readonly Frame[] frames;
    private readonly uint[] floatBits,integerPointers,stringPointers,copiedRecord;
    private readonly byte[][] strings;
    private readonly Record[] records;
    internal readonly int MusicTrack;               //VM+A5038.
    internal readonly int IgnoredBank5Count;        //Counted, but its words are never written (40DD79..40DD88).
    internal readonly uint Manager4ACAC,Manager4ACB0;
    // The source layout whose bank counts this packet was checked against.
    // Without one a packet can be inspected, but the encoder refuses it.
    internal readonly Sys4NativeGameAdmission711? Admission;
    internal int Cutoff=>frames.Length-1;
    internal int CutoffParent=>frames[frames.Length-1].Parent; //40DA72..40DA7B reads57FEC[cutoff].
    internal ReadOnlySpan<int> SoundEffects=>soundEffects;      //VM+144D8.
    internal ReadOnlySpan<Sys4NativeSaveResources764.Primary> PrimaryResources=>primary;       //VM+415C.
    internal ReadOnlySpan<Sys4NativeSaveResources764.Secondary> SecondaryResources=>secondary; //VM+4FDBC.
    internal ReadOnlySpan<Frame> Frames=>frames;
    internal ReadOnlySpan<int> Integers=>integers;              //Logical values:40DCB0..40DCD7 decodes the runtime key.
    internal ReadOnlySpan<uint> FloatBits=>floatBits;
    internal int StringCount=>strings.Length;
    internal ReadOnlySpan<byte> StringBytes(int index)=>strings[index]; //Opaque code-page bytes, no terminator.
    internal ReadOnlySpan<uint> IntegerPointers=>integerPointers; //Bank3, raw native process addresses.
    internal ReadOnlySpan<uint> StringPointers=>stringPointers;   //Bank4, raw native process addresses.
    internal ReadOnlySpan<Record> Records=>records;               //Ascending signed native tree order.
    internal ReadOnlySpan<uint> CopiedRecord=>copiedRecord;       //VM+4ACB4.
    internal int BankCount(int bank)=>bank switch
    {0=>integers.Length,1=>floatBits.Length,2=>strings.Length,3=>integerPointers.Length,4=>stringPointers.Length,5=>IgnoredBank5Count,
        _=>throw new ArgumentOutOfRangeException(nameof(bank))};

    internal Sys4NativeSavePacket947(int musicTrack,ReadOnlySpan<int> soundEffects,
        ReadOnlySpan<Sys4NativeSaveResources764.Primary> primaryResources,ReadOnlySpan<Sys4NativeSaveResources764.Secondary> secondaryResources,
        ReadOnlySpan<Frame> frames,ReadOnlySpan<int> integers,ReadOnlySpan<uint> floatBits,ReadOnlySpan<byte[]> strings,
        ReadOnlySpan<uint> integerPointers,ReadOnlySpan<uint> stringPointers,int ignoredBank5Count,
        ReadOnlySpan<Record> records,uint manager4ACAC,uint manager4ACB0,ReadOnlySpan<uint> copiedRecord,Sys4NativeGameAdmission711? admission=null)
    {
        Require(soundEffects.Length==SoundEffectCount,Sys4NativeSaveSection947.SoundEffects,"exactly 10 channel identities are required");
        Require(primaryResources.Length==PrimaryCount,Sys4NativeSaveSection947.PrimaryResources,"exactly 100 rows are required");
        Require(secondaryResources.Length==SecondaryCount,Sys4NativeSaveSection947.SecondaryResources,"exactly 1000 rows are required");
        Require(copiedRecord.Length==RecordWords,Sys4NativeSaveSection947.CopiedRecord,"exactly 185 words are required");
        Require(ignoredBank5Count>=0,Sys4NativeSaveSection947.IgnoredBank5,"count is negative");
        ValidateFrames(frames);
        for(int n=0;n<records.Length;n++)
        {
            Require(records[n]!=null&&records[n].Words.Length==RecordWords,Sys4NativeSaveSection947.Records,"every record needs exactly 185 words");
            Require(n==0||records[n-1].Id<records[n].Id,Sys4NativeSaveSection947.Records,"IDs are not strictly ascending");
        }
        this.strings=new byte[strings.Length][];
        for(int n=0;n<strings.Length;n++)
        {
            Require(strings[n]!=null,Sys4NativeSaveSection947.Strings,"entry "+n+" is absent");
            Require(strings[n].AsSpan().IndexOf((byte)0)<0,Sys4NativeSaveSection947.Strings,"entry "+n+" contains a terminator");
            this.strings[n]=(byte[])strings[n].Clone();
        }
        MusicTrack=musicTrack;this.soundEffects=soundEffects.ToArray();primary=primaryResources.ToArray();secondary=secondaryResources.ToArray();
        this.frames=frames.ToArray();this.integers=integers.ToArray();this.floatBits=floatBits.ToArray();
        this.integerPointers=integerPointers.ToArray();this.stringPointers=stringPointers.ToArray();IgnoredBank5Count=ignoredBank5Count;
        this.records=records.ToArray();Manager4ACAC=manager4ACAC;Manager4ACB0=manager4ACB0;this.copiedRecord=copiedRecord.ToArray();
        if(admission!=null){RequireAdmission(admission);Admission=admission;}
    }
    private static void ValidateFrames(ReadOnlySpan<Frame> frames)
    {
        const Sys4NativeSaveSection947 S=Sys4NativeSaveSection947.Frames;
        Require(frames.Length>0,S,"at least one frame is required");
        Require(frames.Length<=MaximumFrames,S,"more than 40 frames exceed the native context and scratch capacity");
        for(int n=0;n<frames.Length;n++)
        {
            var frame=frames[n];
            Require(frame!=null,S,"frame "+n+" is absent");
            // Fail closed on REVIEWED state, not on a native invariant. All331
            // corpus files (191 distinct) hold parent=index-1. Native code also
            // makes other parents:-11 marks a load callback (410682) and-10 a
            // transfer (418360 handles both), and preload stores the current
            // context as parent of an authored, possibly lower slot (41A13E..41A18A).
            Require(frame!.Parent>=-1&&frame.Parent<n,S,"frame "+n+" has unreviewed parent "+frame.Parent+"; only -1 or an earlier context is reviewed");
            Require(frame.BlockIndex>=-1&&frame.CodeIndex>=-1,S,"frame "+n+" footer index is below -1");
            int depth=frame.ReturnIndices.Length;
            Require(depth<=ReturnCapacity,S,"frame "+n+" return depth exceeds 256");
            Require(!frame.StoppedAtUnmatchedReturn||depth<ReturnCapacity,S,"frame "+n+" has no slot for an unmatched-return marker");
            foreach(int index in frame.ReturnIndices)Require(index>=0,S,"frame "+n+" return footer index is negative");
        }
        //40DBD9..40DBE1 forces the cutoff code index to-1.
        Require(frames[frames.Length-1].CodeIndex==-1,S,"cutoff frame has a child target");
    }
    internal static void Require(bool ok,Sys4NativeSaveSection947 section,string reason)
    {if(!ok)throw new Sys4NativeSaveRefusal947(section,reason);}

    // The writer sizes banks from S4IC header+F0 (VM+A515C), not from content.
    // The constructor enforces this when given an admission.
    internal void RequireAdmission(Sys4NativeGameAdmission711 admission)
    {
        if(admission==null)throw new ArgumentNullException(nameof(admission));
        for(int bank=0;bank<6;bank++)
            Require((uint)BankCount(bank)==admission.SavedLength(bank),bank switch
            {0=>Sys4NativeSaveSection947.Integers,1=>Sys4NativeSaveSection947.Floats,2=>Sys4NativeSaveSection947.Strings,
                5=>Sys4NativeSaveSection947.IgnoredBank5,_=>Sys4NativeSaveSection947.PointerBanks},"bank "+bank+" count differs from the admitted source layout");
    }

    // Lossless projection of an already framed native slot. Bytes that no
    // native instruction initializes are refused when nonzero, not dropped.
    internal static Sys4NativeSavePacket947 FromSlot(Sys4NativeSaveSlot710 slot,Sys4NativeGameAdmission711? admission=null)
    {
        if(slot==null)throw new ArgumentNullException(nameof(slot));
        var p=slot.Container.Payload.Span;
        var frames=new Frame[slot.Frames.Length];
        for(int n=0;n<frames.Length;n++)
        {
            var f=slot.Frames[n];int depth=f.ReturnIndices.Length,at=Sys4NativeSaveEncoder947.FramesAt+n*Sys4NativeSaveEncoder947.FrameBytes+12+depth*4;
            bool marker=depth<ReturnCapacity&&U(p,at)==uint.MaxValue;
            RequireZero(p.Slice(at+(marker?4:0),(ReturnCapacity-depth-(marker?1:0))*4),Sys4NativeSaveSection947.Frames,"frame "+n+" has unused return words the native writer cannot produce");
            frames[n]=new Frame(f.Parent,f.ScriptId,f.ReturnIndices,f.BlockIndex,f.CodeIndex,marker);
        }
        Require(slot.CutoffParent==frames[frames.Length-1].Parent,Sys4NativeSaveSection947.Header,"cutoff parent differs from the cutoff frame");
        var raw=slot.OpaqueStrings.Span;var strings=new byte[slot.BankCounts[2]][];int cursor=0;
        for(int n=0;n<strings.Length;n++)
        {
            int count=raw.Slice(cursor).IndexOf((byte)0);
            Require(count>=0,Sys4NativeSaveSection947.Strings,"entry "+n+" is unterminated");
            strings[n]=raw.Slice(cursor,count).ToArray();cursor+=count+1;
        }
        Require(slot.StringWords==Sys4NativeSaveEncoder947.StringWords(cursor),Sys4NativeSaveSection947.Strings,"word count differs from the native rule");
        RequireZero(raw.Slice(cursor),Sys4NativeSaveSection947.Strings,"nonzero bytes follow the last entry");
        RequireZero(p.Slice(slot.BankOffsets[5],slot.BankCounts[5]*4),Sys4NativeSaveSection947.IgnoredBank5,"uninitialized allocation words are nonzero");
        var saved=Sys4NativeSavedPresentation710.Read(slot);
        var records=new Record[saved.Records.Length];int recordAt=slot.RecordHeaderOffset+8;
        for(int n=0;n<records.Length;n++,recordAt+=Sys4NativeSaveEncoder947.RecordStride)
        {
            records[n]=new Record(saved.Records[n].Id,saved.Records[n].CopyWords());
            RequireZero(p.Slice(recordAt+4+RecordWords*4,Sys4NativeSaveEncoder947.RecordStride-4-RecordWords*4),Sys4NativeSaveSection947.Allocation,"record "+n+" padding is nonzero");
        }
        RequireZero(p.Slice(recordAt+8+RecordWords*4),Sys4NativeSaveSection947.Allocation,"bytes after the copied record are nonzero");
        return new Sys4NativeSavePacket947(slot.MusicTrack724,slot.SavedSeIdentities728,slot.Resources764.PrimaryRecords,slot.Resources764.SecondaryRecords,
            frames,Integers32(p,slot.BankOffsets[0],slot.BankCounts[0]),Words(p,slot.BankOffsets[1],slot.BankCounts[1]),strings,
            Words(p,slot.BankOffsets[3],slot.BankCounts[3]),Words(p,slot.BankOffsets[4],slot.BankCounts[4]),slot.BankCounts[5],
            records,saved.Manager4ACAC,saved.Manager4ACB0,Words(saved.CopiedRecord.Span,0,RecordWords),admission);
    }
    private static void RequireZero(ReadOnlySpan<byte> bytes,Sys4NativeSaveSection947 section,string reason)
    {foreach(byte value in bytes)if(value!=0)throw new Sys4NativeSaveRefusal947(section,reason);}
    private static uint U(ReadOnlySpan<byte> p,int at)=>Sys4NativeSaveContainer710.U(p,at);
    private static uint[] Words(ReadOnlySpan<byte> p,int at,int count)
    {var result=new uint[count];for(int n=0;n<count;n++)result[n]=U(p,at+n*4);return result;}
    private static int[] Integers32(ReadOnlySpan<byte> p,int at,int count)
    {var result=new int[count];for(int n=0;n<count;n++)result[n]=unchecked((int)U(p,at+n*4));return result;}
}

// Host-supplied S4SD header fields; magic,3/20,lengths,CRCs and+F0 are derived.
// Native430500@43078A..43085A clears0x124 bytes, then stores these fields.
internal sealed class Sys4NativeSaveHeader947
{
    private const int IdentityAt=8,ExpandedAt=0xf0,TimeAt=0x108,SecondsAt=0x118;
    private readonly byte[] identity;private readonly ushort[] time;
    internal readonly uint FormatTag;            //+4, first DWORD at VM+57E00.
    internal readonly uint PlaySeconds;          //+118, timeGetTime/1000 plus session base.
    internal ReadOnlySpan<byte> GameIdentity=>identity; //+8, CString at VM+A5074.
    internal ReadOnlySpan<ushort> LocalTime=>time;      //+108, Win32 SYSTEMTIME, eight words.
    internal Sys4NativeSaveHeader947(uint formatTag,ReadOnlySpan<byte> gameIdentity,ReadOnlySpan<ushort> localTime,uint playSeconds)
    {
        int end=gameIdentity.IndexOf((byte)0);if(end>=0)gameIdentity=gameIdentity.Slice(0,end);
        const Sys4NativeSaveSection947 S=Sys4NativeSaveSection947.GameHeader;
        //430857 overwrites+F0 after the string copy; a longer identity would be damaged.
        Sys4NativeSavePacket947.Require(gameIdentity.Length>0&&gameIdentity.Length<ExpandedAt-IdentityAt,S,"game identity is empty or reaches the length field");
        Sys4NativeSavePacket947.Require(localTime.Length==8,S,"SYSTEMTIME needs eight words");
        Sys4NativeSavePacket947.Require(localTime[1]>=1&&localTime[1]<=12&&localTime[2]<=6&&localTime[3]>=1&&localTime[3]<=31&&
            localTime[4]<=23&&localTime[5]<=59&&localTime[6]<=59&&localTime[7]<=999,S,"SYSTEMTIME value is out of range");
        FormatTag=formatTag;identity=gameIdentity.ToArray();time=localTime.ToArray();PlaySeconds=playSeconds;
    }
    internal static Sys4NativeSaveHeader947 FromDocument(Sys4NativeSaveContainer710.Document document)
    {
        var h=document.Header.Span;var time=new ushort[8];
        for(int n=0;n<8;n++)time[n]=System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(h.Slice(TimeAt+n*2,2));
        var result=new Sys4NativeSaveHeader947(Sys4NativeSaveContainer710.U(h,4),h.Slice(IdentityAt,ExpandedAt-IdentityAt),time,Sys4NativeSaveContainer710.U(h,SecondsAt));
        var again=new byte[h.Length];result.Write(again,document.Payload.Length+8);
        Sys4NativeSavePacket947.Require(again.AsSpan().SequenceEqual(h),Sys4NativeSaveSection947.GameHeader,"header has unmodelled nonzero bytes");
        return result;
    }
    internal void Write(Span<byte> h,int expandedBytes)
    {
        Sys4NativeSaveEncoder947.W(h,0,0x44533453);Sys4NativeSaveEncoder947.W(h,4,FormatTag);identity.AsSpan().CopyTo(h.Slice(IdentityAt));
        Sys4NativeSaveEncoder947.W(h,ExpandedAt,(uint)expandedBytes);
        for(int n=0;n<8;n++)System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(h.Slice(TimeAt+n*2,2),time[n]);
        Sys4NativeSaveEncoder947.W(h,SecondsAt,PlaySeconds);Sys4NativeSaveEncoder947.W(h,0x11c,3);Sys4NativeSaveEncoder947.W(h,0x120,20);
    }
}
}
