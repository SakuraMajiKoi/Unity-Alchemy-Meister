#nullable enable
using System;
namespace Kamidori.Scripting
{
//Required retained native source410/414 and41C..428 facts, not upload padding.
internal sealed class Sys4NativeSurfaceGeometry
{
    private int width,height;private Sys4NativeSourceRectangle bounds;private bool metricsKnown,boundsKnown;private int kind;private bool kindKnown;
    private int movieStatus42C;private bool movieStatusKnown;
    internal bool TryReadMovieStatus(out int value){value=movieStatus42C;return movieStatusKnown;}
    internal void SetMovieStatus(int value){movieStatus42C=value;movieStatusKnown=true;}
    internal int Width=>metricsKnown?width:throw new NotSupportedException("Uninitialized native source metrics remain unknown.");
    internal int Height=>metricsKnown?height:throw new NotSupportedException("Uninitialized native source metrics remain unknown.");
    internal bool MetricsKnown=>metricsKnown;
    internal int NativeKind418=>kindKnown?kind:throw new NotSupportedException("Captured source kind remains unknown.");
    internal Sys4NativeSourceRectangle Bounds=>boundsKnown?bounds:throw new NotSupportedException("Uninitialized native source bounds remain unknown.");
    internal Sys4NativeSurfaceGeometry(int width,int height,Sys4NativeSourceRectangle bounds)
    {this.width=width;this.height=height;this.bounds=bounds;metricsKnown=boundsKnown=true;}
    internal Sys4NativeSurfaceGeometry(){} //Native constructor does not initialize these words.
    internal void InitializeCreated(int authoredWidth,int authoredHeight,int authoredKind)
    {width=authoredWidth;height=authoredHeight;kind=authoredKind;kindKnown=true;bounds=new Sys4NativeSourceRectangle(0,0,width,height);metricsKnown=boundsKnown=true;SetMovieStatus(0);} //0046B020 successful creation42C=0.
    internal void SetBounds(Sys4NativeSourceRectangle value){bounds=value;boundsKnown=true;}
}
internal sealed class Sys4NativeSurfaceGeometryRegistry
{
    internal const int SourceCount=1000; //47BA80 unsigned source check
    private readonly Sys4NativeSurfaceGeometry?[] sources=new Sys4NativeSurfaceGeometry?[SourceCount];
    private readonly Sys4NativeGraphicsWaitState manager;
    private readonly int[] resourceIds=new int[SourceCount],releaseLocks=new int[SourceCount];
    private readonly bool[] resourceKnown=new bool[SourceCount],releaseKnown=new bool[SourceCount],movieKnown=new bool[SourceCount];
    private readonly Action?[] movieRetirement=new Action?[SourceCount],sourceRetirement=new Action?[SourceCount];
    private ISys4PreparedNativeSurfaceCreator? creator;
    private readonly int[] createdFlags=new int[SourceCount];private readonly bool[] createdFlagsKnown=new bool[SourceCount];
    private readonly uint[] descriptor720=new uint[SourceCount],descriptor724=new uint[SourceCount];
    private readonly bool[] descriptorMiddleKnown=new bool[SourceCount];
    private bool freshDescriptorsInitialized;
    private readonly uint[] descriptorBackup=new uint[SourceCount*5];
    private readonly bool[] descriptorBackupKnown=new bool[SourceCount*5];
    private bool descriptorBackupWritten;
    internal bool FreshDescriptorsInitialized=>freshDescriptorsInitialized;
    internal void InitializeFreshNativeDescriptors()
    {
        //40C2B0 (called by413E50 construction) ->478940; distinct from484DF0.
        if(!freshPointersInitialized||freshDescriptorsInitialized||!SourceSetupAllowed)
            throw new InvalidOperationException("Native descriptor reset requires reached pristine engine initialization");
        for(var id=0;id<SourceCount;id++)if(sources[id]!=null||resourceKnown[id]||createdFlagsKnown[id]||colorKeysKnown[id])
            throw new InvalidOperationException("Fresh native descriptor reset cannot replace reached writes");
        for(var id=0;id<SourceCount;id++){
            resourceIds[id]=-1;colorKeys[id]=descriptor720[id]=descriptor724[id]=0;createdFlags[id]=0;
            resourceKnown[id]=colorKeysKnown[id]=createdFlagsKnown[id]=descriptorMiddleKnown[id]=true;
        }
        freshDescriptorsInitialized=true;
        CaptureDescriptorBackupForCommand(); //478940 initializes the separate5538 bank too.
    }
    //Opcode258 (423090): bit0 is word2 (+720), bit1 word3 (+724), each written to the
    //live bank and to the5538 backup. Word2 is the reload flag that40FAA0@410C54 reads.
    internal void SetDescriptorFlagsForCommand(int slot,int mask)
    {
        if((uint)slot>=SourceCount)throw new ArgumentOutOfRangeException(nameof(slot));
        WriteDescriptorFlags(slot,(uint)(mask&1),(uint)(mask>>1&1));
    }
    //Opcode259 (417F30) clears the same two words of all1000 rows in both banks.
    internal void ResetDescriptorFlagsForCommand(){for(int n=0;n<SourceCount;n++)WriteDescriptorFlags(n,0,0);}
    private void WriteDescriptorFlags(int slot,uint word2,uint word3)
    {
        descriptor720[slot]=descriptorBackup[slot*5+2]=word2;descriptor724[slot]=descriptorBackup[slot*5+3]=word3;
        descriptorMiddleKnown[slot]=descriptorBackupKnown[slot*5+2]=descriptorBackupKnown[slot*5+3]=true;
    }
    internal void CaptureDescriptorBackupForCommand()
    {CopyDescriptorWords(descriptorBackup,descriptorBackupKnown);descriptorBackupWritten=true;}
    internal bool TryReadDescriptorBackup(int slot,int word,out uint value)
    {
        value=0;if((uint)slot>=SourceCount||(uint)word>=5||!descriptorBackupWritten||!descriptorBackupKnown[slot*5+word])return false;
        value=descriptorBackup[slot*5+word];return true;
    }
    internal void CopyDescriptorWords(uint[] words,bool[] known)
    {
        if(words==null||known==null||words.Length!=SourceCount*5||known.Length!=words.Length||!SourceSetupAllowed)
            throw new InvalidOperationException("Native descriptor snapshot requires exact inactive 20000-byte bank");
        for(var id=0;id<SourceCount;id++){
            var at=id*5;words[at]=unchecked((uint)resourceIds[id]);words[at+1]=colorKeys[id];
            words[at+2]=descriptor720[id];words[at+3]=descriptor724[id];words[at+4]=unchecked((uint)createdFlags[id]);
            known[at]=resourceKnown[id];known[at+1]=colorKeysKnown[id];known[at+2]=known[at+3]=descriptorMiddleKnown[id];known[at+4]=createdFlagsKnown[id];
        }
    }
    private ISys4PreparedNativeSurfaceWriter? writer;
    private ISys4PreparedNativeSurfaceCopier? copier;
    private int lockedSourceB610;private bool lockedSourceKnown;private Sys4NativeSurfaceGeometry? lockedGeometry;
    private bool textureLockOperation;private int pendingTextureSlot;private Sys4NativeSurfaceGeometry? pendingTextureGeometry;
    internal bool IsTextureLockOperation(int slot,Sys4NativeSurfaceGeometry geometry)=>textureLockOperation&&pendingTextureSlot==slot&&ReferenceEquals(pendingTextureGeometry,geometry);
    internal bool TryReadLockedSourceB610(out int slot){slot=lockedSourceB610;return lockedSourceKnown;}
    internal bool IsTextureWriteActive(int slot,Sys4NativeSurfaceGeometry geometry)=>lockedGeometry!=null&&lockedSourceKnown&&lockedSourceB610==slot&&ReferenceEquals(lockedGeometry,geometry)&&IsCurrent(slot,geometry);
    internal bool BeginTextureWriteForCommand(int slot,out int pitch)
    {
        pitch=0;
        if(!SourceSetupAllowed||(uint)slot>=SourceCount||sources[slot]==null||writer is not ISys4PreparedNativeSurfaceLock owner)return false;
        var geometry=sources[slot]!;textureLockOperation=true;pendingTextureSlot=slot;pendingTextureGeometry=geometry;
        try{var result=owner.Lock(slot,geometry,out pitch);if(result!=0)return false;lockedSourceB610=slot;lockedSourceKnown=true;lockedGeometry=geometry;return true;}
        finally{textureLockOperation=false;pendingTextureGeometry=null;}
    }
    internal bool EndTextureWriteForCommand(int slot)
    {
        if(textureLockOperation||lockedGeometry==null||!IsTextureWriteActive(slot,lockedGeometry)||writer is not ISys4PreparedNativeSurfaceLock owner)return false;
        textureLockOperation=true;pendingTextureSlot=slot;pendingTextureGeometry=lockedGeometry;
        try{if(owner.Unlock(slot,lockedGeometry)!=0)return false;lockedSourceB610=-1;lockedSourceKnown=true;lockedGeometry=null;return true;}
        finally{textureLockOperation=false;pendingTextureGeometry=null;}
    }
    internal bool ZeroTextureRowsForCommand(int slot,int physicalHeight)
    {
        if((uint)slot>=SourceCount||lockedGeometry==null||!IsTextureWriteActive(slot,lockedGeometry)||writer is not ISys4PreparedNativeSurfaceZeroRows owner)return false;
        return owner.ZeroRows(slot,lockedGeometry,physicalHeight)==0;
    }
    internal void PrepareWriter(ISys4PreparedNativeSurfaceWriter backend)
    {
        if(!SourceSetupAllowed||backend==null||!backend.IsOwnedBy(this))throw new ArgumentException("Native source writer requires same inactive source table.");writer=backend;
    }
    internal bool FillForCommand(int id,Sys4NativeSourceRectangle rectangle,uint rgb,int alpha)
    {
        if((uint)id>=SourceCount)return false; //Native writes out-of-table metadata before error; policy remains gated.
        createdFlags[id]=1;createdFlagsKnown[id]=true;
        var source=sources[id];if(source==null)return false;
        var bounds=source.Bounds;
        var clipped=new Sys4NativeSourceRectangle(Math.Max(rectangle.Left,bounds.Left),Math.Max(rectangle.Top,bounds.Top),Math.Min(rectangle.Right,bounds.Right),Math.Min(rectangle.Bottom,bounds.Bottom));
        if(clipped.Left>=clipped.Right||clipped.Top>=clipped.Bottom)return true;
        return writer!=null&&writer.Fill(id,source,clipped,rgb,alpha)==0;
    }
    internal bool TryReadCreatedFlag728(int id,out int value){value=0;if((uint)id>=SourceCount||!createdFlagsKnown[id])return false;value=createdFlags[id];return true;}
    internal void PrepareCopier(ISys4PreparedNativeSurfaceCopier backend)
    {
        if(!SourceSetupAllowed||backend==null||!backend.IsOwnedBy(this))throw new ArgumentException("Native copy requires same inactive source table.");
        copier=backend;
    }
    internal bool CopyForCommand(int sourceId,int destinationId,Sys4NativeSourceRectangle sourceRectangle,Sys4NativeSourceRectangle destinationRectangle)
    {
        if(!SourceSetupAllowed)throw new InvalidOperationException("Native copy cannot overlap source/manager ownership.");
        if((uint)destinationId>=SourceCount)return false; //Native out-of-table metadata writes remain unsupported.
        createdFlags[destinationId]=1;createdFlagsKnown[destinationId]=true;
        if((uint)sourceId>=SourceCount)return false;
        var source=sources[sourceId];if(source==null)return false;
        var destination=sources[destinationId];if(destination==null)return false;
        if(!Sys4NativeSurfaceCopy.Clip(ref sourceRectangle,ref destinationRectangle,source.Bounds,destination.Bounds))return true;
        return copier!=null&&copier.Copy(sourceId,source,sourceRectangle,destinationId,destination,destinationRectangle);
    }
    private ISys4PreparedNativeSurfaceLoader? loader,resolvedOwner;
    private Sys4NativeResolvedImage? resolvedImage;private bool resolving,creating,loading,releasing;
    private readonly uint[] colorKeys=new uint[SourceCount];private readonly bool[] colorKeysKnown=new bool[SourceCount];
    internal bool TryReadColorKey71C(int id,out uint value){value=0;if((uint)id>=SourceCount||!colorKeysKnown[id])return false;value=colorKeys[id];return true;}
    internal bool SourceSetupAllowed=>!manager.ManagerPassActive&&!resolving&&!creating&&!loading&&!releasing&&resolvedImage==null&&lockedGeometry==null&&!textureLockOperation;
    internal bool SourceInitializationActive=>!manager.ManagerPassActive&&(creating||loading)&&lockedGeometry==null;
    private bool freshPointersInitialized;
    internal void InitializeFreshNativeOwnership()
    {
        if(freshPointersInitialized||!SourceSetupAllowed||lockedSourceKnown)throw new InvalidOperationException("Fresh source ownership requires pristine inactive setup.");
        for(var id=0;id<SourceCount;id++)
            if(sources[id]!=null||resourceKnown[id]||releaseKnown[id]||movieKnown[id]||createdFlagsKnown[id]||colorKeysKnown[id])
                throw new InvalidOperationException("Fresh source ownership cannot overwrite captured native state.");
        for(var id=SourceCount-1;id>=0;id--){releaseLocks[id]=0;releaseKnown[id]=movieKnown[id]=true;}
        freshPointersInitialized=true; //718/71C/728 deliberately remain unknown.
        lockedSourceB610=-1;lockedSourceKnown=true; //484DF0@484F43
    }
    internal void PrepareLoader(ISys4PreparedNativeSurfaceLoader backend)
    {
        if(!SourceSetupAllowed||backend==null||!backend.IsOwnedBy(this))throw new ArgumentException("Image loader requires same inactive source table.");
        loader=backend;
    }
    internal Sys4NativeResolvedImage? ResolveImageForCommand(int sourceId)
    {
        if(lockedGeometry!=null||textureLockOperation)throw new InvalidOperationException("Native image resolve cannot cross texture writer ownership.");
        if(loader==null)return null;
        if(resolving||creating||resolvedImage!=null)throw new InvalidOperationException("Prepared image resolution cannot reenter.");
        resolving=true;var owner=loader;
        try
        {
            var image=owner.Resolve(sourceId)??throw new InvalidOperationException("Native resolve returned no prepared archive lease.");
            if(image.SourceId!=sourceId){owner.Release(image);throw new InvalidOperationException("Prepared archive lease differs from requested source.");}
            resolvedImage=image;resolvedOwner=owner;return image;
        }
        finally{resolving=false;}
    }
    internal void ReleaseResolvedImage(Sys4NativeResolvedImage image)
    {
        if(resolving||creating||loading||releasing)throw new InvalidOperationException("Image release cannot reenter or cross source initialization.");
        if(!ReferenceEquals(image,resolvedImage)||resolvedOwner==null)throw new InvalidOperationException("Resolved image lease is not current same-table owner.");
        releasing=true;
        try{resolvedOwner.Release(image);}finally{resolvedImage=null;resolvedOwner=null;releasing=false;}
    }
    internal bool LoadForCommand(Sys4NativeResolvedImage image,int id,uint colorKey,bool divided)
    {
        if(lockedGeometry!=null||textureLockOperation)throw new InvalidOperationException("Native source load cannot cross held texture writer.");
        if(resolving||creating||loading||releasing)throw new InvalidOperationException("Image initialization cannot reenter.");
        if(!ReferenceEquals(image,resolvedImage)||resolvedOwner==null)throw new InvalidOperationException("Load requires current same-table resolved archive lease.");
        if((uint)id>=SourceCount||loader==null||sources[id]!=null&&sourceRetirement[id]==null)return false;
        loading=true;
        try
        {
        if(sources[id]!=null)sourceRetirement[id]!();sources[id]=null;sourceRetirement[id]=null;
        var loaded=loader.Construct(id,divided)??throw new InvalidOperationException("Native loaded source construction returned no owner.");
        if(loaded.Geometry.MetricsKnown)throw new InvalidOperationException("Native loaded source constructor cannot fabricate initialized dimensions.");
        sources[id]=loaded.Geometry;sourceRetirement[id]=loaded.Retire;
        if(!loader.Initialize(loaded,image,colorKey,divided)){resourceIds[id]=-1;resourceKnown[id]=true;return false;}
        if(!loaded.Geometry.MetricsKnown)throw new InvalidOperationException("Successful native source initialization must publish recovered dimensions.");
        loader.Bind(id,loaded);
        resourceIds[id]=divided?-1:image.SourceId;resourceKnown[id]=true;
        colorKeys[id]=colorKey;colorKeysKnown[id]=true;createdFlags[id]=0;createdFlagsKnown[id]=true;return true;
        }
        finally{loading=false;}
    }
    //47B700 file-handle loader changes A5A8 only, unlike the archive-load
    //wrapper. It does not rewrite718/71C/728 or retire the separate movie bank.
    internal bool LoadFileForCommand735(int id,ISys4PreparedNativeSurfaceLoader owner,Func<Sys4NativeResolvedImage> parse)
    {
        if(!SourceSetupAllowed||!owner.IsOwnedBy(this))throw new InvalidOperationException("File image load requires matching inactive source owner.");
        if((uint)id>=SourceCount||sources[id]!=null&&sourceRetirement[id]==null)
            throw new NotSupportedException("File image destination lacks proven native ownership.");
        loading=true;Sys4NativeResolvedImage? image=null;
        try
        {
            if(sources[id]!=null)sourceRetirement[id]!();sources[id]=null;sourceRetirement[id]=null;
            image=parse(); //47B733..75A destroys old resource BEFORE reading header.
            var source=owner.Construct(id,false)??throw new InvalidOperationException("File image construction returned no owner.");
            if(source.Geometry.MetricsKnown)throw new InvalidOperationException("File image constructor fabricated dimensions.");
            sources[id]=source.Geometry;sourceRetirement[id]=source.Retire;
            if(!owner.Initialize(source,image,0,false))return false;
            if(!source.Geometry.MetricsKnown)throw new InvalidOperationException("File image initialization lacks geometry.");
            owner.Bind(id,source);return true;
        }
        finally{try{if(image!=null)owner.Release(image);}finally{loading=false;}}
    }
    internal void PrepareCreator(ISys4PreparedNativeSurfaceCreator backend)
    {
        if(!SourceSetupAllowed||backend==null||!backend.IsOwnedBy(this))throw new ArgumentException("Created source backend requires same inactive source table.");
        creator=backend;
    }
    internal bool CreateForCommand(int id,int width,int height,int kind)
    {
        if(lockedGeometry!=null||textureLockOperation)throw new InvalidOperationException("Native source creation cannot cross held texture writer.");
        if(resolving||creating||resolvedImage!=null)throw new InvalidOperationException("Prepared source creation cannot reenter or cross archive lease.");
        if((uint)id>=SourceCount||creator==null||sources[id]!=null&&sourceRetirement[id]==null)return false;
        creating=true;
        try
        {
        resourceIds[id]=-1;resourceKnown[id]=true;createdFlags[id]=1;createdFlagsKnown[id]=true;
        if(sources[id]!=null)sourceRetirement[id]!();
        sources[id]=null;sourceRetirement[id]=null;
        var created=creator.Construct(id,kind==3)??throw new InvalidOperationException("Native source construction returned no owner.");
        if(created.Geometry.MetricsKnown)throw new InvalidOperationException("Native source constructor cannot fabricate initialized dimensions.");
        sources[id]=created.Geometry;sourceRetirement[id]=created.Retire;
        var result=creator.Initialize(created,width,height,kind);
        if(result!=0)return false; //Native failure retains newly assigned, uninitialized source.
        created.Geometry.InitializeCreated(width,height,kind);creator.Bind(id,created);return true;
        }
        finally{creating=false;}
    }
    internal void CaptureReleaseFactsForSetup(int id,int resourceId,int releaseLock,Action? retireMovie,Action? retireSource)
    {
        if((uint)id>=SourceCount||!SourceSetupAllowed)throw new InvalidOperationException("Release facts require valid inactive manager setup.");
        resourceIds[id]=resourceId;releaseLocks[id]=releaseLock;resourceKnown[id]=releaseKnown[id]=movieKnown[id]=true;
        movieRetirement[id]=retireMovie;sourceRetirement[id]=retireSource;
    }
    internal bool TryReadResourceIdentity(int id,out int resourceId)
    {
        resourceId=0;if((uint)id>=SourceCount||!resourceKnown[id])return false;resourceId=resourceIds[id];return true;
    }
    internal void BindMovieRetirementForSetup(int id,Sys4NativeSurfaceGeometry geometry,Action retireMovie)
    {
        if(!SourceSetupAllowed||!IsCurrent(id,geometry)||retireMovie==null)
            throw new InvalidOperationException("Movie retirement requires same current inactive canonical source.");
        //Movie bank56E60 is distinct from source718/71C/728/B638 facts.
        movieKnown[id]=true;movieRetirement[id]=retireMovie;
    }
    internal bool RetireMovieForCommand(int id)
    {
        if(lockedGeometry!=null||textureLockOperation)throw new InvalidOperationException("Native movie retirement cannot cross texture writer ownership.");
        if((uint)id>=SourceCount||!movieKnown[id])return false;
        movieRetirement[id]?.Invoke();movieRetirement[id]=null;return true;
    }
    internal bool ReleaseForCommand(int id)
    {
        if(lockedGeometry!=null||textureLockOperation)throw new InvalidOperationException("Native source release cannot cross held texture writer.");
        if((uint)id>=SourceCount||!releaseKnown[id])return false;
        if(releaseLocks[id]!=0)return true;
        if(sources[id]!=null&&sourceRetirement[id]==null)return false;
        resourceIds[id]=-1;resourceKnown[id]=true;
        if(sources[id]!=null)sourceRetirement[id]!();
        sources[id]=null;sourceRetirement[id]=null;return true;
    }
    internal Sys4NativeSurfaceGeometryRegistry(Sys4NativeGraphicsWaitState manager)=>this.manager=manager;
    internal bool IsOwnedBy(Sys4NativeGraphicsWaitState owner)=>ReferenceEquals(manager,owner);
    internal Sys4NativeSurfaceGeometry CaptureForSetup(int id,int width,int height,Sys4NativeSourceRectangle bounds)
    {
        if((uint)id>=SourceCount||!SourceSetupAllowed)throw new InvalidOperationException("Source geometry capture requires valid inactive manager setup.");
        var geometry=new Sys4NativeSurfaceGeometry(width,height,bounds);sources[id]=geometry;return geometry;
    }
    internal void RetireForSetup(int id)
    {
        if((uint)id>=SourceCount||!SourceSetupAllowed)throw new InvalidOperationException("Source geometry retirement requires valid inactive manager setup.");
        sources[id]=null;
    }
    internal bool IsCurrent(int id,Sys4NativeSurfaceGeometry geometry)=>
        (uint)id<SourceCount&&ReferenceEquals(sources[id],geometry);
    internal bool TryReadTextSource(int slot,out Sys4NativeSurfaceGeometry? geometry)
    {
        geometry=null;if((uint)slot>=SourceCount)return false;
        geometry=sources[slot];return true;
    }
    internal void ReadMetrics(int id,out int width,out int height)
    {
        if((uint)id>=SourceCount)throw new ArgumentOutOfRangeException(nameof(id));
        if(!TryReadMetrics(id,out width,out height))throw new NotSupportedException("Uninitialized native source metrics remain unknown.");
    }
    internal bool TryReadMetrics(int id,out int width,out int height)
    {
        width=height=0;if((uint)id>=SourceCount)return false;
        var source=sources[id];if(source==null)return true;if(!source.MetricsKnown)return false;
        width=source.Width;height=source.Height;return true;
    }
    internal bool WriteBoundsExisting(int id,Sys4NativeSourceRectangle bounds)
    {
        if((uint)id>=SourceCount||sources[id]==null)return false;
        sources[id]!.SetBounds(bounds);return true;
    }
}
}
