using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;
using Request=Kamidori.Runtime.Sys4NativeSaveRequest949;
using Shared=Kamidori.Scripting.Sys4NativeSharedDraws954;
using Capture=Kamidori.Scripting.Sys4NativeSaveCapture948;
using Field=Kamidori.Scripting.Sys4NativeSaveField948;

// Test packets come from genuine saves, which are only read (with read sharing).
// Every write goes below the output folder; the workspace resolver is pointed at
// a stand-in there, so even a broken check cannot reach the real save root.
// Reports hold paths, sizes, hashes and IDs only.
internal static partial class NativeSaveStore949Tests
{
    private const int Budget=64*1024*1024;
    private const string Mode="--save-store949";
    private sealed record Entry(int Slot,string Fixture,string FixtureSha,string DataSha,string ThumbnailSha,int DataBytes,int PayloadBytes,int Frames,int Mode,int[] Listed,string HeaderSha);
    private sealed record Manifest(string Store,int WriterProcess,Entry[] Entries);
    private sealed record Listed(int Slot,int Status,string? DataSha,string? ThumbnailSha,bool Complete);
    private sealed record Inspection(int Process,Listed[] Visible,string[] OtherFiles);
    private static readonly JsonSerializerOptions Json=new(){WriteIndented=true};

    private static string Sha(ReadOnlySpan<byte> bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static byte[] Read(string path)
    {using var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);var b=new byte[f.Length];f.ReadExactly(b);return b;}
    private static Sys4NativeSaveSlot710 Slot(byte[] file)=>Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(file,Budget));
    private static uint U(byte[] b,int at)=>Sys4NativeSaveContainer710.U(b,at);
    private static LegacyGameVfs Vfs(string root,string output)=>
        LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
    private static Func<uint,int?> Arity(string root)
    {
        using var inventory=JsonDocument.Parse(Read(Path.Combine(root,"Doc/Game Systems/OpcodeInventory.json")));
        var rows=inventory.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(x=>x.GetProperty("opcode").GetUInt32(),x=>x.GetProperty("catalog_arity").GetInt32());
        return op=>rows.TryGetValue(op,out int n)?n:null;
    }
    // A black picture behind the genuine54-byte STH header; no saved pixels are read.
    private static byte[] BlackThumbnail(string dat)
    {
        string path=Path.ChangeExtension(dat,"STH");using var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete,1);
        var b=new byte[f.Length];f.ReadExactly(b.AsSpan(0,54));return b;
    }
    private static int[] Fields(ReadOnlySpan<byte> header)
    {var x=new Sys4NativeSlotMetadata734(header);return Enumerable.Range(0,7).Select(x.Field).ToArray();}

    internal static void Run(string[] args)
    {
        string root=args[0],output=args[1];Directory.CreateDirectory(output);
        TitleAssetResolver.WorkspaceRoot=Path.Combine(Path.GetFullPath(output),"StandInWorkspace");
        if(args[2]==Mode)new Suite(root,Path.GetFullPath(output)).All();
        else if(args[2]==Mode+"-write")ChildWrite(root,output,args[3],args[4],int.Parse(args[5]),args[6]);
        else if(args[2]==Mode+"-loop")ChildLoop(root,output,args[3],args[4]);
        else if(args[2]==Mode+"-inspect")File.WriteAllText(args[4],JsonSerializer.Serialize(Inspect(root,output,args[3]),Json));
        else if(args[2]==Mode+"-load")ChildLoad(root,output,args[3],args[4]);
        else if(args[2]==Mode+"-second")ChildSecond(args[3],args[4]);
        else throw new ArgumentException("Unknown949 mode.");
    }
    private static (Sys4NativeSavePacket947 Packet,Sys4NativeSaveHeader947 Header,Sys4NativeSaveEncoder947.Keys Keys,byte[] History,byte[] Thumbnail) Parts(string root,string fixture,Sys4NativeGameAdmission711 admission)
    {
        string path=Path.Combine(root,fixture);byte[] file=Read(path);var slot=Slot(file);
        return (Sys4NativeSavePacket947.FromSlot(slot,admission),Sys4NativeSaveHeader947.FromDocument(slot.Container),new(U(file,0x130),(ushort)U(file,0x134)),slot.Container.Trailer.ToArray(),BlackThumbnail(path));
    }
    private static Shared TakeShared(uint state){uint before=state;int high=Capture.Draw(ref state),low=Capture.Draw(ref state),divisor=Capture.Draw(ref state);return new(high,low,divisor,before,state);}
    private static Sys4NativeGameAdmission711 Admission(string root,string output)=>Sys4NativeGameAdmission711.FromIndex(Vfs(root,output).Resolve("SYS4INI.BIN").ReadAllBytes());

    // ---- child processes ----
    private static void ChildWrite(string root,string output,string storeRoot,string fixture,int slot,string park)
    {
        var x=Parts(root,fixture,Admission(root,output));string marker=Path.Combine(output,"parked.txt");
        var store=Store.OpenIsolatedTest(true,storeRoot,(step,_)=>
        {if(step.ToString()!=park)return;File.WriteAllText(marker+".new",step.ToString());File.Move(marker+".new",marker);Thread.Sleep(Timeout.Infinite);});
        if(park=="Recover")
        {
            var actions=store.Recover().Select(r=>r.Action.ToString()).ToArray();
            var first=store.Submit(new Request(slot,x.Packet,x.Header,x.Keys,x.History,x.Thumbnail));var retry=Wait(store);
            File.WriteAllText(Path.Combine(output,"recovered.json"),JsonSerializer.Serialize(new{actions,submitted=first.ToString(),state=retry.State.ToString(),reason=retry.Reason.ToString()}));
            store.Close(1000);return;
        }
        if(store.Submit(new Request(slot,x.Packet,x.Header,x.Keys,x.History,x.Thumbnail))!=Store.Admission.Accepted)throw new InvalidDataException("Child submit refused.");
        Wait(store,60000);
    }
    private static void ChildLoop(string root,string output,string storeRoot,string fixture)
    {
        var x=Parts(root,fixture,Admission(root,output));var store=Store.OpenIsolatedTest(true,storeRoot);store.Recover();
        File.WriteAllText(Path.Combine(output,"parked.txt"),"loop");
        for(int slot=1;slot<Store.SlotCount;slot++){store.Submit(new Request(slot,x.Packet,x.Header,x.Keys,x.History,x.Thumbnail));Wait(store,60000);}
    }
    private static void ChildSecond(string storeRoot,string result)
    {
        string text;try{Store.OpenIsolatedTest(true,storeRoot).Close(0);text="OPENED";}catch(IOException e){text="REFUSED "+(e.HResult&0xffff);}
        File.WriteAllText(result,text);
    }
    private static Inspection Inspect(string root,string output,string storeRoot)
    {
        var admission=Admission(root,output);var listing=new Sys4NativeSaveMetadataListing734(storeRoot,admission);var visible=new List<Listed>();
        for(int slot=0;slot<210;slot++)
        {
            int status=listing.ReadSlotStatus(slot);if(status==1)continue;
            string data=Path.Combine(storeRoot,Sys4NativeSaveListing.SlotFileName(slot)),thumbnail=Path.ChangeExtension(data,"STH");
            bool complete=false;byte[] bytes=Read(data);
            try{admission.RequireSlot(Slot(bytes));complete=File.Exists(thumbnail);}catch(InvalidDataException){}
            visible.Add(new(slot,status,Sha(bytes),File.Exists(thumbnail)?Sha(Read(thumbnail)):null,complete));
        }
        return new(Environment.ProcessId,visible.ToArray(),Directory.GetFiles(storeRoot).Select(p=>Path.GetFileName(p)!).Where(n=>!Regex.IsMatch(n,@"\ASAVE\d+\.(DAT|STH)\z")).OrderBy(n=>n,StringComparer.Ordinal).ToArray());
    }
    private sealed class NoLoader(Sys4NativeSurfaceGeometryRegistry owner):ISys4PreparedNativeSurfaceLoader
    {
        public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry r)=>ReferenceEquals(r,owner);
        public Sys4NativeResolvedImage Resolve(int id)=>throw new NotSupportedException();
        public Sys4NativeCreatedSurface Construct(int slot,bool divided)=>throw new NotSupportedException();
        public bool Initialize(Sys4NativeCreatedSurface source,Sys4NativeResolvedImage image,uint key,bool divided)=>throw new NotSupportedException();
        public void Bind(int slot,Sys4NativeCreatedSurface source)=>throw new NotSupportedException();
        public void Release(Sys4NativeResolvedImage image)=>throw new NotSupportedException();
    }
    // The existing loader, in a process that did not write the files.
    private static void ChildLoad(string root,string output,string manifestPath,string result)
    {
        var manifest=JsonSerializer.Deserialize<Manifest>(File.ReadAllText(manifestPath))!;var checks=new List<string>();var failures=new List<string>();
        void Check(bool ok,string id)=>(ok?checks:failures).Add(id);
        Check(manifest.WriterProcess!=Environment.ProcessId,"different process");
        var vfs=Vfs(root,output);var arity=Arity(root);var listing=new Sys4NativeSaveMetadataListing734(manifest.Store,Admission(root,output));
        var manager=new Sys4NativeGraphicsWaitState();var surfaces=new Sys4NativeSurfaceGeometryRegistry(manager);surfaces.InitializeFreshNativeOwnership();surfaces.InitializeFreshNativeDescriptors();
        var thumbnails=new Sys4NativeSaveThumbnail735(manifest.Store,1,surfaces,new NoLoader(surfaces));thumbnails.Prepare((_,_)=>{});
        Check(thumbnails.PreparedHeaders==manifest.Entries.Length,"thumbnail scan sees exactly the published files: "+thumbnails.PreparedHeaders);
        for(int slot=0;slot<210;slot++)
        {
            var row=listing.ReadSlotMetadata(slot);var entry=manifest.Entries.SingleOrDefault(e=>e.Slot==slot);
            if(entry==null){Check(row.Status==1,"slot "+slot+" lists as missing");continue;}
            string id="slot "+slot+" ("+entry.Fixture+") ";
            Check(row.Status==0&&Enumerable.Range(0,7).Select(row.Field).SequenceEqual(entry.Listed),id+"lists with the submitted time and play seconds");
            using(var f=thumbnails.Open(slot))Check(f!=null&&thumbnails.ReadHeader(f).Width==384,id+"thumbnail opens");
            try
            {
                byte[] file=Read(Path.Combine(manifest.Store,Sys4NativeSaveListing.SlotFileName(slot))),original=Read(Path.Combine(root,entry.Fixture));
                byte[] ini=Read(Path.Combine(root,Path.GetDirectoryName(Path.GetDirectoryName(entry.Fixture))!,"SYS4REG.INI"));
                Check(Sha(file)==entry.DataSha&&Sha(original)==entry.FixtureSha,id+"file and source hashes");
                Slot710Equal(file,original,id);
                var mine=Sys4NativeLoadPreparation733.Prepare(vfs,file,ini,arity,Budget,Budget);
                var genuine=Sys4NativeLoadPreparation733.Prepare(vfs,original,ini,arity,Budget,Budget);
                Check(mine.RootScriptId==genuine.RootScriptId&&mine.Cutoff==genuine.Cutoff&&mine.SavedMode834==genuine.SavedMode834&&mine.SavedDays834==genuine.SavedDays834&&
                    mine.Sources.Select(s=>s.Sha256).SequenceEqual(genuine.Sources.Select(s=>s.Sha256))&&mine.Candidate.NativeSaveCandidateIncomplete712&&
                    mine.Candidate.PendingNativeLoad713!.CurrentPhase==Sys4NativeLoadSequence713.Phase.Callback,id+"loader prepares the same candidate as from the genuine file");
                Check(Sys4CanonicalRestoreModes837.RequireSaved(mine)==entry.Mode,id+"restore mode admitted");
            }
            catch(Exception e){failures.Add(id+e);}
            void Slot710Equal(byte[] a,byte[] b,string name)
            {
                var x=Slot(a).Container;var y=Slot(b).Container;
                Check(x.Payload.Span.SequenceEqual(y.Payload.Span),name+"payload equals the input");
                Check(NativeSaveSections947.Compare(x.Payload.Span,y.Payload.Span).Count==0,name+"independent section comparison");
                Check(x.Trailer.Span.SequenceEqual(y.Trailer.Span),name+"history equals the input");
                Check(Sha(x.Header.Span)==entry.HeaderSha,name+"header equals the submitted header");
            }
        }
        File.WriteAllText(result,JsonSerializer.Serialize(new{process=Environment.ProcessId,checks=checks.Count,failures},Json));
    }
    private static Store.Outcome Wait(Store store,int milliseconds=30000)
    {
        var watch=Stopwatch.StartNew();
        while(true){var x=store.Poll();if(x!=null)return x;if(watch.ElapsedMilliseconds>milliseconds)throw new TimeoutException("949 worker did not finish.");Thread.Sleep(1);}
    }

    // ---- main process ----
    private sealed class Suite(string root,string output)
    {
        private readonly List<string> checks=new(),failures=new();private readonly List<object> faults=new(),kills=new();private readonly Stopwatch watch=Stopwatch.StartNew();
        private Sys4NativeGameAdmission711 admission=null!;private string smallest="",largest="";private int childSerial;
        private void Check(bool ok,string id){lock(checks)(ok?checks:failures).Add(id);}
        private void Refuses(Action action,string id)
        {try{action();}catch(Exception e)when(e is IOException or ArgumentException or InvalidOperationException){Check(true,id);return;}catch(Exception e){Check(false,id+": "+e);return;}Check(false,id+": accepted");}
        private void Section(string name,Action action)
        {double at=watch.Elapsed.TotalSeconds;try{action();}catch(Exception e){failures.Add(name+" aborted: "+e);}Console.WriteLine($"{name}: {watch.Elapsed.TotalSeconds-at:F1}s, checks {checks.Count}, failures {failures.Count}");}
        private Request Make(string fixture,int slot){var x=Parts(root,fixture,admission);return new(slot,x.Packet,x.Header,x.Keys,x.History,x.Thumbnail);}
        private string Folder(string name)=>Path.Combine(output,"Stores",name);
        private static Dictionary<string,string> Hashes(string folder)=>Directory.GetFiles(folder).Where(p=>!p.EndsWith("owner949",StringComparison.Ordinal)).ToDictionary(p=>p,p=>Sha(Read(p)));

        private Process Start(string mode,string childOutput,params string[] rest)
        {
            Directory.CreateDirectory(childOutput);
            var info=new ProcessStartInfo(Environment.ProcessPath!){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,RedirectStandardOutput=true};
            if(!Path.GetFileNameWithoutExtension(Environment.ProcessPath!).Equals("CombatBoundaryProbe",StringComparison.OrdinalIgnoreCase))info.ArgumentList.Add(typeof(NativeSaveStore949Tests).Assembly.Location);
            foreach(var a in new[]{root,childOutput,Mode+mode}.Concat(rest))info.ArgumentList.Add(a);
            return Process.Start(info)!;
        }
        private void Complete(string id,string mode,params string[] rest)
        {
            using var child=Start(mode,Path.Combine(output,"Children",(childSerial++).ToString("000")+mode),rest);
            var error=child.StandardError.ReadToEndAsync();var text=child.StandardOutput.ReadToEndAsync();
            if(!child.WaitForExit(120000)){child.Kill();Check(false,id+": child timed out");return;}
            if(child.ExitCode!=0||error.Result.Length!=0)Check(false,id+": child exit "+child.ExitCode+"\n"+error.Result+text.Result);
        }
        private Inspection Look(string store)
        {
            string file=Path.Combine(output,"Children","inspection-"+childSerial+".json");Complete("inspection of "+Path.GetFileName(store),"-inspect",store,file);
            return JsonSerializer.Deserialize<Inspection>(File.ReadAllText(file))!;
        }
        internal void All()
        {
            admission=Admission(root,output);Entry[] picks=Array.Empty<Entry>();var before=new Dictionary<string,string>();
            Section("fixtures",()=>picks=Pick(before));
            if(picks.Length!=0)
            {
                Section("genuine",()=>Genuine(picks));Section("refusals",Refusals);Section("capture",FromCapture);Section("concurrency",Concurrency);Section("faults",Faults);
                Section("os-faults",OsFaults);Section("kills",Kills);Section("random kills",RandomKills);Section("cost",Cost);
            }
            Section("sources unchanged",()=>{foreach(var p in before)if(Sha(Read(p.Key))!=p.Value)failures.Add("source changed: "+p.Key);Check(before.Count>=331*2,"all source files rehashed: "+before.Count);});
            var report=new{status=failures.Count==0?"PASS949_ISOLATED_SLOT_STORE":"FAIL949",checks=checks.Count,failures,seconds=Math.Round(watch.Elapsed.TotalSeconds,1),fixtures=picks,written,faults,kills,cost,
                scope="Headless .NET8. Packets decoded from genuine saves; no live producer, Unity player, game UI, shared SAVE.DAT/RT.DAT update, power-loss or gameplay-continuation proof."};
            File.WriteAllText(Path.Combine(output,"store949.json"),JsonSerializer.Serialize(report,Json));File.WriteAllLines(Path.Combine(output,"store949-checks.txt"),checks);
            Console.WriteLine($"{report.status} checks={checks.Count} failures={failures.Count} seconds={report.seconds}");
            if(failures.Count!=0)throw new InvalidDataException("Store949:\n"+string.Join("\n",failures));
        }
        private readonly List<object> written=new();private object? cost;

        private Entry[] Pick(Dictionary<string,string> before)
        {
            var vfs=Vfs(root,output);var registered=Sys4CanonicalRegisteredSources.Read(vfs);var arity=Arity(root);var rows=new List<(string Fixture,string Sha,int Payload,int Frames,int Mode,uint Script)>();
            foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
            foreach(string path in Directory.GetFiles(Path.Combine(root,corpus),"*",SearchOption.AllDirectories).OrderBy(p=>p,StringComparer.Ordinal))
            {
                byte[] file=Read(path);string sha=Sha(file);before.Add(path,sha);
                if(!Regex.IsMatch(Path.GetFileName(path),@"\ASAVE\d+\.DAT\z")||Path.GetFileName(Path.GetDirectoryName(path))!="SAVE")continue;
                var slot=Slot(file);if(slot.Frames.Any(f=>!registered.CanPrepareCold(unchecked((int)f.ScriptId))))continue;
                int mode=slot.Integer(0);if(mode==Sys4CanonicalStoryRestoreProfile891.Mode)continue;
                rows.Add((Path.GetRelativePath(root,path).Replace('\\','/'),sha,slot.Container.Payload.Length,slot.Frames.Length,mode,slot.Frames[^1].ScriptId));
            }
            rows=rows.DistinctBy(r=>r.Sha).OrderByDescending(r=>r.Payload).ToList();
            bool Admitted(string fixture)
            {
                string ini=Path.Combine(root,Path.GetDirectoryName(Path.GetDirectoryName(fixture))!,"SYS4REG.INI");
                try{Sys4CanonicalRestoreModes837.RequireSaved(Sys4NativeLoadPreparation733.Prepare(vfs,Read(Path.Combine(root,fixture)),Read(ini),arity,Budget,Budget));return true;}
                catch(Exception e)when(e is NotSupportedException or InvalidDataException or InvalidOperationException or ArgumentException){return false;}
            }
            // Largest and smallest first, then one of each mode/script/frame family in turn, spread over sizes.
            var chosen=new List<(string Fixture,string Sha,int Payload,int Frames,int Mode,uint Script)>();
            void Take(IEnumerable<(string Fixture,string Sha,int Payload,int Frames,int Mode,uint Script)> from){foreach(var r in from)if(!chosen.Contains(r)&&Admitted(r.Fixture)){chosen.Add(r);return;}}
            Take(rows);Take(Enumerable.Reverse(rows));
            var families=rows.GroupBy(r=>(r.Mode,r.Script,r.Frames)).Select(g=>g.ToList()).ToArray();
            for(int turn=0;turn<8&&chosen.Count<12;turn++)foreach(var g in families)if(chosen.Count<12)Take(g.Skip(g.Count*turn/8));
            largest=chosen[0].Fixture;smallest=chosen[1].Fixture;
            Check(chosen.Count==12&&chosen.Select(c=>c.Mode).Distinct().Count()>=3,"12 admitted non-story fixtures, modes "+string.Join(",",chosen.Select(c=>c.Mode).Distinct()));
            Console.WriteLine("candidates "+rows.Count+", families "+families.Length);
            return chosen.Select((c,n)=>new Entry(new[]{0,1,9,10,32,45,99,100,101,150,198,199}[n],c.Fixture,c.Sha,"","",0,c.Payload,c.Frames,c.Mode,Array.Empty<int>(),"")).ToArray();
        }
        private void Genuine(Entry[] picks)
        {
            string folder=Folder("Genuine");var store=Store.OpenIsolatedTest(true,folder);var entries=new List<Entry>();
            foreach(var (pick,n) in picks.Select((p,n)=>(p,n)))
            {
                var x=Parts(root,pick.Fixture,admission);var header=x.Header;var keys=x.Keys;
                if(n%2==1)
                {
                    // Caller-supplied values that differ from the source file.
                    header=new(x.Header.FormatTag,x.Header.GameIdentity,new ushort[]{2027,2,0,28,23,59,(ushort)n,999},(uint)(100000+n));keys=Sys4NativeSaveEncoder947.Keys.FromNativeDraws(0x7fff-n,n,2*n);
                }
                var expected=new byte[0x124];header.Write(expected,x.Packet.Admission==null?0:Sys4NativeSaveEncoder947.EncodePayload(x.Packet).Length+8);
                string thumbnail=Sha(x.Thumbnail);var request=new Request(pick.Slot,x.Packet,header,keys,x.History,x.Thumbnail);
                Check(store.Submit(request)==Store.Admission.Accepted,"accepted "+pick.Fixture);
                Array.Fill(x.History,(byte)0xa5);Array.Fill(x.Thumbnail,(byte)0xa5); //The request must own its bytes.
                var r=Wait(store);
                Check(r.State==Store.State.Saved&&r.Visibility==Store.Visibility.Visible&&r.Reason==Store.Reason.None&&r.LastStep==Store.Step.IntentRemoved&&r.Leftovers.Count==0&&r.Error==null&&r.ThumbnailSha256==thumbnail,
                    "saved "+pick.Fixture+": "+r.State+"/"+r.Reason+" "+r.Error);
                entries.Add(pick with{DataSha=r.DataSha256,ThumbnailSha=r.ThumbnailSha256,DataBytes=r.DataBytes,Listed=Fields(expected),HeaderSha=Sha(expected)});
                written.Add(new{pick.Slot,r.DataBytes,encodeMs=Math.Round(r.EncodeMs,1),writeMs=Math.Round(r.WriteMs,1),verifyMs=Math.Round(r.VerifyMs,1),publishMs=Math.Round(r.PublishMs,1),totalMs=Math.Round(r.TotalMs,1)});
            }
            // Same process, same store: an existing slot is never touched.
            var files=Hashes(folder);store.Submit(Make(smallest,picks[0].Slot));var again=Wait(store);
            Check(again.State==Store.State.Refused&&again.Reason==Store.Reason.SlotExists&&Hashes(folder).OrderBy(p=>p.Key).SequenceEqual(files.OrderBy(p=>p.Key)),"existing slot refused, nothing changed");
            string second=Path.Combine(output,"second.txt");Complete("second process","-second",folder,second);Check(File.ReadAllText(second)=="REFUSED 32","second process cannot write to an open store: "+File.ReadAllText(second));
            Check(store.Close(1000)&&store.Submit(Make(smallest,50))==Store.Admission.Closed,"closed store refuses by name");
            string manifest=Path.Combine(output,"genuine949.json"),result=Path.Combine(output,"genuine949-load.json");
            File.WriteAllText(manifest,JsonSerializer.Serialize(new Manifest(folder,Environment.ProcessId,entries.ToArray()),Json));
            Complete("genuine load","-load",manifest,result);
            using var loaded=JsonDocument.Parse(File.ReadAllText(result));foreach(var f in loaded.RootElement.GetProperty("failures").EnumerateArray())failures.Add("separate process: "+f.GetString());
            for(int n=loaded.RootElement.GetProperty("checks").GetInt32();n>0;n--)checks.Add("separate-process loader check "+n);
        }
        [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]private static extern uint GetShortPathNameW(string path,StringBuilder text,uint length);
        private void Refusals()
        {
            string folder=Folder("Refusals");
            Refuses(()=>Store.OpenIsolatedTest(false,folder),"test root without opt-in");Refuses(()=>Store.OpenWorkspace(false,"a"),"workspace root without opt-in");
            Check(!Directory.Exists(folder)&&!Directory.Exists(TitleAssetResolver.WorkspaceRoot),"refusals create nothing");
            string saves=Path.Combine(TitleAssetResolver.WorkspaceRoot,"Ported Game","Saves");Directory.CreateDirectory(saves);
            foreach(string bad in new[]{"relative","",@"\\localhost\share\x",@"\\?\"+folder,folder+@"\..\Other",folder.Replace('\\','/'),Path.Combine(saves,"DevelopmentSlots949","x"),Path.Combine(saves,"SAVE"),Path.Combine(saves,"..","Original Game"),
                Path.Combine(TitleAssetResolver.WorkspaceRoot,"Ported Game"),Path.Combine(output,"Eushully","SAVE"),Path.Combine(output,"Original Save Games","SAVE"),Path.Combine(output,"Original Translated Game"),Path.Combine(output,"Original Game"),Path.Combine(output,"NativeImport710","InputsA","SAVE")})
                Refuses(()=>Store.OpenIsolatedTest(true,bad),"root refused: "+Path.GetFileName(bad));
            foreach(string bad in new[]{"..","a/b",@"a\b","a:b","","a.b"})Refuses(()=>Store.OpenWorkspace(true,bad),"profile name refused: "+bad);
            Check(Directory.GetFileSystemEntries(saves).Length==0&&!Directory.Exists(Path.Combine(output,"Eushully"))&&!Directory.Exists(Path.Combine(output,"Original Save Games")),"refused roots stay untouched");
            var workspace=Store.OpenWorkspace(true,"test");Check(workspace.DirectoryPath==Path.Combine(saves,"DevelopmentSlots949","profile-test"),"workspace profile path");
            workspace.Submit(Make(smallest,3));Check(Wait(workspace).State==Store.State.Saved,"workspace profile saves");
            Refuses(()=>Store.OpenWorkspace(true,"test"),"second store on an open root");workspace.Close(1000);
            workspace=Store.OpenWorkspace(true,"test");Check(File.Exists(Path.Combine(workspace.DirectoryPath,"SAVE03.DAT")),"own root reopens");workspace.Close(1000);

            string real=Path.Combine(output,"JunctionTarget"),link=Path.Combine(output,"Junction");Directory.CreateDirectory(real);
            using(var p=Process.Start(new ProcessStartInfo("cmd.exe",$"/c mklink /J \"{link}\" \"{real}\""){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true})!)p.WaitForExit(10000);
            Check((File.GetAttributes(link)&FileAttributes.ReparsePoint)!=0,"junction exists");
            Refuses(()=>Store.OpenIsolatedTest(true,link),"junction root");Refuses(()=>Store.OpenIsolatedTest(true,Path.Combine(link,"inner")),"root below a junction");
            Check(Directory.GetFileSystemEntries(real).Length==0,"junction target untouched");Directory.Delete(link);
            string longName=Path.Combine(output,"LongFolderNameForShortPath");Directory.CreateDirectory(longName);var text=new StringBuilder(1024);GetShortPathNameW(longName,text,1024);
            bool shortNames=text.Length!=0&&!text.ToString().Equals(longName,StringComparison.OrdinalIgnoreCase);
            if(shortNames)Refuses(()=>Store.OpenIsolatedTest(true,text.ToString()),"8.3 alias");else Console.WriteLine("SKIPPED 8.3 alias: volume has no short names");

            string foreign=Path.Combine(output,"Foreign");Directory.CreateDirectory(foreign);File.WriteAllText(Path.Combine(foreign,"SAVE00.DAT"),"x");
            Refuses(()=>Store.OpenIsolatedTest(true,foreign),"folder without the owner file");Check(Directory.GetFiles(foreign).Length==1,"foreign folder untouched");
            File.WriteAllText(Path.Combine(foreign,"owner949"),"KMDEV");Refuses(()=>Store.OpenIsolatedTest(true,foreign),"cut-off owner file beside other files");
            File.WriteAllText(Path.Combine(foreign,"owner949"),"KMDEVSLOTS949-2");Refuses(()=>Store.OpenIsolatedTest(true,foreign),"other owner version");
            Check(File.ReadAllText(Path.Combine(foreign,"owner949"))=="KMDEVSLOTS949-2","unknown owner file untouched");
            string torn=Path.Combine(output,"Torn");Directory.CreateDirectory(torn);File.WriteAllText(Path.Combine(torn,"owner949"),"KMDEV");var repaired=Store.OpenIsolatedTest(true,torn);repaired.Close(0);
            Check(File.ReadAllText(Path.Combine(torn,"owner949"))=="KMDEVSLOTS949-1","cut-off owner file alone is completed");

            var store=Store.OpenIsolatedTest(true,folder);var x=Parts(root,smallest,admission);
            foreach(int slot in new[]{-1,200,205,209,210,int.MaxValue,int.MinValue})Check(store.Submit(new Request(slot,x.Packet,x.Header,x.Keys,x.History,x.Thumbnail))==Store.Admission.ReservedSlot,"reserved slot "+slot);
            void Refused(Request request,Store.Reason reason,string id)
            {store.Submit(request);var r=Wait(store);Check(r.State==Store.State.Refused&&r.Reason==reason&&r.Visibility==Store.Visibility.Hidden&&r.Leftovers.Count==0,id+": "+r.State+"/"+r.Reason+" "+r.Error);}
            Refused(new(1,x.Packet,x.Header,x.Keys,default,x.Thumbnail),Store.Reason.InvalidHistory,"missing history");
            Refused(new(1,x.Packet,x.Header,x.Keys,x.History.AsSpan(0,x.History.Length-1),x.Thumbnail),Store.Reason.InvalidHistory,"cut-off history");
            Refused(new(1,x.Packet,x.Header,x.Keys,new byte[x.History.Length],x.Thumbnail),Store.Reason.InvalidHistory,"history without a size header");
            Refused(new(1,x.Packet,x.Header,x.Keys,x.History,default),Store.Reason.InvalidThumbnail,"no thumbnail");
            Refused(new(1,x.Packet,x.Header,x.Keys,x.History,x.Thumbnail.AsSpan(0,x.Thumbnail.Length-1)),Store.Reason.InvalidThumbnail,"cut-off thumbnail");
            Refused(new(1,x.Packet,x.Header,x.Keys,x.History,new byte[x.Thumbnail.Length]),Store.Reason.InvalidThumbnail,"thumbnail without a header");
            Refused(new(1,x.Packet,x.Header,default,x.History,x.Thumbnail),Store.Reason.PacketRefused,"missing keys");
            Refused(new(1,Sys4NativeSavePacket947.FromSlot(Slot(Read(Path.Combine(root,smallest)))),x.Header,x.Keys,x.History,x.Thumbnail),Store.Reason.PacketRefused,"packet without admission");
            Refused(new(1,x.Packet,new(x.Header.FormatTag,new byte[]{65},x.Header.LocalTime,1),x.Keys,x.History,x.Thumbnail),Store.Reason.PacketRefused,"other game identity");
            Refuses(()=>new Request(1,null!,x.Header,x.Keys,x.History,x.Thumbnail),"missing packet");Refuses(()=>new Request(1,x.Packet,null!,x.Keys,x.History,x.Thumbnail),"missing header");
            Refused(new(1,x.Packet,x.Header,x.Keys,new byte[]{0,0,0,0,0,0,0,0,1,0,0,0,0},x.Thumbnail),Store.Reason.InvalidHistory,"history that expands to nothing");
            File.WriteAllText(Path.Combine(folder,"SAVE01.STH"),"x");Refused(Make(smallest,1),Store.Reason.ThumbnailExists,"foreign thumbnail");
            File.WriteAllText(Path.Combine(folder,"SAVE02.DAT"),"x");Refused(Make(smallest,2),Store.Reason.SlotExists,"foreign slot file");
            Directory.CreateDirectory(Path.Combine(folder,"SAVE04.DAT"));Refused(Make(smallest,4),Store.Reason.SlotExists,"folder with a slot name");
            Check(File.ReadAllText(Path.Combine(folder,"SAVE01.STH"))=="x"&&File.ReadAllText(Path.Combine(folder,"SAVE02.DAT"))=="x"&&Directory.GetFiles(folder).Length==3,"refused files untouched, no temporary files");
            store.Close(1000);
        }
        // The 948 output type, filled from a genuine save. This proves the interface;
        // the live producer is tested by --shared-live952.
        private void FromCapture()
        {
            string folder=Folder("Capture");var store=Store.OpenIsolatedTest(true,folder);var x=Parts(root,smallest,admission);
            const uint Before=0x12345678;uint after=Before;int[] draws={Capture.Draw(ref after),Capture.Draw(ref after),Capture.Draw(ref after)};
            string?[] Status(params Field[] refused){var s=new string?[Capture.FieldCount];foreach(var f in refused)s[(int)f]="test";return s;}
            ushort[] time=x.Header.LocalTime.ToArray();
            Capture New(params Field[] refused)=>new(Status(refused),x.Packet,null,x.Header.GameIdentity,Before,after,draws,time,x.Header.PlaySeconds,x.History,Array.IndexOf(refused,Field.HeaderFormatTag)<0?x.Header.FormatTag:null);
            string? Named(Func<Request> make){try{make();return null;}catch(Sys4NativeSaveRefusal947 e){return e.Message;}}
            void Names(Func<Request> make,string text){string? m=Named(make);Check(m!=null&&m.Contains(text),"capture refusal '"+text+"': "+m);}
            foreach(Field f in Enum.GetValues<Field>())Names(()=>Request.FromCapture(1,New(f),x.Thumbnail),f+" UNPROVED");
            // Changed contract (952): the shared draws are taken after the numbered file is
            // written, so they moved to the shared files; see Order952 for their checks.
            Check(Directory.GetFiles(folder).Length==1,"refused captures reach no file");
            var request=Request.FromCapture(1,New(),x.Thumbnail);
            Check(request.RandomAfter952==after&&store.Submit(request)==Store.Admission.Accepted,"capture accepted");var r=Wait(store);
            Check(r.State==Store.State.Saved,"capture saved: "+r.State+"/"+r.Reason+" "+r.Error);
            byte[] file=Read(r.DataPath);var written=Slot(file).Container;var header=new byte[0x124];x.Header.Write(header,Sys4NativeSaveEncoder947.EncodePayload(x.Packet).Length+8);
            Check(written.Header.Span.SequenceEqual(header)&&written.Trailer.Span.SequenceEqual(x.History)&&written.Payload.Span.SequenceEqual(Sys4NativeSaveEncoder947.EncodePayload(x.Packet)),"capture values reach the file");
            Check(U(file,0x130)==((uint)draws[0]<<16)+(uint)draws[1]&&(ushort)U(file,0x134)==(ushort)(draws[2]|1),"numbered-file draws are the first three");
            store.Close(1000);
        }
        private void Concurrency()
        {
            var hold=new ManualResetEventSlim();var store=Store.OpenIsolatedTest(true,Folder("Concurrency"),(step,_)=>{if(step==Store.Step.Started)hold.Wait();});
            var requests=Enumerable.Range(0,16).Select(n=>Make(smallest,n)).ToArray();var answers=new Store.Admission[16];using var start=new Barrier(16);
            var threads=requests.Select((r,n)=>new Thread(()=>{start.SignalAndWait();answers[n]=store.Submit(r);})).ToArray();foreach(var t in threads)t.Start();foreach(var t in threads)t.Join();
            Check(answers.Count(a=>a==Store.Admission.Accepted)==1&&answers.Count(a=>a==Store.Admission.Busy)==15,"one of 16 concurrent requests accepted: "+string.Join(",",answers));
            Check(store.Poll()==null,"no result while running");Refuses(()=>store.Recover(),"recovery during a save");hold.Set();
            var watch=Stopwatch.StartNew();while(store.Submit(requests[0])==Store.Admission.Busy&&watch.ElapsedMilliseconds<30000)Thread.Sleep(1);
            Check(store.Submit(requests[0])==Store.Admission.ResultNotCollected,"uncollected result refused by name");
            var first=store.Poll();Check(first?.State==Store.State.Saved&&store.Poll()==null,"result delivered exactly once");
            Check(Directory.GetFiles(store.DirectoryPath,"SAVE*").Length==2,"only the accepted request wrote files");
            store.Submit(Make(smallest,20));Check(Wait(store).State==Store.State.Saved,"next save accepted after polling");store.Close(1000);

            // Shutdown while the worker is inside a step, then while it is free to stop.
            var parked=new ManualResetEventSlim();var release=new ManualResetEventSlim();string folder=Folder("Shutdown");
            store=Store.OpenIsolatedTest(true,folder,(step,_)=>{if(step!=Store.Step.DataChunk||release.IsSet)return;parked.Set();release.Wait();});
            store.Submit(Make(smallest,0));parked.Wait(30000);Check(!store.Close(20),"shutdown reports a worker that has not stopped");
            Refuses(()=>Store.OpenIsolatedTest(true,folder),"root stays locked while the worker runs");
            release.Set();Check(store.Close(30000),"shutdown completes");var stopped=store.Poll();
            Check(stopped?.State==Store.State.Cancelled&&stopped.Leftovers.Count==0&&Directory.GetFiles(folder).Length==1,"shutdown cancelled the save and left nothing");
        }
        private void Faults()
        {
            foreach(var step in Enum.GetValues<Store.Step>())foreach(string kind in new[]{"io","code","cancel"})
            {
                string id=kind+" at "+step,folder=Folder("Fault-"+kind+"-"+step);bool armed=false;Store store=null!;
                store=Store.OpenIsolatedTest(true,folder,(at,_)=>
                {
                    if(!armed||at!=step)return;armed=false;
                    if(kind=="cancel")store.Cancel();else if(kind=="io")throw new IOException("Injected949");else throw new InvalidCastException("Injected949");
                });
                store.Submit(Make(smallest,0));Check(Wait(store).State==Store.State.Saved,id+": earlier slot");var before=Hashes(folder);
                armed=true;store.Submit(Make(smallest,1));var r=Wait(store);bool published=step>=Store.Step.DataPublished;
                var expected=kind=="cancel"?(step<=Store.Step.BeforeThumbnailPublish?Store.State.Cancelled:Store.State.Saved):!published?Store.State.Failed:step==Store.Step.DataPublished?Store.State.SavedUnverified:Store.State.Saved;
                bool visible=File.Exists(Path.Combine(folder,"SAVE01.DAT"));
                Check(r.State==expected&&visible==(r.Visibility==Store.Visibility.Visible)&&visible==(kind=="cancel"?step>Store.Step.BeforeThumbnailPublish:published),id+": "+r.State+"/"+r.Visibility+"/"+r.Reason+" "+r.Error);
                Check(before.All(p=>Sha(Read(p.Key))==p.Value),id+": earlier files unchanged");
                if(!visible)Check(r.Leftovers.Count==0&&Hashes(folder).Count==2,id+": nothing left behind");
                bool leftIntent=r.Leftovers.Count==1&&r.Leftovers[0].EndsWith(".intent949",StringComparison.Ordinal);
                Check(r.Leftovers.Count==0||leftIntent,id+": only an intent may remain");
                var recovered=store.Recover();Check(leftIntent==(recovered.Count==1&&recovered[0].Action==Store.RecoveryAction.CompletedEarlier),id+": recovery "+string.Join(",",recovered.Select(x=>x.Action)));
                store.Submit(Make(smallest,1));var retry=Wait(store);Check(visible?retry.Reason==Store.Reason.SlotExists:retry.State==Store.State.Saved,id+": retry "+retry.State+"/"+retry.Reason);
                faults.Add(new{fault=kind,step=step.ToString(),state=r.State.ToString(),visibility=r.Visibility.ToString(),reason=r.Reason.ToString(),leftovers=r.Leftovers.Count,recovery=recovered.Select(x=>x.Action.ToString()).ToArray(),retry=retry.State+"/"+retry.Reason});
                store.Close(1000);
            }
        }
        // Faults produced by Windows itself, or by another program holding a file.
        private void OsFaults()
        {
            FileStream? held=null;
            void Case(string id,Store.Step step,Action<string,string> disturb,Store.State state,Store.Reason reason,bool visible,Store.RecoveryAction[] recovery,bool retryWorks=true)
            {
                string folder=Folder("Os-"+id);bool armed=false;
                var store=Store.OpenIsolatedTest(true,folder,(at,path)=>{if(armed&&at==step){armed=false;disturb(folder,path);}});
                store.Submit(Make(smallest,0));Wait(store);var before=Hashes(folder);armed=true;store.Submit(Make(smallest,1));var r=Wait(store);
                Check(r.State==state&&r.Reason==reason&&(r.Visibility==Store.Visibility.Visible)==visible,id+": "+r.State+"/"+r.Visibility+"/"+r.Reason+" "+r.Error);
                Check(before.All(p=>Sha(Read(p.Key))==p.Value),id+": earlier files unchanged");
                bool blocked=r.Leftovers.Count!=0;
                if(blocked){store.Submit(Make(smallest,1));var early=Wait(store);Check(early.Reason is Store.Reason.UnfinishedEarlierSave or Store.Reason.SlotExists,id+": unfinished save blocks its slot: "+early.Reason);}
                held?.Dispose();held=null;var done=store.Recover().Select(x=>x.Action).ToArray();Check(done.SequenceEqual(recovery),id+": recovery "+string.Join(",",done));
                store.Submit(Make(smallest,1));var retry=Wait(store);Check((retry.State==Store.State.Saved)==retryWorks,id+": retry "+retry.State+"/"+retry.Reason);
                faults.Add(new{fault=id,step=step.ToString(),state=r.State.ToString(),visibility=r.Visibility.ToString(),reason=r.Reason.ToString(),leftovers=r.Leftovers.Count,recovery=done.Select(x=>x.ToString()).ToArray(),retry=retry.State+"/"+retry.Reason});
                store.Close(1000);
            }
            var none=Array.Empty<Store.RecoveryAction>();var back=new[]{Store.RecoveryAction.RolledBack};
            void Hold(string path)=>held=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.None);
            void Flip(string path){using var f=new FileStream(path,FileMode.Open,FileAccess.ReadWrite,FileShare.ReadWrite);f.Position=f.Length/2;int b=f.ReadByte();f.Position--;f.WriteByte((byte)(b^1));}
            // A genuine ERROR_DISK_FULL: Windows refuses to extend a scratch file beyond the free space.
            Case("disk-full",Store.Step.DataChunk,(folder,_)=>{using var f=new FileStream(Path.Combine(output,"huge.tmp"),FileMode.Create,FileAccess.Write,FileShare.None,1,FileOptions.DeleteOnClose);f.SetLength(10L<<40);},Store.State.Failed,Store.Reason.DiskFull,false,none);
            Case("locked-data-temporary",Store.Step.BeforeDataPublish,(_,path)=>Hold(path),Store.State.Failed,Store.Reason.Locked,false,back);
            Case("locked-thumbnail-temporary",Store.Step.BeforeThumbnailPublish,(_,path)=>Hold(path),Store.State.Failed,Store.Reason.Locked,false,back);
            Case("slot-appears",Store.Step.BeforeDataPublish,(folder,_)=>File.WriteAllText(Path.Combine(folder,"SAVE01.DAT"),"x"),Store.State.Failed,Store.Reason.TargetAppeared,false,none,false);
            Case("thumbnail-appears",Store.Step.BeforeThumbnailPublish,(folder,_)=>File.WriteAllText(Path.Combine(folder,"SAVE01.STH"),"x"),Store.State.Failed,Store.Reason.TargetAppeared,false,none,false);
            Case("temporary-data-damaged",Store.Step.DataFlushed,(_,path)=>Flip(path),Store.State.Failed,Store.Reason.ReadBackDiffers,false,none);
            // The history is the end of the DAT. Native ignores a failed history write.
            Case("history-byte-damaged",Store.Step.DataFlushed,(_,path)=>{using var f=new FileStream(path,FileMode.Open,FileAccess.ReadWrite,FileShare.ReadWrite);f.Position=f.Length-1;int b=f.ReadByte();f.Position--;f.WriteByte((byte)(b^1));},Store.State.Failed,Store.Reason.ReadBackDiffers,false,none);
            Case("history-cut-off",Store.Step.DataFlushed,(_,path)=>{using var f=new FileStream(path,FileMode.Open,FileAccess.ReadWrite,FileShare.ReadWrite);f.SetLength(f.Length-1);},Store.State.Failed,Store.Reason.ReadBackDiffers,false,none);
            Case("published-data-damaged",Store.Step.DataPublished,(_,path)=>Flip(path),Store.State.Failed,Store.Reason.PublishedFileDiffers,false,none);
            Case("reader-holds-published-slot",Store.Step.DataPublished,(_,path)=>Hold(path),Store.State.SavedUnverified,Store.Reason.Locked,true,new[]{Store.RecoveryAction.CompletedEarlier},false);

            // Conflict: a thumbnail that no intent can claim is reported and kept.
            string conflict=Folder("Conflict");Store.OpenIsolatedTest(true,conflict).Close(0);string stray=Path.Combine(conflict,"SAVE07.DAT."+new string('a',32)+".partial949");File.WriteAllText(stray,"x");File.WriteAllText(Path.Combine(conflict,"SAVE07.STH"),"y");
            var last=Store.OpenIsolatedTest(true,conflict);var action=last.Recover();Check(action.Count==1&&action[0].Action==Store.RecoveryAction.Conflict&&File.Exists(stray)&&File.ReadAllText(Path.Combine(conflict,"SAVE07.STH"))=="y","unclaimed thumbnail is a reported conflict");last.Close(0);
        }
        private bool Parked(Process child,string folder)
        {string marker=Path.Combine(folder,"parked.txt");var watch=Stopwatch.StartNew();while(watch.ElapsedMilliseconds<60000){if(File.Exists(marker))return true;if(child.HasExited)return false;Thread.Sleep(5);}return false;}
        private (string Data,string Thumbnail) Seed(string folder)
        {var store=Store.OpenIsolatedTest(true,folder);store.Submit(Make(smallest,0));var r=Wait(store);Check(r.State==Store.State.Saved,"seed slot");store.Close(1000);return(r.DataSha256,r.ThumbnailSha256);}
        private void Kills()
        {
            foreach(var step in Enum.GetValues<Store.Step>())
            {
                string id="kill at "+step,folder=Folder("Kill-"+step),work=Path.Combine(output,"Children","kill-"+step);var seed=Seed(folder);var before=Hashes(folder);
                using(var child=Start("-write",work,folder,smallest,"1",step.ToString()))
                {bool parked=Parked(child,work);Check(parked,id+": child reached the step"+(parked?"":" "+child.StandardError.ReadToEnd()));if(!child.HasExited){child.Kill();child.WaitForExit(10000);}}
                var seen=Look(folder);bool visible=seen.Visible.Any(v=>v.Slot==1),published=step>=Store.Step.DataPublished;
                Check(before.All(p=>Sha(Read(p.Key))==p.Value)&&seen.Visible.Any(v=>v is{Slot:0,Status:0,Complete:true}&&v.DataSha==seed.Data&&v.ThumbnailSha==seed.Thumbnail),id+": earlier slot unchanged in a fresh process");
                Check(visible==published&&seen.Visible.All(v=>v.Status==0&&v.Complete&&v.DataSha==seed.Data&&v.ThumbnailSha==seed.Thumbnail),id+": only complete slots are listed");
                Check(seen.OtherFiles.All(n=>n=="owner949"||n.EndsWith(".partial949",StringComparison.Ordinal)||n.EndsWith(".intent949",StringComparison.Ordinal)),id+": leftovers are recognisable: "+string.Join(",",seen.OtherFiles));
                string recover=Path.Combine(output,"Children","recover-"+step);
                using(var child=Start("-write",recover,folder,smallest,"1","Recover"))if(!child.WaitForExit(60000)){child.Kill();Check(false,id+": recovery timed out");}
                using var result=JsonDocument.Parse(File.ReadAllText(Path.Combine(recover,"recovered.json")));var text=result.RootElement;string retry=text.GetProperty("state").GetString()+"/"+text.GetProperty("reason").GetString();
                var after=Look(folder);Check(retry==(published?"Refused/SlotExists":"Saved/None")&&after.Visible.Length==2&&after.Visible.All(v=>v.Complete&&v.DataSha==seed.Data&&v.ThumbnailSha==seed.Thumbnail)&&after.OtherFiles.SequenceEqual(new[]{"owner949"}),id+": recovered and saved again: "+retry);
                kills.Add(new{step=step.ToString(),visible,leftovers=seen.OtherFiles.Length-1,orphanThumbnail=!visible&&File.Exists(Path.Combine(folder,"SAVE01.STH"))&&step>=Store.Step.ThumbnailPublished,recovery=text.GetProperty("actions").EnumerateArray().Select(a=>a.GetString()).ToArray(),retry});
            }
        }
        private void RandomKills()
        {
            var random=new Random(949);int slots=0,interrupted=0;
            for(int n=0;n<16;n++)
            {
                string id="random kill "+n,folder=Folder("Random-"+n),work=Path.Combine(output,"Children","random-"+n);var seed=Seed(folder);int delay=random.Next(100,900);
                using(var child=Start("-loop",work,folder,smallest)){bool parked=Parked(child,work);Check(parked,id+": child running");Thread.Sleep(delay);if(!child.HasExited){child.Kill();child.WaitForExit(10000);}}
                var seen=Look(folder);slots+=seen.Visible.Length-1;if(seen.OtherFiles.Length>1)interrupted++;
                Check(seen.Visible.Length>=1&&seen.Visible.Select((v,k)=>v.Slot==k).All(x=>x)&&seen.Visible.All(v=>v.Status==0&&v.Complete&&v.DataSha==seed.Data&&v.ThumbnailSha==seed.Thumbnail),id+" after "+delay+" ms: every listed slot is complete");
                var store=Store.OpenIsolatedTest(true,folder);var actions=store.Recover();Check(actions.All(a=>a.Action!=Store.RecoveryAction.Conflict)&&Directory.GetFiles(folder).Length==1+2*seen.Visible.Length,id+": recovery leaves only complete slots");store.Close(0);
            }
            kills.Add(new{random=16,completedSlots=slots,interruptedSaves=interrupted});
        }
        private void Cost()
        {
            var store=Store.OpenIsolatedTest(true,Folder("Cost"));var x=Parts(root,largest,admission);const int Rounds=24;
            double Ms(long from)=>Stopwatch.GetElapsedTime(from).TotalMilliseconds;
            var build=new List<double>();var submit=new List<double>();var poll=new List<double>();var gap=new List<double>();var total=new List<double>();var idle=new List<double>();
            // The caller spins like a frame loop. The longest gap between two turns also shows pauses
            // that the worker causes elsewhere, such as garbage collection.
            double Spin(Func<bool> done){double worst=0;long last=Stopwatch.GetTimestamp();while(true){bool end=done();long now=Stopwatch.GetTimestamp();worst=Math.Max(worst,Stopwatch.GetElapsedTime(last,now).TotalMilliseconds);last=now;if(end)return worst;}}
            int collections=GC.CollectionCount(2);
            for(int n=0;n<Rounds;n++)
            {
                long start=Stopwatch.GetTimestamp();idle.Add(Spin(()=>Ms(start)>400));
                long at=Stopwatch.GetTimestamp();var request=new Request(n,x.Packet,x.Header,x.Keys,x.History,x.Thumbnail);build.Add(Ms(at));
                at=Stopwatch.GetTimestamp();var accepted=store.Submit(request);submit.Add(Ms(at));Check(accepted==Store.Admission.Accepted,"cost round accepted");
                Store.Outcome? result=null;double worst=0;gap.Add(Spin(()=>{long t=Stopwatch.GetTimestamp();result=store.Poll();worst=Math.Max(worst,Ms(t));return result!=null;}));
                poll.Add(worst);total.Add(result!.TotalMs);Check(result.State==Store.State.Saved,"cost round saved: "+result.State+"/"+result.Reason);
            }
            object Stat(List<double> v){var s=v.Order().ToArray();return new{median=Math.Round(s[s.Length/2],3),max=Math.Round(s[^1],3)};}
            Check(build.Zip(submit,(a,b)=>a+b).Max()<16.67&&poll.Max()<16.67,"calling thread stays below 16.67 ms");
            cost=new{rounds=Rounds,fixture=largest,requestCopyMs=Stat(build),submitMs=Stat(submit),worstPollPerRoundMs=Stat(poll),longestLoopGapWhileSavingMs=Stat(gap),longestLoopGapIdleMs=Stat(idle),workerTotalMs=Stat(total),generation2Collections=GC.CollectionCount(2)-collections,host=".NET "+Environment.Version+"; not Unity Mono"};
            Console.WriteLine(JsonSerializer.Serialize(cost));store.Close(1000);
        }
    }
}
