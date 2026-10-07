#nullable enable
using System;
namespace Kamidori.Scripting
{
//Native ctx5940C: eleven seven-word rows. Unknown fields never become defaults.
internal sealed class Sys4NativeDigitConfigurations
{
    internal const int ProfileCount=11,WordsPerProfile=7;
    private readonly int[] words=new int[ProfileCount*WordsPerProfile];
    private readonly byte[] known=new byte[ProfileCount];
    internal bool Available(int index)=>index>=0&&index<ProfileCount&&known[index]==127&&words[index*WordsPerProfile]!=0;
    internal void Write(int index,int field,int value)
    {
        if((uint)index>=ProfileCount||(uint)field>=WordsPerProfile)throw new ArgumentOutOfRangeException();
        words[index*WordsPerProfile+field]=value;known[index]|=(byte)(1<<field);
    }
    internal int Word(int index,int field)
    {
        if((uint)index>=ProfileCount||(uint)field>=WordsPerProfile||(known[index]&(1<<field))==0)
            throw new InvalidOperationException("Native digit profile requires supplied known field.");
        return words[index*WordsPerProfile+field];
    }
}
}
