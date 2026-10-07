#nullable enable
using System;

namespace Kamidori.Scripting
{
// Prepared type0 fallback callback only. Caller owns destination selection,
// clear and successful outer Begin, then pending/live-duration bookkeeping.
// Full native manager/matrix/FPU/reset/session binding is not installed here.
internal sealed class Sys4PreparedQueueFallback
{
    private readonly Sys4PreparedTargetRaster raster;
    private readonly ulong destination,first,second;
    private readonly int authoredDestination;
    private readonly Sys4PreparedTargetRaster.TargetToken destinationToken,firstToken,secondToken;
    private readonly Sys4PreparedTargetRaster.Draw[] a,b;

    internal Sys4PreparedQueueFallback(Sys4PreparedTargetRaster raster,int authoredDestination,
        ulong destination,ulong first,ulong second)
    {
        if(destination==first||destination==second||first==second)
            throw new InvalidOperationException("Prepared fallback requires distinct owned targets.");
        this.raster=raster;this.authoredDestination=authoredDestination;
        this.destination=destination;this.first=first;this.second=second;
        destinationToken=raster.PreparedTarget(destination);firstToken=raster.PreparedTarget(first);secondToken=raster.PreparedTarget(second);
        a=new[]{Quad(first,firstToken)};b=new[]{Quad(second,secondToken)};
    }
    private static Sys4PreparedTargetRaster.Draw Quad(ulong key,Sys4PreparedTargetRaster.TargetToken token)
        =>new Sys4PreparedTargetRaster.Draw{Source=key,Width=token.Width,Height=token.Height,M11=1,M22=1,Argb=uint.MaxValue};

    internal void Composite(Sys4NativeSurfaceTransitionQueue.Command command,uint clock,bool pending)
    {
        if(command.Surface10!=authoredDestination)throw new InvalidOperationException("Prepared fallback destination owner mismatch.");
        // Validate all lifetimes before any GPU write, including second scratch.
        raster.RequireTarget(destination,destinationToken);raster.RequireTarget(first,firstToken);raster.RequireTarget(second,secondToken);
        raster.RequireOuterScene();
        var progress=Sys4NativeQueueProgress.Progress24(command,clock,pending);
        b[0].Argb=Sys4NativeQueueProgress.FallbackArgb24(progress);
        raster.RenderTarget(destination,first,a);
        raster.RenderTarget(destination,second,b);
    }
}
}
