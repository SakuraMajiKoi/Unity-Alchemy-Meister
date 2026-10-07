using System;
using System.IO;
using System.Globalization;
#if !UNITY_EDITOR
using System.Text.Json;
#endif
using Kamidori.Scripting;

internal static class NativeMatrixBlendTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));
        var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        var count=BitConverter.ToInt32(input,0);
        if(count<0||input.Length!=4+20*count||oracle.Length!=4+4*count||BitConverter.ToInt32(oracle,0)!=count)
            throw new InvalidOperationException("Incomplete native matrix arithmetic oracle.");
        int checks=0,differences=0;
        void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException(message);}
        for(var row=0;row<count;row++)
        {
            var p=4+20*row;
            var current=BitConverter.ToSingle(input,p);var target=BitConverter.ToSingle(input,p+4);
            var elapsed=BitConverter.ToInt32(input,p+8);var remaining=BitConverter.ToInt32(input,p+12);var duration=BitConverter.ToInt32(input,p+16);
            var actual=Sys4NativeMatrixBlend.Coefficient24(current,target,elapsed,remaining,duration);
            Check(BitConverter.SingleToInt32Bits(actual)==BitConverter.ToInt32(oracle,4+4*row),$"Native matrix coefficient row {row} differs.");
            var legacy=current+(target-current)*((float)elapsed/duration);
            if(BitConverter.SingleToInt32Bits(actual)!=BitConverter.SingleToInt32Bits(legacy))differences++;
        }
        Check(differences>0,"Fixture must expose legacy interpolation differences.");
        void Reject(Action action,string message){var rejected=false;try{action();}catch(NotSupportedException){rejected=true;}Check(rejected,message);}
        Reject(()=>Sys4NativeMatrixBlend.Coefficient24(float.NaN,1,1,1,2),"Nonfinite arithmetic must reject.");
        Reject(()=>Sys4NativeMatrixBlend.Coefficient24(BitConverter.Int32BitsToSingle(1),0,1,1,2),"Subnormal numerator must reject.");
        Reject(()=>Sys4NativeMatrixBlend.Coefficient24(1.1754943508222875e-38f,0,int.MaxValue-1,1,int.MaxValue),"Subnormal quotient must reject before encoding.");
        uint digest=0;for(var n=0;n<1000;n++)digest^=(uint)BitConverter.SingleToInt32Bits(Sys4NativeMatrixBlend.Coefficient24(560,30,137,163,300));
        var watch=System.Diagnostics.Stopwatch.StartNew();var before=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<100000;n++)digest^=(uint)BitConverter.SingleToInt32Bits(Sys4NativeMatrixBlend.Coefficient24(560,30,137,163,300));
        var allocated=GC.GetAllocatedBytesForCurrentThread()-before;watch.Stop();Check(allocated==0,"Prewarmed matrix helper allocation.");
#if UNITY_EDITOR
        File.WriteAllText(Path.Combine(output,"native-matrix-blend-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"cases\":"+count+",\"legacyDifferences\":"+differences+",\"allocationBytes\":"+allocated+",\"calls\":100000,\"elapsedMs\":"+watch.Elapsed.TotalMilliseconds.ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Shared Unity64 Mono finite normal-result arithmetic; no channel/render/FPS proof\"}");
#else
        File.WriteAllText(Path.Combine(output,"native-matrix-blend-tests.json"),JsonSerializer.Serialize(new{status="PASS",checks,cases=count,legacyDifferences=differences,allocationBytes=allocated,calls=100000,elapsedMs=watch.Elapsed.TotalMilliseconds,digest,scope="Finite normal-result coefficients versus owned x86 single-nearest x87; no production adoption/channel/render/video/FPS proof"},new JsonSerializerOptions{WriteIndented=true}));
#endif
    }
}
