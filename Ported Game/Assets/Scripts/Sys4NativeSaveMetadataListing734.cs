#nullable enable
using System;
using System.Buffers.Binary;
using System.IO;

namespace Kamidori.Scripting
{
internal readonly struct Sys4NativeSlotMetadata734
{
    internal readonly int Status;
    private readonly int year,month,day,hour,minute,second,playSeconds;
    internal Sys4NativeSlotMetadata734(int status)
    {Status=status;year=month=day=hour=minute=second=playSeconds=0;}
    internal Sys4NativeSlotMetadata734(ReadOnlySpan<byte> header)
    {
        Status=0;
        // 428900@4289D9..428A48: header108SYSTEMTIME, skipping day-of-week.
        year=BinaryPrimitives.ReadUInt16LittleEndian(header.Slice(0x108,2));
        month=BinaryPrimitives.ReadUInt16LittleEndian(header.Slice(0x10a,2));
        day=BinaryPrimitives.ReadUInt16LittleEndian(header.Slice(0x10e,2));
        hour=BinaryPrimitives.ReadUInt16LittleEndian(header.Slice(0x110,2));
        minute=BinaryPrimitives.ReadUInt16LittleEndian(header.Slice(0x112,2));
        second=BinaryPrimitives.ReadUInt16LittleEndian(header.Slice(0x114,2));
        playSeconds=BinaryPrimitives.ReadInt32LittleEndian(header.Slice(0x118,4));
    }
    internal int Field(int n)
    {
        if(Status!=0)throw new InvalidOperationException("Failed slot listing has no defined output fields.");
        return n switch {0=>year,1=>month,2=>day,3=>hour,4=>minute,5=>second,6=>playSeconds,_=>throw new ArgumentOutOfRangeException(nameof(n))};
    }
}

// Separate opt-in capability: default663 missing-only listing stays unchanged.
internal interface ISys4NativeSaveMetadataListing734 : ISys4NativeSaveListing
{
    Sys4NativeSlotMetadata734 ReadSlotMetadata(int slot);
}

// Header-only4310C0/1A0 reader. No DAT expansion/body, STH, text or media read,
// file creation, global restore, active VM reference or save-writing capability.
internal sealed class Sys4NativeSaveMetadataListing734 : ISys4NativeSaveMetadataListing734
{
    internal const int HeaderBytes=0x124; //4310FD, not transport's later0x138.
    private readonly string root;
    private readonly Sys4NativeGameAdmission711 admission;
    internal int Queries {get;private set;}
    internal long HeaderBytesRead {get;private set;}
    internal Sys4NativeSaveMetadataListing734(string root,Sys4NativeGameAdmission711 admission)
    {
        if(string.IsNullOrEmpty(root))throw new ArgumentException("Explicit read-only save root required.",nameof(root));
        this.root=Path.GetFullPath(root);this.admission=admission??throw new ArgumentNullException(nameof(admission));
    }
    public int ReadSlotStatus(int slot)=>ReadSlotMetadata(slot).Status;
    public Sys4NativeSlotMetadata734 ReadSlotMetadata(int slot)
    {
        if(!Directory.Exists(root))throw new NotSupportedException("Native root creation is not admitted; read-only root must exist.");
        Queries++;
        FileStream file;string path=Path.Combine(root,Sys4NativeSaveListing.SlotFileName(slot));
        if(!File.Exists(path))return new Sys4NativeSlotMetadata734(1); // 974: the same answer without an exception for each empty row.
        try
        {
            lock(Kamidori.Runtime.Sys4SaveListAhead974.Files)file=new FileStream(path,
                FileMode.Open,FileAccess.Read,FileShare.None,1,FileOptions.None);
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException)
        {return new Sys4NativeSlotMetadata734(1);} //428992 open failure; other fields untouched.
        using(file)
        {
            var header=new byte[HeaderBytes];int got=0;
            try
            {
                while(got<header.Length)
                {
                    int n=file.Read(header,got,header.Length-got);got+=n;HeaderBytesRead+=n;
                    if(n==0)return new Sys4NativeSlotMetadata734(2);
                }
            }
            catch(IOException){return new Sys4NativeSlotMetadata734(2);}
            // The S4IC source admission is already established.4310C0 selects
            // S4SD for this source family and compares game identity as Cstring.
            // Compatibility word, save versions, body CRCs and EOF are NOT
            // checked by this header-only operation. Full load admission is separate.
            if(BinaryPrimitives.ReadUInt32LittleEndian(header)!=0x44533453u)
                return new Sys4NativeSlotMetadata734(2);
            try{admission.RequireHeader(header);}
            catch(InvalidDataException){return new Sys4NativeSlotMetadata734(2);}
            return new Sys4NativeSlotMetadata734(header);
        }
    }
}
}
