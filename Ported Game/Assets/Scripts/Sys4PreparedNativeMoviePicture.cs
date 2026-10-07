#nullable enable
using System;
using System.Threading;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
//One captured unmasked RGB24 sample renderer and existing canonical source lifetime.
//No decoder, movie entry, scheduling, current/EOF query, wait, audio or logical rebind.
internal sealed class Sys4PreparedNativeMoviePicture
{
    private readonly Sys4MovieState movies;
    private readonly Sys4MovieRecord owner;
    private readonly long epoch;
    private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly Sys4NativeSurfaceGeometry geometry;
    private readonly Sys4PreparedNativeSurfaceWriter writer;
    private readonly Sys4PreparedMovieFrames.Identity key;
    private readonly int sampleWidth,sampleHeight;
    internal Sys4NativeMoviePictureState RendererState { get; } = new Sys4NativeMoviePictureState();
    internal Sys4PreparedNativeMoviePicture(Sys4Vm vm,Sys4MovieRecord owner,Sys4NativeSurfaceGeometryRegistry sources,
        Sys4NativeSurfaceGeometry geometry,Sys4PreparedNativeSurfaceWriter writer,Sys4PreparedMovieFrames.Identity key,int sampleWidth,int sampleHeight)
    {
        if(vm==null||owner==null||key==null||!vm.OwnsNativeSourceTable(sources)||!sources.SourceSetupAllowed||!sources.IsCurrent(owner.SurfaceId,geometry)||!writer.IsOwnedBy(sources)||
            !vm.RenderState.MovieState.IsCurrentSource(owner,owner.SourceEpoch)||owner.ResourceId!=key.ResourceId||owner.SurfaceId!=key.SurfaceId||
            key.Width!=geometry.Width||key.Height!=geometry.Height||sampleWidth<=0||sampleHeight<=0||geometry.NativeKind418!=0)
            throw new ArgumentException("Explicit current same movie/source/ordinary32-bit picture owner required.");
        writer.RequireTextBinding(owner.SurfaceId,geometry);
        movies=vm.RenderState.MovieState;this.owner=owner;epoch=owner.SourceEpoch;this.sources=sources;this.geometry=geometry;this.writer=writer;this.key=key;
        this.sampleWidth=sampleWidth;this.sampleHeight=sampleHeight;
    }
    internal bool IsCurrent=>movies.IsCurrentSource(owner,epoch)&&sources.IsCurrent(owner.SurfaceId,geometry);
    internal bool MatchesSource(Sys4MovieState bank,Sys4MovieRecord record,long sourceEpoch)=>
        ReferenceEquals(movies,bank)&&ReferenceEquals(owner,record)&&epoch==sourceEpoch;
    internal Sys4PreparedMovieFrames.Identity Key=>key;
    internal bool SetMovieStatus(int status)
    {
        if(!IsCurrent||!sources.SourceSetupAllowed)return false;
        geometry.SetMovieStatus(status);return true;
    }
    internal bool RetirePixels(int retainedFlags)
    {
        if(!IsCurrent)return false;
        if(!SetMovieStatus(0))return false; //00469330 destination434->42C.
        //00411E18..00411E31: retain flags&3==2, otherwise47F960(null,0,0).
        //The null rectangle means retained source bounds, including empty bounds.
        return (retainedFlags&3)==2||sources.FillForCommand(owner.SurfaceId,geometry.Bounds,0,0);
    }
    //00404E90 consumes renderer420->5B4;00404EF0 samples its5B8 interlock.
    //No movie43C/flags440 or manager dirtyB574 substitution.
    internal bool ConsumeNewPicture()=>IsCurrent&&RendererState.ConsumeNewPicture();
    internal bool QueryCopyInterlocked()=>IsCurrent&&RendererState.QueryCopyInterlocked();
    internal bool PublishRgb24(Sys4PreparedMovieFrames.Identity current,byte[] pixels)
    {
        if(!IsCurrent||!key.Equals(current))return false;
        //00468230 returns S_OK without copying when another valid sample copy
        //already owns the renderer. Invalid pointer/media/format paths remain gated.
        if(!RendererState.TryBeginCopy())return true;
        var completed=false;
        try
        {
            writer.CopyMovieRgb24(owner.SurfaceId,geometry,pixels,sampleWidth,sampleHeight);
            completed=true;return true;
        }
        finally{RendererState.EndCopy(completed);}
    }
}

//Fresh00468DC0 renderer fields, independent of graph scheduling/playback flags.
//Only valid prepared RGB24 copy and explicit lock/write failure paths are covered.
internal sealed class Sys4NativeMoviePictureState
{
    private int newPicture5B4,copyInterlock5B8;
    internal int NewPicture5B4=>Volatile.Read(ref newPicture5B4);
    internal int CopyInterlock5B8=>Volatile.Read(ref copyInterlock5B8);
    internal bool TryBeginCopy()
    {
        if(Interlocked.Increment(ref copyInterlock5B8)<=1)return true;
        Interlocked.Decrement(ref copyInterlock5B8);return false;
    }
    internal void EndCopy(bool success)
    {
        if(success)Volatile.Write(ref newPicture5B4,1);
        Interlocked.Decrement(ref copyInterlock5B8);
    }
    internal bool ConsumeNewPicture()
    {
        if(Volatile.Read(ref newPicture5B4)==0)return false;
        Volatile.Write(ref newPicture5B4,0);return true;
    }
    internal bool QueryCopyInterlocked()
    {
        var busy=Interlocked.Increment(ref copyInterlock5B8)>1;
        Interlocked.Decrement(ref copyInterlock5B8);return busy;
    }
}
}
