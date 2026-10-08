using System;
namespace Kamidori.Scripting
{
// 58C10 record/scalar boundary immediately before52320. No GDI or vector ownership claim.
internal sealed class Sys4PreparedNativeFontBootstrap
{
    private readonly byte[] packet;
    private readonly bool[] known;
    private Sys4PreparedNativeFontBootstrap(byte[] packet,bool[] known){this.packet=packet;this.known=known;}
    internal byte ReadByte(int offset)=>packet[offset];
    internal bool IsByteKnown(int offset)=>known[offset];
    internal byte ReadKnownByte(int offset)=>known[offset]?packet[offset]:throw new NotSupportedException("Native bootstrap byte has no reached write");
    internal bool[] CopyFontLayoutKnownness()
    {
        var result=new bool[240];Array.Copy(known,0,result,0,60);Array.Copy(known,120,result,60,60);
        Array.Copy(known,60,result,120,60);Array.Copy(known,0,result,180,60);return result;
    }
    internal int Scalar(int index)=>BitConverter.ToInt32(packet,240+index*4);
    internal byte[] CopyRecord(int index)
    {
        if((uint)index>=4)throw new ArgumentOutOfRangeException(nameof(index));
        var raw=new byte[60];Buffer.BlockCopy(packet,index*60,raw,0,60);return raw;
    }
    internal static Sys4PreparedNativeFontBootstrap Prepare(byte[] previousPrimary,byte[] ansiFace)
    {
        var known=new bool[60];Array.Fill(known,true);
        return Prepare(previousPrimary,known,ansiFace);
    }
    //Opaque preceding storage is preserved separately from native knownness.
    //588D0 writes only face[0];58C10/strcpy_s do not clear face tails.
    internal static Sys4PreparedNativeFontBootstrap Prepare(byte[] previousPrimary,bool[] previousKnown,byte[] ansiFace)
    {
        if(previousPrimary==null||previousPrimary.Length!=60)throw new ArgumentException("Explicit preceding60-byte primary record required.");
        if(previousKnown==null||previousKnown.Length!=60)throw new ArgumentException("Explicit preceding60-byte knownness required.");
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
        var known=new bool[272];Array.Copy(previousKnown,known,60);
        Array.Fill(known,true,0,28);Array.Fill(known,true,28,ansiFace.Length+1);
        Array.Copy(known,0,known,60,60);Array.Fill(known,true,88,14); //known reference family plus NUL.
        Array.Copy(known,0,known,120,60);Array.Fill(known,true,148,ansiFace.Length+2);
        Array.Copy(known,60,known,180,60);Array.Fill(known,true,240,32);
        return new Sys4PreparedNativeFontBootstrap(raw,known);
    }
}
}
