#nullable enable
using System;
using System.Runtime.CompilerServices;
namespace Kamidori.Scripting
{
//79170: axis reciprocal multiply, angle direct division, stored float duration.
internal static class Sys4NativeFiniteRotation
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float Single(double value)
    {
        var stored=BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits((float)value));
        var magnitude=unchecked((uint)BitConverter.SingleToInt32Bits(stored))&0x7fffffffu;
        if(magnitude>=0x7f800000u||magnitude!=0&&magnitude<0x800000u)
            throw new NotSupportedException("Native finite rotation exceptional arithmetic requires separate recovery.");
        return stored;
    }
    private static float DivideByStoredDuration(float numerator,int duration)
    {
        //FILD/FSTP duration before FDIV. INT_MAX rounds to positive2^31;
        //negating both operands keeps exact signed-integer divider applicable.
        var stored=(long)Single(duration);
        return stored==2147483648L?Sys4NativeQueueProgress.Divide24(-numerator,int.MinValue):
            Sys4NativeQueueProgress.Divide24(numerator,(int)stored);
    }
    internal static float Coefficient(float current,float target,int elapsed,int remaining,int duration,bool angle)
    {
        if(elapsed<=0||remaining<=0||(long)elapsed+remaining!=duration)
            throw new ArgumentException("Native finite rotation requires positive interior weights.");
        var targetProduct=Single((double)target*Single(elapsed));
        var currentProduct=Single((double)current*Single(remaining));
        var sum=Single((double)currentProduct+targetProduct);
        if(angle)return Sys4NativeRotationMath.Radians24(DivideByStoredDuration(sum,duration));
        return Single((double)sum*DivideByStoredDuration(1f,duration));
    }
}
}
