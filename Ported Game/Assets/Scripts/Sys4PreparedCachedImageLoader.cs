#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
//Preparation consumes explicit decoded/header/hash and physical upload facts.
//Active commands only acquire logical owners and bind cached immutable payloads.
//Mutable source contents, real decode/device format and factory adoption separate.
internal sealed class Sys4PreparedCachedImageLoader:ISys4PreparedNativeSurfaceLoader
{
    private sealed class Image
    {
        internal readonly int Width,Height;internal readonly string Sha256;internal bool Quarantined693;
        internal readonly Dictionary<(uint,bool),Sys4PreparedRecordRasterHost.PreparedSourcePayload> Variants=new();
        internal Image(int width,int height,string sha){Width=width;Height=height;Sha256=sha;}
    }
    private sealed class Lease:Sys4NativeResolvedImage
    {
        internal readonly Sys4PreparedCachedImageLoader Owner;internal readonly Image Image;internal bool Released;
        internal Lease(Sys4PreparedCachedImageLoader owner,int id,Image image):base(id){Owner=owner;Image=image;}
    }
    private sealed class PrivateVariant
    {
        internal readonly Sys4PreparedRecordRasterHost.PreparedSourcePayload Payload;
        internal readonly Sys4PreparedTargetRaster Raster;internal readonly Sys4PreparedNativeSurfaceWriter Writer;
        internal PrivateVariant(Sys4PreparedRecordRasterHost.PreparedSourcePayload payload,Sys4PreparedTargetRaster raster,Sys4PreparedNativeSurfaceWriter writer){Payload=payload;Raster=raster;Writer=writer;}
    }
    private sealed class LoadedBinding
    {
        internal readonly int Slot;internal Sys4PreparedRecordRasterHost.PreparedSourcePayload? Payload;internal Sys4PreparedNativeSurfaceWriter? Writer;
        internal LoadedBinding(int slot)=>Slot=slot;
    }
    private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly Sys4PreparedRecordRasterHost host;
    private readonly Dictionary<int,Image> images=new();
    private readonly Dictionary<(int Slot,int Source,uint Key),PrivateVariant> privateVariants=new();
    // Read-ahead of a planned list; dispose after the last planned image.
    internal Func<int[],IDisposable?>? Ahead953;
    internal IDisposable? ReadAhead953(IEnumerable<int> ids)=>ReadAhead953(System.Linq.Enumerable.Select(ids,id=>(id,false)));
    internal IDisposable? ReadAhead953(IEnumerable<(int Resource,bool Divided)> images)
    {
        if(Ahead953==null)return null;
        var seen=new HashSet<int>();var planned=new List<int>();
        foreach(var (id,divided) in images)if(!HasVariant(id,0,divided)&&seen.Add(id))planned.Add(id);
        return Ahead953(planned.ToArray());
    }
    internal int ResolveCount {get;private set;}internal int InitializeCount {get;private set;}
    internal int BindCount {get;private set;}internal int RetirementCount {get;private set;}internal int ReleaseCount {get;private set;}
    internal int QuarantinedResolves693 {get;private set;}
    internal IEnumerable<(int Width,int Height)> PreparedDimensions693()=>System.Linq.Enumerable.Distinct(System.Linq.Enumerable.Select(images.Values,i=>(i.Width,i.Height)));
    internal void RequireNoPreparedProtected693(Func<int,bool> protectedSource){foreach(var item in images)if(protectedSource(item.Key)&&!item.Value.Quarantined693)throw new InvalidOperationException("Protected source was prepared before collection pixel exclusion: resource="+item.Key);}
    internal void PrepareQuarantined693(int id,int width,int height,string headerSha,Sys4PreparedRecordRasterHost.PreparedSourcePayload black)
    {
        RequirePreparationHost(host);host.RequirePayload(black);
        if(images.ContainsKey(id)||width<=0||height<=0||black.Token.Width!=width||black.Token.Height!=height||headerSha.Length!=64)throw new InvalidOperationException("Quarantine requires fresh metadata-backed geometry and opaque black payload.");
        var image=new Image(width,height,"quarantined-header:"+headerSha){Quarantined693=true};image.Variants.Add((0u,false),black);images.Add(id,image);
    }
    internal void PrepareOpaqueVariant698(int id,uint key,int width,int height,string headerSha,Sys4PreparedRecordRasterHost.PreparedSourcePayload black,bool divided=false)
    {
        RequirePreparationHost(host);host.RequirePayload(black);
        if(width<=0||height<=0||black.Token.Width!=width||black.Token.Height!=height||headerSha.Length!=64)throw new InvalidOperationException("Opaque source requires explicit bounded geometry");
        if(!images.TryGetValue(id,out var image)){image=new Image(width,height,"quarantined-header:"+headerSha){Quarantined693=true};images.Add(id,image);}
        if(image.Width!=width||image.Height!=height)throw new InvalidOperationException("Opaque source geometry differs from cached source");
        if(!image.Variants.ContainsKey((key,divided)))image.Variants.Add((key,divided),black);
    }
    internal Sys4PreparedCachedImageLoader(Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedRecordRasterHost host)
    {
        if(sources==null||host==null||!host.IsOwnedBySources(sources))throw new ArgumentException("Cached image loader requires same table/physical owner.");
        this.sources=sources;this.host=host;
    }
    internal void RequirePreparationHost(Sys4PreparedRecordRasterHost candidate){if(!ReferenceEquals(candidate,host)||!sources.SourceSetupAllowed)throw new InvalidOperationException("Cached image preparation requires matching inactive physical/source owner.");}
    // Pure query: an immutable key/mode variant of the source is already cached (no state change).
    // 963: a deferred picture counts; it is prepared before the command that loads it.
    internal bool HasVariant(int sourceId,uint key,bool divided)=>images.TryGetValue(sourceId,out var image)&&image.Variants.ContainsKey((key,divided))||Deferred963?.Has(sourceId,key,divided)==true;
    internal Sys4CanonicalDeferredImages963? Deferred963;
    //Explicit inactive read of an already prepared image, with no VFS lookup or
    //decode. Appendix691 uses only the policy's known ROOM background source.
    internal (int Width,int Height,byte[] Pixels) CopyPreparedImageForSetup(int sourceId,uint key,Sys4PreparedTargetRaster raster)
    {
        RequirePreparationHost(host);host.RequireInactivePreparation(raster);
        if(!images.TryGetValue(sourceId,out var image)||!image.Variants.TryGetValue((key,false),out var payload))throw new InvalidOperationException("Prepared background image is unavailable.");
        host.RequirePayload(payload);var pixels=new byte[checked(image.Width*image.Height*4)];raster.ReadSource(payload.Key,payload.Token,pixels);return(image.Width,image.Height,pixels);
    }
    internal void PrepareImage(int sourceId,uint key,bool divided,int width,int height,string sha256,Sys4PreparedRecordRasterHost.PreparedSourcePayload payload)
    {
        if(!sources.SourceSetupAllowed)throw new InvalidOperationException("Image variants must prepare outside active source commands/draw.");
        host.RequirePayload(payload);
        if(payload.Token.Mutable)throw new ArgumentException("Shared immutable image cache cannot adopt a private mutable texture.");
        if(width<=0||height<=0||payload.Token.Width!=width||payload.Token.Height!=height||sha256==null||sha256.Length!=64)
            throw new ArgumentException("Cached image requires explicit decoded dimensions and immutable SHA256 matching upload input.");
        for(var n=0;n<sha256.Length;n++)if(!Uri.IsHexDigit(sha256[n]))throw new ArgumentException("Invalid cached image SHA256.");
        if(!divided&&payload.Token.Edge<Math.Max(width,height))throw new ArgumentException("Ordinary native image requires one prepared child.");
        if(!images.TryGetValue(sourceId,out var image)){image=new Image(width,height,sha256);images.Add(sourceId,image);}
        else if(image.Width!=width||image.Height!=height||!string.Equals(image.Sha256,sha256,StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Cached source variants differ from immutable decoded source identity.");
        if(image.Variants.ContainsKey((key,divided)))throw new InvalidOperationException("Cached native key/mode variant already prepared.");
        image.Variants.Add((key,divided),payload);
    }
    internal void PreparePrivateVariant(int slot,int sourceId,uint key,Sys4PreparedRecordRasterHost.PreparedSourcePayload payload,Sys4PreparedTargetRaster raster,Sys4PreparedNativeSurfaceWriter writer)
    {
        if(!sources.SourceSetupAllowed||(uint)slot>=Sys4NativeSurfaceGeometryRegistry.SourceCount)throw new InvalidOperationException("Private native image mapping requires valid inactive source setup.");
        host.RequireInactivePreparation(raster);host.RequirePayload(payload);
        if(!writer.IsOwnedBy(sources,host,raster)||!payload.Token.Mutable||payload.Token.Edge!=0||!images.TryGetValue(sourceId,out var image)||
            !image.Variants.TryGetValue((key,false),out var immutable)||immutable.Token.Width!=payload.Token.Width||immutable.Token.Height!=payload.Token.Height)
            throw new ArgumentException("Private native image mapping requires matching immutable variant and private physical writer.");
        foreach(var variant in privateVariants)
        {
            if(!ReferenceEquals(variant.Value.Writer,writer))throw new InvalidOperationException("Private native images must share their canonical writer owner.");
            if(variant.Key.Slot!=slot&&ReferenceEquals(variant.Value.Payload.Token,payload.Token))throw new InvalidOperationException("Private native texture cannot alias across live slots.");
        }
        privateVariants.Add((slot,sourceId,key),new PrivateVariant(payload,raster,writer));
    }
    public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry owner)=>ReferenceEquals(owner,sources);
    public Sys4NativeResolvedImage Resolve(int sourceId)
    {
        if(!images.TryGetValue(sourceId,out var image))throw new NotSupportedException("Reached image source is not prepared: resource="+sourceId);
        if(image.Quarantined693)QuarantinedResolves693++;
        ResolveCount++;return new Lease(this,sourceId,image);
    }
    private Lease RequireLease(Sys4NativeResolvedImage image)
    {
        if(image is not Lease lease||!ReferenceEquals(lease.Owner,this)||lease.Released)throw new InvalidOperationException("Cached image lease is foreign or retired.");return lease;
    }
    public Sys4NativeCreatedSurface Construct(int slot,bool divided)
    {
        Sys4NativeCreatedSurface? source=null;
        source=new Sys4NativeCreatedSurface(()=>{host.RetireSourceBinding(slot,source!.Geometry);RetirementCount++;}){BackendBinding=new LoadedBinding(slot)};return source;
    }
    public bool Initialize(Sys4NativeCreatedSurface source,Sys4NativeResolvedImage image,uint key,bool divided)
    {
        var lease=RequireLease(image);
        if(!lease.Image.Variants.TryGetValue((key,divided),out var payload))
        {
            if(Deferred963?.Has(image.SourceId,key,divided)==true)throw new InvalidOperationException("Deferred picture reached its command unprepared: resource="+image.SourceId);
            return false;
        }
        if(source.BackendBinding is not LoadedBinding binding)throw new InvalidOperationException("Cached image requires its constructed private source owner.");
        host.RequirePayload(payload);source.Geometry.InitializeCreated(lease.Image.Width,lease.Image.Height,divided?3:0);
        if(!divided&&privateVariants.TryGetValue((binding.Slot,image.SourceId,key),out var variant))
        {
            host.RequirePayload(variant.Payload);variant.Raster.CopySourceToPrivate(variant.Payload.Key,variant.Payload.Token,payload.Key,payload.Token);
            payload=variant.Payload;binding.Writer=variant.Writer;
        }
        binding.Payload=payload;InitializeCount++;return true;
    }
    public void Bind(int slot,Sys4NativeCreatedSurface source)
    {
        if(source.BackendBinding is not LoadedBinding binding||binding.Slot!=slot||binding.Payload is not { } payload)throw new InvalidOperationException("Initialized image has no matching prepared source owner/payload.");
        host.BindSourcePayload(slot,payload,source.Geometry);binding.Writer?.BindInitializedOwner(slot,source.Geometry,payload);BindCount++;
    }
    public void Release(Sys4NativeResolvedImage image){var lease=RequireLease(image);lease.Released=true;ReleaseCount++;}
}
}
