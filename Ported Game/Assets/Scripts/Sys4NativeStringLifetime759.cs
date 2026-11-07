#nullable enable
using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Opaque development verification, never a session-adoption/writer capability.
internal static class Sys4NativeStringLifetime759
{
    [Serializable] internal sealed class Manifest
    {
        public int runtimeStringCount;
        public string sourceIndexSha256="";
        public Row[] slots=Array.Empty<Row>();
    }
    [Serializable] internal sealed class Row
    {
        public string path="",sha256="",iniSha256="",unicodeSha256="";
        public int savedStrings;
        public bool refusedProtected;
    }
    // Test-owned wire format, not a native save format. All metadata fields are
    // bounded before allocation; no saved text is written into the reference.
    internal static void WriteManifest(Stream output,Manifest manifest)
    {
        using var writer=new BinaryWriter(output,Encoding.UTF8,true);
        writer.Write(Encoding.ASCII.GetBytes("STR759"));writer.Write(1);writer.Write(manifest.runtimeStringCount);
        WriteText(writer,manifest.sourceIndexSha256);writer.Write(manifest.slots.Length);
        foreach(var row in manifest.slots)
        {WriteText(writer,row.path);WriteText(writer,row.sha256);WriteText(writer,row.iniSha256);WriteText(writer,row.unicodeSha256);writer.Write(row.savedStrings);writer.Write(row.refusedProtected);}
    }
    private static void WriteText(BinaryWriter writer,string value)
    {
        var bytes=Encoding.UTF8.GetBytes(value);if(bytes.Length>4096)throw new InvalidDataException("Reference metadata string exceeds host limit.");
        writer.Write(bytes.Length);writer.Write(bytes);
    }
    private static string ReadText(BinaryReader reader)
    {
        int size=reader.ReadInt32();if(size<0||size>4096)throw new InvalidDataException("Reference metadata string exceeds host limit.");
        byte[] bytes=reader.ReadBytes(size);if(bytes.Length!=size)throw new EndOfStreamException();
        return new UTF8Encoding(false,true).GetString(bytes);
    }
    internal static Manifest ReadManifest(Stream input)
    {
        if(!input.CanSeek||input.Length>1024*1024)throw new InvalidDataException("Bounded reference input required.");
        using var reader=new BinaryReader(input,Encoding.UTF8,true);
        if(!reader.ReadBytes(6).AsSpan().SequenceEqual(Encoding.ASCII.GetBytes("STR759"))||reader.ReadInt32()!=1)throw new InvalidDataException("Reference wire identity mismatch.");
        int count=reader.ReadInt32();if(count<0||count>64*1024*1024/4)throw new InvalidDataException("Reference string bound exceeds host limit.");
        var result=new Manifest{runtimeStringCount=count,sourceIndexSha256=ReadText(reader)};int slots=reader.ReadInt32();
        if(slots<=0||slots>1024)throw new InvalidDataException("Reference case count exceeds host limit.");
        result.slots=new Row[slots];
        for(int i=0;i<slots;i++)
        {
            var row=new Row{path=ReadText(reader),sha256=ReadText(reader),iniSha256=ReadText(reader),unicodeSha256=ReadText(reader),savedStrings=reader.ReadInt32(),refusedProtected=reader.ReadBoolean()};
            if(row.savedStrings<0||row.savedStrings>count)throw new InvalidDataException("Reference saved-string count exceeds bound.");result.slots[i]=row;
        }
        if(input.Position!=input.Length)throw new InvalidDataException("Unexpected reference trailing bytes.");
        return result;
    }
    internal static string Hash(byte[] bytes)
    {
        using var sha=SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
    }
    // Explicit length framing and UTF16LE preserve exact managed scalar values;
    // no strings or code points are returned or logged by this verifier.
    internal static string ReferenceHash(Sys4NativeSaveSlot710 slot,int count,Encoding codec)
    {
        if(count<slot.BankCounts[2])throw new InvalidDataException("String reference bound mismatch.");
        using var sha=SHA256.Create();int cursor=0;
        for(int i=0;i<slot.BankCounts[2];i++)
        {
            var bytes=slot.OpaqueStrings.Span.Slice(cursor);int length=bytes.IndexOf((byte)0);
            if(length<0)throw new InvalidDataException("Opaque string reference framing failed.");
            string text=codec.GetString(bytes.Slice(0,length).ToArray());
            Add(sha,Encoding.Unicode.GetBytes(text));cursor=checked(cursor+length+1);
        }
        EmptyTail(sha,count-slot.BankCounts[2]);sha.TransformFinalBlock(Array.Empty<byte>(),0,0);
        return BitConverter.ToString(sha.Hash!).Replace("-","").ToLowerInvariant();
    }
    private static void Add(HashAlgorithm sha,byte[] bytes)
    {
        int n=bytes.Length;var prefix=new[]{(byte)n,(byte)(n>>8),(byte)(n>>16),(byte)(n>>24)};
        sha.TransformBlock(prefix,0,4,prefix,0);
        if(n!=0)sha.TransformBlock(bytes,0,n,bytes,0);
    }
    private static void EmptyTail(HashAlgorithm sha,int count)
    {
        if(count<0)throw new InvalidDataException("Negative string tail.");
        var zeros=new byte[checked(count*4)];
        if(zeros.Length!=0)sha.TransformBlock(zeros,0,zeros.Length,zeros,0);
    }
    internal static string CandidateHash(Sys4Vm vm,int count,int savedStrings,Sys4NativeSaveSlot710? raw,out long checkedCells)
    {
        using var sha=SHA256.Create();int cursor=0;checkedCells=0;
        for(uint i=0;i<(uint)count;i++)
        {
            if(!vm.TryGetGlobalString(i,out string text))throw new InvalidDataException("Saved string owner lost a cell.");
            checkedCells++;
            if(i<(uint)savedStrings)
            {
                Add(sha,Encoding.Unicode.GetBytes(text));
                if(raw!=null)
                {
                    var bytes=raw.OpaqueStrings.Span.Slice(cursor);int length=bytes.IndexOf((byte)0);
                    if(length<0||!Sys4TextEncoding.ShiftJis.GetBytes(text).AsSpan().SequenceEqual(bytes.Slice(0,length)))
                        throw new InvalidDataException("Saved string runtime codec is not byte exact.");
                    cursor=checked(cursor+length+1);
                }
            }
            else if(text.Length!=0)throw new InvalidDataException("Restored unsaved string tail is not empty.");
        }
        if(vm.TryGetGlobalString((uint)count,out _))throw new InvalidDataException("Restored string owner exceeds its bound.");
        EmptyTail(sha,count-savedStrings);sha.TransformFinalBlock(Array.Empty<byte>(),0,0);
        return BitConverter.ToString(sha.Hash!).Replace("-","").ToLowerInvariant();
    }
    internal static long VerifyLifetime(Sys4Vm candidate,Func<Sys4Vm> createOther,Sys4NativeSaveSlot710 slot,byte[] encodedInput,int count,string expected)
    {
        var other=createOther();
        if(ReferenceEquals(candidate,other)||!candidate.NativeSaveCandidateIncomplete712||!other.NativeSaveCandidateIncomplete712)
            throw new InvalidDataException("String lifetime test requires separate blocked owners.");
        string first=CandidateHash(candidate,count,slot.BankCounts[2],slot,out long cells);
        if(first!=expected)throw new InvalidDataException("Unity string scalars differ from the independent reference.");
        if(!MemoryMarshal.TryGetArray(slot.Container.Payload,out ArraySegment<byte> payload)||payload.Array==null)
            throw new InvalidDataException("Test-owned decoded input must be array backed.");
        Array.Clear(encodedInput,0,encodedInput.Length);Array.Clear(payload.Array,payload.Offset,payload.Count);
        if(count>0)other.SetGlobalString(0,"owned-string-lifetime-759"); // Synthetic test value, never a game default.
        other=null!;GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
        string after=CandidateHash(candidate,count,slot.BankCounts[2],null,out long afterCells);
        if(after!=expected)throw new InvalidDataException("Saved strings changed after input/other-owner retirement.");
        bool refused=false;try{candidate.StepFrame();}catch(InvalidOperationException){refused=true;}
        if(!refused)throw new InvalidDataException("String verification must not admit candidate execution.");
        return cells+afterCells;
    }
}
}
