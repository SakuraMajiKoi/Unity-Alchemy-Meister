#nullable enable
using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

namespace Kamidori.Scripting
{
//40FAA0 format3 clears the runtime banks, copies float DWORDs, assigns
//persisted Cstrings and copies banks3/4. Bank5's serialized allocation bytes
//are SKIPPED by writer and loader; retain them as opaque evidence, while the
//runtime bank stays cleared. Neither text decoding nor relocation is implied.
//Actual pointer-bank adoption requires a separate proved address policy.
internal sealed class Sys4NativeValueBanks711
{
    internal readonly Dictionary<uint,float> Floats;
    private readonly byte[][] strings;
    private readonly uint[][] pointers;
    internal readonly ReadOnlyMemory<byte> IgnoredBank5;
    internal int StringCount=>strings.Length;
    internal int PointerCount(int bank)=>pointers[bank].Length;
    internal ReadOnlyMemory<byte> String(uint index)
    {
        if(index>=(uint)strings.Length)throw new InvalidDataException("String index exceeds restored native bank.");
        return strings[index];
    }
    internal uint Pointer(int bank,uint index)
    {
        if((uint)bank>=3||index>=(uint)pointers[bank].Length)
            throw new InvalidDataException("Pointer index exceeds restored native bank.");
        return pointers[bank][index];
    }
    internal void RequireNullPointerSubset()
    {
        foreach(var bank in pointers)foreach(uint value in bank)
            if(value!=0)throw new InvalidDataException("Non-null native pointers require a proven address reconstruction policy.");
    }
    // The caller supplies the same native text codec as its prepared runtime.
    // Require exact byte round-trip before exposing a canonical string owner;
    // replacement fallback or ambiguous re-encoding cannot silently lose data.
    // Diagnostics contain only the index/type, never decoded saved text.
    internal Dictionary<uint,string> CreateFreshStringOwner(Encoding encoding)
    {
        if(encoding==null)throw new ArgumentNullException(nameof(encoding));
        var strict=(Encoding)encoding.Clone();
        strict.DecoderFallback=DecoderFallback.ExceptionFallback;
        strict.EncoderFallback=EncoderFallback.ExceptionFallback;
        var result=new Dictionary<uint,string>(strings.Length);
        for(uint index=0;index<(uint)strings.Length;index++)
        {
            var bytes=strings[index];string text;
            try
            {
                text=bytes.Length==0?string.Empty:strict.GetString(bytes);
                if(bytes.Length!=0&&!strict.GetBytes(text).AsSpan().SequenceEqual(bytes))
                    throw new InvalidDataException("Native string codec does not preserve source bytes at index "+index);
            }
            catch(DecoderFallbackException)
            {throw new InvalidDataException("Native string decoder refused saved bytes at index "+index);}
            catch(EncoderFallbackException)
            {throw new InvalidDataException("Native string encoder refused saved bytes at index "+index);}
            result.Add(index,text);
        }
        return result;
    }
    private Sys4NativeValueBanks711(Dictionary<uint,float> floats,byte[][] text,uint[][] addresses,byte[] ignored)
    {Floats=floats;strings=text;pointers=addresses;IgnoredBank5=ignored;}
    internal static Sys4NativeValueBanks711 Read(Sys4NativeSaveSlot710 slot,
        Sys4NativeGameAdmission711 admission,int maximumCells,int maximumStringBytes)
    {
        admission.RequireSlot(slot);
        if(maximumCells<0||maximumStringBytes<0)
            throw new InvalidDataException("Native value-bank allocation budget is negative.");
        var lengths=new int[6];long total=0;
        for(int bank=1;bank<6;bank++)
        {
            long count=(long)admission.RuntimeBound(bank)+1;
            total+=count;
            if(count>int.MaxValue||total>maximumCells)
                throw new InvalidDataException("Native value banks exceed caller cell budget.");
            lengths[bank]=(int)count;
        }
        if(slot.OpaqueStrings.Length>maximumStringBytes)
            throw new InvalidDataException("Native string bank exceeds caller byte budget.");
        var data=slot.Container.Payload.Span;
        var floats=new Dictionary<uint,float>(lengths[1]);
        for(uint index=0;index<(uint)lengths[1];index++)
        {
            uint word=index<(uint)slot.BankCounts[1]?Sys4NativeSaveContainer710.U(data,checked(slot.BankOffsets[1]+(int)index*4)):0;
            floats.Add(index,BitConverter.Int32BitsToSingle(unchecked((int)word)));
        }
        var text=new byte[lengths[2]][];Array.Fill(text,Array.Empty<byte>());
        var raw=slot.OpaqueStrings.Span;int cursor=0;
        for(int index=0;index<slot.BankCounts[2];index++)
        {
            int count=raw.Slice(cursor).IndexOf((byte)0);
            if(count<0)throw new InvalidDataException("Native string bank is unterminated.");
            text[index]=raw.Slice(cursor,count).ToArray();cursor=checked(cursor+count+1);
        }
        var pointers=new uint[3][];
        for(int bank=3;bank<6;bank++)
        {
            pointers[bank-3]=new uint[lengths[bank]];
            for(int index=0;bank<5&&index<slot.BankCounts[bank];index++)
                pointers[bank-3][index]=Sys4NativeSaveContainer710.U(data,checked(slot.BankOffsets[bank]+index*4));
        }
        return new Sys4NativeValueBanks711(floats,text,pointers,
            data.Slice(slot.BankOffsets[5],checked(slot.BankCounts[5]*4)).ToArray());
    }
}
}
