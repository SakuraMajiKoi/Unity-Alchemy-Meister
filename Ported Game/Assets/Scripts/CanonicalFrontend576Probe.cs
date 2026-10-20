#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
using Kamidori.Title;
using Kamidori.Vfs;
using UnityEngine;

namespace Kamidori.Runtime
{
// Explicit in-player development fixture. No provider is installed without its
// command-line opt-in; the fake owner never resolves assets or polls devices.
internal sealed class CanonicalFrontend576Probe:MonoBehaviour
{
    private sealed class Vfs:IReadOnlyVfs
    {
        public VfsEntry ResolveNumeric(int id)=>throw new Exception("No frontend fixture asset IO");
        public VfsEntry Resolve(string id)=>throw new Exception("No frontend fixture asset IO");
        public bool TryResolve(string id,out VfsEntry entry){entry=null!;return false;}
        public byte[] ReadAllBytes(string id)=>throw new Exception("No frontend fixture asset IO");
    }
    private sealed class Owner:ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs{get;}public Sys4Vm Vm{get;}
        internal Owner(IReadOnlyVfs vfs,Sys4Vm vm){Vfs=vfs;Vm=vm;}
        public void ApplyInput(Sys4InputSnapshot value){RequireSelected();if(result.mode=="update-failure")throw new InvalidOperationException("EXPECTED owned input failure581; no native work");Vm.InputState.ApplyHostSnapshot(value);}
        public Sys4VmTrace StepFrame(int budget)=>Vm.StepFrame(budget);
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame(){RequireSelected();publications++;presenter!.BeforePresent();presenter.Presented(0,0);return null;}
        public void Dispose(){retirements++;}
    }
    private sealed class Client:IDisposable
    {
        public void Dispose(){clients++;Check(retirements==1&&!game!.HasCanonicalSession&&presenter!.CurrentFrame==null,"client follows native and presenter retirement");}
    }
    [Serializable] private sealed class Result
    {
        public string status="PASS",failure="",mode="",scope="576actual isolated player TitleScreen Awake/Update frontend selection with numeric fake owner/real Unity textures; no original assets/native bootstrap/window/audio/physical input/OnGUI pixel/native timing/default legacy regression acceptance.";
        public int checks,factories,updates,inputs,publications,retirements,clients,borrowed;public bool selected,legacyOwners;public bool? activeGameAfterRetirement;
        public List<string> expectedFailures=new();
        public bool nativeFunctional,nativeRetired,interactive632,checkpoint633,savedStateValidated633;public int observations,gpuBytes;public double setupMilliseconds,rawMaxUpdateMilliseconds,savedStateRestoreMs633;
        public List<UpdateRow> overTarget=new();
        public int closureScripts,registeredIds,registeredAliases,loopMusicPrepared,startupMusicPrepared,startupSeRetained,streamTasks,streamComplete,streamFailed,poolUnclaimed,poolPending,poolFailed;
        public bool soundReady,soundRetired;
        public bool opSkipQueued,titleHover;public int idlePasses,hoverPasses,selectX,selectY;
        public bool stateObserved,countersObserved,failureRetirementAttempted,failureCleanupCompleted;
        public string cleanupFailure="",terminalStatus="unobserved",terminalLabel="";
        public int terminalScript=-1,terminalOffset=-1;public uint terminalOpcode;
        public int attempts,inputOrdinal;public bool? lastUpdateFailed;
        public bool gameStartMenu;public int gameStartIdlePasses,startupInputs;public string startupStage="unstarted";public List<string> startupEvents=new();
        public bool startupInputJournalVerified;public List<int> startupInputOrdinals=new();
        public bool firstBattleComplete,fieldReached;public string firstBattleStage="unstarted";
        public bool partyEntryComplete,partyFrameDrawn,partyPresentationComplete;public string partyStage="unstarted";public int partyX,partyY,partyExplicitFrames;public List<string> partyEvents=new();
        public bool? partyFramePrepared,partyFrameRequested,partyFrameDirty;
        public string lastImageScript="",lastImageOperands="";public int lastImageOffset=-1;public uint lastImageOpcode;
        public int battleStartPass=-1,fieldReturnPass=-1,fieldIdlePasses,battlePasses,movieRuns,movieEofs,onDemandAllocations,messageWaits,messageClicks,bunkiRounds,rewardDismissals,inputCaptures,canonicalContinuations;
        public List<string> battleEvents=new(),battlePlans=new();
        public int startCallbacks,startReleaseCallbackMark,startReleaseCallbackWaits,startReleaseTransitionWaits;
        public string routeFailure="",failureJournalFailure="";public bool failureJournalAttempted,failureJournalWritten;
        public int passiveNarrativePolls,hostPassLimit;
    }
    private sealed class UpdateRow{internal int attempt,script,offset;internal double ms,vm,frame;}
    private static Result result=null!;private static string output="";private static Stopwatch elapsed=null!;
    private static GameSession? game;private static Sys4CanonicalUnityPresenter? presenter;
    private static int factories,captures,publications,retirements,clients,borrowed,quiet;
    private static bool finished;
    // Optional bounded visual entry check only: View remains disabled after the
    // actual Party frame. No live input/menu action or save/load is admitted.
    private static int partyPreviewSeconds;
    private static bool partyPreviewCaptured;
    private static double partyPreviewUntil;
    private static int partyPreviewRepaints;
    private static int partyPreviewInputOrdinal,partyPreviewPublications;
    private static string workspace="";private static Sys4CanonicalBootstrapClient? nativeClient;
    private static Sys4CanonicalUnityActivation.Prepared? nativePrepared;
    private static bool NativeMode=>result.mode=="native-logo"||result.mode=="native-observer-failure"||FullProfile;
    private static bool BattleRoute=>result.mode=="native-firstbattle-route";
    private static bool PartyRoute=>result.mode=="native-party-entry623";
    private static bool FieldRoute=>BattleRoute||PartyRoute;
    private static bool GameStartRoute=>result.mode=="native-gamestart-menu"||FieldRoute;
    private static bool TitleRoute=>result.mode=="native-title-hover"||GameStartRoute;
    private static bool FullProfile=>result.mode=="native-firstbattle-bootstrap"||TitleRoute;
    private static Sys4NativeDeviceInput? nativeInput;
    private static Sys4InputSnapshot nativeSnapshot=Sys4InputSnapshot.AvailableIdle;
    private static bool opSeen,titlePostWait;
    private static int opPublishedBefore,hoverCallbacks;
    private static Sys4CanonicalUnityActivation? observedActivation;
    private static CanonicalStartupRoute583? startupRoute;
    private static CanonicalFirstBattleRoute587? firstBattleRoute;
    private static CanonicalPartyEntry623? partyRoute;
    private static CanonicalPartyPresentation628? partyPresentation;
    private static int hostInputSamples632;
    private static readonly List<(int Index,Sys4InputSnapshot Input)> startupInputJournal=new();
    //596numeric-only attribution. No asset/text/voice values or extra VM clock
    //observations; full-frame/observer overhead remains outside raw body proof.
    private static readonly List<string> scenarioRows596=new(),allocationRows596=new();
    private static readonly List<string> battlePreparationRows599=new();
    private static string coldMusic604="null";
    private static int lastAllocations596;

