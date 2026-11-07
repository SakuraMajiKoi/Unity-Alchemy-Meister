#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Runtime;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4CanonicalSession
{
    internal bool RestoreTextPrepared820 {get;private set;}
    internal bool RestoreModeImagesPrepared823 {get;private set;}
    internal Sys4CanonicalFontSelection? RestoreFontSelection838{get;private set;}
    internal int RestoreLiteralTargets842{get;private set;}
    // Preparation only, before callback/source execution. Reuse the ordinary
    // canonical closure/text services without root preloader reattachment,
    // borrowed glyphs, a second VM, or a normal-frame/adoption capability.
    private void PrepareNativeRestoreContinuation820(Sys4NativeLoadPreparation733 preparation,
        Sys4NativeRestoreCaller788 caller,string[] faces,Sys4CanonicalFonts.CatalogInputs? catalog,
        Sys4PreparedNativeFontCatalog.Snapshot794? observed,bool opaqueRestoreStory908=false,Sys4CanonicalLoadCosts934? costs934=null)
    {
        var vm=Core.Vm;var cold=Cold;var admission=preparation.RegisteredAdmission820;
        if(cold.Images==null||cold.Loader==null||caller.MessageConfig819==null)
            throw new InvalidOperationException("Restored continuation requires owned image and observed message services.");
        var images=cold.Images;var packedKey=cold.PackedKey;
        PrepareImage=(id,divided)=>images.Prepare(id,packedKey,divided,Keys.Next());
        PrepareKeyedImage=(id,key)=>images.Prepare(id,key,false,Keys.Next());
        Sys4CanonicalScriptClosure.Prepare(vm,Vfs,seams.System4,Closure,Unparsable,LocalTableTargets,null,
            id=>Adv?.PrepareScenario(id),new Sys4CanonicalScriptClosure.Options {
                PrepareScriptSlots=false,PrepareSharedCanvas=true,FollowInit2=true,PrepareTitleImages=true,
                PrepareTownTransition=true,PrepareMapTransition=true,PrepareWorkshopTransition=true,FollowConfig=true,
                TitleResource=Sys4CanonicalScriptClosure.LiteralCall(seams.System4,Sys4CanonicalScriptClosure.RootTitleCallOffset820),
                ScriptAdmission=admission.DemandNumeric,ColdScriptAllowed=admission.CanPrepareCold,
                ReadScript820=preparation.PrepareContinuationSource820
            });
        costs934?.Record("script-closure");
        // Same authored image recipes as the ordinary Workshop/Map route.
        // Preparation allocates private packets only; scripts still own loads.
        if(preparation.SavedMode834==Kamidori.Runtime.Sys4CanonicalRestoreModes837.Field855)
        {
            // Normal canonical Field source-derived map/unit/minimap planner.
            // It already prepares the literal occurrences;do not duplicate them.
            MapImages=Sys4CanonicalMapImages.Prepare(Closure,Device!,Raster,Sprite,Creator,cold.Loader,PrepareImage,PrepareKeyedImage,Keys,false);
            if(!MapImages.MapPrepared)throw new InvalidOperationException("Restored Field requires its canonical map image closure.");
            RestoreLiteralTargets842=MapImages.TargetCreations;
        }
        else RestoreLiteralTargets842=Sys4CanonicalMapImages.PrepareLiteralCreations842(Closure,Device!,Raster,Sprite,Creator,Keys,new SortedSet<(int,int,int,int)>());
        if(RestoreLiteralTargets842>0)Device!.Targets.SelectCurrent(-1);
        costs934?.Record("literal-targets");
        vm.AttachDevelopmentMapSaveRefusal681(Closure.Values.Single(s=>s.LogicalId=="ALLMAP.BIN").Script);
        Sys4CanonicalTownTransition673.PrepareImages(Closure,cold.Loader,PrepareImage);
        costs934?.Record("town-images");
        Sys4CanonicalMapPreparation681.PrepareImages(Closure,cold.Loader,PrepareImage);
        costs934?.Record("map-images");
        Sys4CanonicalShopPreparation682.PrepareImages(Closure,cold.Loader,PrepareImage);
        costs934?.Record("shop-images");
        Sys4CanonicalArenaPreparation683.PrepareImages(Closure,cold.Loader,PrepareImage);
        costs934?.Record("arena-images");
        Sys4CanonicalWorkshopPreparation674.PrepareImages(Closure,cold.Loader,PrepareImage);
        costs934?.Record("workshop-images");
        if(preparation.SavedMode834==Sys4CanonicalRestoreModes837.Workshop871)
        {
            Sys4CanonicalWorkshopSavedImages872.Prepare(vm,Closure,cold.Loader,PrepareImage);
            costs934?.Record("workshop-saved-images");
            // SALE/ALCHEMY/ENHANCE consume the same item-icon and ordinary
            // portrait banks as FELLOW. Reuse its existing source-proved plan
            // before first publication; no active-frame decode or second owner.
            PartyImages=Sys4CanonicalPartyImages.PrepareInteractive(Closure,Array.Empty<Sys4CanonicalMapImages.Fact>(),cold.Loader,PrepareImage);
            costs934?.Record("party-images");
        }
        // The restored graph retains the ordinary SAVE listing UI, including
        // Workshop System -> Load. Reuse its classified setup-only image plan
        // before first publication; commit/preview/writing guards stay intact.
        SaveImages=Sys4CanonicalSaveImages.Prepare(Closure,cold.Loader,PrepareImage);
        costs934?.Record("save-images");
        RestoreModeImagesPrepared823=true;
        var fonts=Fonts=Sys4CanonicalFonts.Prepare(vm,Core.Registry.Surfaces,seams.Settings,Closure,true,true,null,
            prepareRestoreClosure789:true,restoreCatalog793:catalog,restoreFaces793:faces,observedCatalog794:observed,prepareRestoreText820:true);
        costs934?.Record("fonts");
        var direct=Direct=Sys4CanonicalDirectText.Prepare(vm,Core.Registry.Surfaces,Writer,fonts.Session,fonts.Graph,Closure,DirectGlobals,DirectBanks)
            ??throw new InvalidOperationException("Restored continuation lacks its canonical direct-text closure.");
        costs934?.Record("direct-text");
        var index=Sys4IndexReader.Read(seams.Settings);
        Sys4Script ReadSupport(string name)
        {
            var cached=Closure.Values.Where(s=>string.Equals(s.LogicalId,name,StringComparison.OrdinalIgnoreCase)).ToArray();
            if(cached.Length==1)return cached[0].Script;
            if(cached.Length>1)throw new InvalidOperationException("Ambiguous prepared continuation source alias.");
            var ids=index.Entries.Select((entry,id)=>(entry,id)).Where(x=>string.Equals(x.entry.Name,name,StringComparison.OrdinalIgnoreCase)).ToArray();
            if(ids.Length!=1)throw new NotSupportedException("Continuation support source is outside the immutable prepared catalogue: "+name);
            var prepared=preparation.PrepareContinuationSource820(ids[0].id);Closure.Add(ids[0].id,prepared);return prepared.Script;
        }
        var gsmes=ReadSupport("GSMES.BIN");
        Adv=Sys4CanonicalAdvText.Prepare(vm,cold.AdvLayouts,Writer,fonts.Session,Core.Registry,seams.Settings,Vfs,gsmes,
            fonts.SizedNodes,Closure,Unparsable,cold.Loader,PrepareImage,DirectGlobals,DirectBanks,
            texts=>direct.PrepareStrings(texts),direct.EllipseProfiles,null,
            load=>Preload(),partyText:Sys4CanonicalPartyText.Inspect(Closure),
            deferRegisteredDependency:id=>!admission.CanPrepareCold(id),messageConfig819:caller.MessageConfig819,readSupport821:ReadSupport,opaqueRestoreStory908:opaqueRestoreStory908);
        costs934?.Record("adv-text");
        if(!caller.MessageConfig819.Matches819(Adv.Text.Config))
            throw new InvalidOperationException("Restored message configuration changed during cold preparation.");
        RestoreFontSelection838=new Sys4CanonicalFontSelection(vm,fonts,direct,Adv,ReadSupport("SELFONT.BIN"));
        vm.AttachNativeSkipInputPolicy(()=>Adv.Text.Config.CancelMesSkipOnClick,()=>17625,()=>vm.TextState.ReadTextSkipEnabled=false);
        costs934?.Record("font-selection");
        Preload();RestoreTextPrepared820=true;
        costs934?.Record("preload");
    }
    internal void PrepareNativeRestoreFontRegion838()
    {
        var fonts=Fonts??throw new InvalidOperationException("Restored fonts unavailable.");
        var selection=RestoreFontSelection838??throw new InvalidOperationException("Restored font selection owner unavailable.");
        var session=fonts.Session;int before=session.CurrentNode;var node=session.Current;
        // Existing canonical development extension, rooted in the actual live
        // restored font state. Prepare the authored region before input;do not
        // rebuild/select a font or advance logical state to warm a cache.
        if(!session.EpochCurrent||!selection.OnMissing(new Sys4NativeFontTransitionKey(before,0,node.Size,node.Weight,node.Aspect,node.Face))||
            session.CurrentNode!=before||!session.EpochCurrent)
            throw new InvalidOperationException("Cold restored font region changed its current logical node.");
    }
}
}
