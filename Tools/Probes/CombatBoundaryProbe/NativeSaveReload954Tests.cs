using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Field=Kamidori.Scripting.Sys4NativeSaveField948;
using Section=NativeSaveSections947.Section;
using Live=NativeSaveLive948Tests;

// Save -> reload cycle in memory: genuine save ->session A ->one synthesis by
// input ->held19E ->produced file ->existing reader ->independent session B ->
// held19E ->second file. No file of the game or the save root is written.
// The history of each save comes from the live service (950).
// Reports numeric IDs, lengths, hashes and words only, never saved text.
internal static partial class NativeSaveReload954Tests
{
    private const int Budget=64*1024*1024;private const uint Money=0x7EA39,Stock=0x7EA4F,Day=0x3697;private const int Items=2000;
    private static readonly ushort[] FirstTime={2026,12,2,22,1,2,3,4},SecondTime={2026,12,2,22,1,3,4,5}; // Stand for GetLocalTime.
    private static readonly List<string> checks=new(),failures=new();private static readonly Dictionary<string,object?> report=new();
    private static void Check(bool ok,string what){checks.Add((ok?"PASS ":"FAIL ")+what);if(!ok)failures.Add(what);}
    private static string Hash(ReadOnlySpan<byte> b)=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(b)).ToLowerInvariant();

    // The same cycle from Town, through the right-click menu, without a change.
    internal static void StartTown(string root,string output)
    {
        string folder=Path.Combine(root,Path.GetDirectoryName(Live.Fixture)!);
        byte[] genuine=File.ReadAllBytes(Path.Combine(folder,"SAVE05.DAT")),ini=File.ReadAllBytes(Path.Combine(Directory.GetParent(folder)!.FullName,"SYS4REG.INI"));
        var watch=Stopwatch.StartNew();
        report["cycle"]=Cycle(root,Path.Combine(output,"Town"),genuine,Read(genuine),ini,File.ReadAllBytes(Path.Combine(folder,"SAVE.DAT")),File.ReadAllBytes(Path.Combine(folder,"SAVE.BAK")),null,true).Report;
        Finish("RELOAD_TOWN05",output,watch);
    }
    internal static void Start(string root,string output)
    {
        string path=Path.Combine(root,Live.Fixture),folder=Path.GetDirectoryName(path)!;
        byte[] genuine=File.ReadAllBytes(path),ini=File.ReadAllBytes(Path.Combine(Directory.GetParent(folder)!.FullName,"SYS4REG.INI"));
        byte[] shared=File.ReadAllBytes(Path.Combine(folder,"SAVE.DAT")),backup=File.ReadAllBytes(Path.Combine(folder,"SAVE.BAK"));
        var original=Read(genuine);var watch=Stopwatch.StartNew();
        // Two complete cycles. SAVE32 has no history record, so the second cycle
        // starts from SAVE32 with the trailer of SAVE01 appended instead (TEST
        // INPUT, never decoded). It also adds the per-cell writer trace. The
        // payload does not contain the history, so both cycles must agree on it.
        // Opening the Workshop runs opcode85 (17736@EF0), which clears every
        // loaded message, so a Workshop save cannot show the native trim itself.
        var donor=Read(File.ReadAllBytes(Path.Combine(folder,"SAVE01.DAT"))).Container.Trailer.ToArray();
        byte[] mixed=genuine[..^original.Container.Trailer.Length].Concat(donor).ToArray();
        var first=Cycle(root,Path.Combine(output,"Cycle1"),genuine,original,ini,shared,backup,null);
        report["cycle1Seconds"]=watch.Elapsed.TotalSeconds;
        var traced=Cycle(root,Path.Combine(output,"Cycle2"),mixed,Read(mixed),ini,shared,backup,first.Cells);
        report["cycle2Seconds"]=watch.Elapsed.TotalSeconds;
        Check(first.Payload1.SequenceEqual(traced.Payload1)&&first.Payload2.SequenceEqual(traced.Payload2),"both cycles produce the same two payloads");
        Check(Sys4NativeHistory950.Read(donor,Budget).Records.Length>2,"the second cycle has a history with several records");
        report["cycle1"]=first.Report;report["cycle2Trace"]=traced.Report;
        Finish("RELOAD_WORKSHOP32",output,watch);
    }
    private static void Finish(string name,string output,Stopwatch watch)
    {
        report["status"]=(failures.Count==0?"PASS954_":"FAIL954_")+name;report["checks"]=checks.Count;report["failures"]=failures;
        report["scope"]="In-memory cycle with a synthetic constructor caller and live message histories. No Title caller, file, process restart, Unity or native run.";
        File.WriteAllText(Path.Combine(output,"reload954.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
        File.WriteAllLines(Path.Combine(output,"reload954-checks.txt"),checks);
        Console.WriteLine(report["status"]+" checks="+checks.Count+" failures="+failures.Count+" seconds="+watch.Elapsed.TotalSeconds.ToString("F1"));
        if(failures.Count!=0)throw new InvalidDataException("Reload954:\n"+string.Join("\n",failures));
    }
    private static Sys4NativeSaveSlot710 Read(byte[] file)=>Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(file,1<<27));

    private sealed record Result(byte[] Payload1,byte[] Payload2,uint[] Cells,Dictionary<string,object?> Report);
    private static Result Cycle(string root,string output,byte[] genuine,Sys4NativeSaveSlot710 original,byte[] ini,byte[] shared,byte[] backup,uint[]? trace,bool town=false)
    {
        Directory.CreateDirectory(output);var r=new Dictionary<string,object?>();var watch=Stopwatch.StartNew();string list=trace==null?"":string.Join(",",trace);
        var genuineHistory=Sys4NativeHistory950.Read(original.Container.Trailer.Span,Budget);
        object Size(Sys4NativeHistory950 h)=>new{groups=h.Groups.Length,records=h.Records.Length,sha256=Hash(h.Write())};
        State saved;byte[] file,payload1;string[] traceA;int clears;Sys4NativeSharedDraws954 draws;Sys4NativeSaveCapture948 capture1;Dictionary<uint,int> sharedIntegers;Dictionary<uint,string> sharedStrings;int item,before;
        using(var a=new Session(root,output,"A",genuine,ini,shared,backup,null,null,list,town))
        {
            clears=a.Vm.RenderQueueCommitCount;(item,before)=town?(0,a.G(Stock)):a.Synthesize();r["synthesis"]=new{item,before,after=a.G(Stock+(uint)item)};
            Live.ReachSave(a.Client,town);saved=a.Observe();
            capture1=a.Client.Session.ProduceNativeSave948(()=>(ushort[])FirstTime.Clone());file=Encode(capture1);draws=a.Vm.TakeNativeSharedDraws954(capture1);
            payload1=Sys4NativeSaveEncoder947.EncodePayload(capture1.Payload!);
            sharedIntegers=new(Live.Get<Dictionary<uint,int>>(a.Vm,"_currentDataIntegers"));sharedStrings=new(Live.Get<Dictionary<uint,string>>(a.Vm,"_currentDataStrings"));
            Check(draws.RandomBefore==capture1.RandomAfter&&a.Vm.RandomState==draws.RandomAfter,"session A advances its stream by the numbered and the shared draws");
            traceA=a.Watch.Initial.Concat(a.Watch.Log).ToArray();a.Close();
        }
        r["fileBytes"]=file.Length;r["fileSha256"]=Hash(file);r["payload1Sha256"]=Hash(payload1);r["secondsA"]=watch.Elapsed.TotalSeconds;
        // Existing reader only.
        var slot=Read(file);var header=Sys4NativeSaveHeader947.FromDocument(slot.Container);
        Check(slot.Container.Payload.Span.SequenceEqual(payload1),"the reader returns the encoded payload byte for byte");
        Check(slot.Container.Trailer.Span.SequenceEqual(capture1.History),"the reader returns the history trailer byte for byte");
        Check(clears>0&&Sys4NativeHistory950.Read(capture1.History,Budget) is {Records.Length:0,Groups.Length:1},"the authored history clear of the Town or Workshop opening leaves an empty saved history; the synthesis adds no message");
        r["historyClearsA"]=clears;
        var savedHistory=Sys4NativeHistory950.Read(slot.Container.Trailer.Span,Budget);var reloaded=savedHistory.AfterNativeLoad();
        r["history"]=new{genuine=Size(genuineHistory),genuineAfterLoad=Size(genuineHistory.AfterNativeLoad()),saved=Size(savedHistory),savedAfterLoad=Size(reloaded)};
        Check(header.FormatTag==0x46333334&&header.LocalTime.SequenceEqual(FirstTime)&&header.PlaySeconds==capture1.PlaySeconds&&
            header.GameIdentity.SequenceEqual(capture1.GameIdentity[..capture1.GameIdentity.IndexOf((byte)0)]),"the reader returns the produced header fields");
        Check(town||Hash(genuine)!=Hash(file)&&slot.Integer(Stock+(uint)item)!=original.Integer(Stock+(uint)item),"the produced save holds the synthesis, the genuine save does not");
        using(var b=new Session(root,output,"B",file,ini,shared,backup,sharedIntegers,sharedStrings,list,town))
        {
            Check(town||b.G(Stock+(uint)item)==saved.Integers[Stock+(uint)item]&&b.G(Stock+(uint)item)!=before,"the synthesised quantity survives the cycle");
            Check(b.G(Money)==saved.Integers[Money]&&b.G(Day)==saved.Integers[Day]&&b.G(0)==saved.Integers[0],"money, day and mode survive the cycle");
            r["dayMoneyMode"]=new[]{b.G(Day),b.G(Money),b.G(0)};
            var loaded=b.Loaded!;r["savedIntegerAndStringCells"]=new[]{b.SavedIntegers,b.SavedStrings};
            Check(saved.Integers.Where((v,n)=>n<b.SavedIntegers&&loaded.Integers[n]!=v).Count()==0&&saved.Strings.All(p=>p.Key>=b.SavedStrings||loaded.Strings.TryGetValue(p.Key,out var t)&&t==p.Value),"every saved integer and string is loaded unchanged");
            Check(b.Vm.CaptureNativeHistory950().Write().AsSpan().SequenceEqual(reloaded.Write()),"session B starts with the saved, empty history");
            r["firstFrameVersusSaved"]=Differences(saved,b.Observe());
            Live.ReachSave(b.Client,town);var second=b.Observe();r["secondSaveVersusSaved"]=Differences(saved,second);
            var capture2=b.Client.Session.ProduceNativeSave948(()=>(ushort[])SecondTime.Clone());
            byte[] payload2=Sys4NativeSaveEncoder947.EncodePayload(capture2.Payload!);r["payload2Sha256"]=Hash(payload2);
            var differences=NativeSaveSections947.Compare(payload1,payload2);
            r["packetSections"]=Enum.GetValues<Section>().ToDictionary(s=>s.ToString(),s=>differences.Count(d=>d.Section==s));
            r["packetDifferences"]=differences.Take(3000).Select(d=>$"{d.Section}.{d.Field}[{d.Index}] first={d.Left} second={d.Right}").ToArray();
            r["genuineVersusFirst"]=NativeSaveSections947.Summary(NativeSaveSections947.Compare(original.Container.Payload.ToArray(),payload1));
            r["historySecond"]=Size(Sys4NativeHistory950.Read(capture2.History,Budget));
            Check(capture2.History.SequenceEqual(reloaded.Write()),"the second save holds the same history; the save route adds no message");
            // Every difference of the second file needs its known writer.
            var rows=differences.Where(d=>d.Section==Section.SecondaryResources).Select(d=>(int)d.Index).Distinct().ToArray();var first=capture1.Payload!;var again=capture2.Payload!;
            r["secondaryRowsNotReloaded"]=rows.Length;
            Check(differences.All(d=>d.Section is Section.SecondaryResources or Section.Integers),"only descriptor rows and integers differ between the two saves: "+NativeSaveSections947.Summary(differences));
            Check(rows.All(n=>!first.SecondaryResources[n].Reload&&again.SecondaryResources[n] is {Id:-1,Parameter:0,Flag:0,OpaqueWord3:0,OpaqueWord4:0}),"every differing descriptor row is one the native loader does not reload (40FAA0@410C54/410C61), so it is empty in session B");
            int other=Enumerable.Range(0,first.SecondaryResources.Length).Count(n=>first.SecondaryResources[n].Reload);r["secondaryRowsReloaded"]=other;
            Check(differences.Where(d=>d.Section==Section.Integers).Select(d=>d.Index).SequenceEqual(town?Array.Empty<long>():new long[]{12400}),"the only differing integer is 12400, written by 17485:55@74 when the Workshop opens");
            if(b.Client.Session.Closure.TryGetValue(17485,out var writer))r["writer12400"]=writer.Script.Instructions.TakeWhile(i=>i.ByteOffset<=0xA0).Select(i=>i.ByteOffset.ToString("X")+":"+i.Opcode.ToString("X")+"("+string.Join(",",Enumerable.Range(0,i.ArgumentCount).Select(n=>i.Argument(n).Type+":"+i.Argument(n).RawValue))+")").ToArray();
            r["playSeconds"]=new[]{Sys4NativeSaveHeader947.FromDocument(original.Container).PlaySeconds,capture1.PlaySeconds!.Value,capture2.PlaySeconds!.Value};
            Check(capture2.PlaySeconds>=capture1.PlaySeconds&&capture2.PlaySeconds-capture1.PlaySeconds<120,"the play time continues from the saved value");
            r["traceA"]=traceA;r["traceB"]=b.Watch.Log;r["initialB"]=b.Watch.Initial;
            r["stories"]=b.Client.Session.RestoredStory964?.Admitted.Count;
            b.Close();r["secondsAB"]=watch.Elapsed.TotalSeconds;
            return new Result(payload1,payload2,differences.Where(d=>d.Section==Section.Integers).Select(d=>(uint)d.Index).Distinct().Take(200).ToArray(),r);
        }
    }
    private static byte[] Encode(Sys4NativeSaveCapture948 c)=>Sys4NativeSaveEncoder947.Encode(c.Payload!,new Sys4NativeSaveHeader947(c.FormatTag!.Value,c.GameIdentity,c.LocalTime,c.PlaySeconds!.Value),
        Sys4NativeSaveEncoder947.Keys.FromNativeDraws(c.Draws[0],c.Draws[1],c.Draws[2]),c.History);

    // Values that live outside or inside the save, read from their live owners.
    private sealed record State(int[] Integers,Dictionary<uint,int> FloatBits,Dictionary<uint,string> Strings,Dictionary<int,string> Records,string View,string[] BackupRows,string[] LiveRows,string[] LegacyRows,
        string[] Frames,int[] Sound,Dictionary<string,string> Scalars);
    private static Dictionary<string,object> Differences(State a,State b)
    {
        string[] Rows(string[] x,string[] y)=>Enumerable.Range(0,Math.Max(x.Length,y.Length)).Where(n=>n>=x.Length||n>=y.Length||x[n]!=y[n]).Select(n=>n+": "+(n<x.Length?x[n]:"absent")+" -> "+(n<y.Length?y[n]:"absent")).ToArray();
        string[] Map<TKey,TValue>(Dictionary<TKey,TValue> x,Dictionary<TKey,TValue> y,Func<TValue,string> text) where TKey:notnull=>x.Keys.Union(y.Keys).OrderBy(k=>k).Where(k=>!x.TryGetValue(k,out var p)||!y.TryGetValue(k,out var q)||!Equals(p,q))
            .Select(k=>k+": "+(x.TryGetValue(k,out var p)?text(p):"absent")+" -> "+(y.TryGetValue(k,out var q)?text(q):"absent")).ToArray();
        var d=new Dictionary<string,object>
        {
            ["integers"]=Enumerable.Range(0,Math.Min(a.Integers.Length,b.Integers.Length)).Where(n=>a.Integers[n]!=b.Integers[n]).Select(n=>n+": "+a.Integers[n]+" -> "+b.Integers[n]).ToArray(),
            ["floats"]=Map(a.FloatBits,b.FloatBits,v=>v.ToString("X8")),["strings (hash)"]=Map(a.Strings,b.Strings,v=>v.Length+"/"+Hash(System.Text.Encoding.Unicode.GetBytes(v))[..8]),
            ["records (hash)"]=Map(a.Records,b.Records,v=>v),["configured view"]=a.View==b.View?Array.Empty<string>():new[]{a.View+" -> "+b.View},
            ["descriptor backup rows"]=Rows(a.BackupRows,b.BackupRows),["live descriptor rows"]=Rows(a.LiveRows,b.LiveRows),["legacy descriptor rows"]=Rows(a.LegacyRows,b.LegacyRows),
            ["frames"]=Rows(a.Frames,b.Frames),["sound identities 0..12"]=Rows(a.Sound.Select(x=>x.ToString()).ToArray(),b.Sound.Select(x=>x.ToString()).ToArray()),["scalars"]=Map(a.Scalars,b.Scalars,v=>v)
        };
        d["counts"]=string.Join(" ",d.Select(p=>p.Key+"="+((string[])p.Value).Length));
        foreach(string key in d.Keys.ToArray())if(d[key] is string[] {Length:>400} rows)d[key]=rows.Take(400).ToArray();
        return d;
    }

    // One private restored session with its own hosts, built the same way for
    // the genuine and the produced file. The caller is a constructor witness.
    private sealed class Session:IDisposable
    {
        private sealed class Silent:ISys4NativeBgmFadeBackend
        {public int ReadStoredBaseVolume()=>7100;public void SetBaseAndPhysicalVolume(int v){}public void StoreBaseVolume(int v){}public void ApplyPhysicalVolume(int v){}public void Start(int id,int mode){}public bool IsPlaying()=>false;public void Stop(){}}
        internal Sys4CanonicalRestoreClient832 Client{get;private set;}internal readonly Live.Watch Watch;internal State? Loaded{get;private set;}internal readonly long SavedIntegers,SavedStrings;
        private readonly string name,empty;
        // 970: a load in play builds its candidate with the same hosts, and replaces the client.
        private readonly Func<Sys4NativeLoadPreparation733,Sys4CanonicalSoundHost> sound970;private readonly Sys4CanonicalRuntimeFiles files970;
        internal Sys4CanonicalRestoreClient832 Build970(Sys4CanonicalLiveLoad970 load,Action<Sys4CanonicalSession> menu)=>Sys4CanonicalRestoreClient832.Prepare(load.Boundary.Preparation,load.Boundary.Runtime788,load.Boundary.CallerAudio,
            ()=>sound970(load.Boundary.Preparation),files970,load.CatalogInputs,load.Catalog,beforeFirst834:menu,prepareHostInput834:true,costs934:Costs970=new Sys4CanonicalLoadCosts934());internal Sys4CanonicalLoadCosts934? Costs970;
        internal void Adopt970(Sys4CanonicalRestoreClient832 next,State loaded){Client=next;Loaded=loaded;}
        internal State Values970(Sys4Vm vm)=>Values(vm);
        internal Sys4Vm Vm=>Client.Session.Core.Vm;
        internal int G(uint at)=>Vm.TryGetGlobalInteger(at,out int v)?v:throw new InvalidDataException("Reload954 "+name+": global "+at+" is not known.");
        internal Session(string root,string output,string name,byte[] file,byte[] ini,byte[] shared,byte[] backup,Dictionary<uint,int>? integers,Dictionary<uint,string>? strings,string trace,bool town,Sys4NativeSharedProfile952? profile=null,Action<Sys4CanonicalSession>? menu956=null,bool sceneSafety964=false)
        {
            this.name=name;empty=Path.Combine(output,"EmptyListing"+name);Directory.CreateDirectory(empty);
            var vfs=Kamidori.Vfs.LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
            var prep=Sys4NativeLoadPreparation733.Prepare(vfs,file,ini,op=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null,Budget,Budget,null,(slot,names)=>Sys4CanonicalLoadAdmission946.CheckFrames(slot,names));
            Sys4CanonicalLoadAdmission946.CheckSources(prep);var vm=prep.Candidate;byte[] index=prep.CopyIndex788();
            var admission=Sys4NativeGameAdmission711.FromIndex(index);SavedIntegers=admission.SavedLength(0);SavedStrings=admission.SavedLength(2);admission.RequireSlot(Read(file));
            if(integers==null&&profile==null)
            {
                integers=new();strings=new();
                Sys4NativeSharedStartup767.Prepare(shared,backup,admission.GameIdentity.ToArray(),Budget,Budget,Budget).CopyToFresh(integers,strings);
            }
            // With a profile (952) the caller is the process that started from it, and the load carries its shared state.
            var witness=Sys4CanonicalSessionCore.Create(prep.ReadPinnedSource788("SYSTEM4.BIN"),"SYSTEM4.BIN",true,true,Sys4CanonicalSetupRange.Create,1,null,profile);
            var c=witness.Vm;if(profile!=null){integers=Live.Get<Dictionary<uint,int>>(c,"_currentDataIntegers");strings=Live.Get<Dictionary<uint,string>>(c,"_currentDataStrings");}
            vm.BindNativeSavedShared762(Sys4NativeSharedSnapshot762.Capture(integers!,strings!,Budget));
            if(profile!=null){vm.BindNativeSavedReadText764(c.NativeReadText764.Capture764(Budget));vm.BindNativeSavedProfile952(c,prep);}
            var input=new Sys4NativeDeviceInput(false,false);var bank=c.NativeInputCallbacks!;bank.Register(5,3,1234);
            using var timing=new Timing();var clock=timing.Host.RecordRawData770(0,c.TimerState.VirtualTimeMilliseconds);
            var guard=new Sys4NativeScriptLoadGuard(Sys4NativeConstructorRandom.Prepare(clock.Clock.NativeSample),Sys4NativeScriptLoadGuard.ReadOwnDebuggerPresence).Capture797();
            var caller=new Sys4NativeRestoreCaller788(c.NativeHostFlagsA5198,c.RandomState,c.TimerState.VirtualTimeMilliseconds,c.InputState.NativeActionCount,c.TextState.NativeField13DC,1,
                bank.Capture788(Budget),input.Capture788(Budget),Enumerable.Range(0,16).Select(witness.View.MatrixWord).ToArray(),guard,c.NativeHostField635D8,c.NativeHostCallbackQueueCount,c.NativeHostCallbackActive,
                Sys4NativeMessageConfig.ResolveFirstRun(index).Capture819(),c.InteractiveMessageWaits,c.MessageWindowAlpha,c.NativeField59390,c.TextState.NativeField7207C,c.TextState.NativeField73D14,
                c.MouseRegionState.CaptureNativeLoadCaller886(),new Sys4NativeRestorePointer886(c.InputState)){Effects964=Blur964Tests.Effects(root),Text972=Text972Tests.Caller(vm)};
            var fade=new Sys4NativeBgmFadeManager(new Sys4NativeBgmFade(new Silent()){DesiredTrack=36,LoopMode=1},new Sys4TransitionState());fade.StartAuthored(4321,99,()=>0xfffffff0);
            string art=Path.Combine(root,"Tools/Artifacts/CombatC3Animated"),worker=Path.Combine(art,"OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe"),codec=Path.Combine(art,"ManagedOgg384Final/x86/ogg_codec_candidate382.dll");
            var files=Sys4CanonicalRuntimeFiles.LoadMovieVideo657(Path.Combine(root,"Tools/Artifacts/Frontend576/CodexLoad944A/Build/KamidoriPort_Data/StreamingAssets",Sys4CanonicalRuntimeFiles.MovieVideo657Directory));
            files970=files;sound970=p=>new Sys4CanonicalSoundHost(vfs,index,worker,"e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b",codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,p.SoundInput,p.Candidate.AudioState.NativeSavedSeManager729);
            Watch=new Live.Watch(trace);Watch.AttachCandidate(vm);Loaded=Values(vm);
            Client=Sys4CanonicalRestoreClient832.Prepare(prep,caller,fade.CaptureForCandidate730(),()=>new Sys4CanonicalSoundHost(vfs,index,worker,"e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b",codec,IntPtr.Zero,true,true,
                    Sys4NativePcmPrecision.Single24,prep.SoundInput,vm.AudioState.NativeSavedSeManager729),files,Sys4CanonicalCatalogInputCapture.Capture(prep.CopyIndex788()).CreateInputs(),
                beforeFirst834:s=>{if(menu956!=null)menu956(s);else Sys4CanonicalSaveCaller945.Attach(s,empty,town?Sys4CanonicalRestoreModes837.Town:Sys4CanonicalRestoreModes837.Workshop871);Watch.AttachSession(s);},prepareHostInput834:true,sceneSafety964:sceneSafety964);
            Watch.Mark("first complete frame");
        }
        // 974: around a session that another one of this process has built.
        internal Session(string root,string output,string name,Kamidori.Vfs.IReadOnlyVfs vfs,byte[] index,Sys4CanonicalRestoreClient832 client,State loaded)
        {
            this.name=name;empty=Path.Combine(output,"EmptyListing"+name);Directory.CreateDirectory(empty);var admission=Sys4NativeGameAdmission711.FromIndex(index);SavedIntegers=admission.SavedLength(0);SavedStrings=admission.SavedLength(2);
            (sound970,files970)=Hosts974(root,vfs,index);Watch=new Live.Watch("");Loaded=loaded;Client=client;
        }
        internal static State Values974(Sys4Vm vm)=>Values(vm);
        internal static (Func<Sys4NativeLoadPreparation733,Sys4CanonicalSoundHost>,Sys4CanonicalRuntimeFiles) Hosts974(string root,Kamidori.Vfs.IReadOnlyVfs vfs,byte[] index)
        {
            string art=Path.Combine(root,"Tools/Artifacts/CombatC3Animated"),worker=Path.Combine(art,"OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe"),codec=Path.Combine(art,"ManagedOgg384Final/x86/ogg_codec_candidate382.dll");
            return(p=>new Sys4CanonicalSoundHost(vfs,index,worker,"e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b",codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,p.SoundInput,p.Candidate.AudioState.NativeSavedSeManager729),
                Sys4CanonicalRuntimeFiles.LoadMovieVideo657(Path.Combine(root,"Tools/Artifacts/Frontend576/CodexLoad944A/Build/KamidoriPort_Data/StreamingAssets",Sys4CanonicalRuntimeFiles.MovieVideo657Directory)));
        }
        private sealed class Timing:IDisposable
        {
            internal readonly Sys4NativeTimingHost Host=new();
            internal Timing(){if(!Host.Ready.Wait(5000))throw new TimeoutException("Reload954 timing readiness.");}
            public void Dispose(){if(!Host.RetireAsync().Wait(5000))throw new TimeoutException("Reload954 timing retirement.");}
        }

        // Authored synthesis of the first recipe row (676/919), by input only.
        internal (int Item,int Before) Synthesize()
        {
            var session=Client.Session;var vm=Vm;var input=Sys4InputSnapshot.AvailableIdle;
            var stock=Enumerable.Range(0,Items).Select(n=>G(Stock+(uint)n)).ToArray();int money=G(Money),day=G(Day);
            void Queue(bool down)=>session.RestoreDeviceInput788!.QueueMouseMessage(0,down);
            var reveal=new CanonicalDevelopmentReveal651(Queue);var messages=new CanonicalMessageInput586(Queue);
            Sys4Script Source(string id)=>session.Closure.Values.Single(s=>s.LogicalId==id).Script;
            using var action=new CanonicalWorkshopCraft676(vm,s=>input=s,_=>{},()=>session.RestoreNativePresents827,Source("SALE.BIN"),Source("ALCHEMY.BIN"),Source("STUDIO.BIN"),
                source=>session.Closure.Values.FirstOrDefault(s=>ReferenceEquals(s.Script,source))?.LogicalId??"",
                t=>{if(vm.NativeAdvText is Sys4NativeAdvText adv)reveal.Observe(t.StopLabel,t.StopOpcode,adv.TimedShowCount,adv.Native59394,vm.NativeHostFlagsA5198,session.RestoreDeviceInput788!.MouseBinding(0));messages.Observe(t);},
                synthesize:true,requireTutorialConsumption:false);
            action.Begin(Client.First.Trace);var watch=Stopwatch.StartNew();
            while(!action.Completed)
            {
                if(watch.Elapsed.TotalSeconds>60)throw new TimeoutException("Reload954 synthesis: "+action.ReturnReadiness919);
                var tick=Client.Game.Tick(Client.Game.CanonicalWorkPending?default:session.RestoreInputBridge834!.Observe(input));var t=tick.Trace;
                if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("Reload954 synthesis stopped: "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+"/"+t.StopLabel);
                if(!Client.Game.CanonicalWorkPending)Client.Game.PresentCanonicalFrame();
                if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalFrameHost.IsBlockedHostPass(t)){Thread.Sleep(1);continue;}
                action.Step(t);if(t.FrameExecutedInstructionCount==0&&t.StopLabel=="native-short-sleep-pending")Thread.Sleep(1);
            }
            var changed=Enumerable.Range(0,Items).Where(n=>G(Stock+(uint)n)!=stock[n]).ToArray();
            Check(action.CommitCount919>0&&changed.Length!=0&&G(Money)==money&&G(Day)==day,"one authored synthesis changes stock only: "+string.Join(",",changed.Select(n=>n+":"+stock[n]+"->"+G(Stock+(uint)n))));
            int item=changed.Length==0?0:changed.OrderByDescending(n=>G(Stock+(uint)n)-stock[n]).First();return(item,stock[item]);
        }
        private static State Values(Sys4Vm vm)
        {
            var se=vm.AudioState.NativeSavedSeManager729;
            return new(Live.Get<Sys4IntegerCells>(vm,"_globalIntegers").NativeValues.ToArray(),Live.Get<Dictionary<uint,float>>(vm,"_globalFloats").ToDictionary(p=>p.Key,p=>BitConverter.SingleToInt32Bits(p.Value)),
                new(Live.Get<Dictionary<uint,string>>(vm,"_globalStrings")),new(),"",Array.Empty<string>(),Array.Empty<string>(),Array.Empty<string>(),Array.Empty<string>(),
                se==null?Array.Empty<int>():Enumerable.Range(0,13).Select(se.ReadIdentity).ToArray(),new());
        }
        internal State Observe()
        {
            var s=Client.Session;var vm=Vm;var state=Values(vm);var registry=s.Core.Registry;var words=new uint[185];
            string Words(uint[] w)=>Hash(System.Runtime.InteropServices.MemoryMarshal.AsBytes<uint>(w))[..12];
            var records=new Dictionary<int,string>();for(int n=0;n<registry.Count;n++){int id=registry.IdAt(n);registry.RequireExisting(id).CopyWordsTo(words);records[id]=Words(words);}
            var view=s.Core.ViewState;for(int n=0;n<185;n++)words[n]=view.RecordWord(n*4);
            var live=new uint[5000];registry.Surfaces.CopyDescriptorWords(live,new bool[5000]);
            string Backup(int n)=>string.Join(",",Enumerable.Range(0,5).Select(k=>registry.Surfaces.TryReadDescriptorBackup(n,k,out uint v)?v.ToString("X"):"unknown"));
            var layouts=Live.Get<Sys4NativeAdvLayouts>(vm,"nativeAdvLayouts");var contexts=Live.Get<System.Collections.IDictionary>(vm,"_nativeContexts");
            return state with{Records=records,View=Words(words)+"/"+view.First428+"/"+view.Count42C,BackupRows=Enumerable.Range(0,1000).Select(Backup).ToArray(),
                LiveRows=Enumerable.Range(0,1000).Select(n=>string.Join(",",Enumerable.Range(0,5).Select(k=>live[n*5+k].ToString("X")))).ToArray(),
                LegacyRows=Enumerable.Range(0,100).Select(n=>string.Join(",",Enumerable.Range(0,3).Select(k=>layouts.LegacyBackupWord(n*3+k).ToString("X")))).ToArray(),
                Frames=contexts.Keys.Cast<object>().Select(k=>k.ToString()!).OrderBy(k=>k).ToArray(),
                Scalars=new(){["music requested"]=vm.AudioState.NativeBgm!.DesiredTrack.ToString(),["music track"]=vm.AudioState.BgmSoundId+"/"+vm.AudioState.BgmLoopMode,["random stream"]=vm.RandomState.ToString("X8"),
                    ["random phase/count (opcode 60)"]=vm.RandomPhase+"/"+vm.RandomModuloCount,["active source"]=vm.NativeRestoreActiveSource857,["input slot"]=vm.NativeInputSlot.ToString(),
                    ["shared integers"]=vm.NativeSharedIntegerCount762.ToString(),["shared strings"]=vm.NativeSharedStringCount762.ToString()}};
        }
        internal void Close()
        {
            bool closed=false;try{Client.Game.ValidateNativeSavePolicy();}catch(InvalidOperationException){closed=true;}
            Check(closed,"session "+name+": the production save gate stays closed");
            Check(!Directory.EnumerateFileSystemEntries(empty).Any(),"session "+name+" wrote no save file or thumbnail");
            Client.Dispose();Check(Client.Lifetime.Complete&&Client.Sound.Retired729,"session "+name+": all owners retire");
        }
        public void Dispose()=>Client.Dispose();
    }
}
