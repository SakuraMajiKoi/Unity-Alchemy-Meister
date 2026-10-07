#nullable enable
using System;
using System.Runtime.CompilerServices;

namespace Kamidori.Scripting
{
// Native SSE004F91CE: rows0/3 paired sums; rows1/2 sequential sums.
// Explicit stored single operations, no FMA. Unbound finite/normal-result policy.
internal static class Sys4NativeMatrixMath
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float Single(double value)
    {
        var result=BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits((float)value));
        var bits=unchecked((uint)BitConverter.SingleToInt32Bits(result));
        if((bits&0x7f800000)==0x7f800000||(bits&0x7f800000)==0&&(bits&0x7fffff)!=0)
            throw new NotSupportedException("Native matrix SSE nonfinite/subnormal domain requires separate recovery.");
        return result;
    }
    private static float Read(uint[] matrix,int index)
    {
        var bits=matrix[index];
        if((bits&0x7f800000)==0x7f800000||(bits&0x7f800000)==0&&(bits&0x7fffff)!=0)
            throw new NotSupportedException("Native matrix SSE nonfinite/subnormal input requires separate recovery.");
        return BitConverter.Int32BitsToSingle(unchecked((int)bits));
    }
    internal static void MultiplySse(uint[] output,uint[] left,uint[] right,int rightOffset,uint[] scratch)
    {
        if(output.Length!=16||left.Length!=16||scratch.Length!=16||rightOffset<0||rightOffset>right.Length-16||
            ReferenceEquals(scratch,output)||ReferenceEquals(scratch,left)||ReferenceEquals(scratch,right))
            throw new ArgumentException("Prepared distinct sixteen-word matrix scratch required.");
        for(var row=0;row<4;row++)for(var column=0;column<4;column++)
        {
            var p0=Single((double)Read(left,4*row)*Read(right,rightOffset+column));
            var p1=Single((double)Read(left,4*row+1)*Read(right,rightOffset+4+column));
            var p2=Single((double)Read(left,4*row+2)*Read(right,rightOffset+8+column));
            var p3=Single((double)Read(left,4*row+3)*Read(right,rightOffset+12+column));
            var first=Single((double)p0+p1);
            var result=row==0||row==3?Single((double)first+Single((double)p2+p3)):
                Single((double)Single((double)first+p2)+p3);
            scratch[4*row+column]=unchecked((uint)BitConverter.SingleToInt32Bits(result));
        }
        // Native consumes both inputs before publishing; both aliases are legal.
        Array.Copy(scratch,output,16);
    }
}
}
