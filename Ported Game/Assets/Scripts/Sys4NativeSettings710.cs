#nullable enable
using System;
using System.IO;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
//Read-only admitted subset of475410/44DA00/40B270/44D160. Raw values
//stay opaque. Quoted/parenthesized tokens, ambiguous delimiters and duplicate
//keys require broader native tokenizer/map verification before admission.
internal sealed class Sys4NativeSettings710
{
    internal readonly struct Entry
    {
        internal readonly ReadOnlyMemory<byte> Section,Key,Value;
        internal Entry(ReadOnlyMemory<byte> section,ReadOnlyMemory<byte> key,ReadOnlyMemory<byte> value)
        {Section=section;Key=key;Value=value;}
    }
    internal readonly Entry[] Entries;
    internal readonly int ProcessedChunks,DroppedFinalBytes;
    private Sys4NativeSettings710(Entry[] entries,int chunks,int dropped)
    {Entries=entries;ProcessedChunks=chunks;DroppedFinalBytes=dropped;}
    private static ReadOnlyMemory<byte> Trim(ReadOnlyMemory<byte> value)
    {
        int first=0,last=value.Length;
        while(first<last&&value.Span[first]<=0x20)first++;
        while(last>first&&value.Span[last-1]<=0x20)last--;
        return value.Slice(first,last-first);
    }
    private static void RequireKey(ReadOnlyMemory<byte> value)
    {
        if(value.Length==0)throw new InvalidDataException("Empty native settings key is outside admitted grammar.");
        foreach(byte b in value.Span)
            if(b<0x20||b>=0x7f||b==0x5c||b==0x3d||b==0x5b||b==0x5d)
                throw new InvalidDataException("Unreviewed native settings key grammar.");
    }
    internal static Sys4NativeSettings710 Read(ReadOnlySpan<byte> file)
    {
        if(file.IndexOf((byte)0)>=0)throw new InvalidDataException("Embedded NUL settings require separate admission.");
        ReadOnlyMemory<byte> owned=file.ToArray();var entries=new List<Entry>();var seen=new HashSet<string>(StringComparer.Ordinal);
        ReadOnlyMemory<byte> section=ReadOnlyMemory<byte>.Empty;int cursor=0,chunks=0,dropped=0;
        while(cursor<owned.Length)
        {
            int start=cursor,count=0;bool complete=false;
            while(count<255&&cursor<owned.Length)
            {
                byte b=owned.Span[cursor++];count++;
                if(b==0x0a){complete=true;break;}
            }
            if(count==255)complete=true;
            //44DA00 returns null on EOF even when it read a partial line.
            if(!complete){dropped=count;break;}
            chunks++;var line=owned.Slice(start,count);
            foreach(byte b in line.Span)
                if(b==0x22||b==0x28||b==0x29)
                    throw new InvalidDataException("Quoted/parenthesized settings require full tokenizer admission.");
            if(line.Span[0]==0x5b)
            {
                int close=line.Span.IndexOf((byte)0x5d);
                if(close<1||Trim(line.Slice(close+1)).Length!=0)
                    throw new InvalidDataException("Unreviewed settings section delimiters.");
                section=Trim(line.Slice(1,close-1));RequireKey(section);continue;
            }
            int equal=line.Span.IndexOf((byte)0x3d);
            if(equal<0||line.Span.Slice(equal+1).IndexOf((byte)0x3d)>=0)
                throw new InvalidDataException("Unreviewed native settings delimiter count.");
            var key=Trim(line.Slice(0,equal));RequireKey(key);var value=Trim(line.Slice(equal+1));
            //Raw value bytes are retained without Unicode conversion. Syntax
            //inside non-ASCII data needs the complete tokenizer, never a guess.
            if(value.Span.IndexOf((byte)0x5b)>=0||value.Span.IndexOf((byte)0x5d)>=0)
                throw new InvalidDataException("Unreviewed settings value delimiters.");
            string identity=BitConverter.ToString(section.ToArray())+"/"+BitConverter.ToString(key.ToArray());
            if(!seen.Add(identity))throw new InvalidDataException("Duplicate native settings key refused by admission policy.");
            entries.Add(new Entry(section,key,value));
        }
        return new Sys4NativeSettings710(entries.ToArray(),chunks,dropped);
    }
    internal bool TryGet(ReadOnlySpan<byte> section,ReadOnlySpan<byte> key,out ReadOnlyMemory<byte> value)
    {
        foreach(var entry in Entries)
            if(entry.Section.Span.SequenceEqual(section)&&entry.Key.Span.SequenceEqual(key))
            {value=entry.Value;return true;}
        value=default;return false;
    }
}
}
