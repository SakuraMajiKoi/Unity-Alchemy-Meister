using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;
using Request=Kamidori.Runtime.Sys4NativeSaveRequest949;
using Shared=Kamidori.Scripting.Sys4NativeSharedDraws954;
using Files=Kamidori.Scripting.Sys4NativeSharedFiles952;
using Origin=Kamidori.Scripting.Sys4NativeSharedOrigin952;
using S=NativeSharedSave952Tests;

// Complete saves: slot files plus shared SAVE.DAT and RT.DAT. Content comes from
// one genuine pair of shared files; state N adds N counted synthetic changes.
// Reports hold file names, hashes, counts and state numbers only.
internal static partial class NativeSaveStore949Tests
{
    private const string Mode952="--shared-store952",Slot952="Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE32.DAT";
    private const uint Counter952=0x00f95200;              //Synthetic address, absent from the genuine maps.
    private sealed record Disk952(string Shared,string SharedBackup,string ReadText,string ReadTextBackup,int[] Slots,bool SlotsComplete,int State,string[] Other);
    private static Sys4NativeSharedCatalog952? catalog952;private static KeyValuePair<uint,int>[] integers952=null!;private static KeyValuePair<uint,byte[]>[] strings952=null!;private static Sys4NativeReadTextPacket952.Record[] marks952=null!;
    private static byte[] identity952=null!;

    private static void Load952(string root)
    {
        if(catalog952!=null)return;
        byte[] shared=Read(Path.Combine(root,S.Corpora[0],"SAVE.DAT")),text=Read(Path.Combine(root,S.Corpora[0],"RT.DAT"));identity952=shared.AsSpan(8,0x100).ToArray();
        integers952=S.Integers(shared);strings952=S.Strings(shared);
        marks952=Sys4NativeReadTextDb.CreateFreshNativeCandidate710(Sys4NativeReadTextFile710.Read(text,identity952)).CopyRecords952();
        if(integers952.Any(p=>p.Key==Counter952))throw new InvalidDataException("Counter address is used.");
        catalog952=S.SharedOf(shared).Catalog;
    }
    private static Files State952(string root,int state,Origin origin,uint? tag=null,bool dropOne=false,Shared? draws=null)
    {
        Load952(root);var ints=integers952.Append(new(Counter952,state)).Concat(Enumerable.Range(1,state).Select(n=>new KeyValuePair<uint,int>(Counter952+(uint)n,-n)));
        if(dropOne)ints=ints.Skip(1);
        var records=marks952.Append(new(0x00f95200,Enumerable.Range(0,64).Select(n=>n<state?1u:0u).ToArray(),0)).ToArray();
        var packet=Sys4NativeSharedPacket952.FromLive(catalog952!,new Sys4NativeCatalogKey952(0xffef,0xffd9,257),ints.ToArray(),strings952.ToArray());
        return new(packet,new Sys4NativeSaveHeader947(tag??0x46333334,identity952,S.Time,(uint)(5000+state)),Sys4NativeReadTextPacket952.FromLive(records),origin,draws??TakeShared((uint)state+77));
    }
    private static byte[] ExpectedShared(string root,int state)=>State952(root,state,Origin.AtStart(null,null)).Shared.Encode(new(0x46333334,identity952,S.Time,(uint)(5000+state)),Draws(state));
    private static byte[] ExpectedText(string root,int state)=>State952(root,state,Origin.AtStart(null,null)).ReadText.Encode(0x46333334,identity952);
    private static Sys4NativeSaveEncoder947.Keys Draws(int state){var d=TakeShared((uint)state+77);return Sys4NativeSaveEncoder947.Keys.FromNativeDraws(d.High,d.Low,d.Divisor);}
    private static Request Request952(string root,Sys4NativeGameAdmission711 admission,int slot,int state,Origin origin,string fixture=Slot952)
    {var x=Parts(root,fixture,admission);return new Request(slot,x.Packet,x.Header,x.Keys,x.History,x.Thumbnail).WithSharedFiles952(State952(root,state,origin));}
    // The live form: a complete capture, shared files supplied later, picture made on the worker.
    private static Request Live952(string root,Sys4NativeGameAdmission711 admission,int slot,int state,Origin origin,Func<byte[]> picture)
    {
        var x=Parts(root,Slot952,admission);uint after=1;int[] draws={Sys4NativeSaveCapture948.Draw(ref after),Sys4NativeSaveCapture948.Draw(ref after),Sys4NativeSaveCapture948.Draw(ref after)};
        var capture=new Sys4NativeSaveCapture948(new string?[Sys4NativeSaveCapture948.FieldCount],x.Packet,null,x.Header.GameIdentity,1,(uint)state+77,draws,x.Header.LocalTime.ToArray(),x.Header.PlaySeconds,x.History,x.Header.FormatTag);
        return Request.FromCapture(slot,capture,default).AwaitingSharedFiles952(origin,picture);
    }
    internal static byte[] LiveThumbnail952(string dat)=>BlackThumbnail(dat);
    private static int StateOf(byte[] file)=>Sys4NativeSharedVariables710.Read(Sys4NativeShared710.Read(Sys4NativeSaveContainer710.Read(file,Budget),file.AsSpan(8,0x100))).Integers.TryGetValue(Counter952,out int n)?n:-1;
    private static string Label(Store.Step step,string path)
    {string n=Regex.Replace(Path.GetFileName(path),@"\.[0-9a-f]{32}\.",".");return step+"@"+(n.StartsWith("SAVE",StringComparison.Ordinal)||n.StartsWith("RT",StringComparison.Ordinal)?n:"root");}

