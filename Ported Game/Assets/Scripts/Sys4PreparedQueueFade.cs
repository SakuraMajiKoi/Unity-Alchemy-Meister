#nullable enable
using System;

namespace Kamidori.Scripting
{
// Prepared identity-matrix type0 Fade only; caller owns clear/successful Begin
// and native pending/duration bookkeeping. No draw-time resource preparation.
internal sealed class Sys4PreparedQueueFade
{
    private readonly Sys4PreparedTargetRaster raster;
    private readonly ulong destination,first,second,effect;
    private readonly int authoredDestination;
    private readonly Sys4PreparedTargetRaster.TargetToken destinationToken,firstToken,secondToken;
    private readonly Sys4PreparedTargetRaster.EffectToken effectToken;
    internal Sys4PreparedQueueFade(Sys4PreparedTargetRaster raster,int authoredDestination,
        ulong destination,ulong first,ulong second,ulong effect)
    {
        if(destination==first||destination==second||first==second)
            throw new InvalidOperationException("Prepared Fade requires distinct owned targets.");
        this.raster=raster;this.authoredDestination=authoredDestination;
        this.destination=destination;this.first=first;this.second=second;this.effect=effect;
        destinationToken=raster.PreparedTarget(destination);firstToken=raster.PreparedTarget(first);secondToken=raster.PreparedTarget(second);
        effectToken=raster.PreparedEffect(effect);
        if(effectToken.Level!=1&&effectToken.Level!=2)throw new InvalidOperationException("Prepared Fade effect kind mismatch.");
        if(firstToken.Width!=secondToken.Width||firstToken.Height!=secondToken.Height)
            throw new InvalidOperationException("Prepared Fade scratch dimensions differ.");
    }
    internal void Composite(Sys4NativeSurfaceTransitionQueue.Command command,uint clock,bool pending)
    {
        if(command.Surface10!=authoredDestination)throw new InvalidOperationException("Prepared Fade destination owner mismatch.");
        raster.RequireTarget(destination,destinationToken);raster.RequireTarget(first,firstToken);raster.RequireTarget(second,secondToken);
        raster.RequireEffect(effect,effectToken);raster.RequireOuterScene();
        raster.Fade(destination,first,second,effect,Sys4NativeQueueProgress.Progress24(command,clock,pending));
    }
}
}
