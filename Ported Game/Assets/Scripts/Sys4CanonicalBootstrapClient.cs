#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Vfs;

namespace Kamidori.Runtime
{
// 966: runs the steps of a start in their order and keeps the time of each. It never changes the order or leaves a step out. All of it on one thread.
internal sealed class Sys4StartRunner966
{
    private readonly IEnumerator<Sys4StartStep966> steps;
    internal sealed class Cost{internal string Name="";internal double Milliseconds,Longest,Waited;internal int Slices,LongestAt;}
    internal readonly List<Cost> Costs=new List<Cost>(); // in order of first use
    private readonly List<(string Name,Action Work)> last=new List<(string,Action)>();private int lastDone;
    private Sys4StartStep966? waiting;private long waitBegan;
    private System.Runtime.ExceptionServices.ExceptionDispatchInfo? failure;private bool abandoned;
    internal bool Completed{get;private set;}
    internal bool Pending=>!Completed&&!abandoned;
    internal Sys4StartRunner966(IEnumerator<Sys4StartStep966> steps){this.steps=steps??throw new ArgumentNullException(nameof(steps));}
    private static double Since(long began)=>(System.Diagnostics.Stopwatch.GetTimestamp()-began)*1000.0/System.Diagnostics.Stopwatch.Frequency;
    private Cost Of(string name){foreach(var c in Costs)if(c.Name==name)return c;var made=new Cost{Name=name};Costs.Add(made);return made;}
    // The host's own last work of a start: at once when nothing is left, otherwise after the last step.
    internal void Last(string name,Action work){if(Completed)work();else last.Add((name,work));}
    // A closed or failed start runs no further step. Its helpers belong to the session, which waits for them.
    internal void Abandon()=>abandoned=true;
    private bool Next(out Sys4StartStep966 step)
    {
        step=default;if(abandoned||Completed)return false;
        failure?.Throw(); // a failed start stays failed, whoever asks next
        long began=System.Diagnostics.Stopwatch.GetTimestamp();
        try
        {
            if(steps.MoveNext())step=steps.Current;
            else if(lastDone<last.Count){var own=last[lastDone++];own.Work();step=new Sys4StartStep966(own.Name);}
            else{Completed=true;return false;}
        }
        catch(Exception e){failure=System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e);throw;}
        double ms=Since(began);var cost=Of(step.Name);cost.Milliseconds+=ms;if(ms>cost.Longest){cost.Longest=ms;cost.LongestAt=cost.Slices;}cost.Slices++;return true;
    }
    internal void RunToEnd(bool untilFirstPass=false)
    {
        if(waiting is {} open){Join(open);waiting=null;}
        while(Next(out var at)){if(untilFirstPass&&at.IsFirstPass)return;if(at.Until!=null&&!at.Until.IsCompleted)Join(at);}
    }
    private void Join(Sys4StartStep966 at){long began=System.Diagnostics.Stopwatch.GetTimestamp();at.Join966();Of(at.Name).Waited+=Since(began);}
    // Steps for about this long; a step that waits for a helper gives the time back.
    internal void RunFor(double milliseconds)
    {
        long began=System.Diagnostics.Stopwatch.GetTimestamp();
        do
        {
            if(waiting is {} at)
            {
                // Past its deadline the step itself reports the missing helper.
                if(at.Until!=null&&!at.Until.IsCompleted&&Since(waitBegan)<at.DeadlineMilliseconds)return;
                waiting=null;
            }
            if(!Next(out var next))return;
            if(next.Until!=null&&!next.Until.IsCompleted){waiting=next;waitBegan=System.Diagnostics.Stopwatch.GetTimestamp();}
        }
        while(Since(began)<milliseconds);
    }
    // Numbers only: time, longest slice (@ its number) and waiting time of each step in milliseconds.
    internal string Report()=>string.Join(" ",Costs.Select(c=>c.Name+"="+c.Milliseconds.ToString("F1",System.Globalization.CultureInfo.InvariantCulture)+"/"+c.Longest.ToString("F1",System.Globalization.CultureInfo.InvariantCulture)+
        (c.LongestAt>0?"@"+c.LongestAt:"")+(c.Waited>0?"+"+c.Waited.ToString("F1",System.Globalization.CultureInfo.InvariantCulture):"")));
}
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
        internal byte[]? QueueAlpha201,QueueBlur203;
        internal string CodecWorker = "", CodecWorkerSha256 = "", CodecDll = "", CodecDllSha256 = "";
        internal IntPtr SoundWindow; // borrowed, validated by Sound before use
        internal bool AllowHiddenSoundFixtureWindow, DiagnosticMute;
        internal Sys4NativePcmPrecision? MainThreadPrecision;
        internal Sys4NativeSoundInput724? StoredSoundInput739; // Explicit development-only original-input startup.
        internal Sys4NativeSharedProfile952? SharedProfile952; // Maps, catalog use and read text of one process start; excludes SharedStartup767.
        internal Sys4NativeSharedStartup767? SharedStartup767; // Prepared immutable development-only maps; no file writes.
        // An explicit projection, not a recovered native absolute epoch. The
        // caller must retain its provenance; no silent origin1000 default.
        internal uint InitialHostTimeAdvance;
        internal Sys4CanonicalDevelopmentProfile? Development;
        // 966: the caller runs passes with the owner's StepFrame/PresentFrame and accepts that the rest of a Title start is prepared behind the
        // authored wait of the disclaimer. Until StartSteps966.Completed only what the first pass needs is there.
        internal bool OverlapStart966;
        // 667 optional setup timeline observer (stage names only).
        internal Action<string>? StageReached;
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
    internal bool SelectedBattleMusicReused { get; private set; }
    internal string SelectedBattleMusicMiss { get; private set; } = "";
    internal int SelectedBattleMusicId { get; private set; } = -1;
    internal int StartupMusicPrepared { get; private set; }
    internal int StartupSeRetained { get; private set; }
    internal Sys4CanonicalRegisteredSources? RegisteredSources {get;private set;}
    private Sys4CanonicalResourceAvailability689 resourceAvailability=null!;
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
        var actual = BitConverter.ToString(Sys4Sha256Bytes961.Hash(File.ReadAllBytes(path))).Replace("-","");
        if(!string.Equals(actual,expected,StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Bootstrap helper identity mismatch.");
    }

    // This factory creates the fresh GameSession as well as its canonical graph,
    // so adoption cannot accidentally target a legacy/in-progress input epoch.
    internal static Sys4CanonicalBootstrapClient Prepare(IReadOnlyVfs vfs,Host host,Profile profile,int instructionBudget,int frameLimit)
    {
        if(vfs == null) throw new ArgumentNullException(nameof(vfs));
        if(instructionBudget <= 0 || frameLimit <= 0) throw new ArgumentOutOfRangeException(nameof(instructionBudget));
        ValidateHost(host,profile); // no VFS reads, native allocation or worker before preflight
        if(profile!=Profile.Logo)Sys4CanonicalDeviceStack.QueryAhead964();
        IDisposable? stamps964=(vfs as IReadOnlyVfsFileStamps953)?.KeepFileStamps953(); // one metadata read per file for the whole start, as in a load
        try
        {
            var client=Prepare966(vfs,host,profile,instructionBudget,frameLimit);
            if(client.StartSteps966.Pending){client.stamps966=stamps964;stamps964=null;client.StartSteps966.Last("file-stamps",client.EndStamps966);}
            return client;
        }
        finally{stamps964?.Dispose();}
    }
    private IDisposable? stamps966; // kept while a start still prepares behind the disclaimer
    private void EndStamps966(){var kept=stamps966;stamps966=null;kept?.Dispose();}
    private static Sys4CanonicalBootstrapClient Prepare966(IReadOnlyVfs vfs,Host host,Profile profile,int instructionBudget,int frameLimit)
    {
        var resourceAvailability=new Sys4CanonicalResourceAvailability689(vfs);
        var registered=profile!=Profile.Logo?Sys4CanonicalRegisteredSources.Read(vfs):null;
        if(registered!=null)vfs=registered.Guard(vfs);
        var client = new Sys4CanonicalBootstrapClient(new GameSession(vfs) { InstructionLimitPerFrame = instructionBudget, FrameLimit = frameLimit });
        client.RegisteredSources=registered;
        client.resourceAvailability=resourceAvailability;
        try
        {
            client.StartSteps966=new Sys4StartRunner966(client.Build(vfs,host,profile));
            client.StartSteps966.RunToEnd(untilFirstPass:host.OverlapStart966);
            client.StartOverlap966=new Sys4StartOverlap966(client.StartSteps966,client.Prepared);
            client.Game.AttachCanonicalOwner(new Sys4CanonicalGameSessionOwner(client.Prepared,client.RetireResources){Start966=client.StartOverlap966});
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
    // 966: the start as a list of steps in a fixed order, with the main-thread time of each.
    internal Sys4StartRunner966 StartSteps966{get;private set;}=null!;
    internal Sys4StartOverlap966 StartOverlap966{get;private set;}=null!;
    private IEnumerator<Sys4StartStep966> Build(IReadOnlyVfs vfs,Host host,Profile profile)
    {
        var battle = profile != Profile.Logo;
        OriginProvenance = host.OriginProvenance; InputProvenance = host.InputProvenance; RangeProvenance = host.RangeProvenance;
        Inputs = Sys4CanonicalBootstrapInputs.Read(vfs,battle,battle);
        var settings = Inputs.CopySettings();
        if(host.StoredSoundInput739!=null&&host.Development==null)throw new InvalidOperationException("Stored Sound739 requires an explicit development profile.");
        if(host.SharedStartup767!=null&&host.Development==null)throw new InvalidOperationException("Shared startup767 requires an explicit development profile.");
        if(host.SharedProfile952!=null&&(host.Development==null||host.SharedStartup767!=null))throw new InvalidOperationException("Shared profile952 requires an explicit development profile and is the only shared start owner.");
        host.SharedProfile952?.Maps?.RequireIdentity(Sys4NativeGameAdmission711.FromIndex(settings).GameIdentity.Span);
        host.SharedStartup767?.RequireIdentity(Sys4NativeGameAdmission711.FromIndex(settings).GameIdentity.Span);
        timing = new Sys4NativeTimingHost();
        if(!timing.Ready.Wait(60000)) throw new TimeoutException("Owned startup timing worker readiness deadline.");
        timing.Ready.GetAwaiter().GetResult();host.StageReached?.Invoke("timing-ready");
        yield return new Sys4StartStep966("inputs-timing");
        // 413E50 constructor seed source: actual timeGetTime observation, retained
        // independently of the later journal origin. Cold preparation is not frozen.
        ConstructorMilliseconds = host.Development?.ConstructorMilliseconds??timing.Sample();
        if(host.Development!=null)DevelopmentTiming=new Sys4CanonicalDevelopmentTiming(host.Development,timing.Sample,timing.StartShortSleep,timing.ShortSleepCompleted,timing.SleepTail,timing.SleepModal,timing.SleepTimedBranch);
        var titleMusic963=new List<System.Threading.Tasks.Task>();
        if(battle)
        {
            sound = new Sys4CanonicalSoundHost(vfs,settings,host.CodecWorker,host.CodecWorkerSha256,host.CodecDll,
                host.SoundWindow,host.AllowHiddenSoundFixtureWindow,host.DiagnosticMute,host.MainThreadPrecision!.Value,host.StoredSoundInput739);
            if(sound.BootResult != 1 || sound.Config.NoSetMusic != 3 || sound.Config.Music != Sys4NativeStartupSoundConfig.PcmMusicSelector || !sound.Protocol.Control408Present)
                throw new NotSupportedException("Supported first-run PCM Sound profile is unavailable.");
            // All loop preparation registers the exact Sound candidate task.
            // One coordinator deduplicates FIELD alternatives and B7/BF IDs.
            loopMusic=new Sys4CanonicalLoopMusicPreparation(sound.PrepareBattleMusicCandidate,sound.Streams.IsPendingOrUnclaimed,60000);
            foreach(var i in Inputs.Title!.Instructions)
                if(i.Opcode==0xb9 && i.ArgumentCount>=1 && i.Argument(0).Type==0 && sound.PrepareMusic(unchecked((int)i.Argument(0).RawValue),0,out var completion))
                {
                    if(completion==null)throw new InvalidOperationException("TITLE music preparation has no completion owner.");
                    titleMusic963.Add(completion); // 963: decoded by its worker beside the session build; joined below, before any music can be used
                }
        }
        yield return new Sys4StartStep966("sound");
        System.Threading.Tasks.Task<List<int>>? musicIds966=null;
        List<int> MusicIds(IReadOnlyDictionary<int,Sys4ResolvedScript> closure)
            {
            if(!closure.TryGetValue(Sys4CanonicalMapImages.Field,out var field))throw new InvalidOperationException("Admitted FIELD required for battle music alternatives.");
            var ids=new List<int>(Sys4BattleMusicPreparationCandidates.Collect(field.Script));
            ids.AddRange(Sys4CanonicalLoopMusicPreparation.Collect(Sys4ScriptParser.Parse(vfs.ResolveNumeric(Sys4CanonicalColdResources.Sc0000Resource).ReadAllBytes())));
            foreach(var resolved in closure.Values)ids.AddRange(Sys4CanonicalLoopMusicPreparation.Collect(resolved.Script));
            if(host.Development?.PrepareRoomOverview689==true)ids.AddRange(Sys4CanonicalRoomPreparation689.MusicIds(closure));
            return ids.Distinct().ToList(); // 965: a track that failed already must not refuse the start at its next mention
    }
        // Until the session is complete it retires itself when a step fails; from then on it belongs to this client.
        var built966 = Sys4CanonicalSession.Begin966(new Sys4CanonicalSession.Seams {
            QueueAlpha201=host.QueueAlpha201,QueueBlur203=host.QueueBlur203,SharedStartup767=host.SharedStartup767,SharedProfile952=host.SharedProfile952,
            Vfs=vfs,System4=Inputs.System4,Settings=settings,DrawMode=Inputs.DrawMode,Op=Inputs.Op,Title=Inputs.Title,
            OpResource=Inputs.OpScriptResource,InitResource=Inputs.InitResource,TitleResource=Inputs.TitleResource,
            RangeHost=host.RangeHost,InitialHostTimeAdvance=host.InitialHostTimeAdvance,
            InputOrdinal=()=>Game.NativeInputOrdinal,DeviceInput=host.DeviceInput,FallbackBgm=host.FallbackBgm,
            RegisteredAdmission698=RegisteredSources,ScriptAdmission=RegisteredSources==null?null:RegisteredSources.DemandNumeric,
            ResourceExists=resourceAvailability.Exists,
            ColdScriptAllowed=id=>(host.Development?.PrepareRoomOverview689!=true||Sys4CanonicalRoomPreparation689.AllowsCold(id,host.Development?.PrepareAppendix691==true,host.Development?.PrepareGallery693==true,host.Development?.PrepareReplay696==true))&&(RegisteredSources?.CanPrepareCold(id)??true),
            Clock=vm=>{var recorded=DevelopmentTiming!=null?DevelopmentTiming.Record(Game.NativeInputOrdinal,vm.TimerState.VirtualTimeMilliseconds):timing.Record(Game.NativeInputOrdinal,vm.TimerState.VirtualTimeMilliseconds);Journal=recorded.Journal;return recorded.Clock;},
            ConstructorRandom=Sys4NativeConstructorRandom.Prepare(ConstructorMilliseconds),
            CatalogInputs=()=>{Catalog=Sys4CanonicalCatalogInputCapture.Capture(settings);return Catalog.CreateInputs();},
            Sound=sound==null?null:new Sys4CanonicalSession.SoundSeam { Music=sound.Music,Se=sound.Se,Voice968=sound.Voice968,Protocol=sound.Protocol,Pcm=sound.PcmSound,MusicSelector=sound.Config.Music,VoiceEnabled414=sound.Config.VoiceEnabled414,StoredInput739=host.StoredSoundInput739 },
            PresentHooks=host.PresentHooks,TransitionReports=host.TransitionReports,MovieHelper=host.MovieHelper,
            ScriptParsed=host.ScriptParsed,ScriptIdentities=Inputs.Scripts,ScenarioLoaded=load=>{
                // Already source-admitted parse-only closure, before returning
                // to VM execution. No Tools route IDs or speculative VM state.
                var watch=System.Diagnostics.Stopwatch.StartNew();PrepareScenarioMusic(load);load.MusicMilliseconds=watch.Elapsed.TotalMilliseconds;host.ScenarioLoaded?.Invoke(load);
            },
            BattleMoviesStarting=p=>{PrepareBattleMusic();host.BattleMoviesStarting?.Invoke(p);},
            BattleMoviesFinished=host.BattleMoviesFinished
        },new Sys4CanonicalSession.Options {
            ResetBlocks=true,PrepareStartupImages=true,PrepareStartupFont=true,PrepareDeviceBindings=true,PrepareBackground=true,PrepareScriptSlots=true,UseNativeType3=host.Development?.UseNativeType3==true,PrepareRoomOverview689=host.Development?.PrepareRoomOverview689==true,PrepareAppendix691=host.Development?.PrepareAppendix691==true,PrepareGallery693=host.Development?.PrepareGallery693==true,PrepareReplay696=host.Development?.PrepareReplay696==true,PrepareReplayPlayback698=host.Development?.PrepareReplayPlayback698==true,DeferImages963=host.Development?.DeferImages963==true,SceneSafety964=host.Development?.SceneSafety964==true,
            PrepareSharedCanvas=true,FollowInit2=true,PrepareCatalog=true,PrepareInitialRootRun=true,PrepareOpening=true,RenderOpening=true,
            ResumeOpening=true,PlayOpening=true,FollowOp=battle,FollowTitle=battle,PrepareTitleImages=battle,PrepareBattle=battle,PrepareInteractiveParty=profile==Profile.FieldDevelopment,DebugFieldScript=host.Development?.DebugFieldScript??0,PrepareTownTransition=host.Development?.PrepareTownTransition==true,PrepareMapTransition=host.Development?.PrepareMapTransition==true,PrepareWorkshopTransition=host.Development?.PrepareWorkshopTransition==true,InitialRootRunValue=host.Development?.EngineResetRestart==true?0:1
        },(name,session)=>{
            // 966: reading which tracks the closure names is work for a helper; the tracks start where they did.
            if(name=="map-images"&&session.Split966&&loopMusic!=null)session.Helper966(musicIds966=System.Threading.Tasks.Task.Run(()=>MusicIds(session.Closure)));
            // 963: with deferred pictures the opening movie helpers start before "map-images" and are joined before "fonts". Music workers started among them
            // delayed every helper until the last worker had started (0.6 s became 2-9 s), so the music then starts after that join.
            if(name==(host.Development?.DeferImages963==true?"fonts":"map-images")&&loopMusic!=null&&earlyMusic==null)earlyMusic=loopMusic.Start(musicIds966!=null?musicIds966.GetAwaiter().GetResult():MusicIds(session.Closure));
            host.StageReached?.Invoke(name);},out var session966);
        while(session966.MoveNext())
        {
            var step=session966.Current;
            // From the first pass on the session is in use; its retirement is then this client's, also when a later step fails.
            if(step.IsFirstPass&&host.OverlapStart966){prepared=built966;built966.HandOver966();host.StageReached?.Invoke("first-pass-ready");}
            yield return step;
        }
        prepared=built966;built966.HandOver966();host.StageReached?.Invoke("session-built");
        Prepared.AttachMovies();host.StageReached?.Invoke("opening-movies-prepared");
        yield return new Sys4StartStep966("attach-movies");
        foreach(var completion in titleMusic963)
        {
            yield return new Sys4StartStep966("title-music",completion);
            if(!completion.Wait(60000))throw new TimeoutException("Owned TITLE music preparation deadline.");
            completion.GetAwaiter().GetResult();
            StartupMusicPrepared++;
        }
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
            host.StageReached?.Invoke("se-retained");
            yield return new Sys4StartStep966("sound-effects");
            // Established SC0000 literal B7/BF loop1 preparation, on the same
            // guarded VFS already used by its cold ADV/text producer. No body
            // executes and no live channel/RNG/input/clock observation is added.
            if(!Prepared.Closure.TryGetValue(Sys4CanonicalMapImages.Field,out var field))throw new InvalidOperationException("Admitted FIELD required for battle music alternatives.");
            // 667: one request in the same order (FIELD battle candidates, SC0000, closure scripts), started as soon as the closure exists (stage
            // map-images) so the worker decodes overlap the main-thread text preparation; joined here, where it used to run.
            // 964: no longer joined here. As in the engine, the start does not wait for music that nobody plays yet: every authored use
            // (scenario, selected battle music) still joins its own track, and a track that is not ready is decoded by its live start.
            Prepared.VoiceAhead968=new Sys4CanonicalVoiceAhead968(Prepared,sound!);
            startMusic964=earlyMusic??loopMusic!.Start(MusicIds(Prepared.Closure));sound!.Streams.AllowUnusedFailure965(startMusic964);
            host.StageReached?.Invoke("music-prepared");
        }
        yield return new Sys4StartStep966("music");
    }
    private List<System.Threading.Tasks.Task>? earlyMusic,startMusic964;
    // 964: for checks that need every prepared track (the start itself does not wait).
    internal void JoinStartMusic964(){if(startMusic964!=null)loopMusic!.JoinAll(startMusic964);}
    private void PrepareScenarioMusic(Sys4CanonicalAdvText.ScenarioLoad load)
    {
        if(loopMusic==null)throw new InvalidOperationException("Scenario preparation requires the shared Sound owner.");
        var ids=new HashSet<int>(load.Added){load.Id};
        foreach(var id in ids)
        {
            // Replay has already admitted this exact immutable script through
            // its hash/origin capability. Consume that instance only, without
            // resolving a registered root a second time. Every other ID and
            // stale/foreign instance still traverses ordinary source admission.
            var admitted=Prepared.Closure.TryGetValue(id,out var supplied)&&load.ReplayOrigin702?.OwnsPreparedMusic702(Prepared.Core.Vm,supplied)==true;
            if(!admitted)RegisteredSources?.DemandNumeric(id);
            if(!Prepared.Closure.TryGetValue(id,out var resolved))throw new InvalidOperationException("Admitted scenario script is unavailable for literal music preparation.");
            loopMusic.PrepareScript(resolved.Script);
        }
        Prepared.VoiceAhead968?.PrepareStory(Prepared.Closure[load.Id].Script,-1); // 970: only the story that runs now; a script that it calls asks at its own entry
    }
    // 671D (FB-037): FIELD 0x8D5E..0x8DE6 selects battle music as 32 + max(|G2B66AC[definition]|) of both battlers (4 -> 8; 0 -> literal 32/31).
    // The literal alternatives are prepared at startup; the computed ones are prepared once at FIELD entry from the live, already initialized
    // table (read only: no VM write, RNG, clock or input observation). Same Sound candidate owner and mode 1 as the startup candidates.
    internal const uint UnitBattleMusicTable=0x2B66AC;
    internal const int UnitBattleMusicDefinitions=4096;
    internal int ServiceBattleMusicReplenish()=>sound?.ServiceBattleMusicReplenish()??0;
    // 672: spare copies of the FIELD stage BGM (G140417, FIELD play-bgm 0x129C/0x697D/0x8EA8/0x9EC6) and of a pending change (G0FD3A7, copied
    // into G140417 at 0x8E9A); read-only VM reads, loop mode 1 as the BTL selected music. Host-called on FIELD passes.
    internal int FieldMusicSpares=>sound?.FieldMusicSpares??0;
    internal void ServiceFieldMusicSpare()
    {
        if(sound==null)return;
        foreach(var g in new uint[]{0x140417,0xFD3A7})
            if(Prepared.Core.Vm.TryGetGlobalInteger(g,out var id)&&id>0)sound.EnsureMusicSpare(id,1);
    }
    internal IReadOnlyList<int> PrepareUnitBattleMusic()
    {
        if(sound==null||loopMusic==null)return Array.Empty<int>();
        var ids=new SortedSet<int>();
        for(var d=0;d<UnitBattleMusicDefinitions;d++)
            if(Prepared.Core.Vm.TryGetGlobalInteger(UnitBattleMusicTable+(uint)d,out var v)&&v!=0)
            {var a=v==int.MinValue?int.MaxValue:Math.Abs(v);ids.Add(a==4?8:32+a);}
        loopMusic.Start(ids);
        return ids.ToArray();
    }
    private void PrepareBattleMusic()
    {
        if(sound == null)throw new InvalidOperationException("Battle preparation requires the shared Sound owner.");
        if(!Prepared.Core.Vm.TryGetGlobalInteger(0x4FDC4,out var id))throw new InvalidOperationException("Authored selected battle music global is unavailable.");
        // Existing FIELD-to-BTL contract: BTL reads G4FDC4 without writing it.
        if(!sound.PrepareSelectedBattleMusic(id,1,out var completion,out var reused)) { SelectedBattleMusicPreparation="ineligible-native-load-fallback";return; }
        if(completion == null) throw new InvalidOperationException("Selected battle music has no completion owner.");
        if(!completion.Wait(60000)) throw new TimeoutException("Owned selected battle music preparation deadline.");
        completion.GetAwaiter().GetResult();
        SelectedBattleMusicPreparation="completed";SelectedBattleMusicReused=reused;SelectedBattleMusicMiss=reused?"":sound.LastBattleMusicMiss;SelectedBattleMusicId=id;
    }
    private void RetireResources()
    {
        if(retired) { if(retirementFailure != null) throw new InvalidOperationException("Bootstrap retirement previously failed.",retirementFailure); return; }
        retired=true;StartSteps966?.Abandon();
        try
        {
            EndStamps966();
            prepared?.StopAhead966(); prepared?.Movies?.Dispose(); prepared?.Dispose(); sound?.Dispose();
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
