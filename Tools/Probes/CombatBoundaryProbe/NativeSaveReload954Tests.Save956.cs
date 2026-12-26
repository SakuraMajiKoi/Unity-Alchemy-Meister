using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Live=NativeSaveLive948Tests;
using S=NativeSharedSave952Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;

// 956: real saves through the authored SAVE menu of a restored session, with the
// production save owner, input guard and process owner, across two processes.
// The restored session is built headless, without the Title caller; the Title
// list is tested through its guard functions. Reports: counts, IDs and hashes.
internal static partial class NativeSaveReload954Tests
{
    private const string Mode956="--save956";
    private sealed record Seen956(string[] Failures,int Checks,string Integers,string Strings,string SharedIntegers,string SharedStrings,string Marks,int Money,int Day,int Mode,int Item,int Quantity,Dictionary<int,string> Dat,Dictionary<int,int> Labels,double[] BeginMs,double[] PollMs,double[] TotalMs,double CloseMs,double Seconds,string Place=""); // Place: 968, position and units of Map and Field.

    internal static void Run956(string[] args)
    {
        string root=args[0],output=Path.GetFullPath(args[1]);Directory.CreateDirectory(output);string part=args[2].Length>Mode956.Length?args[2][(Mode956.Length+1)..]:"";
        if(args.Length==5){Child956(root,output,part,args[3],args[4]);return;}
        var c=new S.Checks();var report=new Dictionary<string,object?>();var watch=Stopwatch.StartNew();
        string inputs=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA");var fixtures=Directory.GetFiles(inputs,"*",SearchOption.AllDirectories).OrderBy(p=>p,StringComparer.Ordinal).ToArray();
        string Stamp()=>HashOf(fixtures.Select(p=>p+":"+new FileInfo(p).Length+":"+File.GetLastWriteTimeUtc(p).Ticks));string before=Stamp();
        if(part=="contracts")Contracts956(root,output,c,report);
        else if(part=="story-bytes")Bytes971(root,output,c);
        else if(part=="story"||part.StartsWith("story-",StringComparison.Ordinal))Story971Test(root,output,part,c,report);
        else if(part is "stage-map" or "stage-field"||part.StartsWith("stage-story-",StringComparison.Ordinal)){if(Start956(root,output,part,Path.Combine(output,"Tools","Artifacts",part),c) is {} staged)report["stage"]=staged with{Failures=Array.Empty<string>()};}
        else if(part is "workshop" or "town" or "map" or "field")
        {
            bool town=part=="town";string folder=Path.Combine(output,"Tools","Artifacts",part);if(town)Modes968(c);
            var a=Start956(root,output,part+"-write",folder,c);if(a!=null)
            {
                var files=Directory.GetFiles(folder).Select(p=>Path.GetFileName(p)!).OrderBy(n=>n,StringComparer.Ordinal).ToArray();report["files"]=files;
                c.Check(files.SequenceEqual(new[]{"RT.BAK","RT.DAT","SAVE.BAK","SAVE.DAT","SAVE07.DAT","SAVE07.STH","SAVE123.DAT","SAVE123.STH","owner949"}),"files after process 1: "+string.Join(",",files));
                var b=Start956(root,output,part+"-read",folder,c);if(b!=null)
                {
                    c.Check(b.Integers==a.Integers&&b.Strings==a.Strings,"every saved integer and string returns after the restart");
                    c.Check(b.Money==a.Money&&b.Day==a.Day&&b.Mode==a.Mode&&b.Quantity==a.Quantity&&b.Item==a.Item,"money, day, mode and stock return: "+string.Join("/",b.Money,b.Day,b.Mode,b.Quantity)+" expected "+string.Join("/",a.Money,a.Day,a.Mode,a.Quantity));
                    c.Check(b.Place==a.Place&&(part is "map" or "field")==(a.Place.Length!=0),"position and units return: "+b.Place+" expected "+a.Place);
                    c.Check(b.SharedIntegers==a.SharedIntegers&&b.SharedStrings==a.SharedStrings&&b.Marks==a.Marks,"the shared maps and read marks return, with the slot labels");
                    c.Check(b.Labels.OrderBy(p=>p.Key).SequenceEqual(a.Labels.OrderBy(p=>p.Key)),"the slot labels return: "+string.Join(",",b.Labels));
                    c.Check(b.Dat.OrderBy(p=>p.Key).SequenceEqual(a.Dat.OrderBy(p=>p.Key)),"the slot files are the ones that process 1 wrote");
                    report["process2"]=b with{Failures=Array.Empty<string>()};
                }
                report["process1"]=a with{Failures=Array.Empty<string>()};
            }
        }
        else if(part.StartsWith(Menu970,StringComparison.Ordinal)){if(Start956(root,output,part,Path.Combine(output,"Tools","Artifacts",part),c) is {} loads)report[part]=loads with{Failures=Array.Empty<string>()};}
        else if(part.StartsWith("frames964-",StringComparison.Ordinal))Frames964(root,output,part,c,report);
        else if(part is "failures" or "quit" or "restart" or "loadmenu" or "title" or "pictures" or "notice" or "damaged" or "stop")
        {
            foreach(string kind in part=="quit"?new[]{"quit-early","quit-committed"}:part=="stop"?new[]{"stop-pass","stop-save"}:part=="title"?new[]{"town-title"}:new[]{part})
                if(Start956(root,output,kind,Path.Combine(output,"Tools","Artifacts",kind),c) is {} x)report[kind]=x with{Failures=Array.Empty<string>()};
        }
        else throw new ArgumentException("Unknown Save956 part.");
        c.Check(Stamp()==before,"the imported files are unchanged");report["seconds"]=Math.Round(watch.Elapsed.TotalSeconds,1);
        report["scope"]="Real processes; headless restored sessions with a constructor caller instead of the Title. Production save owner, menu guard, input guard, store and shared profile. No Unity, player, sound device or native run.";
        c.Finish("save956-"+part,output,report);
    }
    private static Seen956? Start956(string root,string output,string kind,string folder,S.Checks c)
    {
        string work=Path.Combine(output,"Children",kind),result=Path.Combine(work,"result.json");Directory.CreateDirectory(work);
        var info=new ProcessStartInfo(Environment.ProcessPath!){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,RedirectStandardOutput=true};
        if(!Path.GetFileNameWithoutExtension(Environment.ProcessPath!).Equals("CombatBoundaryProbe",StringComparison.OrdinalIgnoreCase))info.ArgumentList.Add(typeof(NativeSaveReload954Tests).Assembly.Location); // Started through dotnet by the milestone runner.
        foreach(var x in new[]{root,work,Mode956+":"+kind,folder,result})info.ArgumentList.Add(x);
        using var child=Process.Start(info)!;var error=child.StandardError.ReadToEndAsync();var text=child.StandardOutput.ReadToEndAsync();
        if(!child.WaitForExit(240000)){child.Kill(true);child.WaitForExit();c.Check(false,kind+" timed out\n"+error.Result+text.Result);return null;}
        File.WriteAllText(Path.Combine(work,"stdout.log"),text.Result);File.WriteAllText(Path.Combine(work,"stderr.log"),error.Result);
        if(!File.Exists(result)){c.Check(false,kind+" exit="+child.ExitCode+"\n"+error.Result+text.Result);return null;}
        var seen=JsonSerializer.Deserialize<Seen956>(File.ReadAllText(result))!;c.Count+=seen.Checks;c.Failures.AddRange(seen.Failures.Select(f=>kind+": "+f));
        c.Check(child.ExitCode==0,kind+" exit="+child.ExitCode+"\n"+error.Result);return seen;
    }

