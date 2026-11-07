#nullable enable
using System;
namespace Kamidori.Scripting
{
// Native engine+9D734. 004172F0 (1AD) publishes 57FA0; 00418360
// clears a marker deeper than the restored parent to -1. The type3 writer
// 0040D1E0 uses a nonnegative marker as its context cutoff, otherwise57FA0.
// Unknown constructor/root-replacement state is kept unknown, never guessed.
internal sealed class Sys4NativeSaveBoundary709
{
    internal bool Known { get; private set; }
    internal int Cutoff { get; private set; }
    internal int Publications { get; private set; }
    internal void Publish(int context)
    {
        if(context<0)throw new InvalidOperationException("Save boundary requires a live native context.");
        Known=true;Cutoff=context;Publications++;
    }
    internal void ReturnedTo(int parent)
    {if(Known&&Cutoff>parent)Cutoff=-1;}
    internal int RequireCutoff(int current)
    {
        if(!Known)throw new InvalidOperationException("Native save cutoff has not been established.");
        if(current<0||Cutoff>current)throw new InvalidOperationException("Native save cutoff exceeds the live context chain.");
        return Cutoff<0?current:Cutoff;
    }
}
}
