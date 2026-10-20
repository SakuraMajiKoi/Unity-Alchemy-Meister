#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Vfs;

namespace Kamidori.Runtime
{
// Shared development bootstrap, not default frontend activation. Source guards,
// persistence, visible player/input and native timing acceptance remain gates.
// No Tools paths, fixture clock, legacy VM or transplanted state live here.
internal sealed class Sys4CanonicalBootstrapClient : IDisposable
{
    // The external owner must retain borrowed input/window dependencies when a
    // failed factory could not retire its native graph. Ownership is observable
    // even when the factory never returned a client.
    internal sealed class IncompleteRetirement : AggregateException
    {
        internal Sys4CanonicalBootstrapClient Client {get;}
        internal IncompleteRetirement(Sys4CanonicalBootstrapClient client,params Exception[] failures)
            :base("Canonical bootstrap has retained live dependencies.",failures) { Client=client; }
    }
    internal enum Profile { Logo, FirstBattle, FieldDevelopment }
    internal sealed class Host
    {
        internal ISys4NativeDeviceInputHost DeviceInput = null!; // borrowed
        internal ISys4NativeBgmFadeBackend FallbackBgm = null!; // borrowed
        internal Sys4CanonicalSessionCore.RangeHostFactory RangeHost = null!;
        internal Sys4CanonicalDeviceStack.PresentHooks PresentHooks = null!;
        internal string MovieHelper = "", MovieHelperSha256 = "";
        internal string CodecWorker = "", CodecWorkerSha256 = "", CodecDll = "", CodecDllSha256 = "";
        internal IntPtr SoundWindow; // borrowed, validated by Sound before use
        internal bool AllowHiddenSoundFixtureWindow, DiagnosticMute;
        internal Sys4NativePcmPrecision? MainThreadPrecision;
        // An explicit projection, not a recovered native absolute epoch. The
        // caller must retain its provenance; no silent origin1000 default.
        internal uint InitialHostTimeAdvance;
        internal Sys4CanonicalDevelopmentProfile? Development;
        internal string OriginProvenance = "", InputProvenance = "", RangeProvenance = "";
        internal Action<string> TransitionReports = _ => { };
        // Optional observations reuse the established route controller; they do
        // not replace preparation, source admission, clocks or owner retirement.
        internal Action<int,VfsEntry,byte[],Sys4Script>? ScriptParsed;
        internal Action<Sys4CanonicalAdvText.ScenarioLoad>? ScenarioLoaded;
        internal Action<Sys4CanonicalMovieStack.BattlePreparation>? BattleMoviesStarting, BattleMoviesFinished;
        // Publication belongs to the Unity consumer; keep the caller's borrowed
        // capabilities/observers intact rather than mutate a reused Host record.
        internal Host WithPresentation(Sys4CanonicalDeviceStack.PresentHooks hooks)
        {
            if(hooks==null)throw new ArgumentNullException(nameof(hooks));
            var before=PresentHooks?.BeforePresent;var after=PresentHooks?.Presented;
            var copy=(Host)MemberwiseClone();
            copy.PresentHooks=new Sys4CanonicalDeviceStack.PresentHooks {
                BeforePresent=()=>{hooks.BeforePresent?.Invoke();before?.Invoke();},
                Presented=(start,duration)=>{after?.Invoke(start,duration);hooks.Presented?.Invoke(start,duration);}
            };
            return copy;
        }
    }
    private static readonly List<Sys4CanonicalBootstrapClient> failedRetirements = new();
    private Sys4NativeTimingHost? timing;
    internal Sys4CanonicalDevelopmentTiming? DevelopmentTiming {get;private set;}
    private Sys4CanonicalSoundHost? sound;
    private Sys4CanonicalLoopMusicPreparation? loopMusic;
    private Sys4CanonicalSession? prepared;
    private bool retired;
    private Exception? retirementFailure;
    internal GameSession Game { get; }
    internal Sys4CanonicalSession Prepared => prepared ?? throw new InvalidOperationException("Bootstrap is not prepared.");
    internal Sys4CanonicalBootstrapInputs Inputs { get; private set; } = null!;
    internal WorkspaceHostClockJournal Journal { get; private set; } = null!;
    internal uint ConstructorMilliseconds { get; private set; }
    internal Sys4CanonicalCatalogInputCapture? Catalog { get; private set; }
    internal string OriginProvenance { get; private set; } = "";
    internal string InputProvenance { get; private set; } = "";
    internal string RangeProvenance { get; private set; } = "";
    internal string SelectedBattleMusicPreparation { get; private set; } = "not-requested";
    internal int StartupMusicPrepared { get; private set; }
    internal int StartupSeRetained { get; private set; }
    internal Sys4CanonicalRegisteredSources? RegisteredSources {get;private set;}
    // Borrowed diagnostic view. The client remains the sole retirement owner.
    internal Sys4CanonicalSoundHost? Sound => sound;
    internal int LoopMusicPrepared=>loopMusic?.Started??0;
    private Sys4CanonicalBootstrapClient(GameSession game) { Game = game; }

