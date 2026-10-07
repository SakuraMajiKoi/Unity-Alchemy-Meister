#nullable enable
using System;
namespace Kamidori.Scripting
{
//478A40 initializes every word; manager dirtiness belongs to its caller.
internal static class Sys4NativeRecordInitializer
{
    internal static void ResetWords(uint[] words)
    {
        if(words==null||words.Length!=185)throw new ArgumentException("Native record initializer requires185 words.");
        Array.Clear(words,0,185);words[0x60/4]=words[0x64/4]=words[0x240/4]=uint.MaxValue;
        for(var at=0x6c;at<=0x1ac;at+=0x40)Identity(words,at/4);
        Identity(words,0x250/4);Identity(words,0x290/4);
    }
    private static void Identity(uint[] words,int at)
    {for(var n=0;n<16;n++)words[at+n]=n%5==0?0x3f800000u:0;}
}
}
