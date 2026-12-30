using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

try
{
ProbeProcessSafety.Initialize();
if(MovieRetire971Tests.Helper(args))return;
if(args.Length==6&&args[2]=="--movie-cancel971"){MovieRetire971Tests.Cancel(args[0],int.Parse(args[3]),int.Parse(args[4]),int.Parse(args[5]));return;}
if(args.Length==3&&args[2].StartsWith("--movie-retire971",StringComparison.Ordinal)){MovieRetire971Tests.Run(args[1],args[2].Length>18?args[2][18..]:"");return;}
if(args.Length==3&&args[2]=="--movie-sound973"){MovieSound973Tests.Run(args[0],args[1]);return;}
args=StageModes952.Expand(args);
if(args.Length==3&&args[2]=="--persistent-config918"){PersistentConfig918Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--persistent-state918"){PersistentState918Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--persistent-effects919"){PersistentWorkshop919Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--restore-workshop-images920"){RestoreWorkshopImages920Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--persistent-shared920"){PersistentShared920Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--persistent-roster921"){PersistentRoster921Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--sound-preference-role922"){SoundPreferenceRequest922Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--sound-preferences923"){SoundPreference923Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--persistent-assignments924"){PersistentAssignments924Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--persistent-title-metadata925"){PersistentTitleMetadata925Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--persistent-collection929"){PersistentCollection929Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--message-preference-role930"){MessagePreference930Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--image-key931"){ImageKey931Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--second-load932"){SecondLoad932Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--repeat-load-role933"){RepeatedLoadRole933Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--load-cost934"){LoadCosts934Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--glyph-batch935"){GlyphBatch935Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--font-query936"){FontQuery936Tests.Run(args[1]);return;}
if(args.Length==4&&args[2]=="--glyph-realization953"){GlyphRealization953Tests.Run(args[3]);return;}
if(args.Length==3&&args[2]=="--glyph-facts953"){GlyphRealization953Tests.Facts();return;}
if(args.Length==3&&args[2]=="--packet-selection937"){PacketSelection937Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--immutable-glyph939"){ImmutableGlyph939Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--text-tokens940"){TextTokens940Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--setup-cost941"){SetupCosts941Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--start-split966"){StartSplit966Tests.Run(args[0]);return;}
if(args.Length==3&&args[2]=="--file-commit942"){DevelopmentSaveCommit942Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--file-restart942"){DevelopmentSaveCommit942Tests.Run(args[0],args[1],true);return;}
if(args.Length==3&&args[2]=="--save-boundary943"){RestoreSession788Tests.Run(args[0],args[1],true,true,owned832:true,fixture907:"Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE05.DAT",saveBoundary943:true);return;}
if(args.Length==3&&args[2]=="--save-boundary944"){RestoreSession788Tests.Run(args[0],args[1],true,true,owned832:true,fixture907:"Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE05.DAT",saveBoundary943:true,captureFrames944:true);return;}
if(args.Length==3&&args[2]=="--save-capture945"){RestoreSession788Tests.Run(args[0],args[1],true,true,owned832:true,fixture907:"Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE02.DAT",capture945:true);return;}
if(args.Length==3&&args[2]=="--workshop-save-capture945"){RestoreSession788Tests.Run(args[0],args[1],true,true,owned832:true,fixture907:"Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE32.DAT",capture945:true);return;}
if(args.Length==4&&args[2]=="--review952-live"){NativeSaveReload954Tests.Review(args[0],args[1],int.Parse(args[3]));return;}
if(args.Length==3&&args[2]=="--review952-cost"){NativeSaveReload954Tests.ReviewCost(args[0],args[1]);return;}
if(args.Length==4&&args[2]=="--review952-files"){NativeSaveStore949Tests.Review(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--save-thumbnail955-store949"){SaveThumbnail955StoreTests.Run(args[0],args[1]);return;}
if(args.Length>=3&&args[2].StartsWith("--save-store949",StringComparison.Ordinal)){NativeSaveStore949Tests.Run(args);return;}
if(args.Length>=3&&args[2].StartsWith("--shared-store952",StringComparison.Ordinal)){NativeSaveStore949Tests.Run952(args);return;}
if(args.Length>=3&&args[2].StartsWith("--shared-live952",StringComparison.Ordinal)){NativeSaveReload954Tests.Live952(args);return;}
if(args.Length==3&&args[2]=="--shared-roundtrip952"){NativeSharedSave952Tests.RoundTrip(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--source-alias945"){SourceIdentityAlias945Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-frame-capture944"){NativeFrameCapture944Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--font-region940-original")
{
    var prior=Sys4NativeAdvText.DiagnosticOriginalTextScan940;Sys4NativeAdvText.DiagnosticOriginalTextScan940=true;
    try{RestoreSession788Tests.Run(args[0],args[1],true,true,owned832:true,fixture907:"Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE32.DAT",fontCosts934:true);}
    finally{Sys4NativeAdvText.DiagnosticOriginalTextScan940=prior;}
    return;
}
if(args.Length==3&&args[2]=="--image-cost938")
{
    using var imageCosts938=new Sys4ImagePreparationCosts938();
    RestoreSession788Tests.Run(args[0],args[1],true,true,owned832:true,fixture907:"Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE32.DAT",fontCosts934:true);
    if(imageCosts938.Dropped!=0||imageCosts938.Samples.Any(s=>!s.Complete||s.Stages.Any(p=>!double.IsFinite(p.Milliseconds)||p.Milliseconds<0)))throw new InvalidDataException("Incomplete image preparation observation.");
    File.WriteAllText(Path.Combine(args[1],"image-preparation938.json"),System.Text.Json.JsonSerializer.Serialize(new{status="MEASURED_PRIVATE_IMAGE_PREPARATION938",imageCosts938.Dropped,samples=imageCosts938.Samples.Select(s=>new{s.Resource,s.Key,s.Divided,s.Width,s.Height,s.Complete,s.TotalMilliseconds,stages=s.Stages.Select(p=>new{p.Stage,p.Milliseconds})}),scope="Scoped synchronous original32 private constructor observer after quarantine checks;numeric resource IDs/dimensions/times only. No pixels/text/voices/paths. Not actualTitle/Unity/complete loading acceptance."},new System.Text.Json.JsonSerializerOptions{WriteIndented=true}));
    return;
}
if(args.Length==3&&args[2]=="--font-region937")
{
    var prior=Sys4PreparedNativeDirectTextState.DiagnosticVerifyPacketSnapshots937;
    Sys4PreparedNativeDirectTextState.DiagnosticVerifyPacketSnapshots937=true;
    try{RestoreSession788Tests.Run(args[0],args[1],true,true,owned832:true,fixture907:"Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE32.DAT",fontCosts934:true);}
    finally{Sys4PreparedNativeDirectTextState.DiagnosticVerifyPacketSnapshots937=prior;}
    return;
}
if(args.Length==3&&args[2]=="--font-region934"){RestoreSession788Tests.Run(args[0],args[1],true,true,owned832:true,fixture907:"Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE32.DAT",fontCosts934:true);return;}
if(args.Length==3&&args[2]=="--shared-menu-role926"){SharedMenuRequest926Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--cost-profile917"){CostProfile917Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--story-request916"){StoryRequest916Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--story-successor915"){StorySuccessor915Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--story-request911"){StoryRequest911Tests.Run(args[0],args[1]);return;}
if(args.Length==4&&args[2]=="--restore-story-action911"){RestoreSession788Tests.Run(args[0],args[1],true,true,owned832:true,story879:true,fixture907:args[3],firstFamily907:true,actionFamily910:true);return;}
if(args.Length==3&&args[2]=="--restore-text910"){RestoreText910Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--restore-story-actions910"){RestoreStoryFamily907Tests.Run(args[0],args[1],true);return;}
if(args.Length==4&&args[2]=="--restore-story-case909"){RestoreSession788Tests.Run(args[0],args[1],true,true,owned832:true,story879:true,fixture907:args[3],firstFamily907:true);return;}
if(args.Length==3&&args[2]=="--restore-story-families907"){RestoreStoryFamily907Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--save-thumbnail955"){SaveThumbnail955Tests.Run(args[0],args[1]);return;}
if(args.Length==4&&args[2]=="--save-thumbnail955-live"){SaveThumbnail955Tests.Live(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--save-thumbnail955-pairs"){SaveThumbnail955PairTests.Run(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--load-admission946"){LoadAdmission946Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--restore-modes-corpus946"){RestoreModes946Tests.Run(args[0],args[1]);return;}
if(args.Length==4&&args[2]=="--restore-modes-corpus946"){RestoreModes946Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--restore-field-batch946"){RestoreModes946Tests.Run(args[0],args[1],"field");return;}
if(args.Length==3&&args[2]=="--native-save-roundtrip947"){NativeSaveRoundtrip947Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-save-live948"){NativeSaveLive948Tests.Start(args[0],args[1]);return;}
if(args.Length>=3&&args[2].StartsWith("--save956",StringComparison.Ordinal)){NativeSaveReload954Tests.Run956(args);return;}
if(args.Length==3&&args[2]=="--native-save-reload954"){NativeSaveReload954Tests.Start(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-save-town954"){NativeSaveReload954Tests.StartTown(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-save-truth954"){NativeSaveTruth954Tests.Run(args[0],args[1]);return;}
if(args.Length==4&&args[2]=="--party-map972"){PartyOnMap972Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--pair-battle972"){PairBattle972Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--menu-image-closure957"){MenuImageClosure957Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--menu-image-cost957"){MenuImageClosure957Tests.Cost(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--menu-image-reader957"){MenuImageReader957Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--menu-image-passes962"){MenuImagePasses962Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length is 3 or 4&&args[2]=="--load972"){Load972Tests.Run(args[0],args[1],args.Length==4?args[3]:"");return;}
if(args.Length==3&&args[2]=="--play-code971"){PlayCodeWarm971Tests.Run();return;}
if(args.Length==3&&args[2]=="--save-list974"){SaveListAhead974Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--story-ahead971"){StoryAhead971Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--story-ahead972"){StoryAhead972Tests.Run(args[0],args[1]);return;}
if(args.Length==4&&args[2]=="--menu-stage-lists957"){MenuImageReader957Tests.StageLists(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--menu-organize957"){MenuImageReader957Tests.Organize(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--menu-equivalence957"){MenuEntries957Tests.Equivalence(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--menu-admission957"){MenuEntries957Tests.Admission(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--menu-furniture-saves957"){MenuEntries957Tests.FurnitureSaves(args[0]);return;}
if(args.Length==4&&args[2]=="--menu-furniture957"){MenuEntries957Tests.Furniture(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--restored-text957"){RestoredText957Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--restored-text-unusual957"){RestoredText957Tests.Unusual(args[0],args[1],int.Parse(args[3]));return;}
if(args.Length==4&&args[2]=="--menu-entries957"){MenuEntries957Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--audit963-coverage"){Audit963Tests.Coverage(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--audit963-ahead"){Audit963Tests.Ahead(args[0]);return;}
if(args.Length==4&&args[2]=="--audit963-fields"){Audit963Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--restored-play963"){RestoredPlay963Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--blur964"){Blur964Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--log-ruby966"){LogRuby966Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--ruby966"){Ruby966Tests.Run(args[0],args[1],int.Parse(args[3]));return;}
if(args.Length==4&&args[2]=="--earlier-save966"){Ruby966Tests.EarlierSave(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--message966"){MessageInput966Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--saved-story965"){SavedStory965Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--restored-story964"){RestoredStory964Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--equip-route963"){RestoredMovies963Tests.Route(args[0],args[1]);return;}
if(args.Length==4&&args[2]=="--drive-route964"){DriveRoutes964Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--restored-movies963"){RestoredMovies963Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--town-menu-tabs954"){TownMenuTabs954Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--story-refusal946"){StoryRefusal946Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--admitted-play946"){StoryRefusal946Tests.Play(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--map-sheets946"){MapSheets946Tests.Run(args[0],args[1]);return;}
if(args.Length==4&&args[2]=="--load-cost953"){LoadCost953Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--glyphs-on-demand964"){GlyphsOnDemand964Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--load-repairs964"){LoadRepairs964Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--load-caches963"){LoadCaches963Tests.Run(args[0],args[1]);return;}
if(args.Length==4&&args[2]=="--texts971"){Texts971Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--devices971"){Devices971Tests.Run(args[0],args[1]);return;}
if(args.Length==4&&args[2]=="--redraw970"){Redraw970Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--story-text965"){StoryText965Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--damaged-start965"){DamagedStart965Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--save-costs963"){SaveCosts963Tests.Run(args[0]);return;}
if(args.Length==3&&args[2]=="--sha256-bytes961"){Sha256Bytes961Tests.Run();return;}
if(args.Length==3&&args[2]=="--archive-handles966"){Directory.CreateDirectory(args[1]);ArchiveHandles966Tests.Run(args[0],args[1]);return;}
if(args.Length==4&&args[2]=="--font-graph-keys961"){int bad961=0;foreach(int slot in args[3].Split(',').Select(int.Parse))LoadCost953Tests.Load(args[0],Path.Combine(args[1],"g"+slot),slot,0,null,s=>bad961+=FontGraphKeys961Tests.Check(s.Fonts!.Session.Graph));if(bad961!=0)throw new InvalidDataException("Graph961 failures: "+bad961);return;}
if(args.Length==3&&args[2]=="--load-oracles953"){LoadOracles953Tests.Run(args[0],args[1]);return;}
if(args.Length==4&&args[2]=="--load-state953"){LoadCost953Tests.State(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--glyph-stability953"){GlyphStability953Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--load-textures953"){LoadCost953Tests.Textures(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--restore-corpus904"){RestoreCorpus904Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--vm-cost902"){VmCost902Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--saved-image-reload877"){SavedImageReload877Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--saved-image-physical877"){RestoreSession788Tests.Run(args[0],args[1],true,true,resources877:true);return;}
if(args.Length==3&&args[2]=="--restore-story-initialization879"){RestoreSession788Tests.Run(args[0],args[1],true,true,story879:true);return;}
if(args.Length==3&&args[2]=="--restore-story-frame892"){RestoreSession788Tests.Run(args[0],args[1],true,true,story879:true,storyFrame892:true);return;}
if(args.Length==3&&args[2]=="--restore-story-action893"){RestoreSession788Tests.Run(args[0],args[1],true,true,story879:true,storyFrame892:true,storyAction893:true);return;}
if(args.Length==3&&args[2]=="--restore-story-continuation896"){RestoreSession788Tests.Run(args[0],args[1],true,true,story879:true,storyFrame892:true,storyCanonical896:true);return;}
if(args.Length==3&&args[2]=="--restore-story-owned897"){RestoreSession788Tests.Run(args[0],args[1],true,true,owned832:true,story879:true,storyOwned897:true);return;}
if(args.Length==3&&args[2]=="--scene-option964"){SceneOption964Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--title-scenes964"){SceneOption964Tests.Title(args[0]);return;}
if(args.Length==3&&args[2]=="--indexed-owner-reset881"){IndexedOwnerReset881Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--scene-slots884"){SceneSlotInitialization884Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-load-mouse886"){NativeLoadMouse886Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--saved-global-caller887"){SavedGlobalCaller887Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--restore-story876-audit"){RestoreStoryAudit876Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--saved-workshop-images872"){SavedWorkshopImages872Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--restore-workshop871"){RestoreSession788Tests.Run(args[0],args[1],true,true,owned832:true,workshop871:true);return;}
if(args.Length==3&&args[2]=="--restore-workshop870-audit"){RestoreWorkshopAudit870Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--erase-span866"){EraseSpan866Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--restore-field855"){RestoreSession788Tests.Run(args[0],args[1],true,true,owned832:true,field855:true);return;}
if(args.Length==3&&args[2]=="--restore-field854-audit"){RestoreFieldAudit854Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--restore-map837"){RestoreSession788Tests.Run(args[0],args[1],true,true,owned832:true,map837:true);return;}
if(args.Length==3&&args[2]=="--restore-owned832"){RestoreSession788Tests.Run(args[0],args[1],true,true,false,true,true,true,false,true);return;}
if(args.Length==3&&args[2]=="--restore-retirement832"){RestoreOwned832Tests.Retirement(args[1]);return;}
if(args.Length==3&&args[2]=="--restore-town-game831"){RestoreSession788Tests.Run(args[0],args[1],true,true,false,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--restore-town-action829"){RestoreSession788Tests.Run(args[0],args[1],true,true,false,true,true,true);return;}
if(args.Length==3&&args[2]=="--restore-frame824"){RestoreSession788Tests.Run(args[0],args[1],true,true,ordinaryFrame824:true);return;}
if(args.Length==3&&args[2]=="--restore-town-frame824"){RestoreSession788Tests.Run(args[0],args[1],true,true,false,true,true);return;}
if(args.Length==3&&args[2]=="--restore-town811"){RestoreSession788Tests.Run(args[0],args[1],true,true,false,true);return;}
if(args.Length==3&&args[2]=="--restore-preload-refusal798"){RestoreSession788Tests.Run(args[0],args[1],true,true,true);return;}
if(args.Length==3&&args[2]=="--restore-preloads797"){RestoreSession788Tests.Run(args[0],args[1],true,true);return;}
if(args.Length==3&&args[2]=="--restore-calls791"){RestoreSession788Tests.Run(args[0],args[1],true);return;}
if(args.Length==3&&args[2]=="--restore-session788"){NativeInputSnapshot788Tests.Run(args[1]);RestoreSession788Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--restore-source787"){RestoreMusic784Tests.Run(args[0],args[1],true,true,true);return;}
if(args.Length==3&&args[2]=="--restore-state786"){VoiceReceiver786Tests.Run(args[1]);RestoreMusic784Tests.Run(args[0],args[1],true,true);return;}
if(args.Length==3&&args[2]=="--restore-control785"){RestoreMusic784Tests.Run(args[0],args[1],true);return;}
if(args.Length==3&&args[2]=="--restore-music784"){RestoreMusic784Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--restore-corpus783"){RestoreCorpus783Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--raw-clock-lifetime775"){RawClockLifetime775Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--data-transaction778"){NativeDataTransaction778Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--data-owner773"){NativeDataOwner773Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--raw-data-clock770"){NativeRawDataClock770Tests.Run(args[1]);NativeAudioJournalTests.Run(args[1]);DevelopmentTiming643Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-shared-text768"){NativeSharedText768Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-shared-startup767"){NativeSharedStartup767Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-buffer753"){NativeLoadBuffer753Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-observed-audio750"){ObservedCallerAudio750Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-listing734"){NativeSaveListing734Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-thumbnail735"){NativeSaveThumbnail735Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-string-reference759"){NativeStringReference759Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-boundary737"){NativeLoadBoundary737Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-shared762"){NativeSharedSnapshot762Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-owners764"){NativeOwners764Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-sound-owner738"){NativeStoredSoundOwner738Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-caller-sound739"){NativeCallerSound739Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-prepared-sound740"){NativePreparedSound740Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--timed-origin742"){TimedOrigin742Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--timed-input744"){TimedInput744Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--timed-manager745"){TimedManager745Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--timed-sort746"){TimedSort746Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-caller736"){NativeLoadCaller736Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-load-preparation733"){NativeLoadPreparation733Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-candidate712"){NativeCandidate712Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-load713"){NativeLoadSequence713Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-local714"){NativeLocalBanks714Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-pointer715"){NativePointer715Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-source716"){NativeSourceBindings716Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-transitions717"){NativeLoadTransitions717Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-initialization718"){NativeInitialization718Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-state719"){NativeStateInitialization719Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-config720"){NativeConfiguration720Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-control721"){NativeControl721Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-graphics722"){NativeSaveGraphics722Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-records723"){NativeSaveRecords723Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-music724"){NativeSaveMusic724Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-stored-sound725"){NativeSoundStartup725Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-preferences726"){NativeSoundPreferences726Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-fade-candidate727"){NativeFadeCandidate727Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-se728"){NativeSaveSe728Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-se728-physical"){NativeSaveSe728Tests.RunPhysical(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-se-owner729"){NativeSaveSeOwner729Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-caller730"){NativeAudioCaller730Tests.Run(args[0],args[1]);NativeDeadlineTimerTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-audio724")
{
    var bytes=new byte[60];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);bytes[32]=28;
    var header=Sys4Header.Parse(bytes);
    NativeBgmForcedStartTests.Run(args[1]);NativeBgmVmTests.Run(header,args[1]);
    NativeBgmFadeTests.Run(args[1]);NativeBgmFadeManagerTests.Run(args[1]);NativeAudioJournalTests.Run(args[1]);
    Console.WriteLine("PASS native-audio724: native B7/B9 force versus BF reuse; canonical/legacy operand ordering, fade/manager/recorded audio replay.");return;
}
if(args.Length==3&&args[2]=="--save709-audit"){Save709Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--opcode707-closure"){Opcode707ClosureTests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--opcode707-policy"){Opcode707Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--enhance706-policy"){Enhance706Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--enhance705-policy"){Enhance705Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--enhance705-audit"){Enhance705Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--collection704-policy"){Collection704Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--collection704-gallery"){Collection704Audit.Gallery(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--collection704-audit"){Collection704Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--replay703-policy"){Replay703Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--replay703-audit"){Replay703Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--replay702-policy"){Replay702Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--room701-key"){Room701KeyTests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--collection701-headers"){Collection701HeaderAudit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-reveal698"){NativeReveal698Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--replay698-policy"){Replay698Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--replay698-audit"){Replay698Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--map680-audit"){Map680Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--shop682-audit"){Shop682Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--stock708-audit"){Stock708Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--unified708-preparation"){Unified708PreparationTests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--town683-audit"){Town683Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--arena685-audit"){Arena685Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--arena686-audit"){Arena686Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--title688-audit"){Title688Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--title688-current"){Title688Audit.Run(args[0],args[1],true);return;}
if(args.Length==3&&args[2]=="--appendix691-guard"){Appendix691Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--room693-audit"){Room693Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--room693-shell-audit"){Room693ShellAudit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--collection693-header"){CollectionHeader693Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--gallery695-header"){Gallery695Header.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--replay696-metadata"){Replay696Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--direct-packet-index690"){DirectPacketIndex690Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--room689-audit"){Room689Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--room689-music-prefix"){Room689MusicPrefix.Run(args[0],args[1],false);return;}
if(args.Length==3&&args[2]=="--room689-music-prefix-native"){Room689MusicPrefix.Run(args[0],args[1],true);return;}
if(args.Length==3&&args[2]=="--room689-music-prefix-missing"){Room689MusicPrefix.Run(args[0],args[1],true,true);return;}
if(args.Length==3&&args[2]=="--room689-availability"){Room689AvailabilityTests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--arena686-queue"){NativeQueueType3Tests.Run(args[0],args[1]);NativeSurfaceTransitionQueueTests.Run(args[1]);NativeType0QueueWorkerTests.Run(args[1]);Arena686QueueTests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--opcode-reach964"){OpcodeReach964Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--plain-wait965"){WaitVoice965Tests.Wait(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--opcodes970"){Opcodes970Tests.Run(args[0]);return;}
if(args.Length==4&&args[2]=="--text972"){Text972Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--devices974"){Load974Tests.Devices();return;}
if(args.Length==3&&args[2]=="--integers974"){Load974Tests.Integers();return;}
if(args.Length==4&&args[2]=="--story-load973"){NativeSaveReload954Tests.StoryLoad973(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--new-game974"){NativeSaveReload954Tests.NewGame974(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--drive972"){NativeSaveReload954Tests.Drive972(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--opener974"){NativeSaveReload954Tests.Opener974(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--day974"){NativeSaveReload954Tests.Day974(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--voice-battle974"){VoiceBattle974Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--wrap971"){Wrap971Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--blank970"){Blank970Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--story970"){Story970Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--number1c8"){Number1C8Tests.Run();return;}
if(args.Length==3&&args[2]=="--slide-blur250"){SlideBlur250Tests.Run(args[0]);return;}
if(args.Length==3&&args[2]=="--voice965"){WaitVoice965Tests.Voice(args[0],false);WaitVoice965Tests.Voice(args[0],true);return;}
if(args.Length==3&&args[2]=="--voice-flow970"){VoiceFlow970Tests.Run(args[0]);return;}
if(args.Length==3&&args[2]=="--voice968"){Voice968Tests.Rules(args[0]);return;}
if(args.Length==4&&args[2]=="--voice-session968"){VoiceSession968Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==4&&args[2]=="--voice-live968"){VoiceLive968Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--strip-wipe24f"){StripWipe24FTests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--strip-wipe24f-title"){StripWipe24FTests.Title(args[0]);return;}
if(args.Length==3&&args[2]=="--arena684-audit"){Arena684Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--vn679-audit"){VisualNovel679Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--vn679-image-table"){VisualNovel679Audit.ImageTable(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-history950"){History950Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-history950-sessions"){History950SessionTests.All(args[0],args[1]);return;}
if(args.Length==4&&args[2] is "--native-history950-session" or "--native-history950-story"){History950SessionTests.Start(args[0],args[1],args[3],args[2].EndsWith("story"));return;}
if(args.Length==4&&args[2]=="--native-history950-registry"){History950SessionTests.Registry(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--vn679-controls"){VisualNovel679ControlTests.Run(args[0],args[1]);VisualNovel679HistoryTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--workshop678-skip"){Workshop678SkipTests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--workshop677-text"){Workshop677TextTests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--workshop675"){Workshop675Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--workshop676-audit"){Workshop676Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--workshop676-profile"){Workshop676ProfileTests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--workshop673"){Workshop673Tests.Run(args[0],args[1]);return;}
if(args.Length==4&&args[2]=="--movie-video657"){await MovieVideo657Tests.RunAsync(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--party-text658"){PartyText658Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--mission659"){Mission659Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--info660"){Info660Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--controls661"){Controls661Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--config662-inventory"){Config662Inventory.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--sound-settings662"){SoundSettings662Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--field-movies666-alive"){FieldMovies666Tests.Run(args[0],args[1],true);return;}
if(args.Length==3&&args[2]=="--setup667"){Setup667Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--appendpack669"){AppendPack669Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--opcode-catalog669"){OpcodeCatalog669.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--append668"){AppendAutorun668Tests.Run(args[0],args[1]);return;}
// 669P exact memo: the native-oracle sprite batch fixture twice in one process (second pass served from Sys4NativeSpriteBatchState.TransformMemo, still
// compared with the native oracle vertices), then once more with Verify (every hit recomputed and compared).
if(args.Length==4&&args[2]=="--native-sprite-batch-memo669")
{
    foreach(var pass in new[]{"first","memo","verify"})
    {
        var dir=Path.Combine(args[1],pass);Directory.CreateDirectory(dir);Sys4ExactWordMemo.Verify=pass=="verify";
        var before=Sys4NativeSpriteBatchState.TransformMemo.Hits;NativeSpriteBatchTests.Run(args[3],dir);
        Console.WriteLine("pass="+pass+" hits+="+(Sys4NativeSpriteBatchState.TransformMemo.Hits-before)+" misses="+Sys4NativeSpriteBatchState.TransformMemo.Misses+" verified="+Sys4NativeSpriteBatchState.TransformMemo.Verified);
    }
    if(Sys4NativeSpriteBatchState.TransformMemo.Hits==0||Sys4NativeSpriteBatchState.TransformMemo.Verified==0)throw new InvalidOperationException("669P memo was not exercised.");
    Console.WriteLine("native-sprite-batch-memo669 PASS");return;
}
if(args.Length==6&&args[2]=="--movie-bridge-timing669"){Directory.CreateDirectory(args[1]);MovieBridgeTiming669Tests.Run(args[0],args[1],args[3],args[4].Split(',').Select(int.Parse).ToArray(),int.Parse(args[5]));return;}
if(args.Length==4&&args[2]=="--debugfield669"){DebugFieldLayer669Tests.Run(args[0],args[1],args[3]);return;}
if(args.Length==3&&args[2]=="--setup668-appends"){Setup667Tests.Run(args[0],args[1],true);return;}
if(args.Length==3&&args[2]=="--field-movies666"){FieldMovies666Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--debug-map-input666"){DebugMapInput666Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--debug-field665"){DebugField665Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--font-selection664"){FontSelection664Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--save663"){Save663Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--config662"){Config662Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--ruby662"){Ruby662Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--party-item-use656"){PartyItemUse656Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--party-actions654"){PartyActions654Tests.Run(args[0],args[1]);PartyInteractive644Tests.Run(args[0],args[1]);DevelopmentInput647Tests.Run(args[0],args[1]);GameplayEquipment622Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--party-smoke652"){PartyInteractive644Tests.Run(args[0],args[1]);DevelopmentTiming643Tests.Run(args[1]);DevelopmentInput647Tests.Run(args[0],args[1]);DevelopmentReveal651Tests.Run(args[1]);PartySmoke652Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--development-reveal651"){PartyInteractive644Tests.Run(args[0],args[1]);DevelopmentTiming643Tests.Run(args[1]);DevelopmentInput647Tests.Run(args[0],args[1]);DevelopmentReveal651Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--development-input647"){PartyInteractive644Tests.Run(args[0],args[1]);DevelopmentTiming643Tests.Run(args[1]);DevelopmentInput647Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--party-interactive644"){PartyInteractive644Tests.Run(args[0],args[1]);DevelopmentTiming643Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--development-timing643"){DevelopmentTiming643Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--compatibility-sources639"){CompatibilitySources639Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--compatibility-timer637"){CompatibilityTimer637Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--selected-boundary636"){SelectedBoundary636Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--selected-record635"){SelectedRecord635Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--checkpoint-read633"){CheckpointRead633Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--interactive632"){InteractiveSession632Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--saved-field631-restore"){SavedField631Tests.Run(args[0],args[1],false);return;}
if(args.Length==3&&args[2]=="--saved-field631"){SavedField631Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--party-presentation628"){PartyPresentation628Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--party-presentation627"){PartyPresentation627Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--party-entry-images626-physical"){PartyEntryImages626Tests.Physical(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--party-entry-images626"){PartyEntryImages626Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--party-images625-physical"){PartyImages625Tests.Physical(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--party-images625"){PartyImages625Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--party-entry623"){PartyEntry623Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--gameplay-equipment622"){GameplayEquipment622Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--gameplay-assignments621"){GameplayAssignments621Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--gameplay-recipe620"){GameplayRecipe620Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--gameplay-inventory619"){GameplayInventory619Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--script-identity618"){ScriptIdentityCatalog618Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--value-owner-checkpoint617"){ValueOwnerCheckpoint617Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--integer-owner-checkpoint616"){IntegerOwnerCheckpoint616Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--integer-checkpoint615"){IntegerFrameCheckpoint615Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--literal-call-writes613"){LiteralCallWrites613Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--scenario-preparation612"){ScenarioPreparation612Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--registry-checkpoint611"){RegistryCheckpoint611Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--record-checkpoint610"){RecordCheckpoint610Tests.Run(args[1]);RecordCheckpoint610Tests.ExistingRegressions(Path.Combine(args[1],"ExistingRecord"));return;}
if(args.Length==3&&args[2]=="--view-checkpoint609"){ViewCheckpoint609Tests.Run(args[1]);ViewCheckpoint609Tests.ExistingRegressions(Path.Combine(args[1],"ExistingView"));return;}
if(args.Length==3&&args[2]=="--queue-checkpoint608"){QueueCheckpoint608Tests.Run(args[1]);QueueCheckpoint608Tests.ExistingRegressions(Path.Combine(args[1],"ExistingQueue"));return;}
if(args.Length==3&&args[2]=="--graphics-checkpoint607"){GraphicsWaitCheckpoint607Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--scenario-stages606"){CanonicalScenarioStages606Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--battle-music603"){CanonicalBattleMusic603Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--selected-music602"){CanonicalSelectedMusic602Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--device-checkpoint601"){CanonicalDeviceCheckpoint601Tests.Run(args[1]);NativeFlaggedInputTests.Run(args[1]);CanonicalReplayBinding598Tests.Run(Path.Combine(args[1],"ReplayBinding"));return;}
if(args.Length==3&&args[2]=="--replay-binding598"){CanonicalReplayBinding598Tests.Run(args[1]);CanonicalBattlePump597Tests.Run(Path.Combine(args[1],"MoviePump"));return;}
if(args.Length==3&&args[2]=="--battle-pump597"){CanonicalBattlePump597Tests.Run(args[1]);CanonicalGameSession555Tests.Run(Path.Combine(args[1],"GameSession"));CanonicalBudget562Tests.Run(Path.Combine(args[1],"Budget"),false);return;}
if(args.Length==3&&args[2]=="--firstbattle587"){CanonicalFirstBattle587Tests.Run(args[1]);CanonicalFieldArrival586Tests.Run(args[1]);CanonicalGameStart585Tests.Run(args[1]);CanonicalStartup583Tests.Run(args[1]);CanonicalRouteInput582Tests.Run(args[1]);CanonicalRoute570Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--field-arrival586"){CanonicalFieldArrival586Tests.Run(args[1]);CanonicalGameStart585Tests.Run(args[1]);CanonicalStartup583Tests.Run(args[1]);CanonicalRouteInput582Tests.Run(args[1]);CanonicalRoute570Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--gamestart585"){CanonicalGameStart585Tests.Run(args[1]);CanonicalStartup583Tests.Run(args[1]);CanonicalRouteInput582Tests.Run(args[1]);CanonicalRoute570Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--startup583"){CanonicalStartup583Tests.Run(args[1]);CanonicalRouteInput582Tests.Run(args[1]);CanonicalRoute570Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--route-input582"){CanonicalRouteInput582Tests.Run(args[1]);CanonicalRoute570Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--ogg-retirement578"){OggRetirement578Tests.Run(args[1]);OggPreparationReadiness549Tests.Run(Path.Combine(args[1],"readiness"));OggPreparationCompletion550Tests.Run(Path.Combine(args[1],"completion"));BootstrapClient564Tests.Run(args[1]);CanonicalSave564Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--canonical-loop-music571"){CanonicalLoopMusic571Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--canonical-route570"){CanonicalRoute570Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--bootstrap-client564"){BootstrapClient564Tests.Run(args[1]);CanonicalSave564Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--canonical-publication575"){CanonicalPublication575Tests.Run(args[1]);BootstrapClient564Tests.Run(args[1]);CanonicalSave564Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--bootstrap-sound565"){BootstrapSoundOrdinal565Tests.Run(args[1]);NativeSoundPlayingQueryTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--canonical-runtime566"){var deployed=RuntimeFiles566Tests.Run(args[0],args[1]);var soundScope=Path.Combine(args[1],"Sound");Directory.CreateDirectory(soundScope);CanonicalSound561Tests.Run(args[0],soundScope,deployed);var preflightScope=Path.Combine(args[1],"Preflight");Directory.CreateDirectory(preflightScope);BootstrapClient564Tests.Run(preflightScope);return;}
if(args.Length==3&&args[2]=="--canonical-guard567"){CanonicalGuardLifetime567Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--canonical-registry568-audit"){CanonicalRegistry568Audit.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--canonical-admission569"){CanonicalAdmission569Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--bootstrap-inputs563"){BootstrapInputs563Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--canonical-budget562-regression"){CanonicalBudget562Tests.Run(args[1],false);var gameScope562=Path.Combine(args[1],"GameSession");Directory.CreateDirectory(gameScope562);CanonicalGameSession555Tests.Run(gameScope562);CanonicalWindowInput556Tests.Run(args[1]);NativeOwnedWindowInputTests.Run(args[1]);CanonicalFramePublication557Tests.Run(args[1]);LiveClock558Tests.Run(args[1]);TimedManager553Tests.Run(args[1]);var budgetVfs=new LegacyGameVfs(Path.Combine(args[0],"Ported Game/Original Game"),Path.Combine(args[0],"Ported Game/Mods"),Path.Combine(args[0],"Ported Game/Remaster"));var budgetHeader=Sys4Header.Parse(budgetVfs.ReadAllBytes("BTL.BIN"));HostClockJournalTests.Run(args[1]);RecordedNativeWaitTests.Run(budgetHeader,args[1]);RecordedNativeCallbackTests.Run(budgetHeader,args[1]);CooperativeShortSleepTests.Run(budgetHeader,args[1]);TimedCallbackContractTests.Run(args[0],budgetVfs,args[1]);NativeInputCallbackVmTests.Run(budgetHeader,args[1]);NativeHostCallbackVmTests.Run(budgetHeader,args[1]);return;}
if(args.Length==3&&args[2] is "--canonical-budget562-before" or "--canonical-budget562"){CanonicalBudget562Tests.Run(args[1],args[2].EndsWith("before"));return;}
if(args.Length==3&&args[2]=="--canonical-sound561"){CanonicalSound561Tests.Run(args[0],args[1]);args[2]="--sound-metadata561";}
if(args.Length==3&&args[2]=="--sound-metadata561"){var completed=Path.Combine(args[1],"completion");var readiness=Path.Combine(args[1],"readiness");Directory.CreateDirectory(completed);Directory.CreateDirectory(readiness);OggPreparationCompletion550Tests.Run(completed);OggPreparationReadiness549Tests.Run(readiness);return;}
if(args.Length==3&&args[2]=="--catalog-input560"){CatalogInput560Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--live-clock558"){LiveClock558Tests.Run(args[1]);TimedManager553Tests.Run(args[1]);Directory.CreateDirectory(args[1]);var liveVfs=new LegacyGameVfs(Path.Combine(args[0],"Ported Game/Original Game"),Path.Combine(args[0],"Ported Game/Mods"),Path.Combine(args[0],"Ported Game/Remaster"));var liveHeader=Sys4Header.Parse(liveVfs.ReadAllBytes("BTL.BIN"));HostClockJournalTests.Run(args[1]);RecordedNativeWaitTests.Run(liveHeader,args[1]);RecordedNativeCallbackTests.Run(liveHeader,args[1]);CooperativeShortSleepTests.Run(liveHeader,args[1]);TimedCallbackContractTests.Run(args[0],liveVfs,args[1]);return;}
if(args.Length==3&&args[2]=="--canonical-frame557"){CanonicalFramePublication557Tests.Run(args[1]);CanonicalWindowInput556Tests.Run(args[1]);CanonicalGameSession555Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--canonical-input556"){CanonicalWindowInput556Tests.Run(args[1]);NativeOwnedWindowInputTests.Run(args[1]);CanonicalGameSession555Tests.Run(args[1]);HostClockJournalTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--canonical-game555"){CanonicalGameSession555Tests.Run(args[1]);return;}
if(args.Length==3&&args[2] is "--audio-stall554-memory" or "--audio-stall554-heartbeat"){AudioStall554Tests.Run(args[0],args[1],args[2].EndsWith("heartbeat"));return;}
if(args.Length==3&&args[2]=="--timed-manager553-regression"){Directory.CreateDirectory(args[1]);var timingVfs=new LegacyGameVfs(Path.Combine(args[0],"Ported Game/Original Game"),Path.Combine(args[0],"Ported Game/Mods"),Path.Combine(args[0],"Ported Game/Remaster"));var timingHeader=Sys4Header.Parse(timingVfs.ReadAllBytes("BTL.BIN"));HostClockJournalTests.Run(args[1]);RecordedNativeWaitTests.Run(timingHeader,args[1]);RecordedNativeCallbackTests.Run(timingHeader,args[1]);CooperativeShortSleepTests.Run(timingHeader,args[1]);TimedCallbackContractTests.Run(args[0],timingVfs,args[1]);return;}
if(args.Length==3&&args[2]=="--timed-manager553"){TimedManager553Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--cold-music551"){BattleMusicCandidates551Tests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--ogg-completion550"){OggPreparationCompletion550Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--ogg-readiness549"){OggPreparationReadiness549Tests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--parsed-input548"){CanonicalParsedInput548Tests.Run(args[1]);return;}
if(args.Length==4&&args[3]=="--candidate-ogg382"){CandidateOggCodecTests382.Run(args[1],args[2]);return;}
if(args.Length==4&&args[3]=="--candidate-signal384"){CandidateOggCodecTests382.Run(args[1],args[2]);CandidateOggCodecTests382.RunSignal384(args[1],args[2]);return;}
if(args.Length==3&&args[2]=="--native-startup-modal360"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true,true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-startup-op361"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true,true,true,true,true,true,true,true);return;}
// 526: the 523 route with FIELD's keyboard approach instead of the drag, bounded 3000 passes after the accepted move.
// 527: 526 plus later player turns by keyboard until the first BTL.BIN instruction (exploration; 60000 passes after the last move).
if(args.Length==6&&args[2]=="--native-field-turns527"){NativeJoinedRawBinding.FieldKeyboardApproach=true;NativeJoinedRawBinding.MultiTurnKeys=true;NativeJoinedRawBinding.KeyRouteStopAfterPasses=60000;args[2]="--native-startup-title364";}
if(args.Length==6&&args[2]=="--native-field-keys526"){NativeJoinedRawBinding.FieldKeyboardApproach=true;NativeJoinedRawBinding.KeyRouteStopAfterPasses=3000;args[2]="--native-startup-title364";}
if(args.Length==6&&args[2]=="--native-title-gate534"){NativeJoinedRawBinding.TitleViaGate=true;try{NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true,true,true,true,true,true,true,true,true,(vfs,settings)=>new NativeStartupSound(vfs,settings,args[3],args[4],args[5]),true);}finally{NativeJoinedRawBinding.WriteTitleGate(args[1]);}return;}
if(args.Length==6&&args[2]=="--native-startup-title364"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true,true,true,true,true,true,true,true,true,(vfs,settings)=>new NativeStartupSound(vfs,settings,args[3],args[4],args[5]),true);return;}
if(args.Length==6&&args[2]=="--native-startup-title363"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true,true,true,true,true,true,true,true,true,(vfs,settings)=>new NativeStartupSound(vfs,settings,args[3],args[4],args[5]));return;}
if(args.Length==3&&args[2]=="--native-startup-title362"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true,true,true,true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-target-transition500"){NativeTargetTransitionTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-modal-movie-pass359"){NativeModalMoviePassTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-sound-playing363"){NativeSoundPlayingQueryTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-bgm-forced364"){NativeBgmForcedStartTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-pcm-owner365"){NativePcmBgmOwnerTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-music-index366"){NativeMusicIndexTests.RunAuthored(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-sound-buffer368"){NativeSoundBufferPlaybackTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-sound-refill369"){NativeSoundStreamRefillTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-sound-bank372"){NativeSoundBankProtocolTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-sound-gates373"){NativeSoundBankGateTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-resource-cursor374"){NativeResourceCursorTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-sound-load375"){NativeSoundBankLoadTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-ogg-decode377"){NativeOggDecodeTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-ogg-init376"){NativeOggInitializationTests.Run(args[1]);return;}
if(args.Length==3&&args[2]=="--native-pcm-quantization370"){NativePcmQuantizationTests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-direct-movie-run357"){Directory.CreateDirectory(args[1]);PreparedNativeMovieLifecycleTests.RunDirectStart357(args[1]);return;}
if(args.Length==3&&args[2]=="--native-session-bindings355"){Directory.CreateDirectory(args[1]);NativeSessionSaveTests.RunFreshBindings(new LegacyGameVfs(Path.Combine(args[0],"Ported Game/Original Game"),Path.Combine(args[0],"Ported Game/Mods"),Path.Combine(args[0],"Ported Game/Remaster")),args[1]);return;}
if(args.Length==3&&args[2]=="--native-startup-opening-resume356"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-modal-gate532"){NativeJoinedRawBinding.ModalViaGate=true;NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true,true,true,true,true,true,true);NativeJoinedRawBinding.WriteModalGate(args[1]);return;}
if(args.Length==3&&args[2]=="--native-opening-gate532-resume"){NativeJoinedRawBinding.OpeningViaGate=true;NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-opening-gate532"){NativeJoinedRawBinding.OpeningViaGate=true;NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-startup-opening-manager354"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-startup-opening353"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-startup-entry352"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-startup-catalog351"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-startup-canvas350"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-startup-init2-frontier350"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-startup-preload349"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-startup-background348"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-startup-bindings347"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-startup-font342"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true,true);return;}
if(args.Length==3&&args[2]=="--native-font-config341"){NativeStartupNumericFacts.RunFontConfiguration(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-adv-startup334"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-adv-reset336"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true);return;}
if(args.Length==3&&args[2]=="--native-startup-images337"){NativeJoinedRawBinding.TestAdvStartup(args[0],args[1],true,true);return;}
if(args.Length==3&&args[2]=="--native-startup-parser333"){NativeStartupParserRecovery.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-concat193"){Directory.CreateDirectory(args[1]);var concatVfs=new LegacyGameVfs(Path.Combine(args[0],"Ported Game/Original Game"),Path.Combine(args[0],"Ported Game/Mods"),Path.Combine(args[0],"Ported Game/Remaster"));NativeConcatTests.Run(Sys4Header.Parse(concatVfs.ReadAllBytes("BTL.BIN")),args[1]);return;}
if(args.Length==3&&args[2]=="--mod-system"){Directory.CreateDirectory(args[1]);ModSystemTests.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--vfs-loose-inventory"){Directory.CreateDirectory(args[1]);VfsLooseInventory.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--append-inventory"){Directory.CreateDirectory(args[1]);AppendInventory.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--layer-config"){var home=Path.GetFullPath(args[0]);try{var layerVfs=new LegacyGameVfs(PortLayerConfiguration.GameDataDirectory(home),PortLayerConfiguration.Load(home).ActiveLayers(home,PortLayerConfiguration.GameDataDirectory(home)),Path.Combine(home,"Remaster"));Console.WriteLine("LOADS "+layerVfs.LayerSummary);}catch(Exception ex){Console.WriteLine("REFUSES "+ex.GetType().Name+": "+ex.Message);}return;}
if(args.Length==3&&args[2]=="--native-polygon-hit"){Directory.CreateDirectory(args[1]);var polygonVfs=new LegacyGameVfs(Path.Combine(args[0],"Ported Game/Original Game"),Path.Combine(args[0],"Ported Game/Mods"),Path.Combine(args[0],"Ported Game/Remaster"));NativePolygonHitTests.Run(Sys4Header.Parse(polygonVfs.ReadAllBytes("BTL.BIN")),args[1]);return;}
if(args.Length==3&&args[2]=="--native-transient-cleanup332"){Directory.CreateDirectory(args[1]);var cleanupVfs=new LegacyGameVfs(Path.Combine(args[0],"Ported Game/Original Game"),Path.Combine(args[0],"Ported Game/Mods"),Path.Combine(args[0],"Ported Game/Remaster"));NativeJoinedRawBinding.TestTransientCleanup(Sys4Header.Parse(cleanupVfs.ReadAllBytes("BTL.BIN")),args[1]);return;}
if(args.Length==3&&args[2]=="--native-source-preparation312"){NativeReachedSourcePreparation.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-source-physical313"){NativeReachedSourcePhysicalPreparation.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-source-history315"){NativeReachedSourceHistory.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-joined-raw326"){NativeReachedSourceHistory.Run(args[0],args[1],true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-presentation-gaps330"){NativePresentationGapInventory.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-joined-control331"){NativeReachedSourceHistory.Run(args[0],args[1],true,true,true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-joined-view329"){NativeReachedSourceHistory.Run(args[0],args[1],true,true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-host-load-source328"){NativeReachedSourceHistory.Run(args[0],args[1],true,true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-joined-digits327"){NativeReachedSourceHistory.Run(args[0],args[1],true,true,true,true,true);return;}
if(args.Length==3&&args[2]=="--native-joined-explicit-target325"){NativeReachedSourceHistory.Run(args[0],args[1],true,true,true);return;}
if(args.Length==3&&args[2]=="--native-joined-source-text323"){NativeReachedSourceHistory.Run(args[0],args[1],true,true);return;}
if(args.Length==3&&args[2]=="--native-source-occurrences322"){NativeReachedSourceHistory.Run(args[0],args[1],true);return;}
if(args.Length==3&&args[2]=="--native-source-sensitivity316"){NativeInitialResourceSensitivity.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-startup-facts318"){NativeStartupNumericFacts.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-font-history319"){NativeReachedFontPreparation.Run(args[0],args[1]);return;}
if(args.Length==3&&args[2]=="--native-text-recipes321"){NativeReachedTextRecipes.Run(args[0],args[1]);return;}
if(args.Length==2&&args[0] is "--target-device-prepared" or "--target-device-prepared-load")
{
    TargetDeviceCreationTests.RunPrepared(args[1],args[0]=="--target-device-prepared-load");return;
}
if(args.Length==2&&args[0]=="--target-device-path")
{
    TargetDeviceCreationTests.Run(args[1]);return;
}
if(args.Length==1&&args[0]=="--probe-failure-test")
{
    if((ProbeProcessSafety.CurrentMode&0x8003)!=0x8003)throw new InvalidOperationException("Owned failure mode missing.");
    Console.WriteLine("Owned error mode=0x8003");
    throw new InvalidOperationException("Controlled owned probe failure");
}
var nativeMovieControls=args.Length==4&&args[2]=="--native-movie-controls";
var queueProgress=args.Length==4&&args[2]=="--native-queue-progress";
var queueFallback=args.Length==4&&args[2]=="--prepared-queue-fallback";
var queueHost=args.Length==4&&args[2] is "--prepared-type0-queue-host" or "--prepared-range-queue-host" or "--prepared-frame-queue-host";
var queueDevice=args.Length==4&&args[2]=="--target-device-after-oracle";
var queueFade=args.Length==4&&args[2]=="--prepared-queue-fade";
var nativeMovieWait=args.Length==4&&args[2]=="--native-movie-wait-runtime";
var nativeViewSites=args.Length==3&&args[2]=="--native-view-sites";
var matrixBlend=args.Length==4&&args[2]=="--native-matrix-blend";
var matrixMath=args.Length==4&&args[2]=="--native-matrix-math";
var windowInitialization=args.Length==3&&args[2]=="--native-window-initialization";
var windowGeometry=args.Length==4&&args[2]=="--native-window-geometry";
var textEllipse=args.Length==4&&args[2]=="--native-text-ellipse";
var fontSizeTransition=args.Length==4&&args[2]=="--native-font-size-transition";
var fontLayout=args.Length==4&&args[2]=="--native-font-layout";
var fontRebuild=args.Length==4&&args[2]=="--native-font-rebuild";
var decoratedGlyphCache=args.Length==4&&args[2]=="--native-decorated-glyph-cache";
var directGlyph=args.Length==4&&args[2]=="--native-direct-glyph";
var directTextAdvance=args.Length==4&&args[2]=="--native-direct-text-advance";
var fontHistory=args.Length==4&&args[2]=="--native-font-history";
var completeFontLayout=args.Length==4&&args[2]=="--native-font-complete-layout";
var fontGlobal=args.Length==4&&args[2]=="--native-font-global";
var fontAspect=args.Length==4&&args[2]=="--native-font-aspect";
var fontBootstrap=args.Length==4&&args[2]=="--native-font-bootstrap";
var fontCatalog=args.Length==4&&args[2]=="--native-font-catalog";
var fontMetrics=args.Length==4&&args[2]=="--native-font-metrics";
var numericText=args.Length==4&&args[2]=="--native-numeric-text";
var nativeFont=args.Length==4&&args[2] is "--native-font-preparation" or "--native-font-gpu";
var glyphRaster=args.Length==4&&args[2]=="--native-glyph-raster";
var recordRaster=args.Length==4&&args[2]=="--prepared-record-raster";
var spritePosition=args.Length==4&&args[2]=="--native-sprite-position";
var recordRegistry=args.Length==4&&args[2]=="--native-record-registry";
var spriteConnection=args.Length==4&&args[2]=="--prepared-sprite-connection";
var spriteVertices=args.Length==4&&args[2]=="--native-sprite-vertices";
var dividedSource=args.Length==4&&args[2]=="--native-divided-source";
var spriteBatch=args.Length==4&&args[2]=="--native-sprite-batch";
var spriteGeometry=args.Length==4&&args[2]=="--native-sprite-geometry";
var spriteTransform=args.Length==4&&args[2]=="--native-sprite-transform";
var spriteClip=args.Length==4&&args[2]=="--native-sprite-clip";
var nativeAmbient=args.Length==4&&args[2]=="--native-record-ambient";
var ambientPivot=args.Length==4&&args[2]=="--native-ambient-window-pivot";
var windowPivot=args.Length==4&&args[2]=="--native-window-pivot";
var nativeViewHost=args.Length==3&&args[2]=="--native-configured-view";
var nativeViewPrefix=args.Length==3&&args[2]=="--native-view-prefix";
var nativePrefixInventory=args.Length==3&&args[2]=="--native-prefix-inventory";
var nativeRecordMatrices=args.Length==3&&args[2]=="--native-record-matrices";
var nativeRotation=args.Length==3&&args[2] is "--native-rotation-math" or "--native-finite-rotation";
var nativeRecordLocal=args.Length==4&&args[2]=="--native-record-local-output";
if (!fontSizeTransition&&!decoratedGlyphCache&&!directGlyph&&!directTextAdvance&&!fontHistory&&!completeFontLayout&&!fontGlobal&&!fontAspect&&!fontBootstrap&&!fontCatalog&&!fontRebuild&&!fontLayout&&!textEllipse&&!fontMetrics&&!numericText&&!nativeFont&&!glyphRaster&&!recordRaster&&!spritePosition&&!recordRegistry&&!spriteConnection&&!spriteVertices&&!dividedSource&&!spriteBatch&&!spriteGeometry&&!spriteTransform&&!spriteClip&&!nativeAmbient&&!ambientPivot&&!nativeRecordLocal&&!nativeRotation&&!nativeRecordMatrices&&!windowInitialization&&!windowGeometry&&!nativeViewPrefix&&!nativePrefixInventory&&!windowPivot&&!queueDevice&&!nativeViewHost&&!matrixMath&&!matrixBlend&&!nativeViewSites&&!nativeMovieWait&&!nativeMovieControls&&!queueProgress&&!queueFallback&&!queueFade&&!queueHost&&(args.Length is < 2 or > 3 || args.Length == 3 && args[2] is not ("--advance" or "--cancel" or "--surface-scan" or "--engage" or "--compact-engage" or "--timed" or "--exchange-review" or "--exchange-fixture" or "--animation-review" or "--movie-plan" or "--animated-engage" or "--movie-catalog" or "--prepared-target-raster" or "--prepared-target-sampling" or "--scenario-inventory" or "--native-queue-type3" or "--prepared-queue-blur" or "--native-operand-text")))
    throw new ArgumentException("Usage: CombatBoundaryProbe <workspace-root> <artifact-directory> [--advance|--cancel|--surface-scan|--engage|--timed]");
var advance = args.Length == 3;
var cancel = args.Length == 3 && args[2] == "--cancel";
var compactEngage = args.Length == 3 && args[2] == "--compact-engage";
var animatedEngage = args.Length == 3 && args[2] == "--animated-engage";
var engage = args.Length == 3 && args[2] is "--engage" or "--compact-engage" or "--animated-engage";
var root = Path.GetFullPath(args[0]);
var output = Path.GetFullPath(args[1]);
if (!output.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
    throw new ArgumentException("Artifacts must stay within workspace.");
Directory.CreateDirectory(output);
TitleAssetResolver.WorkspaceRoot = root;
var vfs = new LegacyGameVfs(Path.Combine(root, "Ported Game", "Original Game"),
    Path.Combine(root, "Ported Game", "Mods"), Path.Combine(root, "Ported Game", "Remaster"));
if(args.Length==3&&args[2]=="--scenario-inventory"){ScenarioEventInventory.Run(vfs,output);return;}
if(args.Length==3&&args[2]=="--native-queue-type3"){NativeQueueType3Tests.Run(root,output);return;}
if(args.Length==3&&args[2]=="--prepared-queue-blur"){PreparedQueueBlurTests.Run(output);return;}
if(args.Length==3&&args[2]=="--native-operand-text"){NativeOperandTextTests.Run(output);return;}
if(queueDevice){TargetDeviceCreationTests.RunAfterOracle(root,args[3]);return;}
if(windowInitialization){NativeWindowInitializationTests.Run(vfs,output);NativeWindowInitializationTests.Run(vfs,output,Sys4NativeWindowPrecision.Double53);NativeWindowGeometryTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeWindowPrecision219/x86"),output,Sys4NativeWindowPrecision.Double53);return;}
if(nativePrefixInventory){NativePrefixOwnershipInventory.Run(vfs,output);return;}
if(nativeViewPrefix){NativeConfiguredViewPrefix.Run(vfs,output);return;}
if(nativeRecordMatrices){NativeImageRgbaTests.Run(vfs,output);NativeConfiguredViewVmTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);NativeRecordMatrixTests.Run(output);NativeRecordMatrixReview.Run(vfs,output);return;}
if(nativeRotation){if(args[2]=="--native-finite-rotation")NativeFiniteRotationTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeFiniteRotation244Verified/x86"),output);else NativeRotationMathTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeRotationMath223NativeVerified/x86"),output);return;}
if(nativeRecordLocal){NativeRecordColorAtlasTests.Run(args[3],output);NativeRecordMatrixTests.Run(output);return;}
if(queueHost){try{PreparedType0QueueHostTests.Run(root,args[3],output,args[2] is "--prepared-range-queue-host" or "--prepared-frame-queue-host",args[2]=="--prepared-frame-queue-host");}
    catch{TargetDeviceCreationTests.DescribeFailure(output);throw;}return;}
if(nativeMovieWait){await NativeMovieWaitRuntimeTests.Run(vfs,args[3],output);return;}
if(nativeViewHost){NativeConfiguredViewTests.Run(output);PreparedConfiguredViewTests.Run(output);PreparedWindowPivotHostTests.Run(output);NativeConfiguredViewPrefixTests.Run(vfs,Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeConfiguredView217Native/x86"),output);NativeConfiguredViewVmTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);return;}
if(nativeViewSites){NativeConfiguredViewSites.Run(vfs,output);return;}
if(queueFade){PreparedQueueFadeTests.Run(args[3],output);return;}
if(queueFallback){PreparedQueueFallbackTests.Run(args[3],output);return;}
if(matrixMath){NativeMatrixMathTests.Run(args[3],output);return;}
if(windowGeometry){NativeWindowGeometryTests.Run(args[3],output);return;}
if(textEllipse){NativeTextEllipseTests.Run(args[3],output);return;}
if(fontLayout){NativeFontLayoutTests.Run(args[3],output);return;}
if(fontRebuild){NativeFontRebuildTests.Run(args[3],output);return;}
if(decoratedGlyphCache){NativeDecoratedGlyphCacheTests.Run(args[3],output);return;}
if(directGlyph){NativeDirectGlyphTests.Run(args[3],output);return;}
if(directTextAdvance){NativeDirectTextAdvanceTests.Run(args[3],output);return;}
if(fontHistory){NativeFontHistoryTests.Run(args[3],output);return;}
if(completeFontLayout){NativeFontCompleteLayoutTests.Run(args[3],output);return;}
if(fontGlobal){NativeFontGlobalTests.Run(args[3],output);return;}
if(fontAspect){NativeFontAspectTests.Run(args[3],output);return;}
if(fontBootstrap){NativeFontBootstrapTests.Run(args[3],output);return;}
if(fontCatalog){NativeFontCatalogTests.Run(args[3],output);return;}
if(fontMetrics){NativeFontMetricsTests.Run(args[3],output);return;}
if(numericText){NativeNumericTextTests.Run(args[3],output);return;}
if(nativeFont){NativeFontPreparationTests.Run(args[3],output,args[2]=="--native-font-gpu");return;}
if(glyphRaster){NativeGlyphRasterTests.Run(args[3],output);return;}
if(fontSizeTransition){NativeFontSizeTransitionTests.Run(args[3],output);return;}
if(recordRaster){PreparedRecordRasterTests.Run(args[3],output);return;}
if(spritePosition){NativeSpritePositionTests.Run(args[3],output);return;}
if(recordRegistry){NativeRecordRegistryTests.Run(args[3],output);return;}
if(spriteConnection){PreparedSpriteConnectionTests.Run(args[3],output);return;}
if(spriteVertices){NativeSpriteVerticesTests.Run(args[3],output);return;}
if(dividedSource){NativeDividedSourceTests.Run(args[3],output);return;}
if(spriteBatch){NativeSpriteBatchTests.Run(args[3],output);NativeSpriteTransformTests.Run(args[3],output);return;}
if(spriteGeometry){NativeSpriteGeometryTests.Run(args[3],output);return;}
if(spriteTransform){NativeSpriteTransformTests.Run(args[3],output);return;}
if(spriteClip){NativeSpriteClipTests.Run(args[3],output);return;}
if(nativeAmbient){NativeRecordAmbientTests.Run(args[3],output);return;}
if(ambientPivot){NativeAmbientWindowPivotTests.Run(args[3],output);return;}
if(windowPivot){NativeWindowPivotTests.Run(args[3],output);return;}
if(matrixBlend){NativeMatrixBlendTests.Run(args[3],output);return;}
if(queueProgress){NativeQueueProgressTests.Run(args[3],output);return;}
if(nativeMovieControls){await NativeMovieControlTransportTests.RunAsync(root,args[3],output);return;}
if(args.Length==3&&args[2]=="--prepared-target-raster"){PreparedTargetRasterTests.Run(root,output);return;}
if(args.Length==3&&args[2]=="--prepared-target-sampling"){PreparedTargetSamplingTests.Run(output);return;}
InstructionIndexTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
PairKeySortTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
TextureMetadataCacheTests.Run(output,vfs.GameDataRoot);
NativeDeadlineTimerTests.Run(output);
NativeQueueOwnershipTests.Run(output);
NativeHostFlagOwnerTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
HostClockJournalTests.Run(output);
RecordedNativeWaitTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
RecordedNativeCallbackTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
CooperativeShortSleepTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
NativeInputActionCountTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),vfs,output);
NativeInputCallbackBankTests.Run(output);
NativeInputCallbackVmTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
NativeDeviceInputTests.Run(vfs,output);
NativeJoystickInputTests.Run(output);
NativeJoystickDeviceTests.Run(output);
NativeFlaggedInputTests.Run(output);
NativeHostCallbackVmTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
NativeInstructionRouteTests.Run(output);
NativeBgmFadeTests.Run(output);
NativeBgmFadeManagerTests.Run(output);
NativeAudioJournalTests.Run(output);
NativeBgmVmTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
NativeInputFlushTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
NativeSkipVmTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
NativeInputShadowTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
NativeOwnedWindowInputTests.Run(output);
NativeMouseRegionTests.Run(output);
NativeMouseVmTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
StartupConfigurationTests.Run(output);
ContinuationClockTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
NativeGraphicsObjectTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
NativeGraphicsFiniteManagerTests.Run(output);
NativeDeviceSceneTests.Run(output);
NativeSurfaceTransitionQueueTests.Run(output);
NativeSurfaceCommandVmTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
NativeType0QueueWorkerTests.Run(output);
NativeRangeRenderPassTests.Run(output);
NativeTargetPixelBankTests.Run(output);
NativeTargetSnapshotTests.Run(output);
NativeMovieManagerPendingTests.Run(output);
NativeMovieWaitJournalTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),vfs,output);
NativeFrameRenderGateTests.Run(output);
NativeTargetTransitionTests.Run(output);
NativeConfiguredViewTests.Run(output);
PreparedConfiguredViewTests.Run(output);
PreparedWindowPivotHostTests.Run(output);
NativeConfiguredViewPrefixTests.Run(vfs,Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeConfiguredView217Native/x86"),output);
NativeWindowInitializationTests.Run(vfs,output);
NativeWindowInitializationTests.Run(vfs,output,Sys4NativeWindowPrecision.Double53);
NativeWindowGeometryTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeWindowPrecision219/x86"),output,Sys4NativeWindowPrecision.Double53);
NativeWindowGeometryTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeWindowGeometry218Verified/x86"),output);
NativeWindowPivotTests.Run(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeWindowPivot215Verified/x86"),output);
NativeConfiguredViewVmTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
PreparedGraphicsWaitHostTests.Run(vfs,output);
NativeStaticRangeCaptureTests.Run(Sys4ScriptParser.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
NativeRangeSourcePixels.Test(output);
NativeTargetBlendTests.Run(root,output);
NativeDividedTextureGeometryTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
NativeGraphicsWaitTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
NativeMovieGraphicsWaitTests.Run(output);
await NativeMovieEffectCompletionTests.RunAsync(output);
MovieOpcodeContractTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
MovieJournalTests.Run(vfs,output);
MovieManagerPassTests.Run(output);
await MovieManagerPassTests.RunAsync(output);
ReadableReferenceAudit.Run(root,vfs,output);
IntegerCellTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
IntegerOperandPathTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
NativeIntegerKernelTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
BattleImageReadinessTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")),output);
var readinessSession=new GameSession(vfs){InteractiveMessageWaits=true,TrackNativeInputBanks=true};
WorkspaceSaveService.LoadQuick(readinessSession,vfs);
var readinessVm=readinessSession.Prologue!.Vm;
if(!readinessVm.CanPromoteNativeInputBank||readinessVm.NativeInputCallbacks==null)
    throw new InvalidOperationException("Restored FIELD input bank shadow is not promotable.");
var freshReadinessSession=new GameSession(vfs){InteractiveMessageWaits=true};
var freshReadiness=freshReadinessSession.StartNewGame();
var readinessMovieCatalog=new Sys4BattleMovieCatalog(Sys4ScriptParser.Parse(vfs.ReadAllBytes("BTANINIT.BIN")));
File.WriteAllText(Path.Combine(output,"battle-image-readiness-current.json"),JsonSerializer.Serialize(new {
    nativeInputBankShadow=new{promotable=readinessVm.CanPromoteNativeInputBank,slot=readinessVm.NativeInputSlot,
        targets=Enumerable.Range(0,33).Select(action=>readinessVm.NativeInputCallbacks!.Target(0,action)).ToArray()},
    sources=readinessSession.CurrentBattleImageSources(),
    soundSources=readinessSession.CurrentBattleSoundSources(),
    bgmTracks=readinessSession.CurrentBattleBgmTracks(),
    freshNewGameMovies=readinessMovieCatalog.CurrentUnitSources(freshReadiness.Vm).Select(s=>new{s.ResourceId,s.Width,s.Height}).ToArray(),
    restoredMovies=readinessMovieCatalog.CurrentUnitSources(readinessVm).Select(s=>new{s.ResourceId,s.Width,s.Height}).ToArray(),
    matching=readinessVm.CaptureGlobalDataSnapshot().Integers.Where(pair=>pair.Value==14180)
        .Select(pair=>$"0x{pair.Key:X}").ToArray()},new JsonSerializerOptions{WriteIndented=true}));
RecordedNativeWaitTests.RunSaveGuard(readinessSession,vfs,output);
NativeSessionSaveTests.Run(vfs,output);
IntegerSetTests.Run(output);
if(args.Length==3&&args[2]=="--exchange-review") { ExchangeBoundaryReview.Scan(root,vfs,output);return; }
if(args.Length==3&&args[2]=="--exchange-fixture") { ExchangeFixtureProof.Run(root,vfs,output);return; }
if(args.Length==3&&args[2]=="--movie-plan")
{
    foreach(var name in new[]{"BTANINIT.BIN","BTL.BIN","CALCDMG.BIN"})
    {
        var bytes=vfs.ReadAllBytes(name);var document=Sys4ScriptParser.Parse(bytes);
        File.WriteAllLines(Path.Combine(output,name+".numeric.tsv"),document.Instructions.Select(i=>
            $"{i.ByteOffset:X}\t{i.Opcode:X}\t"+string.Join(" ",i.Arguments.Select(a=>$"{a.Type:X}:{a.RawValue:X}"))));
    }
    return;
}
if(args.Length==3&&args[2]=="--animation-review") { BattleAnimationCatalogReview.Run(root,vfs,output);return; }
if (args.Length == 3 && args[2] == "--timed")
{
    TimedCallbackContractTests.Run(root, vfs, output);
    return;
}
string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));
var savePath = WorkspaceSaveService.QuickSavePath;
var saveHash = Hash(File.ReadAllBytes(savePath));
PreferenceContractTests.Run(vfs, output);
StartupSurfaceTests.Run(vfs, output);
var syntheticCases = AbsoluteContractTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("SELACT.BIN")));
SurfaceOwnershipTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("DRAWCHP.BIN")), output);
CombatMediaContractTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")), output);
DelayedChannelContractTests.Run(Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN")), output);
MediaCacheContractTests.Run(output);

// Structural graph uses parsed operands only; no data strings/images/audio inspected.
var pending = new Queue<string>(new[] { "FIELD.BIN", "SELACT.BIN", "BTL.BIN" });
// BTRTN's indexed local bank starts at local a; locals b..f contain these five
// authored reaction script IDs. The lookup index/branch still needs route proof.
foreach (var resource in new[] { 0x44B6, 0x44B7, 0x44B8, 0x44B9, 0x44BA })
    pending.Enqueue(vfs.ResolveNumeric(resource).LogicalId);
var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
var manifest = new List<object>();
var edges = new List<object>();
var opcodes = new List<object>();
var corpus = File.ReadLines(Path.Combine(root, "Tools", "Artifacts", "OpcodeCensus", "Corpus", "effective-sys4-scripts.csv"))
    .Skip(1).Select(line => line.Split(',').Select(field => field.Trim('"')).ToArray()).ToArray();
var expectedHashes = corpus.ToDictionary(fields => fields[0], fields => fields[3], StringComparer.OrdinalIgnoreCase);
var mountedIndexes = Enumerable.Range(1, 3).ToDictionary(mount => mount, mount =>
    Sys4IndexReader.Read(File.ReadAllBytes(Path.Combine(root, "Ported Game", "Original Game", $"APPEND{mount:D2}.AAI"))));
string ResourceName(uint resource)
{
    var mount = (int)(resource >> 24);
    return mount == 0 ? vfs.ResolveNumeric(unchecked((int)resource)).LogicalId :
        mountedIndexes[mount].Entries[checked((int)(resource & 0xFFFFFF))].Name;
}
var arities = File.ReadLines(Path.Combine(root, "Tools", "Artifacts", "OpcodeCensus", "opcode-ledger.csv"))
    .Skip(1).Where(line => !string.IsNullOrWhiteSpace(line)).Select(line => line.Split(',')).ToDictionary(fields =>
        Convert.ToUInt32(fields[0].Trim('"')[2..], 16), fields => int.Parse(fields[3].Trim('"')));
// Census supplies complete native operand counts. Unlike the runtime parser, this scan
// can inventory unsupported services, and never decodes data strings or images.
List<Sys4Instruction> Scan(byte[] bytes)
{
    var header = Sys4Header.Parse(bytes);
    var end = header.Tables.Take(3).Min(table => table.ByteOffset);
    var result = new List<Sys4Instruction>();
    for (var offset = Sys4Header.Size; offset < end;)
    {
        var start = offset;
        var opcode = BitConverter.ToUInt32(bytes, offset);
        offset += 4;
        if (!arities.TryGetValue(opcode, out var count)) throw new InvalidOperationException($"Census missing {opcode:X}");
        var operands = new List<Sys4Argument>();
        for (var index = 0; index < count; index++, offset += 8)
        {
            var type = BitConverter.ToUInt32(bytes, offset);
            var raw = BitConverter.ToUInt32(bytes, offset + 4);
            operands.Add(new Sys4Argument(type, raw));
            if (type == 2 || (opcode == 0x64 && index == 1))
                end = Math.Min(end, checked(Sys4Header.Size + (int)raw * 4));
        }
        if (offset > end) throw new InvalidOperationException("Instruction extends beyond code table.");
        result.Add(new Sys4Instruction(start, opcode, "numeric", operands));
    }
    return result;
}
// Producer-derived callbacks, including mounted autoruns. This is structural inspection,
// not execution or a claim that the current runtime supports mounted resource IDs.
var callbackProducers = new List<object>();
foreach (var fields in corpus.Where(fields => fields[0].Equals("INIT2.bin", StringComparison.OrdinalIgnoreCase) ||
                                            fields[0].EndsWith("$AUTORUN.BIN", StringComparison.OrdinalIgnoreCase)))
    foreach (var instruction in Scan(File.ReadAllBytes(Path.Combine(root, fields[1]))))
        if (instruction.Opcode == 0x55 && instruction.Arguments[0].Type == 3 &&
            instruction.Arguments[0].RawValue is >= 0x3D40C0 and < 0x3D4300 && instruction.Arguments[1].Type == 0)
        {
            var target = ResourceName(instruction.Arguments[1].RawValue);
            pending.Enqueue(target);
            callbackProducers.Add(new { script = fields[0], offset = $"0x{instruction.ByteOffset:X}",
                cell = $"0x{instruction.Arguments[0].RawValue:X}",
                resource = $"0x{instruction.Arguments[1].RawValue:X}", target });
        }
Write("callback-producers.json", callbackProducers);
Write("surface-three-producers.json", new[] { "SYSTEM4.BIN", "TITLE.BIN", "INIT.BIN", "INIT2.BIN", "GAMESTART.BIN", "FIELD.BIN", "AIM.BIN", "SELACT.BIN" }
    .SelectMany(name => Scan(vfs.ReadAllBytes(name)).Where(instruction =>
        instruction.Opcode is 0x1F8 or 0x1FA && instruction.Arguments[0].RawValue == 3 ||
        instruction.Opcode is 0x1F9 or 0x1FB && instruction.Arguments[1].RawValue == 3)
        .Select(instruction => new { name, offset=$"0x{instruction.ByteOffset:X}", opcode=$"0x{instruction.Opcode:X}",
            operands=instruction.Arguments.Select(argument=>new {argument.Type, raw=$"0x{argument.RawValue:X}"}) })));
if (args.Length == 3 && args[2] == "--surface-scan") return;
while (pending.TryDequeue(out var scriptName))
{
    if (!visited.Add(scriptName)) continue;
    var selected = corpus.Single(fields => fields[0].Equals(scriptName, StringComparison.OrdinalIgnoreCase));
    var mounted = scriptName.StartsWith('$');
    var bytes = mounted ? File.ReadAllBytes(Path.Combine(root, selected[1])) : vfs.ReadAllBytes(scriptName);
    if (!expectedHashes.TryGetValue(scriptName, out var expectedHash) || Hash(bytes) != expectedHash)
        throw new InvalidOperationException($"Effective source differs from census: {scriptName}");
    var instructions = Scan(bytes);
    manifest.Add(new { scriptName, sourceKind = selected[2], sourcePath = selected[1],
        mountedStructuralOnly = mounted, sha256 = Hash(bytes) });
    foreach (var group in instructions.GroupBy(i => i.Opcode))
        opcodes.Add(new { scriptName, opcode = $"0x{group.Key:X}", calls = group.Count() });
    foreach (var instruction in instructions.Where(i => i.Opcode == 3))
    {
        var operand = instruction.Arguments.Single();
        if (operand.Type == 0)
        {
            var target = ResourceName(operand.RawValue);
            edges.Add(new { scriptName, offset = $"0x{instruction.ByteOffset:X}",
                operandType = operand.Type, operand = $"0x{operand.RawValue:X}", target });
            pending.Enqueue(target);
        }
        else edges.Add(new { scriptName, offset = $"0x{instruction.ByteOffset:X}",
            operandType = operand.Type, operand = $"0x{operand.RawValue:X}", target = "dynamic-unresolved" });
    }
}
void Write(string name, object value) => File.WriteAllText(Path.Combine(output, name),
    JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = true }));
Write("effective-sources.json", manifest);
Write("call-graph.json", edges);
Write("battle-parser-gaps.json", Scan(vfs.ReadAllBytes("BTL.BIN"))
    .Where(instruction => !Sys4StartupOpcodeCatalog.TryGet(instruction.Opcode, out _))
    .Select(instruction => new { offset = $"0x{instruction.ByteOffset:X}", opcode = $"0x{instruction.Opcode:X}",
        operands = instruction.Arguments.Select(argument => new { argument.Type, raw = $"0x{argument.RawValue:X}" }).ToArray() }));
Write("opcode-coverage.json", opcodes);
var callbackReferences = new List<object>();
foreach (var fields in corpus)
{
    var bytes = File.ReadAllBytes(Path.Combine(root, fields[1]));
    if (Hash(bytes) != fields[3]) throw new InvalidOperationException($"Corpus source changed: {fields[0]}");
    foreach (var instruction in Scan(bytes))
        foreach (var operand in instruction.Arguments.Select((value, index) => (value, index)))
            if (operand.value.Type is 3 or 0x8003 && operand.value.RawValue is >= 0x3D41A0 and < 0x3D41C0)
                callbackReferences.Add(new { script = fields[0], offset = $"0x{instruction.ByteOffset:X}",
                    opcode = $"0x{instruction.Opcode:X}", operandIndex = operand.index,
                    cell = $"0x{operand.value.RawValue:X}",
                    operands = instruction.Arguments.Select(a => new { a.Type, raw = $"0x{a.RawValue:X}" }) });
}
Write("callback-bank-direct-references.json", callbackReferences);

string? immediateReference = null;
object Replay(bool atomic = false)
{
    var session = new GameSession(vfs) { InstructionLimitPerFrame = 500, InteractiveMessageWaits = true };
    if(compactEngage)CompactBattlePreference.Configure(session,vfs,output);
    WorkspaceSaveService.LoadQuick(session, vfs);
    var vm = session.Prologue!.Vm;
    var initial = session.Prologue.VmTrace;
    var startRng = vm.RandomState;
    var startRandomCount = vm.RandomModuloCount;
    var absoluteCalls = 0;
    vm.AfterInstruction += item => {
        if (item.Instruction.Opcode != 0x191) return;
        absoluteCalls++;
        if (item.Instruction.ByteOffset == 0x3B48 && (!vm.TryGetLocalInteger(0x402, out var value) || value != 9))
            throw new InvalidOperationException("Authentic forecast absolute result differs.");
    };
    var locations = new[] { (355,150), (455,150), (555,150), (655,150), (355,250),
        (455,250), (555,250), (655,250), (355,350), (455,350) };
    var transitions = new List<object>();
    var previousScript = initial.ActiveScriptName;
    GameTickResult result = default;
    var endFrame = -1;
    for (var frame = 0; frame < 1000; frame++)
    {
        var (x,y) = locations[frame / 100];
        // Hold the pointer through immediate construction for comparison.
        // A host that takes 17 display frames otherwise samples the sweep's
        // next tile, unlike an atomic host which finishes before that sample.
        if (frame > 0 && result.Trace.StopReason == Sys4VmStopReason.StepLimit)
        { x = 455; y = 250; }
        var mask = frame == 520 ? 1u << 4 : 0u;
        var input = new Sys4InputSnapshot(true, frame is >= 520 and < 555, false, false, x, y, mask, mask);
        result = session.Tick(input);
        bool Boundary(string name) => name is "SELACT.BIN" or "AIM.BIN" or "BUNKI.BIN" ||
            (name.StartsWith("SC", StringComparison.OrdinalIgnoreCase) && name.EndsWith(".BIN", StringComparison.OrdinalIgnoreCase));
        if (atomic)
            ImmediatePresentationWork.Drain(session, new Sys4InputSnapshot(true, false, false, false, x, y),
                previousScript == "FIELD.BIN" || ForecastHostClock.OwnsClock(previousScript), ref result);
        else if (previousScript == "FIELD.BIN")
            for (var drain = 0; drain < 256 && result.Status != GameTickStatus.Terminal &&
                 result.Trace.StopReason == Sys4VmStopReason.StepLimit && !Boundary(result.Trace.ActiveScriptName); drain++)
                result = session.Tick(new Sys4InputSnapshot(true, false, false, false, x, y));
        if (result.Trace.ActiveScriptName != previousScript)
        {
            transitions.Add(new { frame, script = result.Trace.ActiveScriptName,
                offset = $"0x{result.Trace.StopByteOffset:X}", rngState = vm.RandomState,
                vm.RandomModuloCount, vm.RandomPhase });
            previousScript = result.Trace.ActiveScriptName;
        }
        endFrame = frame;
        if (atomic && result.Trace.StopReason == Sys4VmStopReason.StepLimit)
            throw new InvalidOperationException("Atomic scheduler published an instruction slice.");
        if (result.Status == GameTickStatus.Terminal) break;
        if (advance && absoluteCalls > 0 && result.Trace.StopReason == Sys4VmStopReason.Waiting) break;
    }
    if (!advance && (result.Trace.ActiveScriptName != "SELACT.BIN" || result.Trace.StopOpcode != 0x191 ||
        result.Trace.StopByteOffset != 0x3B48 || result.Trace.StopReason != Sys4VmStopReason.UnsupportedOpcode)
       )
        throw new InvalidOperationException("Saved forecast boundary changed.");
    if (advance && absoluteCalls == 0) throw new InvalidOperationException("Forecast absolute call not reached.");
    if (advance && (absoluteCalls != 3 || result.Trace.ActiveScriptName != "SELACT.BIN" ||
        result.Trace.StopReason != Sys4VmStopReason.Waiting || result.Trace.StopOpcode != 0xC8 ||
        result.Trace.StopByteOffset != 0x58C || vm.RandomState != startRng || vm.RandomModuloCount != startRandomCount))
        throw new InvalidOperationException("Reviewed C1a forecast wait or RNG changed.");
    if (advance)
    {
        SurfaceOwnershipTests.RecordForecast(vm, vfs, output);
        var snapshot = vm.CaptureGlobalDataSnapshot();
        var comparable = JsonSerializer.Serialize(new {
            integers = snapshot.Integers.OrderBy(p => p.Key),
            floats = snapshot.Floats.OrderBy(p => p.Key), strings = snapshot.Strings.OrderBy(p => p.Key),
            vm.RandomState, vm.RandomModuloCount, vm.RandomPhase, vm.LastRandomValue,
            vm.TimerState.VirtualTimeMilliseconds, result.Trace.ExecutedInstructionCount,
            inputs = session.RecordedInputs, layers = vm.RenderState.Layers, texts = vm.RenderState.TextDrawCommands
        });
        if (immediateReference == null) immediateReference = comparable;
        else if (immediateReference != comparable)
        {
            File.WriteAllText(Path.Combine(output, "reference-state.json"), immediateReference);
            File.WriteAllText(Path.Combine(output, "differing-state.json"), comparable);
            throw new InvalidOperationException("Immediate grouping changed state, RNG, clock, render commands or input journal.");
        }
        if (atomic) File.WriteAllText(Path.Combine(output, "atomic-presentation.txt"),
            $"PASS\nfirst_complete_forecast_frame={endFrame}\npublished_step_limit_frames=0\nstate_rng_clock_render_input_journal=identical\n");
        var roundtripPath = Path.Combine(WorkspaceSaveService.SaveDirectory, $"COMBATPROBE-{Guid.NewGuid():N}.KPS");
        try
        {
            WorkspaceSaveService.Save(session, vfs, roundtripPath);
            var restored = new GameSession(vfs) { InstructionLimitPerFrame = 500, InteractiveMessageWaits = true };
            if(compactEngage)CompactBattlePreference.Configure(restored,vfs,output);
            WorkspaceSaveService.Load(restored, vfs, roundtripPath);
            if (restored.Prologue!.VmTrace.ActiveScriptName != result.Trace.ActiveScriptName ||
                restored.Prologue.VmTrace.StopByteOffset != result.Trace.StopByteOffset ||
                restored.Prologue.Vm.RandomState != vm.RandomState ||
                !vm.CaptureGlobalDataSnapshot().Integers.OrderBy(pair => pair.Key)
                    .SequenceEqual(restored.Prologue.Vm.CaptureGlobalDataSnapshot().Integers.OrderBy(pair => pair.Key)))
                throw new InvalidOperationException("Forecast save continuation diverged.");
        }
        finally { if (File.Exists(roundtripPath)) File.Delete(roundtripPath); }
    }
    if (cancel)
    {
        ForecastClockTests.Run(session, vfs, output);
        return ForecastCancelTests.Run(session, vfs, output);
    }
    if(args.Length==3&&args[2]=="--movie-catalog")
        return new Sys4BattleMovieCatalog(Sys4ScriptParser.Parse(vfs.ReadAllBytes("BTANINIT.BIN"))).CurrentUnitSources(vm);
    if (engage)
    {
        if(animatedEngage)
        {
            var catalog=new Sys4BattleMovieCatalog(Sys4ScriptParser.Parse(vfs.ReadAllBytes("BTANINIT.BIN")));
            Write("current-unit-movie-sources.json",catalog.CurrentUnitSources(vm));
        }
        if(animatedEngage&&Environment.GetEnvironmentVariable("KAMIDORI_PREPARED_MOVIE_PROOF")=="1")
        {
            var prepared=new Sys4PreparedBattleMovieRuntime(vm,vfs,
                Path.Combine(root,"Tools/Artifacts/CombatC3Animated/Native/x86/movie_graph_probe.exe"),true);
            try
            {
                prepared.PrepareCurrentUnitsAsync().GetAwaiter().GetResult();session.AttachMovieRuntime(prepared);
                uint? clock=null;
                void Pace(Sys4VmInstructionEvent item)
                {
                    var now=(uint)vm.TimerState.VirtualTimeMilliseconds;
                    if(clock!=now){Thread.Sleep(16);clock=now;}
                }
                vm.BeforeInstruction+=Pace;
                try
                {
                    var preparedResult=EngageBoundaryTrace.Run(session,vfs,initial.ActiveScriptId,output);
                    Write("prepared-runtime-counts.json",new{prepared.LoadCount,prepared.RunCount,prepared.EofCount,prepared.PublishedFrameCount,session.MovieJournal.Count});
                    return preparedResult;
                }
                finally{vm.BeforeInstruction-=Pace;vm.MovieRuntime=null;}
            }
            finally{prepared.RetireAsync().GetAwaiter().GetResult();}
        }
        using var movies = animatedEngage ? new AnimatedMovieResearchRuntime(vm, vfs,
            Path.Combine(root,"Tools/Artifacts/CombatC3Animated/Native/x86/movie_graph_probe.exe"), output) : null;
        if(movies!=null)session.AttachMovieRuntime(movies);
        try { return EngageBoundaryTrace.Run(session, vfs, initial.ActiveScriptId, output,compactEngage); }
        finally { vm.MovieRuntime = null; }
    }
    var globals = vm.CaptureGlobalDataSnapshot().Integers.OrderBy(pair => pair.Key)
        .ToDictionary(pair => $"0x{pair.Key:X}", pair => pair.Value);
    var locals = new SortedDictionary<string, int>();
    var script = Sys4ScriptParser.Parse(vfs.ReadAllBytes("SELACT.BIN"));
    foreach (var index in script.Instructions.SelectMany(i => i.Arguments)
                 .Where(a => a.Type == 9).Select(a => a.RawValue).Distinct())
        if (vm.TryGetLocalInteger(index, out var value)) locals[$"0x{index:X}"] = value;
    var frontier = script.Instructions.Single(i => i.ByteOffset == 0x3B48);
    return new { saveHash, startScript = initial.ActiveScriptName, startOffset = $"0x{initial.StopByteOffset:X}",
        startRng, startRandomCount, absoluteCalls, endFrame, endScript = result.Trace.ActiveScriptName,
        opcode = $"0x{result.Trace.StopOpcode:X}", offset = $"0x{result.Trace.StopByteOffset:X}",
        stop = result.Trace.StopReason.ToString(), rngState = vm.RandomState, vm.RandomModuloCount, vm.RandomPhase,
        vm.LastRandomValue, virtualMs = vm.TimerState.VirtualTimeMilliseconds,
        inputCount = session.RecordedInputs.Count, transitions,
        operands = frontier.Arguments.Select(a => new { a.Type, raw = $"0x{a.RawValue:X}" }),
        battleCallbacks = Enumerable.Range(0, 32).Select(index => {
            vm.TryGetGlobalInteger(0x3D41A0u + (uint)index, out var resource);
            return new { index, resource, target = resource == 0 ? "zero/no-call" : vfs.ResolveNumeric(resource).LogicalId };
        }), locals, globals };
}
var first = Replay();
if(animatedEngage)
{
    Write("animated-state.json",first);
    if(Hash(File.ReadAllBytes(savePath))!=saveHash)throw new InvalidOperationException("Save changed.");
    Console.WriteLine("Animated research trace captured; inspect actual final ownership before acceptance.");
    return;
}
var second = Replay();
if (JsonSerializer.Serialize(first) != JsonSerializer.Serialize(second))
    throw new InvalidOperationException("Repeated forecast state diverged.");
if (advance) Replay(true);
if (Hash(File.ReadAllBytes(savePath)) != saveHash) throw new InvalidOperationException("Save changed.");
Write("forecast-state.json", first);
File.WriteAllLines(Path.Combine(output, "result.txt"), new[] {
    "PASS", $"synthetic_absolute_cases={syntheticCases}", "repeated_replay=identical",
    "authored_preferences_and_existing_saves=PASS",
    $"forecast_save_roundtrip={(advance ? "PASS" : "not-requested")}",
    $"cancel_interactions_and_save={(cancel ? "PASS" : "not-requested")}",
    $"engage_numeric_boundary={(engage ? "PASS" : "not-requested")}",
    $"graph_scripts_with_known_callback={visited.Count}", $"corpus_source_hashes_verified={corpus.Length}",
    $"save_sha256={saveHash}",
    $"fixture_sha256={Hash(File.ReadAllBytes(Path.Combine(output, "forecast-state.json")))}" });
Console.WriteLine(File.ReadAllText(Path.Combine(output, "result.txt")));

}
catch(Exception error)
{
    Console.Error.WriteLine("FAIL: "+error);
    Environment.ExitCode=1;
}





