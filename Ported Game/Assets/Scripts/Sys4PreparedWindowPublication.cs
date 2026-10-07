#nullable enable
using System;
namespace Kamidori.Scripting
{
//483390(0,0). Same selector/scene/source draw owner as full native range.
internal sealed class Sys4PreparedWindowPublication
{
    private readonly Sys4PreparedNativeRenderTargets targets;
    private readonly Sys4PreparedTargetRaster raster;
    private readonly Sys4NativeDeviceSceneState scene;
    private readonly Sys4PreparedRecordRasterHost source;
    private readonly Func<int> begin,end,width,height;
    internal Sys4PreparedWindowPublication(Sys4PreparedNativeRenderTargets targets,Sys4PreparedTargetRaster raster,Sys4NativeDeviceSceneState scene,Sys4PreparedRecordRasterHost source,Func<int> width470,Func<int> height474)
    {
        if(!targets.IsOwnedBy(source.NativeSources,source,raster))throw new ArgumentException("Window publication requires same source/target/raster owner.");
        this.targets=targets;this.raster=raster;this.scene=scene;this.source=source;begin=raster.BeginScene;end=raster.EndScene;width=width470;height=height474;
    }
    internal void Publish()
    {
        targets.SelectCurrent(-1);targets.ClearSelected();
        if(!scene.Begin(begin))return;
        source.DrawWindowSource38(width(),height());scene.End(end);
    }
}
}
