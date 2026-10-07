#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEngine;

namespace Kamidori.Legacy
{

public sealed class Sys4RenderPreviewResult
{
    public Texture2D Texture { get; }
    public int RenderedLayerCount { get; }
    public int MissingLayerCount { get; }
    public IReadOnlyList<string> Sources { get; }
    public IReadOnlyList<string> EntityPositions { get; }
    public IReadOnlyList<string> MissingLayers { get; }

    internal Sys4RenderPreviewResult(Texture2D texture, int renderedLayerCount, int missingLayerCount,
        IReadOnlyList<string> sources, IReadOnlyList<string> entityPositions,
        IReadOnlyList<string> missingLayers)
    {
        Texture = texture;
        RenderedLayerCount = renderedLayerCount;
        MissingLayerCount = missingLayerCount;
        Sources = sources;
        EntityPositions = entityPositions;
        MissingLayers = missingLayers;
    }
}

public static class Sys4RenderPreview
{
    public static bool UseFieldPrefixCache { get; set; } = true;
    public static bool CollectTimings { get; set; }
    public static double LastTotalMilliseconds { get; private set; }
    public static int LastGlyphCacheMisses { get; private set; }
    public static List<string> LastFieldReplayCosts { get; } = new();
    public static double LastFieldMilliseconds { get; private set; }
    public static double LastLayerMilliseconds { get; private set; }
    public static double LastLayerKernelMilliseconds { get; private set; }
    public static double LastLayerTransformMilliseconds { get; private set; }
    public static double LastPrefixValidationMilliseconds { get; private set; }
    public static double LastPrefixCaptureMilliseconds { get; private set; }
    public static double LastMode7Milliseconds { get; private set; }
    public static double LastCommittedMilliseconds { get; private set; }
    public static double LastUploadMilliseconds { get; private set; }
    public static double LastBeforeFieldMilliseconds { get; private set; }
    public static double LastAfterLayersMilliseconds { get; private set; }
    public static double LastGeneralDecodeMilliseconds { get; private set; }
    public static double LastTextTextureMilliseconds { get; private set; }
    public static int LastIdentityBlits { get; private set; }
    public static int LastAffineBlits { get; private set; }
    public static readonly List<string> LastLayerCosts=new();
    public static readonly List<string> LastDecodeCosts=new();
    private readonly struct CachedImage
    {
        public readonly int Width;
        public readonly int Height;
        private readonly Color32[] pixels;
        public readonly Sys4MovieSurfacePixels MoviePixels;
        public object NativePixels=>(object)MoviePixels??pixels;
        public object PixelIdentity=>NativePixels;
        public Color32[] Pixels
        {
            get
            {
                if(MoviePixels==null)return pixels;
                var width=Width;var height=Height;
                return MovieImages.GetValue(MoviePixels,payload=>
                {
                    var result=new Color32[checked(width*height)];
                    var source=MemoryMarshal.Cast<byte,Color32>(payload.Bytes);
                    for(var y=0;y<height;y++)source.Slice(y*width,width).CopyTo(result.AsSpan((height-1-y)*width,width));
                    return result;
                });
            }
        }

        public CachedImage(int width, int height, Color32[] pixels)
        {
            Width = width;
            Height = height;
            this.pixels = pixels;MoviePixels=null;
        }
        public CachedImage(int width,int height,Sys4MovieSurfacePixels movie)
        {Width=width;Height=height;pixels=null;MoviePixels=movie;}
    }

    // Original resources are immutable for the lifetime of the player. Caching decoded pixels prevents
    // each VM revision (hover, press, timer) from decoding the same AGF files again.
    private static readonly Dictionary<string, CachedImage> DecodedImages = new();
    private readonly struct ResolvedImage
    {
        public readonly CachedImage Image;
        public readonly string Provenance;

        public ResolvedImage(CachedImage image, string provenance)
        {
            Image = image;
            Provenance = provenance;
        }
    }

    private static IReadOnlyVfs? LastResolvedVfs;
    private static readonly ConditionalWeakTable<Sys4TextureRecord, Color32[]> SolidImages = new();
    private static readonly Dictionary<(int,int,uint),Color32[]> SolidPixelTemplates=new();
    private const int SolidTemplateByteBudget=8*1024*1024;
    private static int solidTemplateBytes;
    private static Color32[] CreateSolidPixels(Sys4TextureRecord texture,uint solid)
    {
        var key=(texture.Width,texture.Height,solid);
        if(SolidPixelTemplates.TryGetValue(key,out var cached))return cached;
        var pixels=new Color32[checked(texture.Width*texture.Height)];
        var color=new Color32((byte)(solid>>16),(byte)(solid>>8),(byte)solid,(byte)(solid>>24));
        FillPixels(pixels,0,pixels.Length,color);
        PixelProperties.Add(pixels,new ImageProperties{Opaque=color.a==255,Uniform=true,Color=color});
        var bytes=checked(pixels.Length*4);
        if(bytes<=SolidTemplateByteBudget)
        {
            if(solidTemplateBytes+bytes>SolidTemplateByteBudget){SolidPixelTemplates.Clear();solidTemplateBytes=0;}
            SolidPixelTemplates.Add(key,pixels);solidTemplateBytes+=bytes;
        }
        return pixels;
    }
    private static readonly ConditionalWeakTable<Sys4MovieSurfacePixels,Color32[]> MovieImages=new();
    private static readonly ConditionalWeakTable<Sys4NativeTargetPixelBank.Pixels,Color32[]> NativeTargetImages=new();
    private static Color32[] NativeTargetImage(Sys4NativeTargetPixelBank.Pixels payload)=>NativeTargetImages.GetValue(payload,source=>
    {
        var pixels=new Color32[checked(source.Width*source.Height)];
        var rgba=MemoryMarshal.Cast<byte,Color32>(source.Bytes);
        for(var y=0;y<source.Height;y++)rgba.Slice(y*source.Width,source.Width).CopyTo(pixels.AsSpan((source.Height-1-y)*source.Width,source.Width));
        return pixels;
    });
    private sealed class ImageProperties
    {
        internal bool Opaque,Uniform;
        internal Color32 Color;
        internal bool HasAlphaBounds;
        internal int Left,Top,Right,Bottom;
    }
    private static readonly ConditionalWeakTable<Color32[],ImageProperties> PixelProperties=new();
    private sealed class CachedTextImage
    {
        public Sys4TextDrawCommand[] Commands=Array.Empty<Sys4TextDrawCommand>();
        public CachedImage Image;
    }
    private static readonly ConditionalWeakTable<Sys4TextureRecord,CachedTextImage> TextImages=new();
    private static readonly ConditionalWeakTable<Sys4MovieSurfacePixels,ImageProperties> MovieProperties=new();
    private static ImageProperties BlendProperties(CachedImage image,bool general)
    {
        if(general)return null;
        if(image.MoviePixels is { } movie)
            return MovieProperties.GetValue(movie,payload=>
            {
                if(!Sys4NativePixelKernels.TryProperties(payload,out var opaque,out var uniform))return AnalyzePixels(image.Pixels);
                return new ImageProperties{Opaque=opaque,Uniform=uniform,Color=payload.ByteLength==0?default:
                    new Color32(payload.Read(0),payload.Read(1),payload.Read(2),payload.Read(3))};
            });
        return PixelProperties.GetValue(image.Pixels,AnalyzePixels);
    }
    private static void CopyPixels(Color32[] source,int sourceIndex,Color32[] destination,int destinationIndex,int count) =>
        MemoryMarshal.AsBytes(source.AsSpan(sourceIndex,count)).CopyTo(
            MemoryMarshal.AsBytes(destination.AsSpan(destinationIndex,count)));
    private static ImageProperties AnalyzePixels(Color32[] pixels)
    {
        var result=new ImageProperties{Opaque=true,Uniform=true,Color=pixels.Length==0?default:pixels[0]};
        if(Sys4NativePixelKernels.TryProperties(pixels,out var opaque,out var uniform))
        {result.Opaque=opaque;result.Uniform=uniform;return result;}
        var packed=MemoryMarshal.Cast<Color32,uint>(pixels.AsSpan());
        var color=packed.Length==0?0:packed[0];
        var alphaMask=BitConverter.IsLittleEndian?0xff000000u:0x000000ffu;
        foreach(var pixel in packed)
        {
            if(result.Opaque)result.Opaque=(pixel&alphaMask)==alphaMask;
            if(result.Uniform)result.Uniform=pixel==color;
            if(!result.Opaque&&!result.Uniform)break;
        }
        return result;
    }
    private static readonly Dictionary<int, ResolvedImage> ResolvedImages = new();
    private sealed class CachedBackbuffer
    {
        public int ClearCount;
        public int CommitCount;
        public int ContextRevision;
        public int FieldViewSetupCount;
        public int FieldNormalizedWriteCount;
        public int FieldDirectWriteCount;
        public CachedImage Image;
    }

    // Native backbuffer persists until an explicit clear/present replaces its pixels. VM scripts
    // rely on this while releasing temporary render targets and fading a new character layer in.
    private static readonly ConditionalWeakTable<Sys4RenderState,CachedBackbuffer> Backbuffers=new();
    private sealed class ComposeScratch
    {
        public int Width,Height;
        public Color32[] Pixels=Array.Empty<Color32>();
        public Color32[] PrefixPixels=Array.Empty<Color32>();
        // Transient lookup only. Retained caches own copies; public results never expose it.
        public readonly Dictionary<int,CachedImage> Textures=new();
    }
    private static readonly ConditionalWeakTable<Sys4RenderState,ComposeScratch> ComposeBuffers=new();
    private sealed class CachedFieldReplay
    {
        public Sys4FieldRenderState FieldState = null!;
        public Sys4RenderState RenderState = null!;
        public int OperationCount;
        public int FieldTextureLoadCount;
        public int MoviePixelRevision;
        public int TextDrawRevision;
        public int FieldColorKeyWriteCount;
        public int FieldMaskDerivationCount;
        public int TextureCreateCount;
        public int TextureLoadCount;
        public int TextureReleaseCount;
        public int TextureSweepCount;
        public int ResetCount;
        public int ScenarioHandoffResetCount;
        public Dictionary<int, CachedImage> Surfaces = new();
        public Dictionary<int, CachedImage> Inputs = new();
        public int Width,Height;
    }

    // FIELD draw commands are append-only. Hover/layer revisions often leave their
    // source surfaces untouched, so reuse completed CPU surfaces across compositions.
    private static CachedFieldReplay? LastFieldReplay;
    private sealed class StaticFieldReplay
    {
        public Sys4FieldRenderState Field;
        public Sys4RenderState Render;
        public int Count,Width,Height,Reset,Handoff;
        public Dictionary<int,CachedImage> Inputs,Surfaces;
        public HashSet<int> Dependencies;
    }
    private static StaticFieldReplay LastStaticFieldReplay;
    private static StaticFieldReplay TestRetainedStaticFieldReplay;
    // Owned presentation storage only. No VM resource or surface generation.
    // A buffer may be borrowed only when no current/retained cache references it.
    private static readonly List<(int Width,int Height,Color32[] Pixels)> FieldBuffers=new();
    private const long FieldBufferByteBudget=64L*1024*1024;
    private static long fieldBufferBytes;
    private static HashSet<Color32[]> ProtectedFieldBuffers(Dictionary<int,CachedImage> surfaces)
    {
        var protectedBuffers=new HashSet<Color32[]>();
        void Add(Dictionary<int,CachedImage> images)
        {
            if(images==null)return;
            foreach(var image in images.Values)
                if(image.PixelIdentity is Color32[] pixels)protectedBuffers.Add(pixels);
        }
        Add(surfaces);Add(LastFieldReplay?.Inputs);Add(LastFieldReplay?.Surfaces);
        Add(LastStaticFieldReplay?.Inputs);Add(LastStaticFieldReplay?.Surfaces);
        Add(TestRetainedStaticFieldReplay?.Inputs);Add(TestRetainedStaticFieldReplay?.Surfaces);
        Add(LastFieldPrefix?.Inputs);
        return protectedBuffers;
    }
    private static Color32[] FieldPixels(int width,int height,HashSet<Color32[]> protectedBuffers,out bool allocated)
    {
        foreach(var buffer in FieldBuffers)
            if(buffer.Width==width&&buffer.Height==height&&!protectedBuffers.Contains(buffer.Pixels))
            {
                protectedBuffers.Add(buffer.Pixels);PixelProperties.Remove(buffer.Pixels);
                allocated=false;return buffer.Pixels;
            }
        var pixels=new Color32[checked(width*height)];allocated=true;
        var bytes=(long)pixels.Length*4;
        if(fieldBufferBytes+bytes<=FieldBufferByteBudget)
        {FieldBuffers.Add((width,height,pixels));fieldBufferBytes+=bytes;}
        protectedBuffers.Add(pixels);return pixels;
    }

    public static void PrepareFieldReplayStorage(IReadOnlyVfs vfs,Sys4Vm vm,int width,int height)
    {
        vm.SceneEntityState.PrepareRetirementStorage();
        var scratch=ComposeBuffers.GetValue(vm.RenderState,_=>new ComposeScratch());
        if(scratch.Width!=width||scratch.Height!=height)
        {scratch.Pixels=new Color32[checked(width*height)];scratch.Width=width;scratch.Height=height;}
        if(scratch.PrefixPixels.Length!=scratch.Pixels.Length)
            scratch.PrefixPixels=new Color32[scratch.Pixels.Length];
        var dimensions=new HashSet<(int Width,int Height)>{(width,height)};
        foreach(var texture in vm.RenderState.Textures)
            if(texture.Width>0&&texture.Height>0)dimensions.Add((texture.Width,texture.Height));
        // Literal dimensions are allocation declarations, never future pixels.
        var battle=Sys4ScriptParser.Parse(vfs.ReadAllBytes("BTL.BIN"));
        foreach(var instruction in battle.Instructions)
            if(instruction.Opcode==0x1F8&&instruction.Arguments.Count==4&&
                instruction.Arguments[1].Type==0&&instruction.Arguments[2].Type==0)
            {
                var w=unchecked((int)instruction.Arguments[1].RawValue);var h=unchecked((int)instruction.Arguments[2].RawValue);
                if(w>0&&h>0)dimensions.Add((w,h));
            }
        foreach(var dimension in dimensions.OrderBy(pair=>pair== (width,height)?0:1).ThenBy(pair=>(long)pair.Width*pair.Height))
        {
            var count=dimension==(width,height)?12:2;
            var bytes=(long)dimension.Width*dimension.Height*4;
            if(bytes<=0||bytes>FieldBufferByteBudget)continue;
            for(var index=FieldBuffers.Count(buffer=>buffer.Width==dimension.Width&&buffer.Height==dimension.Height);
                index<count&&fieldBufferBytes+bytes<=FieldBufferByteBudget;index++)
            {
                FieldBuffers.Add((dimension.Width,dimension.Height,new Color32[checked(dimension.Width*dimension.Height)]));
                fieldBufferBytes+=bytes;
            }
        }
    }
    private sealed class FieldOperationIndex
    {
        internal int Count;
        internal readonly HashSet<int> Sources=new();
        internal readonly Dictionary<int,int> FirstTouch=new();
    }
    private static readonly ConditionalWeakTable<Sys4FieldRenderState,FieldOperationIndex> FieldIndexes=new();
    private static FieldOperationIndex IndexFieldOperations(Sys4FieldRenderState field)
    {
        var index=FieldIndexes.GetValue(field,_=>new FieldOperationIndex());
        if(index.Count>field.DrawOperations.Count)
        {index.Count=0;index.Sources.Clear();index.FirstTouch.Clear();}
        // Operations are immutable and appended for this FIELD owner. Preserve
        // first read/write position; index new commands without executing them.
        for(;index.Count<field.DrawOperations.Count;index.Count++)
        {
            var operation=field.DrawOperations[index.Count];
            void Touch(int id){if(!index.FirstTouch.ContainsKey(id))index.FirstTouch.Add(id,index.Count);}
            if(operation.Rectangle is { } rectangle)Touch(rectangle.Target);
            if(operation.Blit is { } blit)
            {Touch(blit.Source);Touch(blit.Destination);index.Sources.Add(blit.Source);}
        }
        return index;
    }
    public static int LastStaticFieldOperations { get; private set; }
    public static string LastStaticFieldReuse { get; private set; } = "none";
    private sealed class CachedTextSurfaces
    {
        public Sys4RenderState RenderState = null!;
        public int TextDrawRevision;
        public int TextureCreateCount;
        public int TextureLoadCount;
        public int TextureReleaseCount;
        public int TextureSweepCount;
        public int ScenarioHandoffResetCount;
        public Dictionary<int, CachedImage> Surfaces = new();
    }