    internal static void Run952(string[] args)
    {
        string root=args[0],output=Path.GetFullPath(args[1]);Directory.CreateDirectory(output);TitleAssetResolver.WorkspaceRoot=Path.Combine(output,"StandInWorkspace");
        if(args[2].StartsWith(Mode952+":",StringComparison.Ordinal))new Suite952(root,output).All(args[2][(Mode952.Length+1)..]);
        else if(args[2]==Mode952+"-write")Write952(root,output,args[3],args[4]);
        else if(args[2]==Mode952+"-recover"){var store=Store.OpenIsolatedTest(true,args[3]);File.WriteAllText(args[4],JsonSerializer.Serialize(store.Recover().Select(r=>r.Action.ToString()).ToArray()));store.Close(0);}
        else if(args[2]==Mode952+"-look")File.WriteAllText(args[4],JsonSerializer.Serialize(Look952(root,output,args[3])));
        else if(args[2]==Mode952+"-load")Load952(root,output,args[3],int.Parse(args[4]),args[5]);
        else if(args[2]==Mode952+"-loop")Loop952(root,output,args[3]);
        else throw new ArgumentException("Unknown952 mode.");
    }
    private static Origin OnDisk(string folder)
    {string? H(string n){string p=Path.Combine(folder,n);return File.Exists(p)?Sha(Read(p)):null;}return Origin.AtStart(H("SAVE.DAT"),H("RT.DAT"));}
    // Third save on a folder that already has two: state2, slot2.
    private static void Write952(string root,string output,string folder,string park)
    {
        string marker=Path.Combine(output,"parked.txt");var request=Request952(root,Admission(root,output),2,2,OnDisk(folder));
        var store=Store.OpenIsolatedTest(true,folder,(step,path)=>{if(Label(step,path)!=park)return;File.WriteAllText(marker+".new","x");File.Move(marker+".new",marker);Thread.Sleep(Timeout.Infinite);});
        store.Submit(request);Wait(store,60000);
    }
    private static void Loop952(string root,string output,string folder)
    {
        var admission=Admission(root,output);var origin=OnDisk(folder);var requests=Enumerable.Range(2,30).Select(n=>(Slot:n,State:n)).ToArray();
        var store=Store.OpenIsolatedTest(true,folder);File.WriteAllText(Path.Combine(output,"parked.txt"),"loop");
        foreach(var (slot,state) in requests)
        {
            store.Submit(Request952(root,admission,slot,state,origin));var r=Wait(store,60000);if(r.State!=Store.State.Saved)throw new InvalidDataException("loop: "+r.State+"/"+r.Reason+" "+r.Error);
            origin=Origin.AfterSave(r.SharedSha256,r.ReadTextSha256);
        }
    }
    // A fresh process describes the folder with the existing readers only.
    private static Disk952 Look952(string root,string output,string folder)
    {
        var seen=Inspect(root,output,folder);string H(string n){string p=Path.Combine(folder,n);return File.Exists(p)?Sha(Read(p)):"-";}
        byte[] file=Read(Path.Combine(folder,"SAVE.DAT")),text=Read(Path.Combine(folder,"RT.DAT"));int state=StateOf(file);
        var db=Sys4NativeReadTextDb.CreateFreshNativeCandidate710(Sys4NativeReadTextFile710.Read(text,file.AsSpan(8,0x100)));if(db.ScriptCount==0)throw new InvalidDataException("no read-text records");
        return new(H("SAVE.DAT"),H("SAVE.BAK"),H("RT.DAT"),H("RT.BAK"),seen.Visible.Select(v=>v.Slot).ToArray(),seen.Visible.All(v=>v.Status==0&&v.Complete),state,seen.OtherFiles.Where(n=>n is not("SAVE.DAT" or "SAVE.BAK" or "RT.DAT" or "RT.BAK" or "owner949")).ToArray());
    }
    // Restart: list and prepare the slot, bind the shared maps, run1A3, read the marks.
    private static void Load952(string root,string output,string folder,int state,string result)
    {
        var failures=new List<string>();int checks=0;void Check(bool ok,string id){checks++;if(!ok)failures.Add(id);}
        var admission=Admission(root,output);var identity=admission.GameIdentity.ToArray();byte[] file=Read(Path.Combine(folder,"SAVE.DAT")),text=Read(Path.Combine(folder,"RT.DAT"));
        var listing=new Sys4NativeSaveMetadataListing734(folder,admission);var vfs=Vfs(root,output);byte[] ini=Read(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI"));
        for(int slot=0;slot<=state;slot++)
        {
            Check(listing.ReadSlotMetadata(slot).Status==0,"slot "+slot+" listed");
            var prepared=Sys4NativeLoadPreparation733.Prepare(vfs,Read(Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(slot))),ini,Arity(root),Budget,Budget);
            Check(prepared.Candidate.NativeSaveCandidateIncomplete712,"slot "+slot+" prepared");
        }
        Check(listing.ReadSlotMetadata(state+1).Status==1,"next slot absent");
        byte[] expected=ExpectedShared(root,state);Check(S.SameContent(file,expected),"shared content equals the submitted state");
        var startup=Sys4NativeSharedStartup767.Prepare(file,Read(Path.Combine(folder,"SAVE.BAK")),identity,Budget,Budget,Budget);var vm=new Sys4Vm();vm.BindNativeSharedStartup767(startup);
        Check(startup.Source==Sys4NativeSharedStartup767.SelectedSource.Primary&&startup.SourceSha256==Sha(file)&&vm.NativeSharedIntegerCount762==integers952.Length+1+state&&vm.NativeSharedStringCount762==strings952.Length,"startup binding uses the main file");
        var header=Sys4ScriptParser.Parse(vfs.Resolve("HMODE.BIN").ReadAllBytes()).Header;
        foreach(var p in integers952.Where((_,n)=>n%12000==0).Append(new(Counter952,state)).Append(new(Counter952+(uint)state,state==0?0:-state)))
        {
            vm.SetGlobalInteger(p.Key,unchecked(p.Value+1));
            vm.StartRootScript(new Sys4Script(header,new[]{new Sys4Instruction(60,0x1A3,"shared read",new[]{new Sys4Argument(3,p.Key)}),new Sys4Instruction(72,2,"return",Array.Empty<Sys4Argument>())},76),"shared952");
            Check(vm.StepFrame().StopReason==Sys4VmStopReason.Completed&&vm.TryGetGlobalInteger(p.Key,out int value)&&value==p.Value,"1A3 returns the saved value");
        }
        Check(S.SameMarks(Sys4NativeReadTextFile710.Read(ExpectedText(root,state),identity),Sys4NativeReadTextFile710.Read(text,identity)),"read marks equal the submitted state");
        var db=Sys4NativeReadTextDb.CreateFreshNativeCandidate710(Sys4NativeReadTextFile710.Read(text,identity));
        Check(Enumerable.Range(0,64).All(n=>db.Query(0x00f95200,n)==(n<state?1:0))&&marks952.All(r=>db.FlagsFor(unchecked((int)r.ScriptId))!.Select(x=>(uint)x).SequenceEqual(r.Flags)),"read-text database answers every mark");
        File.WriteAllText(result,JsonSerializer.Serialize(new{process=Environment.ProcessId,checks,failures}));
    }

