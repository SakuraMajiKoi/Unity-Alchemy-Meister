#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Runtime;

namespace Kamidori.Scripting
{
// 953: the text planners read nothing but the prepared script closure and the
// strings passed to them. Parsed scripts are immutable and shared per content
// (Sys4ScriptSources953), so the same scripts in the same order give the same
// plan. A few recent plans stay in this process's memory; any other script,
// order or string plans again. Closure, admission and reads are never skipped.
internal sealed class Sys4ClosureKey953
{
    private readonly (int Key,int Id,string Name,Sys4Script Script)[] members;
    internal Sys4ClosureKey953(IReadOnlyDictionary<int,Sys4ResolvedScript> closure)
        =>members=closure.Select(p=>(p.Key,p.Value.NumericId,p.Value.LogicalId,p.Value.Script)).ToArray();
    internal bool Matches(IReadOnlyDictionary<int,Sys4ResolvedScript> closure)
    {
        if(closure.Count!=members.Length)return false;
        int n=0;
        foreach(var p in closure)
        {
            ref readonly var m=ref members[n++];
            if(m.Key!=p.Key||m.Id!=p.Value.NumericId||!ReferenceEquals(m.Script,p.Value.Script)||!string.Equals(m.Name,p.Value.LogicalId,StringComparison.Ordinal))return false;
        }
        return true;
    }
}
internal sealed class Sys4PreparedPlans953<TPlan> where TPlan:class
{
    private const int Kept=4; // host memory bound
    private readonly List<(Sys4ClosureKey953 Closure,string[] Text,TPlan Plan)> plans=new();
    internal long Hits{get;private set;}
    internal long Misses{get;private set;}
    internal TPlan? Find(IReadOnlyDictionary<int,Sys4ResolvedScript> closure,string[] text)
    {
        lock(plans)
        {
            foreach(var p in plans)if(p.Text.AsSpan().SequenceEqual(text)&&p.Closure.Matches(closure)){Hits++;return p.Plan;}
            Misses++;return null;
        }
    }
    internal void Keep(IReadOnlyDictionary<int,Sys4ResolvedScript> closure,string[] text,TPlan plan)
    {
        var key=new Sys4ClosureKey953(closure);
        lock(plans){if(plans.Count==Kept)plans.RemoveAt(0);plans.Add((key,text,plan));}
    }
    internal void Forget(){lock(plans)plans.Clear();}
}
internal static class Sys4PartyTextPlans953
{
    internal static bool DiagnosticOriginal953;
    internal static readonly Sys4PreparedPlans953<Sys4CanonicalPartyText.Plan> Plans=new();
    // For callers that only read the plan (the restore path).
    internal static Sys4CanonicalPartyText.Plan Inspect(IReadOnlyDictionary<int,Sys4ResolvedScript> closure)
    {
        if(DiagnosticOriginal953)return Sys4CanonicalPartyText.Inspect(closure);
        var known=Plans.Find(closure,Array.Empty<string>());if(known!=null)return known;
        var made=Sys4CanonicalPartyText.Inspect(closure);Plans.Keep(closure,Array.Empty<string>(),made);return made;
    }
}
internal sealed partial class Sys4CanonicalDirectText
{
    internal static bool DiagnosticOriginalPlan953;
    internal static readonly Sys4PreparedPlans953<PlanMemory953> Plans953=new();
    // Everything Plan publishes, taken before the owner extends it.
    internal sealed class PlanMemory953
    {
        private readonly SortedSet<string> strings,templates;private readonly SortedSet<uint> characters;
        private readonly Consumer[] consumers;private readonly int[] effects,sizes;
        private readonly uint[] globals;private readonly uint[][] banks;
        private readonly long literalVisits,bankVisits,sourceVisits;private readonly int shared,added,checks;
        private readonly (int,double)[] consumerCost;
        internal readonly Sys4PreparedNativeDirectText.PreparedPanel953 Panel;
        internal readonly Sys4PreparedNativeDirectText.PreparedNumericTemplates Numeric;
        internal PlanMemory953(Sys4CanonicalDirectText r,SortedSet<uint> directGlobals,List<uint[]> directBanks,Sys4PreparedNativeDirectText.PreparedPanel953 panel,Sys4PreparedNativeDirectText.PreparedNumericTemplates numeric)
        {
            strings=new SortedSet<string>(r.Strings,StringComparer.Ordinal);templates=new SortedSet<string>(r.NumericTemplates,StringComparer.Ordinal);
            characters=new SortedSet<uint>(r.Characters);consumers=r.Consumers.ToArray();effects=(int[])r.Effects.Clone();sizes=r.Sizes.ToArray();
            globals=directGlobals.ToArray();banks=directBanks.Select(b=>(uint[])b.Clone()).ToArray();
            literalVisits=r.PlannerLiteralVisits;bankVisits=r.PlannerBankVisits;sourceVisits=r.PlannerSourceVisits;
            shared=r.SharedStringInputs768;added=r.SharedStringAdded768;checks=r.DoubleByteChecks;consumerCost=r.PlannerConsumerMilliseconds.Select(c=>(c.Id,0d)).ToArray();
            Panel=panel;Numeric=numeric;
        }
        internal Sys4CanonicalDirectText Create(SortedSet<uint> directGlobals,List<uint[]> directBanks)
        {
            var r=new Sys4CanonicalDirectText(strings,characters,templates){Effects=(int[])effects.Clone(),PlannerLiteralVisits=literalVisits,PlannerBankVisits=bankVisits,PlannerSourceVisits=sourceVisits,
                SharedStringInputs768=shared,SharedStringAdded768=added,DoubleByteChecks=checks};
            r.Consumers.AddRange(consumers);foreach(int z in sizes)r.Sizes.Add(z);r.PlannerConsumerMilliseconds.AddRange(consumerCost);
            foreach(uint g in globals)directGlobals.Add(g);foreach(var b in banks)directBanks.Add((uint[])b.Clone());
            return r;
        }
    }
    private static Sys4CanonicalDirectText PlanRemembered953(IReadOnlyDictionary<int,Sys4ResolvedScript> closure,SortedSet<uint> directGlobals,List<uint[]> directBanks,
        out System.Diagnostics.Stopwatch watch,IReadOnlyCollection<string>? sharedText,out PlanMemory953? remembered)
    {
        remembered=null;var text=sharedText==null?null:sharedText.ToArray();
        // A plan adds to these two owners; it is only repeatable from empty ones.
        bool usable=!DiagnosticOriginalPlan953&&text!=null&&directGlobals.Count==0&&directBanks.Count==0;
        if(usable&&(remembered=Plans953.Find(closure,text!))!=null)
        {
            watch=System.Diagnostics.Stopwatch.StartNew();var made=remembered.Create(directGlobals,directBanks);
            made.PlannerMilliseconds=watch.Elapsed.TotalMilliseconds;return made;
        }
        var r=Plan(closure,directGlobals,directBanks,out watch,sharedText);
        if(usable)
        {
            remembered=new PlanMemory953(r,directGlobals,directBanks,EncodePanel953(r),new Sys4PreparedNativeDirectText.PreparedNumericTemplates(r.NumericTemplates,IntegerSlot,PlainSlot965));
            Plans953.Keep(closure,text!,remembered);
        }
        return r;
    }
    // 963: fills the memory of both text planners while the load prepares images.
    // One helper task per load; it reads its own copy of the closure list, the
    // immutable parsed scripts and a captured string array, and writes only the
    // two locked plan memories. The load waits for it and then asks the memories
    // as always: another closure, order or string plans again. A failure here is
    // left to that ordinary call, which meets the same input.
    internal static System.Threading.Tasks.Task PlanAhead963(Sys4Vm vm,IReadOnlyDictionary<int,Sys4ResolvedScript> closure)
        =>PlanAhead966(closure,()=>vm.CaptureNativeSharedText768(SharedTextPlanningBudget768));
    // 966: with the strings captured before the first instruction of a start that is already running.
    internal static System.Threading.Tasks.Task PlanAhead966(IReadOnlyDictionary<int,Sys4ResolvedScript> closure,Func<string[]> sharedText)
    {
        if(DiagnosticOriginalPlan953||Sys4PartyTextPlans953.DiagnosticOriginal953||!closure.ContainsKey(PanelScript))return System.Threading.Tasks.Task.CompletedTask;
        var members=new Dictionary<int,Sys4ResolvedScript>();foreach(var p in closure)members.Add(p.Key,p.Value);
        var text=sharedText();
        return System.Threading.Tasks.Task.Run(()=>
        {
            Sys4CanonicalLoadAhead965.JoinPlans();
            try{PlanRemembered953(members,new SortedSet<uint>(),new List<uint[]>(),out _,text,out _);_=Sys4PartyTextPlans953.Inspect(members).Steps;}
            catch(Exception e)when(e is not OutOfMemoryException){}
        });
    }
    // 965: the same two plans for a closure that a load is going to have; the caller owns both inputs.
    internal const int TextBudget965=SharedTextPlanningBudget768;
    internal static void PlanFor965(IReadOnlyDictionary<int,Sys4ResolvedScript> closure,string[] text)
    {
        if(DiagnosticOriginalPlan953||Sys4PartyTextPlans953.DiagnosticOriginal953||!closure.ContainsKey(PanelScript))return;
        PlanRemembered953(closure,new SortedSet<uint>(),new List<uint[]>(),out _,text,out _);_=Sys4PartyTextPlans953.Inspect(closure).Steps;
    }
    private static Sys4PreparedNativeDirectText.PreparedPanel953 EncodePanel953(Sys4CanonicalDirectText r)
        =>new(r.Strings.Select(Sys4PreparedNativeDirectText.EncodedString.Encode).ToArray());
}
}