    private static CachedTextSurfaces? LastTextSurfaces;
    private sealed class CachedFieldPrefix
    {
        public Sys4RenderState RenderState = null!;
        public Sys4FieldRenderState FieldState = null!;
        public FieldPrefixSignature Signature = null!;
        public Dictionary<int,CachedImage> Inputs=new();
        public Color32[] Pixels = Array.Empty<Color32>();
        public int Rendered;
        public int Missing;
        public string[] MissingLayers = Array.Empty<string>();
        public LayerPosition[] EntityPositions = Array.Empty<LayerPosition>();
    }

    // Diagnostics retain their exact strings, but gameplay only stores values.
    private readonly struct LayerPosition
    {
        private readonly int id,originalX,originalY,x,y;
        private readonly float m11,m12,m21,m22;
        public LayerPosition(int id,int originalX,int originalY,int x,int y,float m11,float m12,float m21,float m22)
        {this.id=id;this.originalX=originalX;this.originalY=originalY;this.x=x;this.y=y;
            this.m11=m11;this.m12=m12;this.m21=m21;this.m22=m22;}
        public override string ToString()=> $"layer{id}:{originalX},{originalY}->{x},{y} matrix={m11:0.###},{m12:0.###},{m21:0.###},{m22:0.###}";
    }
    private sealed class PositionStrings:IReadOnlyList<string>
    {
        private readonly LayerPosition[] positions;
        public PositionStrings(LayerPosition[] positions){this.positions=positions;}
        public int Count=>positions.Length;
        public string this[int index]=>positions[index].ToString();
        public IEnumerator<string> GetEnumerator(){foreach(var position in positions)yield return position.ToString();}
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()=>GetEnumerator();
    }

    // The authored FIELD world/background occupies layer ids below 39900.
    // Cursor/path highlights observed at 39900, 47000, and 51999. Preserve
    // the completed lower layer composition while its exact input signature
    // remains unchanged; a view, texture, entity, or lower-layer edit busts it.
    private const int FieldPrefixBoundary = 39900;
    private static CachedFieldPrefix? LastFieldPrefix;
    // Pure integer sampling maps. Every float operand is keyed by its exact bits;
    // source pixels, opacity and VM state never enter this cache. Budget is owned
    // presentation storage only (8 MiB), with uncached arithmetic as the oracle.
    private static readonly Dictionary<(int,int,int,int,int,int,int,int),int[]> AxisMaps=new();
    private const int AxisMapByteBudget=8*1024*1024;
    private static int axisMapBytes;
    private static int[] SamplingAxis(int dimension,int origin,int size,int offset,
        int first,int last,float coefficient,float determinant,bool general)
    {
        var key=(dimension,origin,size,offset,first,last,
            BitConverter.SingleToInt32Bits(coefficient),BitConverter.SingleToInt32Bits(determinant));
        if(!general&&AxisMaps.TryGetValue(key,out var cached))return cached;
        var result=new int[last-first];
        for(var position=first;position<last;position++)
        {
            var value=(position-offset)*coefficient/determinant;
            var local=Mathf.FloorToInt(value);
            if(local==size&&value<=size+0.0001f)local--;
            var source=origin+local;
            result[position-first]=local<0||local>=size||source<0||source>=dimension?-1:source;
        }
        var bytes=checked(result.Length*sizeof(int));
        if(!general&&bytes<=AxisMapByteBudget)
        {
            if(axisMapBytes+bytes>AxisMapByteBudget){AxisMaps.Clear();axisMapBytes=0;}
            AxisMaps.Add(key,result);axisMapBytes+=bytes;
        }
        return result;
    }

    internal static Color32[] BlitScaledForTest(Color32[] sourcePixels, int sourceWidth, int sourceHeight,
        Sys4LayerRecord layer, int outputWidth, int outputHeight, float scaleX, float scaleY,bool general=false,Color32[] background=null,bool rawMovie=false)
    {
        var output = new Color32[checked(outputWidth * outputHeight)];
        for (var index = 0; index < output.Length; index++)
            output[index] = new Color32(0, 0, 0, 255);
        if(background!=null)Array.Copy(background,output,output.Length);
        var image=new CachedImage(sourceWidth,sourceHeight,sourcePixels);
        if(rawMovie)
        {
            var bytes=new byte[checked(sourcePixels.Length*4)];
            for(var y=0;y<sourceHeight;y++)MemoryMarshal.AsBytes(sourcePixels.AsSpan((sourceHeight-y-1)*sourceWidth,sourceWidth))
                .CopyTo(bytes.AsSpan(y*sourceWidth*4,sourceWidth*4));
            image=new CachedImage(sourceWidth,sourceHeight,new Sys4MovieSurfacePixels(bytes));
        }
        BlitLayer(image, layer, output,
            outputWidth, outputHeight, null, null, scaleX, scaleY,null,null,general);
        return output;
    }

    // Unity-owned decode stays on the host during readiness, before Engage.
    internal static int VerifyComposeStorageForTest(IReadOnlyVfs vfs)
    {
        var state=new Sys4RenderState();state.CreateTexture(1,17,13,0);
        state.RecordOpaqueFullTextureFill(1,0,0,17,13,255,0xff0000);
        state.Draw(1,1,0,0,17,13,0,0);
        var first=Compose(vfs,state,17,13);
        try
        {
            var before=first.Texture.GetPixels32();
            if(before.Any(pixel=>pixel.r!=255||pixel.g!=0||pixel.b!=0||pixel.a!=255))
                throw new InvalidOperationException("Owned storage initial solid pixels differ.");
            state.RecordOpaqueFullTextureFill(1,0,0,17,13,255,0x0000ff);
            var next=Compose(vfs,state,17,13);
            try
            {
                if(next.Texture.GetPixels32().Any(pixel=>pixel.r!=0||pixel.g!=0||pixel.b!=255||pixel.a!=255)||
                    !first.Texture.GetPixels32().SequenceEqual(before))
                    throw new InvalidOperationException("Composition scratch mutated a prior returned texture.");
            }
            finally{UnityEngine.Object.Destroy(next.Texture);}
            var resize=Compose(vfs,state,23,19);
            UnityEngine.Object.Destroy(resize.Texture);
            var black=Compose(vfs,state,17,13,blacken:true);
            UnityEngine.Object.Destroy(black.Texture);
            var restored=Compose(vfs,state,17,13);
            try
            {
                if(restored.Texture.GetPixels32().Any(pixel=>pixel.r!=0||pixel.g!=0||pixel.b!=255||pixel.a!=255)||
                    !first.Texture.GetPixels32().SequenceEqual(before))
                    throw new InvalidOperationException("Composition resize/blackening retained stale scratch pixels.");
            }
            finally{UnityEngine.Object.Destroy(restored.Texture);}
        }
        finally{UnityEngine.Object.Destroy(first.Texture);}
        var owned=Compose(vfs,state,17,13);
        try
        {
            state.RecordOpaqueFullTextureFill(1,0,0,17,13,255,0x00ff00);
            var reused=Compose(vfs,state,17,13,presentationTarget:owned.Texture);
            var fresh=Compose(vfs,state,17,13);
            try
            {
                if(!ReferenceEquals(reused.Texture,owned.Texture)||
                    !reused.Texture.GetPixels32().SequenceEqual(fresh.Texture.GetPixels32()))
                    throw new InvalidOperationException("Owned presentation target differs from fresh composition.");
            }
            finally{UnityEngine.Object.Destroy(fresh.Texture);}
            var resized=Compose(vfs,state,23,19,presentationTarget:owned.Texture);
            try
            {
                if(ReferenceEquals(resized.Texture,owned.Texture)||owned.Texture.width!=17||owned.Texture.height!=13)
                    throw new InvalidOperationException("Presentation resize mutated caller-owned prior target.");
            }
            finally{UnityEngine.Object.Destroy(resized.Texture);}
        }
        finally{UnityEngine.Object.Destroy(owned.Texture);}
        var prefixScratch=new ComposeScratch();
        var prefixInput=new[]{new Color32(1,2,3,4),new Color32(5,6,7,8)};
        var retainedPrefix=CapturePrefixPixels(prefixScratch,prefixInput);
        if(ReferenceEquals(retainedPrefix,prefixInput)||!retainedPrefix.SequenceEqual(prefixInput))
            throw new InvalidOperationException("Prefix storage aliases composition output.");
        prefixInput[0]=new Color32(9,10,11,12);
        if(retainedPrefix[0].Equals(prefixInput[0]))
            throw new InvalidOperationException("Prefix pixels changed before explicit replacement.");
        if(!ReferenceEquals(retainedPrefix,CapturePrefixPixels(prefixScratch,prefixInput))||
            !retainedPrefix.SequenceEqual(prefixInput))
            throw new InvalidOperationException("Prefix replacement did not reuse owned storage.");
        var resizedPrefix=CapturePrefixPixels(prefixScratch,new Color32[3]);
        if(ReferenceEquals(retainedPrefix,resizedPrefix)||!retainedPrefix.SequenceEqual(prefixInput))
            throw new InvalidOperationException("Prefix resize changed retired storage.");
        return 10;
    }

    // Only immutable sources are prepared; no future script/VM state executes.
    public static void PrepareImages(IReadOnlyVfs vfs,IEnumerable<int> sourceIds)
    {
        _=DecodedImages.Count; // Establish own cache initialization before compilation.
        foreach(var sourceId in sourceIds)TryResolveImage(vfs,sourceId,out _);
        Kamidori.Runtime.BattleCodePreparation.PreparePresentation(typeof(Sys4RenderPreview));
        Sys4GlyphRasterizer.PrepareCode();
    }

    public static void PrepareBattleGlyphs(IReadOnlyVfs vfs,Sys4Vm vm)
    {
        var battle=Sys4ScriptParser.Parse(vfs.ReadAllBytes("BTL.BIN"));
        var characters=Kamidori.Runtime.Sys4BattleMovieCatalog.CurrentBattleGlyphCharacters(vm,battle);
        foreach(var style in Kamidori.Runtime.Sys4BattleMovieCatalog.CurrentBattleFontStyles(vm,battle))
            Sys4GlyphRasterizer.PrepareGlyphs(characters,style.Face,style.Size,style.Weight);
    }

    private static bool TryResolveImage(IReadOnlyVfs sourceVfs,int sourceId,out ResolvedImage resolved)
    {
        if(!ReferenceEquals(LastResolvedVfs,sourceVfs))
        {ResolvedImages.Clear();LastResolvedVfs=sourceVfs;}
        if(ResolvedImages.TryGetValue(sourceId,out resolved))return true;
        var entry=sourceVfs.ResolveNumeric(sourceId);
        var cacheKey=$"{entry.SourceKind}:{entry.LogicalId}:{entry.Length}";
        if(!DecodedImages.TryGetValue(cacheKey,out var image))
        {
            var decodeStart=CollectTimings?System.Diagnostics.Stopwatch.GetTimestamp():0;
            Texture2D decoded;
            try{decoded=AgfDecoder.Decode(entry.ReadAllBytes(),entry.LogicalId);}
            catch(ArgumentException){resolved=default;return false;}
            image=new CachedImage(decoded.width,decoded.height,decoded.GetPixels32());
            PixelProperties.GetValue(image.Pixels,AnalyzePixels);
            DecodedImages[cacheKey]=image;
            UnityEngine.Object.Destroy(decoded);
            if(CollectTimings)LastDecodeCosts.Add($"source{sourceId}:logical{entry.LogicalId}:dimensions{image.Width}x{image.Height}:ms{1000.0*(System.Diagnostics.Stopwatch.GetTimestamp()-decodeStart)/System.Diagnostics.Stopwatch.Frequency:0.###}");
        }
        resolved=new ResolvedImage(image,$"0x{sourceId:X}:{entry.LogicalId}:{entry.SourceKind}");
        ResolvedImages[sourceId]=resolved;return true;
    }

