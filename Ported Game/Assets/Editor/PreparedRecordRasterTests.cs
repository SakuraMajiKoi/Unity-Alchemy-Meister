using System;
using System.IO;
using System.Diagnostics;
using System.Security.Cryptography;
using Kamidori.Runtime;
using Kamidori.Vfs;
using Kamidori.Scripting;
internal static class PreparedRecordRasterTests
{
    private sealed class RangeHost:ISys4NativeRangeRenderHost,ISys4NativeConfiguredViewOwner,ISys4NativeRawRecordOwner
    {
        internal readonly Sys4PreparedTargetRaster Raster;internal readonly Sys4NativeGraphicsWaitState Manager;
        internal readonly Sys4NativeRecordRegistry Registry;internal readonly Sys4PreparedConfiguredViewHost View;
        internal Sys4PreparedRecordRasterHost RecordHost;internal int Visits,Begins,Ends,QueueClears;internal bool FailBegin;
        internal RangeHost(Sys4PreparedTargetRaster raster,Sys4NativeGraphicsWaitState manager,Sys4NativeRecordRegistry registry,Sys4PreparedConfiguredViewHost view,Sys4PreparedRecordRasterHost host)
        {Raster=raster;Manager=manager;Registry=registry;View=view;RecordHost=host;}
        public Sys4NativeConfiguredViewState ConfiguredViewState=>View.State;
        public Sys4NativeRecordRegistry NativeRecordRegistry=>Registry;
        public int SelectedTargetB548=>0;public int OuterCompositeB61C=>1;public int DeviceMode48C=>0;public int OverlayB634=>0;
        public int PhysicalBeginScene(){Begins++;return FailBegin?unchecked((int)0x8876086c):Raster.BeginScene();}
        public int PhysicalEndScene(){Ends++;return Raster.EndScene();}
        public void SelectTarget(int id){throw new InvalidOperationException("Unexpected target selection in captured fixture");}
        public void SaveAndResetOuterMatrix(){}public void RestoreOuterMatrix(){}
        public void UpdateConfiguredView()=>View.Update(Manager.ClockB56C);
        public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState manager){if(!ReferenceEquals(manager,Manager)||clock!=Manager.ClockB56C)throw new InvalidOperationException("Captured owner mismatch");}
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState manager){Visits++;RecordHost.DrawForManager(id);}
        public void DrawOverlay(){throw new InvalidOperationException("Unexpected overlay");}
        public void PublishTarget38(){throw new InvalidOperationException("Unexpected publish38");}
        public void PresentBackbuffer(){throw new InvalidOperationException("Unexpected present");}
        public void ClearQueuedWork(){QueueClears++;}
    }
    private sealed class CacheInput:ISys4NativeFlaggedInputHost
    {public uint ReadHeldActionMask()=>0;public uint ReadFlaggedActionMask()=>0;public uint ReadConsumingActionMask()=>0;public void ConsumeEdges(){}}
    private sealed class CacheBgm:ISys4NativeBgmFadeBackend
    {public int ReadStoredBaseVolume()=>10000;public void SetBaseAndPhysicalVolume(int value){}public void StoreBaseVolume(int value){}public void ApplyPhysicalVolume(int value){}public void Start(int id,int loop){}public bool IsPlaying()=>false;public void Stop(){}}
    private sealed class CreatedBackend:ISys4PreparedNativeSurfaceCreator
    {
        private readonly Sys4NativeSurfaceGeometryRegistry sources;private readonly Sys4PreparedRecordRasterHost host;
        private readonly Sys4PreparedTargetRaster.SourceToken token;private readonly int edge;
        internal CreatedBackend(Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedRecordRasterHost host,Sys4PreparedTargetRaster.SourceToken token,int edge)
        {this.sources=sources;this.host=host;this.token=token;this.edge=edge;}
        public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry owner)=>ReferenceEquals(owner,sources);
        public Sys4NativeCreatedSurface Construct(int slot,bool divided)=>new Sys4NativeCreatedSurface(()=>{});
        //Supplied prepared synthetic pixels only. Not native blank-pixel/format proof.
        public int Initialize(Sys4NativeCreatedSurface surface,int width,int height,int kind)=>width==24&&height==16&&kind==0?0:-1;
        public void Bind(int slot,Sys4NativeCreatedSurface source)=>host.PrepareSource(slot,1,token,edge,source.Geometry);
    }
    internal static void Run(string fixture,string output)
    {
        PreparedSelectedTargetSpriteTests.Run(output);
        PreparedCreatedRenderTargetTests.Run(output);
        PreparedMutableSourceTests.Run(output);
        var input=File.ReadAllBytes(Path.Combine(fixture,"connection.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"native-rgba-0.bin"));
        if(!File.ReadAllBytes(Path.Combine(fixture,"native-rgba-1.bin")).AsSpan().SequenceEqual(oracle))throw new InvalidOperationException("Record GPU oracle repeats differ.");
        int I(int at)=>BitConverter.ToInt32(input,at);
        var count=I(4);var width=I(8);var height=I(12);var sw=I(16);var sh=I(20);var edge=I(24);var pixelLength=I(28);var checks=0;var pixels=0;
        void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Copied record raster: "+message);}
        Check(count==64&&input.Length==32+pixelLength+168*count&&oracle.Length==12+count*width*height*4,"complete independent physical fixture");
        var bytes=new byte[pixelLength];Buffer.BlockCopy(input,32,bytes,0,pixelLength);var identity=new uint[16];for(var n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0;
        var pixelVm=new Sys4Vm();var manager=new Sys4NativeGraphicsWaitState(pixelVm.TransitionState);var registry=new Sys4NativeRecordRegistry(manager);var viewState=new Sys4NativeConfiguredViewState(manager);
        var view=new Sys4PreparedConfiguredViewHost(viewState,manager,identity,()=>new Sys4NativeAdjustedPivot(0,0,0));
        var raw=new uint[185];Sys4NativeRecordInitializer.ResetWords(raw);registry.AddRetainedForSetup(1,raw);
        var drawFlags=0;var facts=new Sys4NativeSpriteDrawFacts(1,0,0,0,false,false,new Sys4NativeWindowGeometry(1,0,0,0,1,1),identity,identity,identity,identity);
        Sys4NativeSpriteDrawFacts Capture(int id)=>new Sys4NativeSpriteDrawFacts(facts.Outer,facts.Selected,facts.OuterMatrixEnabled,drawFlags,facts.PerspectiveTranslation,facts.Expand,facts.Window,facts.WindowMatrix,facts.OuterScale,facts.OuterRotation,facts.OuterTranslation);
        using(var raster=new Sys4PreparedTargetRaster())
        {
            raster.PrepareSource(1,sw,sh,edge,bytes);raster.PrepareTarget(2,width,height);var token=raster.PreparedSource(1);var target=raster.PreparedTarget(2);
            var projection=new uint[16];Buffer.BlockCopy(input,32+pixelLength+104,projection,0,64);
            var sprite10=new Sys4PreparedSpriteRasterHost(raster,2,target,projection,16,10,identity);var sprite12=new Sys4PreparedSpriteRasterHost(raster,2,target,projection,16,12,identity);
            var host10=new Sys4PreparedRecordRasterHost(registry,manager,view,sprite10,Capture);var host12=new Sys4PreparedRecordRasterHost(registry,manager,view,sprite12,Capture);
            // Supplied native bounds are independent of17x13 upload dimensions.
            var bounds=new Sys4NativeSourceRectangle(0,0,24,16);var geometry=registry.Surfaces.CaptureForSetup(64,31,29,bounds);host10.PrepareSource(64,1,token,edge,geometry);host12.PrepareSource(64,1,token,edge,geometry);
            var foreign=new Sys4NativeRecordRegistry(manager).Surfaces.CaptureForSetup(64,31,29,bounds);var foreignRejected=false;try{host10.PrepareSource(64,1,token,edge,foreign);}catch(ArgumentException){foreignRejected=true;}Check(foreignRejected,"foreign same-ID geometry rejected before binding");
            var directRejected=false;try{host10.Draw(1);}catch(InvalidOperationException){directRejected=true;}Check(directRejected,"physical copied host rejects direct invocation without registry ownership");
            var rangeHost=new RangeHost(raster,manager,registry,view,host10);
            var resources=new Sys4RenderState();var device=new Sys4NativeDeviceSceneState(0,0,0);
            var range=new Sys4NativeRangeRenderPass(resources,registry,device,manager,rangeHost);range.PrepareRecordTraversal();
            var extreme=new uint[185];Sys4NativeRecordInitializer.ResetWords(extreme);extreme[0]=0x10000;extreme[1]=999;
            registry.AddRetainedForSetup(int.MinValue,extreme);registry.AddRetainedForSetup(int.MaxValue,extreme);
            var rgba=new byte[width*height*4];var stored=registry.RequireExisting(1);
            for(var n=0;n<count;n++)
            {
                var at=32+pixelLength+168*n;Sys4NativeRecordInitializer.ResetWords(raw);raw[0]=1;raw[1]=64;raw[0x68/4]=1;
                for(var j=0;j<4;j++)raw[2+j]=BitConverter.ToUInt32(input,at+4*j);
                for(var j=0;j<3;j++)raw[9+j]=BitConverter.ToUInt32(input,at+16+4*j);
                raw[0x60/4]=BitConverter.ToUInt32(input,at+28);raw[0x30/4]=BitConverter.ToUInt32(input,at+32);Buffer.BlockCopy(input,at+40,raw,0x6c,64);
                stored.RestoreRetainedWords(raw);viewState.SetRange(1,n%2==0?1:0);drawFlags=n%4==0?1:0;
                raster.Clear(2);manager.CaptureManagerClock((uint)(100+n));
                if(n%2==0)
                {
                    registry.RequireExisting(int.MinValue).RestoreRetainedWords(extreme);registry.RequireExisting(int.MaxValue).RestoreRetainedWords(extreme);
                    rangeHost.RecordHost=I(at+36)==10?host10:host12;Check(range.Execute(1,1,manager.ClockB56C),"canonical raw range physical draw succeeds");
                    Check(registry.RequireExisting(int.MinValue).Word(0)==0&&registry.RequireExisting(int.MaxValue).Word(0)==0,"inactive/out-of-range signed extremes lose suppression");
                    Check(!manager.ManagerPassActive&&device.Active458==0&&device.Ended460==1,"raw range owns manager/device tail");
                }
                else{Check(raster.BeginScene()==0,"outer scene begins");manager.BeginManager(true);Check(registry.DrawCopied(1,I(at+36)==10?host10:host12),"record physical draw succeeds");manager.EndManager();Check(raster.EndScene()==0,"outer scene ends");}
                Check(stored.RetainedWordsEqual(raw),"static raw185 commits unchanged after physical return");raster.Read(2,rgba);
                for(var pixel=0;pixel<rgba.Length;pixel+=4){pixels++;var expected=12+n*rgba.Length+pixel;if(rgba[pixel]!=oracle[expected]||rgba[pixel+1]!=oracle[expected+1]||rgba[pixel+2]!=oracle[expected+2]||rgba[pixel+3]!=oracle[expected+3])throw new InvalidOperationException("Copied record pixel mismatch case"+n+" pixel"+pixel/4);}
            }
            // Whole manager includes signed extremes; suppressed flags clear before next pass.
            extreme[0]=0x10001;registry.RequireExisting(int.MaxValue).RestoreRetainedWords(extreme);var visits=rangeHost.Visits;
            Check(range.ExecuteFrame(manager.ClockB56C)&&rangeHost.Visits==visits+1&&registry.RequireExisting(int.MaxValue).Word(0)==1,"whole raw manager skips suppressed active extreme, then clears it");
            visits=rangeHost.Visits;Check(range.ExecuteFrame(manager.ClockB56C)&&rangeHost.Visits==visits+2,"next whole manager visits active signed extreme/missing source");
            rangeHost.FailBegin=true;manager.RequestForceCompletion();var pending=manager.PendingB57C;var dirty=manager.DirtyB574;visits=rangeHost.Visits;
            Check(!range.ExecuteFrame(manager.ClockB56C)&&rangeHost.Visits==visits&&manager.ForceB578==1&&manager.PendingB57C==pending&&manager.DirtyB574==dirty,"failed physical begin preserves manager force/pending/dirty and raw records");rangeHost.FailBegin=false;
            Check(range.ExecuteFrame(manager.ClockB56C)&&manager.ForceB578==0,"next successful raw manager consumes retained force");
            Sys4NativeRecordInitializer.ResetWords(raw);raw[0]=1;raw[1]=65;raw[4]=raw[5]=1;stored.RestoreRetainedWords(raw);stored.SetTimedTranslation(0,100,2,3,0);
            manager.ObserveClock(1000);manager.BeginManager(true);Check(!registry.DrawCopied(1,host10)&&stored.Word(0x34)==1000&&manager.PendingB57C==1,"missing source still commits evaluated start/pending after false");manager.EndManager();
            manager.ObserveClock(1100);manager.BeginManager(true);Check(!registry.DrawCopied(1,host10)&&stored.Word(0x58)==0&&stored.Word(0x19c)==0x40000000&&manager.PendingB57C==0,"missing source endpoint writes back despite false result");manager.EndManager();
            stored.SetDraw(64,25,0,30,1,0,0,0);manager.BeginManager(true);Check(registry.DrawCopied(1,host10),"empty native bounds clip succeeds without outer physical scene");manager.EndManager();
            raster.Read(2,rgba);var beforeEmpty=(byte[])rgba.Clone();registry.Surfaces.WriteBoundsExisting(64,new Sys4NativeSourceRectangle(0,0,0,0));
            stored.SetDraw(64,0,0,1,1,0,0,0);manager.BeginManager(true);Check(registry.DrawCopied(1,host10),"mutable captured bounds clip immediately without physical scene");manager.EndManager();raster.Read(2,rgba);Check(rgba.AsSpan().SequenceEqual(beforeEmpty),"empty live bounds preserve rendered target");
            registry.Surfaces.WriteBoundsExisting(64,bounds);
            var retiredRegistry=new Sys4NativeRecordRegistry(manager);var retiredGeometry=retiredRegistry.Surfaces.CaptureForSetup(64,31,29,bounds);var retiredHost=new Sys4PreparedRecordRasterHost(retiredRegistry,manager,view,sprite10,Capture);
            retiredHost.PrepareSource(64,1,token,edge,retiredGeometry);Sys4NativeRecordInitializer.ResetWords(raw);raw[0]=1;raw[1]=64;raw[4]=raw[5]=1;retiredRegistry.AddRetainedForSetup(1,raw);retiredRegistry.Surfaces.CaptureReleaseFactsForSetup(64,123,0,null,()=>{});Check(retiredRegistry.Surfaces.RetireMovieForCommand(64)&&retiredRegistry.Surfaces.ReleaseForCommand(64),"native unlocked release retires physical geometry owner");
            manager.BeginManager(true);var geometryRejected=false;try{retiredRegistry.DrawCopied(1,retiredHost);}catch(InvalidOperationException){geometryRejected=true;}manager.EndManager();Check(geometryRejected,"retired geometry rejects before physical submission");
            stored.SetDraw(64,0,0,1,1,3,4,0);stored.SetScale(1,1,1);viewState.SetRange(0,0);drawFlags=0;
            rangeHost.RecordHost=host10;
            for(var n=0;n<100;n++)range.ExecuteFrame(manager.ClockB56C);
            var times=new double[128];var allocated=GC.GetAllocatedBytesForCurrentThread();
            for(var n=0;n<times.Length;n++){var start=Stopwatch.GetTimestamp();range.ExecuteFrame(manager.ClockB56C);times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
            allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Array.Sort(times);Check(allocated==0,"canonical raw manager/range/copied record/view/clip/position/CPU/GPU/writeback zero active allocations");
            var createdRegistry=new Sys4NativeRecordRegistry(manager);var createdHost=new Sys4PreparedRecordRasterHost(createdRegistry,manager,view,sprite10,Capture);
            createdRegistry.Surfaces.CaptureReleaseFactsForSetup(64,-1,0,null,null);createdRegistry.Surfaces.PrepareCreator(new CreatedBackend(createdRegistry.Surfaces,createdHost,token,edge));
            Check(createdRegistry.Surfaces.CreateForCommand(64,24,16,0),"native successful creation binds same-table prepared physical source");stored.CopyWordsTo(raw);createdRegistry.AddRetainedForSetup(1,raw);
            raster.Clear(2);Check(range.Execute(1,1,manager.ClockB56C),"baseline physical source renders for creation comparison");raster.Read(2,rgba);var createdExpected=(byte[])rgba.Clone();
            raster.Clear(2);Check(raster.BeginScene()==0,"created source outer scene begins");manager.BeginManager(true);Check(createdRegistry.DrawCopied(1,createdHost),"created source physical draw succeeds");manager.EndManager();Check(raster.EndScene()==0,"created source outer scene ends");raster.Read(2,rgba);
            Check(rgba.AsSpan().SequenceEqual(createdExpected),"native-created geometry and captured synthetic payload match existing physical frame");
            raster.PrepareSource(1,sw,sh,edge,bytes);manager.BeginManager(true);var rejected=false;try{registry.DrawCopied(1,host10);}catch(InvalidOperationException){rejected=true;}manager.EndManager();Check(rejected,"retired captured source token rejects before physical submission");
            //Actual canonical VM loader with immutable synthetic payloads prepared before active commands.
            var cacheRegistry=new Sys4NativeRecordRegistry(manager);cacheRegistry.Surfaces.InitializeFreshNativeOwnership();var cacheHost=new Sys4PreparedRecordRasterHost(cacheRegistry,manager,view,sprite10,Capture);
            var cacheRangeHost=new RangeHost(raster,manager,cacheRegistry,view,cacheHost);var cacheRange=new Sys4NativeRangeRenderPass(pixelVm.RenderState,cacheRegistry,new Sys4NativeDeviceSceneState(0,0,0),manager,cacheRangeHost);
            var cacheLoader=new Sys4PreparedCachedImageLoader(cacheRegistry.Surfaces,cacheHost);cacheRegistry.Surfaces.PrepareLoader(cacheLoader);
            var currentToken=raster.PreparedSource(1);var dividedPayload=cacheHost.PrepareSourcePayload(1,currentToken,edge);
            raster.PrepareSource(3,sw,sh,Math.Max(sw,sh),bytes);var ordinaryPayload=cacheHost.PrepareSourcePayload(3,raster.PreparedSource(3),Math.Max(sw,sh));
            string sourceSha;using(var sha=SHA256.Create())sourceSha=BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","");
            cacheLoader.PrepareImage(43,0,true,sw,sh,sourceSha,dividedPayload);cacheLoader.PrepareImage(43,0,false,sw,sh,sourceSha,ordinaryPayload);
            var headerBytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(headerBytes,0);headerBytes[32]=0x1c;var cacheHeader=Sys4Header.Parse(headerBytes);
            Sys4Argument Literal(int value)=>new Sys4Argument(0,unchecked((uint)value));
            Sys4Script Command(int op,params Sys4Argument[] args)=>new Sys4Script(cacheHeader,new[]{new Sys4Instruction(60,(uint)op,"numeric-cache",args)},64+8*args.Length);
            pixelVm.EnableNativeInputBankShadow();pixelVm.StartRootScript(Command(0x1f6),"CACHED_IMAGE_VM.BIN");
            var cacheQueue=new Sys4NativeSurfaceTransitionQueue(manager);var cacheWait=new Sys4PreparedGraphicsWaitHost(pixelVm,manager,cacheRange,()=>0);
            var (_,cacheJournal)=WorkspaceHostClockJournal.Record(0,0,()=>1100u,_=>throw new InvalidOperationException("Unexpected cached image sleep"));
            pixelVm.AttachRecordedNativePresentation(cacheJournal.Bind(()=>0),(ISys4NativeFlaggedInputHost)cacheJournal.BindInput(()=>0,new CacheInput()),cacheJournal.BindBgm(()=>0,new CacheBgm()),()=>true,cacheWait,cacheQueue,_=>{},cacheRange);
            Sys4VmTrace ExecuteCached(int op,params Sys4Argument[] args){pixelVm.StartRootScript(Command(op,args),"CACHED_IMAGE_VM.BIN");return pixelVm.StepFrame(1);}
            void GoodCached(int op,params Sys4Argument[] args){var trace=ExecuteCached(op,args);Check(trace.StopReason!=Sys4VmStopReason.InvalidOperand&&trace.StopReason!=Sys4VmStopReason.UnsupportedOpcode,"actual VM cached source command executes");}
            cacheRegistry.AddRetainedForSetup(1,raw);cacheRange.PrepareRecordTraversal();var cacheRng=pixelVm.RandomState;
            foreach(var divided in new[]{false,true})
            {
                var expectedPayload=divided?dividedPayload:ordinaryPayload;var baselineGeometry=cacheRegistry.Surfaces.CaptureForSetup(64,sw,sh,new Sys4NativeSourceRectangle(0,0,sw,sh));cacheHost.BindSourcePayload(64,expectedPayload,baselineGeometry);
                cacheRegistry.Surfaces.CaptureReleaseFactsForSetup(64,43,0,null,()=>cacheHost.RetireSourceBinding(64,baselineGeometry));
                raster.Clear(2);Check(cacheRange.Execute(1,1,manager.ClockB56C),"captured baseline before cached source load");raster.Read(2,rgba);var cachedExpected=(byte[])rgba.Clone();
                var payloadCount=cacheHost.PreparedPayloadCount;var uploadCount=raster.SourcePreparationCount;
                GoodCached(divided?0x249:0x1f9,Literal(43),Literal(64),Literal(-1));
                Check(cacheRegistry.Surfaces.TryReadResourceIdentity(64,out var cachedIdentity)&&cachedIdentity==(divided?-1:43)&&cacheHost.PreparedPayloadCount==payloadCount&&raster.SourcePreparationCount==uploadCount,"cached VM load preserves native identity without child-grid or GPU upload work");
                raster.Clear(2);Check(cacheRange.Execute(1,1,manager.ClockB56C),"actual VM loaded source renders through canonical range");raster.Read(2,rgba);Check(rgba.AsSpan().SequenceEqual(cachedExpected),"ordinary/divided cached VM source exact physical frame equality");
                GoodCached(0x1fa,Literal(64));raster.Clear(2);raster.Read(2,rgba);var beforeMissing=(byte[])rgba.Clone();
                Check(cacheRange.Execute(1,1,manager.ClockB56C),"released cached native source range succeeds with missing-source draw");raster.Read(2,rgba);Check(rgba.AsSpan().SequenceEqual(beforeMissing),"native cache retirement removes physical slot and leaves target unchanged");
            }
            for(var warm=0;warm<100;warm++)GoodCached(0x249,Literal(43),Literal(64),Literal(-1));
            var loadTimes=new double[128];var preparedBefore=cacheHost.PreparedPayloadCount;var uploadsBefore=raster.SourcePreparationCount;
            for(var n=0;n<loadTimes.Length;n++){var start=Stopwatch.GetTimestamp();GoodCached(0x249,Literal(43),Literal(64),Literal(-1));loadTimes[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
            Array.Sort(loadTimes);Check(loadTimes[121]<=16.67&&cacheHost.PreparedPayloadCount==preparedBefore&&raster.SourcePreparationCount==uploadsBefore,"representative immediate cached source load stays within frame budget without preparation/upload work");
            Check(pixelVm.RandomState==cacheRng&&pixelVm.RandomModuloCount==0&&pixelVm.RenderState.Layers.Count==0&&cacheLoader.ResolveCount==cacheLoader.ReleaseCount,"cached physical loader preserves RNG/legacy state and closes all archive leases");
            var staleLease=cacheRegistry.Surfaces.ResolveImageForCommand(43)!;cacheRegistry.Surfaces.ReleaseResolvedImage(staleLease);var nextLease=cacheRegistry.Surfaces.ResolveImageForCommand(43)!;
            var staleRejected=false;try{cacheRegistry.Surfaces.ReleaseResolvedImage(staleLease);}catch(InvalidOperationException){staleRejected=true;}Check(staleRejected&&!ReferenceEquals(staleLease,nextLease),"distinct cached archive lease prevents old release after next resolve");cacheRegistry.Surfaces.ReleaseResolvedImage(nextLease);
            var preparationRoot=new DirectoryInfo(output);while(preparationRoot!=null&&!File.Exists(Path.Combine(preparationRoot.FullName,".github","workspace.instructions.md")))preparationRoot=preparationRoot.Parent;
            if(preparationRoot==null)throw new InvalidOperationException("Original image preparation requires workspace root.");
            var originalVfs=new LegacyGameVfs(Path.Combine(preparationRoot.FullName,"Ported Game","Original Game"),Path.Combine(preparationRoot.FullName,"Ported Game","Mods"),Path.Combine(preparationRoot.FullName,"Ported Game","Remaster"));
            var imagePreparation=new Sys4PreparedNativeImagePreparation(originalVfs,raster,cacheHost,cacheLoader,32,128);var originalPreparedPixels=0;
            foreach(var sourceId in new[]{13366,14172})
            {
                var originalImage=imagePreparation.Prepare(sourceId,0,true,(ulong)(100000+sourceId));originalPreparedPixels+=originalImage.Width*originalImage.Height;
                var beforeOriginalUpload=raster.SourcePreparationCount;var beforeOriginalGrid=cacheHost.PreparedPayloadCount;GoodCached(0x249,Literal(sourceId),Literal(64),Literal(-1));
                Check(cacheRegistry.Surfaces.TryReadResourceIdentity(64,out var originalIdentity)&&originalIdentity==-1&&raster.SourcePreparationCount==beforeOriginalUpload&&cacheHost.PreparedPayloadCount==beforeOriginalGrid,"original VFS image cached command has native identity and no active upload/grid work");
                GoodCached(0x208,Literal(64),new Sys4Argument(3,201),new Sys4Argument(3,202));Check(pixelVm.TryGetGlobalInteger(201,out var originalWidth)&&originalWidth==originalImage.Width&&pixelVm.TryGetGlobalInteger(202,out var originalHeight)&&originalHeight==originalImage.Height,"actual VM original image metrics come from immutable decoded header");
                raster.Clear(2);Check(cacheRange.Execute(1,1,manager.ClockB56C),"actual original prepared source reaches canonical physical draw");GoodCached(0x1fa,Literal(64));
            }
            var duplicatePhysicalKeyRejected=false;var originalPreparationCount=raster.SourcePreparationCount;
            try{imagePreparation.Prepare(13366,0,true,113366);}catch(InvalidOperationException){duplicatePhysicalKeyRejected=true;}
            Check(duplicatePhysicalKeyRejected&&raster.SourcePreparationCount==originalPreparationCount,"preparation rejects physical key reuse before mutable upload side effects");
            manager.BeginManager(true);var activeImagePreparationRejected=false;try{imagePreparation.Prepare(13366,0,true,999999);}catch(InvalidOperationException){activeImagePreparationRejected=true;}manager.EndManager();
            Check(activeImagePreparationRejected&&raster.SourcePreparationCount==originalPreparationCount,"original read/decode/upload preparation forbidden during active manager");
            File.WriteAllText(Path.Combine(output,"prepared-original-image-tests.json"),"{\"status\":\"PASS\",\"sources\":2,\"originalPixels\":"+originalPreparedPixels+",\"displayBits\":32,\"division\":128,\"scope\":\"Immutable VFS/logical native32-bit decode/key/prepared physical cache/actual VM source metrics and draw; padding/device/current native profile/mutable/factory/native-video/gameplay acceptance separate\"}");
            raster.PrepareMutableSource(30,sw,sh,bytes);var fillToken=raster.PreparedSource(30);var fillPayload=cacheHost.PrepareSourcePayload(30,fillToken,Math.Max(sw,sh));
            var privateCacheRejected=false;try{cacheLoader.PrepareImage(99,0,false,sw,sh,sourceSha,fillPayload);}catch(ArgumentException){privateCacheRejected=true;}Check(privateCacheRejected,"private mutable texture cannot enter shared immutable cache");
            var fillBounds=new Sys4NativeSourceRectangle(2,1,sw-2,sh-1);var fillGeometry=cacheRegistry.Surfaces.CaptureForSetup(64,sw,sh,fillBounds);
            cacheHost.BindSourcePayload(64,fillPayload,fillGeometry);cacheRegistry.Surfaces.CaptureReleaseFactsForSetup(64,43,0,null,()=>cacheHost.RetireSourceBinding(64,fillGeometry));
            var writer=new Sys4PreparedNativeSurfaceWriter(cacheRegistry.Surfaces,cacheHost,raster);writer.BindForSetup(64,fillGeometry,fillPayload);cacheRegistry.Surfaces.PrepareWriter(writer);
            var expectedFillBytes=(byte[])bytes.Clone();var actualFillBytes=new byte[bytes.Length];var fillPixelChecks=0;var fillDirty=manager.DirtyB574;var legacyFillCount=pixelVm.FieldRenderState.RectangleCount;
            var nativeFillRecord=cacheRegistry.RequireExisting(1);var referencePixels=new byte[rgba.Length];
            PreparedNativeSurfaceCopyTests.Run(output,pixelVm,cacheRegistry.Surfaces,writer,raster,cacheHost,nativeFillRecord,()=>cacheRange.Execute(1,1,manager.ClockB56C),(op,args)=>GoodCached(op,args),rgba,referencePixels,sw,sh,cacheLoader);
            PreparedNativeMoviePictureTests.Run(output,pixelVm,cacheRegistry.Surfaces,writer,raster,cacheHost,nativeFillRecord,()=>cacheRange.Execute(1,1,manager.ClockB56C),rgba,referencePixels,sw,sh);
            PreparedNativeMovieCallbackTests.Run(preparationRoot.FullName,output,originalVfs,pixelVm,cacheRegistry.Surfaces,writer,raster,cacheHost,nativeFillRecord,()=>cacheRange.Execute(1,1,manager.ClockB56C),rgba,referencePixels,sw,sh);
            PreparedNativeMovieLifecycleTests.Run(output,pixelVm,cacheRegistry.Surfaces,writer,raster,cacheHost,nativeFillRecord,()=>cacheRange.Execute(1,1,manager.ClockB56C),rgba,referencePixels,sw,sh);
            NativePcmQuantizationTests.Run(preparationRoot.FullName,output);
            PreparedNativeMovieRuntimeTests.Run(preparationRoot.FullName,output,originalVfs,pixelVm,cacheRegistry.Surfaces,writer,raster,cacheHost,nativeFillRecord,()=>cacheRange.Execute(1,1,manager.ClockB56C),sw,sh);
            PreparedNativeMovieRuntimeTests.Run(preparationRoot.FullName,output,originalVfs,pixelVm,cacheRegistry.Surfaces,writer,raster,cacheHost,nativeFillRecord,()=>cacheRange.Execute(1,1,manager.ClockB56C),sw,sh,true);
            PreparedNativeMovieRuntimeTests.Run(preparationRoot.FullName,output,originalVfs,pixelVm,cacheRegistry.Surfaces,writer,raster,cacheHost,nativeFillRecord,()=>cacheRange.Execute(1,1,manager.ClockB56C),sw,sh,true,true);
            PreparedNativeMovieVmTests.Run(preparationRoot.FullName,output,originalVfs,pixelVm,cacheRegistry.Surfaces,writer,raster,cacheHost,nativeFillRecord,sw,sh);
            NativeAdvTextureClearTests.Run(output,pixelVm,cacheRegistry.Surfaces,writer,raster,cacheHost,nativeFillRecord,()=>cacheRange.Execute(1,1,manager.ClockB56C),rgba,referencePixels,sw,sh);
            foreach(var alpha in new[]{int.MinValue,-1,0,127,255,256,int.MaxValue,1})
            {
                var uploadsAtFill=raster.SourcePreparationCount;var gridsAtFill=cacheHost.PreparedPayloadCount;var versionAtFill=fillToken.ContentVersion;
                GoodCached(0x20b,Literal(64),Literal(-3),Literal(-2),Literal(sw+6),Literal(sh+4),Literal(alpha),Literal(unchecked((int)0xa13579bd)));
                var clampedAlpha=Math.Min(alpha,255);
                for(var row=1;row<sh-1;row++)for(var column=2;column<sw-2;column++)
                {var at=(row*sw+column)*4;expectedFillBytes[at]=0x35;expectedFillBytes[at+1]=0x79;expectedFillBytes[at+2]=0xbd;if(clampedAlpha>=0)expectedFillBytes[at+3]=(byte)clampedAlpha;}
                raster.ReadSource(30,fillToken,actualFillBytes);
                for(var at=0;at<bytes.Length;at+=4){fillPixelChecks++;Check(actualFillBytes.AsSpan(at,4).SequenceEqual(expectedFillBytes.AsSpan(at,4)),"actual VM native fill exact clipped source pixels/alpha/outside preservation");}
                Check(raster.SourcePreparationCount==uploadsAtFill&&cacheHost.PreparedPayloadCount==gridsAtFill&&fillToken.ContentVersion==versionAtFill+1&&cacheRegistry.Surfaces.TryReadCreatedFlag728(64,out var writtenFlag)&&writtenFlag==1,"actual VM20B publishes content/728 without active upload/grid work");
                raster.PrepareSource(40,sw,sh,Math.Max(sw,sh),expectedFillBytes);var expectedPayload=cacheHost.PrepareSourcePayload(40,raster.PreparedSource(40),Math.Max(sw,sh));
                var expectedGeometry=cacheRegistry.Surfaces.CaptureForSetup(65,sw,sh,fillBounds);cacheHost.BindSourcePayload(65,expectedPayload,expectedGeometry);
                nativeFillRecord.SetDraw(64,0,0,sw,sh,0,0,0);raster.Clear(2);Check(cacheRange.Execute(1,1,manager.ClockB56C),"native writer source reaches canonical raw range");raster.Read(2,rgba);
                nativeFillRecord.SetDraw(65,0,0,sw,sh,0,0,0);raster.Clear(2);Check(cacheRange.Execute(1,1,manager.ClockB56C),"independent expected fill source reaches canonical raw range");raster.Read(2,referencePixels);
                Check(rgba.AsSpan().SequenceEqual(referencePixels),"canonical GPU frame after native writer equals independently prepared expected pixels");
            }
            var noWriteVersion=fillToken.ContentVersion;GoodCached(0x20b,Literal(64),Literal(int.MaxValue),Literal(0),Literal(1),Literal(2),Literal(255),Literal(0));
            Check(fillToken.ContentVersion==noWriteVersion&&pixelVm.FieldRenderState.RectangleCount==legacyFillCount&&pixelVm.RandomState==cacheRng&&cacheRegistry.Surfaces.TryReadResourceIdentity(64,out var fillResource)&&fillResource==43,"empty wrapped native fill preserves physical/RNG/legacy/resource state");
            nativeFillRecord.SetDraw(64,0,0,sw,sh,0,0,0);
            void FillAndDraw(){if(!cacheRegistry.Surfaces.FillForCommand(64,fillBounds,0x224466,255)||!cacheRange.Execute(1,1,manager.ClockB56C))throw new InvalidOperationException("Prepared native fill/range failed.");}
            for(var warm=0;warm<100;warm++)FillAndDraw();var fillTimes=new double[128];var fillUploadsBefore=raster.SourcePreparationCount;var fillGridsBefore=cacheHost.PreparedPayloadCount;
            var fillAllocations=GC.GetAllocatedBytesForCurrentThread();
            for(var n=0;n<fillTimes.Length;n++){var started=Stopwatch.GetTimestamp();FillAndDraw();fillTimes[n]=(Stopwatch.GetTimestamp()-started)*1000.0/Stopwatch.Frequency;}
            fillAllocations=GC.GetAllocatedBytesForCurrentThread()-fillAllocations;Array.Sort(fillTimes);
            Check(fillAllocations==0&&raster.SourcePreparationCount==fillUploadsBefore&&cacheHost.PreparedPayloadCount==fillGridsBefore&&fillTimes[121]<=16.67,"native content update plus canonical composition avoids allocation/preparation and meets isolated frame budget");
            var replacedWriterGeometry=cacheRegistry.Surfaces.CaptureForSetup(64,sw,sh,fillBounds);var staleWriterRejected=false;try{cacheRegistry.Surfaces.FillForCommand(64,fillBounds,0,-1);}catch(InvalidOperationException){staleWriterRejected=true;}Check(staleWriterRejected,"retired content geometry rejects before GPU write");
            File.WriteAllText(Path.Combine(output,"native-surface-fill-physical-tests.json"),"{\"status\":\"PASS\",\"cases\":8,\"sourcePixels\":"+fillPixelChecks+",\"renderedComparisons\":8,\"samples\":128,\"allocationBytes\":"+fillAllocations+",\"frameP95Ms\":"+fillTimes[121].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"frameMaxMs\":"+fillTimes[127].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"scope\":\"Actual VM20B/clipped retained bounds/metadata/private GPU content/canonical raw range against independently prepared byte references; initial content explicitly captured; no native creation/cache COW/text/movie/video/gameplay acceptance\"}");
            var mismatchedWriterRejected=false;try{writer.BindForSetup(64,replacedWriterGeometry,fillPayload);}catch(InvalidOperationException){mismatchedWriterRejected=true;}Check(mismatchedWriterRejected,"writer source must match actual bound draw payload and geometry");
            raster.PrepareMutableSource(50,sw,sh,new byte[bytes.Length]);var privateToken=raster.PreparedSource(50);var privatePayload=cacheHost.PrepareSourcePayload(50,privateToken,Math.Max(sw,sh));
            cacheLoader.PreparePrivateVariant(64,43,0,privatePayload,raster,writer);
            var aliasedPrivateRejected=false;try{cacheLoader.PreparePrivateVariant(65,43,0,privatePayload,raster,writer);}catch(InvalidOperationException){aliasedPrivateRejected=true;}Check(aliasedPrivateRejected,"prepared private GPU texture cannot alias across live native slots");
            var invalidPrivateRejected=false;try{cacheLoader.PreparePrivateVariant(64,43,1,privatePayload,raster,writer);}catch(ArgumentException){invalidPrivateRejected=true;}Check(invalidPrivateRejected,"private mapping requires actual prepared immutable key variant");
            var privatePixels=0;var privateRenderedFrames=0;var privateExpected=new byte[bytes.Length];
            void ComparePrivate(byte[] observed,byte[] expected,string reason){for(var at=0;at<observed.Length;at+=4){privatePixels++;Check(observed.AsSpan(at,4).SequenceEqual(expected.AsSpan(at,4)),reason);}}
            for(var cycle=0;cycle<8;cycle++)
            {
                var privateUploads=raster.SourcePreparationCount;var privateGrids=cacheHost.PreparedPayloadCount;var privateVersion=privateToken.ContentVersion;
                GoodCached(0x1f9,Literal(43),Literal(64),Literal(-1));raster.ReadSource(50,privateToken,actualFillBytes);ComparePrivate(actualFillBytes,bytes,"actual ordinary load publishes exact private bytes before first draw");
                Check(privateToken.ContentVersion==privateVersion+1&&raster.SourcePreparationCount==privateUploads&&cacheHost.PreparedPayloadCount==privateGrids&&cacheRegistry.Surfaces.TryReadResourceIdentity(64,out var privateIdentity)&&privateIdentity==43&&cacheRegistry.Surfaces.TryReadCreatedFlag728(64,out var privateFlag)&&privateFlag==0,"private copy preserves native ordinary resource/metadata without active GPU or grid creation");
                var rgb=unchecked((int)(0x104071u+(uint)cycle*0x1229u));var alpha=cycle%2==0?-1:127;
                GoodCached(0x20b,Literal(64),Literal(0),Literal(0),Literal(sw),Literal(sh),Literal(alpha),Literal(rgb));
                for(var at=0;at<privateExpected.Length;at+=4){privateExpected[at]=(byte)(rgb>>16);privateExpected[at+1]=(byte)(rgb>>8);privateExpected[at+2]=(byte)rgb;privateExpected[at+3]=alpha<0?bytes[at+3]:(byte)alpha;}
                raster.ReadSource(50,privateToken,actualFillBytes);ComparePrivate(actualFillBytes,privateExpected,"actual VM20B writes its loaded private native texture");
                raster.ReadSource(3,ordinaryPayload.Token,actualFillBytes);ComparePrivate(actualFillBytes,bytes,"private writer leaves immutable image cache byte-identical");
                raster.PrepareSource(60,sw,sh,Math.Max(sw,sh),privateExpected);var privateReference=cacheHost.PrepareSourcePayload(60,raster.PreparedSource(60),Math.Max(sw,sh));
                var privateReferenceGeometry=cacheRegistry.Surfaces.CaptureForSetup(65,sw,sh,new Sys4NativeSourceRectangle(0,0,sw,sh));cacheHost.BindSourcePayload(65,privateReference,privateReferenceGeometry);
                nativeFillRecord.SetDraw(64,0,0,sw,sh,0,0,0);raster.Clear(2);Check(cacheRange.Execute(1,1,manager.ClockB56C),"private loaded/written source reaches canonical draw");raster.Read(2,rgba);
                nativeFillRecord.SetDraw(65,0,0,sw,sh,0,0,0);raster.Clear(2);Check(cacheRange.Execute(1,1,manager.ClockB56C),"independent private content reference reaches canonical draw");raster.Read(2,referencePixels);Check(rgba.AsSpan().SequenceEqual(referencePixels),"loaded/written private frame equals independently prepared expected content");privateRenderedFrames++;
                GoodCached(0x1fa,Literal(64));GoodCached(0x1f9,Literal(43),Literal(64),Literal(-1));raster.ReadSource(50,privateToken,actualFillBytes);ComparePrivate(actualFillBytes,bytes,"release/reload restores image cache content without stale private writes");
            }
            nativeFillRecord.SetDraw(64,0,0,sw,sh,0,0,0);
            for(var warm=0;warm<100;warm++)GoodCached(0x1f9,Literal(43),Literal(64),Literal(-1));var privateTimes=new double[128];var privatePreparation=raster.SourcePreparationCount;var privateGridCount=cacheHost.PreparedPayloadCount;
            for(var n=0;n<privateTimes.Length;n++){var started=Stopwatch.GetTimestamp();GoodCached(0x1f9,Literal(43),Literal(64),Literal(-1));privateTimes[n]=(Stopwatch.GetTimestamp()-started)*1000.0/Stopwatch.Frequency;}
            Array.Sort(privateTimes);Check(privateTimes[121]<=16.67&&raster.SourcePreparationCount==privatePreparation&&cacheHost.PreparedPayloadCount==privateGridCount&&pixelVm.RandomState==cacheRng,"actual private VM ordinary load stays immediate without active GPU/grid preparation or RNG change");
            var privateCopyTimes=new double[128];for(var warm=0;warm<100;warm++)raster.CopySourceToPrivate(50,privateToken,3,ordinaryPayload.Token);var privateAllocation=GC.GetAllocatedBytesForCurrentThread();
            for(var n=0;n<privateCopyTimes.Length;n++){var started=Stopwatch.GetTimestamp();raster.CopySourceToPrivate(50,privateToken,3,ordinaryPayload.Token);privateCopyTimes[n]=(Stopwatch.GetTimestamp()-started)*1000.0/Stopwatch.Frequency;}
            privateAllocation=GC.GetAllocatedBytesForCurrentThread()-privateAllocation;Array.Sort(privateCopyTimes);Check(privateAllocation==0&&privateCopyTimes[121]<=16.67,"existing private GPU copy allocates no managed bytes and stays immediate");
            var originalPrivatePixels=0;var originalPrivateP95=0.0;var originalPrivateMax=0.0;
            foreach(var originalId in new[]{13366,14172})
            {
                var preparedOriginal=imagePreparation.Prepare(originalId,0,false,(ulong)(200000+originalId));
                var originalPrivateKey=(ulong)(300000+originalId);raster.PrepareMutableSource(originalPrivateKey,preparedOriginal.Width,preparedOriginal.Height,preparedOriginal.Pixels);
                var originalPrivateToken=raster.PreparedSource(originalPrivateKey);var originalPrivatePayload=cacheHost.PrepareSourcePayload(originalPrivateKey,originalPrivateToken,Math.Max(preparedOriginal.Width,preparedOriginal.Height));
                cacheLoader.PreparePrivateVariant(64,originalId,0,originalPrivatePayload,raster,writer);
                GoodCached(0x1f9,Literal(originalId),Literal(64),Literal(-1));var originalPrivateBytes=new byte[preparedOriginal.Pixels.Length];raster.ReadSource(originalPrivateKey,originalPrivateToken,originalPrivateBytes);
                Check(originalPrivateBytes.AsSpan().SequenceEqual(preparedOriginal.Pixels),"original private GPU texture preserves every decoded logical RGBA byte");originalPrivatePixels+=preparedOriginal.Width*preparedOriginal.Height;
                void OriginalLoadFrame(){GoodCached(0x1f9,Literal(originalId),Literal(64),Literal(-1));if(!cacheRange.Execute(1,1,manager.ClockB56C))throw new InvalidOperationException("Original private load composition failed.");}
                for(var warm=0;warm<100;warm++)OriginalLoadFrame();var originalFrameTimes=new double[128];var originalUploads=raster.SourcePreparationCount;var originalGrids=cacheHost.PreparedPayloadCount;
                for(var n=0;n<originalFrameTimes.Length;n++){var started=Stopwatch.GetTimestamp();OriginalLoadFrame();originalFrameTimes[n]=(Stopwatch.GetTimestamp()-started)*1000.0/Stopwatch.Frequency;}
                Array.Sort(originalFrameTimes);Check(originalFrameTimes[121]<=16.67&&raster.SourcePreparationCount==originalUploads&&cacheHost.PreparedPayloadCount==originalGrids,"actual original ordinary private load plus composition meets isolated budget without resource recreation");
                originalPrivateP95=Math.Max(originalPrivateP95,originalFrameTimes[121]);originalPrivateMax=Math.Max(originalPrivateMax,originalFrameTimes[127]);
                GoodCached(0x208,Literal(64),new Sys4Argument(3,201),new Sys4Argument(3,202));Check(pixelVm.TryGetGlobalInteger(201,out var originalPrivateWidth)&&originalPrivateWidth==preparedOriginal.Width&&pixelVm.TryGetGlobalInteger(202,out var originalPrivateHeight)&&originalPrivateHeight==preparedOriginal.Height,"actual original private source native metrics retained after repeated loads");
            }
            File.WriteAllText(Path.Combine(output,"native-private-image-tests.json"),"{\"status\":\"PASS\",\"cycles\":8,\"pixels\":"+privatePixels+",\"renderedComparisons\":"+privateRenderedFrames+",\"samples\":128,\"originalSources\":2,\"originalPixels\":"+originalPrivatePixels+",\"originalFrameP95Ms\":"+originalPrivateP95.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"originalFrameMaxMs\":"+originalPrivateMax.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"copyAllocationBytes\":"+privateAllocation+",\"loadP95Ms\":"+privateTimes[121].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"loadMaxMs\":"+privateTimes[127].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"copyP95Ms\":"+privateCopyTimes[121].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"copyMaxMs\":"+privateCopyTimes[127].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"scope\":\"Actual VM ordinary private prepared image copy/bind/fill/render/release/reload; exact immutable cache preservation and slot/epoch ownership; no native created/text/movie/device/padding/error/factory/video/gameplay acceptance\"}");
            var nativeCreation=new Sys4PreparedNativeSurfaceCreation(cacheRegistry.Surfaces,cacheHost,raster,writer);nativeCreation.Prepare(64,sw,sh,70);cacheRegistry.Surfaces.PrepareCreator(nativeCreation);
            var nativeCreatedToken=raster.PreparedSource(70);var createdPixelChecks=0;var createdComparisons=0;
            void RejectUnspecifiedRead(){var rejected=false;try{raster.ReadSource(70,nativeCreatedToken,actualFillBytes);}catch(NotSupportedException){rejected=true;}Check(rejected,"native-created unspecified pixels never expose preceding owner/default bytes");}
            GoodCached(0x1f8,Literal(64),Literal(sw),Literal(sh),Literal(0));RejectUnspecifiedRead();
            var unspecifiedDrawRejected=false;try{raster.Render(2,new[]{new Sys4PreparedTargetRaster.Draw{Source=70,Width=sw,Height=sh,M11=1,M22=1,Argb=uint.MaxValue}});}catch(NotSupportedException){unspecifiedDrawRejected=true;}Check(unspecifiedDrawRejected,"native-created unspecified pixels reject before GPU draw");
            GoodCached(0x208,Literal(64),new Sys4Argument(3,201),new Sys4Argument(3,202));Check(pixelVm.TryGetGlobalInteger(201,out var createdWidth)&&createdWidth==sw&&pixelVm.TryGetGlobalInteger(202,out var createdHeight)&&createdHeight==sh,"created native metrics available before authored pixel initialization");
            GoodCached(0x20b,Literal(64),Literal(0),Literal(0),Literal(sw/2),Literal(sh),Literal(255),Literal(0xffffff));RejectUnspecifiedRead();
            GoodCached(0x20b,Literal(64),Literal(0),Literal(0),Literal(sw),Literal(sh),Literal(-1),Literal(0xffffff));RejectUnspecifiedRead();
            foreach(var alpha in new[]{0,1,127,255})
            {
                GoodCached(0x1f8,Literal(64),Literal(sw),Literal(sh),Literal(0));RejectUnspecifiedRead();var createdUploads=raster.SourcePreparationCount;var createdGrids=cacheHost.PreparedPayloadCount;
                GoodCached(0x20b,Literal(64),Literal(0),Literal(0),Literal(sw),Literal(sh),Literal(alpha),Literal(0xffffff));
                Check(nativeCreatedToken.PixelsDefined&&raster.SourcePreparationCount==createdUploads&&cacheHost.PreparedPayloadCount==createdGrids&&cacheRegistry.Surfaces.TryReadResourceIdentity(64,out var createdIdentity)&&createdIdentity==-1,"native authored full fill defines created content without active texture/grid creation");
                raster.ReadSource(70,nativeCreatedToken,actualFillBytes);for(var at=0;at<actualFillBytes.Length;at+=4){createdPixelChecks++;Check(actualFillBytes[at]==255&&actualFillBytes[at+1]==255&&actualFillBytes[at+2]==255&&actualFillBytes[at+3]==alpha,"exact authored white RGBA/transparent hiddenRGB/partial alpha");}
                raster.PrepareSource(80,sw,sh,Math.Max(sw,sh),actualFillBytes);var nativeCreatedReference=cacheHost.PrepareSourcePayload(80,raster.PreparedSource(80),Math.Max(sw,sh));
                var nativeCreatedReferenceGeometry=cacheRegistry.Surfaces.CaptureForSetup(65,sw,sh,new Sys4NativeSourceRectangle(0,0,sw,sh));cacheHost.BindSourcePayload(65,nativeCreatedReference,nativeCreatedReferenceGeometry);
                nativeFillRecord.SetDraw(64,0,0,sw,sh,0,0,0);raster.Clear(2);Check(cacheRange.Execute(1,1,manager.ClockB56C),"native created/authored source reaches canonical raw range");raster.Read(2,rgba);
                nativeFillRecord.SetDraw(65,0,0,sw,sh,0,0,0);raster.Clear(2);Check(cacheRange.Execute(1,1,manager.ClockB56C),"independent created content reference reaches canonical range");raster.Read(2,referencePixels);Check(rgba.AsSpan().SequenceEqual(referencePixels),"native created frame equals independent authored initialized content");createdComparisons++;
            }
            nativeFillRecord.SetDraw(64,0,0,sw,sh,0,0,0);
            void CreatedFrame(){GoodCached(0x1f8,Literal(64),Literal(sw),Literal(sh),Literal(0));GoodCached(0x20b,Literal(64),Literal(0),Literal(0),Literal(sw),Literal(sh),Literal(255),Literal(0x224466));if(!cacheRange.Execute(1,1,manager.ClockB56C))throw new InvalidOperationException("Native created frame failed.");}
            for(var warm=0;warm<100;warm++)CreatedFrame();var createdTimes=new double[128];var createdPrepared=raster.SourcePreparationCount;var createdGridCount=cacheHost.PreparedPayloadCount;
            for(var n=0;n<createdTimes.Length;n++){var started=Stopwatch.GetTimestamp();CreatedFrame();createdTimes[n]=(Stopwatch.GetTimestamp()-started)*1000.0/Stopwatch.Frequency;}
            Array.Sort(createdTimes);Check(createdTimes[121]<=16.67&&raster.SourcePreparationCount==createdPrepared&&cacheHost.PreparedPayloadCount==createdGridCount&&pixelVm.RandomState==cacheRng,"actual VM native create/fill/range stays immediate without GPU/grid creation or RNG change");
            raster.Clear(2);raster.Read(2,referencePixels);GoodCached(0x1fa,Literal(64));Check(cacheRange.Execute(1,1,manager.ClockB56C)&&!manager.ManagerPassActive,"created release closes physical source ownership");raster.Read(2,rgba);Check(rgba.AsSpan().SequenceEqual(referencePixels),"released native-created source leaves target unchanged");
            File.WriteAllText(Path.Combine(output,"native-created-source-tests.json"),"{\"status\":\"PASS\",\"cycles\":4,\"pixels\":"+createdPixelChecks+",\"renderedComparisons\":"+createdComparisons+",\"samples\":128,\"frameP95Ms\":"+createdTimes[121].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"frameMaxMs\":"+createdTimes[127].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"scope\":\"Actual VM native kind0 new logical owner/metrics/unspecified initial bytes/authored full fill/physical render/replacement/release with prepared private GPU pool; partial-defined display/other kinds/text/movie/device/error/factory/video/gameplay acceptance separate\"}");
            PreparedCreatedTargetOwnerTests.Run(output,pixelVm,cacheRegistry.Surfaces,cacheHost,raster,writer,nativeCreation,(op,args)=>{var trace=ExecuteCached(op,args);if(trace.StopReason is Sys4VmStopReason.InvalidOperand or Sys4VmStopReason.UnsupportedOpcode)throw new InvalidOperationException("Created target303 opcode0x"+op.ToString("X")+": "+trace.StopLabel);});
            var glyphFixture=Path.Combine(preparationRoot.FullName,"Tools/Artifacts/CombatC3Animated/NativeGlyphRaster257Final/x86");var glyphInput=File.ReadAllBytes(Path.Combine(glyphFixture,"input.bin"));var glyphOracle=File.ReadAllBytes(Path.Combine(glyphFixture,"repeat-0.bin"));
            var glyphInitial=new byte[768];var glyphPixels=new byte[768];var glyphBitmap=new byte[96];var glyphPixelChecks=0;Sys4NativeSurfaceGeometry glyphGeometry=null!;Sys4PreparedTargetRaster.SourceToken glyphToken=null!;
            for(var glyphCase=0;glyphCase<512;glyphCase++)
            {
                var glyphAt=4+glyphCase*928;int GI(int n)=>BitConverter.ToInt32(glyphInput,glyphAt+n*4);
                Buffer.BlockCopy(glyphInput,glyphAt+160,glyphInitial,0,768);Buffer.BlockCopy(glyphInput,glyphAt+64,glyphBitmap,0,96);
                raster.PrepareMutableSource(90,16,12,glyphInitial);glyphToken=raster.PreparedSource(90);var glyphPayload=cacheHost.PrepareSourcePayload(90,glyphToken,16);
                var glyphBounds=new Sys4NativeSourceRectangle(GI(8),GI(9),GI(10),GI(11));glyphGeometry=cacheRegistry.Surfaces.CaptureForSetup(64,16,12,glyphBounds);
                cacheHost.BindSourcePayload(64,glyphPayload,glyphGeometry);writer.BindForSetup(64,glyphGeometry,glyphPayload);
                var glyphPacket=new Sys4NativeGlyphPacket(GI(0),GI(1),GI(2),GI(3),GI(4),GI(5),GI(6),GI(7),glyphBounds);
                if(glyphCase==0){var unlockedGlyphRejected=false;try{writer.DrawGlyph(64,glyphGeometry,glyphPacket,glyphBitmap,unchecked((uint)GI(12)));}catch(InvalidOperationException){unlockedGlyphRejected=true;}Check(unlockedGlyphRejected,"glyph cannot bypass nativeB610/source lock ownership");}
                Check(cacheRegistry.Surfaces.BeginTextureWriteForCommand(64,out var glyphPitch)&&glyphPitch>=64&&cacheRegistry.Surfaces.TryReadLockedSourceB610(out var glyphLockedSlot)&&glyphLockedSlot==64,"actual normal texture lock publishes nativeB610 before glyph");
                if(glyphCase==0){var lockedDrawRejected=false;try{raster.Render(2,new[]{new Sys4PreparedTargetRaster.Draw{Source=90,Width=16,Height=12,M11=1,M22=1,Argb=uint.MaxValue}});}catch(InvalidOperationException){lockedDrawRejected=true;}Check(lockedDrawRejected,"held native glyph texture cannot be sampled before unlock");}
                writer.DrawGlyph(64,glyphGeometry,glyphPacket,glyphBitmap,unchecked((uint)GI(12)));
                Check(cacheRegistry.Surfaces.EndTextureWriteForCommand(64)&&cacheRegistry.Surfaces.TryReadLockedSourceB610(out var glyphEndedSlot)&&glyphEndedSlot==-1&&!glyphToken.WriteLocked,"actual normal glyph unlock clears nativeB610 before draw");
                raster.ReadSource(90,glyphToken,glyphPixels);for(var at=0;at<768;at+=4){glyphPixelChecks++;Check(glyphPixels.AsSpan(at,4).SequenceEqual(glyphOracle.AsSpan(4+glyphCase*768+at,4)),"GPU locked source glyph bytes equal independent x86/Python oracle");}
                Buffer.BlockCopy(glyphOracle,4+glyphCase*768,glyphInitial,0,768);raster.PrepareSource(91,16,12,16,glyphInitial);var glyphReferencePayload=cacheHost.PrepareSourcePayload(91,raster.PreparedSource(91),16);
                var glyphReferenceGeometry=cacheRegistry.Surfaces.CaptureForSetup(65,16,12,glyphBounds);cacheHost.BindSourcePayload(65,glyphReferencePayload,glyphReferenceGeometry);
                nativeFillRecord.SetDraw(64,0,0,16,12,0,0,0);raster.Clear(2);Check(cacheRange.Execute(1,1,manager.ClockB56C),"native glyph source reaches canonical range draw");raster.Read(2,rgba);
                nativeFillRecord.SetDraw(65,0,0,16,12,0,0,0);raster.Clear(2);Check(cacheRange.Execute(1,1,manager.ClockB56C),"independent native glyph oracle source reaches range draw");raster.Read(2,referencePixels);Check(rgba.AsSpan().SequenceEqual(referencePixels),"complete native glyph frame equals independently prepared oracle content");
            }
            var glyphFullBounds=new Sys4NativeSourceRectangle(0,0,16,12);cacheRegistry.Surfaces.WriteBoundsExisting(64,glyphFullBounds);var warmGlyphPacket=new Sys4NativeGlyphPacket(6,8,8,6,0,6,3,8,glyphFullBounds);Array.Fill(glyphBitmap,(byte)64);nativeFillRecord.SetDraw(64,0,0,16,12,0,0,0);
            void GlyphFrame(){if(!cacheRegistry.Surfaces.BeginTextureWriteForCommand(64,out _))throw new InvalidOperationException("Native glyph begin failed.");writer.DrawGlyph(64,glyphGeometry,warmGlyphPacket,glyphBitmap,0x123456);if(!cacheRegistry.Surfaces.EndTextureWriteForCommand(64)||!cacheRange.Execute(1,1,manager.ClockB56C))throw new InvalidOperationException("Native glyph end/draw failed.");}
            for(var warm=0;warm<100;warm++)GlyphFrame();var glyphTimes=new double[128];var glyphPreparation=raster.SourcePreparationCount;var glyphGrids=cacheHost.PreparedPayloadCount;
            var glyphAllocation=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<glyphTimes.Length;n++){var started=Stopwatch.GetTimestamp();GlyphFrame();glyphTimes[n]=(Stopwatch.GetTimestamp()-started)*1000.0/Stopwatch.Frequency;}
            glyphAllocation=GC.GetAllocatedBytesForCurrentThread()-glyphAllocation;Array.Sort(glyphTimes);Check(glyphAllocation==0&&glyphTimes[121]<=16.67&&raster.SourcePreparationCount==glyphPreparation&&cacheHost.PreparedPayloadCount==glyphGrids&&pixelVm.RandomState==cacheRng,"native glyph lock/write/unlock/compose has zero allocation/resource creation and meets isolated frame budget");
            Check(cacheRegistry.Surfaces.BeginTextureWriteForCommand(64,out _),"owned glyph texture begins for invalid packet guard");var invalidGlyphPacket=warmGlyphPacket;glyphBitmap[0]=65;var invalidGlyphRejected=false;try{writer.DrawGlyph(64,glyphGeometry,invalidGlyphPacket,glyphBitmap,0);}catch(InvalidOperationException){invalidGlyphRejected=true;}
            Check(invalidGlyphRejected&&cacheRegistry.Surfaces.TryReadLockedSourceB610(out var invalidGlyphSlot)&&invalidGlyphSlot==64&&cacheRegistry.Surfaces.EndTextureWriteForCommand(64),"gated bitmap failure retains writer until explicit native unlock");
            File.WriteAllText(Path.Combine(output,"native-texture-glyph-tests.json"),"{\"status\":\"PASS\",\"cases\":512,\"pixels\":"+glyphPixelChecks+",\"renderedComparisons\":512,\"samples\":128,\"allocationBytes\":"+glyphAllocation+",\"frameP95Ms\":"+glyphTimes[121].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"frameMaxMs\":"+glyphTimes[127].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"scope\":\"NativeB610/same-table normal source/actual GPU LockRect/glyph byte oracle/UnlockRect/canonical range frames; synthetic bitmap/metric/font facts; native GDI/55C/204/205/movie/error/factory/video/gameplay acceptance separate\"}");
            foreach(var effectMode in new[]{0,1,2,3})
            foreach(var extentMode in new[]{0,1})
            {
            var plainCases=effectMode is 1 or 3?384:48;var plainPacket=effectMode is 1 or 3?100:92;var plainStringOffset=effectMode is 1 or 3?36:28;
            var plainFixture=Path.Combine(preparationRoot.FullName,effectMode==3?(extentMode==0?"Tools/Artifacts/CombatC3Animated/NativeTextEllipse269DefaultOracle":"Tools/Artifacts/CombatC3Animated/NativeTextEllipse269ConfiguredOracle"):effectMode==2?(extentMode==0?"Tools/Artifacts/CombatC3Animated/NativeTextRepeat267DefaultOracle":"Tools/Artifacts/CombatC3Animated/NativeTextRepeat267ConfiguredOracle"):effectMode==1?(extentMode==0?"Tools/Artifacts/CombatC3Animated/NativeTextShadow265DefaultOracle":"Tools/Artifacts/CombatC3Animated/NativeTextShadow265ConfiguredOracle"):extentMode==0?"Tools/Artifacts/CombatC3Animated/NativePlainText262Oracle":"Tools/Artifacts/CombatC3Animated/NativeBlankExtent264SpacesOracle");
            var plainInput=File.ReadAllBytes(Path.Combine(plainFixture,"input.bin"));var plainOracle=File.ReadAllBytes(Path.Combine(plainFixture,"oracle.bin"));
            Check(plainInput.Length==4+plainCases*plainPacket&&plainOracle.Length==4+plainCases*16384,"complete independent plain text fixture");
            var fontInput=File.ReadAllBytes(Path.Combine(preparationRoot.FullName,"Tools/Artifacts/CombatC3Animated/NativeFont259Physical/x86/input.bin"));
            var plainProfile=new byte[60];Buffer.BlockCopy(fontInput,4,plainProfile,0,60);var plainCharacters=new uint[extentMode==0?16:17];for(var n=0;n<16;n++)plainCharacters[n]=BitConverter.ToUInt32(fontInput,64+n*4);if(extentMode==1){plainCharacters[16]=0x20;}
            var plainFont=Sys4PreparedNativeFont.Prepare(plainProfile,plainCharacters,extentMode==0?new[]{1,5,6}:new[]{0,1,5,6});
            pixelVm.TextState.SetFontSize(14);pixelVm.TextState.SetFontFace("Arial");pixelVm.TextState.SetFontWeightEnabled(0);pixelVm.TextState.SetNativeField55C(effectMode);pixelVm.TextState.SetColor(false,0xca722f);pixelVm.TextState.SetColor(true,0x17c593);
            var plainSeed=new byte[16384];var plainPixels=new byte[16384];for(var p=0;p<4096;p++){plainSeed[p*4]=(byte)(p*29);plainSeed[p*4+1]=(byte)(p*13);plainSeed[p*4+2]=(byte)(p*7);plainSeed[p*4+3]=(byte)(p%4==0?0:p%4==1?1:p%4==2?127:255);}
            var plainBounds=new Sys4NativeSourceRectangle(3,2,61,62);var plainPixelChecks=0;var plainFrameChecks=0;Sys4PreparedNativePlainText plainProducer=null!;
            var plainLegacyDirect=pixelVm.TextState.DirectDrawCount;var plainLegacyNumeric=pixelVm.TextState.NumericDrawCount;var plainLegacyScene=pixelVm.RenderState.TextDrawCommands.Count;
            for(var test=0;test<plainCases;test++)
            {
                var plainAt=4+test*plainPacket;int PI(int n)=>BitConverter.ToInt32(plainInput,plainAt+n*4);var fmt=PI(6);
                raster.PrepareMutableSource(92,64,64,plainSeed);var plainToken=raster.PreparedSource(92);var plainPayload=cacheHost.PrepareSourcePayload(92,plainToken,64);
                var plainGeometry=cacheRegistry.Surfaces.CaptureForSetup(64,64,64,plainBounds);cacheHost.BindSourcePayload(64,plainPayload,plainGeometry);writer.BindForSetup(64,plainGeometry,plainPayload);
                if(effectMode is 1 or 3)GoodCached(0x1a4,Literal(PI(7)),Literal(PI(8)));
                plainProducer=new Sys4PreparedNativePlainText(pixelVm,cacheRegistry.Surfaces,writer,plainFont,0,fmt==1?0:1,fmt==6?1:0,14,extentMode,99);
                if(effectMode==3)plainProducer.PrepareEllipseProfile(Sys4PreparedNativeTextEllipse.Prepare(PI(7),PI(8),Sys4NativeWindowPrecision.Single24));
                pixelVm.PrepareNativeTextCommands(plainProducer);
                if(PI(0)==0x204)
                {
                    var textLength=Array.IndexOf(plainInput,(byte)0,plainAt+plainStringOffset,64)-(plainAt+plainStringOffset);var value=Sys4TextEncoding.ShiftJis.GetString(plainInput,plainAt+plainStringOffset,textLength);
                    plainProducer.PrepareString(value);pixelVm.SetGlobalString(519,value);
                    GoodCached(0x204,Literal(64),Literal(PI(1)),Literal(PI(2)),new Sys4Argument(5,519));
                    Check(plainProducer.Native35598==(value.Length==0?99:0),"native direct empty/nonempty35598 publication");
                }
                else{GoodCached(0x205,Literal(64),Literal(PI(1)),Literal(PI(2)),Literal(PI(3)),Literal(PI(4)),Literal(PI(5)));Check(plainProducer.Native35598==0,"actual native numeric source draw clears35598");}
                Check(cacheRegistry.Surfaces.TryReadLockedSourceB610(out var plainUnlocked)&&plainUnlocked==-1&&!plainToken.WriteLocked,"entire native text run unlocksB610 before frame publication");
                raster.ReadSource(92,plainToken,plainPixels);
                for(var px=0;px<4096;px++){plainPixelChecks++;Check(plainPixels.AsSpan(px*4,4).SequenceEqual(plainOracle.AsSpan(4+test*16384+px*4,4)),"actualVM GDI/native source pixels equal independent Python/x86 font composition extent="+extentMode+" case="+test+" pixel="+px);}
                Buffer.BlockCopy(plainOracle,4+test*16384,plainSeed,0,16384);raster.PrepareSource(93,64,64,64,plainSeed);
                var plainReferencePayload=cacheHost.PrepareSourcePayload(93,raster.PreparedSource(93),64);var plainReferenceGeometry=cacheRegistry.Surfaces.CaptureForSetup(65,64,64,plainBounds);cacheHost.BindSourcePayload(65,plainReferencePayload,plainReferenceGeometry);
                nativeFillRecord.SetDraw(64,0,0,64,64,0,0,0);raster.Clear(2);Check(cacheRange.Execute(1,1,manager.ClockB56C),"actualVM plain text enters canonical range");raster.Read(2,rgba);
                nativeFillRecord.SetDraw(65,0,0,64,64,0,0,0);raster.Clear(2);Check(cacheRange.Execute(1,1,manager.ClockB56C),"independent plain text source enters canonical range");raster.Read(2,referencePixels);Check(rgba.AsSpan().SequenceEqual(referencePixels),"complete rendered actual204/205 frame matches independent source");plainFrameChecks++;
                for(var p=0;p<4096;p++){plainSeed[p*4]=(byte)(p*29);plainSeed[p*4+1]=(byte)(p*13);plainSeed[p*4+2]=(byte)(p*7);plainSeed[p*4+3]=(byte)(p%4==0?0:p%4==1?1:p%4==2?127:255);}
            }
            var plainCurrent=cacheRegistry.Surfaces.TryReadTextSource(64,out var plainCurrentGeometry);Check(plainCurrent&&plainCurrentGeometry!=null,"current plain source retains native geometry");
            var emptyPlain=new Sys4PreparedNativePlainText(pixelVm,cacheRegistry.Surfaces,writer,plainFont,0,1,1,14,extentMode,99);
            Check(emptyPlain.DrawText(998,9,9,"12")&&emptyPlain.Native35598==99&&emptyPlain.DrawText(64,9,9,"")&&emptyPlain.Native35598==99,"missing source/empty string skip35598/font/writer operations");
            Check(!emptyPlain.DrawText(64,9,9,"B")&&emptyPlain.Native35598==99,"unprepared string gates without source write or GDI fallback");
            if(extentMode==1)
            {
                var version=raster.PreparedSource(92);
                var beforeControl=version.ContentVersion;var controlRejected=false;
                try{emptyPlain.DrawAnsi(64,9,9,new byte[]{9,(byte)'7'},2);}catch(NotSupportedException){controlRejected=true;}
                Check(controlRejected&&version.ContentVersion==beforeControl&&emptyPlain.Native35598==99&&cacheRegistry.Surfaces.TryReadLockedSourceB610(out var controlLock)&&controlLock==-1,"unproven configured controls gate before source write/lock/native35598 mutation");
            }
            pixelVm.TextState.SetFontSize(15);Check(!plainProducer.DrawAnsi(64,9,9,new byte[]{(byte)'7',0},1),"changed unprepared font cannot use preceding glyph profile");pixelVm.TextState.SetFontSize(14);
            Check(!plainProducer.DrawAnsi(64,9,9,new byte[]{(byte)'7',0},1),"restoring same logical font values cannot revive stale native font rebuild epoch");
            plainProducer=new Sys4PreparedNativePlainText(pixelVm,cacheRegistry.Surfaces,writer,plainFont,0,1,1,14,extentMode,99);
            var aspectContent=raster.PreparedSource(92).ContentVersion;
            pixelVm.TextState.SetNativeField313D0(1);
            Check(!plainProducer.DrawAnsi(64,9,9,new byte[]{(byte)'7'},1)&&plainProducer.Native35598==99&&raster.PreparedSource(92).ContentVersion==aspectContent,"actual logical aspect change invalidates captured mode0 before writes");
            pixelVm.TextState.SetNativeField313D0(0);
            Check(!plainProducer.DrawAnsi(64,9,9,new byte[]{(byte)'7'},1),"restored logical aspect cannot revive preceding font rebuild epoch");
            plainProducer=new Sys4PreparedNativePlainText(pixelVm,cacheRegistry.Surfaces,writer,plainFont,0,1,1,14,extentMode,0);pixelVm.PrepareNativeTextCommands(plainProducer);
            var aspectPlainRejected=false;try{new Sys4PreparedNativePlainText(pixelVm,cacheRegistry.Surfaces,writer,plainFont,1,1,1,14,extentMode,0);}catch(NotSupportedException){aspectPlainRejected=true;}Check(aspectPlainRejected,"native aspect mode cannot silently use plain profile");
            foreach(var unprovenEffect in new[]{-1,4})
            {
                pixelVm.TextState.SetNativeField55C(unprovenEffect);var effectRejected=false;
                try{new Sys4PreparedNativePlainText(pixelVm,cacheRegistry.Surfaces,writer,plainFont,0,1,1,14,extentMode,0);}catch(NotSupportedException){effectRejected=true;}
                Check(effectRejected&&!plainProducer.DrawAnsi(64,9,9,new byte[]{(byte)'7'},1),"unproven native effect cannot use preceding plain/displaced producer");
            }
            pixelVm.TextState.SetNativeField55C(effectMode);Check(!plainProducer.DrawAnsi(64,9,9,new byte[]{(byte)'7'},1),"restored effect cannot revive preceding font rebuild epoch");
            plainProducer=new Sys4PreparedNativePlainText(pixelVm,cacheRegistry.Surfaces,writer,plainFont,0,1,1,14,extentMode,0);pixelVm.PrepareNativeTextCommands(plainProducer);
            if(effectMode==3)
            {
                plainProducer=new Sys4PreparedNativePlainText(pixelVm,cacheRegistry.Surfaces,writer,plainFont,0,1,1,14,extentMode,99);pixelVm.PrepareNativeTextCommands(plainProducer);
                var untouched=raster.PreparedSource(92);var beforeEllipse=untouched.ContentVersion;var unpreparedEllipse=false;
                try{plainProducer.DrawAnsi(64,9,9,new byte[]{(byte)'7'},1);}catch(NotSupportedException){unpreparedEllipse=true;}
                Check(unpreparedEllipse&&untouched.ContentVersion==beforeEllipse&&plainProducer.Native35598==99&&cacheRegistry.Surfaces.TryReadLockedSourceB610(out var ellipseLock)&&ellipseLock==-1,"unprepared native radii gate before anyB610/source/native35598 mutation");
                plainProducer.PrepareEllipseProfile(Sys4PreparedNativeTextEllipse.Prepare(1,1,Sys4NativeWindowPrecision.Single24));
            }
            GoodCached(0x1a4,Literal(1),Literal(1));
            nativeFillRecord.SetDraw(64,0,0,64,64,0,0,0);var plainNumericBytes=new byte[32];
            void PlainFrame(){var x=9;if(!plainProducer.FormatNumeric(7,3,0x10000,ref x,plainNumericBytes,out var length)||!plainProducer.DrawAnsi(64,x,9,plainNumericBytes,length)||!cacheRange.Execute(1,1,manager.ClockB56C))throw new InvalidOperationException("Prepared native plain frame failed.");}
            for(var warm=0;warm<100;warm++)PlainFrame();var plainTimes=new double[128];var plainPrepared=raster.SourcePreparationCount;var plainGrids=cacheHost.PreparedPayloadCount;var plainCalls=plainFont.NativeCallCount;
            var plainAllocation=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();PlainFrame();plainTimes[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}plainAllocation=GC.GetAllocatedBytesForCurrentThread()-plainAllocation;Array.Sort(plainTimes);
            Check(plainAllocation==0&&plainTimes[121]<=16.67&&plainPrepared==raster.SourcePreparationCount&&plainGrids==cacheHost.PreparedPayloadCount&&plainCalls==plainFont.NativeCallCount,"warm native formatter/font/whole-run lock/glyph/unlock/compose is immediate and allocation/GDI/upload/grid free");
            Check(pixelVm.TextState.DirectDrawCount==plainLegacyDirect&&pixelVm.TextState.NumericDrawCount==plainLegacyNumeric&&pixelVm.RenderState.TextDrawCommands.Count==plainLegacyScene&&pixelVm.RandomState==cacheRng,"actual native text writes private content without legacy metadata or RNG mutation");
            File.WriteAllText(Path.Combine(output,effectMode==3?(extentMode==0?"native-text-ellipse-default-tests.json":"native-text-ellipse-configured-tests.json"):effectMode==2?(extentMode==0?"native-text-repeat-default-tests.json":"native-text-repeat-configured-tests.json"):effectMode==1?(extentMode==0?"native-text-shadow-default-tests.json":"native-text-shadow-configured-tests.json"):extentMode==0?"native-plain-text-tests.json":"native-blank-extent-tests.json"),"{\"status\":\"PASS\",\"cases\":"+plainCases+",\"effect\":"+effectMode+",\"pixels\":"+plainPixelChecks+",\"renderedComparisons\":"+plainFrameChecks+",\"samples\":128,\"allocationBytes\":"+plainAllocation+",\"activeGdiCalls\":0,\"activeUploadDelta\":0,\"activeGridDelta\":0,\"frameP95Ms\":"+plainTimes[121].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"frameMaxMs\":"+plainTimes[127].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"scope\":\"ActualVM204/205/captured mode0 selected font/effects0-3/native blank extents/B610/privateGPU/canonical range versus independent x86 GDI composition. Native font/aspect/reference/movie/content-save/factory/video/gameplay acceptance separate\"}");
            }
            var directTextFixture=Path.Combine(output,"native-gdi-session/direct-text");if(!Directory.Exists(directTextFixture))directTextFixture=Path.Combine(preparationRoot.FullName,"Tools/Artifacts/CombatC3Animated/NativeDirectText284NonemptyPrepared/x86");
            PreparedNativeDirectTextTests.Run(directTextFixture,output,pixelVm,cacheRegistry.Surfaces,writer,raster,cacheHost,nativeFillRecord,()=>cacheRange.Execute(1,1,manager.ClockB56C),(op,args)=>GoodCached(op,args),rgba,referencePixels);
            var fontSessionFixture=Path.Combine(output,"native-gdi-session/font-session");if(!Directory.Exists(fontSessionFixture))fontSessionFixture=Path.Combine(preparationRoot.FullName,"Tools/Artifacts/CombatC3Animated/NativeFontSession286Preparation/x86");
            NativeFontSessionTests.Run(fontSessionFixture,output,pixelVm,cacheRegistry.Surfaces,(op,args)=>ExecuteCached(op,args));
            var fontTextFixture=Path.Combine(output,"native-gdi-session/font-session-text");if(!Directory.Exists(fontTextFixture))fontTextFixture=Path.Combine(preparationRoot.FullName,"Tools/Artifacts/CombatC3Animated/NativeFontSessionText287Prepared/x86");
            var fontTextContext=new NativeFontSessionTextContext(fontTextFixture,output,pixelVm,cacheRegistry.Surfaces,writer,raster,cacheHost,nativeFillRecord,()=>cacheRange.Execute(1,1,manager.ClockB56C),(op,args)=>ExecuteCached(op,args),rgba,referencePixels);
            NativeFontSessionTests.Run(fontTextFixture,output,pixelVm,cacheRegistry.Surfaces,(op,args)=>ExecuteCached(op,args),fontTextContext);

            File.WriteAllText(Path.Combine(output,"prepared-cached-image-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"samples\":128,\"cachedLoadP95Ms\":"+loadTimes[121].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"cachedLoadMaxMs\":"+loadTimes[127].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"gridPreparationDelta\":0,\"uploadDelta\":0,\"scope\":\"Actual VM ordinary/divided cached synthetic payloads and native retirement through canonical physical range; no original decoder/device-format/factory/native-video/gameplay FPS acceptance\"}");
            File.WriteAllText(Path.Combine(output,"prepared-record-raster-tests.json"),"{\"status\":\"PASS\",\"cases\":"+count+",\"checks\":"+checks+",\"pixelChecks\":"+pixels+",\"allocationBytes\":"+allocated+",\"submissionP95Ms\":"+times[121].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"submissionMaxMs\":"+times[127].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"scope\":\"Canonical raw manager/range/signed suppression and supplied raw185 static matrices/copy/view/bounds/position/physical/writeback against independent234 packet/D3D oracle; numeric missing-source endpoints; not live native producers/factory/video/gameplay FPS acceptance\"}");
        }
    }
}
