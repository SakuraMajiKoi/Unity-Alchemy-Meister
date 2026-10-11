using System;
using System.Runtime.CompilerServices;
namespace Kamidori.Scripting
{
//52320 primary/scaled/rotated/reference layout composed from verified native helpers.
internal sealed class Sys4PreparedNativeFontLayout:ISys4PreparedNativeFontLayout
{
    private readonly byte[] packet;
    internal int NativeCallCount {get;}
    private Sys4PreparedNativeFontLayout(byte[] packet,int calls){this.packet=packet;NativeCallCount=calls;}
    internal byte ReadByte(int offset)=>packet[offset];
    internal int Field(int index)=>BitConverter.ToInt32(packet,240+index*4);
    internal int ReadIntReferenceBox()=>BitConverter.ToInt32(packet,316);
    internal int ReferenceAscent=>BitConverter.ToInt32(packet,264);
    internal short ReferenceAdvance=>BitConverter.ToInt16(packet,332);
    internal short ReferenceCellIncY=>BitConverter.ToInt16(packet,334); //engine313EA.
    internal byte[] CopyRecord(int index)
    {
        if((uint)index>=4)throw new ArgumentOutOfRangeException(nameof(index));
        var raw=new byte[60];Buffer.BlockCopy(packet,index*60,raw,0,60);return raw;
    }
    byte[] ISys4PreparedNativeFontLayout.CopyRecord(int record)=>CopyRecord(record);
    [MethodImpl(MethodImplOptions.NoInlining)] private static float Product(float a,float b)=>(float)((double)a*b);
    [MethodImpl(MethodImplOptions.NoInlining)] private static float Half(float a)=>(float)((double)a+0.5);
    internal static Sys4PreparedNativeFontLayout Prepare(byte[] primary,byte[] rotated,int requestedSize,bool setSize,int sourceB61C,
        float scaleX,float scaleY,int displayAspectMode,int aspect,int weight,int catalogIndex,int catalogPitch)
    {
        if(aspect<0||aspect>2||requestedSize<1||requestedSize>4096||catalogIndex < -1)throw new NotSupportedException("Native bounded font layout/aspect/error policy remains unrecovered.");
        if(sourceB61C==0&&(!(scaleX>=1f/64&&scaleX<=64)||!(scaleY>=1f/64&&scaleY<=64)))throw new NotSupportedException("Native font layout scaling domain remains unrecovered.");
        var initial=Sys4PreparedNativeMode0FontLayout.Prepare(primary,rotated,requestedSize,setSize,1,1,1,displayAspectMode,0,Sys4NativeWindowPrecision.Single24);
        var p=initial.CopyRecord(0);var r=initial.CopyRecord(1);var reference=initial.CopyRecord(2);var output=new byte[356];
        var referenceFont=Sys4PreparedNativeFont.Prepare(reference,new[]{0x8c83u},new[]{0});var gm=referenceFont.GetGlyph(0x8c83,0).CopyMetrics();var current=(byte[])gm.Clone();var calls=referenceFont.NativeCallCount;
        var box=unchecked((uint)BitConverter.ToInt32(gm,0));
        Buffer.BlockCopy(referenceFont.CopyTextMetrics(),0,output,260,56);Buffer.BlockCopy(gm,0,output,316,20);
        if(aspect!=0)
        {
            var global=Sys4PreparedNativeGlobalFont.Prepare(p,requestedSize,requestedSize,aspect,displayAspectMode,weight,catalogIndex,catalogPitch,box,current);
            p=global.CopyRecord();current=global.CopyGeometry();calls+=global.NativeCallCount;
        }
        var scaled=(byte[])p.Clone();
        if(sourceB61C==0)
        {
            var height=checked((int)Half(Product(BitConverter.ToInt32(p,0),scaleY)));Put(scaled,0,height);Put(scaled,4,height/2);
            if(aspect!=0)
            {
                var localSize=checked((int)Half(Product(requestedSize,scaleY)));
                if(localSize<1||localSize>4096)throw new NotSupportedException("Native scaled calibration zero/unbounded local size policy remains unrecovered.");
                Put(scaled,4,0);
                var global=Sys4PreparedNativeGlobalFont.Prepare(scaled,localSize,requestedSize,aspect,displayAspectMode,weight,catalogIndex,catalogPitch,box,current);
                scaled=global.CopyRecord();current=global.CopyGeometry();calls+=global.NativeCallCount;
            }
            if(displayAspectMode==1&&scaleX!=scaleY)
                Put(scaled,4,checked((int)Product(Sys4NativeWindowPivot.DivideInteger24(BitConverter.ToInt32(scaled,4),scaleY),scaleX)));
        }
        Buffer.BlockCopy(p,0,output,0,60);Buffer.BlockCopy(r,0,output,60,60);Buffer.BlockCopy(reference,0,output,120,60);Buffer.BlockCopy(scaled,0,output,180,60);
        Put(output,240,BitConverter.ToInt32(p,4));Put(output,244,BitConverter.ToInt32(scaled,4));Put(output,248,BitConverter.ToInt32(scaled,0));
        var primaryExtent=BitConverter.ToInt32(p,0)/4-1;var rotatedExtent=Math.Abs(BitConverter.ToInt32(r,0)/4*4+4);
        Put(output,252,unchecked(primaryExtent*primaryExtent*16));Put(output,256,unchecked(rotatedExtent*rotatedExtent*4));Buffer.BlockCopy(current,0,output,336,20);
        return new Sys4PreparedNativeFontLayout(output,calls);
    }
    private static void Put(byte[] raw,int offset,int value){var v=unchecked((uint)value);for(var b=0;b<4;b++)raw[offset+b]=(byte)(v>>(8*b));}
}
}
