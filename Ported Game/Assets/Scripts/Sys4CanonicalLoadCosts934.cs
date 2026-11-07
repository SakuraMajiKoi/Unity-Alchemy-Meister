#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
namespace Kamidori.Scripting
{
// Opt-in diagnostic wall time only. No native clock/input/state observations,
// callbacks or timing providers are supplied to the VM by this accumulator.
internal sealed class Sys4CanonicalLoadCosts934
{
    internal readonly struct Stage
    {
        internal readonly string Name;
        internal readonly double Milliseconds,TotalMilliseconds;
        internal Stage(string name,double milliseconds,double total)
        {Name=name;Milliseconds=milliseconds;TotalMilliseconds=total;}
    }
    private readonly Func<long> ticks;
    private readonly long frequency,origin;
    private long previous;
    private readonly List<Stage> stages=new();
    internal IReadOnlyList<Stage> Stages=>stages.AsReadOnly();
    internal Sys4CanonicalLoadCosts934():this(Stopwatch.GetTimestamp,Stopwatch.Frequency){}
    internal Sys4CanonicalLoadCosts934(Func<long> ticks,long frequency)
    {
        this.ticks=ticks??throw new ArgumentNullException(nameof(ticks));
        if(frequency<=0)throw new ArgumentOutOfRangeException(nameof(frequency));
        this.frequency=frequency;origin=previous=ticks();
    }
    internal void Record(string name)
    {
        if(string.IsNullOrEmpty(name))throw new ArgumentException("Numeric preparation stage needs its internal name.",nameof(name));
        long now=ticks();if(now<previous)throw new InvalidOperationException("Preparation diagnostic clock moved backwards.");
        stages.Add(new Stage(name,(now-previous)*1000.0/frequency,(now-origin)*1000.0/frequency));previous=now;
    }
}
}
namespace Kamidori.Runtime
{
internal static class Sys4CanonicalLoadCostRequest934
{
    internal const string Flag="--canonical-load-preparation-cost934";
    internal static bool Read(string[] args)
    {
        if(args==null)throw new ArgumentNullException(nameof(args));
        if(Array.IndexOf(args,Flag)<0)return false;
        if(Array.IndexOf(args,Sys4CanonicalSecondLoadRequest932.Flag)<0||!Sys4CanonicalSecondLoadRequest932.Read(args))
            throw new ArgumentException("Load934 requires the explicit guarded two-load observation;never a user profile.");
        return true;
    }
}
}
