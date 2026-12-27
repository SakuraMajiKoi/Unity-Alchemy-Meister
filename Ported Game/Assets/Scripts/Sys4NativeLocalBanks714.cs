#nullable enable
using System;
using System.IO;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
// Fresh40E6B0 layout only. Header8..1C gives six inclusive bounds.
// Raw pointer buffers are zeroed, each corresponding shadow pair is FFFFFFFF.
// Their language-level interpretation is deliberately not invented here.
internal sealed class Sys4NativeLocalBanks714
{
    private readonly int[] counts;
    private readonly uint[][] rawPointers,shadows;
    internal readonly Dictionary<uint,float> Floats;
    internal readonly Sys4IntegerPointers IntegerPointers=new();
    internal readonly Dictionary<uint,Sys4StringAddress> StringPointers=new();
    //715 verified409850 writes capacity15,length0,first byte0. Project only
    // the known empty value; never invent values for its unwritten record bytes.
    internal readonly Dictionary<uint,string> Strings;
    internal readonly Sys4EntryControlState Entry=new();
    internal readonly long NativeBankAndShadowWords;
    internal int Count(int bank)=>counts[bank];
    internal uint RawPointer(int bank,uint index)=>Read(rawPointers,bank,index,1,0);
    internal uint ShadowWord(int bank,uint index,int component)
    {if((uint)component>=2)throw new InvalidDataException("Native shadow component exceeds pair.");return Read(shadows,bank,index,2,component);}
    private static uint Read(uint[][] banks,int bank,uint index,int width,int component)
    {
        if((uint)bank>=3||index>=(uint)(banks[bank].Length/width))
            throw new InvalidDataException("Native local pointer index exceeds prepared extent.");
        return banks[bank][checked((int)index*width+component)];
    }
    private Sys4NativeLocalBanks714(int[] sizes,long words)
    {
        counts=sizes;NativeBankAndShadowWords=words;
        Floats=new Dictionary<uint,float>(counts[1]);
        for(uint n=0;n<(uint)counts[1];n++)Floats.Add(n,0f);
        Strings=new Dictionary<uint,string>(counts[2]);
        for(uint n=0;n<(uint)counts[2];n++)Strings.Add(n,string.Empty);
        rawPointers=new uint[3][];shadows=new uint[3][];
        for(int bank=0;bank<3;bank++)
        {
            rawPointers[bank]=new uint[counts[bank+3]];
            shadows[bank]=new uint[checked(counts[bank+3]*2)];
            Array.Fill(shadows[bank],uint.MaxValue);
        }
    }
    internal static Sys4NativeLocalBanks714 Create(ReadOnlySpan<byte> source,
        Sys4NativeInstructionBoundaries711 boundaries,int maximumNativeWords)
    {
        var counts=Measure(source,boundaries,maximumNativeWords,out long words);
        return new Sys4NativeLocalBanks714(counts,words);
    }
    // 972: the measured extent of one immutable source. Its owner keeps the bytes private, so they need no second identity check.
    internal readonly struct Extent972
    {
        private readonly int[] counts;private readonly long words;
        internal Extent972(ReadOnlySpan<byte> source,Sys4NativeInstructionBoundaries711 boundaries,int maximumNativeWords)
        {counts=Measure(source,boundaries,maximumNativeWords,out words);}
        internal Sys4NativeLocalBanks714 Create()=>new Sys4NativeLocalBanks714((int[])counts.Clone(),words);
    }
    internal static long MeasureNativeWords(ReadOnlySpan<byte> source,
        Sys4NativeInstructionBoundaries711 boundaries,int maximumNativeWords)
    {Measure(source,boundaries,maximumNativeWords,out long words);return words;}
    private static int[] Measure(ReadOnlySpan<byte> source,
        Sys4NativeInstructionBoundaries711 boundaries,int maximumNativeWords,out long words)
    {
        boundaries.RequireSource(source);
        if(maximumNativeWords<0)throw new InvalidDataException("Native local allocation budget is negative.");
        var counts=new int[6];words=0;
        for(int bank=0;bank<6;bank++)
        {
            uint bound=Sys4NativeSaveContainer710.U(source,8+bank*4);
            long count=bound==uint.MaxValue?0:(long)bound+1;
            // Strings have native0x1C-byte records; pointer banks additionally
            // allocate their own8-byte shadow per cell. This is a native-layout
            // budget, not a claim of managed heap usage or complete allocation.
            words+=count*(bank==2?7:bank>=3?3:1);
            if(count>int.MaxValue||words>maximumNativeWords)
                throw new InvalidDataException("Native local banks/shadows exceed caller budget.");
            counts[bank]=(int)count;
        }
        return counts;
    }
}
}
