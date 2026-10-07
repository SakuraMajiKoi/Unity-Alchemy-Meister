#nullable enable
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Kamidori.Scripting
{
// Explicit24 x87 matrix worker plus explicit native SSE normalization policy.
// Required prepared hardware helper. No managed trigonometry substitution.
internal static class Sys4NativeRotationMath
{
    [DllImport("sys4_rotation_math",CallingConvention=CallingConvention.Cdecl)]private static extern int Sys4RotationAbi();
    [DllImport("sys4_rotation_math",CallingConvention=CallingConvention.Cdecl)]private static extern uint Sys4RotationControlWord();
    [DllImport("sys4_rotation_math",CallingConvention=CallingConvention.Cdecl)]private static extern int Sys4RotationPrimitives(
        float x,float y,float z,float radians,[Out] float[] output);
    internal static void Prepare(){if(Sys4RotationAbi()!=1)throw new InvalidOperationException("Native rotation ABI mismatch.");}
    internal static uint ControlWord=>Sys4RotationControlWord();
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float Single(double value)
    {
        var result=BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits((float)value));
        var bits=unchecked((uint)BitConverter.SingleToInt32Bits(result));
        if((bits&0x7f800000)==0x7f800000||(bits&0x7f800000)==0&&(bits&0x7fffff)!=0)
            throw new NotSupportedException("Native rotation nonfinite/subnormal arithmetic requires separate recovery.");
        return result;
    }
    private static float Multiply(float a,float b)=>Single((double)a*b);
    private static float Add(float a,float b)=>Single((double)a+b);
    private static float Subtract(float a,float b)=>Single((double)a-b);
    private static uint Raw(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
    internal static float Radians24(float degrees)
    {
        // Actual00485480 FMUL double0057FDD0 (stored float pi), FDIV double180.
        var product=Multiply(degrees,BitConverter.Int32BitsToSingle(0x40490fdb));
        return Sys4NativeQueueProgress.Divide24(product,180);
    }
    internal static void Matrix24(uint[] output,int offset,float x,float y,float z,float radians,float[] scratch)
    {
        if(output==null||offset<0||offset>output.Length-16||scratch==null||scratch.Length!=5)
            throw new ArgumentException("Native rotation requires sixteen output words and five primitive scratch values.");
        // Validate domain before entering hardware; finite normal input/zero only.
        Single(x);Single(y);Single(z);Single(radians);
        if(Math.Abs(radians)>1048576f)throw new NotSupportedException("Native rotation large-angle hardware domain not proved.");
        var status=Sys4RotationPrimitives(x,y,z,radians,scratch);
        if(status!=0)throw new InvalidOperationException("Native rotation primitive failed: "+status);
        var a=scratch[0];var b=scratch[1];var c=scratch[2];var s=scratch[3];var co=scratch[4];
        var d=Subtract(1,co);
        var ab=Multiply(Multiply(b,a),d);
        var bc=Multiply(Multiply(b,c),d);
        var ca=Multiply(Multiply(c,a),d);
        output[offset]=Raw(Add(Multiply(Multiply(a,a),d),co));
        output[offset+1]=Raw(Add(ab,Multiply(c,s)));
        output[offset+2]=Raw(Subtract(ca,Multiply(b,s)));
        output[offset+3]=0;
        output[offset+4]=Raw(Subtract(ab,Multiply(c,s)));
        output[offset+5]=Raw(Add(Multiply(Multiply(b,b),d),co));
        output[offset+6]=Raw(Add(Multiply(a,s),bc));
        output[offset+7]=0;
        output[offset+8]=Raw(Add(Multiply(b,s),ca));
        output[offset+9]=Raw(Subtract(bc,Multiply(a,s)));
        output[offset+10]=Raw(Add(Multiply(Multiply(c,c),d),co));
        for(var n=11;n<15;n++)output[offset+n]=0;
        output[offset+15]=0x3f800000;
    }
}
}
