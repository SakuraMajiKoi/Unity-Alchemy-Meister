using System;
namespace Kamidori.Scripting
{
// Uncached45E4E0 query /460250 cache-miss query at direct35598=0. Prepare outside gameplay.
// Resident decorated cache hits must keep their original bitmap; this descriptor does not replace residency.
internal sealed class Sys4PreparedNativeDirectGlyph
{
    // 964: native 460250 calibrates (0046072E) and calls GetGlyphOutlineA (00460762) only after its ring lookup (004605EB)
    // missed, so for a character that is drawn. A prepared descriptor holds the complete inputs of that query (request);
    // the answer members below are asked on first use, with the same code, inputs and errors as Prepare, and then kept.
    // A failed query is not kept: the next use asks and reports again.
    private byte[] selectedAndReference; // null until answered
    private readonly byte[] baseRecord;
    private Request964 request;private Sys4PreparedNativeFont.Glyph glyph;private bool writesReference;private int calls,ascent;
    private sealed class Request964{internal byte[] Primary,Reference;internal int Weight,Format;}
    internal static bool DiagnosticEager964; // test oracle: ask at preparation as before
    internal static long Answers964{get;private set;}
    internal static long AnswerTicks964{get;private set;}
    internal bool Answered964=>selectedAndReference!=null;
    internal int Format964=>selectedAndReference!=null?glyph.Format:request.Format;
    // Preparation refuses only what is already known; every draw checks the answer before it changes anything.
    internal bool KnownWithoutBitmap964=>selectedAndReference!=null&&!glyph.HasBitmap;
    internal Sys4PreparedNativeFont.Glyph Glyph {get{Answer964();return glyph;}}
    internal bool Calibrated {get;private set;}
    //51910 tall branch, aspect2 only; every other descriptor knows this without the answer.
    internal bool WritesCurrentReference {get{if(selectedAndReference==null&&!(Calibrated&&Aspect==2))return false;Answer964();return writesReference;}}
    internal uint Character {get;private set;}
    internal int RequestedSize {get;}
    internal int Aspect {get;}
    internal int Native31478 {get;}
    internal int CatalogIndex {get;}
    internal int CatalogPitch {get;}
    internal uint ReferenceBox {get;}
    internal int NativeCallCount {get{Answer964();return calls;}}
    internal int LocalSize {get;}
    //tmAscent of the selected (possibly calibrated) GDI font;45B710 reads it after51B70 selection.
    internal int Ascent {get{Answer964();return ascent;}}
    private Sys4PreparedNativeDirectGlyph(byte[] raw,byte[] primary,Sys4PreparedNativeFont.Glyph glyph,bool calibrated,bool writesReference,int calls,uint character,int requestedSize,int aspect,int flag,int index,int pitch,uint box,int localSize,int ascent)
    {selectedAndReference=raw;baseRecord=(byte[])primary.Clone();this.glyph=glyph;Calibrated=calibrated;this.writesReference=writesReference;this.calls=calls;Character=character;RequestedSize=requestedSize;Aspect=aspect;Native31478=flag;CatalogIndex=index;CatalogPitch=pitch;ReferenceBox=box;LocalSize=localSize;this.ascent=ascent;}
    internal bool MatchesBase(byte[] raw,int size,int aspect,int flag)=>LocalSize==RequestedSize&&RequestedSize==size&&Aspect==aspect&&Native31478==flag&&baseRecord.AsSpan().SequenceEqual(raw);
    internal bool MatchesLocal(byte[] raw,int localSize,int size,int aspect,int flag,int index,int pitch,uint box)=>
        LocalSize==localSize&&RequestedSize==size&&Aspect==aspect&&Native31478==flag&&baseRecord.AsSpan().SequenceEqual(raw)&&CatalogIndex==index&&CatalogPitch==pitch&&ReferenceBox==box;
    internal bool MatchesQuery(byte[] raw,int size,int aspect,int flag,int index,int pitch,uint box)=>MatchesBase(raw,size,aspect,flag)&&CatalogIndex==index&&CatalogPitch==pitch&&ReferenceBox==box;
    internal Sys4GdiFontFacts953.Record BaseRecord953=>new Sys4GdiFontFacts953.Record(baseRecord);
    internal byte ReadByte(int offset){Answer964();return selectedAndReference[offset];}
    internal byte[] CopySelectedRecord(){Answer964();var raw=new byte[60];Buffer.BlockCopy(selectedAndReference,0,raw,0,60);return raw;}
    internal byte[] CopyCurrentReference(){Answer964();var raw=new byte[20];Buffer.BlockCopy(selectedAndReference,60,raw,0,20);return raw;}
    internal Sys4PreparedNativeDirectGlyph CloneCaptured935()=>selectedAndReference==null?With964(Character):new Sys4PreparedNativeDirectGlyph(
        (byte[])selectedAndReference.Clone(),baseRecord,Glyph.CloneCaptured935(),Calibrated,WritesCurrentReference,NativeCallCount,
        Character,RequestedSize,Aspect,Native31478,CatalogIndex,CatalogPitch,ReferenceBox,LocalSize,Ascent);
    internal Sys4PreparedNativeDirectGlyph CloneCaptured939()=>selectedAndReference==null?With964(Character):new Sys4PreparedNativeDirectGlyph(
        (byte[])selectedAndReference.Clone(),baseRecord,Glyph.CloneCaptured939(),Calibrated,WritesCurrentReference,NativeCallCount,
        Character,RequestedSize,Aspect,Native31478,CatalogIndex,CatalogPitch,ReferenceBox,LocalSize,Ascent);
    internal static Sys4PreparedNativeDirectGlyph Prepare(byte[] primary,int requestedSize,int aspect,int weight,
        int catalogIndex,int catalogPitch,uint referenceBox,int native31478,uint character,int format,byte[] currentReference)
        =>Prepare(primary,requestedSize,requestedSize,aspect,weight,catalogIndex,catalogPitch,referenceBox,native31478,character,format,currentReference);
    //51B70 local size: requested313D4 when35598=0, -35590 (scaled height) when35598=1.
    internal static Sys4PreparedNativeDirectGlyph Prepare(byte[] primary,int localSize,int requestedSize,int aspect,int weight,
        int catalogIndex,int catalogPitch,uint referenceBox,int native31478,uint character,int format,byte[] currentReference)
    {
        var made=OnDemand964(primary,localSize,requestedSize,aspect,weight,catalogIndex,catalogPitch,referenceBox,native31478,character,format,currentReference);
        made.Answer964();return made;
    }
    // The descriptor without its answer. Input checks are those of Prepare.
    internal static Sys4PreparedNativeDirectGlyph OnDemand964(byte[] primary,int localSize,int requestedSize,int aspect,int weight,
        int catalogIndex,int catalogPitch,uint referenceBox,int native31478,uint character,int format,byte[] currentReference)
    {
        if(primary==null||primary.Length!=60||currentReference==null||currentReference.Length!=20)
            throw new ArgumentException("Explicit selected primary and current31424 records required.");
        if((format!=1&&format!=5&&format!=6)||(uint)aspect>2||requestedSize<1||requestedSize>4096||!Queried964(character))
            throw new NotSupportedException(Bounded964);
        var made=new Sys4PreparedNativeDirectGlyph(null,primary,null,Calibrates964(native31478,aspect,character),false,0,character,requestedSize,aspect,native31478,catalogIndex,catalogPitch,referenceBox,localSize,0);
        made.request=new Request964{Primary=made.baseRecord,Reference=(byte[])currentReference.Clone(),Weight=weight,Format=format};
        if(DiagnosticEager964)made.Answer964();return made;
    }
    private const string Bounded964="Native direct glyph descriptor requires bounded successful nonblank query.";
    private static bool Queried964(uint character)=>character>0x20&&character!=0x7f&&character!=0x8140&&character<=65535;
    private static bool Calibrates964(int native31478,int aspect,uint character)=>native31478==0&&aspect!=0&&character<256;
    // The same query for another character. The inputs are immutable and shared; the answer is not.
    internal Sys4PreparedNativeDirectGlyph With964(uint character)
    {
        if(request==null)throw new InvalidOperationException("Prepared glyph request required.");
        if(!Queried964(character))throw new NotSupportedException(Bounded964);
        var made=(Sys4PreparedNativeDirectGlyph)MemberwiseClone();made.selectedAndReference=null;made.glyph=null;made.writesReference=false;made.calls=made.ascent=0;
        made.Character=character;made.Calibrated=Calibrates964(Native31478,Aspect,character);
        if(DiagnosticEager964)made.Answer964();return made;
    }
    internal void Answer964()
    {
        if(selectedAndReference!=null)return;
        var started=System.Diagnostics.Stopwatch.GetTimestamp();
        int aspect=Aspect,format=request.Format;var character=Character;
        var selected=(byte[])request.Primary.Clone();var reference=(byte[])request.Reference.Clone();var calls=0;var writesReference=false;
        if(Calibrated)
        {
            //51B70 explicit local size, no optional output GM.
            var prepared=Sys4PreparedNativeFontAspect.Prepare(selected,LocalSize,RequestedSize,aspect,character,
                request.Weight,CatalogIndex,CatalogPitch,ReferenceBox,false,new byte[20],reference);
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
        this.glyph=glyph;this.writesReference=writesReference;this.calls=calls;this.ascent=ascent;selectedAndReference=output;
        Answers964++;AnswerTicks964+=System.Diagnostics.Stopwatch.GetTimestamp()-started;
    }
}
}
