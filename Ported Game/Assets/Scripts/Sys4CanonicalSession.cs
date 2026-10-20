#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Runtime;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{

// C3 gate-3 orchestrator (milestone 531): builds the whole canonical session in the order the canonical route proves, from one options record (the milestone bisection
// flags; production sets all) and one seams record (everything host- or fixture-shaped is injected: range host, clock journal, input, sound, constructor random, font-link
// catalog inputs, movie helper, present hooks, offscreen owners for non-rendering modes, observers). No fixture behaviour lives here. Two phases keep the proven instruction-hook
// order: Build (steps 1-7) then AttachMovies (step 8, after the host's own instruction observers).
internal sealed class Sys4CanonicalSession : IDisposable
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
        // 662: shared Sound PCM owner and stored sound:Music selector for the native 0xC6/0x1BA setting dispatch.
        internal ISys4NativePcmSound? Pcm; internal int MusicSelector; internal int? VoiceEnabled414;
        internal void Attach(Sys4Vm vm,WorkspaceHostClockJournal.Clock journal,Func<int> inputOrdinal,Func<int> currentMovies)
        {
            vm.AudioState.AttachNativeSe(Se);
            // 00415A20 stores the normalized sound:Voice into voice owner +414 (engine +14914), as it does SE +414.
            if(VoiceEnabled414 is int voice)vm.VoiceTextPlaybackState.NativeField14914=voice;
            if(Pcm!=null)vm.AudioState.AttachNativeSoundSettings(new Sys4NativeSoundSettings(Protocol,Pcm,Se,vm.VoiceTextPlaybackState,currentMovies,()=>vm.NativeHostFlagsA5198,MusicSelector,Music as Sys4NativeMusicBackends,()=>vm.AudioState.NativeBgm));
            vm.AudioState.AttachNativeSoundPlaying(journal.BindSoundPlaying(inputOrdinal,Protocol));
        }
    }

    internal sealed class Seams
    {
        internal IReadOnlyVfs Vfs = null!; internal Sys4Script System4 = null!; internal byte[] Settings = null!; internal int DrawMode;
        internal Sys4Script? Title, Op; internal int OpResource, InitResource, TitleResource;
        internal Sys4CanonicalSessionCore.RangeHostFactory RangeHost = null!;
        internal uint InitialHostTimeAdvance;                                   // explicit host start time offset (resume profile); 0 = none
        internal Func<int> InputOrdinal = () => 0; // fixture default; production client supplies GameSession ordinal
        internal Func<Sys4Vm, WorkspaceHostClockJournal.Clock> Clock = null!;  // the host's recorded clock journal for this VM
        internal ISys4NativeDeviceInputHost? DeviceInput; internal ISys4NativeFlaggedInputHost FallbackInput = null!; internal ISys4NativeBgmFadeBackend FallbackBgm = null!;
        internal SoundSeam? Sound;
        internal Func<Sys4CanonicalSessionCore, OffscreenOwners>? Offscreen;
        internal Sys4CanonicalDeviceStack.PresentHooks? PresentHooks; internal Action<string> TransitionReports = _ => { };
        internal Sys4NativeConstructorRandom? ConstructorRandom;
        internal Func<Sys4CanonicalFonts.CatalogInputs>? CatalogInputs;
        internal Action? BeforeScenarioLoad; internal Action<Sys4CanonicalAdvText.ScenarioLoad>? ScenarioLoaded;
        internal Action<int,VfsEntry,byte[],Sys4Script>? ScriptParsed;
        internal Sys4CanonicalScriptIdentityCatalog? ScriptIdentities;
        internal Action<int>? ScriptAdmission;
        internal Func<int,bool>? ColdScriptAllowed;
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
    internal readonly SortedSet<uint> DirectGlobals = new(); internal readonly List<uint[]> DirectBanks = new();
    internal Sys4CanonicalAdvText? Adv { get; private set; }
    internal Sys4CanonicalMovieStack? Movies { get; private set; }

    private Seams seams = null!; private Options options = null!;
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
        var r = new Sys4CanonicalSession { seams = s, options = o };
        try { r.BuildCore(stage); r.Preload(); return r; }
        catch(Exception setup)
        {
            try { r.Dispose(); }
            catch(Exception cleanup)
            {
                failedConstructionRetirements.Add(r);
                throw new ConstructionCleanupFailure(r,setup,cleanup);
            }
            throw;
        }
    }

    private void BuildCore(Action<string, Sys4CanonicalSession>? stage)
    {
        var s = seams; var o = options;
        if (o.PrepareInitialRootRun) Require(o.PrepareCatalog, "initial root query requires native boot catalog prefix");
        var core = Core = Sys4CanonicalSessionCore.Create(s.System4, "SYSTEM4.BIN", o.PrepareInitialRootRun, o.ResetBlocks, s.RangeHost);
        var vm = core.Vm; var sources = core.Registry.Surfaces;
        if (o.ResumeOpening && s.InitialHostTimeAdvance != 0) vm.TimerState.AdvanceHostTime(s.InitialHostTimeAdvance);
        var journal = Clock = s.Clock(vm);
        if (!o.ResumeOpening) core.AttachPresentation(journal.Bind(s.InputOrdinal), s.BindInput(journal), journal.BindBgm(s.InputOrdinal, s.FallbackBgm));
        if (o.RenderOpening)
        {
            Require(o.PrepareOpening, "opening manager explicit owned1024x576 device profile");
            var device = Device = Sys4CanonicalDeviceStack.Create(core, Sys4CanonicalDeviceStack.QueryParameters(), s.TransitionReports, s.PresentHooks);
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
            vm.AttachRecordedNativePresentation(journal.Bind(s.InputOrdinal), s.BindInput(journal,requireDevice:true), journal.BindBgm(s.InputOrdinal, s.Sound?.Music ?? s.FallbackBgm), () => true, Wait, core.Queue,
                surface => Sys4NativeQueueTargetPreparation.Prepare(sources, surface), Device.Range);
            vm.AttachNativeTargetTransition(Device.Transition);
            s.Sound?.Attach(vm,journal,s.InputOrdinal,()=>Movies?.Runtime.CurrentPlaybackCount??0);
        }
        var keys = Keys = new Sys4HostKeyCursor(80000);
        stage?.Invoke("cold-resources", this);
        var cold = Cold = Sys4CanonicalColdResources.Prepare(core, Device, Raster, Sprite, Host, Creator, s.Vfs, s.System4, s.Title, s.Op, s.Settings, s.DrawMode, keys, new Sys4CanonicalColdResources.Options
        {
            ResetBlocks = o.ResetBlocks, PrepareInitialRootRun = o.PrepareInitialRootRun, PrepareStartupImages = o.PrepareStartupImages, PrepareOpening = o.PrepareOpening, ResumeOpening = o.ResumeOpening,
            FollowOp = o.FollowOp, FollowTitle = o.FollowTitle, BootSoundPresent = s.Sound != null, PrepareTitleImages = o.PrepareTitleImages, PrepareSharedCanvas = o.PrepareSharedCanvas,
            PrepareScriptSlots = o.PrepareScriptSlots, PrepareBackground = o.PrepareBackground, PrepareDeviceBindings = o.PrepareDeviceBindings, FollowConfig = o.FollowConfig
        });
        if (cold.Images != null) { var images = cold.Images; var packedKey = cold.PackedKey; PrepareImage = (id, divided) => images.Prepare(id, packedKey, divided, keys.Next()); PrepareKeyedImage = (id, k) => images.Prepare(id, k, false, keys.Next()); }
        if (o.PrepareStartupFont)
        {
            stage?.Invoke("script-closure", this);
            Sys4CanonicalScriptClosure.Prepare(vm, s.Vfs, s.System4, Closure, Unparsable, LocalTableTargets, o.PrepareScriptSlots ? s.ConstructorRandom : null, id => Adv?.PrepareScenario(id), new Sys4CanonicalScriptClosure.Options
            {
                PrepareScriptSlots = o.PrepareScriptSlots, PrepareBackground = o.PrepareBackground, FollowInit2 = o.FollowInit2, PrepareSharedCanvas = o.PrepareSharedCanvas, PrepareOpening = o.PrepareOpening,
                FollowOp = o.FollowOp, FollowTitle = o.FollowTitle, PrepareTitleImages = o.PrepareTitleImages, FollowConfig = o.FollowConfig, DebugFieldScript = o.DebugFieldScript, OpResource = s.OpResource, InitResource = s.InitResource, TitleResource = s.TitleResource, ScriptParsed = s.ScriptParsed, ScriptIdentities=s.ScriptIdentities,ScriptAdmission=s.ScriptAdmission,ColdScriptAllowed=s.ColdScriptAllowed
            });
            if (o.FollowInit2 && o.PrepareTitleImages && PrepareImage != null && Closure.ContainsKey(Sys4CanonicalMapImages.SetMapTex))
            {
                stage?.Invoke("map-images", this);
                MapImages = Sys4CanonicalMapImages.Prepare(Closure, Device!, Raster, Sprite, Creator, cold.Loader, PrepareImage, PrepareKeyedImage!, keys, o.PrepareBattle);
                if(o.PrepareBattle&&Closure.TryGetValue(Sys4CanonicalPartyImages.FellowResource,out var fellow))
                {
                    stage?.Invoke("party-images",this);
                    PartyImages=o.PrepareInteractiveParty?Sys4CanonicalPartyImages.PrepareInteractive(Closure,MapImages.MapFacts,cold.Loader!,PrepareImage):Sys4CanonicalPartyImages.PrepareEntry(Closure,MapImages.MapFacts,cold.Loader!,PrepareImage);
                }
                // 660 interactive FIELD menus: Info (FIELD focus12) image sources, after Party so shared item/skill images are reused.
                if(o.PrepareBattle&&o.PrepareInteractiveParty&&Closure.ContainsKey(Sys4CanonicalInfoImages.Info))
                {
                    stage?.Invoke("info-images",this);var watch=System.Diagnostics.Stopwatch.StartNew();
                    InfoImages=Sys4CanonicalInfoImages.Prepare(Closure,cold.Loader!,PrepareImage);InfoImagesMilliseconds=watch.Elapsed.TotalMilliseconds;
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
                }
            }
            stage?.Invoke("fonts", this);
            var fonts = Fonts = Sys4CanonicalFonts.Prepare(vm, sources, s.Settings, Closure, o.FollowInit2, o.PrepareCatalog, o.PrepareCatalog ? s.CatalogInputs : null);
            if (fonts.SizedNodes.Count > 0) Direct = Sys4CanonicalDirectText.Prepare(vm, sources, Writer, fonts.Session, fonts.Graph, Closure, DirectGlobals, DirectBanks);
        }
        if (o.ResetBlocks) Sys4CanonicalAdvText.ResetBlocks(vm, cold.AdvLayouts, core.Registry);
        if (Fonts != null && Fonts.SizedNodes.Count > 0)
        {
            stage?.Invoke("adv-text", this);
            var direct = Direct;
            Adv = Sys4CanonicalAdvText.Prepare(vm, cold.AdvLayouts, Writer, Fonts.Session, core.Registry, s.Settings, s.Vfs, Sys4ScriptParser.Parse(s.Vfs.ReadAllBytes("GSMES.BIN")), Fonts.SizedNodes, Closure, Unparsable,
                cold.Loader, PrepareImage, DirectGlobals, DirectBanks, direct == null ? null : texts => direct.PrepareStrings(texts), (IReadOnlyList<Sys4PreparedNativeDirectText>?)direct?.EllipseProfiles ?? Array.Empty<Sys4PreparedNativeDirectText>(),
                s.BeforeScenarioLoad, load => { var before=PreloadMilliseconds;Preload();load.PreloadMilliseconds=PreloadMilliseconds-before;s.ScenarioLoaded?.Invoke(load); },s.ScriptIdentities,
                o.PrepareInteractiveParty ? Sys4CanonicalPartyText.Inspect(Closure) : null);
        }
    }

    // Step 8, after the host's own instruction observers are registered: the LOGO (and OP) modal movie sources from their authored 0x20F sites, the movie stack, and the
    // battle-entry preparation when the battle profile is enabled.
    internal void AttachMovies()
    {
        if(failedMovieConstruction!=null)throw new InvalidOperationException("Movie construction retry refused while retirement is unproved.",failedMovieConstruction);
        if(Movies!=null)throw new InvalidOperationException("Canonical movie owner already attached.");
        var s = seams; var o = options;
        if (!o.PlayOpening) return;
        Require(o.ResumeOpening, "actual modal entry requires complete canonical authored wait/resume profile");
        var logo = Sys4ScriptParser.Parse(s.Vfs.ResolveNumeric(Sys4CanonicalColdResources.LogoResource).ReadAllBytes());
        var sources = new List<Sys4BattleMovieCatalog.Source> { ModalSource(logo) };
        if (o.FollowOp) sources.Add(ModalSource(s.Op!));
        if(o.PrepareInteractiveParty)sources.AddRange(Sys4CanonicalPartyMovies.Inspect(Closure).Sources);
        Sys4CanonicalMovieStack movies;
        try { movies = Movies = Sys4CanonicalMovieStack.Create(Core, Device!, s.Vfs, s.MovieHelper, sources, s.OpeningMovieDeadlineMilliseconds, true); }
        catch(Sys4CanonicalMovieStack.ConstructionCleanupFailure failure) { RetainFailedMovieConstruction(failure);throw; }
        if (o.PrepareBattle && Closure.TryGetValue(Sys4CanonicalMapImages.Btl, out var btl))
            movies.AttachBattleEntryPreparation(Core.Vm, btl.Script, () => Sys4ScriptParser.Parse(s.Vfs.ReadAllBytes("BTANINIT.BIN")), s.BattleMovieDeadlineMilliseconds, s.BattleMoviesStarting, s.BattleMoviesFinished);
    }

    // A modal 0x20F (resource, slot 42, flags 0x20004) into the authored 1024x576 movie canvas (LOGO 0x1F8@688 / OP 0x1F8@64, checked by the cold resources).
    private static Sys4BattleMovieCatalog.Source ModalSource(Sys4Script script)
    {
        var movie = script.Instructions.Single(i => i.Opcode == 0x20f);
        Require(movie.Arguments.All(a => a.Type == 0) && movie.Argument(1).RawValue == 42 && movie.Argument(2).RawValue == 0x20004, "authored modal 0x20F operands (slot 42, flags 0x20004)");
        return new Sys4BattleMovieCatalog.Source(unchecked((int)movie.Argument(0).RawValue), Sys4CanonicalDeviceStack.Width, Sys4CanonicalDeviceStack.Height);
    }

    public void Dispose()
    {
        if(failedMovieConstruction!=null)throw new InvalidOperationException("Device retirement refused while movie retirement is unproved.",failedMovieConstruction);
        Device?.Dispose();
    }
}

}
