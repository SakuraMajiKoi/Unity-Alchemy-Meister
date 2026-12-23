#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Vfs;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
// Opt-in development-only authored Field Mode victory -> Workshop Mode town shell.
// Source sites and table extents: Doc/WorkshopMode673.md, hash-matched TOWN/SIINIT.
internal static class Sys4CanonicalTownTransition673
{
    internal static int TownResource(Sys4Script system4,IReadOnlyVfs vfs)
    {
        var id=Sys4CanonicalScriptClosure.LiteralCall(system4,0x1BB8);
        if(vfs.ResolveNumeric(id).LogicalId!="TOWN.BIN")throw new InvalidOperationException("SYSTEM4 town branch identity changed.");
        return id;
    }
    internal static IReadOnlyList<(int Resource,bool Divided)> PlanImages(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
    {
        var town=scripts.Values.Single(r=>r.LogicalId=="TOWN.BIN").Script;
        var expected=new[]{0x2F6C,0x2FA4,0x2FDC,0x3014,0x304C,0x3084,0x30BC,0x30F4,0x321C,0x34A4};
        if(!town.Instructions.Where(i=>i.Opcode is 0x1F9 or 0x249).Select(i=>i.ByteOffset).SequenceEqual(expected))throw new InvalidOperationException("Town image load sites changed.");
        var result=new HashSet<(int,bool)>();
        foreach(var i in town.Instructions.Where(i=>i.Opcode is 0x1F9 or 0x249))
            if(i.Argument(0).Type==0)result.Add(((int)i.Argument(0).RawValue,i.Opcode==0x249));
        // SIINIT's background and 30 location overlays. Marker graphics use master column7 (same source as map unit graphics).
        foreach(var r in scripts.Values)
        foreach(var i in r.Script.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0))
        {
            var g=i.Argument(0).RawValue;var id=unchecked((int)i.Argument(1).RawValue);
            if(id>0&&(g==0x13EACC||g>=0x13EACF&&g<0x13EAED||g>=0x2B10BC&&g<0x2B570C&&(g-0x2B10BC)%17==7))result.Add((id,false));
        }
        return result.OrderBy(x=>x.Item1).ThenBy(x=>x.Item2).ToArray();
    }
    internal static void PrepareImages(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepare)
    {
        var items=PlanImages(scripts).Where(i=>!Sys4CanonicalScriptClosure.AppendUnmounted(i.Resource,scripts)).ToArray();
        using var ahead953=loader.ReadAhead953(items);
        foreach(var item in items)if(!loader.HasVariant(item.Resource,0,item.Divided))prepare(item.Resource,item.Divided);
    }
    internal static int[] PlanTransitionMusic851(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
    {
        var town=scripts.Values.Single(s=>s.LogicalId=="TOWN.BIN").Script;
        var map=scripts.Values.Single(s=>s.LogicalId=="ALLMAP.BIN").Script;
        // Effective TOWN a1e9acb0... BF@71C reads SIINIT's music scalar.
        // Prepare authored alternatives, without executing SIINIT or seeding
        // that scalar before its actual call. Zero retains native ineligibility.
        if(!town.TryGetInstruction(0x71C,out var play)||play.Opcode!=0xBF||play.ArgumentCount!=1||
            play.Argument(0).Type!=3||play.Argument(0).RawValue!=0x13EACE)
            throw new InvalidOperationException("Town music source dataflow changed.");
        uint cell=play.Argument(0).RawValue;
        var ids=new SortedSet<int>(Sys4CanonicalLoopMusicPreparation.Collect(map));
        ids.UnionWith(Sys4CanonicalLoopMusicPreparation.Collect(town));
        foreach(var s in scripts.Values)
        foreach(var i in s.Script.Instructions)
            if(i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(0).RawValue==cell&&i.Argument(1).Type==0)
                ids.Add(unchecked((int)i.Argument(1).RawValue));
        return ids.ToArray();
    }
}
}
