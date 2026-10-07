using System;
using System.Runtime.CompilerServices;
namespace Kamidori.Scripting
{
internal interface ISys4PreparedNativeFontLayout
{
    byte[] CopyRecord(int record);
}
// Immutable preparation of proven163D0/52320 mode0 record arithmetic only.
// GDI handles/metrics/cache retirement are separate owned rebuild producers.
internal sealed class Sys4PreparedNativeMode0FontLayout:ISys4PreparedNativeFontLayout
{
    private readonly byte[] records;
    internal int Native35588 { get; }
    internal int Native3558C { get; }
    internal int Native35590 { get; }
    internal int PrimaryBufferBytes { get; }
    internal int RotatedBufferBytes { get; }
    private Sys4PreparedNativeMode0FontLayout(byte[] records,int primaryBytes,int rotatedBytes)
    {
        this.records=records;Native35588=Word(0,4);Native3558C=Word(3,4);Native35590=Word(3,0);
        PrimaryBufferBytes=primaryBytes;RotatedBufferBytes=rotatedBytes;
    }
    internal int Word(int record,int offset)
    {
        if((uint)record>=4||(uint)offset>56||(offset&3)!=0)throw new ArgumentOutOfRangeException();
        return BitConverter.ToInt32(records,record*60+offset);
    }
    internal byte ReadByte(int offset)=>records[offset];
    internal byte[] CopyRecord(int record)
    {
        if((uint)record>=4)throw new ArgumentOutOfRangeException(nameof(record));
        var copy=new byte[60];Buffer.BlockCopy(records,record*60,copy,0,60);return copy;
    }
    byte[] ISys4PreparedNativeFontLayout.CopyRecord(int record)=>CopyRecord(record);
    private static void Put(byte[] bytes,int offset,int value)
    {var raw=unchecked((uint)value);for(var n=0;n<4;n++)bytes[offset+n]=(byte)(raw>>(n*8));}
    [MethodImpl(MethodImplOptions.NoInlining)] private static float Multiply24(float x,float y)=>(float)((double)x*y);
    [MethodImpl(MethodImplOptions.NoInlining)] private static float Half24(float x)=>(float)((double)x+0.5);
    private static bool FaceValid(byte[] raw)=>raw!=null&&raw.Length==60&&raw[28]!=0&&raw[28]!=(byte)'@'&&Array.IndexOf(raw,(byte)0,28,32)>=0;
    internal static Sys4PreparedNativeMode0FontLayout Prepare(byte[] primary,byte[] rotated,int requestedSize,bool setSize,
        int sourceB61C,float native355E0,float native355E4,int displayAspectMode,int native313D0,Sys4NativeWindowPrecision precision)
    {
        if(precision!=Sys4NativeWindowPrecision.Single24||native313D0!=0||Math.Abs((long)requestedSize)>4096||!FaceValid(primary)||rotated==null||rotated.Length!=60)
            throw new NotSupportedException("Native font layout requires captured nonvertical mode0/60-byte records/bounded size/single24.");
        if(sourceB61C==0&&(!(native355E0>=1f/64&&native355E0<=64)||!(native355E4>=1f/64&&native355E4<=64)))
            throw new NotSupportedException("Native exceptional font scaling remains unrecovered.");
        var result=new byte[240];Buffer.BlockCopy(primary,0,result,0,60);Buffer.BlockCopy(rotated,0,result,60,60);
        var height=-requestedSize;
        if(setSize){Put(result,4,-(requestedSize/2));Put(result,64,-(requestedSize/2));}
        Put(result,0,height);Put(result,60,height); //52320 preserves widths but resets both heights.
        Put(result,120,height);Put(result,124,-(requestedSize/2));Put(result,136,WordFrom(primary,16));
        result[143]=1; //DEFAULT_CHARSET at LOGFONTA byte23; all other reference flags/orientation zero.
        //0057D0D4 CP932 MS Gothic family, read-only verified native metadata.
        byte[] referenceFace={0x82,0x6c,0x82,0x72,0x20,0x83,0x53,0x83,0x56,0x83,0x62,0x83,0x4e};
        Buffer.BlockCopy(referenceFace,0,result,148,referenceFace.Length);
        Buffer.BlockCopy(result,0,result,180,60);
        if(sourceB61C==0)
        {
            var scaledHeight=(int)Half24(Multiply24(height,native355E4));
            var width=scaledHeight/2;
            if(displayAspectMode==1&&native355E0!=native355E4)
                width=(int)Multiply24(Sys4NativeWindowPivot.DivideInteger24(width,native355E4),native355E0);
            Put(result,180,scaledHeight);Put(result,184,width);
        }
        var primaryExtent=height/4-1;var rotatedExtent=Math.Abs(height/4*4+4);
        return new Sys4PreparedNativeMode0FontLayout(result,unchecked(primaryExtent*primaryExtent*16),unchecked(rotatedExtent*rotatedExtent*4));
    }
    private static int WordFrom(byte[] bytes,int offset)=>BitConverter.ToInt32(bytes,offset);
}
}
