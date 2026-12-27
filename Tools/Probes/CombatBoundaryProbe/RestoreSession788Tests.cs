using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class RestoreSession788Tests
{
    private sealed class Backend:ISys4NativeBgmFadeBackend
    {
        internal int Calls;
        public int ReadStoredBaseVolume(){Calls++;return 7100;}
        public void SetBaseAndPhysicalVolume(int v){Calls++;}public void StoreBaseVolume(int v){Calls++;}
        public void ApplyPhysicalVolume(int v){Calls++;}public void Start(int id,int mode){Calls++;}
        public bool IsPlaying(){Calls++;return false;}public void Stop(){Calls++;}
    }
    internal static void Run(string root,string output,bool calls791=false,bool preloads797=false,bool invalidGuard798=false,bool town811=false,bool ordinaryFrame824=false,bool ordinaryAction829=false,bool gameJoin831=false,bool owned832=false,bool map837=false,bool field855=false,bool workshop871=false,bool resources877=false,bool story879=false,bool storyFrame892=false,bool storyAction893=false,bool storyCanonical896=false,bool storyOwned897=false,string? fixture907=null,bool firstFamily907=false,bool actionFamily910=false,bool stateAudit918=false,bool workshopEffect919=false,bool rosterAudit921=false,bool assignmentAudit924=false,bool fontCosts934=false,bool saveBoundary943=false,bool captureFrames944=false,bool capture945=false,bool modes946=false,bool admitted946=false,Action<Sys4NativeLoadPreparation733,Sys4NativeRestoreCaller788,Sys4NativeBgmFadeManager.Snapshot730,Func<Sys4CanonicalSoundHost>,Sys4CanonicalRuntimeFiles,Sys4CanonicalFonts.CatalogInputs,LoadAdmission946Tests.CountingVfs>? live946=null)
    {
        const int Budget=64*1024*1024;int checks=0;
        void Check(bool b,string why){checks++;if(!b)throw new InvalidDataException("Restore788: "+why);}
        void Refuse(Action a,string why){bool refused=false;try{a();}catch(InvalidOperationException){refused=true;}Check(refused,why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        using var corpus=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/Save783/HeadlessB/corpus783/restore-corpus783.json")));
        string fixture=(resources877||story879?corpus.RootElement.GetProperty("cases").EnumerateArray().First(r=>r.GetProperty("DatSha256").GetString()=="81faf2ed71457d23e5fcfceaf7350e73d7e93bc31c6103a1f3fd8b999a0ae07f"):
            workshop871?corpus.RootElement.GetProperty("cases").EnumerateArray().First(r=>r.GetProperty("DatSha256").GetString()=="4f148315df3971b707e2607ddb86c9261509498c4d6f753991965458713f815b"):
            field855?corpus.RootElement.GetProperty("cases").EnumerateArray().First(r=>r.GetProperty("DatSha256").GetString()=="a4796b5146c1fa2357e969efeb403f183a4c96696620ca5855e41b7ec5fa6fdf"):
            town811?corpus.RootElement.GetProperty("cases").EnumerateArray().First(r=>
            r.GetProperty("DatSha256").GetString()=="55affcea192aeca03e23ad504357c89c39226cbc2192c15d2aaf06c207c97f4e"&&
            r.GetProperty("Fixture").GetString()!.StartsWith("Original Save Games")):corpus.RootElement.GetProperty("firstRanked")).GetProperty("Fixture").GetString()!;
        string? fixturePin907=null;
        if(fixture907!=null&&Path.IsPathRooted(fixture907))fixture=fixture907; // 972: a copy of a save made in play, not in the corpus
        else if(fixture907!=null)
        {
            var match=corpus.RootElement.GetProperty("cases").EnumerateArray().Single(c=>c.GetProperty("Fixture").GetString()==fixture907&&c.GetProperty("Failure").ValueKind==JsonValueKind.Null);
            fixture=match.GetProperty("Fixture").GetString()!;
            fixturePin907=match.GetProperty("DatSha256").GetString();
        }
        string path=Path.Combine(root,fixture),iniPath=Path.Combine(Directory.GetParent(Path.GetDirectoryName(path)!)!.FullName,"SYS4REG.INI");
        byte[] dat=File.ReadAllBytes(path),ini=File.ReadAllBytes(iniPath);
        if(fixturePin907!=null&&Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(dat)).ToLowerInvariant()!=fixturePin907)
            throw new InvalidDataException("Family907 fixture differs from immutable corpus identity.");
        int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
        // Property-admitted runs pass the same frame admission as the real load
        // boundary, so the restored session carries its story refusal.
        bool property946=modes946||admitted946||live946!=null;var counting946=live946==null?null:new LoadAdmission946Tests.CountingVfs(vfs);
        var prep=Sys4NativeLoadPreparation733.Prepare(counting946==null?vfs:counting946,dat,ini,Arity,Budget,Budget,null,property946?(slot,names)=>Sys4CanonicalLoadAdmission946.CheckFrames(slot,names):null);var vm=prep.Candidate;
        if(property946)Sys4CanonicalLoadAdmission946.CheckSources(prep);
        var game831=gameJoin831?Sys4CanonicalRestoreGame831.Create(prep,100000):null;
        NativeMessageSnapshot819Tests.Run(prep.CopyIndex788(),output);
        // A real canonical constructor witness, but deliberately NOT an actual
        // running Title caller. Keep this distinction in every result.
        var witness=Sys4CanonicalSessionCore.Create(prep.ReadPinnedSource788("SYSTEM4.BIN"),"SYSTEM4.BIN",true,true,Sys4CanonicalSetupRange.Create);
        var callerVm=witness.Vm;var input=new Sys4NativeDeviceInput(false,false);
        if(story879)
        {
            callerVm.MessageWindowAlpha=16; //Native configuration upper bound;nondefault observed constructor witness.
            var region=prep.ReadPinnedSource788(prep.Sources.Last().LogicalId).Instructions.First(i=>i.Opcode==0x90&&i.ArgumentCount==7&&i.Argument(0).Type==0&&i.Argument(1).Type==0);
            //Controlled synthetic caller pointer uses an authored region's
            //inclusive top-left,not guessed native/window coordinates.
            callerVm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,unchecked((int)region.Argument(0).RawValue),unchecked((int)region.Argument(1).RawValue)));
        }
        Dictionary<uint,int>? sharedIntegers919=null;Dictionary<uint,string>? sharedStrings919=null;
        if(calls791)
        {
            // Explicit synthetic fresh caller map witness, not actual Title
            // shared configuration or an assertion about the saved profile.
            if(stateAudit918||workshopEffect919||fontCosts934||saveBoundary943||capture945||modes946||live946!=null)
            {
                var shared=Sys4NativeSharedStartup767.Prepare(File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(path)!,"SAVE.DAT")),File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(path)!,"SAVE.BAK")),Sys4NativeGameAdmission711.FromIndex(prep.CopyIndex788()).GameIdentity.ToArray(),Budget,Budget,Budget);
                var integers=new Dictionary<uint,int>();var strings=new Dictionary<uint,string>();shared.CopyToFresh(integers,strings);
                sharedIntegers919=integers;sharedStrings919=strings;
                prep.Candidate.BindNativeSavedShared762(Sys4NativeSharedSnapshot762.Capture(integers,strings,Budget));
                File.WriteAllText(Path.Combine(output,"shared-input918.json"),JsonSerializer.Serialize(new{shared.SourceSha256,shared.IntegerCount,shared.StringCount,shared.RequiresBackupRefresh,scope="Genuinesharedmaps onsyntheticconstructorcaller route;catalog/lifetime/backupwrite notaccepted."}));
            }
            else prep.Candidate.BindNativeSavedShared762(Sys4NativeSharedSnapshot762.Capture(new Dictionary<uint,int>(),new Dictionary<uint,string>(),Budget));
        }
        var bank=callerVm.NativeInputCallbacks!;bank.Register(5,3,1234);
        var matrix=Enumerable.Range(0,16).Select(witness.View.MatrixWord).ToArray();
        var packet=new Sys4NativeRestoreCaller788(callerVm.NativeHostFlagsA5198,callerVm.RandomState,callerVm.TimerState.VirtualTimeMilliseconds,
            callerVm.InputState.NativeActionCount,callerVm.TextState.NativeField13DC,1,bank.Capture788(Budget),input.Capture788(Budget),matrix,
            hostGate802:callerVm.NativeHostField635D8,hostQueue802:callerVm.NativeHostCallbackQueueCount,hostActive802:callerVm.NativeHostCallbackActive,
            messageConfig819:Sys4NativeMessageConfig.ResolveFirstRun(prep.CopyIndex788()).Capture819(),interactiveMessageWaits824:callerVm.InteractiveMessageWaits,messageWindowAlpha882:callerVm.MessageWindowAlpha,host59390_883:callerVm.NativeField59390,message7207C_884:callerVm.TextState.NativeField7207C,message73D14_884:callerVm.TextState.NativeField73D14,mouse886:callerVm.MouseRegionState.CaptureNativeLoadCaller886(),pointer886:new Sys4NativeRestorePointer886(callerVm.InputState));
        var inputBefore=input.Capture788(Budget);var bankBefore=bank.Capture788(Budget);
        var backend=new Backend();var fade=new Sys4NativeBgmFade(backend){DesiredTrack=36,LoopMode=1};
        var manager=new Sys4NativeBgmFadeManager(fade,new Sys4TransitionState());manager.StartAuthored(4321,99,()=>0xfffffff0);
        var music=manager.CaptureForCandidate730();int calls=backend.Calls;
        string worker=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe"),codec=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/x86/ogg_codec_candidate382.dll");
        var timing=new Sys4NativeTimingHost();
        try
        {
            Check(timing.Ready.Wait(5000),"Timing ready");
            var clock=timing.RecordRawData770(0,packet.Time);
            if(preloads797)
            {
                // A real observed WinMM anchor supplies this fixture's fresh
                // constructor witness; it is not the actual Title caller.
                var guard=invalidGuard798?new Sys4NativeScriptLoadGuard(0,0,Sys4NativeScriptLoadGuard.ReadOwnDebuggerPresence):
                    new Sys4NativeScriptLoadGuard(Sys4NativeConstructorRandom.Prepare(clock.Clock.NativeSample),Sys4NativeScriptLoadGuard.ReadOwnDebuggerPresence);
                var observed=guard.Capture797();var copy=observed.Create797();
                Check(!ReferenceEquals(guard,copy)&&observed.Matches797(copy)&&copy.Check()!=invalidGuard798,"independent observed constructor guard preserves its native predicate");
                packet=new Sys4NativeRestoreCaller788(packet.Flags,packet.Random,packet.Time,packet.ActionCount,packet.Skip13DC,packet.InitialRoot,
                    packet.Callbacks,packet.Device,matrix,observed,packet.HostGate802,packet.HostQueue802,packet.HostActive802,packet.MessageConfig819,packet.InteractiveMessageWaits824,packet.MessageWindowAlpha882,packet.Host59390_883,packet.Message7207C_884,packet.Message73D14_884,packet.Mouse886,packet.Pointer886);
            }
            packet.Effects964=Blur964Tests.Effects(root);packet.Text972=Text972Tests.Caller(prep.Candidate);
            if(owned832)
            {
                var ownedFiles=Sys4CanonicalRuntimeFiles.LoadMovieVideo657(Path.Combine(root,"Tools/Artifacts/Frontend576/CodexLoad944A/Build/KamidoriPort_Data/StreamingAssets",Sys4CanonicalRuntimeFiles.MovieVideo657Directory));
                Func<Sys4CanonicalSoundHost> createSound=()=>new Sys4CanonicalSoundHost(vfs,prep.CopyIndex788(),worker,"e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b",codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,prep.SoundInput,vm.AudioState.NativeSavedSeManager729);
                var ownedCatalog=Sys4CanonicalCatalogInputCapture.Capture(prep.CopyIndex788()).CreateInputs();
                try
                {
                int? afterDay915=null;
                if(actionFamily910&&fixture=="Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE00.DAT")
                {
                    byte[] observed=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/Save914/VerifiedA/failedFamily/failure-retirement911.json"));
                    if(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(observed)).ToLowerInvariant()!="1632c7f145aff9b4ae9feb6753c95cdbc991f7d31fbbaf02b581ea6a7e9765d8")throw new InvalidDataException("Changed SC0000 recorded day witness.");
                    using var dayDoc=JsonDocument.Parse(observed);var day=dayDoc.RootElement;
                    Check(day.GetProperty("dayKnown").GetBoolean()&&day.GetProperty("modeKnown").GetBoolean()&&day.GetProperty("failedMode").GetInt32()==prep.SavedMode834,"recorded successor day witness knownness/mode");
                    afterDay915=day.GetProperty("failedDay").GetInt32();
                }
                if(live946!=null)live946(prep,packet,music,createSound,ownedFiles,ownedCatalog,counting946!);
                else if(capture945&&prep.SavedMode834==Sys4CanonicalRestoreModes837.Workshop871)NativeSaveCapture945Tests.Workshop(prep,packet,music,createSound,ownedFiles,ownedCatalog,output);
                else if(modes946)RestoreModes946Tests.First(prep,packet,music,createSound,ownedFiles,ownedCatalog,output);
                else if(capture945)NativeSaveCapture945Tests.Run(prep,packet,music,createSound,ownedFiles,ownedCatalog,output);
                else if(saveBoundary943)CurrentSaveBoundary943Tests.Run(prep,packet,music,createSound,ownedFiles,ownedCatalog,output,captureFrames944);
                else if(fontCosts934)RestoreFontCosts934Tests.Run(prep,packet,music,createSound,ownedFiles,ownedCatalog,output);
                else if(workshopEffect919)PersistentWorkshop919Tests.Inspect(prep,packet,music,createSound,ownedFiles,ownedCatalog,dat,sharedIntegers919!,sharedStrings919!,output);
                else if(stateAudit918)PersistentState918Tests.Inspect(prep,packet,music,createSound,ownedFiles,ownedCatalog,dat,output,rosterAudit921,assignmentAudit924);
                else if(History950SessionTests.Requested)History950SessionTests.Run(prep,packet,music,createSound,ownedFiles,ownedCatalog,output);
                else if(firstFamily907)RestoreStoryFamily907Tests.First(prep,packet,music,createSound,ownedFiles,ownedCatalog,output,actionFamily910,afterDay915);
                else if(storyOwned897)RestoreStoryOwned897Tests.Run(prep,packet,music,createSound,ownedFiles,ownedCatalog,output);
                else if(workshop871)RestoreWorkshop871Tests.Run(prep,packet,music,createSound,ownedFiles,ownedCatalog,output);
                else if(field855)RestoreField855Tests.Run(prep,packet,music,createSound,ownedFiles,ownedCatalog,output);
                else if(map837)RestoreMap837Tests.Run(prep,packet,music,createSound,ownedFiles,ownedCatalog,output);
                else RestoreOwned832Tests.Run(prep,packet,music,createSound,ownedFiles,ownedCatalog,output);
                }
                finally
                {
                Check(backend.Calls==calls&&inputBefore.Matches788(input)&&bankBefore.Matches788(bank),"owned restore leaves its synthetic caller untouched,including failure");
                Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(dat)&&File.ReadAllBytes(iniPath).AsSpan().SequenceEqual(ini),"owned immutable fixtures unchanged");
                Check(prep.PropertyAdmitted946==property946,"only a property-admitted restore says so"); // the story refusal is gone (user decision 2026-12-24)
                Check(packet.MessageWindowAlpha882==callerVm.MessageWindowAlpha&&packet.Host59390_883==callerVm.NativeField59390&&packet.Message7207C_884==callerVm.TextState.NativeField7207C&&packet.Message73D14_884==callerVm.TextState.NativeField73D14&&packet.Mouse886!.Matches(callerVm.MouseRegionState)&&packet.Pointer886!.Value.Matches(callerVm.InputState),"owned observed caller config/mouse/pointer retained");
                }
                return;
            }
            using var sound=new Sys4CanonicalSoundHost(vfs,vfs.Resolve("SYS4INI.BIN").ReadAllBytes(),worker,"e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b",codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,prep.SoundInput,vm.AudioState.NativeSavedSeManager729);
            var catalog793=calls791?Sys4CanonicalCatalogInputCapture.Capture(prep.CopyIndex788()).CreateInputs():null;
            bool continuation820=preloads797&&!invalidGuard798;
            using var session=Sys4CanonicalSession.CreateNativeRestore788(prep,packet,clock.Clock,sound,music,()=>game831?.NativeInputOrdinal??0,catalog793,prepareContinuation820:continuation820);
            if(continuation820&&History950SessionTests.AfterConstruction(prep,session,output))return;
            if(resources877||story879)
            {
                Exception? reachedFailure=null;
                try
                {
                    SavedImageReload877Tests.VerifyPhysical(prep,session,output);
                    if(story879)RestoreStoryInitialization879Tests.Run(prep,session,sound,output);
                    if(storyFrame892)RestoreStoryFrame892Tests.Run(root,prep,session,output,storyAction893,storyCanonical896);
                }
                catch(Exception error){reachedFailure=error;throw;}
                finally
                {
                    try
                    {
                        Check(backend.Calls==calls&&inputBefore.Matches788(input)&&bankBefore.Matches788(bank),"resource construction leaves synthetic caller unchanged");
                        Check(packet.MessageWindowAlpha882==callerVm.MessageWindowAlpha&&packet.Host59390_883==callerVm.NativeField59390&&
                            packet.Message7207C_884==callerVm.TextState.NativeField7207C&&packet.Message73D14_884==callerVm.TextState.NativeField73D14,"all observed caller config/host/message values unchanged");
                        Check(packet.Mouse886!.Matches(callerVm.MouseRegionState)&&packet.Pointer886!.Value.Matches(callerVm.InputState),"observed caller mouse/pointer owners unchanged");
                        Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(dat)&&File.ReadAllBytes(iniPath).AsSpan().SequenceEqual(ini),"resource construction keeps immutable inputs unchanged");
                        File.WriteAllText(Path.Combine(output,"story885-caller-retention.json"),JsonSerializer.Serialize(new{status="PASS_CALLER_AND_IMMUTABLE_INPUTS_UNCHANGED",partialFailure=reachedFailure!=null,
                            scope="Synthetic caller backend/device/callback/config/host/message state and immutable DAT/INI,including the failed initializer path. Not actualTitlecaller or game acceptance."}));
                    }
                    catch(Exception retention)when(reachedFailure!=null){throw new AggregateException(reachedFailure,retention);}
                }
                return;
            }
            if(continuation820)
            {
                Check(session.RestoreTextPrepared820&&session.RestoreModeImagesPrepared823&&session.Direct!=null&&session.Adv!=null&&session.Fonts!.RestoreTextNodes820.Length>0,
                    "cold continuation has the canonical direct/ADV owners and prepared font possibilities");
                Check(packet.MessageConfig819!.Matches819(session.Adv!.Text.Config),"independent ADV owner preserves every observed message configuration value before authored initialization");
                Check(session.Closure.ContainsKey(unchecked((int)prep.Sources.Single(s=>s.LogicalId==(town811?"TOWN.BIN":"ALLMAP.BIN")).Id))&&
                    vm.ExternalScriptResolver!=null&&vm.NativePreloadCount==0,"continuation resolver includes saved mode without executing or reattaching the root preloader");
                File.WriteAllText(Path.Combine(output,"restore-text820.json"),JsonSerializer.Serialize(new{session.RestoreTextPrepared820,sources=session.Closure.Count,
                    fontNodes=session.Fonts!.RestoreTextNodes820.Length,advStarts=session.Fonts.SizedNodes.Count,session.RestoreModeImagesPrepared823,session.Direct!.Profiles,session.Adv!.Text.PreparedPacketCount,
                    scope="Cold canonical services and independent observed message scalar clone only; no ordinary frame/adoption/native gameplay acceptance."}));
            }
            if(calls791)
            {
                var catalogSnapshot=session.Fonts!.Catalog.Capture794(Budget);var copy=catalogSnapshot.Create794();
                Check(catalogSnapshot.Matches794(copy)&&!ReferenceEquals(copy,session.Fonts.Catalog)&&copy.NativeCallCount==0&&copy.ObservedSourceCalls794==session.Fonts.Catalog.NativeCallCount,
                    "catalog value clone retains exact faces/pitch/order with zero fresh native calls");
            }
            var failedPrep=Sys4NativeLoadPreparation733.Prepare(vfs,dat,ini,Arity,Budget,Budget);
            var incompletePacket=new Sys4NativeRestoreCaller788(packet.Flags,packet.Random,packet.Time,packet.ActionCount,packet.Skip13DC,null,packet.Callbacks,packet.Device,matrix);
            Refuse(()=>Sys4CanonicalSession.CreateNativeRestore788(failedPrep,incompletePacket,clock.Clock,sound,music,()=>0),"partial construction failure refused");
            Refuse(()=>failedPrep.Candidate.RunNativeSaveInitialization718(0),"failed graph is terminal before owned device retirement");
            Check(ReferenceEquals(session.Core.Vm,vm)&&ReferenceEquals(session.Core.Registry,vm.NativeSavedRecordGraph723!.Registry),"same saved VM/registry");
            Check(session.Device!=null&&ReferenceEquals(session.Device.Range.NativeRecordRegistry,session.Core.Registry)&&session.Core.View.MatrixReady,"physical canonical device uses saved registry and witnessed view");
            Check(vm.AudioState.NativeSoundPlayingRecorded&&vm.VoiceTextPlaybackState.IsCanonicalSoundReceiver786(sound.PcmSound),"recorded real Sound/typed receiver");
            Check(!ReferenceEquals(session.RestoreDeviceInput788,input)&&vm.NativeInputCallbacks!.Target(5,3)==1234,"independent device/callback state");
            Refuse(()=>Sys4CanonicalSession.CreateNativeRestore788(prep,packet,clock.Clock,sound,music,()=>0),"second graph binding refused");
            var prefix=prep.RunAdmittedPrefix(sound,session.RestoreGraphics788!,64,4096);
            Check(prefix.ByteOffset==228&&prefix.Opcode==0xb7,"default B7 refusal retained");
            var callback=vm.RunNativeRestoreLayouts788(512,4096);
            Check(callback.Stop==Sys4NativeInitializationStop718.ReturnBoundary&&callback.Opcode==2,"actual callback reached return");
            var bound=vm.TimerState.RecordedClock!;prep.CompleteCallback788(bound);
            int supportBefore798=prep.PreparedSupportSourceCount798;
            Sys4NativeInitializationResult718 entry;int sourceSteps792;
            try
            {
                entry=preloads797?vm.RunNativeRestoreSequence806(session,prep,512,4096):calls791?vm.RunNativeRestoreCalls791(session,prep,512,4096):vm.RunNativeRestoreResources789(session,512,4096);
                sourceSteps792=entry.Executed;
                while(calls791&&entry.Stop==Sys4NativeInitializationStop718.Budget&&sourceSteps792<1000000)
                {entry=preloads797?vm.RunNativeRestoreSequence806(session,prep,512,4096):vm.RunNativeRestoreCalls791(session,prep,512,4096);sourceSteps792+=entry.Executed;}
            }
            catch(InvalidOperationException error)when(invalidGuard798&&error.Message.Contains("preload guard rejected"))
            {
                Check(vm.NativePreloadCount==0&&prep.PreparedSupportSourceCount798==supportBefore798,"guard refusal precedes support-source access/cache/allocation");
                Check(vm.NativeSavedInstructionByte716==2080&&vm.EntryControlState.Progress==5,"native refusal retains reached instruction and progress");
                Refuse(()=>vm.RunNativeSaveInitialization718(0),"rejected preload candidate terminal");
                Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(dat)&&File.ReadAllBytes(iniPath).AsSpan().SequenceEqual(ini),"immutable failed-case inputs unchanged");
                File.WriteAllText(Path.Combine(output,"preload-refusal798.json"),JsonSerializer.Serialize(new{checks,status="PASS_GUARD_BEFORE_SOURCE",supportBefore798,supportAfter=prep.PreparedSupportSourceCount798}));
                Console.WriteLine("PASS798 invalid observed guard refused before retained source preparation;candidate terminal.");return;
            }
            if(invalidGuard798)throw new InvalidDataException("Expected native preload guard refusal.");
            if(entry.Stop==Sys4NativeInitializationStop718.SequenceComplete806)
            {
                vm.StageNativeRestoreCallers815(session);
                Check(vm.NativeRestoreCallerDepth815==prep.Cutoff,"completed saved-source chain owns exact ordinary caller depth");
                Refuse(()=>vm.StageNativeRestoreCallers815(session),"duplicate caller graph refuses before mutation");
                var files=Sys4CanonicalRuntimeFiles.LoadMovieVideo657(Path.Combine(root,"Tools/Artifacts/Frontend576/CodexLoad945A/Build/KamidoriPort_Data/StreamingAssets",Sys4CanonicalRuntimeFiles.MovieVideo657Directory));
                session.AttachNativeRestoreMovieFrame817(prep,files);
                Check(session.RestoreMovieFrameLive817&&session.Movies!.Runtime.CurrentPlaybackCount==0&&!session.Movies.Runtime.HasPendingHostWork&&vm.MovieRuntime==null,
                    "actual empty private movie frame owner has no root/modal playback grant");
                int volume=prep.StoredSound738!.Input.StoredVolume725(1);prep.StoredSound738.Settings.SetVolume(1,volume);
                Check(prep.StoredSound738.Settings.StoredMusicVolume==volume,"post-boot settings use live restored movie-count/flags owner");
                uint savedFlags=vm.NativeHostFlagsA5198;bool blocked=false;
                try{vm.NativeHostFlagsA5198|=0x2000;prep.StoredSound738.Settings.SetVolume(1,volume);}catch(NotSupportedException){blocked=true;}
                finally{vm.NativeHostFlagsA5198=savedFlags;}
                Check(blocked,"actual modal flag refuses unproved movie-audio propagation");
                using var journalBytes=new MemoryStream();using var journalWriter=new BinaryWriter(journalBytes);blocked=false;
                try{session.Movies.Journal.Write(journalWriter);}catch(NotSupportedException){blocked=true;}
                Check(blocked&&journalBytes.Position==0,"unversioned frame-only movie journal refuses before output");
            }
            if(preloads797)
            {
                var authored=prep.ReadPinnedSource788("SYSTEM4.BIN").Instructions.Where(i=>i.Opcode==6).Take(3).ToArray();
                Check(authored.Length==3&&vm.NativePreloadCount==3,"all three authored retained helpers loaded");
                foreach(var instruction in authored)
                {
                    int resource=unchecked((int)instruction.Argument(0).RawValue),slot=unchecked((int)instruction.Argument(1).RawValue);
                    Check(vm.TryReadPreloadedContext(slot,out int actual,out int parent,out int progress,out int restore,out int first,out int last)&&
                        actual==resource&&parent==0&&progress==0&&restore==0&&first==-1&&last==-1,"retained context native identity/parent/entry/history fields");
                    Check(vm.TryReadPreloadedLocalInteger(slot,0,out int value)&&value==0,"retained helper owns known fresh local zero");
                }
                var mounts=vfs.MountedAppendNamespaces;
                Check(vm.NativeAppendAutorunsQueued==mounts.Count&&vm.NativeHostCallbackActivationCount>0,"actual mounted append batch dispatched after INIT2 initialization");
                Check(mounts.All(ns=>prep.PreparedSupportIdentities802.Any(s=>s.Id==unchecked((uint)(ns<<24)))),"every mounted autorun is preprepared through the guarded VFS");
                if(!vm.NativeHostCallbackActive)
                    Check(vm.NativeHostCallbackQueueCount==0&&vm.NativeHostCallbackActivationCount==mounts.Count&&
                        vm.NativeSavedSource716(37)?.NumericId==(mounts.Last()<<24)&&vm.NativeSavedContextFields716(37)?.Parent==-10,
                        "completed append queue retains the final host context37 with native -10 parent");
                Check(vm.NativeRestoreMarkers806>0&&vm.NativeSavedResumeByte717(0)!=null,"actual root AE reached and saved root redirected before next source initialization");
            }
            File.WriteAllText(Path.Combine(output,"restore-session788-boundary.json"),JsonSerializer.Serialize(new{fixture,checks,entry.Executed,sourceSteps792,entry.ByteOffset,entry.Opcode,stop=entry.Stop.ToString(),
                blockResets=session.Cold.AdvLayouts.BlockResetCount,callbackReturned=vm.NativeRestoreCallbackReturned787,
                scope="Partial canonical session + genuine Map Mode save; synthetic canonical-constructor caller/music witness. No Title caller, adoption, normal gameplay, Unity, audible/native parity or performance acceptance."},new JsonSerializerOptions{WriteIndented=true}));
            Check((calls791||entry.ByteOffset>=616)&&session.Cold.AdvLayouts.BlockResetCount==9,"saved SYSTEM4 executes all authored layout definitions and resets");
            if(calls791)
            {
                if(entry.Stop==Sys4NativeInitializationStop718.SequenceComplete806)
                    Check(vm.PendingNativeLoad713 is {Pending:false,CompletionWrite59398:true}&&vm.PendingNativeLoad713.SelectedSlot==prep.Cutoff&&
                        vm.NativeRestoreMarkers806==prep.Cutoff+1&&vm.NativeRestoreAuxiliaryDepth791==0&&vm.ActiveNativeContextId==prep.Cutoff,
                        "all saved source AE markers completed in order with native cutoff/completion/current-context agreement");
                Check(prep.AuxiliarySources791.Count>0&&vm.ExternalScriptCallCount>=prep.AuxiliarySources791.Count,"authored setup calls use prepared fresh contexts");
                if(vm.NativeRestoreAuxiliaryDepth791>0)
                    Check(vm.ActiveNativeContextId.HasValue&&prep.PreparedSupportIdentities802.Any(s=>unchecked((int)s.Id)==vm.NativeSavedSource716(vm.ActiveNativeContextId!.Value)!.NumericId),"current regular/host auxiliary source matches its prepared identity after returns");
                if(prep.AuxiliarySources791.Count>1)Check(vm.NativeRestoreAuxiliaryReturns793>0,"first setup source returned before later source execution");
                File.WriteAllText(Path.Combine(output,"restore-calls791.json"),JsonSerializer.Serialize(new{entry.ByteOffset,entry.Opcode,stop=entry.Stop.ToString(),depth=vm.NativeRestoreAuxiliaryDepth791,
                    sources=prep.AuxiliarySources791.Select(s=>new{s.Id,s.LogicalId,s.Sha256}),preparedSupport=prep.PreparedSupportIdentities802.Select(s=>new{s.Id,s.LogicalId,s.Sha256}),
                    activeSource=vm.ActiveNativeContextId.HasValue?vm.NativeSavedSource716(vm.ActiveNativeContextId.Value)?.LogicalId:null,
                    vm.NativeAppendAutorunsQueued,vm.NativeHostCallbackActivationCount,vm.NativeHostCallbackQueueCount,vm.NativeHostCallbackActive,vm.NativeRestoreMarkers806,
                    sequencePhase=vm.PendingNativeLoad713!.CurrentPhase.ToString(),vm.PendingNativeLoad713.CompletionWrite59398,
                    vm.NativeRestoreCallerDepth815,
                    currentArguments=vm.ActiveNativeContextId.HasValue&&vm.NativeSavedSource716(vm.ActiveNativeContextId.Value)!.Script.TryGetInstruction(entry.ByteOffset,out var current)?
                        Enumerable.Range(0,current.ArgumentCount).Select(i=>new{current.Argument(i).Type,current.Argument(i).RawValue}).ToArray():null,
                    scope="Genuine Map Mode save with synthetic fresh canonical caller/shared maps. Auxiliary source admission/entry only;return/native preservation/Title integration/gameplay remain distinct."},new JsonSerializerOptions{WriteIndented=true}));
            }
            Check(backend.Calls==calls&&inputBefore.Matches788(input)&&bankBefore.Matches788(bank),"caller backend/device/banks remain unchanged");
            Refuse(()=>prep.CompleteCallback788(bound),"one-shot source return");Refuse(()=>vm.StepFrame(),"incomplete session remains blocked");
            Check(vm.FrameCount==0,"no normal frame presented");
            if(preloads797&&!ordinaryFrame824)
            {
                //Separate post-boundary owner checks; never adopted or rendered.
                var layouts=session.Cold.AdvLayouts;int cursor=layouts.ReadHistoryCursor(),slot=layouts.CurrentSlot;
                var groups=Enumerable.Range(0,10).Select(i=>layouts.GroupStart(i)).ToArray();
                layouts.AddTextHistory(1,0,0,0,0,0,1,0,0,0,0,"opaque-fixture");groups=Enumerable.Range(0,10).Select(i=>layouts.GroupStart(i)).ToArray(); //The append consumed its slot's pending start.
                layouts.ClearHistory950();
                Check(layouts.HistoryCount==0&&layouts.TextHistoryCount==0&&layouts.ReadHistoryCursor()==cursor&&layouts.CurrentSlot==slot&&
                    groups.SequenceEqual(Enumerable.Range(0,10).Select(i=>layouts.GroupStart(i))),"history clear preserves native cursor/group/layout fields");
            }
            if(!ordinaryFrame824&&entry.Stop==Sys4NativeInitializationStop718.SequenceComplete806&&prep.Cutoff>0)
            {
                //Direct private service protocol probe AFTER the recorded source
                //boundary. This does not execute authored2 or a normal frame.
                var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
                object Field(string name)=>typeof(Sys4Vm).GetField(name,flags)!.GetValue(vm)!;
                var caller=((System.Collections.IEnumerable)Field("_externalFrames")).Cast<object>().First();
                object Property(string name)=>caller.GetType().GetProperty(name)!.GetValue(caller)!;
                var aliases=new[]{("_activeScript","Script"),("_instructionsByOffset","Instructions"),("_returnStack","ReturnStack"),
                    ("_localIntegers","LocalIntegers"),("_localFloats","LocalFloats"),("_localIntegerPointers","LocalIntegerPointers"),
                    ("_localStrings","LocalStrings"),("_localStringPointers","LocalStringPointers"),("<EntryControlState>k__BackingField","EntryControlState")};
                var expected=aliases.Select(p=>(Field:p.Item1,Owner:Property(p.Item2))).ToArray();int resume=(int)Property("ResumeOffset");
                bool interactive=(bool)Property("InteractiveMessageWaits");int parent=(int)Property("NativeInputSlot");uint flagsBefore=vm.NativeHostFlagsA5198;
                typeof(Sys4Vm).GetMethod("RestoreExternalCaller",flags)!.Invoke(vm,null);
                Check(vm.ActiveNativeContextId==parent&&vm.NativeInputSlot==parent&&vm.NativeSavedInstructionByte716==resume&&
                    vm.InteractiveMessageWaits==interactive&&vm.NativeHostFlagsA5198==flagsBefore&&vm.NativeRestoreCallerDepth815==prep.Cutoff-1,
                    "direct canonical return service restores saved parent/resume/input/policy without host flag changes");
                Check(expected.All(p=>ReferenceEquals(Field(p.Field),p.Owner)),"direct return restores every exact saved caller owner alias");
                Check(vm.NativeSavedSource716(parent+1)==null&&vm.NativeSavedValueSlot714==parent,"returned saved child source is retired and current local owner tag follows parent");
                Check(vm.FrameCount==0,"protocol probe executes no ordinary frame");
                vm.FaultNativeRestoreConstruction790();Refuse(()=>vm.StepFrame(),"protocol-mutated candidate remains terminal and cannot be adopted");
            }
            if(ordinaryFrame824)
            {
                Check(entry.Stop==Sys4NativeInitializationStop718.SequenceComplete806,"private frame starts only after completed source construction");
                var first828=RestoreFrame828Tests.Run(session,prep,output);
                if(game831!=null)RestoreGame831Tests.Run(game831,session,first828,output);
                else if(ordinaryAction829)RestoreAction829Tests.Run(session,first828,output);
                Refuse(()=>vm.StepFrame(),"public candidate execution remains refused after private verification");
                Check(backend.Calls==calls&&inputBefore.Matches788(input)&&bankBefore.Matches788(bank),"private frame verification never mutates observed caller input or backend");
            }
            Console.WriteLine($"PASS788 canonical layout graph/source initialization ->{entry.ByteOffset}/0x{entry.Opcode:X}/{entry.Stop}; {checks} checks; actual caller/gameplay acceptance separate.");
            session.Dispose();
            Refuse(()=>vm.RunNativeSaveInitialization718(0),"retired restore graph cannot execute against disposed devices");
        }
        finally{Check(timing.RetireAsync().Wait(5000),"Timing retirement");}
        Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(dat)&&File.ReadAllBytes(iniPath).AsSpan().SequenceEqual(ini),"immutable fixtures unchanged");
    }
}