    // One session of the process: its own menu, one input route, host passes.
    private sealed partial class Play956:IDisposable
    {
        internal readonly Session Session;private readonly Action<Sys4CanonicalSession> Setup970;internal CanonicalSave956 Route;private Sys4InputSnapshot input=Sys4InputSnapshot.AvailableIdle;
        internal string Folder968="";internal readonly List<string> Effects=new();internal int Shown,HeldPasses;internal Sys4VmTrace? Reset; // The pass that ended with 009.
        internal int[] AtSave=Array.Empty<int>(); // Saved integers while the last 19E was held.
        internal Held968? Held; // 968: shared words, names and random states of the last held 19E.
        internal Sys4Vm Vm=>Session.Vm;internal Sys4CanonicalSession Live=>Session.Client.Session;internal Sys4CanonicalSaveOwner956 Owner=>Live.SaveOwner956!;
        internal Play956(string root,string output,string name,byte[] file,Saves saves,byte[] index,bool town,Action<Sys4CanonicalSession>? early=null,Action<Sys4CanonicalSession,Sys4Script>? loadMenu=null,bool sceneSafety964=false,bool menuLoad970=false)
        {
            Folder968=saves.DirectoryPath;Saves970=saves;Setup970=s=>
            {
                early?.Invoke(s);var save=Sys4CanonicalSaveListingGuard.ValidateSource(s.Closure[Sys4CanonicalSaveListingGuard.Field].Script,s.Closure[Sys4CanonicalSaveListingGuard.Save]);
                var bridge=s.RestoreInputBridge834!;bridge.EnableFieldGuard(s.Core.Vm,s.Closure[Sys4CanonicalSaveListingGuard.Field].Script);bridge.EnableSaveListing(save);bridge.SuppressEnteringConfirm834();
                if(loadMenu!=null){loadMenu(s,save);return;}
                Sys4CanonicalSaveCaller956.Attach(s,save,saves,1,index,menuLoad970?Load970:null);
                s.Core.Vm.ManagedInstruction+=(source,i)=>{if(ReferenceEquals(source,save)&&Sys4CanonicalSaveListingGuard.Forbidden(i)&&i.Opcode!=0x1AF)Effects.Add(i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X"));if(ReferenceEquals(source,save)&&i.Opcode==0x1AF)Shown++;};
            };
            Session=new Session(root,output,name,file,saves.CopyIni(),null!,null!,null,null,"",town,saves.TakeProfile(),Setup970,sceneSafety964);
            Live.Clock!.StopRecordingForDevelopmentLive();
            Route=loadMenu!=null?null!:new CanonicalSave956(Live,Send970,()=>Live.RestoreNativePresents827);
        }
        // 964: after the mode changed in play, the route of the current screen.
        internal void Reroute964(){Route.Dispose();Route=new CanonicalSave956(Live,Send970,()=>Live.RestoreNativePresents827);}
        internal Sys4VmTrace Pass()
        {
            var game=Session.Client.Game;var tick=game.Tick(game.CanonicalWorkPending?default:Live.RestoreInputBridge834!.Observe(input));var t=tick.Trace;
            if(Vm.EngineResetRequested&&t.StopLabel=="native-engine-reset"){Reset=t;return t;}
            if(t.StopLabel==Sys4Vm.NativeLoadHandoffLabel834){Handoff970=true;return t;}
            if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("Save956 stopped: "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+"/"+t.StopLabel);
            if(t.StopLabel==Sys4Vm.NativeSaveCaptureLabel945){HeldPasses++;AtSave=Live956(this);if(Setup970!=null)Strings970=new(NativeSaveLive948Tests.Get<Dictionary<uint,string>>(Vm,"_globalStrings"));Held968.Observe(this);}
            if(!game.CanonicalWorkPending)game.PresentCanonicalFrame();
            if(t.FrameExecutedInstructionCount==0||Sys4CanonicalFrameHost.IsBlockedHostPass(t))Thread.Sleep(1);
            return t;
        }
        internal void Until(Func<bool> done,string what)
        {
            var clock=Stopwatch.StartNew();var seen=new List<string>();
            while(!done())
            {
                if(clock.Elapsed.TotalSeconds>90)throw new TimeoutException("Save956 "+what+": "+string.Join(" ",seen.TakeLast(24)));
                var t=Pass();if(!Handoff970)Route.Step(t);string at=t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X");if(seen.Count==0||!seen.TakeLast(6).Contains(at))seen.Add(at);
            }
        }
        internal void Input(Sys4InputSnapshot value)=>input=value;
        internal void Drive(Func<bool> done,Action<Sys4VmTrace> step,string what)
        {
            var clock=Stopwatch.StartNew();while(!done()){if(clock.Elapsed.TotalSeconds>90)throw new TimeoutException("Save956 "+what);var t=Pass();if(!done())step(t);}
        }
        internal Sys4CanonicalSaveOwner956.Attempt? Save(int slot,bool confirm=true)
        {int before=Owner.Attempts.Count;Route.Save(slot,confirm);Until(()=>Route.Completed,"slot "+slot);return Owner.Attempts.Count>before?Owner.Attempts[^1]:null;}
        internal void Leave(){Route.Leave();Until(()=>Route.Completed,"leave");}
        public void Dispose(){Route?.Dispose();Session.Dispose();}
    }
    private static int[] Live956(Play956 p)=>Live.Get<Sys4IntegerCells>(p.Vm,"_globalIntegers").NativeValues.ToArray().Take((int)p.Session.SavedIntegers).ToArray();
    private static string Strings956(Dictionary<uint,string> s,long count)=>HashOf(s.Where(p=>p.Key<count).OrderBy(p=>p.Key));
    private static string SharedI956(Sys4Vm vm)=>HashOf(Live.Get<Dictionary<uint,int>>(vm,"_currentDataIntegers").OrderBy(p=>p.Key));
    private static string SharedS956(Sys4Vm vm)=>HashOf(Live.Get<Dictionary<uint,string>>(vm,"_currentDataStrings").OrderBy(p=>p.Key));
    private static string Marks956(Sys4Vm vm)=>HashOf(vm.NativeReadText764.CopyRecords952().OrderBy(r=>r.ScriptId).Select(r=>r.ScriptId+":"+string.Join(",",r.Flags)));
    // SAVE@3514..37B8: two strings and six numbers per slot. Lengths and values only.
    private static readonly uint[] LabelWords={0xD7,0x1A9,0x27B,0x34D,0x41F,0x5};
    private static int Labels956(Sys4Vm vm,int slot)
    {
        var ints=Live.Get<Dictionary<uint,int>>(vm,"_currentDataIntegers");var strings=Live.Get<Dictionary<uint,string>>(vm,"_currentDataStrings");
        return LabelWords.Count(k=>ints.ContainsKey(k+(uint)slot))*100+(strings.TryGetValue((uint)slot,out var a)&&a.Length!=0?10:0)+(strings.ContainsKey(0xD2+(uint)slot)?1:0);
    }

    private static void Child956(string root,string output,string kind,string folder,string result)
    {
        if(kind.StartsWith(Menu970,StringComparison.Ordinal)){MenuLoadChild970(root,output,kind,folder,result);return;}
        if(kind.StartsWith("stage-",StringComparison.Ordinal)){StageChild968(root,output,kind,folder,result);return;}
        if(kind.StartsWith("story-",StringComparison.Ordinal)){StoryChild971(root,output,kind,folder,result);return;}
        if(kind.StartsWith("frames964-",StringComparison.Ordinal)){FramesChild964(root,output,kind,folder,result);return;}
        var watch=Stopwatch.StartNew();var c=new S.Checks();checks.Clear();failures.Clear();var log=new List<string>();
        int start=Mode968(kind);bool here=start is Sys4CanonicalRestoreModes837.Map or Sys4CanonicalRestoreModes837.Field855,town=here||start==Sys4CanonicalRestoreModes837.Town,read=kind.EndsWith("-read",StringComparison.Ordinal);
        var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();string inputs=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA"),workspace=Path.GetFullPath(Path.Combine(folder,"..","..",".."));
        Action<Store.Step,string>? disturb=null;
        void Log(string line){lock(log)log.Add(line);}
        var saves=new Saves(new Saves.Request(folder,read?Saves.Test.Load:Saves.Test.Save,7,kind=="pictures"),vfs,index,inputs,workspace,Log,null,(s,p)=>disturb?.Invoke(s,p));
        var store=Live.Get<Store>(saves,"store");Play956? play=null;double closeMs=0;var dat=new Dictionary<int,string>();var labels=new Dictionary<int,int>();
        Seen956 seen=new(Array.Empty<string>(),0,"","","","","",0,0,0,0,0,dat,labels,Array.Empty<double>(),Array.Empty<double>(),Array.Empty<double>(),0,0);
        string Dat(int slot)=>S.Sha(S.Read(Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(slot))));
        void Close(){var clock=Stopwatch.StartNew();saves.Close();closeMs=clock.Elapsed.TotalMilliseconds;}
        try
        {
            c.Check(saves.Seeded==!read,"a new folder is seeded once: "+saves.Seeded);
            if(read)
            {
                // The Title's own questions: is the slot listed, may this row be pressed.
                var listing=new Sys4NativeSaveMetadataListing734(folder,Sys4NativeGameAdmission711.FromIndex(index));
                c.Check(Enumerable.Range(0,210).Where(n=>listing.ReadSlotStatus(n)!=1).SequenceEqual(new[]{7,123}),"exactly the two saved slots are listed");
                var row=listing.ReadSlotMetadata(7);c.Check(row.Status==0&&row.Field(0)==DateTime.Now.Year,"the list shows the local time of the save");
                var admission=saves.Admission(7);c.Check(admission!=null&&admission.DatSha==Dat(7)&&admission.IniSha==saves.IniSha256&&admission.Mode==start,"the slot is admitted from its own bytes: "+admission?.Mode+"/"+admission?.Day);
                c.Check(ReferenceEquals(saves.Admission(7),admission)&&saves.Admission(8)==null&&saves.Admission(200)==null,"one inspection per slot; missing and reserved slots are refused");
            }
            byte[] file=read?saves.ReadSlot(7)!:S.Read(Path.Combine(inputs,"SAVE",start switch{Sys4CanonicalRestoreModes837.Map=>"SAVE02.DAT",Sys4CanonicalRestoreModes837.Field855=>"SAVE01.DAT",Sys4CanonicalRestoreModes837.Town=>"SAVE05.DAT",_=>"SAVE32.DAT"}));
            if(!read)Refused956(c,root,output,folder,vfs,index,inputs,workspace);
            if(kind=="pictures")Plant959(inputs,folder,8);using var locked959=kind=="damaged"?PlantDamaged959(inputs,folder):null;
            play=new Play956(root,output,kind,file,saves,index,town);var vm=play.Vm;
            c.Check(play.Live.RestoredStory964 is{Running:false}&&play.Live.SceneSafety964==null,"the restored session has its story owner, no scene filter"); // user decision 2026-12-24
            c.Throws<InvalidOperationException>(()=>saves.TakeProfile(),"one start profile per process");
            int Item()=>int.Parse(File.ReadAllText(Path.Combine(output,"..",kind.Replace("-read","-write"),"item.txt")));
            Seen956 See(int item)=>seen with{Integers=HashOf(play!.AtSave),Strings=Strings956(Live.Get<Dictionary<uint,string>>(vm,"_globalStrings"),play!.Session.SavedStrings),Money=play.Session.G(Money),Day=play.Session.G(Day),Mode=play.Session.G(0),Item=item,Quantity=play.Session.G(Stock+(uint)item),Place=here?Place968(start,n=>play!.AtSave[n]):""};
            void Saved(Sys4CanonicalSaveOwner956.Attempt? a,int slot,bool existed)
            {
                c.Check(a is{Result:0,Picture:0,Black:false}&&a.Slot==slot&&a.Existed==existed&&a.Outcome!.State==Store.State.Saved,"slot "+slot+" saved, replaced="+existed+": "+a?.Outcome?.State+"/"+a?.Outcome?.Reason+" "+a?.Refusal+" "+a?.Outcome?.Error);
                c.Check(play!.Route.Idle!="SAVE.BIN","the authored menu closes after the save: "+play.Route.Idle);c.Check(Labels956(vm,slot)==611,"the script stored the labels of slot "+slot+": "+Labels956(vm,slot));
                c.Check(File.Exists(Path.Combine(folder,Path.ChangeExtension(Sys4NativeSaveListing.SlotFileName(slot),"STH")))&&a?.Outcome?.DataSha256==Dat(slot),"slot "+slot+": both files are published");dat[slot]=Dat(slot);
            }
            if(read)
            {
                var loaded=play.Session.Loaded!;int item=Item();
                var held=File.ReadAllLines(Path.Combine(output,"..",kind.Replace("-read","-write"),"integers.txt")).Select(int.Parse).ToArray();var differ=Enumerable.Range(0,held.Length).Where(n=>held[n]!=loaded.Integers[n]).ToArray();
                c.Check(held.Length==play.Session.SavedIntegers&&differ.Length==0,"all "+held.Length+" saved integers equal the held state; different: "+differ.Length+" "+string.Join(" ",differ.Take(24).Select(n=>n.ToString("X")+":"+held[n]+">"+loaded.Integers[n])));
                seen=seen with{Integers=HashOf(loaded.Integers.Take((int)play.Session.SavedIntegers)),Strings=Strings956(loaded.Strings,play.Session.SavedStrings),Money=loaded.Integers[Money],Day=loaded.Integers[Day],Mode=loaded.Integers[0],Item=item,Quantity=loaded.Integers[Stock+(uint)item],
                    SharedIntegers=SharedI956(vm),SharedStrings=SharedS956(vm),Marks=Marks956(vm),Place=here?Place968(start,n=>loaded.Integers[n]):""};
                foreach(int slot in new[]{7,123}){labels[slot]=Labels956(vm,slot);dat[slot]=Dat(slot);}
                // SAVE compares G[5+slot] with G[3D401F] before it loads a slot.
                c.Check(vm.TryReadNativeSharedInteger762(5+7,out int blocked)&&vm.TryGetGlobalInteger(0x3D401F,out int own)&&blocked<=own,"the script's own load check passes for slot 7");
                if(here){Loaded968(c,play,start,file);Act968(c,play,start,"after the load");}
                if(!town)play.Session.Synthesize();
                Saved(play.Save(7),7,true);if(here)Again968(c,play,start,file,saves.ReadSlot(7)!);if(kind=="field-read"){play.Leave();Act968(c,play,start,"at the end",true);}dat.Clear();foreach(var p in seen.Dat)dat[p.Key]=p.Value; // An ordinary action and one more save in the new process.
                seen=seen with{Dat=new(){[7]=saves.Admission(7)==null?"":File.ReadAllText(Path.Combine(output,"..",kind.Replace("-read","-write"),"dat7.txt")),[123]=Dat(123)}};
                c.Check(Dat(7)!=S.Sha(file),"the second process replaced slot 7");
            }
            else if(kind is "workshop-write" or "town-write" or "map-write" or "field-write")
            {
                int item=0;if(!town)(item,_)=play.Session.Synthesize();File.WriteAllText(Path.Combine(output,"item.txt"),item.ToString());
                c.Check(play.Save(7,false)==null&&(!play.Route.Asked||play.Route.Idle=="SAVE.BIN"),"No at the authored question saves nothing: asked="+play.Route.Asked);
                c.Check(!File.Exists(Path.Combine(folder,"SAVE07.DAT")),"still no slot file");
                Saved(play.Save(7),7,false);c.Check(play.HeldPasses>0&&vm.NativeSaveCompletions956==1&&vm.NativeSavePictureResults956==1,"one held command, one result, one picture result");
                string first=Dat(7);if(here)Original968(c,play,output,file,saves.ReadSlot(7)!);
                Saved(play.Save(123),123,false);
                play.Leave();if(here){Act968(c,play,start,"before the last save");Unloadable968(c,play,start,folder);}if(!town)play.Session.Synthesize();
                Saved(play.Save(7),7,true);c.Check(Dat(7)!=first,"the overwritten slot has new content");
                int refused968=play.Owner.Attempts.Count(a=>a.Result==4);c.Check(play.Effects.Count(e=>e=="19E@33F0")==3+refused968&&play.Effects.Count(e=>e=="1AE@34C0")==3&&play.Effects.Count(e=>e=="3@36CC")==3,"three complete authored saves: "+string.Join(" ",play.Effects.GroupBy(e=>e).Select(g=>g.Key+"x"+g.Count())));
                play.Leave();c.Check(play.Route.Idle==Sys4CanonicalRestoreModes837.Source855(start),"back in the main menu: "+play.Route.Idle);
                // What slot 7 holds is the state at its save; nothing changed since.
                seen=See(item);File.WriteAllText(Path.Combine(output,"dat7.txt"),Dat(7));File.WriteAllLines(Path.Combine(output,"integers.txt"),play.AtSave.Select(n=>n.ToString()));
                Close();var closing=saves.LastClosing;c.Check(closing is{State:Store.State.Saved}&&closing.SharedSha256==S.Sha(S.Read(Path.Combine(folder,"SAVE.DAT"))),"quitting writes the shared files once more: "+closing?.State+"/"+closing?.Reason+" "+closing?.Error);
                seen=seen with{SharedIntegers=SharedI956(vm),SharedStrings=SharedS956(vm),Marks=Marks956(vm)};foreach(int slot in new[]{7,123})labels[slot]=Labels956(vm,slot);
            }
            else if(kind=="notice")Notice959(c,play,saves,folder,vfs,d=>disturb=d,Saved);
            else if(kind is "stop-pass" or "stop-save"){StopWords964(c);Stop964(c,play,saves,store,folder,kind,d=>disturb=d,Saved);}
            else if(kind=="damaged")Damaged959(c,play,saves,folder,locked959!,Saved);
            else if(kind=="pictures")Pictures959(c,play,saves,folder,Saved);
            else if(kind=="failures")Failures956(c,play,store,folder,d=>disturb=d,Saved);
            else if(kind=="loadmenu"){Saved(play.Save(123),123,false);Saved(play.Save(7),7,false);saves.Finish(true);play.Dispose();LoadMenu956(c,root,output,saves,index,folder,Log);
                c.Count+=checks.Count;c.Failures.AddRange(failures);File.WriteAllText(result,JsonSerializer.Serialize(seen with{Checks=c.Count,Failures=c.Failures.ToArray()}));return;}
            else if(kind=="restart")
            {
                Saved(play.Save(0),0,false);string ints=SharedI956(vm),strings=SharedS956(vm),marks=Marks956(vm);var old=play;int origin=old.Session.G(Day);
                saves.Finish(true);c.Check(saves.LastClosing is{State:Store.State.Saved},"009 writes the shared files: "+saves.LastClosing?.State);
                c.Check(ReferenceEquals(vm.NativeSharedOrigin952,old.Vm.NativeSharedOrigin952)&&!old.Owner.Saving,"the old session has no open save");old.Dispose();
                play=new Play956(root,output,"next",saves.ReadSlot(0)!,saves,index,false);var next=play.Vm;
                c.Check(SharedI956(next)==ints&&SharedS956(next)==strings&&Marks956(next)==marks&&Labels956(next,0)==611,"the next session continues with the running shared state");
                vm=next;c.Check(play.Session.G(Day)==origin,"the loaded slot holds the saved day");Saved(play.Save(199),199,false);Saved(play.Save(0),0,true);
            }
            else if(kind=="town-title")
            {
                // The authored way: the Title entry of the Town menu ends in opcode 009, then production Restart.
                Saved(play.Save(7),7,false);play.Leave();var old=play;int day=old.Session.G(Day),money=old.Session.G(Money);
                old.Route.Title();old.Until(()=>old.Reset!=null,"009");var stop=old.Reset!;
                c.Check(stop.ActiveScriptName=="MENU.BIN"&&stop.StopByteOffset==0x70C&&vm.EngineResetRequestCount==1,"the Title entry reaches 009: "+stop.ActiveScriptName+"/"+stop.StopByteOffset.ToString("X")+" asked="+old.Route.Asked);
                saves.Restart(vm);string ints=SharedI956(vm),strings=SharedS956(vm),marks=Marks956(vm);
                c.Check(saves.LastClosing is{State:Store.State.Saved}&&saves.LastClosing.SharedSha256==S.Sha(S.Read(Path.Combine(folder,"SAVE.DAT"))),"009 writes the shared files: "+saves.LastClosing?.State+"/"+saves.LastClosing?.Reason);old.Dispose();
                play=new Play956(root,output,"next",saves.ReadSlot(7)!,saves,index,true);var next=vm=play.Vm;
                c.Check(SharedI956(next)==ints&&SharedS956(next)==strings&&Marks956(next)==marks&&Labels956(next,7)==611,"the next session continues with the running shared state");
                c.Check(play.Session.G(Day)==day&&play.Session.G(Money)==money,"the loaded slot holds the saved day and money");Saved(play.Save(8),8,false);
            }
            else Quit956(c,play,saves,store,folder,kind,d=>disturb=d);
            var attempts=play.Owner.Attempts;
            Close();c.Check(!Directory.GetFiles(folder).Any(p=>p.EndsWith("952",StringComparison.Ordinal)||p.EndsWith("partial949",StringComparison.Ordinal)),"no temporary file is left");
            bool gate=false;try{play.Session.Client.Game.ValidateNativeSavePolicy();}catch(InvalidOperationException){gate=true;}c.Check(gate,"the shipping save gate stays closed");
            seen=seen with{BeginMs=attempts.Select(a=>Math.Round(a.BeginMs,1)).ToArray(),PollMs=attempts.Select(a=>Math.Round(a.LongestPollMs,1)).ToArray(),TotalMs=attempts.Select(a=>Math.Round(a.TotalMs,1)).ToArray(),CloseMs=Math.Round(closeMs,1)};
            play.Session.Client.Dispose();c.Check(play.Session.Client.Lifetime.Complete&&play.Session.Client.Sound.Retired729,"all owners retire");
        }
        finally{try{saves.Close();}finally{File.WriteAllLines(Path.Combine(output,"log.txt"),log);}}
        c.Count+=checks.Count;c.Failures.AddRange(failures);
        File.WriteAllText(result,JsonSerializer.Serialize(seen with{Checks=c.Count,Failures=c.Failures.ToArray(),Seconds=Math.Round(watch.Elapsed.TotalSeconds,1)}));
    }
    // The authored Load menu over the own folder, with the owners that the Title
    // uses. SAVE.BIN is the same script; here a restored Workshop opens it. The
    // route stops at the load command itself, where the Title host takes over.
    private sealed class LoadReached956:Exception{}
    private static void LoadMenu956(S.Checks c,string root,string output,Saves saves,byte[] index,string folder,Action<string> log)
    {
        const int wanted=123;int admissions=0,chosen=-1;bool Admits(int slot){admissions++;return saves.Admission(slot)!=null;}var calls=new List<string>();Sys4NativeSaveMetadataListing734? listing=null;
        using var play=new Play956(root,output,"menu",saves.ReadSlot(7)!,saves,index,false,null,(s,save)=>
        {
            var vm=s.Core.Vm;listing=new Sys4NativeSaveMetadataListing734(folder,Sys4NativeGameAdmission711.FromIndex(index));vm.AttachNativeSaveListing(listing);
            vm.AttachNativeSaveThumbnail735(Sys4CanonicalSaveCaller956.Thumbnails(s,saves,1,false));s.RestoreInputBridge834!.EnableOwnLoads956(vm,save,Admits);
            vm.ManagedInstruction+=(source,i)=>
            {
                if(!ReferenceEquals(source,save)||!Sys4CanonicalSaveListingGuard.Forbidden(i)||i.Opcode==0x1AF&&i.ByteOffset==0x6C5C)return;
                chosen=Sys4CanonicalSaveCaller956.LoadSlot(vm,Admits);calls.Add(i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X")+"="+chosen);
                if(Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,i,chosen)||Sys4CanonicalLoadCaller736.ConfirmationCallAllowed(vm,i,chosen))return;
                if(i.Opcode==0x1A1&&i.ByteOffset==0x2D28)throw new LoadReached956();
                throw new InvalidOperationException("Load menu effect refused: "+calls[^1]);
            };
        });
        var vm=play.Vm;var bridge=play.Live.RestoreInputBridge834!;var trace=new RouteTrace(vm);RouteTableClick? click=null;int passes=0,mark=-1;string open="";
        int L(uint key)=>vm.TryGetLocalInteger(key,out int n)?n:vm.ReadReplayOperand698(new Sys4Argument(9,key));
        bool Idle(Sys4VmTrace t,string name,int at)=>t.ActiveScriptName==name&&CanonicalRoutePass570.IsAuthoredShortSleep(t,at);
        play.Drive(()=>open=="SAVE.BIN",t=>
        {
            passes++;if(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;if(Idle(t,"SAVE.BIN",0xB0C)){open="SAVE.BIN";return;}
            if(click!=null&&!click.Complete){click.Step(vm,trace,passes);return;}if(play.Live.RestoreNativePresents827<=mark)return;
            if(Idle(t,"STUDIO.BIN",0x10C0)&&open==""){open="system";click=new RouteTableClick("System",CanonicalWorkshop674.Point(L,4,0,0xCC,4,0x68,0x25C),4,1,play.Input);}
            else if(Idle(t,"STUDIO5.BIN",0x1C8)&&open=="system"){open="load";click=new RouteTableClick("System Load",CanonicalWorkshop674.Point(L,1,1,5,0x195,0x1F9,0),1,1,play.Input);}
            else return;mark=play.Live.RestoreNativePresents827;click.Step(vm,trace,passes,false);
        },"load menu");
        trace.Detach();c.Check(vm.TryGetGlobalInteger(0xFD40F,out int action)&&action==1,"the script opened its Load side");
        int page=play.Session.G(0x4F1);bool Allowed(int hit)=>Sys4CanonicalSaveCaller956.LoadEntryAllowed(vm,hit,Admits);
        c.Check(Enumerable.Range(0,10).All(row=>Allowed(row)==(page*10+row is 7 or 123)),"on page "+page+" only saved slots answer to a press");
        c.Check(Enumerable.Range(31,4).All(mode=>!Allowed(mode))&&Allowed(35)&&Allowed(10),"delete, copy and move stay closed; cancel and pages are open");
        c.Check(!Sys4CanonicalSaveCaller956.SaveEntryAllowed(vm,7),"the Save rule does not open the Load side");
        var route=new CanonicalTitleLoad736(vm,bridge,play.Input,false,log,wanted);bool reached=false;
        try{play.Drive(()=>false,t=>route.Observe(t,true),"row and question");}catch(Exception e)when(e is LoadReached956||e.InnerException is LoadReached956){reached=true;}
        c.Check(reached&&chosen==wanted,"page, row and the authored question reach the load command for slot "+wanted+": "+string.Join(" ",calls));
        var admission=saves.Admission(wanted)!;byte[] dat=saves.ReadSlot(wanted)!,ini=saves.CopyIni();admission.RequireInput(wanted,dat,ini);
        c.Check(admission.DatSha==S.Sha(dat)&&admission.IniSha==saves.IniSha256&&listing!.ReadSlotStatus(wanted)==0,"its facts come from the file itself");
        c.Check(saves.Admission(8)==null&&admissions>0,"a missing slot is never admitted");
    }
    // Four ways to fail, each followed by a working save in the same menu.
    private static void Failures956(S.Checks c,Play956 play,Store store,string folder,Action<Action<Store.Step,string>?> set,Action<Sys4CanonicalSaveOwner956.Attempt?,int,bool> saved)
    {
        var vm=play.Vm;string Files()=>HashOf(Directory.GetFiles(folder).OrderBy(p=>p,StringComparer.Ordinal).Where(p=>!p.EndsWith("owner949",StringComparison.Ordinal)).Select(p=>p+":"+S.Sha(S.Read(p))));
        void Failed(string id,int slot,Store.State state,Action<Store.Step,string> how)
        {
            string files=Files(),labels=SharedS956(vm);int effects=play.Effects.Count(e=>e=="1AE@34C0"),done=vm.NativeSaveCompletions956;
            set(how);var a=play.Save(slot);set(null);
            c.Check(a is{Result:4}&&a.Outcome?.State==state,id+": result 4, "+state+", got "+a?.Result+"/"+a?.Outcome?.State+"/"+a?.Outcome?.Reason+" "+a?.Outcome?.Error?.GetType().Name);
            c.Check(play.Route.Idle=="SAVE.BIN"&&vm.NativeSaveCompletions956==done+1,id+": the script got its result and the menu stays open: "+play.Route.Idle);
            c.Check(play.Effects.Count(e=>e=="1AE@34C0")==effects&&SharedS956(vm)==labels,id+": no picture command and no label");c.Check(Files()==files,id+": the folder is unchanged");
        }
        Failed("disk full",0,Store.State.Failed,(s,p)=>{if(s==Store.Step.DataChunk)throw new IOException("Injected disk error",unchecked((int)0x80070070));});
        saved(play.Save(0),0,false);
        Failed("disk error while replacing",0,Store.State.Failed,(s,p)=>{if(s==Store.Step.DataChunk&&Path.GetFileName(p).StartsWith("SAVE.DAT.",StringComparison.Ordinal))throw new IOException("Injected disk error");});
        Failed("cancelled",0,Store.State.Cancelled,(s,_)=>{if(s==Store.Step.DataFlushed)store.Cancel();});
        saved(play.Save(0),0,true);
        // The picture owner refuses: the slot is saved, without a picture.
        var picture=Live.Get<Sys4NativeSaveThumbnailCapture955>(play.Owner,"picture");
        typeof(Sys4NativeSaveThumbnailCapture955).GetMethod("Refuse",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.Invoke(picture,new object[]{"injected by the test"});
        int shown=vm.NativeSavePictureResults956;var b=play.Save(31);
        c.Check(b is{Result:0,Picture:2}&&b.Outcome is{State:Store.State.Saved,ThumbnailMissing:true},"picture error: the slot is saved with result 0, picture result 2: "+b?.Result+"/"+b?.Picture+"/"+b?.Outcome?.State);
        c.Check(vm.NativeSavePictureResults956==shown+1&&play.Route.Idle!="SAVE.BIN"&&File.Exists(Path.Combine(folder,"SAVE31.DAT"))&&!File.Exists(Path.Combine(folder,"SAVE31.STH"))&&Labels956(vm,31)==611,"picture error: the script finishes the save: "+play.Route.Idle);
        // A scene filter that hides the records while the save runs turns the picture black. Without a filter no
        // session writes a black picture (user decision 2026-12-24; before: a session without its story refusal).
        var host=play.Live.Host;var records=host.SuppressPhysicalRecords691;host.SuppressPhysicalRecords691=()=>true;
        try
        {
            var black=play.Save(32);c.Check(black is{Result:0,Black:true}&&S.Read(Path.Combine(folder,"SAVE32.STH")).AsSpan().SequenceEqual(Sys4NativeSaveThumbnail955.BlackFile()),"a session with hidden records saves a black picture: "+black?.Black);
        }
        finally{host.SuppressPhysicalRecords691=records;}
        saved(play.Save(33),33,false);c.Check(!S.Read(Path.Combine(folder,"SAVE33.STH")).AsSpan().SequenceEqual(Sys4NativeSaveThumbnail955.BlackFile()),"an ordinary save has its real picture again");
        // A file that the list did not show is never replaced.
        int before=play.Owner.Attempts.Count;play.Route.Save(44);bool planted=false;
        play.Until(()=>{if(!planted&&play.Effects.Count!=0&&play.Vm.NativeSaveCapturePending945&&play.Owner.Attempts.Count==before){File.WriteAllBytes(Path.Combine(folder,"SAVE44.DAT"),new byte[]{1});planted=true;}return play.Route.Completed;},"slot 44");
        var foreign=play.Owner.Attempts[^1];c.Check(planted&&foreign is{Result:4,Existed:false}&&foreign.Outcome?.Reason==Store.Reason.SlotExists&&new FileInfo(Path.Combine(folder,"SAVE44.DAT")).Length==1,"a foreign file that appeared is kept: "+planted+"/"+foreign.Outcome?.Reason);File.Delete(Path.Combine(folder,"SAVE44.DAT"));
    }
    private static void Quit956(S.Checks c,Play956 play,Saves saves,Store store,string folder,string kind,Action<Action<Store.Step,string>?> set)
    {
        bool committed=kind=="quit-committed";using var held=new ManualResetEventSlim(false);using var arrived=new ManualResetEventSlim(false);
        // Quit while the worker writes the numbered file, or while it publishes.
        set((s,p)=>{if(!arrived.IsSet&&(committed?s==Store.Step.IntentWritten&&p.EndsWith(".commit952",StringComparison.Ordinal):s==Store.Step.DataFlushed)){arrived.Set();held.Wait(30000);}});
        play.Route.Save(5);play.Until(()=>arrived.IsSet,"worker did not reach the step");c.Check(play.Owner.Saving&&play.Vm.NativeSaveCapturePending945,"the save runs");
        var release=new Thread(()=>{Thread.Sleep(200);held.Set();});release.Start();saves.Close();release.Join();set(null);
        var a=play.Owner.Attempts[^1];c.Check(a.Retired&&a.Outcome?.State==(committed?Store.State.Saved:Store.State.Cancelled),kind+": "+a.Outcome?.State+"/"+a.Outcome?.Reason+" "+a.Refusal);
        c.Check(File.Exists(Path.Combine(folder,"SAVE05.DAT"))==committed&&File.Exists(Path.Combine(folder,"SAVE05.STH"))==committed,kind+": the slot exists only when it was committed");
        c.Check(saves.LastClosing==null,"no second shared write while the command is held");
        var again=Store.OpenIsolatedTest(true,folder);c.Check(again.Recover().Count==0,kind+": nothing to recover");again.Close(0);
    }
    // Folder and flag rules, before the session starts.
    private static void Refused956(S.Checks c,string root,string output,string folder,LegacyGameVfs vfs,byte[] index,string inputs,string workspace)
    {
        void No(string id,string path)=>c.Throws<IOException>(()=>new Saves(new Saves.Request(path,Saves.Test.Save,0),vfs,index,inputs,workspace,_=>{}),id);
        No("a folder outside Tools/Artifacts",Path.Combine(workspace,"Elsewhere"));No("the open folder of this process",folder);
        c.Throws<FileNotFoundException>(()=>new Saves(new Saves.Request(Path.Combine(workspace,"Tools","Artifacts","x"),Saves.Test.Save,0),vfs,index,output,workspace,_=>{}),"missing imported settings");
        c.Check(!Directory.Exists(Path.Combine(workspace,"Elsewhere"))&&!Directory.Exists(Path.Combine(workspace,"Tools","Artifacts","x")),"a refused folder is not created");
    }

    private static void Contracts956(string root,string output,S.Checks c,Dictionary<string,object?> report)
    {
        const string T="--canonical-title-development",M="--canonical-title-restore835-manual",G="--canonical-title-restore836-startup-test",U=Saves.Flag,O="--canonical-original-slot=32";string R=Saves.RootFlag+@"D:\x",TS=Saves.TestFlag+"save:7",TL=Saves.TestFlag+"load:7";
        c.Check(Saves.ReadRequest(new[]{T,M,O})==null&&Saves.ReadRequest(Array.Empty<string>())==null,"without the flag nothing is requested");
        c.Check(Saves.ReadRequest(new[]{T,M,U}) is{IsolatedRoot:null,Test:Saves.Test.None}&&Saves.ReadRequest(new[]{T,M,U,O})!=null,"user profile, with and without an original slot");
        c.Check(Saves.ReadRequest(new[]{T,G,R,TS,O}) is{IsolatedRoot:@"D:\x",Test:Saves.Test.Save,Slot:7}&&Saves.ReadRequest(new[]{T,G,R,TL}) is{Test:Saves.Test.Load,Slot:7}&&Saves.ReadRequest(new[]{T,G,R,Saves.TestFlag+"title:7",O}) is{Test:Saves.Test.Title,Slot:7},"agent profiles");
        // Every run shows the pictures; only the player's own filter narrows the list, and the older launchers' option changes nothing (user decision 2026-12-24).
        c.Check(Saves.ReadRequest(new[]{T,M,U,Saves.PicturesFlag}) is{SceneSafety:false,IsolatedRoot:null}&&Saves.ReadRequest(new[]{T,M,U}) is{SceneSafety:false}&&Saves.ReadRequest(new[]{T,M,U,Saves.PicturesFlag,"--registered-scene-safety"}) is{SceneSafety:true}&&Saves.ReadRequest(new[]{T,G,R,TS,O,Saves.PicturesFlag}) is{SceneSafety:false},"the pictures need no option; the filter is the player's own");
        c.Check(Saves.ReadRequest(new[]{T,M,Saves.PicturesFlag})==null,"the old option alone requests nothing");
        foreach(var (id,args) in new (string,string[])[]{("pictures twice",new[]{T,M,U,Saves.PicturesFlag,Saves.PicturesFlag}),("no Title",new[]{M,U}),("no startup",new[]{T,U}),("user folder in a guarded test",new[]{T,G,U}),("user folder with a test",new[]{T,M,U,TS,O}),("both folders",new[]{T,M,U,R}),("twice",new[]{T,M,U,U}),
            ("test without a folder",new[]{T,G,TS,O}),("title test without original",new[]{T,G,R,Saves.TestFlag+"title:7"}),("guarded without a test",new[]{T,G,R,O}),("test in the manual startup",new[]{T,M,R,TL}),("save test without original",new[]{T,G,R,TS}),("load test with original",new[]{T,G,R,TL,O}),("slot 200",new[]{T,G,R,Saves.TestFlag+"load:200"}),
            ("negative slot",new[]{T,G,R,Saves.TestFlag+"load:-1"}),("unknown option",new[]{T,M,U+"x"}),("pinned profile",new[]{T,M,U,"--canonical-original-workshop873"}),("second load",new[]{T,M,U,"--canonical-restore-second-load932"}),("batch",new[]{T,M,U,"-batchmode"}),("user presentation",new[]{T,M,U,"--user-room"})})
            c.Throws<ArgumentException>(()=>Saves.ReadRequest(args),"flags refused: "+id);
        report["flags"]=new[]{Saves.Flag,Saves.RootFlag,Saves.TestFlag};
    }
}
