#nullable enable
using System;
using System.Collections.Generic;
using System.Text;

namespace Kamidori.Scripting
{
// Every separately owned input of one complete native numbered save.
internal enum Sys4NativeSaveField948
{
    MusicTrack,SoundEffects,PrimaryRows,SecondaryRows,Frames,Integers,Floats,Strings,IntegerPointers,StringPointers,
    IgnoredBank5Count,Records,ManagerRange,CopiedRecord,
    HeaderIdentity,HeaderFormatTag,HeaderLocalTime,HeaderPlaySeconds,ContainerDraws,History
}

// One atomic observation of the live owners at the held19E command. All arrays
// are owned copies, so a later encoder may run on another thread. A field is
// either copied from its proved live owner or refused by name; it is never
// filled from the loaded file, a corpus constant or zero.
internal sealed class Sys4NativeSaveCapture948
{
    internal const int FieldCount=20;

    // Proved values that remain available to a diagnostic when another payload
    // field was refused. An absent member is an unproved field.
    internal sealed class Parts
    {
        internal int? MusicTrack;internal int[]? SoundEffects;
        internal Sys4NativeSaveResources764.Primary[]? Primary;internal Sys4NativeSaveResources764.Secondary[]? Secondary;
        internal Sys4NativeSavePacket947.Frame[]? Frames;
        internal int[]? Integers;internal uint[]? FloatBits;internal byte[][]? Strings;
        internal uint[]? IntegerPointers,StringPointers;internal int? IgnoredBank5Count;
        internal Sys4NativeSavePacket947.Record[]? Records;internal (int First,int Count)? ManagerRange;internal uint[]? CopiedRecord;
    }
    private readonly string?[] refusals;
    private readonly ushort[]? localTime;
    private readonly int[] draws;
    private readonly byte[] identity;private readonly byte[]? history;
    internal readonly Sys4NativeSavePacket947? Payload;   // Null when any payload field is unproved.
    internal readonly Parts? ProvedParts;                 // Only then: diagnostic input, never a packet.
    internal readonly uint? PlaySeconds,FormatTag;        //FormatTag: header+4, VM+57E00.
    internal readonly uint RandomBefore,RandomAfter;
    internal ReadOnlySpan<ushort> LocalTime=>localTime;
    internal ReadOnlySpan<byte> GameIdentity=>identity;   //S4IC header+8, VM+A5074.
    internal ReadOnlySpan<byte> History=>history;         //Complete trailer after the S4SD container.
    internal ReadOnlySpan<int> Draws=>draws;              //Native order: XOR high, XOR low, divisor.

    internal Sys4NativeSaveCapture948(string?[] refusals,Sys4NativeSavePacket947? payload,Parts? parts,ReadOnlySpan<byte> identity,
        uint randomBefore,uint randomAfter,int[] draws,ushort[]? localTime,uint? playSeconds,byte[]? history,uint? formatTag=null)
    {
        if(refusals.Length!=FieldCount)throw new ArgumentException("Every save field needs one status.",nameof(refusals));
        this.refusals=(string?[])refusals.Clone();Payload=payload;ProvedParts=parts;this.identity=identity.ToArray();
        RandomBefore=randomBefore;RandomAfter=randomAfter;this.draws=(int[])draws.Clone();
        this.localTime=(ushort[]?)localTime?.Clone();PlaySeconds=playSeconds;FormatTag=formatTag;this.history=(byte[]?)history?.Clone();
    }
    internal bool Proved(Sys4NativeSaveField948 field)=>refusals[(int)field]==null;
    internal string? Refusal(Sys4NativeSaveField948 field)=>refusals[(int)field];
    internal Sys4NativeSaveField948[] UnprovedFields()
    {
        var result=new List<Sys4NativeSaveField948>();
        for(int n=0;n<FieldCount;n++)if(refusals[n]!=null)result.Add((Sys4NativeSaveField948)n);
        return result.ToArray();
    }
    // Production gate. Names every unproved field, not only the first.
    internal void RequireComplete()
    {
        var unproved=UnprovedFields();if(unproved.Length==0)return;
        var text=new StringBuilder();
        foreach(var field in unproved){if(text.Length!=0)text.Append(" | ");text.Append(field).Append(" UNPROVED: ").Append(Refusal(field));}
        throw new Sys4NativeSaveRefusal947(Section(unproved[0]),text.ToString());
    }
    internal static Sys4NativeSaveSection947 Section(Sys4NativeSaveField948 field)=>field switch
    {
        Sys4NativeSaveField948.MusicTrack=>Sys4NativeSaveSection947.Header,
        Sys4NativeSaveField948.SoundEffects=>Sys4NativeSaveSection947.SoundEffects,
        Sys4NativeSaveField948.PrimaryRows=>Sys4NativeSaveSection947.PrimaryResources,
        Sys4NativeSaveField948.SecondaryRows=>Sys4NativeSaveSection947.SecondaryResources,
        Sys4NativeSaveField948.Frames=>Sys4NativeSaveSection947.Frames,
        Sys4NativeSaveField948.Integers=>Sys4NativeSaveSection947.Integers,
        Sys4NativeSaveField948.Floats=>Sys4NativeSaveSection947.Floats,
        Sys4NativeSaveField948.Strings=>Sys4NativeSaveSection947.Strings,
        Sys4NativeSaveField948.IntegerPointers=>Sys4NativeSaveSection947.PointerBanks,
        Sys4NativeSaveField948.StringPointers=>Sys4NativeSaveSection947.PointerBanks,
        Sys4NativeSaveField948.IgnoredBank5Count=>Sys4NativeSaveSection947.IgnoredBank5,
        Sys4NativeSaveField948.Records=>Sys4NativeSaveSection947.Records,
        Sys4NativeSaveField948.ManagerRange=>Sys4NativeSaveSection947.CopiedRecord,
        Sys4NativeSaveField948.CopiedRecord=>Sys4NativeSaveSection947.CopiedRecord,
        Sys4NativeSaveField948.ContainerDraws=>Sys4NativeSaveSection947.Container,
        Sys4NativeSaveField948.History=>Sys4NativeSaveSection947.Container,
        _=>Sys4NativeSaveSection947.GameHeader
    };

