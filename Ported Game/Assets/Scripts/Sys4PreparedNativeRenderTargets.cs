#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
//Canonical created-source epochs and borrowed current device target are
//separate owners. Device binding retains a retired source's texture until rebind.
internal sealed class Sys4PreparedNativeRenderTargets
{
    private sealed class Binding
    {
        internal readonly Sys4NativeSurfaceGeometry Geometry;
        internal readonly Sys4PreparedRecordRasterHost.PreparedSourcePayload Payload;
        internal readonly Sys4PreparedTargetRaster.TargetToken Target;
        internal Binding(Sys4NativeSurfaceGeometry geometry,Sys4PreparedRecordRasterHost.PreparedSourcePayload payload,Sys4PreparedTargetRaster.TargetToken target)
        {Geometry=geometry;Payload=payload;Target=target;}
    }
    private readonly Sys4NativeSurfaceGeometryRegistry sources;private readonly Sys4PreparedRecordRasterHost? host;
    private readonly Sys4PreparedTargetRaster raster;private readonly Dictionary<int,Binding> bindings=new();
    private Binding? selected;private int selectedSourceId;
    private (ulong Key,Sys4PreparedTargetRaster.TargetToken Token)? backbuffer;private bool selectedBackbuffer;
    internal int? SelectedSourceId=>selectedBackbuffer?backbuffer is {} buffer&&raster.IsTargetSelected(buffer.Key,buffer.Token)?-1:(int?)null:selected!=null&&raster.IsTargetSelected(selected.Payload.Key,selected.Target)?selectedSourceId:(int?)null;
    internal void BindBackbufferForSetup(ulong key,Sys4PreparedTargetRaster.TargetToken token)
    {
        if(host!=null)host.RequireInactivePreparation(raster);else raster.RequireInactiveSetup722();
        raster.RequireTarget(key,token);
        if(!sources.SourceSetupAllowed||backbuffer!=null||!token.Backbuffer||token.AliasSource!=null)throw new InvalidOperationException("Backbuffer requires one actual inactive device surface owner.");
        backbuffer=(key,token);
    }
    internal Sys4PreparedNativeRenderTargets(Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedRecordRasterHost host,Sys4PreparedTargetRaster raster)
    {
        if(!host.IsOwnedBySources(sources))throw new ArgumentException("Native targets require same source table.");
        host.RequireInactivePreparation(raster);this.sources=sources;this.host=host;this.raster=raster;
    }
    //Same canonical target owner, limited to actual device backbuffer binding.
    //No source payload/record host is fabricated to satisfy later capabilities.
    private Sys4PreparedNativeRenderTargets(Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedTargetRaster raster)
    {
        raster.RequireInactiveSetup722();
        if(!sources.SourceSetupAllowed)throw new InvalidOperationException("Backbuffer target setup requires inactive source ownership.");
        this.sources=sources;this.raster=raster;
    }
    internal static Sys4PreparedNativeRenderTargets CreateBackbufferOnly722(Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedTargetRaster raster)=>new(sources,raster);
    private Sys4PreparedRecordRasterHost RequireRecordHost722()=>host??throw new InvalidOperationException("Native source targets require their canonical record host.");
    internal bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry source,Sys4PreparedRecordRasterHost physical,Sys4PreparedTargetRaster candidate)=>
        ReferenceEquals(source,sources)&&ReferenceEquals(physical,host)&&ReferenceEquals(candidate,raster);
    internal bool IsOwnedBySourceAndRaster(Sys4NativeSurfaceGeometryRegistry source,Sys4PreparedTargetRaster candidate)=>ReferenceEquals(source,sources)&&ReferenceEquals(candidate,raster);
    internal void BindInitializedOwner(int slot,Sys4NativeSurfaceGeometry geometry,Sys4PreparedRecordRasterHost.PreparedSourcePayload payload)
    {
        var host=RequireRecordHost722();
        if(!sources.SourceInitializationActive||!sources.IsCurrent(slot,geometry))throw new InvalidOperationException("Target binding requires current native source initialization transaction.");
        host.RequirePayload(payload);var target=raster.PreparedTarget(payload.Key);
        if(!payload.Token.RenderTargetAlias||geometry.NativeKind418!=payload.Token.NativeRenderTargetKind||
            !ReferenceEquals(target.AliasSource,payload.Token)||geometry.Width!=target.Width||geometry.Height!=target.Height||!host.IsPayloadBound(slot,payload,geometry))
            throw new InvalidOperationException("Canonical source, sampled texture and target differ.");
        bindings[slot]=new Binding(geometry,payload,target);
    }
    internal void Select(int slot,Sys4NativeSurfaceGeometry expected)
    {
        var host=RequireRecordHost722();
        if(!sources.IsCurrent(slot,expected)||!bindings.TryGetValue(slot,out var binding)||!ReferenceEquals(binding.Geometry,expected)||!host.IsPayloadBound(slot,binding.Payload,expected))
            throw new InvalidOperationException("Native target selection requires current same-table source epoch.");
        host.RequirePayload(binding.Payload);raster.RequireTarget(binding.Payload.Key,binding.Target);
        raster.SelectNativeTarget(binding.Payload.Key,binding.Target);selected=binding;selectedSourceId=slot;selectedBackbuffer=false;
    }
    internal void RequireCurrentPhysicalTarget(int slot,ulong key,Sys4PreparedTargetRaster.TargetToken target)
    {
        if(slot==-1)
        {if(backbuffer is not {} buffer||buffer.Key!=key||!ReferenceEquals(buffer.Token,target))throw new InvalidOperationException("Queued backbuffer differs from actual device owner.");raster.RequireTarget(key,target);return;}
        var host=RequireRecordHost722();
        if(!bindings.TryGetValue(slot,out var binding)||binding.Payload.Key!=key||!ReferenceEquals(binding.Target,target)||!sources.IsCurrent(slot,binding.Geometry)||!host.IsPayloadBound(slot,binding.Payload,binding.Geometry))
            throw new InvalidOperationException("Queued target differs from current canonical source/physical epoch.");
        host.RequirePayload(binding.Payload);raster.RequireTarget(key,target);
    }
    //Physical key of the slot's current canonical source epoch (no selection or GPU work).
    internal bool TryReadCurrentPhysicalKey(int slot,out ulong key)
    {
        key=0;if(host==null||!bindings.TryGetValue(slot,out var binding)||!sources.IsCurrent(slot,binding.Geometry)||!host.IsPayloadBound(slot,binding.Payload,binding.Geometry))return false;
        key=binding.Payload.Key;return true;
    }
    internal void SelectCurrent(int slot)
    {
        if(slot==-1)
        {var buffer=backbuffer??throw new InvalidOperationException("Actual backbuffer owner is unprepared.");raster.SelectNativeTarget(buffer.Key,buffer.Token);selectedBackbuffer=true;return;}
        if(!bindings.TryGetValue(slot,out var binding))throw new InvalidOperationException("Canonical target source is not bound.");
        Select(slot,binding.Geometry);
    }
    internal void ClearSelected()
    {
        if(selectedBackbuffer)
        {var buffer=backbuffer??throw new InvalidOperationException("Actual backbuffer owner is unprepared.");raster.ClearNative(buffer.Key,buffer.Token);return;}
        var binding=selected??throw new InvalidOperationException("Native target selection has no prepared owner.");
        //No current-source check: native device retains its bound surface even
        //after source destruction. Backend verifies actual selected surface.
        raster.ClearNative(binding.Payload.Key,binding.Target);
    }
}
}
