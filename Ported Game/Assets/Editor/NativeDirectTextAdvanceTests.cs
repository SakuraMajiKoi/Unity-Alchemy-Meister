using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using Kamidori.Scripting;
internal static class NativeDirectTextAdvanceTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        if(input.Length!=147460||oracle.Length!=16388||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin")))||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"independent.bin"))))throw new InvalidOperationException("Direct native advance oracle incomplete.");
        var checks=0;var split=0;var cases=new int[4096,9];
        void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("Native direct text advance: "+label);}
        int Resolve(int n)=>Sys4NativeDirectTextAdvance.Resolve(cases[n,0],cases[n,1],unchecked((uint)cases[n,2]),cases[n,3]!=0,unchecked((short)cases[n,4]),unchecked((short)cases[n,5]),cases[n,6],cases[n,7],cases[n,8]);
        for(var n=0;n<4096;n++)
        {
            for(var b=0;b<9;b++)cases[n,b]=BitConverter.ToInt32(input,4+n*36+b*4);
            var expected=BitConverter.ToInt32(oracle,4+n*4);Check(Resolve(n)==expected,"every owned PC24 and rational result");
            if(cases[n,3]==0&&cases[n,0]!=0&&cases[n,1]!=0&&expected!=cases[n,4])split++;
        }
        Check(split>0,"decorated aspect differs from plain actual glyph advance");
        Check(Sys4NativeDirectTextAdvance.Resolve(1,1,0x41,false,7,-4,0,0,24)==-1,"negative exact integer plus half truncates toward zero");
        Check(Sys4NativeDirectTextAdvance.Resolve(2,0,0x41,false,-7,24,1,0,24)==-7,"plain native signed advance before fallback");
        Check(Sys4NativeDirectTextAdvance.Resolve(2,1,0x20,true,7,24,1,99,31)==15,"decorated mode2 blank ignores config1, uses requested integer half");
        Check(Sys4NativeDirectTextAdvance.Resolve(1,0,0x20,true,7,-4,0,99,31)==-2,"plain blank signed integer division without half bias");
        Check(Sys4NativeDirectTextAdvance.Resolve(1,1,0x20,true,7,24,1,99,31)==99,"decorated mode1 configured blank extent");
        foreach(var aspect in new[]{-1,3}){var rejected=false;try{Sys4NativeDirectTextAdvance.Resolve(aspect,0,0x41,false,7,24,0,0,24);}catch(NotSupportedException){rejected=true;}Check(rejected,"unsupported aspect gate");}
        int Read(){var sum=0;for(var n=0;n<4096;n++)sum=unchecked(sum+Resolve(n));return sum;}
        var baseline=Read();for(var n=0;n<32;n++)Read();var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();if(Read()!=baseline)throw new InvalidOperationException("Advance result changed.");times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
        allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(allocation==0&&times[121]<=16.67,"zero allocation and bounded warm kernel");
        File.WriteAllText(Path.Combine(output,"native-direct-text-advance-tests.json"),"{\"status\":\"PASS\",\"cases\":4096,\"checks\":"+checks+",\"bytes\":"+oracle.Length+",\"splitCases\":"+split+",\"allocationBytes\":"+allocation+",\"activeGdiCalls\":0,\"samples\":128,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Direct35598=0 successful glyph/blank advance only, not scaled/ADV/failure/production factory/video/gameplay acceptance\"}");
    }
}
