#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
//Prepared uninitialized ordinary/explicit32-bit target resources. No fresh pixel defaults.
internal sealed class Sys4PreparedNativeSurfaceCreation:ISys4PreparedNativeSurfaceCreator
{
    private readonly Sys4NativeSurfaceGeometryRegistry sources;private readonly Sys4PreparedRecordRasterHost host;
    private readonly Sys4PreparedTargetRaster raster;private readonly Sys4PreparedNativeSurfaceWriter writer;
    private readonly Sys4PreparedNativeRenderTargets? targets;
    private readonly Dictionary<(int Slot,int Width,int Height,int Kind),Sys4PreparedRecordRasterHost.PreparedSourcePayload> prepared=new();
    private readonly Dictionary<(int Slot,int Width,int Height,int Kind),Queue<Sys4PreparedRecordRasterHost.PreparedSourcePayload>> occurrences=new();
    internal int PreparedOccurrenceCount {get;private set;}
    internal int ConsumedOccurrenceCount {get;private set;}
    internal bool HasPreparedCreation799(int slot,int width,int height,int kind)
    {
        var recipe=(slot,width,height,kind);
        return prepared.ContainsKey(recipe)||occurrences.TryGetValue(recipe,out var pool)&&pool.Count>0;
    }
    private sealed class Binding
    {
        internal readonly int Slot;internal Sys4PreparedRecordRasterHost.PreparedSourcePayload? Payload;
        internal (int Slot,int Width,int Height,int Kind)? OccurrenceRecipe;
        internal Binding(int slot)=>Slot=slot;
    }
    internal int RecycledOccurrenceCount {get;private set;}
    // Native 0047D980 allocates synchronously at the reached 0x1F8. A kind0 recipe whose dimensions are only known at run time (e.g. BUNKI's
    // text-sized slot from measured extents) cannot be cold-prepared; with this explicit owner policy it gets one fresh occurrence at the call,
    // only while the physical host is idle (no draw/manager pass). Never reuses previous texture bytes;kind1/2 stay fail-closed.
    private Func<ulong>? onDemandKind0Keys;
    internal int OnDemandAllocationCount {get;private set;}
    internal void EnableOnDemandKind0(Func<ulong> keys){if(onDemandKind0Keys!=null||keys==null)throw new InvalidOperationException("On-demand kind0 policy requires one explicit key owner.");onDemandKind0Keys=keys;}
    internal Sys4PreparedNativeSurfaceCreation(Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedRecordRasterHost host,Sys4PreparedTargetRaster raster,Sys4PreparedNativeSurfaceWriter writer,Sys4PreparedNativeRenderTargets? targets=null)
    {
        if(!host.IsOwnedBySources(sources)||!writer.IsOwnedBy(sources,host,raster))throw new ArgumentException("Created source producer requires same table/physical/writer owners.");
        if(targets!=null&&!targets.IsOwnedBy(sources,host,raster))throw new ArgumentException("Created targets require same physical/source owners.");
        host.RequireInactivePreparation(raster);this.sources=sources;this.host=host;this.raster=raster;this.writer=writer;this.targets=targets;
    }
    internal void Prepare(int slot,int width,int height,ulong key)
    {
        if(!sources.SourceSetupAllowed||(uint)slot>=1000||width<=0||height<=0||prepared.ContainsKey((slot,width,height,0))||occurrences.ContainsKey((slot,width,height,0)))throw new InvalidOperationException("Created source preparation requires valid fresh inactive slot/dimensions.");
        host.RequireInactivePreparation(raster);if(raster.HasPreparedSource(key))throw new InvalidOperationException("Created source physical key already owned.");
        raster.PrepareCreatedSource(key,width,height);prepared.Add((slot,width,height,0),host.PrepareSourcePayload(key,raster.PreparedSource(key),Math.Max(width,height)));
    }
    internal void PrepareTarget32(int slot,int width,int height,int kind,ulong key,bool opaqueCapability464)
    {
        if(targets==null||!sources.SourceSetupAllowed||(uint)slot>=1000||width<=0||height<=0||kind is not (1 or 2)||prepared.ContainsKey((slot,width,height,kind))||occurrences.ContainsKey((slot,width,height,kind)))throw new InvalidOperationException("Created target preparation requires explicit same-owner target producer.");
        host.RequireInactivePreparation(raster);raster.PrepareCreatedRenderTargetSource32(key,width,height,kind,opaqueCapability464);
        prepared.Add((slot,width,height,kind),host.PrepareSourcePayload(key,raster.PreparedSource(key),Math.Max(width,height)));
    }
    internal void PrepareOccurrence32(int slot,int width,int height,int kind,ulong key,bool opaqueCapability464)
    {
        var recipe=(slot,width,height,kind);
        if(!sources.SourceSetupAllowed||(uint)slot>=1000||width<=0||height<=0||kind is not (0 or 1 or 2)||prepared.ContainsKey(recipe)||raster.HasPreparedSource(key)||kind!=0&&targets==null)
            throw new InvalidOperationException("Fresh occurrence requires inactive exact recipe and unused physical key, without reusable payload.");
        host.RequireInactivePreparation(raster);
        if(kind==0)raster.PrepareCreatedSource(key,width,height);else raster.PrepareCreatedRenderTargetSource32(key,width,height,kind,opaqueCapability464);
        var payload=host.PrepareSourcePayload(key,raster.PreparedSource(key),Math.Max(width,height));
        if(!occurrences.TryGetValue(recipe,out var queue)){queue=new Queue<Sys4PreparedRecordRasterHost.PreparedSourcePayload>();occurrences.Add(recipe,queue);}queue.Enqueue(payload);PreparedOccurrenceCount++;
    }
    internal bool HasOccurrenceRecipe(int slot,int width,int height,int kind)=>occurrences.ContainsKey((slot,width,height,kind))||prepared.ContainsKey((slot,width,height,kind));
    public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry owner)=>ReferenceEquals(owner,sources);
    internal bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry owner,Sys4PreparedRecordRasterHost physical,Sys4PreparedTargetRaster device,Sys4PreparedNativeRenderTargets targetOwner)=>ReferenceEquals(owner,sources)&&ReferenceEquals(physical,host)&&ReferenceEquals(device,raster)&&ReferenceEquals(targetOwner,targets);
    public Sys4NativeCreatedSurface Construct(int slot,bool divided)
    {
        if(divided)throw new NotSupportedException("Native divided created source remains required.");
        //A retired fresh occurrence is physically re-created (0047D980 releases then CreateTexture's a driver-fresh texture of
        //the same recipe) and returns to its recipe pool;only the key/token identity is reused,never previous texture bytes.
        Sys4NativeCreatedSurface? source=null;var binding=new Binding(slot);
        source=new Sys4NativeCreatedSurface(()=>
        {
            var retired=host.RetireSourceBinding(slot,source!.Geometry);
            if(retired&&binding.OccurrenceRecipe is {} recipe&&binding.Payload is {} payload)
            {raster.RecreateRetiredOccurrence(payload.Key,payload.Token);occurrences[recipe].Enqueue(payload);binding.Payload=null;RecycledOccurrenceCount++;}
        }){BackendBinding=binding};return source;
    }
    public int Initialize(Sys4NativeCreatedSurface source,int width,int height,int kind)
    {
        if(kind is not (0 or 1 or 2)||kind!=0&&targets==null)throw new NotSupportedException("Native created source kind/profile remains unprepared.");
        if(source.BackendBinding is not Binding binding)throw new NotSupportedException("Reached native created source has no prepared owner.");
        var recipe=(binding.Slot,width,height,kind);Sys4PreparedRecordRasterHost.PreparedSourcePayload payload;
        if(occurrences.TryGetValue(recipe,out var queue)){
            if(queue.Count==0&&(kind!=0||onDemandKind0Keys==null))throw new NotSupportedException($"Fresh native allocation occurrence pool exhausted; no reusable fallback (slot{recipe.Item1} {recipe.Item2}x{recipe.Item3} kind{recipe.Item4}).");
            if(queue.Count==0){var key=onDemandKind0Keys!();host.RequireInactivePreparation(raster);if(raster.HasPreparedSource(key))throw new InvalidOperationException("On-demand created source physical key already owned.");
                raster.PrepareCreatedSource(key,width,height);payload=host.PrepareSourcePayload(key,raster.PreparedSource(key),Math.Max(width,height));OnDemandAllocationCount++;}
            else payload=queue.Dequeue();
            ConsumedOccurrenceCount++;binding.OccurrenceRecipe=recipe;
        }
        else if(!prepared.TryGetValue(recipe,out payload!))
        {
            if(kind!=0||onDemandKind0Keys==null||width<=0||height<=0)throw new NotSupportedException($"Reached native created slot/dimensions were not prepared (slot{recipe.Item1} {recipe.Item2}x{recipe.Item3} kind{recipe.Item4}).");
            var key=onDemandKind0Keys();host.RequireInactivePreparation(raster);if(raster.HasPreparedSource(key))throw new InvalidOperationException("On-demand created source physical key already owned.");
            raster.PrepareCreatedSource(key,width,height);payload=host.PrepareSourcePayload(key,raster.PreparedSource(key),Math.Max(width,height));
            occurrences.Add(recipe,new Queue<Sys4PreparedRecordRasterHost.PreparedSourcePayload>());binding.OccurrenceRecipe=recipe;OnDemandAllocationCount++;ConsumedOccurrenceCount++;
        }
        host.RequirePayload(payload);if(kind==0)raster.ResetCreatedContent(payload.Key,payload.Token);else raster.ResetCreatedRenderTargetContent(payload.Key,payload.Token);binding.Payload=payload;return 0;
    }
    public void Bind(int slot,Sys4NativeCreatedSurface source)
    {
        if(source.BackendBinding is not Binding binding||binding.Slot!=slot||binding.Payload is not { } payload)throw new InvalidOperationException("Created source has no matching initialized private payload.");
        host.BindSourcePayload(slot,payload,source.Geometry);if(source.Geometry.NativeKind418==0)writer.BindInitializedOwner(slot,source.Geometry,payload);else targets!.BindInitializedOwner(slot,source.Geometry,payload);
    }
}
}
