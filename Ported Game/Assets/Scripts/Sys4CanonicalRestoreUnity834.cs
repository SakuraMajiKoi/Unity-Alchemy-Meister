#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
// Already-rendered verified candidate and disabled-consumer inputs. The old
// activation retains authority until its explicit replacement transaction.
internal sealed class Sys4CanonicalRestoreUnity834
{
    private static readonly List<object> retainedFailures=new();
    internal Sys4CanonicalUnityActivation.Prepared Prepared{get;}
    internal Sys4CanonicalRestoreOutcome834 Outcome{get;}
    private Sys4CanonicalRestoreUnity834(Sys4CanonicalUnityActivation.Prepared prepared,Sys4CanonicalRestoreOutcome834 outcome)
    {Prepared=prepared;Outcome=outcome;}
    internal void DisposeBeforeTransfer()
    {
        if(Outcome.Claimed||Outcome.Client.HandoffClaimed834)throw new InvalidOperationException("Claimed replacement belongs to its activation.");
        try{Prepared.Game.EndCanonicalSession();Prepared.Presenter.Dispose();Prepared.Client.Dispose();Prepared.ReleaseBorrowed();}
        catch(Exception failure){retainedFailures.Add((this,failure));throw;}
    }
    internal static Sys4CanonicalRestoreUnity834 Prepare(Sys4NativeLoadBoundary737 boundary,Func<Sys4CanonicalSoundHost> createSound,
        Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,Sys4PreparedNativeFontCatalog.Snapshot794 observedCatalog,
        string saveRoot,Func<Sys4InputSnapshot> capture,Action<GameTickResult> stopped,Action<Sys4CanonicalUnityView> updated,
        Action? afterPreviousRetired=null,Action? sampleInput=null,Action? releaseBorrowed=null,bool story897=false,bool userPresentation899=false,
        Action<Sys4CanonicalSession,Sys4Script>? guardedLoadUi932=null,bool sceneSafety964=false)
    {
        if(boundary==null||createSound==null||files==null||catalog==null||observedCatalog==null||capture==null||stopped==null||updated==null)
            throw new ArgumentNullException();
        if(guardedLoadUi932!=null&&!Sys4CanonicalSecondLoadRequest932.Read(Environment.GetCommandLineArgs())&&!Sys4CanonicalRepeatedLoadRequest933.Read(Environment.GetCommandLineArgs())&&
            Sys4DevelopmentSaves956.ReadRequest(Environment.GetCommandLineArgs())==null)
            throw new InvalidOperationException("Restored original-slot UI requires its explicit guarded second-load or save role.");
        var costs934=Sys4CanonicalLoadCostRequest934.Read(Environment.GetCommandLineArgs())?new Sys4CanonicalLoadCosts934():null;
        bool complete934=false;
        boundary.RequireCallerUnchanged();Sys4CanonicalRestoreClient832? client=null;Sys4CanonicalSession? pixels=null;
        var presenter=new Sys4CanonicalUnityPresenter(Sys4CanonicalDeviceStack.Width,Sys4CanonicalDeviceStack.Height,
            bytes=>(pixels??throw new InvalidOperationException("Restore publication preceded graph readiness.")).CaptureNativeRestorePresentation897(bytes));
        try
        {
            client=Sys4CanonicalRestoreClient832.Prepare(boundary.Preparation,boundary.Runtime788,boundary.CallerAudio,createSound,files,catalog,observedCatalog,s=>{
                pixels=s;var vm=s.Core.Vm;
                var args=Environment.GetCommandLineArgs();
                if(Sys4CanonicalCostProfile917.Read(args,boundary.Preparation.SavedMode834,userPresentation899))
                {
                    vm.AttachExecutionCostProbe902(Sys4VmFrameCostProbe902.CurrentThread());
                }
                var field=s.Closure[Sys4CanonicalSaveListingGuard.Field].Script;
                var save=Sys4CanonicalSaveListingGuard.ValidateSource(field,s.Closure[Sys4CanonicalSaveListingGuard.Save]);
                // Preserve the existing blank workspace listing/page/cancel
                // profile in gameplay. Original-slot commits remain disabled.
                var bridge=s.RestoreInputBridge834??throw new InvalidOperationException("Restore input bridge unavailable.");
                bridge.EnableFieldGuard(vm,field);bridge.EnableSaveListing(save);bridge.SuppressEnteringConfirm834();
                if(guardedLoadUi932!=null){guardedLoadUi932(s,save);}
                else
                {
                vm.AttachNativeSaveListing(new Sys4NativeSaveListing(saveRoot));
                vm.ManagedInstruction+=(source,i)=>{
                    if(ReferenceEquals(source,save)&&Sys4CanonicalSaveListingGuard.Forbidden(i))
                        throw new InvalidOperationException("Restored development SAVE listing refuses commit/thumbnail effects.");
                };
                }
                s.BindRestorePresenter834(new Sys4CanonicalDeviceStack.PresentHooks{BeforePresent=presenter.BeforePresent,Presented=presenter.Presented});
            },prepareHostInput834:true,story897:story897,userPresentation899:userPresentation899,costs934:costs934,sceneSafety964:sceneSafety964);
            boundary.RequireCallerUnchanged();
            var receipt=new Sys4CanonicalRestoreOutcome834(client);
            if(presenter.CurrentFrame==null||presenter.Publication.PublishedFrames!=client.Session.RestoreNativePresents827)
                throw new InvalidOperationException("Restored native Present has no matching complete Unity publication.");
            var owned=client;
            var prepared=new Sys4CanonicalUnityActivation.Prepared(client.Game,presenter,client,
                ()=>owned.Session.RestoreInputBridge834!.Observe(capture()),releaseBorrowed??(()=>{}),stopped,updated,sampleInput,afterPreviousRetired);
            complete934=true;
            return new Sys4CanonicalRestoreUnity834(prepared,receipt);
        }
        catch(Sys4CanonicalRestoreClient832.IncompleteRetirement failure)
        {retainedFailures.Add((presenter,failure));throw;}
        catch(Exception setup)
        {
            try{client?.Dispose();presenter.Dispose();}
            catch(Exception cleanup){retainedFailures.Add((client,presenter,setup,cleanup));throw new AggregateException("Restored Unity preparation/retirement failed;owners retained.",setup,cleanup);}
            throw;
        }
        finally
        {
            if(costs934!=null)
            {
                costs934.Record("factory-exit");
                foreach(var stage in costs934.Stages)
                    UnityEngine.Debug.Log("CANONICAL_LOAD934_STAGE mode="+boundary.Preparation.SavedMode834+" stage="+stage.Name+
                        " milliseconds="+stage.Milliseconds.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+
                        " elapsed="+stage.TotalMilliseconds.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+
                        " complete="+complete934+" numericOnly=True guarded=True");
            }
        }
    }
}
}
#endif
