#nullable enable
using System;
using System.Buffers.Binary;
using System.Runtime.InteropServices;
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
    // 963: the size and file identity of an image that is still to be decoded are unknown to a setup plan.
    internal static readonly Sys4NativeImageRgba Deferred963=new Sys4NativeImageRgba(0,0,Array.Empty<byte>(),"");
    private static byte[] Section(byte[] data,ref int cursor,Sys4ImageBuffers963? buffers,out int expanded)
    {
        if(cursor<0||cursor>data.Length-12)throw new ArgumentException("Truncated ACGF section.");
        expanded=I(data,cursor);var duplicate=I(data,cursor+4);var stored=I(data,cursor+8);cursor+=12;
        if(expanded<0||expanded>0x1000000||expanded!=duplicate||stored<0||stored>data.Length-cursor)throw new ArgumentException("Invalid ACGF section sizes.");
        var bytes=buffers==null?new byte[expanded]:buffers.Rent(expanded);
        if(stored==expanded)Buffer.BlockCopy(data,cursor,bytes,0,stored);else Lzss.Decompress(data.AsSpan(cursor,stored),bytes,expanded);
        cursor+=stored;return bytes;
    }
    // 963: every load prepares the same scene images. Decoded pixels are immutable and kept for the process, bounded, under
    // the exact file entry with its length and write time. The caller's admission and exclusion checks come before this.
    private const long KeptBound963=256L<<20;private static long keptBytes963;
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<(string,long,int,long,long),Sys4NativeImageRgba> kept963=new();
    internal static long KeptBytes963=>System.Threading.Interlocked.Read(ref keptBytes963);
    internal static bool DiagnosticOriginal963;
    internal static void ForgetKept963(){kept963.Clear();System.Threading.Interlocked.Exchange(ref keptBytes963,0);}
    internal static Sys4NativeImageRgba DecodeKept963(VfsEntry entry,int nativeDisplayBits)
    {
        if(nativeDisplayBits!=32||DiagnosticOriginal963||VfsEntry.DiagnosticReadObserver850!=null||entry.Identity963 is not {} key)return Decode(entry.ReadAllBytes(),nativeDisplayBits);
        if(kept963.TryGetValue(key,out var known))return known;
        var image=Decode(entry.ReadAllBytes(),nativeDisplayBits);
        if(System.Threading.Interlocked.Add(ref keptBytes963,image.Pixels.Length)<=KeptBound963&&kept963.TryAdd(key,image))return image;
        System.Threading.Interlocked.Add(ref keptBytes963,-image.Pixels.Length);return image;
    }
    // buffers: optional reuse of the working arrays and of the pixel array, which may then be larger than the image; the caller returns it after its upload.
    internal static Sys4NativeImageRgba Decode(byte[] data,int nativeDisplayBits,Sys4ImageBuffers963? buffers=null)
    {
        if(nativeDisplayBits!=32)throw new NotSupportedException("Native image preparation requires recovered32-bit display profile.");
        if(data==null)throw new ArgumentNullException(nameof(data));
        int width,height,bits,stride,paletteOffset=0,paletteCount=0;byte[] rgb;byte[]? alpha=null;byte[]? header=null;int rgbOffset=0,rgbLength;
        if(data.Length>=54&&data[0]=='B'&&data[1]=='M')
        {
            width=I(data,18);height=I(data,22);bits=S(data,28);
            if(I(data,14)!=40||I(data,10)!=54||width<=0||height<=0||S(data,26)!=1||I(data,30)!=0||bits is not (24 or 32))
                throw new NotSupportedException("Native standard positive BMP24/32 subset required.");
            stride=checked((checked(width*(bits/8))+3)&~3);rgb=data;rgbOffset=54;rgbLength=data.Length;
        }
        else
        {
            if(!LegacyImageMetadata.IsAcgfContainer(data))throw new NotSupportedException("Native ACGF image subset required.");
            var type=I(data,4);var cursor=12;header=Section(data,ref cursor,null,out _);rgb=Section(data,ref cursor,buffers,out rgbLength);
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
                cursor+=24;alpha=Section(data,ref cursor,buffers,out int alphaLength);if(alphaLength<checked(width*height))throw new ArgumentException("Truncated ACGF alpha plane.");
            }
        }
        if(rgbLength-rgbOffset<checked(stride*height))throw new ArgumentException("Truncated native RGB plane.");
        int size=checked(checked(width*height)*4);var pixels=buffers==null?new byte[size]:buffers.Rent(size);
        // One 32-bit store for each pixel: red, green, blue, alpha from the lowest byte.
        if(!BitConverter.IsLittleEndian)throw new PlatformNotSupportedException();
        var target=MemoryMarshal.Cast<byte,uint>(new Span<byte>(pixels,0,size));
        if(bits==8)
        {
            var colors=new uint[paletteCount];
            for(var n=0;n<paletteCount;n++)colors[n]=(uint)(header![paletteOffset+4*n+2]|header[paletteOffset+4*n+1]<<8|header[paletteOffset+4*n]<<16);
            for(int y=0,to=0;y<height;y++)
                for(int from=rgbOffset+(height-1-y)*stride,end=to+width;to<end;to++,from++)
                {
                    int index=rgb[from];
                    if(index>=paletteCount)throw new NotSupportedException("Palette index outside captured initialized entries.");
                    target[to]=colors[index]|(alpha!=null?(uint)alpha[to]<<24:0xFF000000u);
                }
        }
        else
        {
            for(int y=0,to=0;y<height;y++)
            {
                int from=rgbOffset+(height-1-y)*stride,end=to+width;
                if(alpha!=null)for(;to<end;to++,from+=3)target[to]=(uint)(rgb[from+2]|rgb[from+1]<<8|rgb[from]<<16|alpha[to]<<24);
                else if(bits==32)for(;to<end;to++,from+=4)target[to]=(uint)(rgb[from+2]|rgb[from+1]<<8|rgb[from]<<16|rgb[from+3]<<24);
                else for(;to<end;to++,from+=3)target[to]=(uint)(rgb[from+2]|rgb[from+1]<<8|rgb[from]<<16)|0xFF000000u;
            }
        }
        if(buffers!=null){if(!ReferenceEquals(rgb,data))buffers.Return(rgb);if(alpha!=null)buffers.Return(alpha);}
        string sha256=BitConverter.ToString(Sys4Sha256Bytes961.Hash(data)).Replace("-","");
        return new Sys4NativeImageRgba(width,height,pixels,sha256);
    }
    internal byte[] WithColorKey(uint packedKey)
    {
        var result=(byte[])Pixels.Clone();
        // A zero ARGB match already has four zero bytes. Preserve the fresh
        // independent result but avoid a scan which cannot change any byte.
        if(packedKey==0)return result;
        ApplyColorKey963(result,result.Length,packedKey);return result;
    }
    internal static void ApplyColorKey963(byte[] result,int length,uint packedKey)
    {
        for(var n=0;n<length;n+=4)
        {
            var argb=((uint)result[n+3]<<24)|((uint)result[n]<<16)|((uint)result[n+1]<<8)|result[n+2];
            if(argb==packedKey){result[n]=result[n+1]=result[n+2]=result[n+3]=0;}
        }
    }
}
}
