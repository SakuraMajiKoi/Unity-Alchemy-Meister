#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
//Private sourceB618 is deliberately outside the ordinary1000-slot bank.
//Cold allocation pool retains distinct native recreation lifetimes; no active
//GPU allocation/upload and no reusable fallback when preparation is exhausted.
internal sealed class Sys4PreparedNativeDisplayBackground : ISys4PreparedNativeDisplayBackground
{
    internal sealed class Surface
    {
        internal readonly ulong Key;
        internal readonly Sys4PreparedTargetRaster.SourceToken Token;
        internal readonly Sys4NativeSurfaceGeometry Geometry=new();
        internal bool Retired {get;private set;}
        internal Surface(ulong key,Sys4PreparedTargetRaster.SourceToken token){Key=key;Token=token;}
        internal void Retire()=>Retired=true;
    }
    private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly Sys4PreparedTargetRaster raster;
    private readonly Sys4PreparedRecordRasterHost host;
    private readonly int width470,height474;
    private readonly List<Surface> prepared=new();
    internal Surface? Current {get;private set;} //484DF0 explicitly initializesB618=null.
    internal int Consumed {get;private set;}
    internal Sys4PreparedNativeDisplayBackground(Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedRecordRasterHost host,Sys4PreparedTargetRaster raster,int width,int height)
    {
        if(sources==null||host==null||raster==null||!sources.SourceSetupAllowed||!host.IsOwnedBySources(sources)||width<=0||height<=0)
            throw new ArgumentException("Private background requires inactive source/device and captured470/474 geometry");
        host.RequireInactivePreparation(raster);
        this.sources=sources;this.host=host;this.raster=raster;width470=width;height474=height;
    }
    public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry value)=>ReferenceEquals(sources,value);
    internal void PrepareOccurrence(ulong key)
    {
        if(!sources.SourceSetupAllowed||Consumed!=0||raster.HasPreparedSource(key))
            throw new InvalidOperationException("Background allocation requires fresh inactive occurrence");
        host.RequireInactivePreparation(raster);
        raster.PrepareCreatedSource(key,width470,height474);
        prepared.Add(new Surface(key,raster.PreparedSource(key)));
    }
    internal Surface PreparedAt(int index)=>prepared[index];
    public void RecreateSolid(uint rgb)
    {
        if(!sources.SourceSetupAllowed||Consumed>=prepared.Count)
            throw new NotSupportedException("Native private background allocation occurrence not prepared");
        host.RequireInactivePreparation(raster);
        var next=prepared[Consumed++];
        Current?.Retire();Current=next;
        raster.ResetCreatedContent(next.Key,next.Token);
        next.Geometry.InitializeCreated(width470,height474,0); //47C860 passeskind0/ownerid-1.
        raster.BeginSourceWrite(next.Key,next.Token);
        try{raster.FillSourceRgb(next.Key,next.Token,0,0,width470,height474,rgb,255);}
        finally{raster.EndSourceWrite(next.Key,next.Token);}
    }
}
}
