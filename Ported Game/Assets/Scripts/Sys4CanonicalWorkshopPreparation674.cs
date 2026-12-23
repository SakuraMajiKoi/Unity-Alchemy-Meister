#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
// Development-only Home preparation from the authored SYSTEM4 mode6 branch. Doc/WorkshopMode674.md.
internal static class Sys4CanonicalWorkshopPreparation674
{
    internal static int StudioResource(Sys4Script system4,IReadOnlyVfs vfs)
    {
        var id=Sys4CanonicalScriptClosure.LiteralCall(system4,0x1C58);
        if(vfs.ResolveNumeric(id).LogicalId!="STUDIO.BIN")throw new InvalidOperationException("SYSTEM4 Home branch identity changed.");
        return id;
    }
    internal static IReadOnlyList<int> PlanImages(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
    {
        Sys4Script Named(string name)=>scripts.Values.Single(r=>r.LogicalId==name).Script;
        var draw=Named("DRAWSTUDIO.BIN");var build=Named("DRAWBUILD.BIN");
        var result=new List<int>();
        foreach(var site in new[]{0x58,0x90,0xC8})
        {
            if(!draw.TryGetInstruction(site,out var i)||i.Opcode!=0x1F9||i.ArgumentCount!=3||i.Argument(0).Type!=0)throw new InvalidOperationException("DRAWSTUDIO literal image site changed.");
            result.Add(unchecked((int)i.Argument(0).RawValue));
        }
        if(!build.TryGetInstruction(0x16DC,out var icon)||icon.Opcode!=0x1F9||icon.Argument(0).Type!=0)throw new InvalidOperationException("DRAWBUILD literal source changed.");
        result.Add(unchecked((int)icon.Argument(0).RawValue));
        var settle=Named("DRAWSETTLE.BIN");
        if(!settle.TryGetInstruction(0x3C,out var key)||key.Opcode!=0x51||key.ArgumentCount!=3||key.Argument(0).Type!=9||key.Argument(0).RawValue!=6||key.Argument(1).Type!=0||key.Argument(1).RawValue!=0||key.Argument(2).Type!=0||key.Argument(2).RawValue!=1||
           !settle.TryGetInstruction(0x58,out var sheet)||sheet.Opcode!=0x1F9||sheet.ArgumentCount!=3||sheet.Argument(0).Type!=0||sheet.Argument(1).Type!=0||sheet.Argument(1).RawValue!=194||sheet.Argument(2).Type!=9||sheet.Argument(2).RawValue!=6)
            throw new InvalidOperationException("DRAWSETTLE normal sheet recipe changed.");
        result.Add(unchecked((int)sheet.Argument(0).RawValue));
        var sale=Named("SALE.BIN");
        if(!sale.TryGetInstruction(0x590C,out var saleKey)||saleKey.Opcode!=0x51||saleKey.ArgumentCount!=3||saleKey.Argument(0).Type!=9||saleKey.Argument(0).RawValue!=3096||saleKey.Argument(1).Type!=0||saleKey.Argument(1).RawValue!=0||saleKey.Argument(2).Type!=0||saleKey.Argument(2).RawValue!=1||
           !sale.TryGetInstruction(0x5928,out var saleSheet)||saleSheet.Opcode!=0x1F9||saleSheet.ArgumentCount!=3||saleSheet.Argument(0).Type!=0||saleSheet.Argument(1).Type!=0||saleSheet.Argument(1).RawValue!=198||saleSheet.Argument(2).Type!=9||saleSheet.Argument(2).RawValue!=3096)
            throw new InvalidOperationException("SALE normal sheet recipe changed.");
        result.Add(unchecked((int)saleSheet.Argument(0).RawValue));
        result.AddRange(Sys4CanonicalEnhancePreparation705.PlanImages(scripts));
        // Furniture computed loads remain fail-closed until their actual bank/index provenance is recovered.
        // Master-column7 normal sources are already prepared by the town planner. Literal surface creations
        // from this closure use the shared map planner, including DRAWSTUDIOLV193,211x168,kind0.
        return result.Distinct().OrderBy(x=>x).ToArray();
    }
    internal static void PrepareImages(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepare)
    {
        var ids=PlanImages(scripts).ToArray();using var ahead953=loader.ReadAhead953(ids);
        foreach(var id in ids)if(!loader.HasVariant(id,0,false))prepare(id,false);}
}
}
