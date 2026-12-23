using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Field=Kamidori.Scripting.Sys4NativeSharedField952;
using Live=NativeSaveLive948Tests;
using Origin=Kamidori.Scripting.Sys4NativeSharedOrigin952;
using S=NativeSharedSave952Tests;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;
using Use=Kamidori.Scripting.Sys4NativeCatalogUse952;

// Live owners of the shared files and the complete save across processes:
// process 1 starts from a folder, loads genuine SAVE32, makes one synthesis and
// saves through the store; process 2 finds the slot, starts from the new files,
// restores and saves again. Folder and thumbnail are test inputs. Reports hold
// counts, sizes and hashes; no ID list of a genuine file and no text.
internal static partial class NativeSaveReload954Tests
{
    private const string Mode952="--shared-live952";private const uint Added952=0x00f95200; //Synthetic address and script, absent from the genuine files.
    private const int FirstSlot952=33,SecondSlot952=34;private static readonly ushort[] LocalTime952={2026,12,2,22,1,4,5,6};
    private sealed record Seen952(int Process,int Checks,string[] Failures,string[] Recovered,string Origin,int Item,int Quantity,int Before,int Money,int Day,int Mode,uint Random,string Integers,string SharedIntegers,string SharedStrings,string Marks,string Used,
        int SharedCount,int StringCount,int Scripts,int UsedCount,int UsedAtStart,int UsedOutsideGenuine,string UsedTypes,string State,string SharedSha,string ReadTextSha,string DataSha,double ProfileMs,double ProduceMs,double SupplyMs,double StoreMs,double Seconds);
    private static string HashOf<T>(IEnumerable<T> rows)=>Hash(System.Text.Encoding.UTF8.GetBytes(string.Join("\n",rows)));
    private static byte[]? File952(string folder,string name){string p=Path.Combine(folder,name);return File.Exists(p)?S.Read(p):null;}
    private static Store.Outcome Save952(Sys4CanonicalSession session,Store store,int slot,Func<byte[]> picture,Action<string>? seen=null,Func<ushort[]>? time=null)
    {
        var clock=Stopwatch.StartNew();var admission=session.BeginNativeSave952(store,slot,time??(()=>(ushort[])LocalTime952.Clone()),picture);if(admission!=Store.Admission.Accepted)throw new InvalidDataException("Live952 "+admission);
        seen?.Invoke("begun");Store.Outcome? done;
        while(true)
        {
            bool waits=store.AwaitsSharedFiles952;done=session.PollNativeSave952();if(waits)seen?.Invoke("supplied");if(done!=null)return done;
            if(clock.ElapsedMilliseconds>60000)throw new TimeoutException("Live952 store");Thread.Sleep(1);
        }
    }

