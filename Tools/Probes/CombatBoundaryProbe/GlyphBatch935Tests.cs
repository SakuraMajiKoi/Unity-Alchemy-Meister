using System.Reflection;
using System.Text.Json;
using Kamidori.Scripting;
internal static class GlyphBatch935Tests
{
    private sealed class Value
    {
        internal readonly byte[] Bytes;
        internal Value(byte value){Bytes=new[]{value};}
        internal Value Copy()=>new(Bytes[0]);
    }
    internal static void Run(string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Glyph935: "+why);}
        bool Refused<T>(Action act) where T:Exception{try{act();return false;}catch(T){return true;}}
        var raw=Enumerable.Range(0,60).Select(x=>(byte)x).ToArray();var reference=Enumerable.Range(0,20).Select(x=>(byte)(x+80)).ToArray();
        Sys4GlyphQueryKey935 Key(int local=24,int requested=24,int aspect=1,int weight=0,int index=1,int pitch=0,uint box=2,int flag=0,uint ch='A',int format=5,byte[]? r=null,byte[]? c=null)=>new(r??raw,local,requested,aspect,weight,index,pitch,box,flag,ch,format,c??reference);
        var original=Key();var stable=Key();Check(original.Equals(stable)&&original.GetHashCode()==stable.GetHashCode(),"equal complete input snapshots");
        var changedRaw=(byte[])raw.Clone();changedRaw[59]^=1;var changedRef=(byte[])reference.Clone();changedRef[19]^=1;
        foreach(var variant in new[]{Key(local:25),Key(requested:25),Key(aspect:2),Key(weight:700),Key(index:2),Key(pitch:1),Key(box:3),Key(flag:1),Key(ch:'B'),Key(format:6),Key(r:changedRaw),Key(c:changedRef)})
            Check(!original.Equals(variant),"each native input field distinguishes queries");
        Sys4GlyphQueryKey935 otherThread=default;var thread=new Thread(()=>otherThread=Key());thread.Start();Check(thread.Join(5000)&&!original.Equals(otherThread),"different producer thread cannot reuse query");
        raw[0]^=1;reference[0]^=1;Check(original.Equals(stable)&&!original.Equals(Key()),"key owns immutable byte snapshots");raw[0]^=1;reference[0]^=1;
        var cache=new Sys4PreparedGlyphBatch935<Value>(v=>v.Copy(),v=>v.Bytes[0]!=0);int queries=0;
        var first=cache.Resolve(original,()=>{queries++;return new Value(7);});first.Bytes[0]=9;
        var second=cache.Resolve(original,()=>throw new Exception("Unexpected second native query"));second.Bytes[0]=11;
        var third=cache.Resolve(original,()=>throw new Exception("Unexpected third native query"));
        Check(queries==1&&cache.Queries==1&&cache.Hits==2&&third.Bytes[0]==7,"private template survives mutations of every returned clone");
        Check(!ReferenceEquals(first,second)&&!ReferenceEquals(second,third)&&!ReferenceEquals(second.Bytes,third.Bytes),"every packet retains independent storage");
        var refused=new Sys4PreparedGlyphBatch935<Value>(v=>v.Copy(),v=>v.Bytes[0]!=0);
        refused.Resolve(original,()=>new Value(0));refused.Resolve(original,()=>new Value(0));Check(refused.Queries==2&&refused.Hits==0,"domain-refused results are not memoized");
        Check(Refused<InvalidOperationException>(()=>refused.Resolve(stable,()=>throw new InvalidOperationException("synthetic failure"))),"query failure propagates");
        refused.Resolve(stable,()=>new Value(3));Check(refused.Queries==4&&refused.Hits==0,"failed query did not publish a template");
        Check(Refused<ArgumentException>(()=>cache.Resolve(default,()=>new Value(1))),"unknown default key refused");
        var nextBatch=new Sys4PreparedGlyphBatch935<Value>(v=>v.Copy(),v=>true);nextBatch.Resolve(original,()=>new Value(13));Check(nextBatch.Queries==1&&nextBatch.Hits==0,"no cross-batch reuse");
        Check(Refused<ArgumentException>(()=>Key(r:new byte[59]))&&Refused<ArgumentException>(()=>Key(c:new byte[19])),"record lengths remain explicit");
        // Synthetic captured bytes exercise the complete clone, independent of
        // native GDI/font installation. No scene/image asset or native metric is guessed.
        var bitmap=Enumerable.Range(0,8).Select(x=>(byte)(x*35)).ToArray();var metrics=Enumerable.Range(0,20).Select(x=>(byte)(x+1)).ToArray();
        var glyph=new Sys4PreparedNativeFont.Glyph(5,metrics,bitmap,7,8);
        var ctor=typeof(Sys4PreparedNativeDirectGlyph).GetConstructors(BindingFlags.Instance|BindingFlags.NonPublic).Single();
        var packet=(Sys4PreparedNativeDirectGlyph)ctor.Invoke(new object[]{Enumerable.Range(0,80).Select(x=>(byte)x).ToArray(),raw,glyph,true,false,99,(uint)'A',24,1,0,1,0,2u,24,18});
        var clone=packet.CloneCaptured935();
        Check(Enumerable.Range(0,80).All(i=>packet.ReadByte(i)==clone.ReadByte(i))&&clone.MatchesLocal(raw,24,24,1,0,1,0,2),"all raw selected/reference/base records copied");
        Check(clone.Character==packet.Character&&clone.RequestedSize==packet.RequestedSize&&clone.Aspect==packet.Aspect&&clone.Native31478==packet.Native31478&&clone.CatalogIndex==packet.CatalogIndex&&clone.CatalogPitch==packet.CatalogPitch&&clone.ReferenceBox==packet.ReferenceBox&&clone.LocalSize==packet.LocalSize&&clone.Ascent==packet.Ascent&&clone.Calibrated==packet.Calibrated&&clone.WritesCurrentReference==packet.WritesCurrentReference&&clone.NativeCallCount==packet.NativeCallCount,"all descriptor scalar/provenance fields copied");
        Check(clone.Glyph.CopyMetrics().SequenceEqual(glyph.CopyMetrics())&&clone.Glyph.CopyBitmap().SequenceEqual(glyph.CopyBitmap())&&clone.Glyph.CopyArithmeticShiftBitmap939().SequenceEqual(glyph.CopyArithmeticShiftBitmap939()),"glyph metrics/bitmap/arithmetic cache copied exactly");
        var copiedBitmap=clone.Glyph.CopyBitmap();var copiedShifted=clone.Glyph.CopyArithmeticShiftBitmap939();copiedBitmap[0]^=1;copiedShifted[0]^=1;
        Check(!clone.Glyph.SharesBitmapStorage939(glyph)&&copiedBitmap[0]!=glyph.CopyBitmap()[0]&&copiedShifted[0]!=glyph.CopyArithmeticShiftBitmap939()[0],"full935 clone retains independent bitmap storage and returned copies");
        var extent=new Sys4PreparedNativeFont.Glyph(0,new byte[20],Array.Empty<byte>(),7,8);Check(extent.CloneCaptured935().TextExtent==extent.TextExtent,"metrics-only extent fields retained by clone");
        File.WriteAllText(Path.Combine(output,"glyph-batch935.json"),JsonSerializer.Serialize(new{status="PASS_FULL_QUERY_KEYS_CLONES_FAILURES_BATCH_SCOPE",checks,scope="Synthetic input identity/independent clone/failure/scoped cache proof. No actual native bitmap/font/runtime/speed/pixel or persistence acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS935 glyph query completeness/isolation/refusals/clones:{checks} checks");
    }
}
