#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Runtime;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
// 966: the start as steps. A step names the work that just ended. Until: work of a helper that the next step needs; the runner waits for it or
// comes back later. Its failure or a missed deadline belongs to the step that reads the result.
internal readonly struct Sys4StartStep966
{
    internal readonly string Name;internal readonly System.Threading.Tasks.Task? Until;internal readonly int DeadlineMilliseconds;
    internal Sys4StartStep966(string name,System.Threading.Tasks.Task? until=null,int deadlineMilliseconds=60000){Name=name;Until=until;DeadlineMilliseconds=deadlineMilliseconds;}
    // Marks the place before which a start behind the disclaimer has prepared everything for its first pass. No work belongs to it.
    internal static readonly Sys4StartStep966 FirstPass=new Sys4StartStep966("");
    internal bool IsFirstPass=>Name!=null&&Name.Length==0;
    internal void Join966(){if(Until!=null)System.Threading.Tasks.Task.WaitAny(new[]{Until},DeadlineMilliseconds);}
}

// C3 gate-3 orchestrator (milestone 531): builds the whole canonical session in the order the canonical route proves, from one options record (the milestone bisection
// flags; production sets all) and one seams record (everything host- or fixture-shaped is injected: range host, clock journal, input, sound, constructor random, font-link
// catalog inputs, movie helper, present hooks, offscreen owners for non-rendering modes, observers). No fixture behaviour lives here. Two phases keep the proven instruction-hook
// order: Build (steps 1-7) then AttachMovies (step 8, after the host's own instruction observers).
internal sealed partial class Sys4CanonicalSession : IDisposable
{
    internal sealed class ConstructionCleanupFailure : AggregateException
    {
        internal Sys4CanonicalSession PartialOwner {get;}
        internal ConstructionCleanupFailure(Sys4CanonicalSession partial,Exception setup,Exception cleanup)
            :base("Canonical construction and retirement both failed.",setup,cleanup) { PartialOwner=partial; }
    }
    private static readonly List<Sys4CanonicalSession> failedConstructionRetirements=new();
    internal sealed class Options
    {
        internal bool ResetBlocks, PrepareStartupImages, PrepareStartupFont, PrepareDeviceBindings, PrepareBackground, PrepareScriptSlots, PrepareSharedCanvas, FollowInit2, PrepareCatalog,
            PrepareInitialRootRun, PrepareOpening, RenderOpening, ResumeOpening, PlayOpening, FollowOp, FollowTitle, PrepareTitleImages, PrepareBattle, FollowConfig,PrepareInteractiveParty;
        internal int DebugFieldScript;
        internal bool PrepareTownTransition;
        internal bool PrepareMapTransition;
        internal bool PrepareRoomOverview689;
        internal bool PrepareAppendix691;
        internal bool PrepareGallery693;internal bool PrepareReplay696;internal bool PrepareReplayPlayback698;
        internal bool SceneSafety964; // the player's optional filter; default: ordinary Room, Gallery, Replay, Appendix and registered scenes
        internal bool UseNativeType3;
        internal bool DeferImages963; // see Sys4CanonicalDeferredImages963
    internal bool PrepareWorkshopTransition;
        // 667: VM+5927C value at session start: 1 = process start (LOGO/OP play), 0 = restart after a native 0x009 engine reset.
        internal int InitialRootRunValue = 1;
    }

    // Offscreen owners for non-rendering modes (supplied by the host; the canonical device stack is used whenever RenderOpening is set).
    internal sealed class OffscreenOwners
    {
        internal Sys4PreparedTargetRaster Raster = null!; internal Sys4PreparedSpriteRasterHost Sprite = null!; internal Sys4PreparedRecordRasterHost Host = null!;
        internal Sys4PreparedNativeSurfaceWriter Writer = null!; internal Sys4PreparedNativeSurfaceCreation Creator = null!;
    }

    internal sealed class SoundSeam
    {
        internal ISys4NativeBgmFadeBackend Music = null!; internal Sys4NativeSeManager Se = null!; internal Sys4NativeSoundBankProtocol Protocol = null!;
        internal Sys4NativeVoiceManager? Voice968; // the sound host's manager; without it (probes) no voice is loaded or started
        // 662: shared Sound PCM owner and stored sound:Music selector for the native 0xC6/0x1BA setting dispatch.
        internal ISys4NativePcmSound? Pcm; internal int MusicSelector; internal int? VoiceEnabled414;
        internal Sys4NativeSoundInput724? StoredInput739;
        internal void Attach(Sys4Vm vm,WorkspaceHostClockJournal.Clock journal,Func<int> inputOrdinal,Func<int> currentMovies)
        {
            vm.AudioState.AttachNativeSe(Se);vm.AttachNativeSoundOpens952(Se,Music);
            if(Voice968!=null)
            {
                vm.VoiceTextPlaybackState.AttachCanonicalSoundReceiver786(Pcm??throw new InvalidOperationException("The voice manager requires the session's Sound."));
                vm.VoiceTextPlaybackState.AttachNativeVoice968(Voice968);
            }
            // 00415A20 stores the normalized sound:Voice into voice owner +414 (engine +14914), as it does SE +414.
            if(VoiceEnabled414 is int voice)vm.VoiceTextPlaybackState.NativeField14914=voice;
            if(Pcm!=null)
            {
                var settings=new Sys4NativeSoundSettings(Protocol,Pcm,Se,vm.VoiceTextPlaybackState,currentMovies,()=>vm.NativeHostFlagsA5198,MusicSelector,Music as Sys4NativeMusicBackends,()=>vm.AudioState.NativeBgm);
                if(StoredInput739!=null)settings.ApplyStoredStartup725(Sys4NativeStartupSoundConfig.FromCompleteStoredInput725(StoredInput739));
                vm.AudioState.AttachNativeSoundSettings(settings);
            }
            vm.AudioState.AttachNativeSoundPlaying(journal.BindSoundPlaying(inputOrdinal,Protocol));
        }
    }

