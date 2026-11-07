using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Synthetic scripts and an owned hidden raster; no game data, capture or audio.
internal static class CanonicalScenarioStages606Tests
{
    private sealed class Bgm : ISys4NativeBgmFadeBackend
    {
        private static Exception Unexpected()=>new InvalidOperationException("No audio operation in scenario fixture");
        public int ReadStoredBaseVolume()=>throw Unexpected();public bool IsPlaying()=>throw Unexpected();
        public void SetBaseAndPhysicalVolume(int value)=>throw Unexpected();public void StoreBaseVolume(int value)=>throw Unexpected();
        public void ApplyPhysicalVolume(int value)=>throw Unexpected();public void Start(int id,int loop)=>throw Unexpected();public void Stop()=>throw Unexpected();
    }
    private sealed class Range : ISys4NativeRangeRenderHost,ISys4NativeConfiguredViewOwner,ISys4NativeRawRecordOwner
    {
        public Sys4NativeConfiguredViewState ConfiguredViewState{get;}public Sys4NativeRecordRegistry NativeRecordRegistry{get;}
        internal Range(Sys4NativeConfiguredViewState state,Sys4NativeRecordRegistry registry){ConfiguredViewState=state;NativeRecordRegistry=registry;}
        private static Exception Unexpected()=>new InvalidOperationException("No range publication in scenario fixture");
        public int SelectedTargetB548=>throw Unexpected();public int OuterCompositeB61C=>throw Unexpected();public int DeviceMode48C=>throw Unexpected();public int OverlayB634=>throw Unexpected();
        public int PhysicalBeginScene()=>throw Unexpected();public int PhysicalEndScene()=>throw Unexpected();public void SelectTarget(int id)=>throw Unexpected();
        public void SaveAndResetOuterMatrix()=>throw Unexpected();public void UpdateConfiguredView()=>throw Unexpected();public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState m)=>throw Unexpected();
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState m)=>throw Unexpected();public void DrawOverlay()=>throw Unexpected();public void PublishTarget38()=>throw Unexpected();
        public void PresentBackbuffer()=>throw Unexpected();public void RestoreOuterMatrix()=>throw Unexpected();public void ClearQueuedWork()=>throw Unexpected();
    }
    private sealed class Vfs : IReadOnlyVfs
    {
        internal readonly Dictionary<int,VfsEntry> Entries=new();
        internal readonly List<int> Numeric=new();
        internal readonly Dictionary<string,byte[]> Named=new(StringComparer.OrdinalIgnoreCase);
        public VfsEntry ResolveNumeric(int id){Numeric.Add(id);return Entries.TryGetValue(id,out var e)?e:throw new IOException("Owned fixture missing");}
        public VfsEntry Resolve(string id)=>throw new InvalidOperationException("Unexpected named resolve");
        public bool TryResolve(string id,out VfsEntry e){e=null!;throw new InvalidOperationException("Unexpected availability lookup");}
        public byte[] ReadAllBytes(string id)=>Named[id];
    }
    private static byte[] Script(params uint[] words)
    {
        var b=new byte[60+words.Length*4];Encoding.ASCII.GetBytes("SYS4433").CopyTo(b,0);
        void Put(int at,uint v)=>BitConverter.GetBytes(v).CopyTo(b,at);
        Put(0x20,0x1c);foreach(var at in new[]{0x28,0x30,0x38})Put(at,(uint)words.Length);
        for(var n=0;n<words.Length;n++)Put(60+n*4,words[n]);return b;
    }
    private static byte[] Settings()
    {
        // One owned archive slot and empty entry/metadata/settings lists.
        var blob=new byte[276];blob[0]=1;
        using var stream=new MemoryStream();using var w=new BinaryWriter(stream);
        w.Write(Encoding.ASCII.GetBytes("S4IC0000"));w.Write(blob.Length);w.Write(blob.Length);w.Write(blob.Length+(blob.Length+7)/8);
        for(var at=0;at<blob.Length;at+=8){w.Write((byte)255);w.Write(blob,at,Math.Min(8,blob.Length-at));}
        return stream.ToArray();
    }
    internal static void Run(string output,bool deferMode=false)
    {
        Directory.CreateDirectory(output);var checks=0;var order=new List<string>();
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("ScenarioStages606: "+name);}
        var vfs=new Vfs();
        void Entry(int id,params uint[] words){var p=Path.Combine(output,"owned-"+id+".bin");var b=Script(words);File.WriteAllBytes(p,b);vfs.Entries[id]=new VfsEntry("OWNED-"+id+".BIN",VfsSourceKind.Mod,p,0,b.Length);}
        // Root1001 calls child1002. All IDs/words are explicitly fixture inputs.
        Entry(1001,3,0,1002,2);Entry(1002,2);Entry(1003,3,0,1004,2);Entry(1004,2);
        // Literal call tables: the second query must see the newly admitted
        // child's write, while the first query cannot see future children.
        Entry(1005,0x55,3,0x120,0,1006,0x55,3,0x111f,0,1007,0x55,3,0x1120,0,7777,
            0x61,12,1,3,0x120,0,0,3,12,1,2);
        Entry(1006,0x55,3,0x121,0,1008,0x12c,12,2,3,0x120,0,0,0,0,0,0,3,12,2,2);
        Entry(1007,2);Entry(1008,2);
        Entry(1009,0x55,3,0x9000,0,1010,0x61,12,3,3,0x9000,0,0,3,12,3,2);Entry(1010,2);
        vfs.Named["SCINIT.BIN"]=Script(0x55,3,0x1372dd,0,1001,0x55,3,0x1372de,0,1003,0x55,3,0x1372df,0,1005,0x55,3,0x1372e0,0,1009,2);
        vfs.Named["CHECKCONFIG.BIN"]=Script(0x55,3,0xfd49a,0,1,2);
        Entry(Sys4CanonicalColdResources.Sc0000Resource,2);
        var vm=new Sys4Vm();vm.EnableNativeInputBankShadow();vm.StartRootScript(Sys4ScriptParser.Parse(Script(2)),"OWNED-ROOT.BIN");
        var rng=vm.RandomState;var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);
        var registry=new Sys4NativeRecordRegistry(manager);var sources=registry.Surfaces;sources.InitializeFreshNativeOwnership();
        var identity=new uint[16];for(var i=0;i<16;i++)identity[i]=i%5==0?0x3f800000u:0;
        var view=new Sys4PreparedConfiguredViewHost(new Sys4NativeConfiguredViewState(manager),manager,identity,()=>new Sys4NativeAdjustedPivot(0,0,0));
        using var raster=new Sys4PreparedTargetRaster();raster.PrepareTarget(1,32,32);
        var sprite=new Sys4PreparedSpriteRasterHost(raster,1,raster.PreparedTarget(1),identity,16,10,identity);
        var facts=new Sys4NativeSpriteDrawFacts(1,0,0,0,false,false,new Sys4NativeWindowGeometry(1,0,0,0,1,1),identity,identity,identity,identity);
        var host=new Sys4PreparedRecordRasterHost(registry,manager,view,sprite,_=>facts);
        var writer=new Sys4PreparedNativeSurfaceWriter(sources,host,raster);
        var range=new Sys4NativeRangeRenderPass(vm.RenderState,registry,new Sys4NativeDeviceSceneState(0,0,0),manager,new Range(view.State,registry));
        var wait=new Sys4PreparedGraphicsWaitHost(vm,manager,range,()=>throw new InvalidOperationException("No frame clock in preparation fixture"));
        var samples=0;var recorded=WorkspaceHostClockJournal.Record(0,0,()=>++samples==1?1000u:throw new InvalidOperationException("No clock sample in preparation fixture"),_=>throw new InvalidOperationException("No sleep in preparation fixture"));
        vm.AttachRecordedNativePresentation(recorded.Clock.Bind(()=>0),(ISys4NativeFlaggedInputHost)recorded.Clock.BindInput(()=>0,new Sys4NativeDeviceInput(false,false)),recorded.Clock.BindBgm(()=>0,new Bgm()),()=>throw new InvalidOperationException("No voice query"),wait,new Sys4NativeSurfaceTransitionQueue(manager),_=>throw new InvalidOperationException("No target preparation"),range);
        bool foreignReadTextRefused=false;
        try{vm.AttachNativeAdvLayouts(new Sys4NativeAdvLayouts(sources,1,1,1,new Sys4NativeReadTextDb()));}
        catch(InvalidOperationException){foreignReadTextRefused=true;}
        Check(foreignReadTextRefused,"764 foreign read-text owner refused before layout attachment");
        var layouts=new Sys4NativeAdvLayouts(sources,1,1,1,vm.NativeReadText764);vm.AttachNativeAdvLayouts(layouts);
        Check(ReferenceEquals(layouts.ReadText,vm.NativeReadText764),"764 layout and VM share one read-text database");
        // Reuse the established real font-layout/bootstrap constructors, without
        // transition/draw fixtures or fabricated/uninitialized font owners.
        const string face="ＭＳ 明朝";var faceBytes=Sys4TextEncoding.ShiftJis.GetBytes(face);
        var bootstrap=Sys4PreparedNativeFontBootstrap.Prepare(new byte[60],faceBytes);
        var p=bootstrap.CopyRecord(0);var catalog=Sys4PreparedNativeFontCatalog.Prepare(p,1,Array.Empty<byte[]>(),Array.Empty<uint>());
        var index=catalog.FindAnsi(faceBytes,faceBytes.Length);Check(index>=0,"explicit installed fixture font available");
        var layout=Sys4PreparedNativeFontLayout.Prepare(p,bootstrap.CopyRecord(2),24,false,1,1,1,0,0,0,index,catalog.Pitch(index));
        var records=Enumerable.Range(0,4).Select(layout.CopyRecord).ToArray();
        var gdi=Sys4PreparedNativeFontRebuild.Prepare(0,records,layout);
        var root=new Sys4PreparedNativeFontNode(layout,gdi,Sys4PreparedNativeFontFamilyHistory.PrepareBootstrap(faceBytes),face,24,0,0,index,catalog.Pitch(index));
        var graph=new Sys4PreparedNativeFontGraph(root,catalog,1,1,1,0);graph.Seal();
        vm.TextState.SetFontSize(24);vm.TextState.SetFontFace(face);vm.TextState.SetFontWeightEnabled(0);vm.TextState.SetNativeField313D0(0);vm.TextState.SetNativeField55C(1);
        var shared=new Sys4PreparedNativeDirectTextState(vm,sources,Array.Empty<Sys4PreparedNativeDirectGlyph>(),new byte[20],0,0,5);
        var font=new Sys4PreparedNativeFontSession(vm,sources,shared,graph);
        var closure=new Dictionary<int,Sys4ResolvedScript>();var unparsable=new SortedSet<int>();
        Action? before=null;Exception? directFailure=null;Exception? observerFailure=null;
        Sys4CanonicalAdvText.ScenarioLoad? observed=null;var callbacks=0;
        var scriptIdentities=new Sys4CanonicalScriptIdentityCatalog();
        var adv=Sys4CanonicalAdvText.Prepare(vm,layouts,writer,font,registry,Settings(),vfs,Sys4ScriptParser.Parse(Script(2)),new[]{0},closure,unparsable,
            null,null,new SortedSet<uint>(),new List<uint[]>(),strings=>{order.Add("direct");if(directFailure!=null)throw directFailure;Check(strings.Count==0,"empty scenario requests no direct payload");return Array.Empty<int>();},
            Array.Empty<Sys4PreparedNativeDirectText>(),()=>{order.Add("before");before?.Invoke();},load=>{order.Add("loaded");callbacks++;observed=load;if(observerFailure!=null)throw observerFailure;},scriptIdentities,deferRegisteredDependency:deferMode?id=>id is 1004 or 1010:null);
        var registration=checked(ReplaySceneCatalog.TableBase+(uint)(ReplaySceneCatalog.FirstCategory*ReplaySceneCatalog.CategoryStride+ReplaySceneCatalog.FirstSlot));
        vfs.Numeric.Clear();Check(adv.PrepareScenario(9999)==null&&vfs.Numeric.Count==0&&order.Count==0,"non-event has no callbacks or VFS work");
        vm.SetGlobalInteger(registration,1001);Check(adv.PrepareScenario(1001)==null&&vfs.Numeric.Count==0&&order.Count==0,"registered event returns before hook and VFS");vm.SetGlobalInteger(registration,0);
        before=()=>vm.SetGlobalInteger(registration,1001);var blocked=false;
        try{adv.PrepareScenario(1001);}catch(NotSupportedException){blocked=true;}
        Check(blocked&&vfs.Numeric.Count==0&&callbacks==0&&scriptIdentities.Count==0,"registration changed by before hook rejected before VFS and provenance");
        vm.SetGlobalInteger(registration,0);before=null;order.Clear();
        var result=adv.PrepareScenario(1001);Check(result?.NumericId==1001&&closure.Count==2&&observed!=null,"root and child closure admitted");
        Check(order.SequenceEqual(new[]{"before","direct","loaded"}),"hook preparation observer order");
        var load=observed!;Check(load.Added.SequenceEqual(new[]{1001,1002})&&load.TextNodes.SequenceEqual(new[]{0}),"numeric closure and valid live node");
        Check(load.Shows==0&&load.Packets==0&&load.Images.Count==0&&load.DirectAdded.Length==0,"owned no-payload scenario has no glyph/image work");
        foreach(var t in new[]{load.Milliseconds,load.AdmissionMilliseconds,load.ClosureMilliseconds,load.FontNodeMilliseconds,load.TextMilliseconds,load.DirectMilliseconds,load.ImageMilliseconds,load.BeforeCallbackMilliseconds})
            Check(double.IsFinite(t)&&t>=0,"reported elapsed scope finite and nonnegative");
        Check(load.BeforeCallbackMilliseconds>=load.Milliseconds&&load.Milliseconds>=load.ClosureMilliseconds,"overlapping timer scopes ordered, not additive");
        Check(load.MusicMilliseconds==0&&load.PreloadMilliseconds==0,"direct ADV call does not fabricate session/bootstrap timings");
        vfs.Numeric.Clear();order.Clear();adv.PrepareScenario(1001);
        Check(vfs.Numeric.Count==0&&observed!.Added.Count==0&&callbacks==2,"cached root is still a load boundary without duplicate resolution");
        vm.SetGlobalInteger(registration,1004);vfs.Numeric.Clear();order.Clear();blocked=false;
        if(deferMode)
        {
            var admitted=adv.PrepareScenario(1003);
            Check(admitted?.NumericId==1003&&observed!.DeferredProtectedDependencies.SetEquals(new[]{1004}),"ordinary root admitted with opaque deferred optional child");
            Check(!vfs.Numeric.Contains(1004)&&!closure.ContainsKey(1004)&&callbacks==3,"protected child never resolved/read/parsed/prepared; ordinary load callback completes");
            var guard=new Sys4CanonicalScenarioSourceGuard(vm,vfs);vfs.Numeric.Clear();
            var callVm=new Sys4Vm();
            callVm.ExternalScriptResolver=id=>{guard.DemandUnregistered(id);var e=vfs.ResolveNumeric(id);return new Sys4ResolvedScript(id,e.LogicalId,Sys4ScriptParser.Parse(e.ReadAllBytes()));};
            callVm.StartRootScript(admitted!.Script,"OWNED-1003.BIN");var stopped=callVm.StepFrame(10);
            Check(stopped.StopReason==Sys4VmStopReason.InvalidOperand&&vfs.Numeric.Count==0,"actual attempted protected call still fails before VFS access");
            File.WriteAllText(Path.Combine(output,"scenario-deferred683.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Owned no-text/no-image scripts: root/before-hook refusal retained, optional child deferred before VFS, actual child execution refused before VFS. Native/Unity/gameplay acceptance separate."}));
            Console.WriteLine($"PASS {checks} deferred scenario isolation checks");return;
        }
        try{adv.PrepareScenario(1003);}catch(NotSupportedException){blocked=true;}
        Check(blocked&&!vfs.Numeric.Contains(1004)&&callbacks==2,"registered child rejected before its VFS access; no completion callback");
        Check(closure.ContainsKey(1003)&&!closure.ContainsKey(1004),"partial closure mutation on failure preserved");vm.SetGlobalInteger(registration,0);
        directFailure=new IOException("Owned direct preparation failure");var retained=false;var reopen=adv.Text.LoadBoundaryReopenCount;
        try{adv.PrepareScenario(1001);}catch(IOException ex){retained=ReferenceEquals(ex,directFailure);}
        Check(retained&&callbacks==2,"direct failure preserves identity and suppresses observer");directFailure=null;
        adv.PrepareScenario(1001);Check(adv.Text.LoadBoundaryReopenCount==reopen+2&&callbacks==3,"text remains sealed after later direct preparation failure");
        observerFailure=new IOException("Owned observer failure");retained=false;
        try{adv.PrepareScenario(1001);}catch(IOException ex){retained=ReferenceEquals(ex,observerFailure);}
        Check(retained&&callbacks==4,"observer exception propagates unchanged");observerFailure=null;adv.PrepareScenario(1001);
        Check(callbacks==5&&vm.RandomState==rng&&raster.SourcePreparationCount==0&&recorded.Journal.Count==0&&samples==1,"reusable sealed owner; no RNG, image upload or journal changes");
        vfs.Numeric.Clear();order.Clear();adv.PrepareScenario(1005);load=observed!;
        Check(load.Added.SequenceEqual(new[]{1005,1006,1007,1008}),"literal table breadth-first order including newly discovered child writes");
        Check(vfs.Numeric.SequenceEqual(new[]{1005,1005,1006,1006,1007,1007,1008,1008}),"unchanged IsScript/read VFS order; duplicates do not resolve again");
        Check(!closure.ContainsKey(7777)&&load.CallTableQueries==2,"exclusive table endpoint and both indexed call-site forms");
        Check(load.LiteralWriteScriptsIndexed==5&&load.LiteralWriteInstructionsIndexed==15&&load.LiteralWritesIndexed==4,"per-load index visits only each current immutable script once");
        Check(order.SequenceEqual(new[]{"before","direct","loaded"})&&callbacks==6,"table closure callback ordering unchanged");
        vfs.Numeric.Clear();order.Clear();adv.PrepareScenario(1005);
        Check(vfs.Numeric.Count==0&&observed!.CallTableQueries==0&&observed.LiteralWriteScriptsIndexed==0&&callbacks==7,"repeat cached load creates no persistent literal index or VFS work");
        vm.SetGlobalInteger(registration,1010);vfs.Numeric.Clear();blocked=false;
        try{adv.PrepareScenario(1009);}catch(NotSupportedException){blocked=true;}
        Check(blocked&&vfs.Numeric.SequenceEqual(new[]{1009,1009})&&callbacks==7&&closure.ContainsKey(1009)&&!closure.ContainsKey(1010),"literal-table registered child still refused before VFS and observer, partial mutation retained");
        vm.SetGlobalInteger(registration,0);
        Check(vm.RandomState==rng&&raster.SourcePreparationCount==0&&recorded.Journal.Count==0&&samples==1,"table preparation leaves RNG, source upload and clock journal unchanged");
        Check(scriptIdentities.Count==8,"provenance covers admitted scripts including retained partial closure, never guarded children or recipe-only parses");
        foreach(var pair in closure)
        {
            var sourceIdentity=scriptIdentities.Require(pair.Value.Script);var entry=vfs.Entries[pair.Key];
            var expected=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(entry.ReadAllBytes())).ToLowerInvariant();
            Check(sourceIdentity.Resource==pair.Key&&sourceIdentity.Identity.Sha256==expected&&sourceIdentity.Identity.LogicalId==entry.LogicalId,"dynamic scenario identity is pinned to exact guarded parse bytes");
        }
        File.WriteAllText(Path.Combine(output,"canonical-scenario-stages606.json"),JsonSerializer.Serialize(new{status="PASS",checks,callbacks,
            scope="Owned synthetic no-text/no-image scenario with real font/layout/source/raster owners. Admission, closure, guard-before-VFS, callback/error/reseal and numeric timer scope. No production script, stage-cost attribution, Unity integration, gameplay timing/native acceptance."}));
        Console.WriteLine($"PASS {checks} focused scenario-stage checks");
    }
}
