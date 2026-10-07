#nullable enable
using System;
using System.Runtime.CompilerServices;

namespace Kamidori.Scripting
{
//79170 stored products/sum, stored reciprocal of exact duration, then multiply.
//Unbound arithmetic only. Native channel clocks/endpoints/ownership separate.
internal static class Sys4NativeMatrixBlend
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float Single(double value)=>BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits((float)value));
    internal static float Coefficient24(float current,float target,int elapsed,int remaining,int duration)
    {
        if(elapsed<=0||remaining<=0||(long)elapsed+remaining!=duration)
            throw new ArgumentException("Native matrix blend requires interior positive signed channel weights.");
        return SignedWeights24(current,target,elapsed,remaining,duration);
    }
    //A400 odd periods may overshoot and wrap signed weights. Do not clamp.
    internal static float SignedWeights24(float current,float target,int elapsed,int remaining,int duration)
    {
        if(duration<=0||unchecked(elapsed+remaining)!=duration)
            throw new ArgumentException("Native ambient matrix requires positive period and wrapped complementary weights.");
        var targetProduct=Single((double)target*Single(elapsed));
        var currentProduct=Single((double)current*Single(remaining));
        var sum=Single((double)currentProduct+targetProduct);
        var bits=unchecked((uint)BitConverter.SingleToInt32Bits(sum));var exponent=(bits>>23)&255;
        if(exponent==255||exponent==0&&(bits&0x7fffffff)!=0)
            throw new NotSupportedException("Nonfinite/subnormal native matrix quotient requires separate arithmetic recovery.");
        var reciprocal=Sys4NativeQueueProgress.Divide24(1f,duration);
        var exactProduct=(double)sum*reciprocal;
        if(sum!=0&&Math.Abs(exactProduct)<1.17549435082228750796873653722224568e-38)
            throw new NotSupportedException("Subnormal native matrix quotient requires separate arithmetic recovery.");
        var result=Single(exactProduct);
        var resultExponent=(unchecked((uint)BitConverter.SingleToInt32Bits(result))>>23)&255;
        if(resultExponent==0&&sum!=0)
            throw new NotSupportedException("Subnormal native matrix quotient requires separate arithmetic recovery.");
        return result;
    }
}
}
