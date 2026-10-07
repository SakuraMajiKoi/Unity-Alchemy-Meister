using System;
namespace Kamidori.Scripting
{
// 58C10 record/scalar boundary immediately before52320. No GDI or vector ownership claim.
internal sealed class Sys4PreparedNativeFontBootstrap
{
    private readonly byte[] packet;
    private Sys4PreparedNativeFontBootstrap(byte[] packet){this.packet=packet;}
    internal byte ReadByte(int offset)=>packet[offset];
    internal int Scalar(int index)=>BitConverter.ToInt32(packet,240+index*4);
    internal byte[] CopyRecord(int index)
    {
        if((uint)index>=4)throw new ArgumentOutOfRangeException(nameof(index));
        var raw=new byte[60];Buffer.BlockCopy(packet,index*60,raw,0,60);return raw;
    }
    internal static Sys4PreparedNativeFontBootstrap Prepare(byte[] previousPrimary,byte[] ansiFace)
    {
        if(previousPrimary==null||previousPrimary.Length!=60)throw new ArgumentException("Explicit preceding60-byte primary record required.");
        if(ansiFace==null||ansiFace.Length<1||ansiFace.Length>30||Array.IndexOf(ansiFace,(byte)0)>=0)
            throw new NotSupportedException("Native bootstrap face/error policy outside bounded nonempty30-byte ANSI domain.");
        var raw=new byte[272];Buffer.BlockCopy(previousPrimary,0,raw,0,60);Array.Clear(raw,0,28);
        void Word(int at,int value){var v=unchecked((uint)value);for(var b=0;b<4;b++)raw[at+b]=(byte)(v>>(8*b));}
        void Face(int at,byte[] face){Buffer.BlockCopy(face,0,raw,at,face.Length);raw[at+face.Length]=0;}
        Word(0,-24);Word(4,-12);raw[23]=1;Face(28,ansiFace);
        Buffer.BlockCopy(raw,0,raw,60,60);Word(60,-8);Word(64,-4);
        Face(88,new byte[]{0x82,0x6c,0x82,0x72,0x20,0x83,0x53,0x83,0x56,0x83,0x62,0x83,0x4e});
        Buffer.BlockCopy(raw,0,raw,120,60);Word(128,2700);Word(132,2700);
        raw[148]=(byte)'@';Buffer.BlockCopy(ansiFace,0,raw,149,ansiFace.Length);raw[149+ansiFace.Length]=0;
        Buffer.BlockCopy(raw,60,raw,180,60);Word(188,2700);Word(192,2700);
        var values=new[]{6,24,8,0xffffff,0,0,1,0};for(var n=0;n<values.Length;n++)Word(240+n*4,values[n]);
        return new Sys4PreparedNativeFontBootstrap(raw);
    }
}
}
