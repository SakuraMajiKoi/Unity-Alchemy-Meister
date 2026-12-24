#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
using Kamidori.Vfs;

namespace Kamidori.Runtime
{
// Shared composition for explicit frontend activation. Native capabilities and
// borrowed window/input ownership remain supplied, never inferred from Editor.
internal static class Sys4CanonicalUnityBootstrap
{
    private static readonly List<object> retainedFailures=new();
    internal static Sys4CanonicalUnityActivation.Prepared PrepareLive(IReadOnlyVfs vfs,Sys4CanonicalBootstrapClient.Host host,
        Sys4CanonicalBootstrapClient.Profile profile,int instructionBudget,Sys4CanonicalUnityLiveInput input,
        Action releaseBorrowed,Action<GameTickResult> stopped,Action<Sys4CanonicalUnityView>? updated=null)
    {
        if(input==null||host==null||releaseBorrowed==null)throw new ArgumentNullException("Explicit live input/host/retirement required.");
        if(!ReferenceEquals(host.DeviceInput,input.DeviceInput))throw new InvalidOperationException("Live frontend must borrow its exact window input owner.");
        // As with Prepare, caller retains input on factory failure, especially
        // IncompleteRetirement. Successful activation retires it after graph.
        return Prepare(vfs,host,profile,instructionBudget,int.MaxValue,input.Capture,
            ()=>{input.Dispose();releaseBorrowed();},stopped,updated,input.Sample,true);
    }
    internal static Sys4CanonicalUnityActivation.Prepared Prepare(IReadOnlyVfs vfs,Sys4CanonicalBootstrapClient.Host host,
        Sys4CanonicalBootstrapClient.Profile profile,int instructionBudget,int frameLimit,
        Func<Sys4InputSnapshot> capture,Action releaseBorrowed,Action<GameTickResult> stopped,
        Action<Sys4CanonicalUnityView>? updated=null,Action? sampleHostInput=null,bool interactiveLifetime=false)
    {
        if(vfs==null||host==null||capture==null||releaseBorrowed==null||stopped==null)
            throw new ArgumentNullException("Explicit source, host, input, retirement and stop capabilities are required.");
        if(instructionBudget<=0||frameLimit<=0)throw new ArgumentOutOfRangeException(nameof(instructionBudget));
        var hooks=new Sys4CanonicalDeviceStack.PresentHooks();var ownedHost=host.WithPresentation(hooks);
        Sys4CanonicalBootstrapClient.ValidateHost(ownedHost,profile); // before textures, VFS or native construction
        Sys4CanonicalBootstrapClient? client=null;
        var presenter=new Sys4CanonicalUnityPresenter(Sys4CanonicalDeviceStack.Width,Sys4CanonicalDeviceStack.Height,bytes=>{
            if(client==null)throw new InvalidOperationException("Canonical publication preceded bootstrap readiness.");
            if(client.Prepared.ReplayPlayback698?.TryCapture(bytes)==true)return;
            if(client.Prepared.Appendix691?.TryCapture(bytes)==true)return;
            if(client.Prepared.SceneSafety964?.TryCapture(bytes)==true)return;
            client.Prepared.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,bytes);
        });
        hooks.BeforePresent=presenter.BeforePresent;hooks.Presented=presenter.Presented;
        try
        {
            client=Sys4CanonicalBootstrapClient.Prepare(vfs,ownedHost,profile,instructionBudget,frameLimit);
            if(interactiveLifetime)client.Game.UseInteractiveCanonicalLifetime();
            return new Sys4CanonicalUnityActivation.Prepared(client.Game,presenter,client,capture,releaseBorrowed,stopped,updated,sampleHostInput);
        }
        catch(Sys4CanonicalBootstrapClient.IncompleteRetirement failure)
        {
            // A live graph may still reference publication. Do not destroy it
            // or release borrowed input/window dependencies on this path.
            retainedFailures.Add((presenter,failure));throw;
        }
        catch(Exception setup)
        {
            try{client?.Dispose();presenter.Dispose();}
            catch(Exception cleanup)
            {
                var failure=new AggregateException("Unity bootstrap setup and retirement failed; dependencies remain retained.",setup,cleanup);
                retainedFailures.Add((client,presenter,failure));throw failure;
            }
            // The caller still owns borrowed dependencies on every factory
            // throw. Successful return transfers their release to activation.
            throw;
        }
    }
}
}
#endif
