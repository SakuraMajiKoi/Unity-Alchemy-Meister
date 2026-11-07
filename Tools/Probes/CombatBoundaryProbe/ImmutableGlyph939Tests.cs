using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Kamidori.Scripting;

internal static class ImmutableGlyph939Tests
{
    internal static void Run(string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException(why);}
        byte[] Metrics(int width,int height){var b=new byte[20];BitConverter.GetBytes(width).CopyTo(b,0);BitConverter.GetBytes(height).CopyTo(b,4);return b;}
        var metrics=Metrics(2,1);var pixels=new byte[]{0,64,255,128};var expected=(byte[])pixels.Clone();
        var glyph=new Sys4PreparedNativeFont.Glyph(6,metrics,pixels);pixels[0]=19;metrics[0]=9;
        Check(glyph.CopyBitmap().SequenceEqual(expected)&&glyph.Width==2,"constructor captures caller bitmap and metric arrays");
        var full=glyph.CloneCaptured935();var shared=glyph.CloneCaptured939();
        Check(!glyph.SharesBitmapStorage939(full)&&glyph.SharesBitmapStorage939(shared),"full935 copy preserved;939 shares only private immutable storage");
        Check(full.CopyBitmap().SequenceEqual(shared.CopyBitmap())&&full.CopyMetrics().SequenceEqual(shared.CopyMetrics()),"old and new clone output bytes equal");
        Check(shared.CopyArithmeticShiftBitmap939().SequenceEqual(expected.Select(b=>unchecked((byte)((sbyte)b>>2)))),"signed arithmetic shift includes padding bytes");
        var copy=shared.CopyBitmap();var shifted=shared.CopyArithmeticShiftBitmap939();var copiedMetrics=shared.CopyMetrics();
        copy[1]=1;shifted[1]=1;copiedMetrics[0]=1;
        Check(shared.CopyBitmap().SequenceEqual(expected)&&glyph.CopyBitmap().SequenceEqual(expected),"mutable returned copies cannot change either glyph");
        Check(shared.CopyArithmeticShiftBitmap939()[1]==16&&glyph.CopyArithmeticShiftBitmap939()[1]==16&&shared.Width==2,"shifted/metric copies remain independent");
        Check(typeof(Sys4PreparedNativeFont.Glyph).GetFields(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).Where(f=>f.FieldType==typeof(byte[])).All(f=>f.IsPrivate),"no bitmap or metrics array field exposed to consumers");
        var extent=new Sys4PreparedNativeFont.Glyph(0,new byte[20],Array.Empty<byte>(),7,8);
        Check(extent.CloneCaptured939().TextExtent==extent.TextExtent&&!extent.CloneCaptured939().HasBitmap,"metrics-only extent and empty bitmap retained");
        var ctor=typeof(Sys4PreparedNativeDirectGlyph).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single();
        var raw=new byte[60];var descriptor=(Sys4PreparedNativeDirectGlyph)ctor.Invoke(new object[]{new byte[80],raw,glyph,true,false,99,(uint)'A',24,1,0,1,0,2u,24,18});
        var a=descriptor.CloneCaptured939();var b=descriptor.CloneCaptured939();
        Check(!ReferenceEquals(a,b)&&!ReferenceEquals(a.Glyph,b.Glyph)&&a.Glyph.SharesBitmapStorage939(b.Glyph),"per-packet descriptors/metric owners remain separate");
        foreach(var name in new[]{"selectedAndReference","baseRecord"})
        {
            var field=typeof(Sys4PreparedNativeDirectGlyph).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!;
            var one=(byte[])field.GetValue(a)!;var two=(byte[])field.GetValue(b)!;one[0]=31;
            Check(!ReferenceEquals(one,two)&&two[0]==0,"mutable descriptor record remains independently owned");
        }
        Check(a.NativeCallCount==b.NativeCallCount&&a.Ascent==b.Ascent&&a.Character==b.Character&&a.Calibrated==b.Calibrated,"query provenance retained");
        var large=new Sys4PreparedNativeFont.Glyph(6,Metrics(64,64),Enumerable.Range(0,4096).Select(n=>(byte)(n%65)).ToArray());
        var clock=Stopwatch.StartNew();long allocated=GC.GetAllocatedBytesForCurrentThread();
        for(int n=0;n<10000;n++)GC.KeepAlive(large.CloneCaptured935());
        var fullMs=clock.Elapsed.TotalMilliseconds;var fullBytes=GC.GetAllocatedBytesForCurrentThread()-allocated;
        clock.Restart();allocated=GC.GetAllocatedBytesForCurrentThread();
        for(int n=0;n<10000;n++)GC.KeepAlive(large.CloneCaptured939());
        var sharedMs=clock.Elapsed.TotalMilliseconds;var sharedBytes=GC.GetAllocatedBytesForCurrentThread()-allocated;
        Check(sharedBytes<fullBytes,"bounded clone allocation drops without observable array alias");
        File.WriteAllText(Path.Combine(output,"immutable-glyph939.json"),JsonSerializer.Serialize(new{status="PASS_PRIVATE_IMMUTABLE_GLYPH_STORAGE939",checks,fullMs,fullBytes,sharedMs,sharedBytes,
            scope="Synthetic arrays only;old full-copy API remains deep,939private bitmap sharing retains packet/metric ownership, input/copy mutation cannot change glyphs. Renderer/native writer const-input audit and actual Unity verification remain separate;no native/persistence/2s/33ms acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS939 private immutable bitmap ownership/full-copy compatibility: {checks} checks");
    }
}
