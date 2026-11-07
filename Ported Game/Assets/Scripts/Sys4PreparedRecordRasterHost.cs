#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
// Captured numeric manager/window facts and borrowed prepared matrices.
// Producers and all matrix storage must belong to the same reached draw pass.
internal readonly struct Sys4NativeSpriteDrawFacts
{
    internal readonly int Outer,Selected,OuterMatrixEnabled,DrawFlags;
    internal readonly bool PerspectiveTranslation,Expand;
    internal readonly Sys4NativeWindowGeometry Window;
    internal readonly uint[] WindowMatrix,OuterScale,OuterRotation,OuterTranslation;
    internal Sys4NativeSpriteDrawFacts(int outer,int selected,int outerMatrixEnabled,int drawFlags,bool perspective,bool expand,
        Sys4NativeWindowGeometry window,uint[] windowMatrix,uint[] outerScale,uint[] outerRotation,uint[] outerTranslation)
    {Outer=outer;Selected=selected;OuterMatrixEnabled=outerMatrixEnabled;DrawFlags=drawFlags;PerspectiveTranslation=perspective;Expand=expand;
     Window=window;WindowMatrix=windowMatrix;OuterScale=outerScale;OuterRotation=outerRotation;OuterTranslation=outerTranslation;}
}
internal sealed class Sys4PreparedRecordRasterHost:ISys4PreparedNativeRecordDrawHost
{
    internal sealed class PreparedSourcePayload
    {
        internal readonly Sys4PreparedRecordRasterHost Owner;internal readonly ulong Key;
        internal readonly Sys4PreparedTargetRaster.SourceToken Token;internal readonly Sys4PreparedDividedSource Divided;
        internal PreparedSourcePayload(Sys4PreparedRecordRasterHost owner,ulong key,Sys4PreparedTargetRaster.SourceToken token,Sys4PreparedDividedSource divided)
        {Owner=owner;Key=key;Token=token;Divided=divided;}
    }
    internal int PreparedPayloadCount {get;private set;}
    internal Func<int,bool>? BlackenRecord693;
    internal int BlackenedRecords693 {get;private set;}
    private readonly Dictionary<(int,int),PreparedSourcePayload> blackPayloads693=new();
    internal void PrepareBlackPayload693(int width,int height,PreparedSourcePayload payload)
    {
        RequirePayload(payload);if(drawing||manager.ManagerPassActive||payload.Token.Width!=width||payload.Token.Height!=height)throw new InvalidOperationException("Collection black payload requires inactive matching geometry.");blackPayloads693.Add((width,height),payload);
    }
    internal void RequireInactivePreparation(Sys4PreparedTargetRaster candidate){if(drawing||manager.ManagerPassActive||!sprite.IsOwnedByRaster(candidate))throw new InvalidOperationException("Physical source preparation requires same inactive raster owner.");}
    internal bool IsOwnedBySources(Sys4NativeSurfaceGeometryRegistry owner)=>ReferenceEquals(registry.Surfaces,owner);
    internal Sys4NativeSurfaceGeometryRegistry NativeSources=>registry.Surfaces;
    internal bool IsPayloadBound(int id,PreparedSourcePayload payload,Sys4NativeSurfaceGeometry geometry)=>
        sources.TryGetValue(id,out var source)&&ReferenceEquals(source.Geometry,geometry)&&source.Key==payload.Key&&ReferenceEquals(source.Token,payload.Token)&&ReferenceEquals(source.Divided,payload.Divided);
    internal PreparedSourcePayload PrepareSourcePayload(ulong key,Sys4PreparedTargetRaster.SourceToken token,int division)
    {
        if(drawing||manager.ManagerPassActive)throw new InvalidOperationException("Physical payload preparation requires inactive manager.");
        var payload=new PreparedSourcePayload(this,key,token,sprite.PrepareDividedSource(key,token,division));PreparedPayloadCount++;return payload;
    }
    internal void RequirePayload(PreparedSourcePayload payload)
    {
        if(payload==null||!ReferenceEquals(payload.Owner,this))throw new InvalidOperationException("Prepared payload belongs to another physical source owner.");
        sprite.RequireSource(payload.Key,payload.Token);
    }
    internal (ulong Key,Sys4PreparedTargetRaster.SourceToken Token) RequireCurrentSourceForRead(int id,Sys4NativeSurfaceGeometry geometry)
    {
        if(drawing||manager.ManagerPassActive||!registry.Surfaces.IsCurrent(id,geometry)||!sources.TryGetValue(id,out var source)||!ReferenceEquals(source.Geometry,geometry)||source.Token.Width!=geometry.Width||source.Token.Height!=geometry.Height)
            throw new InvalidOperationException("Source read requires current same-table inactive physical epoch.");
        sprite.RequireSource(source.Key,source.Token);return(source.Key,source.Token);
    }
    internal void BindSourcePayload(int id,PreparedSourcePayload payload,Sys4NativeSurfaceGeometry geometry)
    {
        if(drawing||manager.ManagerPassActive||!registry.Surfaces.IsCurrent(id,geometry))throw new InvalidOperationException("Source bind requires current same-table inactive geometry.");
        RequirePayload(payload);sources[id]=new Source(payload.Key,payload.Token,geometry.Bounds,payload.Divided){Geometry=geometry};
    }
    internal bool RetireSourceBinding(int id,Sys4NativeSurfaceGeometry geometry)
    {
        if(drawing||manager.ManagerPassActive)throw new InvalidOperationException("Source retirement cannot cross active draw.");
        if(!sources.TryGetValue(id,out var source))return false;
        if(!ReferenceEquals(source.Geometry,geometry))throw new InvalidOperationException("Retirement differs from active physical source epoch.");
        return sources.Remove(id);
    }
    private sealed class Source
    {
        internal readonly ulong Key;internal readonly Sys4PreparedTargetRaster.SourceToken Token;
        internal readonly Sys4NativeSourceRectangle Bounds;internal readonly Sys4PreparedDividedSource Divided;
        internal Sys4NativeSurfaceGeometry? Geometry;
        internal Source(ulong key,Sys4PreparedTargetRaster.SourceToken token,Sys4NativeSourceRectangle bounds,Sys4PreparedDividedSource divided)
        {Key=key;Token=token;Bounds=bounds;Divided=divided;}
    }
    internal void PrepareSource(int sourceId,ulong key,Sys4PreparedTargetRaster.SourceToken token,int division,Sys4NativeSurfaceGeometry geometry)
    {
        if(geometry==null||!registry.Surfaces.IsCurrent(sourceId,geometry))throw new ArgumentException("Copied source requires current same-table geometry.");
        PrepareSource(sourceId,key,token,division,geometry.Bounds);sources[sourceId].Geometry=geometry;
    }
    //Opt-in numeric development observation; null in normal profiles. No pixels/text.
    internal Action<int,int,uint,float,float,int>? DiagnosticDraw685;
    //691 opt-in Appendix presentation quarantine, after native record matrix
    //advancement but before physical source lookup/submission. Null normally.
    internal Func<bool>? SuppressPhysicalRecords691;
    internal int SuppressedPhysicalRecords691{get;private set;}
    private readonly Sys4NativeRecordRegistry registry;
    private readonly Sys4NativeGraphicsWaitState manager;
    private readonly Sys4NativeRecordMatrices record;
    private readonly Sys4PreparedConfiguredViewHost view;
    private readonly Sys4PreparedSpriteRasterHost sprite;
    private readonly Func<int,Sys4NativeSpriteDrawFacts> capture;
    private readonly Sys4PreparedRecordMatrixHost composition;
    private readonly Dictionary<int,Source> sources=new Dictionary<int,Source>();
    private readonly uint[] matrix=new uint[16],channel=new uint[16],scratch=new uint[16];
    private Sys4NativeSpriteDrawFacts facts;
    private bool drawing,managerCall;
    private bool queueCall,queueConfiguredView;
    internal Sys4PreparedRecordRasterHost(Sys4NativeRecordRegistry registry,Sys4NativeGraphicsWaitState manager,
        Sys4PreparedConfiguredViewHost view,Sys4PreparedSpriteRasterHost sprite,Func<int,Sys4NativeSpriteDrawFacts> capture)
    {
        if(registry==null||!registry.IsOwnedBy(manager)||view==null||!view.IsOwnedBy(view.State,manager))throw new ArgumentException("Copied physical draw requires matching record/view/manager owners.");
        this.registry=registry;this.manager=manager;record=registry.CopiedRecord;this.view=view;
        this.sprite=sprite??throw new ArgumentNullException(nameof(sprite));this.capture=capture??throw new ArgumentNullException(nameof(capture));
        var ambient=new Sys4PreparedAmbientWindowPivotHost(record,manager,()=>facts.Outer,()=>facts.Selected,()=>facts.Window);
        composition=new Sys4PreparedRecordMatrixHost(record,manager,AdjustAnchor,()=>facts.PerspectiveTranslation,ambient,()=>facts.PerspectiveTranslation);
    }
    public bool IsOwnedBy(Sys4NativeGraphicsWaitState owner,Sys4NativeRecordMatrices copied)
        =>ReferenceEquals(manager,owner)&&ReferenceEquals(record,copied);
    internal void PrepareSource(int id,ulong key,Sys4PreparedTargetRaster.SourceToken token,int division,Sys4NativeSourceRectangle bounds)
    {
        if(drawing||manager.ManagerPassActive)throw new InvalidOperationException("Source bindings must be prepared outside active manager work.");
        if((uint)id>=1000)throw new NotSupportedException("Unproved source table index.");
        sources[id]=new Source(key,token,bounds,sprite.PrepareDividedSource(key,token,division));
    }
    private static float F(uint word)=>BitConverter.Int32BitsToSingle(unchecked((int)word));
    private Sys4NativeAdjustedPivot AdjustAnchor()=>Sys4NativeWindowPivot.Adjust(F(record.Word(0x18)),F(record.Word(0x1c)),F(record.Word(0x20)),unchecked((int)record.Word(4)),facts.Outer,facts.Selected,facts.Window);
    private static void Identity(uint[] value){for(var n=0;n<16;n++)value[n]=n%5==0?0x3f800000u:0;}
    private static void RequireMatrix(uint[] value)
    {
        if(value==null||value.Length!=16)throw new ArgumentException("Required captured sixteen-word sprite matrix.");
        for(var n=0;n<16;n++){var bits=value[n]&0x7fffffff;if(bits>=0x7f800000||bits!=0&&bits<0x800000)throw new NotSupportedException("Captured sprite matrix outside prepared normal domain.");}
    }
    private void Append(uint[] value)=>Sys4NativeMatrixMath.MultiplySse(matrix,matrix,value,0,scratch);
    //89C20 always forwards draw flag0, independently of direct4864E0 callers.
    internal bool DrawForManager(int id)
    {
        if(managerCall)throw new InvalidOperationException("Native manager record callback cannot reenter.");
        managerCall=true;var at=System.Diagnostics.Stopwatch.GetTimestamp();try{return registry.DrawCopied(id,this);}finally{managerCall=false;Sys4RecordDrawTiming.Mark(0,at);}
    }
    //4864E0 receives queue's range-derived view flag independently of89C20.
    internal bool DrawForQueue(int id,bool configuredView)
    {
        if(managerCall||queueCall)throw new InvalidOperationException("Native queue record callback cannot reenter.");
        queueCall=true;queueConfiguredView=configuredView;var at=System.Diagnostics.Stopwatch.GetTimestamp();
        try{return registry.DrawCopied(id,this);}finally{queueCall=false;Sys4RecordDrawTiming.Mark(0,at);}
    }
    public bool Draw(int id)
    {
        if(drawing||!registry.CopiedDrawActive||!manager.ManagerPassActive)throw new InvalidOperationException("Copied physical draw requires active captured manager without reentry.");
        drawing=true;var t=System.Diagnostics.Stopwatch.GetTimestamp();
        try
        {
        facts=capture(id);RequireMatrix(facts.WindowMatrix);RequireMatrix(facts.OuterScale);RequireMatrix(facts.OuterRotation);RequireMatrix(facts.OuterTranslation);
        var sourceId=unchecked((int)record.Word(4));var special=sourceId>=20&&sourceId<30;
        var drawFlags=managerCall?0:queueCall?(queueConfiguredView?0:1):facts.DrawFlags;
        var inView=(drawFlags&1)==0&&id>=view.State.First428&&id<unchecked(view.State.First428+view.State.Count42C);
        if(inView&&facts.Outer==0&&facts.Window.Mode48C==2&&special)throw new NotSupportedException("Native special-source view decomposition remains required.");
        //4864E0 forwards record+0x30 unchanged as the 47DAC0 blend. 47DAC0 switch (0047DE90):1 -> SRCALPHA/ONE (add);
        //2 -> ONE/ZERO only when B548>=0 and surfaceTable[B548]+0x418 (kind)==1,otherwise no write (sprite Begin defaults);
        //3 -> REVSUBTRACT (unmodelled);any other value writes nothing. The window override (0047DF1E:B61C==0,B548<0,
        //window 48C==1) then forces ONE/ZERO for every blend value.
        var blend=unchecked((int)record.Word(0x30));
        if(blend==3)throw new NotSupportedException($"Reached native blend branch remains required (record{id} blend3 REVSUBTRACT).");
        var selectedKind1=false;
        if(blend==2&&facts.Selected>=0)
        {
            if(!registry.Surfaces.TryReadTextSource(facts.Selected,out var selectedGeometry)||selectedGeometry==null)
                throw new NotSupportedException("Native 47DAC0 blend2 with an empty selected surface slot (null +0x418 read) is not modelled.");
            selectedKind1=selectedGeometry.NativeKind418==1;
        }
        var switchBlend=blend==1?1:blend==2&&selectedKind1?2:0;
        var effectiveBlend=facts.Outer==0&&facts.Selected<0&&facts.Window.Mode48C==1?2:switchBlend;
            t=Sys4RecordDrawTiming.Mark(1,t); // capture, facts checks, blend
            if(!composition.Update(manager.ClockB56C))return false;
            var enabled=record.Word(0x68)!=0||(record.Word(0)&4)!=0;
            for(var n=0;n<16;n++)channel[n]=composition.MatrixWord(n);
            t=Sys4RecordDrawTiming.Mark(2,t); // composition update, channel
            if(inView)
            {
                for(var n=0;n<16;n++)scratch[n]=view.MatrixWord(n);
                ViewProduct();
                Array.Copy(matrix,channel,16);enabled=true;
            }
            t=Sys4RecordDrawTiming.Mark(9,t); // view multiply
            if(SuppressPhysicalRecords691?.Invoke()==true){SuppressedPhysicalRecords691++;return true;}
            //47DAC0 returns false before clipping if the source binding is absent.
            if(!sources.TryGetValue(sourceId,out var source))return false;
            if(source.Geometry!=null&&!registry.Surfaces.IsCurrent(sourceId,source.Geometry))throw new InvalidOperationException("Copied source geometry retired/replaced.");
            var blacken693=BlackenRecord693?.Invoke(id)==true;
            PreparedSourcePayload? black693=null;
            if(blacken693)
            {
                if(source.Geometry==null||!blackPayloads693.TryGetValue((source.Geometry.Width,source.Geometry.Height),out black693))throw new InvalidOperationException("Collection destination lacks metadata-backed opaque black payload.");
                effectiveBlend=2;BlackenedRecords693++;
            }
            var drawKey693=black693?.Key??source.Key;var drawToken693=black693?.Token??source.Token;var drawDivided693=black693?.Divided??source.Divided;var drawArgb693=blacken693?0xFFFFFFFFu:record.PreparedArgb;
            sprite.RequireSource(drawKey693,drawToken693);
            var window=facts.Window;var ox=window.Flag488!=0?0:window.Offset490;var oy=window.Flag488!=0?0:window.Offset494;
            var rectangle=new Sys4NativeSourceRectangle(unchecked((int)record.PreparedRectangleWord(0)),unchecked((int)record.PreparedRectangleWord(1)),unchecked((int)record.PreparedRectangleWord(2)),unchecked((int)record.PreparedRectangleWord(3)));
            var clipped=Sys4NativeSpriteClip.Clip(rectangle,source.Geometry?.Bounds??source.Bounds,F(record.Word(0x24)),F(record.Word(0x28)),F(record.Word(0x2c)),facts.Expand,ox,oy);
            t=Sys4RecordDrawTiming.Mark(3,t); // source lookup, clip
            if(!clipped.Drawable)return true;
            BuildDrawMatrix(enabled,special,window);
            var position=Sys4NativeSpritePosition.AdjustNoCenter(unchecked((uint)BitConverter.SingleToInt32Bits(clipped.X)),unchecked((uint)BitConverter.SingleToInt32Bits(clipped.Y)),record.Word(0x2c),sourceId,facts.Outer,facts.Selected,window);
            t=Sys4RecordDrawTiming.Mark(4,t); // matrix appends, position
            DiagnosticDraw685?.Invoke(id,sourceId,drawArgb693,F(position.X),F(position.Y),facts.Selected);
            sprite.SetTransform(matrix);sprite.Begin16(effectiveBlend);
            drawDivided693.Draw(clipped.Rectangle,F(position.X),F(position.Y),F(position.Z),drawArgb693,sprite);
            sprite.End();Sys4RecordDrawTiming.Mark(5,t);return true; // sprite transform, begin, draw, end (native submit)
        }
        finally{drawing=false;}
    }
    private readonly uint[] newScratch=new uint[16],multiplyScratch=new uint[16];
    // 669T: the in-view product channel*view is a pure function of the 32 input words (MultiplySse is pure), so a bit-identical pair reuses the stored
    // product (Sys4ExactWordMemo; Verify recomputes and compares). Separate product output avoids aliasing the multiplication scratch.
    internal static readonly Sys4ExactWordMemo ViewProductMemo=new Sys4ExactWordMemo("view-product",32768);
    private readonly uint[] viewProductKey=new uint[32];
    private void ViewProduct()
    {
        Array.Copy(channel,0,viewProductKey,0,16);Array.Copy(scratch,0,viewProductKey,16,16);
        var hash=Sys4ExactWordMemo.Hash(viewProductKey,32);
        var hit=ViewProductMemo.Find(viewProductKey,32,hash);
        if(hit!=null&&!Sys4ExactWordMemo.Verify){Array.Copy(hit,matrix,16);return;}
        Sys4NativeMatrixMath.MultiplySse(matrix,channel,scratch,0,newScratch);
        if(hit!=null)ViewProductMemo.RequireSame(hit,matrix,0,16);
        else ViewProductMemo.Store(viewProductKey,32,hash,matrix,0,16);
    }
    // 669P: the draw matrix is a pure function of which factors are appended and their words (MultiplySse and DivideInteger24 are pure), so a
    // bit-identical factor sequence reuses the stored product (Sys4ExactWordMemo; Verify recomputes and compares).
    internal static readonly Sys4ExactWordMemo DrawMatrixMemo=new Sys4ExactWordMemo("draw-matrix",32768);
    private readonly uint[] drawMatrixKey=new uint[3+48+16+16];
    private void BuildDrawMatrix(bool enabled,bool special,Sys4NativeWindowGeometry window)
    {
        var outer=facts.OuterMatrixEnabled!=0;var appendWindow=facts.Outer==0&&facts.Selected<0&&!special;var specialSelected=facts.Outer==0&&facts.Selected>=0&&special;
        var length=0;
        drawMatrixKey[length++]=(outer?1u:0)|(enabled?2u:0)|(appendWindow?4u:0)|(specialSelected?8u:0);
        if(outer){Array.Copy(facts.OuterScale,0,drawMatrixKey,length,16);Array.Copy(facts.OuterRotation,0,drawMatrixKey,length+16,16);Array.Copy(facts.OuterTranslation,0,drawMatrixKey,length+32,16);length+=48;}
        if(enabled){Array.Copy(channel,0,drawMatrixKey,length,16);length+=16;}
        if(appendWindow){Array.Copy(facts.WindowMatrix,0,drawMatrixKey,length,16);length+=16;}
        if(specialSelected){drawMatrixKey[length++]=unchecked((uint)(window.Flag488!=0?1:window.Factor4E0));drawMatrixKey[length++]=unchecked((uint)(window.Flag488!=0?1:window.Factor4E4));}
        var hash=Sys4ExactWordMemo.Hash(drawMatrixKey,length);
        var hit=DrawMatrixMemo.Find(drawMatrixKey,length,hash);
        if(hit!=null&&!Sys4ExactWordMemo.Verify){Array.Copy(hit,matrix,16);return;}
        Identity(matrix);
        if(outer){Append(facts.OuterScale);Append(facts.OuterRotation);Append(facts.OuterTranslation);}
        if(enabled)Append(channel);
        if(appendWindow)Append(facts.WindowMatrix);
        if(specialSelected)
        {
            Identity(scratch);scratch[0]=unchecked((uint)BitConverter.SingleToInt32Bits(Sys4NativeWindowPivot.DivideInteger24(1,window.Flag488!=0?1:window.Factor4E0)));
            scratch[5]=unchecked((uint)BitConverter.SingleToInt32Bits(Sys4NativeWindowPivot.DivideInteger24(1,window.Flag488!=0?1:window.Factor4E4)));
            Sys4NativeMatrixMath.MultiplySse(newScratch,matrix,scratch,0,multiplyScratch);Array.Copy(newScratch,matrix,16);
        }
        if(hit!=null)DrawMatrixMemo.RequireSame(hit,matrix,0,16);
        else DrawMatrixMemo.Store(drawMatrixKey,length,hash,matrix,0,16);
    }
    //0043A780/0043B180/0043A3D0 case4 ->47DAC0 outside manager/record work:
    //zero center, region-origin position, blend0. B58C was cleared by the last
    //record draw. Only the captured outer-composite backbuffer domain without
    //window offsets or outer matrix is modelled; others fail closed.
    internal (int Width,int Height) ReadDirectSourceSize(int id)
    {
        if(drawing||manager.ManagerPassActive)throw new InvalidOperationException("Direct source size requires inactive manager.");
        if((uint)id>=1000u||!sources.TryGetValue(id,out var source)||source.Geometry==null||!registry.Surfaces.IsCurrent(id,source.Geometry))
            throw new NotSupportedException("Native0047BA80 for an unbound or out-of-table source is not modelled.");
        return(source.Geometry.Width,source.Geometry.Height);
    }
    internal bool DrawDirectOutsideManager(int id,Sys4NativeSourceRectangle rectangle,float x,float y,uint argb)
    {
        if(drawing||registry.CopiedDrawActive||manager.ManagerPassActive)throw new InvalidOperationException("Direct transition draw requires inactive manager outside copied record.");
        if(!sources.TryGetValue(id,out var source)||source.Geometry==null||!registry.Surfaces.IsCurrent(id,source.Geometry))
            throw new NotSupportedException("Direct transition draw of an unbound/retired source is not modelled.");
        drawing=true;
        try
        {
            facts=capture(id);
            if(facts.Outer==0||facts.Selected!=-1||facts.OuterMatrixEnabled!=0||facts.Window.Flag488==0||facts.PerspectiveTranslation)
                throw new NotSupportedException("Direct transition draw requires captured outer-composite backbuffer facts without window offsets/outer matrix.");
            sprite.RequireSource(source.Key,source.Token);
            var clipped=Sys4NativeSpriteClip.Clip(rectangle,source.Geometry.Bounds,x,y,0,facts.Expand,0,0);
            if(!clipped.Drawable)return true;
            Identity(matrix);
            var position=Sys4NativeSpritePosition.AdjustNoCenter(unchecked((uint)BitConverter.SingleToInt32Bits(clipped.X)),unchecked((uint)BitConverter.SingleToInt32Bits(clipped.Y)),0,id,facts.Outer,facts.Selected,facts.Window);
            sprite.SetTransform(matrix);sprite.Begin16(0);
            source.Divided.Draw(clipped.Rectangle,F(position.X),F(position.Y),F(position.Z),argb,sprite);sprite.End();return true;
        }
        finally{drawing=false;}
    }
    //483390 ->481FD0 ->47DAC0 with source38, rectangle(0,0,470,474),
    //null center, zero position, blend0, whiteFFFFFFFF. Record4864E0 clears
    //B58C before returning, so direct publication inherits no record/view matrix.
    internal bool DrawWindowSource38(int width470,int height474)
    {
        if(drawing||registry.CopiedDrawActive||!manager.ManagerPassActive)throw new InvalidOperationException("Window direct draw requires active same manager outside copied record.");
        if(width470<=0||height474<=0)throw new ArgumentOutOfRangeException(nameof(width470));
        if(!sources.TryGetValue(Sys4NativeTargetBootstrap.WindowTarget,out var source))return false;
        if(source.Geometry==null||!registry.Surfaces.IsCurrent(Sys4NativeTargetBootstrap.WindowTarget,source.Geometry))throw new InvalidOperationException("Window source38 epoch is not current.");
        drawing=true;
        try
        {
            facts=capture(Sys4NativeTargetBootstrap.WindowTarget);
            if(facts.Selected!=-1||facts.Window.Mode48C!=1||facts.PerspectiveTranslation)throw new NotSupportedException("Window publication requires captured backbuffer/mode1 nonperspective draw facts.");
            RequireMatrix(facts.WindowMatrix);RequireMatrix(facts.OuterScale);RequireMatrix(facts.OuterRotation);RequireMatrix(facts.OuterTranslation);
            sprite.RequireSource(source.Key,source.Token);
            var window=facts.Window;var ox=window.Flag488!=0?0:window.Offset490;var oy=window.Flag488!=0?0:window.Offset494;
            var clipped=Sys4NativeSpriteClip.Clip(new Sys4NativeSourceRectangle(0,0,width470,height474),source.Geometry.Bounds,0,0,0,facts.Expand,ox,oy);
            if(!clipped.Drawable)return true;
            Identity(matrix);if(facts.OuterMatrixEnabled!=0){Append(facts.OuterScale);Append(facts.OuterRotation);Append(facts.OuterTranslation);}
            if(facts.Outer==0)Append(facts.WindowMatrix);
            var position=Sys4NativeSpritePosition.AdjustNoCenter(unchecked((uint)BitConverter.SingleToInt32Bits(clipped.X)),unchecked((uint)BitConverter.SingleToInt32Bits(clipped.Y)),0,Sys4NativeTargetBootstrap.WindowTarget,facts.Outer,facts.Selected,window);
            sprite.SetTransform(matrix);sprite.Begin16(facts.Outer==0?2:0);
            source.Divided.Draw(clipped.Rectangle,F(position.X),F(position.Y),F(position.Z),uint.MaxValue,sprite);sprite.End();return true;
        }
        finally{drawing=false;}
    }
}

// Diagnostic only (537): wall time per stage of the copied record draw, read by the Unity canonical session driver around slow frames.
// Stage 0 is the whole registry dispatch per record (DrawForManager/DrawForQueue); stages 1..5 split Draw.
internal static class Sys4RecordDrawTiming
{
    // 540: transform/fill/flush split the sprite stage (sprite coordinate transform, quad fill, batched native submit); measurement only.
    // 669T: view = the in-view channel*view product, split out of composition; finite = anchor + PrepareFiniteMatrices; cachehit = key/lookup on a hit.
    internal static readonly string[] Names={"dispatch","facts","composition","clip","matrix","sprite","transform","fill","flush","view","finite","cachehit"};
    internal static readonly long[] Ticks=new long[12],Calls=new long[12];
    internal static void Add(int stage,long since){Ticks[stage]+=System.Diagnostics.Stopwatch.GetTimestamp()-since;Calls[stage]++;}
    internal static long Mark(int stage,long since){var now=System.Diagnostics.Stopwatch.GetTimestamp();Ticks[stage]+=now-since;Calls[stage]++;return now;}
}

}
