using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Kamidori.Scripting;
internal static class NativeTextEllipseTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle.bin"));
        if(input.Length!=4100||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin")))||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin"))))throw new InvalidOperationException("Native ellipse oracle incomplete.");
        var at=4;var checks=0;var offsets=0;Sys4PreparedNativeTextEllipse warm=null;
        void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native ellipse: "+label);}
        void Float(float actual,string label){Check(BitConverter.SingleToInt32Bits(actual)==BitConverter.ToInt32(oracle,at),label);at+=4;}
        for(var n=0;n<512;n++)
        {
            var value=Sys4PreparedNativeTextEllipse.Prepare(BitConverter.ToInt32(input,4+n*8),BitConverter.ToInt32(input,8+n*8),Sys4NativeWindowPrecision.Single24);warm=value;
            Float(value.Sum,"native FILD/FIADD sum");Float(value.Root,"native stored sqrt");Float(value.Denominator,"native root*8 denominator");Float(value.Step,"native DIVR360 step");
            Check(value.Count==BitConverter.ToInt32(oracle,at),"ordered repeated angular samples preserved");at+=4;
            for(var p=0;p<value.Count;p++)
            {
                var point=value.Get(p);Float(point.Angle,"single24 authored angle accumulation");Float(point.Argument,"native angle*180/pi division without double rounding");
                Check(BitConverter.DoubleToInt64Bits(point.Sine)==BitConverter.ToInt64(oracle,at)&&BitConverter.DoubleToInt64Bits(point.Cosine)==BitConverter.ToInt64(oracle,at+8),"exact native SSE2 sine/cosine polynomial/table words");at+=16;
                Check(point.X==BitConverter.ToInt32(oracle,at)&&point.Y==BitConverter.ToInt32(oracle,at+4),"single24 signed radii/half-away/truncation offsets");at+=8;offsets++;
            }
        }
        Check(at==oracle.Length,"every numeric packet byte consumed");
        foreach(var pair in new[]{(4097,0),(-1,0),(int.MinValue,int.MaxValue)})
        {var rejected=false;try{Sys4PreparedNativeTextEllipse.Prepare(pair.Item1,pair.Item2,Sys4NativeWindowPrecision.Single24);}catch(NotSupportedException){rejected=true;}Check(rejected,"unrecovered radius/exceptional domain gates");}
        var precisionRejected=false;try{Sys4PreparedNativeTextEllipse.Prepare(1,1,Sys4NativeWindowPrecision.Double53);}catch(NotSupportedException){precisionRejected=true;}Check(precisionRejected,"unrecovered53-bit policy gates");
        int Lookup(){var total=0;for(var n=0;n<warm.Count;n++){var p=warm.Get(n);total=unchecked(total+p.X+p.Y);}return total;}
        var expected=Lookup();for(var n=0;n<100;n++)Lookup();var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();if(Lookup()!=expected)throw new InvalidOperationException("Prepared ellipse mutated.");times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
        allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(allocation==0&&times[121]<=16.67,"active prepared offset lookup has zero allocation/trig/GDI work");
        File.WriteAllText(Path.Combine(output,"native-text-ellipse-tests.json"),"{\"status\":\"PASS\",\"cases\":512,\"offsets\":"+offsets+",\"checks\":"+checks+",\"bytes\":"+oracle.Length+",\"allocationBytes\":"+allocation+",\"samples\":128,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Recovered bounded24-bit angular preparation/native SSE2 tables/rational integer rounding versus owned x86 plus independent interpreter; no text/GPU/source/font/production/save/video/gameplay acceptance\"}");
    }
}
