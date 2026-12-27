#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
// Party description text (Doc/CanonicalPartyActions654.md, 658 frontier). FELLOW draws
// item and skill descriptions through two authored table calls: 0x61 local-ptr2 =
// G[base+G[index]] then call-script local-ptr2, after literal font state 0x75 16,
// 0x2BD 0, 0x1A5 global-string 0x27A (ADV window 9). Columns: items base 0x2D2848,
// stride 2000 (ITINIT writes indices 1..1999; every 0x2D2846-indexed column pair in
// the effective corpus is 2000 apart); skills base 0x3B1298, stride 1000 (0x3A10C7
// columns). Targets are the literal base-game script writes into each column of the
// canonical closure. Append (0x0100xxxx+) targets are outside the literal-resource
// filter and stay fail-closed at draw time. Planning only; the ADV owner prepares.
// 660: when FIELD Info (17528) is in the closure, its page description calls join with the
// same audited literal caller state: INFO1 missions 3D1205[3CAC74] (FAMES), INFO3/INFO4
// items 2D2848, INFO6 skills 3B1298, INFO7 characters 3D2016[3D19D5] (CIMES), INFO8 lexicon
// 3D3C37[3D20DE] (VIMES). INFO3's two STINIT-table calls (3D42E0[L3FF]) must reach text-free scripts.
// 662: when FIELD Config (17530) is in the closure, the CONFIG2 Text and CONFIG4 Character message samples
// (window 7, literal 0x196/0x6E) join with their literal state: 0x75 size22, 0x1A5 global-string 0x279,
// 0x2BD weight1 (the branch taken while G[306C]!=2).
internal static class Sys4CanonicalPartyText
{
    internal sealed class Column
    {
        internal uint Base, Index;internal int Stride,CallOffset,Caller=FellowResource;
        internal readonly SortedSet<int> Targets=new();
    }
    internal sealed class Plan
    {
        internal readonly List<Column> Columns=new();
        internal readonly List<Sys4Script> Scripts=new();
        internal int[] Sizes=Array.Empty<int>(),Weights=Array.Empty<int>();
        internal bool AuthorsFace;
        internal readonly SortedSet<string> UiStrings=new(StringComparer.Ordinal);
        internal int[] HistoryReplaySizes=Array.Empty<int>();
        private volatile Steps971? steps;
        // Once, after the plan is complete. Read only.
        internal Steps971 Steps=>steps??=new Steps971(this);
    }
    // 971: what the text preparation of a plan asks for, in its order, decided once: a text whose characters all occur in earlier shown texts has
    // nothing left to prepare (Sys4NativeAdvText.Coverage953) and is only counted. Holds only while no text is refused; Plain says that none can be.
    internal sealed class Steps971
    {
        internal sealed class Part{internal string[] Shows=Array.Empty<string>();internal (string? Base,string Reading)[] Rubies=Array.Empty<(string?,string)>();internal int Shown,Held;}
        internal readonly Part[] Scripts;internal readonly string[] Ui;internal readonly int UiHeld;internal readonly bool Plain=true;
        internal Steps971(Plan plan)
        {
            var known=new Dictionary<string,Sys4PreparedTextTokens940>(StringComparer.Ordinal);var codes=new HashSet<uint>();var accepted=false;var plain=true;
            Sys4PreparedTextTokens940 Tokens(string text)
            {
                if(known.TryGetValue(text,out var made))return made;known.Add(text,made=new Sys4PreparedTextInput940(Sys4TextEncoding.ShiftJis.GetBytes(text)).Parsed);
                foreach(var t in made.Tokens)if(t.Truncated||!t.Wide&&(t.Code<0x20||t.Code==0x7f))plain=false;return made;
            }
            bool Holds(string text){var tokens=Tokens(text).Tokens;if(!accepted)return false;foreach(var t in tokens)if(!codes.Contains(t.Code))return false;return true;}
            Scripts=plan.Scripts.Select(script=>
            {
                var part=new Part();var shows=new List<string>();var rubies=new List<(string?,string)>();
                foreach(var i in script.Instructions)
                    if(i.Opcode==0x6e&&i.ArgumentCount==2&&i.Argument(1).Type==2&&script.TryGetDataString(i.Argument(1).RawValue,out var text))
                    {
                        part.Shown++;if(Holds(text!)){part.Held++;continue;}
                        shows.Add(text!);accepted=true;foreach(var t in Tokens(text!).Tokens)codes.Add(t.Code);
                    }
                foreach(var i in script.Instructions)
                    if(i.Opcode==0x196&&i.ArgumentCount==3&&i.Argument(1).Type==2&&i.Argument(2).Type==2&&script.TryGetDataString(i.Argument(1).RawValue,out var shown)&&script.TryGetDataString(i.Argument(2).RawValue,out var reading))
                    {var held=Holds(shown!);if(held)part.Held++;rubies.Add((held?null:shown,reading!));}
                part.Shows=shows.ToArray();part.Rubies=rubies.ToArray();return part;
            }).ToArray();
            var ui=new List<string>();foreach(var text in plan.UiStrings)if(Holds(text))UiHeld++;else ui.Add(text);
            Ui=ui.ToArray();Plain=plain;
        }
    }
    internal const int FellowResource=17527;
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Party text preparation: "+why);}
    private static string Describe(Sys4Script script,int offset)=>script.TryGetInstruction(offset,out var i)?"op"+i.Opcode.ToString("X")+" n"+i.ArgumentCount+(i.ArgumentCount>0?" t"+i.Argument(0).Type+" v"+i.Argument(0).RawValue:""):"none";
    // (caller, lookup offset, size offset, weight offset, face offset, base, index, stride)
    private static readonly (int Caller,int Lookup,int Size,int Weight,int Face,uint Base,uint Index,int Stride)[] Sites={
        (FellowResource,0x10B4C,0x10A8C,0x10AF4,0x10AE8,0x2D2848,0x2D2846,2000),
        (FellowResource,0x10C8C,0x10BCC,0x10C34,0x10C28,0x3B1298,0x3A10C7,1000)};
    internal const int InfoResource=17528;
    private static readonly (int Caller,int Lookup,int Size,int Weight,int Face,uint Base,uint Index,int Stride)[] InfoSites={
        (17656,0x4024,0x3F64,0x3FCC,0x3FC0,0x3D1205,0x3CAC74,2000),
        (17658,0x565C,0x559C,0x5604,0x55F8,0x2D2848,0x2D2846,2000),
        (17659,0x3EE0,0x3E20,0x3E88,0x3E7C,0x2D2848,0x2D2846,2000),
        (17661,0x3524,0x3464,0x34CC,0x34C0,0x3B1298,0x3A10C7,1000),
        (17662,0x3AA4,0x39E4,0x3A4C,0x3A40,0x3D2016,0x3D19D5,200),
        (17663,0x3690,0x35D0,0x3638,0x362C,0x3D3C37,0x3D20DE,1000)};
    // INFO3 STINIT table calls: lookup offsets of 0x61 ptr2=3D42E0[L3FF] (call at +0x1C).
    private static readonly int[] InfoNonText={0x3068,0x3488};
    private static readonly int[] InfoPages={17656,17657,17658,17659,17660,17661,17662,17663};
    internal const int ConfigResource=17530;
    // (page, size offset, face offset, weight offset, first sample text op)
    private static readonly (int Page,int Size,int Face,int Weight,int Sample)[] ConfigSamples={(17639,0x7390,0x73EC,0x73F8,0x74E0),(17641,0x77EC,0x7848,0x7854,0x7918)};
    //HISTORY4E64 indexes CNINIT's character-name bank802 with stride5.
    //Only names belonging to authored portrait rows are admitted, never scene text.
    internal static IReadOnlyCollection<string> HistoryNames(IReadOnlyDictionary<int,Sys4ResolvedScript> closure)
    {
        var history=closure[Sys4CanonicalHistoryImages679.History].Script;var init=closure[Sys4CanonicalHistoryImages679.CharacterNames].Script;
        void Match(int at,uint op,params (int,uint)[] args)=>Require(history.TryGetInstruction(at,out var i)&&i.Opcode==op&&i.ArgumentCount==args.Length&&Enumerable.Range(0,args.Length).All(n=>i.Argument(n).Type==args[n].Item1&&i.Argument(n).RawValue==args[n].Item2),"HISTORY name contract @"+at.ToString("X"));
        Match(0x4E64,0x12C,(14,0),(5,802),(9,627),(0,5),(9,628));Match(0x4E90,0x6E,(0,8),(14,0));
        Match(0x4304,0x75,(0,20));Match(0x4360,0x1A5,(5,633));Match(0x436C,0x2BD,(0,1));
        Match(0x5110,0x75,(0,22));Match(0x516C,0x1A5,(5,633));Match(0x5178,0x2BD,(0,1));
        Sys4CanonicalHistoryImages679.PlanPortraits(history,init);
        var rows=init.Instructions.Where(i=>i.Opcode==0x55&&i.Argument(0).RawValue>=1037468&&i.Argument(0).RawValue<1039468).Select(i=>i.Argument(0).RawValue-1037468).ToHashSet();
        var names=new SortedSet<string>(StringComparer.Ordinal);
        foreach(var i in init.Instructions.Where(i=>i.Opcode==0x192))
        {
            Require(i.ArgumentCount==2&&i.Argument(0).Type==5&&i.Argument(1).Type==2,"CNINIT name literal writer");
            var cell=i.Argument(0).RawValue;Require(cell>=802&&rows.Contains((cell-802)/5),"CNINIT name belongs to portrait row");
            Require(init.TryGetDataString(i.Argument(1).RawValue,out var value),"CNINIT name literal available");names.Add(value!);
        }
        return names;
    }
    internal static Plan Inspect(IReadOnlyDictionary<int,Sys4ResolvedScript> closure)
    {
        Require(closure.TryGetValue(FellowResource,out var fellowResolved)&&fellowResolved.NumericId==FellowResource,"FELLOW in canonical closure");
        var plan=new Plan();var snapshot=closure.Values.ToArray();
        var sites=Sites.AsEnumerable();
        if(closure.ContainsKey(InfoResource))
        {
            foreach(var page in InfoPages)Require(closure.TryGetValue(page,out var r)&&r.NumericId==page,"Info page in canonical closure: "+page);
            sites=sites.Concat(InfoSites);
            foreach(var plain in new[]{InfoResource,17657,17660})
                Require(!closure[plain].Script.Instructions.Any(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type!=0),"no dynamic call sites in "+plain);
            var info3=closure[17658].Script;
            foreach(var lookupAt in InfoNonText)
            {
                Require(info3.TryGetInstruction(lookupAt,out var lookup)&&lookup.Opcode==0x61&&lookup.Argument(0).Type==12&&lookup.Argument(0).RawValue==2&&lookup.Argument(1).Type==3&&lookup.Argument(1).RawValue==0x3D42E0&&lookup.Argument(2).Type==9&&lookup.Argument(2).RawValue==0x3FF,"INFO3 STINIT table lookup @"+lookupAt.ToString("X"));
                Require(info3.TryGetInstruction(lookupAt+0x1C,out var call)&&call.Opcode==3&&call.Argument(0).Type==12&&call.Argument(0).RawValue==2,"INFO3 STINIT table call");
            }
            // Closure-builder bound for call tables: literal script writes into [base,base+4096).
            var stTargets=snapshot.SelectMany(r=>r.Script.Instructions).Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(0).RawValue>=0x3D42E0&&i.Argument(0).RawValue<0x3D42E0+4096&&i.Argument(1).Type==0&&Sys4CanonicalScriptClosure.LiteralResource(i.Argument(1).RawValue))
                .Select(i=>unchecked((int)i.Argument(1).RawValue)).Where(closure.ContainsKey).Distinct().ToArray();
            Require(stTargets.Length!=0&&stTargets.All(t=>!closure[t].Script.Instructions.Any(i=>i.Opcode is 0x6E or 0x196 or 0x204)),"INFO3 STINIT-table targets are text-free");
        }
        var siteArray=sites.ToArray();
        foreach(var caller in siteArray.Select(x=>x.Caller).Distinct())
        {
            var expected=siteArray.Where(x=>x.Caller==caller).Select(x=>x.Lookup+0x1C).Concat(caller==17658?InfoNonText.Select(x=>x+0x1C):Array.Empty<int>()).OrderBy(x=>x);
            var actual=closure[caller].Script.Instructions.Where(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type!=0).Select(i=>i.ByteOffset).OrderBy(x=>x);
            Require(actual.SequenceEqual(expected),"complete audited dynamic call sites in "+caller);
        }
        foreach(var site in siteArray)
        {
            var fellow=closure[site.Caller].Script;
            Require(fellow.TryGetInstruction(site.Lookup,out var lookup)&&lookup.Opcode==0x61&&lookup.ArgumentCount==3,"table lookup @"+site.Lookup.ToString("X"));
            Require(lookup.Argument(0).Type==12&&lookup.Argument(0).RawValue==2&&lookup.Argument(1).Type==3&&lookup.Argument(1).RawValue==site.Base&&lookup.Argument(2).Type==3&&lookup.Argument(2).RawValue==site.Index,"table lookup operands");
            Require(fellow.TryGetInstruction(site.Lookup+0x1C,out var call)&&call.Opcode==3&&call.Argument(0).Type==12&&call.Argument(0).RawValue==2,"call through looked-up pointer");
            Require(fellow.TryGetInstruction(site.Size,out var size)&&size.Opcode==0x75&&size.Argument(0).Type==0&&size.Argument(0).RawValue==16,"literal size16 @"+site.Size.ToString("X")+" observed "+Describe(fellow,site.Size));
            Require(fellow.TryGetInstruction(site.Weight,out var weight)&&weight.Opcode==0x2BD&&weight.Argument(0).Type==0&&weight.Argument(0).RawValue==0,"literal weight0");
            Require(fellow.TryGetInstruction(site.Face,out var face)&&face.Opcode==0x1A5&&face.Argument(0).Type==5&&face.Argument(0).RawValue==0x27A,"face global-string27A");
            var column=new Column{Base=site.Base,Index=site.Index,Stride=site.Stride,CallOffset=call.ByteOffset,Caller=site.Caller};
            foreach(var resolved in snapshot)foreach(var i in resolved.Script.Instructions)
            {
                if(i.Opcode!=0x55||i.ArgumentCount!=2||i.Argument(0).Type!=3||i.Argument(1).Type!=0)continue;
                var g=i.Argument(0).RawValue;if(g<site.Base||g>=site.Base+(uint)site.Stride)continue;
                var v=i.Argument(1).RawValue;if(!Sys4CanonicalScriptClosure.LiteralResource(v))continue;
                column.Targets.Add(unchecked((int)v));
            }
            Require(column.Targets.Count!=0,"column has literal targets");
            foreach(var t in column.Targets)
            {
                Require(closure.TryGetValue(t,out var target)&&target.NumericId==t,"description target in canonical closure: "+t);
                var shows=target!.Script.Instructions.Where(i=>i.Opcode==0x6E).ToArray();
                Require(shows.All(i=>i.ArgumentCount==2&&i.Argument(1).Type==2),"description target draws literals only: "+t);
                Require(!target.Script.Instructions.Any(i=>i.Opcode is 0x75 or 0x2BD or 0x1A5),"description target inherits caller font state: "+t);
                if(!plan.Scripts.Contains(target.Script))plan.Scripts.Add(target.Script);
            }
            plan.Columns.Add(column);
        }
        var sizes=new List<int>{16};var weights=new List<int>{0};
        if(closure.ContainsKey(ConfigResource))
        {
            foreach(var sample in ConfigSamples)
            {
                Require(closure.TryGetValue(sample.Page,out var r)&&r.NumericId==sample.Page,"Config page in canonical closure: "+sample.Page);var s=r!.Script;
                Require(s.TryGetInstruction(sample.Size,out var size)&&size.Opcode==0x75&&size.Argument(0).Type==0&&size.Argument(0).RawValue==22,"Config sample literal size22 @"+sample.Size.ToString("X")+" observed "+Describe(s,sample.Size));
                Require(s.TryGetInstruction(sample.Face,out var face)&&face.Opcode==0x1A5&&face.Argument(0).Type==5&&face.Argument(0).RawValue==0x279,"Config sample face global-string279");
                Require(s.TryGetInstruction(sample.Weight,out var weight)&&weight.Opcode==0x2BD&&weight.Argument(0).Type==0&&weight.Argument(0).RawValue==1,"Config sample literal weight1");
                Require(s.TryGetInstruction(sample.Sample,out var first)&&first.Opcode==0x196,"Config sample ruby @"+sample.Sample.ToString("X"));
                // Window-0 sample text is literal; window-9 help (local string pointer) belongs to the GSMES string plan.
                Require(s.Instructions.Where(i=>i.Opcode is 0x6E or 0x196&&i.Argument(0).Type==0&&i.Argument(0).RawValue==0).All(i=>Enumerable.Range(1,i.ArgumentCount-1).All(k=>i.Argument(k).Type==2)),"Config window-0 text is literal: "+sample.Page);
                if(!plan.Scripts.Contains(s))plan.Scripts.Add(s);
            }
            sizes.Add(22);weights.Add(1);
        }
        if(closure.ContainsKey(Sys4CanonicalHistoryImages679.History))
        {plan.UiStrings.UnionWith(HistoryNames(closure));plan.HistoryReplaySizes=new[]{20,22};sizes.AddRange(plan.HistoryReplaySizes);weights.Add(1);}
        plan.Sizes=sizes.Distinct().ToArray();plan.Weights=weights.Distinct().ToArray();plan.AuthorsFace=true;
        return plan;
    }
}
}
