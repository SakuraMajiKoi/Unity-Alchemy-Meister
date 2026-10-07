using System;
namespace Kamidori.Scripting
{
//52080 global wrapper, not the per-glyph51340/51910 entry. Immutable setup result.
internal sealed class Sys4PreparedNativeGlobalFont
{
    private readonly byte[] packet;
    internal int NativeCallCount {get;}
    private Sys4PreparedNativeGlobalFont(byte[] packet,int calls){this.packet=packet;NativeCallCount=calls;}
    internal byte ReadByte(int offset)=>packet[offset];
    internal byte[] CopyRecord(){var raw=new byte[60];Buffer.BlockCopy(packet,0,raw,0,60);return raw;}
    internal byte[] CopyGeometry(){var gm=new byte[20];Buffer.BlockCopy(packet,288,gm,0,20);return gm;}
    internal static Sys4PreparedNativeGlobalFont Prepare(byte[] prior,int localSize,int requestedSize,int aspect,int displayAspectMode,
        int weight,int catalogIndex,int catalogPitch,uint callerReferenceBox,byte[] previousGeometry)
    {
        if(prior==null||prior.Length!=60||previousGeometry==null||previousGeometry.Length!=20)throw new ArgumentException("Explicit native global font/geometry records required.");
        var length=Array.IndexOf(prior,(byte)0,28,32)-28;
        if(length<=0||localSize<1||localSize>4096||requestedSize<1||requestedSize>4096||aspect<1||aspect>2||catalogIndex < -1||callerReferenceBox>4096)
            throw new NotSupportedException("Native global font calibration domain/error policy remains unrecovered.");
        var raw=new byte[336];Buffer.BlockCopy(prior,0,raw,0,60);Buffer.BlockCopy(previousGeometry,0,raw,288,20);Buffer.BlockCopy(previousGeometry,0,raw,308,20);
        var reference=new byte[60];Put(reference,0,-localSize);Put(reference,4,-(localSize/2));Put(reference,16,weight);reference[23]=1;
        var ms=new byte[]{0x82,0x6c,0x82,0x72,0x20,0x83,0x53,0x83,0x56,0x83,0x62,0x83,0x4e};Buffer.BlockCopy(ms,0,reference,28,ms.Length);
        var font=Sys4PreparedNativeFont.Prepare(reference,new[]{0x8c83u},new[]{0});var gm=font.GetGlyph(0x8c83,0).CopyMetrics();
        Buffer.BlockCopy(font.CopyTextMetrics(),0,raw,60,56);Buffer.BlockCopy(gm,0,raw,116,20);var calls=font.NativeCallCount;
        bool Same(byte[] face)=>prior.AsSpan(28,length).SequenceEqual(face);
        var special=Same(new byte[]{0x49,0x50,0x41,0x20,0x50,0x96,0xbe,0x92,0xa9})||Same(new byte[]{0x49,0x50,0x41,0x20,0x50,0x83,0x53,0x83,0x56,0x83,0x62,0x83,0x4e});
        if(displayAspectMode==0&&(catalogIndex<0||((catalogPitch&1)!=0&&!special)))
        {
            Put(raw,4,BitConverter.ToInt32(prior,0)/2);Buffer.BlockCopy(gm,0,raw,288,20);Put(raw,328,6);Put(raw,332,1);
        }
        else
        {
            var temporary=new byte[60];Put(temporary,0,-localSize);Put(temporary,16,weight);temporary[23]=1;Buffer.BlockCopy(prior,28,temporary,28,length);
            var helper=Sys4PreparedNativeFontAspect.Prepare(temporary,localSize,requestedSize,aspect,0x8c83,weight,catalogIndex,catalogPitch,callerReferenceBox,true,previousGeometry,previousGeometry);calls+=helper.NativeCallCount;
            var adjusted=helper.CopyRecord();Buffer.BlockCopy(adjusted,0,raw,0,8);
            //52080 returns only height/width and caller GM; retain original style/face bytes.
            for(var n=136;n<336;n++)raw[n]=helper.ReadByte(n);
        }
        return new Sys4PreparedNativeGlobalFont(raw,calls);
    }
    private static void Put(byte[] raw,int offset,int value){var v=unchecked((uint)value);for(var b=0;b<4;b++)raw[offset+b]=(byte)(v>>(8*b));}
}
}
