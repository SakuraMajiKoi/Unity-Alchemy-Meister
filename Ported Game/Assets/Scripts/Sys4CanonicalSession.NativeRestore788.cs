#nullable enable
using System;
using System.Linq;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4CanonicalSession
{
    internal Sys4NativeDeviceInput? RestoreDeviceInput788{get;private set;}
    internal Sys4NativeSaveGraphics722? RestoreGraphics788{get;private set;}
    internal Sys4CanonicalDevelopmentInput? RestoreInputBridge834{get;private set;}
    internal int RestoreNativePresents827 {get;private set;}
    internal Sys4CanonicalSavedImageReload877? SavedImageReload877 {get;private set;}
    // Partial canonical session construction, not an adoption permit. Uses the
    // saved VM/records plus independent physical and observed caller owners.
    // Only the selected zero-resource, windowed development route is admitted.
    internal static Sys4CanonicalSession CreateNativeRestore788(Sys4NativeLoadPreparation733 preparation,
        Sys4NativeRestoreCaller788 caller,WorkspaceHostClockJournal.Clock journal,
        Sys4CanonicalSoundHost sound,Sys4NativeBgmFadeManager.Snapshot730 music,Func<int> ordinal,Sys4CanonicalFonts.CatalogInputs? catalog793=null,
        Sys4PreparedNativeFontCatalog.Snapshot794? observedCatalog794=null,bool prepareContinuation820=false,bool prepareHostInput834=false,bool guardedStory907=false,Sys4CanonicalLoadCosts934? costs934=null)
    {
        if(preparation==null||caller==null||journal==null||sound==null||music==null||ordinal==null)
            throw new ArgumentNullException();
        if(preparation.Candidate.NativeRestoreCallerBound788)
            throw new InvalidOperationException("A canonical restoration graph is already bound.");
        if(prepareContinuation820&&(caller.MessageConfig819==null||!caller.InteractiveMessageWaits824.HasValue||(catalog793==null&&observedCatalog794==null)))
            throw new InvalidOperationException("Continuation preparation requires observed message and font configuration.");
        if(preparation.PrefixAttempted||journal.IsReplay||journal.Time!=caller.Time)
            throw new NotSupportedException("Restore construction requires a fresh live development route.");
        if(preparation.PropertyAdmitted946&&(guardedStory907||!prepareContinuation820))
            throw new NotSupportedException("Slot946 restores only an ordinary continuation.");
        if(guardedStory907)
        {
            if(!prepareContinuation820)throw new InvalidOperationException("Early guarded story requires its continuation services.");
            Sys4CanonicalStoryRestoreProfile907.Demand(preparation);
        }
        var savedImages877=new Sys4CanonicalSavedImageReload877(preparation.SavedResources764);
        var matrix=caller.RequireView788();
        var system4=preparation.ReadPinnedSource788("SYSTEM4.BIN");
        var r=new Sys4CanonicalSession{options=new Options(),seams=new Seams{
            Vfs=preparation.GuardedVfs788,System4=system4,Settings=preparation.CopyIndex788(),DrawMode=1,InputOrdinal=ordinal}};
        try
        {
            r.BindNativeEngine954();
            var vm=preparation.Candidate;
            if(guardedStory907)
            {
                if(vm.OpaqueNativePresentation698!=null)throw new InvalidOperationException("Guarded restore requires a fresh presentation origin.");
                vm.OpaqueNativePresentation698=()=>true;
                vm.SuppressVoiceForExternalCallPredicate=_=>true;
            }
            var mounts=((Kamidori.Vfs.IReadOnlyVfsAppendMounts)preparation.GuardedVfs788).MountedAppendNamespaces.ToArray();
            vm.NativeMountedAppendNamespaces=()=>Array.AsReadOnly(mounts);
            var input=r.RestoreDeviceInput788=vm.BindNativeRestoreCaller788(caller);
            if(prepareHostInput834)r.RestoreInputBridge834=new Sys4CanonicalDevelopmentInput(input);
            var core=r.Core=Sys4CanonicalSessionCore.CreateNativeRestore788(vm,Sys4CanonicalSetupRange.Create,matrix);
            // Explicit fresh private engine profile. No caller textures or
            // unknown saved resources are substituted with startup pixels.
            core.Registry.Surfaces.InitializeFreshNativeDescriptors();
            var device=r.Device=Sys4CanonicalDeviceStack.Create(core,Sys4CanonicalDeviceStack.QueryParameters(),_=>{},
                new Sys4CanonicalDeviceStack.PresentHooks{BeforePresent=r.BeforeRestorePresent828,Presented=(before,completed)=>{
                    r.RestoreNativePresents827++;r.AfterRestorePresent828();r.restorePresenter834?.Presented?.Invoke(before,completed);}},nativeType3:caller.Effects964.HasValue,alpha201:caller.Effects964?.Alpha201,blur203:caller.Effects964?.Blur203);
            r.Raster=device.Raster;r.Sprite=device.Sprite;r.Host=device.Host;r.Writer=device.Writer;r.Creator=device.Creator;
            if(guardedStory907)r.Host.SuppressPhysicalRecords691=()=>true;
            r.Frames=new Sys4CanonicalFrameHost(core,device);r.Clock=journal;
            r.Wait=new Sys4PreparedGraphicsWaitHost(vm,core.Manager,device.Range,()=>0);
            r.inputSkipAlias=input.BindSkipLevel(()=>vm.TextState.NativeField13DC!=0);
            var clock=journal.Bind(ordinal);
            ISys4NativeDeviceInputHost liveInput834=r.RestoreInputBridge834==null?input:r.RestoreInputBridge834;
            vm.AttachNativeRestorePresentation788(core,device,r.Wait,clock,(ISys4NativeDeviceInputHost)journal.BindInput(ordinal,liveInput834));
            var graphics=r.RestoreGraphics788=vm.BindCanonicalRestoreGraphics788(core,device);
            costs934?.Record("graphics-core");
            preparation.PrepareStoredSound738(sound,graphics,journal,ordinal);
            vm.BindObservedLoadCaller750(music,sound.Music,vm.TimerState.ObserveNativeManager);
            vm.BindNativeRestoreMusic784(music,sound);
            costs934?.Record("stored-sound");
            r.Keys=new Sys4HostKeyCursor(80000); // shared canonical allocation-key profile
            if(prepareContinuation820)r.Creator.EnableOnDemandKind0(()=>r.Keys.Next());
            r.Cold=Sys4CanonicalColdResources.Prepare(core,device,r.Raster,r.Sprite,r.Host,r.Creator,
                r.seams.Vfs,system4,null,null,r.seams.Settings,1,r.Keys,new Sys4CanonicalColdResources.Options{
                    ResetBlocks=true,PrepareStartupImages=true,PrepareBackground=true,PrepareDeviceBindings=true,
                    PrepareSharedCanvas=true,PrepareScriptSlots=true,PrepareOpening=false});
            costs934?.Record("cold-images");
            // Not ResetBlocks: it also adds blank graphics records0 and1, a cold
            // startup fixture without a native counterpart in the load. The saved
            // registry stays exact (950); authored commands create their records.
            r.Cold.AdvLayouts.InitializeFreshBlockOwnership();
            if(prepareContinuation820)vm.TextState.SetNativeField7207C(1);
            // Native1A1 loads the history (40FC5A) before CALLBACK_LOAD can run.
            r.Cold.AdvLayouts.RestoreHistory950(preparation.SavedHistory950);
            var identity=preparation.Sources.Single(s=>string.Equals(s.LogicalId,"SYSTEM4.BIN",StringComparison.OrdinalIgnoreCase));
            r.Closure.Add(unchecked((int)identity.Id),new Sys4ResolvedScript(unchecked((int)identity.Id),identity.LogicalId,system4));
            var faces=new System.Collections.Generic.List<string>();
            if(catalog793!=null||observedCatalog794!=null)
                foreach(int id in new[]{Sys4CanonicalFonts.InitConfigResource,Sys4CanonicalFonts.CheckConfigResource})
                {
                    var support=preparation.PrepareSupportSource793(id).Resolved;r.Closure.Add(id,support);
                    foreach(var at in support.Script.Instructions.Where(i=>i.Opcode==0x192&&i.ArgumentCount==2&&i.Argument(0).Type==5&&i.Argument(0).RawValue is 0x279 or 0x27a&&i.Argument(1).Type==2))
                        if(support.Script.TryGetDataString(at.Argument(1).RawValue,out var face))faces.Add(face);
                }
            foreach(uint key in new uint[]{0x279,0x27a})
            {
                if(vm.TryReadNativeSharedString762(key,out var sharedFace))faces.Add(sharedFace);
                if(vm.TryGetGlobalString(key,out var savedFace))faces.Add(savedFace);
            }
            costs934?.Record("support-sources");
            if(prepareContinuation820)r.PrepareNativeRestoreContinuation820(preparation,caller,faces.ToArray(),catalog793,observedCatalog794,opaqueRestoreStory908:guardedStory907,costs934:costs934);
            else r.Fonts=Sys4CanonicalFonts.Prepare(vm,core.Registry.Surfaces,r.seams.Settings,r.Closure,false,false,null,
                prepareRestoreClosure789:true,restoreCatalog793:catalog793,restoreFaces793:faces.ToArray(),observedCatalog794:observedCatalog794);
            r.SavedImageReload877=savedImages877;
            if(guardedStory907)r.InstallNativeRestoreStoryEarly907(preparation);
            savedImages877.Apply(core.Registry.Surfaces,(id,key)=>{
                if(guardedStory907)r.RestoreStoryGuard892!.PrepareOpaqueImage(id,key);
                else{r.PreparePictureForCommand964(id,key,false);if(!r.Cold.Loader!.HasVariant(id,key,false))r.Cold.Images!.Prepare(id,key,false,r.Keys.Next());}
            });
            costs934?.Record("saved-resources");
            return r;
        }
        catch(Exception setup)
        {
            preparation.Candidate.FaultNativeRestoreConstruction790();
            try{r.Dispose();}
            catch(Exception cleanup){failedConstructionRetirements.Add(r);throw new ConstructionCleanupFailure(r,setup,cleanup);}
            throw;
        }
    }
}
}
