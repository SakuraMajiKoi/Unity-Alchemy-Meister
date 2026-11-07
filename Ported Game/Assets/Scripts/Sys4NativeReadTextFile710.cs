#nullable enable
using System;
using System.IO;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
// 46F880 reader/46E700 writer. All12-byte records precede all flag arrays.
// Serialized process pointers are opaque and never dereferenced/adopted.
internal sealed class Sys4NativeReadTextFile710
{
    internal readonly struct Record
    {
        internal readonly uint ScriptId;internal readonly ReadOnlyMemory<byte> Flags;
        internal int Count=>Flags.Length/4;
        internal Record(uint script,ReadOnlyMemory<byte> flags){ScriptId=script;Flags=flags;}
        internal uint Flag(int index)
        {
            if((uint)index>=(uint)Count)throw new InvalidDataException("Read-text flag index exceeds saved extent.");
            return Sys4NativeSaveContainer710.U(Flags.Span,index*4);
        }
    }
    internal readonly Record[] Records;internal readonly ReadOnlyMemory<byte> Trailer;
    private Sys4NativeReadTextFile710(Record[] records,ReadOnlyMemory<byte> trailer){Records=records;Trailer=trailer;}
    internal static Sys4NativeReadTextFile710 Read(ReadOnlySpan<byte> file,ReadOnlySpan<byte> gameId)
    {
        if(file.Length<0x114||Sys4NativeSaveContainer710.U(file,0)!=0x54523353)
            throw new InvalidDataException("Incomplete native S3RT header.");
        Sys4NativeIdentity710.RequireGame(file,gameId);
        if(Sys4NativeSaveContainer710.U(file,0x108)!=1||Sys4NativeSaveContainer710.U(file,0x10c)!=0)
            throw new InvalidDataException("Unreviewed read-text version.");
        uint count=Sys4NativeSaveContainer710.U(file,0x110);
        if(count>(file.Length-0x114)/12)throw new InvalidDataException("Read-text record count exceeds file.");
        // Own one immutable byte snapshot; no caller buffer or native pointer aliases.
        ReadOnlyMemory<byte> owned=file.ToArray();var records=new Record[(int)count];var ids=new HashSet<uint>();
        int at=0x114+(int)count*12;
        for(int n=0;n<records.Length;n++)
        {
            int row=0x114+n*12;uint id=Sys4NativeSaveContainer710.U(owned.Span,row),words=Sys4NativeSaveContainer710.U(owned.Span,row+4);
            if(!ids.Add(id))throw new InvalidDataException("Duplicate read-text script refused.");
            if(words>(owned.Length-at)/4)throw new InvalidDataException("Read-text flag extent exceeds file.");
            records[n]=new Record(id,owned.Slice(at,(int)words*4));at+=(int)words*4;
        }
        return new Sys4NativeReadTextFile710(records,owned.Slice(at));
    }
}
}