    internal sealed class Seams
    {
        internal IReadOnlyVfs Vfs = null!; internal Sys4Script System4 = null!; internal byte[] Settings = null!; internal int DrawMode;
        internal byte[]? QueueAlpha201,QueueBlur203;
        internal Sys4Script? Title, Op; internal int OpResource, InitResource, TitleResource;
        internal Sys4CanonicalSessionCore.RangeHostFactory RangeHost = null!;
        internal uint InitialHostTimeAdvance;                                   // explicit host start time offset (resume profile); 0 = none
        internal Func<int> InputOrdinal = () => 0; // fixture default; production client supplies GameSession ordinal
        internal Func<Sys4Vm, WorkspaceHostClockJournal.Clock> Clock = null!;  // the host's recorded clock journal for this VM
        internal ISys4NativeDeviceInputHost? DeviceInput; internal ISys4NativeFlaggedInputHost FallbackInput = null!; internal ISys4NativeBgmFadeBackend FallbackBgm = null!;
        internal SoundSeam? Sound;
        internal Sys4NativeSharedStartup767? SharedStartup767;
        internal Sys4NativeSharedProfile952? SharedProfile952; // Complete shared start state; excludes SharedStartup767.
        internal Func<Sys4CanonicalSessionCore, OffscreenOwners>? Offscreen;
        internal Sys4CanonicalDeviceStack.PresentHooks? PresentHooks; internal Action<string> TransitionReports = _ => { };
        internal Sys4NativeConstructorRandom? ConstructorRandom;
        internal Func<Sys4CanonicalFonts.CatalogInputs>? CatalogInputs;
        internal Action? BeforeScenarioLoad; internal Action<Sys4CanonicalAdvText.ScenarioLoad>? ScenarioLoaded;
        internal Action<int,VfsEntry,byte[],Sys4Script>? ScriptParsed;
        internal Sys4CanonicalScriptIdentityCatalog? ScriptIdentities;
        internal Sys4CanonicalRegisteredSources? RegisteredAdmission698;
        internal Action<int>? ScriptAdmission;
        internal Func<int,bool>? ColdScriptAllowed;
        internal Func<int,bool>? ResourceExists;
        internal string MovieHelper = ""; internal int OpeningMovieDeadlineMilliseconds = 15000, BattleMovieDeadlineMilliseconds = 60000;
        internal Action<Sys4CanonicalMovieStack.BattlePreparation>? BattleMoviesStarting, BattleMoviesFinished;

        // Poll values come from the journal during replay, while authored
        // binding opcodes still need the selected device's local state owner.
        internal ISys4NativeFlaggedInputHost BindInput(WorkspaceHostClockJournal.Clock clock,bool requireDevice=false)
        {
            if(requireDevice&&DeviceInput==null)throw new InvalidOperationException("Canonical resume requires explicit native device input.");
            var selected=DeviceInput is null?FallbackInput:DeviceInput;
            return (ISys4NativeFlaggedInputHost)clock.BindInput(InputOrdinal,clock.IsReplay?null:selected,
                clock.IsReplay?selected as ISys4NativeDeviceBindingHost:null);
        }
    }

    internal Sys4CanonicalSessionCore Core { get; private set; } = null!;
    internal WorkspaceHostClockJournal.Clock Clock { get; private set; } = null!;
    internal Sys4CanonicalDeviceStack? Device { get; private set; }
    internal Sys4PreparedTargetRaster Raster { get; private set; } = null!;
    internal Sys4PreparedSpriteRasterHost Sprite { get; private set; } = null!;
    internal Sys4PreparedRecordRasterHost Host { get; private set; } = null!;
    internal Sys4PreparedNativeSurfaceWriter Writer { get; private set; } = null!;
    internal Sys4PreparedNativeSurfaceCreation Creator { get; private set; } = null!;
    internal Sys4CanonicalFrameHost? Frames { get; private set; }
    internal Sys4PreparedGraphicsWaitHost Wait { get; private set; } = null!;
    internal Sys4HostKeyCursor Keys { get; private set; } = null!;
    internal Sys4CanonicalColdResources Cold { get; private set; } = null!;
    internal Func<int, bool, Sys4NativeImageRgba>? PrepareImage { get; private set; }
    internal Func<int, uint, Sys4NativeImageRgba>? PrepareKeyedImage { get; private set; }
    internal readonly Dictionary<int, Sys4ResolvedScript> Closure = new();
    internal readonly SortedSet<int> Unparsable = new(), LocalTableTargets = new();
    internal Sys4CanonicalMapImages? MapImages { get; private set; }
    internal Sys4CanonicalPartyImages? PartyImages { get; private set; }
    internal Sys4CanonicalInfoImages? InfoImages { get; private set; } internal double InfoImagesMilliseconds { get; private set; }
    internal Sys4CanonicalConfigImages? ConfigImages { get; private set; } internal double ConfigImagesMilliseconds { get; private set; }
    internal Sys4CanonicalSaveImages? SaveImages { get; private set; } internal double SaveImagesMilliseconds { get; private set; }
    internal Sys4CanonicalFonts? Fonts { get; private set; }
    internal Sys4CanonicalDirectText? Direct { get; private set; }
    internal Sys4CanonicalAppendix691? Appendix691{get;private set;}
    internal Sys4CanonicalGallery693? Gallery693{get;private set;}
    internal Sys4CanonicalReplay696? Replay696{get;private set;}
    internal Sys4CanonicalReplayPlayback698? ReplayPlayback698{get;private set;}
    internal Sys4CanonicalStoryPictures964? ScenePictures964{get;private set;}
    internal Sys4CanonicalScriptIdentityCatalog? ScriptIdentities698=>seams.ScriptIdentities;
    internal readonly SortedSet<uint> DirectGlobals = new(); internal readonly List<uint[]> DirectBanks = new();
    internal Sys4CanonicalAdvText? Adv { get; private set; }
    internal Sys4CanonicalMovieStack? Movies { get; private set; }

    private Seams seams = null!; private Options options = null!;
    private IDisposable? inputSkipAlias;
    private Sys4CanonicalMovieStack.ConstructionCleanupFailure? failedMovieConstruction;
    internal void RetainFailedMovieConstruction(Sys4CanonicalMovieStack.ConstructionCleanupFailure failure)
        =>failedMovieConstruction=failure??throw new ArgumentNullException(nameof(failure));
    internal IReadOnlyVfs Vfs=>seams.Vfs;
    // 537 host warm-up: managed-pool source textures go to video memory at cold preparation and at each scenario-load boundary (where the scenario's images
    // are prepared), never at their first in-frame draw. No pixels, draw state or native-visible owners change (Sys4PreparedTargetRaster.PreloadSourcesForSetup).
    internal int PreloadedTextures { get; private set; } internal double PreloadMilliseconds { get; private set; }
    private void Preload() { if (Device == null) return; var watch = System.Diagnostics.Stopwatch.StartNew(); PreloadedTextures += Raster.PreloadSourcesForSetup(); PreloadMilliseconds += watch.Elapsed.TotalMilliseconds; }

    private static void Require(bool ok, string why) { if (!ok) throw new InvalidOperationException("Canonical session: " + why); }

