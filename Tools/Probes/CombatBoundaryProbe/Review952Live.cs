using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Live=NativeSaveLive948Tests;
using S=NativeSharedSave952Tests;
using Sth=Kamidori.Scripting.Sys4NativeSaveThumbnail955;
using Owner=Kamidori.Scripting.Sys4NativeSaveThumbnailCapture955;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;
using Use=Kamidori.Scripting.Sys4NativeCatalogUse952;
// Independent review: 952 and 955 together, guards of 955, lifetime. Counts, hashes and states only.
internal static partial class NativeSaveReload954Tests
{
    private static Owner Detached955(Sys4CanonicalSession s,bool user)
    {
        var o=(Owner)Activator.CreateInstance(typeof(Owner),BindingFlags.Instance|BindingFlags.NonPublic,null,new object[]{s,user},null)!;
        var b=Live.Get<byte[]>(o,"buffer");for(int n=0;n<b.Length;n++)b[n]=(n&3) switch{0=>201,1=>7,2=>133,_=>255};return o;
    }
    internal static void Review(string root,string output,int slotNumber)
    {
        output=Path.GetFullPath(output);Directory.CreateDirectory(output);bool town=slotNumber!=32;int checks=0,bad=0;void Check(bool ok,string id){checks++;if(!ok)bad++;Console.WriteLine((ok?"PASS ":"FAIL ")+id);}
        string saves=Path.Combine(root,S.Corpora[0]),folder=Path.Combine(output,"Store");var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes(),ini=S.Read(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI"));
        var admission=Sys4NativeGameAdmission711.FromIndex(index);var identity=admission.GameIdentity.ToArray();
        Store.OpenIsolatedTest(true,folder).Close(0);foreach(string n in new[]{"SAVE.DAT","SAVE.BAK","RT.DAT","RT.BAK"})if(File952(saves,n) is {} b)File.WriteAllBytes(Path.Combine(folder,n),b);
        Action<Store.Step,string>? disturb=null;var store=Store.OpenIsolatedTest(true,folder,(s,p)=>disturb?.Invoke(s,p));Check(store.Recover().Count==0,"genuine shared files need no recovery");
        var profile=Sys4NativeSharedProfile952.Prepare(File952(folder,"SAVE.DAT"),File952(folder,"SAVE.BAK"),File952(folder,"RT.DAT"),Use.FromInstallation(vfs,index,Sys4NativeCatalogKey952.Generate(952)),identity,Budget,Budget,Budget);
        using var session=new Session(root,output,"R",S.Read(Path.Combine(saves,$"SAVE{slotNumber:00}.DAT")),ini,null!,null!,null,null,"",town,profile);var vm=session.Vm;var live=session.Client.Session;
        bool installed=live.StoryRefusal946 is{Installed:true};Console.WriteLine("NOTE story refusal installed="+installed);
        var main=Owner.Attach(live,true);var owners=new List<(string Id,Owner Owner,bool Black,Action? BeforeTake,Action? AfterTake)>();int sceneNonZero=0;string direct="";
        string Prop(string n)=>"<"+n+">k__BackingField";object Raw(Type t)=>RuntimeHelpers.GetUninitializedObject(t);
        vm.ManagedInstruction+=(_,i)=>
        {
            if(i.Opcode!=0x32||i.ByteOffset!=0x2F14||owners.Count!=0)return;
            live.Device!.Targets.TryReadCurrentPhysicalKey(2,out ulong key);var scene=new byte[Sth.SourceBytes];live.Raster.Read(key,scene);for(int n=0;n<scene.Length;n++)if((n&3)!=3&&scene[n]!=0)sceneNonZero++;direct=S.Sha(Sth.Encode(Sth.Shrink(scene)));
            void Case(string id,bool user,bool black,Action? on,Action? off,Action? beforeTake=null,Action? afterTake=null)
            {on?.Invoke();var o=Detached955(live,user);try{o.CopyScene();}finally{off?.Invoke();}owners.Add((id+(user?" (user)":" (agent)"),o,black,beforeTake,afterTake));Check(o.SceneReads==(o.Refusal==null&&Live.Get<Owner.Presentation>(o,"shown")==Owner.Presentation.Game?1:0),"~"+id+" reads the surface only for a game picture");}
            void Opaque(bool on)=>vm.OpaqueNativePresentation698=on?()=>true:null;var records=live.Host.SuppressPhysicalRecords691;void Field(object o,string n,object? v)=>Live.Set(o,Prop(n),v);
            foreach(bool user in new[]{false,true})
            {
                Case("no guard",user,!user&&!installed,null,null);
                Case("opaque guard at the copy, removed later",user,true,()=>Opaque(true),()=>Opaque(false));
                Case("opaque guard only at the save",user,true,null,null,()=>Opaque(true),()=>Opaque(false));
                Case("suppressed records at the copy",user,true,()=>live.Host.SuppressPhysicalRecords691=()=>true,()=>live.Host.SuppressPhysicalRecords691=records);
                Case("suppressed records only at the save",user,true,null,null,()=>live.Host.SuppressPhysicalRecords691=()=>true,()=>live.Host.SuppressPhysicalRecords691=records);
                Case("guard used earlier, text was read",user,true,()=>Field(vm,"OpaqueNativeTextReads698",1),()=>Field(vm,"OpaqueNativeTextReads698",0));
                Case("text read under a guard between copy and save",user,true,null,null,()=>Field(vm,"OpaqueNativeTextReads698",1),()=>Field(vm,"OpaqueNativeTextReads698",0));
                Case("story guard",user,true,()=>Field(live,"RestoreStoryGuard892",Raw(typeof(Sys4CanonicalRestoreStoryGuard892))),()=>Field(live,"RestoreStoryGuard892",null));
                Case("replay origin without active quarantine",user,!user,()=>Field(live,"ReplayPlayback698",Raw(typeof(Sys4CanonicalReplayPlayback698))),()=>Field(live,"ReplayPlayback698",null));
                Case("appendix origin",user,!user,()=>Field(live,"Appendix691",Raw(typeof(Sys4CanonicalAppendix691))),()=>Field(live,"Appendix691",null));
                Case("user story restore",user,!user,()=>Field(live,"RestoreUserStoryPrepared899",true),()=>Field(live,"RestoreUserStoryPrepared899",false));
                var resolver=vm.ExternalScriptResolver!;Case("story refusal replaced",user,!user,()=>vm.ExternalScriptResolver=id=>resolver(id),()=>vm.ExternalScriptResolver=resolver);
            }
            Opaque(true);Opaque(false);Console.WriteLine("NOTE an opaque guard that was on and off again without a text read decides: agent="+Owner.Decide(live,false)+" user="+Owner.Decide(live,true));
        };
        Live.ReachSave(session.Client,town);uint random=vm.RandomState;
        Check(owners.Count==24&&sceneNonZero>100000,"the live scene is not black: "+sceneNonZero+" non-zero channel values; guard cases="+owners.Count);
        var black=Sth.BlackFile();var taken=new List<(string Id,bool Black,Owner.Snapshot Snap,string Sha)>();
        foreach(var x in owners)
        {
            x.BeforeTake?.Invoke();Owner.Snapshot snap;try{snap=x.Owner.TakeAtSave();}finally{x.AfterTake?.Invoke();}
            byte[] f=snap.EncodeFile();bool isBlack=f.AsSpan().SequenceEqual(black);int marker=0;for(int n=54;n<f.Length;n+=3)if(f[n]==133&&f[n+1]==7&&f[n+2]==201)marker++;
            Check(isBlack==x.Black&&marker==0&&snap.Black==x.Black&&(x.Black||S.Sha(f)==direct),x.Id+": "+(isBlack?"black":"game")+" marker pixels="+marker);taken.Add((x.Id,x.Black,snap,S.Sha(f)));
        }
        // Another thread may not take the picture; the refusal must not spoil it.
        Exception? off=null;var other=new Thread(()=>{try{main.TakeAtSave();}catch(Exception e){off=e;}});other.Start();other.Join();Check(off is InvalidOperationException&&main.Refusal==null,"TakeAtSave off the game thread: "+(off?.GetType().Name??"accepted")+" "+off?.Message);
        // Overdrawn surface195 on one detached owner: refused before anything is drawn.
        {
            var o=Detached955(live,true);Live.Set(o,"copied",true);Live.Set(o,"shown",Owner.Presentation.Game);Live.Set(o,"thumbnail",Live.Get<object>(main,"thumbnail"));Live.Set(o,"thumbnailVersion",Live.Get<ulong>(main,"thumbnailVersion")+1);
            Exception? why=null;try{o.TakeAtSave();}catch(Exception e){why=e;}Check(why is NotSupportedException&&why.Message.Contains("replacement picture")&&Live.Get<object?>(o,"buffer")==null&&vm.RandomState==random,"catalogue picture case: "+why?.GetType().Name+" "+why?.Message);
        }
        var snapshot=main.TakeAtSave();string wanted=S.Sha(snapshot.EncodeFile());Check(vm.RandomState==random&&wanted==direct,"the picture is taken before the save begins and draws nothing");
        string List()=>string.Join(",",Directory.GetFiles(folder).Select(p=>Path.GetFileName(p)+"="+S.Sha(S.Read(p))[..8]).Order());string before=List();int calls=0;ushort[] Time()=>(ushort[])LocalTime952.Clone();
        void Again()=>Live.Set(vm,"committedSaveExecuted954",-1L);uint After(uint from,int n){while(n-->0)Sys4NativeSaveCapture948.Draw(ref from);return from;}
        Store.Outcome Loop(bool tick,Action? waiting=null)
        {
            var w=Stopwatch.StartNew();int passes=0;
            while(true)
            {
                if(tick){var t=session.Client.Game.Tick(default(Sys4InputSnapshot));if(t.Status!=GameTickStatus.Advanced||!vm.NativeSaveCapturePending945)throw new InvalidDataException("held command lost while saving: "+t.Status+" "+t.Trace.StopLabel);if(!session.Client.Game.CanonicalWorkPending)session.Client.Game.PresentCanonicalFrame();passes++;}
                if(store.AwaitsSharedFiles952)waiting?.Invoke();var r=live.PollNativeSave952();if(r!=null){Console.WriteLine("NOTE host passes while saving="+passes+" "+r.State+"/"+r.Visibility+"/"+r.Reason);return r;}if(w.ElapsedMilliseconds>60000)throw new TimeoutException("save");Thread.Sleep(1);
            }
        }
        // Cancellation while the worker waits: no picture, no file, three draws.
        uint start=vm.RandomState;live.BeginNativeSave952(store,36,Time,()=>{calls++;return snapshot.EncodeFile();});var cancelled=Loop(true,()=>store.Cancel());
        Check(cancelled.State==Store.State.Cancelled&&calls==0&&List()==before&&vm.RandomState==After(start,3),"cancelled: folder unchanged, picture not made, three draws");
        // The game thread fails while it makes the shared files.
        Again();start=vm.RandomState;int times=0;live.BeginNativeSave952(store,36,()=>++times==1?Time():throw new InvalidCastException("Injected952R"),()=>{calls++;return snapshot.EncodeFile();});var thrown=Loop(false);
        Check(thrown.State==Store.State.Refused&&thrown.Error is InvalidCastException&&calls==0&&List()==before&&vm.RandomState==After(start,3)&&!live.NativeSavePending952,"exception in the game thread ends the save: "+thrown.State+" "+thrown.Error?.GetType().Name);
        // The deferred picture fails on the worker: complete save without STH.
        Again();start=vm.RandomState;live.BeginNativeSave952(store,35,Time,()=>throw new NotSupportedException("Injected955R"));var missing=Loop(true);
        Check(missing.State==Store.State.Saved&&missing.ThumbnailMissing&&missing.ThumbnailError is NotSupportedException&&File.Exists(Path.Combine(folder,"SAVE35.DAT"))&&!File.Exists(Path.Combine(folder,"SAVE35.STH"))&&vm.RandomState==After(start,6),"producer failure: slot saved without STH and reported");
        // Success with the real producer.
        Again();start=vm.RandomState;var good=live.BeginNativeSave952(store,33,Time,snapshot.EncodeFile)==Store.Admission.Accepted?Loop(true):throw new InvalidDataException("begin");
        Check(good.State==Store.State.Saved&&!good.ThumbnailMissing&&good.ThumbnailSha256==wanted&&S.Sha(S.Read(Path.Combine(folder,"SAVE33.STH")))==wanted&&vm.RandomState==After(start,6),"952 with the real 955 producer: STH on disk is the taken picture");
        var listing=new Sys4NativeSaveMetadataListing734(folder,admission);Check(listing.ReadSlotMetadata(33).Status==0&&listing.ReadSlotMetadata(35).Status==0&&listing.ReadSlotStatus(36)==1,"slots 33 and 35 are listed, 36 is not");
        Check(Sth.Decode(S.Read(Path.Combine(folder,"SAVE33.STH"))).Length==Sth.PixelBytes,"the written STH has the genuine layout");
        // Guarded picture through the whole transaction.
        var guarded=taken.First(t=>t.Id.StartsWith("story guard")).Snap;Again();live.BeginNativeSave952(store,34,Time,guarded.EncodeFile);var g=Loop(true);Check(g.State==Store.State.Saved&&S.Read(Path.Combine(folder,"SAVE34.STH")).AsSpan().SequenceEqual(black),"a guarded picture reaches the disk black");
        // A poll that never comes: replace (dispose) the session while the worker waits.
        string settled=List();Again();Check(live.BeginNativeSave952(store,37,Time,snapshot.EncodeFile)==Store.Admission.Accepted,"abandoned save begins");var wait=Stopwatch.StartNew();while(!store.AwaitsSharedFiles952&&wait.ElapsedMilliseconds<60000)Thread.Sleep(1);
        session.Client.Dispose();Check(session.Client.Lifetime.Complete,"the session retires while its save waits");Thread.Sleep(500);
        Check(store.Check(38)==Store.Admission.ResultNotCollected,"retirement ends the waiting save: "+store.Check(38));
        Store.Outcome? late=null;Exception? pollError=null;wait.Restart();while(late==null&&pollError==null&&wait.ElapsedMilliseconds<10000){try{late=live.PollNativeSave952();}catch(Exception e){pollError=e;}Thread.Sleep(1);}
        Console.WriteLine("NOTE poll after retirement: "+(late==null?"no outcome":late.State+"/"+late.Reason+" "+late.Error?.GetType().Name+": "+late.Error?.Message)+" threw="+pollError?.GetType().Name+": "+pollError?.Message);
        wait.Restart();bool closed=store.Close(5000);Check(closed&&wait.ElapsedMilliseconds<5000,"Close ends the waiting worker in "+wait.ElapsedMilliseconds+" ms");
        Console.WriteLine("NOTE state after the abandoned save: "+(File.Exists(Path.Combine(folder,"SAVE37.DAT"))?"slot 37 saved":"slot 37 absent")+" temporary files="+Directory.GetFiles(folder).Count(p=>p.Contains(".partial")||p.Contains(".intent")||p.Contains(".commit")));
        Check(File.Exists(Path.Combine(folder,"SAVE37.DAT"))||List()==settled,"an abandoned save leaves the earlier files unchanged");
        // Snapshots are immutable: same bytes after the session and its device are gone.
        Check(taken.All(t=>S.Sha(t.Snap.EncodeFile())==t.Sha)&&S.Sha(snapshot.EncodeFile())==wanted,"snapshots keep their bytes after the device is gone");
        Console.WriteLine((bad==0?"PASS":"FAILED")+" R952 live "+slotNumber+" checks="+checks+" failures="+bad);if(bad!=0)throw new InvalidDataException("R952 live: "+bad+" failures");
    }
    // Parts of Begin on the game thread, at the held command. Times only.
    internal static void ReviewCost(string root,string output)
    {
        output=Path.GetFullPath(output);Directory.CreateDirectory(output);string saves=Path.Combine(root,S.Corpora[0]),folder=Path.Combine(output,"Store");var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes(),ini=S.Read(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI"));
        var identity=Sys4NativeGameAdmission711.FromIndex(index).GameIdentity.ToArray();Store.OpenIsolatedTest(true,folder).Close(0);foreach(string n in new[]{"SAVE.DAT","SAVE.BAK","RT.DAT","RT.BAK"})if(File952(saves,n) is {} b)File.WriteAllBytes(Path.Combine(folder,n),b);
        var store=Store.OpenIsolatedTest(true,folder);var profile=Sys4NativeSharedProfile952.Prepare(File952(folder,"SAVE.DAT"),File952(folder,"SAVE.BAK"),File952(folder,"RT.DAT"),Use.FromInstallation(vfs,index,Sys4NativeCatalogKey952.Generate(952)),identity,Budget,Budget,Budget);
        using var session=new Session(root,output,"C",S.Read(Path.Combine(saves,"SAVE32.DAT")),ini,null!,null!,null,null,"",false,profile);var vm=session.Vm;var live=session.Client.Session;Live.ReachSave(session.Client);ushort[] Time()=>(ushort[])LocalTime952.Clone();
        var times=new Dictionary<string,List<double>>();void T(string id,Action a){long at=Stopwatch.GetTimestamp();a();(times.TryGetValue(id,out var l)?l:times[id]=new()).Add(Stopwatch.GetElapsedTime(at).TotalMilliseconds);}
        var shared=Live.Get<Dictionary<uint,string>>(vm,"_currentDataStrings");var globals=Live.Get<Sys4IntegerCells>(vm,"_globalIntegers");var settings=index;
        if(true){var g=Stopwatch.StartNew();if(live.BeginNativeSave952(store,60,Time,()=>Sth.BlackFile())!=Store.Admission.Accepted)throw new InvalidDataException("begin");Console.WriteLine($"COST cold first Begin of the process: {g.Elapsed.TotalMilliseconds:F2} ms");}
        Gap("cold save");for(int r=0;r<5;r++){Live.Set(vm,"committedSaveExecuted954",-1L);if(live.BeginNativeSave952(store,61+r,Time,()=>Sth.BlackFile())!=Store.Admission.Accepted)throw new InvalidDataException("begin");Gap("save "+r);}
        void Gap(string id){int gc=GC.CollectionCount(2);long last=Stopwatch.GetTimestamp();double gap=0;var pause=GC.GetTotalPauseDuration();while(true){var o=live.PollNativeSave952();Thread.Sleep(0);long now=Stopwatch.GetTimestamp();gap=Math.Max(gap,Stopwatch.GetElapsedTime(last,now).TotalMilliseconds);last=now;if(o!=null){if(o.State!=Store.State.Saved)throw new InvalidDataException("gap "+o.State);break;}}Console.WriteLine($"COST {id}: longest gap between two polls {gap:F2} ms, gen2 collections {GC.CollectionCount(2)-gc}, all GC pauses {(GC.GetTotalPauseDuration()-pause).TotalMilliseconds:F2} ms");}
        Live.Set(vm,"committedSaveExecuted954",-1L);
        for(int n=0;n<25;n++)
        {
            byte[] history=null!;object walked=null!;
            T("shared owners, all",()=>vm.CaptureNativeSharedOwners952());T("  of it: encode shared strings",()=>{foreach(var x in shared.Values)Sys4NativeSaveText948.TryEncode(x,out _,out _);});T("  of it: copy read marks",()=>vm.NativeReadText764.CopyRecords952());T("  of it: copy catalog",()=>vm.NativeCatalogUse952!.Capture());
            T("history, walk",()=>walked=vm.CaptureNativeHistory950());T("history, walk and write",()=>history=vm.CaptureNativeHistory950().Write());
            T("numbered packet, all",()=>live.InspectNativeSave948(null,history));T("  of it: game admission from the index",()=>Sys4NativeGameAdmission711.FromIndex(settings));T("  of it: one copy of the integer bank",()=>globals.NativeValues.AsSpan().ToArray());T("  of it: check for unknown cells",()=>{if(globals.NativePresence.AsSpan(0,1037327).IndexOf((byte)0)>=0)throw new InvalidDataException();});
        }
        for(int n=0;n<8;n++)
        {
            Live.Set(vm,"committedSaveExecuted954",-1L);T("Begin, whole",()=>{if(live.BeginNativeSave952(store,40+n,Time,()=>Sth.BlackFile())!=Store.Admission.Accepted)throw new InvalidDataException("begin");});
            var w=Stopwatch.StartNew();while(!store.AwaitsSharedFiles952&&w.ElapsedMilliseconds<60000)Thread.Sleep(1);T("Poll that supplies the shared files",()=>live.PollNativeSave952());double worst=0;while(true){long at=Stopwatch.GetTimestamp();var r=live.PollNativeSave952();worst=Math.Max(worst,Stopwatch.GetElapsedTime(at).TotalMilliseconds);if(r!=null){if(r.State!=Store.State.Saved)throw new InvalidDataException(r.State+" "+r.Error);break;}Thread.Sleep(1);}T("longest other Poll",()=>{});times["longest other Poll"][^1]=worst;
        }
        foreach(var p in times){var v=p.Value;double first=v[0];v.Sort();Console.WriteLine($"COST {p.Key}: median {v[v.Count/2]:F2} max {v[^1]:F2} first {first:F2} ms");}
        Console.WriteLine("COST counts: shared strings="+shared.Count+" history scripts="+vm.NativeReadText764.ScriptCount);
        store.Close(2000);session.Close();
    }
}
