using System;
using System.IO;
using System.Globalization;
#if !UNITY_EDITOR
using System.Text.Json;
#endif
using Kamidori.Scripting;

internal static class NativeMatrixMathTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        var count=BitConverter.ToInt32(input,0);
        if(count<1||input.Length!=4+128*count||oracle.Length!=4+64*count||BitConverter.ToInt32(oracle,0)!=count)throw new InvalidOperationException("Incomplete SSE matrix oracle");
        var checks=0;void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("SSE matrix: "+label);}
        var left=new uint[16];var right=new uint[16];var result=new uint[16];var scratch=new uint[16];var offsetRight=new uint[48];
        for(var row=0;row<count;row++)
        {
            for(var n=0;n<16;n++){left[n]=BitConverter.ToUInt32(input,4+128*row+4*n);right[n]=BitConverter.ToUInt32(input,4+128*row+64+4*n);}
            Array.Copy(right,0,offsetRight,16,16);
            Sys4NativeMatrixMath.MultiplySse(result,left,offsetRight,16,scratch);
            for(var n=0;n<16;n++)Check(result[n]==BitConverter.ToUInt32(oracle,4+64*row+4*n),"exact native row order and offset source");
            Sys4NativeMatrixMath.MultiplySse(right,left,right,0,scratch);
            for(var n=0;n<16;n++)Check(right[n]==result[n],"right alias");
            Sys4NativeMatrixMath.MultiplySse(left,left,offsetRight,16,scratch);
            for(var n=0;n<16;n++)Check(left[n]==result[n],"left alias");
        }
        for(var n=0;n<16;n++)left[n]=right[n]=n%5==0?0x3f800000u:0;
        var rejected=false;try{Sys4NativeMatrixMath.MultiplySse(result,left,right,0,result);}catch(ArgumentException){rejected=true;}Check(rejected,"scratch alias rejects");
        left[0]=0x7fc00001;rejected=false;try{Sys4NativeMatrixMath.MultiplySse(result,left,right,0,scratch);}catch(NotSupportedException){rejected=true;}Check(rejected,"unsupported nonfinite input rejects");left[0]=1;
        rejected=false;try{Sys4NativeMatrixMath.MultiplySse(result,left,right,0,scratch);}catch(NotSupportedException){rejected=true;}Check(rejected,"unsupported subnormal input rejects");left[0]=0x3f800000;
        for(var n=0;n<1000;n++)Sys4NativeMatrixMath.MultiplySse(result,left,right,0,scratch);
        var watch=System.Diagnostics.Stopwatch.StartNew();var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<10000;n++)Sys4NativeMatrixMath.MultiplySse(result,left,right,0,scratch);
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;watch.Stop();Check(allocated==0,"prewarmed multiplication allocation");
#if UNITY_EDITOR
        File.WriteAllText(Path.Combine(output,"native-matrix-math-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"cases\":"+count+",\"allocationBytes\":"+allocated+",\"elapsedMs\":"+watch.Elapsed.TotalMilliseconds.ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Shared Unity64 Mono owned native SSE matrix arithmetic; no production/video/FPS acceptance\"}");
#else
        File.WriteAllText(Path.Combine(output,"native-matrix-math-tests.json"),JsonSerializer.Serialize(new{status="PASS",checks,cases=count,allocationBytes=allocated,calls=10000,elapsedMs=watch.Elapsed.TotalMilliseconds,scope="Finite normal-result SSE004F91CE row order/alias/offset against owned x86 independent rational oracle; no production/video/FPS acceptance"},new JsonSerializerOptions{WriteIndented=true}));
#endif
    }
}
