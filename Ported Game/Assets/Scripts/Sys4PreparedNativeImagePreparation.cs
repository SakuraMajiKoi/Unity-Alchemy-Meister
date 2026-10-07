#nullable enable
using System;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
//Only loading-time read/decode/upload/child preparation. Native display/tile
//facts required; no actual device padding/default/format or full factory claim.
internal sealed class Sys4PreparedNativeImagePreparation
{
    private readonly IReadOnlyVfs vfs;private readonly Sys4PreparedTargetRaster raster;
    private readonly Sys4PreparedRecordRasterHost host;private readonly Sys4PreparedCachedImageLoader loader;
    private readonly int nativeDisplayBits,division;
    internal Sys4PreparedNativeImagePreparation(IReadOnlyVfs vfs,Sys4PreparedTargetRaster raster,Sys4PreparedRecordRasterHost host,Sys4PreparedCachedImageLoader loader,int nativeDisplayBits,int division)
    {
        if(vfs==null||raster==null||host==null||loader==null||nativeDisplayBits!=32||division<=0)throw new ArgumentException("Required VFS/physical/native32-bit/tile preparation facts.");
        loader.RequirePreparationHost(host);host.RequireInactivePreparation(raster);
        this.vfs=vfs;this.raster=raster;this.host=host;this.loader=loader;this.nativeDisplayBits=nativeDisplayBits;this.division=division;
    }
    internal Sys4NativeImageRgba Prepare(int sourceId,uint packedKey,bool divided,ulong physicalKey)
    {
        loader.RequirePreparationHost(host);host.RequireInactivePreparation(raster);if(raster.HasPreparedSource(physicalKey))throw new InvalidOperationException("Image preparation requires fresh physical source key.");
        var image=Sys4NativeImageRgba.Decode(vfs.ResolveNumeric(sourceId).ReadAllBytes(),nativeDisplayBits);
        var edge=divided?division:Math.Max(image.Width,image.Height);raster.PrepareSource(physicalKey,image.Width,image.Height,edge,image.WithColorKey(packedKey));
        var payload=host.PrepareSourcePayload(physicalKey,raster.PreparedSource(physicalKey),edge);
        loader.PrepareImage(sourceId,packedKey,divided,image.Width,image.Height,image.SourceSha256,payload);return image;
    }
}
}
