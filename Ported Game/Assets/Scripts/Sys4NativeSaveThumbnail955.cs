#nullable enable
using System;
namespace Kamidori.Scripting
{
// Pixels -> bytes of a numbered slot's SAVEnn.STH. Pure: no files, clock, device
// or VM; every method may run on the writer's worker thread. Pixels are top-down
// RGBA. Evidence: Doc/Game Systems/NativeSaveThumbnail955.md.
internal static class Sys4NativeSaveThumbnail955
{
    internal const int SourceWidth=1024,SourceHeight=576,Width=384,Height=216;
    internal const int SourceBytes=SourceWidth*SourceHeight*4,PixelBytes=Width*Height*4;
    private const int RowBytes=Width*3,HeaderBytes=54; //1152 bytes per row: BMP row padding is never needed.
    internal const int FileBytes=HeaderBytes+RowBytes*Height;
    // All 331 genuine files carry these 54 bytes: bfSize is the file size minus
    // the 14-byte file header, biSizeImage and the resolution fields are 0.
    private static readonly byte[] header=
    {
        0x42,0x4d,0x28,0xcc,0x03,0,0,0,0,0,0x36,0,0,0,
        0x28,0,0,0,0x80,0x01,0,0,0xd8,0,0,0,1,0,0x18,0,
        0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0
    };
    internal static byte[] Encode(ReadOnlySpan<byte> rgba)
    {
        if(rgba.Length!=PixelBytes)throw new ArgumentException("STH encoding requires one 384x216 RGBA picture.");
        var file=new byte[FileBytes];header.CopyTo(file,0);
        for(int y=0;y<Height;y++)
        {
            int from=y*Width*4,to=HeaderBytes+(Height-1-y)*RowBytes; //Bottom row first, BGR.
            for(int x=0;x<Width;x++,from+=4,to+=3){file[to]=rgba[from+2];file[to+1]=rgba[from+1];file[to+2]=rgba[from];}
        }
        return file;
    }
    // Accepts only the exact genuine layout; alpha is not stored and reads as 255.
    internal static byte[] Decode(ReadOnlySpan<byte> file)
    {
        if(file.Length!=FileBytes||!file.Slice(0,HeaderBytes).SequenceEqual(header))throw new NotSupportedException("STH bytes differ from the one genuine Kamidori layout.");
        var rgba=new byte[PixelBytes];
        for(int y=0;y<Height;y++)
        {
            int to=y*Width*4,from=HeaderBytes+(Height-1-y)*RowBytes;
            for(int x=0;x<Width;x++,from+=3,to+=4){rgba[to]=file[from+2];rgba[to+1]=file[from+1];rgba[to+2]=file[from];rgba[to+3]=255;}
        }
        return rgba;
    }
    internal static byte[] BlackFile(){var file=new byte[FileBytes];header.CopyTo(file,0);return file;}

    private sealed class Axis
    {
        internal readonly int[] First,Count;internal readonly float[] Weights; //Four per output pixel.
        internal Axis(int source,int target)
        {
            First=new int[target];Count=new int[target];Weights=new float[target*4];
            for(int n=0;n<target;n++)
            {
                float start=(float)((float)(n*source)/(float)target),end=(float)((float)((n+1)*source)/(float)target);
                int first=First[n]=(int)start,count=0;
                for(int k=first;k<end;k++)Weights[n*4+count++]=(float)((k+1<end?(float)(k+1):end)-(k>start?(float)k:start));
                Count[n]=count;
            }
        }
    }
    private static readonly Axis columns=new Axis(SourceWidth,Width),rows=new Axis(SourceHeight,Height);
    // Opcode 0x32 at SAVE@2F14, surface 2 to surface 195. The native scaler
    // 00483410 has no listing. This order of single-precision operations is
    // recovered from genuine pictures: it reproduces every channel value of the
    // matched saves, including all exact halves. Do not reorder it, widen it to
    // double or drop a cast (Unity's Mono may keep wider intermediates).
    internal static byte[] Shrink(ReadOnlySpan<byte> source)
    {
        if(source.Length!=SourceBytes)throw new ArgumentException("SAVE picture shrink requires one 1024x576 RGBA picture.");
        var output=new byte[PixelBytes];
        for(int y=0,to=0;y<Height;y++)for(int x=0;x<Width;x++,to+=4)
        {
            float red=0,green=0,blue=0,total=0;
            for(int j=0;j<rows.Count[y];j++)
            {
                float vertical=rows.Weights[y*4+j];int from=((rows.First[y]+j)*SourceWidth+columns.First[x])*4;
                for(int i=0;i<columns.Count[x];i++,from+=4)
                {
                    float weight=(float)(columns.Weights[x*4+i]*vertical);
                    red=(float)(red+(float)(source[from]*weight));green=(float)(green+(float)(source[from+1]*weight));
                    blue=(float)(blue+(float)(source[from+2]*weight));total=(float)(total+weight);
                }
            }
            output[to]=Round(red,total);output[to+1]=Round(green,total);output[to+2]=Round(blue,total);output[to+3]=255;
        }
        return output;
    }
    private static byte Round(float sum,float total){float mean=(float)(sum/total);return (byte)(int)(float)(mean+0.5f);}
}
}
