using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Kamidori.Legacy;

// Source-only producer replay. Font/text/manager/timing history is deliberately
// not adopted; unknown initial allocation bytes never become expected pixels.
internal static class NativeReachedSourceHistory
{
    private sealed class Model
    {
        internal readonly int Width,Height,Kind;internal readonly byte[]? Pixels;internal readonly bool[]? Known;
        internal Model(int w,int h,int kind,byte[]? pixels,bool partial=false){Width=w;Height=h;Kind=kind;Pixels=pixels;Known=partial?new bool[pixels!.Length]:null;}
    }
    internal static void Run(string workspace,string destination,bool freshOccurrences=false,bool joinedText=false,bool explicitTargets=false,bool joinedRaw=false,bool joinedDigits=false,bool nativeHostLoadProfile=false,bool joinedView=false,bool joinedControl=false)
    {
        var root=Path.GetFullPath(workspace);var output=Path.GetFullPath(destination);
        if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||Directory.Exists(output))throw new ArgumentException("Fresh workspace source-history evidence required");Directory.CreateDirectory(output);
        var artifact=Path.Combine(root,"Tools/Artifacts/CombatC3Animated");
        var inventoryBytes=File.ReadAllBytes(Path.Combine(artifact,"NativePrefixOwnership300Targets/repeat-0/native-prefix-ownership-inventory.json"));
        var recipeBytes=File.ReadAllBytes(Path.Combine(artifact,"NativeSourcePreparation312Division/repeat-0/native-reached-source-preparation312.json"));
        var inventorySha=Convert.ToHexString(SHA256.HashData(inventoryBytes));var recipeSha=Convert.ToHexString(SHA256.HashData(recipeBytes));
        if(inventorySha!="B560E4DA99FE9EE75F95A9CDD05EAF1B222E03839022ADC542260D09FBCB6736"||recipeSha!="872A215BB29B00B3F948241762425FC75C1E55D45FC1AF1900E3ADF94DF8ECE5")throw new InvalidOperationException("Witnessed history identity changed");
        using var inventory=JsonDocument.Parse(inventoryBytes);using var recipes=JsonDocument.Parse(recipeBytes);
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vm=new Sys4Vm();var rng=vm.RandomState;var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var registry=new Sys4NativeRecordRegistry(manager);var sources=registry.Surfaces;sources.InitializeFreshNativeOwnership();
        var loadReleased=0;
        if(nativeHostLoadProfile){
            var settings=vfs.ReadAllBytes("SYS4INI.BIN");var createObject=Sys4IndexReader.ReadStartupInteger(settings,"CreateObject");var autoFreeTex=Sys4IndexReader.ReadStartupInteger(settings,"AutoFreeTex");
            if(createObject!=2||autoFreeTex!=3)throw new InvalidOperationException("Pinned compiled native host-load policy changed");
            if((createObject.Value&2)!=0&&(autoFreeTex.Value&2)!=0)for(var slot=0;slot<1000;slot++){if(!sources.ReleaseForCommand(slot)||!sources.TryReadResourceIdentity(slot,out var id)||id!=-1)throw new InvalidOperationException("Native host-load source release mismatch");loadReleased++;}
        }
        var identity=new uint[16];for(var n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0;
        var view=new Sys4PreparedConfiguredViewHost(new Sys4NativeConfiguredViewState(manager),manager,identity,()=>new Sys4NativeAdjustedPivot(0,0,0));
        using var raster=new Sys4PreparedTargetRaster();raster.PrepareTarget(1,32,32);
        var sprite=new Sys4PreparedSpriteRasterHost(raster,1,raster.PreparedTarget(1),identity,16,10,identity);
        var facts=new Sys4NativeSpriteDrawFacts(1,0,0,0,false,false,new Sys4NativeWindowGeometry(1,0,0,0,1,1),identity,identity,identity,identity);
        var host=new Sys4PreparedRecordRasterHost(registry,manager,view,sprite,_=>facts);var writer=new Sys4PreparedNativeSurfaceWriter(sources,host,raster);sources.PrepareWriter(writer);sources.PrepareCopier(writer);
        var targets=new Sys4PreparedNativeRenderTargets(sources,host,raster);
        if(explicitTargets){raster.PrepareNativeDepth(1024,576);targets.BindBackbufferForSetup(2,raster.PrepareDeviceBackbufferForSetup(2));}var creator=new Sys4PreparedNativeSurfaceCreation(sources,host,raster,writer,targets);sources.PrepareCreator(creator);
        var profile=raster.CaptureNativeDeviceProfileForSetup(raster.CaptureDeviceDisplayFormatForSetup());
        var physicalKey=40000ul;
        if(freshOccurrences){
            foreach(var e in inventory.RootElement.GetProperty("events").EnumerateArray()){
                if(e.GetProperty("boundary").GetString()!="before"||e.GetProperty("opcode").GetInt32()!=0x1f8)continue;
                var a=e.GetProperty("arguments").EnumerateArray().Select(v=>v.GetProperty("integer").GetInt32()).ToArray();
                creator.PrepareOccurrence32(a[0],a[1],a[2],a[3],physicalKey++,profile.OpaqueCapability464);
            }
        }
        else foreach(var c in recipes.RootElement.GetProperty("created").EnumerateArray()){
            var slot=c.GetProperty("slot").GetInt32();var w=c.GetProperty("width").GetInt32();var h=c.GetProperty("height").GetInt32();var kind=c.GetProperty("kind").GetInt32();
            if(kind==0)creator.Prepare(slot,w,h,physicalKey++);else creator.PrepareTarget32(slot,w,h,kind,physicalKey++,profile.OpaqueCapability464);
        }
        var loader=new Sys4PreparedCachedImageLoader(sources,host);sources.PrepareLoader(loader);var preparation=new Sys4PreparedNativeImagePreparation(vfs,raster,host,loader,32,128);
        var images=new Dictionary<(int,uint,bool),Model>();
        foreach(var r in recipes.RootElement.GetProperty("imageVariants").EnumerateArray()){
            var id=r.GetProperty("resource").GetInt32();var key=r.GetProperty("packedKey").GetUInt32();var divided=r.GetProperty("divided").GetBoolean();var image=preparation.Prepare(id,key,divided,physicalKey++);
            images.Add((id,key,divided),new Model(image.Width,image.Height,divided?3:0,image.WithColorKey(key)));
        }
        if(joinedText&&!freshOccurrences)throw new ArgumentException("Joined text requires exact occurrence allocations");
        var joined=joinedText?new NativeJoinedTextBinding(root,vfs,inventory.RootElement.GetProperty("events").EnumerateArray().ToArray(),vm,sources,writer):null;
        var raw=joinedRaw?new NativeJoinedRawBinding(root,vfs,inventory.RootElement.GetProperty("events").EnumerateArray().ToArray(),vm,registry,joinedDigits,joinedView?view.State:null,joinedControl):null;var anchor=0;
        var uploads=raster.SourcePreparationCount;var grids=host.PreparedPayloadCount;var models=new Dictionary<int,Model>();var resources=new Dictionary<int,int>();
        if(nativeHostLoadProfile)for(var slot=0;slot<1000;slot++){if(!sources.TryReadResourceIdentity(slot,out var id))throw new InvalidOperationException("Host-load source identity unknown");resources.Add(slot,id);}
        var checks=0;long knownChannels=0;var selectedCount=0;var clearCount=0;long clearedPixels=0;var explicitSelection=false;var commands=new SortedDictionary<int,int>();var unknownResourceQueries=new List<object>();
        void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Reached source history315: "+message);}
        void VerifyRectangle(int slot,Sys4NativeSourceRectangle rect){
            var model=models[slot];Check(sources.TryReadTextSource(slot,out var geometry)&&geometry!=null,"current writer geometry");var payload=host.RequireCurrentSourceForRead(slot,geometry!);
            var observed=new byte[model.Width*model.Height*4];raster.ReadAllocatedSourceForSetup(payload.Key,payload.Token,observed);
            for(int y=rect.Top;y<rect.Bottom;y++)for(int x=rect.Left;x<rect.Right;x++)for(int c=0;c<4;c++){var at=(y*model.Width+x)*4+c;if(model.Known==null||model.Known[at]){Check(observed[at]==model.Pixels![at],"witnessed written channel matches independent CPU replay");knownChannels++;}}
        }
        foreach(var e in inventory.RootElement.GetProperty("events").EnumerateArray()){
            if(e.GetProperty("boundary").GetString()!="before")continue;raw?.AdvanceBefore(anchor++);var op=e.GetProperty("opcode").GetInt32();var sourceOp=op is 0x1f8 or 0x1f9 or 0x1fa or 0x207 or 0x208 or 0x209 or 0x20b or 0x216 or 0x249;
            var fontOp=op is 0x75 or 0x76 or 0x77 or 0x78 or 0x1a5 or 0x2bd;
            if(op==0x20c){explicitSelection=false;continue;}
            var targetOp=explicitTargets&&op is 0x20d or 0x20e;
            if(!sourceOp&&!targetOp&&!(joinedText&&(fontOp||op is 0x204 or 0x205)))continue;
            
            var a=e.GetProperty("arguments").EnumerateArray().Select((v,i)=>op==0x1a5||op==0x204&&i>=3?0:v.GetProperty("integer").GetInt32()).ToArray();
            if(targetOp){
                if(op==0x20d){var slot=unchecked((uint)a[0])<=999?a[0]:-1;targets.SelectCurrent(slot);Check(targets.SelectedSourceId==slot,"actual native target selection");selectedCount++;explicitSelection=true;}
                else{
                    Check(explicitSelection&&targets.SelectedSourceId is >=0,"clear follows explicit select without omitted manager pass");var slot=targets.SelectedSourceId!.Value;
                    sources.TryReadTextSource(slot,out var geometry);var payload=host.RequireCurrentSourceForRead(slot,geometry!);var version=payload.Token.ContentVersion;targets.ClearSelected();
                    Check(payload.Token.ContentVersion==version+1&&payload.Token.PixelsDefined,"native clear publishes full current alias content");
                    var pixels=new byte[geometry!.Width*geometry.Height*4];raster.ReadSource(payload.Key,payload.Token,pixels);
                    for(var n=0;n<pixels.Length;n+=4)Check(pixels[n]==0&&pixels[n+1]==0&&pixels[n+2]==0&&pixels[n+3]==(payload.Token.OpaqueRenderTarget?255:0),"native full clear RGBA matches actual target format");
                    clearedPixels+=pixels.Length/4;clearCount++;
                }continue;
            }
            if(fontOp){joined!.Font(op,a);continue;}
            if(op is 0x204 or 0x205){
                var model=models[a[0]];Check(model.Pixels!=null,"joined text model exists");sources.TryReadTextSource(a[0],out var geometry);
                joined!.Draw(e,a,model.Pixels!,model.Width,model.Height,geometry!.Bounds);
                var payload=host.RequireCurrentSourceForRead(a[0],geometry);var observed=new byte[model.Pixels!.Length];raster.ReadAllocatedSourceForSetup(payload.Key,payload.Token,observed);
                Check(observed.AsSpan().SequenceEqual(model.Pixels),"entire text allocation matches independent CPU glyph replay");joined.Compared(observed.Length);continue;
            }
            commands[op]=commands.GetValueOrDefault(op)+1;
            if(op==0x1f8){Check(sources.RetireMovieForCommand(a[0])&&sources.CreateForCommand(a[0],a[1],a[2],a[3]),"native create");var textTracked=joinedText&&a[0] is 42 or 71 or 140;var tracked=a[0] is 3 or 66 or 67 or 68||textTracked;models[a[0]]=new Model(a[1],a[2],a[3],tracked?new byte[a[1]*a[2]*4]:null,tracked);resources[a[0]]=-1;if(textTracked){sources.TryReadTextSource(a[0],out var geometry);var payload=host.RequireCurrentSourceForRead(a[0],geometry!);raster.ReadAllocatedSourceForSetup(payload.Key,payload.Token,models[a[0]].Pixels!);}}
            else if(op is 0x1f9 or 0x249){var key=a[2]<0?0u:0xff000000u|(unchecked((uint)a[2])&0xffffffu);Check(sources.RetireMovieForCommand(a[1]),"native image movie retirement");var image=sources.ResolveImageForCommand(a[0])!;try{Check(sources.LoadForCommand(image,a[1],key,op==0x249),"native image load");}finally{sources.ReleaseResolvedImage(image);}models[a[1]]=images[(a[0],key,op==0x249)];resources[a[1]]=op==0x249?-1:a[0];}
            else if(op==0x1fa){Check(sources.RetireMovieForCommand(a[0])&&sources.ReleaseForCommand(a[0]),"native retire");models.Remove(a[0]);resources[a[0]]=-1;}
            else if(op==0x216){var available=sources.TryReadResourceIdentity(a[1],out var id);var expectedAvailable=resources.TryGetValue(a[1],out var expected);Check(available==expectedAvailable,"resource knownness matches actual preceding producer writes");if(available)Check(id==expected,"native718 identity query");else unknownResourceQueries.Add(new{slot=a[1],script=e.GetProperty("script").GetString(),offset=e.GetProperty("offset").GetInt32()});}
            else if(op==0x208){Check(sources.TryReadMetrics(a[0],out var w,out var h),"native metrics query");Check(models.TryGetValue(a[0],out var model)?w==model.Width&&h==model.Height:w==0&&h==0,"queried dimensions versus command recipes");}
            else if(op==0x209){Check(sources.WriteBoundsExisting(a[0],new Sys4NativeSourceRectangle(a[1],a[2],unchecked(a[1]+a[3]),unchecked(a[2]+a[4]))),"native bounds write");}
            else if(op==0x20b){
                var model=models[a[0]];Check(model.Pixels!=null&&model.Known!=null,"fill model is explicitly tracked private source");var rect=new Sys4NativeSourceRectangle(a[1],a[2],unchecked(a[1]+a[3]),unchecked(a[2]+a[4]));var alpha=Math.Min(a[5],255);var rgb=0xff000000u|(unchecked((uint)a[6])&0xffffffu);
                Check(sources.FillForCommand(a[0],rect,rgb,alpha),"native private fill");sources.TryReadTextSource(a[0],out var geometry);var bounds=geometry!.Bounds;rect=new Sys4NativeSourceRectangle(Math.Max(rect.Left,bounds.Left),Math.Max(rect.Top,bounds.Top),Math.Min(rect.Right,bounds.Right),Math.Min(rect.Bottom,bounds.Bottom));
                for(int y=rect.Top;y<rect.Bottom;y++)for(int x=rect.Left;x<rect.Right;x++){var at=(y*model.Width+x)*4;model.Pixels![at]=(byte)(rgb>>16);model.Pixels[at+1]=(byte)(rgb>>8);model.Pixels[at+2]=(byte)rgb;for(int c=0;c<3;c++)model.Known![at+c]=true;if(alpha>=0){model.Pixels[at+3]=(byte)alpha;model.Known![at+3]=true;}}
                VerifyRectangle(a[0],rect);
            }
            else if(op==0x207){
                var from=new Sys4NativeSourceRectangle(a[2],a[3],unchecked(a[2]+a[4]),unchecked(a[3]+a[5]));var to=new Sys4NativeSourceRectangle(a[6],a[7],unchecked(a[6]+a[4]),unchecked(a[7]+a[5]));var source=models[a[0]];var target=models[a[1]];
                Check(sources.CopyForCommand(a[0],a[1],from,to),"native private copy");sources.TryReadTextSource(a[0],out var sg);sources.TryReadTextSource(a[1],out var dg);
                if(Sys4NativeSurfaceCopy.Clip(ref from,ref to,sg!.Bounds,dg!.Bounds)){
                    Check(source.Pixels!=null&&target.Pixels!=null&&target.Known!=null&&a[0]!=a[1],"witnessed independent copy footprint");
                    for(int y=0;y<from.Bottom-from.Top;y++)for(int x=0;x<from.Right-from.Left;x++)for(int c=0;c<4;c++){var s=((from.Top+y)*source.Width+from.Left+x)*4+c;var d=((to.Top+y)*target.Width+to.Left+x)*4+c;target.Pixels![d]=source.Pixels![s];target.Known![d]=source.Known==null||source.Known[s];}
                    VerifyRectangle(a[1],to);
                }
            }
        }
        joined?.Finish();
        if(nativeHostLoadProfile){Check(loadReleased==1000&&unknownResourceQueries.Count==0,"explicit compiled host-load profile establishes every queried identity");File.WriteAllText(Path.Combine(output,"native-host-load-source328.json"),JsonSerializer.Serialize(new{status="PASS_EXPLICIT_HOST_LOAD_SOURCE_PROFILE",released=loadReleased,queries=commands[0x216],unknownQueries=unknownResourceQueries.Count,sourceCommands=commands.Values.Sum(),occurrences=creator.ConsumedOccurrenceCount,draws=joined!.DrawCount,activeUploadDelta=raster.SourcePreparationCount-uploads,activeGridDelta=host.PreparedPayloadCount-grids,rngUnchanged=vm.RandomState==rng,scope="Explicit native0040FAA0 host-load entry profile: compiledCreateObject2/AutoFreeTex3 execute actual47B6B0 release for1000 slots. No heap defaults or reset opcode injected. This is opt-in load boundary semantics, not proof that old reconstructed prefix invoked it; full startup/font policy/manager-clock/producer save/factory/video/gameplay remain open."}));}
        if(raw!=null){var digest=raw.Finish();if(joinedControl)File.WriteAllText(Path.Combine(output,"native-joined-control331.json"),JsonSerializer.Serialize(new{status="PASS_JOINED_COLD_CONTROL_ONLY",commands=raw.CommandCount,controlCommands=raw.ControlCommands,viewCommands=raw.ViewCommands,viewSha256=raw.ViewSha256,records=registry.Count,rawSha256=digest,checks=raw.Checks,sourceCommands=commands.Values.Sum(),draws=joined!.DrawCount,occurrences=creator.ConsumedOccurrenceCount,unknownQueries=unknownResourceQueries.Count,activeUploadDelta=raster.SourcePreparationCount-uploads,activeGridDelta=host.PreparedPayloadCount-grids,rngUnchanged=vm.RandomState==rng,scope="All53 native242 control writes join chronological canonical producer and complete185-word registry matches separate full VM dispatch. Manager clock/aging/startup/save/factory/video/gameplay remain open."}));if(joinedView)File.WriteAllText(Path.Combine(output,"native-joined-view329.json"),JsonSerializer.Serialize(new{status="PASS_JOINED_COLD_VIEW_ONLY",commands=raw.CommandCount,viewCommands=raw.ViewCommands,viewSha256=raw.ViewSha256,records=registry.Count,rawSha256=digest,sourceCommands=commands.Values.Sum(),draws=joined!.DrawCount,occurrences=creator.ConsumedOccurrenceCount,unknownQueries=unknownResourceQueries.Count,activeUploadDelta=raster.SourcePreparationCount-uploads,activeGridDelta=host.PreparedPayloadCount-grids,rngUnchanged=vm.RandomState==rng,scope="Same VM configured-view/source/font/raw/target producer. All81 native view setters and185 view words/range equal separate full VM dispatch. View and record finite starts remain unaged; actual manager clocks/draw/window/startup/save/factory/video/gameplay remain open."}));File.WriteAllText(Path.Combine(output,joinedDigits?"native-joined-raw327.json":"native-joined-raw326.json"),JsonSerializer.Serialize(new{status="PASS_JOINED_COLD_RAW_ONLY",commands=raw.CommandCount,checks=raw.Checks,records=registry.Count,words=registry.Count*185,sha256=digest,sourceCommands=commands.Values.Sum(),draws=joined!.DrawCount,selectedCount,clearCount,occurrences=creator.ConsumedOccurrenceCount,activeUploadDelta=raster.SourcePreparationCount-uploads,activeGridDelta=host.PreparedPayloadCount-grids,rngUnchanged=vm.RandomState==rng,scope=$"Chronological joined raw setters/source/font/text/explicit targets. All{raw.CommandCount} cold words equal separate full VM dispatch; narrower10563 subset independently matches pinned299. Active-source query outputs use an isolated scratch global, not original game destinations. Native20C manager/clock/finite aging/startup718/save/factory/video/gameplay remain open."}));}
        if(explicitTargets){Check(selectedCount==144&&clearCount==72,"all witnessed explicit target selections/clears consumed");File.WriteAllText(Path.Combine(output,"native-joined-explicit-target325.json"),JsonSerializer.Serialize(new{status="PASS_JOINED_EXPLICIT_TARGETS_ONLY",selectedCount,clearCount,clearedPixels,sourceCommands=commands.Values.Sum(),draws=joined!.DrawCount,occurrences=creator.ConsumedOccurrenceCount,activeUploadDelta=raster.SourcePreparationCount-uploads,activeGridDelta=host.PreparedPayloadCount-grids,rngUnchanged=vm.RandomState==rng,scope="Actual same-device/source/target selection and native full clear. Every clear follows explicit select without omitted20C. Canonical20C manager/queue/window/clock draws not executed here; startup/718/save/factory/video/gameplay remain open."}));}
        if(joined!=null)File.WriteAllText(Path.Combine(output,"native-joined-source-text323.json"),JsonSerializer.Serialize(new{status="PASS_JOINED_FIXTURE_METADATA_GAPS",draws=joined.DrawCount,fontCallbacks=1049,layouts=joined.LayoutCount,comparedBytes=joined.ComparedBytes,textChecks=joined.Checks,coldGdiCalls=joined.GdiPreparationCalls,occurrences=creator.ConsumedOccurrenceCount,unknownQueries=unknownResourceQueries.Count,activeUploadDelta=raster.SourcePreparationCount-uploads,activeGridDelta=host.PreparedPayloadCount-grids,rngUnchanged=vm.RandomState==rng,scope="Same canonical source/font/text owners; explicit Mincho/zero-tail startup fixture. CPU glyph replay starts from inactive actual allocation snapshots without claiming native initialized pixels. Native startup/clock/manager/save/factory/video/gameplay remain open."}));
        Check(commands.Values.Sum()==7547,"all witnessed source operations consumed");Check(raster.SourcePreparationCount==uploads&&host.PreparedPayloadCount==grids&&vm.RandomState==rng,"no replay upload/grid/RNG change");
        if(freshOccurrences)Check(creator.PreparedOccurrenceCount==294&&creator.ConsumedOccurrenceCount==294,"all exact fresh physical creation occurrences consumed once");
        var masks=models.Where(p=>p.Key is 3 or 66 or 67 or 68).OrderBy(p=>p.Key).Select(p=>new{slot=p.Key,width=p.Value.Width,height=p.Value.Height,knownChannels=p.Value.Known!.Count(v=>v),maskSha256=Convert.ToHexString(SHA256.HashData(p.Value.Known.Select(v=>v?(byte)1:(byte)0).ToArray())),knownBytesSha256=Convert.ToHexString(SHA256.HashData(p.Value.Pixels!))}).ToArray();
        File.WriteAllText(Path.Combine(output,"native-reached-source-history315.json"),JsonSerializer.Serialize(new{status=unknownResourceQueries.Count==0?"PASS_SOURCE_HISTORY_ONLY":"PASS_WRITER_HISTORY_METADATA_GAPS",inventorySha256=inventorySha,recipeSha256=recipeSha,checks,knownChannels,commands,commandCount=commands.Values.Sum(),activeUploadDelta=raster.SourcePreparationCount-uploads,activeGridDelta=host.PreparedPayloadCount-grids,masks,unknownResourceQueries,scope="All7547 reached source operations visited; actual create/load/retire/fill/copy/metrics and known resource queries through canonical producer owners. Unknown718 queries recorded without a value or VM destination write, not executed as native. Written private channels verified against independent CPU masks, unknown initial bytes never adopted. Font/text/manager/native clock/rendering/source718 bootstrap/save/factory/video/gameplay remain separate; this is not complete saved-prefix reconstruction."}));
        if(freshOccurrences)File.WriteAllText(Path.Combine(output,"native-reached-occurrences322.json"),JsonSerializer.Serialize(new{status="PASS_FRESH_WRITER_HISTORY_METADATA_GAPS",prepared=creator.PreparedOccurrenceCount,consumed=creator.ConsumedOccurrenceCount,checks,knownChannels,commandCount=commands.Values.Sum(),activeUploadDelta=raster.SourcePreparationCount-uploads,activeGridDelta=host.PreparedPayloadCount-grids,unknownQueries=unknownResourceQueries.Count,scope="All294 witnessed ordinary/kind1/kind2 creations consume separate native cold allocations. Full7547 writer replay preserves prior315 written-channel/mask proof. No retained old pixel payload used as fresh. Initial718/font/text/clock/save/factory/video/gameplay remain open."}));
    }
}

