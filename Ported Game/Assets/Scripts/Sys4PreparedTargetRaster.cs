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
        internal readonly ulong Native971; // 971: the native key of a picture taken from a reserve; 0: the source's own key
        internal SourceToken(int width,int height,int edge,ulong native971=0){Width=width;Height=height;Edge=edge;Native971=native971;}
        internal ulong NativeKey971(ulong key)=>Native971!=0?Native971:key;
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
        CreationFlags=sys4_target_device_flags(Native);
    }
    // 971: a device of Sys4RasterDevices971, which made it and ends it on its own thread.
    private readonly Sys4RasterDevices971.Device? device971;
    private Sys4PreparedTargetRaster(Sys4RasterDevices971.Device device)
    {
        if(device.Result<0||device.Context==IntPtr.Zero)throw new InvalidOperationException($"Prepared target initialization stage{device.Stage} HRESULT0x{unchecked((uint)device.Result):X8}.");
        device971=device;context=device.Context;nativeDepthPrepared=true;CreationFlags=sys4_target_device_flags(Native);
    }
    internal static Sys4PreparedTargetRaster CreateCanonical971(Sys4NativeDeviceParameters parameters,int requestedDevice,int requestedVertex)
    {
        if(Sys4RasterDevices971.DiagnosticOff971)return new Sys4PreparedTargetRaster(parameters,requestedDevice,requestedVertex);
        if(!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)||RuntimeInformation.ProcessArchitecture!=Architecture.X64||
            sys4_target_raster_abi()!=2||Marshal.SizeOf<Draw>()!=64)
            throw new InvalidOperationException("Prepared target raster ABI/platform unavailable.");
        if(sys4_target_native_parameters_abi()!=1||Marshal.SizeOf<Sys4NativeDeviceParameters>()!=52)throw new InvalidOperationException("Native device parameter ABI mismatch.");
        return new Sys4PreparedTargetRaster(Sys4RasterDevices971.Take(parameters,requestedDevice,requestedVertex));
    }
    // For the thread of Sys4RasterDevices971 only, on a device that no raster owns yet or any more.
    internal static IntPtr CreateNative971(Sys4NativeDeviceParameters parameters,int kind,int vertex,out int result,out int stage)
    {result=sys4_target_create_native(in parameters,kind,vertex,out var made);stage=sys4_target_initialization_stage();return result<0?IntPtr.Zero:made;}
    // Every source texture of this device, for its end in steps. A source that is being written stays with the device.
    private List<(ulong Native,long Bytes)> Pictures974()
    {var all=new List<(ulong,long)>(sources.Count);foreach(var p in sources)if(!p.Value.WriteLocked)all.Add((p.Value.NativeKey971(p.Key),4L*p.Value.Width*p.Value.Height));return all;}
    internal static void DestroyNative971(IntPtr native)=>sys4_target_destroy(native);
    internal static bool PrepareNative971(IntPtr native,ulong key,int width,int height,int edge,byte[] rgba)=>sys4_target_prepare_source(native,key,width,height,edge,rgba,rgba.Length)>=0;
    internal static void PreloadNative971(IntPtr native)=>sys4_target_preload_sources(native,out _);
    // The pictures that this device's session prepared before it ran, for the reserve of the next load. No pixels.
    private readonly List<Sys4RasterDevices971.Picture> pictures971=new();private bool sealed971;
    internal Sys4RasterDevices971.Picture[]? Pictures971=>sealed971?pictures971.ToArray():null;internal void SealPictures971()=>sealed971=true;internal int AdoptedPictures971{get;private set;}
    // A picture as an ordinary immutable source: from the reserve if it holds exactly these bytes, otherwise uploaded now.
    internal void PreparePicture971(ulong key,int resource,Sys4NativeImageRgba image,uint packedKey,int division)
    {
        Ready();if(!sealed971)pictures971.Add(new Sys4RasterDevices971.Picture(resource,packedKey,division));int edge=division==0?Math.Max(image.Width,image.Height):division;
        if(device971!=null&&!sources.ContainsKey(key)&&device971.Take(image,packedKey,edge,out var native))
        {sources[key]=new SourceToken(image.Width,image.Height,edge,native);SourcePreparationCount++;AdoptedPictures971++;return;}
        PrepareSource(key,image.Width,image.Height,edge,packedKey==0?image.Pixels:image.WithColorKey(packedKey));
    }
    internal Sys4NativeDeviceParameters CaptureNativeParametersForSetup()
    {Ready();if(explicitSceneDepth!=0)throw new InvalidOperationException("Native device parameters require inactive preparation.");Check(sys4_target_native_parameters(Native,out var result));return result;}
    internal Sys4NativeWindowSize CaptureAdapterDisplayForSetup(out uint format)
    {Ready();if(explicitSceneDepth!=0)throw new InvalidOperationException("Adapter display requires inactive preparation.");Check(sys4_target_adapter_display(Native,out var width,out var height,out format));return new Sys4NativeWindowSize(checked((int)width),checked((int)height));}
    private void Ready()
    {if(context==IntPtr.Zero||thread!=Thread.CurrentThread.ManagedThreadId)throw new InvalidOperationException("Prepared target raster requires its live owning thread.");}
    internal void RequireInactiveSetup722()
    {Ready();if(explicitSceneDepth!=0)throw new InvalidOperationException("Native target setup requires an inactive owned scene.");}
    private static void Check(int result)
    {if(result<0)throw new InvalidOperationException($"Prepared target raster HRESULT0x{unchecked((uint)result):X8}.");}
    internal bool HasPreparedSource(ulong key){Ready();return sources.ContainsKey(key);}
    internal TargetToken PrepareDeviceBackbufferForSetup(ulong key)
    {
        Ready();if(explicitSceneDepth!=0||targets.ContainsKey(key)||sources.ContainsKey(key))throw new InvalidOperationException("Backbuffer preparation requires fresh inactive physical key.");
        if(sys4_target_backbuffer_abi()!=1)throw new InvalidOperationException("Backbuffer extension ABI mismatch.");
        Check(sys4_target_prepare_backbuffer(Native,key,out var width,out var height,out var format));
        var token=new TargetToken(checked((int)width),checked((int)height),null,true,format);targets.Add(key,token);return token;
    }
    internal int PresentDeviceBackbuffer(){Ready();return sys4_target_present_default(Native);}
    // 537 host warm-up (outside frames): managed-pool source textures to video memory before their first in-frame draw. Returns the textures preloaded.
    internal int PreloadSourcesForSetup(){Ready();if(explicitSceneDepth!=0)throw new InvalidOperationException("Source preload requires inactive preparation.");Check(sys4_target_preload_sources(Native,out var count));return count;}
    internal uint CaptureDeviceDisplayFormatForSetup()
    {Ready();if(explicitSceneDepth!=0)throw new InvalidOperationException("Device profile queries require inactive preparation.");Check(sys4_target_device_display_format(Native,out var format));return format;}
    internal Sys4NativeDeviceProfile CaptureNativeDeviceProfileForSetup(uint adapterFormat41C)
    {
        Ready();if(explicitSceneDepth!=0)throw new InvalidOperationException("Device profile queries require inactive preparation.");
        if(sys4_target_native_device_profile_abi()!=1)throw new InvalidOperationException("Native device profile extension ABI mismatch.");
        Check(sys4_target_native_device_profile(Native,adapterFormat41C,out var shaderVersion,out var deviceType,out var opaqueResult));
        return new Sys4NativeDeviceProfile(shaderVersion,adapterFormat41C,deviceType,opaqueResult);
    }
    internal void PrepareSource(ulong key,int width,int height,int edge,byte[] rgba)=>PrepareSource(key,width,height,edge,rgba,rgba.Length);
    // 963: length bytes from the start of a reused array that may be larger.
    internal void PrepareSource(ulong key,int width,int height,int edge,byte[] rgba,int length)
    {
        if(length>rgba.Length)throw new ArgumentOutOfRangeException(nameof(length));
        Ready();if(sources.TryGetValue(key,out var alias)&&alias.RenderTargetAlias)throw new InvalidOperationException("Render-target source cannot be replaced by ordinary preparation.");if(sources.TryGetValue(key,out var existing)&&existing.WriteLocked)throw new InvalidOperationException("Locked source cannot be replaced.");
        Check(sys4_target_prepare_source(Native,key,width,height,edge,rgba,length));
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
        Check(sys4_target_prepare_created_source(Native,key,width,height));var token=new SourceToken(width,height,0);token.MarkMutable();token.ResetCreatedContent();sources[key]=token;SourcePreparationCount++;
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
            Check(sys4_target_recreate_created_render_target(Native,key));
        }
        else
        {
            if(sys4_target_created_source_abi()!=1)throw new InvalidOperationException("Prepared created-source extension ABI mismatch.");
            Check(sys4_target_prepare_created_source(Native,key,source.Width,source.Height));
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
    {RequireMutable(key,token,false);Check(Sys4RasterTiming.Timed(0,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_lock_source(Native,key,out var pitch)));token.BeginWrite();return pitch;}
    internal void ZeroSourceRows(ulong key,SourceToken token,int physicalHeight)
    {
        RequireMutable(key,token,true);
        if(physicalHeight!=token.Height||sys4_target_source_zero_rows_abi()!=1)
            throw new ArgumentException("Native ADV clear requires exact physical height and zero-row ABI");
        Check(Sys4RasterTiming.Timed(1,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_zero_source_rows(Native,key,physicalHeight)));token.MarkWritten();token.DefineFullContent();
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
        Check(Sys4RasterTiming.Timed(2,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_write_source_rgba(Native,key,x,y,width,height,rgba,rgba.Length)));token.MarkWritten();
        if(x==0&&y==0&&width==token.Width&&height==token.Height)token.DefineFullContent();
    }
    internal void FillSourceRgb(ulong key,SourceToken token,int x,int y,int width,int height,uint rgb,int alpha)
    {
        RequireMutable(key,token,true);RequireWriteRectangle(token,x,y,width,height);if(width==0||height==0)return;
        Check(Sys4RasterTiming.Timed(3,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_fill_source(Native,key,x,y,width,height,rgb,alpha)));token.MarkWritten();
        if(alpha>=0&&x==0&&y==0&&width==token.Width&&height==token.Height)token.DefineFullContent();
    }
    internal void EndSourceWrite(ulong key,SourceToken token)
    {RequireMutable(key,token,true);Check(sys4_target_unlock_source(Native,key));token.EndWrite();}
    internal void DrawSourceGlyph(ulong key,SourceToken token,Sys4NativeGlyphPacket packet,byte[] bitmap,uint colorRef)
    {
        // Native glyph composition reads/writes actual allocation bytes in its
        // clipped footprint. Unwritten contents need not be fully initialized.
        RequireMutable(key,token,true);
        if(bitmap==null||GlyphPacketBytes!=48||sys4_target_source_glyph_abi()!=1)throw new ArgumentException("Prepared native glyph byte ABI/bitmap required.");
        Check(Sys4RasterTiming.Timed(4,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_source_glyph(Native,key,ref packet,bitmap,bitmap.Length,colorRef,out var written)));if(written!=0)token.MarkWritten();
    }
    internal void ReadSource(ulong key,SourceToken token,byte[] rgba)
    {
        Ready();RequireSource(key,token);if(token.WriteLocked)throw new InvalidOperationException("Source read cannot cross active write.");
        token.RequireDefined();
        Check(Sys4RasterTiming.Timed(5,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_read_source(Native,token.NativeKey971(key),rgba,rgba.Length)));
    }
    // Diagnostic allocation snapshot only. Undefined bytes may be compared for
    // preservation, never adopted as initialized source contents or save data.
    internal void ReadAllocatedSourceForSetup(ulong key,SourceToken token,byte[] rgba)
    {
        if(explicitSceneDepth!=0)throw new InvalidOperationException("Allocation diagnostics require inactive scene preparation.");
        RequireMutable(key,token,false);
        Check(Sys4RasterTiming.Timed(5,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_read_source(Native,token.NativeKey971(key),rgba,rgba.Length)));
    }
    internal void CopySourceToPrivate(ulong destination,SourceToken output,ulong source,SourceToken input)
    {
        RequireMutable(destination,output,false);RequireSource(source,input);
        if(destination==source||input.WriteLocked||input.Mutable||input.Edge>0&&input.Edge<Math.Max(input.Width,input.Height)||input.Width!=output.Width||input.Height!=output.Height)
            throw new ArgumentException("Private source copy requires distinct immutable ordinary input and matching dimensions.");
        if(sys4_target_source_copy_abi()!=1)throw new InvalidOperationException("Prepared source copy extension ABI mismatch.");
        input.RequireDefined();Check(Sys4RasterTiming.Timed(6,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_copy_source(Native,destination,input.NativeKey971(source))));output.BeginWrite();output.MarkWritten();output.DefineFullContent();output.EndWrite();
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
        Check(diagnosticReference?Sys4RasterTiming.Timed(8,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_copy_source_rect_reference(Native,destination,input.NativeKey971(source),in from,in to)):Sys4RasterTiming.Timed(7,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_copy_source_rect(Native,destination,input.NativeKey971(source),in from,in to)));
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
        try{Check(Sys4RasterTiming.Timed(9,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_copy_movie_rgb24(Native,key,rgba,rgba.Length,sampleWidth,sampleHeight,left,top,right,bottom)));token.MarkWritten();if(complete)token.DefineFullContent();}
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
        RequireCreatedRenderTargetAbi();Check(sys4_target_prepare_native_depth(Native,width,height));nativeDepthPrepared=true;
    }
    private static void RequireCreatedRenderTargetAbi()
    {if(sys4_target_created_render_target_abi()!=1)throw new InvalidOperationException("Created render-target extension ABI mismatch.");}
    //Explicit32-bit native profile and captured464 capability; no default guess.
    internal void PrepareCreatedRenderTargetSource32(ulong key,int width,int height,int kind,bool opaqueCapability464)
    {
        Ready();RequireCreatedRenderTargetAbi();
        if(kind!=1&&kind!=2)throw new ArgumentOutOfRangeException(nameof(kind));
        if(sources.ContainsKey(key)||targets.ContainsKey(key))throw new InvalidOperationException("Created target/source key already owned.");
        Check(sys4_target_prepare_created_render_target(Native,key,width,height,kind,opaqueCapability464?1:0));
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
    {Ready();RequireTarget(key,token);Check(Sys4RasterTiming.Timed(10,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_select_native(Native,key)));TrackSelection(key);}
    internal void CaptureSelectedProjectionForSetup(ulong key,TargetToken target,uint[] projection)
    {
        Ready();RequireTarget(key,target);if(explicitSceneDepth!=0)throw new InvalidOperationException("Viewport/projection capture requires inactive scene.");
        if(projection==null||projection.Length!=16)throw new ArgumentException("Sixteen prepared projection words required.");
        Check(sys4_target_selected_viewport(Native,key,out var x,out var y,out var width,out var height));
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
        Check(Sys4RasterTiming.Timed(11,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_clear_native(Native,key)));target.AliasSource?.MarkTargetWritten(true);
    }
    internal void PrepareTarget(ulong key,int width,int height)
    {Ready();if(targets.TryGetValue(key,out var previous)&&(previous.AliasSource!=null||previous.Backbuffer))throw new InvalidOperationException("Native target/source or backbuffer owner cannot be replaced independently.");Check(sys4_target_prepare(Native,key,width,height));targets[key]=new TargetToken(width,height);}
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
        Check(sys4_target_prepare_fade(Native,key,bytes,bytes.Length));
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
        Check(sys4_target_prepare_auxiliary(Native,key,bytes,bytes.Length));effects[key]=new EffectToken(3);
    }
    internal void SelectTarget(ulong key){Ready();PreparedTarget(key);Check(Sys4RasterTiming.Timed(12,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_select(Native,key)));TrackSelection(key);}
    // Native type3 queue shader branch:ZoomBlur (mode1) / SlideBlur (mode0) of the prepared auxiliary effect into the destination target.
    internal void ZoomBlur(ulong destination,ulong source,ulong effect,float centerU,float centerV,float length)
    {Ready();if(PreparedTarget(source).Backbuffer)throw new InvalidOperationException("Actual backbuffer is not a sampled source texture.");if(PreparedEffect(effect).Level!=3)throw new InvalidOperationException("ZoomBlur requires the prepared auxiliary effect.");RequireOuterScene();Check(Sys4RasterTiming.Timed(22,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_zoom_blur(Native,destination,source,effect,centerU,centerV,length)));TrackSelection(destination);MarkTargetWritten(destination,false);}
    internal void SlideBlur(ulong destination,ulong source,ulong effect,float angle,float width,float height,float length)
    {Ready();if(PreparedTarget(source).Backbuffer)throw new InvalidOperationException("Actual backbuffer is not a sampled source texture.");if(PreparedEffect(effect).Level!=3)throw new InvalidOperationException("SlideBlur requires the prepared auxiliary effect.");RequireOuterScene();Check(Sys4RasterTiming.Timed(21,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_slide_blur(Native,destination,source,effect,angle,width,height,length)));TrackSelection(destination);MarkTargetWritten(destination,false);}
    internal void Fade(ulong destination,ulong first,ulong second,ulong effect,float progress)
    {Ready();if(PreparedTarget(first).Backbuffer||PreparedTarget(second).Backbuffer)throw new InvalidOperationException("Actual backbuffer is not a sampled source texture.");RequireOuterScene();Check(Sys4RasterTiming.Timed(20,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_fade(Native,destination,first,second,effect,progress)));TrackSelection(destination);MarkTargetWritten(destination,false);}
    internal uint FadeState()
    {Ready();Check(sys4_target_fade_state(Native,out var flags));return flags;}
    internal void Clear(ulong key){Ready();Check(Sys4RasterTiming.Timed(13,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_clear(Native,key)));TrackSelection(key);MarkTargetWritten(key,true);}
    internal int BeginScene(){Ready();var result=Sys4RasterTiming.Timed(14,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_begin(Native));if(result>=0)explicitSceneDepth=unchecked(explicitSceneDepth+1);return result;}
    internal int EndScene(){Ready();var result=Sys4RasterTiming.Timed(15,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_end(Native));if(result==0&&explicitSceneDepth>0)explicitSceneDepth--;return result;}
    internal void RequireOuterScene()
    {Ready();if(explicitSceneDepth<=0)throw new InvalidOperationException("Prepared callback requires successful owned outer scene.");}
    private Draw[] NativeKeys971(Draw[] draws)
    {var result=draws;for(int n=0;n<draws.Length;n++){var native=sources[draws[n].Source].Native971;if(native==0)continue;if(ReferenceEquals(result,draws))result=(Draw[])draws.Clone();result[n].Source=native;}return result;}
    internal void Render(ulong key,Draw[] draws){Ready();foreach(var draw in draws){var token=PreparedSource(draw.Source);token.RequireDefined();if(token.WriteLocked)throw new InvalidOperationException("Source draw cannot cross active write.");}draws=NativeKeys971(draws);Check(Sys4RasterTiming.Timed(16,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_draw(Native,key,draws,draws.Length)));TrackSelection(key);MarkTargetWritten(key,false);}
    internal void RenderTarget(ulong destination,ulong source,Draw[] draws)
    {Ready();var input=PreparedTarget(source);if(input.Backbuffer)throw new InvalidOperationException("Actual backbuffer is not a sampled source texture.");input.AliasSource?.RequireDefined();Check(Sys4RasterTiming.Timed(17,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_draw_target(Native,destination,source,draws,draws.Length)));TrackSelection(destination);MarkTargetWritten(destination,false);}
    internal void PrepareSpriteVertices()
    {Ready();if(sys4_target_sprite_vertices_abi()!=2)throw new InvalidOperationException("Prepared native sprite extension ABI mismatch.");Check(sys4_target_prepare_sprite_vertices(Native));}
    internal (int Width,int Height) SourceChildDimensions(ulong source,SourceToken token,int tile)
    {Ready();RequireSource(source,token);Check(sys4_target_source_child_dimensions(Native,token.NativeKey971(source),tile,out var width,out var height));return(width,height);}
    internal void RenderSpriteVertices(ulong destination,TargetToken target,ulong source,SourceToken token,int tile,
        uint[] vertices,int wordOffset,int quadCount,uint[] projection,int blend)
    {
        Ready();RequireTarget(destination,target);RequireSource(source,token);
        //Native sprite sampling has no whole-texture initialization predicate.
        //Partially authored private textures sample their actual allocation bytes;
        //knownness remains unchanged and full read/save guards stay explicit.
        if(token.WriteLocked)throw new InvalidOperationException("Source draw cannot cross active write.");
        if(vertices==null||projection==null||projection.Length!=16)throw new ArgumentException("Prepared native sprite packet and16 projection words required.");
        if(wordOffset<0||quadCount<0||wordOffset>vertices.Length||quadCount>(vertices.Length-wordOffset)/24)throw new ArgumentException("Prepared native sprite packet range.");
        source=token.NativeKey971(source); // 971
        if(!BatchSprites||quadCount>SpriteBatchQuads)
            SpriteSubmitted(Sys4RasterTiming.Timed(18,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_draw_sprite_vertices(Native,destination,source,tile,vertices,vertices.Length,wordOffset,quadCount,projection,blend)));
        else if(quadCount>0)
        {
            // 538: consecutive packets with the same destination, source child, projection and blend are submitted as one native call (one state capture/apply,
            // one indexed draw). The native call draws its quads in order with the same state as separate calls, so pixels are unchanged; every other native
            // call (Native) flushes the pending packet first, so the device sees the same operation order.
            if(pendingQuads>0&&!(pendingDestination==destination&&pendingSource==source&&pendingTile==tile&&pendingBlend==blend&&pendingQuads+quadCount<=SpriteBatchQuads&&SameProjection(projection)))FlushSprites();
            if(pendingQuads==0){pendingDestination=destination;pendingSource=source;pendingTile=tile;pendingBlend=blend;Array.Copy(projection,pendingProjection,16);}
            Array.Copy(vertices,wordOffset,pendingVertices,pendingQuads*24,quadCount*24);pendingQuads+=quadCount;SpritePackets++;
        }
        TrackSelection(destination);target.AliasSource?.MarkTargetWritten(false);
    }
    // 538 sprite batching (default on; false restores one native call per packet).
    internal static bool BatchSprites=true;internal static long SpritePackets,SpriteBatches;
    private const int SpriteBatchQuads=4096; // the native call's index capacity per draw (sys4_target_prepare_sprite_vertices)
    private ulong pendingDestination,pendingSource;private int pendingTile,pendingBlend,pendingQuads;
    private readonly uint[] pendingVertices=new uint[SpriteBatchQuads*24],pendingProjection=new uint[16];
    private bool SameProjection(uint[] projection){for(var k=0;k<16;k++)if(projection[k]!=pendingProjection[k])return false;return true;}
    // 669T: the native sprite call leaves its captured pre-sprite state block pending for the next packet to the same destination; every other
    // native call first restores it (sys4_target_sprite_restore), so non-sprite calls see the same device state as before. DeferSpriteRestore=false
    // restores after every packet (the previous per-packet sequence).
    internal static bool DeferSpriteRestore=true;
    private bool spriteRestorePending;
    private void SpriteSubmitted(int result)
    {
        spriteRestorePending=true;
        if(!DeferSpriteRestore){spriteRestorePending=false;Check(sys4_target_sprite_restore(context));}
        Check(result);
    }
    private IntPtr Native{get{FlushSprites();if(spriteRestorePending){spriteRestorePending=false;Check(sys4_target_sprite_restore(context));}return context;}}
    internal void FlushSprites()
    {
        if(pendingQuads==0)return;var timed=System.Diagnostics.Stopwatch.GetTimestamp();try{FlushSpritesCore();}finally{Sys4RecordDrawTiming.Add(8,timed);}
    }
    private void FlushSpritesCore()
    {
        var quads=pendingQuads;pendingQuads=0;SpriteBatches++;
        SpriteSubmitted(Sys4RasterTiming.Timed(18,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_draw_sprite_vertices(context,pendingDestination,pendingSource,pendingTile,pendingVertices,quads*24,0,quads,pendingProjection,pendingBlend)));
    }
    internal void Read(ulong key,byte[] rgba)
    {
        Ready();Check(Sys4RasterTiming.Timed(19,System.Diagnostics.Stopwatch.GetTimestamp(),sys4_target_read(Native,key,rgba,rgba.Length)));
        // 669T diagnostic split of the read: GetRenderTargetData (waits for queued GPU work) versus lock/convert/unlock (QPC ticks = Stopwatch ticks on Windows).
        Check(sys4_target_read_timing(context,out var gpu,out var copy));Sys4RasterTiming.PhaseTicks[5]+=gpu;Sys4RasterTiming.PhaseTicks[6]+=copy;
    }
    public void Dispose(){if(context==IntPtr.Zero)return;Ready();var native=Native;if(device971==null)sys4_target_destroy(native);else{context=device971.Context=IntPtr.Zero;Sys4RasterDevices971.Retire(native,device971,Pictures974());}context=IntPtr.Zero;}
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
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_sprite_restore(IntPtr context);
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_read_timing(IntPtr context,out long gpu,out long copy);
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
    [DllImport("sys4_target_raster",CallingConvention=CallingConvention.Cdecl)]private static extern int sys4_target_preload_sources(IntPtr context,out int count);
}

