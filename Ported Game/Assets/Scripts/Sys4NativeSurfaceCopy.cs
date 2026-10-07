#nullable enable
using System;
namespace Kamidori.Scripting
{
internal interface ISys4PreparedNativeSurfaceCopier
{
    bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry sources);
    bool Copy(int sourceSlot,Sys4NativeSurfaceGeometry source,Sys4NativeSourceRectangle sourceRectangle,
        int destinationSlot,Sys4NativeSurfaceGeometry destination,Sys4NativeSourceRectangle destinationRectangle);
}
//47E670 clips destination first, then source. Every adjustment is wrapping x86 integer arithmetic.
//Only source rectangle emptiness is tested before the native physical copy.
internal static class Sys4NativeSurfaceCopy
{
    internal static bool Clip(ref Sys4NativeSourceRectangle source,ref Sys4NativeSourceRectangle destination,
        Sys4NativeSourceRectangle sourceBounds,Sys4NativeSourceRectangle destinationBounds)
    {
        var sl=source.Left;var st=source.Top;var sr=source.Right;var sb=source.Bottom;
        var dl=destination.Left;var dt=destination.Top;var dr=destination.Right;var db=destination.Bottom;
        unchecked
        {
            if(dl<destinationBounds.Left){sl+=destinationBounds.Left-dl;dl=destinationBounds.Left;}
            if(dt<destinationBounds.Top){st+=destinationBounds.Top-dt;dt=destinationBounds.Top;}
            if(dr>destinationBounds.Right){sr+=destinationBounds.Right-dr;dr=destinationBounds.Right;}
            if(db>destinationBounds.Bottom){sb+=destinationBounds.Bottom-db;db=destinationBounds.Bottom;}
            if(sl<sourceBounds.Left){dl+=sourceBounds.Left-sl;sl=sourceBounds.Left;}
            if(st<sourceBounds.Top){dt+=sourceBounds.Top-st;st=sourceBounds.Top;}
            if(sr>sourceBounds.Right){dr+=sourceBounds.Right-sr;sr=sourceBounds.Right;}
            if(sb>sourceBounds.Bottom){db+=sourceBounds.Bottom-sb;sb=sourceBounds.Bottom;}
        }
        source=new Sys4NativeSourceRectangle(sl,st,sr,sb);
        destination=new Sys4NativeSourceRectangle(dl,dt,dr,db);
        return sr>sl&&sb>st;
    }
}
}