    internal static void Live952(string[] args)
    {
        string root=args[0],output=Path.GetFullPath(args[1]);Directory.CreateDirectory(output);
        if(args[2].StartsWith(Mode952+":",StringComparison.Ordinal))Parent952(root,output,args[2][(Mode952.Length+1)..]);
        else if(args[2]==Mode952+"-write")Child952(root,output,args[3],args[4],false);
        else if(args[2]==Mode952+"-fail")Child952(root,output,args[3],args[4],false,true);
        else if(args[2]==Mode952+"-read")Child952(root,output,args[3],args[4],true);
        else throw new ArgumentException("Unknown952 live mode.");
    }
    private static LegacyGameVfs Vfs952(string root,string output)=>LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));

    private static void Parent952(string root,string output,string part)
    {
        var c=new S.Checks();var report=new Dictionary<string,object?>();var watch=Stopwatch.StartNew();
        var fixtures=new[]{"SAVE32.DAT","SAVE32.STH","SAVE.DAT","SAVE.BAK","RT.DAT","RT.BAK"}.Select(n=>Path.Combine(root,S.Corpora[0],n)).ToArray();var before=fixtures.Select(p=>S.Sha(S.Read(p))).ToArray();
        if(part=="contracts")Contracts952(root,output,c,report);else if(part is not("Installed" or "New" or "Failures"))throw new ArgumentException("Unknown952 part.");
        if(part=="Failures"){string folder=Path.Combine(output,part);Store.OpenIsolatedTest(true,folder).Close(0);if(Run("-fail",folder,part) is {} f)report[part]=f with{Failures=Array.Empty<string>()};}
        foreach(string scenario in part is "contracts" or "Failures"?Array.Empty<string>():new[]{part})
        {
            string folder=Path.Combine(output,scenario);Store.OpenIsolatedTest(true,folder).Close(0); //A new folder of this writer.
            if(scenario=="Installed")foreach(string n in new[]{"SAVE.DAT","SAVE.BAK","RT.DAT","RT.BAK"})File.WriteAllBytes(Path.Combine(folder,n),S.Read(Path.Combine(root,S.Corpora[0],n)));
            var a=Run("-write",folder,scenario);if(a==null)continue;
            string[] afterWrite=Directory.GetFiles(folder).Select(p=>Path.GetFileName(p)!).OrderBy(n=>n,StringComparer.Ordinal).ToArray();var hashes=afterWrite.Where(n=>n!="owner949").ToDictionary(n=>n,n=>S.Sha(S.Read(Path.Combine(folder,n))));
            bool backups=scenario=="Installed";
            c.Check(afterWrite.SequenceEqual((backups?new[]{"RT.BAK","RT.DAT","SAVE.BAK","SAVE.DAT","SAVE33.DAT","SAVE33.STH","owner949"}:new[]{"RT.DAT","SAVE.DAT","SAVE33.DAT","SAVE33.STH","owner949"})),scenario+": files after the save: "+string.Join(",",afterWrite));
            if(backups)c.Check(hashes["SAVE.BAK"]==S.Sha(S.Read(fixtures[2]))&&hashes["RT.BAK"]==S.Sha(S.Read(fixtures[4])),scenario+": the replaced genuine files are the backups");
            var b=Run("-read",folder,scenario);if(b==null)continue;
            c.Check(a.Process!=b.Process,scenario+": two processes");
            c.Check(b.Quantity==a.Quantity&&a.Quantity!=a.Before&&b.Item==a.Item,scenario+": the synthesised quantity survives the restart");
            c.Check(b.Money==a.Money&&b.Day==a.Day&&b.Mode==a.Mode,scenario+": money, day and mode survive");
            c.Check(b.Integers==a.Integers,scenario+": all saved integers survive");
            c.Check(b.SharedIntegers==a.SharedIntegers&&b.SharedCount==a.SharedCount,scenario+": all shared integers survive");c.Check(b.SharedStrings==a.SharedStrings&&b.StringCount==a.StringCount,scenario+": all shared strings survive");
            c.Check(b.Marks==a.Marks&&b.Scripts==a.Scripts,scenario+": all read marks survive");c.Check(b.UsedAtStart==a.UsedCount&&b.Used==a.Used,scenario+": the used resources survive: "+a.UsedCount+" -> "+b.UsedAtStart);
            c.Check(a.Origin==(backups?"Imported/Imported":"NoFile/NoFile")&&b.Origin=="Imported/Imported",scenario+": start origins "+a.Origin+" then "+b.Origin);
            c.Check(File952(folder,"SAVE33.DAT") is {} first&&S.Sha(first)==a.DataSha&&S.Sha(File952(folder,"SAVE.BAK")!)==a.SharedSha&&S.Sha(File952(folder,"RT.BAK")!)==a.ReadTextSha&&S.Sha(File952(folder,"SAVE.DAT")!)==b.SharedSha&&S.Sha(File952(folder,"RT.DAT")!)==b.ReadTextSha&&File.Exists(Path.Combine(folder,"SAVE34.STH")),
                scenario+": the second save adds a slot, keeps the first and turns the first shared files into backups");
            if(scenario=="New")c.Check(a.UsedOutsideGenuine==0&&a.UsedCount>20,scenario+": every resource marked during the session is also marked in the genuine shared file: "+a.UsedCount+" marked, "+a.UsedOutsideGenuine+" outside");
            report[scenario]=new{write=a with{Failures=Array.Empty<string>()},read=b with{Failures=Array.Empty<string>()}};
        }
        c.Check(fixtures.Select(p=>S.Sha(S.Read(p))).SequenceEqual(before),"genuine inputs unchanged");report["seconds"]=Math.Round(watch.Elapsed.TotalSeconds,1);
        report["scope"]="Two real processes per scenario; headless restored Workshop session with a synthetic constructor caller. Thumbnail, one shared integer and one read-text script are test inputs. No Title caller, Unity or native run.";
        c.Finish("shared952-live-"+part,output,report);

        Seen952? Run(string mode,string folder,string scenario)
        {
            string work=Path.Combine(output,"Children",scenario+mode),result=Path.Combine(work,"result.json");Directory.CreateDirectory(work);
            var info=new ProcessStartInfo(Environment.ProcessPath!){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,RedirectStandardOutput=true};
            if(!Path.GetFileNameWithoutExtension(Environment.ProcessPath!).Equals("CombatBoundaryProbe",StringComparison.OrdinalIgnoreCase))info.ArgumentList.Add(typeof(NativeSaveStore949Tests).Assembly.Location);
            foreach(var x in new[]{root,work,Mode952+mode,folder,result})info.ArgumentList.Add(x);
            using var child=Process.Start(info)!;var error=child.StandardError.ReadToEndAsync();var text=child.StandardOutput.ReadToEndAsync();
            if(!child.WaitForExit(240000)){child.Kill(true);child.WaitForExit();c.Check(false,scenario+mode+" timed out\n"+error.Result);return null;}
            File.WriteAllText(Path.Combine(work,"stdout.log"),text.Result);File.WriteAllText(Path.Combine(work,"stderr.log"),error.Result);
            if(!File.Exists(result)){c.Check(false,scenario+mode+" exit="+child.ExitCode+"\n"+error.Result);return null;}
            var seen=JsonSerializer.Deserialize<Seen952>(File.ReadAllText(result))!;c.Count+=seen.Checks;c.Failures.AddRange(seen.Failures.Select(f=>scenario+mode+": "+f));
            c.Check(child.ExitCode==0,scenario+mode+" exit="+child.ExitCode+"\n"+error.Result);return seen;
        }
    }

    private static void Contracts952(string root,string output,S.Checks c,Dictionary<string,object?> report)
    {
        var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var key=Sys4NativeCatalogKey952.Generate(1);var names=Sys4IndexReader.Read(index).Entries;
        var identity=Sys4NativeGameAdmission711.FromIndex(index).GameIdentity.ToArray();var kinds=new SortedDictionary<string,int>();
        // Four genuine files per corpus: installed layout, value rule and owner agree with every stored word.
        foreach(string dir in S.Corpora)foreach(string name in new[]{"SAVE.DAT","SAVE.BAK"})
        {
            string id=dir[..3]+" "+name;var stored=S.SharedOf(S.Read(Path.Combine(root,dir,name))).Catalog;var use=Use.FromInstallation(vfs,index,key);
            try{use.Load(stored);}catch(Sys4NativeSharedRefusal952 e){c.Check(false,id+": "+e.Message);continue;}
            var again=use.Capture();
            c.Check(again.Base.SequenceEqual(stored.Base)&&again.Extended.SequenceEqual(stored.Extended)&&again.Selectors.SequenceEqual(stored.Selectors),id+": the owner returns every stored catalog word");
            c.Check(use.UsedCount>1000&&use.Copy().Matches(use),id+": copy equals its source");
            if(dir==S.Corpora[0]&&name=="SAVE.DAT")
            {
                for(int n=0;n<use.BaseCount;n++)if(use.IsUsed(n)){string kind=Path.GetExtension(names[n].Name).ToUpperInvariant();kinds[kind]=kinds.GetValueOrDefault(kind)+1;}
                report["usedBaseEntriesByFileType"]=kinds;report["catalog"]=new{baseEntries=use.BaseCount,appendEntries=use.ExtendedCount,used=use.UsedCount};
                var copy=use.Copy();int free=Enumerable.Range(0,use.BaseCount).First(n=>!use.IsUsed(n));copy.Mark(free);c.Check(!use.IsUsed(free)&&copy.IsUsed(free)&&copy.UsedCount==use.UsedCount+1&&!copy.Matches(use),"a mark in a copy stays there");
                copy.Mark(free);c.Check(copy.UsedCount==use.UsedCount+1,"marking twice changes nothing");copy.Mark(use.BaseCount);c.Check(copy.Refusal!=null&&use.Refusal==null,"an open outside the catalog refuses the save");
                c.Throws<InvalidOperationException>(()=>use.Load(stored),"a used catalog accepts no second file");
                var wrong=stored.Base.ToArray();int at=Array.FindIndex(wrong,v=>v!=0);wrong[at]^=1;
                c.Refuses(()=>Use.FromInstallation(vfs,index,key).Load(new(wrong,stored.Extended,stored.Selectors)),Field.CatalogFlags,"a foreign stored value");
                c.Refuses(()=>Use.FromInstallation(vfs,index,key).Load(new(stored.Base[1..],stored.Extended,stored.Selectors)),Field.CatalogLayout,"another base count");
                var lengths=stored.Selectors.ToArray();int ns=Array.FindIndex(lengths,v=>v!=0);(lengths[ns],lengths[ns+1])=(lengths[ns+1],lengths[ns]);
                c.Refuses(()=>Use.FromInstallation(vfs,index,key).Load(new(stored.Base,stored.Extended,lengths)),Field.CatalogLayout,"other append lengths");
                var older=Use.FromInstallation(vfs,index,key);older.Load(new(stored.Base,ReadOnlySpan<uint>.Empty,new uint[0x100]));c.Check(older.ExtendedCount==use.ExtendedCount&&older.Capture().Base.SequenceEqual(stored.Base),"a file from before the append was installed keeps the installed layout");
            }
        }
        var moduli=new HashSet<uint>();foreach(uint seed in Enumerable.Range(0,300).Select(n=>(uint)n*7919u+0x80000000u))
        {
            var k=Sys4NativeCatalogKey952.Generate(seed);moduli.Add(k.Modulus);
            c.Check(new uint[]{1,0xb0b0,0xffff,0x1234}.All(v=>k.Read(k.Write(v))==v)&&k.Modulus>0x40000000&&Sys4NativeCatalogKey952.FromStored(k.ReadExponent^Sys4NativeCatalogKey952.StoredXor,k.Modulus).Write(7)==k.Write(7),"generated key "+seed+" returns every value and is recovered from the file words");
        }
        c.Check(moduli.Count>290,"keys follow the clock: "+moduli.Count+" of 300 differ");
        c.Refuses(()=>Use.Create(10,new int[0x100],10,key),Field.CatalogLayout,"a root outside the catalog");c.Refuses(()=>Use.Create(10,new int[3],0,key),Field.CatalogLayout,"too few append counts");

        // Start profile.
        byte[] shared=S.Read(Path.Combine(root,S.Corpora[0],"SAVE.DAT")),text=S.Read(Path.Combine(root,S.Corpora[0],"RT.DAT"));
        Sys4NativeSharedProfile952 Make(byte[]? main,byte[]? backup,byte[]? rt)=>Sys4NativeSharedProfile952.Prepare(main,backup,rt,Use.FromInstallation(vfs,index,key),identity,Budget,Budget,Budget);
        var none=Make(null,null,null);c.Check(none.Maps==null&&none.Origin.Shared==Origin.Kind.NoFile&&none.Origin.ReadText==Origin.Kind.NoFile&&none.Catalog.UsedCount==0&&none.ReadTextScripts==0,"no file: empty state");
        var one=Make(null,null,text);c.Check(one.Origin.Shared==Origin.Kind.NoFile&&one.Origin.ReadTextSha256==S.Sha(text),"the read text is independent of the shared file");
        var fallback=Make(null,shared,null);c.Check(fallback.Maps!.Source==Sys4NativeSharedStartup767.SelectedSource.Backup&&fallback.Origin.SharedSha256==S.Sha(shared)&&fallback.Catalog.UsedCount>0,"the backup serves only without the main file");
        bool refused=false;try{Make(shared[..^9],shared,null);}catch(InvalidDataException){refused=true;}c.Check(refused,"a damaged main file is refused, not replaced by its backup");
        var damaged=Sys4NativeReadTextPacket952.FromLive(Sys4NativeReadTextDb.CreateFreshNativeCandidate710(Sys4NativeReadTextFile710.Read(text,identity)).CopyRecords952()).Encode(1,identity);damaged[^4]^=1;
        c.Refuses(()=>Make(null,null,damaged),Field.ReadTextFlags,"a damaged own read-text file");
        var full=Make(shared,null,text);var vm=new Sys4Vm();vm.BindNativeSharedProfile952(full);
        c.Check(vm.NativeSharedStartupBound767&&vm.NativeSharedIntegerCount762==full.Maps!.IntegerCount&&ReferenceEquals(vm.NativeCatalogUse952,full.Catalog)&&vm.NativeSharedOrigin952==full.Origin,"the VM owns maps, catalog and origin");
        c.Check(S.SameMarks(Sys4NativeReadTextFile710.Read(text,identity),Sys4NativeReadTextFile710.Read(Sys4NativeReadTextPacket952.FromLive(vm.NativeReadText764.CopyRecords952()).Encode(1,identity),identity))&&vm.NativeReadText764.Count464==0,"the live database holds every stored mark and an empty queue");
        c.Throws<InvalidOperationException>(()=>vm.BindNativeSharedProfile952(Make(null,null,null)),"a second profile");c.Throws<InvalidOperationException>(()=>new Sys4Vm().BindNativeSharedProfile952(full),"one profile for two sessions");
        // Opcode 009: the next session of the process starts from the running state, not from the files.
        vm.SetCurrentDataInteger(Added952,5);vm.NativeReadText764.Enqueue((int)Added952,1,2);vm.NativeReadText764.Drain();int unused=Enumerable.Range(0,full.Catalog.BaseCount).First(n=>!full.Catalog.IsUsed(n));full.Catalog.Mark(unused);
        var next=new Sys4Vm();next.BindNativeSharedProfile952(vm.CaptureNativeSharedRestart952(Budget)!);
        c.Check(next.TryReadNativeSharedInteger762(Added952,out int kept)&&kept==5&&next.NativeSharedIntegerCount762==vm.NativeSharedIntegerCount762&&next.NativeSharedStringCount762==vm.NativeSharedStringCount762&&next.NativeReadText764.Query((int)Added952,1)==1&&
            next.NativeCatalogUse952!.Matches(vm.NativeCatalogUse952!)&&next.NativeCatalogUse952.IsUsed(unused)&&next.NativeSharedOrigin952==vm.NativeSharedOrigin952,"a restarted session keeps unsaved shared state, key and origin");
        c.Check(new Sys4Vm().CaptureNativeSharedRestart952(Budget)==null,"a session without a profile has nothing to continue");
        var system4=Sys4ScriptParser.Parse(vfs.Resolve("SYSTEM4.BIN").ReadAllBytes());int used=full.Catalog.UsedCount;var fresh=Make(null,null,null);
        var core=Sys4CanonicalSessionCore.Create(system4,"SYSTEM4.BIN",true,true,Sys4CanonicalSetupRange.Create,1,null,fresh);c.Check(core.Vm.NativeCatalogUse952!.UsedCount==1,"starting the root script marks exactly that resource");
        c.Throws<InvalidOperationException>(()=>core.Vm.BindNativeSharedProfile952(Make(null,null,null)),"a profile after the root script started");
        c.Throws<ArgumentException>(()=>Sys4CanonicalSessionCore.Create(system4,"SYSTEM4.BIN",true,true,Sys4CanonicalSetupRange.Create,1,full.Maps,Make(null,null,null)),"two shared start owners");
        c.Check(full.Catalog.UsedCount==used,"another session does not touch this catalog");OpenSites952(vfs,Make(null,null,null),system4.Header,c);
    }
    private sealed class Media952:ISys4MovieRuntime,ISys4NativePcmSound,ISys4NativePcmCatalog,ISys4NativePcmMusicTables
    {
        public void Load(int r,int s){}public void Configure(int s,int f,Sys4AudioState a){}public void Schedule(int s,int f,int d){}public double QueryCurrentSeconds(int s)=>0;public double QueryStopSeconds(int s)=>0;public void Update(uint c,bool s){}
        public int Query(int c)=>0;public int ReadChannelBaseVolume(int c)=>0;public void StoreChannelBaseVolume(int c,int v){}public int SetChannelVolume(int c,int v)=>1;public int ApplyChannelVolume(int c,int v)=>1;
        public int LoadChannel(int c,object a,object b)=>1;public int StartChannel(int c,int m)=>1;public int StopChannel(int c)=>1;public object Resolve(object? c,object? word,ref int mode)=>word!;
        public uint FlatCount=>9;public uint PackedBankCount=>0;public object? ReadFlatWord(uint n)=>200+n;public uint ReadPackedCount(uint b)=>0;public object? ReadPackedAllocationWord(uint b,uint n)=>null;
    }
    // Each authored open marks exactly its resource; preparation, disabled or
    // refused opens mark nothing. Image, preload and modal-movie commands need a
    // full session; the live runs reach the first two.
    private static void OpenSites952(LegacyGameVfs vfs,Sys4NativeSharedProfile952 profile,Sys4Header header,S.Checks c)
    {
        var vm=new Sys4Vm();vm.BindNativeSharedProfile952(profile);var use=vm.NativeCatalogUse952!;var media=new Media952();int count=0;
        void Marks(string id,int resource,Action action){bool before=use.IsUsed(resource);action();c.Check(!before&&use.IsUsed(resource)&&use.UsedCount==++count,id+" marks its resource once");}
        void Nothing(string id,Action action){action();c.Check(use.UsedCount==count,id+" marks nothing");}
        Sys4VmStopReason Run(uint opcode,params int[] operands)
        {
            int end=Sys4Header.Size+4+operands.Length*8;return vm.Run(new Sys4Script(header,new[]{new Sys4Instruction(Sys4Header.Size,opcode,"open952",operands.Select(n=>new Sys4Argument(0,unchecked((uint)n))).ToArray()),
                new Sys4Instruction(end,2,"return",Array.Empty<Sys4Argument>())},end+4)).StopReason;
        }
        var target=new Sys4Script(header,new[]{new Sys4Instruction(Sys4Header.Size,2,"return",Array.Empty<Sys4Argument>())},Sys4Header.Size+4);bool admit=true;
        vm.ExternalScriptResolver=id=>admit?new Sys4ResolvedScript(id,"OWNED.BIN",target):throw new InvalidDataException("refused");
        Marks("call-script",101,()=>Run(3,101));admit=false;Nothing("a refused script",()=>Run(3,102));
        vm.ResourceCursorAvailable=id=>id==103;Marks("the cursor command",103,()=>Run(0x86,103));Nothing("an unloadable cursor",()=>Run(0x86,104));
        vm.MovieRuntime=media;vm.RenderState.CreateTexture(43,8,8,0);Marks("the movie command",105,()=>Run(0x236,105,43,2,0));Nothing("a movie without a destination",()=>Run(0x236,106,44,2,0));
        var se=new Sys4NativeSeManager();var music=new Sys4NativePcmBgmBackend(media);vm.AudioState.AttachNativeSe(se);vm.AttachNativeSoundOpens952(se,new Sys4NativeMusicBackends(music,2));
        Nothing("a sound without a device",()=>Run(0xb4,107,1));Nothing("music without a device",()=>music.Start(3,0));se.Bind(null,media,media);music.Bind(media,media);
        Marks("the sound command",107,()=>Run(0xb4,107,1));Marks("music, by its table word",201,()=>music.Start(3,0));Nothing("an unknown track",()=>music.Start(50,0));Nothing("music preparation",()=>music.ResolveForPreparation(4));
        Marks("a saved sound",108,()=>se.RestoreSavedIdentities728(new[]{0,-1,108,0,0,0,0,0,0,0}));
        vm.VoiceTextPlaybackState.NativeField14914=0;Nothing("a voice with voice switched off",()=>Run(0xc4,109));vm.VoiceTextPlaybackState.NativeField14914=1;Marks("the voice command",109,()=>Run(0xc4,109));
        vm.AudioState.SuppressVoicePresentationRequests=true;Marks("a voice muted by the port's guard",110,()=>Run(0xc4,110));
        Nothing("the same resources again",()=>{Run(0xb4,107,1);Run(0xc4,109);});c.Check(use.Refusal==null,"no open lay outside the catalog");
    }

    private static void Child952(string root,string output,string folder,string result,bool restart,bool fail=false)
    {
        var watch=Stopwatch.StartNew();var c=new S.Checks();checks.Clear();failures.Clear();
        string saves=Path.Combine(root,S.Corpora[0]);var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes(),ini=S.Read(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI"));
        var admission=Sys4NativeGameAdmission711.FromIndex(index);var identity=admission.GameIdentity.ToArray();
        // Process start: settle interrupted saves, then read the shared files once.
        Action<Store.Step,string>? disturb=null;var store=Store.OpenIsolatedTest(true,folder,(s,p)=>disturb?.Invoke(s,p));var recovered=store.Recover().Select(r=>r.Action.ToString()).ToArray();
        var clock=Stopwatch.StartNew();var profile=Sys4NativeSharedProfile952.Prepare(File952(folder,"SAVE.DAT"),File952(folder,"SAVE.BAK"),File952(folder,"RT.DAT"),
            Use.FromInstallation(vfs,index,Sys4NativeCatalogKey952.Generate(unchecked((uint)Environment.TickCount))),identity,Budget,Budget,Budget);double profileMs=clock.Elapsed.TotalMilliseconds;
        string origin=profile.Origin.Shared+"/"+profile.Origin.ReadText;int usedAtStart=profile.Catalog.UsedCount;string usedHash=Used(profile.Catalog);
        var genuine=Use.FromInstallation(vfs,index,Sys4NativeCatalogKey952.Generate(1));genuine.Load(S.SharedOf(S.Read(Path.Combine(saves,"SAVE.DAT"))).Catalog);
        byte[] file;var listing=new Sys4NativeSaveMetadataListing734(folder,admission);
        if(restart)
        {
            c.Check(listing.ReadSlotMetadata(FirstSlot952).Status==0&&listing.ReadSlotStatus(SecondSlot952)==1,"the new process finds the saved slot, and only that one");
            file=S.Read(Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(FirstSlot952)));
        }
        else file=S.Read(Path.Combine(saves,"SAVE32.DAT"));
        using var session=new Session(root,output,restart?"B":"A",file,ini,null!,null!,null,null,"",false,profile);var vm=session.Vm;
        var catalog=vm.NativeCatalogUse952!;c.Check(!ReferenceEquals(catalog,profile.Catalog)&&ReferenceEquals(catalog.Key,profile.Catalog.Key)&&vm.NativeSharedOrigin952==profile.Origin,"the loaded session has its own catalog, the process key and the process origin");
        int item,before,money=session.G(Money),day=session.G(Day),mode=session.G(0);Dictionary<string,object?> atStart=new();
        Seen952 See(int quantity)=>new(Environment.ProcessId,0,Array.Empty<string>(),recovered,origin,0,quantity,0,money,day,mode,vm.RandomState,"",
            HashOf(Live.Get<Dictionary<uint,int>>(vm,"_currentDataIntegers").OrderBy(p=>p.Key)),HashOf(Live.Get<Dictionary<uint,string>>(vm,"_currentDataStrings").OrderBy(p=>p.Key)),
            HashOf(vm.NativeReadText764.CopyRecords952().OrderBy(r=>r.ScriptId).Select(r=>r.ScriptId+":"+string.Join(",",r.Flags))),Used(catalog),vm.NativeSharedIntegerCount762,vm.NativeSharedStringCount762,vm.NativeReadText764.ScriptCount,catalog.UsedCount,usedAtStart,0,"","","","","",0,0,0,0,0);
        string Integers()=>HashOf(Live.Get<Sys4IntegerCells>(vm,"_globalIntegers").NativeValues.ToArray().Take((int)session.SavedIntegers));
        Seen952 seen;
        if(restart)
        {
            // What the new process knows directly after the load, before any further command.
            item=int.Parse(File.ReadAllText(Path.Combine(folder,"..","Children",Path.GetFileName(folder)+"-write","item.txt")));before=0;
            var loaded=session.Loaded!;seen=See(loaded.Integers[Stock+(uint)item])with{Item=item,Integers=HashOf(loaded.Integers.Take((int)session.SavedIntegers)),Used=usedHash,Money=loaded.Integers[Money],Day=loaded.Integers[Day],Mode=loaded.Integers[0]};
            c.Check(vm.TryReadNativeSharedInteger762(Added952,out int v)&&v==-952,"the changed shared integer is live again");
            c.Check(Enumerable.Range(0,40).All(n=>vm.NativeReadText764.Query((int)Added952,n)==(n is 0 or 5 or 39?1:0)),"the added read marks are live again; the queued entry was no mark");
            Live.ReachSave(session.Client);
        }
        else
        {
            (item,before)=session.Synthesize();File.WriteAllText(Path.Combine(output,"item.txt"),item.ToString());
            // Test inputs through the owners' own entry points.
            vm.SetCurrentDataInteger(Added952,-952);foreach(int n in new[]{0,5,39})vm.NativeReadText764.Enqueue((int)Added952,n,40);vm.NativeReadText764.Drain();vm.NativeReadText764.Enqueue((int)Added952,7,40);
            Live.ReachSave(session.Client);money=session.G(Money);day=session.G(Day);mode=session.G(0);seen=See(session.G(Stock+(uint)item))with{Item=item,Before=before,Integers=Integers()};
            Refusals952(c,vm,session.Client.Session,store,file);if(fail)FailedSaves952(c,vm,session,store,folder,d=>disturb=d,Path.Combine(saves,"SAVE32.DAT"));
        }
        // The complete save.
        byte[] thumbnail=NativeSaveStore949Tests.LiveThumbnail952(Path.Combine(saves,"SAVE32.DAT"));int slot=restart?SecondSlot952:FirstSlot952;uint random=vm.RandomState,six=random;for(int n=0;n<6;n++)Sys4NativeSaveCapture948.Draw(ref six);
        uint three=random;for(int n=0;n<3;n++)Sys4NativeSaveCapture948.Draw(ref three);double produceMs=0,supplyMs=0;int main=Environment.CurrentManagedThreadId,pictureThread=0;var live=session.Client.Session;
        clock.Restart();var lap=Stopwatch.StartNew();
        var done=Save952(live,store,slot,()=>{pictureThread=Environment.CurrentManagedThreadId;return thumbnail;},at=>
        {
            if(at=="begun")
            {
                produceMs=lap.Elapsed.TotalMilliseconds;c.Check(vm.RandomState==three&&live.NativeSavePending952,"three draws when the save begins");
                c.Check(live.BeginNativeSave952(store,slot,()=>(ushort[])LocalTime952.Clone(),()=>thumbnail)==Store.Admission.Busy&&vm.RandomState==three,"a second save meanwhile is refused and draws nothing");
                while(!store.AwaitsSharedFiles952&&lap.ElapsedMilliseconds<60000)Thread.Sleep(1);lap.Restart();
            }
            else{supplyMs=lap.Elapsed.TotalMilliseconds;c.Check(vm.RandomState==six,"six draws once the numbered file is written");}
        });
        double storeMs=clock.Elapsed.TotalMilliseconds;c.Check(done.State==Store.State.Saved&&!done.ThumbnailMissing&&vm.RandomState==six,"the live state is saved: "+done.State+"/"+done.Reason+" "+done.Error);
        c.Check(pictureThread!=0&&pictureThread!=main&&!live.NativeSavePending952&&live.PollNativeSave952()==null,"the picture is made on the worker; the outcome is returned once");
        c.Throws<InvalidOperationException>(()=>live.BeginNativeSave952(store,slot+1,()=>(ushort[])LocalTime952.Clone(),()=>thumbnail),"a second save of the same command");c.Check(vm.RandomState==six,"the refused save draws nothing");
        c.Check(vm.NativeSharedOrigin952 is {Shared:Origin.Kind.WrittenBySession,ReadText:Origin.Kind.WrittenBySession} o&&o.SharedSha256==done.SharedSha256&&o.ReadTextSha256==done.ReadTextSha256,"the session now stands on its own files");
        c.Check(listing.ReadSlotMetadata(slot).Status==0,"the slot is listed");store.Close(2000);session.Close();c.Count+=checks.Count;c.Failures.AddRange(failures);
        int outside=Enumerable.Range(0,catalog.BaseCount).Count(n=>catalog.IsUsed(n)&&!genuine.IsUsed(n));for(int ns=1;ns<256;ns++)for(int n=0;n<(int)catalog.Capture().Selectors[ns];n++)if(catalog.IsUsed(ns<<24|n)&&!genuine.IsUsed(ns<<24|n))outside++;
        File.WriteAllText(result,JsonSerializer.Serialize(seen with{Checks=c.Count,Failures=c.Failures.ToArray(),UsedOutsideGenuine=outside,UsedTypes=Types(),State=done.State.ToString(),SharedSha=done.SharedSha256,ReadTextSha=done.ReadTextSha256,DataSha=done.DataSha256,
            ProfileMs=Math.Round(profileMs,1),ProduceMs=Math.Round(produceMs,1),SupplyMs=Math.Round(supplyMs,1),StoreMs=Math.Round(storeMs,1),Seconds=Math.Round(watch.Elapsed.TotalSeconds,1)}));

        string Types()
        {
            var names=Sys4IndexReader.Read(index).Entries;var kinds=new SortedDictionary<string,int>();
            for(int n=0;n<catalog.BaseCount;n++)if(catalog.IsUsed(n)){string kind=Path.GetExtension(names[n].Name).ToUpperInvariant();kinds[kind]=kinds.GetValueOrDefault(kind)+1;}return string.Join(" ",kinds.Select(k=>k.Key+"="+k.Value));
        }
        static string Used(Use use){var k=use.Capture();var b=k.Base.ToArray();var e=k.Extended.ToArray();return HashOf(b.Concat(e));}
    }
    // Which draws and clock observations have happened when a save ends early.
    // One command saves once; the test clears that mark between the attempts.
    private static void FailedSaves952(S.Checks c,Sys4Vm vm,Session session,Store store,string folder,Action<Action<Store.Step,string>?> set,string source)
    {
        var live=session.Client.Session;var journal=Live.Get<WorkspaceHostClockJournal>(live.Clock,"journal");var origin=vm.NativeSharedOrigin952;byte[] picture=NativeSaveStore949Tests.LiveThumbnail952(source);
        void Attempt(string id,Store.State state,int draws,int observations,Action<Store.Step,string>? disturb,Action<string>? seen=null,Func<ushort[]>? time=null)
        {
            Live.Set(vm,"committedSaveExecuted954",-1L);uint expected=vm.RandomState;for(int n=0;n<draws;n++)Sys4NativeSaveCapture948.Draw(ref expected);int clock=journal.Count;set(disturb);
            var r=Save952(live,store,FirstSlot952,()=>picture,seen,time);set(null);
            c.Check(r.State==state&&r.Visibility==Store.Visibility.Hidden&&r.Leftovers.Count==0,id+": expected "+state+", got "+r.State+"/"+r.Visibility+"/"+r.Reason+" "+r.Error);
            c.Check(vm.RandomState==expected,id+": "+draws+" draws");c.Check(journal.Count-clock==observations,id+": "+(journal.Count-clock)+" clock observations, expected "+observations);
            c.Check(ReferenceEquals(vm.NativeSharedOrigin952,origin)&&!live.NativeSavePending952&&Directory.GetFiles(folder).Length==1,id+": the session keeps its origin, the folder stays empty");
        }
        static Action<Store.Step,string> At(Store.Step step,string name)=>(s,p)=>{if(s==step&&Path.GetFileName(p).StartsWith(name,StringComparison.Ordinal))throw new IOException("Injected952");};
        Attempt("numbered file fails",Store.State.Failed,3,1,At(Store.Step.DataChunk,"SAVE33.DAT."));
        Attempt("cancelled during the numbered file",Store.State.Cancelled,3,1,(s,_)=>{if(s==Store.Step.DataFlushed)store.Cancel();});
        Attempt("cancelled while the numbered file waits",Store.State.Cancelled,3,1,(s,p)=>{if(s==Store.Step.ReadBackVerified&&p.EndsWith(".partial952",StringComparison.Ordinal))store.Cancel();});
        int calls=0;Attempt("the second host time is malformed",Store.State.Refused,3,1,null,null,()=>++calls==1?(ushort[])LocalTime952.Clone():new ushort[3]);
        Attempt("shared file fails",Store.State.Failed,6,2,At(Store.Step.DataChunk,"SAVE.DAT."));
        Attempt("read-text file fails",Store.State.Failed,6,2,At(Store.Step.DataFlushed,"RT.DAT."));
        Attempt("cancelled after the shared draws",Store.State.Cancelled,6,2,null,at=>{if(at=="supplied")store.Cancel();});
        uint random=vm.RandomState;int count=journal.Count;Live.Set(vm,"committedSaveExecuted954",-1L);
        c.Check(live.BeginNativeSave952(store,200,()=>(ushort[])LocalTime952.Clone(),()=>picture)==Store.Admission.ReservedSlot,"a reserved slot");c.Throws<InvalidOperationException>(()=>live.BeginNativeSave952(store,FirstSlot952,()=>new ushort[3],()=>picture),"a malformed first host time");
        c.Check(vm.RandomState==random&&journal.Count==count&&!live.NativeSavePending952,"refusals at the start: no draw, no clock observation");Live.Set(vm,"committedSaveExecuted954",-1L);
    }
    // At the held command, before the save: what is refused, by name, without a draw.
    private static void Refusals952(S.Checks c,Sys4Vm vm,Sys4CanonicalSession session,Store store,byte[] file)
    {
        uint random=vm.RandomState;var good=vm.CaptureNativeSharedOwners952();
        c.Check(good.UnprovedOwners().Length==0,"every shared owner is live: "+string.Join(",",good.UnprovedOwners().Select(f=>f+" "+good.Refusal(f))));
        c.Check(Sys4NativeSharedCapture952.HeaderFields.All(f=>good.Refusal(f)==Sys4NativeSharedCapture952.NoNumberedFile),"the header fields wait for the numbered file");
        ushort[] Time()=>(ushort[])LocalTime952.Clone();byte[] none=Array.Empty<byte>();
        void Only(string id,params Field[] fields)
        {
            var got=vm.CaptureNativeSharedOwners952().UnprovedOwners();c.Check(got.SequenceEqual(fields),id+": "+string.Join(",",got));
            c.Refuses(()=>session.BeginNativeSave952(store,FirstSlot952,Time,()=>none),fields[0],id+" refuses the whole save");
        }
        var strings=Live.Get<Dictionary<uint,string>>(vm,"_currentDataStrings");
        foreach(var (value,name) in new[]{(null as string,"null"),("\uffff","unencodable")}){strings[Added952]=value!;try{Only("a "+name+" shared string",Field.Strings);}finally{strings.Remove(Added952);}}
        void Without(string property,string id,params Field[] fields){string f="<"+property+">k__BackingField";var old=Live.Get<object>(vm,f);Live.Set(vm,f,null);try{Only(id,fields);}finally{Live.Set(vm,f,old);}}
        Without("NativeCatalogUse952","no catalog owner",Field.CatalogLayout,Field.CatalogFlags,Field.CatalogKey);Without("NativeSharedOrigin952","no start profile",Field.Origin,Field.ReadTextFlags);
        var catalog=vm.NativeCatalogUse952!;var outside=catalog.Copy();outside.Mark(catalog.BaseCount);Live.Set(vm,"<NativeCatalogUse952>k__BackingField",outside);try{Only("an open outside the catalog",Field.CatalogFlags);}finally{Live.Set(vm,"<NativeCatalogUse952>k__BackingField",catalog);}
        var numbered=session.InspectNativeSave948(Time);c.Throws<InvalidOperationException>(()=>vm.CompleteNativeSharedSave952(good,numbered,Time),"shared files before the committed numbered capture");
        c.Check(vm.RandomState==random,"captures and refusals draw nothing");
    }
}
