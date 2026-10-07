using System;
namespace Kamidori.Scripting
{
// Native58C10/2C080 vector contents/indices, normalized strings rather than STL RAM.
// Prepare outside active gameplay; select an already prepared immutable node at runtime.
internal sealed class Sys4PreparedNativeFontFamilyHistory
{
    private readonly byte[][] primary,rotated;
    internal int PrimaryCount=>primary.Length;
    internal int RotatedCount=>rotated.Length;
    private Sys4PreparedNativeFontFamilyHistory(byte[][] primary,byte[][] rotated){this.primary=primary;this.rotated=rotated;}
    private static void Validate(byte[] face,bool initial)
    {
        if(face==null||face.Length>30||(initial&&face.Length==0)||Array.IndexOf(face,(byte)0)>=0)
            throw new NotSupportedException("Native bounded face history/invalid string policy remains unrecovered.");
    }
    private static byte[] Prefix(byte[] face){var raw=new byte[face.Length+1];raw[0]=(byte)'@';Buffer.BlockCopy(face,0,raw,1,face.Length);return raw;}
    internal static Sys4PreparedNativeFontFamilyHistory PrepareBootstrap(byte[] face)
    {
        Validate(face,true);return new Sys4PreparedNativeFontFamilyHistory(new[]{Array.Empty<byte>(),Array.Empty<byte>(),(byte[])face.Clone()},new[]{Array.Empty<byte>(),Array.Empty<byte>(),Prefix(face)});
    }
    private static int Find(byte[][] vector,byte[] face)
    {
        if(face==null)throw new ArgumentNullException(nameof(face));
        for(var n=1;n<vector.Length;n++)if(vector[n].AsSpan().SequenceEqual(face))return n;
        return -1;
    }
    internal int FindPrimary(byte[] face)=>Find(primary,face);
    internal int FindRotated(byte[] face)=>Find(rotated,face);
    private static byte[][] Append(byte[][] vector,byte[] face)
    {
        if(Find(vector,face)>=0)return vector;
        if(vector.Length>4094)throw new NotSupportedException("Native face vector allocation/overflow policy remains unrecovered.");
        var result=new byte[vector.Length+2][];Array.Copy(vector,result,vector.Length);result[vector.Length]=Array.Empty<byte>();result[vector.Length+1]=(byte[])face.Clone();return result;
    }
    internal Sys4PreparedNativeFontFamilyHistory PrepareAfterRebuild(byte[] face)
    {
        Validate(face,false);var vertical=Prefix(face);
        return new Sys4PreparedNativeFontFamilyHistory(Append(primary,face),Append(rotated,vertical));
    }
    internal Sys4PreparedNativeFontFamilyHistory PreparePrimaryAfterRebuild(byte[] face)
    {Validate(face,false);return new Sys4PreparedNativeFontFamilyHistory(Append(primary,face),rotated);}
    internal Sys4PreparedNativeFontFamilyHistory PrepareRotatedAfterRebuild(byte[] face)
    {Validate(face,false);return new Sys4PreparedNativeFontFamilyHistory(primary,Append(rotated,Prefix(face)));}
    private static byte Read(byte[][] vector,int index,int at)
    {
        if((uint)index>=(uint)vector.Length||(uint)at>=32)throw new ArgumentOutOfRangeException();
        return at<vector[index].Length?vector[index][at]:(byte)0;
    }
    internal byte PrimaryByte(int index,int at)=>Read(primary,index,at);
    internal byte RotatedByte(int index,int at)=>Read(rotated,index,at);
    internal byte[] CopyPrimary(int index)=>(byte[])primary[index].Clone();
    internal byte[] CopyRotated(int index)=>(byte[])rotated[index].Clone();
}
}
