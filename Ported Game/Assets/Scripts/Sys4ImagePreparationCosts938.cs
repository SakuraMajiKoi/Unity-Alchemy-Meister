#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace Kamidori.Scripting
{
// Optional private diagnostic. No pixels/paths/text, VM clocks or state writes.
internal sealed class Sys4ImagePreparationCosts938:IDisposable
{
    [ThreadStatic] private static Sys4ImagePreparationCosts938? current;
    private readonly int thread=Thread.CurrentThread.ManagedThreadId;
    private bool disposed;
    internal readonly List<Sample> Samples=new();
    internal int Dropped{get;private set;}
    internal sealed class Sample
    {
        private readonly Stopwatch watch=Stopwatch.StartNew();
        private double last;
        internal readonly int Resource;
        internal readonly uint Key;
        internal readonly bool Divided;
        internal readonly List<(string Stage,double Milliseconds)> Stages=new();
        internal int Width,Height;
        internal bool Complete;
        internal double TotalMilliseconds=>last;
        internal Sample(int resource,uint key,bool divided){Resource=resource;Key=key;Divided=divided;}
        internal void Mark(string name){var elapsed=watch.Elapsed.TotalMilliseconds;Stages.Add((name,elapsed-last));last=elapsed;}
    }
    internal Sys4ImagePreparationCosts938()
    {
        if(current!=null)throw new InvalidOperationException("One scoped image-preparation observer required.");
        current=this;
    }
    internal static Sample? Begin(int resource,uint key,bool divided)
    {
        var owner=current;if(owner==null)return null;
        if(owner.Samples.Count>=Sys4VmFrameCostProbe902.MaximumSamples){owner.Dropped++;return null;}
        var sample=new Sample(resource,key,divided);owner.Samples.Add(sample);return sample;
    }
    public void Dispose()
    {
        if(disposed)return;
        if(thread!=Thread.CurrentThread.ManagedThreadId||!ReferenceEquals(current,this))throw new InvalidOperationException("Image observer requires its original thread/scope.");
        current=null;disposed=true;
    }
}
}