// Diagnostic only (537): wall time and calls of each native raster entry point, read by the Unity canonical session driver around slow frames.
internal static class Sys4RasterTiming
{
    internal static readonly string[] Names={"lock_source","zero_source_rows","write_source_rgba","fill_source","source_glyph","read_source","copy_source","copy_source_rect","copy_source_rect_reference","copy_movie_rgb24","select_native","clear_native","select","clear","begin","end","draw","draw_target","draw_sprite_vertices","read","fade","slide_blur","zoom_blur"};
    internal static readonly long[] Ticks=new long[Names.Length],Calls=new long[Names.Length];
    internal static int Timed(int slot,long start,int result){Ticks[slot]+=System.Diagnostics.Stopwatch.GetTimestamp()-start;Calls[slot]++;return result;}
    // 669K: the canonical device's present boundary (Sys4CanonicalDeviceStack): BeforePresent hooks (capture readback, flip, Unity upload) and the native Present.
    internal static long BeforePresentTicks,PresentTicks,Presents;
    // 669L managed range-pass phases (Sys4NativeRangeRenderPass.ExecuteCore): queued work, raw registry walk, per-record update/draw calls,
    // overlay, present tail; plus visited/drawn record counts. Measurement only.
    internal static readonly string[] PhaseNames={"range_queue","range_walk","range_record_draw","range_overlay","range_present","read_gpu","read_copy"};
    internal static readonly long[] PhaseTicks=new long[PhaseNames.Length];
    internal static long RecordsVisited,RecordsDrawn;
}

}
