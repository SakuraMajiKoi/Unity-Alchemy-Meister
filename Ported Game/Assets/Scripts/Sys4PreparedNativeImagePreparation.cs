#nullable enable
using System;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
//Only loading-time read/decode/upload/child preparation. Native display/tile
//facts required; no actual device padding/default/format or full factory claim.
internal sealed partial class Sys4PreparedNativeImagePreparation
{
    private readonly IReadOnlyVfs vfs;private readonly Sys4PreparedTargetRaster raster;
    private readonly Sys4PreparedRecordRasterHost host;private readonly Sys4PreparedCachedImageLoader loader;
    private readonly int nativeDisplayBits,division;
    internal int Division=>division;
    internal Func<int,bool>? ExcludedPixelSource693;
    internal Sys4PreparedNativeImagePreparation(IReadOnlyVfs vfs,Sys4PreparedTargetRaster raster,Sys4PreparedRecordRasterHost host,Sys4PreparedCachedImageLoader loader,int nativeDisplayBits,int division)
    {
        if(vfs==null||raster==null||host==null||loader==null||nativeDisplayBits!=32||division<=0)throw new ArgumentException("Required VFS/physical/native32-bit/tile preparation facts.");
        loader.RequirePreparationHost(host);host.RequireInactivePreparation(raster);
        this.vfs=vfs;this.raster=raster;this.host=host;this.loader=loader;this.nativeDisplayBits=nativeDisplayBits;this.division=division;
        loader.Ahead953=Ahead953;
    }
    private Sys4ImageReadAhead953? ahead953;
    // Optional. Distinct image IDs in the order the caller will prepare them.
    private IDisposable? Ahead953(int[] ids)
    {
        if(ids.Length<2||ahead953!=null||Deferred963?.Planning==true||vfs is not IReadOnlyVfsConcurrentReads953 {ConcurrentReads953:true}||Sys4ImageReadAhead953.DiagnosticOriginal953||VfsEntry.DiagnosticReadObserver850!=null)return null;
        return ahead953=new Sys4ImageReadAhead953(vfs,nativeDisplayBits,ExcludedPixelSource693,ids,done=>{if(ReferenceEquals(ahead953,done))ahead953=null;});
    }
    internal Sys4NativeImageRgba Prepare(int sourceId,uint packedKey,bool divided,ulong physicalKey,byte[]? read957=null)
    {
        loader.RequirePreparationHost(host);host.RequireInactivePreparation(raster);if(raster.HasPreparedSource(physicalKey))throw new InvalidOperationException("Image preparation requires fresh physical source key.");
        if(ExcludedPixelSource693?.Invoke(sourceId)==true)throw new InvalidOperationException("Quarantined collection source refused before pixel VFS resolution/decode: resource="+sourceId);
        if(Deferred963 is {Planning:true} deferred963&&read957==null)
        {
            if(loader.HasVariant(sourceId,packedKey,divided))throw new InvalidOperationException("Cached native key/mode variant already prepared.");
            return deferred963.Plan(sourceId,packedKey,divided,physicalKey);
        }
        var cost=Sys4ImagePreparationCosts938.Begin(sourceId,packedKey,divided);
        var image=read957==null?ahead953?.Take(sourceId):null;
        if(image!=null)cost?.Mark("ahead");
        else if(read957==null){image=Sys4NativeImageRgba.DecodeKept963(vfs.ResolveNumeric(sourceId),nativeDisplayBits);cost?.Mark("decode");}
        else
        {
            image=Sys4NativeImageRgba.Decode(read957,nativeDisplayBits);cost?.Mark("decode");
        }
        var edge=divided?division:Math.Max(image.Width,image.Height);cost?.Mark("key");
        if(read957==null)raster.PreparePicture971(physicalKey,sourceId,image,packedKey,divided?division:0);
        else raster.PrepareSource(physicalKey,image.Width,image.Height,edge,packedKey==0?image.Pixels:image.WithColorKey(packedKey));
        cost?.Mark("upload");
        var payload=host.PrepareSourcePayload(physicalKey,raster.PreparedSource(physicalKey),edge);cost?.Mark("payload");
        loader.PrepareImage(sourceId,packedKey,divided,image.Width,image.Height,image.SourceSha256,payload);cost?.Mark("variant");
        if(cost!=null){cost.Width=image.Width;cost.Height=image.Height;cost.Complete=true;}return image;
    }
}
}
