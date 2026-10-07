using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using Kamidori.Scripting;
internal static class NativeFontAspectTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        if(input.Length!=17412||oracle.Length!=43012||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin"))))throw new InvalidOperationException("Native aspect fixture incomplete.");
        var checks=0;var branches=new int[6];var calls=0;Sys4PreparedNativeFontAspect warm=null;
        void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native aspect: "+label);}
        for(var n=0;n<128;n++)
        {
            var at=4+n*136;var p=new byte[60];var g=new byte[20];var r=new byte[20];Buffer.BlockCopy(input,at,p,0,60);Buffer.BlockCopy(input,at+96,g,0,20);Buffer.BlockCopy(input,at+116,r,0,20);
            int I(int offset)=>BitConverter.ToInt32(input,at+offset);
            var dpi=GetThreadDpiAwarenessContext();
            warm=Sys4PreparedNativeFontAspect.Prepare(p,I(60),I(64),I(68),unchecked((uint)I(72)),I(76),I(80),I(84),unchecked((uint)I(88)),I(92)!=0,g,r);calls+=warm.NativeCallCount;
            Check(AreDpiAwarenessContextsEqual(dpi,GetThreadDpiAwarenessContext()),"caller DPI restored");
            for(var b=0;b<336;b++)Check(warm.ReadByte(b)==oracle[4+n*336+b],"exact raw/GDI/geometry/branch byte case"+n+" byte"+b);
            var branch=BitConverter.ToInt32(oracle,4+n*336+328);branches[branch]++;
            Check(warm.ReadByte(332)==1,"previous selected object restored");
            if(branch==0){Check(warm.NativeCallCount==0,"mode2 absent/fixed branch avoids all GDI");Check(BitConverter.ToInt32(warm.CopyRecord(),0)==I(0)&&BitConverter.ToInt32(warm.CopyRecord(),4)==I(60)/2,"mode2 fallback retains height/positive half width");}
            var before=warm.ReadByte(28);p[28]^=1;g[0]^=1;r[0]^=1;Check(warm.ReadByte(28)==before,"prepared snapshot detached from captured input");
            var copy=warm.CopyRecord();copy[28]^=1;Check(warm.ReadByte(28)==before,"record copy cannot mutate cached profile");
        }
        Check(branches[0]>0&&branches[2]>0&&branches[3]>0&&branches[4]>0&&branches[5]>0,"native distinct branches covered");
        var rejected=false;try{Sys4PreparedNativeFontAspect.Prepare(warm.CopyRecord(),24,24,1,0x41,0,-1,0,12,true,new byte[20],new byte[20]);}catch(NotSupportedException){rejected=true;}Check(rejected,"absent ASCII fatal-vector policy remains explicit gate");
        int Read(){var sum=0;for(var b=0;b<336;b++)sum+=warm.ReadByte(b);return sum;}
        var expected=Read();for(var n=0;n<100;n++)Read();var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();if(Read()!=expected)throw new InvalidOperationException("Aspect snapshot mutated.");times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
        allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(allocation==0&&times[121]<=16.67,"warm prepared reads no allocation/GDI");
        File.WriteAllText(Path.Combine(output,"native-font-aspect-tests.json"),"{\"status\":\"PASS\",\"cases\":128,\"checks\":"+checks+",\"bytes\":43012,\"branches\":["+string.Join(",",branches)+"],\"preparationGdiCalls\":"+calls+",\"activeGdiCalls\":0,\"allocationBytes\":"+allocation+",\"samples\":128,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Native51340/51910/4FF60 raw/GDI/geometry helpers versus owned x86PC24 for captured catalog flags; actual live catalog/font/glyph cache/VM/save/factory/video/gameplay remains required\"}");
    }
    [DllImport("user32.dll",ExactSpelling=true)] private static extern IntPtr GetThreadDpiAwarenessContext();
    [DllImport("user32.dll",ExactSpelling=true)] private static extern bool AreDpiAwarenessContextsEqual(IntPtr a,IntPtr b);
}
