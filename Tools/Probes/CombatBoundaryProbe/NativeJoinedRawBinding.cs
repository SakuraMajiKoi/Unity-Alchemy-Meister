using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Legacy;
using Kamidori.Vfs;
using Kamidori.Scripting;

internal sealed class NativeJoinedRawBinding
{
    private sealed class OpeningMovieRetirement:IDisposable
    {
        private readonly Sys4PreparedBattleMovieRuntime? runtime;
        internal OpeningMovieRetirement(Sys4PreparedBattleMovieRuntime? runtime)=>this.runtime=runtime;
        public void Dispose(){if(runtime==null)return;var task=runtime.RetireAsync();if(!task.Wait(15000))throw new TimeoutException("Owned opening movie retirement deadline");task.GetAwaiter().GetResult();}
    }
    private sealed class Input : ISys4NativeFlaggedInputHost
    {
        public uint ReadHeldActionMask()=>0;public uint ReadFlaggedActionMask()=>0;
        public uint ReadConsumingActionMask()=>0;public void ConsumeEdges(){}
    }
    private sealed class Bgm : ISys4NativeBgmFadeBackend
    {
        internal int Calls;
        public int ReadStoredBaseVolume(){Calls++;return 10000;}
        public void SetBaseAndPhysicalVolume(int volume){Calls++;}public void StoreBaseVolume(int volume){Calls++;}
        public void ApplyPhysicalVolume(int volume){Calls++;}public void Start(int soundId,int loopMode){Calls++;}
        public bool IsPlaying(){Calls++;return false;}public void Stop(){Calls++;}
    }
    private sealed class RangeHost : ISys4NativeRangeRenderHost,ISys4NativeConfiguredViewOwner,ISys4NativeRawRecordOwner
    {
        internal readonly Sys4PreparedConfiguredViewHost View;internal readonly Sys4NativeGraphicsWaitState Manager;
        public Sys4NativeConfiguredViewState ConfiguredViewState {get;}
        public Sys4NativeRecordRegistry? NativeRecordRegistry {get;}
        internal int Begins,Visits;
        internal RangeHost(Sys4PreparedConfiguredViewHost view,Sys4NativeGraphicsWaitState manager,Sys4NativeConfiguredViewState state,Sys4NativeRecordRegistry? records=null)
        {View=view;Manager=manager;ConfiguredViewState=state;NativeRecordRegistry=records;}
        public int SelectedTargetB548=>0;public int OuterCompositeB61C=>1;public int DeviceMode48C=>0;public int OverlayB634=>0;
        public int PhysicalBeginScene(){Begins++;return 0;}public int PhysicalEndScene()=>0;
        public void SelectTarget(int id)=>throw new InvalidOperationException("Unexpected synthetic target selection");
        public void SaveAndResetOuterMatrix(){}public void RestoreOuterMatrix(){}
        public void UpdateConfiguredView(){Visits++;View.Update(Manager.ClockB56C);}
        public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState manager){}
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState manager)=>throw new InvalidOperationException("Unexpected synthetic record draw");
        public void DrawOverlay()=>throw new InvalidOperationException("Unexpected overlay");
        public void PublishTarget38()=>throw new InvalidOperationException("Unexpected target publication");
        public void PresentBackbuffer()=>throw new InvalidOperationException("Unexpected window presentation");
        public void ClearQueuedWork(){}
    }

 private readonly List<(int Anchor,uint Op,int Offset,int[] Args)> commands=new();
 private readonly Sys4Vm vm;private readonly Sys4NativeRecordRegistry records;private readonly Sys4Script script;
 private readonly bool includeDigits,includeView;private readonly Sys4NativeConfiguredViewState? joinedView;
 private readonly bool includeControl;
 private int ExpectedCount=>(includeView?18584:includeDigits?18503:17482)+(includeControl?53:0);
 internal int ControlCommands=>commands.Count(c=>c.Op==0x242);
 internal int ViewCommands=>commands.Count(c=>View(c.Op));internal string? ViewSha256 {get;private set;}
 private static bool View(uint op)=>op is 0x229 or 0x22a or 0x22c or 0x22d or 0x22f;
 private int at;internal int CommandCount=>at;internal int Checks {get;private set;}
 private static bool Raw(uint op)=>op is 0x1f6 or 0x1f7 or 0x214 or 0x215 or 0x21d or 0x1fb or 0x1fd or 0x1fe or 0x1ff or 0x217 or 0x219 or 0x21e or 0x21f or 0x202 or 0x203 or 0x220 or 0x230 or 0x231 or 0x232 or 0x233 or 0x234 or 0x235 or 0x239 or 0x23b or 0x2da;
 internal NativeJoinedRawBinding(string root,IReadOnlyVfs vfs,JsonElement[] events,Sys4Vm vm,Sys4NativeRecordRegistry records,bool includeDigits=false,Sys4NativeConfiguredViewState? joinedView=null,bool includeControl=false)
 {
  this.joinedView=joinedView;includeView=joinedView!=null;if(includeView)vm.AttachColdNativeViewForOwnedProbe(joinedView!);
  this.includeDigits=includeDigits;this.includeControl=includeControl;
  this.vm=vm;this.records=records;records.PrepareRotationCommands();
  script=new Sys4Script(Sys4Header.Parse(vfs.ReadAllBytes("GAMESTART.BIN")),Array.Empty<Sys4Instruction>(),60);
  var boundaries=events.Where(e=>e.GetProperty("boundary").GetString()=="before").ToArray();var selected=boundaries.Select(e=>e.GetProperty("opcode").GetUInt32()).ToHashSet();var anchor=0;
  TitleAssetResolver.WorkspaceRoot=root;var session=new GameSession(vfs){InteractiveMessageWaits=true,TrackNativeInputBanks=true};
  session.PreparedPrologueVmObserver=observed=>observed.BeforeInstruction+=item=>{
   var i=item.Instruction;
   if(selected.Contains(i.Opcode)){
    Check(anchor<boundaries.Length,"bounded captured chronology");var expected=boundaries[anchor];
    Check(expected.GetProperty("opcode").GetUInt32()==i.Opcode&&expected.GetProperty("offset").GetInt32()==i.ByteOffset&&expected.GetProperty("ExecutedInstructionCount").GetInt64()==item.ExecutedInstructionCount,"all existing boundaries align in fresh capture");anchor++;
   }
   if(!(Raw(i.Opcode)||includeView&&View(i.Opcode)||includeControl&&i.Opcode==0x242)||!includeDigits&&i.Opcode is 0x23b or 0x2da)return;
   var args=i.Arguments.Select(a=>MovieEntryReview.Integer(observed,a).Value??throw new InvalidOperationException("Unresolved cold raw operand")).ToArray();commands.Add((anchor,i.Opcode,i.ByteOffset,args));
  };
  WorkspaceSaveService.LoadQuick(session,vfs);Check(anchor==boundaries.Length&&commands.Count==ExpectedCount&&session.RecordedInputs.Count==142371&&session.Prologue!.Vm.RandomState==2888055511,$"fresh raw capture exact saved boundary anchors={anchor}/{boundaries.Length} commands={commands.Count}/{ExpectedCount} inputs={session.RecordedInputs.Count}/142371 rng={session.Prologue!.Vm.RandomState}/2888055511");
  var packet=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeRecordPrefix299Fixture/commands.bin"));Check(Convert.ToHexString(SHA256.HashData(packet))=="D2AEBDECDD48EA3C1D672C8D198249D91F9642F53AB758E5B396C4EF3D6662E4","pinned independent raw fixture");
  using var reader=new BinaryReader(new MemoryStream(packet));Check(System.Text.Encoding.ASCII.GetString(reader.ReadBytes(8))=="NRPF299\0"&&reader.ReadInt32()==10563,"exact fixture envelope");
  foreach(var c in commands.Where(c=>c.Op is not (0x1f6 or 0x1f7 or 0x203 or 0x21d or 0x202 or 0x215 or 0x239 or 0x23b or 0x2da or 0x229 or 0x22a or 0x22c or 0x22d or 0x22f or 0x242))){Check(reader.ReadUInt32()==c.Op&&reader.ReadInt32()==c.Offset&&reader.ReadInt32()==c.Args.Length,"fresh raw opcode/offset/arity versus299");foreach(var a in c.Args)Check(reader.ReadInt32()==a,"fresh resolved numeric argument versus299");}
  Check(reader.BaseStream.Position==reader.BaseStream.Length,"exact raw fixture consumed");
  if(includeControl){
   var supplementBytes=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativePresentationGaps330/repeat-0/native-presentation-gaps330.json"));
   Check(Convert.ToHexString(SHA256.HashData(supplementBytes))=="E250B603CC6A665651AC6E31D90A6776535C0BE837DDF1BDF2AEA1A9A79C0799","pinned independent330 numeric inventory");
   using var supplement=JsonDocument.Parse(supplementBytes);
   var expected=supplement.RootElement.GetProperty("events").EnumerateArray().Where(e=>e.GetProperty("opcode").GetUInt32()==0x242).ToArray();
   var controls=commands.Where(c=>c.Op==0x242).ToArray();Check(expected.Length==53&&controls.Length==53,"independent330 control census");
   for(var n=0;n<controls.Length;n++){var c=controls[n];var e=expected[n];Check(c.Anchor==e.GetProperty("anchor").GetInt32()&&c.Offset==e.GetProperty("offset").GetInt32(),"independent330 control chronology");var args=e.GetProperty("arguments").EnumerateArray().Select(a=>a.GetProperty("integer").GetInt32()).ToArray();Check(c.Args.SequenceEqual(args),"independent330 resolved control operands");}
  }
 }
 internal void AdvanceBefore(int anchor)
 {
  while(at<commands.Count&&commands[at].Anchor<=anchor){var c=commands[at++];var args=c.Args.Select(a=>new Sys4Argument(0,unchecked((uint)a))).ToArray();if(c.Op==0x215)args[0]=new Sys4Argument(3,uint.MaxValue);var instruction=new Sys4Instruction(c.Offset,c.Op,"cold-native-numeric",args);Check(vm.ReplayColdRawForOwnedProbe(records,script,instruction,out var error),"canonical raw setter: "+error);}
 }
 internal string Finish()
 {
  AdvanceBefore(int.MaxValue);Check(at==ExpectedCount,"all raw setters consumed");if(includeControl)Check(ControlCommands==53,"all reached native control words consumed");
  using var stream=new MemoryStream();using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true)){writer.Write(records.Count);for(int n=0;n<records.Count;n++){var id=records.IdAt(n);var record=records.RequireExisting(id);writer.Write(id);for(int w=0;w<185;w++)writer.Write(record.Word(w*4));Check(record.Word(0x34)==0,"finite channels remain explicitly unaged");}}
  var digest=Convert.ToHexString(SHA256.HashData(stream.ToArray()));Check(records.Count==(includeDigits?295:279),"complete cold registry after witnessed erase/reset/digit commands");
  if(includeView){Check(ViewCommands==81&&joinedView!.RecordWord(0x34)==0,"all view commands remain explicitly unaged");ViewSha256=ViewDigest(joinedView!);}
  ValidateSeparateDispatch(digest);return digest;
 }

 private void ValidateSeparateDispatch(string expected)
 {
  var separate=new Sys4Vm();separate.EnableNativeInputBankShadow();separate.StartRootScript(script,"COLD_JOINED_COMPARISON.BIN");
  var manager=new Sys4NativeGraphicsWaitState(separate.TransitionState);var registry=new Sys4NativeRecordRegistry(manager);registry.PrepareRotationCommands();
  var state=new Sys4NativeConfiguredViewState(manager);var identity=new uint[16];for(var n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0;
  var pivot=new Sys4PreparedWindowPivotHost(state,manager,()=>1,()=>throw new InvalidOperationException("Cold target query"),()=>throw new InvalidOperationException("Cold window query"));
  var view=Sys4PreparedConfiguredViewHost.CreateWindowAdjusted(state,manager,identity,pivot);var host=new RangeHost(view,manager,state,registry);
  var range=new Sys4NativeRangeRenderPass(separate.RenderState,registry,new Sys4NativeDeviceSceneState(0,0,0),manager,host);var queue=new Sys4NativeSurfaceTransitionQueue(manager);var wait=new Sys4PreparedGraphicsWaitHost(separate,manager,range,()=>0);
  var (_,journal)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new InvalidOperationException("Cold sleep"));
  separate.AttachRecordedNativePresentation(journal.Bind(()=>0),(ISys4NativeFlaggedInputHost)journal.BindInput(()=>0,new Input()),journal.BindBgm(()=>0,new Bgm()),()=>true,wait,queue,_=>{},range);
  var rng=separate.RandomState;
  foreach(var c in commands){var args=c.Args.Select(a=>new Sys4Argument(0,unchecked((uint)a))).ToArray();if(c.Op==0x215)args[0]=new Sys4Argument(3,uint.MaxValue);
   var instruction=new Sys4Instruction(60,c.Op,"cold-independent-dispatch",args);separate.StartRootScript(new Sys4Script(script.Header,new[]{instruction},64+8*args.Length),"COLD_JOINED_COMPARISON.BIN");var trace=separate.StepFrame(1);
   Check(trace.FrameExecutedInstructionCount==1&&trace.StopReason!=Sys4VmStopReason.InvalidOperand&&trace.StopReason!=Sys4VmStopReason.UnsupportedOpcode,"separate full VM dispatch");
  }
  using var stream=new MemoryStream();using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true)){writer.Write(registry.Count);for(int n=0;n<registry.Count;n++){var id=registry.IdAt(n);writer.Write(id);for(int w=0;w<185;w++)writer.Write(registry.RequireExisting(id).Word(w*4));}}
  if(includeView)Check(ViewDigest(state)==ViewSha256,"all configured-view words and range equal separate full VM dispatch");
  Check(Convert.ToHexString(SHA256.HashData(stream.ToArray()))==expected&&host.Begins==0&&host.Visits==0&&separate.RandomState==rng,"complete cold words equal separate full VM dispatch with no aging/RNG/draw");
 }
 internal static void TestAdvStartup(string root,string output,bool resetBlocks=false,bool prepareStartupImages=false,bool prepareStartupFont=false,bool prepareDeviceBindings=false,bool prepareBackground=false,bool prepareScriptSlots=false,bool prepareSharedCanvas=false,bool followInit2=false,bool prepareCatalog=false,bool prepareInitialRootRun=false,bool prepareOpening=false,bool renderOpening=false,bool resumeOpening=false,bool playOpening=false,bool followOp=false,bool followTitle=false,Func<LegacyGameVfs,byte[],NativeStartupSound>? bootSound=null,bool prepareTitleImages=false)
 {
  Directory.CreateDirectory(output);var checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("Native ADV startup: "+why);}
  var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));var script=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));
  Sys4Script? opScript=null;var opScriptResource=0;
  Sys4Script? initScript=null,titleScript=null;byte[]? titleBytes=null;var initResource=0;var titleResource=0;
  if(followTitle){
   Check(followOp,"TITLE prefix requires authored LOGO/OP continuation");
   int CalledResource(int offset){var call=script.Instructions.Single(i=>i.ByteOffset==offset);Check(call.Opcode==3&&call.ArgumentCount==1&&call.Argument(0).Type==0,"actual root initializer/title resource operands");return unchecked((int)call.Argument(0).RawValue);}
   initResource=CalledResource(2620);titleResource=CalledResource(2632);var initBytes=vfs.ResolveNumeric(initResource).ReadAllBytes();titleBytes=vfs.ResolveNumeric(titleResource).ReadAllBytes();
   Check(initBytes.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/INIT.BIN")))&&titleBytes.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch/TITLE.bin"))),"effective INIT/TITLE equals pinned relevant Readable versions");
   initScript=Sys4ScriptParser.Parse(initBytes);titleScript=Sys4ScriptParser.Parse(titleBytes);
   File.WriteAllText(Path.Combine(output,"native-title362-identities.json"),JsonSerializer.Serialize(new{initResource,titleResource,initSha256=Convert.ToHexString(SHA256.HashData(initBytes)),titleSha256=Convert.ToHexString(SHA256.HashData(titleBytes))}));
  }
  if(followOp){
   Check(playOpening,"OP continuation requires actual LOGO modal ownership");
   var call=script.Instructions.Single(i=>i.ByteOffset==2608);Check(call.Opcode==3&&call.ArgumentCount==1&&call.Argument(0).Type==0,"actual SYSTEM4 OP call has literal resource");
   opScriptResource=unchecked((int)call.Argument(0).RawValue);var bytes=vfs.ResolveNumeric(opScriptResource).ReadAllBytes();
   File.WriteAllText(Path.Combine(output,"native-opening361-op-identity.json"),JsonSerializer.Serialize(new{resource=opScriptResource,sha256=Convert.ToHexString(SHA256.HashData(bytes)),readableSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/OP.BIN"))))}));
   Check(bytes.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/OP.BIN"))),"actual root OP resource equals Readable numeric bytes");opScript=Sys4ScriptParser.Parse(bytes);
  }
  var definitions=script.Instructions.Where(i=>i.Opcode==0x70).ToArray();Check(definitions.Length==9,"all native SYSTEM4 layout definitions");
  var settings=vfs.ReadAllBytes("SYS4INI.BIN");var mode=Sys4IndexReader.ReadStartupInteger(settings,"DrawMode");Check(mode==1,"actual compiled DrawMode1 startup profile");
  // Native 00415A20 binds Sound before the root script starts.
  using var startupSound=bootSound?.Invoke(vfs,settings);if(startupSound!=null)Check(followTitle&&startupSound.BootResult==1&&startupSound.Config.NoSetMusic==3&&startupSound.Config.Music==Sys4NativeStartupSoundConfig.PcmMusicSelector&&startupSound.Protocol.Control408Present,"canonical first-run Sound boot selects authored PCM music backend");
  var vm=new Sys4Vm();vm.EnableNativeInputBankShadow();vm.StartRootScript(script,"SYSTEM4.BIN");
  if(prepareInitialRootRun){Check(prepareCatalog,"initial root query requires native boot catalog prefix");vm.InitializeNativeInitialRootRun();}
  var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var registry=new Sys4NativeRecordRegistry(manager);var sources=registry.Surfaces;sources.InitializeFreshNativeOwnership();
  if(resetBlocks)sources.InitializeFreshNativeDescriptors();
  var state=new Sys4NativeConfiguredViewState(manager);var identity=new uint[16];for(var n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0;
  var view=new Sys4PreparedConfiguredViewHost(state,manager,identity,()=>new Sys4NativeAdjustedPivot(0,0,0));var rangeHost=new RangeHost(view,manager,state,registry);
  var range=new Sys4NativeRangeRenderPass(vm.RenderState,registry,new Sys4NativeDeviceSceneState(0,0,0),manager,rangeHost);var queue=new Sys4NativeSurfaceTransitionQueue(manager);var wait=new Sys4PreparedGraphicsWaitHost(vm,manager,range,()=>0);
  // Explicit simulated native startup clock, never compatibility timestamps.
  if(resumeOpening)vm.TimerState.AdvanceHostTime(1000);
  var ownedClock=1000u;var presentReadTicks=0L;var presentTicks=0L;var lastModalSleepTicks=0L;var titleShortSleeps=false;var titleShortSleepCount=0;var titleSleepTicks=0L;var (startupJournal,journal)=WorkspaceHostClockJournal.Record(0,vm.TimerState.VirtualTimeMilliseconds,()=>ownedClock,duration=>{if(titleShortSleeps&&duration is >0 and <10){titleShortSleepCount++;var sleptAt=Stopwatch.GetTimestamp();Thread.Sleep((int)duration);titleSleepTicks+=Stopwatch.GetTimestamp()-sleptAt;return;}if(!playOpening||duration!=0)throw new InvalidOperationException("Unexpected startup fixture sleep");var sleepBegan=Stopwatch.GetTimestamp();Thread.Sleep(0);lastModalSleepTicks=Stopwatch.GetTimestamp()-sleepBegan;});
  Sys4NativeDeviceInput? deviceBindings=prepareDeviceBindings?new Sys4NativeDeviceInput(false,false):null;
  if(!resumeOpening)vm.AttachRecordedNativePresentation(journal.Bind(()=>0),(ISys4NativeFlaggedInputHost)journal.BindInput(()=>0,deviceBindings is null?new Input():deviceBindings),journal.BindBgm(()=>0,new Bgm()),()=>true,wait,queue,_=>{},range);
  Sys4NativeDeviceParameters? openingParameters=null;
  if(renderOpening){
   using var query=new Sys4PreparedTargetRaster();var adapter=query.CaptureAdapterDisplayForSetup(out var adapterFormat);
   var window=Sys4NativeWindowInitialization.Initialize(1024,576,new Sys4NativeWindowPreferences(1,1,1,0,0,0),Sys4NativeWindowPrecision.Single24,()=>adapter,_=>throw new InvalidOperationException("Owned virtual-window profile bypasses display selection"));
   openingParameters=new Sys4NativeDeviceParameters(window,adapter,adapterFormat,0);
  }
  using var raster=openingParameters.HasValue?new Sys4PreparedTargetRaster(openingParameters.Value,1,0):new Sys4PreparedTargetRaster();
  Sys4PreparedTargetRaster.TargetToken initialTarget;
  var projection=(uint[])identity.Clone();
  if(renderOpening){initialTarget=raster.PrepareDeviceBackbufferForSetup(1);raster.SelectNativeTarget(1,initialTarget);raster.CaptureSelectedProjectionForSetup(1,initialTarget,projection);}
  else{raster.PrepareTarget(1,32,32);initialTarget=raster.PreparedTarget(1);}
  var sprite=new Sys4PreparedSpriteRasterHost(raster,1,initialTarget,projection,16,10,identity,renderOpening);
  if(renderOpening)sprite.PrepareSelectedDestinationForSetup(1,initialTarget);
  var facts=new Sys4NativeSpriteDrawFacts(1,0,0,0,false,false,new Sys4NativeWindowGeometry(1,0,0,0,1,1),identity,identity,identity,identity);
  Sys4PreparedNativeRenderTargets? openingTargets=null;Sys4PreparedType0QueueHost? openingQueueHost=null;
  var host=new Sys4PreparedRecordRasterHost(registry,manager,view,sprite,_=>renderOpening?new Sys4NativeSpriteDrawFacts(1,openingTargets!.SelectedSourceId??throw new InvalidOperationException("Opening target ownership lost"),0,0,false,false,new Sys4NativeWindowGeometry(1,0,0,0,1,1),identity,identity,identity,identity):facts);
  var writer=new Sys4PreparedNativeSurfaceWriter(sources,host,raster);sources.PrepareWriter(writer);
  if(renderOpening){openingTargets=new Sys4PreparedNativeRenderTargets(sources,host,raster);openingTargets.BindBackbufferForSetup(1,initialTarget);}
  var creator=new Sys4PreparedNativeSurfaceCreation(sources,host,raster,writer,openingTargets);sources.PrepareCreator(creator);
  Sys4NativeRangeRenderPass? openingRange=null;Sys4NativeTargetTransition? openingTransition=null;var transitionReports=new List<string>();
  var captureOpeningFrames=true;
  var openingPresentedPixels=renderOpening?new byte[initialTarget.Width*initialTarget.Height*4]:Array.Empty<byte>();
  Sys4NativeDeviceProfile? openingProfile=null;var gameStartTargetKeys=new List<ulong>();var scenarioTargetKeys=new List<ulong>();
  if(renderOpening){
   Check(prepareOpening&&initialTarget.Width==1024&&initialTarget.Height==576,"opening manager explicit owned1024x576 device profile");
   var profile=raster.CaptureNativeDeviceProfileForSetup(raster.CaptureDeviceDisplayFormatForSetup());
   openingProfile=profile;
   Check(profile.OpaqueCapability464&&initialTarget.BackbufferFormat==22,"independent opening pixel oracle requires same native X8 target format");
   raster.PrepareCreatedRenderTargetSource32(70002,1024,576,2,profile.OpaqueCapability464);
   var plan=new Sys4NativeTargetBootstrap(profile,0,1024,576,initialTarget.Width,initialTarget.Height,0);
   var bootstrap=new Sys4PreparedNativeScratchBootstrap(sources,host,raster,openingTargets!,creator,plan,profile.OpaqueCapability464,70036,70037,70038);bootstrap.Initialize();
   foreach(var targetKey in new ulong[]{70036,70037}){var token=raster.PreparedTarget(targetKey);raster.SelectNativeTarget(targetKey,token);sprite.PrepareSelectedDestinationForSetup(targetKey,token);}
   openingTargets!.SelectCurrent(-1);
   var outer=new uint[48];for(var n=0;n<48;n++)outer[n]=n%16%5==0?0x3f800000u:0;
   var initialization=new Sys4NativeQueueInitialization(0,false);var matrix=new Sys4NativeOuterMatrixState(outer,new uint[48],0,0,0);
   var targetMap=new Dictionary<int,ulong>{{-1,1},{36,70036},{37,70037}};
   var targetHost=new Sys4PreparedType0QueueHost(raster,queue,initialization,matrix,targetMap,new Dictionary<int,ulong>(),-1,0,0,0,(id,configured)=>host.DrawForQueue(id,configured),state,manager,registry,openingTargets);openingQueueHost=targetHost;
   var device=new Sys4NativeDeviceSceneState(0,0,0);
   var worker=new Sys4NativeType0QueueWorker(vm.RenderState,registry,queue,device,manager,targetHost);
   var preparedRangeHost=new Sys4PreparedRangeRenderHost(targetHost,worker,queue,initialization,manager,1,0,0,registry,host,()=>throw new InvalidOperationException("Unprepared opening overlay"),()=>throw new InvalidOperationException("Unprepared window38 publication"),()=>{var t0=Stopwatch.GetTimestamp();if(captureOpeningFrames)raster.Read(1,openingPresentedPixels);var t1=Stopwatch.GetTimestamp();if(raster.PresentDeviceBackbuffer()<0)throw new InvalidOperationException("Owned opening Present failed");presentReadTicks+=t1-t0;presentTicks+=Stopwatch.GetTimestamp()-t1;},view);
   openingRange=new Sys4NativeRangeRenderPass(vm.RenderState,registry,device,manager,preparedRangeHost);
   openingTransition=new Sys4NativeTargetTransition(new Sys4PreparedTargetTransitionHost(openingRange,preparedRangeHost,device,host,1,transitionReports.Add),1024,576);
  }
  if(resumeOpening){
   Check(renderOpening&&openingRange!=null,"authored wait resume requires actual canonical physical range owner");
   wait=new Sys4PreparedGraphicsWaitHost(vm,manager,openingRange!,()=>0);
   vm.AttachRecordedNativePresentation(journal.Bind(()=>0),(ISys4NativeFlaggedInputHost)journal.BindInput(()=>0,deviceBindings!),journal.BindBgm(()=>0,startupSound?.Music??new Bgm()),()=>true,wait,queue,surface=>Sys4NativeQueueTargetPreparation.Prepare(sources,surface),openingRange!);
   vm.AttachNativeTargetTransition(openingTransition!);
   if(startupSound!=null){vm.AudioState.AttachNativeSe(startupSound.Se);vm.AudioState.AttachNativeSoundPlaying(journal.BindSoundPlaying(()=>0,startupSound.Protocol));}
  }
  var key=80000ul;foreach(var i in definitions){var a=i.Arguments.Select(x=>unchecked((int)x.RawValue)).ToArray();Check(i.Arguments.All(x=>x.Type==0),"literal effective layout operands");creator.PrepareOccurrence32(a[0]+20,a[1],a[2],0,key++,true);}
  if(prepareSharedCanvas){
   Check(prepareScriptSlots,"shared canvas requires preceding canonical preload owners");
   var canvas=script.Instructions.Single(i=>i.ByteOffset==2140);
   Check(canvas.Opcode==0x1f8&&canvas.Arguments.All(a=>a.Type==0)&&canvas.Arguments.Select(a=>a.RawValue).SequenceEqual(new uint[]{3,1024,576,0}),"effective authored ordinary canvas recipe");
   creator.PrepareOccurrence32(3,1024,576,0,key++,false);
  }
  var imageFacts=new List<object>();Sys4PreparedCachedImageLoader? startupLoader=null;var scenarioImageFacts=new List<object>();object? scenarioImageSummary=null;object? scenarioTextSummary=null;double scenarioImageMs=0,scenarioTextMs=0;
  if(prepareStartupImages){
   Check(resetBlocks,"startup images require explicit reached descriptor profile");
   var keyInstruction=script.Instructions.Single(i=>i.ByteOffset==616);
   Check(keyInstruction.Opcode==0x51&&keyInstruction.ArgumentCount==3&&keyInstruction.Argument(0).Type==9&&keyInstruction.Argument(0).RawValue==0&&keyInstruction.Argument(1).Type==0&&keyInstruction.Argument(1).RawValue==0&&keyInstruction.Argument(2).Type==0&&keyInstruction.Argument(2).RawValue==1,"effective startup authors local0=-1 before image loads");
   var keyVm=new Sys4Vm();keyVm.StartRootScript(new Sys4Script(script.Header,new[]{keyInstruction},644),"NUMERIC_KEY_RECIPE.BIN");
   var keyTrace=keyVm.StepFrame(1);var keyKnown=keyVm.TryGetLocalInteger(0,out var rawKey);
   Check(keyTrace.FrameExecutedInstructionCount==1&&keyKnown&&rawKey==-1,"canonical subtraction resolves authored image key");
   var packedKey=rawKey<0?0u:0xff000000u|(unchecked((uint)rawKey)&0xffffffu);
   startupLoader=new Sys4PreparedCachedImageLoader(sources,host);sources.PrepareLoader(startupLoader);
   var preparation=new Sys4PreparedNativeImagePreparation(vfs,raster,host,startupLoader,32,128);
   foreach(var item in script.Instructions.Where(i=>i.Opcode==0x1f9)){
    Check(item.ArgumentCount==3&&item.Argument(0).Type==0&&item.Argument(1).Type==0&&item.Argument(2).Type==9&&item.Argument(2).RawValue==0,"authored startup literal ordinary image recipe and zero key");
    var resource=unchecked((int)item.Argument(0).RawValue);var image=preparation.Prepare(resource,packedKey,false,key++);
    imageFacts.Add(new{resource,slot=item.Argument(1).RawValue,packedKey,image.Width,image.Height,image.SourceSha256,pixelSha256=Convert.ToHexString(SHA256.HashData(image.Pixels))});
   }
   if(prepareOpening){
    Check(prepareInitialRootRun,"opening prefix requires native initial root owner");
    var logoBytes=vfs.ResolveNumeric(17731).ReadAllBytes();
    Check(Convert.ToHexString(SHA256.HashData(logoBytes))=="6EF61C5A5E925350642EE8459432964BA2FB703D088A62FCA2817C0FBE637528"&&logoBytes.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/LOGO.BIN"))),"effective LOGO matches immutable Readable BIN identity");
    var logo=Sys4ScriptParser.Parse(logoBytes);var subtraction=logo.Instructions[0];
    if(resumeOpening){
     var movieCanvas=logo.Instructions.Single(i=>i.ByteOffset==688);
     Check(movieCanvas.Opcode==0x1f8&&movieCanvas.Arguments.All(a=>a.Type==0)&&movieCanvas.Arguments.Select(a=>a.RawValue).SequenceEqual(new uint[]{42,1024,576,0}),"authored post-wait movie canvas is distinct fresh ordinary lifetime");
     creator.PrepareOccurrence32(42,1024,576,0,key++,false);
     if(followOp){var opCanvas=opScript!.Instructions.Single(i=>i.ByteOffset==64);Check(opCanvas.Opcode==0x1f8&&opCanvas.Arguments.Select(a=>a.RawValue).SequenceEqual(new uint[]{42,1024,576,0})&&opCanvas.Arguments.All(a=>a.Type==0),"OP authored next source42 allocation recipe");creator.PrepareOccurrence32(42,1024,576,0,key++,false);}
    }
    Check(subtraction.Opcode==0x51&&subtraction.Arguments.Select(a=>a.RawValue).SequenceEqual(new uint[]{0,0,1})&&subtraction.Arguments.Select(a=>a.Type).SequenceEqual(new uint[]{9,0,0}),"LOGO authors identical negative key recipe before its image load");
    var imageInstruction=logo.Instructions.Single(i=>i.Opcode==0x1f9);
    Check(imageInstruction.ArgumentCount==3&&imageInstruction.Argument(0).Type==0&&imageInstruction.Argument(1).Type==0&&imageInstruction.Argument(2).Type==9&&imageInstruction.Argument(2).RawValue==0,"actual LOGO ordinary image recipe");
    var imageResource=unchecked((int)imageInstruction.Argument(0).RawValue);var image=preparation.Prepare(imageResource,packedKey,false,key++);
    imageFacts.Add(new{resource=imageResource,slot=imageInstruction.Argument(1).RawValue,packedKey,image.Width,image.Height,image.SourceSha256,pixelSha256=Convert.ToHexString(SHA256.HashData(image.Pixels))});
    if(prepareTitleImages){
     Check(followTitle&&bootSound!=null,"TITLE images require native startup Sound continuation");
     // TITLE label_819 authors local42=0-1 before each ordinary image load: same packed key as startup.
     foreach(var item in titleScript!.Instructions.Where(i=>i.Opcode==0x1f9)){
      var keyRecipe=titleScript.Instructions.Last(i=>i.ByteOffset<item.ByteOffset);
      Check(keyRecipe.Opcode==0x51&&keyRecipe.Arguments.Select(a=>a.Type).SequenceEqual(new uint[]{9,0,0})&&keyRecipe.Arguments.Select(a=>a.RawValue).SequenceEqual(new uint[]{0x42,0,1}),"TITLE authors local42=-1 immediately before image load");
      Check(item.ArgumentCount==3&&item.Argument(0).Type==0&&item.Argument(1).Type==0&&item.Argument(2).Type==9&&item.Argument(2).RawValue==0x42,"authored TITLE literal ordinary image recipe with local42 key");
      var titleImage=unchecked((int)item.Argument(0).RawValue);var titlePrepared=preparation.Prepare(titleImage,packedKey,false,key++);
      imageFacts.Add(new{resource=titleImage,slot=item.Argument(1).RawValue,packedKey,titlePrepared.Width,titlePrepared.Height,titlePrepared.SourceSha256,pixelSha256=Convert.ToHexString(SHA256.HashData(titlePrepared.Pixels))});
     }
     // TITLE item0 -> GAMESTART.BIN(17738) prologue:authored kind2 targets1/2 (1024x576) under captured device464 and image17651 slot43 with local408=-1 key.
     var gameStart=Sys4ScriptParser.Parse(vfs.ResolveNumeric(17738).ReadAllBytes());
     foreach(var offset in new[]{0x96C,0xA30}){var c=gameStart.Instructions.Single(i=>i.ByteOffset==offset);Check(c.Opcode==0x1f8&&c.Arguments.All(a=>a.Type==0)&&c.Arguments.Skip(1).Select(a=>a.RawValue).SequenceEqual(new uint[]{1024,576,2}),"GAMESTART authored kind2 target recipe");var targetKey=key++;gameStartTargetKeys.Add(targetKey);creator.PrepareOccurrence32((int)c.Argument(0).RawValue,1024,576,2,targetKey,openingProfile!.Value.OpaqueCapability464);var targetToken=raster.PreparedTarget(targetKey);raster.SelectNativeTarget(targetKey,targetToken);sprite.PrepareSelectedDestinationForSetup(targetKey,targetToken);}openingTargets!.SelectCurrent(-1);
     var gsImage=gameStart.Instructions.Single(i=>i.ByteOffset==0x4C10);var gsKey=gameStart.Instructions.Last(i=>i.ByteOffset<gsImage.ByteOffset);
     Check(gsImage.Opcode==0x1f9&&gsImage.Argument(0).RawValue==17651&&gsImage.Argument(1).RawValue==43&&gsImage.Argument(2).Type==9&&gsImage.Argument(2).RawValue==0x408&&gsKey.Opcode==0x51&&gsKey.Arguments.Select(a=>a.RawValue).SequenceEqual(new uint[]{0x408,0,1}),"GAMESTART authors local408=-1 before image17651");
     var gsPrepared=preparation.Prepare(17651,packedKey,false,key++);imageFacts.Add(new{resource=17651,slot=43u,packedKey,gsPrepared.Width,gsPrepared.Height,gsPrepared.SourceSha256,pixelSha256=Convert.ToHexString(SHA256.HashData(gsPrepared.Pixels))});
     // GAMESTART Start path (word0x19BC,byte0x672C):authored kind2 target1 re-creation before native0x24(1,80)@0x67AC,whose 0043A780 case3 creates scratch
     // source0x20 at min(region,target1)=1024x576 kind0 (00481FB0->0047D980).
     var gsStartCreate=gameStart.Instructions.Where(i=>i.ByteOffset>=0x672C&&i.ByteOffset<0x67AC&&i.Opcode==0x1f8).ToArray();var gsFade=gameStart.Instructions.Single(i=>i.ByteOffset==0x67AC);
     Check(gsStartCreate.Length==1&&gsStartCreate[0].Arguments.All(a=>a.Type==0)&&gsStartCreate[0].Arguments.Select(a=>a.RawValue).SequenceEqual(new uint[]{1,1024,576,2})&&gsFade.Opcode==0x24&&gsFade.Arguments.All(a=>a.Type==0)&&gsFade.Arguments.Select(a=>a.RawValue).SequenceEqual(new uint[]{1,80}),"GAMESTART Start path authors target1 re-creation then 0x24(1,80)");
     {var targetKey=key++;gameStartTargetKeys.Add(targetKey);creator.PrepareOccurrence32(1,1024,576,2,targetKey,openingProfile!.Value.OpaqueCapability464);var targetToken=raster.PreparedTarget(targetKey);raster.SelectNativeTarget(targetKey,targetToken);sprite.PrepareSelectedDestinationForSetup(targetKey,targetToken);openingTargets!.SelectCurrent(-1);}
     creator.PrepareOccurrence32(Sys4NativeTargetTransition.FadeTarget,1024,576,0,key++,false);
     // GAMESTART prologue hand-off after UNITECH:authored kind2 target1 re-creation at 0x6AE0 before the 0x20D/0x20E/0x20C capture and exit.
     {var c=gameStart.Instructions.Single(i=>i.ByteOffset==0x6AE0);Check(c.Opcode==0x1f8&&c.Arguments.All(a=>a.Type==0)&&c.Arguments.Select(a=>a.RawValue).SequenceEqual(new uint[]{1,1024,576,2}),"GAMESTART authors target1 re-creation at 0x6AE0");
      var targetKey=key++;gameStartTargetKeys.Add(targetKey);creator.PrepareOccurrence32(1,1024,576,2,targetKey,openingProfile!.Value.OpaqueCapability464);var targetToken=raster.PreparedTarget(targetKey);raster.SelectNativeTarget(targetKey,targetToken);sprite.PrepareSelectedDestinationForSetup(targetKey,targetToken);openingTargets!.SelectCurrent(-1);}
     // SC0000 (resource109):each authored literal 0x1F8 kind2 1024x576 target re-creation (slots1/2) consumes one fresh occurrence;prepare one per site cold
     // (same selection/sprite setup as GAMESTART). The variable-slot 0x85574 kind1 site stays unprepared and fails closed if reached.
     {var scTargets=Sys4ScriptParser.Parse(vfs.ResolveNumeric(109).ReadAllBytes()).Instructions.Where(i=>i.Opcode==0x1f8&&i.Arguments.All(x=>x.Type==0)).ToArray();
      Check(scTargets.Length==18&&scTargets.All(i=>i.Arguments.Skip(1).Select(x=>x.RawValue).SequenceEqual(new uint[]{1024,576,2})&&i.Argument(0).RawValue is 1 or 2),"SC0000 authors 18 literal kind2 1024x576 target1/2 re-creations");
      foreach(var c in scTargets){var targetKey=key++;scenarioTargetKeys.Add(targetKey);creator.PrepareOccurrence32((int)c.Argument(0).RawValue,1024,576,2,targetKey,openingProfile!.Value.OpaqueCapability464);var targetToken=raster.PreparedTarget(targetKey);raster.SelectNativeTarget(targetKey,targetToken);sprite.PrepareSelectedDestinationForSetup(targetKey,targetToken);}
      // Background helper 0x85574:0x1F8(ptr0,1024,576,1) where 0x12C@0x85548 points ptr0 at table12424[FD435*3+2];SYSTEM4 0x1CF8.. and SC0000 0x83B58..
      // author the same eight literal rows,column2 = slots51..58. One fresh kind1 occurrence per authored slot (re-creation beyond that fails closed).
      var sys4Rows=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN")).Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(0).RawValue>=12424&&i.Argument(0).RawValue<12448&&i.Argument(1).Type==0).ToDictionary(i=>(int)i.Argument(0).RawValue-12424,i=>unchecked((int)i.Argument(1).RawValue));
      var helperSite=Sys4ScriptParser.Parse(vfs.ResolveNumeric(109).ReadAllBytes()).Instructions.Single(i=>i.ByteOffset==0x85574);
      Check(sys4Rows.Count==24&&helperSite.Opcode==0x1f8&&helperSite.Argument(0).Type==12&&helperSite.Arguments.Skip(1).Select(x=>x.RawValue).SequenceEqual(new uint[]{1024,576,1}),"SYSTEM4 authors 8 background-slot rows;SC0000 helper0x85574 creates a kind1 1024x576 target at the table slot");
      foreach(var slot in Enumerable.Range(0,8).Select(r=>sys4Rows[r*3+2])){var targetKey=key++;scenarioTargetKeys.Add(targetKey);creator.PrepareOccurrence32(slot,1024,576,1,targetKey,openingProfile!.Value.OpaqueCapability464);var targetToken=raster.PreparedTarget(targetKey);raster.SelectNativeTarget(targetKey,targetToken);sprite.PrepareSelectedDestinationForSetup(targetKey,targetToken);}
      // 0x223@0x85650 (004862B0) finds the helper slot kind1 != reference slot36 kind2 and re-creates it via 0047D980(slot,1024,576,2):one kind2 occurrence per helper slot.
      foreach(var slot in Enumerable.Range(0,8).Select(r=>sys4Rows[r*3+2])){var targetKey=key++;scenarioTargetKeys.Add(targetKey);creator.PrepareOccurrence32(slot,1024,576,2,targetKey,openingProfile!.Value.OpaqueCapability464);var targetToken=raster.PreparedTarget(targetKey);raster.SelectNativeTarget(targetKey,targetToken);sprite.PrepareSelectedDestinationForSetup(targetKey,targetToken);
       openingQueueHost!.PrepareCreatedDestination(slot,targetKey);} //queued type0 composites into the re-created kind2 slot (0x223 surface).
      openingTargets!.SelectCurrent(-1);}
     // GAMESTART Start path after the 0x24 fade:authored local408=-1 then image17839 slot42 (0x1F9@0x6864).
     var gsNotice=gameStart.Instructions.Single(i=>i.ByteOffset==0x6864);var gsNoticeKey=gameStart.Instructions.Last(i=>i.ByteOffset<gsNotice.ByteOffset);
     Check(gsNotice.Opcode==0x1f9&&gsNotice.Argument(0).RawValue==17839&&gsNotice.Argument(1).RawValue==42&&gsNotice.Argument(2).Type==9&&gsNotice.Argument(2).RawValue==0x408&&gsNoticeKey.Opcode==0x51&&gsNoticeKey.Arguments.Select(a=>a.RawValue).SequenceEqual(new uint[]{0x408,0,1}),"GAMESTART authors local408=-1 before image17839");
     var gsNoticePrepared=preparation.Prepare(17839,packedKey,false,key++);imageFacts.Add(new{resource=17839,slot=42u,packedKey,gsNoticePrepared.Width,gsNoticePrepared.Height,gsNoticePrepared.SourceSha256,pixelSha256=Convert.ToHexString(SHA256.HashData(gsNoticePrepared.Pixels))});
     // SC0000 (resource109) picture routine:0x1F9 global[FD41B],global[FD437],local0 at 0x84074/0x853F0 with authored local0=0-1.
     // Cold preparation of every authored literal FD41B image (opaque scenario imagery:hashes/dimensions only,never viewed).
     {var sc0000=Sys4ScriptParser.Parse(vfs.ResolveNumeric(109).ReadAllBytes());
      foreach(var site in new[]{0x84074,0x853F0}){var s=sc0000.Instructions.Single(i=>i.ByteOffset==site);var k=sc0000.Instructions.Last(i=>i.ByteOffset<site);
       Check(s.Opcode==0x1f9&&s.Argument(0).Type==3&&s.Argument(0).RawValue==0xFD41B&&s.Argument(1).Type==3&&s.Argument(1).RawValue==0xFD437&&k.Opcode==0x51&&k.Arguments.Select(a=>a.RawValue).SequenceEqual(new uint[]{0,0,1}),"SC0000 authors picture image global FD41B,slot FD437,key local0=-1");}
      var scenarioIds=sc0000.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(0).RawValue==0xFD41B&&i.Argument(1).Type==0).Select(i=>unchecked((int)i.Argument(1).RawValue)).Distinct().OrderBy(x=>x).ToArray();
      var scenarioWatch=Stopwatch.StartNew();long scenarioPixels=0;
      foreach(var id in scenarioIds){var prepared=preparation.Prepare(id,packedKey,false,key++);scenarioPixels+=(long)prepared.Width*prepared.Height;scenarioImageFacts.Add(new{resource=id,prepared.Width,prepared.Height,prepared.SourceSha256});}
      scenarioImageSummary=new{count=scenarioIds.Length,pixels=scenarioPixels};scenarioImageMs=scenarioWatch.Elapsed.TotalMilliseconds;}
    }
   }
  }
  var owner=new Sys4NativeAdvLayouts(sources,mode!.Value,1f,1f);vm.AttachNativeAdvLayouts(owner);
  Sys4PreparedNativeDisplayBackground? backgroundBackend=null;Sys4NativeDisplayBackground? background=null;
  if(prepareBackground){
   Check(prepareDeviceBindings,"background frontier requires preceding native input owners");
   var width=Sys4IndexReader.ReadStartupInteger(settings,"ScreenX")!.Value;var height=Sys4IndexReader.ReadStartupInteger(settings,"ScreenY")!.Value;
   //Explicit unit/window-mode0 cold profile, not full window initialization.
   backgroundBackend=new Sys4PreparedNativeDisplayBackground(sources,host,raster,width,height);
   backgroundBackend.PrepareOccurrence(key++);backgroundBackend.PrepareOccurrence(key++);
   background=new Sys4NativeDisplayBackground(sources,0,0,backgroundBackend);vm.AttachNativeDisplayBackground(sources,background);
  }
  var gsSizedNodes=new List<int>();Sys4NativeAdvText? advText=null;var advPrepared=new List<object>();
  Sys4PreparedNativeFontSession? startupFont=null;Sys4PreparedNativeFontCatalog? startupCatalog=null;Sys4PreparedNativeFontGraph? startupGraph=null;
  if(prepareStartupFont){
   var startupScripts=new Dictionary<int,Sys4ResolvedScript>();
   vm.ExternalScriptResolver=id=>{
    if(startupScripts.TryGetValue(id,out var cached))return cached;
    var entry=vfs.ResolveNumeric(id);var resolved=new Sys4ResolvedScript(id,entry.LogicalId,Sys4ScriptParser.Parse(entry.ReadAllBytes()));startupScripts.Add(id,resolved);return resolved;
   };
   vm.ExternalScriptResolver(17644); //Reached root call3@1668: cold immutable preparation.
   if(prepareScriptSlots){
    Check(prepareBackground,"preloaded scripts require preceding native background owner");
    var constructor=Sys4NativeConstructorRandom.Prepare(1000u); //Explicit existing synthetic cold-clock fixture only.
    vm.AttachNativeScriptPreloader(new Sys4NativeScriptLoadGuard(constructor,Sys4NativeScriptLoadGuard.ReadOwnDebuggerPresence));
    foreach(var item in script.Instructions.Where(i=>i.Opcode==6)){
     Check(item.ArgumentCount==2&&item.Arguments.All(a=>a.Type==0),"effective literal preload resource/context operands");
     var resource=unchecked((int)item.Argument(0).RawValue);var slot=unchecked((int)item.Argument(1).RawValue);
     vm.PrepareNativeScriptPreload(slot,vm.ExternalScriptResolver(resource));
    }
   }
   if(followInit2){
    Check(prepareSharedCanvas,"INIT2 frontier requires authored shared canvas");
    foreach(var call in script.Instructions.Where(i=>i.ByteOffset<=2348&&i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0))vm.ExternalScriptResolver(unchecked((int)call.Argument(0).RawValue));
    var init2Bytes=vfs.ResolveNumeric(17730).ReadAllBytes();
    Check(Convert.ToHexString(SHA256.HashData(init2Bytes))=="A60B27687B52D51C06ECFB1371E3AEA7393B45A21612BB3715992EF2970925F8"&&init2Bytes.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch/INIT2.bin"))),"effective INIT2 matches immutable Readable patched BIN identity");
    var pending=new Queue<int>();var seen=new HashSet<int>();pending.Enqueue(17730);
    while(pending.Count!=0){
     var scriptResource=pending.Dequeue();if(!seen.Add(scriptResource))continue;
     var resolved=vm.ExternalScriptResolver(scriptResource);
     foreach(var call in resolved.Script.Instructions.Where(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0))pending.Enqueue(unchecked((int)call.Argument(0).RawValue));
    }
    if(prepareOpening)vm.ExternalScriptResolver(17731);
    if(followOp)vm.ExternalScriptResolver(opScriptResource);
    if(followTitle){vm.ExternalScriptResolver(initResource);vm.ExternalScriptResolver(titleResource);}
    // TITLE item0 call-script17738 (GAMESTART.BIN):cold immutable preparation of its literal call closure;dynamic targets stay unprepared.
    // CALCCC 0x1A4 call-script local-ptr1 dispatches the authored global table 3D4260..3D427F (32 entries;INIT2 writes 3D4260=17699 CCINIT);
    // its literal table writes in prepared scripts join the cold closure. Entries outside the effective VFS stay unprepared (fail closed).
    if(prepareTitleImages){pending.Enqueue(17738);while(pending.Count!=0){
     while(pending.Count!=0){var scriptResource=pending.Dequeue();if(!seen.Add(scriptResource))continue;
      foreach(var call in vm.ExternalScriptResolver(scriptResource).Script.Instructions.Where(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0))pending.Enqueue(unchecked((int)call.Argument(0).RawValue));}
     // SYSTEM4 call-script global-int[g] (0x13E0 global4F6) joins with SYSTEM4's own literal writes (0xC14 writes 109 on the New Game path).
      // TITLE's alternate4F6 writes belong to other menu entries (incl. protected collection paths) and stay unprepared/fail closed.
      var dynamicGlobals=script.Instructions.Where(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==3).Select(i=>i.Argument(0).RawValue).ToHashSet();
      var tableWrites=startupScripts.Values.ToArray().SelectMany(r=>r.Script.Instructions).Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).RawValue is >=0x3D4260 and <0x3D4280)
       .Concat(script.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&dynamicGlobals.Contains(i.Argument(0).RawValue)));
      foreach(var table in tableWrites.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0))
      if(!seen.Contains(unchecked((int)table.Argument(1).RawValue)))pending.Enqueue(unchecked((int)table.Argument(1).RawValue));}}
    vm.ExternalScriptResolver=id=>startupScripts.TryGetValue(id,out var cached)?cached:throw new NotSupportedException("INIT2 reached an unprepared external script resource "+id);
   }
   var font=Sys4IndexReader.ReadStartupValue(settings,"Font")!;Check(font!=null&&font.AsSpan().SequenceEqual(Sys4TextEncoding.ShiftJis.GetBytes("ＭＳ 明朝")),"effective compiled Font override; no copied preferences");
   Check(Sys4IndexReader.ReadStartupInteger(settings,"UseProportionalFont")==1&&Sys4IndexReader.ReadStartupInteger(settings,"EnableAntiFont")==1,"effective native font numeric overrides");
   //Opaque CLR-owned backing allocation, never asserted as native heap zeros.
   var known=new bool[60];known[28]=true;var bootstrap=Sys4PreparedNativeFontBootstrap.Prepare(new byte[60],known,font);
   var layout=Sys4PreparedNativeFontLayout.Prepare(bootstrap.CopyRecord(0),bootstrap.CopyRecord(2),24,false,0,1,1,0,0,0,-1,0);
   Sys4PreparedNativeFontCatalog catalog;
   if(prepareCatalog){
    Check(followInit2,"boot catalog requires preceding canonical INIT2 profile");
    using var inputs=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeStartup351CatalogInputsFinal/catalog-inputs351.json")));
    var input=inputs.RootElement;Check(input.GetProperty("catalogSha256").GetString()==Convert.ToHexString(SHA256.HashData(settings))&&input.GetProperty("registryViewBits").GetInt32()==32&&input.GetProperty("openStatus").GetInt32()==0&&input.GetProperty("enumEndStatus").GetInt32()==259,"exact effective S4IC and completed read-only32bit system font-link inputs");
    var blocked=input.GetProperty("blockedHex").EnumerateArray().Select(x=>Convert.FromHexString(x.GetString()!)).ToArray();
    var glyphs=input.GetProperty("requiredGlyphs").EnumerateArray().Select(x=>x.GetUInt32()).ToArray();Check(blocked.Length==74&&glyphs.Length==3,"native caller blocked/checker vectors retain captured cardinality");
    catalog=Sys4PreparedNativeFontCatalog.Prepare(layout.CopyRecord(0),1,blocked,glyphs);
    using(var packet=new BinaryWriter(File.Create(Path.Combine(output,"native-catalog351-input.bin")))){
     packet.Write(System.Text.Encoding.ASCII.GetBytes("NCAT351\0"));packet.Write(1);packet.Write(layout.CopyRecord(0));packet.Write(blocked.Length);foreach(var family in blocked){packet.Write(family.Length);packet.Write(family);}packet.Write(glyphs.Length);foreach(var character in glyphs)packet.Write(character);
    }
    using(var packet=new BinaryWriter(File.Create(Path.Combine(output,"native-catalog351-managed.bin")))){
     packet.Write(catalog.Count);packet.Write(catalog.FinalSelectedStock?1:0);for(var family=0;family<catalog.Count;family++){packet.Write(catalog.CopyFace(family));packet.Write(catalog.Pitch(family));}
    }

    Check(catalog.EnumerationPrepared&&catalog.NativeCallCount>0,"native boot enumerates/prunes before SYSTEM4 font commands");
   }else{catalog=Sys4PreparedNativeFontCatalog.FreshUnenumerated();Check(catalog.NativeCount==-1&&catalog.NativeCallCount==0,"native588D0 catalog starts empty; no fabricated enumeration");}

   startupCatalog=catalog;
   var catalogCommands=new Sys4PreparedNativeFontCatalogCommands(vm,sources,catalog);
   var authoredFontFaces=new List<string>();
   if(prepareCatalog){
    foreach(var resourceId in new[]{17644,17646}){
     var configured=vm.ExternalScriptResolver!(resourceId).Script;
     foreach(var assignment in configured.Instructions.Where(i=>i.Opcode==0x192&&i.ArgumentCount==2&&i.Argument(0).Type==5&&i.Argument(0).RawValue is 0x279 or 0x27a&&i.Argument(1).Type==2)){
      Check(configured.TryGetDataString(assignment.Argument(1).RawValue,out var configuredFace),"authored config font literal resolves without speculative family");
      catalogCommands.PrepareQuery(configuredFace);authoredFontFaces.Add(configuredFace);
     }
    }
   }
   vm.PrepareNativeFontCatalogCommands(catalogCommands);

   var gdi=Sys4PreparedNativeFontRebuild.Prepare(0,Enumerable.Range(0,4).Select(layout.CopyRecord).ToArray(),layout);
   var initial=new Sys4PreparedNativeFontNode(layout,gdi,Sys4PreparedNativeFontFamilyHistory.PrepareBootstrap(font),"ＭＳ 明朝",24,0,0,-1,0,recordKnownness:bootstrap.CopyFontLayoutKnownness());
   var graph=new Sys4PreparedNativeFontGraph(initial,catalog,0,1,1,0);var node=graph.PrepareTransition(0,0,24,0,0,initial.Face);node=graph.PrepareTransition(node,0,24,0,1,initial.Face);graph.PrepareRepeatedRebuild(node);
   if(followInit2){
    var sizedNode=graph.PrepareTransition(node,1,22,0,1,initial.Face);
    var colorNode=graph.PrepareTransition(sizedNode,0,22,0,1,initial.Face);
    var weightNode=graph.PrepareTransition(colorNode,0,22,0,1,initial.Face);
    graph.PrepareRepeatedRebuild(weightNode);
    if(prepareCatalog){
     foreach(var preparedFace in authoredFontFaces.Append(initial.Face).Distinct()){
      var ansiFace=Sys4TextEncoding.ShiftJis.GetBytes(preparedFace);if(catalog.FindAnsi(ansiFace,ansiFace.Length)<0)continue;
      var familyNode=graph.PrepareTransition(weightNode,2,22,0,1,preparedFace);var boldNode=graph.PrepareTransition(familyNode,0,22,700,1,preparedFace);var boldFollow=graph.PrepareTransition(boldNode,0,22,700,1,preparedFace);graph.PrepareRepeatedRebuild(boldFollow);
      // GAMESTART hover word0x187D:0x75(22) re-selects size22 on the reached bold node, then 0x76/0x77 colour rebuilds.
      var gsSized=graph.PrepareTransition(boldFollow,1,22,700,1,preparedFace);graph.PrepareRepeatedRebuild(gsSized);gsSizedNodes.Add(gsSized);
      // SYSTEM4 ADV loop label_47E 0x75(22)@0x125C re-selects size22 on that node every iteration (306C==2 skips set-font).
      graph.PrepareRepeatedSizeRebuild(gsSized);
     }
    }
   }
   graph.Seal();startupGraph=graph;
   vm.TextState.SetFontFace(initial.Face);vm.TextState.SetFontSize(24);vm.TextState.SetFontWeightEnabled(0);vm.TextState.SetNativeField313D0(0);vm.TextState.SetNativeField55C(1);
   //58C10 scalars:564 line spacing and 355D8 secondary size (with50C/510 and paired18E90/18E94).
   if(bootstrap.Scalar(0)!=6||bootstrap.Scalar(2)!=8||BitConverter.ToInt32(bootstrap.CopyRecord(1),0)!=-bootstrap.Scalar(2)||BitConverter.ToInt32(bootstrap.CopyRecord(3),4)!=-(bootstrap.Scalar(2)/2))throw new InvalidOperationException("58C10 secondary/line-spacing scalars differ");
   vm.TextState.SetNativeField564(bootstrap.Scalar(0));vm.TextState.SetSecondaryFontSize(bootstrap.Scalar(2));
   var gm=Enumerable.Range(0,20).Select(b=>layout.ReadByte(336+b)).ToArray();var shared=new Sys4PreparedNativeDirectTextState(vm,sources,Array.Empty<Sys4PreparedNativeDirectGlyph>(),gm,0,0,Sys4PreparedNativeFont.SelectFormat(1,0));
   startupFont=new Sys4PreparedNativeFontSession(vm,sources,shared,graph);startupFont.PrepareSecondaryRecord(bootstrap.CopyRecord(1));vm.PrepareNativeFontCommands(startupFont);
  }
  if(resetBlocks){owner.InitializeFreshBlockOwnership();registry.EnsureForCommand(0);registry.EnsureForCommand(1);vm.TextState.SetNativeField7207C(1);}
  if(startupFont!=null&&gsSizedNodes.Count>0){
   // Canonical ADV text owner (0x6E/0x6F/0x7F/0x1B5/0x8B). Glyph packets for every GSMES 0x6E literal are prepared
   // cold at each reached bold size22 node;text outside the calibrated single-byte domain is recorded and stays fail-closed at draw time.
   advText=new Sys4NativeAdvText(vm,owner,writer,startupFont,registry,Sys4NativeMessageConfig.ResolveFirstRun(settings),new Sys4NativeWindowGeometry(1,0,0,0,1,1),1);vm.AttachNativeAdvText(advText); // same D3D device word as the transition host.
   var gsmesBytes=vfs.ReadAllBytes("GSMES.BIN");Check(Convert.ToHexString(SHA256.HashData(gsmesBytes)).StartsWith("26A949E8"),"effective patch GSMES identity");var gsmes=Sys4ScriptParser.Parse(gsmesBytes);
   foreach(var show in gsmes.Instructions.Where(i=>i.Opcode==0x6e&&i.ArgumentCount==2&&i.Argument(1).Type==2)){
    if(!gsmes.TryGetDataString(show.Argument(1).RawValue,out var literal))continue;
    foreach(var gsNode in gsSizedNodes){string? why=null;try{advText.PrepareText(gsNode,literal);}catch(NotSupportedException e){why=e.Message;}advPrepared.Add(new{offset=show.ByteOffset,node=gsNode,length=literal.Length,why});}
   }
   // SC0000 (resource109,reached via SYSTEM4 call-script global4F6) 0x6E literals:same cold per-node packet preparation;
   // DBCS/control text stays recorded and fail-closed at draw time (opaque:lengths/reasons only,no text retained).
   {var scWatch=Stopwatch.StartNew();var sc=Sys4ScriptParser.Parse(vfs.ResolveNumeric(109).ReadAllBytes());int scShows=0,scRefused=0;var scReasons=new SortedDictionary<string,int>();
    foreach(var show in sc.Instructions.Where(i=>i.Opcode==0x6e&&i.ArgumentCount==2&&i.Argument(1).Type==2)){
     if(!sc.TryGetDataString(show.Argument(1).RawValue,out var literal))continue;scShows++;
     foreach(var gsNode in gsSizedNodes){try{advText.PrepareText(gsNode,literal);}catch(NotSupportedException e){scRefused++;scReasons[e.Message]=scReasons.GetValueOrDefault(e.Message)+1;}}}
    // 0x196 (0041D3C0) base literal packets as 0x6E;readings measured on font448 (GetTextExtentPoint32A,secondary LOGFONT50C).
    int scRuby=0,rubyRefused=0;var rubyReasons=new SortedDictionary<string,int>();
    foreach(var ruby in sc.Instructions.Where(i=>i.Opcode==0x196&&i.ArgumentCount==3&&i.Argument(1).Type==2&&i.Argument(2).Type==2)){
     if(!sc.TryGetDataString(ruby.Argument(1).RawValue,out var rubyBase)||!sc.TryGetDataString(ruby.Argument(2).RawValue,out var rubyReading))continue;scRuby++;
     foreach(var gsNode in gsSizedNodes){try{advText.PrepareText(gsNode,rubyBase);}catch(NotSupportedException e){rubyRefused++;rubyReasons["base:"+e.Message]=rubyReasons.GetValueOrDefault("base:"+e.Message)+1;}}
     try{advText.PrepareRuby(rubyReading);}catch(NotSupportedException e){rubyRefused++;rubyReasons["reading:"+e.Message]=rubyReasons.GetValueOrDefault("reading:"+e.Message)+1;}}
    var sc1F8=sc.Instructions.Where(i=>i.Opcode==0x1f8).Select(i=>new{i.ByteOffset,args=i.Arguments.Select(x=>new long[]{(long)x.Type,unchecked((int)x.RawValue)}).ToArray()}).ToArray();
    var helper85=sc.Instructions.Where(i=>i.ByteOffset>=0x85300&&i.ByteOffset<0x855C0).Select(i=>new{i.ByteOffset,i.Opcode,args=i.Arguments.Select(x=>new long[]{(long)x.Type,unchecked((int)x.RawValue)}).ToArray()}).ToArray();
    var tableWriters=new List<object>();foreach(var (nm,bytes) in new[]{("SYSTEM4",vfs.ReadAllBytes("SYSTEM4.BIN")),("INIT",vfs.ResolveNumeric(17732).ReadAllBytes()),("TITLE",vfs.ResolveNumeric(17733).ReadAllBytes()),("GAMESTART",vfs.ResolveNumeric(17738).ReadAllBytes()),("SC0000",vfs.ResolveNumeric(109).ReadAllBytes())}){
     foreach(var i in Sys4ScriptParser.Parse(bytes).Instructions)if(i.Arguments.Any(x=>x.Type==3&&x.RawValue>=12424&&x.RawValue<12724))tableWriters.Add(new{nm,i.ByteOffset,i.Opcode,args=i.Arguments.Select(x=>new long[]{(long)x.Type,unchecked((int)x.RawValue)}).ToArray()});}
    scenarioTextSummary=new{tableWriters,helper85,sc1F8,shows=scShows,refused=scRefused,reasons=scReasons,packets=advText.PreparedPacketCount,ruby=scRuby,rubyRefused,rubyReasons,rubyExtents=advText.PreparedRubyExtents};scenarioTextMs=scWatch.Elapsed.TotalMilliseconds;}
   // GAMESTART 0x1A4(global FD49A,FD49A)@0x7A94 reads the edge radius authored by CHECKCONFIG mov FD49A literals (1 with colour545454/effect3, or 0);unwritten globals read 0.
   var checkConfig=Sys4ScriptParser.Parse(vfs.ReadAllBytes("CHECKCONFIG.BIN"));
   var edges=checkConfig.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(0).RawValue==0xFD49A&&i.Argument(1).Type==0).Select(i=>unchecked((int)i.Argument(1).RawValue)).Append(0).Distinct().Order().ToArray();
   Check(edges.SequenceEqual(new[]{0,1}),"CHECKCONFIG authors edge radii 0/1");foreach(var edge in edges)advText.PrepareEllipse(Sys4PreparedNativeTextEllipse.Prepare(edge,edge,Sys4NativeWindowPrecision.Single24));
   advText.Seal();
  }
  var rejected=false;try{new Sys4Vm().AttachNativeAdvLayouts(owner);}catch(InvalidOperationException){rejected=true;}Check(rejected,"foreign VM rejects layout owner");
  Sys4GlobalDataSnapshot? beforeInit2=null,afterInit2=null;var init2Returned=false;
  var reached=new List<object>();vm.BeforeInstruction+=item=>{
   reached.Add(new{opcode=item.Instruction.Opcode,offset=item.Instruction.ByteOffset});
   if(followInit2&&ReferenceEquals(item.Instruction,script.Instructions.Single(i=>i.ByteOffset==2348))){Check(item.Instruction.Opcode==3&&item.Instruction.ByteOffset==2348,"actual root INIT2 call boundary");beforeInit2=vm.CaptureGlobalDataSnapshot();}
   if(followInit2&&ReferenceEquals(item.Instruction,script.Instructions.Single(i=>i.ByteOffset==2360))){Check(item.Instruction.Opcode==0xae&&item.Instruction.ByteOffset==2360,"actual INIT2 returned to root before resume marker");afterInit2=vm.CaptureGlobalDataSnapshot();init2Returned=true;}
  };
  Sys4PreparedBattleMovieRuntime? openingMovies=null;WorkspaceMovieJournal? openingMovieJournal=null;
  if(playOpening){
   Check(resumeOpening,"actual modal entry requires complete canonical authored wait/resume fixture");
   var helper=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeMovieControls172/Native/x86/movie_graph_probe.exe");
   openingMovies=new Sys4PreparedBattleMovieRuntime(vm,vfs,helper,true,false){ProfileNativeFrameCosts=true};
   openingMovies.EnableNativeGraphicsWait(vm.TimerState.ObserveNativeManager);openingMovies.EnableCanonicalPictures(sources,writer);
   var moviePreparation=new List<Sys4BattleMovieCatalog.Source>{new(17458,1024,576)};
   if(followOp){var opMovie=opScript!.Instructions.Single(i=>i.Opcode==0x20f);Check(opMovie.Arguments.All(a=>a.Type==0)&&opMovie.Argument(1).RawValue==42&&opMovie.Argument(2).RawValue==0x20004,"actual OP modal arguments/route");moviePreparation.Add(new(unchecked((int)opMovie.Argument(0).RawValue),1024,576));}
   var prepared=openingMovies.PrepareSourcesAsync(moviePreparation);
   if(!prepared.Wait(15000))throw new TimeoutException("Owned LOGO native preparation deadline");prepared.GetAwaiter().GetResult();
   openingMovieJournal=new WorkspaceMovieJournal();vm.MovieRuntime=openingMovieJournal.RecordFreshNative(vm,vfs,openingMovies);vm.AttachNativeModalMovieRuntime((ISys4NativeDirectMovieRuntime)vm.MovieRuntime);
  }
  using var movieRetirement=new OpeningMovieRetirement(openingMovies);
  var rng=vm.RandomState;var uploads=raster.SourcePreparationCount;var preparedGdiCalls=(startupCatalog?.NativeCallCount??0)+(startupGraph?.NativeCallCount??0);var trace=vm.StepFrame(prepareOpening?250000:prepareInitialRootRun?89217:followInit2?250000:prepareSharedCanvas?12162:prepareScriptSlots?12156:prepareStartupFont?250000:1000);File.WriteAllText(Path.Combine(output,"native-adv-startup334-frontier.json"),JsonSerializer.Serialize(new{stop=trace.StopReason.ToString(),executed=trace.FrameExecutedInstructionCount,reached,history=owner.HistoryCount}));
  if(prepareStartupImages){
   if(prepareStartupFont){
    File.WriteAllText(Path.Combine(output,"native-font342-frontier-state.json"),JsonSerializer.Serialize(new{stop=trace.StopReason.ToString(),opcode=trace.StopOpcode,offset=trace.StopByteOffset,executed=trace.FrameExecutedInstructionCount,rebuilds=startupFont!.RebuildGeneration,vm.TextState.FontSize,vm.TextState.FontWeight,vm.TextState.NativeField313D0,vm.TextState.NativeField55C,epochCurrent=startupFont.EpochCurrent}));
    if(prepareDeviceBindings){
     if(prepareBackground){
      if(prepareScriptSlots){
       if(prepareSharedCanvas){
        string? init2GlobalSha256=null;
        if(followInit2){
         Check(init2Returned&&beforeInit2!=null&&afterInit2!=null,"INIT2 both call/return snapshots exist");
         var independent=new Sys4Vm();independent.EnableNativeInputBankShadow();independent.ExternalScriptResolver=vm.ExternalScriptResolver;
         independent.StartRootScript(vm.ExternalScriptResolver!(17730).Script,"INIT2.BIN");independent.ApplyGlobalDataSnapshot(beforeInit2!);
         var init2Trace=independent.StepFrame(250000);
         Check(init2Trace.StopReason==Sys4VmStopReason.Completed&&init2Trace.FrameExecutedInstructionCount==77040,"independent INIT2 execution completes exact body and nested calls");
         init2GlobalSha256=GlobalDigest(afterInit2!);Check(GlobalDigest(independent.CaptureGlobalDataSnapshot())==init2GlobalSha256&&independent.RandomState==rng,"all INIT2 integer/float/string globals match independent execution with RNG unchanged");
         if(prepareCatalog&&!prepareInitialRootRun)Check(trace.StopReason==Sys4VmStopReason.UnsupportedOpcode&&trace.StopOpcode==0x130&&trace.StopByteOffset==2556&&trace.FrameExecutedInstructionCount==89216&&startupFont!.RebuildGeneration==10&&startupFont.EpochCurrent,"exact native boot catalog startup boundary before unrecovered display mode query");
         if(prepareInitialRootRun&&!prepareOpening)Check(trace.StopReason==Sys4VmStopReason.StepLimit&&trace.FrameExecutedInstructionCount==89217&&trace.ResumeByteOffset==2568&&vm.TryReadNativeInitialRootRun(out var firstRun)&&firstRun==1&&vm.TryGetLocalInteger(2,out var queriedFirstRun)&&queriedFirstRun==1&&vm.EntryControlState.Progress==3,"actual130 publishes constructor initial-root-run flag before authored LOGO/OP branch; research stop never native frame");
         if(prepareCatalog){
          Check(vm.TextState.FontSize==22&&vm.TextState.FontWeight==700&&vm.TryGetGlobalString(0x279,out var authoredFace)&&startupFont!.Current.Face==authoredFace&&startupFont.Current.CatalogIndex>=0,"authored selected family/size/bold match same native font node");
          Check(preparedGdiCalls==startupCatalog!.NativeCallCount+startupGraph!.NativeCallCount,"all catalog and font GDI calls occur before active startup slice");
         }
         if(!prepareCatalog)Check(trace.StopReason==Sys4VmStopReason.InvalidOperand&&trace.StopOpcode==0x1a5&&trace.StopByteOffset==2456&&trace.FrameExecutedInstructionCount==89209&&startupFont!.RebuildGeneration==7&&startupFont.EpochCurrent,"exact unprepared family-selection frontier after authored size/color/weight rebuilds");
        }
        if(!followInit2)Check(trace.StopReason==Sys4VmStopReason.StepLimit&&trace.FrameExecutedInstructionCount==12162&&trace.ResumeByteOffset==2348,"six actual canvas/image operations end before INIT2; research budget is not native wait");
        if(prepareOpening){
         Check(trace.StopReason==Sys4VmStopReason.Waiting&&trace.FrameExecutedInstructionCount==89236&&trace.StopOpcode==0x21c&&trace.StopByteOffset==652&&trace.ResumeByteOffset==656&&trace.ActiveScriptId==17731,"actual LOGO completes all immediate commands before genuine authored21C wait");
         Check((vm.NativeHostFlagsA5198&0x400)!=0&&manager.PendingB57C==1&&!manager.ManagerPassActive,"authored wait and finite pending owned before first manager pass");
         var expectedManager=new Sys4NativeGraphicsWaitState();var expectedRecords=new Sys4NativeRecordRegistry(expectedManager);
         var retainedOpening=new List<object>();
         for(var ordinal=0;ordinal<3;ordinal++){
          var id=90000+ordinal;var expected=expectedRecords.EnsureForCommand(id);
          expected.SetDraw(ordinal==0?42:3,0,0,1024,576,0,0,0);
          if(ordinal==1){expected.SetColor(0,0xff000000);expected.SetTimedColor(0,500,0);}
          if(ordinal==2){expected.SetColor(0,0);expected.SetTimedColor(4500,500,0xff000000);}
          var words=new uint[185];registry.RequireExisting(id).CopyWordsTo(words);
          Check(expected.RetainedWordsEqual(words),"all185 canonical opening record words match independent native setter recipe");
          Check(words[0x34/4]==0,"finite origin remains lazy before first manager draw");
          retainedOpening.Add(new{id,words});
         }
         Check(sources.TryReadResourceIdentity(42,out var logoResource353)&&logoResource353==17710&&sources.TryReadColorKey71C(42,out var logoKey353)&&logoKey353==0,"actual opening image ordinary source identity and zero native key");
         Check(sources.TryReadTextSource(42,out var logoGeometry353)&&logoGeometry353!=null&&logoGeometry353.Width==1024&&logoGeometry353.Height==576,"actual opening image source geometry");
         var logoPayload353=host.RequireCurrentSourceForRead(42,logoGeometry353!);var logoPixels353=new byte[1024*576*4];raster.ReadSource(logoPayload353.Key,logoPayload353.Token,logoPixels353);
         var logoFact353=JsonSerializer.SerializeToElement(imageFacts[3]);
         Check(Convert.ToHexString(SHA256.HashData(logoPixels353))==logoFact353.GetProperty("pixelSha256").GetString()&&logoPayload353.Token.PixelsDefined&&!logoPayload353.Token.WriteLocked,"loaded opening image exact prepared pixels, defined and unlocked");
         File.WriteAllText(Path.Combine(output,"native-opening353-state.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_NATIVE_OPENING_WAIT",scriptResource=trace.ActiveScriptId,records=retainedOpening,images=imageFacts,pending=manager.PendingB57C,hostFlags=vm.NativeHostFlagsA5198,managerDraws=rangeHost.Begins,scope="Actual authored LOGO prefix and complete pre-wait ownership only. Independent185-word setter oracle. No manager draw, media playback, native live clock, checkpoint or gameplay acceptance."}));
         if(renderOpening){
          var samples=new List<object>();var beforeDrawUploads=raster.SourcePreparationCount;
          var expectedPixels=new byte[1024*576*4];var expectedDraws=new Sys4PreparedTargetRaster.Draw[3];
          expectedDraws[0]=new Sys4PreparedTargetRaster.Draw{Source=logoPayload353.Key,Width=1024,Height=576,M11=1,M22=1,Argb=uint.MaxValue};
          var canvasSource353=host.RequireCurrentSourceForRead(3,sources.TryReadTextSource(3,out var canvasForOracle353)?canvasForOracle353!:throw new InvalidOperationException("Missing authored canvas"));
          expectedDraws[1]=expectedDraws[2]=new Sys4PreparedTargetRaster.Draw{Source=canvasSource353.Key,Width=1024,Height=576,M11=1,M22=1};
          long comparedPixels=0;
          foreach(var elapsed in new uint[]{0,1,250,499,500,4499,4500,4750,4999,5000}){
           var clock=1000+elapsed;ownedClock=clock;
           if(resumeOpening)Check(vm.TimerState.ObserveNativeManager()==clock,"canonical manager clock comes from same recorded VM host owner");
           manager.CaptureManagerClock(clock);
           Check(openingRange!.ExecuteFrame(clock),"same canonical manager executes owned device Begin/End/Present");
           Check(!manager.ManagerPassActive&&openingTargets!.SelectedSourceId==-1,"same manager and actual backbuffer restored after authored layers");
           Check(manager.PendingB57C==(elapsed<5000?1:0),"pending tracks full authored5000ms fade sequence, not first500ms channel alone");
           Check(registry.RequireExisting(90002).Word(0x34)==(elapsed<5000?1000u:0u),"finite origin comes from first captured manager clock and retires at authored end");
           var bytes=openingPresentedPixels;
           // Independent explicit authored fade arithmetic/direct raster path;
           // does not evaluate copied records or use their prepared color.
           var firstAlpha=elapsed>=500?0u:255u*(500-elapsed)/500;
           var secondAlpha=elapsed<=4500?0u:elapsed>=5000?255u:255u*(elapsed-4500)/500;
           expectedDraws[1].Argb=firstAlpha<<24;expectedDraws[2].Argb=secondAlpha<<24;
           raster.Render(70002,expectedDraws);raster.Read(70002,expectedPixels);
           if(!bytes.AsSpan().SequenceEqual(expectedPixels)){
            var mismatch=Enumerable.Range(0,bytes.Length).First(n=>bytes[n]!=expectedPixels[n]);
            File.WriteAllText(Path.Combine(output,"native-opening354-pixel-failure.json"),JsonSerializer.Serialize(new{elapsed,mismatch,channel=mismatch%4,actual=bytes[mismatch],expected=expectedPixels[mismatch],actualHash=Convert.ToHexString(SHA256.HashData(bytes)),expectedHash=Convert.ToHexString(SHA256.HashData(expectedPixels))}));
           }
           Check(bytes.AsSpan().SequenceEqual(expectedPixels),"all authored intermediate fade pixels match independent explicit arithmetic/direct raster");comparedPixels+=1024*576;
           openingTargets!.SelectCurrent(-1);
           if(resumeOpening){
            var polled=vm.StepFrame(250000);
            Check(polled.FrameExecutedInstructionCount==0&&polled.StopOpcode==0x21c&&polled.StopByteOffset==652&&polled.StopReason==(elapsed<5000?Sys4VmStopReason.Waiting:Sys4VmStopReason.StepLimit),"same native wait polls without premature instructions; completion owns zero-instruction boundary");
            Check((vm.NativeHostFlagsA5198&0x400)==(elapsed<5000?0x400u:0u),"actual graphics wait flag retires only at authored finite completion");
           }
           if(elapsed==0||elapsed==5000)for(var pixel=0;pixel<bytes.Length;pixel+=4)Check(bytes[pixel]==0&&bytes[pixel+1]==0&&bytes[pixel+2]==0,"initial and final authored black screen pixels");
           samples.Add(new{elapsed,clock,pending=manager.PendingB57C,pixelSha256=Convert.ToHexString(SHA256.HashData(bytes)),firstOrigin=registry.RequireExisting(90001).Word(0x34),secondOrigin=registry.RequireExisting(90002).Word(0x34)});
          }
          Check(raster.SourcePreparationCount==beforeDrawUploads&&vm.RandomState==rng,"canonical authored fade draws add no source preparation or RNG");
          File.WriteAllText(Path.Combine(output,"native-opening354-manager.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_CANONICAL_OPENING_MANAGER",samples,comparedPixels,activeUploadDelta=raster.SourcePreparationCount-beforeDrawUploads,rngUnchanged=vm.RandomState==rng,scope="Same actual root-produced185-word records/source/image/font owners, real owned device backbuffer/scratch bootstrap and canonical range/queue manager. Independent direct-raster complete pixel comparison at ten authored boundary/intermediate clocks. Explicit synthetic1000 clock/unit-window/outer1/shader0 profile, actual Begin/End/Present. Authored500+4500 timing retained. Full window/private background/live VM frame dispatch/audio/media/factory/save/video/gameplay acceptance open."}));
          if(resumeOpening){
           var continued=vm.StepFrame(playOpening?4:250000);
           File.WriteAllText(Path.Combine(output,"native-opening356-resume-frontier.json"),JsonSerializer.Serialize(new{stop=continued.StopReason.ToString(),opcode=continued.StopOpcode,offset=continued.StopByteOffset,executed=continued.FrameExecutedInstructionCount,label=continued.StopLabel}));
           Check((playOpening?continued.StopReason==Sys4VmStopReason.StepLimit&&continued.ResumeByteOffset==792:continued.StopReason==Sys4VmStopReason.UnsupportedOpcode&&continued.StopOpcode==0x20f&&continued.StopByteOffset==792)&&continued.FrameExecutedInstructionCount==4,"authored cleanup/reallocation/draw reaches genuine unrecovered modal movie boundary");
           Check(creator.ConsumedOccurrenceCount==11&&sources.TryReadResourceIdentity(42,out var movieCanvasResource)&&movieCanvasResource==-1&&sources.TryReadCreatedFlag728(42,out var movieCanvasCreated)&&movieCanvasCreated==1,"post-wait source42 is fresh created owner, not retained opening image");
           sources.TryReadTextSource(42,out var movieCanvasGeometry);var movieCanvasPayload=host.RequireCurrentSourceForRead(42,movieCanvasGeometry!);
           Check(!ReferenceEquals(movieCanvasPayload.Token,logoPayload353.Token)&&!movieCanvasPayload.Token.PixelsDefined&&!movieCanvasPayload.Token.WriteLocked,"fresh movie canvas unknown pixels remain unknown before actual native movie initialization");
           Check(vm.RandomState==rng&&raster.SourcePreparationCount==beforeDrawUploads,"actual wait resume/reallocation adds no RNG or source preparation");
           File.WriteAllText(Path.Combine(output,"native-opening356-resume.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_AUTHORED_OPENING_RESUME",checks,executed=continued.FrameExecutedInstructionCount,stopReason=continued.StopReason.ToString(),stopOpcode=continued.StopOpcode,stopOffset=continued.StopByteOffset,created=creator.ConsumedOccurrenceCount,clockObservations=startupJournal.Count,rngUnchanged=vm.RandomState==rng,activeUploadDelta=raster.SourcePreparationCount-beforeDrawUploads,scope="Same native VM attached to actual canonical range/wait/queue/input/record/source/device owners. Recorded explicit synthetic fixture clocks only, no native checkpoint timestamps. Full5000ms authored wait polls/resumes with zero premature instructions; four authored cleanup/reallocation/draw operations before unsupported20F. Fresh source42 pixels undefined, no invented movie/no-op. Full boot/window/private background/media/audio/production factory/persistence/fresh native save/video/gameplay acceptance open."}));
           if(playOpening){
            captureOpeningFrames=false; //Diagnostic readback is not native gameplay composition/Present. Earlier ten pixel comparisons remain unchanged.
            var clockBefore= startupJournal.Count;var sourceVersion=movieCanvasPayload.Token.ContentVersion;
            var entered=vm.StepFrame(250000);
            Check(entered.StopReason==Sys4VmStopReason.Waiting&&entered.StopOpcode==0x20f&&entered.StopByteOffset==792&&entered.FrameExecutedInstructionCount==1&&entered.ResumeByteOffset==820&&vm.EntryControlState.Progress==7,"actual LOGO20F evaluates/load/configures/direct Run and parks caller before next instruction");
            Check((vm.NativeHostFlagsA5198&0x2000)==0&&movieCanvasPayload.Token.ContentVersion==sourceVersion&&openingMovies!.LoadCount==1,"no modal flag or fabricated preroll pixels before Run acknowledgment");
            var actualMovieHash=openingMovies!.LoadedPayloadSha256(17458,42);
            var sampleClock=Stopwatch.StartNew();var modalPasses=0;var frameMax=0.0;var frames=0;var slowVm=0.0;var slowRender=0.0;var slowPass=0;var slowReason="";var slowPublications=0;var overBudget=0;var slowMovieTicks=0L;var slowCopyTicks=0L;var slowPublishTicks=0L;var slowPositionTicks=0L;var slowYieldTicks=0L;var slowGc0=0;var slowGc1=0;var slowGc2=0;
            while((vm.NativeHostFlagsA5198&0x2000)!=0||openingMovies!.RunCount==0||openingMovies.EofCount==0){
             ownedClock=6000u+unchecked((uint)sampleClock.ElapsedMilliseconds);
             var gc0=GC.CollectionCount(0);var gc1=GC.CollectionCount(1);var gc2=GC.CollectionCount(2);lastModalSleepTicks=0;var modalFrameBegan=Stopwatch.GetTimestamp();var waiting=vm.StepFrame(250000);var vmDone=Stopwatch.GetTimestamp();
             if(!openingMovies.HasPendingHostWork&&openingMovies.PublishedFrameCount!=0){
              var drawClock=vm.TimerState.ObserveNativeManager();manager.CaptureManagerClock(drawClock);openingRange!.ExecuteFrame(drawClock);frames++;
             }
             var frameDone=Stopwatch.GetTimestamp();var elapsed=(frameDone-modalFrameBegan)*1000.0/Stopwatch.Frequency;
             if(elapsed>16.67)overBudget++;
             if(elapsed>frameMax){frameMax=elapsed;slowVm=(vmDone-modalFrameBegan)*1000.0/Stopwatch.Frequency;slowRender=(frameDone-vmDone)*1000.0/Stopwatch.Frequency;slowPass=modalPasses;slowReason=waiting.StopLabel;slowPublications=openingMovies.PublishedFrameCount;slowMovieTicks=openingMovies.LastNativeMovieTicks;slowCopyTicks=openingMovies.LastNativeCopyTicks;slowPublishTicks=openingMovies.LastNativePublicationTicks;slowPositionTicks=openingMovies.LastNativePositionTicks;slowYieldTicks=lastModalSleepTicks;slowGc0=GC.CollectionCount(0)-gc0;slowGc1=GC.CollectionCount(1)-gc1;slowGc2=GC.CollectionCount(2)-gc2;}
             Check(waiting.StopReason==Sys4VmStopReason.Waiting&&waiting.FrameExecutedInstructionCount==0&&waiting.StopOpcode==0x20f&&waiting.StopByteOffset==792,"real authored caller remains parked through movie manager and final modal pass");
             modalPasses++;if(sampleClock.ElapsedMilliseconds>30000)throw new TimeoutException("Actual LOGO native modal EOF deadline");Thread.Sleep(16);
            }
            Check(openingMovies.RunCount==1&&openingMovies.EofCount==1&&openingMovies.PublishedFrameCount>0&&frames>0&&movieCanvasPayload.Token.ContentVersion>sourceVersion,"actual LOGO resource has direct Run, real changing callback source and native EOF");
            Check(!vm.RenderState.MovieState.TryGet(42,out _)&&(vm.NativeHostFlagsA5198&0x2000)==0&&startupJournal.Count>clockBefore&&vm.RandomState==rng&&raster.SourcePreparationCount==beforeDrawUploads,"actual modal EOF clears owner/control using recorded clocks, unchanged RNG and cold GPU preparation");
            File.WriteAllText(Path.Combine(output,"native-opening360-frame-budget.json"),JsonSerializer.Serialize(new{status=frameMax<=16.67?"PASS":"FAIL",frameMaxMs=frameMax,overBudget,modalPasses,frames,activeDiagnosticReadbacks=false,slowVmMs=slowVm,slowRenderMs=slowRender,slowPass,slowReason,slowPublications,stopwatchFrequency=Stopwatch.Frequency,slowMovieTicks,slowCopyTicks,slowPublishTicks,slowPositionTicks,slowYieldTicks,slowGc0,slowGc1,slowGc2,openingMovies.RunCount,openingMovies.EofCount,openingMovies.PublishedFrameCount}));
            Check(frameMax<=16.67,"actual scoped LOGO modal host/render calls meet strict frame budget");
            using(var movieBytes=new MemoryStream()){
             using(var movieWriter=new BinaryWriter(movieBytes,System.Text.Encoding.UTF8,true))openingMovieJournal!.Write(movieWriter);
             File.WriteAllBytes(Path.Combine(output,"native-opening360-movie-journal.bin"),movieBytes.ToArray());movieBytes.Position=0;
             using var movieReader=new BinaryReader(movieBytes,System.Text.Encoding.UTF8,true);var recoveredMovies=WorkspaceMovieJournal.Read(movieReader);
             Check(recoveredMovies.Count==openingMovieJournal!.Count&&movieBytes.Position==movieBytes.Length,"actual native policy/direct Run/manager journal codec preserves all typed observations");
             var replayRejected=false;try{((ISys4NativeModalMovieBank)recoveredMovies.Replay(vm,vfs)).ValidateModalBank();}catch(NotSupportedException){replayRejected=true;}
             Check(replayRejected,"canonical movie replay fails closed until full producer/source/picture state exists");
            }
            File.WriteAllText(Path.Combine(output,"native-opening360-modal.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_AUTHORED_LOGO_MODAL",resource=17458,slot=42,entryOffset=792,resumeOffset=820,modalPasses,frames,activeDiagnosticReadbacks=false,frameMaxMs=frameMax,openingMovies.LoadCount,openingMovies.RunCount,openingMovies.EofCount,openingMovies.PublishedFrameCount,payloadSha256=actualMovieHash,movieObservations=openingMovieJournal!.Count,clockObservations=startupJournal.Count,rngUnchanged=vm.RandomState==rng,activeUploadDelta=raster.SourcePreparationCount-beforeDrawUploads,scope="Actual effective LOGO20F on same prepared canonical startup VM, real muted graph/callback/EOF and parked caller. Recorded explicit synthetic fixture clock origin with observed owned wall progression only; not native acceptance save, original-process cadence/audio or production window/factory/video/gameplay proof."}));
            if(followOp){
             var logoRetired=movieCanvasPayload.Token;
             var opEntry=vm.StepFrame(250000);
             File.WriteAllText(Path.Combine(output,"native-opening361-entry-frontier.json"),JsonSerializer.Serialize(new{stop=opEntry.StopReason.ToString(),opEntry.StopOpcode,opEntry.StopByteOffset,opEntry.ResumeByteOffset,opEntry.ActiveScriptId,opEntry.FrameExecutedInstructionCount}));
             Check(opEntry.StopReason==Sys4VmStopReason.Waiting&&opEntry.StopOpcode==0x20f&&opEntry.StopByteOffset==168&&opEntry.ResumeByteOffset==196&&opEntry.ActiveScriptId==opScriptResource&&opEntry.FrameExecutedInstructionCount==8,"authored LOGO cleanup/return plus OP entry reaches next actual modal barrier");
             Check(creator.ConsumedOccurrenceCount==12&&sources.TryReadTextSource(42,out var opGeometry)&&opGeometry!=null,"OP allocates twelfth prepared ordinary lifetime");
             sources.TryReadTextSource(42,out var currentOpGeometry);var opPayload=host.RequireCurrentSourceForRead(42,currentOpGeometry!);
             Check(!ReferenceEquals(logoRetired,opPayload.Token)&&!opPayload.Token.PixelsDefined&&openingMovies.LoadCount==2,"OP starts on fresh undefined source42 without LOGO transplant");
             var opResource=unchecked((int)opScript!.Instructions.Single(i=>i.Opcode==0x20f).Argument(0).RawValue);var opHash=openingMovies.LoadedPayloadSha256(opResource,42);
             var opPasses=0;var opFrames=0;var opMax=0.0;var opOverBudget=0;var clickInjected=false;var edgePollsBefore=0;var opPublishedBefore=openingMovies.PublishedFrameCount;var opVersion=opPayload.Token.ContentVersion;var opTimer=Stopwatch.StartNew();
             while((vm.NativeHostFlagsA5198&0x2000)!=0||openingMovies.RunCount!=2||openingMovies.EofCount!=2){
              //Owned in-player device hook, at a named readiness boundary. No global input
              //or invented native pending mask: reached10B supplies this button's action.
              if(!clickInjected&&openingMovies.PublishedFrameCount>opPublishedBefore&&(vm.NativeHostFlagsA5198&0x2000)!=0&&!openingMovies.HasPendingHostWork){
               Check(deviceBindings!.MouseBinding(0)==0,"authored left button routes to native action4");edgePollsBefore=deviceBindings.EdgePollCount;deviceBindings.QueueMouseMessage(0,true);clickInjected=true;
              }
              ownedClock=6000u+unchecked((uint)sampleClock.ElapsedMilliseconds);var began=Stopwatch.GetTimestamp();var opWaiting=vm.StepFrame(250000);
              if(!openingMovies.HasPendingHostWork&&opPayload.Token.PixelsDefined){var drawClock=vm.TimerState.ObserveNativeManager();manager.CaptureManagerClock(drawClock);openingRange!.ExecuteFrame(drawClock);opFrames++;}
              var duration=(Stopwatch.GetTimestamp()-began)*1000.0/Stopwatch.Frequency;opMax=Math.Max(opMax,duration);if(duration>16.67)opOverBudget++;
              Check(opWaiting.StopReason==Sys4VmStopReason.Waiting&&opWaiting.FrameExecutedInstructionCount==0&&opWaiting.StopOpcode==0x20f&&opWaiting.StopByteOffset==168,"OP caller remains parked including cancellation/EOF final pass");opPasses++;
              if(opTimer.ElapsedMilliseconds>30000)throw new TimeoutException("Owned OP modal cancel deadline");Thread.Sleep(16);
             }
             File.WriteAllText(Path.Combine(output,"native-opening361-frame-budget.json"),JsonSerializer.Serialize(new{status=opMax<=16.67?"PASS":"FAIL",frameMaxMs=opMax,opOverBudget,opPasses,opFrames,clickInjected,deviceEdgePollDelta=deviceBindings!.EdgePollCount-edgePollsBefore,openingMovies.LoadCount,openingMovies.RunCount,openingMovies.EofCount}));
             Check(clickInjected&&deviceBindings.EdgePollCount>edgePollsBefore&&deviceBindings.QueuedMouseEdges==0&&opPayload.Token.ContentVersion>opVersion&&openingMovies.PublishedFrameCount>opPublishedBefore,"real OP callback/source and reached native consuming left-click cancellation");
             Check(opFrames>0&&opMax<=16.67&&openingMovies.LoadCount==2&&openingMovies.RunCount==2&&openingMovies.EofCount==2&&!vm.RenderState.MovieState.TryGet(42,out _)&&(vm.NativeHostFlagsA5198&0x2000)==0,"native OP cancellation/EOF clears same bank and meets scoped complete frame budget");
             var opCleanup=vm.StepFrame(4);
             Check(opCleanup.StopReason==Sys4VmStopReason.StepLimit&&opCleanup.FrameExecutedInstructionCount==4&&opCleanup.ActiveScriptId==null&&opCleanup.ResumeByteOffset==2620,"authored OP record erase/source free/101/return finishes before INIT root call; budget is research stop only");
             Check(sources.TryReadTextSource(42,out var releasedOpSource)&&releasedOpSource==null&&!sources.IsCurrent(42,currentOpGeometry!)&&!vm.RenderState.MovieState.TryGet(42,out _)&&vm.RandomState==rng&&raster.SourcePreparationCount==beforeDrawUploads,"OP cleanup retains valid bank index but removes canonical source/movie without preparation or RNG changes");
             File.WriteAllText(Path.Combine(output,"native-opening361-op.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_AUTHORED_OP_CANCEL_RETURN",opScriptResource,opResource,payloadSha256=opHash,entryOffset=168,resumeOffset=196,rootResumeOffset=2620,opPasses,opFrames,frameMaxMs=opMax,clickInjected,deviceEdgePollDelta=deviceBindings.EdgePollCount-edgePollsBefore,created=creator.ConsumedOccurrenceCount,openingMovies.LoadCount,openingMovies.RunCount,openingMovies.EofCount,openingMovies.PublishedFrameCount,activeUploadDelta=raster.SourcePreparationCount-beforeDrawUploads,rngUnchanged=vm.RandomState==rng,scope="Actual SYSTEM4 LOGO cleanup/OP entry, fresh canonical source42, owned queued button edge/native consuming input, exact StopTime seek cancellation and following EOF/cleanup/root return. Synthetic fixture clocks/window, muted graphs and research budget before INIT; no native cadence/audio/persistence/production/gameplay acceptance."}));
             if(followTitle){
              var beforeInit=vm.CaptureGlobalDataSnapshot();var expectedIntegers=beforeInit.Integers.ToDictionary(p=>p.Key,p=>p.Value);
              Check(initScript!.Instructions.Count==5&&initScript.Instructions.Take(4).All(i=>i.Opcode==0x55&&i.Argument(0).Type==3&&i.Argument(1).Type==0)&&initScript.Instructions[4].Opcode==2,"complete INIT contains only four direct global literals and explicit exit");
              foreach(var assignment in initScript.Instructions.Take(4))expectedIntegers[assignment.Argument(0).RawValue]=unchecked((int)assignment.Argument(1).RawValue);
              var enteredTitle=vm.StepFrame(7);Check(enteredTitle.StopReason==Sys4VmStopReason.StepLimit&&enteredTitle.FrameExecutedInstructionCount==7&&enteredTitle.ActiveScriptId==titleResource&&enteredTitle.ResumeByteOffset==60,"actual root INIT call/four writes/return/TITLE call completes before title body; budget is research only");
              var afterInit=vm.CaptureGlobalDataSnapshot();var expectedGlobals=new Sys4GlobalDataSnapshot(expectedIntegers,beforeInit.Floats.ToDictionary(p=>p.Key,p=>p.Value),beforeInit.Strings.ToDictionary(p=>p.Key,p=>p.Value));
              Check(GlobalDigest(afterInit)==GlobalDigest(expectedGlobals),"every global after INIT equals explicit literal patch oracle, all unrelated integer/float/string values preserved");
              Check(titleScript!.Instructions.Take(8).All(i=>i.Opcode==0x64&&i.ArgumentCount==2&&i.Argument(0).Type==9&&i.Argument(1).Type==0)&&titleScript.Instructions[8].ByteOffset==220&&titleScript.Instructions[8].Opcode==0xb4,"exact TITLE numeric array prefix ends before native audio ownership gate");
              var titlePrefix=vm.StepFrame(8);Check(titlePrefix.StopReason==Sys4VmStopReason.StepLimit&&titlePrefix.FrameExecutedInstructionCount==8&&titlePrefix.ResumeByteOffset==220&&titlePrefix.ActiveScriptId==titleResource,"all eight authored TITLE arrays execute before unresolved native audio owner; research boundary is not frame/wait");
              var titleWords=0;
              foreach(var copy in titleScript.Instructions.Take(8)){
               var arrayOffset=checked(60+(int)copy.Argument(1).RawValue*4);var length=checked((int)Sys4Header.ReadU32(titleBytes!,arrayOffset));var destination=copy.Argument(0).RawValue;
               for(var ordinal=0;ordinal<length;ordinal++){var expected=unchecked((int)Sys4Header.ReadU32(titleBytes!,arrayOffset+4+ordinal*4));Check(vm.TryGetLocalInteger(destination+(uint)ordinal,out var actual)&&actual==expected,"TITLE local array value equals independent raw DWORD oracle");titleWords++;}
              }
              Check(titleWords==36&&GlobalDigest(vm.CaptureGlobalDataSnapshot())==GlobalDigest(afterInit)&&vm.AudioState.PlayCount==0&&vm.RandomState==rng&&raster.SourcePreparationCount==beforeDrawUploads,"TITLE arrays change only authored locals, not global/audio/RNG/GPU preparation");
              File.WriteAllText(Path.Combine(output,"native-title362-prefix.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_AUTHORED_INIT_TITLE_ARRAYS",initResource,titleResource,initInstructions=5,titleInstructions=8,titleWords,frontierOpcode=0xb4,frontierOffset=220,globalSha256=GlobalDigest(afterInit),rngUnchanged=vm.RandomState==rng,activeUploadDelta=raster.SourcePreparationCount-beforeDrawUploads,scope="Same canonical startup VM executes effective root INIT and TITLE numeric prefix after real LOGO/OP. Independent explicit global literal patch and raw DWORD array oracle. Synthetic clock/window and muted media remain scoped; audio/BGM/native title presentation/cache/full boot/persistence/factory/native gameplay acceptance open."}));
              if(startupSound!=null){
               var seEntry=vfs.ResolveNumeric(0x3443).LogicalId;var playsBefore=vm.AudioState.PlayCount;
               var seLoad=vm.StepFrame(1);
               Check(seLoad.StopReason==Sys4VmStopReason.StepLimit&&seLoad.ResumeByteOffset==240&&startupSound.Se.ReadIdentity(1)==0x3443&&startupSound.Protocol.ReadKnownChannel(1)!=null&&startupSound.Protocol.Query(1)==0&&vm.AudioState.PlayCount==playsBefore+1,"authored TITLE B4 loads SE0x3443 on channel1 through native SE without start");
               var bgm=vm.StepFrame(3);
               Check(bgm.StopReason==Sys4VmStopReason.StepLimit&&bgm.ResumeByteOffset==292&&startupSound.Pcm.LastStartResult==1&&startupSound.Pcm.IsPlaying()&&startupSound.Protocol.Query(11)==1&&vm.AudioState.BgmSoundId==36,"authored TITLE B9(36) force-plays selected PCM backend on channel11");
               var device11=startupSound.Bank.ReadDevice(11)??throw new InvalidOperationException("channel11 device");
               Check(device11.DiagnosticVolume(out var muted11)==0&&muted11==-10000,"diagnostic mute holds physical channel11");
               // Research frontier: single steps until the first fail-closed owner.
               var path=new List<int>();Sys4VmTrace frontier=bgm;string? frontierRejection=null;
               for(var n=0;n<100000&&frontierRejection==null;n++){
                try{frontier=vm.StepFrame(1);}catch(NotSupportedException e){frontierRejection=e.Message;break;}
                if(frontier.StopReason!=Sys4VmStopReason.StepLimit||frontier.FrameExecutedInstructionCount!=1)break;
                path.Add(frontier.ResumeByteOffset);
               }
               if(prepareTitleImages){
                // Authored label_819 images, label_836 draws and label_8F1 fades execute to the 0x21C graphics wait.
                var titleImage17747=imageFacts.Select(f=>JsonSerializer.SerializeToElement(f)).Single(f=>f.GetProperty("resource").GetInt32()==17747).GetProperty("pixelSha256").GetString();
                Check(frontierRejection==null&&frontier.StopReason==Sys4VmStopReason.Waiting&&frontier.StopOpcode==0x21c&&frontier.StopByteOffset==9936&&frontier.ResumeByteOffset==9940&&frontier.ActiveScriptId==titleResource&&path.Count==39&&path[0]==8352&&path[4]==8464&&path[5]==304&&path[18]==9212&&path[19]==316&&path[38]==9936,"prepared TITLE images/draws/fades reach authored 0x21C graphics wait through exact label_819/836/8F1 path");
                Check((vm.NativeHostFlagsA5198&0x400)!=0&&manager.PendingB57C==1,"0x21C owns pending authored fades");
                // Explicit synthetic owned manager clock at authored fade boundaries (record1 0..500; records10..25 500+300).
                var titleSamples=new List<object>();var fadeWait=frontier;var titleBase=ownedClock;var pixelsAt=new Dictionary<uint,string>();captureOpeningFrames=true;
                foreach(var elapsed in new uint[]{0,1,250,499,500,501,650,799,800}){
                 ownedClock=titleBase+elapsed;var drawClock=vm.TimerState.ObserveNativeManager();
                 manager.CaptureManagerClock(drawClock);Check(openingRange!.ExecuteFrame(drawClock),"same canonical manager executes TITLE fade frame");openingTargets!.SelectCurrent(-1);
                 fadeWait=vm.StepFrame(1);var done=elapsed>=800;
                 Check(fadeWait.FrameExecutedInstructionCount==0&&fadeWait.StopOpcode==0x21c&&fadeWait.StopByteOffset==9936&&fadeWait.StopReason==(done?Sys4VmStopReason.StepLimit:Sys4VmStopReason.Waiting)&&manager.PendingB57C==(done?0:1)&&((vm.NativeHostFlagsA5198&0x400)!=0)==!done,"TITLE wait polls without instructions and retires exactly at authored800ms");
                 pixelsAt[elapsed]=Convert.ToHexString(SHA256.HashData(openingPresentedPixels));
                 titleSamples.Add(new{elapsed,drawClock,pending=manager.PendingB57C,pixelSha256=pixelsAt[elapsed]});
                }
                Check(pixelsAt[500]==titleImage17747&&pixelsAt[501]==pixelsAt[500]&&pixelsAt[0]==pixelsAt[1]&&pixelsAt[250]!=pixelsAt[0]&&pixelsAt[650]!=pixelsAt[500]&&pixelsAt[800]!=pixelsAt[799],"presented TITLE at500ms equals independent prepared image17747 pixels;fades progress at authored intermediate clocks");
                // Continue authored label_44: B4 SE ch2, callbacks, input poll, to idle sleep.
                path.Clear();frontier=fadeWait;
                for(var n=0;n<1000;n++){frontier=vm.StepFrame(1);Check(frontier.StopReason==Sys4VmStopReason.StepLimit&&frontier.FrameExecutedInstructionCount==1,"post-wait TITLE single steps");path.Add(frontier.ResumeByteOffset);if(frontier.ResumeByteOffset==1052)break;}
                Check(path.Count==34&&path[0]==328&&path[33]==1052&&titleScript.Instructions.Single(i=>i.ByteOffset==1052).Opcode==0xc8&&startupSound.Se.ReadIdentity(2)==0x3443&&startupSound.Protocol.ReadKnownChannel(2)!=null,"label_44 loads SE0x3443 ch2, registers callbacks and reaches authored idle sleep(1)");
                // Idle TITLE: real native short sleeps (production worker semantics) and explicit synthetic16ms manager frames.
                var idle=new List<object>();titleShortSleeps=true;var dispatchBefore=vm.TimerState.CallbackDispatchCount;string? idleHash=null;var callbackPasses=new List<int>();var titleMax=0.0;var titleSleepMax=0.0;var titleEvidenceMax=0.0;var titlePass=new List<object>();
                for(var pass=0;pass<24;pass++){
                 var began=Stopwatch.GetTimestamp();var sleptBefore=titleSleepTicks;var readBefore=presentReadTicks;var presentBefore=presentTicks;var dispatched=vm.TimerState.CallbackDispatchCount;var step=vm.StepFrame(250000);var callback=vm.TimerState.CallbackDispatchCount-dispatched;var stepped=Stopwatch.GetTimestamp();
                 ownedClock+=16;var drawClock=vm.TimerState.ObserveNativeManager();manager.CaptureManagerClock(drawClock);Check(openingRange!.ExecuteFrame(drawClock),"TITLE idle manager frame");openingTargets!.SelectCurrent(-1);var managed=Stopwatch.GetTimestamp();
                 // Budget is port processing; the authored sleep(1) is a native wait (Windows timer granularity) and the probe-owned
                 // evidence readback raster.Read(1) in the present callback is instrumentation;both are timed separately.
                 var slept=(titleSleepTicks-sleptBefore)*1000.0/Stopwatch.Frequency;var evidenceRead=(presentReadTicks-readBefore)*1000.0/Stopwatch.Frequency;var ms=(Stopwatch.GetTimestamp()-began)*1000.0/Stopwatch.Frequency-slept-evidenceRead;titleMax=Math.Max(titleMax,ms);titleEvidenceMax=Math.Max(titleEvidenceMax,evidenceRead);titleSleepMax=Math.Max(titleSleepMax,slept);titlePass.Add(new{pass,ms,slept,vmMs=(stepped-began)*1000.0/Stopwatch.Frequency-slept,managerMs=(managed-stepped)*1000.0/Stopwatch.Frequency,evidenceReadMs=(presentReadTicks-readBefore)*1000.0/Stopwatch.Frequency,presentMs=(presentTicks-presentBefore)*1000.0/Stopwatch.Frequency,gen0=GC.CollectionCount(0),gen2=GC.CollectionCount(2)});
                 Check(step.StopReason==Sys4VmStopReason.StepLimit&&step.StopOpcode==0xc8&&step.StopByteOffset==1052&&step.ResumeByteOffset==1064&&step.StopLabel=="native-short-sleep-completed"&&titleShortSleepCount==pass+1,"every idle pass ends at authored sleep(1) after one real native short sleep");
                 Check(callback is 0 or 1&&(pass==0?step.FrameExecutedInstructionCount==1:callback==0?step.FrameExecutedInstructionCount==14:step.FrameExecutedInstructionCount>14),"idle poll is exactly the authored14-instruction loop unless the 50ms callback dispatches");
                 if(callback==1)callbackPasses.Add(pass);
                 var hash=Convert.ToHexString(SHA256.HashData(openingPresentedPixels));
                 if(callbackPasses.Count==0)Check(hash==pixelsAt[800],"idle frames before first callback keep final fade pixels");
                 else if(callback==0)Check(hash==idleHash,"idle frames between callbacks are stable");
                 idleHash=hash;
                 idle.Add(new{pass,step.FrameExecutedInstructionCount,callback,drawClock,pixelSha256=hash});
                }
                captureOpeningFrames=false;titleShortSleeps=false;
                Check(callbackPasses.Count>=4&&callbackPasses.Zip(callbackPasses.Skip(1),(x,y)=>y-x).All(d=>d==4),"50ms authored callback dispatches every fourth synthetic16ms pass");
                Check(startupSound.Diagnostics.Count==0,"TITLE idle no Sound diagnostics");Check(startupSound.Attenuations.Select(x=>(x.Channel,x.Attenuation)).SequenceEqual(new[]{(1,0),(11,0),(2,0)}),"base attenuation requests only");Check(startupSound.Protocol.Query(11)==1,"BGM channel11 keeps playing");Check(vm.RandomState==rng,"RNG unchanged");File.WriteAllText(Path.Combine(output,"native-title364-frame-budget.json"),JsonSerializer.Serialize(new{status=titleMax<=16.67?"PASS":"FAIL",frameMaxMs=titleMax,sleepMaxMs=titleSleepMax,passes=24,perPass=titlePass,evidenceReadMaxMs=titleEvidenceMax,measure="port processing per idle pass excluding the authored real sleep(1) and the probe-owned evidence readback of target1"}));Check(titleMax<=16.67,"TITLE idle processing meets frame budget");
                File.WriteAllText(Path.Combine(output,"native-title364-menu.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_TITLE_MENU_IDLE",waitOffset=9936,fadeSamples=titleSamples,image17747PixelSha256=titleImage17747,postWaitSteps=path.Count,idleOffset=1052,idle,callbackPasses,shortSleeps=titleShortSleepCount,callbacks=vm.TimerState.CallbackDispatchCount-dispatchBefore,attenuations=startupSound.Attenuations.Select(x=>new[]{x.Channel,x.Attenuation}).ToArray(),diagnostics=startupSound.Diagnostics.ToArray(),images=imageFacts.Count,rngUnchanged=vm.RandomState==rng}));
                // Authored New Game selection through the in-player device snapshot (never global input).
                // Point: centre of item0 from the authored hit arrays (local24 insets,local0C rects,local00/06 offsets) under the 0x12E geometry.
                int L(uint i)=>vm.TryGetLocalInteger(i,out var v)?v:throw new InvalidOperationException("TITLE local"+i.ToString("X")+" unset");
                var titleLocals=Enumerable.Range(0,0x48).Where(i=>vm.TryGetLocalInteger((uint)i,out _)).ToDictionary(i=>i.ToString("X2"),i=>L((uint)i));File.WriteAllText(Path.Combine(output,"native-title499-locals.json"),JsonSerializer.Serialize(titleLocals));
                // Authored TITLE never writes the 0x12E inset block local24..27;the VM reads unset locals as zero (ValueOrZero).
                Check(Enumerable.Range(0x24,4).All(i=>!vm.TryGetLocalInteger((uint)i,out _)),"authored inset block local24..27 is unwritten");
                var hitArrays=Enumerable.Range(0,0x28).Select(i=>i>=0x24?0:L((uint)i)).ToArray();
                int selectX=hitArrays[0]+((hitArrays[0x0C]-hitArrays[0x25])+(hitArrays[0x0D]-hitArrays[0x24]))/2,selectY=hitArrays[6]+((hitArrays[0x0E]-hitArrays[0x27])+(hitArrays[0x0F]-hitArrays[0x26]))/2;
                bool Inside(int i)=>selectX-hitArrays[i]>=hitArrays[0x0C+4*i]-hitArrays[0x25]&&selectX-hitArrays[i]<=hitArrays[0x0D+4*i]-hitArrays[0x24]&&selectY-hitArrays[6+i]>=hitArrays[0x0E+4*i]-hitArrays[0x27]&&selectY-hitArrays[6+i]<=hitArrays[0x0F+4*i]-hitArrays[0x26];
                Check(Inside(0)&&!Enumerable.Range(1,5).Any(Inside),"selection point lies only inside authored item0 (never protected item2)");
                var selection=new List<object>();titleShortSleeps=true;captureOpeningFrames=true;
                Sys4VmTrace SelectPass(string phase){
                 var dispatched=vm.TimerState.CallbackDispatchCount;var step=vm.StepFrame(250000);var callback=vm.TimerState.CallbackDispatchCount-dispatched;
                 selection.Add(new{phase,step.FrameExecutedInstructionCount,callback,stop=step.StopReason.ToString(),step.StopOpcode,step.StopByteOffset,step.ResumeByteOffset,step.StopLabel,step.ActiveScriptName,step.ExternalScriptDepth,local31=L(0x31),local33=L(0x33),local35=L(0x35),local36=L(0x36),progress=vm.EntryControlState.Progress});
                 ownedClock+=16;var drawClock=vm.TimerState.ObserveNativeManager();manager.CaptureManagerClock(drawClock);Check(openingRange!.ExecuteFrame(drawClock),"TITLE selection manager frame");openingTargets!.SelectCurrent(-1);
                 return step;}
                Sys4VmTrace UntilCallback(string phase){for(var n=0;n<8;n++){var d=vm.TimerState.CallbackDispatchCount;var s=SelectPass(phase);if(vm.TimerState.CallbackDispatchCount!=d)return s;}throw new InvalidOperationException("TITLE callback not dispatched:"+phase);}
                vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,selectX,selectY));
                UntilCallback("hover");
                Check(L(0x31)==0&&L(0x32)==0&&L(0x33)==0&&L(0x35)==0&&L(0x39)==selectX&&L(0x3A)==selectY,"hover callback hit-tests authored item0");
                vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,true,false,false,selectX,selectY));
                UntilCallback("press");
                Check((L(0x35)&1)==1&&L(0x31)==0,"press callback latches local35 bit0");
                vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,selectX,selectY));
                var releaseAttenuations=startupSound.Attenuations.Count;var releaseTrace=new List<int[]>();Action<Sys4VmInstructionEvent> traceRelease=e=>releaseTrace.Add(new[]{(int)e.Instruction.ByteOffset,(int)e.Instruction.Opcode});vm.BeforeInstruction+=traceRelease;
                Sys4VmTrace? release=null;for(var n=0;n<8&&release==null;n++){var d=vm.TimerState.CallbackDispatchCount;var s=vm.StepFrame(250000);if(vm.TimerState.CallbackDispatchCount!=d||s.StopReason!=Sys4VmStopReason.StepLimit)release=s;else{ownedClock+=16;var dc=vm.TimerState.ObserveNativeManager();manager.CaptureManagerClock(dc);Check(openingRange!.ExecuteFrame(dc),"TITLE release-wait manager frame");openingTargets!.SelectCurrent(-1);}}
                vm.BeforeInstruction-=traceRelease;File.WriteAllText(Path.Combine(output,"native-title499-release-trace.json"),JsonSerializer.Serialize(releaseTrace));
                Check(release!=null,"release callback dispatched");
                // Authored release:label_327 item0 -> B4(17648,ch1),B5(1),call-script17738;GAMESTART prologue captures the presented TITLE into created kind2 target1 (0x20C),
                // renders its own records into created target2,selects the backbuffer and reaches the native0x25(1,2,30) crossfade,which canonical presentation rejects (not modelled).
                var gsOps=releaseTrace.SkipWhile(t=>t[0]!=0xDA8).Where(t=>t[1] is 0x1f8 or 0x1f9 or 0x1fa or 0x20c or 0x20d or 0x20e or 0x25 or 0x1f6 or 0x23d).Select(t=>t[0]).ToArray();
                File.WriteAllText(Path.Combine(output,"native-gamestart500-gsops.json"),JsonSerializer.Serialize(gsOps));
                Check(gsOps.SequenceEqual(new[]{0x96C,0x990,0x99C,0x9A0,0x9C0,0x9CC,0x9D0,0x4C10,0xA30,0xA54,0xA60,0xA64,0xABC,0xAC8}),"GAMESTART authored prologue presentation order to native0x25");
                var transition=vm.NativeTargetTransition!;
                var setup=new{stop=release!.StopReason.ToString(),release.StopOpcode,release.StopByteOffset,release.StopLabel,release.ActiveScriptName,release.ExternalScriptDepth,flags=vm.NativeHostFlagsA5198,progress=vm.EntryControlState.Progress,transition.Source1FC0,transition.Destination1FC4,transition.Step2028,transition.Alpha1FB8,transition.FrameCount,interval=transition.Timer.Duration,reports=transitionReports.ToArray()};
                File.WriteAllText(Path.Combine(output,"native-gamestart500-setup.json"),JsonSerializer.Serialize(setup));
                var target1=new byte[1024*576*4];var target2=new byte[1024*576*4];raster.Read(gameStartTargetKeys[0],target1);raster.Read(gameStartTargetKeys[1],target2);
                var target1Sha=Convert.ToHexString(SHA256.HashData(target1));var target2Sha=Convert.ToHexString(SHA256.HashData(target2));var presentedSha=Convert.ToHexString(SHA256.HashData(openingPresentedPixels));
                Check(target1Sha==idleHash&&presentedSha==idleHash&&target2Sha!=idleHash,"0x20C captured the presented TITLE into target1 exactly;target2 holds a distinct GAMESTART scene;presentation unchanged before0x25");
                Check(startupSound.Se.ReadIdentity(1)==17648&&startupSound.Attenuations.Select(x=>(x.Channel,x.Attenuation)).SequenceEqual(new[]{(1,0),(11,0),(2,0),(1,0)})&&startupSound.Diagnostics.Count==0&&startupSound.Protocol.Query(11)==1&&vm.RandomState==rng,"item0 loads SE17648 ch1;BGM ch11 playing;no diagnostics;RNG unchanged");
                // Native0x25 pump passes (00411A40@00412445) then GAMESTART continuation to its first idle wait.
                var transitionFrames=new List<object>();var continuation=new List<object>();var contTrace=new List<int[]>();Action<Sys4VmInstructionEvent> traceCont=e=>contTrace.Add(new[]{(int)e.Instruction.ByteOffset,(int)e.Instruction.Opcode});
                var transitionBase=ownedClock;var drawnAlphas=new List<int>();
var deviationMax=new int[4];var idleLoop=true;var idleCallbacks=new List<int>();
                string? contError=null;var frameGate=new Sys4NativeFrameRenderGate(manager,vm.RenderState);var gated=new List<int[]>();
                // 00411A40@00411E7C gate (copy interlock and new movie picture are absent:no movie/copy owners on this path).
                void GatedFrame(string why){ownedClock+=16;var dc=vm.TimerState.ObserveNativeManager();var drew=frameGate.ExecuteCapturedFrame(openingRange!,dc,1,0,vm.SceneControlState.NativeField9D73C,vm.NativeHostFlagsA5198,vm.NativeHostField635D8,false,false,out var prepared,out var requested);Check(drew==requested,why);gated.Add(new[]{prepared?1:0,requested?1:0,manager.DirtyB574==0?0:1});openingTargets!.SelectCurrent(-1);}
                try{
                 for(var n=0;n<400&&(vm.NativeHostFlagsA5198&8)!=0;n++){
                  var framesBefore=transition.FrameCount;var step=vm.StepFrame(250000);var presented=Convert.ToHexString(SHA256.HashData(openingPresentedPixels));
                  // Independent blend oracle: source opaque, destination at the drawn alpha (ideal real-valued blend per byte).
                  int[]? deviation=null;int? drawnAlpha=null;
                  if(transition.FrameCount==framesBefore+1&&(vm.NativeHostFlagsA5198&8)!=0)
                  {
                   var a=Math.Min(transition.Alpha1FB8-transition.Step2028,0xFF);drawnAlpha=a;deviation=new int[4];
                   for(var b=0;b<openingPresentedPixels.Length;b++){var ideal=(target1[b]*(255.0-a)+target2[b]*(double)a)/255.0;var dv=(int)Math.Ceiling(Math.Abs(openingPresentedPixels[b]-ideal)-1e-9);if(dv>deviation[b&3])deviation[b&3]=dv;}
                   drawnAlphas.Add(a);for(var c=0;c<4;c++)deviationMax[c]=Math.Max(deviationMax[c],deviation[c]);
                  }
                  transitionFrames.Add(new{n,drawnAlpha,deviation,stop=step.StopReason.ToString(),step.StopOpcode,step.StopByteOffset,step.StopLabel,step.FrameExecutedInstructionCount,alpha=transition.Alpha1FB8,frames=transition.FrameCount,lateness=transition.Timer.Lateness,clock=unchecked(ownedClock-transitionBase),presented});
                  if(step.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit))throw new InvalidOperationException("transition pass stop "+step.StopReason+":"+step.StopLabel);
                  GatedFrame("GAMESTART transition manager frame");}
                 vm.BeforeInstruction+=traceCont;
                 for(var n=0;n<64;n++){
                  var step=vm.StepFrame(250000);
                  idleLoop&=step.StopReason==Sys4VmStopReason.StepLimit&&step.StopOpcode==0xc8&&step.StopByteOffset==0xC34&&step.StopLabel=="native-short-sleep-completed"&&step.ActiveScriptName=="GAMESTART.BIN"&&vm.NativeHostFlagsA5198==0&&(step.FrameExecutedInstructionCount==7||n%4==0);
                  if(step.FrameExecutedInstructionCount>7)idleCallbacks.Add(n);
                  continuation.Add(new{n,stop=step.StopReason.ToString(),step.StopOpcode,step.StopByteOffset,step.ResumeByteOffset,step.StopLabel,step.ActiveScriptName,step.FrameExecutedInstructionCount,flags=vm.NativeHostFlagsA5198});
                  if(step.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit)){contError=step.StopReason+"@"+step.StopByteOffset.ToString("X")+":"+step.StopLabel;break;}
                  GatedFrame("GAMESTART manager frame");}
                }catch(Exception e){contError=e.GetType().Name+":"+e.Message;}
                vm.BeforeInstruction-=traceCont;
                var finalPresented=Convert.ToHexString(SHA256.HashData(openingPresentedPixels));
                Check(release!.StopReason==Sys4VmStopReason.Waiting&&release.StopLabel=="native-transition-requested"&&release.StopOpcode==0x25&&release.StopByteOffset==0xAC8&&release.ActiveScriptName=="GAMESTART.BIN"&&release.ExternalScriptDepth==2,"GAMESTART native0x25(1,2,30)@0xAC8 sets flag8 and blocks the next instruction");
                Check(transition.Source1FC0==1&&transition.Destination1FC4==2&&transition.Step2028==16&&transition.Timer.Duration==30&&transitionReports.Count==0,"0041AE80 duration30:interval30,step16,targets1->2 equal dims");
                Check(contError==null,"transition and GAMESTART continuation without fail-closed stop:"+contError);
                Check(drawnAlphas.SequenceEqual(Enumerable.Range(0,15).Select(k=>1+16*k))&&transition.Alpha1FB8==257&&transition.FrameCount==18&&(vm.NativeHostFlagsA5198&8)==0,"0043B180 cross-fade frames alpha1..225 presented, alpha241 overdrawn by completion in the same pump, 18 transition presents");
                Check(deviationMax[0]<=1&&deviationMax[1]<=1&&deviationMax[2]<=1&&deviationMax[3]==0,"cross-fade pixels within 8-bit quantization of the independent target1/target2 blend");
                Check(finalPresented==target2Sha&&gated.All(g=>g[0]==0&&g[1]==0)&&vm.SceneControlState.NativeField9D73C==0,"completion presents target2 exactly;00411E7C gate (view9D73C=0,no0x2400) never runs the manager during transition/idle");
                Check(idleLoop&&idleCallbacks.Count==16&&idleCallbacks.Zip(idleCallbacks.Skip(1),(x,y)=>y-x).All(d=>d==4),"GAMESTART idle sleep(1)@0xC34 loop with the 50ms callback every fourth pass");
                Check(startupSound.Diagnostics.Count==0&&startupSound.Protocol.Query(11)==1&&vm.RandomState==rng,"no Sound diagnostics;BGM ch11 playing;RNG unchanged");
                File.WriteAllText(Path.Combine(output,"native-gamestart500-transition.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_GAMESTART_TRANSITION_TO_IDLE",drawnAlphas,deviationMax,idleCallbacks,transitionFrames,continuation,gated,view9D73C=vm.SceneControlState.NativeField9D73C,contError,contTrace,reports=transitionReports.ToArray(),finalPresented,target2Sha,diagnostics=startupSound.Diagnostics.ToArray(),rngUnchanged=vm.RandomState==rng}));
                titleShortSleeps=false;captureOpeningFrames=false;
                File.WriteAllText(Path.Combine(output,"native-title499-selection.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_TITLE_NEW_GAME_TO_GAMESTART_0x25_SETUP",selectX,selectY,hitArrays,selection,releaseStop=release.StopReason.ToString(),releaseLabel=release.StopLabel,release.StopOpcode,release.StopByteOffset,release.FrameExecutedInstructionCount,gsOps,target1Sha,target2Sha,presentedSha,titleIdleSha=idleHash,se1=startupSound.Se.ReadIdentity(1),se2=startupSound.Se.ReadIdentity(2),bgm11=startupSound.Protocol.Query(11),attenuations=startupSound.Attenuations.Select(x=>new[]{x.Channel,x.Attenuation}).ToArray(),releaseAttenuations,diagnostics=startupSound.Diagnostics.ToArray(),rngUnchanged=vm.RandomState==rng}));
                // GAMESTART menu (label_424 mouse_callback(50,label_304)):authored 0x12E hit arrays local1..4 insets,local5 rects,local195/1F9 offsets,count local0;
                // item0=Start (B4(17648,1),B5(1),local3F4=1),never ROOM/protected entries. Input only through Sys4InputSnapshot.
                int Z(uint i)=>vm.TryGetLocalInteger(i,out var v)?v:0;
                var gsUnsetInsets=Enumerable.Range(1,4).Where(i=>!vm.TryGetLocalInteger((uint)i,out _)).ToArray();
                var gsCount=L(0);Check(gsCount==37,"GAMESTART authors37 menu hit items");
                int[] gIns={Z(1),Z(2),Z(3),Z(4)};int GR(int i)=>L((uint)(5+i));int GX(int i)=>L((uint)(0x195+i));int GY(int i)=>L((uint)(0x1F9+i));
                int gsX=GX(0)+((GR(0)-gIns[1])+(GR(1)-gIns[0]))/2,gsY=GY(0)+((GR(2)-gIns[3])+(GR(3)-gIns[2]))/2;
                bool GInside(int i)=>gsX-GX(i)>=GR(4*i)-gIns[1]&&gsX-GX(i)<=GR(4*i+1)-gIns[0]&&gsY-GY(i)>=GR(4*i+2)-gIns[3]&&gsY-GY(i)<=GR(4*i+3)-gIns[2];
                Check(GInside(0)&&!Enumerable.Range(1,gsCount-1).Any(GInside),"GAMESTART point lies only inside authored item0 (Start)");
                var gsHit=new{insets=gIns,unsetInsets=gsUnsetInsets,rects=Enumerable.Range(0,4*gsCount).Select(GR).ToArray(),xoff=Enumerable.Range(0,gsCount).Select(GX).ToArray(),yoff=Enumerable.Range(0,gsCount).Select(GY).ToArray()};
                var gsSelection=new List<object>();string? gsError=null;var gsLastDepth=-1;Sys4VmTrace? fadeRequest=null;var gsTrace=new List<int[]>();var gsIns=new List<Sys4Instruction>();object? reset71=null;object? advAt6F=null;bool callbackAt71=false;int[]? hoverAt71=null;object? q223=null;object? q21c=null;var deferredAt=-1;uint deferredFlags=0;var gsTb=new List<uint>();var gsImmediate=new List<bool>();var postUnits=new Dictionary<int,int>();
                static int UnitCount(string t){var raw=Sys4TextEncoding.ShiftJis.GetBytes(t);var c=0;for(var q=0;q<raw.Length&&raw[q]!=0;q++){if(raw[q]>=0x80&&!(raw[q]>=0xA0&&raw[q]<=0xDF))q++;c++;}return c;}
                Action<Sys4VmInstructionEvent> traceGs=e=>{
                 // First instruction after the 0x21C graphics wait released:the queued type0 fallback composite has completed into the re-created slot51.
                 if(gsIns.Count>0&&gsIns[^1].Opcode==0x21c&&q223!=null&&q21c==null&&openingTargets!.TryReadCurrentPhysicalKey(51,out var k51)){
                  byte[] Px(ulong k){var px=new byte[1024*576*4];raster.Read(k,px);return px;}var p51=Px(k51);var p36=Px(70036);var p37=Px(70037);
                  int[] D(byte[] x,byte[] y){var d=new int[4];for(var q=0;q<x.Length;q++)if(x[q]!=y[q])d[q&3]++;return d;}
                  q21c=new{at=gsIns[^1].ByteOffset,next=e.Instruction.ByteOffset,k51,commands=queue.OrderedCommands.Select(c=>new[]{c.Key,c.Start4,c.Delay8,c.DurationC,c.Surface10}).ToArray(),
                   hash51=Convert.ToHexString(SHA256.HashData(p51)),hash36=Convert.ToHexString(SHA256.HashData(p36)),hash37=Convert.ToHexString(SHA256.HashData(p37)),diff37=D(p51,p37),diff36=D(p51,p36)};}
                 if(gsIns.Count>0&&gsIns[^1].Opcode==0x223&&q223==null){sources.TryReadTextSource(51,out var g51);sources.TryReadCreatedFlag728(51,out var c51);sources.TryReadResourceIdentity(51,out var r51);
                  q223=new{at=gsIns[^1].ByteOffset,commands=queue.OrderedCommands.Select(c=>new[]{c.Key,c.Start4,c.Delay8,c.DurationC,c.Surface10,c.FirstA14,c.FirstB18,c.CountA1C,c.CountB20}).ToArray(),dirty=manager.DirtyB574,slot51=g51==null?null:new[]{g51.Width,g51.Height,g51.NativeKind418},created51=c51,resource51=r51,
                   kind36=sources.TryReadTextSource(36,out var g36)&&g36!=null?g36.NativeKind418:-1};}
                 if(gsIns.Count>0&&gsIns[^1].Opcode==0x6e&&advText!=null){var lay=owner.Require(vm.TextState.NativeField71F2C);if(lay.RetainedCount>0)postUnits[gsIns.Count-1]=UnitCount(lay.Retained(lay.RetainedCount-1).Text);}
                 gsTrace.Add(new[]{(int)e.Instruction.ByteOffset,(int)e.Instruction.Opcode});gsIns.Add(e.Instruction);gsTb.Add(e.TbState);
                 gsImmediate.Add(advText!=null&&(advText.MessageSpeed14E98==0||(vm.NativeHostFlagsA5198&0x08000000u)!=0));if(e.Instruction.Opcode==0x6f&&advAt6F==null&&advText!=null){var l1=owner.Require(1);advAt6F=new{glyphs=Enumerable.Range(0,l1.GlyphCount).Select(k=>l1.Glyph(k).ToArray()).ToArray(),retained=Enumerable.Range(0,l1.RetainedCount).Select(k=>{var r=l1.Retained(k);return new{r.Flags,r.Left,r.Top,r.Right,r.Bottom,textLength=r.Text.Length};}).ToArray(),l1C=l1.Word(0x1c),l20=l1.Word(0x20),l0C=l1.Word(0xc),l10=l1.Word(0x10),l68=l1.Word(0x68),l84=l1.Word(0x84),advText.RevealedRecords,advText.SameNodeRebuilds,font=startupFont!.CurrentNode,size=vm.TextState.FontSize,effect=vm.TextState.NativeField55C,vm.TextState.PrimaryColorBgr,vm.TextState.SecondaryColorBgr,vm.TextState.LayoutFirst,vm.TextState.LayoutSecond,flags=vm.TbState};}if(e.Instruction.Opcode==0x71&&reset71==null){callbackAt71=vm.NativeHostCallbackActive;reset71=new{owner.FreshBlockOwnership,vm.TextState.ReadTextSkipEnabled,vm.NativeHostCallbackActive,owner.BlockResetCount};hoverAt71=new[]{Z(0x3F5),Z(0x3ED),Z(0x3EE),Z(0x3F4),Z(0x3F3)};}};
                Sys4VmTrace GsPass(string phase){
                 var d=vm.TimerState.CallbackDispatchCount;var step=vm.StepFrame(250000);gsLastDepth=step.ExternalScriptDepth;
                 if(phase!="continuation")gsSelection.Add(new{phase,step.ExternalScriptDepth,step.FrameExecutedInstructionCount,callback=vm.TimerState.CallbackDispatchCount-d,stop=step.StopReason.ToString(),step.StopOpcode,step.StopByteOffset,step.ResumeByteOffset,step.StopLabel,step.ActiveScriptName,l3F1=Z(0x3F1),l3F2=Z(0x3F2),l3F4=Z(0x3F4),l3F5=Z(0x3F5),l3F7=Z(0x3F7),progress=vm.EntryControlState.Progress});
                 if(step.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit))throw new InvalidOperationException("GAMESTART stop "+step.StopReason+"@"+step.ActiveScriptName+":"+step.StopByteOffset.ToString("X")+":"+step.StopLabel);
                 GatedFrame("GAMESTART selection manager frame");return step;}
                Sys4VmTrace GsUntilCallback(string phase){for(var n=0;n<8;n++){var d=vm.TimerState.CallbackDispatchCount;var s=GsPass(phase);if(vm.TimerState.CallbackDispatchCount!=d)return s;}throw new InvalidOperationException("GAMESTART callback not dispatched:"+phase);}
                var fadeDetail=new List<object>();var fadeFrames=new List<object>();var fadeAlphas=new List<int>();var fadeDeviation=new int[4];var gsCont=new List<object>();var rubyAt=new List<object>();var lineAt=new List<object>();var stripeAt=new List<object>();var msgWaits=new List<object>();var msgClicks=new List<object>();var clickPasses=new List<int>();uint[]? caretRecord=null;int[]? caretLayout=null;int[]? caretPen=null;int caretFollow=-1,caretFrame=-1;byte[]? fadeSource=null;string? fadeSourceSha=null;var fade=vm.NativeTargetTransition!;
                var seBefore=startupSound.Attenuations.Count;bool hoverOk=false,pressOk=false,releaseOk=false;int[]? target20During=null;
                var gsFontBefore=new{startupFont!.CurrentNode,startupFont.RebuildGeneration};
                titleShortSleeps=true;captureOpeningFrames=true; //Present readback for the Start fade oracle;GAMESTART idle sleep(1)@0xC34 after the hover routine returns (same real native short sleep host).
                vm.BeforeInstruction+=traceGs;
                try{
                 vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,gsX,gsY));
                 GsUntilCallback("hover");hoverOk=Z(0x3F5)==0&&Z(0x3ED)==gsX&&Z(0x3EE)==gsY&&Z(0x3F4)==0;
                 vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,true,false,false,gsX,gsY));
                 GsUntilCallback("press");pressOk=(Z(0x3F2)&1)==1&&Z(0x3F4)==0;
                 vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,gsX,gsY));
                 for(var n=0;n<16&&fadeRequest==null;n++){var s=GsPass("release");if(s.StopLabel=="native-transition-requested")fadeRequest=s;}
                 releaseOk=fadeRequest!=null&&Z(0x3F4)==1&&Z(0x3F7)==0;
                 if(fadeRequest!=null){
                  fadeSource=new byte[1024*576*4];raster.Read(gameStartTargetKeys[2],fadeSource);fadeSourceSha=Convert.ToHexString(SHA256.HashData(fadeSource));
                  target20During=sources.TryReadMetrics(Sys4NativeTargetTransition.FadeTarget,out var fw,out var fh)?new[]{fw,fh}:null;
                  for(var n=0;n<400&&(vm.NativeHostFlagsA5198&8)!=0;n++){
                   var framesBefore=fade.FrameCount;var step=vm.StepFrame(250000);
                   int? drawnAlpha=null;
                   if(fade.FrameCount==framesBefore+1&&(vm.NativeHostFlagsA5198&8)!=0){
                    var a=Math.Min(fade.Alpha1FB8-fade.Step2028,0xFF);drawnAlpha=a;fadeAlphas.Add(a);
                    // Independent oracle:source target1 opaque,then the 0047F960 white (FFFFFFFF) scratch source at alpha a.
                    var frameDev=new int[4];var worst=-1;for(var b=0;b<openingPresentedPixels.Length;b++){var ideal=(fadeSource[b]*(255.0-a)+255.0*a)/255.0;var dv=(int)Math.Ceiling(Math.Abs(openingPresentedPixels[b]-ideal)-1e-9);if(dv>frameDev[b&3]){frameDev[b&3]=dv;if((b&3)==0)worst=b;}if(dv>fadeDeviation[b&3])fadeDeviation[b&3]=dv;}
                    fadeDetail.Add(new{a,frameDev,worst,src=worst<0?null:fadeSource.Skip(worst&~3).Take(4).ToArray(),got=worst<0?null:openingPresentedPixels.Skip(worst&~3).Take(4).ToArray(),p0=openingPresentedPixels.Take(4).ToArray(),s0=fadeSource.Take(4).ToArray()});
                   }
                   fadeFrames.Add(new{n,drawnAlpha,stop=step.StopReason.ToString(),step.StopOpcode,step.StopByteOffset,step.StopLabel,alpha=fade.Alpha1FB8,frames=fade.FrameCount,lateness=fade.Timer.Lateness,presented=Convert.ToHexString(SHA256.HashData(openingPresentedPixels))});
                   if(step.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit))throw new InvalidOperationException("fade pass stop "+step.StopReason+":"+step.StopLabel);
                   GatedFrame("GAMESTART fade manager frame");}
                  var whiteSha=Convert.ToHexString(SHA256.HashData(Enumerable.Repeat((byte)0xFF,1024*576*4).ToArray()));
                  gsCont.Add(new{phase="fade-complete",flags=vm.NativeHostFlagsA5198,presented=Convert.ToHexString(SHA256.HashData(openingPresentedPixels)),whiteSha,target20After=sources.TryReadMetrics(Sys4NativeTargetTransition.FadeTarget,out var aw,out var ah)?new[]{aw,ah}:null});
                  string? lastStop=null;var waitPasses=0;for(var n=0;n<12000;n++){var s=GsPass("continuation");
                   // In-player WM_LBUTTONDOWN/UP through the native device owner at each native 0x72 wait (first wait:40 passes so the 500ms caret timer fires).
                   // 0x196 timed request:45B710+4590D0 records are complete before the first reveal pass (independent ruby oracle below).
                   // 0x28 (0041B150/0043CE80/0043D6B0):setup state at the request;at completion the presented backbuffer vs the source target (first SC0000 slot2 occurrence).
                   if(s.StopOpcode==0x28&&s.StopLabel is "native-transition-requested" or "native-transition-completed"){var tr=vm.NativeTargetTransition!;
                    byte[]? srcPix=null;int[]? diff=null;if(s.StopLabel=="native-transition-completed"&&openingPresentedPixels.Length!=0){srcPix=new byte[openingPresentedPixels.Length];raster.Read(scenarioTargetKeys[2],srcPix);diff=new int[4];for(var q=0;q<srcPix.Length;q++)if(srcPix[q]!=openingPresentedPixels[q])diff[q&3]++;}
                    stripeAt.Add(new{n,s.StopLabel,s.StopByteOffset,tr.Mode1FBC,tr.Source1FC0,tr.Count2020,tr.Stride2024,tr.StripeSteps,tr.LastStripeStep,tr.StripeDraws,tr.FrameCount,rect=new[]{tr.Rectangle2010.Left,tr.Rectangle2010.Top,tr.Rectangle2010.Right,tr.Rectangle2010.Bottom},
                     region=new[]{tr.Left2000,tr.Top2004,tr.Right2008,tr.Bottom200C},timer=tr.StripeTimer.Duration,a5198=vm.NativeHostFlagsA5198,presented=Convert.ToHexString(SHA256.HashData(openingPresentedPixels)),source=srcPix==null?null:Convert.ToHexString(SHA256.HashData(srcPix)),diff});}
                   if(s.StopLabel=="native-timed-text-requested"&&s.StopOpcode==0x6e){var ll=owner.Require(vm.TextState.NativeField71F2C);var l84v=(int)ll.Word(0x84);
                    var drawnText=Sys4TextEncoding.ShiftJis.GetBytes(ll.Retained(ll.RetainedCount-1).Text);var unitWidths=new List<int>();for(var q=0;q<drawnText.Length&&drawnText[q]!=0;q++){if(drawnText[q]>=0x80&&!(drawnText[q]>=0xA0&&drawnText[q]<=0xDF)){unitWidths.Add(2);q++;}else unitWidths.Add(1);}
                    lineAt.Add(new{n,s.StopByteOffset,literal=s.ActiveScriptName=="SC0000.BIN"&&vm.ExternalScriptResolver!(109).Script.Instructions.Single(x=>x.ByteOffset==s.StopByteOffset).Argument(1).Type==2,widths=unitWidths,records=Enumerable.Range(l84v,ll.GlyphCount-l84v).Select(k=>ll.Glyph(k).ToArray()).ToArray()});}
                   if(s.StopLabel=="native-timed-text-requested"&&s.StopOpcode==0x196){var rl=owner.Require(vm.TextState.NativeField71F2C);var gc=rl.GlyphCount;
                    rubyAt.Add(new{n,s.StopByteOffset,count=gc,tail=Enumerable.Range(Math.Max(0,gc-3),Math.Min(3,gc)).Select(k=>rl.Glyph(k).ToArray()).ToArray(),l84=(int)rl.Word(0x84),c8=(int)rl.Word(0xc8),cc=(int)rl.Word(0xcc),
                     retained=Enumerable.Range(Math.Max(0,rl.RetainedCount-2),Math.Min(2,rl.RetainedCount)).Select(k=>{var r=rl.Retained(k);return new{r.Flags,r.Left,r.Top,r.Right,r.Bottom,textLength=r.Text.Length};}).ToArray(),
                     history=owner.TextHistoryCount,lastHistory=owner.TextHistoryCount==0?null:new{owner.TextHistoryAt(owner.TextHistoryCount-1).Flags,owner.TextHistoryAt(owner.TextHistoryCount-1).Left,owner.TextHistoryAt(owner.TextHistoryCount-1).Top,owner.TextHistoryAt(owner.TextHistoryCount-1).Right,owner.TextHistoryAt(owner.TextHistoryCount-1).Bottom,owner.TextHistoryAt(owner.TextHistoryCount-1).Size313D4,owner.TextHistoryAt(owner.TextHistoryCount-1).Effect55C},
                     b0=advText!.LastRubyB0,bc=advText.LastRubyBc});}
                   if(s.StopLabel=="native-message-wait-requested"){waitPasses=0;msgWaits.Add(new{n,s.ActiveScriptName,s.StopByteOffset,frames=advText!.WaitIndicatorFrames63A04,timer=new{owner.WaitIndicatorTimer.Duration,owner.WaitIndicatorTimer.NextTick},a5198=vm.NativeHostFlagsA5198});}
                   else if(s.StopLabel=="native-message-wait-pending"){waitPasses++;if(waitPasses==(msgClicks.Count==0?40:2)){
                    if(msgClicks.Count==0){/*452730 slot0 selects engine+4CC*/var cl=owner.Require(vm.TextState.NativeField71F2C);caretLayout=new[]{0x0c,0x10,0x3c,0x40,0x44,0x48,0x4c,0x50,0x54,0x58,0x5c,0x60,0x64}.Select(o=>unchecked((int)cl.Word(o))).ToArray();
                     caretPen=cl.GlyphCount>0?cl.Glyph(cl.GlyphCount-1).ToArray():null;caretFollow=owner.WaitIndicatorFollowLastGlyph;caretFrame=vm.TextState.NativeField63A00;caretRecord=advText!.InspectRecord(caretLayout[12]);}
                    deviceBindings!.QueueMouseMessage(0,true);}}
                   else if(s.StopLabel=="native-message-wait-completed"){clickPasses.Add(waitPasses);msgClicks.Add(new{n,s.StopByteOffset,waitPasses,caret63A00=vm.TextState.NativeField63A00,draws=advText!.WaitIndicatorDrawCount,erases=advText.WaitIndicatorEraseCount,queue=new{owner.ReadText.Head460,owner.ReadText.Count464,owner.ReadText.High470,owner.ReadText.Cursor474},a5198=vm.NativeHostFlagsA5198});deviceBindings!.QueueMouseMessage(0,false);}var stopKey=s.StopReason+":"+s.StopLabel+":"+s.ActiveScriptName+":"+s.StopByteOffset.ToString("X");if(stopKey!=lastStop){gsCont.Add(new{n,stop=s.StopReason.ToString(),s.StopOpcode,s.StopByteOffset,s.StopLabel,s.ActiveScriptName,s.ExternalScriptDepth,s.FrameExecutedInstructionCount});lastStop=stopKey;}}
                 }
                }catch(Exception e){gsError=e.GetType().Name+":"+e.Message;}
                vm.BeforeInstruction-=traceGs;
                titleShortSleeps=false;captureOpeningFrames=false;
                // Honest frontier:the authored hover routine word0x187D (reached from the mouse callback after 0x12E selects item0) opens ADV text block1 with
                // native 0x71 (0041C620) inside the nested GAMESTART call-script (57FA0 slot2) and writes that record's 5800C;0x75(22)/0x76/0x77 rebuild the
                // prepared bold size22 font,0x8F calls 0x1E0A (0x77/0x78/0x1A4),then call-script GSMES (slot3) reaches native text output 0x6E,whose canonical
                // glyph/read-text owner is unrecovered,so the VM fails closed.
                // GAMESTART locals captured at 0x71 (the GSMES child context owns its own locals).
                var h71=hoverAt71??new[]{-2,-2,-2,-2,-2};var hoverLocals=new{l3F5=h71[0],l3ED=h71[1],l3EE=h71[2],l3F4=h71[3],l3F3=h71[4]};
                var gsTail=gsTrace.Select(t=>t[0].ToString("X")+":"+t[1].ToString("X")).ToArray();
                var context5800C=Enumerable.Range(0,8).Select(vm.NativeContextBlockWord5800C).ToArray();
                var gsFont=new{startupFont!.CurrentNode,startupFont.RebuildGeneration,startupFont.Current.Size,startupFont.Current.Weight,startupFont.Current.Aspect,faceSjisHex=Convert.ToHexString(Sys4TextEncoding.ShiftJis.GetBytes(startupFont.Current.Face)),vm.TextState.FontSize,vm.TextState.FontWeight,vm.TextState.NativeField313D0,vm.TextState.NativeField55C};
                var gsBlock=new{owner.BlockResetCount,owner.LastBlockWordOffset,owner.FreshBlockOwnership,vm.TextState.NativeField7207C};
                var gsReset71=vm.ExternalScriptResolver!(17738).Script.Instructions.Single(x=>x.ByteOffset==0x6244);
                File.WriteAllText(Path.Combine(output,"native-gamestart502-hover.json"),JsonSerializer.Serialize(new{status="DEV",gsError,gsLastDepth,hoverLocals,reset71,callbackAt71,context5800C,gsFont,gsFontBefore,gsBlock,reset71WordOffset=gsReset71.WordOffset,gsX,gsY,gsHit,hoverOk,pressOk,releaseOk,gsSelection,fadeMode=fade.Mode1FBC,diagnostics=startupSound.Diagnostics.ToArray(),reports=transitionReports.ToArray(),rngUnchanged=vm.RandomState==rng,gsTrace=gsTail}));
                if(advText!=null){
                 var slot1=owner.Require(1);
                 var adv=new{advText.ShowCount,advText.TimedShowCount,advText.RevealAllCount,revealTimer=new{advText.RevealTimer.Duration,advText.RevealTimer.NextTick,advText.RevealTimer.Elapsed,advText.RevealTimer.Lateness},advText.Native59394,a5198=vm.NativeHostFlagsA5198,caret=new{advText.WaitIndicatorFrames63A04,advText.WaitIndicatorDrawCount,advText.WaitIndicatorEraseCount,frame63A00=vm.TextState.NativeField63A00,vm.NativeMessageWaitCompletions,vm.NativeHostShortSleeps},readText=new{owner.ReadText.Head460,owner.ReadText.Count464,owner.ReadText.High470,owner.ReadText.Cursor474,owner.ReadText.DrainedCount,owner.ReadText.ScriptCount,sc0000=owner.ReadText.FlagsFor(109)?.Select((v,k)=>(v,k)).Where(t=>t.v!=0).Select(t=>t.k).ToArray()},regions=new{vm.MouseRegionState.Count,vm.MouseRegionState.ActiveRegionIndex,vm.MouseRegionState.NativeRememberedRegion,vm.MouseRegionState.NativeEnterPending,vm.MouseRegionState.OwnerScriptName,vm.MouseRegionState.LifecycleLatch,vm.MouseRegionState.DeferredReset,vm.MouseRegionState.TrackingPending,vm.MouseRegionState.TrackingBeginCount,vm.MouseRegionState.ResetCount,match=vm.MouseRegionState.Regions.Select(r=>r.MatchValue).ToArray()},advText.DoubleByteGlyphs,vm.TextState.FontSize,ruby=new{advText.RubyCalls,advText.RubyGlyphs,advText.RubyBlankLocks,advText.LastRubyB0,advText.LastRubyBc,advText.PreparedRubyExtents},advText.LineEndCount,advText.RevealedRecords,advText.SameNodeRebuilds,advText.PreparedPacketCount,advText.MessageSpeed14E98,configSpeed=advText.Config.MessageSpeed,configWrites=advText.Config.MessageSpeedWriteCount,advText.Config.AutoLineFeed,
                  history=owner.TextHistoryCount,vm.TextState.NativeField564,startupFont!.SecondaryRebuildCount,startupFont.Native355CC,startupFont.Native355D0,startupFont.Native355D4,vm.TextState.SecondaryFontSize,vm.TextState.SecondaryFontHeight,vm.TextState.SecondaryFontWidth,
                  fontAtStop=new{startupFont.CurrentNode,nodeSize=startupFont.Current.Size,nodeWeight=startupFont.Current.Weight,nodeAspect=startupFont.Current.Aspect,nodeFace=startupFont.Current.Face,startupFont.EpochCurrent,vm.TextState.FontSize,vm.TextState.FontWeight,vm.TextState.NativeField313D0,vm.TextState.NativeField55C,gsSizedNodes=gsSizedNodes.ToArray(),graphNodes=startupFont.Graph.Count}};
                 var tail=gsTail.Skip(Math.Max(0,gsTail.Length-200)).ToArray();
                 int G(uint g)=>vm.TryGetGlobalInteger(g,out var v)?v:int.MinValue;var scenarioStop=new{global4F6=G(0x4F6),global306C=G(0x306C),fd41b=G(0xFD41B),fd437=G(0xFD437),fd435=G(0xFD435)};
                 File.WriteAllText(Path.Combine(output,"native-gamestart506-scenario.json"),JsonSerializer.Serialize(new{status="DEV",q21c,q223,stripeAt,rubyAt,msgWaits,msgClicks,scenarioTextSummary,scenarioImageSummary,scenarioImages=scenarioImageFacts,scenarioStop,gsError,gsLastDepth,adv,advAt6F,advPrepared,hoverOk,pressOk,releaseOk,gsSelection,fadeAlphas,fadeDeviation,gsCont,fadeSourceSha,target20During,fadeMode=fade.Mode1FBC,diagnostics=startupSound.Diagnostics.ToArray(),reports=transitionReports.ToArray(),rngUnchanged=vm.RandomState==rng,gsTrace=tail}));
                 // Independent geometry oracle for 45B710 at the reached MS Gothic size22 node:half-width cell 22/2=11,line bottom=size+56C;
                 // the 0x71 reset record supplies the pen origin (L.1C,L.20);41 single-byte characters,one 450AC0 SetDraw per character.
                 var a6=JsonDocument.Parse(JsonSerializer.Serialize(advAt6F)).RootElement;var ox=a6.GetProperty("l1C").GetInt32();var oy=a6.GetProperty("l20").GetInt32();
                 var gl=a6.GetProperty("glyphs").EnumerateArray().Select(g=>g.EnumerateArray().Select(v=>v.GetInt32()).ToArray()).ToArray();var bottom=oy+22+1;
                 Check(gl.Length==42&&Enumerable.Range(0,41).All(k=>gl[k].SequenceEqual(new[]{0,ox+11*k,oy,ox+11*(k+1),bottom}))&&gl[41].SequenceEqual(new[]{0,ox+451,oy,0,0}),"GSMES 0x6E 45B710 glyph vector equals the independent half-width pen/bottom oracle");
                 var rl=a6.GetProperty("retained")[0];
                 Check(a6.GetProperty("retained").GetArrayLength()==1&&rl.GetProperty("Left").GetInt32()==ox&&rl.GetProperty("Top").GetInt32()==oy&&rl.GetProperty("Right").GetInt32()==ox+451&&rl.GetProperty("Bottom").GetInt32()==bottom&&rl.GetProperty("textLength").GetInt32()==41&&rl.GetProperty("Flags").GetUInt32()==0x80000000u,"454E90 retains one line rect (start,vec[n-2].x2/y2) with 5939C flags");
                 Check(a6.GetProperty("RevealedRecords").GetInt32()==41&&a6.GetProperty("SameNodeRebuilds").GetInt32()==41&&a6.GetProperty("l84").GetInt32()==41&&gsSizedNodes.Contains(a6.GetProperty("font").GetInt32())&&a6.GetProperty("size").GetInt32()==22&&a6.GetProperty("effect").GetInt32()==3&&a6.GetProperty("PrimaryColorBgr").GetUInt32()==0xFFFFFFu&&a6.GetProperty("SecondaryColorBgr").GetUInt32()==0x545454u&&a6.GetProperty("LayoutFirst").GetInt32()==1&&a6.GetProperty("LayoutSecond").GetInt32()==1,"immediate 45C1F0 reveals all41 records with per-glyph 52320 self rebuilds on the prepared bold size22 node,authored white/545454 edge radius1");
                 var scSetH=new HashSet<Sys4Instruction>(vm.ExternalScriptResolver!(109).Script.Instructions,ReferenceEqualityComparer.Instance);var scExec=gsIns.Where(i=>scSetH.Contains(i)).ToList();
                 var scH=vm.ExternalScriptResolver!(109).Script;int LenH(Sys4Instruction i){if(i.Argument(1).Type!=2)return -1;Check(scH.TryGetDataString(i.Argument(1).RawValue,out var t),"SC0000 literal@"+i.ByteOffset.ToString("X"));return Sys4TextEncoding.ShiftJis.GetByteCount(t);}
                 // 45B710 returns0 for an empty literal:no timed branch and no history (505 empty-text contract);only the 0x6E@3F54 before 0x196 is empty (length only,no text exposure).
                 var scEmpty6E=scExec.Where(i=>i.Opcode==0x6e&&LenH(i)==0).Select(i=>i.ByteOffset).ToList();
                 var scFrontier=scExec[^1];Check(scFrontier.Opcode==0x6e&&scFrontier.ByteOffset==0x6184,"last executed SC0000 instruction is the frontier 0x6E@6184");
                 var scDone=scExec.Take(scExec.Count-1).ToList();
                 var sc6E=scDone.Count(i=>i.Opcode==0x6e)-scEmpty6E.Count;var sc6F=scDone.Count(i=>i.Opcode==0x6f);var sc72=scDone.Count(i=>i.Opcode==0x72);
                 // 0x196 (0041D3C0):every reached site is a one-byte base with a one-byte reading (lengths only,no text exposure);45B710 logs the base and 4590D0 one flags|4 ruby entry.
                 var sc196=scDone.Where(i=>i.Opcode==0x196).ToList();int LenR(Sys4Instruction i){Check(scH.TryGetDataString(i.Argument(2).RawValue,out var t),"SC0000 reading");return Sys4TextEncoding.ShiftJis.GetByteCount(t);}
                 Check(sc196.Select(i=>i.ByteOffset).SequenceEqual(new[]{0x3F68,0x4B44,0x6114,0x6130,0x614C,0x6168})&&sc196.All(i=>LenH(i)==1&&LenR(i)==1)&&adv.ruby.RubyCalls==6&&adv.ruby.RubyGlyphs==6&&adv.ruby.RubyBlankLocks==6,"SC0000 reaches six 0x196 sites,each base1/reading1 byte:six 4590D0 calls,one blank 45E4E0 lock/unlock each");
                 // 459640/457A10 log only while 5939C (TbState at execution) is non-negative:non-empty 0x6E and 0x6F one entry,0x196 base plus one ruby entry.
                 var tbAt=new Dictionary<Sys4Instruction,uint>(ReferenceEqualityComparer.Instance);for(var k=0;k<gsIns.Count;k++)tbAt[gsIns[k]]=gsTb[k];
                 var expectedHistory=scDone.Where(i=>unchecked((int)tbAt[i])>=0).Sum(i=>i.Opcode==0x6f?1:i.Opcode==0x196?2:i.Opcode==0x6e&&!scEmpty6E.Contains(i.ByteOffset)?1:0);
                 var configWrites=gsIns.Take(gsIns.Count-1).Count(i=>i.Opcode==0x1b5);
                 Check(scEmpty6E.SequenceEqual(new[]{0x3F54})&&adv.ShowCount+adv.TimedShowCount==1+sc6E+sc196.Count&&adv.LineEndCount==1+sc6F&&adv.history==expectedHistory&&adv.MessageSpeed14E98==5&&adv.configSpeed==5&&adv.configWrites==configWrites,"0x7F/0x1B5(0)/0x6E/0x6F/0x1B5(local0):speed restored to first-run5,"+configWrites+" config writes (one per 0x1B5),history "+expectedHistory+" entries while 5939C>=0;SC0000 "+sc6E+" non-empty 0x6E ("+adv.ShowCount+" immediate shows incl. GSMES),"+sc6F+" 0x6F and "+sc196.Count+" 0x196 base+ruby pairs;empty 0x6E@3F54 draws nothing");
                 Check(adv.NativeField564==10&&adv.SecondaryRebuildCount==1&&adv.SecondaryFontSize==8&&adv.SecondaryFontHeight==-8&&adv.SecondaryFontWidth==-4&&adv.Native355CC==-4&&adv.Native355D0==4&&adv.Native355D4==8,"SYSTEM4 0x9B0 0x197(8) identical secondary 44EFE0 rebuild (355CC/355D0/355D4=-4/4/8) and 0x9BC 0x8B(10) line spacing text+564 over 58C10 6");
                 Check(hoverOk&&pressOk&&releaseOk,"Sys4InputSnapshot hover/press/release of authored item0 (Start)");
                 Check(fadeAlphas.Count==79&&fadeDeviation.Take(3).All(v=>v<=1)&&fadeDeviation[3]==0&&target20During!=null&&target20During.SequenceEqual(new[]{1024,576}),"authentic 0x24(1,80) mode3 white fade:79 frames within 8-bit quantization of the independent target1-to-white blend");
                 var gsOrder=gsTail.ToList();int At(string k)=>gsOrder.IndexOf(k);
                 Check(At("898:6E")>0&&At("8AC:6F")>At("898:6E")&&At("1014:1B5")>At("8AC:6F")&&At("67AC:24")>At("1014:1B5")&&At("6864:1F9")>At("67AC:24")&&At("69A8:3")>At("6864:1F9")&&At("6AE0:1F8")>At("69A8:3")&&At("6BB8:2")>At("6AE0:1F8"),"authored order GSMES text,0x24 fade,image17839,UNITECH,target1 capture,GAMESTART exit");
                 var sysSet=new HashSet<Sys4Instruction>(script.Instructions,ReferenceEqualityComparer.Instance);var scSet=new HashSet<Sys4Instruction>(vm.ExternalScriptResolver!(109).Script.Instructions,ReferenceEqualityComparer.Instance);
                 var qual=Enumerable.Range(0,gsOrder.Count).Select(k=>(sysSet.Contains(gsIns[k])?"SYSTEM4:":scSet.Contains(gsIns[k])?"SC0000:":"")+gsOrder[k]).ToList();int Q(string k)=>qual.IndexOf(k);var loop=Q("SYSTEM4:125C:75");
                 Check(loop>At("6BB8:2")&&qual[loop+1]=="SYSTEM4:1268:76"&&qual[loop+2]=="SYSTEM4:1274:77"&&!qual.Contains("SYSTEM4:12B8:1A5")&&!qual.Contains("SYSTEM4:12D0:197")&&Q("SYSTEM4:13E0:3")>loop&&Q("SC0000:27A8:55")>Q("SYSTEM4:13E0:3")&&Q("SC0000:84074:1F9")>Q("SC0000:27A8:55")&&Q("SC0000:34E4:6E")>Q("SC0000:84074:1F9")&&qual.Skip(Q("SC0000:34E4:6E")).Take(4).SequenceEqual(new[]{"SC0000:34E4:6E","SC0000:34F8:6F","SC0000:3504:6E","SC0000:3518:72"})&&Q("SC0000:3F68:196")>Q("SC0000:3F54:6E")&&Q("SC0000:4B44:196")>Q("SC0000:3F68:196")&&Q("SC0000:4CF8:6E")>Q("SC0000:4B44:196")&&Q("SC0000:4EB4:1F8")>Q("SC0000:4CF8:6E")&&Q("SC0000:51B0:28")>Q("SC0000:4EB4:1F8")&&qual.LastIndexOf("SC0000:85650:223")>qual.LastIndexOf("SC0000:85574:1F8")&&qual.LastIndexOf("SC0000:82F1C:21C")>qual.LastIndexOf("SC0000:85650:223")&&qual.LastIndexOf("SC0000:6114:196")>qual.LastIndexOf("SC0000:82F1C:21C")&&qual.Skip(qual.Count-3).SequenceEqual(new[]{"SC0000:614C:196","SC0000:6168:196","SC0000:6184:6E"}),"SYSTEM4 ADV loop 0x75/0x76/0x77 (306C==2 skips set-font/0x197),call-script global4F6=109 SC0000,background FD41B=110 load,timed 0x6E/0x6F/0x6E to the first 0x72,then "+sc72+" serviced waits,0x196 ruby@3F68/4B44,double-byte dialogue from 0x6E@4CF8,authored target1 re-creation 0x1F8@4EB4,0x28 stripe transition@51B0,background helper kind1 target 0x1F8@85574,0x223 enqueue@85650,the queued type0 transition during 0x21C@82F1C,ruby@6114..6168,to the 0x6E@6184 wrap frontier");
                 Check(gsError=="InvalidOperationException:GAMESTART stop InvalidOperand@SC0000.BIN:6184:Native ADV auto line-feed wrap path remains unrecovered."&&scenarioStop.global4F6==109&&scenarioStop.fd41b==117&&(adv.a5198&~0x4200u)==0,"honest frontier:0x6E@6184 needs the 45B710 auto line-feed wrap (57C==1 overflow),refused in the preflight before mutation");
                 // Independent queued-transition end-state oracle:at completion Progress24=1 gives fallback ARGB FFFFFFFF for the second source,so slot51 equals target37 byte-for-byte
                 // (and differs from target36);0x21C releases only after the command leaves the pending window.
                 var w=JsonSerializer.SerializeToElement(q21c);
                 Check(w.GetProperty("at").GetInt32()==0x82F1C&&w.GetProperty("diff37").EnumerateArray().All(v=>v.GetInt32()==0)&&w.GetProperty("diff36").EnumerateArray().Take(3).Any(v=>v.GetInt32()!=0)&&w.GetProperty("hash51").GetString()==w.GetProperty("hash37").GetString(),
                   "queued type0 fallback transition (key52002,890ms) completes into re-created slot51 = target37 pixels;record52001 blend2 on a kind2 selected target takes the Begin defaults");
                 // Independent 004862B0 oracle:surface slot51 was created kind1 by 0x1F8@85574,reference slot36 is kind2,so 004862E8 re-creates slot51 via 0047D980(51,1024,576,2)
                 // (resource-1,created flag1);one keyed record with zero start;004863C5 sets B574.
                 var q=JsonSerializer.SerializeToElement(q223);var qc=q.GetProperty("commands");
                 Check(q.GetProperty("at").GetInt32()==0x85650&&q.GetProperty("kind36").GetInt32()==2&&q.GetProperty("slot51").EnumerateArray().Select(v=>v.GetInt32()).SequenceEqual(new[]{1024,576,2})&&q.GetProperty("created51").GetInt32()==1&&q.GetProperty("resource51").GetInt32()==-1&&q.GetProperty("dirty").GetInt32()==1
                   &&qc.GetArrayLength()==1&&qc[0][1].GetInt32()==0&&qc[0][4].GetInt32()==51,"0x223@85650:004862B0 re-creates helper slot51 kind1->kind2 1024x576 via 0047D980,writes one keyed record (start0,surface51) and dirties B574");
                 // Independent 0x28 oracle:operands (source2,duration15,count64,direction0) and region 1024x576 give mode8,stride1024/64=16,timer15;completion when the
                 // summed steps first reach (count-1)+stride (last stripe started at -(count-1));final presented backbuffer equals the source target pixels.
                 var st=JsonSerializer.SerializeToElement(stripeAt);var site28=scH.Instructions.Single(i=>i.ByteOffset==0x51B0);
                 Check(site28.Opcode==0x28&&site28.Arguments.All(x=>x.Type==0)&&site28.Arguments.Select(x=>unchecked((int)x.RawValue)).SequenceEqual(new[]{2,15,64,0})&&st.GetArrayLength()==2,"SC0000 authors 0x28(2,15,64,0)@51B0 with one request and one completion");
                 var s0=st[0];var s1=st[1];int need=(64-1)+1024/64;
                 Check(s0.GetProperty("StopLabel").GetString()=="native-transition-requested"&&s0.GetProperty("Mode1FBC").GetInt32()==8&&s0.GetProperty("Source1FC0").GetInt32()==2&&s0.GetProperty("Count2020").GetInt32()==64&&s0.GetProperty("Stride2024").GetInt32()==16&&s0.GetProperty("timer").GetInt32()==15&&(s0.GetProperty("a5198").GetUInt32()&0x10)!=0&&s0.GetProperty("FrameCount").GetInt32()==1
                   &&s1.GetProperty("StopLabel").GetString()=="native-transition-completed"&&s1.GetProperty("StripeSteps").GetInt32()>=need&&s1.GetProperty("StripeSteps").GetInt32()-s1.GetProperty("LastStripeStep").GetInt32()<need&&(s1.GetProperty("a5198").GetUInt32()&0x10)==0
                   &&s1.GetProperty("FrameCount").GetInt32()==1+(s1.GetProperty("n").GetInt32()-s0.GetProperty("n").GetInt32())&&s1.GetProperty("presented").GetString()==s1.GetProperty("source").GetString()&&s1.GetProperty("diff").EnumerateArray().All(v=>v.GetInt32()==0),
                   "0043CE80 mode8 64x16px stripes,timer15;0043D6B0 completes at steps "+s1.GetProperty("StripeSteps").GetInt32()+">="+need+" after "+(s1.GetProperty("n").GetInt32()-s0.GetProperty("n").GetInt32())+" service passes;final presented frame equals source target2");
                 // Independent timed-reveal oracle: at the 16ms manager clock the 5ms 44C9C0 period is due on every pass,so 004070A0
                 // performs exactly one 450AC0 record per pass;passes from request to completion equal each literal's byte length.
                 var scText=vm.ExternalScriptResolver!(109).Script;
                 byte[] Lit(int at){var i=scText.Instructions.Single(x=>x.ByteOffset==at);Check(scText.TryGetDataString(i.Argument(1).RawValue,out var t),"SC0000 literal");return Sys4TextEncoding.ShiftJis.GetBytes(t);}
                 List<int> Widths(byte[] raw){var w=new List<int>();for(var k=0;k<raw.Length&&raw[k]!=0;k++){if(raw[k]>=0x80&&!(raw[k]>=0xA0&&raw[k]<=0xDF)){w.Add(2);k++;}else w.Add(1);}return w;}
                 int Len(int at)=>Widths(Lit(at)).Count;
                 var contRows=gsCont.Select(c=>JsonSerializer.SerializeToElement(c)).Where(c=>c.TryGetProperty("StopLabel",out _)).ToList();
                 int NAt(string label,int off)=>contRows.Single(c=>c.GetProperty("StopLabel").GetString()==label&&c.GetProperty("StopByteOffset").GetInt32()==off).GetProperty("n").GetInt32();
                 var reqRows=contRows.Where(c=>c.GetProperty("StopLabel").GetString()=="native-timed-text-requested").ToList();var revRows=contRows.Where(c=>c.GetProperty("StopLabel").GetString()=="native-timed-text-revealed").ToList();
                 var scImmediate=adv.ShowCount-1; //GSMES draws the only startup immediate line;the rest are SC0000 lines under 0x1B5(0).
                 Check(reqRows.Count==sc6E+sc196.Count-scImmediate&&revRows.Count==sc6E+sc196.Count-scImmediate&&reqRows.Zip(revRows).All(z=>z.First.GetProperty("StopByteOffset").GetInt32()==z.Second.GetProperty("StopByteOffset").GetInt32()),"every SC0000 0x6E/0x196 is timed and completes by 004070A0 at its own offset");
                 // 0x196:the base records reveal one per pass;450AC0 continues past flag-1 ruby records,so all of a line's ruby records reveal in one further pass.
                 var rubyOffsets=sc196.Select(i=>i.ByteOffset).ToHashSet();
                 var timedPasses=reqRows.Zip(revRows).Select(z=>z.Second.GetProperty("n").GetInt32()-z.First.GetProperty("n").GetInt32()).ToArray();var lineByN=lineAt.Select(r=>JsonSerializer.SerializeToElement(r)).ToDictionary(r=>r.GetProperty("n").GetInt32(),r=>r.GetProperty("widths").GetArrayLength());
                 var timedLengths=reqRows.Select(r=>{var at=r.GetProperty("StopByteOffset").GetInt32();return rubyOffsets.Contains(at)?Len(at)+1:lineByN[r.GetProperty("n").GetInt32()];}).ToArray();
                 // 0041C410 selects the immediate 45C1F0 path when 14E98==0 or the skip bit is set (state at execution);units from the text 45B710 retained.
                 var scDoneSet=new HashSet<Sys4Instruction>(scDone,ReferenceEqualityComparer.Instance);
                 var immediateIdx=Enumerable.Range(0,gsIns.Count).Where(k=>scDoneSet.Contains(gsIns[k])&&gsIns[k].Opcode==0x6e&&gsImmediate[k]&&!scEmpty6E.Contains(gsIns[k].ByteOffset)).ToList();
                 var immediateUnits=immediateIdx.Sum(k=>postUnits[k]);Check(immediateIdx.Count==scImmediate,"immediate SC0000 0x6E lines (0x1B5(0)):"+string.Join(",",immediateIdx.Select(k=>gsIns[k].ByteOffset.ToString("X"))));
                 Check(timedPasses.SequenceEqual(timedLengths)&&adv.RevealedRecords==41+timedLengths.Sum()+immediateUnits&&adv.revealTimer.Duration==5&&adv.RevealAllCount==0&&adv.Native59394==0,"timed reveal:one 450AC0 record per 16ms pass and character unit (ruby records in one extra pass),"+string.Join("/",timedPasses)+" passes vs "+string.Join("/",timedLengths)+" expected");
                 // Independent 45B710 aspect1 advance oracle:each single-byte unit advances (short)313E8/2,each double-byte unit (short)313E8/1;records chain right->next x,
                 // line bottom=y+size+56C. The double-byte count equals the reached 0x6E/0x196 literals' double-byte units.
                 var ref313E8=(int)(short)startupFont!.Current.Layout.ReferenceAdvance;var lineRows=lineAt.Select(r=>JsonSerializer.SerializeToElement(r)).ToList();var dbcsUnits=0;var dbcsLines=0;
                 Check(lineRows.Count==sc6E-scImmediate&&lineRows.All(r=>{var w=r.GetProperty("widths").EnumerateArray().Select(v=>v.GetInt32()).ToList();if(r.GetProperty("literal").GetBoolean()&&!w.SequenceEqual(Widths(Lit(r.GetProperty("StopByteOffset").GetInt32()))))return false;var rec=r.GetProperty("records").EnumerateArray().Select(g=>g.EnumerateArray().Select(v=>v.GetInt32()).ToArray()).ToArray();
                   if(rec.Length!=w.Count+1)return false;dbcsUnits+=w.Count(x=>x==2);if(w.Contains(2))dbcsLines++;
                   for(var k=0;k<w.Count;k++){var adv1=w[k]==2?ref313E8:ref313E8/2;if(rec[k][0]!=0||rec[k][3]-rec[k][1]!=adv1||rec[k+1][1]!=rec[k][3]||rec[k+1][2]!=rec[k][2]||rec[k][4]-rec[k][2]!=adv.FontSize+1)return false;}
                   return rec[^1][3]==0&&rec[^1][4]==0;})&&dbcsUnits+0==adv.DoubleByteGlyphs&&dbcsUnits>0,"45B710 records:single-byte (short)313E8/2,double-byte (short)313E8="+ref313E8+" advance over "+lineRows.Count+" timed 0x6E lines ("+dbcsLines+" with "+dbcsUnits+" double-byte units)");
                 // Independent 4590D0 ruby oracle:separate GDI DC/font measures the reading on the secondary LOGFONT50C (font448);width=base rect right-start x;
                 // bc=width-cx (>0:/((len+3)>>1) unsigned,else b0=-(bc/2),bc=0);ruby record {1,sx-b0+bc,sy+50C,+cx,+cy};pen restored to (sx+11,sy) flag0;C8=-50C,CC=355DC(0).
                 var font448=startupFont!.RequireSecondaryFont448();var rubyMeasured=RubyExtentOracle.Measure(font448,new byte[]{0x20});var h50C=BitConverter.ToInt32(font448,0);
                 var rubyRows=rubyAt.Select(r=>JsonSerializer.SerializeToElement(r)).ToList();
                 Check(rubyRows.Count==sc196.Count&&rubyRows.All(r=>{
                  var t=r.GetProperty("tail").EnumerateArray().Select(g=>g.EnumerateArray().Select(v=>v.GetInt32()).ToArray()).ToArray();if(t.Length!=3)return false;
                  int sx=t[0][1],sy=t[0][2],width=t[0][3]-sx,bc=width-rubyMeasured.Cx,b0=0;if(bc<1){b0=-(bc/2);bc=0;}else bc=(int)((uint)bc/(uint)((1+3)>>1));
                  var rx=sx-b0+bc;var ry=sy+h50C;var ret=r.GetProperty("retained")[1];var hist=r.GetProperty("lastHistory");
                  return width==11&&t[0][0]==0&&t[1].SequenceEqual(new[]{1,rx,ry,rx+rubyMeasured.Cx,ry+rubyMeasured.Cy})&&t[2].SequenceEqual(new[]{0,sx+11,sy,0,0})
                   &&r.GetProperty("c8").GetInt32()==-h50C&&r.GetProperty("cc").GetInt32()==0&&r.GetProperty("b0").GetInt32()==b0&&r.GetProperty("bc").GetInt32()==bc
                   &&ret.GetProperty("Flags").GetUInt32()==4u&&ret.GetProperty("Left").GetInt32()==rx&&ret.GetProperty("Top").GetInt32()==ry&&ret.GetProperty("Right").GetInt32()==rx+rubyMeasured.Cx&&ret.GetProperty("Bottom").GetInt32()==ry+rubyMeasured.Cy&&ret.GetProperty("textLength").GetInt32()==1
                   &&(hist.GetProperty("Flags").GetUInt32()&4u)==4u&&hist.GetProperty("Left").GetInt32()==rx&&hist.GetProperty("Top").GetInt32()==ry&&hist.GetProperty("Size313D4").GetInt32()==-h50C&&hist.GetProperty("Effect55C").GetInt32()==0;}),
                  "4590D0 ruby records/retained flag4/history equal the independent secondary-font extent oracle (cx,cy)="+rubyMeasured.Cx+","+rubyMeasured.Cy);
                 // Independent 0x72 oracles. Read marks:46E410 returns the footer-table index of the active 0x71 word,i.e. its rank among SC0000's sorted 0x71 offsets.
                 var sc71Sorted=scText.Instructions.Where(i=>i.Opcode==0x71).Select(i=>(int)i.WordOffset).OrderBy(v=>v).ToList();var expectedMarks=new List<int>();var last71=-1;
                 var drainedMarks=new List<int>();var pendingMarks=new List<int>();foreach(var i in scExec){if(i.Opcode==0x71){last71=(int)i.WordOffset;drainedMarks.AddRange(pendingMarks);pendingMarks.Clear();}if(i.Opcode==0x72){expectedMarks.Add(sc71Sorted.IndexOf(last71));pendingMarks.Add(sc71Sorted.IndexOf(last71));}}
                 var waitFlags=msgWaits.Select(w=>JsonSerializer.SerializeToElement(w).GetProperty("a5198").GetUInt32()).ToList();
                 Check(waitFlags.All(f=>(f&~0x4200u)==0xC0000000u)&&waitFlags.Any(f=>(f&0x200u)!=0),"0x72 waits armed with only 0x80000000|0x40000000 plus the 00411A40 fall-through bits:0x200 (BGM fade) at "+waitFlags.Count(f=>(f&0x200u)!=0)+",0x4000 (voice restoration) at "+waitFlags.Count(f=>(f&0x4000u)!=0)+" wait(s)");
                 Check(msgWaits.Count==sc72&&msgClicks.Count==sc72&&clickPasses.Count==sc72&&adv.caret.NativeMessageWaitCompletions==sc72&&adv.readText.Count464==sc72&&adv.readText.DrainedCount==drainedMarks.Count&&adv.readText.Head460==drainedMarks.Count&&adv.readText.High470==drainedMarks.Count&&adv.readText.ScriptCount==1&&adv.readText.sc0000!=null&&adv.readText.sc0000.SequenceEqual(drainedMarks.Distinct().OrderBy(v=>v)),"0x72/00411390 click marks 46E410(5800C,table1) -> 46E6D0 and the next 0x71 drains 46FB90 into script109 flags:"+string.Join(",",expectedMarks));
                 // Caret cadence:0x72 restarts 63928 (44C8F0);each pass polls 44C950 before 00411390,so a wait of p pending passes plus the completing pass draws floor(16(p+1)/period) frames;
                 // every pass of 00411390 ends with Sleep(2);each click erases the indicator record (452730 -2).
                 var period=owner.WaitIndicatorPeriod;var caretDraws=clickPasses.Sum(p=>16*(p+1)/period);
                 Check(period==64&&adv.caret.WaitIndicatorFrames63A04==32&&adv.caret.WaitIndicatorDrawCount==caretDraws&&adv.caret.WaitIndicatorEraseCount==sc72&&adv.caret.NativeHostShortSleeps==clickPasses.Sum(p=>p+1)&&clickPasses[0]==40&&caretFrame==16*40/period%32,"wait-indicator 63928 period64 (0x2BC),63A04=32 (layout+5C),"+caretDraws+" draws over "+string.Join("/",clickPasses)+" passes,one erase per click,Sleep(2) per 00411390 pass");
                 // Rect oracle for the last drawn cell before the first click (frame=63A00-1):cell w/h from layout 40..4C,column/row by layout+60 (C %,/);position per 14EA8.
                 int cf=caretFrame-1,cols=caretLayout![11],cw=caretLayout[5]-caretLayout[3],ch=caretLayout[6]-caretLayout[4];var crect=new[]{caretLayout[3]+cw*(cf%cols),caretLayout[4]+ch*(cf/cols),caretLayout[5]+cw*(cf%cols),caretLayout[6]+ch*(cf/cols)};
                 var cx=caretFollow==1?caretLayout[0]+caretPen![1]+caretLayout[7]:caretLayout[7]+caretLayout[0];var cy=caretFollow==1?caretLayout[1]+caretPen![2]+caretLayout[8]:caretLayout[8]+caretLayout[1];
                 Check(caretRecord!=null&&(caretRecord[0]&1)==1&&caretRecord[1]==(uint)caretLayout[2]&&Enumerable.Range(0,4).All(k=>caretRecord[2+k]==(uint)crect[k])&&BitConverter.UInt32BitsToSingle(caretRecord[9])==(float)cx&&BitConverter.UInt32BitsToSingle(caretRecord[10])==(float)cy,"452730 frame"+cf+" record:source layout+3C,cell rect "+string.Join(",",crect)+",position("+cx+","+cy+") follow"+caretFollow);
                 Check(adv.regions.Count==11&&adv.regions.ActiveRegionIndex==-1&&adv.regions.LifecycleLatch&&adv.regions.ResetCount==0&&adv.regions.OwnerScriptName=="SC0000.BIN","SC0000 0x94 region tracking (C6D4) stays live:403D20 key match and 403E20 hover return -1,C6E8=-1 so the click marks");
                 Check(fade.Mode1FBC==8&&startupSound.Diagnostics.Count==0&&transitionReports.Count==0&&vm.RandomState==rng,"shared transition object last in 0x28 mode8;no Sound diagnostics or transition reports;RNG unchanged");
                 File.WriteAllText(Path.Combine(output,"native-scenario506-preparation-timing.json"),JsonSerializer.Serialize(new{scope="Cold setup-time preparation wall clock (non-deterministic;outside gameplay frames)",scenarioImageMs,scenarioTextMs}));
                 File.WriteAllText(Path.Combine(output,"native-gamestart511-scenario.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_SC0000_QUEUED_TRANSITION_TO_WRAP_FRONTIER",q21c,q223,stripeAt,ref313E8,lineAt,rubyAt,rubyMeasured=new{rubyMeasured.Cx,rubyMeasured.Cy},msgWaits,msgClicks,clickPasses,expectedMarks,drainedMarks,caretLayout,caretPen,caretFollow,caretFrame,caretRecord,scenarioTextSummary,scenarioImageSummary,scenarioImages=scenarioImageFacts,timedPasses,timedLengths,scenarioStop,gsError,gsLastDepth,adv,advAt6F,advPrepared,hoverOk,pressOk,releaseOk,gsSelection,fadeAlphas,fadeDeviation,gsCont,fadeSourceSha,target20During,fadeMode=fade.Mode1FBC,diagnostics=startupSound.Diagnostics.ToArray(),reports=transitionReports.ToArray(),rngUnchanged=vm.RandomState==rng,gsTrace=tail}));
                 // Post-acceptance synthetic transcription checks on the same VM/text/layout/font owners (authentic evidence already written above).
                 var synChecks=0;void Syn(bool ok,string why){synChecks++;Check(ok,"ADV text synthetic:"+why);}
                 //The authentic stop leaves the 0x21C graphics wait (0x400) and fall-through bits pending;fixtures start from a cleared host flag word.
                 vm.NativeHostFlagsA5198=0;
                 Sys4Script One(uint op,params Sys4Argument[] args)=>new(script.Header,new[]{new Sys4Instruction(60,op,"adv-text-fixture",args)},64+8*args.Length);
                 Sys4VmTrace Run1(Sys4Script fixture){vm.StartRootScript(fixture,"ADV_TEXT_FIXTURE.BIN");return vm.StepFrame(1);}
                 var speedBefore=advText.MessageSpeed14E98;var writesBefore=advText.Config.MessageSpeedWriteCount;
                 var t7f=Run1(One(0x7f,new Sys4Argument(3,0x7FFF0)));Syn(t7f.FrameExecutedInstructionCount==1&&vm.EntryControlState.Progress==3&&vm.TryGetGlobalInteger(0x7FFF0,out var rs)&&rs==speedBefore,"0x7F 00427E80 writes 14E98 to operand1,progress3");
                 var t1b5=Run1(One(0x1b5,new Sys4Argument(0,7)));Syn(t1b5.FrameExecutedInstructionCount==1&&vm.EntryControlState.Progress==3&&advText.MessageSpeed14E98==7&&advText.Config.MessageSpeed==7&&advText.Config.MessageSpeedWriteCount==writesBefore+1,"0x1B5 0041D620 sets 14E98 and message_MessageSpeed");
                 var f9cBefore=gsOrder.Contains("66B0:8B");
                 var t8b=Run1(One(0x8b,new Sys4Argument(0,13)));Syn(t8b.FrameExecutedInstructionCount==1&&vm.EntryControlState.Progress==3&&vm.TextState.NativeField564==13,"0x8B 0041D390 writes VM+14E9C = text+564 line spacing");
                 var sec0=startupFont!.SecondaryRebuildCount;var epoch197=startupFont.EpochCurrent;var t197=Run1(One(0x197,new Sys4Argument(0,8)));
                 Syn(epoch197&&t197.StopReason!=Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==3&&startupFont.SecondaryRebuildCount==sec0+1&&startupFont.Native355CC==-4&&startupFont.Native355D0==4&&startupFont.Native355D4==8&&vm.TextState.SecondaryFontHeight==-8,"0x197(8) 0041D500 identical secondary LOGFONT runs the 44EFE0 self rebuild (355CC/355D0/355D4 -4/4/8)");
                 var t197b=Run1(One(0x197,new Sys4Argument(0,9)));Syn(t197b.StopReason==Sys4VmStopReason.InvalidOperand&&startupFont.SecondaryRebuildCount==sec0+1&&startupFont.Native355D4==8&&vm.TextState.SecondaryFontSize==9&&vm.TextState.SecondaryFontHeight==-9&&vm.TextState.SecondaryFontWidth==-4,"0x197(9) writes 355D8/50C/510 first then fails closed:changed secondary GDI/TEXTMETRIC490 unprepared");
                 // 0x71(1) resets layout1 to its pen origin so the immediate-draw fixtures are not pre-empted by the authentic stop's line-end pen (wrap/overflow).
                 {var synReset71a=Run1(One(0x71,new Sys4Argument(0,1)));Syn(synReset71a.StopReason==Sys4VmStopReason.StepLimit&&owner.Require(1).GlyphCount==1,"0x71(1) fixture resets layout1 before the immediate-draw fixtures:"+synReset71a.StopLabel);}
                 var l1=owner.Require(1);var count0=l1.GlyphCount;var shows0=advText.ShowCount;var revealed0=advText.RevealedRecords;
                 Syn(Run1(One(0x6e,new Sys4Argument(0,1))).StopReason==Sys4VmStopReason.InvalidOperand&&l1.GlyphCount==count0,"malformed show-text operand count rejects");
                 Run1(One(0x1b5,new Sys4Argument(0,0)));Syn(advText.MessageSpeed14E98==0,"immediate path selected by 0x1B5(0)");
                 var font0=startupFont.CurrentNode;var nodeOk=startupFont.IsCurrentNode(font0)&&gsSizedNodes.Contains(font0)&&vm.TextState.NativeField313D0==1&&vm.TextState.NativeField55C is >=1 and <=3;
                 string? drawErr=null;var pen0=l1.Glyph(l1.GlyphCount-1).ToArray();var l84=l1.Word(0x84);
                 try{advText.ShowImmediate(1,"Begin",0x80000000u);}catch(NotSupportedException e){drawErr=e.Message;}
                 if(nodeOk){
                  var adv11=11;var lb=vm.TextState.FontSize+(vm.TextState.NativeField55C!=0?vm.TextState.LayoutSecond:0);
                  Syn(drawErr==null&&l1.GlyphCount==count0+5&&advText.ShowCount==shows0+1&&advText.RevealedRecords==revealed0+5,"prepared immediate draw appends one record per character and reveals each:"+drawErr+" count"+(l1.GlyphCount-count0)+" revealed"+(advText.RevealedRecords-revealed0)+" shows"+(advText.ShowCount-shows0));
                  Syn(Enumerable.Range(0,5).All(k=>l1.Glyph(count0-1+k).SequenceEqual(new[]{0,pen0[1]+adv11*k,pen0[2],pen0[1]+adv11*(k+1),pen0[2]+lb})),"appended pen records follow the independent half-width/line-bottom oracle");
                  var y0=l1.Glyph(l1.GlyphCount-1)[2];var le0=advText.LineEndCount;advText.EndLine(1,0x80000000u);var pe=l1.Glyph(l1.GlyphCount-1);
                  Syn(pe[1]==unchecked((int)l1.Word(0x1c))&&pe[2]==y0+vm.TextState.FontSize+13&&vm.TextState.NativeField564==13&&advText.LineEndCount==le0+1,"45B0A0 returns pen to L.1C and advances size+564 (13 from the synthetic 0x8B)");
                 }else Syn(drawErr=="Native ADV text requires current prepared aspect1 font node."&&!startupFont.EpochCurrent&&l1.GlyphCount==count0&&advText.ShowCount==shows0&&advText.RevealedRecords==revealed0,"stale font epoch after the SYSTEM4 0x75 frontier fails closed without mutation");
                 // 0x196 (0041D3C0) fixtures:operand count;after the 0x197(9) fixture font448 no longer matches logical50C,so 4590D0 preflight refuses before 45B710 mutates.
                 {var gr=l1.GlyphCount;var rc=advText.RubyCalls;var rr=advText.RevealedRecords;
                  Syn(Run1(One(0x196,new Sys4Argument(0,1))).StopReason==Sys4VmStopReason.InvalidOperand&&l1.GlyphCount==gr,"malformed display-furigana operand count rejects");
                  string? rubyErr=null;try{advText.ShowImmediate(1," ",0x80000000u,new byte[]{0x20});}catch(NotSupportedException e){rubyErr=e.Message;}
                  Syn((nodeOk?rubyErr is "Native secondary font448 requires a 44EFE0 rebuild of the current logical 50C/510 LOGFONT" or "Native ADV vertical overflow error 407AB0 policy remains unrecovered.":rubyErr=="Native ADV text requires current prepared aspect1 font node.")&&l1.GlyphCount==gr&&advText.RubyCalls==rc&&advText.RevealedRecords==rr,"ruby with a changed secondary font (0x197(9)) or stale node refuses before mutation:"+rubyErr);}
                 // 0x71(1) (41C620) resets layout1 to its 454A80 pen origin so the preflight fixtures below are not pre-empted by 407AB0 vertical overflow.
                 {var synReset71=Run1(One(0x71,new Sys4Argument(0,1)));Syn(synReset71.StopReason==Sys4VmStopReason.StepLimit&&l1.GlyphCount==1,"0x71(1) fixture resets layout1 to a single pen record:"+synReset71.StopReason+":"+synReset71.StopLabel);}
                 var count1=l1.GlyphCount;var shows1=advText.ShowCount;
                 var preflight=new List<string>();
                 foreach(var (label,text,expected) in new[]{("unprepared glyph","~~~","Native ADV glyph packet unprepared."),("full-width blank","　","Native ADV glyph packet unprepared."),("auto line-feed wrap",new string('e',80),"Native ADV auto line-feed wrap path remains unrecovered.")}){
                  string? refusal=null;var penBefore=l1.Glyph(l1.GlyphCount-1).ToArray();try{advText.ShowImmediate(1,text,0x80000000u);}catch(NotSupportedException e){refusal=e.Message;}preflight.Add(label+":"+refusal);
                  Syn(nodeOk&&refusal==expected&&l1.GlyphCount==count1&&advText.ShowCount==shows1&&l1.Glyph(l1.GlyphCount-1).SequenceEqual(penBefore),label+" text: current-epoch 45B710 preflight refuses before any glyph/pen mutation:"+refusal);
                 }
                 // Double-byte immediate fixture:with 45C560 centring gated on (catalog index>=0,pitch bit0 clear) an opener refuses (313D8 unrecovered) without mutation;
                 // otherwise one 313E8-wide record,no per-glyph 52320 rebuild,one more double-byte glyph.
                 if(nodeOk){var gd=l1.GlyphCount;var rb=advText.SameNodeRebuilds;var db0=advText.DoubleByteGlyphs;var px=l1.Glyph(gd-1)[1];string? dErr=null;
                  try{advText.ShowImmediate(1,"「",0x80000000u);}catch(NotSupportedException e){dErr=e.Message;}
                  var centred=startupFont.Current.CatalogIndex>=0&&(startupFont.Current.CatalogPitch&1)==0;var wide=(int)(short)startupFont.Current.Layout.ReferenceAdvance;
                  Syn(centred?dErr=="Native ADV opening-bracket 45C560==1 alignment (313D8) remains unrecovered."&&l1.GlyphCount==gd&&advText.DoubleByteGlyphs==db0
                     :dErr==null&&l1.GlyphCount==gd+1&&l1.Glyph(gd-1)[3]-l1.Glyph(gd-1)[1]==wide&&l1.Glyph(gd)[1]==px+wide&&advText.SameNodeRebuilds==rb&&advText.DoubleByteGlyphs==db0+1,
                     "double-byte opener immediate draw (centring "+(centred?"on:refused":"off:drawn")+"):"+dErr);}
                 if(nodeOk){
                  // Timed 0x6E (0041C410,14E98!=0):45B710 records only,A5198 0x20000000,71F2C and 44C8C0(14E98) on 6390C;then 004070A0 per pass.
                  Sys4Script Txt(string t)=>new(script.Header,new[]{new Sys4Instruction(60,0x6e,"adv-text-fixture",new[]{new Sys4Argument(0,1),new Sys4Argument(2,0x40)})},76,null,new Dictionary<uint,string>{[0x40]=t});
                  Run1(One(0x1b5,new Sys4Argument(0,5)));vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,gsX,gsY));
                  var c2=l1.GlyphCount;var r2=advText.RevealedRecords;var ts0=advText.TimedShowCount;var tReq=Run1(Txt("Begin"));GatedFrame("timed synthetic");
                  Syn(tReq.StopLabel=="native-timed-text-requested"&&(vm.NativeHostFlagsA5198&0x20000000u)!=0&&advText.TimedShowCount==ts0+1&&l1.GlyphCount==c2+5&&advText.RevealedRecords==r2&&advText.RevealTimer.Duration==5&&advText.RevealTimer.NextTick==1&&vm.TextState.NativeField71F2C==1,"timed 0x6E draws 45B710 records without reveal,sets A5198 0x20000000,71F2C and arms 44C8C0(5):"+tReq.StopLabel);
                  var passes=new List<string>();for(var n=0;n<12&&(vm.NativeHostFlagsA5198&0x20000000u)!=0;n++){passes.Add(vm.StepFrame(1).StopLabel);GatedFrame("timed synthetic");}
                  Syn(passes.Count==5&&passes.Take(4).All(x=>x=="native-timed-text-pending")&&passes[4]=="native-timed-text-revealed"&&advText.RevealedRecords==r2+5,"004070A0 16ms passes:44C9C0 due each pass,one 450AC0 record per pass,bit cleared on completion:"+string.Join(",",passes));
                  var r3=advText.RevealedRecords;var all3=advText.RevealAllCount;Run1(Txt("Begin"));GatedFrame("timed synthetic");var natural=vm.StepFrame(1).StopLabel;GatedFrame("timed synthetic");
                  var clicked=new List<string>();deviceBindings!.QueueMouseMessage(0,true);clicked.Add(vm.StepFrame(1).StopLabel);GatedFrame("timed synthetic"); //WM_LBUTTONDOWN through the native device owner (in-player hook).
                  Syn(natural=="native-timed-text-pending"&&clicked.Contains("native-timed-text-click-completed")&&advText.Native59394==1&&advText.RevealAllCount==all3+1&&advText.RevealedRecords==r3+5&&(vm.NativeHostFlagsA5198&0x20000000u)==0,"004661C0 click edge 0x10 completes the line (40721C:59394=1,A519C=0,450AC0 until done):"+natural+"/"+string.Join(",",clicked));
                  var r4=advText.RevealedRecords;Run1(Txt("Begin"));GatedFrame("timed synthetic");var latched=vm.StepFrame(1).StopLabel;GatedFrame("timed synthetic");
                  Syn(latched=="native-timed-text-completed"&&advText.RevealedRecords==r4+5&&advText.Native59394==1&&(vm.NativeHostFlagsA5198&0x20000000u)==0,"59394 latch completes the next timed line on its first pass (cleared only by 0x72 0041C780):"+latched);
                  // 0x72 0041C780 on a root fixture (no 57FF0 script word):caret arming,44C950 cadence and the 452730 cell oracle,then the click refuses its read mark before mutation.
                  titleShortSleeps=true; /*00411390 Sleep(2) uses the same real short-sleep host*/advText.SetNative59394(1);var w72=Run1(One(0x72,new Sys4Argument(0,1)));GatedFrame("wait synthetic");var wl=owner.RequireDirectSlot(1);var draws0=advText.WaitIndicatorDrawCount;var sleeps0=vm.NativeHostShortSleeps;
                  Syn(w72.StopLabel=="native-message-wait-requested"&&(vm.NativeHostFlagsA5198&~0x4200u)==0xC0000000u&&advText.WaitIndicatorFrames63A04==(int)wl.Word(0x5c)&&vm.TextState.NativeField63A00==0&&owner.WaitIndicatorTimer.NextTick==1&&advText.Native59394==0&&vm.TextState.NativeField71F2C==1,"0x72 sets A5198 0x80000000|0x40000000,63A04=layout+5C,63A00=0,44C8F0 restart,59394=0:"+w72.StopLabel);
                  var wp=new List<string>();for(var n=0;n<4;n++){wp.Add(vm.StepFrame(1).StopLabel);GatedFrame("wait synthetic");}
                  int sl40=(int)wl.Word(0x40),sl44=(int)wl.Word(0x44),sl48=(int)wl.Word(0x48),sl4C=(int)wl.Word(0x4c),scols=(int)wl.Word(0x60);var srec=advText.InspectRecord((int)wl.Word(0x64));
                  Syn(wp.All(x=>x=="native-message-wait-pending")&&advText.WaitIndicatorDrawCount==draws0+1&&vm.TextState.NativeField63A00==1&&vm.NativeHostShortSleeps==sleeps0+4&&srec!=null&&srec[1]==wl.Word(0x3c)&&srec[2]==(uint)sl40&&srec[3]==(uint)sl44&&srec[4]==(uint)sl48&&srec[5]==(uint)sl4C&&scols>0,"64ms period at 16ms passes:fourth 44C950 poll draws cell0 (layout 40..4C) and 63A00 advances;Sleep(2) per pass:"+string.Join(",",wp)+" draws"+(advText.WaitIndicatorDrawCount-draws0)+" frame"+vm.TextState.NativeField63A00+" sleeps"+(vm.NativeHostShortSleeps-sleeps0)+" rec"+(srec==null?"null":string.Join("/",srec.Take(6)))+" L"+sl40+"/"+sl44+"/"+sl48+"/"+sl4C+"/"+scols+" t"+owner.WaitIndicatorTimer.Elapsed);
                  deviceBindings!.QueueMouseMessage(0,true);var refused=vm.StepFrame(1);GatedFrame("wait synthetic");deviceBindings.QueueMouseMessage(0,false);
                  Syn(refused.StopReason==Sys4VmStopReason.InvalidOperand&&refused.StopLabel=="Native read mark requires the loaded script word57FF0"&&(vm.NativeHostFlagsA5198&~0x4200u)==0xC0000000u&&advText.InspectRecord((int)wl.Word(0x64))!=null,"root fixture click refuses the 46E410/46E6D0 mark before clearing 0x80000000 or erasing the indicator");
                  vm.NativeHostFlagsA5198=0;titleShortSleeps=false;
                  // 0x28 (0041B150) fixtures on the shared transition object (source = first bound kind0 1024x576 slot at the stop):count0 takes 0043A3D0(op1,0) without bit0x10;
                  // direction5,rows mode10 and inexact 1024%60 fail closed before bit0x10/timer.
                  {var tr=vm.NativeTargetTransition!;var f0=tr.FrameCount;var src28=(uint)Enumerable.Range(0,1000).First(k=>sources.TryReadTextSource(k,out var g)&&g!=null&&g.MetricsKnown&&g.NativeKind418==0&&g.Width==1024&&g.Height==576);
                   var t28a=Run1(One(0x28,new Sys4Argument(0,src28),new Sys4Argument(0,15),new Sys4Argument(0,0),new Sys4Argument(0,0)));
                   Syn(t28a.StopReason==Sys4VmStopReason.StepLimit&&(vm.NativeHostFlagsA5198&0x10)==0&&tr.FrameCount==f0+1&&vm.EntryControlState.Progress==9,"0x28 count0:0043A3D0 immediate draw/present,no bit0x10,progress9:"+t28a.StopLabel);
                   foreach(var (dir,cnt,want) in new[]{(5,64,"Native 0x28 direction above4 error report (407AB0/4034F0) is not modelled"),(2,64,"Native 0x28 stripe transition mode 10 (rows/default) remains unrecovered."),(0,60,"Native 0043CE80 inexact stripe division logging (57C0D8) is not modelled.")}){
                    var t=Run1(One(0x28,new Sys4Argument(0,src28),new Sys4Argument(0,15),new Sys4Argument(0,(uint)cnt),new Sys4Argument(0,(uint)dir)));
                    Syn(t.StopReason==Sys4VmStopReason.InvalidOperand&&t.StopLabel==want&&(vm.NativeHostFlagsA5198&0x10)==0,"0x28("+cnt+","+dir+") fails closed before bit0x10:"+t.StopLabel);}}
                  // Read-text database (46F690/46E410/46E530/46FB90/46F750) fixtures on a fresh owner.
                  var db=new Sys4NativeReadTextDb();var tbl=new[]{10,20,30,40};
                  var f1=db.FindBlock(30,tbl,4);var c1=db.Cursor474;var f2=db.FindBlock(10,tbl,4);var c2b=db.Cursor474;var f3=db.FindBlock(99,tbl,4);var c3=db.Cursor474;var f4=db.FindBlock(10,tbl,0);
                  Syn(f1==2&&c1==2&&f2==0&&c2b==0&&f3==-1&&c3==0&&f4==-1,"46E410 circular search from cursor474%count keeps the cursor on a hit;a full-cycle miss returns-1 at its start;count<1 returns-1");
                  db.Enqueue(5,1,4);db.Enqueue(5,-1,4);db.Enqueue(5,4,4);db.Drain();var m1=db.FlagsFor(5)!;
                  db.Enqueue(5,6,8);db.Drain();var m2=db.FlagsFor(5)!;db.Enqueue(5,2,3);db.Drain();var m3=db.FlagsFor(5)!;
                  Syn(m1.SequenceEqual(new[]{0,1,0,0})&&m2.SequenceEqual(new[]{0,1,0,0,0,0,1,0})&&m3.SequenceEqual(new[]{0,1,1,0,0,0,1,0})&&db.Head460==5&&db.High470==5&&db.DrainedCount==5,"46F750:index outside[0,count) ignored,new script int[count],index>=length reallocates to count copying old flags,smaller count keeps the array");
                  var dg=new Sys4NativeReadTextDb();for(var n=0;n<255;n++)dg.Enqueue(7,n,300);
                  Syn(dg.Capacity468==0x200&&dg.GrowthCount==1&&dg.Count464==255&&dg.Entry(254)==(7,254,300),"46E530 grows by0x100 when capacity<=count+2 and head<1");
                  var dc=new Sys4NativeReadTextDb();for(var n=0;n<254;n++)dc.Enqueue(7,n,300);dc.Drain();dc.Enqueue(8,3,4);
                  Syn(dc.Capacity468==0x100&&dc.CompactionCount==1&&dc.Count464==1&&dc.Head460==0&&dc.High470==0&&dc.Entry(0)==(8,3,4),"46E530 compacts (count-=head,470-=head clamped0,head=0) before growth when head>=1");
                 }
                 Syn(Sys4NativeAdvText.CentringClass(0x8142)==0&&Sys4NativeAdvText.CentringClass(0x8176)==0&&Sys4NativeAdvText.CentringClass(0x8175)==1&&Sys4NativeAdvText.CentringClass(0x816F)==1&&Sys4NativeAdvText.CentringClass(0x82A0)==-1&&Sys4NativeAdvText.CentringClass(0x41)==-1&&Sys4NativeAdvText.CentringClass(0x8145)==-1,"45C560 tables (VA57D1A0 closers index0,VA57D184 openers index1):8142/8176->0,8175/816F->1,82A0/8145 and single-byte->-1");
                 var emptyBefore=advText.RevealedRecords;var countE=l1.GlyphCount;advText.ShowImmediate(1,"",0x80000000u);Syn(l1.GlyphCount==countE&&advText.RevealedRecords==emptyBefore,"empty text:45B710 returns0 and reveal adds nothing");
                 var lateRejected=false;try{advText.PrepareText(gsSizedNodes[0],"Z");}catch(InvalidOperationException){lateRejected=true;}Syn(lateRejected,"sealed owner rejects gameplay-time glyph preparation");
                 var dupRejected=false;try{vm.AttachNativeAdvText(advText);}catch(InvalidOperationException){dupRejected=true;}Syn(dupRejected,"second ADV text owner attachment rejected");
                 Syn(vm.RandomState==rng,"synthetic checks leave RNG unchanged");
                 File.WriteAllText(Path.Combine(output,"native-adv-text506-synthetic.json"),JsonSerializer.Serialize(new{status="PASS",checks=synChecks,nodeOk,drawErr,preflight,authentic8BAt66B0=f9cBefore,scope="Post-acceptance single-instruction fixtures on the same VM/text/layout/font owners after the SC0000 frontier:0x7F/0x1B5/0x8B(text+564) semantics,0x197 identical/changed secondary rebuild,malformed rejection,current-epoch immediate draw and EndLine oracle,isolated preflight refusals (unprepared glyph/DBCS/auto line-feed) before mutation,timed 0x6E/004070A0 per-pass reveal,click completion and 59394 latch,0x72 caret arming/cadence/cell oracle and root-fixture read-mark refusal,read-text database search/enqueue/growth/compaction/mark semantics,empty text,sealing;no native pixel parity claim"}));
                 return;
                }
                var hoverPath=new[]{"6244:71","6630:75","663C:76","6648:77","6654:5B","6670:A0","66F0:51","670C:8F","7864:55","7878:55","788C:55","78A0:5A","78BC:5F","78D8:56","78F4:A0","79EC:51","7A08:5A","7A24:A0","7A7C:77","7A88:78","7A94:1A4","7AA8:5","6718:3","3C:7F","48:1B5","54:5A","70:A0","898:6E"};
                var at71=Array.IndexOf(gsTail,"6244:71");
                Check(gsError=="InvalidOperationException:GAMESTART stop UnsupportedOpcode@GSMES.BIN:898:show-text"&&gsLastDepth==3,"GAMESTART hover reaches GSMES native text output 0x6E@0x898 at external depth3 and fails closed");
                Check(at71>0&&gsTail[at71-1]=="6230:1F7"&&gsTail[^(hoverPath.Length-1)..].SequenceEqual(hoverPath.Skip(1)),"authored hover path 0x1F7,0x71,0x75/76/77,306C branch,0x8F->0x1E0A (0x77/0x78/0x1A4),call-script GSMES,0x7F/0x1B5 to 0x6E");
                Check(hoverLocals.l3F5==0&&hoverLocals.l3ED==gsX&&hoverLocals.l3EE==gsY&&hoverLocals.l3F4==0,"0x12E hover hit-test selects authored item0 (Start) at the injected point");
                Check(reset71!=null&&!callbackAt71&&context5800C[0]==136&&context5800C[2]==unchecked((int)gsReset71.WordOffset)&&context5800C[1]==-1&&context5800C.Skip(3).All(w=>w==-1),"nested 0x71 writes only the active slot2 record 5800C (root keeps its own;cleared slots stay -1)");
                Check(gsBlock.BlockResetCount==10&&gsBlock.LastBlockWordOffset==context5800C[2]&&gsBlock.FreshBlockOwnership&&gsBlock.NativeField7207C==0,"one additional pristine block reset;read-text latch stays clear");
                Check(gsFont.Size==22&&gsFont.Weight==700&&gsFont.Aspect==1&&gsFont.FontSize==22&&gsFont.FontWeight==700&&gsFont.RebuildGeneration-gsFontBefore.RebuildGeneration==5,"0x75/0x76/0x77/0x77/0x78 perform five prepared rebuilds on the bold size22 node");
                Check(fade.Mode1FBC==4&&(vm.NativeHostFlagsA5198&8)==0,"0x24 not reached;transition owner retains the completed 0x25 state");
                Check(startupSound.Diagnostics.Count==0&&startupSound.Protocol.Query(11)==1&&vm.RandomState==rng,"no Sound diagnostics;BGM ch11 playing;RNG unchanged");
                File.WriteAllText(Path.Combine(output,"native-gamestart502-hover.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_GAMESTART_HOVER_TO_GSMES_0x6E_FRONTIER",gsError,gsLastDepth,hoverLocals,reset71,callbackAt71,context5800C,gsFont,gsFontBefore,gsBlock,reset71WordOffset=gsReset71.WordOffset,gsX,gsY,gsHit,hoverOk,pressOk,releaseOk,gsSelection,fadeMode=fade.Mode1FBC,diagnostics=startupSound.Diagnostics.ToArray(),reports=transitionReports.ToArray(),rngUnchanged=vm.RandomState==rng,gsTrace=gsTail}));
                return;
               }
               var frontierInstruction=titleScript.Instructions.Single(i=>i.ByteOffset==8380);
               Check(frontierRejection=="Reached image source is not prepared."&&path.SequenceEqual(new[]{8352,8380})&&frontier.ActiveScriptId==titleResource&&frontierInstruction.Opcode==0x1f9&&frontierInstruction.Argument(0).Type==0&&frontierInstruction.Argument(0).RawValue==17746,"authored call label_819 reaches unprepared title image17746 set-texture; fail-closed research frontier");
               Check(startupSound.Diagnostics.Count==0&&startupSound.Attenuations.Select(a=>(a.Channel,a.Attenuation)).SequenceEqual(new[]{(1,0),(11,0)})&&startupSound.Se.ReadIdentity(1)==0x3443&&startupSound.Protocol.Query(11)==1&&vm.RandomState==rng,"native SE/BGM state retained across frontier; base attenuation0 requests only; RNG unchanged");
               File.WriteAllText(Path.Combine(output,"native-title363-sound.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_TITLE_NATIVE_SOUND",clipReports=startupSound.CodecDiagnostics.Count(d=>d=="clip"),seResource=seEntry,rejected=frontierRejection,path,stopReason=frontier.StopReason.ToString(),stopOpcode=frontier.StopOpcode,stopOffset=frontier.StopByteOffset,resumeOffset=frontier.ResumeByteOffset,executed=frontier.FrameExecutedInstructionCount,activeScript=frontier.ActiveScriptId,stopLabel=frontier.StopLabel,attenuations=startupSound.Attenuations.Select(a=>new[]{a.Channel,a.Attenuation}).ToArray(),diagnostics=startupSound.Diagnostics.ToArray(),codec=startupSound.CodecDiagnostics.Distinct().ToArray(),rngUnchanged=vm.RandomState==rng}));
              }
             }
            }
           }
          }
         }
        }
        Check(startupLoader!.InitializeCount==(prepareOpening?4:3)&&startupLoader.ResolveCount==startupLoader.ReleaseCount,"all authored startup image loads close archive leases");
        Check(creator.ConsumedOccurrenceCount==(followOp?12:resumeOpening?11:10)&&sources.TryReadTextSource(3,out var canvasGeometry)&&canvasGeometry!=null&&canvasGeometry.Width==1024&&canvasGeometry.Height==576&&canvasGeometry.NativeKind418==0,"actual ordinary shared canvas allocation owns exact geometry and reached occurrence count");
        sources.TryReadTextSource(3,out var geometry);
        var payload=host.RequireCurrentSourceForRead(3,geometry!);
        Check(payload.Token.PixelsDefined&&!payload.Token.WriteLocked&&sources.TryReadCreatedFlag728(3,out var created)&&created==1&&sources.TryReadResourceIdentity(3,out var canvasResource)&&canvasResource==-1,"authored full fill defines and unlocks created source without image identity");
        var canvasPixels=new byte[1024*576*4];raster.ReadSource(payload.Key,payload.Token,canvasPixels);
        for(var n=0;n<canvasPixels.Length;n+=4)Check(canvasPixels[n]==255&&canvasPixels[n+1]==255&&canvasPixels[n+2]==255&&canvasPixels[n+3]==255,"every shared canvas pixel opaque white");
        foreach(var pair in new[]{(12,17723),(15,17728),(17,17729)})Check(sources.TryReadResourceIdentity(pair.Item1,out var imageResource350)&&imageResource350==pair.Item2&&sources.TryReadColorKey71C(pair.Item1,out var imageKey350)&&imageKey350==0,"all actual startup image identities and native zero color keys");
        Check(vm.RandomState==rng&&raster.SourcePreparationCount==uploads&&rangeHost.Begins==0,"prepared canvas fill/load preserves RNG and has no active upload or manager draw");
        File.WriteAllText(Path.Combine(output,"native-startup-canvas350.json"),JsonSerializer.Serialize(new{status=prepareOpening?"PASS_SCOPED_NATIVE_OPENING_WAIT":prepareInitialRootRun?"PASS_SCOPED_NATIVE_INITIAL_ROOT_RUN":prepareCatalog?"PASS_SCOPED_NATIVE_BOOT_CATALOG":followInit2?"PASS_SCOPED_NATIVE_INIT2_CANVAS":"PASS_SCOPED_NATIVE_SHARED_CANVAS",checks,executed=trace.FrameExecutedInstructionCount,stopReason=trace.StopReason.ToString(),stopOpcode=trace.StopOpcode,stopOffset=trace.StopByteOffset,resumeOffset=trace.ResumeByteOffset,loaded=startupLoader.InitializeCount,created=creator.ConsumedOccurrenceCount,whitePixels=canvasPixels.Length/4,catalogFamilies=startupCatalog?.Count??0,preparedGdiCalls,activeGdiCallDelta=(startupCatalog?.NativeCallCount??0)+(startupGraph?.NativeCallCount??0)-preparedGdiCalls,rebuilds=startupFont!.RebuildGeneration,epochCurrent=startupFont.EpochCurrent,selectedFamilyMatchesCompiled=vm.TryGetGlobalString(0x279,out var selectedFamily)&&selectedFamily==startupFont.PreparedNode(0).Face,init2GlobalSha256,pixelSha256=Convert.ToHexString(SHA256.HashData(canvasPixels)),rngUnchanged=vm.RandomState==rng,activeUploadDelta=raster.SourcePreparationCount-uploads,scope="Same canonical startup VM executes authored1F8/20B source3 and remaining two1F9 loads using existing prepared creators/writers. Synthetic constructor/clock/unit-window profile only; research budget never native frame. Full boot/live manager/producer persistence/fresh native timing/video/gameplay acceptance open."}));return;
       }
       Check(trace.StopReason==Sys4VmStopReason.StepLimit&&trace.FrameExecutedInstructionCount==12156&&trace.ResumeByteOffset==2140,"research prefix ends after three native preloads before unprepared ordinary canvas creation; not authored frame boundary");
       Check(vm.NativePreloadCount==3,"all three authored context loads execute without activation");
       foreach(var item in script.Instructions.Where(i=>i.Opcode==6)){
        var slot=unchecked((int)item.Argument(1).RawValue);
        Check(vm.TryReadPreloadedContext(slot,out var preloadResource,out var parent,out var progress,out var restore,out var loadedFirst,out var last)&&preloadResource==unchecked((int)item.Argument(0).RawValue)&&parent==0&&progress==0&&restore==0&&loadedFirst==-1&&last==-1,"native context parent/progress/restore/history load ownership");
       }
       File.WriteAllText(Path.Combine(output,"native-startup-preload349.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_NATIVE_SCRIPT_PRELOAD",checks,executed=trace.FrameExecutedInstructionCount,stopReason=trace.StopReason.ToString(),stopOpcode=trace.StopOpcode,stopOffset=trace.StopByteOffset,loads=vm.NativePreloadCount,activations=vm.NativeContextActivationCount,rngUnchanged=vm.RandomState==rng,activeUploadDelta=raster.SourcePreparationCount-uploads,scope="Actual three6 preloads on same VM/input owner with prepared separate local banks; constructor codec recipe and owned debugger query. Synthetic1000 cold constructor clock, not native save timestamps. Load failure, active/negative slot replacement, complete loader/context persistence/full boot/factory/live timing/video/gameplay remain open."}));return;
      }
      Check(trace.StopReason==Sys4VmStopReason.UnsupportedOpcode&&trace.StopOpcode==6&&trace.StopByteOffset==2080&&trace.FrameExecutedInstructionCount==12153,"exact native loaded-context frontier");
      Check(background!.ColorWritten&&background.Mode55EA8==1&&background.Color55EAC==0&&backgroundBackend!.Consumed==2&&backgroundBackend.PreparedAt(0).Retired&&!backgroundBackend.Current!.Retired,"actual25A zero color retains second private lifetime after independent double recreation");
      long pixels=0;for(var n=0;n<2;n++){var p=backgroundBackend!.PreparedAt(n);var bytes=new byte[p.Token.Width*p.Token.Height*4];raster.ReadSource(p.Key,p.Token,bytes);for(var at=0;at<bytes.Length;at+=4){Check(bytes[at]==0&&bytes[at+1]==0&&bytes[at+2]==0&&bytes[at+3]==255,"native full private background opaque black pixels");pixels++;}}
      Check(vm.RandomState==rng&&raster.SourcePreparationCount==uploads&&rangeHost.Begins==0,"background uses only prepared private occurrences with no active upload/draw/RNG");
      Sys4VmTrace Color(params Sys4Argument[] args){vm.StartRootScript(new Sys4Script(script.Header,new[]{new Sys4Instruction(60,0x25a,"background-error-fixture",args)},64+8*args.Length),"BACKGROUND_FIXTURE.BIN");return vm.StepFrame(1);}
      Check(Color().StopReason==Sys4VmStopReason.InvalidOperand&&background.Color55EAC==0&&backgroundBackend!.Consumed==2,"malformed background rejects without native state/resource mutation");
      Check(Color(new Sys4Argument(12,0)).StopReason==Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==3&&background.Color55EAC==0&&backgroundBackend!.Consumed==2,"invalid color operand rejects before mode/color/recreation");
      var foreignRejected=false;try{new Sys4Vm().AttachNativeDisplayBackground(sources,background);}catch(InvalidOperationException){foreignRejected=true;}Check(foreignRejected,"foreign VM cannot attach private background owner");
      var duplicateRejected=false;try{vm.AttachNativeDisplayBackground(sources,background);}catch(InvalidOperationException){duplicateRejected=true;}Check(duplicateRejected,"same VM cannot silently replace private background owner");
      File.WriteAllText(Path.Combine(output,"native-startup-background348.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_NATIVE_PRIVATE_BACKGROUND",checks,pixels,executed=trace.FrameExecutedInstructionCount,stopReason=trace.StopReason.ToString(),stopOpcode=trace.StopOpcode,stopOffset=trace.StopByteOffset,occurrences=backgroundBackend!.Consumed,rebuilds=startupFont.RebuildGeneration,rngUnchanged=vm.RandomState==rng,activeUploadDelta=raster.SourcePreparationCount-uploads,scope="Actual25A same VM private B618, independent native recreation conditions,470/474 explicit cold window-mode0 dimensions. No ordinary source-bank alias, live manager draw/full window/factory/save/native timing/gameplay acceptance."}));return;
     }
     Check(trace.StopReason==Sys4VmStopReason.UnsupportedOpcode&&trace.StopOpcode==0x25a&&trace.StopByteOffset==2056&&trace.FrameExecutedInstructionCount==12151,"exact canonical startup background frontier");
     Check(deviceBindings!.VirtualKeyBinding(0x5a)==4&&deviceBindings.VirtualKeyBinding(0x43)==6&&deviceBindings.VirtualKeyBinding(0x58)==7&&deviceBindings.VirtualKeyBinding(0x21)==8&&deviceBindings.VirtualKeyBinding(0x22)==9&&deviceBindings.MouseBinding(1)==3,"actual authored keyboard/mouse bindings join same journal device owner");
     TestDeviceBindings347(root,script,vm,deviceBindings,Check);
     Check(vm.RandomState==rng&&raster.SourcePreparationCount==uploads&&rangeHost.Begins==0&&startupFont.RebuildGeneration==4,"binding tests preserve RNG, prepared resources and font owner");
     File.WriteAllText(Path.Combine(output,"native-startup-bindings347.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_NATIVE_DEVICE_BINDINGS",checks,executed=trace.FrameExecutedInstructionCount,stopReason=trace.StopReason.ToString(),stopOpcode=trace.StopOpcode,stopOffset=trace.StopByteOffset,rebuilds=startupFont.RebuildGeneration,rngUnchanged=vm.RandomState==rng,activeUploadDelta=raster.SourcePreparationCount-uploads,scope="Native10B/10C dispatch through actual recorded input proxy to same device binding owner.93 statically written scan/VK entries only; unknown slots unavailable. Cold native startup fixture, not live clock/factory/checkpoint/native rendered/gameplay acceptance."}));return;
    }
    Check(trace.StopReason==Sys4VmStopReason.UnsupportedOpcode&&trace.StopOpcode==0x10c&&trace.StopByteOffset==1756&&trace.FrameExecutedInstructionCount==12136,"exact canonical startup keyboard-map frontier");
    Check(startupFont!.RebuildGeneration==4&&startupFont.Current.Aspect==1&&startupFont.Current.CatalogIndex==-1&&startupFont.EpochCurrent,"actual startup78/2DB and configuration color/effect callbacks use same native font owner with empty catalog fallback");
    Check(!startupFont.Current.CopyRecordKnownness()[59]&&!startupFont.Current.CopyRecordKnownness()[119],"font graph preserves unwritten primary/rotated tails");
    var unknownRejected=false;try{startupFont.Current.ReadKnownLayoutByte(59);}catch(NotSupportedException){unknownRejected=true;}Check(unknownRejected&&startupFont.Current.ReadKnownLayoutByte(0)==startupFont.Current.Layout.ReadByte(0),"same font node distinguishes opaque tail from reached numeric writes");
    Sys4Script Control(uint op,params int[] args)=>new(script.Header,new[]{new Sys4Instruction(60,op,"adv-control-fixture",args.Select(x=>new Sys4Argument(0,unchecked((uint)x))).ToArray())},64+8*args.Length);
    var controlHistory=owner.HistoryCount;var oldCurrentHandle=owner.Require(1).Word(0x64);var oldCurrentFirst=owner.Require(1).Word(0x68);
    vm.StartRootScript(Control(0x212,0,-9),"ADV_CONTROL_FIXTURE.BIN");Check(vm.StepFrame(1).FrameExecutedInstructionCount==1&&vm.EntryControlState.Progress==5&&owner.RequireDirectSlot(0).Word(0x64)==unchecked((uint)-9)&&owner.Require(1).Word(0x64)==oldCurrentHandle,"native212 direct slot0 differs from current slot1, signed handles retained");
    vm.StartRootScript(Control(0x213,0,int.MinValue,-5),"ADV_CONTROL_FIXTURE.BIN");Check(vm.StepFrame(1).FrameExecutedInstructionCount==1&&vm.EntryControlState.Progress==7&&owner.RequireDirectSlot(0).Word(0x68)==unchecked((uint)int.MinValue)&&owner.RequireDirectSlot(0).Word(0x6c)==unchecked((uint)-5)&&owner.Require(1).Word(0x68)==oldCurrentFirst,"native213 direct range and signed words preserved without record creation");
    var cursor=owner.Require(1).Word(0x1c);vm.StartRootScript(Control(0x1c1,0,-17,int.MaxValue),"ADV_CONTROL_FIXTURE.BIN");Check(vm.StepFrame(1).FrameExecutedInstructionCount==1&&vm.EntryControlState.Progress==7&&owner.Require(1).Word(0x24)==unchecked((uint)-17)&&owner.Require(1).Word(0x28)==int.MaxValue&&owner.Require(1).Word(0x1c)==cursor&&owner.HistoryCount==controlHistory,"native1C1 slot0=current changes bounds only");
    foreach(var op in new uint[]{0x212,0x213,0x1c1}){vm.StartRootScript(Control(op),"ADV_CONTROL_FIXTURE.BIN");Check(vm.StepFrame(1).StopReason==Sys4VmStopReason.InvalidOperand&&owner.HistoryCount==controlHistory,"malformed numeric ADV controls reject before mutation");}
    vm.SetGlobalString(771,"Fixture");vm.StartRootScript(new Sys4Script(script.Header,new[]{new Sys4Instruction(60,0x2de,"catalog-query-fixture",new[]{new Sys4Argument(3,770),new Sys4Argument(5,771)})},80),"CATALOG_FIXTURE.BIN");Check(vm.StepFrame(1).FrameExecutedInstructionCount==1&&vm.TryGetGlobalInteger(770,out var absent)&&absent==-1,"native empty catalog lookup returns-1 for arbitrary family without encoding/enumeration");
    vm.StartRootScript(new Sys4Script(script.Header,new[]{new Sys4Instruction(60,0x2dc,"catalog-count-fixture",new[]{new Sys4Argument(3,770)})},72),"CATALOG_FIXTURE.BIN");Check(vm.StepFrame(1).StopReason==Sys4VmStopReason.UnsupportedOpcode,"unprepared catalog enumeration remains honest frontier");
    Check(vm.RandomState==rng&&raster.SourcePreparationCount==uploads&&rangeHost.Begins==0,"cold prepared font dispatch does not upload/draw/change RNG");
    File.WriteAllText(Path.Combine(output,"native-startup-font342.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_STARTUP_FONT_JOIN",checks,executed=trace.FrameExecutedInstructionCount,stopReason=trace.StopReason.ToString(),stopOpcode=trace.StopOpcode,stopOffset=trace.StopByteOffset,rebuilds=startupFont.RebuildGeneration,catalogIndex=startupFont.Current.CatalogIndex,knownBytes=startupFont.Current.CopyRecordKnownness().Count(x=>x),rngUnchanged=vm.RandomState==rng,activeUploadDelta=raster.SourcePreparationCount-uploads,scope="Effective compiled font and constructor-empty catalog, native bootstrap opaque-byte knownness, prepared first78/2DB callbacks on same VM/source/shared owner. Unit physical scale/window-mode0 research scope; no whole window/config startup, native clock, factory/save/video/gameplay acceptance."}));return;
   }
   Check(owner.WaitIndicatorFollowLastGlyph==1,"actual native startup indicator anchoring write");
   Check(trace.StopReason==Sys4VmStopReason.UnsupportedOpcode&&trace.StopOpcode==0x78&&trace.StopByteOffset==804&&trace.FrameExecutedInstructionCount==28,"exact native font-owner frontier");
   var indicator=owner.Require(1);var descriptor=Enumerable.Range(0,10).Select(n=>indicator.Word(0x3c+n*4)).ToArray();
   File.WriteAllText(Path.Combine(output,"native-indicator338-state.json"),JsonSerializer.Serialize(new{descriptor,period=owner.WaitIndicatorPeriod,progress=vm.EntryControlState.Progress}));
   Check(descriptor.SequenceEqual(new uint[]{12,0,0,30,30,2,unchecked((uint)-6),1,32,20})&&owner.WaitIndicatorPeriod==64,"authored indicator atlas and timer configuration");
   var savedHistory=owner.HistoryCount;var savedResets=owner.BlockResetCount;
   Sys4Script Indicator(params Sys4Argument[] args)=>new(script.Header,new[]{new Sys4Instruction(60,0x2bc,"indicator-fixture",args)},64+8*args.Length);
   foreach(var period in new[]{0,-7,64}){
    var words=new[]{0,-2,9,12,int.MaxValue,int.MinValue,2,-3,32,20,period};
    vm.StartRootScript(Indicator(words.Select(x=>new Sys4Argument(0,unchecked((uint)x))).ToArray()),"INDICATOR_FIXTURE.BIN");
    var t=vm.StepFrame(1);Check(t.FrameExecutedInstructionCount==1&&t.StopReason!=Sys4VmStopReason.InvalidOperand&&t.StopReason!=Sys4VmStopReason.UnsupportedOpcode&&vm.EntryControlState.Progress==23&&owner.WaitIndicatorPeriod==(period==0?1:period),"native period zero coercion and signed preservation");
    Check(indicator.Word(0x48)==unchecked((uint)(int.MinValue+1))&&indicator.Word(0x4c)==unchecked((uint)(int.MaxValue-2))&&indicator.Word(0x50)==unchecked((uint)-2)&&indicator.Word(0x54)==9,"native wrapped atlas bounds and zero=current slot");
   }
   var beforeMalformed=Enumerable.Range(0,10).Select(n=>indicator.Word(0x3c+n*4)).ToArray();
   vm.StartRootScript(Indicator(),"INDICATOR_FIXTURE.BIN");Check(vm.StepFrame(1).StopReason==Sys4VmStopReason.InvalidOperand&&owner.WaitIndicatorPeriod==64,"malformed configuration rejects before timer mutation");
   var partial=Enumerable.Range(0,11).Select(_=>new Sys4Argument(0,0)).ToArray();partial[9]=new Sys4Argument(12,0);partial[10]=new Sys4Argument(0,37);
   vm.StartRootScript(Indicator(partial),"INDICATOR_FIXTURE.BIN");Check(vm.StepFrame(1).StopReason==Sys4VmStopReason.InvalidOperand&&owner.WaitIndicatorPeriod==37&&beforeMalformed.SequenceEqual(Enumerable.Range(0,10).Select(n=>indicator.Word(0x3c+n*4))),"native timer write precedes later failing operand read; layout remains unchanged");
   Check(owner.HistoryCount==savedHistory&&owner.BlockResetCount==savedResets,"indicator configuration does not reset text or history");
   foreach(var value in new[]{0,1,-9,int.MaxValue}){
    vm.StartRootScript(new Sys4Script(script.Header,new[]{new Sys4Instruction(60,0x1b1,"anchor-fixture",new[]{new Sys4Argument(0,unchecked((uint)value))})},72),"ANCHOR_FIXTURE.BIN");
    Check(vm.StepFrame(1).FrameExecutedInstructionCount==1&&vm.EntryControlState.Progress==3&&owner.WaitIndicatorFollowLastGlyph==value,"native anchor setter preserves raw signed value without boolean coercion");
   }
   vm.StartRootScript(new Sys4Script(script.Header,new[]{new Sys4Instruction(60,0x1b1,"anchor-fixture",Array.Empty<Sys4Argument>())},64),"ANCHOR_FIXTURE.BIN");
   Check(vm.StepFrame(1).StopReason==Sys4VmStopReason.InvalidOperand&&owner.WaitIndicatorFollowLastGlyph==int.MaxValue,"malformed anchor setter rejects before mutation");
   Check(owner.BlockResetCount==9&&startupLoader!.InitializeCount==1&&startupLoader.ResolveCount==startupLoader.ReleaseCount,"actual first startup image load and closed archive lease");
   Check(sources.TryReadResourceIdentity(12,out var resource)&&resource==17723&&sources.TryReadColorKey71C(12,out var packed)&&packed==0u,"native loaded startup source metadata");
   Check(vm.RandomState==rng&&raster.SourcePreparationCount==uploads&&rangeHost.Begins==0,"prepared startup load does not upload/draw/change RNG in active slice");
   File.WriteAllText(Path.Combine(output,"native-startup-images337.json"),JsonSerializer.Serialize(new{status="PASS_STARTUP_IMAGE_PREPARATION_SCOPE",checks,images=imageFacts.Count,loaded=startupLoader.InitializeCount,executed=trace.FrameExecutedInstructionCount,stopReason=trace.StopReason.ToString(),stopOpcode=trace.StopOpcode,stopOffset=trace.StopByteOffset,imageFacts,rngUnchanged=vm.RandomState==rng,activeUploadDelta=raster.SourcePreparationCount-uploads,scope="Effective SYSTEM4 literal ordinary image recipes prepared cold from immutable VFS; actual canonical startup source12 load executed. Native clock and root configuration remain explicit fixture; honest next owner frontier, no production/save/video/gameplay acceptance."}));return;
  }
  if(!resetBlocks)Check(trace.StopReason==Sys4VmStopReason.UnsupportedOpcode&&trace.StopOpcode==0x71&&trace.StopByteOffset==508&&trace.FrameExecutedInstructionCount==14,"authentic startup advances five prior operations/nine definitions then honest71 stop");
  else Check(trace.StopReason==Sys4VmStopReason.InvalidOperand&&trace.StopOpcode==0x1f9&&trace.StopByteOffset==644&&trace.FrameExecutedInstructionCount==24,"authentic startup advances nine canonical resets and subtraction then rejects unprepared1F9 source load");
  Check(owner.CurrentSlot==1&&owner.HistoryCount==(resetBlocks?18:9)&&owner.ReadHistoryCursor()==(resetBlocks?17:8)&&creator.ConsumedOccurrenceCount==9,"native bootstrap current slot/history/allocation ownership");
  long zeroPixels=0;
  for(var n=0;n<definitions.Length;n++){
   var a=definitions[n].Arguments.Select(x=>unchecked((int)x.RawValue)).ToArray();var id=a[0];var layout=owner.Require(id);Check(owner.HistoryAt(n)==(id,0)&&owner.GroupStart(id),"actual retained boundary and group-start marker");
   foreach(var pair in new[]{(0xc,a[3]),(0x10,a[4]),(0x14,a[1]),(0x18,a[2]),(0x24,a[1]),(0x28,a[2]),(0x7c,a[1]),(0x80,a[2]),(0x1c,10),(0x20,15)})Check(layout.Word(pair.Item1)==unchecked((uint)pair.Item2),"native layout writes/defaults");
   Check(sources.TryReadTextSource(id+20,out var g)&&g!=null&&g.Width==a[1]&&g.Height==a[2]&&g.NativeKind418==0,"canonical ordinary font surface geometry");var payload=host.RequireCurrentSourceForRead(id+20,g!);
   if(!resetBlocks)Check(!payload.Token.PixelsDefined,"definition preserves undefined allocation bytes; no unowned clear");
   else {
    Check(payload.Token.PixelsDefined&&!payload.Token.WriteLocked,"native71 authored pitch/height clear fully defines and unlocks source");
    var bytes=new byte[a[1]*a[2]*4];raster.ReadSource(payload.Key,payload.Token,bytes);Check(bytes.All(b=>b==0),"all authored font-source RGBA pixels zero");zeroPixels+=bytes.Length/4;
    Check(owner.HistoryAt(9+n)==(id,0)&&layout.ResetRecordWritten,"native reset boundary ownership");
    Check(Enumerable.Range(0,5).Select(w=>layout.ResetRecordWord(w)).SequenceEqual(new uint[]{0,10,15,(uint)a[1],(uint)a[2]}),"all five native reset-record words");
   }
  }
  var historyCount=owner.HistoryCount;
  var first=owner.Require(1);var before=first.Word(0x24);owner.SetDeferredCursor(0,-7,19);Check(first.Word(0x1c)==unchecked((uint)-7)&&first.Word(0x20)==19&&first.Word(0x24)==before&&owner.HistoryCount==historyCount,"native79 zero=current and deferred pair only");
  Check(vm.RandomState==rng&&raster.SourcePreparationCount==uploads&&rangeHost.Begins==0,"startup fixture preserves RNG and no active uploads/unrelated draws");
  var scalar=new Sys4Vm();scalar.TextState.ReadTextSkipMatchesCurrentBlock=true;
  Sys4Script Setting(uint op,params Sys4Argument[] args)=>new(script.Header,new[]{new Sys4Instruction(60,op,"numeric-setting",args)},64+8*args.Length);
  foreach(var value in new[]{1,0}){
   scalar.StartRootScript(Setting(0x1ca,new Sys4Argument(0,unchecked((uint)value))),"SETTING_FIXTURE.BIN");var t=scalar.StepFrame(1);Check(t.FrameExecutedInstructionCount==1&&scalar.EntryControlState.Progress==3&&scalar.TextState.ReadTextSkipEnabled==(value!=0),"native boolean read-skip setter");
   scalar.StartRootScript(Setting(0x1cb,new Sys4Argument(3,77)),"SETTING_FIXTURE.BIN");scalar.StepFrame(1);Check(scalar.TryGetGlobalInteger(77,out var got)&&got==value&&scalar.TextState.ReadTextSkipMatchesCurrentBlock,"setting/query preserves independent block read match");
  }
  scalar.StartRootScript(Setting(0x1ca,new Sys4Argument(0,2)),"SETTING_FIXTURE.BIN");Check(scalar.StepFrame(1).StopReason==Sys4VmStopReason.InvalidOperand&&!scalar.TextState.ReadTextSkipEnabled,"unrecovered nonboolean setting rejects without mutation");
  scalar.StartRootScript(Setting(0x1ca),"SETTING_FIXTURE.BIN");Check(scalar.StepFrame(1).StopReason==Sys4VmStopReason.InvalidOperand&&!scalar.TextState.ReadTextSkipEnabled,"malformed setting rejects");
  vm.StartRootScript(Setting(0x79,new Sys4Argument(0,0),new Sys4Argument(0,3),new Sys4Argument(0,5)),"LAYOUT_FIXTURE.BIN");Check(vm.StepFrame(1).FrameExecutedInstructionCount==1&&vm.EntryControlState.Progress==7&&first.Word(0x1c)==3&&first.Word(0x20)==5&&owner.HistoryCount==historyCount,"actual79 full VM deferred cursor dispatch");
  if(resetBlocks){
   Check(owner.BlockResetCount==9&&owner.LastBlockWordOffset==136&&vm.TextState.NativeField7207C==0&&vm.TextState.BeginBlockCount==0,"canonical native snapshots/read-skip branch; no legacy BeginBlock fallback");
   Check(registry.Count==1&&registry.IdAt(0)==1,"zero-count glyph range erases exactly record0");
   for(var n=0;n<300;n++)Check(owner.LegacyBackupWord(n)==(n%3==0?uint.MaxValue:0u),"complete legacy inline descriptor backup");
   for(var id=0;id<1000;id++)for(var w=0;w<5;w++){var expected=w==0?uint.MaxValue:w==4&&id>=21&&id<=29?1u:0u;Check(sources.TryReadDescriptorBackup(id,w,out var got)&&got==expected,"all five canonical descriptor words copied without guessed metadata");}
   var rejectedReset=false;try{sources.InitializeFreshNativeDescriptors();}catch(InvalidOperationException){rejectedReset=true;}Check(rejectedReset,"reinitialization cannot overwrite reached source writes");
   vm.TextState.ReadTextSkipEnabled=true;vm.StartRootScript(Setting(0x71,new Sys4Argument(0,1)),"RESET_FIXTURE.BIN");Check(vm.StepFrame(1).StopReason==Sys4VmStopReason.UnsupportedOpcode&&owner.BlockResetCount==9,"unrecovered read-text query rejects without legacy or guessed match");
   vm.TextState.ReadTextSkipEnabled=false;vm.StartRootScript(Setting(0x71),"RESET_FIXTURE.BIN");Check(vm.StepFrame(1).StopReason==Sys4VmStopReason.InvalidOperand&&owner.BlockResetCount==9,"malformed native reset rejects");
   foreach(var enabled in new[]{0,1}){
    vm.StartRootScript(Setting(0x1bb,new Sys4Argument(0,(uint)enabled)),"HISTORY_FIXTURE.BIN");Check(vm.StepFrame(1).FrameExecutedInstructionCount==1&&vm.EntryControlState.Progress==3&&vm.TbState==(enabled==0?0x80000000u:0),"native1BB uses same VM history flag owner");
    var previousHistory=owner.HistoryCount;vm.StartRootScript(Setting(0x71,new Sys4Argument(0,0)),"RESET_FIXTURE.BIN");Check(vm.StepFrame(1).FrameExecutedInstructionCount==1&&vm.EntryControlState.Progress==3&&owner.HistoryCount==previousHistory+enabled,"native reset zero=current and exact flag-controlled history");
    Check(Enumerable.Range(0,5).Select(w=>first.ResetRecordWord(w)).SequenceEqual(new uint[]{0,3,5,(uint)before,108}),"deferred79 cursor feeds actual five-word reset");
    Check(sources.TryReadLockedSourceB610(out var locked)&&locked==-1,"native reset leaves B610 unlocked sentinel");
   }
   vm.StartRootScript(Setting(0x1bb,new Sys4Argument(0,2)),"HISTORY_FIXTURE.BIN");Check(vm.StepFrame(1).StopReason==Sys4VmStopReason.InvalidOperand&&vm.TbState==0,"unrecovered history-flag input rejects without mutation");
   File.WriteAllText(Path.Combine(output,"native-adv-reset336.json"),JsonSerializer.Serialize(new{status="PASS_NATIVE_ADV_PRISTINE_RESET_SCOPE",checks,layouts=9,resets=9,history=historyCount,zeroPixels,executed=trace.FrameExecutedInstructionCount,stopOpcode=trace.StopOpcode,stopOffset=trace.StopByteOffset,rngUnchanged=vm.RandomState==rng,activeUploadDelta=raster.SourcePreparationCount-uploads,scope="Reached explicit native40C2B0 descriptor/read-text startup initialization plus actual nine71 operations, full physical pitch/height zeroing, glyph range/history and both descriptor snapshots. Pristine retained text/empty read-history/disabled read-skip scope only; synthetic clock, no factory/save/native video/gameplay acceptance."}));return;
  }

  File.WriteAllText(Path.Combine(output,"native-adv-startup334.json"),JsonSerializer.Serialize(new{status="PASS_NATIVE_ADV_STARTUP_LAYOUT_SCOPE",checks,layouts=9,history=owner.HistoryCount,occurrences=creator.ConsumedOccurrenceCount,executed=trace.FrameExecutedInstructionCount,stopOpcode=0x71,stopOffset=508,rngUnchanged=vm.RandomState==rng,activeUploadDelta=raster.SourcePreparationCount-uploads,scope="Actual first14 SYSTEM4 operations with native clock fixture/canonical nine physical ordinary font allocations and native layout/history defaults. Native71 glyph/reset/read-text ownership remains honest unsupported; no native timing/factory/save/gameplay acceptance."}));
 }

 private static void TestDeviceBindings347(string root,Sys4Script script,Sys4Vm vm,Sys4NativeDeviceInput device,Action<bool,string> check)
 {
  using var map=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeScanCode347.json")));
  var pairs=map.RootElement.GetProperty("pairs").EnumerateObject().ToDictionary(p=>int.Parse(p.Name),p=>p.Value.GetInt32());
  check(pairs.Count==93,"native static table contains exactly93 written entries");
  for(var scan=0;scan<256;scan++){
   var known=Sys4NativeDeviceInput.TryNativeScanCode(scan,out var key);
   check(known==pairs.TryGetValue(scan,out var expected)&&(!known||key==expected),"complete written/unwritten native scan bank versus static oracle");
  }
  foreach(var scan in new[]{-1,256,int.MinValue,int.MaxValue})check(!Sys4NativeDeviceInput.TryNativeScanCode(scan,out _),"unrecovered out-of-bank scans stay unavailable");
  Sys4VmTrace Run(uint op,params Sys4Argument[] args){vm.StartRootScript(new Sys4Script(script.Header,new[]{new Sys4Instruction(60,op,"device-binding-fixture",args)},64+8*args.Length),"DEVICE_BINDING_FIXTURE.BIN");return vm.StepFrame(1);}
  Sys4Argument Literal(int value)=>new(0,unchecked((uint)value));
  var before=device.VirtualKeyBinding(0x5a);
  foreach(var action in new[]{-1,32,int.MinValue,int.MaxValue}){
   var t=Run(0x10c,Literal(action),Literal(0x2c));check(t.StopReason==Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==5&&device.VirtualKeyBinding(0x5a)==before,"keyboard unsigned action guard preserves map");
   t=Run(0x10b,Literal(action),Literal(int.MaxValue));check(t.FrameExecutedInstructionCount==1&&t.StopReason!=Sys4VmStopReason.InvalidOperand&&t.StopReason!=Sys4VmStopReason.UnsupportedOpcode&&device.MouseBinding(1)==3,"mouse invalid action ignores even out-of-bank index");
  }
  foreach(var op in new uint[]{0x10b,0x10c}){
   var t=Run(op);check(t.StopReason==Sys4VmStopReason.InvalidOperand,"malformed bindings reject");
   var second=Run(op,Literal(4),new Sys4Argument(13,0));
   var both=Run(op,new Sys4Argument(12,0),new Sys4Argument(13,0));
   check(second.StopReason==Sys4VmStopReason.InvalidOperand&&both.StopReason==second.StopReason&&both.StopLabel==second.StopLabel&&device.VirtualKeyBinding(0x5a)==before&&device.MouseBinding(1)==3,"native second operand read precedes first and mutation");
  }
  check(Run(0x10c,Literal(4),Literal(13)).StopReason==Sys4VmStopReason.UnsupportedOpcode,"unwritten scan is honest unsupported frontier");
  check(Run(0x10b,Literal(4),Literal(32)).StopReason==Sys4VmStopReason.UnsupportedOpcode,"unrecovered mouse bank overflow is honest unsupported frontier");
  var (journal,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new InvalidOperationException("Unexpected binding clock sleep"));
  var proxy=(ISys4NativeDeviceBindingHost)clock.BindInput(()=>0,device);
  check(proxy.BindingsAvailable&&proxy.TryBindScanCode(31,0x2c,out var error)&&error==null&&device.VirtualKeyBinding(0x5a)==31&&journal.Count==0,"recorded setter forwards same owner without clock observation");
  var foreign=new Sys4NativeDeviceInput(false,false);var rejected=false;
  try{clock.BindInput(()=>0,device,foreign);}catch(InvalidOperationException){rejected=true;}
  check(rejected,"recording rejects foreign binding owner");
  var noOwner=(ISys4NativeDeviceBindingHost)journal.Replay().BindInput(()=>0);
  check(!noOwner.BindingsAvailable&&!noOwner.TryBindScanCode(7,0x2c,out _),"replay without explicit binding owner cannot invent state");
  var replay=(ISys4NativeDeviceBindingHost)journal.Replay().BindInput(()=>0,replayBindings:foreign);
  check(replay.BindingsAvailable&&replay.TryBindScanCode(31,0x2c,out error)&&error==null&&foreign.VirtualKeyBinding(0x5a)==31&&journal.Count==0,"explicit replay owner deterministically receives same setter without synthesized observations");
  check(replay.TryBindMouse(7,1,out error)&&error==null&&foreign.MouseBinding(1)==7&&device.MouseBinding(1)==3,"replay bindings remain separate from live owner");
  check(proxy.TryBindScanCode(before,0x2c,out _)&&device.VirtualKeyBinding(0x5a)==before,"focused tests restore accepted authored map");
 }
 internal static void TestTransientCleanup(Sys4Header header,string output)
 {
  var checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("Native transient cleanup: "+why);}
  var vm=new Sys4Vm();vm.EnableNativeInputBankShadow();
  Sys4Script Script(params Sys4Argument[] args)=>new(header,new[]{new Sys4Instruction(60,0x23d,"numeric-cleanup",args)},64+8*args.Length);
  vm.StartRootScript(Script(),"CLEANUP_FIXTURE.BIN");
  var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var registry=new Sys4NativeRecordRegistry(manager);var sources=registry.Surfaces;sources.InitializeFreshNativeOwnership();
  var state=new Sys4NativeConfiguredViewState(manager);var identity=new uint[16];for(var n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0;
  var view=new Sys4PreparedConfiguredViewHost(state,manager,identity,()=>new Sys4NativeAdjustedPivot(0,0,0));var host=new RangeHost(view,manager,state,registry);
  var range=new Sys4NativeRangeRenderPass(vm.RenderState,registry,new Sys4NativeDeviceSceneState(0,0,0),manager,host);var queue=new Sys4NativeSurfaceTransitionQueue(manager);var wait=new Sys4PreparedGraphicsWaitHost(vm,manager,range,()=>0);
  var (_,journal)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new InvalidOperationException("Unexpected cleanup sleep"));
  vm.AttachRecordedNativePresentation(journal.Bind(()=>0),(ISys4NativeFlaggedInputHost)journal.BindInput(()=>0,new Input()),journal.BindBgm(()=>0,new Bgm()),()=>true,wait,queue,_=>{},range);
  var order=new List<string>();var retained=new Dictionary<int,Sys4NativeSurfaceGeometry>();
  foreach(var id in new[]{0,41,42,43,999}){var slot=id;var g=sources.CaptureForSetup(slot,1,1,new Sys4NativeSourceRectangle(0,0,1,1));retained.Add(slot,g);sources.CaptureReleaseFactsForSetup(slot,123+slot,slot==42?1:0,()=>order.Add("movie"+slot),()=>order.Add("source"+slot));}
  var rng=vm.RandomState;var trace=vm.StepFrame(1);
  Check(trace.FrameExecutedInstructionCount==1&&trace.StopReason!=Sys4VmStopReason.UnsupportedOpcode&&trace.StopReason!=Sys4VmStopReason.InvalidOperand,"actual native full VM dispatch");
  Check(order.SequenceEqual(new[]{"movie42","movie43","source43","movie999","source999"}),"native ascending movie-before-source order, protected slots and release lock");
  for(var id=0;id<1000;id++){var expected=id==0||id==41||id==42?123+id:-1;Check(sources.TryReadResourceIdentity(id,out var value)==(id>=42||retained.ContainsKey(id)),"exact knownness after reached cleanup");if(id>=42||retained.ContainsKey(id))Check(value==expected,"identity release or retained lock");}
  Check(sources.IsCurrent(0,retained[0])&&sources.IsCurrent(41,retained[41])&&sources.IsCurrent(42,retained[42])&&!sources.IsCurrent(43,retained[43])&&!sources.IsCurrent(999,retained[999]),"exact source lifetimes");
  vm.StartRootScript(Script(),"CLEANUP_FIXTURE.BIN");vm.StepFrame(1);Check(order.Count==5,"second cleanup does not repeat destructors");
  vm.StartRootScript(Script(new Sys4Argument(0,1)),"CLEANUP_FIXTURE.BIN");trace=vm.StepFrame(1);Check(trace.StopReason==Sys4VmStopReason.InvalidOperand&&order.Count==5,"malformed cleanup rejects before mutation");
  Check(vm.RandomState==rng&&host.Begins==0&&host.Visits==0,"cleanup preserves RNG and performs no unrelated manager/draw");
  var unknown=new Sys4NativeRecordRegistry(new Sys4NativeGraphicsWaitState());
  Check(!vm.ReplayColdRawForOwnedProbe(unknown,Script(),Script().Instructions[0],out var error)&&error=="Native transient movie ownership is not captured","unknown owner rejects without invented empty movie state");
  File.WriteAllText(Path.Combine(output,"native-transient-cleanup332.json"),JsonSerializer.Serialize(new{status="PASS_NATIVE_TRANSIENT_CLEANUP",checks,firstSlot=42,endSlot=1000,order,rngUnchanged=vm.RandomState==rng,scope="Full VM canonical dispatch, release locks, movie/source retirement order, knownness, repeats and malformed/unknown ownership; synthetic numeric fixture, no native gameplay acceptance."}));
 }
 private static string GlobalDigest(Sys4GlobalDataSnapshot snapshot){
  using var stream=new MemoryStream();using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true)){
   writer.Write(snapshot.Integers.Count);foreach(var pair in snapshot.Integers.OrderBy(p=>p.Key)){writer.Write(pair.Key);writer.Write(pair.Value);}
   writer.Write(snapshot.Floats.Count);foreach(var pair in snapshot.Floats.OrderBy(p=>p.Key)){writer.Write(pair.Key);writer.Write(pair.Value);}
   writer.Write(snapshot.Strings.Count);foreach(var pair in snapshot.Strings.OrderBy(p=>p.Key)){writer.Write(pair.Key);writer.Write(pair.Value);}
  }return Convert.ToHexString(SHA256.HashData(stream.ToArray()));
 }
 private static string ViewDigest(Sys4NativeConfiguredViewState state){using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true)){writer.Write(state.First428);writer.Write(state.Count42C);for(var w=0;w<185;w++)writer.Write(state.RecordWord(w*4));}return Convert.ToHexString(SHA256.HashData(bytes.ToArray()));}
 private void Check(bool ok,string why){Checks++;if(!ok)throw new InvalidOperationException("Joined raw326: "+why);}
}
// Tools-only access to existing canonical setter; no production dispatch change.
namespace Kamidori.Scripting
{
 public sealed partial class Sys4Vm
 {
  internal void AttachColdNativeViewForOwnedProbe(Sys4NativeConfiguredViewState view){if(_nativeConfiguredViewState!=null)throw new InvalidOperationException("Cold view already attached");_nativeConfiguredViewState=view;}
  internal bool ReplayColdRawForOwnedProbe(Sys4NativeRecordRegistry records,Sys4Script script,Sys4Instruction instruction,out string? error)=>instruction.Opcode switch {0x229=>TryFieldViewSetupInstruction(instruction,out error),0x22a or 0x22c=>TryFieldVectorInstruction(instruction,out error),0x22d or 0x22f=>TryTimedFieldVectorInstruction(instruction,out error),_=>TryNativeRawRecordInstruction(records,script,instruction,out error)};
 }
}
