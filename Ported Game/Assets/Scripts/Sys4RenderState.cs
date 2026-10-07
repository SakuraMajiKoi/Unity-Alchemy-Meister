#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace Kamidori.Scripting
{

public sealed class Sys4TextureRecord
{
    public int Id { get; }
    public int Width { get; }
    public int Height { get; }
    public int Kind { get; }
    public int? SourceId { get; }
    public int ColorKey { get; }
    // Native mode 1 uses tiled storage in the same surface bank, but its
    // device-reload record deliberately reports resource identity -1.
    public int LoadMode { get; private set; }
    public int NativeMovieStatus { get; private set; }
    public int NativeResourceId => LoadMode == 0 ? SourceId ?? -1 : -1;
    public uint? SolidArgb { get; private set; }
    public bool PersistentAcrossScenarioHandoff { get; private set; }
    // Managed asynchronous ownership epochs, not native texture fields.
    internal object Lifetime {get;private set;}=new object();
    internal long Generation {get;private set;}
    internal Sys4MovieSurfacePixels? MoviePixels {get;private set;}
    internal Sys4NativeTargetPixelBank.Pixels? NativeTargetPixels {get;private set;}

    private Sys4TextureRecord(int id, int width, int height, int kind, int? sourceId, int colorKey)
    {
        Id = id;
        Width = width;
        Height = height;
        Kind = kind;
        SourceId = sourceId;
        ColorKey = colorKey;
    }

    public static Sys4TextureRecord Create(int id, int width, int height, int kind) =>
        new(id, width, height, kind, null, -1);

    public static Sys4TextureRecord Load(int id, int sourceId, int colorKey, int width, int height, int loadMode = 0) =>
        new(id, width, height, 0, sourceId, colorKey) { LoadMode = loadMode };

    internal Sys4TextureRecord WithSolidArgb(uint argb) => new(Id, Width, Height, Kind, SourceId, ColorKey)
    { SolidArgb = argb, PersistentAcrossScenarioHandoff = PersistentAcrossScenarioHandoff, LoadMode = LoadMode, NativeMovieStatus = NativeMovieStatus,Lifetime=Lifetime,Generation=Generation };

    internal Sys4TextureRecord WithPersistentOwnership() => new(Id, Width, Height, Kind, SourceId, ColorKey)
    { SolidArgb = SolidArgb, PersistentAcrossScenarioHandoff = true, LoadMode = LoadMode, NativeMovieStatus = NativeMovieStatus,Lifetime=Lifetime,Generation=Generation,MoviePixels=MoviePixels,NativeTargetPixels=NativeTargetPixels };

    internal Sys4TextureRecord WithMovieStatus(int value) => new(Id, Width, Height, Kind, SourceId, ColorKey)
    { SolidArgb = SolidArgb, PersistentAcrossScenarioHandoff = PersistentAcrossScenarioHandoff, LoadMode = LoadMode, NativeMovieStatus = value,Lifetime=Lifetime,Generation=Generation,MoviePixels=MoviePixels,NativeTargetPixels=NativeTargetPixels };
    internal Sys4TextureRecord WithGeneration(long value)=>new(Id,Width,Height,Kind,SourceId,ColorKey)
    {SolidArgb=SolidArgb,PersistentAcrossScenarioHandoff=PersistentAcrossScenarioHandoff,LoadMode=LoadMode,NativeMovieStatus=NativeMovieStatus,Lifetime=Lifetime,Generation=value,MoviePixels=MoviePixels,NativeTargetPixels=NativeTargetPixels};
    internal Sys4TextureRecord WithNativeTargetPixels(Sys4NativeTargetPixelBank.Pixels pixels)=>new(Id,Width,Height,Kind,SourceId,ColorKey)
    {PersistentAcrossScenarioHandoff=PersistentAcrossScenarioHandoff,LoadMode=LoadMode,NativeMovieStatus=NativeMovieStatus,Lifetime=Lifetime,Generation=Generation,NativeTargetPixels=pixels};
    internal Sys4TextureRecord WithMoviePixels(Sys4MovieSurfacePixels pixels)=>new(Id,Width,Height,Kind,SourceId,ColorKey)
    {PersistentAcrossScenarioHandoff=PersistentAcrossScenarioHandoff,LoadMode=LoadMode,NativeMovieStatus=NativeMovieStatus,Lifetime=Lifetime,Generation=Generation,MoviePixels=pixels};
}

public sealed class Sys4LayerRecord
{
    public int LayerId { get; }
    public int TextureId { get; internal set; }
    public int X { get; internal set; }
    public int Y { get; internal set; }
    // X/Y/Width/Height select source-atlas rectangle; OffsetX/Y place it on native canvas.
    public int Width { get; internal set; }
    public int Height { get; internal set; }
    public int OffsetX { get; internal set; }
    public int OffsetY { get; internal set; }
    public uint NativeFlags { get; internal set; }
    public int NativeField30 { get; internal set; }
    public int NativeField34 { get; internal set; }
    public int AnimationElapsedMilliseconds { get; internal set; }
    public int NativeField38 { get; internal set; }
    public int NativeField48 { get; internal set; }
    public int NativeField4C { get; internal set; }
    public int NativeField5C { get; internal set; }
    public uint NativeField60Argb { get; internal set; }
    public uint NativeField64Argb { get; internal set; }
    public int NativeField234 { get; internal set; }
    public int NativeField238 { get; internal set; }
    public int NativeField23C { get; internal set; }
    public bool NativeColorAnimationActive { get; internal set; }
    public bool NativeAtlasAnimationActive { get; internal set; }
    // Managed pass scratch; not a native word or serialized animation state.
    internal bool NativeFiniteProcessed {get;set;}
    internal int AtlasFrameIndex { get; set; }
    internal bool AtlasVisible { get; set; } = true;
    public int PresentationX => NativeAtlasAnimationActive && AtlasFrameIndex != 0
        ? unchecked(X + Width * (AtlasFrameIndex % NativeField23C)) : X;
    public int PresentationY => NativeAtlasAnimationActive && AtlasFrameIndex != 0
        ? unchecked(Y + Height * (AtlasFrameIndex / NativeField23C)) : Y;
    public int PresentationWidth => NativeAtlasAnimationActive && !AtlasVisible ? 0 : Width;
    public int PresentationHeight => NativeAtlasAnimationActive && !AtlasVisible ? 0 : Height;
    public uint PresentationArgb
    {
        get
        {
            if (!NativeColorAnimationActive)
                return NativeField60Argb;
            var duration = NativeField4C > 0 ? NativeField4C : 1;
            var elapsed = AnimationElapsedMilliseconds - NativeField38;
            if (elapsed <= 0)
                return NativeField60Argb;
            if (elapsed >= duration)
                return NativeField64Argb;
            return InterpolateArgb(NativeField60Argb, NativeField64Argb, elapsed, duration);
        }
    }

    public Sys4LayerRecord(int layerId, int textureId, int x, int y, int width, int height,
        int offsetX, int offsetY)
    {
        LayerId = layerId;
        TextureId = textureId;
        X = x;
        Y = y;
        Width = width;
        Height = height;
        OffsetX = offsetX;
        OffsetY = offsetY;
        NativeFlags = 1;
        NativeField60Argb = 0xffffffff;
        NativeField64Argb = 0xffffffff;
    }

    internal Sys4LayerRecord(int layerId)
    {
        LayerId = layerId;
        NativeField60Argb = 0xffffffff;
        NativeField64Argb = 0xffffffff;
    }

    internal Sys4LayerRecord CloneAs(int layerId) => new(layerId, TextureId, X, Y, Width, Height, OffsetX, OffsetY)
    {
        NativeFlags = NativeFlags,
        NativeField30 = NativeField30,
        NativeField34 = NativeField34,
        AnimationElapsedMilliseconds = AnimationElapsedMilliseconds,
        NativeField38 = NativeField38,
        NativeField48 = NativeField48,
        NativeField4C = NativeField4C,
        NativeField5C = NativeField5C,
        NativeField60Argb = NativeField60Argb,
        NativeField64Argb = NativeField64Argb,
        NativeField234 = NativeField234,
        NativeField238 = NativeField238,
        NativeField23C = NativeField23C,
        NativeColorAnimationActive = NativeColorAnimationActive,
        NativeAtlasAnimationActive = NativeAtlasAnimationActive,
        AtlasFrameIndex = AtlasFrameIndex, AtlasVisible = AtlasVisible
    };

    private static uint InterpolateArgb(uint start, uint end, int elapsed, int duration)
    {
        uint result = 0;
        for (var shift = 0; shift <= 24; shift += 8)
        {
            var from = (int)((start >> shift) & 0xff);
            var to = (int)((end >> shift) & 0xff);
            var value = unchecked((uint)to*(uint)elapsed+(uint)from*(uint)(duration-elapsed))/(uint)duration;
            result |= unchecked((uint)value) << shift;
        }
        return result;
    }
}

public sealed class Sys4RenderTargetSnapshot
{
    public int TextureId { get; }
    public int Width { get; }
    public int Height { get; }
    public IReadOnlyList<Sys4TextureRecord> Textures { get; }
    public IReadOnlyList<Sys4LayerRecord> Layers { get; }
    public IReadOnlyList<Sys4TextDrawCommand> TextDrawCommands { get; }

    internal Sys4RenderTargetSnapshot(int textureId, int width, int height,
        IReadOnlyList<Sys4TextureRecord> textures, IReadOnlyList<Sys4LayerRecord> layers,
        IReadOnlyList<Sys4TextDrawCommand>? textDrawCommands = null)
    {
        TextureId = textureId;
        Width = width;
        Height = height;
        Textures = textures;
        Layers = layers;
        TextDrawCommands = textDrawCommands ?? Array.Empty<Sys4TextDrawCommand>();
    }
}

// Engine-neutral mirror of the native renderer tables. Unity presentation consumes this state later.
public sealed class Sys4RenderState
{
    private Func<int,bool>? _otherFiniteChannels;
    internal void BindOtherFiniteChannels(Func<int,bool> query)=>_otherFiniteChannels=query;
    public Sys4MovieState MovieState { get; }
    public Sys4RenderState() => MovieState = new Sys4MovieState(this);

    public int QuerySurfaceMovieStatus(int id) =>
        _textures.TryGetValue(id, out var texture) && texture.NativeMovieStatus != 0 ? 1 : 0;

    internal void SetSurfaceMovieStatus(int id, int value)
    {
        if (_textures.TryGetValue(id, out var texture))
            _textures[id] = texture.WithMovieStatus(value);
    }
    private sealed class SuspendedRenderContext
    {
        public Dictionary<int, Sys4TextureRecord> Textures { get; set; } = new();
        public Dictionary<int, Sys4LayerRecord> Layers { get; set; } = new();
        public Sys4IntegerSet InvalidatedLayers { get; set; } = new();
        public Sys4IntegerSet ScenarioRetiredLayers { get; } = new();
        public Dictionary<int, Sys4RenderTargetSnapshot> RenderTargetSnapshots { get; set; } = new();
        public Dictionary<int, List<Sys4TextDrawCommand>> TextDrawCommands { get; set; } = new();
        public Sys4RenderTargetSnapshot? CommittedBackbufferSnapshot { get; set; }
        public int? CurrentRenderTargetId { get; set; }
        public int? LastClearedRenderTargetId { get; set; }
        public bool HasClearedRenderTarget { get; set; }
        public int AtomicUpdateDepth { get; set; }
        public bool RequiresLayerRecomposition { get; set; }
    }

    private readonly Dictionary<int, Sys4TextureRecord> _textures = new();
    private readonly Dictionary<int,Sys4MovieSurfaceBinding> _movieSurfaceBindings=new();
    private long _nextSurfaceGeneration;
    public int MoviePixelRevision {get;private set;}
    internal bool TryPublishNativeTargetPixels(Sys4TextureRecord expected,Sys4NativeTargetPixelBank.Pixels pixels,out Sys4TextureRecord published)
    {
        published=expected;
        if(!_textures.TryGetValue(expected.Id,out var current)||!ReferenceEquals(expected,current))return false;
        if(current.Kind!=1||current.SourceId!=null||pixels.Width!=current.Width||pixels.Height!=current.Height)
            throw new InvalidOperationException("Native target pixels differ from retained allocation.");
        // Immutable record replacement freezes each captured presentation's pixel ownership.
        published=current.WithNativeTargetPixels(pixels);_textures[current.Id]=published;Revision++;return true;
    }

    public Sys4MovieSurfaceBinding BindMoviePixelSource(int id,string sourceIdentity,string payloadSha256,int resourceId)
    {
        if(!_textures.TryGetValue(id,out var texture)||texture.Kind!=0||texture.Width<=0||texture.Height<=0)
            throw new InvalidOperationException("Movie pixels require a supported existing canonical surface.");
        // Rebinding keeps native allocation identity but changes publication epoch.
        var generation=checked(_nextSurfaceGeneration+1);
        var key=new Kamidori.Runtime.Sys4PreparedMovieFrames.Identity(sourceIdentity,payloadSha256,resourceId,id,generation,texture.Width,texture.Height);
        var binding=new Sys4MovieSurfaceBinding(this,texture.Lifetime,key);
        _nextSurfaceGeneration=generation;_textures[id]=texture.WithGeneration(generation);_movieSurfaceBindings[id]=binding;return binding;
    }
    public bool IsMoviePixelBindingCurrent(Sys4MovieSurfaceBinding binding)=>ReferenceEquals(binding.Owner,this)&&
        _movieSurfaceBindings.TryGetValue(binding.Key.SurfaceId,out var current)&&ReferenceEquals(current,binding)&&
        _textures.TryGetValue(binding.Key.SurfaceId,out var texture)&&ReferenceEquals(texture.Lifetime,binding.Lifetime)&&texture.Generation==binding.Key.SurfaceGeneration;
    public bool PublishMoviePixels(Sys4MovieSurfaceBinding binding,Kamidori.Runtime.Sys4PreparedMovieFrames.Identity currentKey,byte[] pixels)
    {
        if(!binding.Key.Equals(currentKey)||!IsMoviePixelBindingCurrent(binding))return false;
        if(pixels.Length!=checked(binding.Key.Width*binding.Key.Height*4))throw new ArgumentException("Canonical movie pixel length differs.");
        var id=binding.Key.SurfaceId;_textures[id]=_textures[id].WithMoviePixels(new Sys4MovieSurfacePixels(pixels));
        MoviePixelRevision++;Revision++;return true;
    }
    public bool TryCopyMoviePixels(int id,byte[] destination)
    {
        if(!_textures.TryGetValue(id,out var texture)||texture.MoviePixels==null)return false;
        if(destination.Length!=checked(texture.Width*texture.Height*4))throw new ArgumentException("Canonical copy length differs.");
        texture.MoviePixels.CopyTo(destination);return true;
    }
    public bool RetireMoviePixels(Sys4MovieSurfaceBinding binding,int retainedNativeFlags)
    {
        if(!IsMoviePixelBindingCurrent(binding))return false;
        _movieSurfaceBindings.Remove(binding.Key.SurfaceId);
        var texture=_textures[binding.Key.SurfaceId].WithMovieStatus(0);
        // 00411E18..00411E31: retain only flags&3==2; otherwise full fill
        // 0047F960 -> 0046B270 with RGB=0 and alpha=0 (transparent black).
        if((retainedNativeFlags&3)!=2){texture=texture.WithSolidArgb(0);RequiresLayerRecomposition=true;}
        _textures[texture.Id]=texture;MoviePixelRevision++;Revision++;return true;
    }
    private readonly Dictionary<int, Sys4LayerRecord> _layers = new();
    private readonly Sys4IntegerSet _invalidatedLayers = new();
    private readonly Dictionary<int, Sys4RenderTargetSnapshot> _renderTargetSnapshots = new();
    private readonly Dictionary<int, List<Sys4TextDrawCommand>> _textDrawCommands = new();
    private readonly Queue<string> _recentTargetEvents = new();
    private SuspendedRenderContext? _suspendedFieldContext;

    public int AtomicUpdateDepth { get; private set; }
    public int BeginCount { get; private set; }
    public int EndCount { get; private set; }
    public int ResetCount { get; private set; }
    public int LayerInvalidationCount { get; private set; }
    public int TextureCreateCount { get; private set; }
    public int TextureLoadCount { get; private set; }
    public int TextureReleaseCount { get; private set; }
    public int DrawCount { get; private set; }
    public int LayerProperty202Count { get; private set; }
    public int LayerProperty203Count { get; private set; }
    public int LayerProperty239Count { get; private set; }
    public int LayerCopyCount { get; private set; }
    public int LayerCopyFailureCount { get; private set; }
    public int ScenarioHandoffResetCount { get; private set; }
    public int RenderTargetBindCount { get; private set; }
    public int RenderTargetBindFailureCount { get; private set; }
    public int ClearCount { get; private set; }
    public int BackbufferClearCount { get; private set; }
    public int PresentCount { get; private set; }
    public int BackbufferCommitCount { get; private set; }
    public int BackbufferCommitFailureCount { get; private set; }
    public int TextureSweepCount { get; private set; }
    public int TextureSweepVisitCount { get; private set; }
    public int TextureMetricQueryCount { get; private set; }
    public int MissingTextureMetricQueryCount { get; private set; }
    public int InvalidTextureMetricQueryCount { get; private set; }
    public int? CurrentRenderTargetId { get; private set; }
    // Native global005B552C initializes256;248 replaces it without clamping,
    // graphics dirtiness or per-context restoration.
    public int TiledSurfaceEdgeLength { get; internal set; } = 256;
    public int? LastClearedRenderTargetId { get; private set; }
    public bool HasClearedRenderTarget { get; private set; }
    public int TextureCount => _textures.Count;
    public int LayerCount => _layers.Count;
    internal int NativeRegistryRevision {get;private set;}
    public int Revision { get; private set; }
    public int TextDrawRevision { get; private set; }
    public int PresentationContextRevision { get; private set; }
    public bool RequiresLayerRecomposition { get; private set; }
    public IReadOnlyList<Sys4TextureRecord> Textures => _textures.Values.OrderBy(record => record.Id).ToArray();
    public IReadOnlyList<Sys4LayerRecord> Layers => _layers.Values.OrderBy(record => record.LayerId).ToArray();
    public IReadOnlyList<Sys4RenderTargetSnapshot> RenderTargetSnapshots =>
        _renderTargetSnapshots.Values.OrderBy(snapshot => snapshot.TextureId).ToArray();
    public Sys4RenderTargetSnapshot? CommittedBackbufferSnapshot { get; private set; }
    public IReadOnlyList<string> RecentTargetEvents => _recentTargetEvents.ToArray();
    public IReadOnlyList<Sys4TextDrawCommand> TextDrawCommands =>
        _textDrawCommands.Values.SelectMany(commands => commands).ToArray();

    public void BeginAtomicUpdate()
    {
        AtomicUpdateDepth++;
        BeginCount++;
    }

    public void EndAtomicUpdate()
    {
        if (AtomicUpdateDepth > 0)
            AtomicUpdateDepth--;
        EndCount++;
    }

    public void ResetBatch()
    {
        _invalidatedLayers.Clear();
        ResetCount++;
    }

    // FIELD and scenario scripts share the native renderer but not each other's live layer table.
    // FIELD has already committed its destination before returning to the scheduler. Preserve that
    // immutable backbuffer image, while retiring FIELD-owned textures/layers so the resumed ADV
    // scene can rebuild its own background and portraits without HUD residue.
    public void PrepareScenarioSceneHandoff()
    {
        _movieSurfaceBindings.Clear(); // A resumed context needs an explicit new publisher.
        _suspendedFieldContext = new SuspendedRenderContext
        {
            Textures = new Dictionary<int, Sys4TextureRecord>(_textures),
            Layers = new Dictionary<int, Sys4LayerRecord>(_layers),
            InvalidatedLayers = new Sys4IntegerSet(_invalidatedLayers),
            RenderTargetSnapshots = new Dictionary<int, Sys4RenderTargetSnapshot>(_renderTargetSnapshots),
            TextDrawCommands = _textDrawCommands.ToDictionary(pair => pair.Key,
                pair => new List<Sys4TextDrawCommand>(pair.Value)),
            CommittedBackbufferSnapshot = CommittedBackbufferSnapshot,
            CurrentRenderTargetId = CurrentRenderTargetId,
            LastClearedRenderTargetId = LastClearedRenderTargetId,
            HasClearedRenderTarget = HasClearedRenderTarget,
            AtomicUpdateDepth = AtomicUpdateDepth,
            RequiresLayerRecomposition = RequiresLayerRecomposition
        };
        var persistentTextures = _textures.Values.Where(texture => texture.PersistentAcrossScenarioHandoff).ToArray();
        _textures.Clear();
        foreach (var texture in persistentTextures)
            _textures[texture.Id] = texture;
        _layers.Clear();NativeRegistryRevision=unchecked(NativeRegistryRevision+1);
        _invalidatedLayers.Clear();
        _renderTargetSnapshots.Clear();
        _textDrawCommands.Clear();
        TextDrawRevision++;
        CurrentRenderTargetId = null;
        AtomicUpdateDepth = 0;
        RequiresLayerRecomposition = false;
        ScenarioHandoffResetCount++;
        PresentationContextRevision++;
        Revision++;
        RecordTargetEvent("scenario-handoff-reset");
    }

    public bool RestoreScenarioFieldContext()
    {
        if (_suspendedFieldContext == null)
            return false;
        var context = _suspendedFieldContext;
        _suspendedFieldContext = null;
        _textures.Clear();
        foreach (var pair in context.Textures)
            _textures[pair.Key] = pair.Value;
        _layers.Clear();NativeRegistryRevision=unchecked(NativeRegistryRevision+1);
        foreach (var pair in context.Layers)
            _layers[pair.Key] = pair.Value;
        _invalidatedLayers.Clear();
        foreach (var layerId in context.InvalidatedLayers)
            _invalidatedLayers.Add(layerId);
        _renderTargetSnapshots.Clear();
        foreach (var pair in context.RenderTargetSnapshots)
            _renderTargetSnapshots[pair.Key] = pair.Value;
        _textDrawCommands.Clear();
        TextDrawRevision++;
        foreach (var pair in context.TextDrawCommands)
            _textDrawCommands[pair.Key] = new List<Sys4TextDrawCommand>(pair.Value);
        CommittedBackbufferSnapshot = context.CommittedBackbufferSnapshot;
        if (CommittedBackbufferSnapshot is { } committed && context.ScenarioRetiredLayers.Count != 0)
        {
            CommittedBackbufferSnapshot = new Sys4RenderTargetSnapshot(
                committed.TextureId, committed.Width, committed.Height, committed.Textures,
                committed.Layers.Where(layer => !context.ScenarioRetiredLayers.Contains(layer.LayerId)).ToArray(),
                committed.TextDrawCommands);
            RequiresLayerRecomposition = true;
        }
        CurrentRenderTargetId = context.CurrentRenderTargetId;
        LastClearedRenderTargetId = context.LastClearedRenderTargetId;
        HasClearedRenderTarget = context.HasClearedRenderTarget;
        AtomicUpdateDepth = context.AtomicUpdateDepth;
        RequiresLayerRecomposition |= context.RequiresLayerRecomposition;
        PresentationContextRevision++;
        Revision++;
        RecordTargetEvent($"scenario-field-restore:{_textures.Count}tex:{_layers.Count}layers");
        return true;
    }

    public void InvalidateLayers(int firstLayer, int count)
    {
        //843C0 compares the wrapped signed end before visiting any key.
        if(count>1&&unchecked(firstLayer+count)<=firstLayer)return;
        var nativeCount = count > 1 ? count : 1;
        RemoveLayerRange(_layers,firstLayer,nativeCount);
        NativeRegistryRevision=unchecked(NativeRegistryRevision+1);
        _invalidatedLayers.AddRange(firstLayer,nativeCount);
        // Scenario scripts share native renderer ownership with suspended FIELD.
        if(_suspendedFieldContext != null)
        {
            RemoveLayerRange(_suspendedFieldContext.Layers,firstLayer,nativeCount);
            _suspendedFieldContext.InvalidatedLayers.AddRange(firstLayer,nativeCount);
            _suspendedFieldContext.ScenarioRetiredLayers.AddRange(firstLayer,nativeCount);
        }
        LayerInvalidationCount += nativeCount;
        Revision++;
    }

    private static void RemoveLayerRange(Dictionary<int,Sys4LayerRecord> layers,int first,int count)
    {
        if(layers.Count==0)return;
        if(layers.Count>=count)
        {
            for(var offset=0;offset<count;offset++)layers.Remove(unchecked(first+offset));
            return;
        }
        var removed=new List<int>();
        foreach(var key in layers.Keys)
            if(unchecked((uint)(key-first))<(uint)count)removed.Add(key);
        foreach(var key in removed)layers.Remove(key);
    }

    public void CreateTexture(int id, int width, int height, int kind)
    {
        ReleaseExisting(id);
        if (_textDrawCommands.Remove(id))
            TextDrawRevision++;
        _textures[id] = Sys4TextureRecord.Create(id, width, height, kind).WithGeneration(checked(++_nextSurfaceGeneration));
        TextureCreateCount++;
        Revision++;
        RecordTargetEvent($"create:t{id}:{width}x{height}:k{kind}");
    }

    // Native 0x20B full opaque fill has a uniform result independent of old pixels.
    // Other rectangle writes retain their existing draw-stream contract.
    public void RecordOpaqueFullTextureFill(int id, int x, int y, int width, int height, int alpha, int rgb)
    {
        if (!_textures.TryGetValue(id, out var texture) || texture.SourceId != null ||
            x != 0 || y != 0 || width != texture.Width || height != texture.Height || alpha < 255)
            return;
        _textures[id] = texture.WithSolidArgb(0xFF000000u | (unchecked((uint)rgb) & 0xFFFFFFu));
        Revision++;
    }

    public void RetainTextureAcrossScenarioHandoff(int id)
    {
        if (!_textures.TryGetValue(id, out var texture))
            throw new InvalidOperationException($"Shared startup texture {id} is absent.");
        _textures[id] = texture.WithPersistentOwnership();
    }

    public void LoadTexture(int sourceId, int id, int colorKey, int width = 0, int height = 0, int loadMode = 0)
    {
        ReleaseExisting(id);
        if (_textDrawCommands.Remove(id))
            TextDrawRevision++;
        _textures[id] = Sys4TextureRecord.Load(id, sourceId, colorKey, width, height, loadMode).WithGeneration(checked(++_nextSurfaceGeneration));
        TextureLoadCount++;
        Revision++;
        RecordTargetEvent($"load:t{id}:s0x{sourceId:X}:{width}x{height}");
    }

    public void ReleaseTexture(int id)
    {
        ReleaseExisting(id);
        if (_textDrawCommands.Remove(id))
            TextDrawRevision++;
        if (_textures.Remove(id))
            Revision++;
        RecordTargetEvent($"release:t{id}");
    }

    public void RecordTextDraw(Sys4TextDrawCommand command)
    {
        if (!_textDrawCommands.TryGetValue(command.LayerId, out var commands))
        {
            commands = new List<Sys4TextDrawCommand>();
            _textDrawCommands.Add(command.LayerId, commands);
        }
        commands.Add(command);
        TextDrawRevision++;
        Revision++;
    }

    public void Draw(int layerId, int textureId, int x, int y, int width, int height,
        int offsetX, int offsetY)
    {
        //004855E0 ensures once, then writes only binding/rectangle/position and
        //ORs active bit1. Existing color, blend and animation channels survive.
        var layer=EnsureLayer(layerId);
        layer.TextureId=textureId;layer.X=x;layer.Y=y;layer.Width=width;layer.Height=height;
        layer.OffsetX=offsetX;layer.OffsetY=offsetY;layer.NativeFlags|=1;
        _invalidatedLayers.Add(layerId);
        DrawCount++;
        Revision++;
    }

    public void ApplyLayerProperty202(int layerId, int field38, int field4C, int alpha, int rgb)
    {
        var layer = EnsureLayer(layerId);
        if ((layer.NativeFlags & 1) == 0)
            return;
        layer.NativeFlags |= 2;
        layer.NativeColorAnimationActive = true;
        layer.NativeField34 = 0;
        layer.AnimationElapsedMilliseconds = 0;
        layer.NativeField38 = field38;
        layer.NativeField4C = field4C;
        layer.NativeField64Argb = PackArgb(alpha, rgb, layer.NativeField64Argb);
        _invalidatedLayers.Add(layerId);
        LayerProperty202Count++;
        Revision++;
    }

    public void ApplyLayerProperty203(int layerId, int field30, int alpha, int rgb)
    {
        var layer = EnsureLayer(layerId);
        layer.NativeField30 = field30;
        layer.NativeField60Argb = PackArgb(alpha, rgb, layer.NativeField60Argb);
        _invalidatedLayers.Add(layerId);
        LayerProperty203Count++;
        Revision++;
    }

    // Native 0x239 configures an already-active layer's atlas/frame animation record.
    // Names remain offset-qualified until the native updater contract is recovered.
    public void ApplyLayerProperty239(int layerId, int field48, int field5C, int field238,
        int field23C, int field234)
    {
        var layer = EnsureLayer(layerId);
        if ((layer.NativeFlags & 1) == 0)
            return;
        layer.NativeFlags |= 2;
        layer.NativeAtlasAnimationActive = true;
        layer.AtlasFrameIndex = 0; layer.AtlasVisible = true;
        layer.NativeField34 = 0;
        layer.AnimationElapsedMilliseconds = 0;
        layer.NativeField48 = field48;
        layer.NativeField5C = field5C;
        layer.NativeField238 = field238;
        layer.NativeField23C = field23C;
        layer.NativeField234 = field234;
        _invalidatedLayers.Add(layerId);
        LayerProperty239Count++;
        Revision++;
    }

    // Explicit elapsed fixture helper; runtime uses absolute UpdateAnimations. Native +34 is start, +38 is delay,
    // field4C as duration, and interpolate primary (field60) toward secondary (field64).
    public bool AdvanceAnimations(int elapsedMilliseconds = 16)
    {
        if (elapsedMilliseconds <= 0)
            return false;
        var changed = false;
        foreach (var layer in _layers.Values)
        {
            if (!layer.NativeColorAnimationActive)
                continue;
            var completion = Math.Max(0, layer.NativeField38) + Math.Max(1, layer.NativeField4C);
            if (layer.AnimationElapsedMilliseconds >= completion)
            {
                layer.NativeFlags &= ~2u;
                layer.NativeColorAnimationActive = false;
                layer.NativeField60Argb = layer.NativeField64Argb;
                changed = true;
                continue;
            }
            layer.AnimationElapsedMilliseconds = Math.Min(completion,
                checked(layer.AnimationElapsedMilliseconds + elapsedMilliseconds));
            if (layer.AnimationElapsedMilliseconds >= completion)
            {
                layer.NativeFlags &= ~2u;
                layer.NativeColorAnimationActive = false;
                layer.NativeField60Argb = layer.NativeField64Argb;
            }
            _invalidatedLayers.Add(layer.LayerId);
            changed = true;
        }
        if (changed)
            Revision++;
        return changed;
    }

    // Native00479170: +34 is an absolute manager-clock start timestamp, not
    // elapsed instructions/frames. Native unsigned comparisons also retain
    // their wrap behavior. The elapsed projection is separate presentation data.
    public bool UpdateAnimations(uint now)=>UpdateAnimations(now,null,null);

    // Only the ordinary retained-record phase of00489C40. The caller owns
    // BeginManager/embedded range/queued effects/device completion/EndManager.
    internal bool UpdateNativeFiniteRecords(uint now,Sys4SceneEntityState entities,Sys4NativeGraphicsWaitState owner)
    {
        if(!owner.ManagerPassActive||owner.ClockB56C!=now)
            throw new InvalidOperationException("Native finite records require successful device begin and captured manager clock.");
        foreach(var pair in _layers)
        {
            pair.Value.NativeFiniteProcessed=(pair.Value.NativeFlags&0x10003)==3;
            entities.TryGetNativeField2D0(pair.Key,out var detached);
            owner.ReportFiniteRecord(pair.Value.NativeFlags,detached,false);
        }
        var changed=UpdateAnimations(now,owner,entities);
        changed|=entities.UpdateNativeFiniteAnimations(now,owner);
        foreach(var pair in _layers)
        {
            var layer=pair.Value;
            entities.TryGetNativeField2D0(pair.Key,out var detached);
            var finite=layer.NativeColorAnimationActive||layer.NativeAtlasAnimationActive||entities.HasTransformChannels(pair.Key);
            owner.ReportFiniteRecord(layer.NativeFlags,detached,finite);
            if(layer.NativeFiniteProcessed&&!finite&&(layer.NativeFlags&2)==0&&(detached&1)!=0)
                entities.WriteNativeField2D0(pair.Key,detached&~1);
            // The native map pass clears suppression even for inactive records.
            // A suppressed record resumes on the next successful manager pass.
            if((layer.NativeFlags&0x10000)!=0)
            {layer.NativeFlags&=~0x10000u;_invalidatedLayers.Add(pair.Key);changed=true;}
        }
        if(changed)Revision++;
        return changed;
    }

    private bool UpdateAnimations(uint now,Sys4NativeGraphicsWaitState? owner,Sys4SceneEntityState? entities)
    {
        var changed=false;
        foreach(var layer in _layers.Values)changed|=UpdateAnimationRecord(layer,now,owner,entities);
        if(changed)Revision++;
        return changed;
    }

    private bool UpdateAnimationRecord(Sys4LayerRecord layer,uint now,Sys4NativeGraphicsWaitState? owner,Sys4SceneEntityState? entities)
    {
        var changed=false;
        if (!layer.NativeColorAnimationActive && !layer.NativeAtlasAnimationActive) return false;
        if(owner!=null&&(layer.NativeFlags&0x10003)!=3)return false;
        var force=false;
        if(owner!=null){entities!.TryGetNativeField2D0(layer.LayerId,out var detached);force=owner.ForceAppliesToRecord(detached);}
        var previousStart = layer.NativeField34;
        var previousArgb = layer.PresentationArgb;
        var previousFrame = layer.AtlasFrameIndex;
        var previousVisible = layer.AtlasVisible;
        var previousX = layer.X; var previousWidth = layer.Width;
        if (layer.NativeField34 == 0) layer.NativeField34 = unchecked((int)now);
        var start = unchecked((uint)layer.NativeField34);
        if (layer.NativeColorAnimationActive)
        {
            var delayed = unchecked(start + (uint)layer.NativeField38);
            var end = unchecked(delayed + (uint)layer.NativeField4C);
            if (layer.NativeField4C <= 0 || now >= end || force)
            {
                if (layer.NativeField4C > 0)
                {
                    layer.NativeField60Argb = layer.NativeField64Argb;
                    if(owner!=null)layer.NativeField64Argb=0xffffffff;
                    layer.NativeField38 = 0; layer.NativeField4C = 0;
                }
                layer.NativeColorAnimationActive = false;
            }
            else layer.AnimationElapsedMilliseconds = now > delayed
                ? unchecked((int)(now - start)) : layer.NativeField38;
        }
        if (layer.NativeAtlasAnimationActive)
        {
            var delayed = unchecked(start + (uint)layer.NativeField48);
            var end = unchecked(delayed + (uint)layer.NativeField5C);
            if (layer.NativeField5C <= 0) layer.NativeAtlasAnimationActive = false;
            else if (now >= end || force)
            {
                if ((layer.NativeField234 & 1) != 0)
                {
                    var frame = unchecked(layer.NativeField238 - 1);
                    layer.X = unchecked(layer.X + layer.Width * (frame % layer.NativeField23C));
                    layer.Y = unchecked(layer.Y + layer.Height * (frame / layer.NativeField23C));
                }
                else { layer.Width = 0; layer.Height = 0; }
                layer.NativeField48 = 0; layer.NativeField5C = 0;
                layer.NativeAtlasAnimationActive = false;
            }
            else
            {
                layer.AtlasVisible = now > delayed || (layer.NativeField234 & 2) != 0;
                layer.AtlasFrameIndex = now > delayed
                    ? unchecked((int)(unchecked((now - delayed) * (uint)layer.NativeField238) / (uint)layer.NativeField5C)) : 0;
            }
        }
        if (!layer.NativeColorAnimationActive && !layer.NativeAtlasAnimationActive&&
            !(_otherFiniteChannels?.Invoke(layer.LayerId)??false))
        { layer.NativeFlags &= ~2u; layer.NativeField34 = 0; }
        if (previousStart != layer.NativeField34 || previousArgb != layer.PresentationArgb ||
            previousFrame != layer.AtlasFrameIndex || previousVisible != layer.AtlasVisible ||
            previousX != layer.X || previousWidth != layer.Width)
        { _invalidatedLayers.Add(layer.LayerId); changed = true; }
        return changed;
    }

    //00479170 is called for each reached record by range/queue draw helpers.
    // Do not advance unrelated records, clear suppression, or end the manager.
    internal bool UpdateNativeFiniteRecord(int id,uint now,Sys4SceneEntityState entities,Sys4NativeGraphicsWaitState owner)
    {
        if(!owner.ManagerPassActive||owner.ClockB56C!=now)
            throw new InvalidOperationException("Native finite record requires successful device begin and captured manager clock.");
        if(!_layers.TryGetValue(id,out var layer))return false;
        layer.NativeFiniteProcessed=(layer.NativeFlags&0x10003)==3;
        entities.TryGetNativeField2D0(id,out var detached);
        owner.ReportFiniteRecord(layer.NativeFlags,detached,false);
        var changed=UpdateAnimationRecord(layer,now,owner,entities);
        changed|=entities.UpdateNativeFiniteAnimation(id,now,owner);
        var finite=layer.NativeColorAnimationActive||layer.NativeAtlasAnimationActive||entities.HasTransformChannels(id);
        owner.ReportFiniteRecord(layer.NativeFlags,detached,finite);
        if(layer.NativeFiniteProcessed&&!finite&&(layer.NativeFlags&2)==0&&(detached&1)!=0)
            entities.WriteNativeField2D0(id,detached&~1);
        if(changed)Revision++;
        return changed;
    }

    public bool CopyLayer(int sourceLayerId, int destinationLayerId)
    {
        if (!_layers.TryGetValue(sourceLayerId, out var source))
        {
            LayerCopyFailureCount++;
            return false;
        }
        _layers[destinationLayerId] = source.CloneAs(destinationLayerId);
        NativeRegistryRevision=unchecked(NativeRegistryRevision+1);
        _invalidatedLayers.Add(destinationLayerId);
        LayerCopyCount++;
        Revision++;
        return true;
    }

    public bool TryGetTexture(int id, out Sys4TextureRecord record) => _textures.TryGetValue(id, out record!);
    public int TextureResourceQueryCount { get; private set; }
    public int QueryTextureResourceIdentity(int id)
    {
        TextureResourceQueryCount++;
        return _textures.TryGetValue(id, out var texture) ? texture.NativeResourceId : -1;
    }
    public bool TryGetLayer(int id, out Sys4LayerRecord record) => _layers.TryGetValue(id, out record);

    //00489DF0 clears suppression on every visited record after its range draw.
    // Called only by the internal native pass; legacy renderer remains unchanged.
    internal void SetNativeQueueSuppression(int id)
    {
        if(_layers.TryGetValue(id,out var layer)&&(layer.NativeFlags&0x10000)==0)
        {layer.NativeFlags|=0x10000;_invalidatedLayers.Add(id);Revision++;}
    }
    internal void ClearNativeRangeSuppression(int id)
    {
        if(!_layers.TryGetValue(id,out var record)||(record.NativeFlags&0x10000)==0)return;
        record.NativeFlags&=~0x10000u;
        _invalidatedLayers.Add(id);
        Revision++;
    }
    public bool IsLayerInvalidated(int id) => _invalidatedLayers.Contains(id);

    public void QueryTextureMetrics(int id, out int width, out int height)
    {
        TextureMetricQueryCount++;
        if (unchecked((uint)id) > 999)
        {
            InvalidTextureMetricQueryCount++;
            width = 0;
            height = 0;
            return;
        }
        if (!_textures.TryGetValue(id, out var texture))
        {
            MissingTextureMetricQueryCount++;
            width = 0;
            height = 0;
            return;
        }
        width = texture.Width;
        height = texture.Height;
    }

    public bool BindRenderTarget(int id)
    {
        if (unchecked((uint)id) <= 999)
        {
            if (!_textures.ContainsKey(id))
            {
                RenderTargetBindFailureCount++;
                return false;
            }
            CurrentRenderTargetId = id;
        }
        else
        {
            CurrentRenderTargetId = null;
        }
        RenderTargetBindCount++;
        RecordTargetEvent($"bind:{(CurrentRenderTargetId is int target ? $"t{target}" : "backbuffer")}");
        return true;
    }

    public void ClearRenderTarget()
    {
        LastClearedRenderTargetId = CurrentRenderTargetId;
        HasClearedRenderTarget = true;
        ClearCount++;
        if (CurrentRenderTargetId == null)
            BackbufferClearCount++;
        Revision++;
        RecordTargetEvent($"clear:{(CurrentRenderTargetId is int target ? $"t{target}" : "backbuffer")}");
    }

    public void Present()
    {
        PresentCount++;
        if (CurrentRenderTargetId is int targetId && _textures.TryGetValue(targetId, out var target))
        {
            // Present rasterizes current active layer table into selected texture. Keep immutable
            // inputs because source textures are commonly released immediately after composition.
            var textures = _textures.Values.ToArray();
            var layers = _layers.Values
                .Where(layer => (layer.NativeFlags & 1) != 0 && layer.TextureId != targetId)
                // Native renderer resolves object/layer IDs as its draw order. Dictionary
                // insertion order instead places early terrain layers over later boundary,
                // unit, and HUD families after FIELD is committed beneath a scenario.
                .OrderBy(layer => layer.LayerId)
                .Select(layer => layer.CloneAs(layer.LayerId))
                .ToArray();
            _renderTargetSnapshots[targetId] = new Sys4RenderTargetSnapshot(
                targetId, target.Width, target.Height, textures, layers,
                _textDrawCommands.TryGetValue(targetId, out var textDraws)
                    ? textDraws.ToArray()
                    : Array.Empty<Sys4TextDrawCommand>());
            Revision++;
            RecordTargetEvent($"present:t{targetId}:{textures.Length}tex:{layers.Length}layers");
        }
        else
            RecordTargetEvent("present:backbuffer");
    }

    public bool CommitRenderTargetToBackbuffer(int textureId)
    {
        if (!_renderTargetSnapshots.TryGetValue(textureId, out var snapshot))
        {
            BackbufferCommitFailureCount++;
            RecordTargetEvent($"commit-miss:t{textureId}");
            return false;
        }
        // Snapshot owns immutable arrays. Keep it after source texture/snapshot release:
        // native 0x25 presents destination first, then script frees temporary targets.
        CommittedBackbufferSnapshot = snapshot;
        BackbufferCommitCount++;
        Revision++;
        RecordTargetEvent($"commit:t{textureId}:{snapshot.Textures.Count}tex:{snapshot.Layers.Count}layers");
        return true;
    }

    public void ReleaseTransientTextures()
    {
        TextureSweepCount++;
        for (var id = 42; id < 1000; id++)
        {
            ReleaseTexture(id);
            TextureSweepVisitCount++;
        }
    }

    private void ReleaseExisting(int id)
    {
        _movieSurfaceBindings.Remove(id);
        MovieState.Retire(id);
        if (_textures.ContainsKey(id))
            TextureReleaseCount++;
        _renderTargetSnapshots.Remove(id);
    }

    private Sys4LayerRecord EnsureLayer(int layerId)
    {
        if (!_layers.TryGetValue(layerId, out var layer))
        {
            layer = new Sys4LayerRecord(layerId);
            _layers[layerId] = layer;
            NativeRegistryRevision=unchecked(NativeRegistryRevision+1);
        }
        return layer;
    }

    private static uint PackArgb(int alpha, int rgb, uint current)
    {
        var nativeAlpha = alpha < 0 ? (int)(current >> 24) : alpha > 255 ? 255 : alpha;
        var nativeRgb = rgb < 0 ? current : unchecked((uint)rgb);
        return unchecked((uint)(nativeAlpha << 24)) | (nativeRgb & 0x00ffffff);
    }

    private void RecordTargetEvent(string value)
    {
        if (_recentTargetEvents.Count == 64)
            _recentTargetEvents.Dequeue();
        _recentTargetEvents.Enqueue(value);
    }
}

public readonly struct Sys4FieldTextureRecord
{
    public int SourceId { get; }
    public int Slot { get; }
    public uint NativeColorKey { get; }

    public Sys4FieldTextureRecord(int sourceId, int slot, uint nativeColorKey)
    {
        SourceId = sourceId;
        Slot = slot;
        NativeColorKey = nativeColorKey;
    }
}

public readonly struct Sys4FieldCommand2DARecord
{
    public Sys4FieldCommand2DARecord(int index, int first, int second, int third, int fourth,
        int fifth, int sixth, int seventh)
    {
        Index = index;
        First = first;
        Second = second;
        Third = third;
        Fourth = fourth;
        Fifth = fifth;
        Sixth = sixth;
        Seventh = seventh;
    }

    public int Index { get; }
    public int First { get; }
    public int Second { get; }
    public int Third { get; }
    public int Fourth { get; }
    public int Fifth { get; }
    public int Sixth { get; }
    public int Seventh { get; }
}

public readonly struct Sys4FieldCommand13ARecord
{
    public Sys4FieldCommand13ARecord(int index, int first, int second, int third, int fourth,
        int fifth)
    {
        Index = index;
        First = first;
        Second = second;
        Third = third;
        Fourth = fourth;
        Fifth = fifth;
        Sixth = 0;
        Seventh = 0;
    }

    public int Index { get; }
    public int First { get; }
    public int Second { get; }
    public int Third { get; }
    public int Fourth { get; }
    public int Fifth { get; }
    public int Sixth { get; }
    public int Seventh { get; }
}

public sealed class Sys4FieldCommand251Record
{
    public Sys4FieldCommand251Record(int[] values)
    {
        Values = Array.AsReadOnly((int[])values.Clone());
    }

    public IReadOnlyList<int> Values { get; }
}

public readonly struct Sys4FieldRectangleRecord
{
    public Sys4FieldRectangleRecord(int target, int left, int top, int right, int bottom,
        int alpha, uint color)
    {
        Target = target;
        Left = left;
        Top = top;
        Right = right;
        Bottom = bottom;
        Alpha = alpha;
        Color = color;
    }

    public int Target { get; }
    public int Left { get; }
    public int Top { get; }
    public int Right { get; }
    public int Bottom { get; }
    public int Alpha { get; }
    public uint Color { get; }
}

public readonly struct Sys4FieldBlitRecord
{
    public Sys4FieldBlitRecord(int source, int destination, int sourceLeft, int sourceTop,
        int sourceRight, int sourceBottom, int destinationLeft, int destinationTop,
        int destinationRight, int destinationBottom)
    {
        Source = source;
        Destination = destination;
        SourceLeft = sourceLeft;
        SourceTop = sourceTop;
        SourceRight = sourceRight;
        SourceBottom = sourceBottom;
        DestinationLeft = destinationLeft;
        DestinationTop = destinationTop;
        DestinationRight = destinationRight;
        DestinationBottom = destinationBottom;
    }

    public int Source { get; }
    public int Destination { get; }
    public int SourceLeft { get; }
    public int SourceTop { get; }
    public int SourceRight { get; }
    public int SourceBottom { get; }
    public int DestinationLeft { get; }
    public int DestinationTop { get; }
    public int DestinationRight { get; }
    public int DestinationBottom { get; }
}

public readonly struct Sys4FieldDrawOperation
{
    public Sys4FieldRectangleRecord? Rectangle { get; }
    public Sys4FieldBlitRecord? Blit { get; }

    public Sys4FieldDrawOperation(Sys4FieldRectangleRecord rectangle)
    {
        Rectangle = rectangle;
        Blit = null;
    }

    public Sys4FieldDrawOperation(Sys4FieldBlitRecord blit)
    {
        Rectangle = null;
        Blit = blit;
    }
}

// Native field renderer at engine +0x4A884 and its separate texture table at +0x56E60.
public sealed class Sys4FieldRenderState
{
    private readonly Dictionary<int, Sys4FieldTextureRecord> _textures = new();
    private readonly Dictionary<int, Sys4FieldCommand13ARecord> _commands13A = new();
    private readonly Dictionary<int, Sys4FieldCommand2DARecord> _commands2DA = new();
    private readonly Dictionary<int, Sys4FieldCommand251Record> _commands251 = new();
    private readonly List<Sys4FieldRectangleRecord> _rectangles = new();
    private readonly List<Sys4FieldBlitRecord> _blits = new();
    private readonly List<Sys4FieldDrawOperation> _drawOperations = new();
    private FieldVectorAnimation? _normalizedAnimation;
    private FieldVectorAnimation? _directAnimation;
    private uint _animationStart;

    public int TextureLoadCount { get; private set; }
    public int TextureReplacementCount { get; private set; }
    public int Command230Count { get; private set; }
    public int Command231Count { get; private set; }
    public int Last230Value { get; private set; }
    public int Last231First { get; private set; }
    public int Last231Second { get; private set; }
    public int Last231Third { get; private set; }
    public int Last231Fourth { get; private set; }
    public IReadOnlyDictionary<int, Sys4FieldTextureRecord> Textures => _textures;
    public IReadOnlyDictionary<int, Sys4FieldCommand13ARecord> Commands13A => _commands13A;
    public int Command13ACount { get; private set; }
    public IReadOnlyDictionary<int, Sys4FieldCommand2DARecord> Commands2DA => _commands2DA;
    public int Command2DACount { get; private set; }
    public IReadOnlyDictionary<int, Sys4FieldCommand251Record> Commands251 => _commands251;
    public int Command251Count { get; private set; }
    public IReadOnlyList<Sys4FieldRectangleRecord> Rectangles => _rectangles;
    public int RectangleCount => _rectangles.Count;
    public IReadOnlyList<Sys4FieldBlitRecord> Blits => _blits;
    public IReadOnlyList<Sys4FieldDrawOperation> DrawOperations => _drawOperations;
    public int BlitCount => _blits.Count;
    public int PresentRangeCount { get; private set; }
    public int LastPresentRangeStart { get; private set; }
    public int LastPresentRangeLength { get; private set; }
    public int ColorRangeCount { get; private set; }
    public int LastColorRangeStart { get; private set; }
    public int LastColorRangeLength { get; private set; }
    public uint LastColorRangeArgb { get; private set; }
    public int ViewResetCount { get; private set; }
    public int ViewSetupCount { get; private set; }
    public int ViewFirst { get; private set; }
    public int ViewSecond { get; private set; }
    public int ViewXRaw { get; private set; }
    public int ViewYRaw { get; private set; }
    public int ViewZRaw { get; private set; }
    public int NormalizedVectorWriteCount { get; private set; }
    public int NormalizedXRaw { get; private set; }
    public int NormalizedYRaw { get; private set; }
    public int NormalizedZRaw { get; private set; }
    public int DirectVectorWriteCount { get; private set; }
    public int DirectXRaw { get; private set; }
    public int DirectYRaw { get; private set; }
    public int DirectZRaw { get; private set; }
    public int TimedNormalizedVectorWriteCount { get; private set; }
    public int TimedDirectVectorWriteCount { get; private set; }
    public int LastNormalizedDelayMilliseconds { get; private set; }
    public int LastNormalizedDurationMilliseconds { get; private set; }
    public int LastDirectDelayMilliseconds { get; private set; }
    public int LastDirectDurationMilliseconds { get; private set; }
    public int TextureMaskDerivationCount { get; private set; }
    public int TextureColorKeyWriteCount { get; private set; }
    public int LastMaskFieldSlot { get; private set; }
    public int LastMaskSourceTextureId { get; private set; }

    public void LoadTexture(int sourceId, int slot, int rawColorKey)
    {
        if (_textures.ContainsKey(slot))
            TextureReplacementCount++;
        var nativeColorKey = rawColorKey < 0 ? 0u : 0xFF000000u | unchecked((uint)rawColorKey & 0x00FFFFFFu);
        _textures[slot] = new Sys4FieldTextureRecord(sourceId, slot, nativeColorKey);
        TextureLoadCount++;
    }

    // This is a FIELD presentation association, not a second native surface
    // bank. General surface replacement/release retires the association too.
    public void ForgetTexture(int slot) => _textures.Remove(slot);

    // Native 0x24B validates both tables, then derives the FIELD texture's byte mask from
    // the general renderer texture surface. Pixel realization belongs to the Unity presenter.
    public bool TryDeriveTextureMask(int fieldSlot, int sourceTextureId)
    {
        if (!_textures.ContainsKey(fieldSlot))
            return false;
        LastMaskFieldSlot = fieldSlot;
        LastMaskSourceTextureId = sourceTextureId;
        TextureMaskDerivationCount++;
        return true;
    }

    // Native 0x24C stores an ARGB color key converted to the texture's native pixel format.
    public bool TrySetTextureColorKey(int fieldSlot, int rawColorKey)
    {
        if (!_textures.TryGetValue(fieldSlot, out var texture))
            return false;
        var nativeColorKey = rawColorKey < 0
            ? 0u
            : 0xFF000000u | (unchecked((uint)rawColorKey) & 0x00FFFFFFu);
        _textures[fieldSlot] = new Sys4FieldTextureRecord(texture.SourceId, texture.Slot, nativeColorKey);
        TextureColorKeyWriteCount++;
        return true;
    }

    public void Submit230(int value)
    {
        Last230Value = value;
        Command230Count++;
    }

    public void Submit231(int first, int second, int third, int fourth)
    {
        Last231First = first;
        Last231Second = second;
        Last231Third = third;
        Last231Fourth = fourth;
        Command231Count++;
    }

    public void Submit13A(int index, int first, int second, int third, int fourth, int fifth)
    {
        _commands13A[index] = new Sys4FieldCommand13ARecord(index, first, second, third, fourth,
            fifth);
        Command13ACount++;
    }

    public void Submit2DA(int index, int first, int second, int third, int fourth, int fifth,
        int sixth, int seventh)
    {
        _commands2DA[index] = new Sys4FieldCommand2DARecord(index, first, second, third, fourth,
            fifth, sixth, seventh);
        Command2DACount++;
    }

    public bool TryGetCommand2DA(int index, out Sys4FieldCommand2DARecord record) =>
        _commands2DA.TryGetValue(index, out record);

    public void Submit251(int[] values)
    {
        if (values.Length != 12)
            throw new ArgumentException("FIELD command 0x251 requires twelve values.", nameof(values));
        _commands251[values[0]] = new Sys4FieldCommand251Record(values);
        Command251Count++;
    }

    public void SubmitRectangle(int target, int left, int top, int width, int height, int alpha,
        int rawColor)
    {
        var record = new Sys4FieldRectangleRecord(target, left, top,
            unchecked(left + width), unchecked(top + height), Math.Min(alpha, 255),
            0xFF000000u | (unchecked((uint)rawColor) & 0x00FFFFFFu));
        _rectangles.Add(record);
        _drawOperations.Add(new Sys4FieldDrawOperation(record));
    }

    public void SubmitBlit(int source, int destination, int sourceLeft, int sourceTop, int width,
        int height, int destinationLeft, int destinationTop)
    {
        var record = new Sys4FieldBlitRecord(source, destination, sourceLeft, sourceTop,
            unchecked(sourceLeft + width), unchecked(sourceTop + height), destinationLeft,
            destinationTop, unchecked(destinationLeft + width), unchecked(destinationTop + height));
        _blits.Add(record);
        _drawOperations.Add(new Sys4FieldDrawOperation(record));
    }

    public void PresentRange(int start, int length)
    {
        LastPresentRangeStart = start;
        LastPresentRangeLength = length;
        PresentRangeCount++;
    }

    public void SetColorRange(int start, int length, uint argb)
    {
        LastColorRangeStart = start;
        LastColorRangeLength = length;
        LastColorRangeArgb = argb;
        ColorRangeCount++;
    }

    public void ResetAndSetupView(int first, int second, float x, float y, float z)
    {
        ViewResetCount++;
        ViewFirst = first;
        ViewSecond = second;
        ViewXRaw = BitConverter.SingleToInt32Bits(x);
        ViewYRaw = BitConverter.SingleToInt32Bits(y);
        ViewZRaw = BitConverter.SingleToInt32Bits(z);
        NormalizedXRaw = NormalizedYRaw = NormalizedZRaw = 0;
        DirectXRaw = DirectYRaw = DirectZRaw = 0;
        _normalizedAnimation = null;
        _directAnimation = null;
        ViewSetupCount++;
    }

    public void SetNormalizedVector(float x, float y, float z)
    {
        NormalizedXRaw = BitConverter.SingleToInt32Bits(x);
        NormalizedYRaw = BitConverter.SingleToInt32Bits(y);
        NormalizedZRaw = BitConverter.SingleToInt32Bits(z);
        NormalizedVectorWriteCount++;
    }

    public void SetDirectVector(float x, float y, float z)
    {
        DirectXRaw = BitConverter.SingleToInt32Bits(x);
        DirectYRaw = BitConverter.SingleToInt32Bits(y);
        DirectZRaw = BitConverter.SingleToInt32Bits(z);
        DirectVectorWriteCount++;
    }

    // Native helpers 0x00478FB0/0x00479100 install delayed matrix channels on the
    // FIELD renderer. The scale helper receives percentages; the translation helper
    // receives direct coordinates. The renderer updater linearly blends the saved and
    // target matrices, then commits the target when its duration expires.
    public void SetTimedNormalizedVector(int delayMilliseconds, int durationMilliseconds,
        float x, float y, float z)
    {
        LastNormalizedDelayMilliseconds = delayMilliseconds;
        LastNormalizedDurationMilliseconds = durationMilliseconds;
        TimedNormalizedVectorWriteCount++;
        _normalizedAnimation = StartAnimation(delayMilliseconds, durationMilliseconds,
            BitConverter.Int32BitsToSingle(NormalizedXRaw),
            BitConverter.Int32BitsToSingle(NormalizedYRaw),
            BitConverter.Int32BitsToSingle(NormalizedZRaw), x, y, z);
        _animationStart = 0;
    }

    public void SetTimedDirectVector(int delayMilliseconds, int durationMilliseconds,
        float x, float y, float z)
    {
        LastDirectDelayMilliseconds = delayMilliseconds;
        LastDirectDurationMilliseconds = durationMilliseconds;
        TimedDirectVectorWriteCount++;
        _directAnimation = StartAnimation(delayMilliseconds, durationMilliseconds,
            BitConverter.Int32BitsToSingle(DirectXRaw),
            BitConverter.Int32BitsToSingle(DirectYRaw),
            BitConverter.Int32BitsToSingle(DirectZRaw), x, y, z);
        _animationStart = 0;
    }

    public bool AdvanceAnimations(int elapsedMilliseconds = 16)
    {
        var changed = AdvanceAnimation(ref _normalizedAnimation, elapsedMilliseconds,
            SetNormalizedVector);
        return AdvanceAnimation(ref _directAnimation, elapsedMilliseconds, SetDirectVector) || changed;
    }

    private static FieldVectorAnimation? StartAnimation(int delayMilliseconds,
        int durationMilliseconds, float startX, float startY, float startZ,
        float targetX, float targetY, float targetZ)
    {
        return new FieldVectorAnimation(delayMilliseconds, durationMilliseconds, startX, startY,
            startZ, targetX, targetY, targetZ);
    }

    // Native special record shares +0x34 across scale and translation channels.
    public bool UpdateAnimations(uint now)
    {
        if (_normalizedAnimation == null && _directAnimation == null) return false;
        if (_animationStart == 0) _animationStart = now;
        var changed = UpdateAnimation(ref _normalizedAnimation, now, SetNormalizedVector);
        changed |= UpdateAnimation(ref _directAnimation, now, SetDirectVector);
        if (_normalizedAnimation == null && _directAnimation == null) _animationStart = 0;
        return changed;
    }

    private bool UpdateAnimation(ref FieldVectorAnimation? animation, uint now,
        Action<float, float, float> apply)
    {
        if (animation == null) return false;
        var channel = animation;
        if (channel.DurationMilliseconds <= 0) { animation = null; return false; }
        var delayed = unchecked(_animationStart + (uint)channel.DelayMilliseconds);
        var end = unchecked(delayed + (uint)channel.DurationMilliseconds);
        if (now >= end)
        {
            apply(channel.TargetX, channel.TargetY, channel.TargetZ);
            animation = null;
            return true;
        }
        if (now <= delayed) return false;
        var elapsed = unchecked((int)(now - delayed));
        if (channel.ElapsedMilliseconds == elapsed) return false;
        channel.ElapsedMilliseconds = elapsed;
        float Blend(float start, float target) =>
            (start * (channel.DurationMilliseconds - elapsed) + target * elapsed) / channel.DurationMilliseconds;
        apply(Blend(channel.StartX, channel.TargetX), Blend(channel.StartY, channel.TargetY),
            Blend(channel.StartZ, channel.TargetZ));
        return true;
    }

    private static bool AdvanceAnimation(ref FieldVectorAnimation? animation,
        int elapsedMilliseconds, Action<float, float, float> apply)
    {
        if (animation == null)
            return false;
        animation.ElapsedMilliseconds += Math.Max(0, elapsedMilliseconds);
        if (animation.ElapsedMilliseconds <= animation.DelayMilliseconds)
            return false;
        var activeElapsed = animation.ElapsedMilliseconds - animation.DelayMilliseconds;
        var amount = animation.DurationMilliseconds == 0
            ? 1f
            : Math.Clamp(activeElapsed / (float)animation.DurationMilliseconds, 0f, 1f);
        apply(
            animation.StartX + (animation.TargetX - animation.StartX) * amount,
            animation.StartY + (animation.TargetY - animation.StartY) * amount,
            animation.StartZ + (animation.TargetZ - animation.StartZ) * amount);
        if (amount >= 1f)
            animation = null;
        return true;
    }

    private sealed class FieldVectorAnimation
    {
        public readonly int DelayMilliseconds;
        public readonly int DurationMilliseconds;
        public readonly float StartX;
        public readonly float StartY;
        public readonly float StartZ;
        public readonly float TargetX;
        public readonly float TargetY;
        public readonly float TargetZ;
        public int ElapsedMilliseconds;

        public FieldVectorAnimation(int delayMilliseconds, int durationMilliseconds,
            float startX, float startY, float startZ, float targetX, float targetY, float targetZ)
        {
            DelayMilliseconds = delayMilliseconds;
            DurationMilliseconds = durationMilliseconds;
            StartX = startX;
            StartY = startY;
            StartZ = startZ;
            TargetX = targetX;
            TargetY = targetY;
            TargetZ = targetZ;
        }
    }
}
}
