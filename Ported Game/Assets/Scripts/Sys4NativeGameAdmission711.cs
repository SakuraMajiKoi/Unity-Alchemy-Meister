#nullable enable
using System;
using System.IO;

namespace Kamidori.Scripting
{
//409D50 copies the300-byte S4IC header to VM+A506C. Native loaders
//compare their game Cstring against VM+A5074 (header+8). Saved bank
//lengths are header+F0; runtime bounds are header+114, never interchangeable.
//This gate proves game/bank compatibility only, not script/resource identity,
//complete instruction boundaries or a safe playable session.
internal sealed class Sys4NativeGameAdmission711
{
    private readonly byte[] gameIdentity;
    private readonly uint[] savedLengths,runtimeBounds;
    internal ReadOnlyMemory<byte> GameIdentity=>gameIdentity;
    internal uint SavedLength(int bank)=>savedLengths[bank];
    internal uint RuntimeBound(int bank)=>runtimeBounds[bank];
    private Sys4NativeGameAdmission711(byte[] identity,uint[] saved,uint[] runtime)
    {gameIdentity=identity;savedLengths=saved;runtimeBounds=runtime;}
    internal static Sys4NativeGameAdmission711 FromIndex(ReadOnlySpan<byte> index)
    {
        if(index.Length<0x12c||Sys4NativeSaveContainer710.U(index,0)!=0x43493453)
            throw new InvalidDataException("Native save admission requires a complete S4IC header.");
        var identity=index.Slice(8,0x100).ToArray();
        int end=identity.AsSpan().IndexOf((byte)0);
        if(end<=0)throw new InvalidDataException("Native source game identity is empty or unterminated.");
        var saved=new uint[6];var runtime=new uint[6];
        for(int n=0;n<6;n++)
        {
            saved[n]=Sys4NativeSaveContainer710.U(index,0xf0+n*4);
            runtime[n]=Sys4NativeSaveContainer710.U(index,0x114+n*4);
            if(saved[n]>int.MaxValue||runtime[n]>int.MaxValue||saved[n]>(long)runtime[n]+1)
                throw new InvalidDataException("Unsupported native saved/runtime bank relationship.");
        }
        return new Sys4NativeGameAdmission711(identity,saved,runtime);
    }
    internal void RequireHeader(ReadOnlySpan<byte> header)=>Sys4NativeIdentity710.RequireGame(header,gameIdentity);
    internal void RequireSlot(Sys4NativeSaveSlot710 slot)
    {
        if(slot.Container.Version!=3||slot.Container.Subtype!=20)
            throw new InvalidDataException("Native slot admission only supports reviewed3.20 records.");
        RequireHeader(slot.Container.Header.Span);
        for(int n=0;n<6;n++)
            if((uint)slot.BankCounts[n]!=savedLengths[n])
                throw new InvalidDataException("Native slot bank lengths differ from the admitted source writer layout.");
    }
}
}
