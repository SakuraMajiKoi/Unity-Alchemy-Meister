using System;
using System.Runtime.InteropServices;
namespace Kamidori.Scripting
{
// Exact bounded44FE00/52320 GDI preparation with captured preceding handle owners.
// Native failures/default catalog/bootstrap and active command integration are separate gates.
internal sealed class Sys4PreparedNativeFontRebuild
{
    private readonly byte[] packet;
    internal int NativeCallCount { get; }
    private Sys4PreparedNativeFontRebuild(byte[] packet,int calls){this.packet=packet;NativeCallCount=calls;}
    internal byte ReadByte(int offset)=>packet[offset];
    internal int MetricWord(int owner,int offset)=>BitConverter.ToInt32(packet,owner*56+offset);
    internal int Observation(int index)=>BitConverter.ToInt32(packet,412+index*4);
    internal byte[] CopyMetric(int owner)
    {
        if((uint)owner>=7)throw new ArgumentOutOfRangeException(nameof(owner));
        var result=new byte[56];Buffer.BlockCopy(packet,owner*56,result,0,56);return result;
    }
    internal static Sys4PreparedNativeFontRebuild Prepare(uint precedingOwners,byte[][] previous,ISys4PreparedNativeFontLayout next)
    {
        if(!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))throw new PlatformNotSupportedException();
        if(precedingOwners>15||previous==null||previous.Length!=4||next==null)throw new ArgumentException("Explicit font owner/capture records required.");
        foreach(var record in previous)if(record==null||record.Length!=60||Array.IndexOf(record,(byte)0,28,32)<0)throw new ArgumentException("Native captured font record requires60 bytes/terminated face.");
        var records=new byte[4][];for(var n=0;n<4;n++)records[n]=next.CopyRecord(n);
        var facts=Sys4GdiFontFacts953.Current;
        if(facts!=null&&precedingOwners==15&&facts.Rebuild!=null)return Compose953(facts,facts.Rebuild,previous,records);
        var packet=new byte[444];var calls=0;
        IntPtr dc=IntPtr.Zero,stock=IntPtr.Zero,primary=IntPtr.Zero,rotated=IntPtr.Zero,reference=IntPtr.Zero,scaled=IntPtr.Zero;
        void Observe(int index,int value){var raw=unchecked((uint)value);for(var n=0;n<4;n++)packet[412+index*4+n]=(byte)(raw>>(n*8));}
        void Metric(int owner){var bytes=new byte[56];calls++;if(!GetTextMetricsA(dc,bytes))throw new InvalidOperationException("Native selected-font metrics failed.");Buffer.BlockCopy(bytes,0,packet,owner*56,56);}
        IntPtr Create(byte[] raw){calls++;var handle=CreateFontIndirectA(Sys4GdiFontRequest953.Separate(raw));if(handle==IntPtr.Zero)throw new InvalidOperationException("Native captured font creation failed.");return handle;}
        IntPtr Select(IntPtr font){calls++;return SelectObject(dc,font);}
        bool Delete(IntPtr font){calls++;return DeleteObject(font);}
        int ReturnKind(IntPtr result)=>result==IntPtr.Zero?0:result==new IntPtr(-1)?-1:1;
        var dpi=SetThreadDpiAwarenessContext(new IntPtr(-1));calls++;
        if(dpi==IntPtr.Zero)throw new InvalidOperationException("Native font rebuild DPI context unavailable.");
        try
        {
            dc=CreateICA("DISPLAY",IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);calls++;
            if(dc==IntPtr.Zero)throw new InvalidOperationException("Native captured font DISPLAY DC unavailable.");
            stock=GetCurrentObject(dc,6);calls++;Metric(0);
            if((precedingOwners&4)!=0){primary=Create(previous[0]);Select(primary);}
            if((precedingOwners&2)!=0)rotated=Create(previous[1]);
            if((precedingOwners&1)!=0)reference=Create(previous[2]);
            if((precedingOwners&8)!=0)scaled=Create(previous[3]);
            Metric(1);var captured=GetCurrentObject(dc,6);calls++;
            Observe(0,captured==stock?0:captured==primary?1:-1);
            if(reference!=IntPtr.Zero)
            {Select(stock);var deleted=Delete(reference);Observe(1,deleted?1:0);if(!deleted)throw new InvalidOperationException("Native old reference retirement failed.");reference=IntPtr.Zero;}
            reference=Create(records[2]);Select(reference);Metric(2);
            var matrix=new Matrix{M11=0x10000,M22=0x10000};var gm=new byte[20];calls++;
            if(GetGlyphOutlineA(dc,0x8c83,0,gm,0,IntPtr.Zero,ref matrix)==uint.MaxValue)throw new InvalidOperationException("Native reference geometry failed.");
            Buffer.BlockCopy(gm,0,packet,392,20);Select(captured);
            var formerRotated=rotated;
            if(rotated!=IntPtr.Zero)
            {Select(stock);var deleted=Delete(rotated);Observe(2,deleted?1:0);if(!deleted)throw new InvalidOperationException("Native old rotated retirement failed.");rotated=IntPtr.Zero;}
            var displaced=Select(formerRotated);Observe(3,ReturnKind(displaced));
            rotated=Create(records[1]);var observed=GetCurrentObject(dc,6);calls++;
            Observe(4,observed==stock?0:observed==primary?1:-1);Metric(3);
            Observe(5,ReturnKind(Select(displaced)));
            if(primary!=IntPtr.Zero)
            {Select(stock);var deleted=Delete(primary);Observe(6,deleted?1:0);if(!deleted)throw new InvalidOperationException("Native old primary retirement failed.");primary=IntPtr.Zero;}
            if(scaled!=IntPtr.Zero){if(!Delete(scaled))throw new InvalidOperationException("Native old scaled retirement failed.");scaled=IntPtr.Zero;}
            primary=Create(records[0]);scaled=Create(records[3]);Observe(7,Select(primary)==stock?0:1);Metric(4);
            // Independent diagnostic queries after native tail, restored before cleanup.
            Select(rotated);Metric(5);Select(scaled);Metric(6);Select(primary);
        }
        finally
        {
            if(dc!=IntPtr.Zero&&stock!=IntPtr.Zero)Select(stock);
            foreach(var font in new[]{primary,rotated,reference,scaled})if(font!=IntPtr.Zero)Delete(font);
            if(dc!=IntPtr.Zero){DeleteDC(dc);calls++;}
            calls++;if(SetThreadDpiAwarenessContext(dpi)==IntPtr.Zero)throw new InvalidOperationException("Native font rebuild DPI restore failed.");
        }
        if(facts!=null&&precedingOwners==15&&facts.Rebuild==null)
        {
            // Compose later rebuilds only when this native run shows the ordinary pattern and composes to itself.
            var pattern=new Sys4GdiFontFacts953.RebuildPattern(packet.AsSpan(412,32).ToArray(),packet.AsSpan(0,56).ToArray(),calls);
            if(Compose953(facts,pattern,previous,records).packet.AsSpan().SequenceEqual(packet))facts.Rebuild=pattern;
        }
        return new Sys4PreparedNativeFontRebuild(packet,calls);
    }
    // 953: every metric block above is the TEXTMETRICA of one selected record: 0 stock, 1 preceding primary,
    // 2 next reference (with its 8c83 geometry), 3 stock again after the retired handle is refused, 4-6 next
    // primary/rotated/scaled. The handle observations are those of this process's first native four-owner run.
    private static Sys4PreparedNativeFontRebuild Compose953(Sys4GdiFontFacts953 facts,Sys4GdiFontFacts953.RebuildPattern pattern,byte[][] previous,byte[][] records)
    {
        var packet=new byte[444];
        void Metric(int owner,byte[] bytes)=>Buffer.BlockCopy(bytes,0,packet,owner*56,56);
        // The native sequence creates all four preceding fonts; each must still be a creatable record.
        for(var n=1;n<4;n++)facts.Get(previous[n]);
        var reference=facts.Get(records[2]);var geometry=facts.Query(reference,0x8c83,0,false);
        if(geometry.Length==uint.MaxValue)throw new InvalidOperationException("Native reference geometry failed.");
        Metric(0,pattern.Stock);Metric(1,facts.Get(previous[0]).Metrics);Metric(2,reference.Metrics);Metric(3,pattern.Stock);
        Metric(4,facts.Get(records[0]).Metrics);Metric(5,facts.Get(records[1]).Metrics);Metric(6,facts.Get(records[3]).Metrics);
        Buffer.BlockCopy(geometry.Gm,0,packet,392,20);Buffer.BlockCopy(pattern.Observations,0,packet,412,32);
        return new Sys4PreparedNativeFontRebuild(packet,pattern.Calls);
    }
    [StructLayout(LayoutKind.Sequential)] private struct Matrix {public int M11,M12,M21,M22;}
    [DllImport("user32.dll",ExactSpelling=true)] private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
    [DllImport("gdi32.dll",ExactSpelling=true,CharSet=CharSet.Ansi)] private static extern IntPtr CreateICA(string driver,IntPtr device,IntPtr output,IntPtr initData);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr CreateFontIndirectA(byte[] raw);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr SelectObject(IntPtr dc,IntPtr value);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern bool DeleteObject(IntPtr value);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr GetCurrentObject(IntPtr dc,uint type);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern bool GetTextMetricsA(IntPtr dc,[Out] byte[] bytes);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern uint GetGlyphOutlineA(IntPtr dc,uint character,uint format,[Out] byte[] gm,uint size,IntPtr buffer,ref Matrix matrix);
}
}
