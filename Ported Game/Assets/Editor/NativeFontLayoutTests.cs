using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Kamidori.Scripting;
internal static class NativeFontLayoutTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle.bin"));
        if(input.Length!=73732||oracle.Length!=133124||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin")))||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin"))))throw new InvalidOperationException("Native font layout oracle incomplete.");
        var checks=0;Sys4PreparedNativeMode0FontLayout warm=null;
        void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native font layout: "+label);}
        for(var n=0;n<512;n++)
        {
            var at=4+n*144;var p=new byte[60];var r=new byte[60];Buffer.BlockCopy(input,at+24,p,0,60);Buffer.BlockCopy(input,at+84,r,0,60);
            warm=Sys4PreparedNativeMode0FontLayout.Prepare(p,r,BitConverter.ToInt32(input,at),BitConverter.ToInt32(input,at+4)!=0,BitConverter.ToInt32(input,at+8),BitConverter.ToSingle(input,at+16),BitConverter.ToSingle(input,at+20),BitConverter.ToInt32(input,at+12),0,Sys4NativeWindowPrecision.Single24);
            var expected=4+n*260;
            for(var b=0;b<240;b++)Check(warm.ReadByte(b)==oracle[expected+b],"exact primary/rotated/reference/scaled byte case"+n+" byte"+b);
            var fields=new[]{warm.Native35588,warm.Native3558C,warm.Native35590,warm.PrimaryBufferBytes,warm.RotatedBufferBytes};
            for(var f=0;f<5;f++)Check(fields[f]==BitConverter.ToInt32(oracle,expected+240+f*4),"native fields/storage arithmetic case"+n+" field"+f);
            var before=warm.ReadByte(28);p[28]^=1;r[28]^=1;Check(warm.ReadByte(28)==before,"immutable prepared records detach from capture buffers");
            var copy=warm.CopyRecord(0);copy[28]^=1;Check(warm.ReadByte(28)==before,"record copy cannot mutate prepared profile");
        }
        var primary=warm.CopyRecord(0);var rotated=warm.CopyRecord(1);
        void Reject(int size,int aspect,float scale,Sys4NativeWindowPrecision precision)
        {
            var rejected=false;try{Sys4PreparedNativeMode0FontLayout.Prepare(primary,rotated,size,false,0,1,scale,1,aspect,precision);}catch(NotSupportedException){rejected=true;}Check(rejected,"unrecovered size/aspect/scale/precision gates");
        }
        Reject(4097,0,1,Sys4NativeWindowPrecision.Single24);Reject(24,1,1,Sys4NativeWindowPrecision.Single24);Reject(24,0,0,Sys4NativeWindowPrecision.Single24);Reject(24,0,float.NaN,Sys4NativeWindowPrecision.Single24);Reject(24,0,1,Sys4NativeWindowPrecision.Double53);
        primary[28]=(byte)'@';Reject(24,0,1,Sys4NativeWindowPrecision.Single24);primary[28]=0;Reject(24,0,1,Sys4NativeWindowPrecision.Single24);
        int Read(){var sum=0;for(var b=0;b<240;b++)sum=unchecked(sum+warm.ReadByte(b));return unchecked(sum+warm.Native35588+warm.PrimaryBufferBytes);}
        var total=Read();for(var n=0;n<100;n++)Read();var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();if(Read()!=total)throw new InvalidOperationException("Native prepared font layout mutated.");times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
        allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(allocation==0&&times[121]<=16.67,"immutable active reads have zero allocation/GDI");
        File.WriteAllText(Path.Combine(output,"native-font-layout-tests.json"),"{\"status\":\"PASS\",\"cases\":512,\"checks\":"+checks+",\"bytes\":133124,\"allocationBytes\":"+allocation+",\"samples\":128,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"163D0/52320 immutable mode0 four raw font records/numeric fields/storage arithmetic versus owned x86 and independent rational24; no actual GDI handles/metrics/rebuild ownership/production/save/video/gameplay acceptance\"}");
    }
}
