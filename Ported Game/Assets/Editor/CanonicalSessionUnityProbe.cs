using Kamidori.Runtime.Fixtures;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Kamidori.Editor
{
// Milestone 533, first GameSession-client step (Doc/CanonicalGameSessionHost.md): Unity builds the canonical session through the shared runtime orchestrator
// (Sys4CanonicalSession, LOGO modal profile = probe mode --native-startup-modal360) and drives it from Unity's own editor update loop with one uniform frame:
// one VM pass (StepFrame 250000), then Sys4CanonicalFrameHost.NativeFrame on a live recorded clock. No per-phase research budgets, no forced frames.
// Fixture seams, stated: the probe's range host/inert input/BGM, Sys4NativeConstructorRandom.Prepare(1000u), the recorded font-link inputs, the probe movie helper
// (NativeMovieTiming547C; KMB5 timing diagnostics; StreamingAssets helper identity unverified), clock origin 1000 held during cold preparation, and actual60Hz deadlines between
// frame starts (missed slots skip, unpaced D5 rebases; native parity remains open). Battle capture is opt-in and game-owned; protected content stays excluded.
public static class CanonicalSessionUnityProbe
{
    private sealed class Input : ISys4NativeFlaggedInputHost
    {
        public uint ReadHeldActionMask()=>0;public uint ReadFlaggedActionMask()=>0;
        public uint ReadConsumingActionMask()=>0;public void ConsumeEdges(){}
    }
    private sealed class Bgm : ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>10000;
        public void SetBaseAndPhysicalVolume(int volume){}public void StoreBaseVolume(int volume){}
        public void ApplyPhysicalVolume(int volume){}public void Start(int soundId,int loopMode){}
        public bool IsPlaying()=>false;public void Stop(){}
    }
    // Same fixture range host as the probe (NativeJoinedRawBinding.RangeHost).
    private sealed class RangeHost : ISys4NativeRangeRenderHost,ISys4NativeConfiguredViewOwner,ISys4NativeRawRecordOwner
    {
        private readonly Sys4PreparedConfiguredViewHost view;private readonly Sys4NativeGraphicsWaitState manager;
        public Sys4NativeConfiguredViewState ConfiguredViewState {get;}
        public Sys4NativeRecordRegistry NativeRecordRegistry {get;}
        internal RangeHost(Sys4PreparedConfiguredViewHost view,Sys4NativeGraphicsWaitState manager,Sys4NativeConfiguredViewState state,Sys4NativeRecordRegistry records)
        {this.view=view;this.manager=manager;ConfiguredViewState=state;NativeRecordRegistry=records;}
        public int SelectedTargetB548=>0;public int OuterCompositeB61C=>1;public int DeviceMode48C=>0;public int OverlayB634=>0;
        public int PhysicalBeginScene()=>0;public int PhysicalEndScene()=>0;
        public void SelectTarget(int id)=>throw new InvalidOperationException("Unexpected synthetic target selection");
        public void SaveAndResetOuterMatrix(){}public void RestoreOuterMatrix(){}
        public void UpdateConfiguredView()=>view.Update(manager.ClockB56C);
        public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState manager){}
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState manager)=>throw new InvalidOperationException("Unexpected synthetic record draw");
        public void DrawOverlay()=>throw new InvalidOperationException("Unexpected overlay");
        public void PublishTarget38()=>throw new InvalidOperationException("Unexpected target publication");
        public void PresentBackbuffer()=>throw new InvalidOperationException("Unexpected window presentation");
        public void ClearQueuedWork(){}
    }
    [Serializable] private sealed class CatalogFile{public string catalogSha256="";public int registryViewBits,openStatus,enumEndStatus;public string[] blockedHex=Array.Empty<string>();public long[] requiredGlyphs=Array.Empty<long>();}
    [Serializable] private sealed class Stop{public string reason="";public uint opcode;public int offset,executed,script,passes;public bool frames;}
    [Serializable] private sealed class Cost{public int script,offset;public uint opcode;public double ms,loadMs,startMs,resolveMs,convertMs;public double[] loadPartsMs=new double[6];internal long l,st,r,c;internal long[] parts=new long[6];}
    [Serializable] private sealed class Undrawn{public int pass,phase,published,runs,eofs;public bool modalFlag,prepared,requested,dirty,interlocked;public bool dirtyBefore;public int view9D73C;public uint flagsA5198,field635D8;}
    // Frame budget ledger record (user decision 2026-10-14): every active frame over the 16.67 ms target, with where it happened and the VM/frame split.
    [Serializable] private sealed class SlowFrame{public int pass,phase,executed,script,stopOffset,gc;public uint stopOpcode;public string stop="";public bool drew,loading;public int presents;public double presentMs;public double ms,vmMs,frameMs,loadMs,startMs,resolveMs,convertMs,devicePrepareMs;public long exchanges;public string top="",raster="",record="",opcodes="";public double maxGapMs;public long cycles;public double cpuMs=-1;}
    // 539 battle presentation capture (opt-in -canonicalSessionBattleCapture): one row per presented frame from the first present after BTL entry until BTL returns.
    [Serializable] private sealed class CaptureRow{public int sample,pass;public uint live,manager;public double wallMs,captureMs,beforePresentMs,presentMs,callbackGapMs,passStartGapMs;public string sha256="",file="";public double whole,enemyHalf,playerHalf,status,order,enemyHp,playerHp,enemyCard,playerCard;}
    [Serializable] private sealed class ParsedInput{public int resource,length,instructions;public long offset;public string logicalId="",kind="",path="",sha256="";}
    [Serializable] private sealed class TimedPoint{public int nextSample,pass,offset,cursor,records;public uint opcode;public ulong virtualMs;public bool[] localPresent=Array.Empty<bool>();public int[] localValues=Array.Empty<int>();public int timestamp,onTime,overdue;public bool recordPresent;}
    [Serializable] private sealed class CaptureFile{public string status="",scope="";public int keepEvery;public List<CaptureRow> rows=new();public List<string> marks=new(),movieTiming=new(),passes=new();public List<ParsedInput> inputs=new();public List<TimedPoint> timedPoints=new();}
    [Serializable] private sealed class Load{public int pass,id,added;public string name="";public double ms;}
    [Serializable] private sealed class Report
    {
        public string status="FAIL",scope="533 first step: Unity editor (6000.5.8f1, batchmode) builds the canonical session (Sys4CanonicalSession, LOGO modal profile) and drives it from "+
            "EditorApplication.update with one uniform frame (VM pass + NativeFrame) on a live recorded clock to LOGO modal EOF. Fixture seams: probe range host, inert input/BGM, "+
            "constructor random 1000, recorded font-link inputs, probe movie helper, clock origin held during cold preparation, actual60Hz editor deadlines with skipped late slots/unpaced rebase. Not a player build, not production, "+
            "not native cadence/audio; C3 open.";
        public string failure="";
        public bool sharedBootstrap570;public uint constructorMilliseconds570;public int registeredSources570;public string timingProvenance570="";
        public bool gameSessionClient,gameSessionSameVm;public int gameSessionInitialVmFrames,gameSessionInputCount,gameSessionInputOrdinal,gameSessionFrameCalls;
        public int instructionBudgetChunks;
        public bool liveCatalogInputs;public int catalogEnumerated,catalogBlocked,catalogGlyphs;
        public bool soundLoadTrace;public List<CanonicalSessionSound.LoadSample> soundLoads=new();
        public bool battleMusicInitiallyReady,battleMusicReady,battleMusicTaskReused;public int[] battleMusicCandidates=Array.Empty<int>();public double battleMusicWaitMs;
        public int pictureAfterModalEnd;public int openingDrawn,modalDrawn,modalPictureFrames,modalPictureNotDrawn,modalDrawnWithoutPicture;public int passes,frames,drawnFrames,blockedFrames,ticks,firstExecuted,resumeExecuted,entryOffset,resumeOffset,loadCount,runCount,eofCount,publishedFrames,clockObservations,activeUploadDelta,sleepZero;
        public string payloadSha256="";public bool rngUnchanged;
        public double buildMs,openingWaitMs,modalMs,frameMaxMs,openingFrameMaxMs,modalFrameMaxMs;public int overBudget;
        // OP profile (-canonicalSessionProfile op): LOGO cleanup + OP entry, owned left click at the first new OP picture, OP cancellation/EOF.
        public string profile="logo";public int opScriptResource,opResource,opEntryExecuted,opEntryOffset,opResumeOffset,opLoadCount,opRunCount,opEofCount,opEdgePollDelta,opQueuedEdges,created;
        public bool clickInjected;public string opPayloadSha256="";public double opModalMs;
        // TITLE profile (-canonicalSessionProfile title): OP cleanup, INIT, TITLE prefix/audio/images to the 0x21C fade wait, the authored 800 ms fade, label_44 to the authored
        // sleep(1) idle loop, then 24 idle passes. Boot Sound: CanonicalSessionSound (muted DirectSound bank, real codec worker).
        public int initResource,titleResource,titleEntryExecuted,titleWaitOffset,titleFadeDrawn,titleFadeFrames,postWaitExecuted,idlePasses,idleCallbacks,idleOtherCounts,shortSleeps,firstShortSleepPhase=-1;
        public int bgmSoundId,channel11Query,se2Identity,soundDiagnostics;public string attenuations="";public double titleFadeMs,idleFrameMaxMs,idleSleepMaxMs;
        public List<int> idleExecuted=new();public double[] phaseFrameMaxMs=new double[22];public List<Undrawn> undrawnFade=new();public List<Cost> titleEntryCosts=new();public double titleEntryMs;public long titleEntryExchanges;public int preparedMusic,preparedStreams,adoptedStreams,rebuiltStreams,replayedCalls;public string streamOutcomes="";public double prepareMs,entryConvertMs,entryDevicePrepareMs,entryLockMs,entryResolveMs,entryLoadMs,entryStartMs;public double[] entryLoadPartsMs=new double[6];public bool preparedEquivalence;public double activeFrameMaxMs;public string openItems="";public int interopStubs;public int otherMusic;public int jitPrepared,entryGc,idleGcPasses;public long heapBytes;public double jitPrepareMs;public List<Undrawn> drawnWithoutPicture=new();public string titleEntryOperations="";public double titleEntryExchangeMs;public long idleExchanges;public double[] workerStartMs=new double[0];public double workerHashMs,codecHashMs;public int fadePendingAtCompletion=-1;
        // GAMESTART profile (-canonicalSessionProfile gamestart): the TITLE profile, then the authored New Game selection (hover/press/release of item0 through the in-player
        // Sys4InputSnapshot), the release pass (label_327 -> GAMESTART prologue -> native 0x25(1,2,30)@0xAC8), the cross-fade pump and the GAMESTART idle sleep(1)@0xC34 loop.
        public int selectX,selectY,releaseExecuted,releaseOffset,releaseDepth,se1Identity,transitionSource,transitionDestination,transitionStep,transitionDuration,transitionAlphaFinal,transitionPresents,transitionPasses,transitionReports,gsIdlePasses,gsIdleCallbacks,gsIdleOther,gatePrepared,view9D73C=-1,selectionWaits;
        public bool hoverOk,pressOk,gsOpsOk,target1IsTitle,target2Distinct,presentedUnchangedAtRelease,finalIsTarget2,alphasMatchProbe,gsIdleFlagsZero;public string releaseStop="",releaseScript="",releaseAttenuations="";
        // FIELD profile (-canonicalSessionProfile field): the GAMESTART profile, then GAMESTART Start (item0, in-player snapshot), the authored 0x24(1,80) white fade, the
        // continuation through the scenario message waits (owned WM_LBUTTON messages through the native device owner), the AIM objective panel (press, release after its
        // latch) to the first controllable FIELD wait 0xC8@0x5284, then 64 FIELD passes. Probe evidence: NativeSelect523With536Binary native-gamestart523-select.json.
        public int startX,startY,fadeFramesDrawn,fadePasses,msgWaits,msgClicks,aimPressPass=-1,aimReleasePass=-1,aimPolls,fieldReachedPass=-1,fieldDepth=-1,continuationPasses,fieldIdlePasses,fieldIdleOther,blockedPasses;
        public bool startHoverOk,startPressOk,startReleaseOk,fadeComplete;public string startStop="",contError="";public double gatedFrameMaxMs;
        public int expectedMsgWaits,preloadedTextures,preloadedTexturesTotal;public bool attribution,attributionTap;public double preloadMs;public bool verifyCompositionCache;public long compositionHits,compositionMisses,compositionVerified;public List<Load> scenarioLoads=new();public List<string> msgWaitSites=new();public List<string> contStops=new();public List<int> fieldIdleExecuted=new();
        // BATTLE profile (-canonicalSessionProfile battle, 538): the FIELD profile, then the probe's --native-field-turns527 route (CanonicalFieldBattleRoute) from the first
        // controllable FIELD wait through the first battle and REWARD to the FIELD selection wait after it, then 64 FIELD passes. Probe evidence: NativeBattle537Acceptance.
        public int routeStartPass=-1,battlePass=-1,battleAt=-1,fieldReturnPass=-1,keyTurns,bunkiRounds,rewardDismissals,mesDismissals,laterMenus,battleMovieSources,movieLoads,movieRuns,movieEofs,routeIdlePasses,routeIdleOther,expectedBattleAt=-1,managedTraceCount;
        public long spritePackets,spriteBatches;public bool battleCapture;public long mainCycles;public double mainCpuMs,cyclesPerMs;public int configEnterPass=-1,configStorePass=-1,configReturnPass=-1,preferenceBefore=int.MinValue,preferenceAfter=int.MinValue,configStored=int.MinValue,configCurrentData=int.MinValue,battlePreference=int.MinValue,battleMovieRunsBefore=-1;public bool configTitleHover,configItemHover,configSelectSe,configExitSe;public string configTitlePoint="",configItemPoint="";public List<string> configEvents=new();public int preparedSe;public int cancelReturnPass=-1;public bool cancelSe;public string cancelConditions="";public int speculativeQueued,speculativeSets,preparedAhead=-1;public string firstSpeculativeSet="",battleMoviePerSource="";public double speculativeObserveMaxMs;public int unpacedPasses;public int pcmRetainedHits;public int captureSamples,captureKept,captureMarks,captureStartPass=-1,captureEndPass=-1;public string captureEnd="";public double captureMsMax;public int battleBgm=-1;public double passMaxMs;public List<int> bgmSequence=new();public double battleMovieMs;public string battleStop="",expectedBattleStop="";public bool engageDone;public List<string> routeEvents=new(),routePlans=new(),bunkiRows=new(),expectedBunkiRows=new(),turnOutcomes=new(),expectedLoads=new();
        public List<int> gsOps=new(),drawnAlphas=new(),gsIdleExecuted=new();public double evidenceReadMaxMs;public int presentsBeforeRelease=-1;public List<string> transitionDetail=new();
        public List<Stop> stops=new();public List<Undrawn> undrawnPictures=new();public List<SlowFrame> slowFrames=new();public double hardGateMs=HardGateMs,targetMs=TargetMs;
    }

    // 544 diagnostic: main-thread CPU cycles per pass (QueryThreadCycleTime), calibrated to milliseconds over the whole run by the thread's kernel+user time
    // (GetThreadTimes). A slow pass whose cpuMs is far below its wall time was descheduled or waited on another thread, not executing port work on this thread.
    [System.Runtime.InteropServices.DllImport("kernel32.dll")] private static extern IntPtr GetCurrentThread();
    [System.Runtime.InteropServices.DllImport("kernel32.dll")] private static extern bool QueryThreadCycleTime(IntPtr thread,out ulong cycles);
    [System.Runtime.InteropServices.DllImport("kernel32.dll")] private static extern bool GetThreadTimes(IntPtr thread,out long creation,out long exit,out long kernel,out long user);
    private static ulong ThreadCycles(){QueryThreadCycleTime(GetCurrentThread(),out var c);return c;}
    private static long ThreadCpu100ns(){GetThreadTimes(GetCurrentThread(),out _,out _,out var k,out var u);return k+u;}
    private static ulong cycleStart;private static long cpuStart=-1;
    private const double TargetMs=16.67,HardGateMs=33.0; // 60 FPS target (ledgered above it); hard gate per the 2026-10-14 user decision
    private static Report report=null!;private static string output="";private static Sys4CanonicalSession? session;private static GameSession? gameClient;private static Action? tick;
    private static Sys4CanonicalBootstrapClient? bootstrapClient570;
    private static Sys4CanonicalSoundHost? bootSound;private static Stopwatch live=null!;private static long lastFrameStart;private static int desiredWorkers;
    private static Sys4CanonicalUnityPresenter? frontend557;private static byte[]? frontendExpected557;

    public static void Run()
    {
        try{Start();}
        catch(Exception e){Fail(e);}
    }

    private static void Start()
    {
        var args=Environment.GetCommandLineArgs();var index=Array.IndexOf(args,"-canonicalSessionArtifacts");
        if(index<0||index+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
        var root=Directory.GetParent(Application.dataPath)!.Parent!.FullName;output=Path.GetFullPath(args[index+1]);
        if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
        Directory.CreateDirectory(output);report=new Report();
        var profileAt=Array.IndexOf(args,"-canonicalSessionProfile");if(profileAt>=0&&profileAt+1<args.Length)report.profile=args[profileAt+1];
        Require(report.profile is "logo" or "op" or "title" or "gamestart" or "field" or "battle" or "battlecancel" or "config" or "battleoff","known driver profile");var cancelProfile=report.profile=="battlecancel";
        // 544: "config" = the TITLE profile plus the authored CONFIG detour (combat animations off) back to the TITLE idle loop; "battleoff" = that detour, then the battle route.
        var animOff=report.profile is "config" or "battleoff";var battle=report.profile is "battle" or "battleoff"||cancelProfile;var field=report.profile=="field"||battle;var gamestart=report.profile=="gamestart"||field;var followTitle=report.profile is "title" or "config"||gamestart;var followOp=report.profile=="op"||followTitle;
        // Same import-worker isolation as PreparedType0QueueProbe (1 is the value Unity accepts; 0 is rejected).
        desiredWorkers=AssetDatabase.DesiredWorkerCount;AssetDatabase.DesiredWorkerCount=1;
        if(AssetDatabase.DesiredWorkerCount!=1)throw new InvalidOperationException("Import worker isolation not accepted");
        AssetDatabase.ForceToDesiredWorkerCount();

        var built=Stopwatch.StartNew();
        IReadOnlyVfs vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        report.sharedBootstrap570=Array.IndexOf(args,"-canonicalSessionBootstrap570")>=0;
        Require(!report.sharedBootstrap570||report.profile=="battle","shared bootstrap integration uses the established first-battle route only");
        report.gameSessionClient=report.sharedBootstrap570||Array.IndexOf(args,"-canonicalSessionGameSessionClient")>=0;
        Require(report.sharedBootstrap570||!report.gameSessionClient||report.profile=="logo","historical GameSession client fixture is LOGO only");
        if(report.sharedBootstrap570)report.scope="570 functional integration: same guarded shared bootstrap/GameSession VM, deployed owned helpers, actual constructor/timeGetTime journal and live font catalog; deterministic game-owned input, muted Sound with explicit hidden fixture window, existing Editor route controller/range seam. Not default frontend, actual Unity Update/OnGUI, physical input, audible/native/player/timing/performance acceptance. First-run exact comparisons remain independent failed/open gates.";
        if(Array.IndexOf(args,"-canonicalSessionInputFixture556")>=0)
        {
            Require(report.gameSessionClient&&report.profile=="logo","556input fixture requires the short GameSession client");
            CanonicalInputUnity556Probe.Verify(output);
        }
        gameClient=report.gameSessionClient&&!report.sharedBootstrap570?new GameSession(vfs,1000){InstructionLimitPerFrame=250000}:null;
        if(Array.IndexOf(args,"-canonicalSessionFrontend557")>=0)
        {
            Require(report.gameSessionClient&&report.profile=="logo","557frontend fixture requires short GameSession client");
            CanonicalFrontendUnity557Probe.VerifyPattern(output);
            frontendExpected557=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];
            frontend557=new Sys4CanonicalUnityPresenter(Sys4CanonicalDeviceStack.Width,Sys4CanonicalDeviceStack.Height,bytes=>{
                session!.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,bytes);
                Buffer.BlockCopy(bytes,0,frontendExpected557,0,bytes.Length);
            });
        }
        var bootstrap=Sys4CanonicalBootstrapInputs.Read(vfs,followOp,followTitle);
        var script=bootstrap.System4;var settings=bootstrap.CopySettings();var mode=bootstrap.DrawMode;
        report.liveCatalogInputs=Array.IndexOf(args,"-canonicalSessionLiveCatalog560")>=0;
        if(report.liveCatalogInputs)report.scope+=" Live read-only32-bit system FontLink and effective S4IC checker inputs replace the captured font-link fixture for this run; other fixture seams remain.";
        File.WriteAllText(Path.Combine(output,"bootstrap-inputs563.json"),JsonUtility.ToJson(new BootstrapInputs563{inputs=bootstrap.Identities.Select(x=>new BootstrapInput563{logicalId=x.LogicalId,path=x.SourcePath,kind=x.Kind.ToString(),offset=x.Offset,length=x.Length,sha256=x.Sha256}).ToArray()},true));
        var opScript=bootstrap.Op;report.opScriptResource=bootstrap.OpScriptResource;report.opResource=bootstrap.OpMovieResource;
        var titleScript=bootstrap.Title;Sys4CanonicalSoundHost? sound=null;
        report.initResource=bootstrap.InitResource;report.titleResource=bootstrap.TitleResource;
        if(followTitle&&!report.sharedBootstrap570){
            var combat=Path.Combine(root,"Tools/Artifacts/CombatC3Animated");
            sound=bootSound=new CanonicalSessionSound(vfs,settings,Path.Combine(combat,"OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe"),
                "E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B",Path.Combine(combat,"ManagedOgg384Final/x86/ogg_codec_candidate382.dll"));
            Require(sound.BootResult==1&&sound.Config.NoSetMusic==3&&sound.Config.Music==Sys4NativeStartupSoundConfig.PcmMusicSelector&&sound.Protocol.Control408Present,"canonical first-run Sound boot selects authored PCM music backend");
            // 535 eligible preparation: the TITLE script's literal 0xB9 (PlayNativeBgmOnce, loop mode 0) operands, prepared while the session builds.
            foreach(var b9 in titleScript.Instructions.Where(i=>i.Opcode==0xb9&&i.ArgumentCount>=1&&i.Argument(0).Type==0))
                if(sound.PrepareMusic(unchecked((int)b9.Argument(0).RawValue),0))report.preparedMusic++;
            // 537 eligible preparation: the first start of every distinct literal BGM of SC0000 (0xB7/0xBF play with loop mode 1), the scenario the FIELD profile runs.
            if(field){var sc0=Sys4ScriptParser.Parse(vfs.ResolveNumeric(Sys4CanonicalColdResources.Sc0000Resource).ReadAllBytes());
                foreach(var id in sc0.Instructions.Where(i=>i.Opcode is 0xb7 or 0xbf&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue)).Distinct())
                    if(sound.PrepareMusic(id,1))report.preparedMusic++;}
            report.interopStubs=sound.InteropStubs;}
        // 537 proof switch: recompute every record-composition cache hit and fail on any difference.
        Sys4PreparedRecordMatrixHost.VerifyCache=report.verifyCompositionCache=Array.IndexOf(args,"-canonicalSessionVerifyCache")>=0;
        // Per-instruction attribution of slow frames timestamps every instruction (diagnostic cost); opt-in so timing runs are not inflated by it.
        var attribution=report.attribution=Array.IndexOf(args,"-canonicalSessionAttribution")>=0;
        live=new Stopwatch();var sleepZero=0;long sleepTicks=0;WorkspaceHostClockJournal startupJournal=null!;var phase=0;
        report.soundLoadTrace=Array.IndexOf(args,"-canonicalSessionSoundLoadTrace")>=0;
        if(report.soundLoadTrace&&!report.sharedBootstrap570){Require(sound!=null,"sound-load diagnostic requires an authored Sound host");sound!.EnableLoadTrace(()=>(report.passes+1,phase));report.soundLoads=sound.LoadSamples;}
        // Live clock: origin 1000 (the probe's InitialHostTimeAdvance) held while cold preparation runs, then wall time from the first frame.
        uint Sample()=>1000u+unchecked((uint)live.ElapsedMilliseconds);
        var deviceInput=new Sys4NativeDeviceInput(false,false);
        var presentStamps=new List<long>();var presented=new byte[1024*576*4];var capture=false;long readTicks=0;var presents=0;long presentTicks=0;var presentsAtIdleEnd=0;long releaseAt=0;var loadInPass=false;var transitionReports=new List<string>();
        // 539 battle presentation capture (opt-in). Game-owned evidence only: the backbuffer (raster target 1) read just before each present while BTL runs. All capture
        // work (read, hash, band differences, raw write) is counted in readTicks, which frame cost and the displayed-frame gaps exclude. Raw frames are converted to PNG
        // by Tools/Automation/Compare-C3BattleTimeline.py after the run. Bands match Extract-C3BattleNativeDense.py.
        var battleCapture=report.battleCapture=battle&&Array.IndexOf(args,"-canonicalSessionBattleCapture")>=0;var battleCaptureOn=false;const int KeepEvery=4,CaptureLimit=2400;
        var capture539=new CaptureFile{keepEvery=KeepEvery,status="CAPTURED_NOT_PARITY",scope="539 Unity editor battle profile, game-owned backbuffer before each present, BTL entry to BTL exit"};
        var capPrev=new byte[1024*576*4];var capDir=Path.Combine(output,"capture");var capPass=0;Sys4Script? capBtl=null;
        (string name,int x0,int y0,int x1,int y1)[] capBands={("whole",0,0,1024,576),("enemyHalf",0,0,512,480),("playerHalf",512,0,1024,480),("status",0,443,1024,576),("order",364,380,620,443),("enemyHp",130,505,460,560),("playerHp",565,505,895,560),("enemyCard",344,96,472,264),("playerCard",540,96,680,264)}; // 542: HP panels; 544: compact VS cards (analysis masks)
        var capRegions=capBands.Select(b=>new CanonicalCaptureBandDifferences.Band(b.x0,b.y0,b.x1,b.y1)).ToArray();
        var capPrefix=new long[1025];var capTotals=new long[capBands.Length];
        double callbackGapMs=0,passStartGapMs=0;long lastCallbackAt=0;CaptureRow? pendingCaptureRow=null;
        void CaptureBattleFrame(){
            var at=Stopwatch.GetTimestamp();session!.Raster.Read(1,presented);
            var row=new CaptureRow{sample=capture539.rows.Count,pass=capPass,live=Sample(),manager=session.Core.Manager.ClockB56C,wallMs=Math.Round(1000.0*at/Stopwatch.Frequency,3),sha256=Hex(CanonicalCaptureFrameHash.ComputeSha256(presented)),callbackGapMs=callbackGapMs,passStartGapMs=passStartGapMs};
            if(row.sample>0){
                CanonicalCaptureBandDifferences.SumRgbAbsolute(presented,capPrev,1024,576,capRegions,capPrefix,capTotals);
                double M(int b){var (_,x0,y0,x1,y1)=capBands[b];return Math.Round(capTotals[b]/((x1-x0)*(y1-y0)*3.0),3);}
                row.whole=M(0);row.enemyHalf=M(1);row.playerHalf=M(2);row.status=M(3);row.order=M(4);row.enemyHp=M(5);row.playerHp=M(6);row.enemyCard=M(7);row.playerCard=M(8);}
            if(row.sample<8||row.sample%KeepEvery==0){Directory.CreateDirectory(capDir);row.file="frame-"+row.sample.ToString("0000")+".rgba";File.WriteAllBytes(Path.Combine(capDir,row.file),presented);report.captureKept++;}
            Buffer.BlockCopy(presented,0,capPrev,0,presented.Length);capture539.rows.Add(row);report.captureSamples=capture539.rows.Count;
            var spent=Stopwatch.GetTimestamp()-at;row.captureMs=spent*1000.0/Stopwatch.Frequency;pendingCaptureRow=row;readTicks+=spent;report.captureMsMax=Math.Max(report.captureMsMax,spent*1000.0/Stopwatch.Frequency);}
        // Authored BTL instruction marks (wait, animation, movie, fade/transition, translation, BGM) with the live and manager clocks and the next capture sample.
        var capOps=new HashSet<uint>{0x21c,0x239,0x236,0x20f,0x24,0x25,0x1ff,0x220,0xbf,0x23a};
        Action<Sys4Script,Sys4Instruction> capMark=(sc,ins)=>{
            if(battleCaptureOn&&ReferenceEquals(sc,capBtl)&&ins.Opcode is 0xd3 or 0xd4 or 0xd5&&capture539.timedPoints.Count<6000){
                // Already-held values only: no host clock sample, VM write or BeforeInstruction subscription.
                var v=session!.Core.Vm;var point=new TimedPoint{nextSample=capture539.rows.Count,pass=report.continuationPasses+1,offset=ins.ByteOffset,opcode=ins.Opcode,virtualMs=v.TimerState.VirtualTimeMilliseconds,
                    cursor=v.TextState.NativeField63984,records=v.TextState.TimedBranches.Count,localPresent=new bool[4],localValues=new int[4]};
                var slots=new uint[]{0x1001,0x1002,0x101d,0x101e};for(var k=0;k<slots.Length;k++)point.localPresent[k]=v.TryGetLocalInteger(slots[k],out point.localValues[k]);
                if(point.cursor>=0&&point.cursor<point.records){var rec=v.TextState.TimedBranches[point.cursor];point.recordPresent=true;point.timestamp=rec.Timestamp;point.onTime=rec.OnTimeTarget;point.overdue=rec.OverdueTarget;}
                capture539.timedPoints.Add(point);}
            if(!battleCaptureOn||!ReferenceEquals(sc,capBtl)||!capOps.Contains(ins.Opcode)||capture539.marks.Count>=6000)return;
            capture539.marks.Add(ins.Opcode.ToString("X")+"@"+ins.ByteOffset.ToString("X")+":sample"+capture539.rows.Count+":live"+Sample()+":manager"+session!.Core.Manager.ClockB56C);report.captureMarks=capture539.marks.Count;};
        void WriteCapture()=>File.WriteAllText(Path.Combine(output,"presentation-timeline.json"),JsonUtility.ToJson(capture539,true));
        void StopCapture(string why){if(!battleCaptureOn)return;battleCaptureOn=false;session!.Core.Vm.ManagedInstruction-=capMark;report.captureEnd=why;report.captureEndPass=report.continuationPasses;capture539.movieTiming=session.Movies!.Runtime.TimingEvidence;WriteCapture();}
        var fixtureSeams=new Sys4CanonicalSession.Seams{
            Vfs=vfs,System4=script,Settings=settings,DrawMode=mode,Op=opScript,OpResource=report.opScriptResource,Title=titleScript,InitResource=report.initResource,TitleResource=report.titleResource,
            ScriptParsed=battleCapture?(id,entry,bytes,parsed)=>{if(id!=Sys4CanonicalMapImages.Btl)return;using var digest=SHA256.Create();
                capture539.inputs.Add(new ParsedInput{resource=id,logicalId=entry.LogicalId,length=bytes.Length,instructions=parsed.Instructions.Count,kind=entry.SourceKind.ToString(),
                    path=entry.SourcePath,offset=entry.Offset,sha256=BitConverter.ToString(digest.ComputeHash(bytes)).Replace("-","").ToLowerInvariant()});}:null,
            Sound=sound==null?null:new Sys4CanonicalSession.SoundSeam{Music=sound.Music,Se=sound.Se,Protocol=sound.Protocol},
            RangeHost=(v,m,st,rg)=>new RangeHost(v,m,st,rg),InitialHostTimeAdvance=1000,
            Clock=v=>{var (j,c)=WorkspaceHostClockJournal.Record(0,v.TimerState.VirtualTimeMilliseconds,Sample,duration=>{
                // Modal zero, authored short sleeps and manager-validated timed-branch sleeps0..49 run as real sleeps; no clock is sampled by Sleep.
                if(duration is >0 and <50){report.shortSleeps++;if(report.firstShortSleepPhase<0)report.firstShortSleepPhase=phase;var at=Stopwatch.GetTimestamp();System.Threading.Thread.Sleep((int)duration);sleepTicks+=Stopwatch.GetTimestamp()-at;return;}
                if(duration!=0)throw new InvalidOperationException("Unexpected host sleep "+duration);
                sleepZero++;System.Threading.Thread.Sleep(0);});startupJournal=j;return c;},
            DeviceInput=deviceInput,FallbackInput=new Input(),FallbackBgm=new Bgm(),InputOrdinal=()=>gameClient?.NativeInputOrdinal??0,
            ConstructorRandom=Sys4NativeConstructorRandom.Prepare(1000u),
            CatalogInputs=()=>{
                if(report.liveCatalogInputs)
                {
                    var captured=Sys4CanonicalCatalogInputCapture.Capture(settings);
                    report.catalogEnumerated=captured.EnumeratedNames;report.catalogBlocked=captured.BlockedNames;report.catalogGlyphs=captured.RequiredGlyphs;
                    return captured.CreateInputs();
                }
                var file=JsonUtility.FromJson<CatalogFile>(File.ReadAllText(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeStartup351CatalogInputsFinal/catalog-inputs351.json")));
                Require(file.catalogSha256==Hex(SHA256.Create().ComputeHash(settings))&&file.registryViewBits==32&&file.openStatus==0&&file.enumEndStatus==259,"exact effective S4IC and completed read-only 32-bit font-link inputs");
                Require(file.blockedHex.Length==74&&file.requiredGlyphs.Length==3,"recorded blocked/checker cardinality");
                return new Sys4CanonicalFonts.CatalogInputs{Blocked=file.blockedHex.Select(FromHex).ToArray(),Glyphs=file.requiredGlyphs.Select(g=>checked((uint)g)).ToArray()};},
            MovieHelper=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeMovieTiming547C/Native/x86/movie_graph_probe.exe"),TransitionReports=transitionReports.Add,
            // 538: the BTL entry movie preparation (one source at a time, inside the pass that enters BTL) is a loading boundary: ledgered, not hard-gated.
            BattleMoviesStarting=p=>{loadInPass=true;report.battleMovieSources=p.Sources.Count;
                if(battleCapture&&report.captureStartPass<0){capBtl=session!.Closure[Sys4CanonicalMapImages.Btl].Script;Require(capture539.inputs.Count==1&&capture539.inputs[0].logicalId=="BTL.BIN","one exact parsed BTL input identity before capture");battleCaptureOn=true;report.captureStartPass=report.continuationPasses+1;session.Core.Vm.ManagedInstruction+=capMark;capture539.marks.Add("btl-entry:pass"+report.captureStartPass+":live"+Sample());}
                // 538 eligible preparation: BTL's only BGM start is 0xBF@0x3FB0 of G4FDC4, which FIELD sets before it calls BTL (FIELD 0x236E8..0x237C0) and BTL
                // never writes; read at BTL entry, prepared inside this loading boundary (verified replay adopts it, or rebuilds on any difference).
                if(report.sharedBootstrap570){report.battleMusicReady=bootstrapClient570!.SelectedBattleMusicPreparation=="completed";report.battleBgm=session!.Core.Vm.TryGetGlobalInteger(0x4FDC4,out var selected)?selected:-1;}
                if(!report.sharedBootstrap570&&sound!=null&&session!.Core.Vm.TryGetGlobalInteger(0x4FDC4,out var battleBgm)){
                    report.battleBgm=battleBgm;
                    if(sound.PrepareSelectedBattleMusic(battleBgm,1,out var ready,out var reused)){
                        report.battleMusicTaskReused=reused;if(!reused)report.preparedMusic++;Require(ready!=null,"selected battle music has an exact preparation completion");
                        report.battleMusicInitiallyReady=ready!.IsCompleted;var musicWait=Stopwatch.StartNew();
                        // Existing owned Sound preparation deadline, not an authored sleep or fabricated clock observation.
                        if(!ready.Wait(60000))throw new TimeoutException("Owned selected battle music preparation deadline");
                        ready.GetAwaiter().GetResult();report.battleMusicWaitMs=musicWait.Elapsed.TotalMilliseconds;report.battleMusicReady=true;
                    }}},BattleMoviesFinished=p=>{loadInPass=true;report.battleMovieMs=p.Milliseconds;report.preparedAhead=p.PreparedAhead;report.battleMoviePerSource=string.Join(";",p.PerSource.Select(x=>x.Source.ResourceId+":"+x.Milliseconds+(x.Error==null?"":":"+x.Error)));},
            ScenarioLoaded=load=>{loadInPass=true;report.scenarioLoads.Add(new Load{pass=report.passes+1,id=load.Id,name=load.Name,added=load.Added.Count,ms=load.Milliseconds});},
            // Game-owned evidence: the backbuffer as presented (raster target 1, read just before present, as the probe does); its read time is excluded from frame cost.
            // Presents are counted only; the backbuffer (raster target 1) is read back at quiet points outside measured frames (a read inside the 0x25 pump delayed it, 536A).
            PresentHooks=new Sys4CanonicalDeviceStack.PresentHooks{Presented=(beforeTicks,t)=>{frontend557?.Presented(beforeTicks,t);presentTicks+=t;if(pendingCaptureRow!=null){pendingCaptureRow.beforePresentMs=beforeTicks*1000.0/Stopwatch.Frequency;pendingCaptureRow.presentMs=t*1000.0/Stopwatch.Frequency;pendingCaptureRow=null;}},BeforePresent=()=>{frontend557?.BeforePresent();presents++;if(battleCaptureOn&&capture539.rows.Count<CaptureLimit)CaptureBattleFrame();if(presentStamps.Count<64)presentStamps.Add(Stopwatch.GetTimestamp()-readTicks);if(!capture)return;var at=Stopwatch.GetTimestamp();session!.Raster.Read(1,presented);readTicks+=Stopwatch.GetTimestamp()-at;}}};
        var fixtureOptions=new Sys4CanonicalSession.Options{ResetBlocks=true,PrepareStartupImages=true,PrepareStartupFont=true,PrepareDeviceBindings=true,PrepareBackground=true,PrepareScriptSlots=true,
            PrepareSharedCanvas=true,FollowInit2=true,PrepareCatalog=true,PrepareInitialRootRun=true,PrepareOpening=true,RenderOpening=true,ResumeOpening=true,PlayOpening=true,FollowOp=followOp,FollowTitle=followTitle,PrepareTitleImages=followTitle,PrepareBattle=battle,FollowConfig=animOff};
        if(report.sharedBootstrap570){
            var runtime=Sys4CanonicalRuntimeFiles.Load(Path.Combine(Application.streamingAssetsPath,"CanonicalRuntime/Win32"));
            var host=new Sys4CanonicalBootstrapClient.Host {
                DeviceInput=deviceInput,FallbackBgm=new Bgm(),RangeHost=fixtureSeams.RangeHost,PresentHooks=fixtureSeams.PresentHooks!,
                AllowHiddenSoundFixtureWindow=true,DiagnosticMute=true,MainThreadPrecision=Sys4NativePcmPrecision.Single24,
                InitialHostTimeAdvance=0,OriginProvenance="Explicit development projection0; actual timeGetTime constructor/journal, native absolute epoch equivalence open",
                InputProvenance="Existing deterministic in-player route snapshots and native queued messages; no OS/global polling or input",
                RangeProvenance="Established fail-on-unexpected-draw fixture range seam; same prepared canonical device/raster graph",
                TransitionReports=fixtureSeams.TransitionReports,ScriptParsed=fixtureSeams.ScriptParsed,ScenarioLoaded=fixtureSeams.ScenarioLoaded,
                BattleMoviesStarting=fixtureSeams.BattleMoviesStarting,BattleMoviesFinished=fixtureSeams.BattleMoviesFinished
            };
            runtime.Configure(host);
            bootstrapClient570=Sys4CanonicalBootstrapClient.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.FirstBattle,250000,200000);
            gameClient=bootstrapClient570.Game;session=bootstrapClient570.Prepared;vfs=session.Vfs;
            sound=bootSound=bootstrapClient570.Sound;startupJournal=bootstrapClient570.Journal;
            report.preparedMusic=bootstrapClient570.StartupMusicPrepared;report.preparedSe=bootstrapClient570.StartupSeRetained;
            report.constructorMilliseconds570=bootstrapClient570.ConstructorMilliseconds;
            report.registeredSources570=bootstrapClient570.RegisteredSources!.RegisteredCount;
            report.timingProvenance570=bootstrapClient570.OriginProvenance;
            report.liveCatalogInputs=true;report.catalogEnumerated=bootstrapClient570.Catalog!.EnumeratedNames;
            report.catalogBlocked=bootstrapClient570.Catalog.BlockedNames;report.catalogGlyphs=bootstrapClient570.Catalog.RequiredGlyphs;
            // Report identities of the buffers actually parsed by the shared factory.
            bootstrap=bootstrapClient570.Inputs;
            File.WriteAllText(Path.Combine(output,"bootstrap-inputs563.json"),JsonUtility.ToJson(new BootstrapInputs563{inputs=bootstrap.Identities.Select(x=>new BootstrapInput563{logicalId=x.LogicalId,path=x.SourcePath,kind=x.Kind.ToString(),offset=x.Offset,length=x.Length,sha256=x.Sha256}).ToArray()},true));
            if(report.soundLoadTrace){sound!.EnableLoadTrace(()=>(report.passes+1,phase));report.soundLoads=sound.LoadSamples;}
        }else{
            session=Sys4CanonicalSession.Build(fixtureSeams,fixtureOptions);session.AttachMovies();
        }
        // 543 eligible preparation: the bytes of every literal sound-effect operand (0xB4 play-sound-effect) of TITLE, the session's script closure and, for the
        // FIELD/battle profiles, SC0000 and the route's scenarios, read once at setup and served to the in-frame SE resolve (543B/C: cold SE reads 2.5-7.1 ms
        // inside the TITLE release and GAMESTART Start release passes).
        if(sound!=null&&!report.sharedBootstrap570){var seScripts=session.Closure.Values.Select(r=>r.Script).ToList();if(titleScript!=null)seScripts.Add(titleScript);
            if(field)seScripts.Add(Sys4ScriptParser.Parse(vfs.ResolveNumeric(Sys4CanonicalColdResources.Sc0000Resource).ReadAllBytes()));
            if(battle)foreach(var l in JsonUtility.FromJson<ProbeLoads>(File.ReadAllText(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeBattle537Acceptance/repeat-0/native-gamestart523-select.json"))).scenarioLoads)
                seScripts.Add(Sys4ScriptParser.Parse(vfs.ResolveNumeric(l.id).ReadAllBytes()));
            foreach(var id in seScripts.SelectMany(x=>x.Instructions).Where(i=>i.Opcode==0xb4&&i.ArgumentCount>=1&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue)).Distinct())
                if(sound.Catalog.RetainResource(id))report.preparedSe++;}
        // 538 eligible preparation (battle profile): the first start of every distinct literal BGM (0xB7/0xBF, loop mode 1) of the scenarios the probe route loads
        // (NativeBattle537Acceptance scenarioLoads) and of the session's script closure (FIELD, BTL, REWARD, ...), prepared before the first frame.
        if(battle&&!report.sharedBootstrap570){var probeLoads=JsonUtility.FromJson<ProbeLoads>(File.ReadAllText(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeBattle537Acceptance/repeat-0/native-gamestart523-select.json")));
            report.expectedLoads=probeLoads.scenarioLoads.Select(l=>l.name).ToList();
            var routeScripts=probeLoads.scenarioLoads.Select(l=>Sys4ScriptParser.Parse(vfs.ResolveNumeric(l.id).ReadAllBytes())).Concat(session.Closure.Values.Select(r=>r.Script)).ToList();
            var ids=new HashSet<int>(Sys4ScriptParser.Parse(vfs.ResolveNumeric(Sys4CanonicalColdResources.Sc0000Resource).ReadAllBytes()).Instructions.Where(i=>i.Opcode is 0xb7 or 0xbf&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue)));
            foreach(var id in routeScripts.SelectMany(x=>x.Instructions).Where(i=>i.Opcode is 0xb7 or 0xbf&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue)).Distinct().ToList())
                if(!ids.Contains(id)&&sound!.PrepareMusic(id,1)){report.preparedMusic++;ids.Add(id);}}
        // 551: only literal FIELD writes to the selected BTL music global; no future VM execution,
        // branch/RNG evaluation or assumed domain for FIELD's dynamic ADD alternative. Clock is still held.
        if(battle&&sound!=null&&!report.sharedBootstrap570){
            report.battleMusicCandidates=Sys4BattleMusicPreparationCandidates.Collect(session.Closure[Sys4CanonicalMapImages.Field].Script);
            foreach(var id in report.battleMusicCandidates)if(sound.PrepareBattleMusicCandidate(id,1))report.preparedMusic++;
        }
        if(battle&&report.sharedBootstrap570){var expected=JsonUtility.FromJson<ProbeLoads>(File.ReadAllText(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeBattle537Acceptance/repeat-0/native-gamestart523-select.json")));report.expectedLoads=expected.scenarioLoads.Select(x=>x.name).ToList();}
        report.buildMs=built.Elapsed.TotalMilliseconds;
        // 537 host warm-up (cold preparation, outside frames): prepared managed-pool source textures to video memory before their first in-frame draw.
        report.preloadedTextures=session.PreloadedTextures;report.preloadMs=session.PreloadMilliseconds; // the session's own warm-up at build (537)
        if(sound!=null){var waited=Stopwatch.StartNew();sound.Streams.Complete(60000);report.prepareMs=waited.Elapsed.TotalMilliseconds;}
        // 535 diagnostic (-canonicalSessionWarmJit): compile, without executing, every non-generic method of the Sound/audio owner types before the first frame, to test
        // whether the remaining TITLE entry cost is first-call JIT compilation (native has none). No method runs, so no audio or VM state changes.
        if(Array.IndexOf(args,"-canonicalSessionWarmJit")>=0){
            var jit=Stopwatch.StartNew();var assembly=typeof(Sys4Vm).Assembly;
            foreach(var type in assembly.GetTypes().Where(t=>!t.ContainsGenericParameters&&(t.FullName??"").Contains("Sound")||(t.FullName??"").Contains("Pcm")||(t.FullName??"").Contains("Ogg")||(t.FullName??"").Contains("Wave")||(t.FullName??"").Contains("Audio")||(t.FullName??"").Contains("Bgm")||(t.FullName??"").Contains("Sys4NativeSe")||(t.FullName??"").Contains("ResourceCursor")))
                foreach(var method in type.GetMethods(System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.DeclaredOnly))
                    if(!method.IsAbstract&&!method.ContainsGenericParameters&&!type.ContainsGenericParameters&&method.GetMethodBody()!=null)
                        try{System.Runtime.CompilerServices.RuntimeHelpers.PrepareMethod(method.MethodHandle);report.jitPrepared++;}catch(Exception){}
            report.jitPrepareMs=jit.Elapsed.TotalMilliseconds;}
        var vm=session.Core.Vm;var movies=session.Movies!.Runtime;var frames=session.Frames!;var raster=session.Raster;
        var rng=vm.RandomState;var uploads=raster.SourcePreparationCount;var modalEntered=false;var phaseStart=0.0;var opModalEntered=false;var opPublishedBefore=0;var edgePollsBefore=0;
        Stop? last=null;var msgWaitPasses=0;
        void Record(Sys4VmTrace t,bool framed)
        {
            var reason=t.StopReason.ToString();var script=t.ActiveScriptId??-1;
            if(last!=null&&last.reason==reason&&last.opcode==t.StopOpcode&&last.offset==t.StopByteOffset&&last.executed==t.FrameExecutedInstructionCount&&last.script==script&&last.frames==framed){last.passes++;return;}
            last=new Stop{reason=reason,opcode=t.StopOpcode,offset=t.StopByteOffset,executed=t.FrameExecutedInstructionCount,script=script,passes=1,frames=framed};report.stops.Add(last);
        }
        Cost? running=null;long runningAt=0;
        void Close(Cost c,long t){c.ms=(t-runningAt)*1000.0/Stopwatch.Frequency;double M(long x)=>x*1000.0/Stopwatch.Frequency;
            c.loadMs=M(Sys4NativeSoundBankProtocol.LoadTicks-c.l);c.startMs=M(Sys4NativeSoundBankProtocol.StartTicks-c.st);c.resolveMs=M(Sys4NativeVfsPcmCatalog.ResolveTicks-c.r);c.convertMs=M(Sys4NativePcmQuantization.ConvertTicks-c.c);
            for(var k=0;k<6;k++)c.loadPartsMs[k]=M(Sys4NativeSoundBankProtocol.LoadPartTicks[k]-c.parts[k]);}
        Cost Open(Sys4Instruction i)=>new Cost{script=-1,offset=i.ByteOffset,opcode=i.Opcode,l=Sys4NativeSoundBankProtocol.LoadTicks,st=Sys4NativeSoundBankProtocol.StartTicks,r=Sys4NativeVfsPcmCatalog.ResolveTicks,c=Sys4NativePcmQuantization.ConvertTicks,parts=(long[])Sys4NativeSoundBankProtocol.LoadPartTicks.Clone()};
        // 537: instruction observers are attached only inside their own windows. Any BeforeInstruction subscriber disables the VM's native integer kernel
        // (Sys4Vm.StepFrame), so a permanent observer would put every integer instruction of the run on the slow managed path (537A..K measured that).
        Action<Sys4VmInstructionEvent> costObserver=e=>{var t=Stopwatch.GetTimestamp(); // phase 4 only (TITLE entry per-instruction costs)
            if(running!=null){Close(running,t);report.titleEntryCosts.Add(running);}
            running=Open(e.Instruction);runningAt=t;};
        var aimLatched=false;Sys4Instruction? lastIns=null;long lastInsAt=0;var top=new List<(double ms,int offset,uint op)>();
        // 540 attribution: per-opcode count and time of the pass (opt-in -canonicalSessionAttribution; every instruction on the managed path, so times are relative).
        var opHist=new Dictionary<uint,(int n,double ms)>();
        void CloseIns(long t){if(lastIns==null)return;var d=(t-lastInsAt)*1000.0/Stopwatch.Frequency;{opHist.TryGetValue(lastIns.Opcode,out var h);opHist[lastIns.Opcode]=(h.n+1,h.ms+d);}if(top.Count<3||d>top[^1].ms){top.Add((d,lastIns.ByteOffset,lastIns.Opcode));top.Sort((x,y)=>y.ms.CompareTo(x.ms));if(top.Count>3)top.RemoveAt(3);}lastIns=null;}
        var releaseTrace=new List<int[]>();
        Action<Sys4VmInstructionEvent> releaseObserver=e=>releaseTrace.Add(new[]{(int)e.Instruction.ByteOffset,(int)e.Instruction.Opcode}); // phase 10 only
        // AIM latch: its 0x135 at 0x488/0x538 (resource 17524) executed after the press (probe 523 aimEvents latchAt); attached from the press to the release only
        Action<Sys4VmInstructionEvent> aimObserver=e=>{if(!aimLatched&&e.Instruction.Opcode==0x135&&e.Instruction.ByteOffset is 0x488 or 0x538&&session!.Closure.TryGetValue(17524,out var aim)
                &&aim.Script.TryGetInstruction(e.Instruction.ByteOffset,out var li)&&ReferenceEquals(li,e.Instruction))aimLatched=true;};
        if(attribution)vm.BeforeInstruction+=e=>{if(phase>=13){var t=Stopwatch.GetTimestamp();CloseIns(t);lastIns=e.Instruction;lastInsAt=t;}}; // opt-in diagnostic
        // 540 opt-in tap attribution: timestamps on ManagedInstruction keep the native integer kernel on, so each managed opcode is charged with itself plus the
        // kernel instructions that follow it (realistic pass cost, coarser attribution).
        if(report.attributionTap=Array.IndexOf(args,"-canonicalSessionAttributionTap")>=0)vm.ManagedInstruction+=(_,ins)=>{if(phase>=13){var t=Stopwatch.GetTimestamp();CloseIns(t);lastIns=ins;lastInsAt=t;}};
        string idleHash="",target2Hash="";var transition=vm.NativeTargetTransition!;
        int L(uint i)=>vm.TryGetLocalInteger(i,out var v)?v:throw new InvalidOperationException("local"+i.ToString("X")+" unset");
        string Sha(byte[] b)=>Hex(SHA256.Create().ComputeHash(b));
        string ReadTarget(int index){var px=new byte[1024*576*4];session!.Raster.Read(session.Cold.GameStartTargetKeys[index],px);return Sha(px);}
        // Longest interval between the visible events of a pass: its start, every present inside it (in-pass 0x20C/transition presents), its end (diagnostic for
        // passes that present several frames; excludes nothing from the gated pass time).
        double MaxGap(long start,long end){var last=start;var gap=0.0;foreach(var t in presentStamps.Append(end)){gap=Math.Max(gap,(t-last)*1000.0/Stopwatch.Frequency);last=t;}return gap;}
        RouteTrace? routeTrace=null,configTrace=null;CanonicalFieldBattleRoute? route=null;CanonicalTitleConfigRoute? configRoute=null;
        // native 0x72 message wait: WM_LBUTTONDOWN through the native device owner after 40 pending passes (first wait, so the 500 ms caret timer fires) or 2, UP at completion
        void MessageWait(Sys4VmTrace trace){
            if(trace.StopLabel=="native-message-wait-requested"){report.msgWaits++;msgWaitPasses=0;report.msgWaitSites.Add(trace.ActiveScriptName+":"+trace.StopByteOffset.ToString("X")+"@"+report.continuationPasses);}
            else if(trace.StopLabel=="native-message-wait-pending"){msgWaitPasses++;if(msgWaitPasses==(report.msgClicks==0?40:2))deviceInput.QueueMouseMessage(0,true);}
            else if(trace.StopLabel=="native-message-wait-completed"){report.msgClicks++;deviceInput.QueueMouseMessage(0,false);}}
        void RouteSummary(){var r=route!;report.cancelReturnPass=r.CancelReturnPass;report.cancelSe=r.CancelSe;report.cancelConditions=r.CancelConditions;report.battlePass=r.BattlePass;report.battleAt=r.BattleAt;report.battleStop=r.BattleStop;report.fieldReturnPass=r.FieldReturnPass;report.keyTurns=r.KeyTurns;
            report.bunkiRounds=r.BunkiRounds;report.rewardDismissals=r.RewardDismissals.Count;report.mesDismissals=r.MesDismissals.Count;report.laterMenus=r.LaterFocus.Count;report.engageDone=r.Engage?.Complete==true;
            report.routeEvents=r.Events.Concat(r.TurnSelects.SelectMany(t=>t.Events.Select(e=>"select:"+e))).Concat(r.MesDismissals.SelectMany(t=>t.Events.Select(e=>"mes:"+e))).Concat(r.RewardDismissals.SelectMany(t=>t.Events.Select(e=>"reward:"+e)))
                .Concat(r.LaterFocus.SelectMany(t=>t.Events.Select(e=>"selbomb:"+e))).Concat(r.Engage?.Events.Select(e=>"engage:"+e)??Enumerable.Empty<string>()).Concat(r.KeyDrivers.SelectMany((k,i)=>k.Events.Select(e=>"keys"+i+":"+e))).ToList();
            report.routePlans=r.Plans.ToList();report.bunkiRows=r.BunkiRows.ToList();report.turnOutcomes=r.KeyDrivers.Select(k=>k.AcceptedTarget+":"+(k.AttackEntered?"attack":"move")+":refused"+string.Join(",",k.RefusedTargets)).ToList();
            report.movieLoads=movies.LoadCount;report.movieRuns=movies.RunCount;report.movieEofs=movies.EofCount;report.managedTraceCount=(int)Math.Min(int.MaxValue,routeTrace!.Count);routeTrace.Detach();report.spritePackets=Sys4PreparedTargetRaster.SpritePackets;report.spriteBatches=Sys4PreparedTargetRaster.SpriteBatches;}
        var unpacedNext=false;var framePacer=new CanonicalProbeFramePacer();
        if(gameClient!=null){
            report.gameSessionInitialVmFrames=vm.FrameCount;
            // LOGO has inert fixture input. Production will supply the live snapshot/device adapter;
            // this focused client proves the real VM/frame/retirement owners through GameSession.
            if(!report.sharedBootstrap570)gameClient.AttachCanonicalOwner(new Sys4CanonicalGameSessionOwner(session!,RetireCanonicalOwners));
            report.gameSessionSameVm=ReferenceEquals(gameClient.ActiveVm,vm);
        }
        live.Start();
        tick=()=>{
            try{
                report.ticks++;
                var now=Stopwatch.GetTimestamp();
                callbackGapMs=lastCallbackAt==0?0:(now-lastCallbackAt)*1000.0/Stopwatch.Frequency;lastCallbackAt=now;
                // 546 editor fixture: one actual60Hz deadline per callback; missed slots skip, no catch-up/backdating. 539: a timed-branch wait that presented nothing re-enters
                // at the next host tick: native polls that manager with Sleep(0)/Sleep(1) and processes overdue records back to back; pacing every record at a frame
                // made every record overdue (no-render branch) for a whole exchange (539B-D: 1.4 s without a presented frame).
                now=framePacer.WaitForNext(unpacedNext);
                passStartGapMs=lastFrameStart==0?0:(now-lastFrameStart)*1000.0/Stopwatch.Frequency;lastFrameStart=now;var cyclesBefore=ThreadCycles();if(cpuStart<0){cpuStart=ThreadCpu100ns();cycleStart=cyclesBefore;}var gcBefore=GC.CollectionCount(0);var partsBefore=(long[])Sys4NativeSoundBankProtocol.LoadPartTicks.Clone();var loadBefore=Sys4NativeSoundBankProtocol.LoadTicks;var startBefore=Sys4NativeSoundBankProtocol.StartTicks;var resolveBefore=Sys4NativeVfsPcmCatalog.ResolveTicks;var convertBefore=Sys4NativePcmQuantization.ConvertTicks;var devicePrepareBefore=Sys4NativeDirectSoundChannel.PrepareTicks;var lockBefore=Sys4NativeDirectSoundChannel.LockTicks;var exchangesBefore=Sys4NativeOggCodecWorker.ExchangeCount;var opCountBefore=(long[])Sys4NativeOggCodecWorker.OperationCount.Clone();var opTicksBefore=(long[])Sys4NativeOggCodecWorker.OperationTicks.Clone();var exchangeTicksBefore=Sys4NativeOggCodecWorker.ExchangeTicks;var sleptBefore=sleepTicks;var readBefore=readTicks;var callbacksBefore=vm.TimerState.CallbackDispatchCount;loadInPass=false;presentStamps.Clear();var presentsBefore=presents;var presentTicksBefore=presentTicks;var rasterBefore=(long[])Sys4RasterTiming.Ticks.Clone();var recordBefore=(long[])Sys4RecordDrawTiming.Ticks.Clone();var recordCallsBefore=(long[])Sys4RecordDrawTiming.Calls.Clone();var rasterCallsBefore=(long[])Sys4RasterTiming.Calls.Clone();var transitionFramesBefore=transition.FrameCount;
                // Owned in-player device hook at the probe's readiness boundary (first new OP picture, modal flag set, no pending host work); no global input.
                if(phase==3&&!report.clickInjected&&movies.PublishedFrameCount>opPublishedBefore&&(vm.NativeHostFlagsA5198&0x2000)!=0&&!movies.HasPendingHostWork){
                    Require(deviceInput.MouseBinding(0)==0,"authored left button routes to native action 4");edgePollsBefore=deviceInput.EdgePollCount;deviceInput.QueueMouseMessage(0,true);report.clickInjected=true;}
                top.Clear();opHist.Clear();lastIns=null;Sys4VmTrace trace;
                if(gameClient!=null){
                    var input=vm.InputState;
                    var snapshot=report.sharedBootstrap570?CanonicalRoutePass570.Snapshot(input):default;
                    var result=gameClient.Tick(snapshot);
                    Require(result.Status!=GameTickStatus.FrameLimitReached,"GameSession pass cap before stale frame publication");trace=result.Trace;
                }else trace=vm.StepFrame(250000);var vmDone=Stopwatch.GetTimestamp();CloseIns(vmDone);
                var picture=false;var interlocked=false;if(!movies.HasPendingHostWork)movies.QueryNativeFrameSignals(out picture,out interlocked); // cached, non-consuming (same read NativeFrame makes)
                var dirtyBefore=session!.Core.Manager.DirtyB574!=0;var viewBefore=(int)vm.SceneControlState.NativeField9D73C;var flagsBefore=vm.NativeHostFlagsA5198;var f635Before=(uint)vm.NativeHostField635D8;
                var frameAt=Stopwatch.GetTimestamp();var budgetChunk=Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace);if(budgetChunk)report.instructionBudgetChunks++;var frame=budgetChunk?null:gameClient!=null?gameClient.PresentCanonicalFrame():frames.NativeFrame(movies,()=>vm.TimerState.ObserveNativeManager());if(gameClient!=null&&!budgetChunk)report.gameSessionFrameCalls++;var frameDone=Stopwatch.GetTimestamp();
                unpacedNext=vm.TimedBranchWaitActive&&presents==presentsBefore;if(unpacedNext)report.unpacedPasses++;
                // Per-frame cost excludes the authored real short sleep (a native wait), as the probe's TITLE budget does.
                var slept=(sleepTicks-sleptBefore)*1000.0/Stopwatch.Frequency;var evidenceRead=(readTicks-readBefore)*1000.0/Stopwatch.Frequency;report.evidenceReadMaxMs=Math.Max(report.evidenceReadMaxMs,evidenceRead);var ms=(Stopwatch.GetTimestamp()-now)*1000.0/Stopwatch.Frequency-slept-evidenceRead;var callback=vm.TimerState.CallbackDispatchCount-callbacksBefore;
                report.passes++;Record(trace,frame!=null);
                if(frame is {} g){report.frames++;if(g.Drew)report.drawnFrames++;
                    if(phase==0){if(g.Drew)report.openingDrawn++;}
                    else if(phase>=4){if(phase==5){report.titleFadeFrames++;if(g.Drew)report.titleFadeDrawn++;else report.undrawnFade.Add(new Undrawn{pass=report.passes,phase=phase,
                        modalFlag=(vm.NativeHostFlagsA5198&0x400)!=0,prepared=g.Prepared,requested=g.Requested,dirty=g.Dirty,interlocked=trace.StopReason==Sys4VmStopReason.StepLimit});}}
                    else{if(g.Drew)report.modalDrawn++;if(picture)report.modalPictureFrames++;if(picture&&!g.Drew){if((vm.NativeHostFlagsA5198&0x2000)!=0)report.modalPictureNotDrawn++;else report.pictureAfterModalEnd++;report.undrawnPictures.Add(new Undrawn{pass=report.passes,phase=phase,published=movies.PublishedFrameCount,runs=movies.RunCount,eofs=movies.EofCount,
                        modalFlag=(vm.NativeHostFlagsA5198&0x2000)!=0,prepared=g.Prepared,requested=g.Requested,dirty=g.Dirty,interlocked=interlocked});}if(g.Drew&&!picture){if(!dirtyBefore)report.modalDrawnWithoutPicture++; // a dirty manager prepares the gate on its own (00411A40), as in the TITLE fade
                        report.drawnWithoutPicture.Add(new Undrawn{pass=report.passes,phase=phase,published=movies.PublishedFrameCount,runs=movies.RunCount,eofs=movies.EofCount,
                        modalFlag=(vm.NativeHostFlagsA5198&0x2000)!=0,prepared=g.Prepared,requested=g.Requested,dirty=g.Dirty,interlocked=interlocked,dirtyBefore=dirtyBefore,view9D73C=viewBefore,flagsA5198=flagsBefore,field635D8=f635Before});}}}
                else report.blockedFrames++;
                if(phase is >=10 and <=12&&frame is {} q&&(q.Prepared||q.Requested))report.gatePrepared++;
                if(report.passes>1){ // the first pass is the whole immediate startup prefix (setup cost, not an active frame)
                    report.frameMaxMs=Math.Max(report.frameMaxMs,ms);
                    // 538 gate measure: a displayed frame is the work between consecutive visible events of the pass (its start, each present inside it, its end).
                    // A pass that presents several frames (FIELD move/scroll loops) is judged per frame; passMaxMs keeps the whole-pass maximum.
                    if(!loadInPass){report.passMaxMs=Math.Max(report.passMaxMs,ms);report.gatedFrameMaxMs=Math.Max(report.gatedFrameMaxMs,Math.Min(ms,MaxGap(now-readBefore,Stopwatch.GetTimestamp()-readTicks)));}
                    if(ms>TargetMs){report.overBudget++;double T(long x)=>x*1000.0/Stopwatch.Frequency;
                        report.slowFrames.Add(new SlowFrame{cycles=(long)(ThreadCycles()-cyclesBefore),pass=report.passes,phase=phase,ms=ms,vmMs=T(vmDone-now)-slept,frameMs=T(frameDone-frameAt),executed=trace.FrameExecutedInstructionCount,
                            script=trace.ActiveScriptId??-1,stopOpcode=trace.StopOpcode,stopOffset=trace.StopByteOffset,stop=trace.StopReason.ToString(),drew=frame?.Drew==true,record=string.Join(";",Enumerable.Range(0,Sys4RecordDrawTiming.Names.Length).Select(k=>Sys4RecordDrawTiming.Names[k]+":"+T(Sys4RecordDrawTiming.Ticks[k]-recordBefore[k]).ToString("0.0")+"/"+(Sys4RecordDrawTiming.Calls[k]-recordCallsBefore[k]))),raster=string.Join(";",Enumerable.Range(0,Sys4RasterTiming.Names.Length).Select(k=>(k,t:Sys4RasterTiming.Ticks[k]-rasterBefore[k],c:Sys4RasterTiming.Calls[k]-rasterCallsBefore[k])).Where(x=>x.c>0).OrderByDescending(x=>x.t).Take(5)
                                .Select(x=>Sys4RasterTiming.Names[x.k]+":"+T(x.t).ToString("0.0")+"/"+x.c)),loading=loadInPass,presents=presents-presentsBefore,presentMs=T(presentTicks-presentTicksBefore),loadMs=T(Sys4NativeSoundBankProtocol.LoadTicks-loadBefore),startMs=T(Sys4NativeSoundBankProtocol.StartTicks-startBefore),resolveMs=T(Sys4NativeVfsPcmCatalog.ResolveTicks-resolveBefore),convertMs=T(Sys4NativePcmQuantization.ConvertTicks-convertBefore),devicePrepareMs=T(Sys4NativeDirectSoundChannel.PrepareTicks-devicePrepareBefore),exchanges=Sys4NativeOggCodecWorker.ExchangeCount-exchangesBefore,top=string.Join(";",top.Select(x=>x.op.ToString("X")+"@"+x.offset.ToString("X")+":"+x.ms.ToString("0.0"))),opcodes=string.Join(";",opHist.OrderByDescending(x=>x.Value.ms).Take(16).Select(x=>x.Key.ToString("X")+":"+x.Value.n+":"+x.Value.ms.ToString("0.00"))),gc=GC.CollectionCount(0)-gcBefore,maxGapMs=MaxGap(now-readBefore,frameDone-readTicks)});}
                    report.phaseFrameMaxMs[phase]=Math.Max(report.phaseFrameMaxMs[phase],ms); // phase at the start of the pass
                    if(phase!=4)report.activeFrameMaxMs=Math.Max(report.activeFrameMaxMs,ms); // every active frame except the TITLE entry load boundary (diagnostic split)
                    if(phase==0)report.openingFrameMaxMs=Math.Max(report.openingFrameMaxMs,ms);else if(phase<4)report.modalFrameMaxMs=Math.Max(report.modalFrameMaxMs,ms);
                    else if(phase==7){report.idleFrameMaxMs=Math.Max(report.idleFrameMaxMs,ms);report.idleSleepMaxMs=Math.Max(report.idleSleepMaxMs,slept);}}
                if(report.sharedBootstrap570&&CanonicalRoutePass570.IsEmptyShortSleepPoll(trace)){report.blockedPasses++;return;}
                if(report.passes==1){
                    Require(trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopOpcode==0x21c&&trace.StopByteOffset==652&&trace.ActiveScriptId==17731,"first pass reaches the authored LOGO 21C wait");
                    report.firstExecuted=trace.FrameExecutedInstructionCount;phaseStart=live.Elapsed.TotalMilliseconds;}
                if(phase==0&&trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopOpcode==0x20f){
                    report.resumeExecuted=trace.FrameExecutedInstructionCount;report.entryOffset=trace.StopByteOffset;report.resumeOffset=trace.ResumeByteOffset;
                    report.openingWaitMs=live.Elapsed.TotalMilliseconds-phaseStart;phaseStart=live.Elapsed.TotalMilliseconds;phase=1;
                    report.payloadSha256=movies.LoadedPayloadSha256(17458,42);}
                if(phase==1&&(vm.NativeHostFlagsA5198&0x2000)!=0)modalEntered=true;
                if(phase==1)Require(trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopOpcode==0x20f&&trace.StopByteOffset==792,"LOGO caller stays parked through the modal movie");
                if(phase==1&&modalEntered&&(vm.NativeHostFlagsA5198&0x2000)==0&&movies.RunCount>=1&&movies.EofCount>=1){
                    report.modalMs=live.Elapsed.TotalMilliseconds-phaseStart;
                    report.loadCount=movies.LoadCount;report.runCount=movies.RunCount;report.eofCount=movies.EofCount;report.publishedFrames=movies.PublishedFrameCount;
                    report.clockObservations=startupJournal.Count;report.sleepZero=sleepZero;report.rngUnchanged=vm.RandomState==rng;report.activeUploadDelta=raster.SourcePreparationCount-uploads;
                    if(!followOp){Finish();return;}
                    phase=2;phaseStart=live.Elapsed.TotalMilliseconds;opPublishedBefore=movies.PublishedFrameCount;return;}
                if(phase==2){ // the pass after LOGO EOF: authored LOGO cleanup/return and OP entry to its modal barrier
                    Require(trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopOpcode==0x20f&&trace.ActiveScriptId==report.opScriptResource,"LOGO cleanup and OP entry reach the next modal barrier");
                    report.opEntryExecuted=trace.FrameExecutedInstructionCount;report.opEntryOffset=trace.StopByteOffset;report.opResumeOffset=trace.ResumeByteOffset;
                    report.created=session!.Creator.ConsumedOccurrenceCount;report.opPayloadSha256=movies.LoadedPayloadSha256(report.opResource,42);phase=3;return;}
                if(phase==3){
                    Require(trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopOpcode==0x20f&&trace.StopByteOffset==report.opEntryOffset,"OP caller stays parked including cancellation/EOF");
                    if((vm.NativeHostFlagsA5198&0x2000)!=0)opModalEntered=true;
                    if(opModalEntered&&(vm.NativeHostFlagsA5198&0x2000)==0&&movies.RunCount==2&&movies.EofCount==2){
                        report.opModalMs=live.Elapsed.TotalMilliseconds-phaseStart;report.opLoadCount=movies.LoadCount;report.opRunCount=movies.RunCount;report.opEofCount=movies.EofCount;
                        report.opEdgePollDelta=deviceInput.EdgePollCount-edgePollsBefore;report.opQueuedEdges=unchecked((int)deviceInput.QueuedMouseEdges);report.publishedFrames=movies.PublishedFrameCount;
                        report.clockObservations=startupJournal.Count;report.sleepZero=sleepZero;report.rngUnchanged=vm.RandomState==rng;report.activeUploadDelta=raster.SourcePreparationCount-uploads;
                        if(!followTitle){Finish();return;}
                        vm.BeforeInstruction+=costObserver;phase=4;return;}}
                if(phase==4){ // OP cleanup/return, root INIT, TITLE arrays, B4/B9 audio, images, draws and fades: all immediate, to the authored 0x21C wait
                    Require(trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopOpcode==0x21c&&trace.ActiveScriptId==report.titleResource,"OP cleanup, INIT and TITLE reach the authored fade wait");
                    if(running!=null){Close(running,Stopwatch.GetTimestamp());report.titleEntryCosts.Add(running);running=null;}vm.BeforeInstruction-=costObserver; // last one ends with the pass
                    report.titleEntryCosts.Sort((x,y)=>y.ms.CompareTo(x.ms));if(report.titleEntryCosts.Count>8)report.titleEntryCosts.RemoveRange(8,report.titleEntryCosts.Count-8);report.titleEntryMs=ms;report.entryGc=GC.CollectionCount(0)-gcBefore;report.heapBytes=GC.GetTotalMemory(false);double Ms(long t)=>t*1000.0/Stopwatch.Frequency;report.entryConvertMs=Ms(Sys4NativePcmQuantization.ConvertTicks-convertBefore);report.entryDevicePrepareMs=Ms(Sys4NativeDirectSoundChannel.PrepareTicks-devicePrepareBefore);report.entryLockMs=Ms(Sys4NativeDirectSoundChannel.LockTicks-lockBefore);report.entryResolveMs=Ms(Sys4NativeVfsPcmCatalog.ResolveTicks-resolveBefore);report.entryLoadMs=Ms(Sys4NativeSoundBankProtocol.LoadTicks-loadBefore);report.entryStartMs=Ms(Sys4NativeSoundBankProtocol.StartTicks-startBefore);for(var k=0;k<6;k++)report.entryLoadPartsMs[k]=Ms(Sys4NativeSoundBankProtocol.LoadPartTicks[k]-partsBefore[k]);report.titleEntryExchanges=Sys4NativeOggCodecWorker.ExchangeCount-exchangesBefore;
                    report.titleEntryOperations=string.Join(";",Enumerable.Range(0,64).Where(o=>Sys4NativeOggCodecWorker.OperationCount[o]!=opCountBefore[o])
                        .Select(o=>o+":"+(Sys4NativeOggCodecWorker.OperationCount[o]-opCountBefore[o])+":"+((Sys4NativeOggCodecWorker.OperationTicks[o]-opTicksBefore[o])*1000.0/Stopwatch.Frequency).ToString("0.0")));report.titleEntryExchangeMs=(Sys4NativeOggCodecWorker.ExchangeTicks-exchangeTicksBefore)*1000.0/Stopwatch.Frequency;
                    report.titleEntryExecuted=trace.FrameExecutedInstructionCount;report.titleWaitOffset=trace.StopByteOffset;phase=5;phaseStart=live.Elapsed.TotalMilliseconds;return;}
                if(phase==5){ // the authored 800 ms fade wait polls without instructions; completion owns a zero-instruction pass
                    Require(trace.FrameExecutedInstructionCount==0&&trace.StopOpcode==0x21c&&trace.StopByteOffset==report.titleWaitOffset,"TITLE wait polls without instructions");
                    if(trace.StopReason==Sys4VmStopReason.StepLimit){report.titleFadeMs=live.Elapsed.TotalMilliseconds-phaseStart;report.fadePendingAtCompletion=(int)session!.Core.Manager.PendingB57C;phase=6;}
                    else Require(trace.StopReason==Sys4VmStopReason.Waiting,"TITLE fade wait");
                    return;}
                bool IdleSleep(Sys4VmTrace t)=>report.sharedBootstrap570?CanonicalRoutePass570.IsAuthoredShortSleep(t,1052):t.StopReason==Sys4VmStopReason.StepLimit&&t.StopOpcode==0xc8&&t.StopByteOffset==1052&&t.StopLabel=="native-short-sleep-completed";
                if(phase==6){ // label_44: SE 0x3443 on channel 2, callbacks, input poll, to the authored idle sleep(1)
                    Require(IdleSleep(trace),"label_44 reaches the authored idle sleep(1)");report.postWaitExecuted=trace.FrameExecutedInstructionCount;phase=7;return;}
                if(phase==21){ // 544 CONFIG detour: TITLE item3 -> CONFIG/CONFIG1 item 11 (animations off) -> right-button exit -> TITLE idle sleep
                    var cr=configRoute!;var done=false;try{done=cr.Step(trace,report.passes);}finally{report.configEvents=cr.Events.ToList();}
                    if(done){report.configEnterPass=cr.EnterPass;report.configStorePass=cr.StorePass;report.configReturnPass=cr.ReturnPass;report.preferenceBefore=cr.PreferenceBefore;report.preferenceAfter=cr.PreferenceAfter;
                        report.configStored=cr.StoredValue;report.configCurrentData=cr.CurrentDataValue;report.configTitleHover=cr.TitleHoverOk;report.configItemHover=cr.ItemHoverOk;report.configSelectSe=cr.SelectSe;report.configExitSe=cr.ExitSe;
                        report.configTitlePoint=cr.TitlePoint;report.configItemPoint=cr.ItemPoint;configTrace!.Detach();report.idlePasses=0;phase=7;}
                    return;}
                if(phase==7){
                    Require(IdleSleep(trace),"every idle pass ends at the authored sleep(1) after one real native short sleep");
                    report.idlePasses++;report.idleExecuted.Add(trace.FrameExecutedInstructionCount);report.idleExchanges+=Sys4NativeOggCodecWorker.ExchangeCount-exchangesBefore;
                    if(callback!=0)report.idleCallbacks+=callback;else if(trace.FrameExecutedInstructionCount!=14)report.idleOtherCounts++;
                    if(report.idlePasses==24){
                        report.bgmSoundId=vm.AudioState.BgmSoundId;report.channel11Query=sound!.Protocol.Query(11);report.se2Identity=sound.Se.ReadIdentity(2);report.soundDiagnostics=sound.Diagnostics.Count;
                        report.attenuations=string.Join(";",sound.Attenuations.Select(x=>x.Channel+":"+x.Attenuation));
                        // 544: the CONFIG detour first (phase 21), then 24 more TITLE idle passes before the New Game selection (or completion).
                        if(animOff&&configRoute==null){configTrace=new RouteTrace(vm);configRoute=new CanonicalTitleConfigRoute(vm,configTrace);configRoute.Step(trace,report.passes);phase=21;return;}
                        if(gamestart){ // New Game: centre of authored item0 from the TITLE 0x12E hit arrays (probe 499); the inset block local24..27 is unwritten (reads as zero)
                            // TITLE idle frames do not present (534); the backbuffer still holds the last presented TITLE frame, which GAMESTART's 0x20C captures.
                            session!.Raster.Read(1,presented);idleHash=Sha(presented);presentsAtIdleEnd=presents;
                            Require(Enumerable.Range(0x24,4).All(i=>!vm.TryGetLocalInteger((uint)i,out _)),"authored TITLE inset block local24..27 is unwritten");
                            var h=Enumerable.Range(0,0x28).Select(i=>i>=0x24?0:L((uint)i)).ToArray();
                            report.selectX=h[0]+((h[0x0C]-h[0x25])+(h[0x0D]-h[0x24]))/2;report.selectY=h[6]+((h[0x0E]-h[0x27])+(h[0x0F]-h[0x26]))/2;int sx=report.selectX,sy=report.selectY;
                            bool Inside(int i)=>sx-h[i]>=h[0x0C+4*i]-h[0x25]&&sx-h[i]<=h[0x0D+4*i]-h[0x24]&&sy-h[6+i]>=h[0x0E+4*i]-h[0x27]&&sy-h[6+i]<=h[0x0F+4*i]-h[0x26];
                            Require(Inside(0)&&!Enumerable.Range(1,5).Any(Inside),"selection point lies only inside authored item0 (never protected item2)");
                            vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,sx,sy));phase=8;return;}
                        Complete();return;}
                    return;}
                if(phase is 8 or 9){ // hover, then press: passes stay in the authored TITLE idle loop until the 50 ms mouse callback dispatches
                    Require(IdleSleep(trace),"TITLE selection passes stay in the authored idle loop");
                    if(callback==0){if(++report.selectionWaits>64)throw new InvalidOperationException("TITLE mouse callback not dispatched");return;}
                    if(phase==8){report.hoverOk=L(0x31)==0&&L(0x32)==0&&L(0x33)==0&&L(0x35)==0&&L(0x39)==report.selectX&&L(0x3A)==report.selectY;
                        vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,true,false,false,report.selectX,report.selectY));phase=9;return;}
                    report.pressOk=(L(0x35)&1)==1&&L(0x31)==0;
                    vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,report.selectX,report.selectY));vm.BeforeInstruction+=releaseObserver;phase=10;return;}
                if(phase==10){ // release: label_327 item0 -> B4(17648,ch1), B5(1), call GAMESTART; its prologue renders targets 1/2 and reaches native 0x25(1,2,30)@0xAC8
                    if(report.sharedBootstrap570?CanonicalRoutePass570.IsMenuCallbackWait(trace,callback,1052):callback==0&&trace.StopReason==Sys4VmStopReason.StepLimit){Require(IdleSleep(trace),"release wait stays in the idle loop");if(++report.selectionWaits>64)throw new InvalidOperationException("release callback not dispatched");return;}
                    report.releaseStop=trace.StopReason+":"+trace.StopLabel;report.releaseOffset=trace.StopByteOffset;report.releaseScript=trace.ActiveScriptName;report.releaseDepth=trace.ExternalScriptDepth;report.releaseExecuted=trace.FrameExecutedInstructionCount;
                    Require(trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopLabel=="native-transition-requested"&&trace.StopOpcode==0x25&&trace.StopByteOffset==0xAC8&&trace.ActiveScriptName=="GAMESTART.BIN"&&trace.ExternalScriptDepth==2,"GAMESTART native 0x25@0xAC8 sets flag 8 and blocks");
                    vm.BeforeInstruction-=releaseObserver;
                    report.gsOps=releaseTrace.SkipWhile(t=>t[0]!=0xDA8).Where(t=>t[1] is 0x1f8 or 0x1f9 or 0x1fa or 0x20c or 0x20d or 0x20e or 0x25 or 0x1f6 or 0x23d).Select(t=>t[0]).ToList();
                    report.gsOpsOk=report.gsOps.SequenceEqual(new[]{0x96C,0x990,0x99C,0x9A0,0x9C0,0x9CC,0x9D0,0x4C10,0xA30,0xA54,0xA60,0xA64,0xABC,0xAC8});
                    report.presentsBeforeRelease=presents-presentsAtIdleEnd; // hover/press frames may present; content identity is checked through the 0x20C capture (target1)
                    releaseAt=Stopwatch.GetTimestamp(); // target reads wait for the transition end
                    report.se1Identity=sound!.Se.ReadIdentity(1);report.releaseAttenuations=string.Join(";",sound.Attenuations.Select(x=>x.Channel+":"+x.Attenuation));
                    report.transitionSource=transition.Source1FC0;report.transitionDestination=transition.Destination1FC4;report.transitionStep=transition.Step2028;report.transitionDuration=(int)transition.Timer.Duration;
                    phase=11;return;}
                if(phase==11){ // native 0x25 pump: each present happens inside the pass (0043B180); the drawn alpha is the pre-step value, as the probe's oracle reads it
                    Require(trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"transition pass stop "+trace.StopReason+":"+trace.StopLabel);report.transitionPasses++;
                    if(transition.FrameCount==transitionFramesBefore+1&&(vm.NativeHostFlagsA5198&8)!=0)report.drawnAlphas.Add(Math.Min(transition.Alpha1FB8-transition.Step2028,0xFF));
                    report.transitionDetail.Add(((Stopwatch.GetTimestamp()-releaseAt)*1000.0/Stopwatch.Frequency).ToString("0.0")+"ms:a"+transition.Alpha1FB8+":f"+transition.FrameCount+":late"+transition.Timer.Lateness);
                    if((vm.NativeHostFlagsA5198&8)==0){report.transitionAlphaFinal=transition.Alpha1FB8;report.transitionPresents=transition.FrameCount;
                        // Quiet point (the next pass is the GAMESTART continuation): read the backbuffer and both authored targets.
                        session!.Raster.Read(1,presented);var finalHash=Sha(presented);var t1=ReadTarget(0);target2Hash=ReadTarget(1);
                        report.target1IsTitle=t1==idleHash;report.presentedUnchangedAtRelease=report.target1IsTitle; // 0x20C at release captured exactly the idle-end backbuffer
                        report.target2Distinct=target2Hash!=idleHash;report.finalIsTarget2=finalHash==target2Hash;report.gsIdleFlagsZero=true;phase=12;}
                    else if(report.transitionPasses>400)throw new InvalidOperationException("0x25 transition did not complete");
                    return;}
                if(phase==12){ // GAMESTART continuation to its authored idle sleep(1)@0xC34; the 50 ms callback adds instructions
                    Require((report.sharedBootstrap570?CanonicalRoutePass570.IsAuthoredShortSleep(trace,0xC34):trace.StopReason==Sys4VmStopReason.StepLimit&&trace.StopOpcode==0xc8&&trace.StopByteOffset==0xC34&&trace.StopLabel=="native-short-sleep-completed")&&trace.ActiveScriptName=="GAMESTART.BIN","GAMESTART idle sleep(1)@0xC34");
                    var continuationPass=report.gsIdlePasses==0;report.gsIdlePasses++;report.gsIdleExecuted.Add(callback!=0?-trace.FrameExecutedInstructionCount:trace.FrameExecutedInstructionCount); // negative: callback pass
                    if(continuationPass){if(trace.FrameExecutedInstructionCount!=31)report.gsIdleOther++;} // probe 500 continuation[0]: the pass after completion runs 31 instructions to the sleep
                    else if(callback!=0)report.gsIdleCallbacks++;else if(trace.FrameExecutedInstructionCount!=7)report.gsIdleOther++;
                    if(vm.NativeHostFlagsA5198!=0)report.gsIdleFlagsZero=false;
                    if(report.gsIdlePasses==64){report.gsIdleFlagsZero&=vm.NativeHostFlagsA5198==0;report.view9D73C=(int)vm.SceneControlState.NativeField9D73C;report.transitionReports=transitionReports.Count;
                        session!.Raster.Read(1,presented);report.finalIsTarget2&=Sha(presented)==target2Hash;report.channel11Query=sound!.Protocol.Query(11);report.soundDiagnostics=sound.Diagnostics.Count;
                        if(!field){Complete();return;}
                        // GAMESTART menu (label_424 mouse_callback(50,label_304)): authored 0x12E hit arrays (insets local1..4, rects local5, offsets local195/1F9, count local0);
                        // item0 = Start. Runtime-sized kind0 creations then allocate at the native 0x1F8 call under the explicit on-demand owner policy (probe 523).
                        int Z(uint i)=>vm.TryGetLocalInteger(i,out var v)?v:0;var count=L(0);Require(count==37,"GAMESTART authors 37 menu hit items");
                        int[] ins={Z(1),Z(2),Z(3),Z(4)};int GR(int i)=>L((uint)(5+i));int GX(int i)=>L((uint)(0x195+i));int GY(int i)=>L((uint)(0x1F9+i));
                        report.startX=GX(0)+((GR(0)-ins[1])+(GR(1)-ins[0]))/2;report.startY=GY(0)+((GR(2)-ins[3])+(GR(3)-ins[2]))/2;int gx=report.startX,gy=report.startY;
                        bool GInside(int i)=>gx-GX(i)>=GR(4*i)-ins[1]&&gx-GX(i)<=GR(4*i+1)-ins[0]&&gy-GY(i)>=GR(4*i+2)-ins[3]&&gy-GY(i)<=GR(4*i+3)-ins[2];
                        Require(GInside(0)&&!Enumerable.Range(1,count-1).Any(GInside),"GAMESTART point lies only inside authored item0 (Start)");
                        session!.Creator.EnableOnDemandKind0(()=>session.Keys.Next());
                        vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,gx,gy));report.selectionWaits=0;phase=13;}
                    return;}
                int Lz(uint i)=>vm.TryGetLocalInteger(i,out var v)?v:0;
                if(phase is 13 or 14){ // GAMESTART hover, then press: until the 50 ms mouse callback dispatches
                    Require(trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"GAMESTART selection stop "+trace.StopReason+":"+trace.StopLabel);
                    if(callback==0){if(++report.selectionWaits>64)throw new InvalidOperationException("GAMESTART mouse callback not dispatched");return;}
                    if(phase==13){report.startHoverOk=Lz(0x3F5)==0&&Lz(0x3ED)==report.startX&&Lz(0x3EE)==report.startY&&Lz(0x3F4)==0;
                        vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,true,false,false,report.startX,report.startY));report.selectionWaits=0;phase=14;return;}
                    report.startPressOk=(Lz(0x3F2)&1)==1&&Lz(0x3F4)==0;
                    vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,report.startX,report.startY));report.selectionWaits=0;phase=15;return;}
                if(phase==15){ // release: Start path (target1 re-creation) to native 0x24(1,80)@0x67AC
                    Require(trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"GAMESTART release stop "+trace.StopReason+":"+trace.StopLabel);
                    if(trace.StopLabel!="native-transition-requested"){if(++report.selectionWaits>16)throw new InvalidOperationException("GAMESTART Start fade not requested");return;}
                    report.startStop=trace.StopOpcode.ToString("X")+"@"+trace.StopByteOffset.ToString("X")+":"+trace.ActiveScriptName;report.startReleaseOk=Lz(0x3F4)==1&&Lz(0x3F7)==0;
                    Require(trace.StopOpcode==0x24&&trace.StopByteOffset==0x67AC&&trace.ActiveScriptName=="GAMESTART.BIN","GAMESTART Start requests native 0x24(1,80)@0x67AC");phase=16;return;}
                if(phase==16){ // authored white fade pump (each frame presents inside the pass)
                    Require(trace.StopReason is Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit,"fade pass stop "+trace.StopReason+":"+trace.StopLabel);report.fadePasses++;
                    if(transition.FrameCount==transitionFramesBefore+1&&(vm.NativeHostFlagsA5198&8)!=0)report.fadeFramesDrawn++;
                    if((vm.NativeHostFlagsA5198&8)==0){report.fadeComplete=true;phase=17;}else if(report.fadePasses>2000)throw new InvalidOperationException("0x24 fade did not complete");
                    return;}
                if(phase==17){ // continuation: scenario, message waits, AIM, to the first controllable FIELD wait
                    if(Sys4CanonicalMovieStack.IsBlockedHostPass(trace)){report.blockedPasses++;return;}
                    report.continuationPasses++;
                    var key=trace.StopReason+":"+trace.StopLabel+":"+trace.ActiveScriptName+":"+trace.StopByteOffset.ToString("X");
                    if(report.contStops.Count==0||report.contStops[^1]!=key){if(report.contStops.Count<2000)report.contStops.Add(key);}
                    if(trace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit)){report.contError=key;throw new InvalidOperationException("continuation stop "+key);}
                    MessageWait(trace);
                    // AIM objective panel (poll 0xC8@0x3FC): press at the first poll at the current cursor, release after its latch instruction executed
                    if(trace.ActiveScriptName=="AIM.BIN"&&trace.StopByteOffset==0x3FC&&report.aimReleasePass<0){report.aimPolls++;
                        if(report.aimPressPass<0){vm.InputState.ReadPosition(out var px,out var py);vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,true,false,false,px,py));report.aimPressPass=report.continuationPasses;vm.BeforeInstruction+=aimObserver;}
                        else if(aimLatched){vm.InputState.ReadPosition(out var rx,out var ry);vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,rx,ry));report.aimReleasePass=report.continuationPasses;vm.BeforeInstruction-=aimObserver;}
                        else if(report.aimPolls>2000)throw new InvalidOperationException("AIM latch not observed within 2000 polls");}
                    if(report.aimReleasePass>=0&&trace.ActiveScriptName=="FIELD.BIN"&&trace.StopOpcode==0xc8&&trace.StopByteOffset==0x5284){report.fieldReachedPass=report.continuationPasses;report.fieldDepth=trace.ExternalScriptDepth;
                        if(battle){ // the route starts on this same pass, as the probe's tutorial plan does
                            routeTrace=new RouteTrace(vm);route=new CanonicalFieldBattleRoute(vm,routeTrace,deviceInput,session!.Closure.Values){CancelForecast=cancelProfile};report.routeStartPass=report.continuationPasses;phase=19;
                            if(route.Step(trace,report.continuationPasses))throw new InvalidOperationException("route ended on its first pass");return;}
                        phase=18;return;}
                    if(report.continuationPasses>40000)throw new InvalidOperationException("first controllable FIELD wait not reached within 40000 passes");
                    return;}
                // 541 host duty (battle profile): speculative battle movie preparation on FIELD passes outside BTL (reads globals; starts helper work in the background).
                if(battle&&phase is 18 or 19&&trace.ActiveScriptName!="BTL.BIN"){var observeAt=Stopwatch.GetTimestamp();session!.Movies!.ObserveBattleCandidates();
                    report.speculativeObserveMaxMs=Math.Max(report.speculativeObserveMaxMs,(Stopwatch.GetTimestamp()-observeAt)*1000.0/Stopwatch.Frequency);
                    report.speculativeQueued=session.Movies.SpeculativeQueued;report.speculativeSets=session.Movies.SpeculativeSets;report.firstSpeculativeSet=session.Movies.FirstSpeculativeSet;}
                if(phase==18){ // the controllable FIELD wait, measured
                    if(Sys4CanonicalMovieStack.IsBlockedHostPass(trace)){report.blockedPasses++;return;}
                    report.fieldIdlePasses++;report.fieldIdleExecuted.Add(callback!=0?-trace.FrameExecutedInstructionCount:trace.FrameExecutedInstructionCount);
                    if(!(trace.ActiveScriptName=="FIELD.BIN"&&trace.StopOpcode==0xc8&&trace.StopByteOffset==0x5284))report.fieldIdleOther++;
                    if(report.fieldIdlePasses==64){report.channel11Query=sound!.Protocol.Query(11);report.soundDiagnostics=sound.Diagnostics.Count;Complete();}
                    return;}
                if(phase==19){ // 538 route: the probe's continuation chain from the first FIELD wait through the first battle to the FIELD return
                    if(Sys4CanonicalMovieStack.IsBlockedHostPass(trace)){report.blockedPasses++;if(battleCaptureOn&&capture539.passes.Count<20000)capture539.passes.Add("blocked:live"+Sample()+":drew"+(frame?.Drew==true?1:0));return;}
                    report.continuationPasses++;
                    var key=trace.StopReason+":"+trace.StopLabel+":"+trace.ActiveScriptName+":"+trace.StopByteOffset.ToString("X");
                    if(report.contStops.Count==0||report.contStops[^1]!=key){if(report.contStops.Count<4000)report.contStops.Add(key);}
                    if(trace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit)){report.contError=key;throw new InvalidOperationException("route stop "+key);}
                    MessageWait(trace);if(vm.AudioState.BgmSoundId!=(report.bgmSequence.Count==0?int.MinValue:report.bgmSequence[^1]))report.bgmSequence.Add(vm.AudioState.BgmSoundId);
                    try{if(route!.Step(trace,report.continuationPasses)){RouteSummary();phase=20;}
                        if(route.BattlePass>=0&&report.battleMovieRunsBefore<0){report.battleMovieRunsBefore=movies.RunCount;report.battlePreference=vm.TryGetGlobalInteger(0x321D,out var bp)?bp:int.MinValue;}}catch(Exception){RouteSummary();StopCapture("exception");throw;}
                    // 539: capture runs from the BTL entry instruction (BattleMoviesStarting) to the first pass stopping in REWARD or FIELD, or the sample limit.
                    if(battleCaptureOn&&capture539.passes.Count<20000)capture539.passes.Add(report.continuationPasses+":"+trace.ActiveScriptName+"@"+trace.StopByteOffset.ToString("X")+":"+trace.StopLabel+":x"+trace.FrameExecutedInstructionCount+":h"+vm.NativeHostField635D8+":f"+vm.NativeHostFlagsA5198.ToString("X")+":drew"+(frame?.Drew==true?1:0)+":live"+Sample()+":pending"+(movies.HasPendingHostWork?1:0));
                    capPass=report.continuationPasses+1; // the pass the next presents belong to
                    if(battleCaptureOn&&trace.ActiveScriptName is "REWARD.BIN" or "FIELD.BIN")StopCapture("left BTL:"+trace.ActiveScriptName+"@"+trace.StopByteOffset.ToString("X"));
                    else if(battleCaptureOn&&trace.ActiveScriptName!="BTL.BIN"&&capture539.marks.Count<6000)capture539.marks.Add("pass"+capPass+":"+trace.ActiveScriptName+"@"+trace.StopByteOffset.ToString("X"));
                    else if(battleCaptureOn&&capture539.rows.Count>=CaptureLimit)StopCapture("sample limit");
                    if(phase==19&&report.continuationPasses>120000){RouteSummary();throw new InvalidOperationException("FIELD return after the first battle not reached within 120000 passes");}
                    return;}
                if(phase==20){ // the FIELD selection wait after the battle, measured
                    if(Sys4CanonicalMovieStack.IsBlockedHostPass(trace)){report.blockedPasses++;return;}
                    report.routeIdlePasses++;if(!(trace.ActiveScriptName=="FIELD.BIN"&&trace.StopOpcode==0xc8&&trace.StopByteOffset==0x5284))report.routeIdleOther++;
                    if(report.routeIdlePasses==64){report.channel11Query=sound!.Protocol.Query(11);report.soundDiagnostics=sound.Diagnostics.Count;Complete();}
                    return;}
                void Complete(){
                    {
                                    // 535 equivalence proof, after the measured passes so it cannot warm them (its own registry; real workers and refill code).
                        {var primary=sound.Pcm.ResolveForPreparation(36)??throw new InvalidOperationException("TITLE BGM 36 resolves to no plain resource");
                         Sys4NativePcmResource? other=null;
                         for(var id=2;id<64&&other==null;id++){if(id==36)continue;var r=sound.Pcm.ResolveForPreparation(id);if(r==null)continue;var head=new byte[4];r.CopyFresh().Read(head,4,out _);
                          if(head[0]==0x4F&&head[1]==0x67&&head[2]==0x67&&head[3]==0x53&&r.LogicalId!=primary.LogicalId){other=r;report.otherMusic=id;}}
                         NativeOggPreparedStreamTests.Run(output,sound,primary,other??throw new InvalidOperationException("no second Ogg music resource"));report.preparedEquivalence=true;}
                        report.soundLoads=sound.LoadSamples.ToList();report.pcmRetainedHits=sound.Catalog.RetainedHits;report.preparedStreams=sound.Streams.Prepared;report.adoptedStreams=sound.Streams.Adopted;report.rebuiltStreams=sound.Streams.Rebuilt;report.replayedCalls=sound.Streams.ReplayedCalls;report.streamOutcomes=string.Join(";",sound.Streams.Outcomes);report.workerStartMs=sound.WorkerStartMs.ToArray();
                        // After the measured run: the cost of the two identity hashes each worker start performs (diagnostic split of workerStartMs).
                        double HashMs(string path){var at=Stopwatch.GetTimestamp();using(var h=SHA256.Create())h.ComputeHash(File.ReadAllBytes(path));return (Stopwatch.GetTimestamp()-at)*1000.0/Stopwatch.Frequency;}
                        var combatDir=Path.Combine(Directory.GetParent(Application.dataPath)!.Parent!.FullName,"Tools/Artifacts/CombatC3Animated");
                        report.workerHashMs=HashMs(Path.Combine(combatDir,"OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe"));report.codecHashMs=HashMs(Path.Combine(combatDir,"ManagedOgg384Final/x86/ogg_codec_candidate382.dll"));
                        report.clockObservations=startupJournal.Count;report.sleepZero=sleepZero;report.rngUnchanged=vm.RandomState==rng;report.activeUploadDelta=raster.SourcePreparationCount-uploads;
                        report.preloadedTexturesTotal=session!.PreloadedTextures;report.compositionHits=Sys4PreparedRecordMatrixHost.CacheHits;report.compositionMisses=Sys4PreparedRecordMatrixHost.CacheMisses;report.compositionVerified=Sys4PreparedRecordMatrixHost.CacheVerified;
                        capture=false;Finish();}}
                if(live.ElapsedMilliseconds>(battle?2700000:field?720000:60000))throw new TimeoutException("profile deadline");
            }catch(Exception e){Fail(e);}
        };
        EditorApplication.update+=() => tick?.Invoke();
    }

    private static void Finish()
    {
        tick=null;
        var expected=JsonUtility.FromJson<Expected>(File.ReadAllText(Path.Combine(Directory.GetParent(Application.dataPath)!.Parent!.FullName,"Tools/Artifacts/CombatC3Animated/NativeModal360With532/repeat-0/native-opening360-modal.json")));
        var issues=new List<string>();
        void Same(bool ok,string what){if(!ok)issues.Add(what);}
        Same(report.firstExecuted==89236,"first pass instructions "+report.firstExecuted+" (probe 89236)");
        Same(report.resumeExecuted==5,"wait-resume pass instructions "+report.resumeExecuted+" (probe 4 + the 20F entry)");
        Same(report.entryOffset==expected.entryOffset&&report.resumeOffset==expected.resumeOffset,"modal entry/resume offsets");
        Same(report.loadCount==expected.LoadCount&&report.runCount==expected.RunCount&&report.eofCount==expected.EofCount,"movie Load/Run/Eof counts");
        Same(report.payloadSha256==expected.payloadSha256,"LOGO movie payload identity");
        // The scenario draws RNG and creates runtime-sized kind0 sources (on-demand owner policy); the FIELD profile records both instead (rngState, activeUploadDelta).
        Same(report.profile is "field" or "battle" or "battlecancel" or "battleoff"||report.rngUnchanged&&report.activeUploadDelta==0,"RNG unchanged and no active source preparation");
        Same(report.drawnFrames>0&&report.publishedFrames>0,"frames drawn and pictures published");
        // While the modal flag (0x2000) is set every new picture draws, and nothing draws without one. A picture published together with EOF meets a cleared flag, and the
        // gate does not prepare (00411A40 view condition); it is counted apart (pictureAfterModalEnd) and kept in undrawnPictures (OP cancellation, 533 evidence).
        Same(report.modalPictureNotDrawn==0&&report.modalDrawnWithoutPicture==0,"modal frames draw exactly when the movie signals a new picture, or when the manager was already dirty (pre-frame)");
        Same(report.undrawnPictures.All(u=>!u.modalFlag&&!u.prepared&&u.eofs==u.runs),"pictures left undrawn only after EOF cleared the modal flag");
        if(report.profile=="op"){
            var op=JsonUtility.FromJson<ExpectedOp>(File.ReadAllText(Path.Combine(Directory.GetParent(Application.dataPath)!.Parent!.FullName,"Tools/Artifacts/CombatC3Animated/NativeOpeningOp361With532/repeat-0/native-opening361-op.json")));
            Same(report.opScriptResource==op.opScriptResource&&report.opResource==op.opResource,"OP script/movie resources");
            Same(report.opEntryExecuted==8,"LOGO cleanup + OP entry instructions "+report.opEntryExecuted+" (probe 8)");
            Same(report.opEntryOffset==op.entryOffset&&report.opResumeOffset==op.resumeOffset,"OP modal entry/resume offsets");
            Same(report.opPayloadSha256==op.payloadSha256,"OP movie payload identity");
            Same(report.opLoadCount==op.LoadCount&&report.opRunCount==op.RunCount&&report.opEofCount==op.EofCount,"OP Load/Run/Eof counts");
            Same(report.clickInjected&&report.opEdgePollDelta>0&&report.opQueuedEdges==0,"owned left click reached the native consuming input");
            Same(report.created==op.created,"OP allocates the same prepared ordinary lifetime ("+report.created+")");}
        if(report.profile is "title" or "gamestart" or "field"){
            Same(report.initResource==17732&&report.titleResource==17733,"root INIT/TITLE resources (probe 362 identities)");
            Same(report.titleWaitOffset==9936,"TITLE fade wait offset "+report.titleWaitOffset+" (probe 9936)");
            Same(report.titleEntryExecuted==63,"OP cleanup + INIT + TITLE to the fade wait "+report.titleEntryExecuted+" instructions (probe 4+7+8+1+3+39+1)");
            Same(report.titleFadeFrames>0&&report.undrawnFade.All(u=>u.interlocked&&!u.modalFlag&&!u.prepared)&&report.titleFadeDrawn+report.undrawnFade.Count==report.titleFadeFrames,"every TITLE fade frame draws while the 0x400 wait flag is set (534 gate evidence); only the frame after the completion pass is undrawn");
            Same(report.fadePendingAtCompletion==0,"the authored fade is retired by a drawn frame before the completion pass");
            Same(report.postWaitExecuted==35,"label_44 to the idle sleep "+report.postWaitExecuted+" instructions (probe 34 steps + the sleep)");
            Same(report.idleOtherCounts==0&&report.idleCallbacks>=4&&report.idleExecuted.All(x=>x==14||x==55||x==62),"idle passes run the authored 14-instruction loop, or 55/62 when the 50 ms callback dispatches (probe 364)");
            Same(report.preparedEquivalence,"prepared Ogg stream equivalence (native-ogg-prepared535-tests.json)");
            Same(report.profile=="field"?report.preparedStreams==report.preparedMusic&&report.adoptedStreams>=1:report.preparedMusic==1&&report.preparedStreams==1&&report.adoptedStreams==1&&report.rebuiltStreams==0,"the prepared TITLE BGM stream is adopted by verified replay without a rebuild ("+report.streamOutcomes+")");
            Same(report.firstShortSleepPhase==6,"real short sleeps start only at the authored idle sleep");
            Same(report.bgmSoundId==36&&report.channel11Query==1&&report.se2Identity==0x3443&&report.soundDiagnostics==0&&report.attenuations=="1:0;11:0;2:0","TITLE audio owners: BGM 36 playing on channel 11, SE 0x3443 on channel 2, base attenuations only, no diagnostics");}
        if(report.profile is "gamestart" or "field"){ // probe 499/500 evidence (NativeTitleSelect499 / NativeTransition500)
            Same(report.hoverOk&&report.pressOk,"hover callback hit-tests item0; press latches local35 bit0");
            Same(report.gsOpsOk,"GAMESTART authored prologue presentation order to native 0x25 ("+string.Join(",",report.gsOps.Select(o=>o.ToString("X")))+")");
            Same(report.target1IsTitle&&report.target2Distinct&&report.presentedUnchangedAtRelease,"0x20C captured the presented TITLE into target1; target2 holds a distinct scene; presentation unchanged before 0x25");
            Same(report.se1Identity==17648&&report.releaseAttenuations=="1:0;11:0;2:0;1:0","item0 loads SE 17648 on channel 1 (attenuation request 1:0)");
            Same(report.transitionSource==1&&report.transitionDestination==2&&report.transitionStep==16&&report.transitionDuration==30&&report.transitionReports==0,"0041AE80 duration 30: interval 30, step 16, targets 1->2");
            report.alphasMatchProbe=report.drawnAlphas.SequenceEqual(Enumerable.Range(0,15).Select(k=>1+16*k))&&report.transitionPresents==18;
            Same(report.drawnAlphas.Count>0&&report.drawnAlphas.All(a=>a%16==1&&a<=225)&&report.drawnAlphas.Zip(report.drawnAlphas.Skip(1),(x,y)=>y>x).All(b=>b)&&report.transitionAlphaFinal==257,"cross-fade alphas rise in authored 16-steps to completion (alpha 257)");
            Same(report.finalIsTarget2&&report.gatePrepared==0&&report.view9D73C==0,"completion presents target2 exactly; the 00411E7C gate never runs the manager during transition/idle");
            Same(report.gsIdleFlagsZero&&report.gsIdleOther==0&&report.gsIdleCallbacks>=4,"GAMESTART continuation (31 instructions) then the authored 7-instruction sleep(1) loop plus the 50 ms callback; host flags clear");
            Same(report.channel11Query==1&&report.soundDiagnostics==0,"BGM channel 11 keeps playing; no Sound diagnostics");}
        if(report.profile is "field" or "battle" or "battlecancel" or "battleoff"){ // probe 523 evidence (native-gamestart523-select.json): 142 message waits/clicks, AIM press/release, FIELD wait 0x5284 at depth 1
            Same(report.startHoverOk&&report.startPressOk&&report.startReleaseOk,"GAMESTART Start hover/press/release (locals 3ED/3EE/3F2/3F4/3F7)");
            Same(report.fadeComplete&&report.fadeFramesDrawn>0,"authored 0x24(1,80) white fade completes ("+report.fadeFramesDrawn+" frames; probe synthetic clock 79)");
            // The probe records SC0000 waits in msgWaits and the waits after the SC2000 load in afterLoad.msgWaits; both before its first controllable FIELD wait.
            var probe=JsonUtility.FromJson<ProbeRoute>(File.ReadAllText(Path.Combine(Directory.GetParent(Application.dataPath)!.Parent!.FullName,"Tools/Artifacts/CombatC3Animated/NativeSelect523With536Binary/repeat-0/native-gamestart523-select.json")));
            // The battle profile runs the whole probe 528 route, so it compares every wait the probe recorded (NativeBattle537Acceptance, through the FIELD return).
            if(report.profile is "battle" or "battlecancel" or "battleoff")probe=JsonUtility.FromJson<ProbeRoute>(File.ReadAllText(Path.Combine(Directory.GetParent(Application.dataPath)!.Parent!.FullName,"Tools/Artifacts/CombatC3Animated/NativeBattle537Acceptance/repeat-0/native-gamestart523-select.json")));
            var expectedSites=probe.msgWaits.Concat(probe.afterLoad.msgWaits).Where(w=>report.profile is "battle" or "battlecancel" or "battleoff"||w.n<probe.fieldControllable.n).Select(w=>w.ActiveScriptName+":"+w.StopByteOffset.ToString("X")).ToList();
            // 543 forecast cancel: the route is the probe's up to the first SELACT forecast, so its waits are the probe's in order up to that point (a prefix).
            if(report.profile=="battlecancel")expectedSites=expectedSites.Take(report.msgWaitSites.Count).ToList();
            report.expectedMsgWaits=expectedSites.Count;
            Same(report.msgWaitSites.Select(x=>x.Split('@')[0]).SequenceEqual(expectedSites)&&report.msgClicks==report.msgWaits,"scenario message waits equal the probe's sites in order ("+report.msgWaits+" vs "+expectedSites.Count+"), each completed by one owned click");
            Same(report.aimPressPass>=0&&report.aimReleasePass>report.aimPressPass,"AIM objective press, release after its latch");
            Same(report.fieldReachedPass>0&&report.fieldDepth==1&&report.fieldIdleOther==0,"first controllable FIELD wait 0xC8@0x5284 at depth 1, held for 64 passes");
            }
        if(report.profile is "config" or "battleoff"){ // 544: the authored CONFIG1 combat-animation option (item 11), reached from TITLE item3
            Same(report.configTitleHover&&report.configItemHover,"TITLE 0x12E reports item3 and CONFIG1 0x12E reports item 11 at the computed points ("+report.configTitlePoint+" / "+report.configItemPoint+")");
            Same(report.preferenceBefore==0&&report.preferenceAfter==1&&report.configStored==1&&report.configCurrentData==1,"CONFIG1 item 11 sets G321D bit0 over the INITCONFIG default 0 and stores it in the current-data map (0x1A2@0x17E8)");
            Same(report.configSelectSe&&report.configExitSe,"item release and right-button exit play their authored sound effects (0xB4)");
            Same(report.configEnterPass>0&&report.configStorePass>report.configEnterPass&&report.configReturnPass>report.configStorePass,"CONFIG returns to the TITLE idle loop after the store");}
        if(report.profile=="battleoff"){ // 544: the probe 528 route with combat animations off (no native animations-off probe route exists; the route's decisions are the probe's)
            var text=File.ReadAllText(Path.Combine(Directory.GetParent(Application.dataPath)!.Parent!.FullName,"Tools/Artifacts/CombatC3Animated/NativeBattle537Acceptance/repeat-0/field-turns527.json"));
            var turns=JsonUtility.FromJson<ProbeTurns>(text);
            var rows=System.Text.RegularExpressions.Regex.Match(text,"\"bunkiRows\":\\s*\\[(.*?)\\]\\s*\\]",System.Text.RegularExpressions.RegexOptions.Singleline).Groups[1].Value;
            report.expectedBunkiRows=System.Text.RegularExpressions.Regex.Matches(rows,"\\[\\s*(-?\\d+)\\s*,\\s*(-?\\d+)\\s*,\\s*(-?\\d+)").Cast<System.Text.RegularExpressions.Match>().Select(m=>m.Groups[1].Value+":"+m.Groups[2].Value+":"+m.Groups[3].Value).ToList();
            Same(report.scenarioLoads.Select(l=>l.name).SequenceEqual(report.expectedLoads),"scenario loads "+string.Join(",",report.scenarioLoads.Select(l=>l.name))+" equal the probe route's");
            Same(report.bunkiRows.Skip(1).SequenceEqual(report.expectedBunkiRows),"BUNKI rounds (caller site, row) equal the probe's ("+string.Join(" ",report.bunkiRows)+")");
            Same(report.turnOutcomes.Skip(1).SequenceEqual(turns.turns.Select(t=>t.AcceptedTarget+":"+(t.AttackEntered?"attack":"move")+":refused"+string.Join(",",t.RefusedTargets))),"keyboard turns equal the probe's ("+string.Join(" ",report.turnOutcomes)+")");
            Same(report.engageDone&&report.battlePass>0&&report.battlePreference==1,"SELACT Engage enters BTL.BIN with G321D bit0 set ("+report.battleAt.ToString("X")+" "+report.battleStop+")");
            Same(report.battleMovieRunsBefore>=0&&report.movieRuns==report.battleMovieRunsBefore,"the compact battle runs no battle movie (0x236) after BTL entry");
            Same(report.rewardDismissals>=1&&report.fieldReturnPass>report.battlePass&&report.routeIdleOther==0,"REWARD dismissed; FIELD selection wait 0xC8@0x5284 after the battle, held for 64 passes");}
        if(report.profile=="battle"){ // probe 528 evidence (NativeBattle537Acceptance field-turns527.json): the same route decisions, battle entry and FIELD return
            var path=Path.Combine(Directory.GetParent(Application.dataPath)!.Parent!.FullName,"Tools/Artifacts/CombatC3Animated/NativeBattle537Acceptance/repeat-0/field-turns527.json");
            var text=File.ReadAllText(path);var turns=JsonUtility.FromJson<ProbeTurns>(text);report.expectedBattleAt=turns.battleAt;report.expectedBattleStop=turns.battleStop;
            // bunkiRows is a nested array (not JsonUtility-readable): [[round, caller offset, row], ...].
            var rows=System.Text.RegularExpressions.Regex.Match(text,"\"bunkiRows\":\\s*\\[(.*?)\\]\\s*\\]",System.Text.RegularExpressions.RegexOptions.Singleline).Groups[1].Value;
            report.expectedBunkiRows=System.Text.RegularExpressions.Regex.Matches(rows,"\\[\\s*(-?\\d+)\\s*,\\s*(-?\\d+)\\s*,\\s*(-?\\d+)").Cast<System.Text.RegularExpressions.Match>().Select(m=>m.Groups[1].Value+":"+m.Groups[2].Value+":"+m.Groups[3].Value).ToList();
            Same(report.scenarioLoads.Select(l=>l.name).SequenceEqual(report.expectedLoads),"scenario loads "+string.Join(",",report.scenarioLoads.Select(l=>l.name))+" equal the probe route's");
            Same(report.bunkiRows.Skip(1).SequenceEqual(report.expectedBunkiRows),"BUNKI rounds (caller site, row) equal the probe's ("+string.Join(" ",report.bunkiRows)+")");
            Same(report.turnOutcomes.Skip(1).SequenceEqual(turns.turns.Select(t=>t.AcceptedTarget+":"+(t.AttackEntered?"attack":"move")+":refused"+string.Join(",",t.RefusedTargets))),"keyboard turns (accepted target, move/attack) equal the probe's ("+string.Join(" ",report.turnOutcomes)+")");
            Same(report.engageDone&&report.battlePass>0&&report.battleAt==turns.battleAt&&report.battleStop==turns.battleStop,"SELACT Engage enters BTL.BIN at the probe's first stop ("+report.battleAt.ToString("X")+" "+report.battleStop+")");
            Same(report.battleMovieSources==8&&report.movieRuns==report.movieEofs&&report.movieLoads>2,"BTL entry prepares the 8 current-unit movie sources; every battle movie run reaches EOF");
            Same(report.rewardDismissals>=1&&report.fieldReturnPass>report.battlePass&&report.routeIdleOther==0,"REWARD dismissed; FIELD selection wait 0xC8@0x5284 after the battle, held for 64 passes");}
        if(report.profile=="battlecancel"){ // 543: the probe 528 route to the first SELACT forecast, then the authored right-button cancel
            var text=File.ReadAllText(Path.Combine(Directory.GetParent(Application.dataPath)!.Parent!.FullName,"Tools/Artifacts/CombatC3Animated/NativeBattle537Acceptance/repeat-0/field-turns527.json"));
            var turns=JsonUtility.FromJson<ProbeTurns>(text);
            var rows=System.Text.RegularExpressions.Regex.Match(text,"\"bunkiRows\":\\s*\\[(.*?)\\]\\s*\\]",System.Text.RegularExpressions.RegexOptions.Singleline).Groups[1].Value;
            report.expectedBunkiRows=System.Text.RegularExpressions.Regex.Matches(rows,"\\[\\s*(-?\\d+)\\s*,\\s*(-?\\d+)\\s*,\\s*(-?\\d+)").Cast<System.Text.RegularExpressions.Match>().Select(m=>m.Groups[1].Value+":"+m.Groups[2].Value+":"+m.Groups[3].Value).ToList();
            Same(report.scenarioLoads.Select(l=>l.name).SequenceEqual(report.expectedLoads.Take(report.scenarioLoads.Count))&&report.scenarioLoads.Count>0,"scenario loads equal the probe route's prefix ("+string.Join(",",report.scenarioLoads.Select(l=>l.name))+")");
            // The cancel happens at the first forecast: BUNKI rounds and completed turns are the probe's prefix; the turn whose move opened SELACT is still in progress (-1).
            var bunkiDone=report.bunkiRows.Skip(1).ToList();Same(bunkiDone.SequenceEqual(report.expectedBunkiRows.Take(bunkiDone.Count)),"BUNKI rounds before the forecast are the probe's prefix ("+string.Join(" ",report.bunkiRows)+")");
            var expectedTurns=turns.turns.Select(t=>t.AcceptedTarget+":"+(t.AttackEntered?"attack":"move")+":refused"+string.Join(",",t.RefusedTargets)).ToList();var turnsDone=report.turnOutcomes.Skip(1).ToList();
            var inProgress=turnsDone.Count>0&&turnsDone[^1].StartsWith("-1:");if(inProgress)turnsDone.RemoveAt(turnsDone.Count-1);
            Same(turnsDone.Count>0&&turnsDone.SequenceEqual(expectedTurns.Take(turnsDone.Count))&&turnsDone.All(t=>!t.StartsWith("-1:")),"completed keyboard turns are the probe's prefix ("+string.Join(" ",report.turnOutcomes)+")");
            Same(!report.engageDone&&report.battlePass<0&&report.battleMovieSources==0,"forecast cancel never engages or enters BTL.BIN");
            Same(report.cancelReturnPass>0&&report.cancelSe,"SELACT right-button cancel plays its SE (0xB4) and returns to the FIELD selection wait 0xC8@0x5284 ("+report.cancelConditions+")");
            Same(report.routeIdleOther==0,"FIELD selection wait held for 64 passes after the cancel");}
        if(gameClient!=null){
            if(frontend557!=null)CanonicalFrontendUnity557Probe.VerifyViewport(output,frontend557,frontendExpected557!,Sys4CanonicalDeviceStack.Width,Sys4CanonicalDeviceStack.Height);
            report.gameSessionInputCount=gameClient.RecordedInputs.Count;report.gameSessionInputOrdinal=gameClient.NativeInputOrdinal;
            Same(report.gameSessionSameVm&&gameClient.HasCanonicalSession&&gameClient.Prologue==null,"GameSession owns same canonical VM without legacy prologue");
            Same(report.gameSessionInputCount==report.gameSessionInputOrdinal&&report.gameSessionInputCount+gameClient.CanonicalContinuationCount==session!.Core.Vm.FrameCount-report.gameSessionInitialVmFrames,"one input ordinal per host pass; budget continuations share it");
            Same(report.gameSessionFrameCalls>0,"native frame owner reached through GameSession");
        }
        Same(report.instructionBudgetChunks==0,"Timing fixture cannot accept unaggregated instruction-budget chunks; no per-chunk frame acceptance");
        // Frame budget (user decision 2026-10-14): every active frame, the TITLE entry pass included, must stay below the 33 ms hard gate. Frames over the 16.67 ms
        // target are listed in slowFrames; Tools/Automation/Frame-Budget-Ledger.py check maps each one to a Doc/FrameBudgetLedger.json entry (where/cause/solution).
        if(report.slowFrames.Count>0)report.openItems=report.slowFrames.Count+" frame(s) over the "+TargetMs+" ms target (ledger check required)";
        // A pass that ran a SYSTEM4 0x13E0 scenario-load preparation is a loading boundary (isolated loading cost, workspace policy): ledgered (FB-004), not hard-gated.
        Same(report.gatedFrameMaxMs<HardGateMs,"active frame max "+report.gatedFrameMaxMs.ToString("0.000")+" ms not below the "+HardGateMs+" ms hard gate");
        report.status=issues.Count==0?"PASS":"FAIL";report.failure=string.Join("; ",issues);
        Write();
        Exit(issues.Count==0?0:1);
    }

    [Serializable] private sealed class ProbeTurn{public int AcceptedTarget;public bool AttackEntered;public int[] RefusedTargets=Array.Empty<int>();}
    [Serializable] private sealed class ProbeTurns{public ProbeTurn[] turns=Array.Empty<ProbeTurn>();public int battleAt;public string battleStop="";}
    [Serializable] private sealed class ProbeLoad{public int id;public string name="";}
    [Serializable] private sealed class ProbeLoads{public ProbeLoad[] scenarioLoads=Array.Empty<ProbeLoad>();public ProbeWait[] msgWaits=Array.Empty<ProbeWait>();public ProbeAfterLoad afterLoad=new();}
    [Serializable] private sealed class ProbeWait{public int n,StopByteOffset;public string ActiveScriptName="";}
    [Serializable] private sealed class ProbeAfterLoad{public ProbeWait[] msgWaits=Array.Empty<ProbeWait>();}
    [Serializable] private sealed class ProbeField{public int n;}
    [Serializable] private sealed class ProbeRoute{public ProbeWait[] msgWaits=Array.Empty<ProbeWait>();public ProbeAfterLoad afterLoad=new();public ProbeField fieldControllable=new();}
    [Serializable] private sealed class BootstrapInput563{public string logicalId="",path="",kind="",sha256="";public long offset;public int length;}
    [Serializable] private sealed class BootstrapInputs563{public string status="RECORDED_INPUT_IDENTITIES_NOT_ACCEPTANCE";public BootstrapInput563[] inputs=Array.Empty<BootstrapInput563>();}
    [Serializable] private sealed class ExpectedOp{public int opScriptResource,opResource,entryOffset,resumeOffset,LoadCount,RunCount,EofCount,created;public string payloadSha256="";}
    [Serializable] private sealed class Expected{public int entryOffset,resumeOffset,LoadCount,RunCount,EofCount;public string payloadSha256="";}

    private static void Fail(Exception e)
    {
        tick=null;
        if(report==null)report=new Report();
        if(e is Sys4CanonicalBootstrapClient.IncompleteRetirement retained)bootstrapClient570=retained.Client;
        report.status="FAIL";report.failure=e.ToString();Debug.LogException(e);
        try{if(output.Length>0)Write();}catch(Exception w){Debug.LogException(w);}
        Exit(1);
    }

    private static void Write()
    {
        if(cpuStart>=0){report.mainCycles=(long)(ThreadCycles()-cycleStart);report.mainCpuMs=(ThreadCpu100ns()-cpuStart)/10000.0;
            report.cyclesPerMs=report.mainCpuMs>0?report.mainCycles/report.mainCpuMs:0;if(report.cyclesPerMs>0)foreach(var f in report.slowFrames)f.cpuMs=Math.Round(f.cycles/report.cyclesPerMs,3);}
        if(bootstrapClient570!=null){
            report.gameSessionInputCount=bootstrapClient570.Game.RecordedInputs.Count;
            report.gameSessionInputOrdinal=bootstrapClient570.Game.NativeInputOrdinal;
            report.clockObservations=bootstrapClient570.Journal.Count;
            using(var file=File.Create(Path.Combine(output,"live-clock-journal570.bin")))using(var writer=new BinaryWriter(file))bootstrapClient570.Journal.Write(writer,bootstrapClient570.Game.NativeInputOrdinal);
        }
        File.WriteAllText(Path.Combine(output,"canonical-session533.json"),JsonUtility.ToJson(report,true));
    }

    private static void RetireCanonicalOwners(){if(bootstrapClient570!=null){bootstrapClient570.Dispose();return;}session?.Movies?.Dispose();session?.Dispose();bootSound?.Dispose();}
    private static void Exit(int code)
    {
        try{
            if(bootstrapClient570!=null){bootstrapClient570.Dispose();File.WriteAllText(Path.Combine(output,"shared-bootstrap-retirement570.json"),"{\"status\":\"PASS\",\"scope\":\"Shared client joined movie/device/Sound/timing retirement.\"}");}
            else if(gameClient?.HasCanonicalSession==true){gameClient.EndCanonicalSession();File.WriteAllText(Path.Combine(output,"game-session-retirement555.json"),"{\"status\":\"PASS\",\"scope\":\"GameSession canonical lease retired movie/device owners through the explicit existing boundary.\"}");}
            else RetireCanonicalOwners();
            frontend557?.Dispose();
        }catch(Exception e){Debug.LogException(e);code=1;}
        AssetDatabase.DesiredWorkerCount=desiredWorkers;
        Debug.Log((code==0?"PASS":"FAIL")+": canonical session Unity driver 533");
        EditorApplication.Exit(code);
    }

    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Canonical session Unity driver: "+why);}
    private static string Hex(byte[] bytes)=>string.Concat(bytes.Select(b=>b.ToString("X2")));
    private static byte[] FromHex(string hex){var r=new byte[hex.Length/2];for(var n=0;n<r.Length;n++)r[n]=Convert.ToByte(hex.Substring(n*2,2),16);return r;}
}
}
