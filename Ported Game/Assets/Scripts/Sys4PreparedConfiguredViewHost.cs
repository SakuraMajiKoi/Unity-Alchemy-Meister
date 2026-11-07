#nullable enable
using System;

namespace Kamidori.Scripting
{
internal readonly struct Sys4NativeAdjustedPivot
{
    internal readonly float X,Y,Z;
    internal Sys4NativeAdjustedPivot(float x,float y,float z){X=x;Y=y;Z=z;}
}
// Explicit prepared SSE policy; physical window/pivot producer is REQUIRED.
// Retained B5D0 supplied by owning graphics graph, never invented/reset at attach.
internal sealed class Sys4PreparedConfiguredViewHost
{
    private readonly Sys4NativeConfiguredViewState view;
    private readonly Sys4NativeGraphicsWaitState manager;
    private readonly Func<Sys4NativeAdjustedPivot> adjustPivot;
    private readonly uint[] matrix,translation=new uint[16],scratch=new uint[16],channel=new uint[16];
    private bool matrixReady;
    internal Sys4NativeConfiguredViewState State=>view;
    internal bool MatrixReady=>matrixReady;
    // Saved embedded coefficients are not the retained physical B5D0 matrix.
    // Keep it unknown until an actual owner pass computes it; disabled ranges
    // still refuse instead of silently receiving startup's identity matrix.
    internal static Sys4PreparedConfiguredViewHost CreatePendingRestore783(Sys4NativeConfiguredViewState view,
        Sys4NativeGraphicsWaitState manager,Func<Sys4NativeAdjustedPivot> adjust)
    {
        var host=new Sys4PreparedConfiguredViewHost(view,manager,new uint[16],adjust);
        host.matrixReady=false;return host;
    }
    // A recovered active static prefix can initialize B5D0 through its FIRST
    //real owner pass before any record/queue draw. No retained matrix is seeded
    //or exposed at attachment. Disabled/timed prefixes still require recovery.
    internal static Sys4PreparedConfiguredViewHost CreateForFirstPass(Sys4NativeConfiguredViewState view,
        Sys4NativeGraphicsWaitState manager,Sys4PreparedWindowPivotHost window)
    {
        if(window==null||!window.IsOwnedBy(view,manager)||!view.IsOwnedBy(manager))
            throw new ArgumentException("First view pass requires matching window/view/manager owners.");
        if(view.Count42C==0||(view.RecordWord(0)&2)!=0)
            throw new NotSupportedException("First view pass requires recovered active static prefix; disabled/timed B5D0 needs retained recovery.");
        var host=new Sys4PreparedConfiguredViewHost(view,manager,new uint[16],window.AdjustConfiguredView);
        host.matrixReady=false;return host;
    }
    internal static Sys4PreparedConfiguredViewHost CreateWindowAdjusted(Sys4NativeConfiguredViewState view,
        Sys4NativeGraphicsWaitState manager,uint[] retainedB5D0,Sys4PreparedWindowPivotHost window)
    {
        if(window==null||!window.IsOwnedBy(view,manager))throw new ArgumentException("Prepared view requires matching window-pivot owner.");
        return new Sys4PreparedConfiguredViewHost(view,manager,retainedB5D0,window.AdjustConfiguredView);
    }
    internal Sys4PreparedConfiguredViewHost(Sys4NativeConfiguredViewState view,Sys4NativeGraphicsWaitState manager,
        uint[] retainedB5D0,Func<Sys4NativeAdjustedPivot> adjustPivot)
    {
        if(!view.IsOwnedBy(manager)||retainedB5D0.Length!=16)
            throw new ArgumentException("Configured view requires matching manager and retained sixteen-word B5D0.");
        this.view=view;this.manager=manager;this.adjustPivot=adjustPivot??throw new ArgumentNullException(nameof(adjustPivot));
        matrix=(uint[])retainedB5D0.Clone();matrixReady=true;
    }
    internal uint MatrixWord(int index)
    {
        if(!matrixReady)throw new InvalidOperationException("Configured B5D0 has not completed its first owner pass.");
        return matrix[index];
    }
    internal bool IsOwnedBy(Sys4NativeConfiguredViewState state,Sys4NativeGraphicsWaitState owner)
        =>ReferenceEquals(view,state)&&ReferenceEquals(manager,owner);
    private static uint Raw(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
    private static void Identity(uint[] words)
    {for(var n=0;n<16;n++)words[n]=n%5==0?0x3f800000u:0u;}
    private void Translation(float x,float y,float z)
    {Identity(translation);translation[12]=Raw(x);translation[13]=Raw(y);translation[14]=Raw(z);}
    internal bool Update(uint capturedClock)
    {
        if(!manager.ManagerPassActive||manager.ClockB56C!=capturedClock)
            throw new InvalidOperationException("Prepared configured view requires active captured owner.");
        if(view.Count42C==0)
        {
            if(!matrixReady)throw new InvalidOperationException("Disabled configured range cannot initialize missing retained B5D0.");
            return false;
        }
        //0047D450 resets B5D0 before79170 computes adjusted pivot/window offsets.
        Identity(matrix);var pivot=adjustPivot();
        Translation(-pivot.X,-pivot.Y,-pivot.Z);
        Sys4NativeMatrixMath.MultiplySse(matrix,matrix,translation,0,scratch);
        view.PrepareFiniteMatrices(capturedClock);
        for(var block=0;block<3;block++)
        {
            for(var n=0;n<16;n++)channel[n]=view.PreparedWord(block,n);
            Sys4NativeMatrixMath.MultiplySse(matrix,matrix,channel,0,scratch);
        }
        Translation(pivot.X,pivot.Y,pivot.Z);
        Sys4NativeMatrixMath.MultiplySse(matrix,matrix,translation,0,scratch);
        matrixReady=true;
        return true;
    }
}
}
