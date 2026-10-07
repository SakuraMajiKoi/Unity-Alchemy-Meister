#nullable enable
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Kamidori.Scripting;

internal static class NativeNumericTextTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        if(input.Length!=4+8192*20||oracle.Length!=4+8192*40||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin"))))
            throw new InvalidOperationException("Native numeric text oracle incomplete.");
        var bytes=new byte[32];var scratch=new byte[32];var checks=0;
        void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException("Native numeric text: "+reason);}
        for(var n=0;n<8192;n++)
        {
            var at=4+n*20;int I(int offset)=>BitConverter.ToInt32(input,at+offset*4);
            Array.Fill(bytes,(byte)0xc7);var x=I(3);var length=Sys4NativeNumericText.Format(I(0),I(1),unchecked((uint)I(2)),I(4),ref x,bytes,scratch);
            var expected=4+n*40;
            Check(x==BitConverter.ToInt32(oracle,expected),"native signed wrap/division/alignment origin");
            Check(length==BitConverter.ToInt32(oracle,expected+4)&&bytes.AsSpan().SequenceEqual(oracle.AsSpan(expected+8,32)),"exact sign/INT_MIN/low decimal/full-width/terminator/caller-tail bytes");
        }
        foreach(var width in new[]{-1,int.MinValue,16,32,int.MaxValue})
        {
            Array.Fill(bytes,(byte)0xc7);var x=137;var rejected=false;
            try{Sys4NativeNumericText.Format(19,width,0,22,ref x,bytes,scratch);}catch(NotSupportedException){rejected=true;}
            Check(rejected&&x==137&&Array.TrueForAll(bytes,b=>b==0xc7),"unsupported unsafe buffer widths reject before origin/output mutation");
        }
        var alias=false;var origin=0;try{Sys4NativeNumericText.Format(19,3,0,22,ref origin,bytes,bytes);}catch(ArgumentException){alias=true;}Check(alias,"scratch cannot alias caller output");
        void Format(){var x=443;Sys4NativeNumericText.Format(-19,3,0x10002,22,ref x,bytes,scratch);}
        for(var n=0;n<100;n++)Format();var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();Format();times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
        allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(allocation==0&&times[121]<=16.67,"eligible formatter is allocation-free and immediate");
        File.WriteAllText(Path.Combine(output,"native-numeric-text-tests.json"),"{\"status\":\"PASS\",\"cases\":8192,\"checks\":"+checks+",\"bytes\":262144,\"samples\":128,\"allocationBytes\":"+allocation+",\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Native407260/4181F0 safe buffer arithmetic and bytes versus owned x86/independent Python; actual selected-font extent callbacks/205/55C/source writer/factory/video/gameplay acceptance separate\"}");
    }
}
