#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
// Map, unit and battle pictures of a restored session. A session from the Title
// plans them all at setup (Sys4CanonicalMapImages); a restored one had only the
// map part, and only after a load that ends on the Field. The first stage entered
// from the Town, and the first battle anywhere, then met the loader's refusal.
// The same planner runs here with the same authored checks and creates the same
// battle targets, but its pictures go to the deferred source of the New Game
// route (963): each one is prepared by the authored 0x1F9/0x249 that asks for it.
// There is no look-ahead here, so a load reads none of them and unused battlers
// take no memory.
// 964: a load that ends on the Field does the same with its map part. Native
// 40FAA0 reloads only the slots that the save flags (877); every other picture
// is read by the script command that asks for it.
internal sealed partial class Sys4CanonicalSession
{
    private readonly List<(int Resource,uint Key,bool Divided)> playPlan963=new();
    internal int PlayImagesPlanned963{get;private set;}
    // Returns the created targets. Outside the Field the minimap surfaces stay with the ordinary creation at 0x1F8.
    private int PlanPlayImages963(bool field,uint packedKey)
    {
        var scripts=field?Closure:Closure.Where(p=>p.Key!=Sys4CanonicalMapImages.DrawMiniMap).ToDictionary(p=>p.Key,p=>p.Value);
        Sys4NativeImageRgba Record(int id,uint key,bool divided){playPlan963.Add((id,key,divided));return Sys4NativeImageRgba.Deferred963;}
        var planned=Sys4CanonicalMapImages.Prepare(scripts,Device!,Raster,Sprite,Creator,Cold.Loader,
            (id,divided)=>Record(id,packedKey,divided),(id,key)=>Record(id,key,false),Keys,true);
        if(!planned.MapPrepared)throw new InvalidOperationException("Restored session requires its canonical map image closure.");
        if(field)MapImages=planned;
        // 972: on the map FELLOW@88AC draws the unit pictures of master columns 0..2 ordinary (FELLOW@8574..8714), which the map itself loads
        // divided. A Field load has them in its menu plan (957); a map entered later needs them here too. Checked planner of the same sites.
        foreach(var portrait in Sys4CanonicalPartyImages.Plan(Closure[Sys4CanonicalPartyImages.FellowResource],planned.MapFacts))Record(portrait.Resource,0,false);
        return planned.TargetCreations;
    }
    // After every picture plan of the load: what those prepare, or the menu owner (957) prepares at its command, stays theirs.
    private void DeferPlayImages963(Sys4PreparedNativeImagePreparation images)
    {
        var deferred=images.EnableDeferral963();
        foreach(var (id,key,divided) in playPlan963)
        {
            if(images.Excluded957(id))continue;
            if(Cold.Loader!.HasVariant(id,key,divided)||key==0&&!divided&&MenuImages957!.Admits(id))continue;
            deferred.Plan(id,key,divided,Keys.Next());PlayImagesPlanned963++;
        }
        playPlan963.Clear();deferred.Attach(Core.Vm,null);
    }
    // Prepares a planned picture that is still waiting, immediately before the command or the saved slot that loads it. An unreadable one throws here with its id.
    internal void PreparePictureForCommand964(int id,uint key,bool divided)
    {
        if(!divided)MenuImages957?.Demand(id,key);
        Cold.Images?.Deferred963?.Demand(id,key,divided);
    }
    // 666 0x086: a resource cursor is admitted only when it resolves through the single VFS to a CUR that decodes; decoded cursors are kept for the host presenter.
    private bool CursorAvailable963(int id)
    {
        if(Cursors.ContainsKey(id))return true;
        try
        {
            var entry=Vfs.ResolveNumeric(id);
            if(!entry.LogicalId.EndsWith(".CUR",StringComparison.OrdinalIgnoreCase))return false;
            Cursors[id]=Sys4CursorResource.Decode(entry.ReadAllBytes());return true;
        }
        catch(Exception e)when(e is System.IO.IOException or System.IO.InvalidDataException or FormatException){return false;}
    }
}
}