    private sealed class Suite952(string root,string output)
    {
        private readonly S.Checks c=new();private readonly List<object> faults=new(),kills=new();private readonly Stopwatch watch=Stopwatch.StartNew();
        private Sys4NativeGameAdmission711 admission=null!;private string seed="";private int serial,printed;private string[] labels=Array.Empty<string>();private string[] shared=null!,text=null!;private object? cost;
        private void Check(bool ok,string id)=>c.Check(ok,id);
        private void Section(string name,Action action){double at=watch.Elapsed.TotalSeconds;try{action();}catch(Exception e){c.Failures.Add(name+" aborted: "+e);}foreach(var f in c.Failures.Skip(printed))Console.WriteLine("FAILED "+f);printed=c.Failures.Count;Console.WriteLine($"{name}: {watch.Elapsed.TotalSeconds-at:F1}s, checks {c.Count}, failures {c.Failures.Count}");}
        private string Copy(string name){string to=Path.Combine(output,"Stores",name);Directory.CreateDirectory(to);foreach(var f in Directory.GetFiles(seed))File.Copy(f,Path.Combine(to,Path.GetFileName(f)));return to;}
        private static Dictionary<string,string> Hashes(string folder)=>Directory.GetFiles(folder).Where(p=>!p.EndsWith("owner949",StringComparison.Ordinal)).ToDictionary(p=>Path.GetFileName(p)!,p=>Sha(Read(p)));
        private Request Next(string folder,int slot=2,int state=2)=>Request952(root,admission,slot,state,OnDisk(folder));
        private Process Start(string mode,string work,params string[] rest)
        {
            Directory.CreateDirectory(work);var info=new ProcessStartInfo(Environment.ProcessPath!){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,RedirectStandardOutput=true};
            if(!Path.GetFileNameWithoutExtension(Environment.ProcessPath!).Equals("CombatBoundaryProbe",StringComparison.OrdinalIgnoreCase))info.ArgumentList.Add(typeof(NativeSaveStore949Tests).Assembly.Location);
            foreach(var a in new[]{root,work,Mode952+mode}.Concat(rest))info.ArgumentList.Add(a);return Process.Start(info)!;
        }
        private JsonDocument Child(string mode,string folder,params string[] rest)
        {
            string work=Path.Combine(output,"Children",(serial++).ToString("000")+mode),file=Path.Combine(work,"result.json");using var child=Start(mode,work,new[]{folder}.Concat(rest).Append(file).ToArray());
            var error=child.StandardError.ReadToEndAsync();_=child.StandardOutput.ReadToEndAsync();if(!child.WaitForExit(120000)){child.Kill();throw new TimeoutException(mode);}
            if(child.ExitCode!=0)throw new InvalidDataException("child "+mode+" exit "+child.ExitCode+"\n"+error.Result);return JsonDocument.Parse(File.ReadAllText(file));
        }
        private Disk952 Look(string folder){using var j=Child("-look",folder);return j.Deserialize<Disk952>()!;}
        // Every state that may ever be on disk while the third save is unfinished.
        private void Sound(Disk952 d,string id)
        {
            Check(d.Shared==shared[1]||d.Shared==shared[2],id+": shared main file is the complete old or new one");Check(d.ReadText==text[1]||d.ReadText==text[2],id+": read-text main file is the complete old or new one");
            Check((d.SharedBackup==shared[0]||d.SharedBackup==shared[1])&&(d.ReadTextBackup==text[0]||d.ReadTextBackup==text[1]),id+": backups are complete older files");
            Check(d.SlotsComplete&&d.Slots.Take(2).SequenceEqual(new[]{0,1}),id+": earlier slots complete");
            Check(!d.Slots.Contains(2)||d.Shared==shared[2]&&d.ReadText==text[2],id+": the new slot is listed only with its shared state");
        }
        private void Is(Disk952 d,int state,string id)=>Check(d.Shared==shared[state]&&d.ReadText==text[state]&&d.State==state&&d.Slots.SequenceEqual(Enumerable.Range(0,state+1))&&d.SlotsComplete&&d.Other.Length==0,id+": settled at state "+state+", got "+d.State+" slots "+string.Join(",",d.Slots)+" other "+string.Join(",",d.Other));

