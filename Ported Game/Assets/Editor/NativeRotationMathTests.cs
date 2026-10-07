using System;
using System.IO;
using Kamidori.Scripting;

internal static class NativeRotationMathTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));
        var native=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle-matrices.bin"));
        var cases=BitConverter.ToInt32(input,0);var checks=0;
        void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException("Native rotation: "+message);}
        Check(cases==6283&&input.Length==4+16*cases&&native.Length==4+88*cases&&oracle.Length==4+64*cases,"complete bounded fixture");
        Sys4NativeRotationMath.Prepare();var cw=Sys4NativeRotationMath.ControlWord;
        var matrix=new uint[20];var scratch=new float[5];
        matrix[0]=matrix[1]=matrix[18]=matrix[19]=0xdeadbeef;
        uint Raw(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
        for(var n=0;n<cases;n++)
        {
            var a=4+16*n;var g=4+88*n;
            var x=BitConverter.ToSingle(input,a);var y=BitConverter.ToSingle(input,a+4);var z=BitConverter.ToSingle(input,a+8);
            var radians=Sys4NativeRotationMath.Radians24(BitConverter.ToSingle(input,a+12));
            Check(Raw(radians)==BitConverter.ToUInt32(native,g),"independent radians staging");
            Sys4NativeRotationMath.Matrix24(matrix,2,x,y,z,radians,scratch);
            for(var p=0;p<5;p++)Check(Raw(scratch[p])==BitConverter.ToUInt32(native,g+4+4*p),"x64 hardware primitive agrees with x86 witness");
            for(var p=0;p<16;p++)Check(matrix[p+2]==BitConverter.ToUInt32(oracle,4+64*n+4*p),"independent matrix coefficient");
        }
        Check(matrix[0]==0xdeadbeef&&matrix[1]==0xdeadbeef&&matrix[18]==0xdeadbeef&&matrix[19]==0xdeadbeef,"output offset/guards");
        Check(Sys4NativeRotationMath.ControlWord==cw,"caller x87 control word retained through all calls");
        var rejected=false;try{Sys4NativeRotationMath.Matrix24(matrix,2,1,0,0,float.NaN,scratch);}catch(NotSupportedException){rejected=true;}Check(rejected,"nonfinite reject");
        rejected=false;try{Sys4NativeRotationMath.Matrix24(matrix,2,1,0,0,2097152f,scratch);}catch(NotSupportedException){rejected=true;}Check(rejected,"unproved large angle reject");
        for(var n=0;n<1000;n++)Sys4NativeRotationMath.Matrix24(matrix,2,0,0,1,0.5f,scratch);
        var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<10000;n++)Sys4NativeRotationMath.Matrix24(matrix,2,0,0,1,0.5f,scratch);
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;
        Check(allocated==0,"active prepared rotation allocation");
        Check(Sys4NativeRotationMath.ControlWord==cw,"caller control word retained after active workload");
        File.WriteAllText(Path.Combine(output,"native-rotation-math-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"cases\":"+cases+",\"allocationBytes\":"+allocated+",\"scope\":\"Owned x64 hardware primitives match x86 witnesses; rational24 angle/matrix coefficients; explicit SSE/nearest policy; no original-process dispatch, VM/production/pixel/native-video/gameplay60FPS acceptance\"}");
    }
}
