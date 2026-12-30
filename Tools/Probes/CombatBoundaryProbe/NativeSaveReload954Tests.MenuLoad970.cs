using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Live=NativeSaveLive948Tests;
using S=NativeSharedSave952Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;

// 970: loading from the System menu of a restored session, by its authored rows,
// with the production menu guard, save owner, live-load check and handoff request.
// Only the Unity activation is replaced: here the test retires the old client.
// Numbers, hashes and script names only.
internal static partial class NativeSaveReload954Tests
{
    private const string Menu970="menuload-";
    private sealed partial class Play956
    {
        internal Saves Saves970=null!;private Sys4CanonicalLiveLoad970? load970;private Sys4CanonicalRestoreOutcome834? next970;private State? loaded970;
        internal Action<Sys4CanonicalRestoreClient832>? BeforeHandoff970; // A test failure after the complete candidate.
        internal Dictionary<uint,string> Strings970=new(); // Strings while the last 19E was held; the script writes the slot's labels afterwards.
        internal bool Handoff970;internal int Built970,Loads970;internal string Shared970="";internal double BuildMs970;internal long Press970;
        internal static string SharedState970(Sys4Vm vm)=>SharedI956(vm)+"/"+SharedS956(vm)+"/"+Marks956(vm);
        private void Load970(Sys4Script source,Sys4Instruction at,int slot)=>Saves970.LoadInPlay970(Session.Client,source,at,slot,load=>
        {
            var clock=Stopwatch.StartNew();Shared970=SharedState970(Vm);loaded970=Session.Values970(load.Boundary.Preparation.Candidate);Sys4CanonicalRestoreClient832? next=null;
            try
            {
                try{next=Session.Build970(load,Setup970);}finally{Console.WriteLine("STAGES970 "+string.Join(" ",Session.Costs970!.Stages.Select(s=>s.Name+"="+s.Milliseconds.ToString("F0"))));}Built970++;
                var outcome=new Sys4CanonicalRestoreOutcome834(next);load.RequireContinued(next);BeforeHandoff970?.Invoke(next);
                Vm.RequestNativeLoadHandoff834(load.Boundary,outcome);load970=load;next970=outcome;BuildMs970=clock.Elapsed.TotalMilliseconds;
            }
            catch{next?.Dispose();throw;}
        });
        // What CommitHandoff834 and ReplaceVerifiedNativeLoad834 do, in their order, without Unity.
        internal Sys4CanonicalRestoreClient832 Commit970()
        {
            var old=Session.Client;var vm=old.Session.Core.Vm;if(!Handoff970||!vm.OwnsNativeLoadHandoff834(next970!))throw new InvalidOperationException("No handoff to commit.");
            next970!.RequireReady();next970.Claim();Saves970.RetireForLoad970();Route.Dispose();Leaving971(old);old.Dispose();
            Session.Adopt970(next970.Client,loaded970!);Saves970.CommitLoad970();Handoff970=false;next970=null;load970=null;Held=null;Loads970++;
            Live.Clock!.StopRecordingForDevelopmentLive();Route=new CanonicalSave956(Live,Send970,()=>Live.RestoreNativePresents827);return old;
        }
        internal void Send970(Sys4InputSnapshot value){if(value.PhysicalLeftButtonDown&&!input.PhysicalLeftButtonDown)Press970=Stopwatch.GetTimestamp();input=value;}
        internal bool LoadSlot970(int slot,bool confirm=true){Route.Load(slot,confirm);Until(()=>Route.Completed||Handoff970,"load "+slot);return Handoff970;}
    }
    private static bool Ready970(Play956 p,Sys4VmTrace t)=>Sys4CanonicalRestoreModes837.Ready(p.Session.G(0),t);
    private static int[] Ints970(int[] all,Play956 p)=>all.Take((int)p.Session.SavedIntegers).ToArray();
    private static Dictionary<uint,string> Saved970(Dictionary<uint,string> s,Play956 p)=>s.Where(x=>x.Key<p.Session.SavedStrings).ToDictionary(x=>x.Key,x=>x.Value);

