#nullable enable
using System;
using System.Runtime.CompilerServices;
namespace Kamidori.Scripting
{
internal readonly struct Sys4NativeSpritePositionWords
{
    internal readonly uint X,Y,Z;
    internal Sys4NativeSpritePositionWords(uint x,uint y,uint z){X=x;Y=y;Z=z;}
}
//47DAC0 null-center position policy; captured window facts required.
internal static class Sys4NativeSpritePosition
{
    private static void Require(float value)
    {var bits=unchecked((uint)BitConverter.SingleToInt32Bits(value))&0x7fffffff;if(bits>=0x7f800000||bits!=0&&bits<0x800000)throw new NotSupportedException("Sprite position arithmetic outside prepared normal domain.");}
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float Single(double value){var result=(float)value;Require(result);return result;}
    private static float Scale(float value,float factor)
    {
        Require(value);Require(factor);
        //00574620 is +0.5;557C30 truncates after the separately rounded FMUL/FADD.
        var biased=Single((double)Single((double)value*factor)+.5d);
        if((double)biased<int.MinValue||(double)biased>int.MaxValue)throw new NotSupportedException("Sprite integer conversion requires proved signed32 domain.");
        return Single((int)biased);
    }
    private static uint Raw(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
    internal static Sys4NativeSpritePositionWords AdjustNoCenter(uint rawX,uint rawY,uint rawZ,int source,int outer,int selected,Sys4NativeWindowGeometry window)
    {
        if(outer!=0)return new Sys4NativeSpritePositionWords(rawX,rawY,rawZ);
        var special=source>=20&&source<30;
        if(selected>=0&&selected!=38&&!special)return new Sys4NativeSpritePositionWords(rawX,rawY,rawZ);
        var x=BitConverter.Int32BitsToSingle(unchecked((int)rawX));var y=BitConverter.Int32BitsToSingle(unchecked((int)rawY));
        if(selected>=0&&selected!=38)
        {
            if(special){x=Scale(x,window.Flag488!=0?1f:window.Factor4E0);y=Scale(y,window.Flag488!=0?1f:window.Factor4E4);}
            return new Sys4NativeSpritePositionWords(Raw(x),Raw(y),rawZ);
        }
        float ox=0,oy=0;
        if(window.Mode48C!=1||selected>=0)
        {
            var ix=window.Flag488!=0?0:window.Offset490;var iy=window.Flag488!=0?0:window.Offset494;
            if(special)
            {x=Scale(x,window.Flag488!=0?1f:window.Factor4E0);y=Scale(y,window.Flag488!=0?1f:window.Factor4E4);ox=Single(ix);oy=Single(iy);}
            else if(window.Flag488==0)
            {ox=Sys4NativeWindowPivot.DivideInteger24(ix,window.Factor4E0);oy=Sys4NativeWindowPivot.DivideInteger24(iy,window.Factor4E4);}
        }
        Require(x);Require(y);return new Sys4NativeSpritePositionWords(Raw(Single((double)x+ox)),Raw(Single((double)y+oy)),rawZ);
    }
}
}
