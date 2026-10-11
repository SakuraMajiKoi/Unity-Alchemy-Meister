#nullable enable
using System;

namespace Kamidori.Scripting
{
// Prepared device owners for the native case1/3/4 transitions: the same scene
// nesting, outer matrix, present, record raster and source table (0047D980
// create, 0047F960 fill, 0047B6B0 release) used by the range pass and VM.
internal sealed class Sys4PreparedTargetTransitionHost : ISys4NativeTargetTransitionHost
{
    private readonly Sys4PreparedRangeRenderHost range;
    private readonly Sys4NativeDeviceSceneState device;
    private readonly Sys4PreparedRecordRasterHost raster;
    private readonly Action<string> report;
    public int Device9D738 {get;}
    public int OuterCompositeB61C=>range.OuterCompositeB61C;
    public int SelectedTargetB548=>range.SelectedTargetB548;
    internal Sys4PreparedTargetTransitionHost(Sys4NativeRangeRenderPass pass,Sys4PreparedRangeRenderHost range,
        Sys4NativeDeviceSceneState device,Sys4PreparedRecordRasterHost raster,int device9D738,Action<string> report)
    {
        if(pass==null||range==null||device==null||raster==null||!pass.SharesDeviceOwners(device,range)||
            pass.NativeRecordRegistry==null||!raster.IsOwnedBySources(pass.NativeRecordRegistry.Surfaces))
            throw new ArgumentException("Native transition requires the range pass device, host and raw source owners.");
        this.range=range;this.device=device;this.raster=raster;Device9D738=device9D738;
        this.report=report??throw new ArgumentNullException(nameof(report));
    }
    public (int Width,int Height) ReadSourceSize(int id)=>raster.ReadDirectSourceSize(id);
    //00481CC0 ignores 00476EF0's result; a failed physical begin is not modelled.
    public void BeginDevice(){if(!device.Begin(range.PhysicalBeginScene))throw new NotSupportedException("Native transition draw after failed BeginScene is not modelled.");}
    public void SaveAndResetOuterMatrix()=>range.SaveAndResetOuterMatrix();
    public void Draw(int id,Sys4NativeSourceRectangle rectangle,float x,float y,uint argb)=>raster.DrawDirectOutsideManager(id,rectangle,x,y,argb);
    public void RestoreOuterMatrix()=>range.RestoreOuterMatrix();
    public void EndDevice()=>device.End(range.PhysicalEndScene);
    public void Present()=>range.PresentBackbuffer();
    public void ReportSizeMismatch(int source,int sourceWidth,int sourceHeight,int destination,int destinationWidth,int destinationHeight)
        =>report($"transition size mismatch source{source}({sourceWidth}x{sourceHeight}) destination{destination}({destinationWidth}x{destinationHeight})");
    public bool CreateTarget(int id,int width,int height)=>raster.NativeSources.CreateForCommand(id,width,height,0);
    public bool FillTarget(int id,Sys4NativeSourceRectangle rectangle,uint rgb,int alpha)=>raster.NativeSources.FillForCommand(id,rectangle,rgb,alpha);
    public bool ReleaseTarget(int id)=>raster.NativeSources.ReleaseForCommand(id);
}
}