    public static Sys4RenderPreviewResult Compose(IReadOnlyVfs vfs, Sys4RenderState state, int width, int height,
        Sys4SceneEntityState? sceneEntities = null, Sys4FieldRenderState? fieldState = null,
        Color32[]? inheritedBackbuffer = null, Sys4TextState? textState = null,
        int textAnchorLayerId = -1, bool blacken = false,
        Func<Sys4LayerRecord, bool>? blackenLayer = null, Texture2D? presentationTarget = null)
    {
        var totalStart = CollectTimings ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
        using var pixelPins=Sys4NativePixelKernels.PinComposition();
        var glyphMissesBefore=CollectTimings?Sys4GlyphRasterizer.CacheMissCount:0;
        if (CollectTimings)
        {
            LastIdentityBlits = 0;
            LastAffineBlits = 0;
            LastLayerCosts.Clear();
            LastDecodeCosts.Clear();
            LastFieldReplayCosts.Clear();
            LastLayerKernelMilliseconds = 0;
            LastLayerTransformMilliseconds = 0;
            LastPrefixValidationMilliseconds = 0;
            LastPrefixCaptureMilliseconds = 0;
            LastMode7Milliseconds = 0;
        }
        var scratch=ComposeBuffers.GetValue(state,_=>new ComposeScratch());
        if(scratch.Width!=width||scratch.Height!=height)
        {scratch.Pixels=new Color32[checked(width*height)];scratch.Width=width;scratch.Height=height;}
        var output=scratch.Pixels;
        // Safety boundary is deliberately before VFS resolution and image decode.
        // VM state still advances normally; presentation cannot expose protected CGs.
        if (blacken)
        {
            for (var index = 0; index < output.Length; index++)
                output[index] = new Color32(0, 0, 0, 255);
            var black = PresentationTarget(presentationTarget,width,height);
            black.SetPixelData(output,0);
            black.Apply(false, false);
            return new Sys4RenderPreviewResult(black, 0, 0, Array.Empty<string>(),
                Array.Empty<string>(), Array.Empty<string>());
        }
        // FIELD commits its composed world before the scheduler hands ownership to SC2500.
        // The live layer table is then deliberately isolated, but the committed FIELD layers
        // remain the native scene underneath the scenario. Keep their view transform active.
        var hasFieldWorldContext = fieldState != null && HasFieldWorldContextForTest(state);
        var orderedLayers = state.Layers;
        var textureRecords = state.Textures;
        var renderSnapshots = state.RenderTargetSnapshots;
        var hasIncomingOverlay = false;
        foreach (var layer in orderedLayers)
        {
            if ((layer.NativeFlags & 1) == 0 || !state.TryGetTexture(layer.TextureId, out var record) ||
                record.SourceId == null)
                continue;
            if ((record.Width > 0 && record.Width < width) || (record.Height > 0 && record.Height < height))
            {
                hasIncomingOverlay = true;
                break;
            }
        }
        // Native drawing targets a persistent backbuffer. A layer release/load sequence does not
        // expose the paper-white clear color: only an explicit backbuffer clear invalidates prior
        // pixels. This also makes opaque full-frame CG replacement one atomic presented cut.
        // A caller-supplied inherited backbuffer is an immutable parent presentation
        // (TITLE while CONFIG owns live layers). Recompose those layers from that parent
        // on every revision; reusing the last composed result would apply translucent
        // dim/highlight layers repeatedly.
        if (inheritedBackbuffer != null && inheritedBackbuffer.Length == output.Length)
            CopyPixels(inheritedBackbuffer,0,output,0,output.Length);
        else if (!state.RequiresLayerRecomposition && Backbuffers.TryGetValue(state, out var previous) &&
            previous.ClearCount == state.BackbufferClearCount &&
            previous.CommitCount == state.BackbufferCommitCount &&
            previous.ContextRevision == state.PresentationContextRevision &&
            previous.FieldViewSetupCount == (fieldState?.ViewSetupCount ?? 0) &&
            previous.FieldNormalizedWriteCount == (fieldState?.NormalizedVectorWriteCount ?? 0) &&
            previous.FieldDirectWriteCount == (fieldState?.DirectVectorWriteCount ?? 0) &&
            previous.Image.Width == width && previous.Image.Height == height)
            CopyPixels(previous.Image.Pixels,0,output,0,output.Length);
        else
            // Current startup art uses partial alpha across its paper-white background.
            // White is provisional until native opcode 0x20E clear-color behavior is recovered.
            FillPixels(output,0,output.Length,state.RequiresLayerRecomposition?
                new Color32(0,0,0,255):new Color32(255,255,255,255));

        var textures = scratch.Textures;
        textures.Clear();
        var sources = new List<string>();
        var protectedOnlyTextureIds = new HashSet<int>();
        if (blackenLayer != null)
        {
            var allLayers = orderedLayers
                .Concat(renderSnapshots.SelectMany(snapshot => snapshot.Layers))
                .Concat(state.CommittedBackbufferSnapshot?.Layers ?? Array.Empty<Sys4LayerRecord>())
                .ToArray();
            foreach (var layer in allLayers.Where(blackenLayer))
                protectedOnlyTextureIds.Add(layer.TextureId);
            foreach (var layer in allLayers.Where(layer => !blackenLayer(layer)))
                protectedOnlyTextureIds.Remove(layer.TextureId);
        }
        void DecodeRecords(IEnumerable<Sys4TextureRecord> records, Dictionary<int, CachedImage> destination)
        {
            foreach (var record in records)
            {
                if(protectedOnlyTextureIds.Contains(record.Id))continue;
                if(record.NativeTargetPixels is { } targetPixels)
                {
                    destination[record.Id]=new CachedImage(record.Width,record.Height,NativeTargetImage(targetPixels));continue;
                }
                if(record.MoviePixels is { } movie)
                {
                    destination[record.Id]=new CachedImage(record.Width,record.Height,movie);continue;
                }
                if (record.SolidArgb is uint solid)
                {
                    var solidStart=CollectTimings?System.Diagnostics.Stopwatch.GetTimestamp():0;
                    var solidPixels = SolidImages.GetValue(record,texture=>CreateSolidPixels(texture,solid));
                    destination[record.Id] = new CachedImage(record.Width, record.Height, solidPixels);
                    if(CollectTimings)
                    {
                        var ms=1000.0*(System.Diagnostics.Stopwatch.GetTimestamp()-solidStart)/System.Diagnostics.Stopwatch.Frequency;
                        if(ms>0.05)LastDecodeCosts.Add($"solid{record.Id}:argb{solid:X8}:dimensions{record.Width}x{record.Height}:ms{ms:0.###}");
                    }
                    continue;
                }
                if (record.SourceId == null || protectedOnlyTextureIds.Contains(record.Id))
                    continue;
                if (!TryResolveImage(vfs, record.SourceId.Value, out var resolved))
                    continue;
                destination[record.Id] = resolved.Image;
                if (!sources.Contains(resolved.Provenance))
                    sources.Add(resolved.Provenance);
            }
        }
        foreach (var snapshot in renderSnapshots)
        {
            var targetTextures = new Dictionary<int, CachedImage>(textures);
            DecodeRecords(snapshot.Textures, targetTextures);
            var targetPixels = new Color32[checked(snapshot.Width * snapshot.Height)];
            FillPixels(targetPixels,0,targetPixels.Length,new Color32(0,0,0,255));
            foreach (var layer in snapshot.Layers)
            {
                if (blackenLayer?.Invoke(layer) == true)
                {
                    FillOpaqueBlack(targetPixels, snapshot.Width, snapshot.Height, layer);
                    continue;
                }
                if (!targetTextures.TryGetValue(layer.TextureId, out var source))
                    continue;
                BlitLayer(source, layer, targetPixels, snapshot.Width, snapshot.Height);
            }
            foreach (var command in snapshot.TextDrawCommands)
                Sys4GlyphRasterizer.Draw(targetPixels, snapshot.Width, snapshot.Height, command);
            textures[snapshot.TextureId] = new CachedImage(snapshot.Width, snapshot.Height, targetPixels);
        }
        var committedStart = CollectTimings ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
        if (!state.RequiresLayerRecomposition && state.CommittedBackbufferSnapshot is { } committed &&
            (!Backbuffers.TryGetValue(state, out var committedPrevious) ||
             committedPrevious.ClearCount != state.BackbufferClearCount ||
             committedPrevious.CommitCount != state.BackbufferCommitCount ||
             committedPrevious.ContextRevision != state.PresentationContextRevision ||
             committedPrevious.FieldViewSetupCount != (fieldState?.ViewSetupCount ?? 0) ||
             committedPrevious.FieldNormalizedWriteCount != (fieldState?.NormalizedVectorWriteCount ?? 0) ||
             committedPrevious.FieldDirectWriteCount != (fieldState?.DirectVectorWriteCount ?? 0)))
        {
            var committedTextures = new Dictionary<int, CachedImage>(textures);
            DecodeRecords(committed.Textures, committedTextures);
            for (var i = 0; i < output.Length; i++)
                output[i] = new Color32(0, 0, 0, 255);
            // Snapshots produced before ordered capture may still exist in restored contexts.
            // Render through native layer-ID order defensively.
            foreach (var layer in committed.Layers.OrderBy(layer => layer.LayerId))
            {
                if (blackenLayer?.Invoke(layer) == true)
                {
                    FillOpaqueBlack(output, width, height, layer);
                    continue;
                }
                if (!committedTextures.TryGetValue(layer.TextureId, out var source))
                    continue;
                var offsetX = layer.OffsetX;
                var offsetY = layer.OffsetY;
                var m11 = 1f;
                var m22 = 1f;
                var m12 = 0f;
                var m21 = 0f;
                var fieldTransformed = fieldState != null &&
                                       IsFieldWorldLayerForTest(hasFieldWorldContext, layer.LayerId) &&
                                       TryApplyFieldView(fieldState, offsetX, offsetY,
                                           ref offsetX, ref offsetY, ref m11, ref m22, ref m12, ref m21);
                BlitLayer(source, layer, output, width, height,
                    fieldTransformed ? offsetX : null, fieldTransformed ? offsetY : null,
                    fieldTransformed ? m11 : null, fieldTransformed ? m22 : null,
                    fieldTransformed ? m12 : null, fieldTransformed ? m21 : null);
            }
        }
        var committedEnd = CollectTimings ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
        var generalDecodeStart = CollectTimings ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
        DecodeRecords(textureRecords, textures);
        var generalDecodeEnd = CollectTimings ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
        var textCache = LastTextSurfaces;
        if (textCache != null && ReferenceEquals(textCache.RenderState, state) &&
            textCache.TextDrawRevision == state.TextDrawRevision &&
            textCache.TextureCreateCount == state.TextureCreateCount &&
            textCache.TextureLoadCount == state.TextureLoadCount &&
            textCache.TextureReleaseCount == state.TextureReleaseCount &&
            textCache.TextureSweepCount == state.TextureSweepCount &&
            textCache.ScenarioHandoffResetCount == state.ScenarioHandoffResetCount)
        {
            foreach (var surface in textCache.Surfaces)
                if(!state.TryGetTexture(surface.Key,out var record)||(record.MoviePixels==null&&record.NativeTargetPixels==null&&record.SolidArgb==null))textures[surface.Key] = surface.Value;
        }
        else
        {
            var textSurfaces = new Dictionary<int, CachedImage>();
            var commandsByLayer = state.TextDrawCommands
                .GroupBy(command => command.LayerId)
                .ToDictionary(group => group.Key, group => group.ToArray());
            foreach (var texture in textureRecords)
            {
                if (texture.SourceId != null || textures.ContainsKey(texture.Id) ||
                    !commandsByLayer.TryGetValue(texture.Id, out var commands) ||
                    texture.Width <= 0 || texture.Height <= 0)
                    continue;
                var retained=TextImages.GetValue(texture,_=>new CachedTextImage());
                if(retained.Image.Pixels!=null&&retained.Commands.SequenceEqual(commands))
                {
                    textures[texture.Id]=retained.Image;textSurfaces[texture.Id]=retained.Image;
                    continue;
                }
                var pixels = new Color32[checked(texture.Width * texture.Height)];
                var properties=new ImageProperties{HasAlphaBounds=true,Left=texture.Width,Top=texture.Height};
                foreach (var command in commands)
                {
                    Sys4GlyphRasterizer.Draw(pixels, texture.Width, texture.Height, command);
                    var bounds=Sys4GlyphRasterizer.LastDrawBounds;
                    if(bounds.Left>=bounds.Right||bounds.Top>=bounds.Bottom)continue;
                    properties.Left=Math.Min(properties.Left,bounds.Left);properties.Top=Math.Min(properties.Top,bounds.Top);
                    properties.Right=Math.Max(properties.Right,bounds.Right);properties.Bottom=Math.Max(properties.Bottom,bounds.Bottom);
                }
                PixelProperties.Add(pixels,properties);
                var image = new CachedImage(texture.Width, texture.Height, pixels);
                retained.Commands=commands;retained.Image=image;
                textures[texture.Id] = image;
                textSurfaces[texture.Id] = image;
            }
            LastTextSurfaces = new CachedTextSurfaces
            {
                RenderState = state,
                TextDrawRevision = state.TextDrawRevision,
                TextureCreateCount = state.TextureCreateCount,
                TextureLoadCount = state.TextureLoadCount,
                TextureReleaseCount = state.TextureReleaseCount,
                TextureSweepCount = state.TextureSweepCount,
                ScenarioHandoffResetCount = state.ScenarioHandoffResetCount,
                Surfaces = textSurfaces
            };
        }
        var textTextureEnd = CollectTimings ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
        HashSet<int>? fieldSurfaceIds = null;
        var fieldStart = CollectTimings ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
        if (fieldState != null)
        {
            foreach (var record in fieldState.Textures.Values)
            {
                if (protectedOnlyTextureIds.Contains(record.Slot))
                    continue;
                if(state.TryGetTexture(record.Slot,out var retainedTarget)&&retainedTarget.NativeTargetPixels!=null)
                    continue;
                if (!TryResolveImage(vfs, record.SourceId, out var resolved))
                    continue;
                textures[record.Slot] = resolved.Image;
                if (!sources.Contains(resolved.Provenance))
                    sources.Add(resolved.Provenance);
            }
            fieldSurfaceIds = new HashSet<int>(fieldState.Textures.Keys);
            var fieldMovieRevision=FieldUsesMoviePixels(state,fieldState)?state.MoviePixelRevision:0;
            var cacheable = renderSnapshots.Count == 0;
            var cached = LastFieldReplay;
            if (cacheable && cached != null &&
                cached.MoviePixelRevision==fieldMovieRevision&&
                cached.Width==width&&cached.Height==height&&
                ReferenceEquals(cached.FieldState, fieldState) &&
                ReferenceEquals(cached.RenderState, state) &&
                cached.OperationCount == fieldState.DrawOperations.Count &&
                cached.FieldTextureLoadCount == fieldState.TextureLoadCount &&
                cached.FieldColorKeyWriteCount == fieldState.TextureColorKeyWriteCount &&
                cached.FieldMaskDerivationCount == fieldState.TextureMaskDerivationCount &&
                cached.ResetCount == state.ResetCount &&
                cached.ScenarioHandoffResetCount == state.ScenarioHandoffResetCount&&
                FieldInputsMatch(fieldState,cached.Inputs,textures))
            {
                foreach (var surface in cached.Surfaces)
                    textures[surface.Key] = surface.Value;
                fieldSurfaceIds.UnionWith(cached.Surfaces.Keys);
            }
            else
            {
                var inputs=cacheable?new Dictionary<int,CachedImage>(textures):null;
                var written = ReplayFieldWithStaticPrefix(state,fieldState,textures,width,height,
                    cached!=null&&ReferenceEquals(cached.RenderState,state)&&ReferenceEquals(cached.FieldState,fieldState)
                        ?cached.Surfaces:null);
                fieldSurfaceIds.UnionWith(written);
                if (cacheable)
                {
                    var surfaces = new Dictionary<int, CachedImage>();
                    foreach (var id in written)
                        if (textures.TryGetValue(id, out var surface))
                            surfaces.Add(id, surface);
                    LastFieldReplay = new CachedFieldReplay
                    {
                        MoviePixelRevision=fieldMovieRevision,
                        TextDrawRevision=state.TextDrawRevision,
                        Inputs=inputs,
                        Width=width,Height=height,
                        FieldState = fieldState,
                        RenderState = state,
                        OperationCount = fieldState.DrawOperations.Count,
                        FieldTextureLoadCount = fieldState.TextureLoadCount,
                        FieldColorKeyWriteCount = fieldState.TextureColorKeyWriteCount,
                        FieldMaskDerivationCount = fieldState.TextureMaskDerivationCount,
                        TextureCreateCount = state.TextureCreateCount,
                        TextureLoadCount = state.TextureLoadCount,
                        TextureReleaseCount = state.TextureReleaseCount,
                        TextureSweepCount = state.TextureSweepCount,
                        ResetCount = state.ResetCount,
                        ScenarioHandoffResetCount = state.ScenarioHandoffResetCount,
                        Surfaces = surfaces
                    };
                }
            }
        }

        var fieldEnd = CollectTimings ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;

        var rendered = 0;
        var layerStart = CollectTimings ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
        var missing = 0;
        var missingLayers = new List<string>();
        var entityPositions = new List<LayerPosition>();
        var fieldPrefixEnabled = UseFieldPrefixCache && inheritedBackbuffer == null && blackenLayer == null &&
                                   state.RequiresLayerRecomposition &&
                                   renderSnapshots.Count == 0 &&
                                   fieldState != null && hasFieldWorldContext;
        var prefixValidationStart=CollectTimings?System.Diagnostics.Stopwatch.GetTimestamp():0;
        var cachedPrefix = fieldPrefixEnabled && LastFieldPrefix is { } prefix &&
                           ReferenceEquals(prefix.RenderState, state) &&
                           ReferenceEquals(prefix.FieldState, fieldState) &&
                           prefix.Signature.Matches(fieldState,orderedLayers,width,height)&&
                           FieldPrefixInputsMatch(orderedLayers,prefix.Inputs,textures)
            ? prefix : null;
        if(CollectTimings)LastPrefixValidationMilliseconds=1000.0*(System.Diagnostics.Stopwatch.GetTimestamp()-prefixValidationStart)/System.Diagnostics.Stopwatch.Frequency;
        var prefixFinished = false;
        foreach (var layer in orderedLayers)
        {
            if (fieldPrefixEnabled && !prefixFinished && layer.LayerId >= FieldPrefixBoundary)
            {
                var prefixCaptureStart=CollectTimings?System.Diagnostics.Stopwatch.GetTimestamp():0;
                if (cachedPrefix != null)
                {
                    CopyPixels(cachedPrefix.Pixels,0,output,0,output.Length);
                    rendered += cachedPrefix.Rendered;
                    missing += cachedPrefix.Missing;
                    missingLayers.AddRange(cachedPrefix.MissingLayers);
                    entityPositions.AddRange(cachedPrefix.EntityPositions);
                }
                else
                    LastFieldPrefix = new CachedFieldPrefix
                    {
                        RenderState = state, FieldState = fieldState!,
                        Signature = new FieldPrefixSignature(fieldState,orderedLayers,width,height),
                        Inputs=CaptureFieldPrefixInputs(orderedLayers,textures),
                        Pixels = CapturePrefixPixels(scratch,output), Rendered = rendered, Missing = missing,
                        MissingLayers = missingLayers.ToArray(), EntityPositions = entityPositions.ToArray()
                    };
                prefixFinished = true;
                if(CollectTimings)LastPrefixCaptureMilliseconds+=1000.0*(System.Diagnostics.Stopwatch.GetTimestamp()-prefixCaptureStart)/System.Diagnostics.Stopwatch.Frequency;
            }
            if (cachedPrefix != null && layer.LayerId < FieldPrefixBoundary)
                continue;
            if ((layer.NativeFlags & 1) == 0)
                continue;
            if (blackenLayer?.Invoke(layer) == true)
            {
                FillOpaqueBlack(output, width, height, layer);
                rendered++;
                continue;
            }
            if (!textures.TryGetValue(layer.TextureId, out var source))
            {
                missing++;
                if (missingLayers.Count < 80)
                    missingLayers.Add($"l{layer.LayerId}:t{layer.TextureId}:({layer.PresentationX},{layer.PresentationY},{layer.PresentationWidth},{layer.PresentationHeight})->({layer.OffsetX},{layer.OffsetY})");
                continue;
            }
            var ownsFieldView = fieldState != null && IsFieldWorldLayerForTest(hasFieldWorldContext, layer.LayerId);
            var transformStart=CollectTimings?System.Diagnostics.Stopwatch.GetTimestamp():0;
            var entityX = 0;
            var entityY = 0;
            var affine = default(Sys4EntityAffine2D);
            var hasOffset = !ownsFieldView && TryGetEntityLayerOffset(sceneEntities, layer, out entityX, out entityY);
            var hasAffine = !ownsFieldView && TryGetEntityLayerAffine(sceneEntities, layer, out affine);
            var offsetX = hasOffset ? entityX : layer.OffsetX;
            var offsetY = hasOffset ? entityY : layer.OffsetY;
            var m11 = hasAffine ? affine.M11 : 1f;
            var m22 = hasAffine ? affine.M22 : 1f;
            var m12 = hasAffine ? affine.M12 : 0f;
            var m21 = hasAffine ? affine.M21 : 0f;
            var fieldTransformed = ownsFieldView &&
                                   TryApplyFieldView(fieldState, offsetX, offsetY,
                                       ref offsetX, ref offsetY, ref m11, ref m22, ref m12, ref m21);
            var layerCostStart=CollectTimings?System.Diagnostics.Stopwatch.GetTimestamp():0;
            if(CollectTimings)LastLayerTransformMilliseconds+=1000.0*(layerCostStart-transformStart)/System.Diagnostics.Stopwatch.Frequency;
            BlitLayer(source, layer, output, width, height,
                hasOffset || fieldTransformed ? offsetX : null, hasOffset || fieldTransformed ? offsetY : null,
                hasAffine || fieldTransformed ? m11 : null, hasAffine || fieldTransformed ? m22 : null,
                hasAffine || fieldTransformed ? m12 : null, hasAffine || fieldTransformed ? m21 : null);
            if(CollectTimings)
            {
                var ms=1000.0*(System.Diagnostics.Stopwatch.GetTimestamp()-layerCostStart)/System.Diagnostics.Stopwatch.Frequency;
                LastLayerKernelMilliseconds+=ms;
                if(ms>0.05)
                {
                    var properties=BlendProperties(source,false);
                    LastLayerCosts.Add($"layer{layer.LayerId}:texture{layer.TextureId}:source{source.Width}x{source.Height}:rect{layer.PresentationX},{layer.PresentationY},{layer.PresentationWidth},{layer.PresentationHeight}:argb{layer.PresentationArgb:X8}:blend{layer.NativeField30}:matrix{m11},{m12},{m21},{m22}:opaque{properties?.Opaque}:uniform{properties?.Uniform}:ms{ms:0.###}");
                }
            }
            if (hasOffset || hasAffine || fieldTransformed)
                entityPositions.Add(new LayerPosition(layer.LayerId,layer.OffsetX,layer.OffsetY,offsetX,offsetY,m11,m12,m21,m22));
            rendered++;
        }
        if (fieldPrefixEnabled && !prefixFinished && cachedPrefix == null)
            LastFieldPrefix = new CachedFieldPrefix
            {
                RenderState = state, FieldState = fieldState!, Signature = new FieldPrefixSignature(fieldState,orderedLayers,width,height),
                Pixels = CapturePrefixPixels(scratch,output), Rendered = rendered, Missing = missing,
                Inputs=CaptureFieldPrefixInputs(orderedLayers,textures),
                MissingLayers = missingLayers.ToArray(), EntityPositions = entityPositions.ToArray()
            };

        var mode7Start=CollectTimings?System.Diagnostics.Stopwatch.GetTimestamp():0;
        DrawMode7TextBlock(output, width, height, state, textState, textAnchorLayerId);
        if(CollectTimings)LastMode7Milliseconds=1000.0*(System.Diagnostics.Stopwatch.GetTimestamp()-mode7Start)/System.Diagnostics.Stopwatch.Frequency;
        var layerEnd = CollectTimings ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;

        var uploadStart = CollectTimings ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
        var preview = PresentationTarget(presentationTarget,width,height);
        // PresentationTarget guarantees readable RGBA32 without mipmaps.
        // Copy the existing Color32 RGBA bytes without color conversion.
        preview.SetPixelData(output,0);
        preview.Apply(false, false);
        var uploadEnd = CollectTimings ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
        var hasVisibleExternalLayer = false;
        foreach (var layer in orderedLayers)
        {
            if ((layer.NativeFlags & 1) == 0 || (layer.PresentationArgb >> 24) == 0 ||
                !state.TryGetTexture(layer.TextureId, out var record) || record.SourceId == null)
                continue;
            hasVisibleExternalLayer = true;
            break;
        }
        if (hasVisibleExternalLayer || hasIncomingOverlay)
        {
            var retained=Backbuffers.GetValue(state,_=>new CachedBackbuffer());
            var pixels=retained.Image.Pixels;
            if(pixels==null||retained.Image.Width!=width||retained.Image.Height!=height)
                pixels=new Color32[output.Length];
            CopyPixels(output,0,pixels,0,output.Length);
            retained.ClearCount=state.BackbufferClearCount;retained.CommitCount=state.BackbufferCommitCount;
            retained.ContextRevision=state.PresentationContextRevision;
            retained.FieldViewSetupCount=fieldState?.ViewSetupCount??0;
            retained.FieldNormalizedWriteCount=fieldState?.NormalizedVectorWriteCount??0;
            retained.FieldDirectWriteCount=fieldState?.DirectVectorWriteCount??0;
            retained.Image=new CachedImage(width,height,pixels);
        }
        if (CollectTimings)
        {
            var divisor = 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            var totalEnd = System.Diagnostics.Stopwatch.GetTimestamp();
            LastTotalMilliseconds = (totalEnd - totalStart) * divisor;
            LastGlyphCacheMisses=Sys4GlyphRasterizer.CacheMissCount-glyphMissesBefore;
            LastFieldMilliseconds = (fieldEnd - fieldStart) * divisor;
            LastLayerMilliseconds = (layerEnd - layerStart) * divisor;
            LastCommittedMilliseconds = (committedEnd - committedStart) * divisor;
            LastUploadMilliseconds = (uploadEnd - uploadStart) * divisor;
            LastBeforeFieldMilliseconds = (fieldStart - totalStart) * divisor;
            LastAfterLayersMilliseconds = (totalEnd - layerEnd) * divisor;
            LastGeneralDecodeMilliseconds = (generalDecodeEnd - generalDecodeStart) * divisor;
            LastTextTextureMilliseconds = (textTextureEnd - generalDecodeEnd) * divisor;
        }
        return new Sys4RenderPreviewResult(preview, rendered, missing, sources,new PositionStrings(entityPositions.ToArray()),
            missingLayers);
    }

