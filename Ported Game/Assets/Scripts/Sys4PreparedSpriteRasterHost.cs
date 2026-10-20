#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
// Explicit prepared connection; original source/window/device policy remains unjoined.
internal sealed class Sys4PreparedSpriteRasterHost:ISys4PreparedSpriteBatchSink,ISys4PreparedDividedSourceSink
{
    private sealed class Binding
    {
        internal readonly Sys4PreparedSpriteRasterHost Owner;
        internal readonly ulong Source;
        internal readonly Sys4PreparedTargetRaster.SourceToken Token;
        internal readonly int Tile;
        internal readonly Sys4PreparedDividedSource.Child Child;
        internal Binding(Sys4PreparedSpriteRasterHost owner,ulong source,Sys4PreparedTargetRaster.SourceToken token,int tile,int width,int height)
        {Owner=owner;Source=source;Token=token;Tile=tile;Child=new Sys4PreparedDividedSource.Child(this,width,height);}
    }
    private readonly Sys4PreparedTargetRaster raster;
    private readonly ulong target;
    private readonly Sys4PreparedTargetRaster.TargetToken targetToken;
    private readonly uint[] projection,quad=new uint[24];
    private readonly Sys4NativeSpriteBatchState batch;
    private int blend;
    private sealed class Destination
    {
        internal readonly ulong Key;internal readonly Sys4PreparedTargetRaster.TargetToken Token;internal readonly uint[] Projection;
        internal Destination(ulong key,Sys4PreparedTargetRaster.TargetToken token,uint[] projection){Key=key;Token=token;Projection=projection;}
    }
    private readonly bool useSelectedTarget;
    private readonly Dictionary<ulong,Destination> destinations=new();private Destination? activeDestination;
    internal void PrepareSelectedDestinationForSetup(ulong key,Sys4PreparedTargetRaster.TargetToken token)
    {
        if(!useSelectedTarget||batch.Active||destinations.ContainsKey(key))throw new InvalidOperationException("Dynamic sprite destination preparation requires fresh inactive selected-target owner.");
        var words=new uint[16];raster.CaptureSelectedProjectionForSetup(key,token,words);destinations.Add(key,new Destination(key,token,words));
    }
    private Destination ResolveSelectedDestination()
    {
        var selected=raster.RequireSelectedTarget();
        if(!destinations.TryGetValue(selected.Key,out var destination)||!ReferenceEquals(destination.Token,selected.Token))
            throw new InvalidOperationException("Selected sprite target/projection was not prepared or has changed.");
        return destination;
    }
    private void ValidateActiveDestination()
    {
        if(!useSelectedTarget)return;var current=ResolveSelectedDestination();
        if(!ReferenceEquals(current,activeDestination))throw new InvalidOperationException("Native sprite target cannot change inside active batch.");
    }

    internal Sys4PreparedSpriteRasterHost(Sys4PreparedTargetRaster raster,ulong target,Sys4PreparedTargetRaster.TargetToken targetToken,
        uint[] projection,int capacity,int threshold,uint[] initialMatrix,bool useSelectedTarget=false)
    {
        this.raster=raster??throw new ArgumentNullException(nameof(raster));this.target=target;this.useSelectedTarget=useSelectedTarget;
        this.targetToken=targetToken??throw new ArgumentNullException(nameof(targetToken));raster.RequireTarget(target,targetToken);
        if(projection==null||projection.Length!=16)throw new ArgumentException("Required prepared native16-word projection.");
        for(var n=0;n<16;n++)
        {
            var magnitude=projection[n]&0x7fffffff;
            if(magnitude>=0x7f800000||magnitude!=0&&magnitude<0x800000)throw new NotSupportedException("Native projection outside prepared normal arithmetic domain.");
        }
        this.projection=(uint[])projection.Clone();raster.PrepareSpriteVertices();
        batch=new Sys4NativeSpriteBatchState(capacity,threshold,initialMatrix,this);
    }
    internal bool IsOwnedByRaster(Sys4PreparedTargetRaster candidate)=>ReferenceEquals(candidate,raster);
    internal Sys4PreparedDividedSource PrepareDividedSource(ulong source,Sys4PreparedTargetRaster.SourceToken token,int division)
    {
        raster.RequireSource(source,token);
        var privateSingleTexture=(token.Mutable||token.RenderTargetAlias)&&token.Edge==0&&division==Math.Max(token.Width,token.Height);
        if(batch.Active||division<=0||division!=token.Edge&&!privateSingleTexture)throw new InvalidOperationException("Prepared source requires inactive owner and proved matching upload division.");
        var count=checked((1+(token.Width-1)/division)*(1+(token.Height-1)/division));
        var children=new Sys4PreparedDividedSource.Child[count];
        for(var n=0;n<count;n++)
        {
            var dimensions=raster.SourceChildDimensions(source,token,n);
            children[n]=new Binding(this,source,token,n,dimensions.Width,dimensions.Height).Child;
        }
        return new Sys4PreparedDividedSource(token.Width,token.Height,division,children);
    }
    internal void RequireSource(ulong source,Sys4PreparedTargetRaster.SourceToken token)=>raster.RequireSource(source,token);
    internal void SetTransform(uint[] matrix)=>batch.SetTransform(matrix);
    internal void Begin16(int selector)
    {
        //Prepared selector2 denotes proved47DAC0 window ONE/ZERO override;
        //not blanket acceptance of native operand blend2 on other targets.
        if(selector<0||selector>2)throw new NotSupportedException("Only recovered prepared sprite alpha/add/copy selectors.");
        if(useSelectedTarget){activeDestination=ResolveSelectedDestination();raster.RequireTarget(activeDestination.Key,activeDestination.Token);}
        else raster.RequireTarget(target,targetToken);
        raster.RequireOuterScene();batch.Begin16();blend=selector;
    }
    internal void End()=>batch.End();
    public void Draw(Sys4PreparedDividedSource.Child child,Sys4NativeSourceRectangle rectangle,float x,float y,float z,uint argb)
    {
        if(child==null||!(child.Texture is Binding binding)||!ReferenceEquals(binding.Owner,this)||!ReferenceEquals(binding.Child,child))throw new InvalidOperationException("Foreign or forged prepared sprite child.");
        raster.RequireSource(binding.Source,binding.Token);if(useSelectedTarget)ValidateActiveDestination();else raster.RequireTarget(target,targetToken);
        var timed=System.Diagnostics.Stopwatch.GetTimestamp();child.Geometry.FillQuadNoCenter(quad,0,rectangle,x,y,z,argb);batch.DrawPreparedQuad(binding,quad,0);Sys4RecordDrawTiming.Add(7,timed);
    }
    public void Submit(object texture,uint[] vertices,int wordOffset,int quadCount)
    {
        if(!(texture is Binding binding)||!ReferenceEquals(binding.Owner,this))throw new InvalidOperationException("Foreign prepared sprite texture binding.");
        raster.RequireOuterScene();
        if(useSelectedTarget)
        {
            ValidateActiveDestination();var destination=activeDestination!;
            raster.RenderSpriteVertices(destination.Key,destination.Token,binding.Source,binding.Token,binding.Tile,vertices,wordOffset,quadCount,destination.Projection,blend);
        }
        else raster.RenderSpriteVertices(target,targetToken,binding.Source,binding.Token,binding.Tile,vertices,wordOffset,quadCount,projection,blend);
    }
}
}
