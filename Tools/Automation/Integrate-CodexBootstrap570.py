"""One-shot opt-in established route driver/shared guarded bootstrap integration."""
from pathlib import Path
r=Path.cwd(); out=r/'Tools/Artifacts/CombatC3Animated/CodexBootstrap570Edit';out.mkdir()
p=r/'Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs'
raw=p.read_bytes();(out/'CanonicalSessionUnityProbe.cs.before').write_bytes(raw)
s=raw.decode();nl='\r\n' if '\r\n' in s else '\n';s=s.replace('\r\n','\n')
def replace(a,b):
    global s
    assert s.count(a)==1,(a,s.count(a));s=s.replace(a,b)
replace('public bool gameSessionClient,gameSessionSameVm;', 'public bool sharedBootstrap570;public uint constructorMilliseconds570;public int registeredSources570;public string timingProvenance570="";\n        public bool gameSessionClient,gameSessionSameVm;')
replace('private static CanonicalSessionSound? bootSound;', 'private static Sys4CanonicalBootstrapClient? bootstrapClient570;\n    private static Sys4CanonicalSoundHost? bootSound;')
replace('var vfs=new LegacyGameVfs(', 'IReadOnlyVfs vfs=new LegacyGameVfs(')
replace('report.gameSessionClient=Array.IndexOf(args,"-canonicalSessionGameSessionClient")>=0;\n        Require(!report.gameSessionClient||report.profile=="logo","first GameSession client fixture is LOGO only");', '''report.sharedBootstrap570=Array.IndexOf(args,"-canonicalSessionBootstrap570")>=0;
        Require(!report.sharedBootstrap570||report.profile=="battle","shared bootstrap integration uses the established first-battle route only");
        report.gameSessionClient=report.sharedBootstrap570||Array.IndexOf(args,"-canonicalSessionGameSessionClient")>=0;
        Require(report.sharedBootstrap570||!report.gameSessionClient||report.profile=="logo","historical GameSession client fixture is LOGO only");
        if(report.sharedBootstrap570)report.scope="570 functional integration: same guarded shared bootstrap/GameSession VM, deployed owned helpers, actual constructor/timeGetTime journal and live font catalog; deterministic game-owned input, muted Sound with explicit hidden fixture window, existing Editor route controller/range seam. Not default frontend, actual Unity Update/OnGUI, physical input, audible/native/player/timing/performance acceptance. First-run exact comparisons remain independent failed/open gates.";''')
replace('gameClient=report.gameSessionClient?new GameSession(vfs,1000){InstructionLimitPerFrame=250000}:null;', 'gameClient=report.gameSessionClient&&!report.sharedBootstrap570?new GameSession(vfs,1000){InstructionLimitPerFrame=250000}:null;')
replace('var titleScript=bootstrap.Title;CanonicalSessionSound? sound=null;', 'var titleScript=bootstrap.Title;Sys4CanonicalSoundHost? sound=null;')
replace('if(followTitle){\n            var combat=', 'if(followTitle&&!report.sharedBootstrap570){\n            var combat=')
replace('if(report.soundLoadTrace){Require(sound!=null,', 'if(report.soundLoadTrace&&!report.sharedBootstrap570){Require(sound!=null,')
replace('session=Sys4CanonicalSession.Build(new Sys4CanonicalSession.Seams{', 'var fixtureSeams=new Sys4CanonicalSession.Seams{')
replace('if(sound!=null&&session!.Core.Vm.TryGetGlobalInteger(0x4FDC4,out var battleBgm)){', 'if(report.sharedBootstrap570){report.battleMusicReady=bootstrapClient570!.SelectedBattleMusicPreparation=="completed";report.battleBgm=session!.Core.Vm.TryGetGlobalInteger(0x4FDC4,out var selected)?selected:-1;}\n                if(!report.sharedBootstrap570&&sound!=null&&session!.Core.Vm.TryGetGlobalInteger(0x4FDC4,out var battleBgm)){')
replace('}}},\n          new Sys4CanonicalSession.Options{ResetBlocks=true,', '''}}};
        var fixtureOptions=new Sys4CanonicalSession.Options{ResetBlocks=true,''')
