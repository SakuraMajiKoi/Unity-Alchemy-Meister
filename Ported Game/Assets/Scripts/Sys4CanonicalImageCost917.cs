#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
namespace Kamidori.Scripting
{
// Optionalwall observation only;never reads native clocks/state or supplies
// textures. Cached/unfinished phases remain explicit rather than invented0.
internal sealed class Sys4CanonicalImageCost917
{
    internal sealed class Sample
    {
        internal long PassBefore,Frame;
        internal string Source="";
        internal int Resource,HeaderDelta;
        internal uint Key;
        internal bool Divided,Cached,NewBlack,Completed;
        internal int? Width,Height,Edge;
        internal double? HeaderMs,BlackMs,VariantMs;
        internal double TotalMs;
        internal readonly long Began=Stopwatch.GetTimestamp();
        internal static double Elapsed(long began)=>(Stopwatch.GetTimestamp()-began)*1000.0/Stopwatch.Frequency;
        private static string N(double? n)=>n.HasValue?n.Value.ToString("R",CultureInfo.InvariantCulture):"NA";
        internal string ToTsv()=>string.Join("\t",PassBefore,Frame,Source,Resource,Key,Divided,Cached,NewBlack,Completed,
            Width?.ToString()??"NA",Height?.ToString()??"NA",Edge?.ToString()??"NA",HeaderDelta,N(HeaderMs),N(BlackMs),N(VariantMs),N(TotalMs));
    }
    internal const string Header="passBefore\tframe\tsource\tresource\tkey\tdivided\tcached\tnewBlack\tcompleted\twidth\theight\tedge\theaderDelta\theaderMs\tblackMs\tvariantMs\ttotalMs";
    internal readonly List<Sample> Samples=new();
    internal int Dropped{get;private set;}
    internal void Record(Sample sample)
    {sample.TotalMs=Sample.Elapsed(sample.Began);if(Samples.Count<Sys4VmFrameCostProbe902.MaximumSamples)Samples.Add(sample);else Dropped++;}
}
}