    // stage: invoked (name, session under construction) before cold-resources, script-closure, map-images, fonts and adv-text (host identity checks).
    internal static Sys4CanonicalSession Build(Seams s, Options o, Action<string, Sys4CanonicalSession>? stage = null)
    {
        var r = Begin966(s, o, stage, out var steps);
        while (steps.MoveNext()) steps.Current.Join966();
        return r;
    }
    // 966: the same build as a list of steps in its fixed order. Whoever runs the list decides only when a step runs. A failed step retires the
    // session here, as Build always did.
    internal static Sys4CanonicalSession Begin966(Seams s, Options o, Action<string, Sys4CanonicalSession>? stage, out IEnumerator<Sys4StartStep966> steps)
    {
        var r = new Sys4CanonicalSession { seams = s, options = o };
        steps = r.Owned966(r.BuildCore(stage)); return r;
    }
    private IEnumerator<Sys4StartStep966> Owned966(IEnumerator<Sys4StartStep966> inner)
    {
        while (true)
        {
            bool more;
            try { more = inner.MoveNext(); }
            catch(Exception setup)
            {
                if(handedOver966)throw; // in use: its client retires it, movies and Sound in their order
                try { Dispose(); }
                catch(Exception cleanup)
                {
                    failedConstructionRetirements.Add(this);
                    throw new ConstructionCleanupFailure(this,setup,cleanup);
                }
                throw;
            }
            if (!more) yield break;
            yield return inner.Current;
        }
    }

    // 966: a start at the Title with its disclaimer can prepare first what the first pass needs and the rest behind the disclaimer. The restart after
    // a game over plays no disclaimer; Room and Field starts keep the complete preparation, as does a file system without concurrent reads.
    private bool split966; private string[]? sharedText966; internal bool Split966 => split966;
    internal static bool Splits966(Seams s, Options o) => !DiagnosticComplete966 && o.DeferImages963 && o.PlayOpening && o.ResumeOpening && o.RenderOpening && o.PrepareOpening && o.PrepareStartupFont && o.PrepareScriptSlots && o.FollowInit2 && o.PrepareCatalog &&
        o.ResetBlocks && o.InitialRootRunValue == 1 && o.DebugFieldScript == 0 && !o.PrepareRoomOverview689 && !o.PrepareGallery693 && !o.PrepareAppendix691 && !o.PrepareReplay696 && !o.PrepareReplayPlayback698 &&
        s.Vfs is IReadOnlyVfsConcurrentReads953 { ConcurrentReads953: true };
    internal static bool DiagnosticComplete966; // test oracle: every start in the former order
    private readonly List<System.Threading.Tasks.Task> helpers966 = new();
    internal System.Threading.Tasks.Task Helper966(System.Threading.Tasks.Task work) { helpers966.Add(work); return work; }
    private bool ownsMovies966; // until this session belongs to a client, which retires the movies before the session
    private void AttachOpeningMovies966()
    {
        Movies = Sys4CanonicalMovieStack.Create(Core, Device!, seams.Vfs, seams.MovieHelper, FirstMovieSources966(), seams.OpeningMovieDeadlineMilliseconds, true, null, wait966: false); ownsMovies966 = true;
    }
    private bool handedOver966;
    internal void HandOver966() { ownsMovies966 = false; handedOver966 = true; }

