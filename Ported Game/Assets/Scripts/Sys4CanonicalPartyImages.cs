#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
namespace Kamidori.Scripting
{
// Bounded mode4 FELLOW first-screen cache admission. Does not execute scripts,
// choose a unit or write VM state. Other menu modes/actions remain unproved.
internal sealed class Sys4CanonicalPartyImages
{
    internal const int FellowResource=17527;
    internal readonly struct Candidate
    {
        internal readonly int Resource,Site;
        internal Candidate(int resource,int site){Resource=resource;Site=site;}
    }
    internal readonly List<Candidate> Candidates=new();
    internal readonly List<(int Resource,int Width,int Height,string Sha256)> PreparedSources=new();
    internal readonly SortedSet<int> AppendUnprepared=new();
    internal int Prepared,Reused;internal long Pixels;
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Canonical Party images: "+why);}
    internal static IReadOnlyList<Candidate> Plan(Sys4ResolvedScript fellow,IEnumerable<Sys4CanonicalMapImages.Fact> mapFacts)
    {
        Require(fellow.NumericId==FellowResource,"FELLOW resource identity");var script=fellow.Script;
        Sys4Instruction At(int offset){Require(script.TryGetInstruction(offset,out var i),"missing authored site "+offset.ToString("X"));return i!;}
        bool Args(int offset,uint opcode,params (uint Type,uint Value)[] expected)
        {var i=At(offset);return i.Opcode==opcode&&i.ArgumentCount==expected.Length&&expected.Select((a,k)=>i.Argument(k).Type==a.Type&&i.Argument(k).RawValue==a.Value).All(x=>x);}
        Require(Args(0x827C,0x1F9,(0,17479),(0,192),(9,0x238A))&&Args(0x8260,0x51,(9,0x238A),(0,0),(0,1)),"FELLOW literal UI source17479/slot192/key-1");
        Require(Args(0x88AC,0x1F9,(9,0x2389),(0,194),(9,0x238A))&&Args(0x8890,0x51,(9,0x238A),(0,0),(0,2)),"FELLOW ordinary portrait source/slot194/key-2");
        Require(Args(0x8574,0x5A,(9,0x238A),(3,0),(0,4))&&Args(0x8590,0xA0,(9,0x238A),(0,uint.MaxValue),(0,0x21C6)),"FELLOW mode4 portrait selector branch");
        Require(Args(0x869C,0x55,(9,0x2066),(0,2))&&Args(0x86F4,0x55,(9,0x2066),(0,1))&&Args(0x8714,0x55,(9,0x2066),(0,0))&&Args(0x8734,0x55,(9,0x2066),(0,0)),"FELLOW mode4 selects master columns0..2");
        Require(Args(0x8784,0x12C,(12,2),(3,0x2D3018),(12,5),(0,17),(9,0x2066))&&Args(0x8834,0x12C,(12,2),(3,0x2B10BC),(3,0x2A9B8B),(0,17),(9,0x2066)),"FELLOW same master portrait producers as verified map planner");
        var result=new List<Candidate>{new(17479,0x827C)};var seen=new HashSet<int>{17479};
        foreach(var fact in mapFacts.Where(x=>x.Kind==Sys4CanonicalMapImages.FactKind.Portrait).OrderBy(x=>x.Resource))
        {
            Require(fact.Resource>0&&fact.Divided&&fact.Key==0,"same-profile admitted portrait fact required (base or mounted append, 668)");
            if(seen.Add(fact.Resource))result.Add(new Candidate(fact.Resource,0x88AC));
        }
        return result;
    }
    internal sealed class EntryPlan
    {
        internal readonly List<Candidate> Candidates=new();
        internal readonly SortedSet<int> AppendUnprepared=new();
    }
    internal static EntryPlan PlanEntry(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,IEnumerable<Sys4CanonicalMapImages.Fact> mapFacts)
    {
        Require(scripts.TryGetValue(FellowResource,out var fellow),"entry requires prepared FELLOW");
        Require(scripts.TryGetValue(17513,out var toolList),"entry requires authored SETTOOLLIST bounds");
        var result=new EntryPlan();result.Candidates.AddRange(Plan(fellow!,mapFacts));
        var seen=new HashSet<int>(result.Candidates.Select(x=>x.Resource));
        void Match(Sys4Script script,int offset,uint opcode,params (uint Type,uint Value)[] args)
        {Require(script.TryGetInstruction(offset,out var i)&&i.Opcode==opcode&&i.ArgumentCount==args.Length&&args.Select((a,k)=>i.Argument(k).Type==a.Type&&i.Argument(k).RawValue==a.Value).All(x=>x),"entry image/bounds contract at"+offset.ToString("X"));}
        var f=fellow!.Script;
        Require(f.Instructions.Where(i=>i.Opcode is 0x1F9 or 0x249).Select(i=>i.ByteOffset).SequenceEqual(new[]{0x827C,0x88AC,0xC5A8,0xE100,0xEB50,0x10D1C}),"all direct FELLOW image-load sites classified");
        Match(f,0xC5A8,0x1F9,(9,0x2389),(9,0x2069),(9,0x238A));Match(f,0xC58C,0x51,(9,0x238A),(0,0),(0,2));
        Match(f,0xC464,0x12C,(12,2),(3,0x2D3018),(12,5),(0,17),(0,4));
        Match(f,0xC514,0x12C,(12,2),(3,0x2B10BC),(3,0x2A9B8B),(0,17),(0,4));
        Match(f,0xE100,0x1F9,(12,2),(9,0x2069),(9,0x238B));Match(f,0xE0C8,0x61,(12,2),(3,0x2DB4E8),(9,0x1C5A));Match(f,0xE0E4,0x51,(9,0x238B),(0,0),(0,1));
        Match(f,0xEB50,0x1F9,(12,2),(9,0x2069),(9,0x238B));Match(f,0xEB18,0x61,(12,2),(3,0x3A10C8),(9,0x1C63));Match(f,0xEB34,0x51,(9,0x238B),(0,0),(0,1));
        Match(f,0x10D1C,0x1F9,(9,0x2389),(0,198),(9,0x238A));Match(f,0x10CB4,0x61,(12,2),(3,0x3A10C8),(3,0x3A10C7));Match(f,0x10D00,0x51,(9,0x238A),(0,0),(0,1));
        Match(toolList!.Script,0xBC,0x5C,(9,0x1775),(9,2),(0,2000));
        Match(toolList.Script,0xD28,0x5C,(9,0x1775),(9,0),(0,1000));
        // The next indexed base alone is insufficient: SETTOOLLIST's 0x12F
        // sort reads the cost bank3A14B0 with1000entries. Keep costs out of IDs.
        Match(toolList.Script,0xCC8,0x12F,(9,5),(3,0x3A14B0),(9,0xFA5),(0,1000));
        foreach(var source in scripts.Values.OrderBy(x=>x.NumericId))foreach(var i in source.Script.Instructions)
        {
            if(i.Opcode!=0x55||i.ArgumentCount!=2||i.Argument(0).Type!=3||i.Argument(1).Type!=0)continue;
            var cell=i.Argument(0).RawValue;var site=0;
            if((cell>=0x2B10BC&&cell<0x2B570C&&(cell-0x2B10BC)%17==4)||(cell>=0x2D3018&&cell<0x2DB4E8&&(cell-0x2D3018)%17==4))site=0xC5A8;
            else if(cell>=0x2DB4E8&&cell<0x2DBCB8)site=0xE100;
            else if(cell>=0x3A10C8&&cell<0x3A14B0)site=0xEB50;
            if(site==0)continue;var id=unchecked((int)i.Argument(1).RawValue);if(id<=0)continue;
            if(Sys4CanonicalScriptClosure.AppendUnmounted(id,scripts)){result.AppendUnprepared.Add(id);continue;}
            if(seen.Add(id))result.Candidates.Add(new Candidate(id,site));
        }
        return result;
    }
    internal static Sys4CanonicalPartyImages PrepareEntry(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,IEnumerable<Sys4CanonicalMapImages.Fact> mapFacts,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepareImage)
    {
        var plan=PlanEntry(scripts,mapFacts);var result=PrepareCandidates(plan.Candidates,loader,prepareImage);result.AppendUnprepared.UnionWith(plan.AppendUnprepared);return result;
    }
    internal static EntryPlan PlanInteractive(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,IEnumerable<Sys4CanonicalMapImages.Fact> mapFacts)
    {
        var plan=PlanEntry(scripts,mapFacts);
        Require(scripts.TryGetValue(17507,out var status),"interactive Party requires FELLOWSTATUS");
        Require(status!.NumericId==17507,"interactive Party requires exact FELLOWSTATUS identity");
        bool Match(int offset,uint op,params (uint Type,uint Value)[] args)
            =>status!.Script.TryGetInstruction(offset,out var i)&&i.Opcode==op&&i.ArgumentCount==args.Length&&args.Select((a,n)=>i.Argument(n).Type==a.Type&&i.Argument(n).RawValue==a.Value).All(x=>x);
        Require(Match(0x2B84,0x12C,(12,0),(3,0x538C4),(3,0x2A9B89),(0,15),(0,3))&&
            Match(0x2BCC,0x12C,(12,0),(3,0x538C4),(3,0x2A9B89),(0,15),(0,3))&&
            Match(0x2BF8,0x51,(9,0x887),(0,0),(0,1))&&Match(0x2C14,0x1F9,(12,0),(0,194),(9,0x887)),
            "FELLOWSTATUS runtime-unit column3 ordinary portrait/key-1 source contract");
        var seen=new HashSet<int>(plan.Candidates.Select(x=>x.Resource));
        foreach(var script in scripts.Values.OrderBy(x=>x.NumericId))foreach(var i in script.Script.Instructions)
        {
            if(i.Opcode!=0x55||i.ArgumentCount!=2||i.Argument(0).Type!=3||i.Argument(1).Type!=0)continue;
            var cell=i.Argument(0).RawValue;
            if(!((cell>=0x2B10BC&&cell<0x2B570C&&(cell-0x2B10BC)%17==3)||(cell>=0x2D3018&&cell<0x2DB4E8&&(cell-0x2D3018)%17==3)))continue;
            var id=unchecked((int)i.Argument(1).RawValue);if(id<=0)continue;
            if(Sys4CanonicalScriptClosure.AppendUnmounted(id,scripts)){plan.AppendUnprepared.Add(id);continue;}
            if(seen.Add(id))plan.Candidates.Add(new Candidate(id,0x2C14));
        }
        return plan;
    }
    internal static Sys4CanonicalPartyImages PrepareInteractive(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,IEnumerable<Sys4CanonicalMapImages.Fact> mapFacts,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepareImage)
    {
        var plan=PlanInteractive(scripts,mapFacts);var result=PrepareCandidates(plan.Candidates,loader,prepareImage);result.AppendUnprepared.UnionWith(plan.AppendUnprepared);return result;
    }
    internal static Sys4CanonicalPartyImages Prepare(Sys4ResolvedScript fellow,IEnumerable<Sys4CanonicalMapImages.Fact> mapFacts,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepareImage)
    {
        return PrepareCandidates(Plan(fellow,mapFacts),loader,prepareImage);
    }
    private static Sys4CanonicalPartyImages PrepareCandidates(IEnumerable<Candidate> candidates,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepareImage)
    {
        var result=new Sys4CanonicalPartyImages();result.Candidates.AddRange(candidates);
        using var ahead953=loader.ReadAhead953(result.Candidates.Select(c=>c.Resource));
        foreach(var candidate in result.Candidates)
        {
            if(loader.HasVariant(candidate.Resource,0,false)){result.Reused++;continue;}
            var image=prepareImage(candidate.Resource,false);result.Prepared++;result.Pixels+=(long)image.Width*image.Height;
            result.PreparedSources.Add((candidate.Resource,image.Width,image.Height,image.SourceSha256));
        }
        return result;
    }
}
}