    internal static void ValidateHost(Host host, Profile profile)
    {
        if(host == null) throw new ArgumentNullException(nameof(host));
        if(profile != Profile.Logo && profile != Profile.FirstBattle && profile != Profile.FieldDevelopment) throw new ArgumentOutOfRangeException(nameof(profile));
        if((profile==Profile.FieldDevelopment)!=(host.Development!=null))throw new InvalidOperationException("Development timing must belong only to the explicit FIELD development profile.");
        if(host.DeviceInput == null || host.FallbackBgm == null || host.RangeHost == null || host.PresentHooks == null || host.TransitionReports == null)
            throw new ArgumentException("Explicit input, range, BGM and publication capabilities are required.");
        if(string.IsNullOrWhiteSpace(host.OriginProvenance) || string.IsNullOrWhiteSpace(host.InputProvenance) || string.IsNullOrWhiteSpace(host.RangeProvenance))
            throw new ArgumentException("Clock origin, input and range provenance are required.");
        if(profile != Profile.Logo && host.SoundWindow == IntPtr.Zero && !host.AllowHiddenSoundFixtureWindow)
            throw new InvalidOperationException("First-battle Sound requires a supplied game-owned window.");
        if(profile != Profile.Logo && !host.MainThreadPrecision.HasValue)
            throw new InvalidOperationException("Explicit main-thread PCM precision provenance is required.");
        CheckFile(host.MovieHelper,host.MovieHelperSha256);
        if(profile != Profile.Logo) { CheckFile(host.CodecWorker,host.CodecWorkerSha256); CheckFile(host.CodecDll,host.CodecDllSha256); }
    }
    private static void CheckFile(string path,string expected)
    {
        if(string.IsNullOrWhiteSpace(path) || expected.Length != 64) throw new ArgumentException("Explicit helper path and SHA256 are required.");
        using var file = File.OpenRead(path); using var hash = SHA256.Create();
        var actual = BitConverter.ToString(hash.ComputeHash(file)).Replace("-","");
        if(!string.Equals(actual,expected,StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Bootstrap helper identity mismatch.");
    }

    // This factory creates the fresh GameSession as well as its canonical graph,
    // so adoption cannot accidentally target a legacy/in-progress input epoch.
    internal static Sys4CanonicalBootstrapClient Prepare(IReadOnlyVfs vfs,Host host,Profile profile,int instructionBudget,int frameLimit)
    {
        if(vfs == null) throw new ArgumentNullException(nameof(vfs));
        if(instructionBudget <= 0 || frameLimit <= 0) throw new ArgumentOutOfRangeException(nameof(instructionBudget));
        ValidateHost(host,profile); // no VFS reads, native allocation or worker before preflight
        var registered=profile!=Profile.Logo?Sys4CanonicalRegisteredSources.Read(vfs):null;
        if(registered!=null)vfs=registered.Guard(vfs);
        var client = new Sys4CanonicalBootstrapClient(new GameSession(vfs) { InstructionLimitPerFrame = instructionBudget, FrameLimit = frameLimit });
        client.RegisteredSources=registered;
        try
        {
            client.Build(vfs,host,profile);
            client.Game.AttachCanonicalOwner(new Sys4CanonicalGameSessionOwner(client.Prepared,client.RetireResources));
            return client;
        }
        catch(Exception setup)
        {
            if(setup is Sys4CanonicalSession.ConstructionCleanupFailure failed)
            {
                // Its device retirement already failed. Retain every dependent
                // owner; never retry it or tear Sound out from under that graph.
                client.prepared=failed.PartialOwner;client.retired=true;client.retirementFailure=setup;
                failedRetirements.Add(client);throw new IncompleteRetirement(client,setup);
            }
            if(setup is Sys4CanonicalSoundHost.ConstructionCleanupFailure failedSound)client.sound=failedSound.PartialOwner;
            try { client.RetireResources(); } catch(Exception cleanup) { throw new IncompleteRetirement(client,setup,cleanup); }
            throw;
        }
    }
    private void Build(IReadOnlyVfs vfs,Host host,Profile profile)
    {
        var battle = profile != Profile.Logo;
        OriginProvenance = host.OriginProvenance; InputProvenance = host.InputProvenance; RangeProvenance = host.RangeProvenance;
        Inputs = Sys4CanonicalBootstrapInputs.Read(vfs,battle,battle);
        var settings = Inputs.CopySettings();
        timing = new Sys4NativeTimingHost();
        if(!timing.Ready.Wait(60000)) throw new TimeoutException("Owned startup timing worker readiness deadline.");
        timing.Ready.GetAwaiter().GetResult();
        // 413E50 constructor seed source: actual timeGetTime observation, retained
        // independently of the later journal origin. Cold preparation is not frozen.
        ConstructorMilliseconds = host.Development?.ConstructorMilliseconds??timing.Sample();
        if(host.Development!=null)DevelopmentTiming=new Sys4CanonicalDevelopmentTiming(host.Development,timing.Sample,timing.StartShortSleep,timing.ShortSleepCompleted,timing.SleepTail,timing.SleepModal,timing.SleepTimedBranch);
        if(battle)
        {
            sound = new Sys4CanonicalSoundHost(vfs,settings,host.CodecWorker,host.CodecWorkerSha256,host.CodecDll,
                host.SoundWindow,host.AllowHiddenSoundFixtureWindow,host.DiagnosticMute,host.MainThreadPrecision!.Value);
            if(sound.BootResult != 1 || sound.Config.NoSetMusic != 3 || sound.Config.Music != Sys4NativeStartupSoundConfig.PcmMusicSelector || !sound.Protocol.Control408Present)
                throw new NotSupportedException("Supported first-run PCM Sound profile is unavailable.");
            // All loop preparation registers the exact Sound candidate task.
            // One coordinator deduplicates FIELD alternatives and B7/BF IDs.
            loopMusic=new Sys4CanonicalLoopMusicPreparation(sound.PrepareBattleMusicCandidate,sound.Streams.IsPendingOrUnclaimed,60000);
            foreach(var i in Inputs.Title!.Instructions)
                if(i.Opcode==0xb9 && i.ArgumentCount>=1 && i.Argument(0).Type==0 && sound.PrepareMusic(unchecked((int)i.Argument(0).RawValue),0,out var completion))
                {
                    if(completion==null)throw new InvalidOperationException("TITLE music preparation has no completion owner.");
                    if(!completion.Wait(60000))throw new TimeoutException("Owned TITLE music preparation deadline.");
                    completion.GetAwaiter().GetResult();
                    StartupMusicPrepared++;
                }
        }
        prepared = Sys4CanonicalSession.Build(new Sys4CanonicalSession.Seams {
            Vfs=vfs,System4=Inputs.System4,Settings=settings,DrawMode=Inputs.DrawMode,Op=Inputs.Op,Title=Inputs.Title,
            OpResource=Inputs.OpScriptResource,InitResource=Inputs.InitResource,TitleResource=Inputs.TitleResource,
            RangeHost=host.RangeHost,InitialHostTimeAdvance=host.InitialHostTimeAdvance,
            InputOrdinal=()=>Game.NativeInputOrdinal,DeviceInput=host.DeviceInput,FallbackBgm=host.FallbackBgm,
            ScriptAdmission=RegisteredSources==null?null:RegisteredSources.DemandNumeric,
            ColdScriptAllowed=RegisteredSources==null?null:RegisteredSources.CanPrepareCold,
            Clock=vm=>{var recorded=DevelopmentTiming!=null?DevelopmentTiming.Record(Game.NativeInputOrdinal,vm.TimerState.VirtualTimeMilliseconds):timing.Record(Game.NativeInputOrdinal,vm.TimerState.VirtualTimeMilliseconds);Journal=recorded.Journal;return recorded.Clock;},
            ConstructorRandom=Sys4NativeConstructorRandom.Prepare(ConstructorMilliseconds),
            CatalogInputs=()=>{Catalog=Sys4CanonicalCatalogInputCapture.Capture(settings);return Catalog.CreateInputs();},
            Sound=sound==null?null:new Sys4CanonicalSession.SoundSeam { Music=sound.Music,Se=sound.Se,Protocol=sound.Protocol,Pcm=sound.PcmSound,MusicSelector=sound.Config.Music,VoiceEnabled414=sound.Config.VoiceEnabled414 },
            PresentHooks=host.PresentHooks,TransitionReports=host.TransitionReports,MovieHelper=host.MovieHelper,
            ScriptParsed=host.ScriptParsed,ScriptIdentities=Inputs.Scripts,ScenarioLoaded=load=>{
                // Already source-admitted parse-only closure, before returning
                // to VM execution. No Tools route IDs or speculative VM state.
                var watch=System.Diagnostics.Stopwatch.StartNew();PrepareScenarioMusic(load);load.MusicMilliseconds=watch.Elapsed.TotalMilliseconds;host.ScenarioLoaded?.Invoke(load);
            },
            BattleMoviesStarting=p=>{PrepareBattleMusic();host.BattleMoviesStarting?.Invoke(p);},
            BattleMoviesFinished=host.BattleMoviesFinished
        },new Sys4CanonicalSession.Options {
            ResetBlocks=true,PrepareStartupImages=true,PrepareStartupFont=true,PrepareDeviceBindings=true,PrepareBackground=true,PrepareScriptSlots=true,
            PrepareSharedCanvas=true,FollowInit2=true,PrepareCatalog=true,PrepareInitialRootRun=true,PrepareOpening=true,RenderOpening=true,
            ResumeOpening=true,PlayOpening=true,FollowOp=battle,FollowTitle=battle,PrepareTitleImages=battle,PrepareBattle=battle,PrepareInteractiveParty=profile==Profile.FieldDevelopment,DebugFieldScript=host.Development?.DebugFieldScript??0
        });
        Prepared.AttachMovies();
        // Retain authored literal SE resources already in the prepared closure;
        // do not read a Tools route/scenario list or speculate future VM state.
        if(sound != null)
        {
            var ids = new HashSet<int>();
            void Retain(Sys4Script script)
            {
                foreach(var i in script.Instructions)
                    if(i.Opcode==0xb4 && i.ArgumentCount>=1 && i.Argument(0).Type==0 && ids.Add(unchecked((int)i.Argument(0).RawValue)))
                        if(sound.Catalog.RetainResource(unchecked((int)i.Argument(0).RawValue)))StartupSeRetained++;
            }
            if(Inputs.Title != null) Retain(Inputs.Title);
            foreach(var resolved in Prepared.Closure.Values) Retain(resolved.Script);
            // Established SC0000 literal B7/BF loop1 preparation, on the same
            // guarded VFS already used by its cold ADV/text producer. No body
            // executes and no live channel/RNG/input/clock observation is added.
            if(!Prepared.Closure.TryGetValue(Sys4CanonicalMapImages.Field,out var field))throw new InvalidOperationException("Admitted FIELD required for battle music alternatives.");
            loopMusic!.PrepareIds(Sys4BattleMusicPreparationCandidates.Collect(field.Script));
            loopMusic.PrepareScript(Sys4ScriptParser.Parse(vfs.ResolveNumeric(Sys4CanonicalColdResources.Sc0000Resource).ReadAllBytes()));
            foreach(var resolved in Prepared.Closure.Values)loopMusic.PrepareScript(resolved.Script);
        }
    }
    private void PrepareScenarioMusic(Sys4CanonicalAdvText.ScenarioLoad load)
    {
        if(loopMusic==null)throw new InvalidOperationException("Scenario preparation requires the shared Sound owner.");
        var ids=new HashSet<int>(load.Added){load.Id};
        foreach(var id in ids)
        {
            RegisteredSources?.DemandNumeric(id);
            if(!Prepared.Closure.TryGetValue(id,out var resolved))throw new InvalidOperationException("Admitted scenario script is unavailable for literal music preparation.");
            loopMusic.PrepareScript(resolved.Script);
        }
    }
    private void PrepareBattleMusic()
    {
        if(sound == null)throw new InvalidOperationException("Battle preparation requires the shared Sound owner.");
        if(!Prepared.Core.Vm.TryGetGlobalInteger(0x4FDC4,out var id))throw new InvalidOperationException("Authored selected battle music global is unavailable.");
        // Existing FIELD-to-BTL contract: BTL reads G4FDC4 without writing it.
        if(!sound.PrepareSelectedBattleMusic(id,1,out var completion,out _)) { SelectedBattleMusicPreparation="ineligible-native-load-fallback";return; }
        if(completion == null) throw new InvalidOperationException("Selected battle music has no completion owner.");
        if(!completion.Wait(60000)) throw new TimeoutException("Owned selected battle music preparation deadline.");
        completion.GetAwaiter().GetResult();
        SelectedBattleMusicPreparation="completed";
    }
    private void RetireResources()
    {
        if(retired) { if(retirementFailure != null) throw new InvalidOperationException("Bootstrap retirement previously failed.",retirementFailure); return; }
        retired=true;
        try
        {
            prepared?.Movies?.Dispose(); prepared?.Dispose(); sound?.Dispose();
            if(timing != null)
            {
                var completion=timing.RetireAsync();
                if(!completion.Wait(60000)) throw new TimeoutException("Owned timing worker retirement deadline.");
                completion.GetAwaiter().GetResult();
            }
        }
        catch(Exception failure) { retirementFailure=failure;failedRetirements.Add(this);throw; }
    }
    public void Dispose() { if(Game.HasCanonicalSession) Game.EndCanonicalSession(); else RetireResources(); }
}
}