    // Existing shared FirstBattle controller administrative ceiling, not native
    // duration: CanonicalSessionUnityProbe bootstrap570 uses200000host passes.
    private const int TitleHostPassLimit=200000;
    // Explicit unpaced fullroute diagnostic budget, not native timing.590used
    // 156667host passes/574974clock observations before FIELD (ratio3.67).
    // One million is one quarter of the unchanged4million journal ceiling;
    // neither ratio nor completion is guaranteed. Journal/time/phase caps still
    // fail closed. Existing TITLE200k/old paced profiles remain unchanged.
    private const int FirstBattleDiagnosticHostPassLimit=1000000;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    private static void Register()
    {
        var args=Environment.GetCommandLineArgs();if(Array.IndexOf(args,"--canonical-frontend576-probe")<0)return;
        try
        {
            result=new Result();var at=Array.IndexOf(args,"--canonical-frontend576-artifacts");if(at<0||at+1>=args.Length)throw new InvalidOperationException("Owned frontend fixture output required");
            output=Path.GetFullPath(args[at+1]);var ancestor=new DirectoryInfo(Application.dataPath).Parent;
            while(ancestor!=null&&!File.Exists(Path.Combine(ancestor.FullName,".github/workspace.instructions.md")))ancestor=ancestor.Parent;
            if(ancestor==null||!output.StartsWith(Path.GetFullPath(Path.Combine(ancestor.FullName,"Tools/Artifacts/Frontend576"))+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||!Directory.Exists(output)||File.Exists(Path.Combine(output,"canonical-frontend576.json")))throw new InvalidOperationException("Frontend output must be a fresh dedicated test directory");
            workspace=ancestor.FullName;
            var mode=Array.IndexOf(args,"--canonical-frontend576-mode");result.mode=mode>=0&&mode+1<args.Length?args[mode+1]:"";
            if(result.mode!="normal"&&result.mode!="update-failure"&&result.mode!="factory-failure"&&result.mode!="missing-provider"&&!NativeMode)throw new InvalidOperationException("Explicit supported frontend fixture mode required");
            result.interactive632=Array.IndexOf(args,"--canonical-interactive632")>=0;
            if(result.interactive632&&result.mode!="normal")throw new InvalidOperationException("632 interactive lifetime fixture requires normal numeric owner mode");
            result.checkpoint633=Array.IndexOf(args,"--canonical-checkpoint633")>=0;
            if(result.checkpoint633&&result.mode!="normal")throw new InvalidOperationException("633 checkpoint fixture requires normal numeric owner mode");
            var preview=Array.IndexOf(args,"--canonical-party623-preview-seconds");
            if(preview>=0&&(!PartyRoute||preview+1>=args.Length||!int.TryParse(args[preview+1],out partyPreviewSeconds)||partyPreviewSeconds<1||partyPreviewSeconds>900))throw new InvalidOperationException("Party visual entry preview requires explicit Party mode and a bounded1..900seconds duration");
            Check(!Sys4CanonicalFrontendSelection.CanonicalSelected,"provider registers before frontend selection");
            if(result.mode!="missing-provider")
            {
                Sys4CanonicalFrontendSelection.Configure(Prepare);
                Expected(()=>Sys4CanonicalFrontendSelection.Configure(Prepare),"already configured or committed");
            }
            elapsed=Stopwatch.StartNew();var driver=new GameObject("Owned frontend576 driver");DontDestroyOnLoad(driver);driver.AddComponent<CanonicalFrontend576Probe>();
        }
        catch(Exception e)
        {
            // Even malformed explicit fixture startup cannot silently use legacy.
            try{Sys4CanonicalFrontendSelection.Configure(()=>throw new InvalidOperationException("Explicit frontend fixture registration failed.",e));}catch{}
            UnityEngine.Debug.LogException(e);if(result==null)result=new Result();result.status="FAIL";result.failure=e.ToString();Finish();
        }
    }
    private static void Check(bool yes,string name){result.checks++;if(!yes)throw new InvalidOperationException("Frontend576: "+name);}
    private static void RequireSelected(){Check(Sys4CanonicalFrontendSelection.CanonicalSelected,"canonical input/publication has authoritative selection");}
    private static void Expected(Action action,string text)
    {
        try{action();throw new Exception("Missing expected failure: "+text);}catch(InvalidOperationException e){Check(e.ToString().Contains(text),"expected refusal: "+text);result.expectedFailures.Add(e.ToString());}
    }
    private static Sys4CanonicalUnityActivation.Prepared Prepare()
    {
        factories++;RequireSelected();if(result.mode=="factory-failure")throw new InvalidOperationException("EXPECTED owned frontend preparation failure576");
        if(NativeMode)return PrepareNativeLogo();
        if(result.checkpoint633)
        {
            result.scope="633 actual Unity read-only selected workspace checkpoint decoding and supported compatibility restoration, then isolated numeric canonical owner; no original images/movie/audio decode or canonical checkpoint adoption/gameplay/user/native-timing acceptance.";
            var root=Kamidori.Legacy.TitleAssetResolver.ResolveContentRoot();
            var selectedVfs=new LegacyGameVfs(Path.Combine(root,"Original Game"),Path.Combine(root,"Mods"),Path.Combine(root,"Remaster"));
            var path=Path.Combine(root,"Saves",WorkspaceSaveService.QuickSaveFileName);
            var state=WorkspaceSaveService.ReadCheckpoint(selectedVfs,path);
            Check(state.Version==1&&state.Clock==null&&state.ActiveScript=="FIELD.BIN"&&state.StopOpcode==0xC8&&state.StopOffset==0x5284,"selected legacy state validated before creating a session; no invented native timing");
            var restored=new GameSession(selectedVfs){InstructionLimitPerFrame=500,InteractiveMessageWaits=true};var clock=Stopwatch.StartNew();
            try
            {
                WorkspaceSaveService.Load(restored,selectedVfs,path);
                result.savedStateRestoreMs633=clock.Elapsed.TotalMilliseconds;
                Check(restored.ActiveVm!=null&&!restored.HasCanonicalSession&&restored.Prologue!.VmTrace.ActiveScriptName=="FIELD.BIN","same saved gameplay state restores under its supported profile");
                result.savedStateValidated633=true;
            }
            finally{restored.ReturnToTitle();}
            Check(restored.ActiveVm==null,"compatibility restore retired before isolated canonical numeric fixture");
        }
        var bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);bytes[0x20]=0x1c;
        var script=new Sys4Script(Sys4Header.Parse(bytes),new[]{new Sys4Instruction(60,0x55,"first",new[]{new Sys4Argument(3,77),new Sys4Argument(0,10)}),new Sys4Instruction(80,0x50,"second",new[]{new Sys4Argument(3,77),new Sys4Argument(3,77),new Sys4Argument(0,32)}),new Sys4Instruction(108,2,"return",Array.Empty<Sys4Argument>())},112);
        var vm=new Sys4Vm();vm.StartRootScript(script,"OWNED_FRONTEND576.BIN");var vfs=new Vfs();game=new GameSession(vfs,1){InstructionLimitPerFrame=1,FrameLimit=10};game.AttachCanonicalOwner(new Owner(vfs,vm));
        if(result.interactive632){game.FrameLimit=1;game.UseInteractiveCanonicalLifetime();}
        presenter=new Sys4CanonicalUnityPresenter(2,3,raw=>{for(var i=0;i<raw.Length;i++)raw[i]=42;});
        return new Sys4CanonicalUnityActivation.Prepared(game,presenter,new Client(),()=>{captures++;RequireSelected();return Sys4InputSnapshot.AvailableIdle;},()=>{borrowed++;Check(clients==1&&retirements==1,"borrowed dependencies outlive canonical graph/client");},_=>RequireSelected(),sampleInput:result.interactive632?()=>{RequireSelected();hostInputSamples632++;}:null);
    }
    private void Update()
    {
        if(finished)return;
        try
        {
            // Existing CanonicalSessionUnityProbe battle profile administrative
            // deadline2700000ms; outer owned-player20min bound is shorter.
            if(elapsed.Elapsed.TotalSeconds>(FieldRoute?2700:TitleRoute?90:45))throw new TimeoutException("Owned frontend player active fixture deadline");
            var title=FindFirstObjectByType<TitleScreen>();if(title==null)return;
            Check(Sys4CanonicalFrontendSelection.CanonicalSelected&&factories==(result.mode=="missing-provider"?0:1),"actual TitleScreen selected provider once or refused required missing provider");
            Check(!title.HasLegacyFrontendOwners&&!title.AssetsLoaded&&title.GetComponents<Sys4AudioPresenter>().Length==0,"actual Awake did not construct legacy VFS/session/gamepad/audio/assets/pretitle");
            Check(title.CurrentScreen==GameScreen.Canonical,"selected canonical frontend never reports legacy title");
            var activation=title.CanonicalActivation??throw new Exception("Actual frontend did not create activation owner");
            observedActivation=activation;
            if(result.mode=="update-failure")
            {
                if(!activation.View!.LastUpdateFailed)return;
                throw new InvalidOperationException("EXPECTED owned in-player update failure581; original input error retained in Player.log");
            }
            if(NativeMode)
            {
                if(presenter!.Publication.PublishedFrames==0)return;
                if(TitleRoute&&!(PartyRoute?result.partyPresentationComplete:BattleRoute?result.firstBattleComplete:GameStartRoute?result.gameStartMenu:result.titleHover))
                {
                    Check(!activation.View!.LastUpdateFailed&&activation.View.IsRunning,"actual TITLE route view remains healthy");return;
                }
                var view=activation.View!;view.enabled=false;
                Check(!view.LastUpdateFailed&&title.HasActiveCanonicalGame&&ReferenceEquals(game!.ActiveVm,nativeClient!.Prepared.Core.Vm),"actual frontend owns same native bootstrap VM");
                if(FullProfile&&!TitleRoute)Check(view.LastTick?.Trace.ActiveScriptId==Sys4CanonicalColdResources.LogoResource,"full-profile stops at first safe LOGO publication");
                if(TitleRoute)
                {
                    var vm=nativeClient!.Prepared.Core.Vm;var movies=nativeClient.Prepared.Movies.Runtime;
                    Check(result.opSkipQueued&&result.titleHover&&view.LastTick?.Trace.ActiveScriptName==(PartyRoute?"FELLOW.BIN":BattleRoute?"FIELD.BIN":GameStartRoute?"GAMESTART.BIN":"TITLE.BIN"),"safe actual frontend authored target reached");
                    if(GameStartRoute)
                    {
                        Check(startupRoute!.Completed&&result.gameStartIdlePasses==64&&(FieldRoute||result.startupInputs==2)&&vm.NativeHostFlagsA5198==0,"shared583 controller reached GAMESTART idle64 and target host flags clear");
                        foreach(var staged in startupInputJournal)Check(staged.Index<game!.RecordedInputs.Count&&game.RecordedInputs[staged.Index].Equals(staged.Input),"staged pointer snapshot is exactly the next recorded GameSession input");
                        result.startupInputJournalVerified=true;
                    }
                    Check(movies.RunCount==(BattleRoute?11:2)&&movies.EofCount==(BattleRoute?11:2),"all expected modal movie owners completed");
                    if(BattleRoute)Check(firstBattleRoute!.Completed&&result.fieldReached&&result.battleStartPass>=0&&result.fieldReturnPass>result.battleStartPass&&result.fieldIdlePasses==64&&firstBattleRoute.Battle!.Engage?.Complete==true&&result.rewardDismissals>0&&!firstBattleRoute.HasSubscription,"sameVM completed firstbattle/Engage/reward/FIELD64 and detached route observers");
                    if(PartyRoute)Check(partyRoute!.Completed&&!partyRoute.HasSubscription&&firstBattleRoute!.Arrival!.Completed&&firstBattleRoute.Battle==null&&view.LastTick?.Trace.StopByteOffset==0xEC0,"sameVM actual FIELD Party branch reaches FELLOW first complete input loop without battle/state shortcut");
                    Check(nativeInput!.EdgePollCount>0&&nativeInput.QueuedMouseEdges==0&&!vm.InputState.PhysicalLeftButtonDown&&!vm.InputState.PhysicalRightButtonDown&&vm.InputState.HeldActionMask==0,"owned OP edge consumed; TITLE hover has no selected entry or held action");
                }
                Check(result.observations==view.UpdateAttempts&&view.UpdateAttempts==view.HostUpdates&&game.RecordedInputs.Count==game.NativeInputOrdinal&&(FieldRoute?game.NativeInputOrdinal<=view.HostUpdates&&captures==game.NativeInputOrdinal:game.NativeInputOrdinal==view.HostUpdates),"all actual native player Updates and eligible input ordinals observed");
                Check(!game.CanonicalWorkPending&&(FieldRoute||game.CanonicalContinuationCount==0),"native target publication complete; fullroute retains defined GameSession budget continuation policy");
                result.inputCaptures=captures;result.canonicalContinuations=game.CanonicalContinuationCount;
                result.updates=view.HostUpdates;result.inputs=game.RecordedInputs.Count;result.publications=presenter.Publication.PublishedFrames;result.rawMaxUpdateMilliseconds=view.MaximumUpdateMilliseconds;
                if(!partyPreviewCaptured)
                {
                    VerifyNativeTexture();
                    using(var file=new FileStream(Path.Combine(output,"native-clock577.bin"),FileMode.CreateNew))using(var writer=new BinaryWriter(file))nativeClient.Journal.Write(writer,game.NativeInputOrdinal);
                    Check(nativeClient.Journal.Count>0,"actual player native clock observations retained");result.nativeFunctional=true;
                    if(partyPreviewSeconds>0)
                    {
                        partyPreviewCaptured=true;partyPreviewUntil=elapsed.Elapsed.TotalSeconds+partyPreviewSeconds;
                        partyPreviewInputOrdinal=game.NativeInputOrdinal;partyPreviewPublications=presenter.Publication.PublishedFrames;
                        using(var ready=new FileStream(Path.Combine(output,"party-preview623-ready.json"),FileMode.CreateNew))
                        using(var writer=new StreamWriter(ready,new System.Text.UTF8Encoding(false)))writer.Write("{\"scope\":\"Initial Party visual entry confirmation only; frozen actual game-owned frame, no input or save/load. Party completeness and timing acceptance remain open.\",\"inputOrdinal\":"+game.NativeInputOrdinal+",\"publications\":"+presenter.Publication.PublishedFrames+",\"seconds\":"+partyPreviewSeconds+"}");
                        return;
                    }
                }
                if(partyPreviewCaptured&&elapsed.Elapsed.TotalSeconds<partyPreviewUntil)return;
                if(partyPreviewCaptured)
                {
                    Check(!view.enabled&&partyPreviewRepaints>0&&game.NativeInputOrdinal==partyPreviewInputOrdinal&&presenter.Publication.PublishedFrames==partyPreviewPublications,"frozen Party has an enabled fixture renderer and no further VM input/tick");
                    using var draw=new StreamWriter(new FileStream(Path.Combine(output,"party-preview623-draw.json"),FileMode.CreateNew),new System.Text.UTF8Encoding(false));
                    draw.Write("{\"repaints\":"+partyPreviewRepaints+",\"inputOrdinal\":"+game.NativeInputOrdinal+",\"publications\":"+presenter.Publication.PublishedFrames+",\"scope\":\"Enabled fixture OnGUI drew the verified same presenter frame while VM View remained disabled; physical readability/user confirmation open\"}");
                }
                partyRoute?.Dispose();DetachPartyImageObserver();firstBattleRoute?.Dispose();activation.Dispose();activation.Dispose();Check(!game.HasCanonicalSession&&presenter.CurrentFrame==null&&borrowed==1,"native graph/presenter/client retirement precedes borrowed dependency release");result.nativeRetired=true;
                if(FullProfile)
                {
                    var sound=nativeClient.Sound!;
                    Check(sound.Streams.RetirementCompleted&&sound.Workers.RetirementCompleted&&!sound.Bank.WorkerAlive&&sound.Bank.Device408==IntPtr.Zero,"actual full-profile streams/pool/bank joined retirement");result.soundRetired=true;
                }
            }
            else if(result.mode=="normal")
            {
                var view=activation.View??throw new Exception("Canonical view missing");if(view.IsRunning)return;
                if(++quiet<3)return; // exercise selected/inert TitleScreen Updates too
                Check(title.HasActiveCanonicalGame&&view.HostUpdates==3&&captures==1&&game!.RecordedInputs.Count==1&&publications==1,"one active actual player input/publication owner across budget chunks");
                Check(title.GetComponents<Sys4CanonicalUnityView>().Length==1&&game!.ActiveVm!.TryGetGlobalInteger(77,out var n)&&n==42,"same numeric VM reached complete result");result.updates=view.HostUpdates;result.inputs=game!.RecordedInputs.Count;
                if(result.interactive632)Check(game!.CanonicalInteractiveLifetime&&game.FrameLimit==1&&hostInputSamples632==3,"interactive lifetime passes diagnostic cap; input sampled each Update across both budget continuations");
                activation.Dispose();activation.Dispose();Check(retirements==1&&clients==1&&borrowed==1&&!activation.HoldsFrontendAuthority,"successful activation retirement idempotent");
            }
            else
            {
                Check(activation.Failure!=null&&activation.HoldsFrontendAuthority&&activation.View==null,"failed factory retained without view or legacy fallback");
                Check(activation.Failure!.ToString().Contains(result.mode=="missing-provider"?"Required canonical frontend provider is unavailable":"EXPECTED owned frontend preparation failure576"),"expected setup failure boundary preserved");
                result.expectedFailures.Add(activation.Failure!.ToString());Expected(()=>activation.Dispose(),"previously failed");
            }
            Expected(()=>Sys4CanonicalFrontendSelection.Configure(Prepare),"already configured or committed");
            Expected(()=>Sys4CanonicalFrontendSelection.TrySelect(out _),"already has an authority owner");
            Check(Sys4CanonicalFrontendSelection.CanonicalSelected&&!title.HasLegacyFrontendOwners&&title.CurrentScreen==GameScreen.Canonical,"selection survives retirement/failure without legacy startup");
            result.activeGameAfterRetirement=title.HasActiveCanonicalGame;Check(result.activeGameAfterRetirement==false,"selected failed/retired screen sentinel does not claim an active canonical game");
            result.selected=true;result.legacyOwners=title.HasLegacyFrontendOwners;result.factories=factories;if(!NativeMode)result.publications=publications;result.retirements=retirements;result.clients=clients;result.borrowed=borrowed;
            result.stateObserved=result.countersObserved=true;
            if(NativeMode&&result.rawMaxUpdateMilliseconds>=33){result.status="FAIL";result.failure="Raw native player Update exceeded unchanged33ms hard gate: "+Number(result.rawMaxUpdateMilliseconds);}
            Finish();
        }
        catch(Exception e)
        {
            result.status="FAIL";result.failure=e.ToString();UnityEngine.Debug.LogException(e);
            partyRoute?.Dispose();ObserveParty();DetachPartyImageObserver();firstBattleRoute?.Dispose();
            try{SnapshotFailure();RetireFailureOnce();}catch(Exception cleanup){result.cleanupFailure+=cleanup.ToString();UnityEngine.Debug.LogException(cleanup);}
            Finish();
        }
    }
    // The disabled View cannot render OnGUI. This opt-in fixture renderer
    // borrows its exact immutable presenter frame; it never captures/ticks input.
    private void OnGUI()
    {
        if(!partyPreviewCaptured||finished||presenter?.CurrentFrame==null)return;
        var prior=GUI.color;
        try
        {
            GUI.color=Color.white;
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.blackTexture,ScaleMode.StretchToFill,false);
            var frame=presenter.CurrentFrame;var scale=Mathf.Min((float)Screen.width/frame.width,(float)Screen.height/frame.height);
            var width=frame.width*scale;var height=frame.height*scale;
            GUI.DrawTexture(new Rect((Screen.width-width)*0.5f,(Screen.height-height)*0.5f,width,height),frame,ScaleMode.StretchToFill,false);
            if(Event.current.type==EventType.Repaint)partyPreviewRepaints++;
        }
        finally{GUI.color=prior;}
    }
    private static void ObserveTick(Sys4CanonicalUnityView view)
    {
        result.attempts=view.UpdateAttempts;result.lastUpdateFailed=view.LastUpdateFailed;result.inputOrdinal=game?.NativeInputOrdinal??0;
        result.inputCaptures=captures;result.canonicalContinuations=game?.CanonicalContinuationCount??0;
        result.updates=view.HostUpdates;result.inputs=game?.RecordedInputs.Count??0;result.publications=presenter?.Publication.PublishedFrames??0;
        result.rawMaxUpdateMilliseconds=view.MaximumUpdateMilliseconds;result.countersObserved=game!=null;
        if(view.LastTick.HasValue)
        {
            var tick=view.LastTick.Value;result.terminalStatus=tick.Status.ToString();result.terminalLabel=tick.Trace.StopLabel;
            result.terminalScript=tick.Trace.ActiveScriptId??-1;
            result.terminalOffset=tick.Trace.StopByteOffset;
            result.terminalOpcode=tick.Trace.StopOpcode;
        }
        else result.terminalStatus="failed-before-tick";
    }
    private static void SnapshotFailure()
    {
        var title=FindFirstObjectByType<TitleScreen>();result.selected=Sys4CanonicalFrontendSelection.CanonicalSelected;
        result.stateObserved=title!=null;if(title!=null){result.legacyOwners=title.HasLegacyFrontendOwners;observedActivation=title.CanonicalActivation;}
        result.factories=factories;result.retirements=retirements;result.clients=clients;result.borrowed=borrowed;
        if(observedActivation?.View!=null)ObserveTick(observedActivation.View);
        if(observedActivation?.Failure!=null)result.failure+=Environment.NewLine+observedActivation.Failure;
    }
    private static void RetireFailureOnce()
    {
        if(observedActivation==null||result.failureRetirementAttempted)return;
        if(NativeMode&&nativeClient!=null&&game!=null&&!result.failureJournalAttempted)
        {
            result.failureJournalAttempted=true;
            try
            {
                var path=Path.Combine(output,"native-clock-failure589.bin");
                using(var file=new FileStream(path,FileMode.CreateNew))using(var writer=new BinaryWriter(file))nativeClient.Journal.Write(writer,game.NativeInputOrdinal);
                using(var file=File.OpenRead(path))using(var reader=new BinaryReader(file))
                {
                    var copy=WorkspaceHostClockJournal.Read(reader,game.NativeInputOrdinal);
                    if(copy.Count!=nativeClient.Journal.Count||file.Position!=file.Length)throw new InvalidDataException("Failure journal readback count/extent mismatch.");
                }
                result.failureJournalWritten=true;
            }
            catch(Exception failure){result.failureJournalFailure=failure.ToString();UnityEngine.Debug.LogException(failure);}
        }
        if(observedActivation.Failure!=null){result.cleanupFailure="Retirement not attempted: activation already retains a prior failure.";return;}
        result.failureRetirementAttempted=true;
        try
        {
            observedActivation.Dispose();result.failureCleanupCompleted=true;
            if(NativeMode)
            {
                result.nativeRetired=game!=null&&!game.HasCanonicalSession&&presenter!.CurrentFrame==null;
                var sound=nativeClient?.Sound;if(sound!=null)result.soundRetired=sound.Streams.RetirementCompleted&&sound.Workers.RetirementCompleted&&!sound.Bank.WorkerAlive&&sound.Bank.Device408==IntPtr.Zero;
            }
        }
        catch(Exception failure){result.cleanupFailure=failure.ToString();UnityEngine.Debug.LogException(failure);}
        finally
        {
            var title=FindFirstObjectByType<TitleScreen>();if(title!=null)result.activeGameAfterRetirement=title.HasActiveCanonicalGame;
            result.retirements=retirements;result.clients=clients;result.borrowed=borrowed;
        }
    }
    private static void Finish()
    {
        if(finished)return;finished=true;
        var exit=result.status=="PASS"?0:1;
        try
        {
            if(output.Length>0)
            {
                if(NativeMode)WriteNumericDiagnostics596();
                using var file=new FileStream(Path.Combine(output,"canonical-frontend576.json"),FileMode.CreateNew,FileAccess.Write,FileShare.None);
                using var writer=new StreamWriter(file,new System.Text.UTF8Encoding(false));writer.Write(SerializeResult());
            }
        }
        catch(Exception failure){exit=1;UnityEngine.Debug.LogException(failure);}
        finally{Application.Quit(exit);}
    }
    private static string InputJson596(Sys4InputSnapshot value)=>"{\"available\":"+(value.IsAvailable?"true":"false")+",\"x\":"+value.CursorX+",\"y\":"+value.CursorY+",\"left\":"+(value.PhysicalLeftButtonDown?"true":"false")+",\"right\":"+(value.PhysicalRightButtonDown?"true":"false")+",\"swap\":"+(value.SwapMouseButtons?"true":"false")+",\"held\":"+value.HeldActionMask+",\"triggered\":"+value.TriggeredActionMask+",\"wheel\":"+value.WheelDelta+"}";
    private static void WriteNumericDiagnostics596()
    {
        void Write(string name,string json){using var file=new FileStream(Path.Combine(output,name),FileMode.CreateNew);using var writer=new StreamWriter(file,new System.Text.UTF8Encoding(false));writer.Write(json);}
        Write("native-scenarios596.json","["+string.Join(",",scenarioRows596)+"]");
        Write("native-allocation-deltas596.json","["+string.Join(",",allocationRows596)+"]");
        var inputs=new List<string>();
        foreach(var staged in startupInputJournal)
        {
            bool observed=game!=null&&staged.Index<game.RecordedInputs.Count;
            inputs.Add("{\"index\":"+staged.Index+",\"intended\":"+InputJson596(staged.Input)+",\"observed\":"+(observed?"true":"false")+",\"actual\":"+(observed?InputJson596(game!.RecordedInputs[staged.Index]):"null")+",\"equal\":"+(observed?(game!.RecordedInputs[staged.Index].Equals(staged.Input)?"true":"false"):"null")+"}");
        }
        Write("native-staged-inputs596.json","["+string.Join(",",inputs)+"]");
        var movies=nativeClient?.Prepared.Movies;
        Write("native-battle-preparation599.json","{\"entries\":["+string.Join(",",battlePreparationRows599)+"],\"speculativeSets\":"+(movies?.SpeculativeSets??0)+",\"speculativeQueued\":"+(movies?.SpeculativeQueued??0)+",\"exactPoolRetirementCount\":null}");
        Write("native-cold-music604.json",coldMusic604);
    }
    private static void ObserveBattlePreparation599(Sys4CanonicalMovieStack.BattlePreparation preparation,bool complete)
    {
        var movies=nativeClient?.Prepared.Movies;
        var sources=new List<string>();
        foreach(var source in preparation.Sources)
        {
            var pooled=movies?.Runtime.HasPool(source)==true;
            var ready=pooled?movies!.Runtime.SourceReady(source):null;
            sources.Add("{\"id\":"+source.ResourceId+",\"width\":"+source.Width+",\"height\":"+source.Height+",\"pooled\":"+(pooled?"true":"false")+",\"ready\":"+(ready!=null&&ready.IsCompleted&&!ready.IsFaulted&&!ready.IsCanceled?"true":"false")+"}");
        }
        var waits=new List<string>();
        foreach(var row in preparation.PerSource)waits.Add("{\"id\":"+row.Source.ResourceId+",\"elapsedSinceEntryMs\":"+Number(row.Milliseconds)+",\"failed\":"+(row.Error!=null?"true":"false")+"}");
        battlePreparationRows599.Add("{\"stage\":\""+(complete?"finished":"starting-after-music")+"\",\"inputOrdinal\":"+(game?.NativeInputOrdinal??-1)+",\"attempt\":"+(observedActivation?.View?.UpdateAttempts??-1)+",\"entryOffset\":"+preparation.EntryOffset+
            ",\"totalMs\":"+(complete?Number(preparation.Milliseconds):"null")+",\"preparedAhead\":"+(complete?preparation.PreparedAhead.ToString():"null")+",\"speculativeSets\":"+(movies?.SpeculativeSets??0)+",\"speculativeQueued\":"+(movies?.SpeculativeQueued??0)+",\"sources\":["+string.Join(",",sources)+"],\"waits\":["+string.Join(",",waits)+"]}");
    }
    private sealed class LogoBgm:ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>0;public bool IsPlaying()=>false;
        public void SetBaseAndPhysicalVolume(int x)=>throw new Exception("LOGO has no BGM");public void StoreBaseVolume(int x)=>throw new Exception("LOGO has no BGM");
        public void ApplyPhysicalVolume(int x)=>throw new Exception("LOGO has no BGM");public void Start(int id,int mode)=>throw new Exception("LOGO has no BGM");public void Stop()=>throw new Exception("LOGO has no BGM");
    }
    private static Sys4CanonicalUnityActivation.Prepared PrepareNativeLogo()
    {
        result.scope="577actual player TitleScreen canonical selection/shared native LOGO bootstrap, same VM/live clock/native raster/complete Unity publication and retirement. Explicit pure input/LOGO BGM/development origin0; no default legacy/window/physical input/audible Sound/firstbattle/native/save/manual acceptance. Raw active frame33ms gate unchanged.";
        if(result.mode=="native-observer-failure")result.scope="589focused explicit native LOGO observer failure after first actual Update; capture nativeclock prefix before once-only graph retirement. Expected rawFAIL retained, no fullprofile Sound/GPU/user/native/performance acceptance.";
        var host=new Sys4CanonicalBootstrapClient.Host {
            DeviceInput=nativeInput=new Sys4NativeDeviceInput(false,false),FallbackBgm=new LogoBgm(),RangeHost=Sys4CanonicalSetupRange.Create,
            InitialHostTimeAdvance=0,OriginProvenance="Explicit development projection0; actual constructor/native journal; native absolute epoch unproved",
            InputProvenance="Pure native device fixture/available idle snapshot; no physical input",RangeProvenance="Shared setup-only fail-on-draw capability, replaced by canonical device range"
        };
        var parsed=new List<string>();
        if(FullProfile)
        {
            result.scope="579actual player shared FirstBattle-profile preparation through first complete LOGO publication only: guarded source/closure metadata, real diagnostic-muted Sound/owned hidden fixture window, pure idle input, same VM/live clock/native raster and joined retirement. Not a first-battle route/default frontend/native window/physical input/audible Sound/save/native timing/manual acceptance. Raw33ms gate unchanged; setup/admin deadline separate.";
            if(TitleRoute)result.scope="581actual selected frontend FirstBattle-profile startup through safe TITLE idle/item0 hover with buttonsUP and owned OP edge only; synchronous per-Update controller/coverage, game-owned GPU/native clock, real diagnostic-muted Sound/owned hidden fixture window and joined retirement. No entry selection/battle/default/native window/physical input/audible Sound/save/native/manual acceptance. Raw33ms gate unchanged; cold setup separate.";
            if(GameStartRoute)result.scope="584actual selected frontend FirstBattle-profile startup through verified TITLEitem0 hover/press/release and GAMESTARTtransition to64authored idle boundaries using shared583controller. Staged pointer input passes through next GameSession update; perUpdate complete observation, GPU/nativeclock and joined retirement. Stops before GAMESTARTStart selection. No battle/default/native window/physical input/audible Sound/save/native/manual acceptance; raw33ms unchanged, coldsetup separate.";
            if(BattleRoute)result.scope="596explicit actual selected frontend retained firstBUNKI readiness and unique staged-input profile with composed587controller and passive route accounting through startup/Start/messages/AIM/FIELD/battle/reward/FIELD64. Engine ticking/presentation/input decisions/journal remain unchanged; only fixture wait counters omit proven zero-instruction passive polls. Explicit1mhost diagnostic cap, unchanged4mjournal/250kinstruction/phase limits and outer20min owned player cap; old200k/paced profiles separate. Exact next-eligible input entries, complete Update observations, nativeclock/GPU and joined retirement. No default/native physical/audio/producer save/native/manual acceptance; raw33ms unchanged, coldsetup separate.";
            if(PartyRoute)result.scope="623explicit authored startup/Start/AIM/firstFIELD→live rectangle Party10→FELLOW first input loop on the same canonical VM/Unity owner. No battle, direct script launch, transplanted state, save or load. Initial entry frontier only; physical input/return/character/item interactions/native/Unity menu acceptance remain open. Full raw33ms gate unchanged; loading/setup separate.";
            host.AllowHiddenSoundFixtureWindow=true;host.DiagnosticMute=true;host.MainThreadPrecision=Sys4NativePcmPrecision.Single24;
            host.ScriptParsed=(id,entry,bytes,_)=>parsed.Add("{\"id\":"+id+",\"source\":"+IdentityJson(new Sys4CanonicalBootstrapInputs.Identity(entry,bytes))+"}");
            host.ScenarioLoaded=load=>{
                var activeView=observedActivation?.View;
                scenarioRows596.Add("{\"id\":"+load.Id+",\"inputOrdinal\":"+(game?.NativeInputOrdinal??-1)+",\"attemptObserved\":"+(activeView!=null?"true":"false")+",\"attempt\":"+(activeView?.UpdateAttempts??-1)+
                    ",\"preparedMs\":"+Number(load.Milliseconds)+",\"outerMs\":null"+
                    ",\"admissionMs\":"+Number(load.AdmissionMilliseconds)+",\"closureMs\":"+Number(load.ClosureMilliseconds)+",\"fontNodeMs\":"+Number(load.FontNodeMilliseconds)+
                    ",\"textMs\":"+Number(load.TextMilliseconds)+",\"directMs\":"+Number(load.DirectMilliseconds)+",\"imageMs\":"+Number(load.ImageMilliseconds)+
                    ",\"beforeCallbackMs\":"+Number(load.BeforeCallbackMilliseconds)+",\"preloadMs\":"+Number(load.PreloadMilliseconds)+",\"musicMs\":"+Number(load.MusicMilliseconds)+
                    ",\"callTableQueries\":"+load.CallTableQueries+",\"literalWriteScriptsIndexed\":"+load.LiteralWriteScriptsIndexed+",\"literalWriteInstructionsIndexed\":"+load.LiteralWriteInstructionsIndexed+",\"literalWritesIndexed\":"+load.LiteralWritesIndexed+
                    ",\"addedScripts\":"+load.Added.Count+",\"textNodes\":"+load.TextNodes.Length+
                    ",\"packets\":"+load.Packets+",\"directAdded\":"+load.DirectAdded.Length+",\"images\":"+load.Images.Count+",\"reusedImages\":"+load.Reused+",\"pixels\":"+load.Pixels+"}");
            };
            host.BattleMoviesStarting=preparation=>ObserveBattlePreparation599(preparation,false);
            host.BattleMoviesFinished=preparation=>ObserveBattlePreparation599(preparation,true);

        }
        Sys4CanonicalRuntimeFiles.Load(Path.Combine(Application.streamingAssetsPath,"CanonicalRuntime/Win32")).Configure(host);
        var vfs=new LegacyGameVfs(Path.Combine(workspace,"Ported Game/Original Game"),Path.Combine(workspace,"Ported Game/Mods"),Path.Combine(workspace,"Ported Game/Remaster"));
        result.hostPassLimit=FieldRoute?FirstBattleDiagnosticHostPassLimit:TitleRoute?TitleHostPassLimit:10000;
        var setup=Stopwatch.StartNew();nativePrepared=Sys4CanonicalUnityBootstrap.Prepare(vfs,host,FullProfile?Sys4CanonicalBootstrapClient.Profile.FirstBattle:Sys4CanonicalBootstrapClient.Profile.Logo,250000,result.hostPassLimit,()=>{captures++;RequireSelected();return nativeSnapshot;},()=>{
            Check(!game!.HasCanonicalSession&&presenter!.CurrentFrame==null,"borrowed dependencies follow actual native/player presentation retirement");borrowed++;
        },_=>RequireSelected(),view=>{
            result.observations++;Check(result.observations==view.UpdateAttempts,"native player Update observation is complete and ordered");
            ObserveTick(view); // Preserve refusal/fault status before controller classification.
            var allocations=nativeClient!.Prepared.Creator.OnDemandAllocationCount;
            if(allocations!=lastAllocations596){var t=view.LastTick?.Trace;allocationRows596.Add("{\"baseline\":false,\"attempt\":"+view.UpdateAttempts+",\"inputOrdinal\":"+game!.NativeInputOrdinal+",\"count\":"+allocations+",\"delta\":"+(allocations-lastAllocations596)+",\"script\":"+(t?.ActiveScriptId??-1)+",\"offset\":"+(t?.StopByteOffset??-1)+",\"vmMs\":"+Number(view.LastVmMilliseconds)+",\"frameMs\":"+Number(view.LastFrameMilliseconds)+"}");lastAllocations596=allocations;}

            if(view.LastUpdateMilliseconds>16.67){var trace=view.LastTick?.Trace;result.overTarget.Add(new UpdateRow{attempt=view.UpdateAttempts,script=trace?.ActiveScriptId??-1,offset=trace?.StopByteOffset??-1,ms=view.LastUpdateMilliseconds,vm=view.LastVmMilliseconds,frame=view.LastFrameMilliseconds});}
            if(result.mode=="native-observer-failure")
            {result.routeFailure="EXPECTED native observer failure589 after completed native Update";throw new InvalidOperationException(result.routeFailure);}
            if(TitleRoute)AdvanceTitle(view);
            else if(nativePrepared!.Presenter.Publication.PublishedFrames>0)view.enabled=false;
        });result.setupMilliseconds=setup.Elapsed.TotalMilliseconds;
        nativeClient=(Sys4CanonicalBootstrapClient)nativePrepared.Client;game=nativePrepared.Game;presenter=nativePrepared.Presenter;
        lastAllocations596=nativeClient.Prepared.Creator.OnDemandAllocationCount;
        allocationRows596.Add("{\"baseline\":true,\"inputOrdinal\":"+game.NativeInputOrdinal+",\"count\":"+lastAllocations596+"}");

        if(FullProfile)
        {
            Check(nativeClient.RegisteredSources!=null&&!ReferenceEquals(vfs,nativeClient.Prepared.Vfs),"full-profile guarded VFS retained");
            Check(game.NativeInputOrdinal==0&&game.Prologue==null,"full-profile starts fresh canonical epoch without legacy bootstrap");
            var sound=nativeClient.Sound??throw new InvalidOperationException("Full-profile Sound missing");var readiness=sound.Streams.Readiness();var pool=sound.Workers.Readiness();
            result.closureScripts=nativeClient.Prepared.Closure.Count;result.registeredIds=nativeClient.RegisteredSources!.RegisteredCount;result.registeredAliases=nativeClient.RegisteredSources.AliasCount;
            result.loopMusicPrepared=nativeClient.LoopMusicPrepared;result.startupMusicPrepared=nativeClient.StartupMusicPrepared;result.startupSeRetained=nativeClient.StartupSeRetained;
            Check(nativeClient.Prepared.Closure.ContainsKey(Sys4CanonicalMapImages.Btl),"full-profile prepared closure contains authored BTL dependency; execution unproved");
            result.streamTasks=readiness.Started;result.streamComplete=readiness.Complete;result.streamFailed=readiness.Failed;result.poolUnclaimed=pool.Unclaimed;result.poolPending=pool.Pending;result.poolFailed=pool.Failed;
            Check(readiness.Started>0&&readiness.Started==readiness.Complete&&readiness.Failed==0&&pool.Failed==0&&sound.Bank.WorkerAlive&&sound.Bank.WorkerFailure==null&&sound.Bank.DiagnosticMute,"full-profile actual muted Sound preparation ready without failed work");result.soundReady=true;
            Check(nativeClient.LoopMusicPrepared>0&&nativeClient.StartupMusicPrepared>0&&nativeClient.StartupSeRetained>0,"authored startup music/SE owners prepared");
            // Observe only already parsed guarded source and owner metadata.
            // Aggregate readiness is not per-ID task identity (603 checks that).
            var musicCandidates=Sys4BattleMusicPreparationCandidates.Collect(nativeClient.Prepared.Closure[Sys4CanonicalMapImages.Field].Script);
            coldMusic604="{\"candidates\":["+string.Join(",",musicCandidates)+"],\"inputOrdinal\":"+game.NativeInputOrdinal+",\"loopPrepared\":"+nativeClient.LoopMusicPrepared+",\"streamsStarted\":"+readiness.Started+",\"streamsComplete\":"+readiness.Complete+",\"streamsUnclaimed\":"+readiness.Unclaimed+",\"streamsFailed\":"+readiness.Failed+",\"perIdTaskReadiness\":null}";
            var closure=new List<string>();foreach(var id in nativeClient.Prepared.Closure.Keys)closure.Add(id.ToString(System.Globalization.CultureInfo.InvariantCulture));closure.Sort(StringComparer.Ordinal);
            var registryInputs=new List<string>();foreach(var source in nativeClient.RegisteredSources.Sources)registryInputs.Add(IdentityJson(source));
            using var metadata=new FileStream(Path.Combine(output,"native-profile579.json"),FileMode.CreateNew);using var metadataWriter=new StreamWriter(metadata,new System.Text.UTF8Encoding(false));
            metadataWriter.Write("{\"closureIds\":["+string.Join(",",closure)+"],\"parsedInputs\":["+string.Join(",",parsed)+"],\"registryInputs\":["+string.Join(",",registryInputs)+"]}");
        }
        var inputs=new List<string>();foreach(var source in nativeClient.Inputs.Identities)inputs.Add(IdentityJson(source));
        if(PartyRoute)
        {
            var plan=nativeClient.Prepared.PartyImages??throw new InvalidOperationException("Party cold image plan missing");
            var candidates=new List<string>();foreach(var candidate in plan.Candidates)candidates.Add("{\"resource\":"+candidate.Resource+",\"site\":"+candidate.Site+"}");
            var images=new List<string>();foreach(var image in plan.PreparedSources)images.Add("{\"resource\":"+image.Resource+",\"width\":"+image.Width+",\"height\":"+image.Height+",\"sha256\":"+Quote(image.Sha256)+"}");
            using var metadata=new StreamWriter(new FileStream(Path.Combine(output,"native-party-preparation625.json"),FileMode.CreateNew),new System.Text.UTF8Encoding(false));
            metadata.Write("{\"prepared\":"+plan.Prepared+",\"reused\":"+plan.Reused+",\"pixels\":"+plan.Pixels+",\"candidates\":["+string.Join(",",candidates)+"],\"sources\":["+string.Join(",",images)+"],\"appendUnprepared\":["+string.Join(",",plan.AppendUnprepared)+"]}");
        }
        using(var file=new FileStream(Path.Combine(output,"native-inputs577.json"),FileMode.CreateNew))using(var writer=new StreamWriter(file,new System.Text.UTF8Encoding(false)))writer.Write("["+string.Join(",",inputs)+"]");
        elapsed.Restart(); // Active-view admin bound excludes separately recorded cold setup.
        return nativePrepared;
    }
    private static string IdentityJson(Sys4CanonicalBootstrapInputs.Identity source)=>"{\"logicalId\":"+Quote(source.LogicalId)+",\"path\":"+Quote(source.SourcePath)+",\"sha256\":"+Quote(source.Sha256)+",\"offset\":"+source.Offset+",\"length\":"+source.Length+"}";
    // Same authored572control contract, now evaluated synchronously once after
    // each actual View.Update. No LastTick polling or synthetic clock advance.
    private static void AdvanceTitle(Sys4CanonicalUnityView view)
    {
        if(view.LastUpdateFailed||!view.LastTick.HasValue||!view.IsRunning)throw new InvalidOperationException("TITLE route Update failed or stopped before controller observation.");
        var tick=view.LastTick.Value;var trace=tick.Trace;var vm=nativeClient!.Prepared.Core.Vm;var movies=nativeClient.Prepared.Movies.Runtime;
        if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("TITLE route stopped: "+tick.Status+":"+trace.StopLabel);
        if(firstBattleRoute!=null)
        {
            try
            {
                if(PartyRoute)
                {
                    if(partyRoute!=null)
                    {
                        if(partyRoute.Step(trace))
                        {
                            if(!result.partyEntryComplete)partyPresentation=new CanonicalPartyPresentation628(nativeClient.Prepared.Closure[17527]);
                            result.partyEntryComplete=true;
                            var gate=view.LastFrameGate;
                            result.partyFramePrepared=gate?.Prepared;result.partyFrameRequested=gate?.Requested;result.partyFrameDirty=gate?.Dirty;
                            result.partyFrameDrawn=gate?.Drew==true;result.partyExplicitFrames=partyPresentation!.CommandsObserved;
                            if(partyPresentation.IsPublished(trace,presenter!.Publication.PublishedFrames)){result.partyPresentationComplete=true;view.enabled=false;}
                        }
                    }
                    else if(firstBattleRoute.Step(trace))
                    {
                        var field=nativeClient.Prepared.Closure[17735];var fellow=nativeClient.Prepared.Closure[17527];
                        Check(nativeClient.Inputs.Scripts.Require(field.Script).Identity.Sha256.Equals("0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4",StringComparison.OrdinalIgnoreCase)&&nativeClient.Inputs.Scripts.Require(fellow.Script).Identity.Sha256.Equals("e8ef8a64f4f3d8d1c71dfd3ff8ee0ccd7ccfe6a4a9b3e2a90dc84ea0dd2d3000",StringComparison.OrdinalIgnoreCase),"exact actual FIELD/FELLOW parsed source provenance");
                        vm.ManagedInstruction+=ObservePartyImageInstruction;
                        partyRoute=new CanonicalPartyEntry623(vm,field,fellow,StageRouteSnapshot);partyRoute.Begin(trace);
                    }
                }
                else if(firstBattleRoute.Step(trace)){result.firstBattleComplete=true;view.enabled=false;}
            }
            catch(Exception failure){result.routeFailure=failure.ToString();throw;}
            finally
            {
                ObserveFirstBattle();
                ObserveParty();
            }
            return;
        }
        if(startupRoute!=null)
        {
            try
            {
                if(startupRoute.Step(trace)){result.gameStartMenu=true;view.enabled=false;}
            }
            finally
            {
                result.startupStage=startupRoute.Current.ToString();result.gameStartIdlePasses=startupRoute.GameStartIdlePasses;result.startupEvents=new List<string>(startupRoute.Events);
            }
            return;
        }
        if(!opSeen&&trace.ActiveScriptId!=nativeClient.Inputs.OpScriptResource)opPublishedBefore=movies.PublishedFrameCount;
        if(trace.ActiveScriptId==nativeClient.Inputs.OpScriptResource)opSeen=true;
        if(trace.ActiveScriptId==nativeClient.Inputs.OpScriptResource&&trace.StopOpcode==0x20f&&!result.opSkipQueued&&movies.PublishedFrameCount>opPublishedBefore&&(vm.NativeHostFlagsA5198&0x2000)!=0&&!movies.HasPendingHostWork)
        {Check(nativeInput!.MouseBinding(0)==0,"authored left-button binding before owned OP edge");nativeInput.QueueMouseMessage(0,true);result.opSkipQueued=true;}
        bool authoredWait=trace.StopOpcode==0xc8&&trace.StopByteOffset==1052&&
            ((trace.StopReason==Sys4VmStopReason.StepLimit&&trace.StopLabel=="native-short-sleep-completed")||
            (trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopLabel=="native-short-sleep-pending"&&trace.FrameExecutedInstructionCount>0));
        if(trace.ActiveScriptName!="TITLE.BIN"||!authoredWait)return;
        if(!titlePostWait){titlePostWait=true;return;}
        int Local(uint index)=>vm.TryGetLocalInteger(index,out var value)?value:throw new InvalidOperationException("Authored TITLE local unavailable: "+index.ToString("X"));
        if(result.idlePasses<24)
        {
            if(++result.idlePasses!=24)return;
            for(uint i=0x24;i<0x28;i++)Check(!vm.TryGetLocalInteger(i,out _),"TITLE inset remains authored unwritten zero");
            var h=new int[0x28];for(uint i=0;i<0x24;i++)h[i]=Local(i);
            int x=h[0]+((h[0x0c]-h[0x25])+(h[0x0d]-h[0x24]))/2,y=h[6]+((h[0x0e]-h[0x27])+(h[0x0f]-h[0x26]))/2;
            bool Inside(int i)=>x-h[i]>=h[0x0c+4*i]-h[0x25]&&x-h[i]<=h[0x0d+4*i]-h[0x24]&&y-h[6+i]>=h[0x0e+4*i]-h[0x27]&&y-h[6+i]<=h[0x0f+4*i]-h[0x26];
            Check(Inside(0),"pointer inside authored item0");for(int i=1;i<6;i++)Check(!Inside(i),"pointer excludes every other item including protected item2");
            result.selectX=x;result.selectY=y;nativeSnapshot=new Sys4InputSnapshot(true,false,false,false,x,y);hoverCallbacks=vm.TimerState.CallbackDispatchCount;return;
        }
        result.hoverPasses++;
        if(vm.TimerState.CallbackDispatchCount>hoverCallbacks&&Local(0x39)==result.selectX&&Local(0x3a)==result.selectY&&Local(0x31)==0&&Local(0x32)==0&&Local(0x33)==0&&Local(0x35)==0)
        {
            result.titleHover=true;
            if(GameStartRoute)
            {
                // Existing table-click administrative4000 callback pass policy;
                // native time/presentation/input ownership remains unchanged.
                if(FieldRoute)
                {
                    var session=nativeClient.Prepared;
                    if(!session.Closure.TryGetValue(17524,out var aim))throw new InvalidOperationException("Prepared AIM closure required before route composition.");
                    firstBattleRoute=new CanonicalFirstBattleRoute587(vm,nativeInput!,session.Closure.Values,aim,()=>session.Creator.EnableOnDemandKind0(()=>session.Keys.Next()),StageRouteSnapshot,stopAtFirstField:PartyRoute);
                    startupRoute=firstBattleRoute.Startup;firstBattleRoute.BeginFromVerifiedTitleHover(trace,result.selectX,result.selectY);ObserveFirstBattle();
                }
                else
                {
                    startupRoute=new CanonicalStartupRoute583(vm,StageRouteSnapshot,4000);
                    startupRoute.BeginFromVerifiedTitleHover(trace,result.selectX,result.selectY);
                }
                result.startupStage=startupRoute.Current.ToString();result.startupEvents=new List<string>(startupRoute.Events);
            }
            else view.enabled=false;
            return;
        }
        if(result.hoverPasses>64)throw new InvalidOperationException("TITLE item0 hover callback not observed.");
    }
    private static void ObserveParty()
    {
        if(partyRoute==null)return;
        result.partyStage=partyRoute.Current.ToString();result.partyX=partyRoute.X;result.partyY=partyRoute.Y;result.partyEvents=new List<string>(partyRoute.Events);
    }
    private static void ObservePartyImageInstruction(Sys4Script script,Sys4Instruction instruction)
    {
        partyPresentation?.Observe(script,instruction,presenter!.Publication.PublishedFrames);
        if(instruction.Opcode is not (0x1F9 or 0x249))return;
        result.lastImageScript=nativeClient!.Inputs.Scripts.Require(script).Identity.LogicalId;
        result.lastImageOffset=instruction.ByteOffset;result.lastImageOpcode=instruction.Opcode;
        var operands=new List<string>();foreach(var argument in instruction.Arguments)operands.Add(argument.Type+":"+argument.RawValue);
        result.lastImageOperands=string.Join(",",operands);
    }
    private static void DetachPartyImageObserver(){if(nativeClient!=null)nativeClient.Prepared.Core.Vm.ManagedInstruction-=ObservePartyImageInstruction;}
    private static void StageRouteSnapshot(Sys4InputSnapshot value)
    {
        var nextIndex=game!.RecordedInputs.Count;
        if(startupInputJournal.Count>0&&startupInputJournal[startupInputJournal.Count-1].Index==nextIndex)
            throw new InvalidOperationException("Route fixture staged multiple snapshots before one eligible GameSession input; refusing overwrite.");
        startupInputJournal.Add((nextIndex,value));result.startupInputOrdinals.Add(game.NativeInputOrdinal+1);
        nativeSnapshot=value;result.startupInputs++;
    }
    private static void ObserveFirstBattle()
    {
        var route=firstBattleRoute!;var prior=result.firstBattleStage;result.firstBattleStage=route.Current.ToString();
        result.gameStartMenu=route.Startup.Completed;result.gameStartIdlePasses=route.Startup.GameStartIdlePasses;result.startupStage=route.Startup.Current.ToString();
        if(result.startupEvents.Count!=route.Startup.Events.Count)result.startupEvents=new List<string>(route.Startup.Events);
        result.fieldReached=route.Arrival?.Completed==true;result.fieldIdlePasses=route.FieldIdlePasses;result.battlePasses=route.BattlePasses;
        result.messageWaits=route.Arrival?.MessageWaits??0;result.messageClicks=route.Arrival?.MessageClicks??0;
        result.passiveNarrativePolls=route.Arrival?.PassiveNarrativePolls??0;
        result.onDemandAllocations=nativeClient!.Prepared.Creator.OnDemandAllocationCount;
        if(route.Start!=null)
        {
            result.startCallbacks=route.Start.LastCallbackCount;result.startReleaseCallbackMark=route.Start.ReleaseCallbackMark;
            result.startReleaseCallbackWaits=route.Start.ReleaseCallbackWaits;result.startReleaseTransitionWaits=route.Start.ReleaseTransitionWaits;
        }
        var movies=nativeClient.Prepared.Movies.Runtime;var priorRuns=result.movieRuns;result.movieRuns=movies.RunCount;result.movieEofs=movies.EofCount;
        if(route.Battle!=null)
        {
            result.battleStartPass=route.Battle.BattlePass;result.fieldReturnPass=route.Battle.FieldReturnPass;
            result.bunkiRounds=route.Battle.BunkiRounds;result.rewardDismissals=route.Battle.RewardDismissals.Count;
            if(result.battleEvents.Count!=route.Battle.Events.Count)result.battleEvents=new List<string>(route.Battle.Events);
            if(result.battlePlans.Count!=route.Battle.Plans.Count)result.battlePlans=new List<string>(route.Battle.Plans);
        }
        if(prior!=result.firstBattleStage||priorRuns!=result.movieRuns)UnityEngine.Debug.Log("Owned firstbattle phase="+result.firstBattleStage+" movies="+result.movieRuns+" input="+game!.NativeInputOrdinal);
    }
    private static void VerifyNativeTexture()
    {
        var width=Sys4CanonicalDeviceStack.Width;var height=Sys4CanonicalDeviceStack.Height;var raw=new byte[width*height*4];nativeClient!.Prepared.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,raw);
        var texture=presenter!.CurrentFrame??throw new Exception("Native Unity publication missing");var target=RenderTexture.GetTemporary(width,height,0,RenderTextureFormat.ARGB32);var prior=RenderTexture.active;Texture2D? read=null;
        try
        {
            Graphics.Blit(texture,target);RenderTexture.active=target;read=new Texture2D(width,height,TextureFormat.RGBA32,false,false);read.ReadPixels(new Rect(0,0,width,height),0,0,false);read.Apply(false,false);var gpu=read.GetRawTextureData();
            Check(gpu.Length==raw.Length,"native player GPU viewport byte length");var row=width*4;
            for(var y=0;y<height;y++)for(var x=0;x<row;x++)if(gpu[(height-1-y)*row+x]!=raw[y*row+x])throw new InvalidOperationException("Native player GPU byte differs at "+(y*row+x));
            Check(true,"full native composed frame equals game-owned Unity GPU viewport");result.gpuBytes=gpu.Length;
            using var file=new FileStream(Path.Combine(output,PartyRoute?"party-entry623.rgba":TitleRoute?"title-hover581.rgba":"native-logo577.rgba"),FileMode.CreateNew);file.Write(raw,0,raw.Length);
        }
        finally{RenderTexture.active=prior;if(read!=null)UnityEngine.Object.Destroy(read);RenderTexture.ReleaseTemporary(target);}
    }
    private static string Number(double value)=>value.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
    private static string Quote(string value)
    {
        var text=new System.Text.StringBuilder("\"");foreach(var ch in value)
        {
            if(ch=='"'||ch=='\\')text.Append('\\').Append(ch);
            else if(ch<32)text.Append("\\u").Append(((int)ch).ToString("x4"));else text.Append(ch);
        }
        return text.Append('"').ToString();
    }
    private static string SerializeResult()
    {
        var values=new List<string>();
        values.Add("\"status\":"+Quote(result.status));values.Add("\"failure\":"+Quote(result.failure));values.Add("\"mode\":"+Quote(result.mode));values.Add("\"scope\":"+Quote(result.scope));values.Add("\"interactive632\":"+(result.interactive632?"true":"false"));values.Add("\"checkpoint633\":"+(result.checkpoint633?"true":"false"));values.Add("\"savedStateValidated633\":"+(result.savedStateValidated633?"true":"false"));values.Add("\"savedStateRestoreMs633\":"+Number(result.savedStateRestoreMs633));
        values.Add("\"lastImageScript\":"+Quote(result.lastImageScript));values.Add("\"lastImageOffset\":"+result.lastImageOffset);values.Add("\"lastImageOpcode\":"+result.lastImageOpcode);values.Add("\"lastImageOperands\":"+Quote(result.lastImageOperands));
        values.Add("\"checks\":"+result.checks);values.Add("\"factories\":"+result.factories);values.Add("\"updates\":"+result.updates);values.Add("\"inputs\":"+result.inputs);values.Add("\"publications\":"+result.publications);
        values.Add("\"retirements\":"+result.retirements);values.Add("\"clients\":"+result.clients);values.Add("\"borrowed\":"+result.borrowed);
        values.Add("\"selected\":"+(result.selected?"true":"false"));values.Add("\"legacyOwners\":"+(result.legacyOwners?"true":"false"));values.Add("\"activeGameAfterRetirement\":"+(result.activeGameAfterRetirement.HasValue?(result.activeGameAfterRetirement.Value?"true":"false"):"null"));
        values.Add("\"closureScripts\":"+result.closureScripts);values.Add("\"registeredIds\":"+result.registeredIds);values.Add("\"registeredAliases\":"+result.registeredAliases);values.Add("\"loopMusicPrepared\":"+result.loopMusicPrepared);values.Add("\"startupMusicPrepared\":"+result.startupMusicPrepared);values.Add("\"startupSeRetained\":"+result.startupSeRetained);
        values.Add("\"streamTasks\":"+result.streamTasks);values.Add("\"streamComplete\":"+result.streamComplete);values.Add("\"streamFailed\":"+result.streamFailed);values.Add("\"poolUnclaimed\":"+result.poolUnclaimed);values.Add("\"poolPending\":"+result.poolPending);values.Add("\"poolFailed\":"+result.poolFailed);values.Add("\"soundReady\":"+(result.soundReady?"true":"false"));values.Add("\"soundRetired\":"+(result.soundRetired?"true":"false"));
        values.Add("\"opSkipQueued\":"+(result.opSkipQueued?"true":"false"));values.Add("\"titleHover\":"+(result.titleHover?"true":"false"));values.Add("\"idlePasses\":"+result.idlePasses);values.Add("\"hoverPasses\":"+result.hoverPasses);values.Add("\"selectX\":"+result.selectX);values.Add("\"selectY\":"+result.selectY);
        values.Add("\"stateObserved\":"+(result.stateObserved?"true":"false"));values.Add("\"countersObserved\":"+(result.countersObserved?"true":"false"));values.Add("\"failureRetirementAttempted\":"+(result.failureRetirementAttempted?"true":"false"));values.Add("\"failureCleanupCompleted\":"+(result.failureCleanupCompleted?"true":"false"));values.Add("\"cleanupFailure\":"+Quote(result.cleanupFailure));values.Add("\"terminalStatus\":"+Quote(result.terminalStatus));values.Add("\"terminalLabel\":"+Quote(result.terminalLabel));values.Add("\"terminalScript\":"+result.terminalScript);values.Add("\"terminalOffset\":"+result.terminalOffset);values.Add("\"terminalOpcode\":"+result.terminalOpcode);
        values.Add("\"attempts\":"+result.attempts);values.Add("\"inputOrdinal\":"+result.inputOrdinal);values.Add("\"lastUpdateFailed\":"+(result.lastUpdateFailed.HasValue?(result.lastUpdateFailed.Value?"true":"false"):"null"));
        values.Add("\"gameStartMenu\":"+(result.gameStartMenu?"true":"false"));values.Add("\"gameStartIdlePasses\":"+result.gameStartIdlePasses);values.Add("\"startupInputs\":"+result.startupInputs);values.Add("\"startupStage\":"+Quote(result.startupStage));values.Add("\"startupEvents\":["+string.Join(",",result.startupEvents.ConvertAll(Quote))+"]");
        values.Add("\"startupInputJournalVerified\":"+(result.startupInputJournalVerified?"true":"false"));values.Add("\"startupInputOrdinals\":["+string.Join(",",result.startupInputOrdinals)+"]");
        values.Add("\"firstBattleComplete\":"+(result.firstBattleComplete?"true":"false"));values.Add("\"fieldReached\":"+(result.fieldReached?"true":"false"));values.Add("\"firstBattleStage\":"+Quote(result.firstBattleStage));
        values.Add("\"partyPresentationComplete\":"+(result.partyPresentationComplete?"true":"false"));values.Add("\"partyExplicitFrames\":"+result.partyExplicitFrames);
        values.Add("\"partyEntryComplete\":"+(result.partyEntryComplete?"true":"false"));values.Add("\"partyFrameDrawn\":"+(result.partyFrameDrawn?"true":"false"));values.Add("\"partyFramePrepared\":"+(result.partyFramePrepared.HasValue?(result.partyFramePrepared.Value?"true":"false"):"null"));values.Add("\"partyFrameRequested\":"+(result.partyFrameRequested.HasValue?(result.partyFrameRequested.Value?"true":"false"):"null"));values.Add("\"partyFrameDirty\":"+(result.partyFrameDirty.HasValue?(result.partyFrameDirty.Value?"true":"false"):"null"));values.Add("\"partyStage\":"+Quote(result.partyStage));values.Add("\"partyX\":"+result.partyX);values.Add("\"partyY\":"+result.partyY);values.Add("\"partyEvents\":["+string.Join(",",result.partyEvents.ConvertAll(Quote))+"]");
        values.Add("\"battleStartPass\":"+result.battleStartPass);values.Add("\"fieldReturnPass\":"+result.fieldReturnPass);values.Add("\"fieldIdlePasses\":"+result.fieldIdlePasses);values.Add("\"battlePasses\":"+result.battlePasses);values.Add("\"movieRuns\":"+result.movieRuns);values.Add("\"movieEofs\":"+result.movieEofs);values.Add("\"onDemandAllocations\":"+result.onDemandAllocations);values.Add("\"messageWaits\":"+result.messageWaits);values.Add("\"messageClicks\":"+result.messageClicks);values.Add("\"bunkiRounds\":"+result.bunkiRounds);values.Add("\"rewardDismissals\":"+result.rewardDismissals);values.Add("\"inputCaptures\":"+result.inputCaptures);values.Add("\"canonicalContinuations\":"+result.canonicalContinuations);
        values.Add("\"battleEvents\":["+string.Join(",",result.battleEvents.ConvertAll(Quote))+"]");values.Add("\"battlePlans\":["+string.Join(",",result.battlePlans.ConvertAll(Quote))+"]");
        values.Add("\"startCallbacks\":"+result.startCallbacks);values.Add("\"startReleaseCallbackMark\":"+result.startReleaseCallbackMark);values.Add("\"startReleaseCallbackWaits\":"+result.startReleaseCallbackWaits);values.Add("\"startReleaseTransitionWaits\":"+result.startReleaseTransitionWaits);
        values.Add("\"routeFailure\":"+Quote(result.routeFailure));values.Add("\"failureJournalAttempted\":"+(result.failureJournalAttempted?"true":"false"));values.Add("\"failureJournalWritten\":"+(result.failureJournalWritten?"true":"false"));values.Add("\"failureJournalFailure\":"+Quote(result.failureJournalFailure));
        values.Add("\"passiveNarrativePolls\":"+result.passiveNarrativePolls);values.Add("\"hostPassLimit\":"+result.hostPassLimit);
        values.Add("\"nativeFunctional\":"+(result.nativeFunctional?"true":"false"));values.Add("\"nativeRetired\":"+(result.nativeRetired?"true":"false"));values.Add("\"observations\":"+result.observations);values.Add("\"gpuBytes\":"+result.gpuBytes);values.Add("\"setupMilliseconds\":"+Number(result.setupMilliseconds));values.Add("\"rawMaxUpdateMilliseconds\":"+Number(result.rawMaxUpdateMilliseconds));
        values.Add("\"overTarget\":["+string.Join(",",result.overTarget.ConvertAll(row=>"{\"attempt\":"+row.attempt+",\"script\":"+row.script+",\"offset\":"+row.offset+",\"milliseconds\":"+Number(row.ms)+",\"vmMs\":"+Number(row.vm)+",\"frameMs\":"+Number(row.frame)+"}"))+"]");
        values.Add("\"expectedFailures\":["+string.Join(",",result.expectedFailures.ConvertAll(Quote))+"]");return "{"+string.Join(",",values)+"}";
    }
}
}
#endif
