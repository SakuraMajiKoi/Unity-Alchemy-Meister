#nullable enable
using System;

namespace Kamidori.Scripting
{
// Three raw 4x4 matrix blocks, one saved slot, signed nesting and mode words.
// Native0047B370/0047B510 preserve bits, including NaN payloads and signed zero.
internal sealed class Sys4NativeOuterMatrixState
{
    private readonly uint[] current,saved;
    internal int NestingA5A0 {get;private set;}
    internal int CurrentModeA598 {get;private set;}
    internal int SavedModeA59C {get;private set;}
    internal Sys4NativeOuterMatrixState(uint[] current,uint[] saved,int nesting,int mode,int savedMode)
    {
        if(current.Length!=48||saved.Length!=48)throw new ArgumentException("Three raw matrix blocks required.");
        this.current=(uint[])current.Clone();this.saved=(uint[])saved.Clone();
        NestingA5A0=nesting;CurrentModeA598=mode;SavedModeA59C=savedMode;
    }
    internal uint CurrentWord(int index)=>current[index];
    internal uint SavedWord(int index)=>saved[index];
    internal void SetCurrentWord(int index,uint value)=>current[index]=value;
    private static void Identity(uint[] words)
    {for(var index=0;index<48;index++)words[index]=(index%16)%5==0?0x3F800000u:0u;}
    internal void SaveAndReset()
    {
        NestingA5A0=unchecked(NestingA5A0+1);
        if(NestingA5A0>1)return;
        Array.Copy(current,saved,48);Identity(current);
        SavedModeA59C=CurrentModeA598;CurrentModeA598=0;
    }
    internal void Restore()
    {
        NestingA5A0=unchecked(NestingA5A0-1);
        if(NestingA5A0>0)return;
        Array.Copy(saved,current,48);Identity(saved);
        CurrentModeA598=SavedModeA59C;SavedModeA59C=0;
    }
}
}