    private IEnumerator<Sys4StartStep966> BuildCore(Action<string, Sys4CanonicalSession>? stage)
    {
        BindNativeEngine954();
        var s = seams; var o = options; split966 = Splits966(s, o);
        if (o.PrepareInitialRootRun) Require(o.PrepareCatalog, "initial root query requires native boot catalog prefix");
        s.SharedStartup767?.RequireIdentity(Sys4NativeGameAdmission711.FromIndex(s.Settings).GameIdentity.Span);
        var core = Core = Sys4CanonicalSessionCore.Create(s.System4, "SYSTEM4.BIN", o.PrepareInitialRootRun, o.ResetBlocks, s.RangeHost, o.InitialRootRunValue,s.SharedStartup767,s.SharedProfile952);
        var vm = core.Vm; var sources = core.Registry.Surfaces;
        vm.ResourceExistsResolver=s.ResourceExists;
        if(s.DeviceInput is ISys4NativeInputSkipAlias skipAlias)inputSkipAlias=skipAlias.BindSkipLevel(()=>vm.TextState.NativeField13DC!=0);
        if (o.ResumeOpening && s.InitialHostTimeAdvance != 0) vm.TimerState.AdvanceHostTime(s.InitialHostTimeAdvance);
        var journal = Clock = s.Clock(vm);
        if (!o.ResumeOpening) core.AttachPresentation(journal.Bind(s.InputOrdinal), s.BindInput(journal), journal.BindBgm(s.InputOrdinal, s.FallbackBgm));
        if (o.RenderOpening)
        {
            Require(o.PrepareOpening, "opening manager explicit owned1024x576 device profile");
            var device = Device = Sys4CanonicalDeviceStack.Create(core, Sys4CanonicalDeviceStack.QueryParameters(), s.TransitionReports, s.PresentHooks,nativeType3:o.PrepareMapTransition||o.UseNativeType3,alpha201:s.QueueAlpha201,blur203:s.QueueBlur203);
            Raster = device.Raster; Sprite = device.Sprite; Host = device.Host; Writer = device.Writer; Creator = device.Creator; Frames = new Sys4CanonicalFrameHost(core, device);
        }
        else
        {
            Require(s.Offscreen != null, "non-rendering modes require host offscreen owners");
            var off = s.Offscreen!(core); Raster = off.Raster; Sprite = off.Sprite; Host = off.Host; Writer = off.Writer; Creator = off.Creator;
        }
        Wait = core.Wait;
        if (o.ResumeOpening)
        {
            Require(o.RenderOpening && Device != null, "authored wait resume requires actual canonical physical range owner");
            Wait = new Sys4PreparedGraphicsWaitHost(vm, core.Manager, Device!.Range, () => 0);
            // Stored startup must precede facade attachment; default ordering remains unchanged.
            if(s.Sound?.StoredInput739!=null)s.Sound.Attach(vm,journal,s.InputOrdinal,()=>Movies?.Runtime.CurrentPlaybackCount??0);
            vm.AttachRecordedNativePresentation(journal.Bind(s.InputOrdinal), s.BindInput(journal,requireDevice:true), journal.BindBgm(s.InputOrdinal, s.Sound?.Music ?? s.FallbackBgm), () => !vm.AudioState.QueryChannelPlaying(12), Wait, core.Queue, // 00404C80
                surface => Sys4NativeQueueTargetPreparation.Prepare(sources, surface), Device.Range);
            vm.StartFreshDataClock974();
            vm.AttachNativeTargetTransition(Device.Transition);
            if(s.Sound?.StoredInput739==null)s.Sound?.Attach(vm,journal,s.InputOrdinal,()=>Movies?.Runtime.CurrentPlaybackCount??0);
        }
        var keys = Keys = new Sys4HostKeyCursor(80000);
        yield return new Sys4StartStep966("core");
        // Classification precedes even initial cold pixel preparation. Only
        // script metadata is parsed here, never collection media or text output.
        var gallerySources693=o.PrepareGallery693?new Sys4CanonicalGallerySources693(Sys4ScriptParser.Parse(s.Vfs.ReadAllBytes("CGINIT.BIN")),Sys4ScriptParser.Parse(s.Vfs.ReadAllBytes("CGMODE.BIN"))):null;
        if(o.PrepareReplay696){Require(gallerySources693!=null,"Replay requires isolated Gallery metadata preparation");gallerySources693!.Replay696=new Sys4CanonicalReplaySources696(s.Vfs);}
        gallerySources693?.IncludePresentationMetadata695(s.Vfs);
        stage?.Invoke("cold-resources", this);
        var cold = Cold = Sys4CanonicalColdResources.Prepare(core, Device, Raster, Sprite, Host, Creator, s.Vfs, s.System4, s.Title, s.Op, s.Settings, s.DrawMode, keys, new Sys4CanonicalColdResources.Options
        {
            ResetBlocks = o.ResetBlocks, PrepareInitialRootRun = o.PrepareInitialRootRun, PrepareStartupImages = o.PrepareStartupImages, PrepareOpening = o.PrepareOpening, ResumeOpening = o.ResumeOpening,ExcludedPixelSource693=!o.SceneSafety964||gallerySources693==null?null:gallerySources693.IsProtected,
            FollowOp = o.FollowOp, FollowTitle = o.FollowTitle, BootSoundPresent = s.Sound != null, PrepareTitleImages = o.PrepareTitleImages, PrepareSharedCanvas = o.PrepareSharedCanvas,
            PrepareScriptSlots = o.PrepareScriptSlots, PrepareBackground = o.PrepareBackground, PrepareDeviceBindings = o.PrepareDeviceBindings, FollowConfig = o.FollowConfig, DeferImages963 = o.DeferImages963
        });
        var deferred963 = cold.Images?.Deferred963; Action? finishMenus963 = null;
        Require(!o.DeferImages963 || !o.PrepareRoomOverview689 && !o.PrepareGallery693, "deferred pictures belong to a Title start without Room owners");
        if (cold.Images != null) { var images = cold.Images; var packedKey = cold.PackedKey; PrepareImage = (id, divided) => images.Prepare(id, packedKey, divided, keys.Next()); PrepareKeyedImage = (id, k) => images.Prepare(id, k, false, keys.Next()); }
        yield return new Sys4StartStep966("cold");
        if (o.PrepareStartupFont)
        {
            stage?.Invoke("script-closure", this);
            var closureOptions966 = new Sys4CanonicalScriptClosure.Options
            {
                PrepareScriptSlots = o.PrepareScriptSlots, PrepareBackground = o.PrepareBackground, FollowInit2 = o.FollowInit2, PrepareSharedCanvas = o.PrepareSharedCanvas, PrepareOpening = o.PrepareOpening,
                FollowOp = o.FollowOp, FollowTitle = o.FollowTitle, PrepareTitleImages = o.PrepareTitleImages, FollowConfig = o.FollowConfig, DebugFieldScript = o.DebugFieldScript, PrepareTownTransition = o.PrepareTownTransition, PrepareMapTransition=o.PrepareMapTransition, PrepareWorkshopTransition = o.PrepareWorkshopTransition, PrepareRoomOverview689=o.PrepareRoomOverview689, OpResource = s.OpResource, InitResource = s.InitResource, TitleResource = s.TitleResource, ScriptParsed = s.ScriptParsed, ScriptIdentities=s.ScriptIdentities,ScriptAdmission=s.ScriptAdmission,ColdScriptAllowed=s.ColdScriptAllowed
            };
            if (!split966) Sys4CanonicalScriptClosure.Prepare(vm, s.Vfs, s.System4, Closure, Unparsable, LocalTableTargets, o.PrepareScriptSlots ? s.ConstructorRandom : null, id => Adv?.PrepareScenario(id), closureOptions966);
            else
            {
                // 966: what SYSTEM4, INIT2 and LOGO need before the first pass, on the owner thread and in the order of the complete start: their scripts,
                // the movie owner, the font states they select and a text owner without texts.
                var rest966 = Sys4CanonicalScriptClosure.First966(vm, s.Vfs, s.System4, Closure, o.PrepareScriptSlots ? s.ConstructorRandom : null, closureOptions966)!;
                Sys4CanonicalScriptClosure.FirstOnly966(vm, Closure, closureOptions966);
                vm.ResourceCursorAvailable = CursorAvailable963;
                yield return new Sys4StartStep966("first-scripts");
                AttachOpeningMovies966();
                yield return new Sys4StartStep966("first-movies");
                Fonts = Sys4CanonicalFonts.Prepare(vm, sources, s.Settings, Closure, true, true, s.CatalogInputs, firstOnly966: true);
                Require(Fonts.SizedNodes.Count > 0, "a split start needs the sized font states");
                yield return new Sys4StartStep966("first-fonts");
                Sys4CanonicalAdvText.ResetBlocks(vm, cold.AdvLayouts, core.Registry);
                var firstText966 = Adv = Sys4CanonicalAdvText.First966(vm, cold.AdvLayouts, Writer, Fonts.Session, core.Registry, s.Settings, s.Vfs, Fonts.SizedNodes, Closure, Unparsable, cold.Loader, PrepareImage, DirectGlobals, DirectBanks,
                    s.BeforeScenarioLoad, load => { var before=PreloadMilliseconds;Preload();load.PreloadMilliseconds=PreloadMilliseconds-before;s.ScenarioLoaded?.Invoke(load); }, s.ScriptIdentities);
                vm.AttachNativeSkipInputPolicy(()=>firstText966.Text.Config.CancelMesSkipOnClick,()=>17625,()=>vm.TextState.ReadTextSkipEnabled=false);
                // INIT2 writes shared strings; the text planner of a start sees them as they were before the first instruction.
                sharedText966 = vm.CaptureNativeSharedText768(Sys4CanonicalDirectText.TextBudget965);
                Preload();
                yield return new Sys4StartStep966("first-text");
                yield return Sys4StartStep966.FirstPass;
                var ahead966 = scriptsAhead966 = new Sys4CanonicalScriptClosure.Ahead966(rest966, Closure);
                yield return new Sys4StartStep966("scripts-helper", Helper966(ahead966.Work));
                foreach (var _ in ahead966.Adopt(Closure, Unparsable, LocalTableTargets)) yield return new Sys4StartStep966("scripts");
                Sys4CanonicalScriptClosure.Finish966(vm, Closure, id => Adv?.PrepareScenario(id), closureOptions966);
            }
            yield return new Sys4StartStep966("scripts");
            Sys4CanonicalGallerySources693? gallery693=gallerySources693;
            if(o.PrepareGallery693)
            {
                Require(o.PrepareRoomOverview689&&cold.Images!=null&&cold.Loader!=null,"Gallery requires isolated prepared Room images");
                if(o.SceneSafety964){cold.Loader!.RequireNoPreparedProtected693(gallery693!.IsProtected);cold.Images!.ExcludedPixelSource693=gallery693.IsProtected;}
                // Conservative presentation IDs can also occur in the shared
                // UI candidate lists. Install their black leases before those
                // lists run, so they reuse known geometry without pixel decode.
                Gallery693=new Sys4CanonicalGallery693(vm,Closure.Values.Single(s=>s.LogicalId=="ROOM.BIN").Script,gallery693,cold.Images!,cold.Loader!,Raster,Host,keys,s.Vfs,PrepareImage!,o.SceneSafety964);
                if(o.PrepareReplay696)Replay696=new Sys4CanonicalReplay696(vm,Closure.Values.Single(s=>s.LogicalId=="ROOM.BIN").Script,Host,Gallery693,o.SceneSafety964);
            }
            // 666 0x086: a resource cursor is admitted only when it resolves through the single VFS to a CUR that decodes; decoded cursors are kept for the host presenter.
            if (!split966) vm.ResourceCursorAvailable = CursorAvailable963;
            // 966: the movie owner of a split start has its first movies already; the same request adds the later ones.
            if (split966) openingMovies963 = Movies!.Runtime.PrepareSourcesAsync(OpeningMovieSources());
            else if (o.DeferImages963 && o.PlayOpening && o.ResumeOpening && s.Vfs is IReadOnlyVfsConcurrentReads953 { ConcurrentReads953: true })
                startedMovies963 = Sys4CanonicalMovieStack.Start963(vm, s.Vfs, s.MovieHelper, OpeningMovieSources(), out openingMovies963);
            // 964: the text planner reads only the finished closure, so a helper plans while the pictures are prepared, as in a load (963).
            var plans964 = !o.FollowInit2 ? null : Helper966(split966 ? Sys4CanonicalDirectText.PlanAhead966(Closure, () => sharedText966!) : Sys4CanonicalDirectText.PlanAhead963(vm, Closure));
            // 964: the fonts read only the settings, the finished closure and Windows, and no picture preparation reads them; so another helper prepares
            // them meanwhile. The first read of either is after the join at "fonts", which also reports a failure as before.
            Sys4CanonicalFonts PrepareFonts964() => Sys4CanonicalFonts.Prepare(vm, sources, s.Settings, Closure, o.FollowInit2, o.PrepareCatalog, o.PrepareCatalog ? s.CatalogInputs : null);
            var complete966 = split966 ? System.Threading.Tasks.Task.Run(Fonts!.CompleteLater966(Closure.Values)) : null; if (complete966 != null) Helper966(complete966);
            var fonts964 = !split966 && o.FollowInit2 && s.Vfs is IReadOnlyVfsConcurrentReads953 { ConcurrentReads953: true } ? System.Threading.Tasks.Task.Run(PrepareFonts964) : null; if (fonts964 != null) Helper966(fonts964);
            yield return new Sys4StartStep966("helpers");
            if (o.FollowInit2 && o.PrepareTitleImages && PrepareImage != null && Closure.ContainsKey(Sys4CanonicalMapImages.SetMapTex))
            {
                stage?.Invoke("map-images", this);
                foreach (var _ in Sys4CanonicalMapImages.Slices966(Closure, Device!, Raster, Sprite, Creator, cold.Loader, PrepareImage, PrepareKeyedImage!, keys, o.PrepareBattle, made => MapImages = made)) yield return new Sys4StartStep966("map-images");
                yield return new Sys4StartStep966("map-images");
                if(o.PrepareBattle&&Closure.TryGetValue(Sys4CanonicalPartyImages.FellowResource,out var fellow))
                {
                    stage?.Invoke("party-images",this);
                    PartyImages=o.PrepareInteractiveParty?Sys4CanonicalPartyImages.PrepareInteractive(Closure,MapImages.MapFacts,cold.Loader!,PrepareImage):Sys4CanonicalPartyImages.PrepareEntry(Closure,MapImages.MapFacts,cold.Loader!,PrepareImage);
                    yield return new Sys4StartStep966("party-images");
                }
                // 660 interactive FIELD menus: Info (FIELD focus12) image sources, after Party so shared item/skill images are reused.
                if(o.PrepareBattle&&o.PrepareInteractiveParty&&Closure.ContainsKey(Sys4CanonicalInfoImages.Info))
                {
                    stage?.Invoke("info-images",this);var watch=System.Diagnostics.Stopwatch.StartNew();
                    InfoImages=Sys4CanonicalInfoImages.Prepare(Closure,cold.Loader!,PrepareImage);InfoImagesMilliseconds=watch.Elapsed.TotalMilliseconds;
                    yield return new Sys4StartStep966("info-images");
                }
                // 662 interactive FIELD menus: Config (FIELD focus15) literal sheet 17643, after Info.
                if(o.PrepareBattle&&o.PrepareInteractiveParty&&Closure.ContainsKey(Sys4CanonicalConfigImages.Config))
                {
                    stage?.Invoke("config-images",this);var watch=System.Diagnostics.Stopwatch.StartNew();
                    ConfigImages=Sys4CanonicalConfigImages.Prepare(Closure,cold.Loader!,PrepareImage);ConfigImagesMilliseconds=watch.Elapsed.TotalMilliseconds;
                }
                // 663 listing-only Save/Load (FIELD focus13/14): SAVE setup literal 17721, after Config.
                if(o.PrepareBattle&&o.PrepareInteractiveParty&&Closure.ContainsKey(Sys4CanonicalSaveImages.Save))
                {
                    stage?.Invoke("save-images",this);var watch=System.Diagnostics.Stopwatch.StartNew();
                    SaveImages=Sys4CanonicalSaveImages.Prepare(Closure,cold.Loader!,PrepareImage);SaveImagesMilliseconds=watch.Elapsed.TotalMilliseconds;
                    yield return new Sys4StartStep966("config-save-images");
                }
            }
            if(o.PrepareBattle&&o.PrepareInteractiveParty&&Closure.ContainsKey(Sys4CanonicalHistoryImages679.History))
            {stage?.Invoke("history-images",this);Sys4CanonicalHistoryImages679.Prepare(Closure,cold.Loader!,PrepareImage!);yield return new Sys4StartStep966("history-images");}
            if(o.PrepareTownTransition)
            {
                Sys4CanonicalTownTransition673.PrepareImages(Closure,cold.Loader!,PrepareImage!);
                yield return new Sys4StartStep966("town-images");
                Sys4CanonicalMapPreparation681.PrepareImages(Closure,cold.Loader!,PrepareImage!);
                yield return new Sys4StartStep966("map-menu-images");
                Sys4CanonicalShopPreparation682.PrepareImages(Closure,cold.Loader!,PrepareImage!);
                yield return new Sys4StartStep966("shop-images");
                Sys4CanonicalArenaPreparation683.PrepareImages(Closure,cold.Loader!,PrepareImage!);
                yield return new Sys4StartStep966("arena-images");
                Sys4CanonicalWorkshopPreparation674.PrepareImages(Closure,cold.Loader!,PrepareImage!);
                yield return new Sys4StartStep966("workshop-images");
                vm.AttachDevelopmentMapSaveRefusal681(Closure.Values.Single(s=>s.LogicalId=="ALLMAP.BIN").Script);
            }
            if(o.PrepareRoomOverview689)Sys4CanonicalRoomPreparation689.PrepareImages(Closure,cold.Loader!,PrepareImage!,PrepareKeyedImage!);
            if(gallery693!=null)
            {
                // Category faces and item chrome are authored safe shell sources.
                var eu=Closure.Values.Single(s=>s.LogicalId=="EUINIT.BIN").Script;
                foreach(var id in gallery693.CategoryImages(eu))
                {if(!gallery693.Presentation695.Contains(id)&&!cold.Loader!.HasVariant(id,0,false))PrepareImage!(id,false);}
            }
            if(o.PrepareAppendix691&&o.SceneSafety964)
            {
                Require(o.PrepareRoomOverview689,"Appendix requires prepared ROOM overview");
                var bg=cold.Loader!.CopyPreparedImageForSetup(AppendixPresentationPolicy.RoomBackgroundSourceId,0,Raster);
                Appendix691=new Sys4CanonicalAppendix691(vm,Closure.Values.Single(s=>s.LogicalId=="ROOM.BIN").Script,Sys4CanonicalDeviceStack.Width,Sys4CanonicalDeviceStack.Height,bg.Width,bg.Height,bg.Pixels,()=>Sys4CanonicalAppendix691.NativeBackgroundProvenance(core.Registry,Sys4CanonicalDeviceStack.Width,Sys4CanonicalDeviceStack.Height));
                Host.SuppressPhysicalRecords691=()=>Appendix691.Guarded;
            }
            if(deferred963!=null)
            {
                // The Title's Load and Config menus use these large sheets: decoded by workers during the text preparation below.
                deferred963.Planning=false;deferred963.Attach(vm,Closure[Sys4CanonicalColdResources.GameStartResource].Script);
                finishMenus963=deferred963.Begin(new[]{Sys4CanonicalSaveImages.Image,Sys4CanonicalConfigImages.Image});
            }
            // Joined before the "fonts" stage, where the host starts its music workers: starting those among the movie helpers delayed every helper's first frame.
            // A failure or a missed deadline is reported by AttachMovies, as without the early start.
            yield return new Sys4StartStep966("movies-helper", openingMovies963, s.OpeningMovieDeadlineMilliseconds);
            if (split966)
            {
                if (!openingMovies963!.IsCompleted) throw new TimeoutException("Owned opening movie preparation deadline");
                openingMovies963.GetAwaiter().GetResult();
            }
            stage?.Invoke("fonts", this);
            yield return new Sys4StartStep966("music-start");
            yield return new Sys4StartStep966("fonts-helper", (System.Threading.Tasks.Task?)complete966 ?? fonts964);
            if (complete966 == null) Fonts = fonts964 == null ? PrepareFonts964() : fonts964.GetAwaiter().GetResult();
            else
            {
                if (!complete966.IsCompleted) throw new TimeoutException("Font preparation deadline");
                Fonts!.Adopt966(complete966.GetAwaiter().GetResult());
            }
            var fonts = Fonts!;
            yield return new Sys4StartStep966("fonts");
            yield return new Sys4StartStep966("plans-helper", plans964);
            if (!split966) plans964?.Wait();
            if (split966) foreach (var _ in Sys4CanonicalDirectText.Slices966(vm, sources, Writer, fonts.Session, fonts.Graph, Closure, DirectGlobals, DirectBanks, sharedText966!, made => Direct = made)) yield return new Sys4StartStep966("direct-text");
            else if (fonts.SizedNodes.Count > 0) Direct = Sys4CanonicalDirectText.Prepare(vm, sources, Writer, fonts.Session, fonts.Graph, Closure, DirectGlobals, DirectBanks);
            yield return new Sys4StartStep966("direct-text");
        }
        if (o.ResetBlocks && !split966) Sys4CanonicalAdvText.ResetBlocks(vm, cold.AdvLayouts, core.Registry);
        if (Fonts != null && Fonts.SizedNodes.Count > 0)
        {
            stage?.Invoke("adv-text", this);
            var direct = Direct;
            var partyPlan=!o.PrepareInteractiveParty?null:split966?Sys4PartyTextPlans953.Inspect(Closure):Sys4CanonicalPartyText.Inspect(Closure); // split: made by the plan helper, only read here
            yield return new Sys4StartStep966("party-text-plan");
            if(o.PrepareRoomOverview689){if(partyPlan==null)throw new InvalidOperationException("ROOM requires prepared shared ADV plan");Sys4CanonicalRoomPreparation689.AddOverviewText(Closure,partyPlan);}
            if(o.PrepareAppendix691)Sys4CanonicalRoomPreparation689.AddAppendixText691(Closure,partyPlan!);
            if(o.PrepareGallery693)Sys4CanonicalRoomPreparation689.AddGalleryText693(Closure,partyPlan!);
            if(o.PrepareReplay696)Sys4CanonicalRoomPreparation689.AddReplayText696(Closure,partyPlan!);
            if(o.PrepareReplayPlayback698)partyPlan!.UiStrings.Add(Sys4Vm.ReplayOpaqueText698);
            if (split966)
                foreach (var _ in Adv!.Rest966(Sys4ScriptParser.Parse(s.Vfs.ReadAllBytes("GSMES.BIN")), partyPlan, direct == null ? null : texts => direct.PrepareStrings(texts), (IReadOnlyList<Sys4PreparedNativeDirectText>?)direct?.EllipseProfiles ?? Array.Empty<Sys4PreparedNativeDirectText>())) yield return new Sys4StartStep966("adv-text");
            else Adv = Sys4CanonicalAdvText.Prepare(vm, cold.AdvLayouts, Writer, Fonts.Session, core.Registry, s.Settings, s.Vfs, Sys4ScriptParser.Parse(s.Vfs.ReadAllBytes("GSMES.BIN")), Fonts.SizedNodes, Closure, Unparsable,
                cold.Loader, PrepareImage, DirectGlobals, DirectBanks, direct == null ? null : texts => direct.PrepareStrings(texts), (IReadOnlyList<Sys4PreparedNativeDirectText>?)direct?.EllipseProfiles ?? Array.Empty<Sys4PreparedNativeDirectText>(),
                s.BeforeScenarioLoad, load => { var before=PreloadMilliseconds;Preload();load.PreloadMilliseconds=PreloadMilliseconds-before;s.ScenarioLoaded?.Invoke(load); },s.ScriptIdentities,
                partyPlan);
            if(!split966&&o.ResumeOpening&&o.RenderOpening)
                vm.AttachNativeSkipInputPolicy(()=>Adv.Text.Config.CancelMesSkipOnClick,()=>17625,()=>vm.TextState.ReadTextSkipEnabled=false);
            yield return new Sys4StartStep966("adv-text");
        }
        finishMenus963?.Invoke();
        yield return new Sys4StartStep966("menu-sheets");
        if(o.PrepareReplayPlayback698)
        {
            Require(o.PrepareReplay696&&Adv!=null&&s.RegisteredAdmission698!=null,"Replay requires complete canonical owners");
            Direct?.PrepareStrings(new[]{Sys4Vm.ReplayOpaqueText698});
            ReplayPlayback698=new Sys4CanonicalReplayPlayback698(this,s.RegisteredAdmission698!,!o.SceneSafety964);
            if(!o.SceneSafety964)
                vm.ManagedInstruction+=(script,i)=>{
                    if(i.Opcode!=0x1F9)return;
                    var id=vm.ReadReplayOperand698(i.Argument(0));var rawKey=vm.ReadReplayOperand698(i.Argument(2));
                    Sys4NativeImagePreparation701.Ensure(id,rawKey,(source,key)=>cold.Loader!.HasVariant(source,key,false),(source,key)=>PrepareKeyedImage!(source,key));
                };
        }
        // 964: a registered scene is prepared when it is called; what its pictures and targets need beyond that comes with their commands.
        // The same for the targets of every other story: a wipe (0x24F) creates one in the size of its picture.
        if(Adv!=null&&s.RegisteredAdmission698 is {} scenes964)
        {
            if(o.SceneSafety964)SceneSafety964=new Sys4CanonicalSceneSafety964(this,scenes964);
            ScenePictures964=new Sys4CanonicalStoryPictures964(this,()=>vm.TryFindActiveScriptId(Adv.IsStory964,out _));
        }
        Preload();
        yield return new Sys4StartStep966("preload");
    }

