#nullable enable
using System;
using System.Runtime.InteropServices;
namespace Kamidori.Scripting
{
[StructLayout(LayoutKind.Sequential,Pack=4)]
internal readonly struct Sys4NativeGlyphPacket
{
    internal readonly int Format,Stride,Width,Height,OriginX,OriginY,X,BaselineY,Left,Top,Right,Bottom;
    internal Sys4NativeGlyphPacket(int format,int stride,int width,int height,int originX,int originY,int x,int baselineY,Sys4NativeSourceRectangle bounds)
    {Format=format;Stride=stride;Width=width;Height=height;OriginX=originX;OriginY=originY;X=x;BaselineY=baselineY;Left=bounds.Left;Top=bounds.Top;Right=bounds.Right;Bottom=bounds.Bottom;}
}
//45CFF0 native32-bit logical RGBA. Required GDI bitmap format/metrics/bounds;
//font selection/55C/B610 ownership and16-bit output remain separate.
internal static class Sys4NativeGlyphRaster
{
    internal static uint BlendRgba(uint existing,uint colorRef,int coverage)
    {
        if((uint)coverage>255)throw new ArgumentOutOfRangeException(nameof(coverage));
        if(coverage==0)return existing;
        var oldAlpha=(int)(existing>>24);var alpha=Math.Max(oldAlpha,coverage);var result=(uint)alpha<<24;
        for(var shift=0;shift<24;shift+=8)
        {
            var value=(int)((colorRef>>shift)&255);
            if(coverage!=255&&oldAlpha!=0)value=(((int)((existing>>shift)&255)*(255-coverage))+value*coverage)/255;
            result|=(uint)value<<shift;
        }
        return result;
    }
    internal static void Draw(byte[] rgba,int width,int height,Sys4NativeSourceRectangle bounds,
        int glyphWidth,int glyphHeight,int glyphOriginX,int glyphOriginY,int originX,int baselineY,int format,int stride,byte[] bitmap,uint colorRef)
    {
        if(rgba==null||bitmap==null||width<=0||height<=0||(long)width*height*4!=rgba.Length||glyphWidth<0||glyphHeight<0||
            bounds.Left<0||bounds.Top<0||bounds.Right>width||bounds.Bottom>height)
            throw new ArgumentException("Native glyph requires captured logical dimensions/source bounds.");
        if(format!=1&&format!=5&&format!=6)throw new NotSupportedException("Native glyph bitmap format remains required.");
        var rowBytes=format==1?((long)glyphWidth+7)/8:glyphWidth;
        if(stride<rowBytes||(long)stride*glyphHeight>bitmap.Length)throw new ArgumentException("Native glyph bitmap stride/bytes incomplete.");
        //Check complete packet before writes, including offscreen coverage.
        if(format!=1)for(var row=0;row<glyphHeight;row++)for(var column=0;column<glyphWidth;column++)
            if(bitmap[row*stride+column]>(format==6?64:16))throw new NotSupportedException("Glyph coverage exceeds captured GDI format domain.");
        for(var row=0;row<glyphHeight;row++)for(var column=0;column<glyphWidth;column++)
        {
            var coverage=format==1?((bitmap[row*stride+column/8]>>(7-column%8))&1)*255:bitmap[row*stride+column]*255/(format==6?65:17);
            if(coverage==0)continue;
            var x=unchecked(originX+glyphOriginX+column);var y=unchecked(baselineY-glyphOriginY+row);
            if(x<bounds.Left||x>=bounds.Right||y<bounds.Top||y>=bounds.Bottom)continue;
            var at=(y*width+x)*4;var existing=(uint)rgba[at]|((uint)rgba[at+1]<<8)|((uint)rgba[at+2]<<16)|((uint)rgba[at+3]<<24);
            var pixel=BlendRgba(existing,colorRef,coverage);rgba[at]=(byte)pixel;rgba[at+1]=(byte)(pixel>>8);rgba[at+2]=(byte)(pixel>>16);rgba[at+3]=(byte)(pixel>>24);
        }
    }
}
}
