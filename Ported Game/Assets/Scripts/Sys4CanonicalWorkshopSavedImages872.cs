#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
namespace Kamidori.Scripting
{
// DRAWSTUDIO@254/28C: four areas. DRAWBUILD@85C/8E4/938:
// saved G369B[area][25] -> item -> ITINIT G2DBCB8[item] -> normal key-1.
// Prepare only actual saved placements; do not invent a furniture-table extent.
internal static class Sys4CanonicalWorkshopSavedImages872
{
    internal static int[] Plan(Sys4Vm vm,IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
    {
        var studio=scripts.Values.Single(s=>s.LogicalId=="DRAWSTUDIO.BIN").Script;
        var build=scripts.Values.Single(s=>s.LogicalId=="DRAWBUILD.BIN").Script;
        Sys4Instruction At(Sys4Script s,int pc,uint opcode,int count)
        {if(!s.TryGetInstruction(pc,out var i)||i.Opcode!=opcode||i.ArgumentCount!=count)throw new InvalidOperationException("Saved Workshop image source changed.");return i;}
        bool Arg(Sys4Instruction i,int n,uint type,uint value)=>i.Argument(n).Type==type&&i.Argument(n).RawValue==value;
        var rooms=At(studio,0x254,0x5C,3);var call=At(studio,0x28C,3,1);
        var cells=At(build,0x85C,0x12C,5);var table=At(build,0x8E4,0x61,3);
        var key=At(build,0x91C,0x51,3);var load=At(build,0x938,0x1F9,3);
        if(!Arg(rooms,1,3,0x13EC55)||!Arg(rooms,2,0,4)||!Arg(call,0,0,17486)||
            !Arg(cells,1,3,0x369B)||!Arg(cells,2,3,0x13EC55)||!Arg(cells,3,0,25)||
            !Arg(table,1,3,0x2DBCB8)||!Arg(table,2,9,0xD)||
            !Arg(key,0,9,0x30)||!Arg(key,1,0,0)||!Arg(key,2,0,1)||!Arg(load,2,9,0x30))
            throw new InvalidOperationException("Saved Workshop furniture grid/table/key contract differs.");
        int areas=checked((int)rooms.Argument(2).RawValue),stride=checked((int)cells.Argument(3).RawValue);
        uint grid=cells.Argument(1).RawValue,images=table.Argument(1).RawValue;
        var wanted=new SortedSet<uint>();var result=new SortedSet<int>();
        for(int area=0;area<areas;area++)for(int cell=0;cell<stride;cell++)
        {
            uint address=checked(grid+(uint)(area*stride+cell));
            if(!vm.TryGetGlobalInteger(address,out int item))throw new InvalidOperationException("Saved furniture placement value is unavailable.");
            if(item==0)continue;
            if(item<0)throw new NotSupportedException("Negative furniture index is outside the selected restored profile.");
            wanted.Add(checked(images+(uint)item));
        }
        var literals=new Dictionary<uint,HashSet<int>>();
        foreach(var source in scripts.Values)foreach(var i in source.Script.Instructions)
            if(i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0&&wanted.Contains(i.Argument(0).RawValue))
            {
                uint address=i.Argument(0).RawValue;
                if(!literals.TryGetValue(address,out var values))literals.Add(address,values=new HashSet<int>());
                values.Add(unchecked((int)i.Argument(1).RawValue));
            }
        foreach(uint address in wanted)
        {
            if(!literals.TryGetValue(address,out var values)||values.Count!=1||values.Single()<=0)
                throw new NotSupportedException("Saved furniture image requires one proved literal initializer;item="+(address-images));
            result.Add(values.Single());
        }
        return result.ToArray();
    }
    internal static void Prepare(Sys4Vm vm,IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepare)
    {foreach(int id in Plan(vm,scripts))if(!loader.HasVariant(id,0,false))prepare(id,false);}
}
}
