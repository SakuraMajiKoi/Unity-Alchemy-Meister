#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
internal interface ISys4PreparedNativeSurfaceWriter
{
    bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry sources);
    int Fill(int slot,Sys4NativeSurfaceGeometry geometry,Sys4NativeSourceRectangle rectangle,uint rgb,int alpha);
}
internal interface ISys4PreparedNativeSurfaceLock
{
    int Lock(int slot,Sys4NativeSurfaceGeometry geometry,out int pitch);
    int Unlock(int slot,Sys4NativeSurfaceGeometry geometry);
}
internal interface ISys4PreparedNativeSurfaceZeroRows
{
    int ZeroRows(int slot,Sys4NativeSurfaceGeometry geometry,int physicalHeight);
}
//Required private ordinary content owners. Initial pixels are explicitly
//captured; native fresh creation and cache copy-on-write remain separate.
internal sealed class Sys4PreparedNativeSurfaceWriter:ISys4PreparedNativeSurfaceWriter,ISys4PreparedNativeSurfaceLock,ISys4PreparedNativeSurfaceCopier,ISys4PreparedNativeSurfaceZeroRows
{
    private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly Sys4PreparedRecordRasterHost host;
    private readonly Sys4PreparedTargetRaster raster;
    private sealed class Binding
    {
        internal readonly Sys4NativeSurfaceGeometry Geometry;internal readonly Sys4PreparedRecordRasterHost.PreparedSourcePayload Payload;
        internal Binding(Sys4NativeSurfaceGeometry geometry,Sys4PreparedRecordRasterHost.PreparedSourcePayload payload){Geometry=geometry;Payload=payload;}
    }
    private readonly Dictionary<int,Binding> bindings=new();
    internal Sys4PreparedNativeSurfaceWriter(Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedRecordRasterHost host,Sys4PreparedTargetRaster raster)
    {
        if(!host.IsOwnedBySources(sources))throw new ArgumentException("Native content writer requires same source table/physical owner.");
        host.RequireInactivePreparation(raster);this.sources=sources;this.host=host;this.raster=raster;
    }
    internal void BindForSetup(int slot,Sys4NativeSurfaceGeometry geometry,Sys4PreparedRecordRasterHost.PreparedSourcePayload payload)
    {
        if(!sources.SourceSetupAllowed||!sources.IsCurrent(slot,geometry))throw new InvalidOperationException("Content binding requires current inactive source owner.");
        BindMatchingOwner(slot,geometry,payload);
    }
    internal void BindInitializedOwner(int slot,Sys4NativeSurfaceGeometry geometry,Sys4PreparedRecordRasterHost.PreparedSourcePayload payload)
    {
        if(!sources.SourceInitializationActive||!sources.IsCurrent(slot,geometry))throw new InvalidOperationException("Content binding requires current native initialization transaction.");
        BindMatchingOwner(slot,geometry,payload);
    }
    internal bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry owner,Sys4PreparedRecordRasterHost physical,Sys4PreparedTargetRaster candidate)=>
        ReferenceEquals(owner,sources)&&ReferenceEquals(physical,host)&&ReferenceEquals(candidate,raster);
    private void BindMatchingOwner(int slot,Sys4NativeSurfaceGeometry geometry,Sys4PreparedRecordRasterHost.PreparedSourcePayload payload)
    {
        host.RequirePayload(payload);if(!payload.Token.Mutable||payload.Token.Edge!=0||geometry.Width!=payload.Token.Width||geometry.Height!=payload.Token.Height)
            throw new ArgumentException("Native content requires matching private ordinary32-bit physical source.");
        if(!host.IsPayloadBound(slot,payload,geometry))throw new InvalidOperationException("Native content payload must match bound physical draw source.");
        bindings[slot]=new Binding(geometry,payload);
    }
    public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry owner)=>ReferenceEquals(owner,sources);
    public int Fill(int slot,Sys4NativeSurfaceGeometry geometry,Sys4NativeSourceRectangle rectangle,uint rgb,int alpha)
    {
        if(!sources.SourceSetupAllowed||!sources.IsCurrent(slot,geometry)||!bindings.TryGetValue(slot,out var binding)||!ReferenceEquals(binding.Geometry,geometry))
            throw new InvalidOperationException("Native content writer requires current matching inactive physical source epoch.");
        var payload=binding.Payload;host.RequirePayload(payload);
        raster.BeginSourceWrite(payload.Key,payload.Token);
        try{raster.FillSourceRgb(payload.Key,payload.Token,rectangle.Left,rectangle.Top,checked(rectangle.Right-rectangle.Left),checked(rectangle.Bottom-rectangle.Top),rgb,alpha);}
        finally{raster.EndSourceWrite(payload.Key,payload.Token);}
        return 0;
    }
    private Binding RequireBinding(int slot,Sys4NativeSurfaceGeometry geometry)
    {
        if(!sources.IsCurrent(slot,geometry)||!bindings.TryGetValue(slot,out var binding)||!ReferenceEquals(binding.Geometry,geometry)||!host.IsPayloadBound(slot,binding.Payload,geometry))
            throw new InvalidOperationException("Texture writer requires current same-table physical source epoch.");
        host.RequirePayload(binding.Payload);return binding;
    }
    internal void RequireTextBinding(int slot,Sys4NativeSurfaceGeometry geometry)
    {
        if(!sources.SourceSetupAllowed)throw new InvalidOperationException("Text writer requires inactive current native source.");
        RequireBinding(slot,geometry);
    }
    public int Lock(int slot,Sys4NativeSurfaceGeometry geometry,out int pitch)
    {
        if(!sources.IsTextureLockOperation(slot,geometry)||sources.IsTextureWriteActive(slot,geometry))throw new InvalidOperationException("Texture lock requires current native source transaction.");
        var payload=RequireBinding(slot,geometry).Payload;pitch=raster.BeginSourceWrite(payload.Key,payload.Token);return 0;
    }
    public int Unlock(int slot,Sys4NativeSurfaceGeometry geometry)
    {
        if(!sources.IsTextureLockOperation(slot,geometry)||!sources.IsTextureWriteActive(slot,geometry))throw new InvalidOperationException("Texture unlock requires nativeB610/current source transaction.");
        var payload=RequireBinding(slot,geometry).Payload;raster.EndSourceWrite(payload.Key,payload.Token);return 0;
    }
    public int ZeroRows(int slot,Sys4NativeSurfaceGeometry geometry,int physicalHeight)
    {
        if(!sources.IsTextureWriteActive(slot,geometry))throw new InvalidOperationException("Native ADV clear requires nativeB610/current source lock");
        var payload=RequireBinding(slot,geometry).Payload;raster.ZeroSourceRows(payload.Key,payload.Token,physicalHeight);return 0;
    }
    internal void DrawGlyph(int slot,Sys4NativeSurfaceGeometry geometry,Sys4NativeGlyphPacket packet,byte[] bitmap,uint colorRef)
    {
        if(!sources.IsTextureWriteActive(slot,geometry))throw new InvalidOperationException("Glyph requires nativeB610/current texture owner.");
        var bounds=geometry.Bounds;if(packet.Left!=bounds.Left||packet.Top!=bounds.Top||packet.Right!=bounds.Right||packet.Bottom!=bounds.Bottom)
            throw new ArgumentException("Glyph clip must match nativeB610 source bounds.");
        var payload=RequireBinding(slot,geometry).Payload;raster.DrawSourceGlyph(payload.Key,payload.Token,packet,bitmap,colorRef);
    }
    public bool Copy(int sourceSlot,Sys4NativeSurfaceGeometry source,Sys4NativeSourceRectangle sourceRectangle,int destinationSlot,Sys4NativeSurfaceGeometry destination,Sys4NativeSourceRectangle destinationRectangle)
    {
        if(!sources.SourceSetupAllowed)throw new InvalidOperationException("Native copy requires inactive source ownership.");
        if(source.NativeKind418!=0||destination.NativeKind418!=0)throw new NotSupportedException("Native copy kind1/2/divided3 staging remains unprepared.");
        //Source may be an immutable loaded ordinary image. Only destination
        //needs a private writer; input read validates canonical physical epoch.
        var input=host.RequireCurrentSourceForRead(sourceSlot,source);var output=RequireBinding(destinationSlot,destination).Payload;
        raster.CopySourceRectangle(output.Key,output.Token,input.Key,input.Token,sourceRectangle,destinationRectangle);return true;
    }
    internal void CopyMovieRgb24(int slot,Sys4NativeSurfaceGeometry geometry,byte[] sample,int width,int height)
    {
        if(!sources.SourceSetupAllowed||geometry.NativeKind418!=0)throw new InvalidOperationException("Movie copy requires inactive current ordinary canonical source.");
        var payload=RequireBinding(slot,geometry).Payload;
        raster.CopyMovieRgb24(payload.Key,payload.Token,sample,width,height,geometry.Bounds);
    }
}
}
