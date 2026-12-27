#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
// The pictures of the map that a restored session is about to enter. SELSTAGE runs
// the stage's table (STINIT) as soon as a stage is chosen; it writes the picture
// numbers into the cells that SETMAPTEX reads some seconds later, all in one pass.
// They are decoded on a worker from then on; the authored commands still load them,
// in their order, and report an unreadable file. Only pictures of the session's own
// plan are taken (Sys4CanonicalMapImages holds the evidence for the cells).
internal sealed class Sys4CanonicalRestoredPictures964
{
    // SETMAPTEX: map 140414/5, layers 140432+1..19 or 2A3629+1..19, objects 2A363E[1404AA[0..49]].
    // SETROOM: room records with 2A457B==428E and 2A4963==428F; SETHALLTEX loads 2A4193[record].
    private static readonly (uint First,int Count)[] StageCells={(0x140414,2),(0x140433,19),(0x2A362A,19)};
    private const uint Stage=0x378B,StageMap=0x140414,Objects=0x1404AA,ObjectPictures=0x2A363E,Area=0x428E,AreaPart=0x428F,
        RoomPictures=0x2A4193,RoomArea=0x2A457B,RoomAreaPart=0x2A4963;
    private const int ObjectCells=50,ObjectRecords=100,RoomRecords=1000;
    // 972: what FELLOW@88AC draws of a unit of this map: master columns 0..2, by its health (FELLOW@84BC..8860; both numbers from there).
    private const uint UnitFlags=0x63BC1,Definition=0x6383D,Remap=0x2B6A94,Clothing=0x642C9,ClothingPictures=0x2D3018,UnitPictures=0x2B10BC;
    private const int Roster=100,Columns=17,Member=1,ByHealth=2; // 6383D..638A0, 63BC1..63C24; without bit 2 FELLOW@85C8 takes column 0
    private readonly Sys4Vm vm;private readonly Sys4CanonicalDeferredImages963 images;private readonly int[] literals;
    private (int Stage,int Map,int Area,int Part,bool Field) seen;private bool first=true;
    internal int Chosen{get;private set;}
    private Sys4CanonicalRestoredPictures964(Sys4Vm vm,Sys4CanonicalDeferredImages963 images,int[] literals){this.vm=vm;this.images=images;this.literals=literals;}
    internal static Sys4CanonicalRestoredPictures964? Create(Sys4CanonicalSession session)
    {
        if(session.Cold.Images?.Deferred963 is not {} images)return null;
        images.BattleLiterals964=Literals("BTL.BIN");
        return new Sys4CanonicalRestoredPictures964(session.Core.Vm,images,Literals("SETMAPTEX.BIN"));
        int[] Literals(string script)=>session.Closure.Values.Where(s=>s.LogicalId==script).SelectMany(s=>s.Script.Instructions)
            .Where(i=>i.Opcode is 0x1F9 or 0x249&&i.ArgumentCount==3&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue)).Distinct().ToArray();
    }
    private int Global(uint cell)=>vm.TryGetGlobalInteger(cell,out int value)?value:0;
    internal void AfterPass()
    {
        var now=(Global(Stage),Global(StageMap),Global(Area),Global(AreaPart),Global(0)==Sys4CanonicalRestoreModes837.Field855);if(now==seen)return;
        bool start=first;seen=now;first=false;if(start||now.Item2<=0)return; // the loaded map is already drawn
        var ids=new HashSet<int>(literals);
        foreach(var (cell,count) in StageCells)for(uint n=0;n<count;n++)if(Global(cell+n) is >0 and var id)ids.Add(id);
        for(uint n=0;n<ObjectCells;n++)if(Global(Objects+n) is >=0 and <ObjectRecords and var record&&Global(ObjectPictures+(uint)record) is >0 and var id)ids.Add(id);
        for(uint n=0;n<RoomRecords;n++)if(Global(RoomPictures+n) is >0 and var id&&Global(RoomArea+n)==now.Item3&&Global(RoomAreaPart+n)==now.Item4)ids.Add(id);
        Chosen=images.PlaceAhead964(ids,now.Item5?Units972():null);
    }
    private HashSet<int> Units972()
    {
        var ids=new HashSet<int>();
        for(uint unit=1;unit<Roster;unit++)
        {
            int flags=Global(UnitFlags+unit);if((flags&(Member|ByHealth))==0)continue;
            int row=Global(Definition+unit),own=Global(Remap+(uint)row);own=Global(Clothing+(uint)(own!=0?own:row));if(row<0||own<0)continue;
            for(uint column=0;column<((flags&ByHealth)!=0?3:1);column++)
            {
                int id=Global(ClothingPictures+(uint)(own*Columns)+column);if(id==0)id=Global(UnitPictures+(uint)(row*Columns)+column);
                if(id>0)ids.Add(id);
            }
        }
        return ids;
    }
}
}
