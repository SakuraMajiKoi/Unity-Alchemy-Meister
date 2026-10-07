#nullable enable
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using Kamidori.Scripting;
internal static class NativeFontMetricsTests
{
    [DllImport("user32.dll",ExactSpelling=true)] private static extern IntPtr GetThreadDpiAwarenessContext();
    [DllImport("user32.dll",ExactSpelling=true)] private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
    [DllImport("user32.dll",ExactSpelling=true)] private static extern bool AreDpiAwarenessContextsEqual(IntPtr first,IntPtr second);
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        if(input.Length!=4+12*132||oracle.Length!=4+12*560||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin"))))
            throw new InvalidOperationException("Native selected-font reference metric oracle incomplete.");
        var checks=0;var comparisons=0;var at=4;Sys4PreparedNativeFont? warm=null;
        void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException("Native font metrics: "+reason);}
        for(var f=0;f<12;f++)
        {
            var profile=new byte[60];Buffer.BlockCopy(input,4+f*132,profile,0,60);var characters=new uint[18];for(var c=0;c<18;c++)characters[c]=BitConverter.ToUInt32(input,4+f*132+60+c*4);
            var callerDpi=GetThreadDpiAwarenessContext();
            var font=Sys4PreparedNativeFont.Prepare(profile,characters,new[]{0});warm??=font;
            Check(AreDpiAwarenessContextsEqual(callerDpi,GetThreadDpiAwarenessContext()),"native GDI preparation restores caller DPI context");
            var actualMetrics=font.CopyTextMetrics();
            if(!actualMetrics.AsSpan().SequenceEqual(oracle.AsSpan(at,56)))
                File.WriteAllText(Path.Combine(output,"native-font-metric-mismatch.txt"),"font="+f+" actual="+BitConverter.ToString(actualMetrics)+" expected="+BitConverter.ToString(oracle,at,56));
            Check(actualMetrics.AsSpan().SequenceEqual(oracle.AsSpan(at,56)),"all selected ANSI text metrics match owned x86");at+=56;
            foreach(var character in characters)
            {
                var glyph=font.GetGlyph(character,0);var extent=glyph.TextExtent;
                Check(glyph.CopyMetrics().AsSpan().SequenceEqual(oracle.AsSpan(at,20)),"distinct GGO0 metric bytes including reference glyph8C83");
                Check(extent.Width==BitConverter.ToInt32(oracle,at+20)&&extent.Height==BitConverter.ToInt32(oracle,at+24),"packed ANSI GetTextExtentPoint32A SIZE matches x86");
                Check(!glyph.HasBitmap&&glyph.CopyBitmap().Length==0,"GGO0 never fabricates a bitmap");at+=28;comparisons++;
            }
        }
        Check(at==oracle.Length&&comparisons==216,"complete selected reference/space/extent oracle consumed");
        foreach(var context in new[]{-1,-2,-3,-4})
        {
            var caller=SetThreadDpiAwarenessContext(new IntPtr(context));Check(caller!=IntPtr.Zero,"owned test DPI context available");
            try
            {
                var selected=GetThreadDpiAwarenessContext();
                var prepared=Sys4PreparedNativeFont.Prepare(warm!.CopySelectedLogFont(),new uint[]{0x30,0x20,0x8140},new[]{0});
                Check(AreDpiAwarenessContextsEqual(selected,GetThreadDpiAwarenessContext())&&prepared.CopyTextMetrics().AsSpan().SequenceEqual(oracle.AsSpan(4,56)),"DPI-unaware native metrics remain exact under every caller DPI context without changing caller");
                foreach(var ch in new uint[]{0x30,0x20,0x8140})Check(prepared.GetGlyph(ch,0).CopyMetrics().AsSpan().SequenceEqual(warm.GetGlyph(ch,0).CopyMetrics())&&prepared.GetGlyph(ch,0).TextExtent==warm.GetGlyph(ch,0).TextExtent,"glyph geometry/ANSI extent preserve native contract across caller DPI contexts");
            }
            finally{SetThreadDpiAwarenessContext(caller);}
        }
        foreach(var control in new uint[]{9,0x1f,0x7f})
        {
            var rejected=false;try{Sys4PreparedNativeFont.Prepare(warm!.CopySelectedLogFont(),new[]{control},new[]{0});}catch(NotSupportedException){rejected=true;}
            Check(rejected,"configured control-character extents gate before unproven nondeterministic GDI query");
        }
        var strideRejected=false;try{_=warm!.GetGlyph(0x30,0).Stride;}catch(InvalidOperationException){strideRejected=true;}Check(strideRejected,"metrics-only packet cannot masquerade as bitmap row stride");
        var calls=warm!.NativeCallCount;
        void Lookup(){var glyph=warm.GetGlyph(0x20,0);if(glyph.TextExtent.Height<=0||warm.GetGlyph(0x8c83,0).Width<0)throw new InvalidOperationException("Prepared reference data missing.");}
        for(var n=0;n<100;n++)Lookup();var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();Lookup();times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
        allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(allocation==0&&calls==warm.NativeCallCount&&times[121]<=16.67,"native reference metrics/extents are prepared with allocation/GDI-free active reads");
        File.WriteAllText(Path.Combine(output,"native-font-metrics-tests.json"),"{\"status\":\"PASS\",\"fonts\":12,\"cases\":216,\"checks\":"+checks+",\"metricBytes\":6720,\"samples\":128,\"allocationBytes\":"+allocation+",\"activeGdiCalls\":0,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Explicit selected ANSI font/GGO0 reference metrics/packed character extents versus x86; native reference-face/catalog/aspect/style producers and configured extent/factory/video/gameplay acceptance separate\"}");
    }
}
