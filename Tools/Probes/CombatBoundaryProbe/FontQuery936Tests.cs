using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;
using Kamidori.Scripting;

internal static class FontQuery936Tests
{
    private static int checks;
    private static void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException(why);}
    private static byte[] Profile(int height,int weight=400)
    {
        // Explicit synthetic LOGFONTA fixtures, not native defaults or game text.
        var b=new byte[60];BitConverter.GetBytes(-height).CopyTo(b,0);BitConverter.GetBytes(weight).CopyTo(b,16);b[23]=1;
        System.Text.Encoding.ASCII.GetBytes("Arial").CopyTo(b,28);return b;
    }
    private static void Same(Sys4PreparedNativeFont a,Sys4PreparedNativeFont b,uint[] chars,int[] formats)
    {
        Check(a.CopySelectedLogFont().SequenceEqual(b.CopySelectedLogFont()),"selected LOGFONTA bytes");
        Check(a.CopyTextMetrics().SequenceEqual(b.CopyTextMetrics()),"all text metrics bytes");
        Check(a.Ascent==b.Ascent&&a.GlyphCount==b.GlyphCount,"ascent and duplicate-query count");
        foreach(var c in chars.Distinct())foreach(var f in formats.Distinct())
        {
            var x=a.GetGlyph(c,f);var y=b.GetGlyph(c,f);
            Check(x.CopyMetrics().SequenceEqual(y.CopyMetrics()),"all glyph geometry bytes");
            Check(x.CopyBitmap().SequenceEqual(y.CopyBitmap()),"exact bitmap including padding");
            Check(x.CopyArithmeticShiftBitmap939().SequenceEqual(y.CopyArithmeticShiftBitmap939()),"exact independent arithmetic bitmap");
            if(f==0)Check(x.TextExtent==y.TextExtent,"ANSI extent");
        }
    }
    private static string Error(Action work)
    {
        try{work();return "NONE";}catch(Exception e){return e.GetType().FullName+":"+e.Message;}
    }
    internal static void Run(string output)
    {
        var chars=new uint[]{0x20,0x41,0x57,0x69,0x8140,0x82a0};var formats=new[]{0,1,5,6};
        var profiles=new[]{Profile(20),Profile(20),Profile(20),Profile(24),Profile(24),Profile(20)};
        var reference=profiles.Select(p=>Sys4PreparedNativeFont.Prepare(p,chars,formats)).ToArray();
        var callerDpi=GetThreadDpiAwarenessContext();Check(callerDpi!=IntPtr.Zero,"caller DPI available");
        var owned=Process.GetCurrentProcess();var handlesBefore=GetGuiResources(owned.Handle,0);
        var batch=new Sys4PreparedNativeFont.QueryBatch936();
        for(int i=0;i<profiles.Length;i++)
        {
            Same(reference[i],batch.Prepare(profiles[i],chars,formats),chars,formats);
            Check(AreDpiAwarenessContextsEqual(callerDpi,GetThreadDpiAwarenessContext()),"caller DPI restored after each query");
        }
        Check(batch.Opened936==3&&batch.Reused936==3&&batch.Retired936==2,"one current font, no out-of-order grouping");
        batch.Dispose();var calls=batch.NativeCallCount936;batch.Dispose();
        Check(batch.Retired936==3&&!batch.HasOpenEntry936&&batch.NativeCallCount936==calls,"all selected handles retired; idempotent dispose");
        Check(calls<reference.Sum(x=>x.NativeCallCount),"fewer actual native setup calls");
        Check(GetGuiResources(owned.Handle,0)==handlesBefore,"owned process GDI handle count restored");
        Check(Error(()=>batch.Prepare(Profile(20),chars,formats)).StartsWith(typeof(ObjectDisposedException).FullName!),"closed batch refused");
        var duplicateChars=new uint[]{0x41,0x41,0x57};var duplicateFormats=new[]{6,6,0};
        using(var b=new Sys4PreparedNativeFont.QueryBatch936())Same(Sys4PreparedNativeFont.Prepare(Profile(20),duplicateChars,duplicateFormats),b.Prepare(Profile(20),duplicateChars,duplicateFormats),duplicateChars,duplicateFormats);
        using(var b=new Sys4PreparedNativeFont.QueryBatch936())
        {
            var one=b.Prepare(Profile(20),new uint[]{0x41},new[]{6});var two=b.Prepare(Profile(20),new uint[]{0x41},new[]{6});
            var a=one.GetGlyph(0x41,6);var c=two.GetGlyph(0x41,6);var prior=c.CopyBitmap()[0];var copy=a.CopyBitmap();copy[0]^=1;
            Check(c.CopyBitmap()[0]==prior&&a.CopyBitmap()[0]==prior&&!a.SharesBitmapStorage939(c),"native query results retain independent bitmap storage and external copies");
            var refused=Task.Run(()=>Error(()=>b.Prepare(Profile(20),chars,formats))).GetAwaiter().GetResult();
            Check(refused.Contains("preparation thread"),"cross-thread query refused before GDI");
            Check(Task.Run(()=>Error(()=>b.Dispose())).GetAwaiter().GetResult().Contains("preparation thread"),"cross-thread retirement refused");
        }
        var invalid=new (byte[] P,uint[] C,int[] F)[]{(new byte[59],chars,formats),(Profile(20),Array.Empty<uint>(),formats),(Profile(20),new uint[]{0},formats),(Profile(20),new uint[]{65536},formats),(Profile(20),chars,new[]{7}),(Profile(20),new uint[]{31},new[]{0}),(null!,chars,formats),(Profile(20),null!,formats),(Profile(20),chars,null!)};
        foreach(var request in invalid)
        {
            using var b=new Sys4PreparedNativeFont.QueryBatch936();var old=Error(()=>Sys4PreparedNativeFont.Prepare(request.P,request.C,request.F));
            Check(old!="NONE"&&old==Error(()=>b.Prepare(request.P,request.C,request.F)),"same validation type/message/order");
            Check(b.NativeCallCount936==0&&!b.HasOpenEntry936,"invalid request never touches GDI");
        }
        int faults=0;
        using(var b=new Sys4PreparedNativeFont.QueryBatch936(()=>{if(faults++==0)throw new ApplicationException("synthetic936");}))
        {
            Check(Error(()=>b.Prepare(Profile(20),chars,formats)).Contains("synthetic936"),"original injected error retained");
            Check(!b.HasOpenEntry936&&b.Opened936==b.Retired936,"exception retires native font/DC immediately");
            Check(AreDpiAwarenessContextsEqual(callerDpi,GetThreadDpiAwarenessContext()),"exception restores caller DPI");
            Same(reference[0],b.Prepare(Profile(20),chars,formats),chars,formats);
        }
        var mutableProfile=Profile(20);var mutableChars=new uint[]{0x41};var mutableFormats=new[]{6};
        using(var b=new Sys4PreparedNativeFont.QueryBatch936(()=>{mutableProfile[28]=0;mutableChars[0]=0;mutableFormats[0]=99;}))
            Same(Sys4PreparedNativeFont.Prepare(Profile(20),new uint[]{0x41},new[]{6}),b.Prepare(mutableProfile,mutableChars,mutableFormats),new uint[]{0x41},new[]{6});
        bool nested=false,retirement=false;Sys4PreparedNativeFont.QueryBatch936? reentrant=null;
        using(reentrant=new Sys4PreparedNativeFont.QueryBatch936(()=>{nested=Error(()=>reentrant!.Prepare(Profile(20),chars,formats)).Contains("reentrant");retirement=Error(()=>reentrant!.Dispose()).Contains("during a query");}))
            Same(reference[0],reentrant.Prepare(Profile(20),chars,formats),chars,formats);
        Check(nested&&retirement,"reentrant queries and premature retirement refused");
        var alternate=SetThreadDpiAwarenessContext(new IntPtr(-4));Check(alternate!=IntPtr.Zero,"explicit alternate caller DPI fixture");
        try
        {
            var current=GetThreadDpiAwarenessContext();using var b=new Sys4PreparedNativeFont.QueryBatch936();
            Same(reference[0],b.Prepare(Profile(20),chars,formats),chars,formats);
            Check(AreDpiAwarenessContextsEqual(current,GetThreadDpiAwarenessContext()),"alternate caller DPI restored");
        }
        finally{Check(SetThreadDpiAwarenessContext(alternate)!=IntPtr.Zero,"outer caller DPI restored");}
        var workload=Enumerable.Range(0,3).SelectMany(i=>Enumerable.Range(0,8).SelectMany(_=>Enumerable.Range(0x21,0x5f).Select(c=>(P:Profile(20+i*4),C:(uint)c)))).ToArray();
        var timer=Stopwatch.StartNew();var before=workload.Select(q=>Sys4PreparedNativeFont.Prepare(q.P,new[]{q.C},new[]{6})).ToArray();var unbatchedMs=timer.Elapsed.TotalMilliseconds;
        timer.Restart();var measured=new Sys4PreparedNativeFont.QueryBatch936();var after=workload.Select(q=>measured.Prepare(q.P,new[]{q.C},new[]{6})).ToArray();measured.Dispose();var batchedMs=timer.Elapsed.TotalMilliseconds;
        for(int i=0;i<workload.Length;i++)Same(before[i],after[i],new[]{workload[i].C},new[]{6});
        Check(measured.Queries936==workload.Length&&measured.Opened936==3&&measured.Retired936==3,"measured ordered batch and retirement");
        Check(AreDpiAwarenessContextsEqual(callerDpi,GetThreadDpiAwarenessContext()),"final caller DPI restored");
        File.WriteAllText(Path.Combine(output,"font-query936.json"),JsonSerializer.Serialize(new{status="PASS_FONT_QUERY936_COMPONENT",checks,queries=workload.Length,unbatchedMs,batchedMs,unbatchedCalls=before.Sum(x=>x.NativeCallCount),batchedCalls=measured.NativeCallCount936,measured.Opened936,measured.Reused936,measured.Retired936,
            scope="Synthetic fonts/character words only; all metrics/bitmap/padding/arithmetic/extent bytes equal existing GDI path. Real selection-failure/DPI-restore-failure injection not covered; cleanup seam throws managed exception after real selection. Not native raster oracle/gameplay/loading acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS936 font-query component {checks} checks; {workload.Length} ordered queries; full byte equality and owned cleanup");
    }
    [DllImport("user32.dll",ExactSpelling=true)]private static extern IntPtr GetThreadDpiAwarenessContext();
    [DllImport("user32.dll",ExactSpelling=true)]private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
    [DllImport("user32.dll",ExactSpelling=true)]private static extern bool AreDpiAwarenessContextsEqual(IntPtr a,IntPtr b);
    [DllImport("user32.dll",ExactSpelling=true)]private static extern uint GetGuiResources(IntPtr process,uint flag);
}