replace('PrepareBattle=battle,FollowConfig=animOff});\n        session.AttachMovies();', '''PrepareBattle=battle,FollowConfig=animOff};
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
        }''')
# The shared owner handles its own cold preparation; do not replay historical
# route-list preparations or prepare the selected BGM twice.
replace('if(sound!=null){var seScripts=', 'if(sound!=null&&!report.sharedBootstrap570){var seScripts=')
replace('if(battle){var probeLoads=', 'if(battle&&!report.sharedBootstrap570){var probeLoads=')
replace('if(battle&&sound!=null){\n            report.battleMusicCandidates=', 'if(battle&&sound!=null&&!report.sharedBootstrap570){\n            report.battleMusicCandidates=')
# Expected route metadata remains read-only; no protected source is read through
# the old unguarded VFS after composition.
replace('report.buildMs=built.Elapsed.TotalMilliseconds;', '''if(battle&&report.sharedBootstrap570){var expected=JsonUtility.FromJson<ProbeLoads>(File.ReadAllText(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeBattle537Acceptance/repeat-0/native-gamestart523-select.json")));report.expectedLoads=expected.scenarioLoads.Select(x=>x.name).ToList();}
        report.buildMs=built.Elapsed.TotalMilliseconds;''')
replace('gameClient.AttachCanonicalOwner(new Sys4CanonicalGameSessionOwner(session!,RetireCanonicalOwners));', 'if(!report.sharedBootstrap570)gameClient.AttachCanonicalOwner(new Sys4CanonicalGameSessionOwner(session!,RetireCanonicalOwners));')
replace('top.Clear();opHist.Clear();lastIns=null;var trace=gameClient!=null?gameClient.Tick(default).Trace:vm.StepFrame(250000);', '''top.Clear();opHist.Clear();lastIns=null;Sys4VmTrace trace;
                if(gameClient!=null){
                    var input=vm.InputState;
                    var snapshot=report.sharedBootstrap570?new Sys4InputSnapshot(input.IsAvailable,input.PhysicalLeftButtonDown,input.PhysicalRightButtonDown,input.SwapMouseButtons,input.CursorX,input.CursorY):default;
                    var result=gameClient.Tick(snapshot);
                    Require(result.Status!=GameTickStatus.FrameLimitReached,"GameSession pass cap before stale frame publication");trace=result.Trace;
                }else trace=vm.StepFrame(250000);''')
# Failures/checkpoints retain the actual clock journal even if the route stops.
replace('report.status="FAIL";report.failure=e.ToString();Debug.LogException(e);', '''if(e is Sys4CanonicalBootstrapClient.IncompleteRetirement retained)bootstrapClient570=retained.Client;
        report.status="FAIL";report.failure=e.ToString();Debug.LogException(e);''')
replace('File.WriteAllText(Path.Combine(output,"canonical-session533.json"),JsonUtility.ToJson(report,true));', '''if(bootstrapClient570!=null){
            report.clockObservations=bootstrapClient570.Journal.Count;
            using(var file=File.Create(Path.Combine(output,"live-clock-journal570.bin")))using(var writer=new BinaryWriter(file))bootstrapClient570.Journal.Write(writer,0);
        }
        File.WriteAllText(Path.Combine(output,"canonical-session533.json"),JsonUtility.ToJson(report,true));''')
replace('private static void RetireCanonicalOwners(){session?.Movies?.Dispose();session?.Dispose();bootSound?.Dispose();}', 'private static void RetireCanonicalOwners(){if(bootstrapClient570!=null){bootstrapClient570.Dispose();return;}session?.Movies?.Dispose();session?.Dispose();bootSound?.Dispose();}')
replace('if(gameClient?.HasCanonicalSession==true){gameClient.EndCanonicalSession();', 'if(bootstrapClient570!=null){bootstrapClient570.Dispose();File.WriteAllText(Path.Combine(output,"shared-bootstrap-retirement570.json"),"{\\"status\\":\\"PASS\\",\\"scope\\":\\"Shared client joined movie/device/Sound/timing retirement.\\"}");}\n            else if(gameClient?.HasCanonicalSession==true){gameClient.EndCanonicalSession();')
p.write_bytes(s.replace('\n',nl).encode())
print('570 opt-in controller composition installed; no run/acceptance claim')
