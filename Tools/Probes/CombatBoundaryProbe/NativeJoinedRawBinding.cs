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
  var ownedClock=1000u;var lastModalSleepTicks=0L;var titleShortSleeps=false;var titleShortSleepCount=0;var titleSleepTicks=0L;var (startupJournal,journal)=WorkspaceHostClockJournal.Record(0,vm.TimerState.VirtualTimeMilliseconds,()=>ownedClock,duration=>{if(titleShortSleeps&&duration is >0 and <10){titleShortSleepCount++;var sleptAt=Stopwatch.GetTimestamp();Thread.Sleep((int)duration);titleSleepTicks+=Stopwatch.GetTimestamp()-sleptAt;return;}if(!playOpening||duration!=0)throw new InvalidOperationException("Unexpected startup fixture sleep");var sleepBegan=Stopwatch.GetTimestamp();Thread.Sleep(0);lastModalSleepTicks=Stopwatch.GetTimestamp()-sleepBegan;});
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
  Sys4PreparedNativeRenderTargets? openingTargets=null;
  var host=new Sys4PreparedRecordRasterHost(registry,manager,view,sprite,_=>renderOpening?new Sys4NativeSpriteDrawFacts(1,openingTargets!.SelectedSourceId??throw new InvalidOperationException("Opening target ownership lost"),0,0,false,false,new Sys4NativeWindowGeometry(1,0,0,0,1,1),identity,identity,identity,identity):facts);
  var writer=new Sys4PreparedNativeSurfaceWriter(sources,host,raster);sources.PrepareWriter(writer);
  if(renderOpening){openingTargets=new Sys4PreparedNativeRenderTargets(sources,host,raster);openingTargets.BindBackbufferForSetup(1,initialTarget);}
  var creator=new Sys4PreparedNativeSurfaceCreation(sources,host,raster,writer,openingTargets);sources.PrepareCreator(creator);
  Sys4NativeRangeRenderPass? openingRange=null;Sys4NativeTargetTransition? openingTransition=null;var transitionReports=new List<string>();
  var captureOpeningFrames=true;
  var openingPresentedPixels=renderOpening?new byte[initialTarget.Width*initialTarget.Height*4]:Array.Empty<byte>();
  Sys4NativeDeviceProfile? openingProfile=null;var gameStartTargetKeys=new List<ulong>();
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
   var targetHost=new Sys4PreparedType0QueueHost(raster,queue,initialization,matrix,targetMap,new Dictionary<int,ulong>(),-1,0,0,0,(id,configured)=>host.DrawForQueue(id,configured),state,manager,registry,openingTargets);
   var device=new Sys4NativeDeviceSceneState(0,0,0);
   var worker=new Sys4NativeType0QueueWorker(vm.RenderState,registry,queue,device,manager,targetHost);
   var preparedRangeHost=new Sys4PreparedRangeRenderHost(targetHost,worker,queue,initialization,manager,1,0,0,registry,host,()=>throw new InvalidOperationException("Unprepared opening overlay"),()=>throw new InvalidOperationException("Unprepared window38 publication"),()=>{if(captureOpeningFrames)raster.Read(1,openingPresentedPixels);if(raster.PresentDeviceBackbuffer()<0)throw new InvalidOperationException("Owned opening Present failed");},view);
   openingRange=new Sys4NativeRangeRenderPass(vm.RenderState,registry,device,manager,preparedRangeHost);
   openingTransition=new Sys4NativeTargetTransition(new Sys4PreparedTargetTransitionHost(openingRange,preparedRangeHost,device,host,1,transitionReports.Add),1024,576);
  }
  if(resumeOpening){
   Check(renderOpening&&openingRange!=null,"authored wait resume requires actual canonical physical range owner");
   wait=new Sys4PreparedGraphicsWaitHost(vm,manager,openingRange!,()=>0);
   vm.AttachRecordedNativePresentation(journal.Bind(()=>0),(ISys4NativeFlaggedInputHost)journal.BindInput(()=>0,deviceBindings!),journal.BindBgm(()=>0,startupSound?.Music??new Bgm()),()=>true,wait,queue,_=>throw new InvalidOperationException("Unprepared authored transition target"),openingRange!);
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
  var imageFacts=new List<object>();Sys4PreparedCachedImageLoader? startupLoader=null;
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
    if(prepareTitleImages){pending.Enqueue(17738);while(pending.Count!=0){var scriptResource=pending.Dequeue();if(!seen.Add(scriptResource))continue;foreach(var call in vm.ExternalScriptResolver(scriptResource).Script.Instructions.Where(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0))pending.Enqueue(unchecked((int)call.Argument(0).RawValue));}}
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
     }
    }
   }
   graph.Seal();startupGraph=graph;
   vm.TextState.SetFontFace(initial.Face);vm.TextState.SetFontSize(24);vm.TextState.SetFontWeightEnabled(0);vm.TextState.SetNativeField313D0(0);vm.TextState.SetNativeField55C(1);
   var gm=Enumerable.Range(0,20).Select(b=>layout.ReadByte(336+b)).ToArray();var shared=new Sys4PreparedNativeDirectTextState(vm,sources,Array.Empty<Sys4PreparedNativeDirectGlyph>(),gm,0,0,Sys4PreparedNativeFont.SelectFormat(1,0));
   startupFont=new Sys4PreparedNativeFontSession(vm,sources,shared,graph);vm.PrepareNativeFontCommands(startupFont);
  }
  if(resetBlocks){owner.InitializeFreshBlockOwnership();registry.EnsureForCommand(0);registry.EnsureForCommand(1);vm.TextState.SetNativeField7207C(1);}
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
                var idle=new List<object>();titleShortSleeps=true;var dispatchBefore=vm.TimerState.CallbackDispatchCount;string? idleHash=null;var callbackPasses=new List<int>();var titleMax=0.0;var titleSleepMax=0.0;
                for(var pass=0;pass<24;pass++){
                 var began=Stopwatch.GetTimestamp();var sleptBefore=titleSleepTicks;var dispatched=vm.TimerState.CallbackDispatchCount;var step=vm.StepFrame(250000);var callback=vm.TimerState.CallbackDispatchCount-dispatched;
                 ownedClock+=16;var drawClock=vm.TimerState.ObserveNativeManager();manager.CaptureManagerClock(drawClock);Check(openingRange!.ExecuteFrame(drawClock),"TITLE idle manager frame");openingTargets!.SelectCurrent(-1);
                 // Budget is port processing; the authored sleep(1) is a native wait (Windows timer granularity) timed separately.
                 var slept=(titleSleepTicks-sleptBefore)*1000.0/Stopwatch.Frequency;var ms=(Stopwatch.GetTimestamp()-began)*1000.0/Stopwatch.Frequency-slept;titleMax=Math.Max(titleMax,ms);titleSleepMax=Math.Max(titleSleepMax,slept);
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
                Check(startupSound.Diagnostics.Count==0,"TITLE idle no Sound diagnostics");Check(startupSound.Attenuations.Select(x=>(x.Channel,x.Attenuation)).SequenceEqual(new[]{(1,0),(11,0),(2,0)}),"base attenuation requests only");Check(startupSound.Protocol.Query(11)==1,"BGM channel11 keeps playing");Check(vm.RandomState==rng,"RNG unchanged");Check(titleMax<=16.67,"TITLE idle processing meets frame budget");
                File.WriteAllText(Path.Combine(output,"native-title364-menu.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_TITLE_MENU_IDLE",waitOffset=9936,fadeSamples=titleSamples,image17747PixelSha256=titleImage17747,postWaitSteps=path.Count,idleOffset=1052,idle,callbackPasses,shortSleeps=titleShortSleepCount,callbacks=vm.TimerState.CallbackDispatchCount-dispatchBefore,attenuations=startupSound.Attenuations.Select(x=>new[]{x.Channel,x.Attenuation}).ToArray(),diagnostics=startupSound.Diagnostics.ToArray(),images=imageFacts.Count,rngUnchanged=vm.RandomState==rng}));
                File.WriteAllText(Path.Combine(output,"native-title364-frame-budget.json"),JsonSerializer.Serialize(new{status=titleMax<=16.67?"PASS":"FAIL",frameMaxMs=titleMax,sleepMaxMs=titleSleepMax,passes=24,measure="port processing per idle pass excluding the authored real sleep(1)"}));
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
