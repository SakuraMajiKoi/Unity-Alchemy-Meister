#nullable enable
using System;
using System.Runtime.CompilerServices;
namespace Kamidori.Scripting
{
//Required native source41C..428 bounds, not inferred upload dimensions.
internal readonly struct Sys4NativeSourceRectangle
{
    internal readonly int Left,Top,Right,Bottom;
    internal Sys4NativeSourceRectangle(int left,int top,int right,int bottom)
    {Left=left;Top=top;Right=right;Bottom=bottom;}
}
internal readonly struct Sys4NativeClippedSprite
{
    internal readonly Sys4NativeSourceRectangle Rectangle;
    internal readonly float X,Y,Z;
    internal readonly bool Drawable;
    internal Sys4NativeClippedSprite(Sys4NativeSourceRectangle rectangle,float x,float y,float z)
    {Rectangle=rectangle;X=x;Y=y;Z=z;Drawable=rectangle.Left<rectangle.Right&&rectangle.Top<rectangle.Bottom;}
}
internal static class Sys4NativeSpriteClip
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float Single(double value)
    {
        var result=BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits((float)value));
        var bits=unchecked((uint)BitConverter.SingleToInt32Bits(result))&0x7fffffff;
        if(bits>=0x7f800000||bits!=0&&bits<0x800000)
            throw new NotSupportedException("Native sprite clipping nonfinite/subnormal arithmetic requires separate recovery.");
        return result;
    }
    internal static Sys4NativeClippedSprite Clip(Sys4NativeSourceRectangle rectangle,Sys4NativeSourceRectangle bounds,
        float x,float y,float z,bool expand,int offsetX,int offsetY)
    {
        var left=rectangle.Left;var top=rectangle.Top;
        if(left<bounds.Left)
        {
            var delta=Single(unchecked(bounds.Left-left));left=bounds.Left;
            x=Single((double)delta+x);y=Single((double)y+0d);z=Single((double)z+0d);
        }
        if(top<bounds.Top)
        {
            var delta=Single(unchecked(bounds.Top-top));top=bounds.Top;
            x=Single((double)x+0d);y=Single((double)delta+y);z=Single(0d+z);
        }
        var right=Math.Min(rectangle.Right,bounds.Right);var bottom=Math.Min(rectangle.Bottom,bounds.Bottom);
        if(expand){right=unchecked(right+2*offsetX);bottom=unchecked(bottom+2*offsetY);}
        return new Sys4NativeClippedSprite(new Sys4NativeSourceRectangle(left,top,right,bottom),x,y,z);
    }
}
}