        // Parts run as separate processes to keep each run below its time limit.
        internal void All(string part)
        {
            var before=new Dictionary<string,string>();foreach(string dir in S.Corpora)foreach(string p in Directory.GetFiles(Path.Combine(root,dir)))before.Add(p,Sha(Read(p)));
            admission=Admission(root,output);Section("sequence",Sequence);
            if(c.Failures.Count==0)switch(part)
            {
                case "base":Section("order",Order952);Section("refusals",Refusals);Section("os-faults",OsFaults);break;case "io":case "code":case "cancel":Section("faults "+part,()=>Faults(part));break;
                case "kills":Section("kills",Kills);break;case "random":Section("random kills",RandomKills);break;case "cost":Section("cost",Cost);break;default:throw new ArgumentException("Unknown part.");
            }
            Section("sources unchanged",()=>{foreach(var p in before)if(Sha(Read(p.Key))!=p.Value)c.Failures.Add("source changed: "+Path.GetFileName(p.Key));Check(before.Count>600,"sources rehashed "+before.Count);});
            c.Finish("shared952-store-"+part,output,new{seconds=Math.Round(watch.Elapsed.TotalSeconds,1),labels,faults,kills,cost,scope="Headless .NET8, shared content from one genuine pair plus synthetic changes. No live producer, Unity player, power-loss or gameplay proof."});
        }
        // Three complete saves in a new folder, then a restart in another process.
        private void Sequence()
        {
            shared=Enumerable.Range(0,3).Select(n=>Sha(ExpectedShared(root,n))).ToArray();text=Enumerable.Range(0,3).Select(n=>Sha(ExpectedText(root,n))).ToArray();
            seed=Path.Combine(output,"Stores","Seed");var names=new List<string>();bool listen=false;var store=Store.OpenIsolatedTest(true,seed,(s,p)=>{if(listen)names.Add(Label(s,p));});var origin=Origin.AtStart(null,null);
            for(int n=0;n<2;n++)
            {
                store.Submit(Request952(root,admission,n,n,origin));var r=Wait(store);Check(r.State==Store.State.Saved&&r.Leftovers.Count==0&&r.SharedSha256==shared[n]&&r.ReadTextSha256==text[n],"save "+n+": "+r.State+"/"+r.Reason+" "+r.Error);
                Check(File.Exists(Path.Combine(seed,"SAVE.BAK"))==(n>0)&&File.Exists(Path.Combine(seed,"RT.BAK"))==(n>0),"no backup before the second save");origin=Origin.AfterSave(r.SharedSha256,r.ReadTextSha256);
            }
            store.Close(1000);string third=Copy("Third");store=Store.OpenIsolatedTest(true,third,(s,p)=>names.Add(Label(s,p)));store.Submit(Request952(root,admission,2,2,origin));var last=Wait(store);
            Check(last.State==Store.State.Saved&&last.Visibility==Store.Visibility.Visible,"third save: "+last.State+"/"+last.Reason+" "+last.Error);store.Close(1000);labels=names.Distinct().ToArray();
            var h=Hashes(third);Check(h["SAVE.DAT"]==shared[2]&&h["SAVE.BAK"]==shared[1]&&h["RT.DAT"]==text[2]&&h["RT.BAK"]==text[1]&&h.Count==10,"native rotation: backup is the previous main file");
            Is(Look(third),2,"third save in a fresh process");
            foreach(var (folder,state) in new[]{(seed,1),(third,2)}){using var j=Child("-load",folder,state.ToString());foreach(var f in j.RootElement.GetProperty("failures").EnumerateArray())c.Failures.Add("restart "+state+": "+f.GetString());c.Count+=j.RootElement.GetProperty("checks").GetInt32();Check(j.RootElement.GetProperty("process").GetInt32()!=Environment.ProcessId,"separate process");}
        }
        private void Refusals()
        {
            string folder=Copy("Refusals");var store=Store.OpenIsolatedTest(true,folder);var before=Hashes(folder);var good=OnDisk(folder);string other=new('0',64);
            void Refused(Request r,Store.Reason reason,string id)
            {store.Submit(r);var x=Wait(store);Check(x.State==Store.State.Refused&&x.Reason==reason&&x.Leftovers.Count==0&&Hashes(folder).OrderBy(p=>p.Key).SequenceEqual(before.OrderBy(p=>p.Key)),id+": "+x.State+"/"+x.Reason+" "+x.Error);}
            Request With(Files f)=>Next(folder).WithSharedFiles952(f);
            Refused(Request952(root,admission,2,2,Origin.AtStart(null,null)),Store.Reason.SharedOriginDiffers,"files exist but the session knew none");
            Refused(Request952(root,admission,2,2,Origin.AtStart(other,good.ReadTextSha256)),Store.Reason.SharedOriginDiffers,"other shared file");Refused(Request952(root,admission,2,2,Origin.AtStart(good.SharedSha256,other)),Store.Reason.SharedOriginDiffers,"other read-text file");
            Refused(With(State952(root,2,good,dropOne:true)),Store.Reason.PacketRefused,"a stored entry would be lost");Refused(With(State952(root,0,good)),Store.Reason.PacketRefused,"an older state");
            Refused(With(State952(root,2,good,tag:1)),Store.Reason.PacketRefused,"other format tag");Refused(Next(folder,1),Store.Reason.SlotExists,"existing slot");
            c.Throws<ArgumentException>(()=>Origin.AfterSave(null!,other),"origin without a hash");c.Throws<ArgumentNullException>(()=>Next(folder).WithSharedFiles952(null!),"missing shared files");
            store.Close(1000);
        }
        // Original order: numbered file, then the shared draws and files, then the picture.
        private void Order952()
        {
            string folder=Copy("Order");Store store=null!;int pictures=0,pictureThread=0;bool sharedReady=false;string numbered="";Action<Store.Step>? disturb=null;
            store=Store.OpenIsolatedTest(true,folder,(s,p)=>{if(s==Store.Step.ReadBackVerified&&numbered=="")numbered=string.Join(",",Directory.GetFiles(folder).Select(f=>Regex.Replace(Path.GetFileName(f),@"\.[0-9a-f]{32}\.",".")).Where(n=>n.Contains("952")));disturb?.Invoke(s);});
            var before=Hashes(folder);var origin=OnDisk(folder);byte[] good=BlackThumbnail(Path.Combine(root,Slot952));
            Request Make(Func<byte[]> picture,int slot=2)=>Live952(root,admission,slot,2,origin,picture);
            byte[] Picture(){pictures++;pictureThread=Environment.CurrentManagedThreadId;Check(sharedReady,"the picture is made after the shared files are supplied");return good;}
            bool Waiting(){var w=Stopwatch.StartNew();while(!store.AwaitsSharedFiles952){if(w.ElapsedMilliseconds>30000||store.Check(9)==Store.Admission.ResultNotCollected)return false;Thread.Sleep(1);}return true;}
            void Unchanged(string id)=>Check(Hashes(folder).OrderBy(p=>p.Key).SequenceEqual(before.OrderBy(p=>p.Key)),id+": folder unchanged");
            c.Throws<InvalidOperationException>(()=>store.SupplySharedFiles952(State952(root,2,origin)),"shared files without a waiting save");
            c.Throws<ArgumentException>(()=>State952(root,2,origin,draws:default(Shared)),"shared files without their three draws");

            // Every end before the shared files exist.
            Check(store.Submit(Make(Picture))==Store.Admission.Accepted&&Waiting(),"the worker waits for the shared files");
            Check(numbered=="SAVE02.DAT.partial952","only the numbered file is written then: "+numbered);Check(store.Poll()==null&&store.Check(9)==Store.Admission.Busy,"no result while waiting");
            store.Cancel();var r=Wait(store);Check(r.State==Store.State.Cancelled&&r.Leftovers.Count==0,"cancelled while waiting: "+r.State+"/"+r.Reason+" "+r.Error);Unchanged("cancelled while waiting");
            store.Submit(Make(Picture));Waiting();var reason=new InvalidOperationException("Injected952");store.RefuseSharedFiles952(reason);r=Wait(store);Check(r.State==Store.State.Refused&&r.Reason==Store.Reason.PacketRefused&&ReferenceEquals(r.Error,reason),"refused shared files: "+r.State+"/"+r.Reason);Unchanged("refused shared files");
            disturb=s=>{if(s==Store.Step.DataFlushed){disturb=null;throw new IOException("Injected952");}};store.Submit(Make(Picture));Check(!Waiting(),"a failed numbered file never asks for shared files");r=Wait(store);Check(r.State==Store.State.Failed,"numbered file failed: "+r.State);Unchanged("numbered file failed");
            foreach(uint wrong in new[]{1u,78u,80u}){store.Submit(Make(Picture));Waiting();store.SupplySharedFiles952(State952(root,2,origin,draws:TakeShared(wrong)));r=Wait(store);Check(r.State==Store.State.Refused&&r.Error is Sys4NativeSharedRefusal952&&r.Error.Message.Contains("do not directly follow"),"draws from "+wrong+": "+r.State+" "+r.Error?.Message);Unchanged("wrong draws");}
            store.Submit(Make(Picture));Waiting();store.SupplySharedFiles952(State952(root,2,OnDisk(folder)));r=Wait(store);Check(r.State==Store.State.Refused&&r.Error?.Message.Contains("differs from the request")==true,"another origin: "+r.State+" "+r.Error?.Message);Unchanged("another origin");
            Check(pictures==0,"no picture was made for a save without shared files");

            // The complete live order.
            sharedReady=true;var request=Make(Picture);store.Submit(request);Waiting();store.SupplySharedFiles952(State952(root,2,origin));r=Wait(store);
            Check(r.State==Store.State.Saved&&!r.ThumbnailMissing&&r.ThumbnailError==null&&r.ThumbnailSha256==Sha(good),"complete live order: "+r.State+"/"+r.Reason+" "+r.Error);Check(pictures==1&&pictureThread!=Environment.CurrentManagedThreadId,"one picture, made on the worker");
            var now=Hashes(folder);Check(now.Count==10&&now["SAVE.DAT"]==shared[2]&&now["RT.DAT"]==text[2]&&now["SAVE02.STH"]==Sha(good),"files of the complete live order");
            store.Submit(request);r=Wait(store);Check(r.State==Store.State.Refused&&r.Reason==Store.Reason.SlotExists,"the same request again: "+r.State+"/"+r.Reason);store.Close(1000);

            // A picture that cannot be made: the save stays, without STH.
            foreach(var (id,make) in new(string,Func<byte[]>)[]{("throws",()=>throw new InvalidCastException("Injected952")),("null",()=>null!),("cut off",()=>good[..^1]),("empty",()=>Array.Empty<byte>())})
            {
                folder=Copy("Picture-"+id.Replace(" ","")); origin=OnDisk(folder);store=Store.OpenIsolatedTest(true,folder);var used=Make(make);store.Submit(used);Waiting();store.SupplySharedFiles952(State952(root,2,origin));r=Wait(store);now=Hashes(folder);
                Check(r.State==Store.State.Saved&&r.Visibility==Store.Visibility.Visible&&r.Reason==Store.Reason.None&&r.ThumbnailMissing&&r.ThumbnailError!=null&&r.ThumbnailSha256==""&&r.Leftovers.Count==0,"picture "+id+": "+r.State+"/"+r.Reason+" "+r.Error);
                Check(now.Count==9&&now["SAVE.DAT"]==shared[2]&&now["RT.DAT"]==text[2]&&now.ContainsKey("SAVE02.DAT")&&!now.ContainsKey("SAVE02.STH")&&store.Recover().Count==0,"picture "+id+": complete slot and shared files, no STH, nothing to recover");
                Check(new Sys4NativeSaveMetadataListing734(folder,admission).ReadSlotMetadata(2).Status==0,"picture "+id+": the slot is listed");
                File.Delete(Path.Combine(folder,"SAVE02.DAT"));store.Submit(used);r=Wait(store);Check(r.State==Store.State.Refused&&r.Reason==Store.Reason.InvalidThumbnail,"picture "+id+": a used picture source serves no second save: "+r.State+"/"+r.Reason);store.Close(1000);
            }
            // A retired session: only its own save, and only while that still needs the session.
            folder=Copy("Abandon");origin=OnDisk(folder);before=Hashes(folder);store=Store.OpenIsolatedTest(true,folder);var mine=Make(()=>good);var old=Make(()=>good,3);
            store.Submit(mine);Waiting();store.Abandon952(old);Check(store.AwaitsSharedFiles952,"another request is not abandoned");store.Abandon952(mine);r=Wait(store);Check(r.State==Store.State.Cancelled&&r.Leftovers.Count==0,"abandoned while waiting: "+r.State+"/"+r.Reason);Unchanged("abandoned while waiting");
            var next=Make(()=>good);store.Submit(next);Waiting();store.Abandon952(mine);store.SupplySharedFiles952(State952(root,2,origin));store.Abandon952(next);r=Wait(store);Check(r.State==Store.State.Saved&&Hashes(folder).Count==10,"abandoned with its shared files supplied: finished, "+r.State+"/"+r.Reason+" "+r.Error);store.Abandon952(next);store.Close(1000);
            // A slot file of another program that appears during the wait: refused before anything is published.
            foreach(var (name,why) in new[]{("SAVE02.DAT",Store.Reason.SlotExists),("SAVE02.STH",Store.Reason.ThumbnailExists)})
            {
                folder=Copy("Appears-"+name);origin=OnDisk(folder);before=Hashes(folder);before.Add(name,Sha("x"u8));store=Store.OpenIsolatedTest(true,folder);store.Submit(Make(()=>good));Waiting();File.WriteAllText(Path.Combine(folder,name),"x");store.SupplySharedFiles952(State952(root,2,origin));r=Wait(store);
                Check(r.State==Store.State.Refused&&r.Reason==why&&r.Leftovers.Count==0,name+" appears during the wait: "+r.State+"/"+r.Reason+" "+r.Error);Unchanged(name+" appears during the wait");store.Close(1000);
            }
            folder=Copy("CloseWaiting");origin=OnDisk(folder);before=Hashes(folder);store=Store.OpenIsolatedTest(true,folder);store.Submit(Make(()=>good));Waiting();Check(store.Close(5000),"closing ends a waiting save");Unchanged("closed while waiting");
            foreach(string p in new[]{"SAVE02.DAT."+new string('a',32)+".partial952"}){File.WriteAllText(Path.Combine(folder,p),"x");store=Store.OpenIsolatedTest(true,folder);var done=store.Recover();Check(done.Count==1&&done[0].Slot==2&&done[0].Action==Store.RecoveryAction.RolledBack,"a lone numbered temporary file is rolled back with its slot number");store.Close(0);Unchanged("lone temporary file");}
        }
        private static int Phase(string label)=>label switch
        {
            "IntentWritten@SAVE02.commit952" or "ThumbnailPublished@SAVE.BAK"=>1, "ThumbnailPublished@SAVE.DAT" or "ThumbnailPublished@RT.BAK" or "ThumbnailPublished@RT.DAT" or "ThumbnailPublished@SAVE02.STH" or "BeforeDataPublish@SAVE02.DAT.partial952"=>2,
            "DataPublished@SAVE02.DAT"=>3, "FinalVerified@root"=>4, "IntentRemoved@root"=>5, _=>0
        };
        private void Faults(string kind)
        {
            Check(labels.Length==34&&labels.Count(l=>Phase(l)!=0)==10,"known steps: "+labels.Length+" "+string.Join(" ",labels));
            foreach(string label in labels)
            {
                string id=kind+" at "+label,folder=Copy("Fault-"+(serial++));var before=Hashes(folder);Store store=null!;bool armed=true;
                store=Store.OpenIsolatedTest(true,folder,(s,p)=>{if(!armed||Label(s,p)!=label)return;armed=false;if(kind=="cancel")store.Cancel();else throw kind=="io"?new IOException("Injected952"):new InvalidCastException("Injected952");});
                store.Submit(Next(folder));var r=Wait(store);int phase=Phase(label);string expected=kind=="cancel"?(phase==0?"Cancelled":"Saved"):phase switch{0 or 1=>"Failed",2=>"Pending",3=>"SavedUnverified",_=>"Saved"};
                Check(r.State.ToString()==expected&&(r.Visibility==Store.Visibility.Visible)==(expected.StartsWith("Saved",StringComparison.Ordinal)),id+": expected "+expected+", got "+r.State+"/"+r.Visibility+"/"+r.Reason+" "+r.Error);
                var now=Hashes(folder);
                if(expected is "Failed" or "Cancelled")
                {if(phase==1&&now["SAVE.BAK"]==shared[1])before["SAVE.BAK"]=shared[1];Check(r.Leftovers.Count==0&&now.OrderBy(p=>p.Key).SequenceEqual(before.OrderBy(p=>p.Key)),id+": folder unchanged");}
                else if(r.Leftovers.Count!=0){store.Submit(Next(folder,3));var blocked=Wait(store);Check(blocked.Reason==Store.Reason.UnfinishedEarlierSave,id+": other slots wait for recovery: "+blocked.State+"/"+blocked.Reason);}
                var actions=store.Recover().Select(a=>a.Action.ToString()).ToArray();
                Check(actions.SequenceEqual(expected=="Pending"?new[]{"RolledForward"}:r.Leftovers.Count==0?Array.Empty<string>():new[]{"CompletedEarlier"}),id+": recovery "+string.Join(",",actions));
                if(expected is "Failed" or "Cancelled"){store.Submit(Next(folder));var retry=Wait(store);Check(retry.State==Store.State.Saved,id+": retry "+retry.State+"/"+retry.Reason+" "+retry.Error);}
                now=Hashes(folder);Check(now.Count==10&&now["SAVE.DAT"]==shared[2]&&now["RT.DAT"]==text[2]&&now["SAVE.BAK"]==shared[1]&&now["RT.BAK"]==text[1],id+": complete at the end");
                faults.Add(new{fault=kind,at=label,state=r.State.ToString(),visibility=r.Visibility.ToString(),leftovers=r.Leftovers.Count,recovery=string.Join(",",actions)});store.Close(1000);Directory.Delete(folder,true);
            }
        }
        private static void Flip(string path){using var f=new FileStream(path,FileMode.Open,FileAccess.ReadWrite,FileShare.ReadWrite);f.Position=f.Length/2;int b=f.ReadByte();f.Position--;f.WriteByte((byte)(b^1));}
        private void OsFaults()
        {
            FileStream? held=null;
            void Case(string id,string at,Action<string> disturb,string state,string recovery,int final,bool retry=true)
            {
                string folder=Copy("Os-"+id);bool armed=true;var store=Store.OpenIsolatedTest(true,folder,(s,p)=>{if(armed&&Label(s,p)==at){armed=false;disturb(folder);}});
                store.Submit(Next(folder));var r=Wait(store);Check(!armed&&r.State.ToString()==state,id+": expected "+state+", got "+r.State+"/"+r.Visibility+"/"+r.Reason+" "+r.Error);
                held?.Dispose();held=null;string actions=string.Join(",",store.Recover().Select(a=>a.Action));Check(actions==recovery,id+": recovery "+actions);
                string again="";if(retry){store.Submit(Next(folder));var x=Wait(store);again=x.State+"/"+x.Reason;Check(x.State==Store.State.Saved,id+": retry "+again+" "+x.Error);}
                store.Close(1000);var d=Look(folder);Check(d.State==final&&d.SlotsComplete==(id!="slot-appears"),id+": final state "+d.State);
                faults.Add(new{fault=id,at,state=r.State.ToString(),visibility=r.Visibility.ToString(),reason=r.Reason.ToString(),recovery=actions,retry=again,finalState=d.State});
            }
            void Hold(string folder,string name)=>held=new FileStream(Path.Combine(folder,name),FileMode.Open,FileAccess.Read,FileShare.Read);
            const string Commit="IntentWritten@SAVE02.commit952",Before="DataFlushed@SAVE.DAT.partial952";
            Case("shared-backup-locked",Commit,f=>Hold(f,"SAVE.BAK"),"Failed","",2);Case("shared-main-locked",Commit,f=>Hold(f,"SAVE.DAT"),"Failed","",2);
            Case("read-text-main-locked",Commit,f=>Hold(f,"RT.DAT"),"Pending","RolledForward",2,false);
            Case("temporary-shared-damaged",Before,f=>Flip(Directory.GetFiles(f,"SAVE.DAT.*.partial952")[0]),"Failed","",2);Case("temporary-read-text-damaged","DataFlushed@RT.DAT.partial952",f=>Flip(Directory.GetFiles(f,"RT.DAT.*.partial952")[0]),"Failed","",2);
            Case("disk-full",Before,_=>{using var f=new FileStream(Path.Combine(output,"huge.tmp"),FileMode.Create,FileAccess.Write,FileShare.None,1,FileOptions.DeleteOnClose);f.SetLength(10L<<40);},"Failed","",2);
            Case("slot-appears","ThumbnailPublished@RT.DAT",f=>File.WriteAllText(Path.Combine(f,"SAVE02.DAT"),"x"),"Pending","SlotDropped",2,false);
            Case("slot-name-is-a-folder","ThumbnailPublished@RT.DAT",f=>Directory.CreateDirectory(Path.Combine(f,"SAVE02.DAT")),"Pending","SlotDropped",2,false);
            Case("published-shared-damaged","ThumbnailPublished@SAVE.DAT",f=>Flip(Path.Combine(f,"SAVE.DAT")),"Pending","CompletedEarlier,RestoredFromBackup",1,false);
            Case("published-slot-damaged","DataPublished@SAVE02.DAT",f=>Flip(Path.Combine(f,"SAVE02.DAT")),"Pending","SlotDropped",2);

            // Damage found before a save. Native reads a good BAK for SAVE.DAT; the store repairs both files the same way.
            void Damaged(string id,string[] flip,string[] delete,string first,string recovery,int sharedState,int textState,bool saves)
            {
                string folder=Copy("Damage-"+id);foreach(var n in flip)Flip(Path.Combine(folder,n));foreach(var n in delete)File.Delete(Path.Combine(folder,n));var before=Hashes(folder);
                var store=Store.OpenIsolatedTest(true,folder);
                if(first!=""){store.Submit(Next(folder));var r=Wait(store);Check(r.State+"/"+r.Reason==first&&Hashes(folder).OrderBy(p=>p.Key).SequenceEqual(before.OrderBy(p=>p.Key)),id+": save first "+r.State+"/"+r.Reason);}
                string actions=string.Join(",",store.Recover().Select(a=>a.Action));Check(actions==recovery,id+": recovery "+actions);
                if(sharedState>=0){Check(Sha(Read(Path.Combine(folder,"SAVE.DAT")))==shared[sharedState]&&Sha(Read(Path.Combine(folder,"RT.DAT")))==text[textState],id+": main files after recovery");Check(store.Recover().Count==0,id+": recovery is final");}
                Check(Directory.GetFiles(folder,"*.damaged952").Length==(recovery.StartsWith("Restored",StringComparison.Ordinal)?flip.Count(n=>n.EndsWith(".DAT",StringComparison.Ordinal)):0),id+": damaged bytes kept");
                if(saves){store.Submit(Next(folder));var r=Wait(store);Check(r.State==Store.State.Saved,id+": later save "+r.State+"/"+r.Reason+" "+r.Error);}
                store.Close(1000);if(saves){var d=Look(folder);Check(d.State==2&&d.Slots.Length==3&&d.SlotsComplete,id+": complete after the next save");}
                faults.Add(new{fault="damage-"+id,firstSave=first,recovery=actions,laterSave=saves});
            }
            string[] none=Array.Empty<string>();
            Damaged("shared-main",new[]{"SAVE.DAT"},none,"Refused/SharedDamaged","RestoredFromBackup",0,1,true);Damaged("read-text-main",new[]{"RT.DAT"},none,"Refused/SharedDamaged","RestoredFromBackup",1,0,true);
            Damaged("shared-missing",none,new[]{"SAVE.DAT"},"Refused/SharedDamaged","RestoredFromBackup",0,1,true);Damaged("both-mains",new[]{"SAVE.DAT","RT.DAT"},none,"Refused/SharedDamaged","RestoredFromBackup,RestoredFromBackup",0,0,true);
            Damaged("backups",new[]{"SAVE.BAK","RT.BAK"},none,"","",1,1,true);Damaged("main-and-backup",new[]{"SAVE.DAT","SAVE.BAK"},none,"Refused/SharedDamaged","Conflict",-1,-1,false);
        }
        private bool Parked(Process child,string work)
        {string marker=Path.Combine(work,"parked.txt");var w=Stopwatch.StartNew();while(w.ElapsedMilliseconds<60000){if(File.Exists(marker))return true;if(child.HasExited)return false;Thread.Sleep(5);}return false;}
        private void Kills()
        {
            foreach(string label in labels)
            {
                string id="kill at "+label,folder=Copy("Kill-"+(serial++)),work=folder+"-child";
                using(var child=Start("-write",work,folder,label)){bool parked=Parked(child,work);Check(parked,id+": child reached the step"+(parked?"":" "+child.StandardError.ReadToEnd()));if(!child.HasExited){child.Kill();child.WaitForExit(10000);}}
                var seen=Look(folder);Sound(seen,id);Check(seen.Slots.Contains(2)==(Phase(label)>=3),id+": slot visibility");
                using var j=Child("-recover",folder);string actions=string.Join(",",j.RootElement.EnumerateArray().Select(a=>a.GetString()));bool forward=Phase(label)!=0;
                string expected=label is "Started@root" or "Encoded@root" or "IntentRemoved@root"?"":!forward?"RolledBack":Phase(label)>=3?"CompletedEarlier":"RolledForward";Check(actions==expected,id+": recovery "+actions);
                var after=Look(folder);Is(after,forward?2:1,id);
                kills.Add(new{at=label,sharedState=seen.State,readTextState=Array.IndexOf(text,seen.ReadText),slotVisible=seen.Slots.Contains(2),leftovers=seen.Other.Length,recovery=actions,settledState=after.State});Directory.Delete(folder,true);
            }
        }
        private void RandomKills()
        {
            const int Rounds=30;var random=new Random(952);int saves=0,interrupted=0,ahead=0;
            for(int n=0;n<Rounds;n++)
            {
                string id="random kill "+n,folder=Copy("Random-"+n),work=folder+"-child";int delay=random.Next(2000,14000);
                using(var child=Start("-loop",work,folder)){bool parked=Parked(child,work);Check(parked,id+": child running");Thread.Sleep(delay);
                    //Encoding takes most of a save, so aim at the file phase: next intent file plus a random time.
                    var next=Stopwatch.StartNew();while(!child.HasExited&&next.ElapsedMilliseconds<20000&&Directory.GetFiles(folder,"*.intent952").Length==0)Thread.Sleep(1);Thread.Sleep(random.Next(0,400));
                    if(!child.HasExited){child.Kill();child.WaitForExit(10000);}else Check(false,id+": child ended early "+child.StandardError.ReadToEnd());}
                var seen=Look(folder);int top=seen.Slots.Length-1;Check(seen.SlotsComplete&&seen.Slots.SequenceEqual(Enumerable.Range(0,top+1))&&(seen.State==top||seen.State==top+1),id+": slots "+top+" shared "+seen.State);
                if(seen.Other.Length!=0)interrupted++;if(seen.State>top)ahead++;
                var store=Store.OpenIsolatedTest(true,folder);var actions=store.Recover();store.Close(0);var after=Look(folder);saves+=after.State-1;
                Check(actions.All(a=>a.Action!=Store.RecoveryAction.Conflict)&&after.Other.Length==0&&after.State==after.Slots.Length-1&&after.ReadText==Sha(ExpectedText(root,after.State))&&after.Shared==Sha(ExpectedShared(root,after.State)),id+": settled "+after.State);
            }
            Check(saves>Rounds&&interrupted>=5,"random kills hit running saves: "+saves+" saves, "+interrupted+" interrupted");kills.Add(new{random=Rounds,completedSaves=saves,interrupted,sharedAheadOfSlot=ahead});
        }
        private void Cost()
        {
            string folder=Path.Combine(output,"Stores","Cost");var store=Store.OpenIsolatedTest(true,folder);const int Rounds=20;var origin=Origin.AtStart(null,null);const string Large="Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE145.DAT";
            double Ms(long from)=>Stopwatch.GetElapsedTime(from).TotalMilliseconds;var submit=new List<double>();var gap=new List<double>();var idle=new List<double>();var total=new List<double>();var parts=new List<string>();
            double Spin(Func<bool> done){double worst=0;long last=Stopwatch.GetTimestamp();while(true){bool end=done();long now=Stopwatch.GetTimestamp();worst=Math.Max(worst,Stopwatch.GetElapsedTime(last,now).TotalMilliseconds);last=now;if(end)return worst;}}
            for(int n=0;n<Rounds;n++)
            {
                var request=Request952(root,admission,n,n,origin,Large);GC.Collect();long start=Stopwatch.GetTimestamp();idle.Add(Spin(()=>Ms(start)>400));
                long at=Stopwatch.GetTimestamp();store.Submit(request);submit.Add(Ms(at));Store.Outcome? r=null;gap.Add(Spin(()=>(r=store.Poll())!=null));
                Check(r!.State==Store.State.Saved,"cost round "+r.State+"/"+r.Reason);total.Add(r.TotalMs);parts.Add($"{r.EncodeMs:F0}/{r.WriteMs:F0}/{r.VerifyMs:F0}/{r.PublishMs:F0}");origin=Origin.AfterSave(r.SharedSha256,r.ReadTextSha256);
            }
            object Stat(List<double> v){var s=v.Order().ToArray();return new{median=Math.Round(s[s.Length/2],3),max=Math.Round(s[^1],3)};}
            cost=new{rounds=Rounds,fixture=Large,submitMs=Stat(submit),longestLoopGapWhileSavingMs=Stat(gap),longestLoopGapIdleMs=Stat(idle),workerTotalMs=Stat(total),encodeWriteVerifyPublishLast=parts[^1],host=".NET "+Environment.Version+"; not Unity Mono"};
            Console.WriteLine(JsonSerializer.Serialize(cost));store.Close(1000);
        }
    }
}
