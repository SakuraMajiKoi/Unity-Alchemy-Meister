#nullable enable
using System;
namespace Kamidori.Scripting
{
// Resource branch481D70 only. Native sprite/material/light/reset and full
// host initialization remain distinct owners; no production factory implied.
internal sealed class Sys4PreparedNativeScratchBootstrap
{
    private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly Sys4PreparedNativeRenderTargets targets;
    private readonly Sys4PreparedNativeSurfaceCreation creator;
    private readonly Sys4NativeTargetBootstrap plan;
    internal int FieldB6C8 {get;private set;}
    internal int FieldB6CC {get;private set;}
    internal int FieldB6D0 {get;private set;}
    private bool entered;
    internal Sys4PreparedNativeScratchBootstrap(Sys4NativeSurfaceGeometryRegistry source,Sys4PreparedRecordRasterHost host,Sys4PreparedTargetRaster raster,Sys4PreparedNativeRenderTargets targetOwner,Sys4PreparedNativeSurfaceCreation sourceCreator,Sys4NativeTargetBootstrap configuration,bool opaqueCapability464,ulong firstKey,ulong secondKey,ulong windowKey)
    {
        if(!sourceCreator.IsOwnedBy(source,host,raster,targetOwner)||!targetOwner.IsOwnedBy(source,host,raster))throw new ArgumentException("Native bootstrap requires identical source/record/device/target/creator owners.");
        host.RequireInactivePreparation(raster);if(!source.SourceSetupAllowed)throw new InvalidOperationException("Native scratch preparation requires inactive source table.");
        foreach(int slot in new[]{36,37,38})if(!source.TryReadTextSource(slot,out var old)||old!=null)throw new InvalidOperationException("Cold scratch bootstrap cannot replace retained source epochs.");
        sources=source;targets=targetOwner;creator=sourceCreator;plan=configuration;
        creator.PrepareTarget32(36,plan.LogicalWidth44C,plan.LogicalHeight450,plan.ScratchKind,firstKey,opaqueCapability464);
        creator.PrepareTarget32(37,plan.LogicalWidth44C,plan.LogicalHeight450,plan.ScratchKind,secondKey,opaqueCapability464);
        if(plan.CreatesWindow38)creator.PrepareTarget32(38,plan.WindowWidth470,plan.WindowHeight474,2,windowKey,opaqueCapability464);
    }
    internal void Initialize()
    {
        if(entered||!sources.SourceSetupAllowed)throw new InvalidOperationException("Native cold scratch initialization requires pristine inactive owner.");
        entered=true;sources.PrepareCreator(creator);
        if(!sources.CreateForCommand(36,plan.LogicalWidth44C,plan.LogicalHeight450,plan.ScratchKind)||!sources.CreateForCommand(37,plan.LogicalWidth44C,plan.LogicalHeight450,plan.ScratchKind))throw new NotSupportedException("Native scratch allocation failure policy remains required.");
        FieldB6C8=FieldB6CC=1;
        if(plan.CreatesWindow38)
        {
            if(!sources.CreateForCommand(38,plan.WindowWidth470,plan.WindowHeight474,2))throw new NotSupportedException("Native window allocation failure policy remains required.");
            targets.SelectCurrent(38);targets.ClearSelected();targets.SelectCurrent(-1);
        }
        FieldB6D0=1;
    }
}
}
