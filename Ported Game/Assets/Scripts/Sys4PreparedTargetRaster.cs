#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Security.Cryptography;

namespace Kamidori.Scripting
{
// Owned prepared D3D9 byte raster. No asset resolution, clock, VM or original
// process. Sources must already have native upload/key/orientation semantics.
// Full graphics-manager/window/shader/session activation remains separate.
internal sealed class Sys4PreparedTargetRaster : IDisposable
{
    [StructLayout(LayoutKind.Sequential,Pack=8)]
    internal struct Draw
    {
        internal ulong Source;
        internal int Tile,X,Y,Width,Height;
        internal float Left,Top,M11,M12,M21,M22;
        internal uint Argb;
        internal int Blend;
    }
    private IntPtr context;
    private static readonly int GlyphPacketBytes=Marshal.SizeOf<Sys4NativeGlyphPacket>();
    internal readonly int CreationFlags;
    internal int SourcePreparationCount {get;private set;}
    private int explicitSceneDepth;
    private ulong selectedTargetKey;private TargetToken? selectedTargetToken;
    internal bool IsTargetSelected(ulong key,TargetToken token)=>selectedTargetKey==key&&ReferenceEquals(selectedTargetToken,token);
    private void TrackSelection(ulong key){selectedTargetKey=key;selectedTargetToken=PreparedTarget(key);}
    internal sealed class TargetToken
    {
        internal readonly bool Backbuffer;
        internal readonly uint BackbufferFormat;
        internal readonly int Width,Height;
        internal readonly SourceToken? AliasSource;
        internal TargetToken(int width,int height,SourceToken? alias=null,bool backbuffer=false,uint backbufferFormat=0){Width=width;Height=height;AliasSource=alias;Backbuffer=backbuffer;BackbufferFormat=backbufferFormat;}
    }
    internal sealed class SourceToken
    {
        internal readonly int Width,Height,Edge;
        internal int NativeRenderTargetKind {get;private set;}
        internal bool OpaqueRenderTarget {get;private set;}
        internal bool RenderTargetAlias=>NativeRenderTargetKind!=0;
        internal void AttachRenderTarget(int kind,bool opaque){NativeRenderTargetKind=kind;OpaqueRenderTarget=opaque;}
        internal void MarkTargetWritten(bool fullClear){ContentVersion=unchecked(ContentVersion+1);if(fullClear)PixelsDefined=true;}
        internal bool Mutable {get;private set;}internal bool WriteLocked {get;private set;}
        internal ulong ContentVersion {get;private set;}private bool writeDirty;
        internal bool PixelsDefined {get;private set;}=true;
        internal SourceToken(int width,int height,int edge){Width=width;Height=height;Edge=edge;}
        internal void MarkMutable()=>Mutable=true;
        internal void ResetCreatedContent(){PixelsDefined=false;ContentVersion=unchecked(ContentVersion+1);}
        internal void DefineFullContent()=>PixelsDefined=true;
        internal void RequireDefined(){if(!PixelsDefined)throw new NotSupportedException("Native created source bytes remain unspecified until authored full initialization.");}
        internal void BeginWrite(){WriteLocked=true;writeDirty=false;}
        internal void MarkWritten()=>writeDirty=true;
        internal void EndWrite(){WriteLocked=false;if(writeDirty)ContentVersion=unchecked(ContentVersion+1);writeDirty=false;}
    }
    private readonly Dictionary<ulong,SourceToken> sources=new Dictionary<ulong,SourceToken>();
    private readonly Dictionary<ulong,TargetToken> targets=new Dictionary<ulong,TargetToken>();
    internal sealed class EffectToken
    {
        internal readonly int Level;
        internal EffectToken(int level){Level=level;}
    }
    private readonly Dictionary<ulong,EffectToken> effects=new Dictionary<ulong,EffectToken>();
    private readonly int thread=Thread.CurrentThread.ManagedThreadId;
    internal Sys4PreparedTargetRaster()
        :this(null,0,0){}
    internal Sys4PreparedTargetRaster(Sys4NativeDeviceParameters parameters,int requestedDevice=0,int requestedVertex=0)
        :this((Sys4NativeDeviceParameters?)parameters,requestedDevice,requestedVertex){}
    private Sys4PreparedTargetRaster(Sys4NativeDeviceParameters? parameters,int requestedDevice,int requestedVertex)
    {
        if(!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)||RuntimeInformation.ProcessArchitecture!=Architecture.X64||
            sys4_target_raster_abi()!=2||Marshal.SizeOf<Draw>()!=64)
            throw new InvalidOperationException("Prepared target raster ABI/platform unavailable.");
        int created;
        if(parameters.HasValue){if(sys4_target_native_parameters_abi()!=1||Marshal.SizeOf<Sys4NativeDeviceParameters>()!=52)throw new InvalidOperationException("Native device parameter ABI mismatch.");var value=parameters.Value;created=sys4_target_create_native(in value,requestedDevice,requestedVertex,out context);}
        else created=sys4_target_create(out context);
        if(created<0)throw new InvalidOperationException($"Prepared target initialization stage{sys4_target_initialization_stage()} HRESULT0x{unchecked((uint)created):X8}.");
        nativeDepthPrepared=parameters.HasValue;
        CreationFlags=sys4_target_device_flags(context);
    }
    internal Sys4NativeDeviceParameters CaptureNativeParametersForSetup()
    {Ready();if(explicitSceneDepth!=0)throw new InvalidOperationException("Native device parameters require inactive preparation.");Check(sys4_target_native_parameters(context,out var result));return result;}
    internal Sys4NativeWindowSize CaptureAdapterDisplayForSetup(out uint format)
    {Ready();if(explicitSceneDepth!=0)throw new InvalidOperationException("Adapter display requires inactive preparation.");Check(sys4_target_adapter_display(context,out var width,out var height,out format));return new Sys4NativeWindowSize(checked((int)width),checked((int)height));}
    private void Ready()
    {if(context==IntPtr.Zero||thread!=Thread.CurrentThread.ManagedThreadId)throw new InvalidOperationException("Prepared target raster requires its live owning thread.");}
    private static void Check(int result)
    {if(result<0)throw new InvalidOperationException($"Prepared target raster HRESULT0x{unchecked((uint)result):X8}.");}
    internal bool HasPreparedSource(ulong key){Ready();return sources.ContainsKey(key);}
    internal TargetToken PrepareDeviceBackbufferForSetup(ulong key)
    {
        Ready();if(explicitSceneDepth!=0||targets.ContainsKey(key)||sources.ContainsKey(key))throw new InvalidOperationException("Backbuffer preparation requires fresh inactive physical key.");
        if(sys4_target_backbuffer_abi()!=1)throw new InvalidOperationException("Backbuffer extension ABI mismatch.");
        Check(sys4_target_prepare_backbuffer(context,key,out var width,out var height,out var format));
        var token=new TargetToken(checked((int)width),checked((int)height),null,true,format);targets.Add(key,token);return token;
    }
    internal int PresentDeviceBackbuffer(){Ready();return sys4_target_present_default(context);}
    internal uint CaptureDeviceDisplayFormatForSetup()
    {Ready();if(explicitSceneDepth!=0)throw new InvalidOperationException("Device profile queries require inactive preparation.");Check(sys4_target_device_display_format(context,out var format));return format;}
    internal Sys4NativeDeviceProfile CaptureNativeDeviceProfileForSetup(uint adapterFormat41C)
    {
        Ready();if(explicitSceneDepth!=0)throw new InvalidOperationException("Device profile queries require inactive preparation.");
        if(sys4_target_native_device_profile_abi()!=1)throw new InvalidOperationException("Native device profile extension ABI mismatch.");
        Check(sys4_target_native_device_profile(context,adapterFormat41C,out var shaderVersion,out var deviceType,out var opaqueResult));
        return new Sys4NativeDeviceProfile(shaderVersion,adapterFormat41C,deviceType,opaqueResult);
    }
    internal void PrepareSource(ulong key,int width,int height,int edge,byte[] rgba)
    {
        Ready();if(sources.TryGetValue(key,out var alias)&&alias.RenderTargetAlias)throw new InvalidOperationException("Render-target source cannot be replaced by ordinary preparation.");if(sources.TryGetValue(key,out var existing)&&existing.WriteLocked)throw new InvalidOperationException("Locked source cannot be replaced.");
        Check(sys4_target_prepare_source(context,key,width,height,edge,rgba,rgba.Length));
        sources[key]=new SourceToken(width,height,edge);SourcePreparationCount++;
    }
    internal void PrepareMutableSource(ulong key,int width,int height,byte[] capturedRgba)
    {
        Ready();if(sys4_target_source_write_abi()!=1)throw new InvalidOperationException("Prepared source write extension ABI mismatch.");
        PrepareSource(key,width,height,0,capturedRgba);sources[key].MarkMutable();
    }
    internal void PrepareCreatedSource(ulong key,int width,int height)
    {
        Ready();if(sys4_target_created_source_abi()!=1)throw new InvalidOperationException("Prepared created-source extension ABI mismatch.");
        if(sources.TryGetValue(key,out var old)&&(old.WriteLocked||old.RenderTargetAlias))throw new InvalidOperationException("Locked source cannot be replaced.");
        Check(sys4_target_prepare_created_source(context,key,width,height));var token=new SourceToken(width,height,0);token.MarkMutable();token.ResetCreatedContent();sources[key]=token;SourcePreparationCount++;
    }
    internal void ResetCreatedContent(ulong key,SourceToken token){RequireMutable(key,token,false);token.ResetCreatedContent();}
    //0047D980 re-creation of a retired fresh occurrence at command time:release the physical texture and allocate a
    //driver-fresh one of the same size/format (no clear/upload);content is unspecified until authored initialization.
    internal void RecreateRetiredOccurrence(ulong key,SourceToken source)
    {
        Ready();RequireSource(key,source);
        if(source.WriteLocked)throw new InvalidOperationException("Locked created source cannot be re-created.");
        if(source.RenderTargetAlias)
        {
            var target=PreparedTarget(key);
            if(!ReferenceEquals(target.AliasSource,source))throw new InvalidOperationException("Created target/source alias owner mismatch.");
            if(IsTargetSelected(key,target))throw new NotSupportedException("Re-creating a still-selected native target requires a retained texture lease.");
            Check(sys4_target_recreate_created_render_target(context,key));
        }
        else
        {
            if(sys4_target_created_source_abi()!=1)throw new InvalidOperationException("Prepared created-source extension ABI mismatch.");
            Check(sys4_target_prepare_created_source(context,key,source.Width,source.Height));
        }
        source.ResetCreatedContent();RecreatedOccurrenceCount++;
    }
    internal int RecreatedOccurrenceCount {get;private set;}
    private void RequireMutable(ulong key,SourceToken token,bool locked)
    {
        Ready();RequireSource(key,token);
        if(!token.Mutable||token.Edge!=0||token.WriteLocked!=locked)throw new InvalidOperationException("Private ordinary source lock ownership required.");
    }
    internal int BeginSourceWrite(ulong key,SourceToken token)
    {RequireMutable(key,token,false);Check(sys4_target_lock_source(context,key,out var pitch));token.BeginWrite();return pitch;}
    internal void ZeroSourceRows(ulong key,SourceToken token,int physicalHeight)
    {
        RequireMutable(key,token,true);
        if(physicalHeight!=token.Height||sys4_target_source_zero_rows_abi()!=1)
            throw new ArgumentException("Native ADV clear requires exact physical height and zero-row ABI");
        Check(sys4_target_zero_source_rows(context,key,physicalHeight));token.MarkWritten();token.DefineFullContent();
    }
    private static void RequireWriteRectangle(SourceToken token,int x,int y,int width,int height)
    {
        if(x<0||y<0||width<0||height<0||(long)x+width>token.Width||(long)y+height>token.Height)
            throw new ArgumentOutOfRangeException(nameof(width),"Source write rectangle exceeds prepared logical dimensions.");
    }
    internal void WriteSourceRgba(ulong key,SourceToken token,int x,int y,int width,int height,byte[] rgba)
    {
        RequireMutable(key,token,true);RequireWriteRectangle(token,x,y,width,height);
        if(rgba==null||(long)width*height*4!=rgba.Length)throw new ArgumentException("Source write requires exact rectangle RGBA bytes.");
        if(width==0||height==0)return;
        Check(sys4_target_write_source_rgba(context,key,x,y,width,height,rgba,rgba.Length));token.MarkWritten();
        if(x==0&&y==0&&width==token.Width&&height==token.Height)token.DefineFullContent();
    }
    internal void FillSourceRgb(ulong key,SourceToken token,int x,int y,int width,int height,uint rgb,int alpha)
    {
        RequireMutable(key,token,true);RequireWriteRectangle(token,x,y,width,height);if(width==0||height==0)return;
        Check(sys4_target_fill_source(context,key,x,y,width,height,rgb,alpha));token.MarkWritten();
        if(alpha>=0&&x==0&&y==0&&width==token.Width&&height==token.Height)token.DefineFullContent();
    }
    internal void EndSourceWrite(ulong key,SourceToken token)
    {RequireMutable(key,token,true);Check(sys4_target_unlock_source(context,key));token.EndWrite();}
    internal void DrawSourceGlyph(ulong key,SourceToken token,Sys4NativeGlyphPacket packet,byte[] bitmap,uint colorRef)
    {
        // Native glyph composition reads/writes actual allocation bytes in its
        // clipped footprint. Unwritten contents need not be fully initialized.
        RequireMutable(key,token,true);
        if(bitmap==null||GlyphPacketBytes!=48||sys4_target_source_glyph_abi()!=1)throw new ArgumentException("Prepared native glyph byte ABI/bitmap required.");
        Check(sys4_target_source_glyph(context,key,ref packet,bitmap,bitmap.Length,colorRef,out var written));if(written!=0)token.MarkWritten();
    }
    internal void ReadSource(ulong key,SourceToken token,byte[] rgba)
    {
        Ready();RequireSource(key,token);if(token.WriteLocked)throw new InvalidOperationException("Source read cannot cross active write.");
        token.RequireDefined();
        Check(sys4_target_read_source(context,key,rgba,rgba.Length));
    }
    // Diagnostic allocation snapshot only. Undefined bytes may be compared for
    // preservation, never adopted as initialized source contents or save data.
    internal void ReadAllocatedSourceForSetup(ulong key,SourceToken token,byte[] rgba)
    {
        if(explicitSceneDepth!=0)throw new InvalidOperationException("Allocation diagnostics require inactive scene preparation.");
        RequireMutable(key,token,false);
        Check(sys4_target_read_source(context,key,rgba,rgba.Length));
    }
    internal void CopySourceToPrivate(ulong destination,SourceToken output,ulong source,SourceToken input)
    {
        RequireMutable(destination,output,false);RequireSource(source,input);
        if(destination==source||input.WriteLocked||input.Mutable||input.Edge>0&&input.Edge<Math.Max(input.Width,input.Height)||input.Width!=output.Width||input.Height!=output.Height)
            throw new ArgumentException("Private source copy requires distinct immutable ordinary input and matching dimensions.");
        if(sys4_target_source_copy_abi()!=1)throw new InvalidOperationException("Prepared source copy extension ABI mismatch.");
        input.RequireDefined();Check(sys4_target_copy_source(context,destination,source));output.BeginWrite();output.MarkWritten();output.DefineFullContent();output.EndWrite();
    }
    internal void CopySourceRectangle(ulong destination,SourceToken output,ulong source,SourceToken input,Sys4NativeSourceRectangle from,Sys4NativeSourceRectangle to,bool diagnosticReference=false)
    {
        RequireMutable(destination,output,false);RequireSource(source,input);
        if(input.WriteLocked||input.RenderTargetAlias||input.Edge!=0&&input.Edge<Math.Max(input.Width,input.Height)||sys4_target_source_rect_copy_abi()!=1||Marshal.SizeOf<Sys4NativeSourceRectangle>()!=16)
            throw new InvalidOperationException("Native ordinary source copy requires unlocked matching ABI.");
        input.RequireDefined();
        var complete=to.Left==0&&to.Top==0&&to.Right==output.Width&&to.Bottom==output.Height;
        // Native4975D8 writes only the clipped destination rectangle. It does
        // not read or initialize untouched bytes, even in a fresh allocation.
        Check(diagnosticReference?sys4_target_copy_source_rect_reference(context,destination,source,in from,in to):sys4_target_copy_source_rect(context,destination,source,in from,in to));
        output.BeginWrite();output.MarkWritten();if(complete)output.DefineFullContent();output.EndWrite();
    }
    internal void CopyMovieRgb24(ulong key,SourceToken token,byte[] rgba,int sampleWidth,int sampleHeight,Sys4NativeSourceRectangle bounds)
    {
        RequireMutable(key,token,false);
        if(rgba==null||sampleWidth<=0||sampleHeight<=0||rgba.Length!=checked(sampleWidth*sampleHeight*4)||sys4_target_movie_rgb24_copy_abi()!=1)
            throw new ArgumentException("Explicit normalized RGB24 sample dimensions/ABI required.");
        if(bounds.Right>token.Width||bounds.Bottom>token.Height)throw new NotSupportedException("Native movie bounds exceed captured destination allocation.");
        var left=Math.Max(0,bounds.Left);var top=Math.Max(0,bounds.Top);var right=Math.Min(sampleWidth,bounds.Right);var bottom=Math.Min(sampleHeight,bounds.Bottom);
        if(right<=left||bottom<=top)return;
        var complete=left==0&&top==0&&right==token.Width&&bottom==token.Height;
        if(!complete)token.RequireDefined();
        BeginSourceWrite(key,token);
        try{Check(sys4_target_copy_movie_rgb24(context,key,rgba,rgba.Length,sampleWidth,sampleHeight,left,top,right,bottom));token.MarkWritten();if(complete)token.DefineFullContent();}
        finally{EndSourceWrite(key,token);}
    }
    internal SourceToken PreparedSource(ulong key)
    {Ready();if(!sources.TryGetValue(key,out var token))throw new InvalidOperationException("Prepared source missing.");return token;}
    internal void RequireSource(ulong key,SourceToken token)
    {if(!ReferenceEquals(PreparedSource(key),token))throw new InvalidOperationException("Prepared source replaced or foreign.");}
    private bool nativeDepthPrepared;
    internal void PrepareNativeDepth(int width,int height)
    {
        Ready();if(nativeDepthPrepared)throw new InvalidOperationException("Shared native D16 depth already prepared.");
        RequireCreatedRenderTargetAbi();Check(sys4_target_prepare_native_depth(context,width,height));nativeDepthPrepared=true;
    }
    private static void RequireCreatedRenderTargetAbi()
    {if(sys4_target_created_render_target_abi()!=1)throw new InvalidOperationException("Created render-target extension ABI mismatch.");}
    //Explicit32-bit native profile and captured464 capability; no default guess.
    internal void PrepareCreatedRenderTargetSource32(ulong key,int width,int height,int kind,bool opaqueCapability464)
    {
        Ready();RequireCreatedRenderTargetAbi();
        if(kind!=1&&kind!=2)throw new ArgumentOutOfRangeException(nameof(kind));
        if(sources.ContainsKey(key)||targets.ContainsKey(key))throw new InvalidOperationException("Created target/source key already owned.");
        Check(sys4_target_prepare_created_render_target(context,key,width,height,kind,opaqueCapability464?1:0));
        var source=new SourceToken(width,height,0);source.AttachRenderTarget(kind,kind==2&&opaqueCapability464);source.ResetCreatedContent();
        sources.Add(key,source);targets.Add(key,new TargetToken(width,height,source));SourcePreparationCount++;
    }
    internal void ResetCreatedRenderTargetContent(ulong key,SourceToken source)
    {
        Ready();RequireSource(key,source);var target=PreparedTarget(key);
        if(!source.RenderTargetAlias||!ReferenceEquals(target.AliasSource,source))throw new InvalidOperationException("Created target/source alias owner mismatch.");
        if(IsTargetSelected(key,target))throw new NotSupportedException("Recreating a still-bound native target requires separate retained texture lease.");
        source.ResetCreatedContent();
    }
    private void MarkTargetWritten(ulong key,bool fullClear)
    {PreparedTarget(key).AliasSource?.MarkTargetWritten(fullClear);}
    internal void SelectNativeTarget(ulong key,TargetToken token)
    {Ready();RequireTarget(key,token);Check(sys4_target_select_native(context,key));TrackSelection(key);}
    internal void CaptureSelectedProjectionForSetup(ulong key,TargetToken target,uint[] projection)
    {
        Ready();RequireTarget(key,target);if(explicitSceneDepth!=0)throw new InvalidOperationException("Viewport/projection capture requires inactive scene.");
        if(projection==null||projection.Length!=16)throw new ArgumentException("Sixteen prepared projection words required.");
        Check(sys4_target_selected_viewport(context,key,out var x,out var y,out var width,out var height));
        Sys4NativeSpriteGeometry.ProjectionForBegin16(projection,x,y,width,height);
    }
    internal (ulong Key,TargetToken Token) RequireSelectedTarget()
    {
        Ready();if(selectedTargetToken==null)throw new InvalidOperationException("Native raster target selection is unprepared.");
        RequireTarget(selectedTargetKey,selectedTargetToken);return(selectedTargetKey,selectedTargetToken);
    }
    internal void ClearNative(ulong key,TargetToken target)
    {
        Ready();RequireTarget(key,target);if(!nativeDepthPrepared)throw new InvalidOperationException("Native color/depth clear requires shared D16 owner.");
        Check(sys4_target_clear_native(context,key));target.AliasSource?.MarkTargetWritten(true);
    }
    internal void PrepareTarget(ulong key,int width,int height)
    {Ready();if(targets.TryGetValue(key,out var previous)&&(previous.AliasSource!=null||previous.Backbuffer))throw new InvalidOperationException("Native target/source or backbuffer owner cannot be replaced independently.");Check(sys4_target_prepare(context,key,width,height));targets[key]=new TargetToken(width,height);}
    internal TargetToken PreparedTarget(ulong key)
    {Ready();if(!targets.TryGetValue(key,out var token))throw new InvalidOperationException("Prepared target missing.");return token;}
    internal void RequireTarget(ulong key,TargetToken token)
    {if(!ReferenceEquals(PreparedTarget(key),token))throw new InvalidOperationException("Prepared target replaced.");}
    internal void PrepareFade(ulong key,int level,byte[] bytes)
    {
        Ready();
        if(level!=1&&level!=2)throw new InvalidOperationException("Only recovered Fade levels1/2 are prepared.");
        var expected=level==1?"678DD662F4D7BC98EB4042261DD20571F11EA70045E66F38C8548D17197F8518":"FB76F089C287E69A0928EF640ED15E1044F87FF19E3E739BE2192EE2A46D419B";
        using(var hash=SHA256.Create())
            if(BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-","")!=expected)
                throw new InvalidOperationException("Prepared Fade resource identity mismatch.");
        Check(sys4_target_prepare_fade(context,key,bytes,bytes.Length));
        effects[key]=new EffectToken(level);
    }
    internal EffectToken PreparedEffect(ulong key)
    {Ready();if(!effects.TryGetValue(key,out var token))throw new InvalidOperationException("Prepared Fade missing.");return token;}
    internal void RequireEffect(ulong key,EffectToken token)
    {if(!ReferenceEquals(PreparedEffect(key),token))throw new InvalidOperationException("Prepared Fade replaced.");}
    internal void PrepareAuxiliary(ulong key,byte[] bytes)
    {
        Ready();
        using(var hash=SHA256.Create())
            if(BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-","")!="0EC494F035F7A6678B0B8AEA1EC25A3ED8B4967B6084B8E4469A3E94EC5847BD")
                throw new InvalidOperationException("Prepared auxiliary resource identity mismatch.");
        Check(sys4_target_prepare_auxiliary(context,key,bytes,bytes.Length));effects[key]=new EffectToken(3);
    }
    internal void SelectTarget(ulong key){Ready();PreparedTarget(key);Check(sys4_target_select(context,key));TrackSelection(key);}
    // Native type3 queue shader branch:ZoomBlur (mode1) / SlideBlur (mode0) of the prepared auxiliary effect into the destination target.
    internal void ZoomBlur(ulong destination,ulong source,ulong effect,float centerU,float centerV,float length)
    {Ready();if(PreparedTarget(source).Backbuffer)throw new InvalidOperationException("Actual backbuffer is not a sampled source texture.");if(PreparedEffect(effect).Level!=3)throw new InvalidOperationException("ZoomBlur requires the prepared auxiliary effect.");RequireOuterScene();Check(sys4_target_zoom_blur(context,destination,source,effect,centerU,centerV,length));TrackSelection(destination);MarkTargetWritten(destination,false);}
    internal void SlideBlur(ulong destination,ulong source,ulong effect,float angle,float width,float height,float length)
    {Ready();if(PreparedTarget(source).Backbuffer)throw new InvalidOperationException("Actual backbuffer is not a sampled source texture.");if(PreparedEffect(effect).Level!=3)throw new InvalidOperationException("SlideBlur requires the prepared auxiliary effect.");RequireOuterScene();Check(sys4_target_slide_blur(context,destination,source,effect,angle,width,height,length));TrackSelection(destination);MarkTargetWritten(destination,false);}
    internal void Fade(ulong destination,ulong first,ulong second,ulong effect,float progress)
    {Ready();if(PreparedTarget(first).Backbuffer||PreparedTarget(second).Backbuffer)throw new InvalidOperationException("Actual backbuffer is not a sampled source texture.");RequireOuterScene();Check(sys4_target_fade(context,destination,first,second,effect,progress));TrackSelection(destination);MarkTargetWritten(destination,false);}
    internal uint FadeState()
    {Ready();Check(sys4_target_fade_state(context,out var flags));return flags;}
    internal void Clear(ulong key){Ready();Check(sys4_target_clear(context,key));TrackSelection(key);MarkTargetWritten(key,true);}
    internal int BeginScene(){Ready();var result=sys4_target_begin(context);if(result>=0)explicitSceneDepth=unchecked(explicitSceneDepth+1);return result;}
    internal int EndScene(){Ready();var result=sys4_target_end(context);if(result==0&&explicitSceneDepth>0)explicitSceneDepth--;return result;}
    internal void RequireOuterScene()
    {Ready();if(explicitSceneDepth<=0)throw new InvalidOperationException("Prepared callback requires successful owned outer scene.");}
    internal void Render(ulong key,Draw[] draws){Ready();foreach(var draw in draws){var token=PreparedSource(draw.Source);token.RequireDefined();if(token.WriteLocked)throw new InvalidOperationException("Source draw cannot cross active write.");}Check(sys4_target_draw(context,key,draws,draws.Length));TrackSelection(key);MarkTargetWritten(key,false);}
    internal void RenderTarget(ulong destination,ulong source,Draw[] draws)
    {Ready();var input=PreparedTarget(source);if(input.Backbuffer)throw new InvalidOperationException("Actual backbuffer is not a sampled source texture.");input.AliasSource?.RequireDefined();Check(sys4_target_draw_target(context,destination,source,draws,draws.Length));TrackSelection(destination);MarkTargetWritten(destination,false);}
    internal void PrepareSpriteVertices()
    {Ready();if(sys4_target_sprite_vertices_abi()!=1)throw new InvalidOperationException("Prepared native sprite extension ABI mismatch.");Check(sys4_target_prepare_sprite_vertices(context));}
    internal (int Width,int Height) SourceChildDimensions(ulong source,SourceToken token,int tile)
    {Ready();RequireSource(source,token);Check(sys4_target_source_child_dimensions(context,source,tile,out var width,out var height));return(width,height);}
    internal void RenderSpriteVertices(ulong destination,TargetToken target,ulong source,SourceToken token,int tile,
        uint[] vertices,int wordOffset,int quadCount,uint[] projection,int blend)
    {
        Ready();RequireTarget(destination,target);RequireSource(source,token);
        //Native sprite sampling has no whole-texture initialization predicate.
        //Partially authored private textures sample their actual allocation bytes;
        //knownness remains unchanged and full read/save guards stay explicit.
        if(token.WriteLocked)throw new InvalidOperationException("Source draw cannot cross active write.");
        if(vertices==null||projection==null||projection.Length!=16)throw new ArgumentException("Prepared native sprite packet and16 projection words required.");
        Check(sys4_target_draw_sprite_vertices(context,destination,source,tile,vertices,vertices.Length,wordOffset,quadCount,projection,blend));
        TrackSelection(destination);target.AliasSource?.MarkTargetWritten(false);
    }
    internal void Read(ulong key,byte[] rgba){Ready();Check(sys4_target_read(context,key,rgba,rgba.Length));}
    public void Dispose(){if(context==IntPtr.Zero)return;Ready();sys4_target_destroy(context);context=IntPtr.Zero;}
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_raster_abi();
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_backbuffer_abi();
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_prepare_backbuffer(IntPtr context,ulong key,out uint width,out uint height,out uint format);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_present_default(IntPtr context);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_native_device_profile_abi();
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_device_display_format(IntPtr context,out uint format);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_native_device_profile(IntPtr context,uint adapterFormat,out uint shaderVersion,out uint deviceType,out int opaqueResult);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_source_write_abi();
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_source_copy_abi();
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_source_rect_copy_abi();
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_movie_rgb24_copy_abi();
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_copy_movie_rgb24(IntPtr context,ulong key,[In]byte[] rgba,int length,int width,int height,int left,int top,int right,int bottom);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_copy_source_rect(IntPtr context,ulong destination,ulong source,in Sys4NativeSourceRectangle from,in Sys4NativeSourceRectangle to);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_copy_source_rect_reference(IntPtr context,ulong destination,ulong source,in Sys4NativeSourceRectangle from,in Sys4NativeSourceRectangle to);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_created_source_abi();
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_source_glyph_abi();
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_source_glyph(IntPtr context,ulong key,ref Sys4NativeGlyphPacket packet,[In]byte[] bitmap,int length,uint colorRef,out int written);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_created_render_target_abi();
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_prepare_native_depth(IntPtr context,int width,int height);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_prepare_created_render_target(IntPtr context,ulong key,int width,int height,int kind,int opaqueCapability);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_recreate_created_render_target(IntPtr context,ulong key);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_select_native(IntPtr context,ulong key);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_selected_viewport(IntPtr context,ulong key,out int x,out int y,out int width,out int height);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_clear_native(IntPtr context,ulong key);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_prepare_created_source(IntPtr context,ulong key,int width,int height);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_copy_source(IntPtr context,ulong destination,ulong source);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_lock_source(IntPtr context,ulong key,out int pitch);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_source_zero_rows_abi();
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_zero_source_rows(IntPtr context,ulong key,int height);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_write_source_rgba(IntPtr context,ulong key,int x,int y,int width,int height,[In]byte[] rgba,int length);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_fill_source(IntPtr context,ulong key,int x,int y,int width,int height,uint rgb,int alpha);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_unlock_source(IntPtr context,ulong key);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_read_source(IntPtr context,ulong key,[Out]byte[] rgba,int length);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_sprite_vertices_abi();
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_prepare_sprite_vertices(IntPtr context);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_source_child_dimensions(IntPtr context,ulong source,int tile,out int width,out int height);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_draw_sprite_vertices(IntPtr context,ulong destination,ulong source,int tile,[In]uint[] vertices,int wordLength,int wordOffset,int quadCount,[In]uint[] projection,int blend);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_initialization_stage();
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_device_flags(IntPtr context);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_create(out IntPtr context);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_native_parameters_abi();
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_adapter_display(IntPtr context,out uint width,out uint height,out uint format);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_create_native(in Sys4NativeDeviceParameters parameters,int requestedDevice,int requestedVertex,out IntPtr context);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_native_parameters(IntPtr context,out Sys4NativeDeviceParameters parameters);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_prepare_fade(IntPtr context,ulong key,byte[] bytes,int length);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_prepare_auxiliary(IntPtr context,ulong key,byte[] bytes,int length);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_select(IntPtr context,ulong key);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_fade(IntPtr context,ulong destination,ulong first,ulong second,ulong effect,float progress);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_zoom_blur(IntPtr context,ulong destination,ulong source,ulong effect,float centerU,float centerV,float length);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_slide_blur(IntPtr context,ulong destination,ulong source,ulong effect,float angle,float width,float height,float length);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_fade_state(IntPtr context,out uint flags);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern void sys4_target_destroy(IntPtr context);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_begin(IntPtr context);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_end(IntPtr context);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_prepare_source(IntPtr context,ulong key,int width,int height,int edge,[In]byte[] rgba,int length);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_prepare(IntPtr context,ulong key,int width,int height);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_clear(IntPtr context,ulong key);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_draw(IntPtr context,ulong key,[In]Draw[] draws,int count);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_draw_target(IntPtr context,ulong destination,ulong source,[In]Draw[] draws,int count);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_read(IntPtr context,ulong key,[Out]byte[] rgba,int length);
}
}
