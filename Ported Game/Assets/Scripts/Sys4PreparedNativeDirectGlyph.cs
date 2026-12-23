using System;
namespace Kamidori.Scripting
{
// Uncached45E4E0 query /460250 cache-miss query at direct35598=0. Prepare outside gameplay.
// Resident decorated cache hits must keep their original bitmap; this descriptor does not replace residency.
internal sealed class Sys4PreparedNativeDirectGlyph
{
    private readonly byte[] selectedAndReference;
    private readonly byte[] baseRecord;
    internal Sys4PreparedNativeFont.Glyph Glyph {get;}
    internal bool Calibrated {get;}
    internal bool WritesCurrentReference {get;}
    internal uint Character {get;}
    internal int RequestedSize {get;}
    internal int Aspect {get;}
    internal int Native31478 {get;}
    internal int CatalogIndex {get;}
    internal int CatalogPitch {get;}
    internal uint ReferenceBox {get;}
    internal int NativeCallCount {get;}
    internal int LocalSize {get;}
    //tmAscent of the selected (possibly calibrated) GDI font;45B710 reads it after51B70 selection.
    internal int Ascent {get;}
    private Sys4PreparedNativeDirectGlyph(byte[] raw,byte[] primary,Sys4PreparedNativeFont.Glyph glyph,bool calibrated,bool writesReference,int calls,uint character,int requestedSize,int aspect,int flag,int index,int pitch,uint box,int localSize,int ascent)
    {selectedAndReference=raw;baseRecord=(byte[])primary.Clone();Glyph=glyph;Calibrated=calibrated;WritesCurrentReference=writesReference;NativeCallCount=calls;Character=character;RequestedSize=requestedSize;Aspect=aspect;Native31478=flag;CatalogIndex=index;CatalogPitch=pitch;ReferenceBox=box;LocalSize=localSize;Ascent=ascent;}
    internal bool MatchesBase(byte[] raw,int size,int aspect,int flag)=>LocalSize==RequestedSize&&RequestedSize==size&&Aspect==aspect&&Native31478==flag&&baseRecord.AsSpan().SequenceEqual(raw);
    internal bool MatchesLocal(byte[] raw,int localSize,int size,int aspect,int flag,int index,int pitch,uint box)=>
        LocalSize==localSize&&RequestedSize==size&&Aspect==aspect&&Native31478==flag&&baseRecord.AsSpan().SequenceEqual(raw)&&CatalogIndex==index&&CatalogPitch==pitch&&ReferenceBox==box;
    internal bool MatchesQuery(byte[] raw,int size,int aspect,int flag,int index,int pitch,uint box)=>MatchesBase(raw,size,aspect,flag)&&CatalogIndex==index&&CatalogPitch==pitch&&ReferenceBox==box;
    internal Sys4GdiFontFacts953.Record BaseRecord953=>new Sys4GdiFontFacts953.Record(baseRecord);
    internal byte ReadByte(int offset)=>selectedAndReference[offset];
    internal byte[] CopySelectedRecord(){var raw=new byte[60];Buffer.BlockCopy(selectedAndReference,0,raw,0,60);return raw;}
    internal byte[] CopyCurrentReference(){var raw=new byte[20];Buffer.BlockCopy(selectedAndReference,60,raw,0,20);return raw;}
    internal Sys4PreparedNativeDirectGlyph CloneCaptured935()=>new Sys4PreparedNativeDirectGlyph(
        (byte[])selectedAndReference.Clone(),baseRecord,Glyph.CloneCaptured935(),Calibrated,WritesCurrentReference,NativeCallCount,
        Character,RequestedSize,Aspect,Native31478,CatalogIndex,CatalogPitch,ReferenceBox,LocalSize,Ascent);
    internal Sys4PreparedNativeDirectGlyph CloneCaptured939()=>new Sys4PreparedNativeDirectGlyph(
        (byte[])selectedAndReference.Clone(),baseRecord,Glyph.CloneCaptured939(),Calibrated,WritesCurrentReference,NativeCallCount,
        Character,RequestedSize,Aspect,Native31478,CatalogIndex,CatalogPitch,ReferenceBox,LocalSize,Ascent);
    internal static Sys4PreparedNativeDirectGlyph Prepare(byte[] primary,int requestedSize,int aspect,int weight,
        int catalogIndex,int catalogPitch,uint referenceBox,int native31478,uint character,int format,byte[] currentReference)
        =>Prepare(primary,requestedSize,requestedSize,aspect,weight,catalogIndex,catalogPitch,referenceBox,native31478,character,format,currentReference);
    //51B70 local size: requested313D4 when35598=0, -35590 (scaled height) when35598=1.
    internal static Sys4PreparedNativeDirectGlyph Prepare(byte[] primary,int localSize,int requestedSize,int aspect,int weight,
        int catalogIndex,int catalogPitch,uint referenceBox,int native31478,uint character,int format,byte[] currentReference)
    {
        if(primary==null||primary.Length!=60||currentReference==null||currentReference.Length!=20)
            throw new ArgumentException("Explicit selected primary and current31424 records required.");
        if((format!=1&&format!=5&&format!=6)||(uint)aspect>2||requestedSize<1||requestedSize>4096||character<=0x20||character==0x7f||character==0x8140||character>65535)
            throw new NotSupportedException("Native direct glyph descriptor requires bounded successful nonblank query.");
        var selected=(byte[])primary.Clone();var reference=(byte[])currentReference.Clone();var calls=0;var writesReference=false;
        var calibrated=native31478==0&&aspect!=0&&character<256;
        if(calibrated)
        {
            //51B70 explicit local size, no optional output GM.
            var prepared=Sys4PreparedNativeFontAspect.Prepare(selected,localSize,requestedSize,aspect,character,
                weight,catalogIndex,catalogPitch,referenceBox,false,new byte[20],reference);
            selected=prepared.CopyRecord();calls+=prepared.NativeCallCount;
            writesReference=aspect==2&&prepared.ReadByte(328)==3;
            for(var b=0;b<20;b++)reference[b]=prepared.ReadByte(308+b);
        }
        Sys4PreparedNativeFont.Glyph glyph;int ascent;var facts=Sys4GdiFontFacts953.Current;
        if(facts!=null&&Array.IndexOf(selected,(byte)0,28,32)>=0)
        {
            var known=facts.Get(selected);calls+=Sys4PreparedNativeFont.FactOpenCalls953;
            glyph=Sys4PreparedNativeFont.FactGlyph953(facts,known,character,format,ref calls);ascent=BitConverter.ToInt32(known.Metrics,4);
        }
        else
        {
            var font=Sys4PreparedNativeFont.Prepare(selected,new[]{character},new[]{format});calls+=font.NativeCallCount;
            glyph=font.GetGlyph(character,format);ascent=font.Ascent;
        }
        var output=new byte[80];Buffer.BlockCopy(selected,0,output,0,60);Buffer.BlockCopy(reference,0,output,60,20);
        return new Sys4PreparedNativeDirectGlyph(output,primary,glyph,calibrated,writesReference,calls,character,requestedSize,aspect,native31478,catalogIndex,catalogPitch,referenceBox,localSize,ascent);
    }
}
}
