using System.Diagnostics;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Live=NativeSaveLive948Tests;
using S=NativeSharedSave952Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;

// 974: the runs behind the Save row of a New Game. Script names, counts and hashes only.
//  save        START, first message of the opening story, save slot 7, one refused save, three messages further
//  read:DIR    a second process: the same slot from the folder of that run
//  load:NAME   save, load a user save (userN) out of the New Game, then the own save back out of that session
//  loadahead:NAME  the same with the load-ahead helper of the player
//  refuse      a damaged file and a failure after the complete candidate: the New Game goes on
//  again       return to the Title by 009, a second New Game, save and load there
//  field       the whole opening up to the first Field: save there
//  drive       the driver of the player run --canonical-drive972=newgame, in real time from the Title on
internal static partial class NativeSaveReload954Tests
{
    private static void Drive974(S.Checks c,string root,string output,IReadOnlyVfs vfs,byte[] index,Saves saves,ref Fresh974? started)
    {
        saves.ShowNotice959=null; // As in the player's tests: a notice is only a line of the log.
        var f=started=new Fresh974(root,vfs,saves);Host974(f,saves,index);f.Session.Creator.EnableOnDemandKind0(()=>f.Session.Keys.Next()); // As the player's Title profile.
        var opening=new CanonicalFieldInitialization642(f.Client,f.Device,s=>f.Staged=s,true);var watch=Stopwatch.StartNew();
        while(true){var t=f.Pass();if(t.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,1052))break;opening.Observe(t);if(watch.Elapsed.TotalSeconds>60)throw new TimeoutException("Title");}
        opening.Dispose();f.Device.ConsumeEdges();f.Vm.FlushNativeInput();f.Client.DevelopmentTiming!.CompleteInitialization(f.Vm.TimerState);f.Client.Game.StopRecordingCanonicalDevelopmentInputs(); // HandOff.
        Play956? play=null;var setup=Play956.Menu974(saves,index,()=>play!);Sys4CanonicalRestoreOutcome834? outcome=null;State? loaded=null;var (sound,files)=Session.Hosts974(root,vfs,index);
        f.Loads=(source,at,slot)=>saves.LoadFromStarted974(source,at,slot,()=>
        {
            var boundary=Sys4NativeLoadBoundary737.Prepare(f.Vm,source,at,vfs,saves.ReadSlot(slot)!,saves.CopyIni(),Budget,Budget,f.Device,f.Session.Core.View,slot,saves.Admission(slot));loaded=Session.Values974(boundary.Preparation.Candidate);
            var next=Sys4CanonicalRestoreClient832.Prepare(boundary.Preparation,boundary.Runtime788,boundary.CallerAudio,()=>sound(boundary.Preparation),files,f.Client.Catalog!.CreateInputs(),f.Session.Fonts!.Catalog.Capture794(Budget),beforeFirst834:setup,prepareHostInput834:true);
            outcome=new Sys4CanonicalRestoreOutcome834(next);boundary.RequireCallerUnchanged();f.Vm.RequestNativeLoadHandoff834(boundary,outcome);
        });
        // The prelude checks of the player's host at 1A1 (742, 744, 745, 746): their start is the first D5@8138 of SAVE.BIN after its last D3@80EC.
        (int Origin,int Flush,int Poll,int Sort)? prelude=null;var parts=new List<string>();watch.Restart();var vm=f.Vm;
        vm.ManagedInstruction+=(script,i)=>
        {
            if(!ReferenceEquals(script,f.Session.Closure[Sys4CanonicalSaveListingGuard.Save].Script))return;
            if(i.Opcode==0xD3&&i.ByteOffset==0x80EC)prelude=null;
            if(i.Opcode==0xD5&&i.ByteOffset==0x8138){if(prelude==null)Console.WriteLine("PRELUDE974 part="+parts.LastOrDefault());prelude??=(vm.TimerState.TimedBranchOriginSamples742,vm.TimedBranchInputFlushCount744,vm.TimedBranchManagerPollCount745,vm.NativeTimedSortCount746);}
            if(i.Opcode==0x1A1&&i.ByteOffset==0x2D28)c.Check(prelude is {} p&&vm.TimerState.TimedBranchOriginSamples742-p.Origin==1&&vm.TimedBranchInputFlushCount744-p.Flush==1&&vm.TimedBranchManagerPollCount745-p.Poll>0&&vm.TimedBranchManagerPollCount745-p.Poll>=vm.TextState.NativeField63984&&vm.NativeTimedSortCount746-p.Sort==1,"the host's prelude checks at 1A1: "+prelude+" now "+(vm.TimerState.TimedBranchOriginSamples742,vm.TimedBranchInputFlushCount744,vm.TimedBranchManagerPollCount745,vm.NativeTimedSortCount746)+" cursor="+vm.TextState.NativeField63984+" rows="+vm.LastNativeTimedSortRows746+"/"+vm.TextState.TimedBranches.Count+" pending="+vm.NativeInputCallbacks?.PendingMask);
        };
        using(var drive=new CanonicalNewGame974(f.Client,f.Device,s=>f.Staged=s,()=>f.Published,7,slot=>saves.ReadSlot(slot) is {} file?Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(file)).ToLowerInvariant():"",Console.WriteLine))
            while(true){var t=f.Pass();if(t.StopLabel==Sys4Vm.NativeLoadHandoffLabel834)break;drive.Step(t);if(parts.Count==0||parts[^1]!=drive.Part){parts.Add(drive.Part);Console.WriteLine("PART974 "+drive.Part+" seconds="+watch.Elapsed.TotalSeconds.ToString("F1"));}}
        c.Check(string.Join(",",parts)=="title,opening,save,refusal,load","parts of the driver: "+string.Join(",",parts));c.Check(!File.Exists(Path.Combine(saves.DirectoryPath,Sys4NativeSaveListing.SlotFileName(8))),"the refused slot has no file");
        outcome!.RequireReady();outcome.Claim();saves.RetireForLoad970();f.Dispose();started=null;saves.CommitLoad970();
        play=new Play956(new Session(root,output,"out",vfs,index,outcome.Client,loaded!),saves,setup);
        try{var at=Waiting971(play);string state=CanonicalStoryLoad972.State(play.Live),message=CanonicalStoryLoad972.Message(play.Live);c.Check(state==CanonicalNewGame974.State&&message==CanonicalNewGame974.Message,"the loaded message is the saved one: "+state+" "+message+" expected "+CanonicalNewGame974.State+" "+CanonicalNewGame974.Message);Console.WriteLine("DRIVE974 seconds="+watch.Elapsed.TotalSeconds.ToString("F1")+" at="+at.ActiveScriptName);}
        finally{saves.Finish(false);play.Dispose();}
    }
    private sealed partial class Play956
    {
        // The session that a load out of a New Game built, after its handover.
        internal Play956(Session session,Saves saves,Action<Sys4CanonicalSession> setup)
        {
            Folder968=saves.DirectoryPath;Saves970=saves;Setup970=setup;Session=session;Live.Clock!.StopRecordingForDevelopmentLive();
            Route=new CanonicalSave956(Live,Send970,()=>Live.RestoreNativePresents827);
        }
        internal static Action<Sys4CanonicalSession> Menu974(Saves saves,byte[] index,Func<Play956> play)=>s=>
        {
            var field=s.Closure[Sys4CanonicalSaveListingGuard.Field];var save=Sys4CanonicalSaveListingGuard.ValidateSource(field.Script,s.Closure[Sys4CanonicalSaveListingGuard.Save]);
            var bridge=s.RestoreInputBridge834!;bridge.EnableFieldGuard(s.Core.Vm,field.Script);bridge.EnableSaveListing(save);bridge.SuppressEnteringConfirm834();
            Sys4CanonicalSaveCaller956.Attach(s,save,saves,1,index,(source,at,slot)=>play().Load970(source,at,slot));
        };
    }
    // One moment: place, message, records, music, saved cells and the pictures on the screen.
    private sealed record Moment974(string Place,string Message,string Music,int[] Integers,string Strings,string[] Pictures)
    {internal string State=>HashOf(Integers)+"/"+Strings;}
    private static Moment974 See974(Sys4CanonicalSession live,Func<Sys4VmTrace> pass,Action<Sys4InputSnapshot> input,Sys4VmTrace at,int integers,long strings)
    {
        var vm=live.Core.Vm;var pixels=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];var shown=new HashSet<string>();
        input(new Sys4InputSnapshot(true,false,false,false,4,4));var clock=Stopwatch.StartNew();
        while(clock.ElapsedMilliseconds<1600){pass();if(clock.ElapsedMilliseconds>500){live.CaptureNativeRestorePresentation897(pixels);shown.Add(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pixels),0,8));}}
        input(Sys4InputSnapshot.AvailableIdle);var log=vm.CaptureNativeHistory950().Records.ToArray();var cells=Live.Get<Sys4IntegerCells>(vm,"_globalIntegers");var ints=new int[integers];for(int n=0;n<integers;n++)ints[n]=cells.ValueOrZero((uint)n);
        var returns=Contexts971(vm).Where(x=>x.StartsWith("0:",StringComparison.Ordinal)||x.StartsWith("1:",StringComparison.Ordinal)).OrderBy(x=>x,StringComparer.Ordinal);
        return new(at.ActiveScriptName+"@"+at.StopByteOffset.ToString("X")+" "+string.Join(" | ",returns),"log="+log.Length+":"+HashOf(log.Select(r=>r.Flags+" "+r.Size+" "+Convert.ToHexString(r.Text.ToArray())))[..12]+" records="+HashOf(vm.NativeAdvText!.InspectCurrentMessageRecords680())[..12]+
            " glyphs="+Enumerable.Range(55000,1000).Count(n=>live.Core.Registry.TryGetExisting(n,out _)),vm.AudioState.NativeBgm!.DesiredTrack+"/"+vm.AudioState.BgmLoopMode,ints,
            Strings974(vm,strings),shown.ToArray());
    }
    // An unwritten string of a started session and an empty one of a file are the same saved entry.
    private static string Strings974(Sys4Vm vm,long count)=>HashOf(Live.Get<Dictionary<uint,string>>(vm,"_globalStrings").Where(p=>p.Key<count&&p.Value.Length!=0).OrderBy(p=>p.Key).Select(p=>p.Key+"="+p.Value))[..16];
    private static string Floats974(IEnumerable<KeyValuePair<uint,int>> f)=>HashOf(f.Where(p=>p.Value!=0).OrderBy(p=>p.Key).Select(p=>p.Key+"="+p.Value))[..16];
    private static void Same974(S.Checks c,Moment974 a,Moment974 b,string where,HashSet<int>? menu=null)
    {
        c.Check(a.Place==b.Place,where+": place "+b.Place+" expected "+a.Place);c.Check(a.Message==b.Message,where+": message "+b.Message+" expected "+a.Message);c.Check(a.Music==b.Music,where+": music "+b.Music+" expected "+a.Music);
        var cells=Enumerable.Range(0,a.Integers.Length).Where(n=>a.Integers[n]!=b.Integers[n]&&menu?.Contains(n)!=true).ToArray();
        c.Check(cells.Length==0,where+": saved integers different: "+cells.Length+" "+string.Join(" ",cells.Take(16).Select(n=>n.ToString("X")+":"+a.Integers[n]+">"+b.Integers[n])));
        c.Check(a.Strings==b.Strings,where+": saved strings "+b.Strings+" expected "+a.Strings);
        c.Check(a.Pictures.Intersect(b.Pictures).Any(),where+": picture "+string.Join(",",b.Pictures)+" expected "+string.Join(",",a.Pictures));
    }
    // A New Game with its save route and its message clicks.
    private sealed class Game974:IDisposable
    {
        internal readonly Fresh974 F;internal CanonicalSave956 Route;private readonly Saves saves;private readonly int integers;private readonly long strings;internal bool Handoff;internal int[] AtSave=Array.Empty<int>();internal string SavedStrings="",SavedFloats="";
        internal Sys4CanonicalSaveOwner956 Owner=>F.Session.SaveOwner956!;internal Sys4VmTrace Last=default!;
        internal double LongestPass;internal string LongestAt="";
        internal Game974(Fresh974 f,Saves saves,byte[] index,Sys4VmTrace at)
        {F=f;this.saves=saves;Last=at;var a=Sys4NativeGameAdmission711.FromIndex(index);integers=(int)a.SavedLength(0);strings=a.SavedLength(2);Route=new CanonicalSave956(f.Session,s=>F.Staged=s,()=>F.Published,f.Device);}
        internal Sys4VmTrace Pass()
        {
            var clock=Stopwatch.StartNew();var t=F.Pass();if(clock.Elapsed.TotalMilliseconds>LongestPass){LongestPass=clock.Elapsed.TotalMilliseconds;LongestAt=t.ActiveScriptName+"@"+t.StopByteOffset.ToString("X")+"/"+t.StopLabel;}
            if(t.StopLabel==Sys4Vm.NativeLoadHandoffLabel834)Handoff=true;
            if(t.StopLabel==Sys4Vm.NativeSaveCaptureLabel945)
            {
                var cells=Live.Get<Sys4IntegerCells>(F.Vm,"_globalIntegers");AtSave=new int[integers];for(int n=0;n<integers;n++)AtSave[n]=cells.ValueOrZero((uint)n);
                SavedStrings=Strings974(F.Vm,strings);SavedFloats=Floats974(Live.Get<Dictionary<uint,float>>(F.Vm,"_globalFloats").Select(p=>new KeyValuePair<uint,int>(p.Key,BitConverter.SingleToInt32Bits(p.Value))));
            }
            return Last=t;
        }
        internal void Until(Func<bool> done,string what)
        {var clock=Stopwatch.StartNew();while(!done()){if(clock.Elapsed.TotalSeconds>60)throw new TimeoutException("New Game "+what+" at "+Last.ActiveScriptName+"/"+Last.StopByteOffset.ToString("X")+"/"+Last.StopLabel);var t=Pass();if(!Handoff)Route.Step(t);}}
        internal Sys4CanonicalSaveOwner956.Attempt? Save(int slot){int before=Owner.Attempts.Count;Route.Save(slot);Until(()=>Route.Completed,"save "+slot);return Owner.Attempts.Count>before?Owner.Attempts[^1]:null;}
        internal bool Load(int slot){Route.Load(slot);Until(()=>Route.Completed||Handoff,"load "+slot);return Handoff;}
        internal void Leave(){Route.Leave();Until(()=>Route.Completed,"leave");}
        internal Moment974 See()=>See974(F.Session,Pass,s=>F.Staged=s,Last,integers,strings);
        internal void Next()
        {
            var vm=F.Vm;int completed=vm.NativeMessageWaitCompletions;F.Device.QueueMouseMessage(0,true);F.Device.QueueMouseMessage(0,false);var clock=Stopwatch.StartNew();
            while(true){if(clock.Elapsed.TotalSeconds>60)throw new TimeoutException("New Game next message");var t=Pass();if(vm.NativeMessageWaitCompletions>completed&&Waits971(t))return;}
        }
        public void Dispose()=>Route.Dispose();
    }
    private static Game974 Start974(string root,IReadOnlyVfs vfs,Saves saves,byte[] index,ref Fresh974? f,bool again=false,bool ahead=false)
    {f=new Fresh974(root,vfs,saves,again);Host974(f,saves,index);if(ahead)Sys4CanonicalLoadAhead965.TitleReady966(f.Session,f.Client.Inputs.System4,vfs,Budget/4,f.Client.JoinStartMusic964);var at=FirstMessage974(f);return new Game974(f,saves,index,at);}
    private static void Saved974(S.Checks c,Game974 g,Saves saves,int slot,bool existed)
    {
        var a=g.Save(slot);c.Check(a is{Result:0,Picture:0,Black:false,Outcome:{State:Store.State.Saved}}&&a.Slot==slot&&a.Existed==existed,"slot "+slot+" saved: "+a?.Outcome?.State+" "+a?.Refusal);
        Console.WriteLine("SAVED974 slot="+slot+" beginMs="+a?.BeginMs.ToString("F1")+" longestPollMs="+a?.LongestPollMs.ToString("F1")+" totalMs="+a?.TotalMs.ToString("F1")+" longestPassMs="+g.LongestPass.ToString("F1")+" at "+g.LongestAt);
        var file=Read(saves.ReadSlot(slot)!);uint seconds=Sys4NativeSaveContainer710.U(file.Container.Header.Span,0x118);var packet=Sys4NativeSavePacket947.FromSlot(file);
        Console.WriteLine("FILE974 frames="+Shape964(file)+" seconds="+seconds+" mode="+file.Integer(0)+" day="+file.Integer(Sys4CanonicalRestoreAction829.ElapsedDays)+" music="+file.MusicTrack724+" se="+string.Join(",",file.SavedSeIdentities728.ToArray())+" records="+packet.Records.Length+" stateSha256="+HashOf(g.AtSave)+"/"+g.SavedStrings+"/"+g.SavedFloats);
        c.Check(Enumerable.Range(0,g.AtSave.Length).All(n=>file.Integer((uint)n)==g.AtSave[n]),"the file holds all "+g.AtSave.Length+" saved integers of the held state");
        c.Check(seconds<120,"the play time counts from the start of the program: "+seconds);
    }
    private static void Run974(S.Checks c,string root,string output,string selection,string folder,IReadOnlyVfs vfs,byte[] index,string inputs,Saves saves,ref Fresh974? f)
    {
        var notices=new List<string>();saves.ShowNotice959=n=>{notices.Add(n.Slot+"|"+n.Kind+"|"+n.Body.Replace('\n','/'));return ()=>true;};string[] part=selection.Split(new[]{':'},2);
        string Path_(int slot)=>Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(slot));
        if(part[0]=="drive"){Drive974(c,root,output,vfs,index,saves,ref f);return;}
        if(part[0]=="field"){Field974(c,root,vfs,saves,index,ref f);return;}
        bool ahead=part[0]=="loadahead";if(ahead)part[0]="load"; // with the load-ahead helper that the player starts at the Title
        if(part[0]=="load")File.WriteAllBytes(Path_(0),S.Read(Path.Combine(root,"Ported Game/Saves/DevelopmentSlots949/profile-manual956",Sys4NativeSaveListing.SlotFileName(int.Parse(part[1][4..])))));
        var g=Start974(root,vfs,saves,index,ref f,false,ahead);var first=f!;
        try
        {
            if(part[0]=="save")
            {
                var before=g.See();Saved974(c,g,saves,7,false);g.Leave();var closed=g.See();
                c.Check(before.Place==closed.Place&&before.Message==closed.Message&&before.Pictures.Intersect(closed.Pictures).Any(),"back at the same message after the save: "+closed.Place+" "+closed.Message);
                File.WriteAllLines(Path.Combine(output,"held.txt"),g.AtSave.Select(n=>n.ToString()).Append(g.SavedStrings).Append(g.SavedFloats));
                // A place that every session refuses: the same notice, and the game goes on.
                var vm=f!.Vm;int mode=vm.TryGetGlobalInteger(0,out int m)?m:-1;int count=notices.Count;
                g.Route.Dispose();var plain=new RefusedRow974(g);plain.Press(8,()=>vm.SetGlobalInteger(0,99),()=>vm.SetGlobalInteger(0,mode));
                c.Check(notices.Count==count+1&&notices[^1].StartsWith("8|SaveRefused|",StringComparison.Ordinal)&&!File.Exists(Path_(8))&&g.Owner.Attempts.Count==1,"a row at a place without saving gives one notice and no file: "+string.Join(" ; ",notices.Skip(count)));
                g.Route=new CanonicalSave956(f.Session,s=>g.F.Staged=s,()=>g.F.Published,f.Device);
                vm.SetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,-1);count=notices.Count;var refused=g.Save(9);vm.SetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,0);
                c.Check(refused is{Result:4}&&notices.Count==count+1&&notices[^1].StartsWith("9|Refused|",StringComparison.Ordinal)&&!File.Exists(Path_(9)),"a save that cannot be loaded again is refused with one notice: "+(notices.Count>count?notices[^1]:"none"));
                g.Leave();var lines=new List<string>{Text974(g.See())};for(int n=0;n<3;n++){g.Next();lines.Add(Text974(g.See()));}
                File.WriteAllLines(Path.Combine(output,"moments.txt"),lines);foreach(string l in lines)Console.WriteLine("MOMENT974 "+l);
            }
            else if(part[0]=="census"){Saved974(c,g,saves,7,false);Census974(c,g,root,saves.ReadSlot(7)!);}
            else if(part[0]=="load")
            {
                Saved974(c,g,saves,7,false);g.Leave();Play956? play=null;var setup=Play956.Menu974(saves,index,()=>play!);
                if(ahead)
                {
                    var wait=Stopwatch.StartNew();while(Sys4CanonicalLoadAhead965.Done966.Contains("open",StringComparison.Ordinal)||Sys4CanonicalLoadAhead965.Done966.Contains("running",StringComparison.Ordinal)){if(wait.Elapsed.TotalSeconds>40)throw new TimeoutException("load ahead "+Sys4CanonicalLoadAhead965.Done966);g.Pass();}
                    Console.WriteLine("AHEAD974 "+Sys4CanonicalLoadAhead965.Done966+" failures="+Sys4CanonicalLoadAhead965.Failures);
                    f!.Vm.ManagedInstruction+=(script,instruction)=>{if(Sys4CanonicalLoadCaller736.ConfirmationCallAllowed(first.Vm,instruction,0))Sys4CanonicalLoadAhead965.Begin(first.Session,first.Client.Inputs.System4,vfs,Budget/4,()=>(saves.ReadSlot(0)!,saves.CopyIni()));};
                }
                var next=Out974(c,g,saves,vfs,root,output,index,0,setup,null)??throw new InvalidOperationException("no handoff");
                if(ahead)Console.WriteLine("AHEAD974 at the load "+Sys4CanonicalLoadAhead965.Done966+" failures="+Sys4CanonicalLoadAhead965.Failures);
                play=new Play956(new Session(root,output,"out",vfs,index,next.Client,next.Loaded),saves,setup);f=null;
                try
                {
                    int mode=play.Session.G(0);if(mode==Story971)Waiting971(play);else{int ready=0;play.Drive(()=>ready>=40,t=>{if(Ready970(play,t))ready++;},"loaded user save");}
                    var file=Read(saves.ReadSlot(0)!);c.Check(mode==file.Integer(0)&&play.Session.G(Sys4CanonicalRestoreAction829.ElapsedDays)==file.Integer(Sys4CanonicalRestoreAction829.ElapsedDays),"the user save runs: mode "+mode);
                    play.Reroute964();c.Check(play.LoadSlot970(7),"the own New Game save loads out of the user save");play.Commit970();var at=Waiting971(play);
                    var loaded=play.Session.Loaded!;c.Check(g.AtSave.SequenceEqual(loaded.Integers.Take(g.AtSave.Length)),"all saved integers came back");
                    c.Check(at.ActiveScriptName=="SC0000.BIN","back in the opening story: "+at.ActiveScriptName);
                    play.Reroute964();var a=play.Save(8);c.Check(a is{Result:0},"and it saves again: "+a?.Refusal);
                }
                finally{saves.Finish(false);play.Dispose();}
            }
            else if(part[0]=="refuse")
            {
                Saved974(c,g,saves,7,false);g.Leave();var vm=f!.Vm;byte[] good=S.Read(Path_(7)),bad=(byte[])good.Clone();for(int n=bad.Length/2;n<bad.Length/2+64;n++)bad[n]^=0x5A;var setup=Play956.Menu974(saves,index,()=>null!);
                void Refuse(string what,Action arm,Action undo,int refusals,string reason)
                {
                    int count=notices.Count,before=vm.NativeLoadRefusals970;uint random=vm.RandomState;string shared=Play956.SharedState970(vm);var place=g.See();arm();
                    Out974(c,g,saves,vfs,root,output,index,7,setup,what,vm.NativeLoadRefusals970);undo();
                    c.Check(!g.Handoff&&g.Route.Idle=="SAVE.BIN"&&vm.NativeLoadRefusals970==before+refusals,what+": the list stays open: "+g.Route.Idle);
                    c.Check(notices.Count==count+1&&notices[^1].StartsWith("7|LoadRefused|",StringComparison.Ordinal)&&notices[^1].Contains(reason,StringComparison.Ordinal),what+": one notice: "+(notices.Count>count?notices[^1]:"none"));
                    c.Check(ReferenceEquals(saves.Owner,g.F.Session.SaveOwner956)&&!saves.LoadWaits974&&vm.RandomState==random&&Play956.SharedState970(vm)==shared,what+": save owner, random stream and shared state stay");
                    g.Leave();var after=g.See();c.Check(after.Place==place.Place&&after.Message==place.Message&&after.Pictures.Intersect(place.Pictures).Any(),what+": the same message again");
                }
                Refuse("damaged",()=>File.WriteAllBytes(Path_(7),bad),()=>File.WriteAllBytes(Path_(7),good),0,"");
                Refuse("candidate",()=>{},()=>{},1,"Test failure after the complete candidate.");
                Refuse("candidate again",()=>{},()=>{},1,"Test failure after the complete candidate.");
                g.Next();var a=g.Save(7);c.Check(a is{Result:0,Existed:true},"the New Game goes on and saves: "+a?.Refusal);
            }
            else if(part[0]=="again")
            {
                Saved974(c,g,saves,7,false);g.Leave();g.Route.Title();var clock=Stopwatch.StartNew();
                while(!g.F.Vm.EngineResetRequested){if(clock.Elapsed.TotalSeconds>60)throw new TimeoutException("return to the Title");try{g.Route.Step(g.Pass());}catch(InvalidOperationException)when(g.F.Vm.EngineResetRequested){}}
                var identities=Enumerable.Range(0,10).Select(n=>g.F.Vm.AudioState.NativeSeManager974!.ReadIdentity(n)).ToArray();
                saves.Restart(g.F.Vm);c.Check(saves.Owner==null&&saves.LastClosing is null or{State:Store.State.Saved},"009 writes the shared files and gives the save owner back: "+saves.LastClosing?.State);
                g.Dispose();f!.Dispose();f=null;Console.WriteLine("RESET974 sound identities before 009: "+string.Join(",",identities));
                g=Start974(root,vfs,saves,index,ref f,true);Saved974(c,g,saves,8,false);g.Leave();c.Check(saves.Admission(7)!=null&&saves.Admission(8)!=null,"both saves can be loaded");
                g.Next();var a=g.Save(8);c.Check(a is{Result:0,Existed:true},"the second New Game saves again: "+a?.Refusal);
            }
            else throw new ArgumentException("Unknown New Game run "+selection);
        }
        finally{g.Dispose();}
    }
    private static string Text974(Moment974 m)=>m.Place+"\t"+m.Message+"\t"+m.Music+"\t"+string.Join(",",m.Pictures);
    // The row of the Save side in a mode that this menu does not serve: no script effect, one notice.
    private sealed class RefusedRow974
    {
        private readonly Game974 g;internal RefusedRow974(Game974 g)=>this.g=g;
        internal void Press(int row,Action arm,Action undo)
        {
            var vm=g.F.Vm;int L(uint key)=>vm.TryGetLocalInteger(key,out int n)?n:vm.ReadReplayOperand698(new Sys4Argument(9,key));using var trace=new Detach974(vm);RouteTableClick? click=null;string step="message";int published=0,denied=g.F.Bridge.DeniedGestures,quiet=0;var watch=Stopwatch.StartNew();
            while(true)
            {
                if(watch.Elapsed.TotalSeconds>60)throw new TimeoutException("refused row at "+step);
                var t=g.Pass();if(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))continue;
                bool At(string name,int at)=>t.ActiveScriptName==name&&CanonicalRoutePass570.IsAuthoredShortSleep(t,at);
                if(step=="row"&&g.F.Bridge.DeniedGestures>denied){g.F.Staged=Sys4InputSnapshot.AvailableIdle;undo();if(quiet++<40)continue;break;}
                if(click!=null&&!click.Complete){click.Step(vm,trace.Trace,0);continue;}
                if(step=="message"&&Waits971(t)){g.F.Device.QueueMouseMessage(1,true);g.F.Device.QueueMouseMessage(1,false);step="menu";published=g.F.Published;}
                else if(step=="menu"&&At("FELLOW.BIN",0xEC0)&&g.F.Published>published+1){click=new RouteTableClick("Save tab",CanonicalWorkshop674.Point(L,2,1,5,0x195,0x1F9,0),2,1,s=>g.F.Staged=s);click.Step(vm,trace.Trace,0,false);step="list";published=g.F.Published;}
                else if(step=="list"&&At("SAVE.BIN",0xB0C)&&g.F.Published>published+1){arm();click=new RouteTableClick("Save row",CanonicalWorkshop674.Point(L,row,7,0x6F,0x0B,0x3D,0x137),row,1,s=>g.F.Staged=s);click.Step(vm,trace.Trace,0,false);step="row";}
            }
        }
    }
    // A load out of the New Game with the host's Title handover, as PrepareHandoff834 and CommitHandoff834 do it without Unity.
    // refusal: the case that must not leave the New Game; null result then.
    private static (Sys4CanonicalRestoreClient832 Client,State Loaded)? Out974(S.Checks c,Game974 g,Saves saves,IReadOnlyVfs vfs,string root,string output,byte[] index,int slot,Action<Sys4CanonicalSession> setup,string? refusal,int refusals=0)
    {
        var f=g.F;var vm=f.Vm;var owner=saves.Owner;Sys4CanonicalRestoreOutcome834? outcome=null;State? loaded=null;double built=0;Sys4CanonicalRestoreClient832? next=null;var (sound,files)=Session.Hosts974(root,vfs,index);
        f.Loads=(source,at,chosen)=>saves.LoadFromStarted974(source,at,chosen,()=>
        {
            var clock=Stopwatch.StartNew();next=null;
            try
            {
                Sys4NativeLoadSoundCoherence739.Require(vm,f.Client.Sound!,Sys4NativeSoundInput724.Read(Sys4NativeSettings710.Read(saves.CopyIni())));
                var boundary=Sys4NativeLoadBoundary737.Prepare(vm,source,at,vfs,saves.ReadSlot(chosen)!,saves.CopyIni(),Budget,Budget,f.Device,f.Session.Core.View,chosen,saves.Admission(chosen));loaded=Session.Values974(boundary.Preparation.Candidate);
                next=Sys4CanonicalRestoreClient832.Prepare(boundary.Preparation,boundary.Runtime788,boundary.CallerAudio,()=>sound(boundary.Preparation),files,f.Client.Catalog!.CreateInputs(),f.Session.Fonts!.Catalog.Capture794(Budget),beforeFirst834:setup,prepareHostInput834:true);
                if(refusal!=null)throw new InvalidOperationException("Test failure after the complete candidate.");
                var ready=new Sys4CanonicalRestoreOutcome834(next);boundary.RequireCallerUnchanged();vm.RequestNativeLoadHandoff834(boundary,ready);outcome=ready;
            }
            catch{next?.Dispose();throw;}
            finally{built=clock.Elapsed.TotalMilliseconds;}
        });
        g.LongestPass=0;bool handed=g.Load(slot);
        if(refusal!=null){Console.WriteLine("LOAD974 "+refusal+" buildMs="+built.ToString("F0"));c.Check(next==null||next.Lifetime.Complete&&next.Sound.Retired729,refusal+": the unused candidate is retired completely");return null;}
        c.Check(handed&&g.Route.Asked,"the row reaches the verified handover, after the script's own question; route="+g.Route.Idle+" refusals="+(vm.NativeLoadRefusals970-refusals));if(!handed)return null;
        c.Check(f.Client.Game.HasCanonicalSession&&ReferenceEquals(saves.Owner,owner)&&saves.LoadWaits974,"until the handover the New Game keeps its session and save owner");string shared=Play956.SharedState970(vm);
        outcome!.RequireReady();outcome.Claim();saves.RetireForLoad970();g.Dispose();f.Dispose();saves.CommitLoad970();
        c.Check(ReferenceEquals(saves.Owner,outcome.Client.Session.SaveOwner956)&&!ReferenceEquals(saves.Owner,owner)&&!saves.LoadWaits974,"the save folder has the new owner only");c.Check(shared==Play956.SharedState970(outcome.Client.Session.Core.Vm),"the shared values and read marks continue");
        Console.WriteLine("LOAD974 slot="+slot+" buildMs="+built.ToString("F0"));return(outcome.Client,loaded!);
    }
    // A second process: the slot that the New Game wrote.
    private static void Read974(S.Checks c,string root,string output,string first,IReadOnlyVfs vfs,byte[] index,string inputs,Action<string> log)
    {
        string folder=Path.Combine(first,"Tools","Artifacts","new974");var saves=new Saves(new Saves.Request(folder,Saves.Test.Load,7),vfs,index,inputs,first,log);Play956? play=null;
        try
        {
            string[] held=File.ReadAllLines(Path.Combine(first,"held.txt")),moments=File.ReadAllLines(Path.Combine(first,"moments.txt"));var ints=held.Take(held.Length-2).Select(int.Parse).ToArray();
            var admission=saves.Admission(7);c.Check(admission is{Mode:Story971,Day:0},"the slot is admitted: "+admission?.Mode+"/"+admission?.Day);
            play=new Play956(root,output,"story",saves.ReadSlot(7)!,saves,index,true,menuLoad970:true);var at=Waiting971(play);var loaded=play.Session.Loaded!;
            var differ=Enumerable.Range(0,ints.Length).Where(n=>ints[n]!=loaded.Integers[n]).ToArray();
            c.Check(ints.Length==play.Session.SavedIntegers&&differ.Length==0,"all "+ints.Length+" saved integers equal the held state; different: "+differ.Length+" "+string.Join(" ",differ.Take(16).Select(n=>n.ToString("X")+":"+ints[n]+">"+loaded.Integers[n])));
            string strings=HashOf(loaded.Strings.Where(p=>p.Key<play.Session.SavedStrings&&p.Value.Length!=0).OrderBy(p=>p.Key).Select(p=>p.Key+"="+p.Value))[..16],floats=Floats974(loaded.FloatBits);
            c.Check(strings==held[^2]&&floats==held[^1],"saved strings and floats: "+strings+"/"+floats+" expected "+held[^2]+"/"+held[^1]);Console.WriteLine("STATE974 stateSha256="+HashOf(ints)+"/"+strings+"/"+floats);
            for(int n=0;n<moments.Length;n++)
            {
                if(n!=0)at=On971(play);var now=See974(play.Live,play.Pass,play.Input,at,ints.Length,play.Session.SavedStrings);string[] was=moments[n].Split('\t'),got=Text974(now).Split('\t');Console.WriteLine("MOMENT974 "+Text974(now));
                c.Check(was[0]==got[0]&&was[1]==got[1]&&was[2]==got[2],"moment "+n+": "+got[0]+" "+got[1]+" "+got[2]+" expected "+was[0]+" "+was[1]+" "+was[2]);c.Check(was[3].Split(',').Intersect(got[3].Split(',')).Any(),"moment "+n+": picture "+got[3]+" expected "+was[3]);
            }
            play.Reroute964();var a=play.Save(8);c.Check(a is{Result:0},"the loaded game saves again: "+a?.Refusal);
        }
        finally{try{saves.Close();}finally{play?.Dispose();}}
    }
    // The user's original saves of the same story against the file of the New Game: above all, what they hold in the cells that no script had written here.
    private static void Census974(S.Checks c,Game974 g,string root,byte[] own)
    {
        var mine=Read(own);var packet=Sys4NativeSavePacket947.FromSlot(mine);var present=Live.Get<Sys4IntegerCells>(g.F.Vm,"_globalIntegers").NativePresence;int count=g.AtSave.Length,found=0;
        foreach(string dir in new[]{Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE"),Path.Combine(root,"Original Save Games/神採りアルケミーマイスター/SAVE")})
        foreach(string path in Directory.Exists(dir)?Directory.GetFiles(dir,"SAVE*.DAT"):Array.Empty<string>())
        {
            string name=Path.GetFileNameWithoutExtension(path)[4..];if(!int.TryParse(name,out _))continue;Sys4NativeSaveSlot710 slot;try{slot=Read(S.Read(path));}catch(InvalidDataException){continue;}
            if(slot.Integer(0)!=Story971||slot.Frames.Length!=2||slot.Frames[1].ScriptId!=109)continue;found++;var original=Sys4NativeSavePacket947.FromSlot(slot);
            int[] never=Enumerable.Range(0,count).Where(n=>(n>=present.Length||present[n]==0)&&slot.Integer((uint)n)!=0).ToArray(),written=Enumerable.Range(0,count).Where(n=>n<present.Length&&present[n]!=0&&slot.Integer((uint)n)!=g.AtSave[n]).ToArray();
            Console.WriteLine("CENSUS974 "+(dir.Contains("InputsA")?"import":"reference")+"/SAVE"+name+" frames="+Shape964(slot)+" own="+Shape964(mine)+" banks="+string.Join(",",slot.BankCounts.ToArray())+" own="+string.Join(",",mine.BankCounts.ToArray())+" music="+slot.MusicTrack724+" se="+string.Join(",",slot.SavedSeIdentities728.ToArray())+" records="+original.Records.Length+" seconds="+Sys4NativeSaveContainer710.U(slot.Container.Header.Span,0x118));
            Console.WriteLine("CENSUS974 cells never written here: "+Enumerable.Range(0,count).Count(n=>n>=present.Length||present[n]==0)+", not zero in the original: "+never.Length+" "+string.Join(" ",never.Take(40).Select(n=>n.ToString("X")+":"+slot.Integer((uint)n))));
            Console.WriteLine("CENSUS974 cells written here: "+Enumerable.Range(0,Math.Min(count,present.Length)).Count(n=>present[n]!=0)+", different in the original: "+written.Length+" "+string.Join(" ",written.Take(40).Select(n=>n.ToString("X")+":"+g.AtSave[n]+">"+slot.Integer((uint)n))));
        }
        c.Check(found!=0,"original saves of the opening story read: "+found);
    }
    // The end of the opening: the first Field, where the ordinary menu has its Save button.
    private static void Field974(S.Checks c,string root,IReadOnlyVfs vfs,Saves saves,byte[] index,ref Fresh974? f)
    {
        f=new Fresh974(root,vfs,saves);Host974(f,saves,index);f.Route=new CanonicalFieldInitialization642(f.Client,f.Device,Stage974(f),true);var watch=Stopwatch.StartNew();Sys4VmTrace t=default!;
        while(!f.Route.Completed){if(watch.Elapsed.TotalSeconds>100)throw new TimeoutException("the first Field at "+t.ActiveScriptName);t=f.Pass();f.Route.Observe(t);}
        f.Route.Dispose();f.Route=null;f.Staged=Sys4InputSnapshot.AvailableIdle;foreach(string line in Contexts971(f.Vm).Where(x=>x[1]==':'))Console.WriteLine("CONTEXT974 "+line);
        Console.WriteLine("FIELD974 mode="+(f.Vm.TryGetGlobalInteger(0,out int mode)?mode:-1)+" at="+t.ActiveScriptName+"@"+t.StopByteOffset.ToString("X")+" seconds="+watch.Elapsed.TotalSeconds.ToString("F0"));
        using var g=new Game974(f,saves,index,t);Saved974(c,g,saves,8,false);c.Check(saves.Admission(8)!=null,"the Field save can be loaded");
    }
    private static Action<Sys4InputSnapshot> Stage974(Fresh974 f)=>s=>f.Staged=s;
}