    private static Color32[] CapturePrefixPixels(ComposeScratch scratch,Color32[] output)
    {
        // Only the current private prefix retains this storage. Its prior pixels
        // have been consumed before replacement; public snapshots never alias it.
        if(scratch.PrefixPixels.Length!=output.Length)scratch.PrefixPixels=new Color32[output.Length];
        CopyPixels(output,0,scratch.PrefixPixels,0,output.Length);
        return scratch.PrefixPixels;
    }

    // Explicit ownership: only display callers opt in. Snapshot callers receive
    // a new independent texture. Always upload the completed frame atomically.
    private static Texture2D PresentationTarget(Texture2D? target,int width,int height)
    {
        if(target!=null&&target.width==width&&target.height==height&&target.format==TextureFormat.RGBA32&&target.isReadable)
            return target;
        return new Texture2D(width,height,TextureFormat.RGBA32,false,false)
        {name="SYS4 VM render preview",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
    }

    private static void FillOpaqueBlack(Color32[] pixels, int width, int height, Sys4LayerRecord layer)
    {
        var left = Mathf.Clamp(layer.OffsetX, 0, width);
        var right = Mathf.Clamp(layer.OffsetX + Math.Max(0, layer.PresentationWidth), 0, width);
        var top = Mathf.Clamp(layer.OffsetY, 0, height);
        var bottom = Mathf.Clamp(layer.OffsetY + Math.Max(0, layer.PresentationHeight), 0, height);
        for (var y = top; y < bottom; y++)
        for (var x = left; x < right; x++)
            pixels[(height - 1 - y) * width + x] = new Color32(0, 0, 0, 255);
    }

    private static void DrawMode7TextBlock(Color32[] output, int width, int height,
        Sys4RenderState state, Sys4TextState? textState, int anchorLayerId)
    {
        if (textState == null || textState.CurrentMode != 7 || anchorLayerId < 0 ||
            !state.TryGetLayer(anchorLayerId, out var anchor) || textState.CurrentBlockTextRuns.Count == 0)
            return;

        // CONFIG2's recovered layer 0x116E8 is the authored preview-window interior at
        // (0x289,0x17D). The original 1280x720 parity capture measures the AGE text origin
        // at logical inset (24,18); subsequent baseline distance is the script's 22px font
        // plus opcode 0x08B value 10. These values are evidence, not host-layout guesses.
        const int measuredInsetX = 24;
        const int measuredInsetY = 18;
        // Rasterize into a staged frame, then copy only pixels inside the authored
        // preview-window layer. Native message rendering is clipped by that window;
        // without this, long text can overwrite adjacent CONFIG controls.
        var staged = (Color32[])output.Clone();
        var mainX = anchor.OffsetX + measuredInsetX;
        var mainY = anchor.OffsetY + measuredInsetY;
        var lines = textState.CurrentBlockText.Split('\n');
        var furigana = textState.CurrentBlockFuriganaRuns.FirstOrDefault();
        var firstLine = (furigana?.BaseText ?? "") + (lines.Length > 0 ? lines[0] : "");
        var main = MakeBlockCommand(mainX, mainY, firstLine, textState.FontSize, textState);
        Sys4GlyphRasterizer.Draw(staged, width, height, main);

        if (furigana != null && !string.IsNullOrEmpty(furigana.Reading))
        {
            var smallSize = textState.SecondaryFontSize > 0 ? textState.SecondaryFontSize : textState.FontSize;
            var baseWidth = Sys4GlyphRasterizer.MeasureAdvance(furigana.BaseText, textState.FontSize,
                textState.FontFace, textState.FontWeight);
            var readingWidth = Sys4GlyphRasterizer.MeasureAdvance(furigana.Reading, smallSize,
                textState.FontFace, textState.FontWeight);
            var readingX = mainX + Math.Max(0, (baseWidth - readingWidth) / 2);
            var readingY = mainY - smallSize - 2;
            Sys4GlyphRasterizer.Draw(staged, width, height,
                MakeBlockCommand(readingX, readingY, furigana.Reading, smallSize, textState));
        }

        var lineAdvance = Math.Abs(textState.FontSize) + Math.Max(0, textState.NativeField564);
        for (var index = 1; index < lines.Length; index++)
        {
            if (string.IsNullOrEmpty(lines[index]))
                continue;
            Sys4GlyphRasterizer.Draw(staged, width, height,
                MakeBlockCommand(mainX, mainY + lineAdvance * index, lines[index],
                    textState.FontSize, textState));
        }

        var left = Math.Max(0, anchor.OffsetX);
        var top = Math.Max(0, anchor.OffsetY);
        var right = Math.Min(width, anchor.OffsetX + anchor.Width);
        var bottom = Math.Min(height, anchor.OffsetY + anchor.Height);
        for (var y = top; y < bottom; y++)
        for (var x = left; x < right; x++)
        {
            var index = (height - y - 1) * width + x;
            output[index] = staged[index];
        }
    }

    private static Sys4TextDrawCommand MakeBlockCommand(int x, int y, string text, int fontSize,
        Sys4TextState state) => new(0, x, y, text, false, 0, 0, 0, fontSize, state.FontFace,
        state.PrimaryColorBgr, state.SecondaryColorBgr, state.LayoutFirst, state.LayoutSecond,
        state.FontWeight, state.NativeField55C);

    internal static int VerifyFieldReplayCacheForTest(Sys4RenderState state,Sys4FieldRenderState field)
    {
        var cached=LastFieldReplay;
        if(cached==null||!ReferenceEquals(cached.RenderState,state)||!ReferenceEquals(cached.FieldState,field))return 0;
        var inputs=new Dictionary<int,CachedImage>(cached.Inputs);
        var written=ReplayFieldDrawOperations(field.DrawOperations,inputs,cached.Width,cached.Height);
        if(written.Count!=cached.Surfaces.Count)throw new InvalidOperationException("FIELD cache target set differs.");
        foreach(var id in written)
            if(!cached.Surfaces.TryGetValue(id,out var expected)||!inputs[id].Pixels.SequenceEqual(expected.Pixels))
                throw new InvalidOperationException("FIELD cache differs from fresh draw replay.");
        return written.Count;
    }

    internal static int VerifyTextBoundsForTest(Sys4RenderState state)
    {
        var cache=LastTextSurfaces;
        if(cache==null||!ReferenceEquals(cache.RenderState,state))return 0;
        var count=0;
        foreach(var image in cache.Surfaces.Values)
        {
            if(!PixelProperties.TryGetValue(image.Pixels,out var properties)||!properties.HasAlphaBounds)
                throw new InvalidOperationException("Text alpha bounds missing.");
            for(var y=0;y<image.Height;y++)
            for(var x=0;x<image.Width;x++)
                if((x<properties.Left||x>=properties.Right||y<properties.Top||y>=properties.Bottom)&&
                    image.Pixels[(image.Height-y-1)*image.Width+x].a!=0)
                    throw new InvalidOperationException("Text clipping would omit a nontransparent pixel.");
            count++;
        }
        return count;
    }

    internal static int VerifyTextSurfaceCacheForTest(Sys4RenderState state)
    {
        var cache=LastTextSurfaces;
        if(cache==null||!ReferenceEquals(cache.RenderState,state))return 0;
        var commands=state.TextDrawCommands.GroupBy(command=>command.LayerId)
            .ToDictionary(group=>group.Key,group=>group.ToArray());
        foreach(var pair in cache.Surfaces)
        {
            var image=pair.Value;var fresh=new Color32[image.Pixels.Length];
            foreach(var command in commands[pair.Key])Sys4GlyphRasterizer.Draw(fresh,image.Width,image.Height,command);
            if(!fresh.SequenceEqual(image.Pixels))
                throw new InvalidOperationException("Text surface cache differs from complete fresh rasterization.");
        }
        return cache.Surfaces.Count;
    }

    private static bool FieldInputsMatch(Sys4FieldRenderState field,Dictionary<int,CachedImage> previous,
        Dictionary<int,CachedImage> current)
    {
        foreach(var sourceId in IndexFieldOperations(field).Sources)
        {
            var had=previous.TryGetValue(sourceId,out var before);
            var has=current.TryGetValue(sourceId,out var after);
            if(had!=has||has&&(!ReferenceEquals(before.PixelIdentity,after.PixelIdentity)||
                before.Width!=after.Width||before.Height!=after.Height))return false;
        }
        return true;
    }

    private static HashSet<int> ReplayFieldDrawOperations(IReadOnlyList<Sys4FieldDrawOperation> operations,
        Dictionary<int, CachedImage> surfaces, int defaultWidth, int defaultHeight,
        Dictionary<int,CachedImage> retired=null,int start=0,int end=-1,bool usePool=false)
    {
        var replayStart=CollectTimings?System.Diagnostics.Stopwatch.GetTimestamp():0;
        var newBytes=0L;var reusedBuffers=0;
        var protectedBuffers=usePool?ProtectedFieldBuffers(surfaces):null;
        var writable = new HashSet<int>();
        // Writable arrays are private to this replay. Keep intermediate metadata
        // here instead of repeatedly allocating weak-table entries for each draw.
        var workingProperties=new Dictionary<Color32[],ImageProperties>();
        Color32[] TargetPixels(int id,int width,int height)
        {
            if(!usePool&&retired!=null&&retired.TryGetValue(id,out var old)&&old.Width==width&&old.Height==height&&
                !surfaces.Values.Any(image=>ReferenceEquals(image.PixelIdentity,old.PixelIdentity)))
            {
                if(LastFieldPrefix!=null&&LastFieldPrefix.Inputs.Values.Any(image=>ReferenceEquals(image.PixelIdentity,old.PixelIdentity)))
                    LastFieldPrefix=null;
                PixelProperties.Remove(old.Pixels);
                reusedBuffers++;
                return old.Pixels;
            }
            if(usePool)
            {
                var buffer=FieldPixels(width,height,protectedBuffers!,out var allocated);
                if(allocated)newBytes+=(long)width*height*4;else reusedBuffers++;
                return buffer;
            }
            newBytes+=(long)width*height*4;
            return new Color32[checked(width*height)];
        }
        CachedImage WritableSurface(int id)
        {
            if (surfaces.TryGetValue(id, out var existing))
            {
                if (writable.Add(id))
                {
                    var pixels=TargetPixels(id,existing.Width,existing.Height);
                    CopyPixels(existing.Pixels,0,pixels,0,pixels.Length);
                    existing = new CachedImage(existing.Width, existing.Height,pixels);
                    workingProperties[pixels]=FieldProperties(surfaces[id],workingProperties);
                    surfaces[id] = existing;
                }
                return existing;
            }
            var cleared=TargetPixels(id,defaultWidth,defaultHeight);
            Array.Clear(cleared,0,cleared.Length);
            var created = new CachedImage(defaultWidth,defaultHeight,cleared);
            writable.Add(id);
            surfaces[id] = created;
            workingProperties[cleared]=new ImageProperties{Uniform=true,HasAlphaBounds=true,
                Left=defaultWidth,Top=defaultHeight};
            return created;
        }

        if(end<0)end=operations.Count;
        for(var operationIndex=start;operationIndex<end;operationIndex++)
        {
            var operation=operations[operationIndex];
            if (operation.Rectangle is { } rectangle)
            {
                var destination = WritableSurface(rectangle.Target);
                FillFieldRectangle(destination, rectangle,workingProperties);
                surfaces[rectangle.Target] = destination;
                continue;
            }
            if (operation.Blit is not { } blit || !surfaces.TryGetValue(blit.Source, out var source))
                continue;
            var target = WritableSurface(blit.Destination);
            BlitFieldSurface(source, target, blit,workingProperties);
            surfaces[blit.Destination] = target;
        }
        foreach(var pair in workingProperties)
        {
            PixelProperties.Remove(pair.Key);
            if(pair.Value!=null)PixelProperties.Add(pair.Key,pair.Value);
        }
        if(CollectTimings)
        {
            var ms=1000.0*(System.Diagnostics.Stopwatch.GetTimestamp()-replayStart)/System.Diagnostics.Stopwatch.Frequency;
            if(ms>0.1)LastFieldReplayCosts.Add($"operations{start}/{end}:targets{writable.Count}:new_bytes{newBytes}:reused_buffers{reusedBuffers}:ms{ms:0.###}");
        }
        return writable;
    }

    private static HashSet<int> ReplayFieldWithStaticPrefix(Sys4RenderState render,Sys4FieldRenderState field,
        Dictionary<int,CachedImage> surfaces,int width,int height,Dictionary<int,CachedImage> retired=null)
    {
        // A target's initial pixels are also an input, even for partial rectangle writes.
        // Stop before any operation touches a current movie payload. All earlier
        // inputs must match exactly; the suffix always runs in original order.
        var movieIds=new HashSet<int>(surfaces.Where(pair=>pair.Value.MoviePixels!=null).Select(pair=>pair.Key));
        var operationIndex=IndexFieldOperations(field);
        var end=field.DrawOperations.Count;
        foreach(var id in movieIds)
            if(operationIndex.FirstTouch.TryGetValue(id,out var first))end=Math.Min(end,first);
        var cached=LastStaticFieldReplay;
        var reuse=cached!=null&&ReferenceEquals(cached.Field,field)&&ReferenceEquals(cached.Render,render)&&
            cached.Width==width&&cached.Height==height&&cached.Count<=end;
        if(CollectTimings)LastStaticFieldReuse=reuse?"matched-owner":$"owner-or-count:cached{cached!=null}:render{ReferenceEquals(cached?.Render,render)}:field{ReferenceEquals(cached?.Field,field)}:count{cached?.Count}/{end}";
        if(reuse)
            foreach(var id in cached.Dependencies)
            {
                var had=cached.Inputs.TryGetValue(id,out var before);var has=surfaces.TryGetValue(id,out var after);
                if(had!=has||has&&(!ReferenceEquals(before.PixelIdentity,after.PixelIdentity)||
                    before.Width!=after.Width||before.Height!=after.Height))
                {
                    if(CollectTimings)LastStaticFieldReuse=$"input{id}:presence{had}/{has}:dimensions{before.Width}x{before.Height}/{after.Width}x{after.Height}";
                    reuse=false;break;
                }
            }
        var inputs=new Dictionary<int,CachedImage>(surfaces);
        var written=reuse?new HashSet<int>(cached.Surfaces.Keys):new HashSet<int>();
        if(reuse)foreach(var pair in cached.Surfaces)surfaces[pair.Key]=pair.Value;
        var start=reuse?cached.Count:0;
        if(start<end)
            written.UnionWith(ReplayFieldDrawOperations(field.DrawOperations,surfaces,width,height,start:start,end:end,usePool:true));
        if(!reuse||start!=end)
        {
            var dependencies=new HashSet<int>();
            foreach(var touch in operationIndex.FirstTouch)
                if(touch.Value<end)dependencies.Add(touch.Key);
            LastStaticFieldReplay=new StaticFieldReplay{Field=field,Render=render,Count=end,Width=width,Height=height,
                Reset=render.ResetCount,Handoff=render.ScenarioHandoffResetCount,Dependencies=dependencies,
                Inputs=inputs.Where(pair=>dependencies.Contains(pair.Key)).ToDictionary(pair=>pair.Key,pair=>pair.Value),
                Surfaces=written.ToDictionary(id=>id,id=>surfaces[id])};
        }
        LastStaticFieldOperations=end;
        written.UnionWith(ReplayFieldDrawOperations(field.DrawOperations,surfaces,width,height,retired,start:end,usePool:true));
        return written;
    }

    internal static int VerifyStaticFieldPrefixForTest()
    {
        var previous=LastStaticFieldReplay;
        var previousTestRetained=TestRetainedStaticFieldReplay;
        TestRetainedStaticFieldReplay=previous;
        var previousCount=LastStaticFieldOperations;
        try
        {
        var render=new Sys4RenderState();var field=new Sys4FieldRenderState();
        var basePixels=new Color32[35];
        for(var n=0;n<basePixels.Length;n++)basePixels[n]=new Color32((byte)(n*7),(byte)n,98,(byte)(n*5));
        var initial=new Dictionary<int,CachedImage>{{0,new CachedImage(7,5,basePixels)}};
        field.SubmitRectangle(1,0,0,7,5,255,0x123456);
        field.SubmitBlit(0,1,0,0,7,5,0,0);
        field.SubmitBlit(1,2,0,0,7,5,0,0);
        void Compare()
        {
            var full=new Dictionary<int,CachedImage>(initial);var cached=new Dictionary<int,CachedImage>(initial);
            var expected=ReplayFieldDrawOperations(field.DrawOperations,full,7,5);
            var actual=ReplayFieldWithStaticPrefix(render,field,cached,7,5);
            if(!expected.SetEquals(actual)||full.Count!=cached.Count)
                throw new InvalidOperationException("Static FIELD prefix changed surface ownership.");
            foreach(var pair in full)
                if(!cached.TryGetValue(pair.Key,out var result)||pair.Value.Width!=result.Width||
                    pair.Value.Height!=result.Height||!pair.Value.Pixels.SequenceEqual(result.Pixels))
                    throw new InvalidOperationException("Static FIELD prefix differs from full draw replay.");
        }
        Compare();
        var retained=LastStaticFieldReplay.Surfaces.ToDictionary(pair=>pair.Key,pair=>(Color32[])pair.Value.Pixels.Clone());
        var blocked=ProtectedFieldBuffers(initial);
        var firstBorrow=FieldPixels(7,5,blocked,out _);
        var secondBorrow=FieldPixels(7,5,blocked,out _);
        if(ReferenceEquals(firstBorrow,secondBorrow)||LastStaticFieldReplay.Surfaces.Values.Any(image=>
            ReferenceEquals(image.PixelIdentity,firstBorrow)||ReferenceEquals(image.PixelIdentity,secondBorrow)))
            throw new InvalidOperationException("FIELD pool borrowed a retained or already borrowed buffer.");
        Array.Fill(firstBorrow,new Color32(1,2,3,4));Array.Fill(secondBorrow,new Color32(5,6,7,8));
        foreach(var pair in retained)
            if(!pair.Value.SequenceEqual(LastStaticFieldReplay.Surfaces[pair.Key].Pixels))
                throw new InvalidOperationException("FIELD pool mutated a retained surface.");
        render.ResetBatch();Compare();
        render.PrepareScenarioSceneHandoff();Compare();
        field.SubmitRectangle(2,2,1,3,2,113,0x789abc);Compare();
        var rgba=new byte[35*4];
        for(var n=0;n<35;n++){rgba[n*4]=(byte)n;rgba[n*4+1]=44;rgba[n*4+2]=171;rgba[n*4+3]=(byte)(n*7);}
        initial[3]=new CachedImage(7,5,new Sys4MovieSurfacePixels(rgba));
        field.SubmitBlit(3,2,0,0,7,5,0,0);Compare();
        rgba[7]=255;initial[3]=new CachedImage(7,5,new Sys4MovieSurfacePixels(rgba));Compare();
        initial[0]=new CachedImage(7,5,(Color32[])basePixels.Clone());Compare();
        initial.Remove(0);Compare();
        initial[0]=new CachedImage(5,7,(Color32[])basePixels.Clone());Compare();
        field.SubmitBlit(2,2,0,0,5,3,1,1);Compare();
        field.SubmitRectangle(3,0,0,2,2,57,0x654321);Compare();
        return 13;
        }
        finally{LastStaticFieldReplay=previous;TestRetainedStaticFieldReplay=previousTestRetained;LastStaticFieldOperations=previousCount;}
    }

    internal static bool TryApplyFieldViewForTest(Sys4FieldRenderState state, int sourceX, int sourceY,
        ref int destinationX, ref int destinationY, ref float m11, ref float m22,
        ref float m12, ref float m21) =>
        TryApplyFieldView(state, sourceX, sourceY, ref destinationX, ref destinationY,
            ref m11, ref m22, ref m12, ref m21);

    internal static bool IsFieldWorldLayerForTest(bool hasFieldWorldContext, int layerId) =>
        hasFieldWorldContext && layerId < 50000;

    internal static bool HasFieldWorldContextForTest(Sys4RenderState state)
    {
        static bool IsWorldLayer(Sys4LayerRecord layer) =>
            layer.LayerId >= 2500 && layer.LayerId < 50000 && layer.PresentationWidth > 0 && layer.PresentationHeight > 0;
        foreach (var layer in state.Layers)
        {
            if (IsWorldLayer(layer))
                return true;
        }
        if (state.CommittedBackbufferSnapshot is { } committed)
        {
            foreach (var layer in committed.Layers)
            {
                if (IsWorldLayer(layer))
                    return true;
            }
        }
        return false;
    }

    private static bool TryApplyFieldView(Sys4FieldRenderState state, int sourceX, int sourceY,
        ref int destinationX, ref int destinationY, ref float m11, ref float m22,
        ref float m12, ref float m21)
    {
        if (state.ViewSetupCount == 0 || state.NormalizedVectorWriteCount == 0)
            return false;
        var pivotX = BitConverter.Int32BitsToSingle(state.ViewXRaw);
        var pivotY = BitConverter.Int32BitsToSingle(state.ViewYRaw);
        var scaleX = BitConverter.Int32BitsToSingle(state.NormalizedXRaw);
        var scaleY = BitConverter.Int32BitsToSingle(state.NormalizedYRaw);
        var translationX = BitConverter.Int32BitsToSingle(state.DirectXRaw);
        var translationY = BitConverter.Int32BitsToSingle(state.DirectYRaw);
        if (!float.IsFinite(pivotX) || !float.IsFinite(pivotY) ||
            !float.IsFinite(scaleX) || !float.IsFinite(scaleY) ||
            !float.IsFinite(translationX) || !float.IsFinite(translationY) ||
            scaleX == 0f || scaleY == 0f)
            return false;
        destinationX = Mathf.RoundToInt(pivotX + (sourceX - pivotX) * scaleX + translationX);
        destinationY = Mathf.RoundToInt(pivotY + (sourceY - pivotY) * scaleY + translationY);
        m11 *= scaleX;
        m12 *= scaleY;
        m21 *= scaleX;
        m22 *= scaleY;
        return true;
    }

    private static readonly ImageProperties OpaqueFieldProperties=new ImageProperties{Opaque=true};
    private static ImageProperties ExtendFieldBounds(ImageProperties before,int left,int top,int right,int bottom)
    {
        if(before?.Opaque==true)return OpaqueFieldProperties;
        if(before?.HasAlphaBounds!=true)return null;
        if(left>=right||top>=bottom)return before;
        // Conservative union of prior nontransparent pixels and EVERY touched
        // destination pixel. This stays safe for self-blit traversal/propagation.
        return new ImageProperties{HasAlphaBounds=true,Left=Math.Min(before.Left,left),Top=Math.Min(before.Top,top),
            Right=Math.Max(before.Right,right),Bottom=Math.Max(before.Bottom,bottom)};
    }
    private static ImageProperties FieldProperties(CachedImage image,Dictionary<Color32[],ImageProperties> working,
        bool analyze=false)
    {
        if(image.MoviePixels==null&&working!=null&&working.TryGetValue(image.Pixels,out var properties))
        {
            if(properties==null&&analyze)working[image.Pixels]=properties=AnalyzePixels(image.Pixels);
            return properties;
        }
        return BlendProperties(image,false);
    }
    private static void SetFieldProperties(Color32[] pixels,ImageProperties properties,
        Dictionary<Color32[],ImageProperties> working)
    {
        if(working!=null){working[pixels]=properties;return;}
        PixelProperties.Remove(pixels);
        if(properties!=null)PixelProperties.Add(pixels,properties);
    }

    private static void FillFieldRectangle(CachedImage destination, Sys4FieldRectangleRecord rectangle,
        Dictionary<Color32[],ImageProperties> working=null)
    {
        var alpha = Math.Clamp(rectangle.Alpha, 0, 255);
        var color = new Color32((byte)(rectangle.Color >> 16), (byte)(rectangle.Color >> 8),
            (byte)rectangle.Color, (byte)alpha);
        var left=Math.Max(0,rectangle.Left);var right=Math.Min(destination.Width,rectangle.Right);
        if(alpha==0||left>=right)return;
        var before=FieldProperties(destination,working);
        if(!Sys4NativePixelKernels.TryFillRectangle(destination.Pixels,destination.Width,destination.Height,left,
            Math.Max(0,rectangle.Top),right,Math.Min(destination.Height,rectangle.Bottom),color))
        for (var topY = Math.Max(0, rectangle.Top); topY < Math.Min(destination.Height, rectangle.Bottom); topY++)
        {
            var start=(destination.Height-topY-1)*destination.Width+left;
            if(alpha==255)FillPixels(destination.Pixels,start,right-left,color);
            else for(var index=start;index<start+right-left;index++)Blend(destination.Pixels,index,color);
        }
        if(alpha==255&&left==0&&right==destination.Width&&rectangle.Top<=0&&rectangle.Bottom>=destination.Height)
            SetFieldProperties(destination.Pixels,new ImageProperties{Opaque=true,Uniform=true,Color=color},working);
        else SetFieldProperties(destination.Pixels,ExtendFieldBounds(before,left,Math.Max(0,rectangle.Top),
            right,Math.Min(destination.Height,rectangle.Bottom)),working);
    }

    private static void BlitFieldSurface(CachedImage source, CachedImage destination,
        Sys4FieldBlitRecord blit,Dictionary<Color32[],ImageProperties> working=null)
    {
        var width = Math.Min(blit.SourceRight - blit.SourceLeft,
            blit.DestinationRight - blit.DestinationLeft);
        var height = Math.Min(blit.SourceBottom - blit.SourceTop,
            blit.DestinationBottom - blit.DestinationTop);
        var firstColumn=Math.Max(0,Math.Max(-blit.SourceLeft,-blit.DestinationLeft));
        var lastColumn=Math.Min(width,Math.Min(source.Width-blit.SourceLeft,destination.Width-blit.DestinationLeft));
        var firstRow=Math.Max(0,Math.Max(-blit.SourceTop,-blit.DestinationTop));
        var lastRow=Math.Min(height,Math.Min(source.Height-blit.SourceTop,destination.Height-blit.DestinationTop));
        var sourceProperties=FieldProperties(source,working,true);
        var destinationProperties=FieldProperties(destination,working);
        var nextProperties=ExtendFieldBounds(destinationProperties,blit.DestinationLeft+firstColumn,
            blit.DestinationTop+firstRow,blit.DestinationLeft+lastColumn,blit.DestinationTop+lastRow);
        var alias=ReferenceEquals(source.PixelIdentity,destination.PixelIdentity);
        var opaqueCopy=source.MoviePixels==null&&sourceProperties?.Opaque==true&&!alias;
        // The identity kernel copies an opaque rectangle in one native call.
        // Row-by-row managed copies multiply bridge overhead across FIELD tiles.
        // Keep alias traversal and scalar fallback unchanged.
        if(!alias&&firstColumn<lastColumn&&firstRow<lastRow&&
            Sys4NativePixelKernels.TryBlit(source.NativePixels,source.Width,source.Height,destination.Pixels,
                destination.Width,destination.Height,blit.SourceLeft,blit.SourceTop,
                blit.DestinationLeft,blit.DestinationTop,blit.DestinationLeft+firstColumn,
                blit.DestinationTop+firstRow,blit.DestinationLeft+lastColumn,blit.DestinationTop+lastRow,
                0xffffffff,0,sourceProperties?.Opaque==true,sourceProperties?.Uniform==true))
        {
            SetFieldProperties(destination.Pixels,nextProperties,working);
            return;
        }
        for (var row = firstRow; row < lastRow; row++)
        {
            var sourceRow=(source.Height-blit.SourceTop-row-1)*source.Width+blit.SourceLeft;
            var destinationRow=(destination.Height-blit.DestinationTop-row-1)*destination.Width+blit.DestinationLeft;
            if(firstColumn>=lastColumn)continue;
            if(opaqueCopy)CopyPixels(source.Pixels,sourceRow+firstColumn,destination.Pixels,
                destinationRow+firstColumn,lastColumn-firstColumn);
            else for(var column=firstColumn;column<lastColumn;column++)
                    Blend(destination.Pixels,destinationRow+column,source.Pixels[sourceRow+column]);
        }
        SetFieldProperties(destination.Pixels,nextProperties,working);
    }

    internal static int VerifyFieldBoundsForTest()
    {
        const int width=11,height=9;
        var random=new System.Random(0xC3F1); // reproducible synthetic clipping/alias fixture
        for(var fixture=0;fixture<256;fixture++)
        {
            var pixels=new Color32[width*height];var image=new CachedImage(width,height,pixels);
            var working=new Dictionary<Color32[],ImageProperties>{{pixels,new ImageProperties{
                Uniform=true,HasAlphaBounds=true,Left=width,Top=height}}};
            for(var operation=0;operation<8;operation++)
            {
                var left=random.Next(-3,width+2);var top=random.Next(-3,height+2);
                var right=left+random.Next(1,8);var bottom=top+random.Next(1,7);
                if(operation%2==0)
                    FillFieldRectangle(image,new Sys4FieldRectangleRecord(1,left,top,right,bottom,
                        operation==0?0:random.Next(1,256),0x123456),working);
                else
                {
                    var sourcePixels=new Color32[width*height];
                    for(var index=0;index<sourcePixels.Length;index++)
                        sourcePixels[index]=new Color32((byte)index,39,171,(byte)(index*13));
                    var source=operation==7?image:new CachedImage(width,height,sourcePixels);
                    BlitFieldSurface(source,image,new Sys4FieldBlitRecord(0,1,left,top,right,bottom,
                        left+1,top-1,right+1,bottom-1),working);
                }
                var bounds=working[pixels];
                if(bounds?.HasAlphaBounds!=true)throw new InvalidOperationException("Cleared FIELD surface lost known bounds.");
                for(var y=0;y<height;y++)for(var x=0;x<width;x++)
                    if(pixels[(height-y-1)*width+x].a!=0&&
                        (x<bounds.Left||x>=bounds.Right||y<bounds.Top||y>=bounds.Bottom))
                        throw new InvalidOperationException("FIELD conservative bounds excluded a nontransparent pixel.");
            }
            SetFieldProperties(pixels,working[pixels],null);
            var render=new Sys4RenderState();render.CreateTexture(1,width,height,0);
            render.Draw(1,1,fixture%5-2,fixture%3-1,17,13,fixture%7-3,fixture%4-2);
            var layer=render.Layers[0];
            foreach(var scale in new[]{1f,0.8f,-0.8f})
                if(!BlitScaledForTest(pixels,width,height,layer,20,18,scale,scale).SequenceEqual(
                    BlitScaledForTest(pixels,width,height,layer,20,18,scale,scale,true)))
                    throw new InvalidOperationException("FIELD bounds changed clipped/affine presentation pixels.");
        }
        return 256;
    }

    internal static Color32[] BlitFieldForTest(Color32[] pixels,Color32[] background,int width,int height,
        Sys4FieldBlitRecord blit,bool alias,bool general)
    {
        var result=(Color32[])background.Clone();
        var source=alias?result:pixels;
        if(!general)
        {
            PixelProperties.GetValue(source,AnalyzePixels);
            PixelProperties.GetValue(result,AnalyzePixels);
            BlitFieldSurface(new CachedImage(width,height,source),new CachedImage(width,height,result),blit);
        }
        else
        {
            var copyWidth=Math.Min(blit.SourceRight-blit.SourceLeft,blit.DestinationRight-blit.DestinationLeft);
            var copyHeight=Math.Min(blit.SourceBottom-blit.SourceTop,blit.DestinationBottom-blit.DestinationTop);
            for(var row=0;row<copyHeight;row++)
            for(var column=0;column<copyWidth;column++)
            {
                var sx=blit.SourceLeft+column;var sy=blit.SourceTop+row;
                var dx=blit.DestinationLeft+column;var dy=blit.DestinationTop+row;
                if(sx<0||sx>=width||sy<0||sy>=height||dx<0||dx>=width||dy<0||dy>=height)continue;
                Blend(result,(height-dy-1)*width+dx,source[(height-sy-1)*width+sx]);
            }
        }
        return result;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Blend(Color32[] pixels, int index, Color32 source)
    {
        if (source.a == 0)
            return;
        if(source.a==255){pixels[index]=source;return;}
        var destination = pixels[index];
        var inverse = 255 - source.a;
        pixels[index] = new Color32(
            (byte)((source.r * source.a + destination.r * inverse) / 255),
            (byte)((source.g * source.a + destination.g * inverse) / 255),
            (byte)((source.b * source.a + destination.b * inverse) / 255), 255);
    }

    private static bool FieldUsesMoviePixels(Sys4RenderState state,Sys4FieldRenderState field)
    {
        foreach(var source in IndexFieldOperations(field).Sources)
            if(state.TryGetTexture(source,out var texture)&&texture.MoviePixels!=null)return true;
        return false;
    }

    private static Dictionary<int,CachedImage> CaptureFieldPrefixInputs(IReadOnlyList<Sys4LayerRecord> layers,
        Dictionary<int,CachedImage> textures)
    {
        var result=new Dictionary<int,CachedImage>();
        foreach(var layer in layers)
        {
            if(layer.LayerId>=FieldPrefixBoundary)break;
            if((layer.NativeFlags&1)!=0&&textures.TryGetValue(layer.TextureId,out var image))result[layer.TextureId]=image;
        }
        return result;
    }

    private static bool FieldPrefixInputsMatch(IReadOnlyList<Sys4LayerRecord> layers,
        Dictionary<int,CachedImage> previous,Dictionary<int,CachedImage> current)
    {
        foreach(var layer in layers)
        {
            if(layer.LayerId>=FieldPrefixBoundary)break;
            if((layer.NativeFlags&1)==0)continue;
            var had=previous.TryGetValue(layer.TextureId,out var before);
            var has=current.TryGetValue(layer.TextureId,out var after);
            if(had!=has||has&&(before.Width!=after.Width||before.Height!=after.Height||
                !ReferenceEquals(before.PixelIdentity,after.PixelIdentity)&&!SameSampleRegion(before,after,layer)))return false;
        }
        return true;
    }

    private static bool SameSampleRegion(CachedImage before,CachedImage after,Sys4LayerRecord layer)
    {
        // All valid identity/affine samples lie inside the authored source
        // rectangle. Compare that conservative region exactly, including alpha.
        // This allows an immutable replacement atlas to differ elsewhere.
        var left=(int)Math.Max(0L,layer.PresentationX);
        var right=(int)Math.Min(before.Width,(long)layer.PresentationX+layer.PresentationWidth);
        var top=(int)Math.Max(0L,layer.PresentationY);
        var bottom=(int)Math.Min(before.Height,(long)layer.PresentationY+layer.PresentationHeight);
        if(left>=right||top>=bottom)return true;
        var a=before.Pixels;var b=after.Pixels;
        for(var y=top;y<bottom;y++)
        {
            var start=(before.Height-y-1)*before.Width+left;
            if(!MemoryMarshal.AsBytes(a.AsSpan(start,right-left)).SequenceEqual(
                MemoryMarshal.AsBytes(b.AsSpan(start,right-left))))return false;
        }
        return true;
    }

    private sealed class FieldPrefixSignature
    {
        private readonly (int,int,bool,int,int,int,int,int,int,int,int,int) view;
        private readonly (int,int,int,int,int,int,int,int,uint,int,uint)[] keys;
        private static (int,int,bool,int,int,int,int,int,int,int,int,int) ViewKey(Sys4FieldRenderState field,int width,int height)=>
            (width,height,field.ViewSetupCount!=0&&field.NormalizedVectorWriteCount!=0,
                field.ViewXRaw,field.ViewYRaw,field.ViewZRaw,field.NormalizedXRaw,field.NormalizedYRaw,
                field.NormalizedZRaw,field.DirectXRaw,field.DirectYRaw,field.DirectZRaw);
        private static (int,int,int,int,int,int,int,int,uint,int,uint) LayerKey(Sys4LayerRecord layer)=>
            (layer.LayerId,layer.TextureId,layer.PresentationX,layer.PresentationY,
                layer.PresentationWidth,layer.PresentationHeight,layer.OffsetX,layer.OffsetY,
                layer.NativeFlags&1,layer.NativeField30,layer.PresentationArgb);
        internal FieldPrefixSignature(Sys4FieldRenderState field,IReadOnlyList<Sys4LayerRecord> layers,int width,int height)
        {
            view=ViewKey(field,width,height);
            var count=0;while(count<layers.Count&&layers[count].LayerId<FieldPrefixBoundary)count++;
            keys=new (int,int,int,int,int,int,int,int,uint,int,uint)[count];
            for(var index=0;index<count;index++)keys[index]=LayerKey(layers[index]);
        }
        internal bool Matches(Sys4FieldRenderState field,IReadOnlyList<Sys4LayerRecord> layers,int width,int height)
        {
            if(view!=ViewKey(field,width,height))return false;
            var index=0;
            for(;index<layers.Count&&layers[index].LayerId<FieldPrefixBoundary;index++)
                if(index>=keys.Length||keys[index]!=LayerKey(layers[index]))return false;
            return index==keys.Length;
        }
    }

    internal static int VerifyLayerPrefixSignatureForTest()
    {
        var render=new Sys4RenderState();
        var field=new Sys4FieldRenderState();
        field.ResetAndSetupView(0,0,250f,150f,0f);
        field.SetNormalizedVector(0.8f,0.8f,1f);
        field.SetDirectVector(262f,138f,0f);
        var before=new FieldPrefixSignature(field,render.Layers,1024,576);
        render.ResetBatch();
        if(!before.Matches(field,render.Layers,1024,576))throw new InvalidOperationException("Layer cache invalidated by unrelated batch counter.");
        field.SetNormalizedVector(0.8f,0.8f,1f);
        field.SetDirectVector(262f,138f,0f);
        if(!before.Matches(field,render.Layers,1024,576))throw new InvalidOperationException("Layer cache invalidated by equal effective transform.");
        field.SetDirectVector(263f,138f,0f);
        if(before.Matches(field,render.Layers,1024,576))throw new InvalidOperationException("Layer cache missed effective transform change.");
        if(new FieldPrefixSignature(field,render.Layers,1024,576).Matches(field,render.Layers,1025,576))
            throw new InvalidOperationException("Layer cache missed viewport change.");
        var pixels=new Color32[20*15];
        for(var n=0;n<pixels.Length;n++)pixels[n]=new Color32((byte)n,(byte)(n*3),(byte)(n*7),255);
        var replacement=(Color32[])pixels.Clone();
        var layer=new Sys4LayerRecord(1,1,3,2,8,5,4,3);
        var layers=new[]{layer};
        var layerSignature=new FieldPrefixSignature(field,layers,32,24);
        if(!layerSignature.Matches(field,layers,32,24))throw new InvalidOperationException("Equal typed layer key differs.");
        layer.X++;
        if(layerSignature.Matches(field,layers,32,24))throw new InvalidOperationException("Typed key missed source rectangle edit.");
        layer.X--;
        layer.NativeField30=1;
        if(layerSignature.Matches(field,layers,32,24))throw new InvalidOperationException("Typed key missed blend edit.");
        layer.NativeField30=0;
        var beforeImage=new CachedImage(20,15,pixels);
        replacement[(15-1)*20]=new Color32(9,8,7,1);
        var afterImage=new CachedImage(20,15,replacement);
        foreach(var scale in new[]{1f,0.8f,-0.8f})
        {
            if(!SameSampleRegion(beforeImage,afterImage,layer)||
                !BlitScaledForTest(pixels,20,15,layer,32,24,scale,scale,true).SequenceEqual(
                    BlitScaledForTest(replacement,20,15,layer,32,24,scale,scale,true)))
                throw new InvalidOperationException("Unsampled atlas edit changed cached composition.");
        }
        replacement[(15-4-1)*20+4]=new Color32(9,8,7,1);
        if(SameSampleRegion(beforeImage,afterImage,layer))
            throw new InvalidOperationException("Layer cache missed sampled RGBA edit.");
        return 11;
    }

    private static void BlitLayer(CachedImage texture, Sys4LayerRecord layer,
        Color32[] output, int outputWidth, int outputHeight, int? overrideOffsetX = null,
        int? overrideOffsetY = null, float? overrideM11 = null, float? overrideM22 = null,
        float? overrideM12 = null, float? overrideM21 = null,bool general=false)
    {
        if (layer.PresentationWidth <= 0 || layer.PresentationHeight <= 0)
            return;
        var offsetX = overrideOffsetX ?? layer.OffsetX;
        var offsetY = overrideOffsetY ?? layer.OffsetY;
        var m11 = overrideM11 ?? 1f;
        var m12 = overrideM12 ?? 0f;
        var m21 = overrideM21 ?? 0f;
        var m22 = overrideM22 ?? 1f;
        var determinant = m11 * m22 - m12 * m21;
        if (!float.IsFinite(m11) || !float.IsFinite(m12) || !float.IsFinite(m21) ||
            !float.IsFinite(m22) || !float.IsFinite(determinant) || Math.Abs(determinant) < 0.000001f)
            return;
        var cornerX1 = layer.PresentationWidth * m11;
        var cornerY1 = layer.PresentationWidth * m12;
        var cornerX2 = layer.PresentationHeight * m21;
        var cornerY2 = layer.PresentationHeight * m22;
        var cornerX3 = cornerX1 + cornerX2;
        var cornerY3 = cornerY1 + cornerY2;
        var destinationLeft = checked(offsetX + Mathf.FloorToInt(Math.Min(0f, Math.Min(cornerX1, Math.Min(cornerX2, cornerX3)))));
        var destinationTop = checked(offsetY + Mathf.FloorToInt(Math.Min(0f, Math.Min(cornerY1, Math.Min(cornerY2, cornerY3)))));
        var destinationRight = checked(offsetX + Mathf.CeilToInt(Math.Max(0f, Math.Max(cornerX1, Math.Max(cornerX2, cornerX3)))));
        var destinationBottom = checked(offsetY + Mathf.CeilToInt(Math.Max(0f, Math.Max(cornerY1, Math.Max(cornerY2, cornerY3)))));
        var left = Math.Max(0, destinationLeft);
        var right = Math.Min(outputWidth, destinationRight);
        var top = Math.Max(0, destinationTop);
        var bottom = Math.Min(outputHeight, destinationBottom);
        if(left>=right||top>=bottom)return;
        var argb = layer.PresentationArgb;
        var layerAlpha = (byte)(argb >> 24);
        if(layerAlpha==0)return;
        var tintRed = (byte)(argb >> 16);
        var tintGreen = (byte)(argb >> 8);
        var tintBlue = (byte)argb;

        if (m11 == 1f && m22 == 1f && m12 == 0f && m21 == 0f)
        {
            if (CollectTimings)
                LastIdentityBlits++;
            var untinted=layerAlpha==255&&tintRed==255&&tintGreen==255&&tintBlue==255;
            var opaqueUntinted = untinted&&layer.NativeField30!=1;
            var properties=BlendProperties(texture,general);
            if(properties?.HasAlphaBounds==true)
            {
                var clippedLeft=Math.Max(left,(long)offsetX+properties.Left-layer.PresentationX);
                var clippedRight=Math.Min(right,(long)offsetX+properties.Right-layer.PresentationX);
                var clippedTop=Math.Max(top,(long)offsetY+properties.Top-layer.PresentationY);
                var clippedBottom=Math.Min(bottom,(long)offsetY+properties.Bottom-layer.PresentationY);
                if(clippedLeft>=clippedRight||clippedTop>=clippedBottom)return;
                left=(int)clippedLeft;right=(int)clippedRight;top=(int)clippedTop;bottom=(int)clippedBottom;
            }
            if(!general&&Sys4NativePixelKernels.TryBlit(texture.NativePixels,texture.Width,texture.Height,output,
                outputWidth,outputHeight,layer.PresentationX,layer.PresentationY,offsetX,offsetY,
                left,top,right,bottom,argb,layer.NativeField30,properties?.Opaque==true,properties?.Uniform==true))return;
            if(properties!=null&&properties.Opaque&&untinted&&layer.NativeField30==1&&BitConverter.IsLittleEndian)
            {
                var clippedLeft=Math.Max(left,(long)offsetX-layer.PresentationX);
                var clippedRight=Math.Min(right,(long)offsetX+texture.Width-layer.PresentationX);
                if(clippedLeft>=clippedRight)return;
                var source=MemoryMarshal.Cast<Color32,uint>(texture.Pixels.AsSpan());
                var destination=MemoryMarshal.Cast<Color32,uint>(output.AsSpan());
                for(var topY=top;topY<bottom;topY++)
                {
                    var sy=layer.PresentationY+topY-offsetY;
                    if(sy<0||sy>=texture.Height)continue;
                    var si=(texture.Height-sy-1)*texture.Width+layer.PresentationX+(int)clippedLeft-offsetX;
                    var di=(outputHeight-topY-1)*outputWidth+(int)clippedLeft;
                    for(var count=(int)(clippedRight-clippedLeft);count>0;count--,si++,di++)
                    {
                        var s=source[si];var d=destination[di];
                        // Independent 8-bit lanes with carry masks saturate at255,
                        // exactly matching the general additive integer kernel.
                        var rb=(s&0x00ff00ffu)+(d&0x00ff00ffu);
                        var g=(s&0x0000ff00u)+(d&0x0000ff00u);
                        destination[di]=(rb&0x00ff00ffu)|((rb&0x01000100u)>>8)*255u|
                            (g&0x0000ff00u)|((g&0x00010000u)>>8)*255u|0xff000000u;
                    }
                }
                return;
            }
            if(properties!=null&&(properties.Uniform||properties.Opaque&&opaqueUntinted))
            {
                // Apply the same image/source clipping once for each row.
                var clippedLeft=Math.Max(left,(long)offsetX-layer.PresentationX);
                var clippedRight=Math.Min(right,(long)offsetX+texture.Width-layer.PresentationX);
                if(clippedLeft>=clippedRight)return;
                var color=properties.Color;
                var alpha=color.a*layerAlpha/255;
                var red=color.r*tintRed/255;var green=color.g*tintGreen/255;var blue=color.b*tintBlue/255;
                var uniformColor=new Color32((byte)red,(byte)green,(byte)blue,255);
                byte[] redMap=null,greenMap=null,blueMap=null;
                if(properties.Uniform&&alpha!=0&&!(alpha==255&&layer.NativeField30!=1)&&
                    !(properties.Opaque&&opaqueUntinted))
                {
                    redMap=UniformChannelMap(red,alpha,layer.NativeField30);
                    greenMap=green==red?redMap:UniformChannelMap(green,alpha,layer.NativeField30);
                    blueMap=blue==red?redMap:blue==green?greenMap:UniformChannelMap(blue,alpha,layer.NativeField30);
                }
                for(var topY=top;topY<bottom;topY++)
                {
                    var sourceTopY=layer.PresentationY+topY-offsetY;
                    if(sourceTopY<0||sourceTopY>=texture.Height)continue;
                    var outputRow=(outputHeight-topY-1)*outputWidth;
                    var destination=outputRow+(int)clippedLeft;
                    var count=(int)(clippedRight-clippedLeft);
                    if(properties.Opaque&&opaqueUntinted)
                        CopyPixels(texture.Pixels,(texture.Height-sourceTopY-1)*texture.Width+
                            layer.PresentationX+(int)clippedLeft-offsetX,output,destination,count);
                    else if(alpha!=0)
                    {
                        if(alpha==255&&layer.NativeField30!=1)FillPixels(output,destination,count,uniformColor);
                        else if(BitConverter.IsLittleEndian)
                        {
                            var packed=MemoryMarshal.Cast<Color32,uint>(output.AsSpan(destination,count));
                            for(var index=0;index<packed.Length;index++)
                            {
                                var pixel=packed[index];
                                packed[index]=redMap[pixel&255]|((uint)greenMap[(pixel>>8)&255]<<8)|
                                    ((uint)blueMap[(pixel>>16)&255]<<16)|0xff000000u;
                            }
                        }
                        else for(var index=destination;index<destination+count;index++)
                        {
                            var destinationPixel=output[index];
                            output[index]=new Color32(redMap[destinationPixel.r],greenMap[destinationPixel.g],
                                blueMap[destinationPixel.b],255);
                        }
                    }
                }
                return;
            }
            if(!general&&untinted&&BitConverter.IsLittleEndian)
            {
                var clippedLeft=Math.Max(left,(long)offsetX-layer.PresentationX);
                var clippedRight=Math.Min(right,(long)offsetX+texture.Width-layer.PresentationX);
                if(clippedLeft>=clippedRight)return;
                var source=MemoryMarshal.Cast<Color32,uint>(texture.Pixels.AsSpan());
                var destination=MemoryMarshal.Cast<Color32,uint>(output.AsSpan());
                for(var topY=top;topY<bottom;topY++)
                {
                    var sy=layer.PresentationY+topY-offsetY;
                    if(sy<0||sy>=texture.Height)continue;
                    var si=(texture.Height-sy-1)*texture.Width+layer.PresentationX+(int)clippedLeft-offsetX;
                    var di=(outputHeight-topY-1)*outputWidth+(int)clippedLeft;
                    for(var count=(int)(clippedRight-clippedLeft);count>0;count--,si++,di++)
                    {
                        var s=source[si];var alpha=s>>24;
                        if(alpha==0)continue;
                        if(alpha==255&&layer.NativeField30!=1){destination[di]=s;continue;}
                        var d=destination[di];
                        uint r,g,b;
                        if(layer.NativeField30==1)
                        {
                            r=Math.Min(255u,(d&255)+(s&255)*alpha/255);
                            g=Math.Min(255u,((d>>8)&255)+((s>>8)&255)*alpha/255);
                            b=Math.Min(255u,((d>>16)&255)+((s>>16)&255)*alpha/255);
                        }
                        else
                        {
                            var inverse=255-alpha;
                            r=((s&255)*alpha+(d&255)*inverse)/255;
                            g=(((s>>8)&255)*alpha+((d>>8)&255)*inverse)/255;
                            b=(((s>>16)&255)*alpha+((d>>16)&255)*inverse)/255;
                        }
                        destination[di]=r|(g<<8)|(b<<16)|0xff000000u;
                    }
                }
                return;
            }
            for (var topY = top; topY < bottom; topY++)
            {
                var sourceTopY = layer.PresentationY + topY - offsetY;
                if (sourceTopY < 0 || sourceTopY >= texture.Height)
                    continue;
                var outputRow = (outputHeight - topY - 1) * outputWidth;
                var sourceRow = (texture.Height - sourceTopY - 1) * texture.Width;
                for (var x = left; x < right; x++)
                {
                    var sourceX = layer.PresentationX + x - offsetX;
                    if (sourceX < 0 || sourceX >= texture.Width)
                        continue;
                    var pixel = texture.Pixels[sourceRow + sourceX];
                    if (pixel.a == 0)
                        continue;
                    var destinationIndex = outputRow + x;
                    if (opaqueUntinted && pixel.a == 255)
                    {
                        output[destinationIndex] = pixel;
                        continue;
                    }
                    var alpha = pixel.a * layerAlpha / 255;
                    if (alpha == 0)
                        continue;
                    var red = pixel.r * tintRed / 255;
                    var green = pixel.g * tintGreen / 255;
                    var blue = pixel.b * tintBlue / 255;
                    output[destinationIndex] = BlendLayerPixel(output[destinationIndex], red, green,
                        blue, alpha, layer.NativeField30);
                }
            }
            return;
        }
        if (m12 == 0f && m21 == 0f)
        {
            if (CollectTimings)
                LastAffineBlits++;
            var sourceXByColumn=SamplingAxis(texture.Width,layer.PresentationX,layer.PresentationWidth,
                offsetX,left,right,m22,determinant,general);
            var opaqueUntinted = layerAlpha == 255 && tintRed == 255 &&
                                 tintGreen == 255 && tintBlue == 255 && layer.NativeField30 != 1;
            var properties=BlendProperties(texture,general);
            var uniform=properties?.Uniform==true;
            var uniformAlpha=uniform?properties.Color.a*layerAlpha/255:0;
            if(uniform&&uniformAlpha==0)return;
            // Blended uniform surfaces previously used one managed lookup per
            // channel/pixel. The existing exact SIMD kernel handles those same
            // samples; direct opaque uniform fills keep their bulk-fill path.
            if(!general&&(!uniform||uniformAlpha!=255||layer.NativeField30==1)&&Sys4NativePixelKernels.Available)
            {
                var sourceYByRow=SamplingAxis(texture.Height,layer.PresentationY,layer.PresentationHeight,
                    offsetY,top,bottom,m11,determinant,false);
                if(Sys4NativePixelKernels.TryBlitMapped(texture.NativePixels,texture.Width,texture.Height,output,
                    outputWidth,outputHeight,sourceXByColumn,sourceYByRow,left,top,layer.PresentationArgb,layer.NativeField30))return;
            }
            var uniformRed=uniform?properties.Color.r*tintRed/255:0;
            var uniformGreen=uniform?properties.Color.g*tintGreen/255:0;
            var uniformBlue=uniform?properties.Color.b*tintBlue/255:0;
            if(uniform&&uniformAlpha==0)return;
            var validFirst=0;var validLast=sourceXByColumn.Length;
            if(uniform)
            {
                while(validFirst<validLast&&sourceXByColumn[validFirst]<0)validFirst++;
                while(validLast>validFirst&&sourceXByColumn[validLast-1]<0)validLast--;
            }
            var uniformColor=new Color32((byte)uniformRed,(byte)uniformGreen,(byte)uniformBlue,255);
            var uniformDirect=uniform&&uniformAlpha==255&&layer.NativeField30!=1;
            var redMap=uniform&&!uniformDirect?UniformChannelMap(uniformRed,uniformAlpha,layer.NativeField30):null;
            var greenMap=uniform&&!uniformDirect?UniformChannelMap(uniformGreen,uniformAlpha,layer.NativeField30):null;
            var blueMap=uniform&&!uniformDirect?UniformChannelMap(uniformBlue,uniformAlpha,layer.NativeField30):null;
            for (var topY = top; topY < bottom; topY++)
            {
                var destinationY = topY - offsetY;
                var sourceFloatY = destinationY * m11 / determinant;
                var sourceLocalY = Mathf.FloorToInt(sourceFloatY);
                if (sourceLocalY == layer.PresentationHeight && sourceFloatY <= layer.PresentationHeight + 0.0001f)
                    sourceLocalY--;
                if (sourceLocalY < 0 || sourceLocalY >= layer.PresentationHeight)
                    continue;
                var sourceTopY = layer.PresentationY + sourceLocalY;
                if (sourceTopY < 0 || sourceTopY >= texture.Height)
                    continue;
                var outputRow = (outputHeight - topY - 1) * outputWidth;
                var sourceRow = (texture.Height - sourceTopY - 1) * texture.Width;
                if(uniform)
                {
                    if(uniformDirect)FillPixels(output,outputRow+left+validFirst,validLast-validFirst,uniformColor);
                    else for(var x=left+validFirst;x<left+validLast;x++)
                    {
                        var index=outputRow+x;var pixel=output[index];
                        output[index]=new Color32(redMap[pixel.r],greenMap[pixel.g],blueMap[pixel.b],255);
                    }
                    continue;
                }
                for (var x = left; x < right; x++)
                {
                    var sourceX = sourceXByColumn[x - left];
                    if (sourceX < 0)
                        continue;
                    var pixel = texture.Pixels[sourceRow + sourceX];
                    if (pixel.a == 0)
                        continue;
                    var destinationIndex = outputRow + x;
                    if (opaqueUntinted && pixel.a == 255)
                    {
                        output[destinationIndex] = pixel;
                        continue;
                    }
                    var alpha = pixel.a * layerAlpha / 255;
                    if (alpha == 0)
                        continue;
                    var red = pixel.r * tintRed / 255;
                    var green = pixel.g * tintGreen / 255;
                    var blue = pixel.b * tintBlue / 255;
                    output[destinationIndex] = BlendLayerPixel(output[destinationIndex], red, green,
                        blue, alpha, layer.NativeField30);
                }
            }
            return;
        }
        if (CollectTimings)
            LastAffineBlits++;

        for (var topY = top; topY < bottom; topY++)
        {
            var outputY = outputHeight - topY - 1;
            for (var x = left; x < right; x++)
            {
                var destinationX = x - offsetX;
                var destinationY = topY - offsetY;
                var sourceFloatX = (destinationX * m22 - destinationY * m21) / determinant;
                var sourceFloatY = (destinationY * m11 - destinationX * m12) / determinant;
                var sourceLocalX = Mathf.FloorToInt(sourceFloatX);
                var sourceLocalY = Mathf.FloorToInt(sourceFloatY);
                if (sourceLocalX == layer.PresentationWidth && sourceFloatX <= layer.PresentationWidth + 0.0001f)
                    sourceLocalX--;
                if (sourceLocalY == layer.PresentationHeight && sourceFloatY <= layer.PresentationHeight + 0.0001f)
                    sourceLocalY--;
                if (sourceLocalX < 0 || sourceLocalX >= layer.PresentationWidth ||
                    sourceLocalY < 0 || sourceLocalY >= layer.PresentationHeight)
                    continue;
                var sourceTopY = layer.PresentationY + sourceLocalY;
                var sourceX = layer.PresentationX + sourceLocalX;
                if (sourceX < 0 || sourceX >= texture.Width || sourceTopY < 0 || sourceTopY >= texture.Height)
                    continue;
                var sourceY = texture.Height - sourceTopY - 1;
                var pixel = texture.Pixels[sourceY * texture.Width + sourceX];
                var alpha = pixel.a * layerAlpha / 255;
                if (alpha == 0)
                    continue;
                var red = pixel.r * tintRed / 255;
                var green = pixel.g * tintGreen / 255;
                var blue = pixel.b * tintBlue / 255;
                var destinationIndex = outputY * outputWidth + x;
                var destination = output[destinationIndex];
                output[destinationIndex] = BlendLayerPixel(destination, red, green, blue, alpha,
                    layer.NativeField30);
            }
        }
    }

    // Uniform layers use exactly the general kernel's integer rounding, once per
    // possible destination channel. This includes additive saturation.
    private static byte[] UniformChannelMap(int color,int alpha,int blendMode)
    {
        var map=new byte[256];
        if(blendMode==1)
        {
            var contribution=color*alpha/255;
            for(var value=0;value<map.Length;value++)map[value]=(byte)Math.Min(255,value+contribution);
        }
        else
        {
            var contribution=color*alpha;var inverse=255-alpha;
            for(var value=0;value<map.Length;value++)map[value]=(byte)((contribution+value*inverse)/255);
        }
        return map;
    }

    private static uint PackedColor(Color32 color) => BitConverter.IsLittleEndian?
        (uint)color.r|((uint)color.g<<8)|((uint)color.b<<16)|((uint)color.a<<24):
        ((uint)color.r<<24)|((uint)color.g<<16)|((uint)color.b<<8)|color.a;
    private static void FillPixels(Color32[] pixels,int start,int count,Color32 color) =>
        MemoryMarshal.Cast<Color32,uint>(pixels.AsSpan(start,count)).Fill(PackedColor(color));

    // Native layer property 0x203 writes the blend selector at +0x30. CONFIG's
    // copied tab overlay proves selector 1 is additive: C0/white brightens the
    // complete authored tab face instead of alpha-compositing an identical copy.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Color32 BlendLayerPixel(Color32 destination, int red, int green, int blue,
        int alpha, int blendMode)
    {
        if (blendMode == 1)
        {
            return new Color32(
                (byte)Math.Min(255, destination.r + red * alpha / 255),
                (byte)Math.Min(255, destination.g + green * alpha / 255),
                (byte)Math.Min(255, destination.b + blue * alpha / 255), 255);
        }

        var inverse = 255 - alpha;
        return new Color32(
            (byte)((red * alpha + destination.r * inverse) / 255),
            (byte)((green * alpha + destination.g * inverse) / 255),
            (byte)((blue * alpha + destination.b * inverse) / 255), 255);
    }

    internal static Color32 BlendLayerPixelForTest(Color32 destination, Color32 source,
        int layerAlpha, int blendMode)
    {
        var alpha = source.a * layerAlpha / 255;
        return BlendLayerPixel(destination, source.r, source.g, source.b, alpha, blendMode);
    }

    private static bool TryGetEntityLayerOffset(Sys4SceneEntityState? entities, Sys4LayerRecord layer,
        out int x, out int y)
    {
        x = 0;
        y = 0;
        if (entities == null)
            return false;
        var found = false;
        var rawX = 0f;
        var rawY = 0f;
        if (entities.TryGetWrittenSecondaryVector(layer.LayerId, out var vector))
        {
            rawX += BitConverter.Int32BitsToSingle(vector.X);
            rawY += BitConverter.Int32BitsToSingle(vector.Y);
            found = true;
        }
        if (entities.TryGetEffectiveTranslation(layer.LayerId, out var translation))
        {
            rawX += BitConverter.Int32BitsToSingle(translation.X);
            rawY += BitConverter.Int32BitsToSingle(translation.Y);
            found = true;
        }
        if (!found)
            return false;
        if (float.IsNaN(rawX) || float.IsInfinity(rawX) || float.IsNaN(rawY) || float.IsInfinity(rawY) ||
            rawX < int.MinValue || rawX > int.MaxValue || rawY < int.MinValue || rawY > int.MaxValue)
            return false;
        // The secondary entity vector is a live displacement from the layer's
        // authored top-left, not an absolute screen coordinate.  SC2000's
        // Leguna setup writes (256, 0) over an authored (292, -14), yielding
        // the native (548, -14) placement.
        x = checked(layer.OffsetX + (int)rawX);
        y = checked(layer.OffsetY + (int)rawY);
        return true;
    }

    private static bool TryGetEntityLayerAffine(Sys4SceneEntityState? entities, Sys4LayerRecord layer,
        out Sys4EntityAffine2D affine)
    {
        affine = new Sys4EntityAffine2D(1f, 0f, 0f, 1f);
        return entities != null && entities.TryGetEffectiveAffine2D(layer.LayerId, out affine) &&
            float.IsFinite(affine.M11) && float.IsFinite(affine.M12) &&
            float.IsFinite(affine.M21) && float.IsFinite(affine.M22);
    }
}
}