    private static void MenuLoadChild970(string root,string output,string kind,string folder,string result)
    {
        var watch=Stopwatch.StartNew();var c=new S.Checks();checks.Clear();failures.Clear();var log=new List<string>();string part=kind[Menu970.Length..];
        int mode=part switch{"map"=>Map968,"field"=>Field968,"workshop"=>Sys4CanonicalRestoreModes837.Workshop871,_=>Sys4CanonicalRestoreModes837.Town};bool here=mode is Map968 or Field968;
        var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();string inputs=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA"),workspace=Path.GetFullPath(Path.Combine(folder,"..","..",".."));
        void Log(string line){lock(log)log.Add(line);Console.WriteLine(line);}
        var saves=new Saves(new Saves.Request(folder,Saves.Test.Save,7),vfs,index,inputs,workspace,Log);Play956? play=null;
        string Dat(int slot)=>S.Sha(S.Read(Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(slot))));
        string Files()=>string.Join(" ",Directory.GetFiles(folder).Where(p=>Path.GetFileName(p)!="owner949").OrderBy(p=>p,StringComparer.Ordinal).Select(p=>Path.GetFileName(p)+":"+S.Sha(S.Read(p))));
        try
        {
            byte[] file=S.Read(Path.Combine(inputs,"SAVE",mode switch{Map968=>"SAVE02.DAT",Field968=>"SAVE01.DAT",Sys4CanonicalRestoreModes837.Workshop871=>"SAVE32.DAT",_=>"SAVE05.DAT"}));
            play=new Play956(root,output,kind,file,saves,index,mode!=Sys4CanonicalRestoreModes837.Workshop871,menuLoad970:true);
            (int[] Integers,Dictionary<uint,string> Strings) Save(int slot,bool existed)
            {
                var a=play!.Save(slot);c.Check(a is{Result:0,Picture:0}&&a.Slot==slot&&a.Existed==existed,"slot "+slot+" saved: "+a?.Outcome?.State+" "+a?.Refusal);
                var kept=(play.AtSave,Saved970(play.Strings970,play));play.Leave();return kept;
            }
            if(part=="refused"){Refused970(c,play,saves,folder,inputs,Save,Files);goto done;}
            // The settings and marks of the running game, different from every file.
            var vm=play.Vm;c.Check(vm.AudioState.TrySetNativeVolumeBank(Sys4CanonicalSoundPreferenceRequest922.MasterBank,Sys4CanonicalSoundPreferenceRequest922.LowPreset),"the master volume of the running game changes");
            vm.MessageWindowAlpha=Sys4CanonicalMessagePreference930.Alpha;string marks=Marks956(vm);int marked=(int)vm.NativeReadText764.CopyRecords952().First(r=>r.Flags.Any(f=>f==0)).ScriptId;
            int[] flags=vm.NativeReadText764.FlagsFor(marked)!;vm.NativeReadText764.Enqueue(marked,Array.IndexOf(flags,0),1);vm.NativeReadText764.Drain();c.Check(Marks956(vm)!=marks,"the running game has a new read mark");
            var first=Save(7,false);Act970(c,play,mode,"before the load");
            Load(7,first,mode==Map968?1:0);Held970(c,play,mode);
            Act970(c,play,mode,"after the load");var second=Save(8,false);c.Check(!second.Integers.SequenceEqual(first.Integers),"the second save holds another state");
            Act970(c,play,mode,"after the second save");
            Load(7,first,1);Load(8,second,0);
            Save(7,true);
            void Load(int slot,(int[] Integers,Dictionary<uint,string> Strings) expected,int button)
            {
                var old=play!.Session.Client;var owner=play.Owner;string files=Files();int[] before=Live956(play);uint random=play.Vm.RandomState;
                c.Check(play.LoadSlot970(slot),"the row of slot "+slot+" reaches the verified handoff");if(!play.Handoff970)throw new InvalidOperationException("no handoff");
                double built=play.BuildMs970;c.Check(play.Route.Asked||mode==Sys4CanonicalRestoreModes837.Workshop871,"the script asked: "+play.Route.Asked);
                c.Check(old.Game.HasCanonicalSession&&!old.Sound.Retired729&&!old.Lifetime.Started&&ReferenceEquals(saves.Owner,owner),"until the handoff the running game keeps its session, sound and save owner");
                c.Check(Files()==files,"the load writes no file");
                // A button is down while the sessions change, and its message is already queued.
                play.Input(new Sys4InputSnapshot(true,button==0,button==1,false,400,300));
                play.Commit970();var next=play.Session.Client;next.Session.RestoreDeviceInput788!.QueueMouseMessage(button,true);
                c.Check(old.Lifetime.Complete&&old.Lifetime.Stages.SequenceEqual(new[]{"session","sound","timing"})&&!old.Game.HasCanonicalSession&&old.Sound.Retired729&&!next.Sound.Retired729&&next.Game.HasCanonicalSession,"the old session, sound and clock retire once: "+string.Join(",",old.Lifetime.Stages));
                c.Check(ReferenceEquals(saves.Owner,next.Session.SaveOwner956)&&!ReferenceEquals(saves.Owner,owner)&&owner.Attempts.Count>=0,"the save folder has the new owner only");
                var loaded=play.Session.Loaded!;var differ=Enumerable.Range(0,expected.Integers.Length).Where(n=>expected.Integers[n]!=loaded.Integers[n]).ToArray();
                c.Check(expected.Integers.Length==play.Session.SavedIntegers&&differ.Length==0,"slot "+slot+": all "+expected.Integers.Length+" saved integers return; different: "+differ.Length+" "+string.Join(" ",differ.Take(16).Select(n=>n.ToString("X")+":"+expected.Integers[n]+">"+loaded.Integers[n])));
                var strings=Saved970(loaded.Strings,play);Console.WriteLine("STRINGS970 "+string.Join(" ",strings.Keys.Union(expected.Strings.Keys).Where(k=>!strings.TryGetValue(k,out var x)||!expected.Strings.TryGetValue(k,out var y)||x!=y).OrderBy(k=>k).Select(k=>k.ToString("X")+":"+(expected.Strings.TryGetValue(k,out var y)?y.Length.ToString():"-")+">"+(strings.TryGetValue(k,out var x)?x.Length.ToString():"-"))));c.Check(strings.Count==expected.Strings.Count&&strings.All(p=>expected.Strings.TryGetValue(p.Key,out var t)&&t==p.Value),"slot "+slot+": all "+expected.Strings.Count+" saved strings return");
                var now=next.Session.Core.Vm;c.Check(play.Shared970==Play956.SharedState970(now),"the shared maps and read marks continue from the running game");
                c.Check(next.Sound.Protocol.Master530==Sys4CanonicalSoundPreferenceRequest922.LowPreset&&now.AudioState.TryGetNativeVolumeBank(0,out int bank)&&bank==Sys4CanonicalSoundPreferenceRequest922.LowPreset&&now.MessageWindowAlpha==Sys4CanonicalMessagePreference930.Alpha,"volume and message alpha continue: "+next.Sound.Protocol.Master530+"/"+now.MessageWindowAlpha);
                Still970(c,play,mode,button,"slot "+slot);Console.WriteLine("LOAD970 slot="+slot+" buildMs="+built.ToString("F0")+" before="+HashOf(before)[..8]+" random="+random.ToString("X8"));
                if(play.Loads970==1&&here){Loaded968(c,play,mode,saves.ReadSlot(7)!);File.Delete(Path.Combine(folder,"SAVE08.DAT"));File.Delete(Path.Combine(folder,"SAVE08.STH"));}
            }
            done:
            var open=play.Owner;saves.Close();c.Check(saves.LastClosing is{State:Sys4NativeSaveStore949.State.Saved},"quitting writes the shared files: "+saves.LastClosing?.State+"/"+saves.LastClosing?.Reason);
            bool gate=false;try{play.Session.Client.Game.ValidateNativeSavePolicy();}catch(InvalidOperationException){gate=true;}c.Check(gate,"the shipping save gate stays closed");
            play.Session.Client.Dispose();c.Check(play.Session.Client.Lifetime.Complete&&play.Session.Client.Sound.Retired729,"all owners retire");
        }
        finally{try{saves.Close();}finally{File.WriteAllLines(Path.Combine(output,"log.txt"),log);}}
        c.Count+=checks.Count;c.Failures.AddRange(failures);
        File.WriteAllText(result,JsonSerializer.Serialize(new Seen956(c.Failures.ToArray(),c.Count,"","","","","",0,0,0,0,0,new(),new(),Array.Empty<double>(),Array.Empty<double>(),Array.Empty<double>(),0,Math.Round(watch.Elapsed.TotalSeconds,1))));
    }
    // The held button does nothing in the new session, for as long as it is held; the main screen waits.
    private static void Still970(S.Checks c,Play956 play,int mode,int button,string what)
    {
        string screen=Sys4CanonicalRestoreModes837.Source855(mode);var state=Live956(play);bool left=false;int passes=0,ready=0;var clock=Stopwatch.StartNew();
        while(ready<40&&clock.Elapsed.TotalSeconds<30){var t=play.Pass();passes++;left|=t.ActiveScriptName!=screen;if(Ready970(play,t)&&ready++==0)Console.WriteLine("TIME970 "+what+" clickToControllableMs="+((Stopwatch.GetTimestamp()-play.Press970)*1000.0/Stopwatch.Frequency).ToString("F0")+" buildMs="+play.BuildMs970.ToString("F0"));}
        c.Check(ready>=40&&!left,what+": a "+(button==0?"left":"right")+" button held over the replacement does nothing: passes="+passes+" ready="+ready+" left="+left);
        play.Input(Sys4InputSnapshot.AvailableIdle);for(int n=0;n<40;n++)left|=play.Pass().ActiveScriptName!=screen;
        c.Check(!left&&Live956(play).SequenceEqual(state),what+": nor does its release");
    }
    // Control: the same held button works once it is pressed anew. The route below also uses fresh clicks.
    private static void Held970(S.Checks c,Play956 play,int mode)
    {
        if(mode!=Sys4CanonicalRestoreModes837.Town)return;string screen=Sys4CanonicalRestoreModes837.Source855(mode);bool left=false;
        play.Input(new Sys4InputSnapshot(true,false,true,false,400,300));for(int n=0;n<40;n++)left|=play.Pass().ActiveScriptName!=screen;
        play.Input(Sys4InputSnapshot.AvailableIdle);for(int n=0;n<60&&!left;n++)left=play.Pass().ActiveScriptName!=screen;
        c.Check(left,"a fresh right click opens the menu");for(int n=0;n<20;n++)play.Pass();play.Leave();
    }
    // An ordinary action by input that changes saved cells.
    private static void Act970(S.Checks c,Play956 play,int mode,string when)
    {
        var before=Live956(play);
        if(mode is Map968 or Field968)Act968(c,play,mode,when);
        else if(mode==Sys4CanonicalRestoreModes837.Workshop871)play.Session.Synthesize();
        else
        {
            var vm=play.Vm;int L(uint at)=>vm.TryGetLocalInteger(at,out int value)?value:throw new InvalidOperationException("Town geometry missing.");int day=play.Session.G(Day),passes=0;
            play.Drive(()=>passes>5,t=>{if(Ready970(play,t))passes++;},"town "+when);
            var trace=new RouteTrace(vm);var click=new RouteTableClick("Menu970 one day",CanonicalWorkshop674.Point(L,0,0xB,0xF,0x19F,0x203,0x267),0,1,play.Input);click.Step(vm,trace,0,false);bool done=false;
            play.Drive(()=>done,t=>{if(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t))return;if(!click.Complete)click.Step(vm,trace,++passes);else done=Ready970(play,t)&&play.Session.G(Day)==day+1;},"one day "+when);trace.Detach();
        }
        c.Check(!Live956(play).SequenceEqual(before),"an ordinary action "+when+" changes saved cells");
    }

    // Every way to fail leaves the running game as it was, says why, and the menu, saving and loading go on.
    private static void Refused970(S.Checks c,Play956 play,Saves saves,string folder,string inputs,Func<int,bool,(int[] Integers,Dictionary<uint,string> Strings)> save,Func<string> files)
    {
        string Path_(int slot)=>Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(slot));var notices=new List<string>();bool answered=true;int asked=0;
        saves.ShowNotice959=n=>{notices.Add(n.Slot+"|"+n.Kind+"|"+n.Native+"|"+n.Body.Replace('\n','/'));return ()=>{asked++;return answered;};};
        save(7,false);save(8,false);byte[] good=S.Read(Path_(8)),bad=(byte[])good.Clone();for(int n=bad.Length/2;n<bad.Length/2+64;n++)bad[n]^=0x5A;
        var client=play.Session.Client;var vm=play.Vm;
        // Cells that the menu itself writes: its cursor, page, listing and question. Learned from one row answered with No, the answer itself (SAVE@2680) and the text style that SAVE remembers when it draws a row (277C, 822C).
        void Open(){play.Route.Load(7,false);play.Until(()=>play.Route.Completed,"open");for(int n=0;n<10;n++)play.Pass();}
        Open();var quiet=play.Session.Observe().Integers;Open();var menu=new HashSet<int>(Cells(quiet,play.Session.Observe().Integers)){0x137131,0x306C};int[] Cells(int[] a,int[] b)=>Enumerable.Range(0,a.Length).Where(n=>a[n]!=b[n]).ToArray();
        Console.WriteLine("MENUCELLS970 "+string.Join(" ",menu.Select(n=>n.ToString("X"))));
        void Refuse(string what,int slot,Action? arm,string reason,bool atRow)
        {
            // Saved cells, strings, shared state, records, sound and stream before the row is pressed and after the refusal.
            Open();string Words(){var s=play.Session.Observe();return HashOf(s.FloatBits.OrderBy(p=>p.Key))+HashOf(s.Strings.OrderBy(p=>p.Key))+"|"+s.Scalars["music requested"]+"/"+s.Scalars["music track"]+"/"+s.Scalars["random stream"]+"|"+Play956.SharedState970(vm)+"|"+client.Sound.Protocol.Master530+"/"+vm.MessageWindowAlpha;}
            var cells=play.Session.Observe().Integers;string before=Words(),disk=files();int count=notices.Count,built=play.Built970,refusals=vm.NativeLoadRefusals970;arm?.Invoke();if(arm!=null&&atRow)disk=files();
            bool gone=play.LoadSlot970(slot);string after=Words();
            c.Check(!gone&&play.Route.Idle=="SAVE.BIN"&&ReferenceEquals(play.Session.Client,client)&&client.Game.HasCanonicalSession&&!client.Sound.Retired729,what+": the running game stays, its list is open: "+play.Route.Idle);
            var other=Cells(cells,play.Session.Observe().Integers);c.Check(other.All(menu.Contains),what+": no integer cell differs outside the menu's own: "+string.Join(" ",other.Select(n=>n.ToString("X"))));
            c.Check(files()==disk||!atRow&&arm==null&&what.Contains("exchanged"),what+": no file changes");
            c.Check(after==before,what+": floats, strings, shared state, marks, sound and random stream are unchanged"+(after==before?"":": "+before+" > "+after));
            c.Check(notices.Count==count+1&&notices[^1].StartsWith(slot+"|LoadRefused|False|Slot "+slot+" was not loaded./",StringComparison.Ordinal)&&notices[^1].EndsWith("/The game continues.",StringComparison.Ordinal)&&notices[^1].Contains(reason,StringComparison.OrdinalIgnoreCase),what+": one notice of the port: "+string.Join(" ; ",notices.Skip(count)));
            c.Check(vm.NativeLoadRefusals970==refusals+(atRow?0:1),what+": "+(atRow?"the press never reaches the script":"the load command is refused and the list is set up again"));
            c.Check(saves.Owner==client.Session.SaveOwner956,what+": the save owner stays");Console.WriteLine("REFUSED970 "+what+" built="+(play.Built970-built)+" "+notices[^1]);
        }
        Refuse("a damaged file",8,()=>File.WriteAllBytes(Path_(8),bad),"",true);File.WriteAllBytes(Path_(8),good);
        // The file changes between the question and the load command.
        bool armed=false;void Exchange(Sys4Script source,Sys4Instruction i){if(armed&&vm.TryGetLocalInteger(0x13B,out int at)&&at==8&&i.Opcode==0x1A2&&i.ByteOffset==0x2D1C){armed=false;File.WriteAllBytes(Path_(8),bad);}}
        vm.ManagedInstruction+=Exchange;string disk8=files();armed=true;
        Refuse("a file exchanged after the question",8,null,"",false);File.WriteAllBytes(Path_(8),good);vm.ManagedInstruction-=Exchange;c.Check(!armed&&files()==disk8,"the exchange happened and is undone");
        // The complete candidate exists, then something fails.
        Sys4CanonicalRestoreClient832? candidate=null;play.BeforeHandoff970=next=>{candidate=next;throw new InvalidOperationException("Test failure after the complete candidate.");};
        Refuse("a failure after the complete candidate",8,null,"Test failure after the complete candidate.",false);play.BeforeHandoff970=null;
        c.Check(candidate is{Lifetime:{Complete:true},Sound:{Retired729:true}}&&!candidate.Game.HasCanonicalSession,"the unused candidate is retired completely");
        // While the notice is open nothing reaches the script.
        for(int n=0;n<20;n++)play.Pass();File.WriteAllBytes(Path_(8),bad);answered=false;asked=0;play.LoadSlot970(8);var idle=play.Route.Idle;bool moved=false;
        for(int n=0;n<60;n++){play.Input(new Sys4InputSnapshot(true,false,n/10%2==1,false,4,4));moved|=play.Pass().ActiveScriptName!="SAVE.BIN";}
        play.Input(new Sys4InputSnapshot(true,false,true,false,4,4));answered=true;for(int n=0;n<20;n++)moved|=play.Pass().ActiveScriptName!="SAVE.BIN";
        c.Check(idle=="SAVE.BIN"&&!moved&&asked>60,"no click reaches the list while the notice is open, nor the one that answers it: asked="+asked);
        play.Input(Sys4InputSnapshot.AvailableIdle);for(int n=0;n<20;n++)play.Pass();File.WriteAllBytes(Path_(8),good);
        // 973: a story has the Load side as the main screens have it. Outside them it stays closed, with its reason (mode 0: none of them).
        int now=play.Session.G(0),said=notices.Count;vm.SetGlobalInteger(0,1);bool story=Sys4CanonicalSaveCaller956.MenuEntryAllowed(vm,7,_=>true);
        vm.SetGlobalInteger(0,0);bool open=Sys4CanonicalSaveCaller956.MenuEntryAllowed(vm,7,_=>true);saves.RefusedRow970(vm,7);vm.SetGlobalInteger(0,now);
        c.Check(story,"a story has the Load side");
        c.Check(!open&&notices.Count==said+1&&notices[^1].Contains("not possible here"),"another screen keeps the Load side closed: "+notices[^1]);
        // The script's own message for a save that needs a newer game (SAVE@2168, L27C).
        play.Leave();Newer970(c,play,8);
        // And then everything still works.
        play.Leave();save(9,false);save(8,true);int total=notices.Count;
        c.Check(play.LoadSlot970(8)&&notices.Count==total,"the repaired slot loads from the same game");play.Commit970();
        c.Check(client.Lifetime.Complete&&!ReferenceEquals(play.Session.Client,client),"the next session runs");Still970(c,play,Sys4CanonicalRestoreModes837.Town,0,"after the refusals");save(9,true);
    }
    private static void Newer970(S.Checks c,Play956 play,int slot)
    {
        var vm=play.Vm;var shared=Live.Get<Dictionary<uint,int>>(vm,"_currentDataIntegers");uint cell=5+(uint)slot;int kept=shared[cell];vm.TryGetGlobalInteger(0x3D401F,out int own);shared[cell]=own+1;
        bool message=false,question=false;void See(Sys4Script source,Sys4Instruction i){message|=i.Opcode==3&&i.ByteOffset==0x2290;question|=i.Opcode==3&&i.ByteOffset==0x2674;}
        vm.ManagedInstruction+=See;int passes=0;
        try
        {
            play.Route.Load(slot);
            try{play.Until(()=>message,"newer");}catch(TimeoutException e){c.Check(false,e.Message);return;}
            var press=new CanonicalPress964(play.Input);string at="";
            play.Drive(()=>at=="SAVE.BIN"&&passes>40||passes>4000,t=>{passes++;at=t.ActiveScriptName??"";if(at!="SAVE.BIN"&&press.Settled(t))press.Start(false);},"the message");
            c.Check(message&&!question&&at=="SAVE.BIN","a save that needs a newer game shows the script's own message and returns to the list: "+at+" passes="+passes);
        }
        finally{vm.ManagedInstruction-=See;shared[cell]=kept;play.Input(Sys4InputSnapshot.AvailableIdle);play.Reroute964();}
    }
}
