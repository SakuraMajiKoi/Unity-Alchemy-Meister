#nullable enable
using System;
using System.IO;

namespace Kamidori.Scripting
{
// Numeric structural model only. Strings, thumbnails and raw graphics remain
// opaque. Native40D1E0 type3 +40FAA0/40F0C0; no VM/session adoption.
internal sealed class Sys4NativeSaveSlot710
{
    internal sealed class Frame
    {
        internal readonly int Parent,BlockIndex,CodeIndex;
        internal readonly uint ScriptId;
        internal readonly int[] ReturnIndices;
        internal Frame(int parent,uint script,int[] returns,int resume,int call)
        {Parent=parent;ScriptId=script;ReturnIndices=returns;BlockIndex=resume;CodeIndex=call;}
    }
    internal readonly Sys4NativeSaveContainer710.Document Container;
    internal readonly Sys4NativeSaveResources764 Resources764;
    internal readonly Frame[] Frames;
    internal readonly int Cutoff,CutoffParent,StringWords,RecordCount,RecordHeaderOffset;
    //40D1E0 type3: A5038 ->8E118, scratch8E110 copied to payload.
    //40FAA0 restores payload+8 via8E118 ->A5038 before load callback.
    internal readonly int MusicTrack724;
    //40FAA0@410D82..410D93 copies ten DWORDs from8E11C to144D8.
    //The saved payload begins at8E110, so these identities start at byte12.
    private readonly int[] savedSeIdentities728;
    private const int SavedSeIdentityCount728=10; //410D8E MOV ECX,0xA.
    internal ReadOnlySpan<int> SavedSeIdentities728=>savedSeIdentities728;
    internal readonly int[] BankCounts,BankOffsets;
    internal ReadOnlyMemory<byte> OpaqueStrings=>Container.Payload.Slice(BankOffsets[2],checked(StringWords*4));
    private Sys4NativeSaveSlot710(Sys4NativeSaveContainer710.Document container,Frame[] frames,int cutoff,int[] counts,int[] offsets,int strings,int records,int recordAt)
    {Container=container;Resources764=new Sys4NativeSaveResources764(container.Payload.Span);Frames=frames;Cutoff=cutoff;CutoffParent=I(container.Payload.Span,4);MusicTrack724=I(container.Payload.Span,8);BankCounts=counts;BankOffsets=offsets;StringWords=strings;RecordCount=records;RecordHeaderOffset=recordAt;
     savedSeIdentities728=new int[SavedSeIdentityCount728];
     for(int channel=0;channel<savedSeIdentities728.Length;channel++)savedSeIdentities728[channel]=I(container.Payload.Span,12+channel*4);}
    private static int N(ReadOnlySpan<byte> p,int at)
    {
        if(at<0||p.Length-at<4)throw new InvalidDataException("Native slot word exceeds payload.");
        uint v=Sys4NativeSaveContainer710.U(p,at);
        if(v>int.MaxValue)throw new InvalidDataException("Native slot extent is negative or too large.");
        return (int)v;
    }
    private static int I(ReadOnlySpan<byte> p,int at)=>unchecked((int)Sys4NativeSaveContainer710.U(p,at));
    private static int Advance(ReadOnlySpan<byte> p,long at)
    {if(at<0||at>p.Length)throw new InvalidDataException("Native slot block exceeds payload.");return (int)at;}
    internal static Sys4NativeSaveSlot710 Read(Sys4NativeSaveContainer710.Document container)
    {
        var p=container.Payload.Span;
        int cutoff=N(p,0);
        int countAt=Advance(p,0x5718L+(long)cutoff*0x414);
        if(p.Length-countAt<24)throw new InvalidDataException("Native slot bank counts are truncated.");
        var counts=new int[6];var offsets=new int[6];
        for(int n=0;n<6;n++)counts[n]=N(p,countAt+n*4);
        int at=countAt+24;offsets[0]=at;at=Advance(p,at+(long)counts[0]*4);
        offsets[1]=at;at=Advance(p,at+(long)counts[1]*4);
        int stringWords=N(p,at);at+=4;offsets[2]=at;at=Advance(p,at+(long)stringWords*4);
        // Check terminator count without decoding/exposing protected text.
        int terminators=0;
        foreach(byte value in p.Slice(offsets[2],checked(stringWords*4)))if(value==0)terminators++;
        if(terminators<counts[2])throw new InvalidDataException("Native slot string bank lacks terminators.");
        for(int n=3;n<6;n++){offsets[n]=at;at=Advance(p,at+(long)counts[n]*4);}
        int recordAt=at,width=N(p,at),records=N(p,checked(at+4));
        if(width!=0x2e4)throw new InvalidDataException("Unreviewed native graphics record layout.");
        long words=(long)cutoff*0x105+0x53ea+stringWords+0x2f1+(long)records*0x2e8;
        foreach(int count in counts)words+=count;
        if(words*4-8!=p.Length)throw new InvalidDataException("Native slot writer extent differs from payload.");
        // The writer copies185 DWORDs but advances by0x2E5 DWORDs per object.
        // Preserve that padding/allocation; do not apply a tight-record guess.
        Advance(p,recordAt+8L+(long)records*0x2e5*4+8+0x2e4);
        var frames=new Frame[cutoff+1];
        for(int n=0;n<frames.Length;n++)
        {
            int f=0x5304+n*0x414,depth=N(p,f+8);
            if(depth>256)throw new InvalidDataException("Native slot return depth exceeds256.");
            var returns=new int[depth];for(int k=0;k<depth;k++)returns[k]=I(p,f+12+k*4);
            frames[n]=new Frame(I(p,f),Sys4NativeSaveContainer710.U(p,f+4),returns,I(p,f+0x40c),I(p,f+0x410));
        }
        if(frames[cutoff].CodeIndex!=-1)throw new InvalidDataException("Native cutoff frame has a child target.");
        return new Sys4NativeSaveSlot710(container,frames,cutoff,counts,offsets,stringWords,records,recordAt);
    }
    internal int Integer(uint index)
    {
        if(index>=(uint)BankCounts[0])throw new InvalidDataException("Integer was not persisted in this native slot.");
        return I(Container.Payload.Span,checked(BankOffsets[0]+(int)index*4));
    }
    // 974: the saved words of bank 0 in one piece, as Integer(0..n-1) gives them.
    internal ReadOnlySpan<byte> IntegerWords974()=>Container.Payload.Span.Slice(BankOffsets[0],checked(BankCounts[0]*4));
    internal void RequireCompleteCandidate()
    {
        throw new InvalidOperationException("Native slot owner adoption, unsaved runtime knownness, shared/read-text state and graphics/audio/clock reconstruction are not yet verified; active session preserved.");
    }
}
}
