#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
namespace Kamidori.Scripting
{
// 660 FIELD Info (INFO17528 → INFO1..8 17656..17663) cold image admission. Does not
// execute scripts or write VM state. Every direct image-load site in INFO/INFO1..8 is
// classified structurally (fails closed); computed sources are the literal ids that
// authored initializers write into the exact table ranges those sites read.
internal sealed class Sys4CanonicalInfoImages
{
    internal const int Info=17528;
    internal static readonly int[] Pages={17656,17657,17658,17659,17660,17661,17662,17663};
    internal readonly struct Candidate{internal readonly int Resource,Page,Site,Writer,WriterOffset;internal readonly uint Cell;internal Candidate(int resource,int page,int site,int writer=0,int writerOffset=0,uint cell=0){Resource=resource;Page=page;Site=site;Writer=writer;WriterOffset=writerOffset;Cell=cell;}}
    internal sealed class InfoPlan
    {
        internal readonly List<Candidate> Candidates=new();
        internal readonly SortedSet<int> AppendUnprepared=new();
        internal readonly SortedDictionary<string,int> PerTable=new();
    }
    internal readonly List<Candidate> Candidates=new();
    internal readonly SortedSet<int> AppendUnprepared=new();
    internal int Prepared,Reused;internal long Pixels;
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Canonical Info images: "+why);}
    private readonly struct Table
    {
        internal readonly string Name;internal readonly uint Base,Count,Stride,Column;internal readonly int Page,Site;
        internal Table(string name,uint b,uint count,uint stride,uint column,int page,int site){Name=name;Base=b;Count=count;Stride=stride;Column=column;Page=page;Site=site;}
        internal bool Contains(uint cell)=>cell>=Base&&cell<Base+Count*Stride&&(cell-Base)%Stride==Column;
    }
    // Ranges: items 2DB4E8[2000] and skills 3A10C8[1000] (the Party planner's bounds), master
    // character rows 2B10BC[*,17] column7 up to 2B570C, contract images 3B6E92 indexed by the
    // CHECKCONTRACT contract id (<2000), AMINIT2 13E874[100] (resource 17694 authors the next array from +100), and 3D1F4E[200] (neighbour arrays 3D1E86/3D2016 are 200 apart).
    private static readonly Table[] Tables={
        new("contract3B6E92",0x3B6E92,2000,1,0,17657,0x318C),
        new("item2DB4E8",0x2DB4E8,2000,1,0,17658,0x5520),
        new("portrait2B10BCc7",0x2B10BC,(0x2B570C-0x2B10BC)/17,17,7,17658,0x7AF4),
        new("am13E874",0x13E874,100,1,0,17658,0x7EA8),
        new("skill3A10C8",0x3A10C8,1000,1,0,17661,0x33E8),
        new("ci3D1F4E",0x3D1F4E,200,1,0,17662,0x36A0)};
    internal static InfoPlan Plan(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
    {
        Sys4Script S(int id){Require(scripts.TryGetValue(id,out var r)&&r.NumericId==id,"prepared Info script "+id);return r!.Script;}
        void Match(int id,int offset,uint opcode,params (uint Type,uint Value)[] args)
        {var s=S(id);Require(s.TryGetInstruction(offset,out var i)&&i.Opcode==opcode&&i.ArgumentCount==args.Length&&args.Select((a,k)=>i.Argument(k).Type==a.Type&&i.Argument(k).RawValue==a.Value).All(x=>x),"image contract "+id+"@"+offset.ToString("X"));}
        void Sites(int id,params int[] offsets)=>Require(S(id).Instructions.Where(i=>i.Opcode is 0x1F9 or 0x249).Select(i=>i.ByteOffset).SequenceEqual(offsets),"all direct image-load sites classified in "+id);
        (uint,uint) K(uint local)=>(9,local);
        // INFO: literal UI sheet 17664 → slot192, key local0=0-1.
        Sites(Info,0x25C);Match(Info,0x240,0x51,K(0),(0,0),(0,1));Match(Info,0x25C,0x1F9,(0,17664),(0,192),K(0));
        Sites(17656);Sites(17663);
        Sites(17657,0x318C);Match(17657,0x3138,0x61,(12,2),(3,0x3B6E92),K(0xFC5));Match(17657,0x3170,0x51,K(0xFC9),(0,0),(0,1));Match(17657,0x318C,0x1F9,(12,2),K(0xFC8),K(0xFC9));
        Sites(17658,0x5520,0x7AF4,0x7EA8,0x80E8);
        Match(17658,0x54E8,0x61,(12,2),(3,0x2DB4E8),(3,0x2D2846));Match(17658,0x5504,0x51,K(0x5A77),(0,0),(0,1));Match(17658,0x5520,0x1F9,(12,2),(0,195),K(0x5A77));
        Match(17658,0x7AAC,0x12C,(12,2),(3,0x2B10BC),K(0x5A0D),(0,17),(0,7));Match(17658,0x7AD8,0x51,K(0x5A77),(0,0),(0,1));Match(17658,0x7AF4,0x1F9,(12,2),(0,197),K(0x5A77));
        Match(17658,0x7E70,0x61,(12,2),(3,0x13E874),K(0x5A0E));Match(17658,0x7E8C,0x51,K(0x5A77),(0,0),(0,1));Match(17658,0x7EA8,0x1F9,(12,2),(0,197),K(0x5A77));
        Match(17658,0x8094,0x61,(12,3),(3,0x38C8D9),K(0x5A0F));Match(17658,0x80B0,0x61,(12,2),(3,0x2DB4E8),(12,3));Match(17658,0x80CC,0x51,K(0x5A78),(0,0),(0,1));Match(17658,0x80E8,0x1F9,(12,2),(0,197),K(0x5A78));
        Sites(17659,0x3DA4,0x44C0);
        Match(17659,0x3D6C,0x61,(12,2),(3,0x2DB4E8),(3,0x2D2846));Match(17659,0x3D88,0x51,K(0x5238),(0,0),(0,1));Match(17659,0x3DA4,0x1F9,(12,2),(0,195),K(0x5238));
        Match(17659,0x446C,0x61,(12,2),(3,0x2DB4E8),K(0x5235));Match(17659,0x44A4,0x51,K(0x5239),(0,0),(0,1));Match(17659,0x44C0,0x1F9,(12,2),K(0x5238),K(0x5239));
        Sites(17660,0x3248);Match(17660,0x3200,0x12C,(12,2),(3,0x2B10BC),(3,0x2A9B8B),(0,17),(0,7));Match(17660,0x322C,0x51,K(0xFDA),(0,0),(0,1));Match(17660,0x3248,0x1F9,(12,2),(0,195),K(0xFDA));
        Sites(17661,0x33E8);Match(17661,0x33B0,0x61,(12,2),(3,0x3A10C8),(3,0x3A10C7));Match(17661,0x33CC,0x51,K(0xFC9),(0,0),(0,1));Match(17661,0x33E8,0x1F9,(12,2),(0,195),K(0xFC9));
        Sites(17662,0x36A0);Match(17662,0x3668,0x61,(12,2),(3,0x3D1F4E),(3,0x3D19D5));Match(17662,0x3684,0x51,K(0x730),(0,0),(0,1));Match(17662,0x36A0,0x1F9,(12,2),(0,195),K(0x730));
        var plan=new InfoPlan();var seen=new HashSet<int>{17664};plan.Candidates.Add(new Candidate(17664,Info,0x25C));
        foreach(var t in Tables)plan.PerTable[t.Name]=0;
        foreach(var source in scripts.Values.OrderBy(x=>x.NumericId))foreach(var i in source.Script.Instructions)
        {
            // Destination-first writers: mov, arithmetic/logic 0x50..0x5F, bit-set/reset.
            if(!(i.Opcode is (>=0x50 and <=0x5F) or 0x135 or 0x136)||i.ArgumentCount<2||i.Argument(0).Type!=3)continue;
            var cell=i.Argument(0).RawValue;int row=0;while(row<Tables.Length&&!Tables[row].Contains(cell))row++; // 964: a plain loop; the enumerator cost 0.13 s of every start
            if(row==Tables.Length)continue;var table=Tables[row];
            // Only literal moves may author image ids; any other writer leaves the source unbounded.
            Require(i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(1).Type==0,"nonliteral writer into "+table.Name+" at "+source.NumericId+"@"+i.ByteOffset.ToString("X"));
            var id=unchecked((int)i.Argument(1).RawValue);if(id<=0)continue;
            if(Sys4CanonicalScriptClosure.AppendUnmounted(id,scripts)){plan.AppendUnprepared.Add(id);continue;}
            plan.PerTable[table.Name]++;
            if(seen.Add(id))plan.Candidates.Add(new Candidate(id,table.Page,table.Site,source.NumericId,i.ByteOffset,cell));
        }
        return plan;
    }
    internal static Sys4CanonicalInfoImages Prepare(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepareImage)
    {
        var plan=Plan(scripts);var result=new Sys4CanonicalInfoImages();result.Candidates.AddRange(plan.Candidates);result.AppendUnprepared.UnionWith(plan.AppendUnprepared);
        using var ahead953=loader.ReadAhead953(result.Candidates.Select(c=>c.Resource));
        foreach(var candidate in result.Candidates)
        {
            if(loader.HasVariant(candidate.Resource,0,false)){result.Reused++;continue;}
            var image=prepareImage(candidate.Resource,false);result.Prepared++;result.Pixels+=(long)image.Width*image.Height;
        }
        return result;
    }
}
}
