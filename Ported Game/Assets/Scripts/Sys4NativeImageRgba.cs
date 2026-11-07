#nullable enable
using System;
using System.Buffers.Binary;
using System.Security.Cryptography;
using Kamidori.Legacy;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
//Logical native32-bit pixels only. Unwritten/palette overrun allocation padding,
//16-bit conversion and alternate BMP semantics are not inferred.
internal sealed class Sys4NativeImageRgba
{
    internal readonly int Width,Height;internal readonly byte[] Pixels;internal readonly string SourceSha256;
    private Sys4NativeImageRgba(int width,int height,byte[] pixels,string sha){Width=width;Height=height;Pixels=pixels;SourceSha256=sha;}
    private static int I(byte[] data,int at)=>BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(at,4));
    private static int S(byte[] data,int at)=>BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(at,2));
    private static byte[] Section(byte[] data,ref int cursor)
    {
        if(cursor<0||cursor>data.Length-12)throw new ArgumentException("Truncated ACGF section.");
        var expanded=I(data,cursor);var duplicate=I(data,cursor+4);var stored=I(data,cursor+8);cursor+=12;
        if(expanded<0||expanded>0x1000000||expanded!=duplicate||stored<0||stored>data.Length-cursor)throw new ArgumentException("Invalid ACGF section sizes.");
        var bytes=stored==expanded?data.AsSpan(cursor,stored).ToArray():Lzss.Decompress(data.AsSpan(cursor,stored),expanded);cursor+=stored;return bytes;
    }
    internal static Sys4NativeImageRgba Decode(byte[] data,int nativeDisplayBits)
    {
        if(nativeDisplayBits!=32)throw new NotSupportedException("Native image preparation requires recovered32-bit display profile.");
        if(data==null)throw new ArgumentNullException(nameof(data));
        int width,height,bits,stride,paletteOffset=0,paletteCount=0;byte[] rgb;byte[]? alpha=null;byte[]? header=null;int rgbOffset=0;
        if(data.Length>=54&&data[0]=='B'&&data[1]=='M')
        {
            width=I(data,18);height=I(data,22);bits=S(data,28);
            if(I(data,14)!=40||I(data,10)!=54||width<=0||height<=0||S(data,26)!=1||I(data,30)!=0||bits is not (24 or 32))
                throw new NotSupportedException("Native standard positive BMP24/32 subset required.");
            stride=checked((checked(width*(bits/8))+3)&~3);rgb=data;rgbOffset=54;
        }
        else
        {
            if(!LegacyImageMetadata.IsAcgfContainer(data))throw new NotSupportedException("Native ACGF image subset required.");
            var type=I(data,4);var cursor=12;header=Section(data,ref cursor);rgb=Section(data,ref cursor);
            if(header.Length<56)throw new ArgumentException("Truncated ACGF bitmap header.");
            width=I(header,20);height=I(header,24);bits=S(header,30);
            if(width<=0||height<=0||bits is not (8 or 24)||I(header,32)!=0)throw new NotSupportedException("Native known ACGF8/24 subset required.");
            stride=checked((checked(width*(bits/8))+3)&~3);
            if(bits==8){paletteCount=I(header,48);if(paletteCount==0)paletteCount=256;paletteOffset=56;
                if(paletteCount<1||paletteCount>256||header.Length<checked(paletteOffset+4*paletteCount))throw new ArgumentException("Invalid ACGF palette.");}
            if(type==2)
            {
                if(cursor>data.Length-24||data[cursor]!='A'||data[cursor+1]!='C'||data[cursor+2]!='I'||data[cursor+3]!='F')throw new ArgumentException("Missing native ACGF alpha header.");
                if(I(data,cursor+4) is not (1 or 2)||I(data,cursor+8)!=0||I(data,cursor+12)!=checked(width*height)||I(data,cursor+16)!=width||I(data,cursor+20)!=height)
                    throw new NotSupportedException("Native ACIF type/flags/size/dimensions subset required.");
                cursor+=24;alpha=Section(data,ref cursor);if(alpha.Length<checked(width*height))throw new ArgumentException("Truncated ACGF alpha plane.");
            }
        }
        if(rgb.Length-rgbOffset<checked(stride*height))throw new ArgumentException("Truncated native RGB plane.");
        var pixels=new byte[checked(checked(width*height)*4)];
        for(var y=0;y<height;y++)for(var x=0;x<width;x++)
        {
            var from=rgbOffset+(height-1-y)*stride+x*(bits/8);var to=(y*width+x)*4;
            if(bits==8)
            {
                var index=rgb[from];if(index>=paletteCount)throw new NotSupportedException("Palette index outside captured initialized entries.");var entry=paletteOffset+4*index;
                pixels[to]=header![entry+2];pixels[to+1]=header[entry+1];pixels[to+2]=header[entry];
            }
            else{pixels[to]=rgb[from+2];pixels[to+1]=rgb[from+1];pixels[to+2]=rgb[from];}
            pixels[to+3]=alpha!=null?alpha[y*width+x]:bits==32?rgb[from+3]:(byte)255;
        }
        string sha256;using(var sha=SHA256.Create())sha256=BitConverter.ToString(sha.ComputeHash(data)).Replace("-","");
        return new Sys4NativeImageRgba(width,height,pixels,sha256);
    }
    internal byte[] WithColorKey(uint packedKey)
    {
        var result=(byte[])Pixels.Clone();
        // A zero ARGB match already has four zero bytes. Preserve the fresh
        // independent result but avoid a scan which cannot change any byte.
        if(packedKey==0)return result;
        for(var n=0;n<result.Length;n+=4)
        {
            var argb=((uint)result[n+3]<<24)|((uint)result[n]<<16)|((uint)result[n+1]<<8)|result[n+2];
            if(argb==packedKey){result[n]=result[n+1]=result[n+2]=result[n+3]=0;}
        }
        return result;
    }
}
}