    // Reader457B30: expanded size twice, stored size, then the stored stream.
    // Frames the bytes only; their content belongs to the history service.
    internal static bool IsFramedHistory(byte[] bytes)
    {
        if(bytes.Length<=12)return false;
        uint expanded=Sys4NativeSaveContainer710.U(bytes,0),stored=Sys4NativeSaveContainer710.U(bytes,8);
        return expanded!=0&&expanded==Sys4NativeSaveContainer710.U(bytes,4)&&stored==(uint)(bytes.Length-12);
    }

    //00558368: seed=seed*343FD+269EC3, result=(seed>>16)&7FFF. Opcode60
    //(4276F0@42772A) and the container writer430500@430552/43055C/430569 call
    //the same routine, so each written container advances the game stream by three
    //values. This covers the numbered file only: after success40D1E0 calls40C7C0
    //(40DF61), whose shared-file writer4312B0 calls430500 again (43155C).
    internal static int Draw(ref uint state){state=unchecked(state*0x343FDu+0x269EC3u);return(int)((state>>16)&0x7FFFu);}
}

// Strict native text encoder for live strings. A port string has no record of
// its original bytes, so a character with several CP932 byte forms is refused
// instead of silently choosing one. Reasons name the index only, never text.
internal static class Sys4NativeSaveText948
{
    private static readonly Lazy<(Encoding Codec,HashSet<char> Ambiguous)> State=new Lazy<(Encoding,HashSet<char>)>(Create);
    private static (Encoding,HashSet<char>) Create()
    {
        var codec=(Encoding)Sys4TextEncoding.ShiftJis.Clone();
        codec.DecoderFallback=DecoderFallback.ExceptionFallback;codec.EncoderFallback=EncoderFallback.ExceptionFallback;
        var ambiguous=new HashSet<char>();var bytes=new byte[2];
        for(int lead=0x81;lead<=0xFC;lead++)
        {
            if(lead>=0xA0&&lead<=0xDF)continue;
            for(int trail=0x40;trail<=0xFC;trail++)
            {
                if(trail==0x7F)continue;
                bytes[0]=(byte)lead;bytes[1]=(byte)trail;string text;
                try{text=codec.GetString(bytes);}catch(ArgumentException){continue;}
                if(text.Length!=1)continue;
                bool same=false;try{same=codec.GetBytes(text).AsSpan().SequenceEqual(bytes);}catch(ArgumentException){}
                if(!same)ambiguous.Add(text[0]);
            }
        }
        return(codec,ambiguous);
    }
    // One-time table construction. Call during loading, so that the first
    // capture does not pay for it in an active frame.
    internal static int Prepare()=>State.Value.Ambiguous.Count;
    internal static char FirstAmbiguous(){foreach(char c in State.Value.Ambiguous)return c;throw new InvalidOperationException("No ambiguous character.");}
    internal static bool TryEncode(string text,out byte[] bytes,out string? reason)
    {
        bytes=Array.Empty<byte>();reason=null;if(text.Length==0)return true;
        var state=State.Value;
        foreach(char c in text)
        {
            if(c=='\0'){reason="contains a terminator";return false;}
            if(c>=0x80&&state.Ambiguous.Contains(c)){reason="has a character with more than one native byte form";return false;}
        }
        try
        {
            bytes=state.Codec.GetBytes(text);
            if(string.Equals(state.Codec.GetString(bytes),text,StringComparison.Ordinal))return true;
        }
        catch(ArgumentException){}
        bytes=Array.Empty<byte>();reason="has a character without a native byte form";return false;
    }
}
}
