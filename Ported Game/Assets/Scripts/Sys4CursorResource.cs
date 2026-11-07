#nullable enable
using System;

namespace Kamidori.Runtime
{
// 666 Windows CUR resource (0x086 sources, e.g. FIELD drag cursor 17475: one 32x32 image, hotspot (16,14)). Directory: reserved 0, type 2, count;
// entry: width, height, colors, reserved, hotspot x/y, byte length, offset. Image: BITMAPINFOHEADER with doubled height (XOR + AND masks), palette for
// <=8 bpp, bottom-up rows padded to 4 bytes; the AND mask sets transparency. Only these documented forms decode; anything else fails closed.
// Native API scaling/visibility (LoadCursor/SetCursor) is not modelled: this yields the authored pixels and hotspot for the host presenter only.
internal sealed class Sys4CursorResource
{
    internal readonly int Width,Height,HotspotX,HotspotY;
    internal readonly byte[] Rgba; // top-down RGBA32
    private Sys4CursorResource(int w,int h,int hx,int hy,byte[] rgba){Width=w;Height=h;HotspotX=hx;HotspotY=hy;Rgba=rgba;}
    private static void Require(bool ok,string why){if(!ok)throw new FormatException("CUR resource: "+why);}
    private static int U16(byte[] b,int at)=>b[at]|b[at+1]<<8;
    private static int S32(byte[] b,int at)=>b[at]|b[at+1]<<8|b[at+2]<<16|b[at+3]<<24;

    internal static bool IsCursor(byte[] b)=>b.Length>=22&&U16(b,0)==0&&U16(b,2)==2&&U16(b,4)>=1;

    internal static Sys4CursorResource Decode(byte[] b)
    {
        Require(IsCursor(b),"cursor directory");
        Require(U16(b,4)==1,"single image");
        int hx=U16(b,10),hy=U16(b,12),length=S32(b,14),offset=S32(b,18);
        Require(offset>=22&&length>=40&&(long)offset+length<=b.Length,"image bounds");
        Require(S32(b,offset)==40,"BITMAPINFOHEADER");
        int w=S32(b,offset+4),h2=S32(b,offset+8),planes=U16(b,offset+12),bpp=U16(b,offset+14),compression=S32(b,offset+16);
        Require(w>0&&w<=256&&h2>0&&h2%2==0&&h2/2<=256&&planes==1&&compression==0,"uncompressed bottom-up XOR/AND image");
        int h=h2/2;
        Require(bpp is 1 or 4 or 8 or 32,"supported bit depth");
        int colors=S32(b,offset+32);if(bpp<=8&&colors==0)colors=1<<bpp;
        int palette=offset+40,pixels=palette+(bpp<=8?colors*4:0);
        int xorStride=(w*bpp+31)/32*4,andStride=(w+31)/32*4,andStart=pixels+xorStride*h;
        Require(andStart+andStride*h<=offset+length,"XOR/AND masks within the image");
        var rgba=new byte[w*h*4];
        for(var y=0;y<h;y++)
        {
            int row=pixels+(h-1-y)*xorStride,mask=andStart+(h-1-y)*andStride;
            for(var x=0;x<w;x++)
            {
                byte r,g,bl,a;
                if(bpp==32){int p=row+x*4;bl=b[p];g=b[p+1];r=b[p+2];a=b[p+3];}
                else
                {
                    int bit=x*bpp,value=(b[row+bit/8]>>(8-bpp-bit%8))&((1<<bpp)-1);
                    Require(value<colors,"palette index");int p=palette+value*4;bl=b[p];g=b[p+1];r=b[p+2];
                    a=((b[mask+x/8]>>(7-x%8))&1)!=0?(byte)0:(byte)255;
                }
                var o=(y*w+x)*4;rgba[o]=r;rgba[o+1]=g;rgba[o+2]=bl;rgba[o+3]=a;
            }
        }
        Require(hx<w&&hy<h,"hotspot inside the image");
        return new Sys4CursorResource(w,h,hx,hy,rgba);
    }
}
}
