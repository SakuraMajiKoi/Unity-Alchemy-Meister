using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
namespace Kamidori.Scripting
{
// Native458040/455010 enumeration/pruning for explicit captured configuration.
// Original string-vector RAM is not reproduced; exact ordered ANSI names/pitch flags are.
internal sealed partial class Sys4PreparedNativeFontCatalog
{
    private sealed class Entry
    {
        internal readonly byte[] Face;internal readonly byte Pitch;internal readonly int Length;
        internal Entry(byte[] face,byte pitch){Face=face;Pitch=pitch;Length=Array.IndexOf(face,(byte)0);}
    }
    private readonly Entry[] entries;
    internal int Count=>entries.Length;
    internal int NativeCount=>Count==0?-1:Count;
    internal bool FinalSelectedStock { get; }
    internal int NativeCallCount { get; }
    internal bool EnumerationPrepared {get;}
    //588D0 constructs313C0/313C4/313C8 all0. No enumeration yet.
    internal static Sys4PreparedNativeFontCatalog FreshUnenumerated()=>new Sys4PreparedNativeFontCatalog(Array.Empty<Entry>(),false,0,false);
    private Sys4PreparedNativeFontCatalog(Entry[] entries,bool stock,int calls,bool enumerated=true){this.entries=entries;FinalSelectedStock=stock;NativeCallCount=calls;EnumerationPrepared=enumerated;}
    internal byte FaceByte(int index,int offset)=>entries[index].Face[offset];
    internal int Pitch(int index)=>entries[index].Pitch;
    internal byte[] CopyFace(int index)=>(byte[])entries[index].Face.Clone();
    internal int FindAnsi(byte[] query,int length)
    {
        if(query==null||(uint)length>(uint)query.Length)throw new ArgumentException("Explicit native ANSI query required.");
        var start=length>0&&query[0]==(byte)'@'?1:0;
        for(var n=0;n<entries.Length;n++)
        {
            var entry=entries[n];if(entry.Length!=length-start)continue;
            if(query.AsSpan(start,length-start).SequenceEqual(entry.Face.AsSpan(0,entry.Length)))return n;
        }
        return -1;
    }
    internal static Sys4PreparedNativeFontCatalog Prepare(byte[] currentPrimary,int native313BC,byte[][] blockedFamilies,uint[] requiredGlyphs)
    {
        if(!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))throw new PlatformNotSupportedException();
        if(currentPrimary==null||currentPrimary.Length!=60||Array.IndexOf(currentPrimary,(byte)0,28,32)<0||blockedFamilies==null||requiredGlyphs==null)
            throw new ArgumentException("Explicit native font catalog configuration/current font required.");
        foreach(var family in blockedFamilies)if(family==null||family.Length>31||Array.IndexOf(family,(byte)0)>=0)throw new ArgumentException("Captured blocked family requires bounded unterminated ANSI bytes.");
        foreach(var ch in requiredGlyphs)if(ch==0||ch>65535)throw new ArgumentException("Captured packed CP932 glyph required.");
        var list=new List<Entry>();var calls=0;
        Exception callbackFailure=null;
        FontCallback callback=(raw,metric,type,data)=>
        {
            try
            {
                if(type!=1&&Marshal.ReadByte(raw,23)==128&&Marshal.ReadByte(raw,28)!=(byte)'@')
                {
                    var face=new byte[32];var length=0;while(length<32&&Marshal.ReadByte(raw,28+length)!=0){face[length]=Marshal.ReadByte(raw,28+length);length++;}
                    if(length==32)throw new NotSupportedException("Unterminated native enumerated face.");
                    list.Add(new Entry(face,Marshal.ReadByte(raw,27)));
                }
            }
            catch(Exception ex){callbackFailure=ex;return 0;}
            return 1;
        };
        IntPtr dc=IntPtr.Zero,stock=IntPtr.Zero,current=IntPtr.Zero,candidate=IntPtr.Zero;
        var dpi=SetThreadDpiAwarenessContext(new IntPtr(-1));calls++;
        if(dpi==IntPtr.Zero)throw new InvalidOperationException("Native font catalog DPI context unavailable.");
        var finalStock=false;
        try
        {
            dc=CreateICA("DISPLAY",IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);calls++;if(dc==IntPtr.Zero)throw new InvalidOperationException("Native font catalog DC unavailable.");
            stock=GetCurrentObject(dc,6);calls++;current=CreateFontIndirectA(Sys4GdiFontRequest953.Separate(currentPrimary));calls++;
            if(current==IntPtr.Zero)throw new InvalidOperationException("Native catalog preceding font unavailable.");
            SelectObject(dc,current);calls++;
            var query=new byte[60];query[23]=128;query[24]=8;
            EnumFontFamiliesExA(dc,query,callback,IntPtr.Zero,0);calls++;GC.KeepAlive(callback);
            if(callbackFailure!=null)throw callbackFailure;
            if(list.Count==0)throw new NotSupportedException("Native empty-on-entry catalog policy remains unrecovered.");
            byte[] special0={0x49,0x50,0x41,0x20,0x50,0x96,0xbe,0x92,0xa9};
            byte[] special1={0x49,0x50,0x41,0x20,0x50,0x83,0x53,0x83,0x56,0x83,0x62,0x83,0x4e};
            bool Equal(Entry entry,byte[] raw)=>entry.Length==raw.Length&&entry.Face.AsSpan(0,entry.Length).SequenceEqual(raw);
            for(var n=0;n<list.Count;)
            {
                var entry=list[n];var erase=false;
                foreach(var blocked in blockedFamilies)if(Equal(entry,blocked)){erase=true;break;}
                if(native313BC==0&&((entry.Pitch&1)==0||Equal(entry,special0)||Equal(entry,special1)))erase=true;
                if(erase)list.RemoveAt(n);else n++;
            }
            var matrix=new Matrix{M11=0x10000,M22=0x10000};
            if(list.Count==0)throw new NotSupportedException("Native empty-before-glyph catalog policy remains unrecovered.");
            for(var n=0;n<list.Count;)
            {
                var raw=new byte[60];Put(raw,0,-64);Put(raw,4,-32);raw[23]=1;Buffer.BlockCopy(list[n].Face,0,raw,28,32);
                candidate=CreateFontIndirectA(Sys4GdiFontRequest953.Separate(raw));calls++;if(candidate==IntPtr.Zero)throw new InvalidOperationException("Native candidate font unavailable.");
                SelectObject(dc,candidate);calls++;var erase=false;
                foreach(var character in requiredGlyphs)
                {
                    var gm=new byte[20];calls++;
                    if(GetGlyphOutlineA(dc,character,0,gm,0,IntPtr.Zero,ref matrix)==uint.MaxValue)throw new NotSupportedException("Native catalog glyph failure policy remains unrecovered.");
                    if(BitConverter.ToUInt32(gm,0)<2&&BitConverter.ToUInt32(gm,4)<2)erase=true;
                }
                SelectObject(dc,stock);calls++;if(!DeleteObject(candidate))throw new InvalidOperationException("Native candidate retirement failed.");calls++;candidate=IntPtr.Zero;
                if(erase)list.RemoveAt(n);else n++;
            }
            finalStock=GetCurrentObject(dc,6)==stock;calls++;
        }
        finally
        {
            if(dc!=IntPtr.Zero&&stock!=IntPtr.Zero){SelectObject(dc,stock);calls++;}
            if(candidate!=IntPtr.Zero){DeleteObject(candidate);calls++;}
            if(current!=IntPtr.Zero){DeleteObject(current);calls++;}
            if(dc!=IntPtr.Zero){DeleteDC(dc);calls++;}
            calls++;if(SetThreadDpiAwarenessContext(dpi)==IntPtr.Zero)throw new InvalidOperationException("Native font catalog DPI restore failed.");
        }
        return new Sys4PreparedNativeFontCatalog(list.ToArray(),finalStock,calls);
    }
    private static void Put(byte[] bytes,int offset,int value){var raw=unchecked((uint)value);for(var n=0;n<4;n++)bytes[offset+n]=(byte)(raw>>(n*8));}
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] private delegate int FontCallback(IntPtr logFont,IntPtr textMetrics,uint type,IntPtr data);
    [StructLayout(LayoutKind.Sequential)] private struct Matrix {public int M11,M12,M21,M22;}
    [DllImport("user32.dll",ExactSpelling=true)] private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
    [DllImport("gdi32.dll",ExactSpelling=true,CharSet=CharSet.Ansi)] private static extern IntPtr CreateICA(string driver,IntPtr device,IntPtr output,IntPtr initData);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr CreateFontIndirectA(byte[] raw);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr SelectObject(IntPtr dc,IntPtr value);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern bool DeleteObject(IntPtr value);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr GetCurrentObject(IntPtr dc,uint type);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern int EnumFontFamiliesExA(IntPtr dc,byte[] query,FontCallback callback,IntPtr data,uint flags);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern uint GetGlyphOutlineA(IntPtr dc,uint character,uint format,[Out] byte[] gm,uint size,IntPtr buffer,ref Matrix matrix);
}
}