    // Step 8, after the host's own instruction observers are registered: the LOGO (and OP) modal movie sources from their authored 0x20F sites, the movie stack, and the
    // battle-entry preparation when the battle profile is enabled.
    internal Sys4CanonicalFieldMovies.Plan? FieldMovies { get; private set; }
    internal readonly Dictionary<int, Sys4CursorResource> Cursors = new();
    internal double FieldMoviesMilliseconds;
    // 666: FIELD map-effect movies are prepared one source and one lease at a time (all 24 with two leases timed out bridge first frames, 666F/H), pumped by the host on the main thread like the battle queue, and only after the opening (concurrent preparation during the LOGO/OP
    // modal Run broke its recorded Run acknowledgment, 666G). Returns true once every FIELD source is ready; rethrows a failed preparation.
    private int fieldMovieNext; private Sys4BattleMovieCatalog.Source[] fieldMovieCurrent = Array.Empty<Sys4BattleMovieCatalog.Source>(); internal readonly List<string> FieldMovieBatches = new(); private System.Threading.Tasks.Task? fieldMovieBatch; private System.Diagnostics.Stopwatch? fieldMovieWatch;
    internal bool FieldMoviesStarted => fieldMovieWatch != null;
    internal bool PumpFieldMoviePreparation()
    {
        if (FieldMovies == null) return true;
        var runtime = (Movies ?? throw new InvalidOperationException("Movie stack required for FIELD movie preparation.")).Runtime;
        fieldMovieWatch ??= System.Diagnostics.Stopwatch.StartNew();
        if (fieldMovieBatch != null)
        {
            if (!fieldMovieBatch.IsCompleted) return false;
            if (fieldMovieBatch.IsFaulted)
            {
                var failed = fieldMovieCurrent.Where(f => runtime.SourceReady(f) is { IsFaulted: true }).Select(f => f.ResourceId + ":" + runtime.SourceReady(f).Exception!.GetBaseException().Message);
                throw new InvalidOperationException("FIELD movie preparation failed: " + string.Join("; ", failed), fieldMovieBatch.Exception);
            }
            FieldMovieBatches.Add(string.Join(",", fieldMovieCurrent.Select(f => f.ResourceId)) + "@" + fieldMovieWatch.Elapsed.TotalMilliseconds.ToString("F0"));
            fieldMovieBatch = null;
        }
        while (fieldMovieNext < FieldMovies.Sources.Count && runtime.HasPool(FieldMovies.Sources[fieldMovieNext])) fieldMovieNext++; // prepared early by a first-use wait
        if (fieldMovieNext >= FieldMovies.Sources.Count) { if (FieldMoviesMilliseconds == 0) FieldMoviesMilliseconds = fieldMovieWatch.Elapsed.TotalMilliseconds; return true; }
        var batch = FieldMovies.Sources.Skip(fieldMovieNext).Take(1).ToArray(); // one bridge start at a time, one lease each (666H)
        fieldMovieNext += batch.Length; fieldMovieCurrent = batch; fieldMovieBatch = runtime.PrepareSourcesAsync(batch, 1);
        return false;
    }
    // 963: the movie runtime started during Build, until AttachMovies hands it to the movie stack.
    private Sys4PreparedBattleMovieRuntime? startedMovies963;
    private System.Threading.Tasks.Task? openingMovies963;
    private List<Sys4BattleMovieCatalog.Source> FirstMovieSources966()
    {
        var s = seams; var o = options;
        var logo = Sys4ScriptParser.Parse(s.Vfs.ResolveNumeric(Sys4CanonicalColdResources.LogoResource).ReadAllBytes());
        var sources = new List<Sys4BattleMovieCatalog.Source> { ModalSource(logo) };
        if (o.FollowOp) sources.Add(ModalSource(s.Op!));
        return sources;
    }
    private List<Sys4BattleMovieCatalog.Source> OpeningMovieSources()
    {
        var o = options; var sources = FirstMovieSources966();
        if(o.PrepareInteractiveParty)sources.AddRange(Sys4CanonicalPartyMovies.Inspect(Closure).Sources);
        if(o.PrepareTownTransition)sources.AddRange(Sys4CanonicalEnhanceMovies706.Inspect(Closure));
        return sources;
    }
    internal void AttachMovies()
    {
        if(failedMovieConstruction!=null)throw new InvalidOperationException("Movie construction retry refused while retirement is unproved.",failedMovieConstruction);
        if(Movies!=null&&!split966)throw new InvalidOperationException("Canonical movie owner already attached.");
        var s = seams; var o = options;
        if (!o.PlayOpening) return;
        Require(o.ResumeOpening, "actual modal entry requires complete canonical authored wait/resume profile");
        var sources = split966 ? null : OpeningMovieSources();
        // 666: FIELD map-effect movies (enemy/ally action, capture, skill effects), FIELD development profile only.
        // Not part of the opening set (24 MPG sources exceed its deadline, 666E): the host pumps PumpFieldMoviePreparation after the opening.
        if(o.PrepareInteractiveParty)FieldMovies=Sys4CanonicalFieldMovies.Inspect(Closure);
        Sys4CanonicalMovieStack movies;
        var started963 = startedMovies963; startedMovies963 = null; // from here Create owns its retirement
        try { movies = split966 ? Movies! : Movies = Sys4CanonicalMovieStack.Create(Core, Device!, s.Vfs, s.MovieHelper, sources!, s.OpeningMovieDeadlineMilliseconds, true, started963); }
        catch(Sys4CanonicalMovieStack.ConstructionCleanupFailure failure) { RetainFailedMovieConstruction(failure);throw; }
        if (FieldMovies != null)
        {
            // 667: FIELD map-effect movies are prepared in the background after the opening, also after the development handoff; a load that arrives
            // first waits once for that source (bounded, recorded in DevelopmentLoadWaits). Only audited sources are admitted.
            // 963: the audited feedback movies of the menus and of a level-up are admitted in the same way.
            AdmitFirstUseMovies963(movies);
        }
        if (o.PrepareBattle && Closure.TryGetValue(Sys4CanonicalMapImages.Btl, out var btl)) AttachBattleMovies963(movies, btl);
    }
    // Shared by a session from the Title and a restored session (963).
    private void AttachBattleMovies963(Sys4CanonicalMovieStack movies, Sys4ResolvedScript btl)
    {
        var s = seams;
        {
            // 669I: the closure's own BTANINIT instance (the one the VM executes) is observed for its run-time row; absent from the closure, only BTL entry plans.
            // Families come from base BTANINIT then the mounted $n$BTANINIT scripts in namespace order (BTL's 3D41A0 dispatch loop).
            var btaninit = Closure.Values.FirstOrDefault(c => string.Equals(c.LogicalId, "BTANINIT.BIN", StringComparison.OrdinalIgnoreCase))?.Script;
            var appended = Closure.Values.Select(c => (c.Script, Ns: (int)(unchecked((uint)c.NumericId) >> 24), c.LogicalId))
                .Where(c => c.Ns > 0 && c.LogicalId.Equals("$" + c.Ns + "$BTANINIT.BIN", StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.Ns).Select(c => c.Script).ToArray();
            movies.AttachBattleEntryPreparation(Core.Vm, btl.Script,
                () => new[] { btaninit ?? Sys4ScriptParser.Parse(s.Vfs.ReadAllBytes("BTANINIT.BIN")) }.Concat(appended).ToArray(),
                s.BattleMovieDeadlineMilliseconds, s.BattleMoviesStarting, s.BattleMoviesFinished, btaninit);
        }
    }

    // A modal 0x20F (resource, slot 42, flags 0x20004) into the authored 1024x576 movie canvas (LOGO 0x1F8@688 / OP 0x1F8@64, checked by the cold resources).
    private static Sys4BattleMovieCatalog.Source ModalSource(Sys4Script script)
    {
        var movie = script.Instructions.Single(i => i.Opcode == 0x20f);
        Require(movie.Arguments.All(a => a.Type == 0) && movie.Argument(1).RawValue == 42 && movie.Argument(2).RawValue == 0x20004, "authored modal 0x20F operands (slot 42, flags 0x20004)");
        return new Sys4BattleMovieCatalog.Source(unchecked((int)movie.Argument(0).RawValue), Sys4CanonicalDeviceStack.Width, Sys4CanonicalDeviceStack.Height);
    }

    // 966: ends the picture work done ahead. Its hundreds of tasks fill the thread pool, and the movie bridges retire on the same pool: closed soon
    // after the start, they would wait behind every picture (measured 20 to 25 s, beyond their 15 s limit). Idempotent; Dispose repeats it.
    internal void StopAhead966(){scriptsAhead966?.Stop();MenuImages957?.Stop();Cold?.Images?.Deferred963?.Stop();StoryAhead971?.Stop();}
    private Sys4CanonicalScriptClosure.Ahead966? scriptsAhead966;
    public void Dispose()
    {
        StopAhead966();
        // 966: helpers read files and Windows fonts only, but they end before their session does. Their failure belongs to the start, not to this.
        if(helpers966.Count!=0&&!System.Threading.Tasks.Task.WhenAll(helpers966).ContinueWith(_=>{}).Wait(15000))throw new TimeoutException("Owned start helper retirement deadline");
        if(ownsMovies966){ownsMovies966=false;Movies?.Dispose();}
        if(startedMovies963!=null)
        {
            var started=startedMovies963;var retired=started.RetireAsync();
            if(!retired.Wait(15000))throw new TimeoutException("Owned movie retirement deadline");
            retired.GetAwaiter().GetResult();startedMovies963=null;
        }
        SaveOwner956?.Retire();AbandonNativeSave952();
        if(failedMovieConstruction!=null)throw new InvalidOperationException("Device retirement refused while movie retirement is unproved.",failedMovieConstruction);
        if(RestoreGraphics788!=null){Core.Vm.FaultNativeRestoreConstruction790();RetireRestoreWitness828();RetireNativeRestoreMovie817();}
        Core?.Vm.RetireNativeIndexedOwners881();
        Device?.Dispose();
        RestoreGraphics788?.Dispose();
        inputSkipAlias?.Dispose();inputSkipAlias=null;
    }
}

}
