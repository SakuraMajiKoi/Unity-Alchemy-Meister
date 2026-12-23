#nullable enable
using System;
using System.IO;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
internal static class Sys4NativeIdentity710
{
    // 4309C0/46F880 compare the NUL-terminated game identity, not padding.
    internal static void RequireGame(ReadOnlySpan<byte> header,ReadOnlySpan<byte> expected)
    {
        if(header.Length<0x108||expected.Length!=0x100)throw new InvalidDataException("Missing native game identity.");
        var actual=header.Slice(8,0x100);int a=actual.IndexOf((byte)0),b=expected.IndexOf((byte)0);
        if(a<0||b<=0||!actual.Slice(0,a).SequenceEqual(expected.Slice(0,b)))
            throw new InvalidDataException("Native game identity differs from the admitted source.");
    }
}

// 431880 and4312B0: shared SAVE.DAT payload, NOT numbered frame/bank layout.
// Preserve raw keys/strings/catalog/extended values; semantic projection is
// deliberately separate and incomplete, so this object cannot replace a VM.
internal sealed class Sys4NativeShared710
{
    internal readonly struct IntegerEntry
    {
        internal readonly ReadOnlyMemory<byte> Key;internal readonly uint Value;
        internal IntegerEntry(ReadOnlyMemory<byte> key,uint value){Key=key;Value=value;}
    }
    internal readonly struct StringEntry
    {
        internal readonly ReadOnlyMemory<byte> Key,Value;
        internal StringEntry(ReadOnlyMemory<byte> key,ReadOnlyMemory<byte> value){Key=key;Value=value;}
    }
    internal readonly ReadOnlyMemory<byte> Catalog,Selectors,Extended,Tail;
    internal readonly IntegerEntry[] Integers;internal readonly StringEntry[] Strings;
    private Sys4NativeShared710(ReadOnlyMemory<byte> catalog,ReadOnlyMemory<byte> selectors,ReadOnlyMemory<byte> extended,ReadOnlyMemory<byte> tail,IntegerEntry[] integers,StringEntry[] strings)
    {Catalog=catalog;Selectors=selectors;Extended=extended;Tail=tail;Integers=integers;Strings=strings;}
    private static int Word(ReadOnlyMemory<byte> p,ref int at)
    {
        if(p.Length-at<4)throw new InvalidDataException("Truncated shared save word.");
        uint value=Sys4NativeSaveContainer710.U(p.Span,at);at+=4;
        if(value>int.MaxValue)throw new InvalidDataException("Shared extent exceeds supported memory.");return (int)value;
    }
    private static ReadOnlyMemory<byte> Bytes(ReadOnlyMemory<byte> p,ref int at,long count)
    {if(count<0||count>p.Length-at)throw new InvalidDataException("Truncated shared save block.");var block=p.Slice(at,(int)count);at+=(int)count;return block;}
    private static ReadOnlyMemory<byte> CString(ReadOnlyMemory<byte> p,ref int at)
    {
        int count=p.Span.Slice(at).IndexOf((byte)0);
        if(count<0)throw new InvalidDataException("Unterminated shared save string.");
        var result=p.Slice(at,count);at+=count+1;return result;
    }
    // 963: which keys were seen, by their exact bytes. A key ends at its first zero
    // byte, so up to12 bytes with zeros behind them stay distinct; longer keys
    // keep the text form.
    private readonly struct ShortKey963:IEquatable<ShortKey963>
    {
        private readonly ulong head;private readonly uint tail;
        internal ShortKey963(ReadOnlySpan<byte> key)
        {ulong h=0;uint t=0;for(int n=0;n<key.Length;n++)if(n<8)h|=(ulong)key[n]<<n*8;else t|=(uint)key[n]<<(n-8)*8;head=h;tail=t;}
        public bool Equals(ShortKey963 other)=>head==other.head&&tail==other.tail;
        public override bool Equals(object? other)=>other is ShortKey963 key&&Equals(key);
        public override int GetHashCode(){ulong h=unchecked((head^tail*0x9E3779B97F4A7C15UL)*0xD6E8FEB86659FD93UL);return (int)(h>>32);}
    }
    private sealed class Seen963
    {
        private readonly HashSet<ShortKey963> small=new HashSet<ShortKey963>();private readonly HashSet<string> large=new HashSet<string>(StringComparer.Ordinal);
        internal bool Add(ReadOnlySpan<byte> key)=>key.Length<=12?small.Add(new ShortKey963(key)):large.Add(BitConverter.ToString(key.ToArray()));
    }
    internal static Sys4NativeShared710 Read(Sys4NativeSaveContainer710.Document document,ReadOnlySpan<byte> gameId)
    {
        Sys4NativeIdentity710.RequireGame(document.Header.Span,gameId);
        var p=document.Payload;int at=0;
        int catalogWords=Word(p,ref at);var catalog=Bytes(p,ref at,(long)catalogWords*4);
        int integerCount=Word(p,ref at);
        if(integerCount>(p.Length-at)/16)throw new InvalidDataException("Shared integer count exceeds payload.");
        var integers=new IntegerEntry[integerCount];var seen=new Seen963();
        for(int n=0;n<integerCount;n++)
        {
            var entry=Bytes(p,ref at,16);int length=entry.Span.Slice(0,12).IndexOf((byte)0);
            if(length<0)throw new InvalidDataException("Unterminated shared integer key.");
            var key=entry.Slice(0,length);
            if(!seen.Add(key.Span))throw new InvalidDataException("Duplicate shared integer key refused.");
            integers[n]=new IntegerEntry(key,Sys4NativeSaveContainer710.U(entry.Span,12));
        }
        int stringCount=Word(p,ref at),stringWords=Word(p,ref at);var blob=Bytes(p,ref at,(long)stringWords*4);
        if(stringCount>blob.Length/2)throw new InvalidDataException("Shared string count exceeds blob.");
        var strings=new StringEntry[stringCount];seen=new Seen963();int cursor=0;
        for(int n=0;n<stringCount;n++)
        {
            var key=CString(blob,ref cursor);var value=CString(blob,ref cursor);
            if(!seen.Add(key.Span))throw new InvalidDataException("Duplicate shared string key refused.");
            strings[n]=new StringEntry(key,value);
        }
        // Native3.20 includes256 selector words and an extended DWORD array.
        var selectors=Bytes(p,ref at,0x100*4);int extendedWords=Word(p,ref at);var extended=Bytes(p,ref at,(long)extendedWords*4);
        // The writer emits a zero then leaves allocation slack. Preserve all
        // remaining bytes rather than assume that slack is initialized zero.
        if(p.Length-at<4||Sys4NativeSaveContainer710.U(p.Span,at)!=0)throw new InvalidDataException("Shared writer terminator is missing.");
        return new Sys4NativeShared710(catalog,selectors,extended,p.Slice(at),integers,strings);
    }
}
}
