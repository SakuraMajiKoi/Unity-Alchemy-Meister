#nullable enable
using System;
using System.Runtime.CompilerServices;
namespace Kamidori.Scripting
{
//No-center Sprite.Draw/Begin16 numeric geometry. Required actual texture/viewport facts.
internal sealed class Sys4NativeSpriteGeometry
{
    private readonly float inverseWidth,inverseHeight;
    internal Sys4NativeSpriteGeometry(int textureWidth,int textureHeight)
    {
        RequireSize(textureWidth);RequireSize(textureHeight);
        inverseWidth=Sys4NativeQueueProgress.Divide24(1f,textureWidth);
        inverseHeight=Sys4NativeQueueProgress.Divide24(1f,textureHeight);
    }
    internal uint InverseWidthWord=>Raw(inverseWidth);
    internal uint InverseHeightWord=>Raw(inverseHeight);
    private static void RequireSize(int value)
    {if(value<1||value>16777216)throw new NotSupportedException("Native sprite dimension outside exact24 positive domain.");}
    private static void RequireCoordinate(int value)
    {if(value<-16777216||value>16777216)throw new NotSupportedException("Native sprite coordinate outside exact24 integer domain.");}
    private static uint Raw(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float Single(double value)
    {
        var result=BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits((float)value));
        var bits=unchecked((uint)BitConverter.SingleToInt32Bits(result))&0x7fffffff;
        if(bits>=0x7f800000||bits!=0&&bits<0x800000)
            throw new NotSupportedException("Native sprite quad nonfinite/subnormal arithmetic requires separate recovery.");
        return result;
    }
    private static float Add(float a,float b)=>Single((double)a+b);
    private static float Multiply(float a,float b)=>Single((double)a*b);
    internal void FillQuadNoCenter(uint[] output,int offset,Sys4NativeSourceRectangle rectangle,float x,float y,float z,uint argb)
    {
        if(output==null||offset<0||offset>output.Length-24)throw new ArgumentException("Native quad requires24 prepared output words.");
        RequireCoordinate(rectangle.Left);RequireCoordinate(rectangle.Top);RequireCoordinate(rectangle.Right);RequireCoordinate(rectangle.Bottom);
        Single(x);Single(y);Single(z);
        var width=Single(unchecked(rectangle.Right-rectangle.Left));var height=Single(unchecked(rectangle.Bottom-rectangle.Top));
        var right=Add(x,width);var bottom=Add(y,height);
        var u0=Single((double)rectangle.Left*inverseWidth);var u1=Single((double)rectangle.Right*inverseWidth);
        var v0=Single((double)rectangle.Top*inverseHeight);var v1=Single((double)rectangle.Bottom*inverseHeight);
        for(var corner=0;corner<4;corner++)
        {
            var at=offset+6*corner;var horizontal=corner>=2;var vertical=(corner&1)!=0;
            output[at]=Raw(horizontal?right:x);output[at+1]=Raw(vertical?bottom:y);output[at+2]=Raw(z);
            output[at+3]=argb;output[at+4]=Raw(horizontal?u1:u0);output[at+5]=Raw(vertical?v1:v0);
        }
    }
    internal static void ProjectionForBegin16(uint[] output,int viewportX,int viewportY,int width,int height)
    {
        if(output==null||output.Length!=16)throw new ArgumentException("Native projection requires16 prepared words.");
        RequireSize(width);RequireSize(height);RequireCoordinate(viewportX);RequireCoordinate(viewportY);
        if(viewportX<0||viewportY<0)throw new NotSupportedException("Native viewport origin requires unsigned domain.");
        var inverseX=Sys4NativeQueueProgress.Divide24(1f,width);var inverseY=Sys4NativeQueueProgress.Divide24(1f,height);
        var xx=Add(inverseX,inverseX);var yy=Multiply(inverseY,-2f);
        var tx=Single((double)Single((double)Multiply(Single((double)viewportX*inverseX),-2f)-inverseX)-1f);
        var ty=Add(Multiply(Add(Add(Single(viewportY),Single(viewportY)),1f),inverseY),1f);
        Array.Clear(output,0,16);output[0]=Raw(xx);output[5]=Raw(yy);output[10]=output[15]=0x3f800000u;
        output[12]=Raw(tx);output[13]=Raw(ty);
    }
}
}
