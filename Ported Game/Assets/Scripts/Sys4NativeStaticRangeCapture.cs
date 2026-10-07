#nullable enable
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Kamidori.Scripting
{
// Immutable inputs to the reached static part of00489DF0/004864E0.
// This is not a device manager or a rasterizer. The caller still owns native
// queued/view work, record updates, suppression clearing and EndScene.
internal sealed class Sys4NativeStaticRangeCapture
{
    internal sealed class Draw
    {
        internal int ObjectId { get; }
        internal int TextureId { get; }
        internal int X { get; }
        internal int Y { get; }
        internal int Width { get; }
        internal int Height { get; }
        internal uint Argb { get; }
        internal int BlendMode { get; }
        internal float Left { get; }
        internal float Top { get; }
        internal Sys4EntityAffine2D Matrix { get; }
        internal IReadOnlyList<Sys4NativeDividedTextureGeometry.Fragment> DividedFragments { get; }

        internal Draw(Sys4LayerRecord layer, Sys4SceneEntityState entities,
            Sys4TextureRecord source, int divisionSize)
        {
            ObjectId=layer.LayerId;TextureId=layer.TextureId;
            X=layer.X;Y=layer.Y;Width=layer.Width;Height=layer.Height;
            Argb=layer.PresentationArgb;BlendMode=layer.NativeField30;
            //00431EB0 reads the live global edge during this draw. Freeze that
            // observation before248, source reload or temporary retirement.
            // These remain requested child dimensions, never GPU UV divisors.
            DividedFragments=source.LoadMode==1
                ? Sys4NativeDividedTextureGeometry.Split(source.Width,source.Height,
                    divisionSize,X,Y,Width,Height)
                : Array.Empty<Sys4NativeDividedTextureGeometry.Fragment>();
            entities.TryGetEffectiveAffine2D(layer.LayerId,out var matrix);
            Matrix=matrix;
            entities.TryGet(layer.LayerId,out var vectors);
            var anchorX=F(vectors.Primary.X);var anchorY=F(vectors.Primary.Y);
            entities.TryGetEffectiveTranslation(layer.LayerId,out var translation);
            //00479170: T(-anchor)*scale*rotation*translation*T(anchor).
            var localX=layer.OffsetX-anchorX;var localY=layer.OffsetY-anchorY;
            Left=localX*matrix.M11+localY*matrix.M21+F(translation.X)+anchorX;
            Top=localX*matrix.M12+localY*matrix.M22+F(translation.Y)+anchorY;
            if(!float.IsFinite(Left)||!float.IsFinite(Top)||
                !float.IsFinite(matrix.M11)||!float.IsFinite(matrix.M12)||
                !float.IsFinite(matrix.M21)||!float.IsFinite(matrix.M22))
                throw new InvalidOperationException("Native range nonfinite matrix remains unrecovered.");
        }
    }

    private static float F(int bits)=>BitConverter.Int32BitsToSingle(bits);
    internal int TargetId { get; }
    internal int Width { get; }
    internal int Height { get; }
    internal int TargetKind { get; }
    internal Sys4TextureRecord Target { get; }
    internal int DivisionSize { get; }
    internal uint Clock { get; }
    //222 has no implicit clear or initial pixel value. Explicit20E and retained
    // target contents belong to the host, not this immutable draw capture.
    internal IReadOnlyList<Draw> Draws { get; }
    internal IReadOnlyList<Sys4TextureRecord> Sources { get; }

    private Sys4NativeStaticRangeCapture(Sys4TextureRecord target,uint clock,int divisionSize,
        Draw[] draws,Sys4TextureRecord[] sources)
    {
        TargetId=target.Id;Width=target.Width;Height=target.Height;
        TargetKind=target.Kind;Clock=clock;
        Target=target;DivisionSize=divisionSize;
        Draws=new ReadOnlyCollection<Draw>(draws);
        Sources=new ReadOnlyCollection<Sys4TextureRecord>(sources);
    }

    internal static Sys4NativeStaticRangeCapture? Capture(Sys4RenderState render,
        Sys4SceneEntityState entities,Sys4NativeGraphicsWaitState manager,
        uint capturedClock,int first,int count)
    {
        if(!manager.ManagerPassActive||manager.ClockB56C!=capturedClock)return null;
        if(render.CurrentRenderTargetId is not int targetId||
            !render.TryGetTexture(targetId,out var target))
            throw new InvalidOperationException("Native static range requires a selected retained target.");
        var end=unchecked(first+count);
        var divisionSize=render.TiledSurfaceEdgeLength;
        var layers=render.Layers.Where(layer=>first<=layer.LayerId&&layer.LayerId<end&&
            (layer.NativeFlags&0x10001u)==1).OrderBy(layer=>layer.LayerId).ToArray();
        var draws=new List<Draw>(layers.Length);var sources=new Dictionary<int,Sys4TextureRecord>();
        foreach(var layer in layers)
        {
            if((layer.NativeFlags&6)!=0||layer.NativeColorAnimationActive||layer.NativeAtlasAnimationActive)
                throw new InvalidOperationException("Native range finite/ambient record manager remains unrecovered.");
            if(entities.TryGetWrittenSecondaryVector(layer.LayerId,out _))
                throw new InvalidOperationException("Native range secondary draw position remains unrecovered.");
            if(entities.TryGetPresentation1FE(layer.LayerId,out var rotation)&&
                rotation.RadiansAtEC!=0&&
                (F(rotation.AxisAt1EC.X)!=0||F(rotation.AxisAt1EC.Y)!=0||F(rotation.AxisAt1EC.Z)!=1))
                throw new InvalidOperationException("Native range non-Z rotation remains unrecovered.");
            if(!render.TryGetTexture(layer.TextureId,out var source)||source.MoviePixels!=null||
                source.Id==targetId||source.SourceId==null)
                throw new InvalidOperationException("Native range source surface ownership remains unrecovered.");
            sources[source.Id]=source;
            draws.Add(new Draw(layer,entities,source,divisionSize));
        }
        return new Sys4NativeStaticRangeCapture(target,capturedClock,divisionSize,
            draws.ToArray(),sources.Values.ToArray());
    }
}
}
