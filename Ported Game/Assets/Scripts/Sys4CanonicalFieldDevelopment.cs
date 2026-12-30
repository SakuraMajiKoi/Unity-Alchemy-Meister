#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Runtime.InteropServices;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Kamidori.Runtime.Fixtures;
using UnityEngine;
namespace Kamidori.Runtime
{
// Opt-in authored startup driver. Normal native startup/default selection stays
// independent. No checkpoint is read, restored or constructed by this provider.
internal static partial class Sys4CanonicalFieldDevelopment
{
    private static Sys4CanonicalBootstrapClient client=null!;
    private static Sys4CanonicalUnityActivation.Prepared prepared=null!;
    private static Sys4NativeDeviceInput device=null!;
    private static Sys4CanonicalDevelopmentInput input=null!;
    private static Sys4CanonicalUnityLiveInput? live;
    private static CanonicalFieldInitialization642 controller=null!;
    private static Sys4InputSnapshot staged=Sys4InputSnapshot.AvailableIdle;
    private static bool handedOff,reference;
    private static bool titleDevelopment,titleExtra688Requested;
    private static bool titleLoad734Requested;
    private static CanonicalTitleLoad734? titleLoad734;
    private static Sys4NativeSaveMetadataListing734? listing734;
    private static bool titleLoad735Requested,thumbnail735Poll;
    private static int thumbnail735Publication=-1;
    private static bool titleLoad736Requested,titleReject736Requested,titleLoad737Requested,titleLoad738Requested,titleLoad739Requested,titleLoad750Requested,sharedStartup767Requested;
    private static CanonicalTitleLoad736? titleLoad736;
    private static int caller736D3,caller736D4,caller736D5;
    private static bool roomDevelopment689;private static string roomTest689="";
    private static bool appendixDevelopment691;private static CanonicalAppendix691? appendix691;private static CanonicalAppendix692? appendix692;
    private static CanonicalGallery695? gallery695;
    private static CanonicalGallery694? gallery694;
    private static CanonicalReplay704? replay704;
    private static CanonicalReplay703? replay703;
    private static bool roomLiveClock701,roomClockDetached701,replayPreparation702;private static int roomTransitionSamples701;
    private static bool replayPlayback698;private static CanonicalReplay698? replay698;private static CanonicalReplay699? replay699;
    private static CanonicalReplay697? replay697;
    private static bool replayDevelopment696;private static CanonicalReplay696? replay696;
    private static bool galleryDevelopment693;private static CanonicalGallery693? gallery693;
    private static CanonicalRoom689? room689;
    private static CanonicalTitle688? titleExtra688;
    private static bool partySmokeRequested,partyActionsRequested,missionRequested,infoRequested,controlsRequested,configRequested,saveRequested,saveEventsWritten,configEventsWritten,infoEventsWritten,referenceWritten,partyEventsWritten,missionEventsWritten;
    private static CanonicalPartySmoke652? partySmoke;
    private static CanonicalMission659? mission;
    private static CanonicalInfo660? info;
    private static CanonicalFieldControls661? controls;
    private static CanonicalConfig662? config;
    private static CanonicalSave663? saveDiagnostic;
    private static Sys4CanonicalFontSelection? fontSelection;
    // 665 Debug Field Map entry (authored TITLE debug branch; Doc/DebugFieldMap665.md).
    private static Sys4CanonicalDebugFieldEntry.Variant? debugMap;
    private static bool townTransition,workshopTransition,workshopTourRequested;
    private static string townTour683="";private static bool mapTransition,mapDirect,mapTourRequested,shopTourRequested;private static CanonicalMap681? mapTour;
    private static CanonicalWorkshop674? workshopTour;
    private static bool enhance705Requested;private static CanonicalEnhance705? enhance705;
    private static bool save709Requested;private static CanonicalWorkshopSave709? save709;
    private static bool enhance706Requested;private static CanonicalEnhance706? enhance706;
    private static bool church707Requested;private static CanonicalChurch707? church707;
    private static bool workshopCraftRequested,workshopBaseGame,workshopSynthesisRequested,workshopSkipRequested;private static CanonicalWorkshopCraft676? workshopCraft;private static CanonicalWorkshopSkip678? workshopSkip;
    private static bool visualNovel679Requested;private static CanonicalVisualNovel679? visualNovel679;
    private static string? workshopStateSlot;private static bool workshopStateWrite;private static string workshopStateRoot="";
    private static readonly HashSet<string> milestones=new();
    // 667 game over: a native 0x009 engine reset replaces the whole session with a fresh one (VM+5927C=0: SYSTEM4 skips LOGO/OP) handed over at TITLE.
    private static bool engineResetRestart,restartPending,gameOverRequested;private static int engineResets;
    private static int loggedMovieWaits,loggedRowPreparations,loggedFieldBatches;
    private static long battleEntryStarted;
    private static bool fieldMoviesLogged,debugWritten,debugInputRequested,debugInputWritten,appendsRequested;
    private static CanonicalDebugMap666? debugInput;
    // 670: automatic Debug Map play (party category moved to FIELD's AI side); -1 = off.
    private static int autoPlayCategory=-1;private static bool autoPlayWritten,autoPlayKeepLeader;
    private static CanonicalDebugAutoPlay670? autoPlay;
    private static int fieldMusicPasses;private static bool objectsRequested,objectsWritten;private static string objectsMode="tour";private static CanonicalDebugObjects671? objects;
    private const int AutoPlayTurnLimit=10;
    private static int oldTarget,oldVsync;
    private static string reportDirectory="";
    private static int fieldPublicationBefore=-1;
    private static int arrivalPublication=-1;
    private static IntPtr ownedWindow;
    private static readonly Stopwatch elapsed=new();
    private const int LoadAheadWords966=64*1024*1024/4; // the load's source limit, PrivateLoadBudget737 in words
    private static Action? ahead966; // the work that the ready Title starts for a later load, once per session
    private static void LoadAhead966(){var start=ahead966;ahead966=null;start?.Invoke();}
    private static long lastDiagnosticMilliseconds;
    [DllImport("user32.dll")]private static extern uint GetWindowThreadProcessId(IntPtr window,out uint process);
    private delegate bool ThreadWindow(IntPtr window,IntPtr argument);
    [DllImport("user32.dll")]private static extern bool EnumThreadWindows(uint thread,ThreadWindow callback,IntPtr argument);
    [StructLayout(LayoutKind.Sequential)]private struct ClientRect{internal int left,top,right,bottom;}
    [DllImport("user32.dll")]private static extern bool GetClientRect(IntPtr window,out ClientRect rectangle);
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        if(Sys4NativeStringUnity759.Requested)return;
        var args=Environment.GetCommandLineArgs();
        if(Array.IndexOf(args,"--canonical-field-development")<0)return;
        sceneSafety964=Sys4CanonicalSceneSafety964.Read(args); // the player's optional filter, default off
        roomLiveClock701=Array.IndexOf(args,"--canonical-room701-live-clock")>=0;
        replayPreparation702=Array.IndexOf(args,"--canonical-replay702-prepare")>=0;
        Sys4PreparedNativeDirectTextState.DiagnosticVerifyPacketIndex=Array.IndexOf(args,"--canonical-direct-index-verify690")>=0;
        titleDevelopment=Array.IndexOf(args,"--canonical-title-development")>=0;
        titleExtra688Requested=Array.IndexOf(args,"--canonical-title-extra688-test")>=0;
        restoreStartupTest836=Array.IndexOf(args,"--canonical-title-restore836-startup-test")>=0||Array.IndexOf(args,"--canonical-title-restore836-legacy-repro")>=0;
        restoreStartupLegacy836=Array.IndexOf(args,"--canonical-title-restore836-legacy-repro")>=0;
        restoreManual835=restoreStartupTest836||Array.IndexOf(args,"--canonical-title-restore835-manual")>=0;
        originalSlot946=Sys4CanonicalLoadAdmission946.ReadRequest(args);
        ReadSaves956(args);
        restoreMap837=Array.IndexOf(args,"--canonical-original-map837")>=0;
        if(restoreMap837&&!restoreManual835)throw new ArgumentException("Map837 requires the explicit manual startup or guarded counterpart.");
        restoreField855=Array.IndexOf(args,"--canonical-original-field855")>=0;
        if(restoreField855&&(!restoreManual835||restoreMap837))throw new ArgumentException("Field855 requires its exclusive manual startup or guarded counterpart.");
        restoreWorkshop873=Array.IndexOf(args,"--canonical-original-workshop873")>=0;
        if(restoreWorkshop873&&(!restoreManual835||restoreMap837||restoreField855))throw new ArgumentException("Workshop873 requires its exclusive manual startup or guarded counterpart.");
        restoreStory888=Array.IndexOf(args,"--canonical-original-story888-construction")>=0;
        restoreStory897=Array.IndexOf(args,"--canonical-original-story897")>=0;
        restoreStory911=Sys4CanonicalStoryRequest911.Read(args);
        restoreStory916=Sys4CanonicalStoryRequest916.Read(args);
        restorePreferences922=Sys4CanonicalSoundPreferenceRequest922.Read(args);
        restoreMessagePreference930=Sys4CanonicalMessagePreference930.Read(args);
        secondLoad932Requested=Sys4CanonicalSecondLoadRequest932.Read(args);
        repeatedLoadUser933=Sys4CanonicalRepeatedLoadRequest933.Read(args);
        ReadRestoreAudioRelease969(args);
        Sys4CanonicalLoadCostRequest934.Read(args);
        sharedTitle926Requested=Sys4CanonicalSharedMenuRequest926.Read(args);
        if(restoreStory897&&(!restoreManual835||!titleDevelopment||restoreMap837||restoreField855||restoreWorkshop873||restoreStory888||
            sceneSafety964&&(!restoreStartupTest836||Array.IndexOf(args,"--canonical-diagnostic-quiet")<0)))
            throw new ArgumentException("Story897 requires its exclusive Title restore profile; with the scene filter only as the quiet startup diagnostic.");
        storyContinuation896=Array.IndexOf(args,"--canonical-original-story896-continuation")>=0;
        if(storyContinuation896&&!restoreStory888)throw new ArgumentException("Story896 requires the pinned guarded construction profile.");
        if(restoreStory888&&(!restoreStartupTest836||!titleDevelopment||restoreMap837||restoreField855||restoreWorkshop873||Array.IndexOf(args,"--canonical-diagnostic-quiet")<0||Array.IndexOf(args,"-batchmode")>=0||Array.IndexOf(args,"-nographics")>=0||Array.IndexOf(args,"--canonical-title-restore834-test")>=0))
            throw new ArgumentException("Story888 construction requires its exclusive guarded rendered startup diagnostic;no user or adoption profile.");
        restoreInputTest835=restoreStartupTest836||Array.IndexOf(args,"--canonical-title-restore835-input-test")>=0;
        restoreFailure835=Array.IndexOf(args,"--canonical-title-restore835-failure-test")>=0;
        if(restoreManual835&&!restoreStartupTest836&&(restoreInputTest835||restoreFailure835||Array.IndexOf(args,"-batchmode")>=0))throw new ArgumentException("Manual restored input must remain separate from agent diagnostics.");
        titleRestore790Requested=restoreManual835||restoreInputTest835||restoreFailure835||Array.IndexOf(args,"--canonical-title-restore790-test")>=0;
        titleLoad750Requested=titleRestore790Requested||Array.IndexOf(args,"--canonical-title-load750-test")>=0;
        sharedStartup767Requested=restoreManual835||Array.IndexOf(args,"--canonical-shared-startup767-test")>=0;
        titleLoad739Requested=titleLoad750Requested||Array.IndexOf(args,"--canonical-title-load739-test")>=0;
        titleLoad738Requested=titleLoad739Requested||Array.IndexOf(args,"--canonical-title-load738-test")>=0;
        titleLoad737Requested=titleLoad738Requested||Array.IndexOf(args,"--canonical-title-load737-test")>=0;
        titleLoad736Requested=titleLoad737Requested||Array.IndexOf(args,"--canonical-title-load736-test")>=0;
        titleReject736Requested=Array.IndexOf(args,"--canonical-title-reject736-test")>=0;
        if(titleLoad736Requested&&titleReject736Requested)throw new ArgumentException("Load736anddefault rejection profiles are separate.");
        titleLoad735Requested=titleLoad736Requested||titleReject736Requested||Array.IndexOf(args,"--canonical-title-load735-test")>=0;
        titleLoad734Requested=titleLoad735Requested||Array.IndexOf(args,"--canonical-title-load734-test")>=0;
        roomDevelopment689=Array.IndexOf(args,"--canonical-room689")>=0;
        appendixDevelopment691=Array.IndexOf(args,"--canonical-appendix691")>=0;
        galleryDevelopment693=Array.IndexOf(args,"--canonical-gallery693")>=0;
        replayDevelopment696=Array.IndexOf(args,"--canonical-replay696")>=0;
        replayPlayback698=Array.IndexOf(args,"--canonical-replay-playback698")>=0;
        if(replayPlayback698&&!replayDevelopment696)throw new ArgumentException("Replay playback requires Replay profile");
        if(replayDevelopment696&&!galleryDevelopment693)throw new ArgumentException("Replay696 requires explicit Gallery/Room quarantine preparation.");
        if(galleryDevelopment693&&!roomDevelopment689)throw new ArgumentException("Gallery693 requires isolated Room profile.");
        if(appendixDevelopment691&&!roomDevelopment689)throw new ArgumentException("Appendix691 requires isolated Room profile.");
        var roomAt689=Array.IndexOf(args,"--canonical-room689-test");
        if(roomAt689>=0){if(roomAt689+1>=args.Length)throw new ArgumentException("Room689 test mode required");roomTest689=args[roomAt689+1];if(roomTest689 is not "entry" and not "music" and not "appendix" and not "appendixtour" and not "gallery" and not "galleryviewer" and not "gallerynavigation" and not "galleryclothing704" and not "replayshell" and not "replaynavigation" and not "replayentry" and not "replayrepeat" and not "replaybatch703" and not "replaycatalog704")throw new ArgumentException("Room supported test modes: entry/music/appendix/appendixtour/gallery");}
        if((roomTest689=="gallery"||roomTest689=="galleryviewer"||roomTest689=="gallerynavigation")&&!galleryDevelopment693)throw new ArgumentException("Gallery diagnostic requires its guarded profile.");
        if((roomTest689=="appendix"||roomTest689=="appendixtour")&&!appendixDevelopment691)throw new ArgumentException("Appendix diagnostic requires its guarded profile.");
        if((roomDevelopment689||roomTest689.Length!=0)&&(!titleDevelopment||titleExtra688Requested))throw new ArgumentException("Room689 requires isolated Title development profile");
        if(roomLiveClock701&&(!sceneSafety964||roomTest689 is not ("gallerynavigation" or "replayrepeat" or "replaybatch703" or "replaycatalog704")||!replayPlayback698))throw new ArgumentException("Room701 requires guarded input-only collection diagnostic");
        if(replayPreparation702&&(!roomLiveClock701||roomTest689 is not ("replayrepeat" or "replaybatch703" or "replaycatalog704")||!sceneSafety964))throw new ArgumentException("Replay702 requires guarded live-clock repeat fixture");
        if((roomTest689 is "replaybatch703" or "replaycatalog704")&&(!roomLiveClock701||!replayPreparation702))throw new ArgumentException("Replay703 requires guarded common preparation and live clock");
        if(roomTest689.Length!=0&&!roomDevelopment689)throw new ArgumentException("Room689 diagnostic requires prepared Room profile");
        if(titleExtra688Requested&&!titleDevelopment)throw new ArgumentException("Extra688 diagnostic requires Title development profile.");
        if(titleLoad734Requested&&(!titleDevelopment||titleExtra688Requested||roomDevelopment689||roomTest689.Length!=0))throw new ArgumentException("Load734 requires isolated guarded Title development profile.");
        workshopBaseGame=Array.IndexOf(args,"--canonical-workshop-base-game")>=0;
        reference=Array.IndexOf(args,"--canonical-field-reference")>=0;
        partyActionsRequested=Array.IndexOf(args,"--canonical-field-party-actions")>=0;
        partySmokeRequested=partyActionsRequested||Array.IndexOf(args,"--canonical-field-party-smoke")>=0;
        missionRequested=Array.IndexOf(args,"--canonical-field-mission")>=0;
        infoRequested=Array.IndexOf(args,"--canonical-field-info")>=0;
        controlsRequested=Array.IndexOf(args,"--canonical-field-controls")>=0;
        configRequested=Array.IndexOf(args,"--canonical-field-config")>=0;
        saveRequested=Array.IndexOf(args,"--canonical-field-save")>=0;
        if(Array.IndexOf(args,"--canonical-field-debug-map-shina")>=0)debugMap=Sys4CanonicalDebugFieldEntry.Variant.DungeonShina;
        else if(Array.IndexOf(args,"--canonical-field-debug-map")>=0)debugMap=Sys4CanonicalDebugFieldEntry.Variant.Dungeon;
        mapDirect=Array.IndexOf(args,"--canonical-map-direct")>=0;
        if(mapDirect)debugMap=Sys4CanonicalDebugFieldEntry.Variant.FullMap;
        debugInputRequested=Array.IndexOf(args,"--canonical-field-debug-map-input")>=0;
        var autoAt=Array.IndexOf(args,"--canonical-field-debug-autoplay");
        if(autoAt>=0&&(autoAt+2>=args.Length||!int.TryParse(args[autoAt+1],out autoPlayCategory)||autoPlayCategory is 1 or <0 or >4||args[autoAt+2] is not ("all" or "leader")))
            throw new ArgumentException("--canonical-field-debug-autoplay needs an AI participant category 0, 2, 3 or 4 and all|leader (leader: the lowest category-1 participant stays human).");
        if(autoAt>=0)autoPlayKeepLeader=args[autoAt+2]=="leader";
        var objectsAt=Array.IndexOf(args,"--canonical-field-debug-objects");objectsRequested=objectsAt>=0;
        if(objectsRequested&&(objectsAt+1>=args.Length||args[objectsAt+1] is not ("tour" or "mission" or "mission-town" or "rounds" or "rounds-class" or "rounds-lightning")))throw new ArgumentException("--canonical-field-debug-objects needs tour|mission|rounds|rounds-class|rounds-lightning.");
        if(objectsRequested)objectsMode=args[objectsAt+1];
        if(objectsMode=="mission-town"&&Array.IndexOf(args,"--canonical-debug-town-transition")<0)throw new ArgumentException("mission-town needs the opt-in town transition.");
        // 672 diagnostic: log every non-kernel VM instruction taking at least N ms (Sys4Vm.SlowInstruction; measurement only).
        var slowAt=Array.IndexOf(args,"--canonical-slow-instructions");
        if(slowAt>=0)
        {
            if(slowAt+1>=args.Length||!double.TryParse(args[slowAt+1],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var slowMs)||slowMs<=0)
                throw new ArgumentException("--canonical-slow-instructions needs a positive millisecond threshold.");
            Kamidori.Scripting.Sys4Vm.SlowInstructionTicks=(long)(slowMs*System.Diagnostics.Stopwatch.Frequency/1000);
            // 672B: the present opcode 0x20C carries the authored frame pacing (~16 ms per present) and is not logged (672A: 5,300 lines perturbed the run).
            Kamidori.Scripting.Sys4Vm.SlowInstruction=(script,instruction,ticks)=>{if(instruction.Opcode!=0x20C)UnityEngine.Debug.Log("CANONICAL_SLOW_INSTRUCTION script="+script+" offset="+instruction.ByteOffset.ToString("X")+
                " opcode="+instruction.Opcode.ToString("X")+" ms="+(ticks*1000.0/System.Diagnostics.Stopwatch.Frequency).ToString("F2",System.Globalization.CultureInfo.InvariantCulture));};
        }
        // 668: the shipped installation's appends (APPEND01..03). DEBUGMAP2 selects stage 301, which only APPEND01's autorun registers.
        townTransition=mapDirect||Array.IndexOf(args,"--canonical-debug-town-transition")>=0;
        var townTourAt=Array.IndexOf(args,"--canonical-town-tour683");
        if(townTourAt>=0){if(townTourAt+1>=args.Length)throw new ArgumentException("Town683 tour value missing");townTour683=args[townTourAt+1];if(townTour683 is not ("repeat-shop" or "arena" or "arena684" or "arena-trace684"))throw new ArgumentException("Unsupported Town683 tour");}
        shopTourRequested=townTour683.Length!=0||Array.IndexOf(args,"--canonical-shop-tour")>=0;
        if(shopTourRequested&&!mapDirect)throw new ArgumentException("Shop tour requires the isolated Full Map profile.");
        mapTourRequested=shopTourRequested||Array.IndexOf(args,"--canonical-map-tour")>=0;mapTransition=mapDirect||mapTourRequested;
        workshopTransition=Array.IndexOf(args,"--canonical-debug-workshop-transition")>=0;
        workshopSkipRequested=Array.IndexOf(args,"--canonical-workshop-skip-tour")>=0;
        visualNovel679Requested=Array.IndexOf(args,"--canonical-vn-controls679-tour")>=0;
        workshopSynthesisRequested=visualNovel679Requested||workshopSkipRequested||Array.IndexOf(args,"--canonical-workshop-synthesis-tour")>=0;
        workshopCraftRequested=workshopSynthesisRequested||Array.IndexOf(args,"--canonical-workshop-craft-tour")>=0;
        church707Requested=Array.IndexOf(args,"--canonical-workshop-church707-tour")>=0;
        enhance706Requested=church707Requested||Array.IndexOf(args,"--canonical-workshop-enhance706-tour")>=0;
        enhance705Requested=enhance706Requested||Array.IndexOf(args,"--canonical-workshop-enhance705-tour")>=0;
        save709Requested=Array.IndexOf(args,"--canonical-workshop-save709-tour")>=0;
        if(save709Requested&&(enhance705Requested||workshopCraftRequested||!workshopTransition))throw new ArgumentException("Save709 requires an isolated guarded Workshop route.");
        workshopTourRequested=save709Requested||enhance705Requested||workshopCraftRequested||Array.IndexOf(args,"--canonical-workshop-tour")>=0;
        if(workshopCraftRequested&&!workshopTransition)throw new ArgumentException("Crafting tour requires explicit Workshop preparation.");
        var stateWriteAt=Array.IndexOf(args,"--canonical-workshop-state-write");var stateReadAt=Array.IndexOf(args,"--canonical-workshop-state-read");
        if(stateWriteAt>=0&&stateReadAt>=0)throw new ArgumentException("Choose one development state action.");
        var stateAt=Math.Max(stateWriteAt,stateReadAt);
        if(stateAt>=0)
        {
            if(stateAt+1>=args.Length||!workshopTransition)throw new ArgumentException("Development state requires a slot and Workshop preparation.");
            workshopStateSlot=args[stateAt+1];workshopStateWrite=stateWriteAt>=0;workshopTourRequested=true;
            var workspace=Path.GetFullPath(Environment.CurrentDirectory);
            if(!File.Exists(Path.Combine(workspace,".github","workspace.instructions.md")))throw new InvalidOperationException("Explicit workspace launch directory required for development states.");
            workshopStateRoot=Path.Combine(workspace,"Ported Game","Saves","DevelopmentWorkshop675");
            Sys4WorkshopRecipe675.Admit(workshopStateRoot,workshopStateSlot);
            if(!workshopStateWrite)Sys4WorkshopRecipe675.Read(workshopStateRoot,workshopStateSlot);
        }
        if((workshopTransition||workshopTourRequested)&&(!townTransition||objectsMode!="mission-town"))throw new ArgumentException("Workshop preparation/tour requires the mission-town development route.");
        if(townTransition&&debugMap==null)throw new ArgumentException("Town transition requires an explicit debug Field Mode entry.");
        if(mapTransition&&!mapDirect&&(!townTransition||objectsMode!="mission-town"||workshopTourRequested))throw new ArgumentException("Map Mode tour requires separate mission-town entry, without Workshop tour/state actions.");
        if(mapDirect&&(objectsRequested||workshopTourRequested||workshopTransition||generatedLayerDirectory!=null||partySmokeRequested||missionRequested||infoRequested||controlsRequested||configRequested||saveRequested))throw new ArgumentException("Full Map entry requires an isolated debug profile without Field/Workshop drivers or generated layers.");
        appendsRequested=Array.IndexOf(args,"--canonical-appends")>=0||debugMap==Sys4CanonicalDebugFieldEntry.Variant.DungeonShina;
        // 669: generated debug field layer (Tools/DebugField/debugfield.py output): <dir>/Mods (DEBUGMAP override) and <dir>/Append/*.AAI.
        var layerAt=Array.IndexOf(args,"--canonical-debug-field-layer");
        if(layerAt>=0)
        {
            if(layerAt+1>=args.Length||debugMap!=Sys4CanonicalDebugFieldEntry.Variant.Dungeon)throw new ArgumentException("--canonical-debug-field-layer needs a directory and the Dungeon debug entry (--canonical-field-debug-map).");
            generatedLayerDirectory=Path.GetFullPath(args[layerAt+1]);appendsRequested=true;
            var generated=Sys4CanonicalDebugFieldEntry.ConfigureGenerated(generatedLayerDirectory);debugMap=Sys4CanonicalDebugFieldEntry.Variant.Generated;
            UnityEngine.Debug.Log("CANONICAL_DEBUG_FIELD_ENTRY generated labyrinth="+generated.Labyrinth+" floor="+generated.Floor);
        }
        if(workshopBaseGame&&(!workshopTransition||generatedLayerDirectory==null))throw new ArgumentException("Base-game Workshop profile requires Workshop preparation and a generated debug layer.");
        if(objectsRequested&&(autoPlayCategory>=0||debugInputRequested||generatedLayerDirectory==null||reportDirectory.Length==0&&Array.IndexOf(args,"--canonical-field-report")<0))throw new ArgumentException("The object tour requires the generated debug field layer, a report directory and no other debug map driver.");
        if(autoPlayCategory>=0&&(debugInputRequested||debugMap==null||reportDirectory.Length==0&&Array.IndexOf(args,"--canonical-field-report")<0))throw new ArgumentException("Automatic play requires the debug map entry, a report directory and no other debug map driver.");
        if(debugInputRequested&&(debugMap==null||reportDirectory.Length==0&&Array.IndexOf(args,"--canonical-field-report")<0))throw new ArgumentException("Debug map input diagnostic requires the debug map entry and a report directory.");
        // 669K: opt-in development frame journal (Sys4CanonicalFrameJournal); a fresh file inside the workspace artifact tree.
        // 669P: diagnostic exact-memo verification (every hit is recomputed and compared; fails closed on a difference).
        if(Array.IndexOf(args,"--canonical-verify-exact-caches")>=0){Sys4ExactWordMemo.Verify=true;Sys4PreparedRecordMatrixHost.VerifyCache=true;UnityEngine.Debug.Log("CANONICAL_EXACT_CACHE_VERIFY on");}
        // 669Q: host thread-pool minimum. Every live movie helper bridge keeps one pool thread busy (about 30-60 under FIELD and battle preparation) and Mono
        // injects new pool threads slowly, so later preparations queued for seconds (669Q: 0.6-1.6 s per FIELD source at the default minimum 12, ~0.11 s at 128;
        // the helper alone needs 45-110 ms). Host scheduling only: no VM, script, clock or presentation effect. Default 256; --canonical-threadpool-min overrides.
        var poolAt=Array.IndexOf(args,"--canonical-threadpool-min");
        {
            var minimum=256;
            if(poolAt>=0&&(poolAt+1>=args.Length||!int.TryParse(args[poolAt+1],out minimum)||minimum<1||minimum>1024))throw new ArgumentException("--canonical-threadpool-min needs 1..1024.");
            System.Threading.ThreadPool.GetMinThreads(out var oldWorkers,out var oldIo);System.Threading.ThreadPool.GetMaxThreads(out var maxWorkers,out var maxIo);
            // SetMinThreads refuses values above the runtime maxima (Mono rejected 256 in 669R), so each count is clamped to its maximum.
            var workers=Math.Min(Math.Max(minimum,oldWorkers),maxWorkers);var io=Math.Min(Math.Max(minimum,oldIo),maxIo);
            var applied=System.Threading.ThreadPool.SetMinThreads(workers,io);
            UnityEngine.Debug.Log("CANONICAL_THREADPOOL_MIN requested="+minimum+" workers="+workers+" io="+io+" applied="+applied+" previous="+oldWorkers+"/"+oldIo+" max="+maxWorkers+"/"+maxIo);
            if(!applied)throw new InvalidOperationException("Host thread-pool minimum was refused.");
        }
        var journalAt=Array.IndexOf(args,"--canonical-frame-journal");
        if(journalAt>=0){if(journalAt+1>=args.Length)throw new ArgumentException("--canonical-frame-journal needs a file path.");frameJournalPath=Path.GetFullPath(args[journalAt+1]);}
        var at=Array.IndexOf(args,"--canonical-field-report");
        if(at>=0){if(at+1>=args.Length)throw new ArgumentException("FIELD report directory required.");reportDirectory=Path.GetFullPath(args[at+1]);}
        if((reference||partySmokeRequested||missionRequested||infoRequested||controlsRequested||configRequested)&&reportDirectory.Length==0)throw new ArgumentException("Reference/menu diagnostics require a fresh report directory.");
        if(reference&&debugMap!=null)throw new ArgumentException("Reference observation follows the ordinary New Game route only.");
        if(reference&&(partySmokeRequested||missionRequested||infoRequested||controlsRequested||configRequested))throw new ArgumentException("Reference observation and menu smoke profiles are separate.");
        if(titleDevelopment&&(debugMap!=null||mapTransition||workshopTransition||reference||partySmokeRequested||missionRequested||infoRequested||controlsRequested||configRequested||saveRequested))throw new ArgumentException("Title development requires its own isolated entry profile.");
        Application.runInBackground=true;
        Sys4CanonicalFrontendSelection.Configure(Prepare);
        gameOverRequested=Array.IndexOf(args,"--canonical-field-debug-map-gameover")>=0;
        Sys4CanonicalDevelopmentRestarter.Pending=()=>restartPending;Sys4CanonicalDevelopmentRestarter.PrepareRestart=PrepareAfterEngineReset;
        var restarter=new GameObject("Canonical development restarter");UnityEngine.Object.DontDestroyOnLoad(restarter);restarter.AddComponent<Sys4CanonicalDevelopmentRestarter>();
    }
    private sealed class UnusedBgm:ISys4NativeBgmFadeBackend
    {
        private static Exception Denied()=>new InvalidOperationException("Development FIELD requires the shared native Sound owner.");
        public int ReadStoredBaseVolume()=>throw Denied();public bool IsPlaying()=>throw Denied();
        public void SetBaseAndPhysicalVolume(int x)=>throw Denied();public void StoreBaseVolume(int x)=>throw Denied();
        public void ApplyPhysicalVolume(int x)=>throw Denied();public void Start(int id,int mode)=>throw Denied();public void Stop()=>throw Denied();
    }
    // Opaque numeric diagnostic of the last unprepared ADV draw unit; no character content.
    private static string AdvUnprepared()
    {
        try
        {
            var text=client?.Prepared.Adv?.Text;
            return text==null||text.UnpreparedNode<0?"":" advUnpreparedNode="+text.UnpreparedNode+" unitBytes="+text.UnpreparedUnitBytes;
        }
        catch(InvalidOperationException){return "";}
    }
    private static IntPtr OwnedWindow()
    {
        using var process=Process.GetCurrentProcess();process.Refresh();var handle=process.MainWindowHandle;
        bool Owned(IntPtr candidate)=>candidate!=IntPtr.Zero&&GetWindowThreadProcessId(candidate,out var owner)!=0&&owner==(uint)process.Id;
        if(Owned(handle))return handle;
        // Process.MainWindowHandle excludes hidden batch windows. Read only
        // this process's thread windows; never inspect/focus another app.
        var candidates=new HashSet<IntPtr>();
        ThreadWindow visit=(candidate,_)=>{if(Owned(candidate)&&GetClientRect(candidate,out var rect)&&rect.right-rect.left==Screen.width&&rect.bottom-rect.top==Screen.height)candidates.Add(candidate);return true;};
        foreach(ProcessThread thread in process.Threads){using(thread)EnumThreadWindows((uint)thread.Id,visit,IntPtr.Zero);}
        if(candidates.Count==1)foreach(var candidate in candidates)return candidate;
        throw new InvalidOperationException("Canonical development requires one unambiguous process-owned player window; matching client areas="+candidates.Count);
    }
    private static Sys4CanonicalUnityActivation.Prepared Prepare()
    {
        if(sharedStartup767Requested&&(!titleDevelopment||!titleLoad750Requested))
            throw new InvalidOperationException("Shared startup767 diagnostic requires the guarded Title-load750 development route.");
        var root=WorkspaceContentRoot.Resolve(Application.dataPath,File.Exists);
        if(reportDirectory.Length!=0)
        {
            var allowed=Path.GetFullPath(Path.Combine(root,"../Tools/Artifacts/Frontend576"))+Path.DirectorySeparatorChar;
            if(!reportDirectory.StartsWith(allowed,StringComparison.OrdinalIgnoreCase)||Directory.Exists(reportDirectory))throw new InvalidOperationException("Fresh workspace FIELD report directory required.");
            Directory.CreateDirectory(reportDirectory);
        }
        if(frameJournalPath.Length!=0&&frameJournal==null)
        {
            var allowed=Path.GetFullPath(Path.Combine(root,"../Tools/Artifacts/Frontend576"))+Path.DirectorySeparatorChar;
            if(!frameJournalPath.StartsWith(allowed,StringComparison.OrdinalIgnoreCase)||File.Exists(frameJournalPath))throw new InvalidOperationException("Fresh workspace frame journal file required.");
            frameJournal=new Sys4CanonicalFrameJournal(frameJournalPath);
            Application.quitting+=()=>frameJournal?.Dispose(); // handoff may already have disposed the journal
            UnityEngine.Debug.Log("CANONICAL_FRAME_JOURNAL "+frameJournalPath);
        }
        // 667: a restart after engine reset reuses the window validated at first start (still owned by this process); discovery by client size can
        // fail once the diagnostic has hidden it.
        bool StillOwned(IntPtr w){using var self=Process.GetCurrentProcess();return w!=IntPtr.Zero&&GetWindowThreadProcessId(w,out var owner)!=0&&owner==(uint)self.Id;}
        var window=ownedWindow=engineResetRestart&&StillOwned(ownedWindow)?ownedWindow:OwnedWindow();device=new Sys4NativeDeviceInput(false,false);input=new Sys4CanonicalDevelopmentInput(device);
        Sys4CanonicalDeviceStack.QueryAhead964(); // the display answer is ready when the device is built
        var host=new Sys4CanonicalBootstrapClient.Host {
            // All explicit development entry recipes share the reachable menu
            // owners and recovered first-run device profile (Arena686 proof).
            // Route booleans below still control only authored input drivers.
            QueueAlpha201=File.ReadAllBytes(Path.Combine(root,"../Tools/Artifacts/CombatC3Animated/NativeQueueEffectPayload188Final/rcdata-201-1041.bin")),
            QueueBlur203=File.ReadAllBytes(Path.Combine(root,"../Tools/Artifacts/CombatC3Animated/NativeQueueEffectPayload188Final/rcdata-203-1041.bin")),
            DeviceInput=input,FallbackBgm=new UnusedBgm(),RangeHost=Sys4CanonicalSetupRange.Create,
            SoundWindow=window,MainThreadPrecision=Sys4NativePcmPrecision.Single24,
            Development=new Sys4CanonicalDevelopmentProfile(0,16,!reference,"Explicit paired constructor input0/pass16; shared reachable development menu preparation; authored route and unrecorded development clock; not native timing acceptance",recordInitializationObservations:false){DebugFieldScript=debugMap is {} v?Sys4CanonicalDebugFieldEntry.Of(v).Script:0,EngineResetRestart=engineResetRestart,DeferImages963=titleDevelopment&&!roomDevelopment689,PrepareTownTransition=true,PrepareMapTransition=true,PrepareWorkshopTransition=true,UseNativeType3=true,PrepareRoomOverview689=roomDevelopment689,PrepareAppendix691=appendixDevelopment691,PrepareGallery693=galleryDevelopment693,PrepareReplay696=replayDevelopment696,PrepareReplayPlayback698=replayPlayback698,SceneSafety964=sceneSafety964},
            OriginProvenance="Development paired constructor RNG input0; no transplanted game state",
            // 669L: battle-entry breakdown (BTL entry hook): music preparation runs before Starting; the movie wait follows it.
            BattleMoviesStarting=p=>battleEntryStarted=System.Diagnostics.Stopwatch.GetTimestamp(),
            BattleMoviesFinished=p=>{
                var movies=(System.Diagnostics.Stopwatch.GetTimestamp()-battleEntryStarted)*1000.0/System.Diagnostics.Stopwatch.Frequency;
                UnityEngine.Debug.Log("CANONICAL_BATTLE_ENTRY totalMs="+p.Milliseconds.ToString("F0")+" musicMs="+Math.Max(0,p.Milliseconds-movies).ToString("F0")+" queueMs="+movies.ToString("F0")
                    +" music="+client.SelectedBattleMusicId+":"+client.SelectedBattleMusicPreparation+(client.SelectedBattleMusicReused?"/reused":" miss=["+client.SelectedBattleMusicMiss+"]")+" sources="+p.Sources.Count+" preparedAhead="+p.PreparedAhead+" perSource="+string.Join(",",p.PerSource.Select(x=>x.Source.ResourceId+"@"+x.Source.Width+"x"+x.Source.Height+":"+x.Milliseconds.ToString("F0")+(x.Error==null?"":"!"))));},
            StageReached=name=>UnityEngine.Debug.Log("CANONICAL_SETUP_STAGE "+name+" elapsedMs="+elapsed.Elapsed.TotalMilliseconds.ToString("F0")+" sinceStartupMs="+(UnityEngine.Time.realtimeSinceStartupAsDouble*1000).ToString("F0")),
            InputProvenance="Authored route initialization then real local Unity player input; no global input",
            RangeProvenance="Shared setup range replaced by canonical native device range",
            OverlapStart966=titleDevelopment // the rest of the start is prepared behind the disclaimer, see Observe
        };
        var runtimeFiles817=Sys4CanonicalRuntimeFiles.LoadMovieVideo657(Path.Combine(Application.streamingAssetsPath,Sys4CanonicalRuntimeFiles.MovieVideo657Directory));runtimeFiles817.Configure(host);
        if(titleLoad739Requested)host.StoredSoundInput739=Sys4NativeSoundInput724.Read(Sys4NativeSettings710.Read(File.ReadAllBytes(Path.Combine(root,"Saves","NativeImport710","InputsA","SYS4REG.INI"))));
        var vfs=workshopBaseGame?Sys4CanonicalWorkshopProfile676.BaseGame(Path.Combine(root,"Original Game"),Path.Combine(root,"Mods"),Path.Combine(root,"Remaster"),GeneratedLayers()!)
            :appendsRequested?LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Original Game"),Path.Combine(root,"Mods"),Path.Combine(root,"Remaster"),GeneratedLayers())
            :new LegacyGameVfs(Path.Combine(root,"Original Game"),Path.Combine(root,"Mods"),Path.Combine(root,"Remaster"));
        UnityEngine.Debug.Log("CANONICAL_VFS "+vfs.LayerSummary+" mounted="+string.Join(",",vfs.MountedAppendNamespaces));
        if(request956!=null)OpenSaves956(root,vfs,host); // The own folder replaces the read-only import.
        else if(sharedStartup767Requested)
        {
            const int SharedImportBudget767=64*1024*1024; // Host allocation ceiling, not a native constant.
            var sharedRoot767=Path.Combine(root,"Saves","NativeImport710","InputsA","SAVE");
            var identity767=Sys4NativeGameAdmission711.FromIndex(vfs.Resolve("SYS4INI.BIN").ReadAllBytes());
            host.SharedStartup767=Sys4NativeSharedStartup767.Prepare(
                File.ReadAllBytes(Path.Combine(sharedRoot767,"SAVE.DAT")),File.ReadAllBytes(Path.Combine(sharedRoot767,"SAVE.BAK")),
                identity767.GameIdentity.Span,SharedImportBudget767,SharedImportBudget767,SharedImportBudget767);
        }
        oldTarget=Application.targetFrameRate;oldVsync=QualitySettings.vSyncCount;
        if(!reference){Application.targetFrameRate=-1;QualitySettings.vSyncCount=0;}
        elapsed.Restart();
        try{return PrepareOwned(vfs,host,runtimeFiles817);}catch{Application.targetFrameRate=oldTarget;QualitySettings.vSyncCount=oldVsync;throw;}
    }
    private static bool unitBattleMusicPrepared;
    private static string? generatedLayerDirectory;
    private static string frameJournalPath="";
    private static Sys4CanonicalFrameJournal? frameJournal;
    private static IReadOnlyList<VfsLayer>? GeneratedLayers()
    {
        if(generatedLayerDirectory==null)return null;
        var layers=Sys4CanonicalDebugFieldEntry.GeneratedLayers(generatedLayerDirectory,out var mount);
        UnityEngine.Debug.Log("CANONICAL_DEBUG_FIELD_LAYER "+generatedLayerDirectory+" namespace="+mount.Namespace+" entries="+mount.EntryCount);
        return layers;
    }
    private static Sys4CanonicalUnityActivation.Prepared PrepareOwned(IReadOnlyVfs vfs,Sys4CanonicalBootstrapClient.Host host,Sys4CanonicalRuntimeFiles runtimeFiles817)
    {
        prepared=Sys4CanonicalUnityBootstrap.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.FieldDevelopment,250000,int.MaxValue,
            ()=>input.Observe(handedOff&&!restoreStartupTest836?live!.Capture():staged),
            ()=>{frameJournal?.Dispose();frameJournal=null;save709?.Dispose();titleLoad736?.Dispose();titleExtra688?.Dispose();mapTour?.Dispose();workshopSkip?.Dispose();workshopCraft?.Dispose();workshopTour?.Dispose();debugInput?.Dispose();controls?.Dispose();saveDiagnostic?.Dispose();config?.Dispose();info?.Dispose();mission?.Dispose();partySmoke?.Dispose();controller?.Dispose();live?.Dispose();Application.targetFrameRate=oldTarget;QualitySettings.vSyncCount=oldVsync;},
            tick=>{
                if(client.Prepared.Core.Vm.EngineResetRequested&&tick.Trace.StopLabel=="native-engine-reset")
                {UnityEngine.Debug.Log("CANONICAL_ENGINE_RESET_REQUESTED script="+tick.Trace.ActiveScriptId+" offset="+tick.Trace.StopByteOffset.ToString("X")+" resets="+(engineResets+1)+" elapsedMs="+elapsed.Elapsed.TotalMilliseconds.ToString("F0"));if(objects!=null&&!objectsWritten){if(!objects.Completed)objects.Step(tick.Trace);/* 671K: the fixture judges a pending capture and names the outcome */objects.Events.Add("engine-reset requested script="+tick.Trace.ActiveScriptId);WriteEvents("objects-events.txt",objects.Events);objectsWritten=true;UnityEngine.Debug.Log("OBJECTS671_COMPLETE outcome="+(objects.Completed?objects.Outcome:"withdraw-reset")+" failures="+objects.Failures.Count);}Restart956(tick,client.Prepared.Core.Vm,false);restartPending=true;return;}
                throw new InvalidOperationException("Canonical development session stopped: "+tick.Status+" reason="+tick.Trace.StopReason+" script="+tick.Trace.ActiveScriptId+" opcode="+tick.Trace.StopOpcode.ToString("X")+" offset="+tick.Trace.StopByteOffset.ToString("X")+" label="+tick.Trace.StopLabel+AdvUnprepared()+" directProfile="+client.Prepared.Fonts.Session.HasCurrentTextProfile+" directFailure="+client.Prepared.Fonts.Session.CurrentTextDrawFailure);},
            Observe,()=>{
                if(handedOff)live!.Sample();
                else if(client.DevelopmentTiming!.IsInitializing)client.DevelopmentTiming.BeginInitializationPass(client.Game.CanonicalWorkPending,client.Prepared.Movies!.Runtime.HasPendingHostWork);
            },interactiveLifetime:true);
        try{
        client=(Sys4CanonicalBootstrapClient)prepared.Client;
        if(secondLoad932Requested)
            client.Prepared.Core.Vm.AttachExecutionCostProbe902(Sys4VmFrameCostProbe902.CurrentThread());
        // 966: the host's own work reads the whole prepared session: now, or as the last step behind the disclaimer.
        void Finish966()
        {
        if(request956!=null)RequireProfile956(host);
        else if(sharedStartup767Requested)
        {
            if(host.SharedStartup767==null||!client.Prepared.Core.Vm.NativeSharedStartupBound767)
                throw new InvalidOperationException("Fresh shared startup767 did not bind its canonical owner.");
            var direct768=client.Prepared.Direct??throw new InvalidOperationException("Shared startup768 requires the canonical direct-text owner.");
            if(direct768.SharedStringInputs768!=host.SharedStartup767.StringCount)
                throw new InvalidOperationException("Shared startup768 lost canonical string preparation inputs.");
            UnityEngine.Debug.Log("CANONICAL_SHARED_TEXT768 inputs="+direct768.SharedStringInputs768+" added="+direct768.SharedStringAdded768+
                " beforeFrames=True canonicalTextOwner=True guarded=True shippingLoad=False");
            UnityEngine.Debug.Log("CANONICAL_SHARED_STARTUP767 source="+host.SharedStartup767.Source+" sha256="+host.SharedStartup767.SourceSha256+
                " integers="+host.SharedStartup767.IntegerCount+" strings="+host.SharedStartup767.StringCount+
                " beforeRoot=True canonicalMaps=True backupRefreshPending="+host.SharedStartup767.RequiresBackupRefresh+" guarded=True shippingLoad=False");
        }
        //688: Title local control and its diagnostic share the same canonical
        //surface-creation key owner; manual selection must not depend on a fixture.
        if(titleDevelopment)client.Prepared.Creator.EnableOnDemandKind0(()=>client.Prepared.Keys.Next());
        if(townTour683=="arena-trace684")
        {
            client.Prepared.Device!.QueueHost.DiagnosticType3=(command,sample)=>
            {
                var vm=client.Prepared.Core.Vm;
                var active=vm.IsExecutingScript(client.Prepared.Closure[17524].Script)?17524:vm.IsExecutingScript(client.Prepared.Closure[17560].Script)?17560:0;
                if(active!=0)UnityEngine.Debug.Log("BLUR686 script="+active+" key="+command.Key+" target="+command.Target10+" clock="+client.Prepared.Core.Manager.ClockB56C+" start="+command.Start4+" delay="+command.Delay8+" duration="+command.DurationC+" length="+sample.Length+" complete="+sample.Complete);
            };
            var previous=new Dictionary<string,string>();
            client.Prepared.Host.DiagnosticDraw685=(id,source,argb,x,y,target)=>
            {
                var owner=client.Prepared.Core.Vm;var active=owner.IsExecutingScript(client.Prepared.Closure[17524].Script)?17524:owner.IsExecutingScript(client.Prepared.Closure[17560].Script)?17560:0;
                if(active==0)return;
                var key=active+":"+id+":"+target;var value=source+":"+argb.ToString("X8")+":"+x.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+":"+y.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
                if(previous.TryGetValue(key,out var old)&&old==value)return;previous[key]=value;
                var known=client.Prepared.Core.Registry.Surfaces.TryReadResourceIdentity(source,out var resource);
                UnityEngine.Debug.Log("DRAW685 script="+active+" record="+id+" target="+target+" sourceArgbXY="+value+" resource="+(known?resource.ToString():"unknown"));
            };
        }

        UnityEngine.Debug.Log("CANONICAL_SETUP_STAGE bootstrap-returned elapsedMs="+elapsed.Elapsed.TotalMilliseconds.ToString("F0"));
        // 663 listing-only Save/Load: SAVE17529 may run with a read-only 0x1A0 owner on the workspace save root.
        // The live input gate (Sys4CanonicalDevelopmentInput) passes only page tabs, cancel and right click inside
        // SAVE; this pre-effect guard is the hard backup for every save/load/slot/thumbnail operation and every
        // commit/confirm path (Doc/Game Systems/SaveScreenListing-Claude-2026-10-20.md).
        var vm=client.Prepared.Core.Vm;
        var field=client.Prepared.Closure[17735].Script;
        if(replayPreparation702)client.Prepared.ReplayPlayback698!.GuardedPreparation702=true;
        if(roomLiveClock701)vm.ManagedInstruction+=(script,i)=>{
            if(i.Opcode!=0x1F9||vm.ReplayActiveScript698 is not (17716 or 17717))return;
            var source701=vm.ReadReplayOperand698(i.Argument(0));var key701=unchecked((uint)vm.ReadReplayOperand698(i.Argument(2)));
            UnityEngine.Debug.Log("ROOM701_LOAD script="+vm.ReplayActiveScript698+" at="+i.ByteOffset.ToString("X")+" source="+source701+" key="+key701.ToString("X")+" cached="+client.Prepared.Cold.Loader!.HasVariant(source701,key701,false));
            client.Prepared.Cold.Loader.RequirePreparationHost(client.Prepared.Host);
            client.Prepared.Host.RequireInactivePreparation(client.Prepared.Raster);
            UnityEngine.Debug.Log("ROOM701_PREPARATION_SCOPE PASS source="+source701);
            var packed701=Sys4NativeImagePreparation701.Ensure(source701,vm.ReadReplayOperand698(i.Argument(2)),(source,key)=>client.Prepared.Cold.Loader.HasVariant(source,key,false),(source,key)=>client.Prepared.Gallery693!.PrepareOpaqueSource698(source,key));
            if(!client.Prepared.Cold.Loader.HasVariant(source701,packed701,false))throw new InvalidOperationException("Room701 normalized image variant missing");
            UnityEngine.Debug.Log("ROOM701_KEY source="+source701+" raw="+key701.ToString("X")+" packed="+packed701.ToString("X")+" guarded=True");
        };
        if(!client.Prepared.Closure.TryGetValue(17529,out var saveEntry))throw new InvalidOperationException("SAVE17529 is not in the prepared closure.");
        var save=Sys4CanonicalSaveListingGuard.ValidateSource(field,saveEntry);
        // Same workspace save root as TitleAssetResolver.ResolveWorkspaceSaveDirectory (the only writable root; read here only).
        var saveRoot734=Path.Combine(WorkspaceContentRoot.Resolve(Application.dataPath,File.Exists),"Saves");
        string listRoot956=OwnSlots956?Saves956.DirectoryPath:Path.Combine(saveRoot734,"NativeImport710","InputsA","SAVE");
        listing734=titleLoad734Requested?new Sys4NativeSaveMetadataListing734(listRoot956,Sys4NativeGameAdmission711.FromIndex(client.Inputs.CopySettings())):null;
        vm.AttachNativeSaveListing(listing734 is {} metadata734?metadata734:new Sys4NativeSaveListing(saveRoot734));
        if(titleLoad735Requested&&OwnSlots956)vm.AttachNativeSaveThumbnail735(Sys4CanonicalSaveCaller956.Thumbnails(client.Prepared,Saves956,client.Inputs.DrawMode,true)); // 974: this session saves too.
        else if(titleLoad735Requested)
        {
            var session735=client.Prepared;var sources735=session735.Core.Registry.Surfaces;
            var opaque735=new Sys4PreparedCachedImageLoader(sources735,session735.Host);
            var thumbnails735=new Sys4NativeSaveThumbnail735(Path.Combine(saveRoot734,"NativeImport710","InputsA","SAVE"),client.Inputs.DrawMode,sources735,opaque735);
            var payloads735=new Dictionary<(int,int),Sys4PreparedRecordRasterHost.PreparedSourcePayload>();
            thumbnails735.Prepare((token,header)=>{
                if(!payloads735.TryGetValue((header.Width,header.Height),out var payload))
                {
                    var pixels=new byte[checked(header.Width*header.Height*4)];for(int n=3;n<pixels.Length;n+=4)pixels[n]=255;
                    var key=session735.Keys.Next();var edge=Math.Max(header.Width,header.Height);
                    session735.Raster.PrepareSource(key,header.Width,header.Height,edge,pixels);
                    payload=session735.Host.PrepareSourcePayload(key,session735.Raster.PreparedSource(key),edge);
                    payloads735.Add((header.Width,header.Height),payload);
                }
                opaque735.PrepareQuarantined693(token,header.Width,header.Height,header.Sha256,payload);
            });
            if(!sceneSafety964)Sys4CanonicalSaveCaller956.ShowPictures959(thumbnails735,session735,opaque735,_=>Sys4NativeSaveThumbnail735.AnyPicture959); // With the filter: imported files have no proof.
            vm.AttachNativeSaveThumbnail735(thumbnails735);
            UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD735_PREPARED headers="+thumbnails735.PreparedHeaders+" bytes="+thumbnails735.HeaderBytesRead+" guarded=True");
        }
        input.EnableFieldGuard(vm,field); //736:Title can enter SAVE before FIELD arrival.
        input.EnableSaveListing(save);
        if(titleLoad736Requested||titleReject736Requested)
        {
            Sys4CanonicalLoadCaller736.Validate(save);
            Sys4CanonicalLoadCaller736.RequireSources(vfs);
            Sys4CanonicalLoadCaller736.ValidateConfirmation(client.Prepared.Closure[17466].Script);
            if(OwnSlots956){Sys4CanonicalSaveFresh974.Attach(client.Prepared,save,Saves956,input);Saves956.Ahead974.Watch(vm,save);} // A slot is inspected when its row is pressed.
            else if(originalSlot946 is not {} slot946)Sys4CanonicalLoadCaller736.RequireFixture(Path.Combine(saveRoot734,"NativeImport710","InputsA","SAVE"),RestoreSlot837);
            else
            {
                var inputs946=Path.Combine(saveRoot734,"NativeImport710","InputsA");
                admission946=Sys4CanonicalLoadAdmission946.Inspect(vfs,slot946,File.ReadAllBytes(Path.Combine(inputs946,"SAVE",Sys4NativeSaveListing.SlotFileName(slot946))),
                    File.ReadAllBytes(Path.Combine(inputs946,"SYS4REG.INI")));
                UnityEngine.Debug.Log("CANONICAL_LOAD946_INSPECTED slot="+admission946.Slot+" mode="+admission946.Mode+" day="+admission946.Day+
                    " datSha256="+admission946.DatSha+" iniSha256="+admission946.IniSha+" metadataOnly=True shippingLoad=False");
            }
            if(titleLoad736Requested&&!OwnSlots956)input.EnableGuardedLoadSelection736(vm,save,RestoreSlot837);
        }
        UnityEngine.Debug.Log("CANONICAL_SETUP_STAGE save-listing elapsedMs="+elapsed.Elapsed.TotalMilliseconds.ToString("F0"));
        // 664 development font selection: CONFIG2 font chooser (SELFONT17647) faces are prepared at selection time (user decision 2026-10-20).
        {
            var session=client.Prepared;
            if(session.Fonts==null||session.Direct==null||!client.Prepared.Closure.TryGetValue(Sys4CanonicalFontSelection.SelFont,out var selfont))
                throw new InvalidOperationException("Font selection requires the prepared font session, direct text and SELFONT17647.");
            fontSelection=new Sys4CanonicalFontSelection(vm,session.Fonts,session.Direct,session.Adv,selfont.Script)
                {Logged=e=>UnityEngine.Debug.Log("CANONICAL_FONT_SELECTION_EXTENSION "+e)};
        }
        UnityEngine.Debug.Log("CANONICAL_SETUP_STAGE font-selection elapsedMs="+elapsed.Elapsed.TotalMilliseconds.ToString("F0"));
        if(!field.TryGetInstruction(0x31528,out var publication)||publication.Opcode!=0x20C)
            throw new InvalidOperationException("Development FIELD publication source contract changed.");
        ahead966=titleLoad736Requested?()=>Sys4CanonicalLoadAhead965.TitleReady966(client.Prepared,client.Inputs.System4,vfs,LoadAheadWords966,client.JoinStartMusic964):null;
        int? titleLoad742OriginStart=null;
        int? titleLoad744FlushStart=null;
        int? titleLoad745PollStart=null;
        int? titleLoad746SortStart=null;
        bool loading974=false;Action<Sys4Script,Sys4Instruction> observe974=null!;observe974=(script,instruction)=>{
            // 974: a save in this session runs the same timed list (D3@80EC to D5@8138) before; the load's prelude is the last run of it.
            if(titleLoad739Requested&&ReferenceEquals(script,save)&&instruction.Opcode==0xd3&&instruction.ByteOffset==0x80ec)
                titleLoad742OriginStart=titleLoad744FlushStart=titleLoad745PollStart=titleLoad746SortStart=null;
            if(titleLoad739Requested&&ReferenceEquals(script,save)&&instruction.Opcode==0xd5&&instruction.ByteOffset==0x8138&&!titleLoad742OriginStart.HasValue)
            {
                titleLoad742OriginStart=vm.TimerState.TimedBranchOriginSamples742;
                titleLoad744FlushStart=vm.TimedBranchInputFlushCount744;
                titleLoad745PollStart=vm.TimedBranchManagerPollCount745;
                titleLoad746SortStart=vm.NativeTimedSortCount746;
            }
            if(titleLoad736Requested&&ReferenceEquals(script,save))
            {if(instruction.Opcode==0xd3)caller736D3++;else if(instruction.Opcode==0xd4)caller736D4++;else if(instruction.Opcode==0xd5)caller736D5++;}
            if(titleLoad735Requested&&ReferenceEquals(script,save)&&instruction.Opcode==0x20c)thumbnail735Publication=prepared.Presenter.Publication.PublishedFrames;
            if(ReferenceEquals(script,save)&&Sys4CanonicalSaveListingGuard.Forbidden(instruction))
            {
                if(titleLoad735Requested&&instruction.Opcode==0x1AF&&instruction.ByteOffset==0x6c5c&&vm.NativeSaveThumbnail735!=null)return;
                if(Sys4CanonicalSaveFresh974.Decided(vm,script,instruction))return;
                SelectOwnSlot956(vm);
                if(!loading974&&instruction.Opcode==0x1a1&&saves956?.LoadsFromStarted974(vm)==true)
                {
                    // A load that fails before its handover leaves the game as it is and tells the player.
                    loading974=true;
                    try{Saves956.LoadFromStarted974(script,instruction,ownSlot956,()=>observe974(script,instruction),()=>titleLoad742OriginStart=titleLoad744FlushStart=titleLoad745PollStart=titleLoad746SortStart=null);}
                    finally{loading974=false;}
                    return;
                }
                if(titleLoad736Requested&&Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,instruction,RestoreSlot837))return;
                if(titleLoad736Requested&&Sys4CanonicalLoadCaller736.ConfirmationCallAllowed(vm,instruction,RestoreSlot837))
                {Sys4CanonicalDeviceStack.PrepareNext971(client.Prepared);Sys4CanonicalLoadAhead965.Begin(client.Prepared,client.Inputs.System4,vfs,LoadAheadWords966,()=>ReadLoadAhead966(Path.Combine(saveRoot734,"NativeImport710","InputsA")));return;}
                if(titleLoad737Requested&&instruction.Opcode==0x1a1&&instruction.ByteOffset==0x2d28)
                {
                    var privateElapsed738=System.Diagnostics.Stopwatch.StartNew();
                    if(titleLoad739Requested)
                    {
                        var originSamples742=titleLoad742OriginStart.HasValue?vm.TimerState.TimedBranchOriginSamples742-titleLoad742OriginStart.Value:-1;
                        if(originSamples742!=1)throw new InvalidOperationException("Title load prelude must sample exactly one fresh D5origin.");
                        var flushes744=titleLoad744FlushStart.HasValue?vm.TimedBranchInputFlushCount744-titleLoad744FlushStart.Value:-1;
                        if(flushes744!=1||vm.NativeInputCallbacks==null||vm.NativeInputCallbacks.PendingMask!=0)
                            throw new InvalidOperationException("Title load prelude must flush canonical input once and reach its guarded caller with no pending action mask.");
                        UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD744_INPUT flushes="+flushes744+" pending="+vm.NativeInputCallbacks.PendingMask+" inputSlot="+vm.NativeInputSlot+" guarded=True shippingLoad=False");
                        var polls745=titleLoad745PollStart.HasValue?vm.TimedBranchManagerPollCount745-titleLoad745PollStart.Value:-1;
                        if(polls745<=0||polls745<vm.TextState.NativeField63984)
                            throw new InvalidOperationException("Title load prelude must poll native consuming input and fresh elapsed for each timed manager visit.");
                        UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD745_MANAGER polls="+polls745+" cursor="+vm.TextState.NativeField63984+" pending="+vm.NativeInputCallbacks.PendingMask+" guarded=True shippingLoad=False");
                        var sorts746=titleLoad746SortStart.HasValue?vm.NativeTimedSortCount746-titleLoad746SortStart.Value:-1;
                        if(sorts746!=1||vm.LastNativeTimedSortRows746!=vm.TextState.TimedBranches.Count)
                            throw new InvalidOperationException("Title load prelude requires its single canonical native timed-row sort.");
                        UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD746_SORT sorts="+sorts746+" rows="+vm.LastNativeTimedSortRows746+" profile=nativeInput guarded=True shippingLoad=False");
                        UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD742_CLOCK originSamplesDelta="+originSamples742+" observedPortTick="+vm.TimerState.LastTimedBranchOrigin742+" originalEpochKnown=False guarded=True shippingLoad=False");
                        Sys4NativeLoadSoundCoherence739.Require(vm,client.Sound!,host.StoredSoundInput739!);
                        UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD739_CALLER_COHERENT master="+client.Sound!.Protocol.Master530+" music="+client.Sound.Protocol.ReadBaseVolume(11)+" paired="+((Sys4NativeMusicBackends)client.Sound.Music).Null.ReadStoredBaseVolume()+" guarded=True shippingLoad=False");
                    }
                    const int PrivateLoadBudget737=64*1024*1024; // Diagnostic allocation ceiling, not a native constant.
                    var fixture737=Path.Combine(saveRoot734,"NativeImport710","InputsA");
                    var inputs956=ReadLoadInputs956(fixture737);
                    if(!originalSlot946.HasValue&&!OwnSlots956)Sys4CanonicalLoadCaller736.RequireFixture(Path.Combine(fixture737,"SAVE"),RestoreSlot837);
                    else if(admission946==null)throw new InvalidOperationException("Slot946 reached its load without a setup inspection.");
                    // Slot946 reads once: Prepare compares these same bytes with the setup inspection.
                    var private737=Sys4NativeLoadBoundary737.Prepare(vm,save,instruction,vfs,
                        inputs956.Dat,inputs956.Ini,PrivateLoadBudget737,PrivateLoadBudget737,
                        titleRestore790Requested?device:null,titleRestore790Requested?client.Prepared.Core.View:null,RestoreSlot837,admission946);
                    if(admission946!=null)
                        UnityEngine.Debug.Log("CANONICAL_LOAD946_ADMITTED slot="+admission946.Slot+" mode="+admission946.Mode+" day="+admission946.Day+
                            " datSha256="+admission946.DatSha+" iniSha256="+admission946.IniSha+" sourcesPinned=True beforePrivateDevices=True seMusicFurnitureIdsChecked=False shippingLoad=False");
                    if(titleLoad739Requested)
                    {
                        Sys4NativeLoadSoundCoherence739.RequirePrepared740(vm,client.Sound!,private737.Preparation);
                        UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD740_PREPARED_SOUND_COHERENT beforePrivateDevices=True guarded=True shippingLoad=False");
                    }
                    var candidate737=private737.Preparation.Candidate;
                    if(!candidate737.NativeSavedSharedBound762||
                        !vm.TryReadNativeSharedInteger762(0x4f1,out int callerPage762)||
                        !candidate737.TryReadNativeSharedInteger762(0x4f1,out int candidatePage762)||callerPage762!=candidatePage762||
                        candidate737.NativeSharedIntegerCount762!=vm.NativeSharedIntegerCount762||
                        candidate737.NativeSharedStringCount762!=vm.NativeSharedStringCount762)
                        throw new InvalidOperationException("Private load lost the authored current-data store or canonical shared-map ownership.");
                    UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD762_SHARED integers="+candidate737.NativeSharedIntegerCount762+" strings="+candidate737.NativeSharedStringCount762+" authoredPagePresent=True canonicalMapsBound=True nativePreservation=False guarded=True shippingLoad=False");
                    var history764=vm.NativeReadText764.Capture764(PrivateLoadBudget737);
                    if(!candidate737.NativeSavedReadTextBound764||!history764.Matches(candidate737.NativeReadText764)||
                        ReferenceEquals(vm.NativeReadText764,candidate737.NativeReadText764))
                        throw new InvalidOperationException("Private load lost canonical independent read-text ownership.");
                    UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD764_OWNERS readTextScripts="+history764.ScriptCount+" queue="+history764.QueueCount+" capacity="+history764.Capacity+
                        " primaryResources="+private737.Preparation.SavedResources764.PrimaryReloadCount+" secondaryResources="+private737.Preparation.SavedResources764.SecondaryReloadCount+
                        " canonicalReadText=True independent=True metadataOnly=True nativePreservation=False guarded=True shippingLoad=False");
                    if(!restoreStory888&&(restoreManual835||restoreInputTest835||restoreFailure835||Array.IndexOf(Environment.GetCommandLineArgs(),"--canonical-title-restore834-test")>=0))
                    {
                        if(!titleRestore790Requested)throw new InvalidOperationException("Verified handover requires the admitted actual Title caller.");
                        // 970: what every later load of this process needs as well; the Title's own owners retire with this load.
                        var hosts970=loadHost970=new LoadHost970(vfs,client.Inputs.CopySettings(),client.Inputs.DrawMode,runtimeFiles817,saveRoot734,host);
                        var second932=secondLoad932Requested||repeatedLoadUser933?new Sys4CanonicalSecondLoad932(reportDirectory,saveRoot734,ownedWindow,vfs,hosts970.CopySettings(),hosts970.DrawMode,runtimeFiles817,private737.Preparation,hosts970.Sound):null;
                        PrepareHandoff834(private737,()=>hosts970.Sound(private737.Preparation),runtimeFiles817,saveRoot734,vm,second932);
                        return;
                    }
                    Sys4NativeInitializationResult718 prefix737;
                    // Fresh private devices/SE/resources; never borrow the live
                    // Sound's backend, streams or channel buffers. No playback.
                    if(restoreStory888)
                    {
                        prefix737=ContinueStoryConstruction888(private737,()=>new Sys4CanonicalSoundHost(vfs,client.Inputs.CopySettings(),
                            host.CodecWorker,host.CodecWorkerSha256,host.CodecDll,IntPtr.Zero,true,true,
                            host.MainThreadPrecision!.Value,private737.Preparation.SoundInput,candidate737.AudioState.NativeSavedSeManager729),runtimeFiles817);
                    }
                    else if(Array.IndexOf(Environment.GetCommandLineArgs(),"--canonical-title-restore832-test")>=0)
                    {
                        if(!titleRestore790Requested)throw new InvalidOperationException("Owned restored diagnostic requires its admitted actual Title caller.");
                        prefix737=ContinueOwnedRestore832(private737,()=>new Sys4CanonicalSoundHost(vfs,client.Inputs.CopySettings(),
                            host.CodecWorker,host.CodecWorkerSha256,host.CodecDll,IntPtr.Zero,true,true,
                            host.MainThreadPrecision!.Value,private737.Preparation.SoundInput,candidate737.AudioState.NativeSavedSeManager729),runtimeFiles817);
                    }
                    else
                    {
                    try
                    {
                        using var sound737=new Sys4CanonicalSoundHost(vfs,client.Inputs.CopySettings(),
                            host.CodecWorker,host.CodecWorkerSha256,host.CodecDll,IntPtr.Zero,true,true,
                            host.MainThreadPrecision!.Value,private737.Preparation.SoundInput,candidate737.AudioState.NativeSavedSeManager729);
                        if(titleRestore790Requested)prefix737=ContinuePrivateRestore790(private737,sound737,runtimeFiles817);
                        else
                        {
                        using var graphics737=candidate737.CreateNativeSaveDevelopmentGraphics722(Sys4CanonicalDeviceStack.QueryParameters(),0);
                        if(titleLoad738Requested)
                        {
                            var stored738=private737.Preparation.PrepareStoredSound738(sound737,graphics737);
                            UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD738_SOUND master="+sound737.Protocol.Master530+" music="+sound737.Protocol.ReadBaseVolume(11)+" se="+sound737.Protocol.ReadBaseVolume(0)+" voice="+sound737.Protocol.ReadBaseVolume(12)+" seEnabled="+sound737.Se.Enabled414+" voiceEnabled="+candidate737.VoiceTextPlaybackState.NativeField14914+" storedWrites="+stored738.Settings.StoredWrites.Count+" settingsBound="+candidate737.AudioState.NativeSoundSettingsAttached738+" soundBound="+candidate737.AudioState.NativeSoundPlayingAttached+" guarded=True shippingLoad=False");
                        }
                        if(titleLoad750Requested)
                        {
                            int savedTrack750=candidate737.AudioState.BgmSoundId;
                            if(ReferenceEquals(sound737.Music,client.Sound!.Music)||ReferenceEquals(sound737.Pcm,client.Sound.Pcm))
                                throw new InvalidOperationException("Observed binding requires separate private music devices.");
                            int clockCalls750=0;
                            candidate737.BindObservedLoadCaller750(private737.CallerAudio,sound737.Music,
                                ()=>{clockCalls750++;throw new NotSupportedException("Observed source clock is not admitted for dispatch.");});
                            var observed750=candidate737.AudioState.CaptureNativeLoadCaller737();
                            if(clockCalls750!=0||observed750.Fade.DesiredTrack!=savedTrack750||
                                !candidate737.AudioState.ObservedLoadCallerBound750||
                                observed750.ControlFlags!=private737.CallerAudio.ControlFlags||
                                observed750.Timer.Origin!=private737.CallerAudio.Timer.Origin||
                                observed750.Timer.NextTick!=private737.CallerAudio.Timer.NextTick)
                                throw new InvalidOperationException("Observed caller binding changed its saved identity or sampled a clock.");
                            UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD750_OBSERVED savedTrack="+savedTrack750+" callerTrack="+private737.CallerAudio.Fade.DesiredTrack+" sameCanonicalOwners=True clockCalls=0 nativePreservation=False guarded=True shippingLoad=False");
                            var buffers753=private737.Preparation.BufferPlan753;
                            UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD753_BUFFERS sites="+buffers753.Copies.Length+" inlineBytes="+buffers753.InlineBytes+" graphicsBytes="+buffers753.GraphicsCopyBytes+" runtimeBankBytes="+buffers753.RuntimeBankBytes+" nativeHeapAliasesVerified=False guarded=True shippingLoad=False");
                        }
                        prefix737=private737.Preparation.RunAdmittedPrefix(sound737,graphics737,32,4096);
                        if(ReferenceEquals(sound737,client.Sound)||ReferenceEquals(sound737.Se,client.Sound!.Se)||
                            candidate737.FrameCount!=0||candidate737.AudioState.BgmPlayRequestCount!=0||
                            (candidate737.AudioState.NativeBgm!=null)!=titleLoad750Requested||
                            !candidate737.NativeSaveCandidateIncomplete712||prefix737.Executed!=12||
                            prefix737.Stop!=Sys4NativeInitializationStop718.UnadmittedAudio||prefix737.Opcode!=0xb7||prefix737.ByteOffset!=228)
                            throw new InvalidOperationException("Private load prefix exceeded its admitted ownership/frontier.");
                        }
                    }
                    catch(Sys4CanonicalSoundHost.ConstructionCleanupFailure failed737)
                    {
                        try{failed737.PartialOwner.Dispose();}catch(Exception cleanup737){throw new AggregateException(failed737,cleanup737);}
                        throw;
                    }
                    }
                    private737.RequireCallerUnchanged();
                    if(titleLoad738Requested)UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD738_PRIVATE_TOTAL ms="+privateElapsed738.Elapsed.TotalMilliseconds.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+" scope=PrivatePreparationSoundGraphicsPrefixRetirement notFullLoad=True");
                    var audio737=private737.CallerAudio;
                    UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD737_PRIVATE executed="+prefix737.Executed+" opcode="+prefix737.Opcode.ToString("X")+" byte="+prefix737.ByteOffset+" root="+private737.Preparation.RootScriptId+" sources="+private737.Preparation.Sources.Count+" callerFlags="+audio737.ControlFlags.ToString("X8")+" callerTrack="+audio737.Fade.DesiredTrack+" callerProgress="+audio737.Fade.Progress+" callerStep="+audio737.Fade.Step+" timerOrigin="+audio737.Timer.Origin+" timerDuration="+audio737.Timer.Duration+" timerNext="+audio737.Timer.NextTick+" callerUnchanged=True privateOwnersRetired=True guarded=True shippingLoad=False");
                }
                if(titleLoad736Requested)
                    UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD736_BOUNDARY opcode="+instruction.Opcode.ToString("X")+" byte="+instruction.ByteOffset.ToString("X")+" slot="+(vm.TryGetLocalInteger(0x13b,out int slot736)?slot736:int.MinValue)+" flags="+vm.NativeHostFlagsA5198.ToString("X8")+" bgm="+vm.AudioState.BgmSoundId+" progress="+vm.AudioState.BgmFadeProgress+" step="+vm.AudioState.BgmFadeStep+" D3="+caller736D3+" D4="+caller736D4+" D5="+caller736D5+" inputSlot="+vm.NativeInputSlot+" guarded=True shippingLoad=False");
                if(titleLoad734Requested)
                    UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD734_GUARDED_BOUNDARY opcode="+instruction.Opcode.ToString("X")+" byte="+instruction.ByteOffset.ToString("X")+" headerQueries="+listing734!.Queries+" headerBytes="+listing734.HeaderBytesRead+" hostFlags="+vm.NativeHostFlagsA5198.ToString("X8")+" bgmTrack="+vm.AudioState.BgmSoundId+" bgmProgress="+vm.AudioState.BgmFadeProgress+" bgmStep="+vm.AudioState.BgmFadeStep+" inputSlot="+vm.NativeInputSlot+" shippingLoad=False");
                throw new InvalidOperationException("Development SAVE listing guard failed closed before authored effects: opcode 0x"+instruction.Opcode.ToString("X")+" at 0x"+instruction.ByteOffset.ToString("X"));
            }
            if(ReferenceEquals(script,field)&&ReferenceEquals(instruction,publication)&&arrivalPublication>=0)
                fieldPublicationBefore=prepared.Presenter.Publication.PublishedFrames;
        };
        vm.ManagedInstruction+=observe974;
        if(debugMap is {} variant)
        {
            var entry=Sys4CanonicalDebugFieldEntry.Of(variant);
            if(!client.Prepared.Closure.TryGetValue(Sys4CanonicalDebugFieldEntry.Title,out var title)||!client.Prepared.Closure.TryGetValue(entry.Script,out var debugScript))
                throw new InvalidOperationException("Debug FIELD entry requires TITLE and the debug script in the prepared closure.");
            Sys4CanonicalDebugFieldEntry.ValidateSource(title,debugScript,variant);
        }
        controller=new CanonicalFieldInitialization642(client,device,snapshot=>staged=snapshot,!reference,debugMap);
        if(reportDirectory.Length!=0)
        {
            string N(double value)=>value.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
            var session=client.Prepared;
            using var timings=new StreamWriter(new FileStream(Path.Combine(reportDirectory,"preparation-timing.txt"),FileMode.CreateNew));
            timings.WriteLine("totalSetupMs="+N(elapsed.Elapsed.TotalMilliseconds));timings.WriteLine("fontClosureMs="+N(session.Fonts?.ClosureMilliseconds??0));
            timings.WriteLine("directPlannerMs="+N(session.Direct?.PlannerMilliseconds??0));timings.WriteLine("directPacketsMs="+N(session.Direct?.PacketsMilliseconds??0));
            timings.WriteLine("directProfilesMs="+N(session.Direct?.ProfilesMilliseconds??0));timings.WriteLine("directTotalMs="+N(session.Direct?.TotalMilliseconds??0));
            if(session.Direct is {} templatePlan)timings.WriteLine("directProfiles="+templatePlan.Profiles+" metrics="+templatePlan.Metrics+" templates="+templatePlan.NumericTemplates.Count+" strings="+templatePlan.Strings.Count+" signatures="+templatePlan.Signatures);
            if(session.Fonts is {} indexedFonts){var pool=indexedFonts.Session.Shared;timings.WriteLine("directPacketIndexQueries="+pool.PacketIndexQueries+" visits="+pool.PacketIndexVisits+" oracleVisits="+pool.PacketIndexOracleVisits+" verify="+Sys4PreparedNativeDirectTextState.DiagnosticVerifyPacketIndex);}
            timings.WriteLine("advSc0000Ms="+N(session.Adv?.Sc0000Milliseconds??0));
            timings.WriteLine("configImagesMs="+N(session.ConfigImagesMilliseconds)+" configReused="+(session.ConfigImages?.Reused??false)+" configPixels="+(session.ConfigImages?.Pixels??0));
            timings.WriteLine("saveImagesMs="+N(session.SaveImagesMilliseconds)+" saveReused="+(session.SaveImages?.Reused??false)+" savePixels="+(session.SaveImages?.Pixels??0));
            if(session.Adv is {} adv)timings.WriteLine("advPartyMs="+N(adv.PartyMilliseconds)+" partyShows="+adv.PartyShows+" partyRefused="+adv.PartyRefused+" partyRuby="+adv.PartyRuby+" partyRubyRefused="+adv.PartyRubyRefused+" partyNodes="+string.Join(",",adv.PartyNodes)+" packets="+adv.PartyPackets+" reasons="+string.Join(";",adv.PartyReasons));if(session.Direct is {} direct)timings.WriteLine("directInfoUnresolved="+string.Join(",",direct.Consumers.Where(c=>c.NumericId is >=17656 and <=17663 or 17528).Select(c=>c.NumericId+":"+c.Unresolved)));if(session.Direct is {} directConfig)timings.WriteLine("directConfigUnresolved="+string.Join(",",directConfig.Consumers.Where(c=>c.NumericId is >=17638 and <=17642 or 17530).Select(c=>c.NumericId+":"+c.Unresolved)));timings.WriteLine("infoImagesMs="+N(session.InfoImagesMilliseconds)+" infoPrepared="+(session.InfoImages?.Prepared??0)+" infoReused="+(session.InfoImages?.Reused??0)+" infoPixels="+(session.InfoImages?.Pixels??0)+" infoAppendUnprepared="+(session.InfoImages?.AppendUnprepared.Count??0));timings.WriteLine("preloadMs="+N(session.PreloadMilliseconds));
            timings.WriteLine("scope=Existing preparation counters; overlapping stages are not additive; no gameplay/frame performance acceptance.");
        }
        UnityEngine.Debug.Log("CANONICAL_FIELD_DEVELOPMENT_PREPARED setupMs="+elapsed.Elapsed.TotalMilliseconds);
        }
        // For a person the disclaimer lasts its authored time; automatic runs keep their speed. Same virtual clock and passes.
        if(titleDevelopment&&(request956?.Test==Sys4DevelopmentSaves956.Test.None||Array.IndexOf(Environment.GetCommandLineArgs(),RealTime966)>=0)&&!Application.isBatchMode)client.StartOverlap966.PassMilliseconds=16;
        opening966=0;client.StartSteps966.Last("development",Finish966);
        return prepared;
        }catch(Exception setup){
            try{prepared.Game.EndCanonicalSession();prepared.Presenter.Dispose();prepared.Client.Dispose();prepared.ReleaseBorrowed();}
            catch(Exception cleanup){throw new AggregateException("Development post-bootstrap setup failed; native dependencies retained.",setup,cleanup);}
            throw;
        }
    }
    // 666 0x086/0x087: the window's own cursor shows the active resource cursor (authored CUR pixels/hotspot) or the default cursor after 0x087.
    // Unity's per-application cursor only; no global cursor/input API.
    private static int presentedCursor;
    private static readonly Dictionary<int,Texture2D> cursorTextures=new();
    private static void PresentCursor()
    {
        var active=client.Prepared.Core.Vm.InputState.ActiveResourceCursor;
        if(active==presentedCursor)return;
        presentedCursor=active;
        if(active==0){Cursor.SetCursor(null,Vector2.zero,CursorMode.Auto);return;}
        if(!cursorTextures.TryGetValue(active,out var texture))
        {
            if(!client.Prepared.Cursors.TryGetValue(active,out var resource))throw new InvalidOperationException("Active resource cursor was not admitted: "+active);
            texture=new Texture2D(resource.Width,resource.Height,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            var flipped=new byte[resource.Rgba.Length];var row=resource.Width*4;
            for(var y=0;y<resource.Height;y++)Buffer.BlockCopy(resource.Rgba,y*row,flipped,(resource.Height-1-y)*row,row);
            texture.LoadRawTextureData(flipped);texture.Apply(false,false);cursorTextures[active]=texture;
        }
        var hot=client.Prepared.Cursors[active];
        Cursor.SetCursor(texture,new Vector2(hot.HotspotX,hot.HotspotY),CursorMode.Auto);
    }
    private static void HandOff(Sys4CanonicalUnityView view,Sys4Vm vm,Sys4TimerState timer)
    {
        vm.OpcodeAudit707?.Flush();
        device.CaptureMouseLevels(false,false,false);device.CaptureKeyboard(0,0);device.ConsumeEdges();vm.FlushNativeInput();
        controller.Dispose();live=new Sys4CanonicalUnityLiveInput(ownedWindow,device);
        input.AttachLive(live.DeviceInput,vm,client.Prepared.Closure[17735].Script);
        if(!roomClockDetached701)client.DevelopmentTiming!.CompleteInitialization(timer);client.Game.StopRecordingCanonicalDevelopmentInputs();
        handedOff=true;view.DevelopmentInitializing=false;
        Application.targetFrameRate=oldTarget;QualitySettings.vSyncCount=oldVsync;
    }
    // 667: the restarted session runs SYSTEM4 setup, INIT and TITLE without LOGO/OP; live input is handed over at TITLE's authored idle loop.
    private static void ObserveRestart(Sys4CanonicalUnityView view,Sys4VmTrace trace)
    {
        var vm=client.Prepared.Core.Vm;var timer=vm.TimerState;
        if(Sys4CanonicalMovieStack.IsBlockedHostPass(trace)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(trace))return;
        if(trace.ActiveScriptName is "LOGO.BIN" or "OP.BIN")throw new InvalidOperationException("Engine reset restart must not replay the opening (VM+5927C=0).");
        if(trace.ActiveScriptName!="TITLE.BIN"||!CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)||client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||
            !Sys4CanonicalDevelopmentTiming.CanObserveFieldBoundary(false,timer.HasYieldRequest,timer.NativeSleepPending,timer.NativeShortSleepPending)||vm.NativeHostCallbackActive)return;
        if(prepared.Presenter.CurrentFrame==null)return;
        if(reportDirectory.Length!=0)Capture(titleDevelopment?"title688":"engine-reset-title");
        HandOff(view,vm,timer);
        UnityEngine.Debug.Log(titleDevelopment?"CANONICAL_TITLE688_READY; real local input at TITLE; shipping Save/Load disabled":"CANONICAL_ENGINE_RESET_TITLE_READY resets="+engineResets+" elapsedMs="+elapsed.Elapsed.TotalMilliseconds.ToString("F0")+"; real local input at TITLE");
        LoadAhead966();
        if(room689?.AwaitingReturnReset==true&&!room689.Completed)
        {
            room689.CompleteTitleReset();if(reportDirectory.Length!=0)WriteEvents("room689-events.txt",room689.Events);
            UnityEngine.Debug.Log("CANONICAL_ROOM689_READY test="+roomTest689+"; authored Room Return reset to fresh TITLE; local input");
        }
    }
    private static Sys4CanonicalUnityActivation.Prepared PrepareAfterEngineReset()
    {
        engineResets++;restartPending=false;engineResetRestart=true;if(request956!=null)restoreStartupReady836=false;
        // Preserve every measured epoch; the previous journal was closed by
        // old-session retirement and must never be reopened/overwritten.
        if(frameJournalPath.Length!=0)frameJournalPath=Path.Combine(Path.GetDirectoryName(frameJournalPath)!,Path.GetFileNameWithoutExtension(frameJournalPath)+"-reset"+engineResets+".tsv");
        // Fresh session: no debug entry, diagnostics or carried state (native 0x009 clears every global bank).
        if(workshopBaseGame){workshopBaseGame=false;appendsRequested=false;}
        save709?.Dispose();save709=null;save709Requested=false;
        titleLoad734=null;listing734=null;thumbnail735Poll=false;thumbnail735Publication=-1;
        titleLoad736?.Dispose();titleLoad736=null;caller736D3=caller736D4=caller736D5=0;
        debugMap=null;townTransition=false;workshopTransition=false;workshopTourRequested=false;workshopTour=null;enhance705Requested=false;enhance705=null;enhance706Requested=false;enhance706=null;church707Requested=false;church707=null;workshopStateSlot=null;workshopStateWrite=false;workshopCraftRequested=false;workshopCraft=null;debugInputRequested=false;reference=false;partySmokeRequested=partyActionsRequested=missionRequested=infoRequested=controlsRequested=configRequested=saveRequested=false;
        mapTransition=mapDirect=mapTourRequested=shopTourRequested=false;mapTour=null;townTour683="";
        partySmoke=null;mission=null;info=null;controls=null;config=null;saveDiagnostic=null;debugInput=null;autoPlay=null;objects=null;objectsRequested=false;autoPlayCategory=-1;autoPlayWritten=false;fontSelection=null;live=null;
        handedOff=false;debugWritten=debugInputWritten=fieldMoviesLogged=false;loggedMovieWaits=0;loggedRowPreparations=0;loggedFieldBatches=0;arrivalPublication=-1;fieldPublicationBefore=-1;
        referenceWritten=partyEventsWritten=missionEventsWritten=infoEventsWritten=configEventsWritten=saveEventsWritten=false;staged=Sys4InputSnapshot.AvailableIdle;milestones.Clear();
        presentedCursor=0;foreach(var t in cursorTextures.Values)UnityEngine.Object.Destroy(t);cursorTextures.Clear();Cursor.SetCursor(null,Vector2.zero,CursorMode.Auto);
        if(reportDirectory.Length!=0)reportDirectory=reportDirectory+"-reset"+engineResets;
        return Prepare();
    }
    private static void Capture(string label)
    {
        var frame=prepared.Presenter.CurrentFrame??throw new InvalidOperationException("Menu capture requires complete owned frame.");
        using var file=new FileStream(Path.Combine(reportDirectory,label+".png"),FileMode.CreateNew);var bytes=frame.EncodeToPNG();file.Write(bytes,0,bytes.Length);
        // 669G: native record words at the same point (record ids and their 185 raw words in hex; no pixels or text).
        using var layers=new StreamWriter(new FileStream(Path.Combine(reportDirectory,label+"-records.tsv"),FileMode.CreateNew));
        var registry=client.Prepared.Core.Registry;var words=new uint[185];
        for(var k=0;k<registry.Count;k++)
        {
            var id=registry.IdAt(k);registry.RequireExisting(id).CopyWordsTo(words);
            layers.WriteLine(id+"	"+string.Join(" ",words.Select(w=>w.ToString("X"))));
        }
    }
    private static void WriteEvents(string name,IEnumerable<string> events)
    {using var file=new StreamWriter(new FileStream(Path.Combine(reportDirectory,name),FileMode.CreateNew));foreach(var item in events)file.WriteLine(item);}
    private static double opening966; // start of the process to the first picture, milliseconds; below 0: reported
    // 966: false while the session is not complete; then nothing else may look at it.
    private static bool ObserveStart966(Sys4CanonicalUnityView view)
    {
        var overlap=client.StartOverlap966;double now=UnityEngine.Time.realtimeSinceStartupAsDouble*1000;
        if(opening966==0){opening966=now;view.ShowOpening966=true;view.HoldStart966=()=>overlap.Early()||overlap.Hold(30);UnityEngine.Debug.Log("CANONICAL_START966 firstPictureMs="+now.ToString("F0"));}
        if(overlap.Pending)return false;
        if(opening966>0&&overlap.WaitEnded)
        {
            UnityEngine.Debug.Log("CANONICAL_START966 firstPictureMs="+opening966.ToString("F0")+" waitPasses="+overlap.Passes+" waitEndMs="+(now-overlap.HeldMilliseconds).ToString("F0")+" heldMs="+overlap.HeldMilliseconds.ToString("F0")+
                " lastStepPass="+overlap.FinishedDuringPass+" steps "+client.StartSteps966.Report());
            opening966=-1;view.HoldStart966=null;
        }
        return true;
    }
    private static void Observe(Sys4CanonicalUnityView view)
    {
        view.DevelopmentInitializing=!handedOff;
        if(view.LastUpdateFailed||!view.LastTick.HasValue)throw new InvalidOperationException("Canonical development Update failed.");
        if(frameJournal!=null){var jvm=client.Prepared.Core.Vm;frameJournal.Record(view.LastUpdateMilliseconds,view.LastVmMilliseconds,view.LastFrameMilliseconds,view.LastFrameGate!=null,view.LastTick.Value.Status.ToString(),view.LastTick.Value.Trace,handedOff,view.LastFrameGate,jvm.NativeHostFlagsA5198,jvm.NativeHostField635D8,jvm.SceneControlState.NativeField9D73C,view.LastHostPasses);}
        if(titleDevelopment&&!engineResetRestart&&!handedOff&&!ObserveStart966(view))return;
        if(CommitHandoff834(view))return;
        if(ObserveManualStartup836(view))return;
        PresentCursor();
        if(client.Prepared.FieldMovieBatches.Count>loggedFieldBatches)
        {
            System.Threading.ThreadPool.GetAvailableThreads(out var freeWorkers,out var freeIo);System.Threading.ThreadPool.GetMaxThreads(out var maxWorkers,out var maxIo);
            System.Threading.ThreadPool.GetMinThreads(out var minWorkers,out _);
            UnityEngine.Debug.Log("CANONICAL_FIELD_MOVIE_BATCH "+string.Join(" ",client.Prepared.FieldMovieBatches.Skip(loggedFieldBatches))+" busyWorkers="+(maxWorkers-freeWorkers)+" busyIo="+(maxIo-freeIo)+" minWorkers="+minWorkers);
            loggedFieldBatches=client.Prepared.FieldMovieBatches.Count;
        }
        if(handedOff)
        {
            if(client.Prepared.FieldMovies!=null&&client.Prepared.PumpFieldMoviePreparation()&&!fieldMoviesLogged)
            {fieldMoviesLogged=true;UnityEngine.Debug.Log("CANONICAL_FIELD_MOVIES_READY sources="+client.Prepared.FieldMovies.Sources.Count+" ms="+client.Prepared.FieldMoviesMilliseconds.ToString("F0")+" elapsedMs="+elapsed.Elapsed.TotalMilliseconds.ToString("F0")+" afterHandoff=true");}
            var waits=client.Prepared.Movies!.Runtime.DevelopmentLoadWaits;
            if(waits.Count>loggedMovieWaits){UnityEngine.Debug.Log("CANONICAL_FIELD_MOVIE_FIRST_USE_WAIT "+string.Join(",",waits.Skip(loggedMovieWaits)));loggedMovieWaits=waits.Count;}
            var rowsPrepared=client.Prepared.Movies.RowPreparations;
            for(;loggedRowPreparations<rowsPrepared.Count;loggedRowPreparations++)
            {var r=rowsPrepared[loggedRowPreparations];UnityEngine.Debug.Log("CANONICAL_BATTLE_LOAD_WAIT site="+(r.EntryOffset<0?"btaninit-row":"cutin@"+r.EntryOffset.ToString("X"))+" ms="+r.Milliseconds.ToString("F0")+" sources="+r.Sources.Count+" preparedAhead="+r.PreparedAhead+" perSource="+string.Join(",",r.PerSource.Select(x=>x.Source.ResourceId+":"+x.Milliseconds.ToString("F0"))));}
        }
        var tick=view.LastTick.Value;var trace=tick.Trace;
        if(roomLiveClock701&&!roomClockDetached701&&trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052))
        {
            var owner=client.Prepared.Core.Vm;var timing=owner.TimerState;
            if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||owner.NativeHostCallbackActive||!Sys4CanonicalDevelopmentTiming.CanObserveFieldBoundary(false,timing.HasYieldRequest,timing.NativeSleepPending,timing.NativeShortSleepPending))return;
            client.DevelopmentTiming!.CompleteInitialization(timing);client.Game.StopRecordingCanonicalDevelopmentInputs();view.DevelopmentInitializing=false;roomClockDetached701=true;
            UnityEngine.Debug.Log("ROOM701_LIVE_CLOCK detached; staged input through existing production admission; output quarantine retained");
        }
        if(roomLiveClock701&&trace.ActiveScriptId==17739&&trace.StopByteOffset==0x197C&&++roomTransitionSamples701%128==1)
        {
            var owner=client.Prepared.Core.Vm;var transition=owner.NativeTargetTransition!;var deadline701=transition.Timer;
            UnityEngine.Debug.Log("ROOM701_TRANSITION samples="+roomTransitionSamples701+" mode="+transition.Mode1FBC+" alpha="+transition.Alpha1FB8+" step="+transition.Step2028+" frames="+transition.FrameCount+" flags="+owner.NativeHostFlagsA5198.ToString("X")+" origin="+deadline701.Origin+" duration="+deadline701.Duration+" next="+deadline701.NextTick+" elapsed="+deadline701.Elapsed+" late="+deadline701.Lateness+" disabled="+deadline701.Disabled);
        }
        if(galleryDevelopment693&&client.Prepared.Gallery693 is {} galleryGuard693&&!galleryGuard693.LivePrepared&&trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)&&!client.Game.CanonicalWorkPending&&!client.Prepared.Movies!.Runtime.HasPendingHostWork)
        {
            var began693=System.Diagnostics.Stopwatch.GetTimestamp();galleryGuard693.CompleteAtTitle();
            UnityEngine.Debug.Log("GALLERY693_LIVE_PREPARED full="+galleryGuard693.ProtectedFullCount+" thumbnail="+galleryGuard693.ProtectedThumbnailCount+" headers="+galleryGuard693.ThumbnailHeaders+" headerBytes="+galleryGuard693.HeaderBytes+" newSafeSources="+galleryGuard693.LiveSafeSources+" elapsedMs="+((System.Diagnostics.Stopwatch.GetTimestamp()-began693)*1000.0/System.Diagnostics.Stopwatch.Frequency));
        }
        if(trace.ActiveScriptName=="FIELD.BIN"){client.ServiceBattleMusicReplenish();if(++fieldMusicPasses%30==0)client.ServiceFieldMusicSpare();}
        if(!unitBattleMusicPrepared&&trace.ActiveScriptName=="FIELD.BIN"){unitBattleMusicPrepared=true;UnityEngine.Debug.Log("CANONICAL_UNIT_BATTLE_MUSIC ids="+string.Join(",",client.PrepareUnitBattleMusic()));}
        if(handedOff)return;
        if(engineResetRestart){ObserveRestart(view,trace);return;}
        if(roomTest689=="replayentry"&&!replayPlayback698)throw new InvalidOperationException("Replay entry diagnostic requires producer quarantine");
        if(roomTest689=="replayentry"&&(replay698!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(replay698==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");replay698=new CanonicalReplay698(client,s=>staged=s,()=>prepared.Presenter.Publication.PublishedFrames,device,message=>UnityEngine.Debug.Log(message));}
            replay698.Observe(trace);
            if(replay698.Completed){if(reportDirectory.Length!=0)WriteEvents("replay698-events.txt",replay698.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_REPLAY698_READY; local ROOM input; no protected exports");}
            return;
        }
        if(roomTest689=="replayrepeat"&&!replayPlayback698)throw new InvalidOperationException("Replay entry diagnostic requires producer quarantine");
        if(roomTest689=="replayrepeat"&&(replay699!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(replay699==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");replay699=new CanonicalReplay699(client,s=>staged=s,()=>prepared.Presenter.Publication.PublishedFrames,device,message=>UnityEngine.Debug.Log(message));}
            replay699.Observe(trace);
            if(replay699.Completed){if(reportDirectory.Length!=0)WriteEvents("replay699-events.txt",replay699.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_REPLAY699_READY; local ROOM input; no protected exports");}
            return;
        }
        if(roomTest689=="replaybatch703"&&!replayPlayback698)throw new InvalidOperationException("Replay entry diagnostic requires producer quarantine");
        if(roomTest689=="replaybatch703"&&(replay703!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(replay703==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");replay703=new CanonicalReplay703(client,s=>staged=s,()=>prepared.Presenter.Publication.PublishedFrames,device,message=>UnityEngine.Debug.Log(message));}
            replay703.Observe(trace);
            if(replay703.Completed){if(reportDirectory.Length!=0)WriteEvents("replay703-events.txt",replay703.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_REPLAY703_READY; local ROOM input; no protected exports");}
            return;
        }
        if(roomTest689=="replaycatalog704"&&!replayPlayback698)throw new InvalidOperationException("Replay entry diagnostic requires producer quarantine");
        if(roomTest689=="replaycatalog704"&&(replay704!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(replay704==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");replay704=new CanonicalReplay704(client,s=>staged=s,()=>prepared.Presenter.Publication.PublishedFrames,device,message=>UnityEngine.Debug.Log(message));}
            replay704.Observe(trace);
            if(replay704.Completed){if(reportDirectory.Length!=0)WriteEvents("replay704-events.txt",replay704.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_REPLAY704_READY; local ROOM input; no protected exports");}
            return;
        }
        if((roomTest689=="replayshell"||roomTest689=="replaynavigation")&&!replayDevelopment696)throw new InvalidOperationException("Replay diagnostic requires guarded profile");
        if(roomTest689=="replaynavigation"&&(replay697!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(replay697==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");replay697=new CanonicalReplay697(client,s=>staged=s,()=>prepared.Presenter.Publication.PublishedFrames,device,message=>UnityEngine.Debug.Log(message));}
            replay697.Observe(trace);
            if(replay697.Completed){if(reportDirectory.Length!=0)WriteEvents("replay697-events.txt",replay697.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_REPLAY697_READY; local ROOM input; no protected exports");}
            return;
        }
        if(roomTest689=="replayshell"&&(replay696!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(replay696==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");replay696=new CanonicalReplay696(client,s=>staged=s,()=>prepared.Presenter.Publication.PublishedFrames,message=>UnityEngine.Debug.Log(message));}
            replay696.Observe(trace);
            if(replay696.Completed){if(reportDirectory.Length!=0)WriteEvents("replay696-events.txt",replay696.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_REPLAY696_READY; local ROOM input; no protected exports");}
            return;
        }
        if((roomTest689 is "gallerynavigation" or "galleryclothing704")&&(gallery695!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(gallery695==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");gallery695=new CanonicalGallery695(client,s=>staged=s,()=>prepared.Presenter.Publication.PublishedFrames,device,message=>UnityEngine.Debug.Log(message),roomTest689=="galleryclothing704");}
            gallery695.Observe(trace);
            if(gallery695.Completed){if(reportDirectory.Length!=0)WriteEvents("gallery695-events.txt",gallery695.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_GALLERY695_READY; local ROOM input; no protected exports");}
            return;
        }
        if(roomTest689=="galleryviewer"&&(gallery694!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(gallery694==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");gallery694=new CanonicalGallery694(client,s=>staged=s,()=>prepared.Presenter.Publication.PublishedFrames,device,message=>UnityEngine.Debug.Log(message));}
            gallery694.Observe(trace);
            if(gallery694.Completed){if(reportDirectory.Length!=0)WriteEvents("gallery694-events.txt",gallery694.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_GALLERY694_READY; local ROOM input; no protected exports");}
            return;
        }
        if(roomTest689=="gallery"&&(gallery693!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(gallery693==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");gallery693=new CanonicalGallery693(client,s=>staged=s,()=>prepared.Presenter.Publication.PublishedFrames,message=>UnityEngine.Debug.Log(message));}
            gallery693.Observe(trace);
            if(gallery693.Completed){if(reportDirectory.Length!=0)WriteEvents("gallery693-events.txt",gallery693.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_GALLERY693_READY; local ROOM input; no protected exports");}
            return;
        }
        if(roomTest689=="appendixtour"&&(appendix692!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(appendix692==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");appendix692=new CanonicalAppendix692(client,s=>staged=s,device,message=>UnityEngine.Debug.Log(message));}
            appendix692.Observe(trace);
            if(appendix692.Completed){if(reportDirectory.Length!=0)WriteEvents("appendix692-events.txt",appendix692.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_APPENDIX692_READY; local ROOM input; no protected exports");}
            return;
        }
        if(roomTest689=="appendix"&&(appendix691!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(appendix691==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");appendix691=new CanonicalAppendix691(client,s=>staged=s,message=>UnityEngine.Debug.Log(message));}
            appendix691.Observe(trace);
            if(appendix691.Completed){if(reportDirectory.Length!=0)WriteEvents("appendix691-events.txt",appendix691.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_APPENDIX691_READY; local ROOM input; no protected exports");}
            return;
        }
        if(roomTest689.Length!=0&&(room689!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(room689==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");room689=new CanonicalRoom689(client,s=>staged=s,roomTest689=="music",message=>UnityEngine.Debug.Log(message));}
            room689.Observe(trace);
            if(room689.Completed){if(reportDirectory.Length!=0)WriteEvents("room689-events.txt",room689.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_ROOM689_READY test="+roomTest689+"; local input; collection/Appendix guards unchanged");}
            return;
        }
        if(restoreManual835&&titleDevelopment&&titleLoad734Requested)
        {
            if(trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052))ObserveRestart(view,trace);
            // The startup controller owns the established LOGO/OP modal
            // cancellation. Manual selection starts only after visible TITLE;
            // returning here without servicing startup strands its modal wait.
            else if(!restoreStartupLegacy836)controller.Observe(trace);
            return;
        }
        if(titleDevelopment&&titleLoad734Requested&&(titleLoad734!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(titleLoad734==null)
            {
                if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;
                titleLoad734=new CanonicalTitleLoad734(client,snapshot=>staged=snapshot);
                if(titleLoad736Requested||titleReject736Requested)titleLoad736=new CanonicalTitleLoad736(client.Prepared.Core.Vm,input,snapshot=>staged=snapshot,titleReject736Requested,message=>UnityEngine.Debug.Log(message));
            }
            titleLoad734.Observe(trace);
            if(titleLoad735Requested&&!thumbnail735Poll&&trace.ActiveScriptName=="SAVE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,0xb0c)&&thumbnail735Publication>=0&&prepared.Presenter.Publication.PublishedFrames>thumbnail735Publication&&client.Prepared.Core.Vm.NativeSaveThumbnail735 is {Loads:>0} thumbs735)
            {
                thumbnail735Poll=true;
                UnityEngine.Debug.Log("CANONICAL_TITLE_LOAD735_POLL loads="+thumbs735.Loads+" queries="+thumbs735.Queries+" headerBytes="+thumbs735.HeaderBytesRead+" headers="+listing734!.Queries+" hostFlags="+client.Prepared.Core.Vm.NativeHostFlagsA5198.ToString("X8")+" guarded=True shippingLoad=False");
            }
            titleLoad736?.Observe(trace,thumbnail735Poll);
            return;
        }
        if(titleDevelopment&&(titleExtra688!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(!titleExtra688Requested){ObserveRestart(view,trace);return;}
            if(titleExtra688==null)
            {
                if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;
                if(reportDirectory.Length!=0)Capture("title688");
                titleExtra688=new CanonicalTitle688(client,snapshot=>staged=snapshot);
            }
            titleExtra688.Observe(trace);
            if(titleExtra688.Completed)
            {
                // Opaque scene wait only: never capture/read scene pixels or log text/voices.
                HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);
                UnityEngine.Debug.Log("CANONICAL_EXTRA688_BOUNDARY_READY scenario=2800; opaque wait, no scene capture; local input");
            }
            return;
        }
        controller.Observe(trace);
        if(trace.ActiveScriptName is {} active&&milestones.Add(active=="TITLE.BIN"||active=="FIELD.BIN"||active=="LOGO.BIN"||active=="OP.BIN"?active:""))
            if(active is "TITLE.BIN" or "FIELD.BIN" or "LOGO.BIN" or "OP.BIN")UnityEngine.Debug.Log("CANONICAL_ROUTE_MILESTONE first-"+active+" elapsedMs="+elapsed.Elapsed.TotalMilliseconds.ToString("F0"));
        // 666: start/pump FIELD movie preparation only after the opening (TITLE reached), never during the LOGO/OP modal Run.
        if(client.Prepared.FieldMovies!=null&&(client.Prepared.FieldMoviesStarted||trace.ActiveScriptName=="TITLE.BIN"))client.Prepared.PumpFieldMoviePreparation();
        if(partySmoke!=null&&!partySmoke.Completed)partySmoke.Step(trace);
        else if(mission!=null&&!mission.Completed)mission.Step(trace);
        else if(info!=null&&!info.Completed)info.Step(trace);
        else if(config!=null&&!config.Completed)config.Step(trace);
        else if(saveDiagnostic!=null&&!saveDiagnostic.Completed)saveDiagnostic.Step(trace);
        else if(controls!=null&&!controls.Completed)controls.Step(trace);
        else if(mapTour!=null&&!mapTour.Completed)
        {
            mapTour.Step(trace);
            if(mapTour.Completed){WriteEvents("map681-events.txt",mapTour.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);if(frameJournal!=null&&townTour683!="arena-trace684"){frameJournal.Dispose();frameJournal=null;}UnityEngine.Debug.Log(townTour683.Length!=0?"CANONICAL_TOWN683_READY; authored menu tour; local input; shipping Save/Load disabled":shopTourRequested?"CANONICAL_SHOP682_READY; authored Church Shop entry/cancel/Town return; local input; shipping Save/Load disabled":mapDirect?"CANONICAL_MAP681_RETURN_READY; authored Full Map entry/Town return; local input; shipping Save/Load disabled":"CANONICAL_MAP681_READY; authored entry/Town return/reentry; local input; shipping Save/Load disabled");}
        }
        else if(church707!=null&&!church707.Completed)
        {
            church707.Step(trace);if(church707.Completed){WriteEvents("church707-events.txt",church707.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_CHURCH707_READY; Workshop Enhance/Town/Church repeat Shop route; shipping saves disabled");return;}
        }
        else if(enhance706!=null&&!enhance706.Completed)
        {
            enhance706.Step(trace);
            if(enhance706.Completed){WriteEvents("enhance706-events.txt",enhance706.Events);if(church707Requested){var reveal707=new CanonicalDevelopmentReveal651(down=>device.QueueMouseMessage(0,down));var messages707=new CanonicalMessageInput586(down=>device.QueueMouseMessage(0,down));church707=new CanonicalChurch707(client.Prepared.Core.Vm,snapshot=>staged=snapshot,Capture,pass=>{var owner=client.Prepared.Core.Vm;if(owner.NativeAdvText is Sys4NativeAdvText adv)reveal707.Observe(pass.StopLabel,pass.StopOpcode,adv.TimedShowCount,adv.Native59394,owner.NativeHostFlagsA5198,device.MouseBinding(0));messages707.Observe(pass);});church707.Logged=e=>UnityEngine.Debug.Log(e);return;}HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_ENHANCE706_READY; native Enhance interaction batch; local input; shipping Save/Load disabled");return;}
        }
        else if(enhance705!=null&&!enhance705.Completed)
        {
            enhance705.Step(trace);
            if(enhance705.Completed){WriteEvents("enhance705-events.txt",enhance705.Events);if(enhance706Requested){var reveal706=new CanonicalDevelopmentReveal651(down=>device.QueueMouseMessage(0,down));var messages706=new CanonicalMessageInput586(down=>device.QueueMouseMessage(0,down));enhance706=new CanonicalEnhance706(client.Prepared.Core.Vm,snapshot=>staged=snapshot,Capture,()=>prepared.Presenter.Publication.PublishedFrames,script=>client.Inputs.Scripts.Find(script)?.Identity.LogicalId??"",pass=>{var owner=client.Prepared.Core.Vm;if(owner.NativeAdvText is Sys4NativeAdvText adv)reveal706.Observe(pass.StopLabel,pass.StopOpcode,adv.TimedShowCount,adv.Native59394,owner.NativeHostFlagsA5198,device.MouseBinding(0));messages706.Observe(pass);});enhance706.Logged=e=>UnityEngine.Debug.Log(e);enhance706.Begin(trace);return;}HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_ENHANCE705_READY; native Workshop Enhance board; local input; shipping Save/Load disabled");return;}
        }
        else if(save709!=null&&!save709.Completed)
        {
            save709.Step(trace);
            if(save709.Completed){WriteEvents("save709-events.txt",save709.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_SAVE709_READY; Workshop Save/Load listing, all pages and protected operations denied; local input; shipping Save/Load disabled");return;}
        }
        else if(workshopCraft!=null&&!workshopCraft.Completed)
        {
            workshopCraft.Step(trace);
            if(workshopCraft.Completed)
            {
                if(visualNovel679Requested)
                {
                    if(visualNovel679?.Completed!=true)throw new InvalidOperationException("VN679 route returned before control proof completed");
                    WriteEvents("visual-novel679-events.txt",visualNovel679.Events);
                }
                if(workshopSkipRequested)
                {
                    if(workshopSkip?.Completed!=true)throw new InvalidOperationException("Skip678 route returned without completing native button/held-input proof");
                    WriteEvents("workshop678-skip-events.txt",workshopSkip.Events);
                }
                WriteEvents("workshop676-events.txt",workshopCraft.Events);
                HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);Capture("workshop676-ready");
                if(frameJournal!=null){frameJournal.Dispose();frameJournal=null;}
                UnityEngine.Debug.Log("CANONICAL_WORKSHOP676_READY; Workshop/Sale/Synthesis/cancel; local input; shipping Save/Load disabled");return;
            }
        }
        else if(workshopTour!=null&&!workshopTour.Completed)
        {
            workshopTour.Step(trace);
            if(workshopTour.Completed)
            {
                WriteEvents("workshop674-events.txt",workshopTour.Events);
                if(save709Requested){var studio709=client.Prepared.Closure.Values.Single(s=>s.LogicalId=="STUDIO.BIN").Script;var system709=client.Prepared.Closure.Values.Single(s=>s.LogicalId=="STUDIO5.BIN").Script;var saveSource709=client.Prepared.Closure[17529].Script;CanonicalWorkshopSave709.ValidateSources(studio709,system709);var nativeListing709=client.Prepared.Core.Vm.NativeSaveListing as Sys4NativeSaveListing??throw new InvalidOperationException("Save709 requires read-only listing");save709=new CanonicalWorkshopSave709(client.Prepared.Core.Vm,studio709,system709,saveSource709,snapshot=>staged=snapshot,Capture,()=>prepared.Presenter.Publication.PublishedFrames,()=>input.DeniedGestures,()=>nativeListing709.Queries);save709.Logged=e=>UnityEngine.Debug.Log(e);save709.Begin(trace);return;}
                if(workshopStateSlot!=null)CanonicalWorkshopState675.Finish(client,trace,prepared.Presenter,device,workshopStateRoot,workshopStateSlot,workshopStateWrite,reportDirectory);
                if(enhance705Requested){enhance705=new CanonicalEnhance705(client.Prepared.Core.Vm,snapshot=>staged=snapshot,Capture,()=>prepared.Presenter.Publication.PublishedFrames,client.Prepared.Closure.Values.Single(s=>s.LogicalId=="ENHANCE.BIN").Script);enhance705.Logged=e=>UnityEngine.Debug.Log(e);enhance705.Begin(trace);return;}
                if(workshopCraftRequested)
                {
                    var reveal676=new CanonicalDevelopmentReveal651(down=>device.QueueMouseMessage(0,down));var messages676=new CanonicalMessageInput586(down=>device.QueueMouseMessage(0,down));
                    if(workshopSkipRequested)workshopSkip=new CanonicalWorkshopSkip678(client.Prepared.Core.Vm,device,snapshot=>staged=snapshot,script=>client.Inputs.Scripts.Find(script)?.Identity.LogicalId??"");
                    if(visualNovel679Requested)visualNovel679=new CanonicalVisualNovel679(client.Prepared.Core.Vm,device,snapshot=>staged=snapshot,script=>client.Inputs.Scripts.Find(script)?.Identity.LogicalId??"");
                    workshopCraft=new CanonicalWorkshopCraft676(client.Prepared.Core.Vm,snapshot=>staged=snapshot,Capture,()=>prepared.Presenter.Publication.PublishedFrames,
                        client.Prepared.Closure.Values.Single(s=>s.LogicalId=="SALE.BIN").Script,client.Prepared.Closure.Values.Single(s=>s.LogicalId=="ALCHEMY.BIN").Script,
                        client.Prepared.Closure.Values.Single(s=>s.LogicalId=="STUDIO.BIN").Script,script=>client.Inputs.Scripts.Find(script)?.Identity.LogicalId??"",
                        pass=>{if(visualNovel679?.Observe(pass)==true||workshopSkip?.Observe(pass)==true)return;var owner=client.Prepared.Core.Vm;if(owner.NativeAdvText is Sys4NativeAdvText adv)reveal676.Observe(pass.StopLabel,pass.StopOpcode,adv.TimedShowCount,adv.Native59394,owner.NativeHostFlagsA5198,device.MouseBinding(0));messages676.Observe(pass);},workshopSynthesisRequested);
                    workshopCraft.Logged=e=>UnityEngine.Debug.Log("WORKSHOP676_EVENT "+e);workshopCraft.Begin(trace);return;
                }
                HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);
                Capture("workshop674-ready");if(frameJournal!=null){frameJournal.Dispose();frameJournal=null;}
                if(workshopStateSlot!=null)UnityEngine.Debug.Log("CANONICAL_WORKSHOP675_READY; verified named recipe; local input; shipping Save/Load disabled");
                UnityEngine.Debug.Log("CANONICAL_WORKSHOP674_READY; authored town/Home route and return; local input; Save/Load disabled");return;
            }
        }
        else if(objects!=null&&!objects.Completed)
        {
            objects.Step(trace);
            if(objects.Completed&&!objectsWritten){WriteEvents("objects-events.txt",objects.Events);objectsWritten=true;UnityEngine.Debug.Log("OBJECTS671_COMPLETE outcome="+objects.Outcome+" failures="+objects.Failures.Count);
                if(objects.Outcome=="mission-town")
                {
                    if(objects.Failures.Count!=0)throw new InvalidOperationException("Town transition fixture failed.");
                    if(mapTransition)
                    {
                        var reveal681=new CanonicalDevelopmentReveal651(down=>device.QueueMouseMessage(0,down));var messages681=new CanonicalMessageInput586(down=>device.QueueMouseMessage(0,down));
                        mapTour=new CanonicalMap681(client.Prepared.Core.Vm,snapshot=>staged=snapshot,Capture,pass=>{var owner=client.Prepared.Core.Vm;if(owner.NativeAdvText is Sys4NativeAdvText adv)reveal681.Observe(pass.StopLabel,pass.StopOpcode,adv.TimedShowCount,adv.Native59394,owner.NativeHostFlagsA5198,device.MouseBinding(0));messages681.Observe(pass);});mapTour.Logged=e=>UnityEngine.Debug.Log("MAP681_EVENT "+e);return;
                    }
                    if(workshopTourRequested)
                    {
                        var reveal674=new CanonicalDevelopmentReveal651(down=>device.QueueMouseMessage(0,down));
                        var messages674=new CanonicalMessageInput586(down=>device.QueueMouseMessage(0,down));
                        workshopTour=new CanonicalWorkshop674(client.Prepared.Core.Vm,snapshot=>staged=snapshot,Capture,
                            ()=>prepared.Presenter.Publication.PublishedFrames,
                            pass=>{var owner=client.Prepared.Core.Vm;if(owner.NativeAdvText is Sys4NativeAdvText adv)reveal674.Observe(pass.StopLabel,pass.StopOpcode,adv.TimedShowCount,adv.Native59394,owner.NativeHostFlagsA5198,device.MouseBinding(0));messages674.Observe(pass);},stopAtStudio:save709Requested||enhance705Requested||workshopStateSlot!=null||workshopCraftRequested);
                        workshopTour.Logged=e=>UnityEngine.Debug.Log("WORKSHOP674_EVENT "+e);workshopTour.Begin(trace);return;
                    }
                    HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);
                    Capture("workshop-town-ready");if(reportDirectory.Length!=0&&frameJournal!=null){frameJournal.Dispose();frameJournal=null;}UnityEngine.Debug.Log("CANONICAL_WORKSHOP_TOWN_READY; authored victory; local input; shipping Save/Load disabled");return;
                }}
        }
        else if(autoPlay!=null&&!autoPlay.Completed)
        {
            autoPlay.Step(trace);
            if(autoPlay.Completed&&!autoPlayWritten){WriteEvents("autoplay-events.txt",autoPlay.Events);autoPlayWritten=true;UnityEngine.Debug.Log("AUTOPLAY670_COMPLETE outcome="+autoPlay.Outcome);}
        }
        else if(debugInput!=null&&!debugInput.Completed)
        {
            debugInput.Step(trace);
            if(debugInput.Completed&&!debugInputWritten){WriteEvents("debugmap-input-events.txt",debugInput.Events);debugInputWritten=true;UnityEngine.Debug.Log("DEBUGMAP666_COMPLETE");}
        }
        // Explicit report sessions only: bounded metadata heartbeat makes a
        // stalled diagnostic actionable without dumping dialogue or images.
        if(reportDirectory.Length!=0&&elapsed.ElapsedMilliseconds-lastDiagnosticMilliseconds>=5000)
        {
            lastDiagnosticMilliseconds=elapsed.ElapsedMilliseconds;
            UnityEngine.Debug.Log("CANONICAL_FIELD_DEVELOPMENT_PROGRESS elapsedMs="+lastDiagnosticMilliseconds+" stage="+controller.Stage+" menu="+(debugInput?.DiagnosticStage??controls?.DiagnosticStage??saveDiagnostic?.DiagnosticStage??config?.DiagnosticStage??info?.DiagnosticStage??mission?.DiagnosticStage??partySmoke?.DiagnosticStage)+
                " script="+trace.ActiveScriptId+" offset="+trace.StopByteOffset.ToString("X")+" stop="+trace.StopLabel+
                " publications="+prepared.Presenter.Publication.PublishedFrames+" reveals="+controller.RevealClicks+
                (Sys4CanonicalDiagnosticQuiet.Active?" quietHideCalls="+Sys4CanonicalDiagnosticQuiet.HideCalls+" quietAudio="+Sys4CanonicalDiagnosticQuiet.AudioStatus+" quietHelperSessionsMuted="+Sys4CanonicalDiagnosticQuiet.HelperSessionsMuted:""));
        }
        if(controller.Completed&&arrivalPublication<0)arrivalPublication=prepared.Presenter.Publication.PublishedFrames;
        var vm=client.Prepared.Core.Vm;var timer=vm.TimerState;
        if(mapDirect)
        {
            if(!controller.Completed||client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||trace.ActiveScriptName!="ALLMAP.BIN"||!CanonicalRoutePass570.IsAuthoredShortSleep(trace,0x1CB0)||timer.HasYieldRequest||timer.NativeSleepPending||timer.NativeShortSleepPending||vm.NativeHostCallbackActive)return;
            if(prepared.Presenter.CurrentFrame==null)throw new InvalidOperationException("Map Mode readiness lacks complete presentation");
            if(mapTourRequested)
            {
                if(mapTour==null){var reveal681=new CanonicalDevelopmentReveal651(down=>device.QueueMouseMessage(0,down));var messages681=new CanonicalMessageInput586(down=>device.QueueMouseMessage(0,down));mapTour=new CanonicalMap681(vm,snapshot=>staged=snapshot,Capture,pass=>{if(vm.NativeAdvText is Sys4NativeAdvText adv)reveal681.Observe(pass.StopLabel,pass.StopOpcode,adv.TimedShowCount,adv.Native59394,vm.NativeHostFlagsA5198,device.MouseBinding(0));messages681.Observe(pass);},startsInMap:true,continueChurch:shopTourRequested,townTour683:townTour683,arenaKeys:device,arenaRegistry:client.Prepared.Core.Registry,arenaScripts:client.Prepared.Closure);mapTour.Logged=e=>UnityEngine.Debug.Log("MAP681_EVENT "+e);}return;
            }
            WriteEvents("map681-entry-events.txt",controller.DebugEvents);Capture("map681-ready");HandOff(view,vm,timer);if(frameJournal!=null){frameJournal.Dispose();frameJournal=null;}UnityEngine.Debug.Log("CANONICAL_MAP681_READY; authored DEBUGAM Full Map recipe; local input; shipping Save/Load disabled");return;
        }
        if(!controller.Completed||client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||
            !vm.IsExecutingScript(client.Prepared.Closure[17735].Script)||trace.StopByteOffset!=0x5284||trace.StopOpcode!=0xC8||
            !Sys4CanonicalDevelopmentTiming.CanObserveFieldBoundary(reference,timer.HasYieldRequest,timer.NativeSleepPending,timer.NativeShortSleepPending)||vm.NativeHostCallbackActive)return;
        if(fieldPublicationBefore<arrivalPublication||prepared.Presenter.Publication.PublishedFrames<=fieldPublicationBefore)return;
        if(prepared.Presenter.CurrentFrame==null)throw new InvalidOperationException("FIELD input readiness lacks complete presentation.");
        if(!referenceWritten&&reportDirectory.Length!=0)
        {CanonicalFieldReference642.Write(reportDirectory,client,trace,prepared.Presenter,reference,elapsed.Elapsed.TotalMilliseconds);referenceWritten=true;}
        if(debugMap!=null&&!debugWritten)
        {
            debugWritten=true;
            UnityEngine.Debug.Log("CANONICAL_DEBUG_FIELD_READY variant="+debugMap+" "+string.Join(" | ",controller.DebugEvents));
            if(reportDirectory.Length!=0){WriteEvents("debug-field-events.txt",controller.DebugEvents);Capture("debug-field-ready");}
        }
        if(reference)
        {
            controller.Dispose();view.enabled=false;
            UnityEngine.Debug.Log("CANONICAL_FIELD_REFERENCE_READY elapsedMs="+elapsed.Elapsed.TotalMilliseconds+"; read-only observation; no live handoff");return;
        }
        // 666: FIELD map-effect movies are prepared in the background; play (driver or user) starts only once all are ready.
        if(client.Prepared.FieldMovies!=null&&client.Prepared.FieldMoviesStarted&&client.Prepared.PumpFieldMoviePreparation())
        {
            if(!fieldMoviesLogged){fieldMoviesLogged=true;UnityEngine.Debug.Log("CANONICAL_FIELD_MOVIES_READY sources="+client.Prepared.FieldMovies!.Sources.Count+" ms="+client.Prepared.FieldMoviesMilliseconds.ToString("F0")+" elapsedMs="+elapsed.Elapsed.TotalMilliseconds.ToString("F0")+" batches="+string.Join(" ",client.Prepared.FieldMovieBatches));}
        }
        input.EnableFieldGuard(vm,client.Prepared.Closure[17735].Script);
        if(objectsRequested)
        {
            if(objects==null)
            {
                var reveal=new CanonicalDevelopmentReveal651(down=>device.QueueMouseMessage(0,down));var messages=new CanonicalMessageInput586(down=>device.QueueMouseMessage(0,down));
                objects=new CanonicalDebugObjects671(vm,client.Prepared.Closure[17735],objectsMode,snapshot=>staged=snapshot,device,Capture,
                    pass=>{if(vm.NativeAdvText is Sys4NativeAdvText adv)reveal.Observe(pass.StopLabel,pass.StopOpcode,adv.TimedShowCount,adv.Native59394,vm.NativeHostFlagsA5198,device.MouseBinding(0));messages.Observe(pass);});
                objects.Logged=e=>UnityEngine.Debug.Log("OBJECTS671_EVENT "+e);
                objects.Begin(trace);return;
            }
            if(!objects.Completed)return;
        }
        if(autoPlayCategory>=0)
        {
            if(autoPlay==null)
            {
                var reveal=new CanonicalDevelopmentReveal651(down=>device.QueueMouseMessage(0,down));var messages=new CanonicalMessageInput586(down=>device.QueueMouseMessage(0,down));
                autoPlay=new CanonicalDebugAutoPlay670(vm,client.Prepared.Closure[17735],autoPlayCategory,AutoPlayTurnLimit,autoPlayKeepLeader,snapshot=>staged=snapshot,Capture,
                    pass=>{if(vm.NativeAdvText is Sys4NativeAdvText adv)reveal.Observe(pass.StopLabel,pass.StopOpcode,adv.TimedShowCount,adv.Native59394,vm.NativeHostFlagsA5198,device.MouseBinding(0));messages.Observe(pass);});
                autoPlay.Logged=e=>UnityEngine.Debug.Log("AUTOPLAY670_EVENT "+e);
                autoPlay.Begin(trace);return;
            }
            if(!autoPlay.Completed)return;
        }
        if(debugInputRequested)
        {
            if(debugInput==null)
            {
                var reveal=new CanonicalDevelopmentReveal651(down=>device.QueueMouseMessage(0,down));var messages=new CanonicalMessageInput586(down=>device.QueueMouseMessage(0,down));
                debugInput=new CanonicalDebugMap666(vm,client.Prepared.Closure[17735],snapshot=>staged=snapshot,()=>prepared.Presenter.Publication.PublishedFrames,()=>client.Prepared.Movies!.Runtime.LoadCount,Capture,
                    pass=>{if(vm.NativeAdvText is Sys4NativeAdvText adv)reveal.Observe(pass.StopLabel,pass.StopOpcode,adv.TimedShowCount,adv.Native59394,vm.NativeHostFlagsA5198,device.MouseBinding(0));messages.Observe(pass);});
                debugInput.Logged=e=>UnityEngine.Debug.Log("DEBUGMAP666_EVENT "+e);
                debugInput.ContinueThroughBattle=gameOverRequested;
                debugInput.Begin(trace);return;
            }
            if(!debugInput.Completed)return;
            if(!debugInputWritten){WriteEvents("debugmap-input-events.txt",debugInput.Events);debugInputWritten=true;}
        }
        if(partyActionsRequested)CanonicalPartyActions654.ValidateClosure(client.Prepared.Closure);
        if(partySmokeRequested)
        {
            if(partySmoke==null)
            {
                partySmoke=new CanonicalPartySmoke652(vm,client.Prepared.Closure[17735],client.Prepared.Closure[17527],client.Prepared.Closure[17507],snapshot=>staged=snapshot,
                    ()=>prepared.Presenter.Publication.PublishedFrames,Capture,verifyActions:partyActionsRequested);
                partySmoke.Begin(trace);return;
            }
            if(!partySmoke.Completed)return;
            if(!partyEventsWritten){WriteEvents("party-smoke-events.txt",partySmoke.Events);partyEventsWritten=true;}
        }
        // 659 Mission (FIELD focus11 → AIM17524) runs after Party when both are requested,
        // so it observes the font/texture state FELLOW leaves on the same VM.
        if(missionRequested)
        {
            if(mission==null)
            {
                mission=new CanonicalMission659(vm,client.Prepared.Closure[17735],client.Prepared.Closure[17524],snapshot=>staged=snapshot,()=>prepared.Presenter.Publication.PublishedFrames,Capture);
                mission.Begin(trace);return;
            }
            if(!mission.Completed)return;
            if(!missionEventsWritten){WriteEvents("mission-events.txt",mission.Events);missionEventsWritten=true;}
        }
        // 660 Info (FIELD focus12 → INFO17528 pages 1..8) after Party/Mission when requested.
        if(infoRequested)
        {
            if(info==null)
            {
                var c=client.Prepared.Closure;
                info=new CanonicalInfo660(vm,c[17735],c[CanonicalInfo660.Info],CanonicalInfo660.Pages.Select(id=>c[id]).ToArray(),id=>c.TryGetValue(id,out var r)?r:null,snapshot=>staged=snapshot,()=>prepared.Presenter.Publication.PublishedFrames,Capture);
                info.Begin(trace);return;
            }
            if(!info.Completed)return;
            if(!infoEventsWritten){WriteEvents("info-events.txt",info.Events);infoEventsWritten=true;}
        }
        // 662 Config (FIELD focus15 → CONFIG17530 pages 1..5) after Info, before the turn-advancing controls, when requested.
        if(configRequested)
        {
            if(config==null)
            {
                var c=client.Prepared.Closure;var sound=client.Sound??throw new InvalidOperationException("Config diagnostic requires the shared native Sound owner.");
                config=new CanonicalConfig662(vm,c[17735],c[CanonicalConfig662.Config],CanonicalConfig662.Pages.Select(id=>c[id]).ToArray(),id=>c.TryGetValue(id,out var r)?r:null,
                    sound.Protocol,sound.Se,snapshot=>staged=snapshot,()=>prepared.Presenter.Publication.PublishedFrames,Capture,()=>fontSelection?.Extensions.Count??0);
                config.Begin(trace);return;
            }
            if(!config.Completed)return;
            if(!configEventsWritten){WriteEvents("config-events.txt",config.Events);configEventsWritten=true;}
        }
        // 663 listing-only Save then Load (FIELD focus13/14 → SAVE17529) after Config, before the controls, when requested.
        if(saveRequested)
        {
            if(saveDiagnostic==null)
            {
                var c=client.Prepared.Closure;var listing=vm.NativeSaveListing as Sys4NativeSaveListing??throw new InvalidOperationException("Save diagnostic requires the read-only listing owner.");
                saveDiagnostic=new CanonicalSave663(vm,c[17735],c[CanonicalSave663.Save],snapshot=>staged=snapshot,()=>prepared.Presenter.Publication.PublishedFrames,()=>input.DeniedGestures,()=>listing.Queries,Capture);
                saveDiagnostic.Begin(trace);return;
            }
            if(!saveDiagnostic.Completed)return;
            if(!saveEventsWritten){WriteEvents("save-events.txt",saveDiagnostic.Events);saveEventsWritten=true;}
        }
        // 661 FIELD map controls (focus 16..21, then turn advance 9) after the menus when requested.
        if(controlsRequested)
        {
            if(controls==null)
            {
                var c=client.Prepared.Closure;
                var reveal=new CanonicalDevelopmentReveal651(down=>device.QueueMouseMessage(0,down));var messages=new CanonicalMessageInput586(down=>device.QueueMouseMessage(0,down));
                controls=new CanonicalFieldControls661(vm,c[17735],c[17466],snapshot=>staged=snapshot,()=>prepared.Presenter.Publication.PublishedFrames,Capture,
                    pass=>{if(vm.NativeAdvText is Sys4NativeAdvText adv)reveal.Observe(pass.StopLabel,pass.StopOpcode,adv.TimedShowCount,adv.Native59394,vm.NativeHostFlagsA5198,device.MouseBinding(0));messages.Observe(pass);},
                    ()=>"reveal"+reveal.Clicks+"/message"+messages.Clicks);
                controls.Begin(trace);return;
            }
            if(!controls.Completed)return;
            WriteEvents("controls-events.txt",controls.Events);
        }
        HandOff(view,vm,timer);
        UnityEngine.Debug.Log("CANONICAL_FIELD_DEVELOPMENT_READY elapsedMs="+elapsed.Elapsed.TotalMilliseconds+" revealClicks="+controller.RevealClicks+" guardConfirmations="+input.GuardConfirmations+"; real local input; Save/Load disabled; user owns lifetime");
    }
}
}
#endif
