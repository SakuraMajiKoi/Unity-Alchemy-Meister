using System.Diagnostics;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using S=NativeSharedSave952Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;

// 973: Load chosen in the menu of a running story, by its authored rows, with the production menu guard, save owner,
// live-load check and handoff request. The oracle is the same file loaded without a story before it (as from the Title).
// Numbers, hashes and script names only.
internal static partial class NativeSaveReload954Tests
{
    private sealed record Seen973(int Mode,int[] Integers,string[] Strings,Look971 Look,string[] Contexts,string Music,string Records,string Log,string[] Next);
    // from: an original slot with a story save, user3 (the user's development profile, only read), town5 (original 5: a story
    // that a Town row starts), or an original slot with +choice (the menu over the first authored choice of that story).
    // to: original slots or userN, comma separated, each written into its own slot of the isolated folder.
    internal static void StoryLoad973(string root,string output,string selection)
    {
        if(selection.StartsWith("drive-",StringComparison.Ordinal)){Drive973(root,output,selection[6..]);return;}
        var c=new S.Checks();checks.Clear();failures.Clear();string[] part=selection.Split(':');if(part.Length is <2 or >3)throw new ArgumentException("story-load973: from:to[:refused]");
        string from=part[0],to=part[1];bool refused=part.Length==3&&part[2]=="refused";
        string inputs=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA"),user=Path.Combine(root,"Ported Game/Saves/DevelopmentSlots949/profile-manual956");
        string folder=Path.Combine(output,"Tools","Artifacts","story973");Directory.CreateDirectory(output);
        var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var log=new List<string>();var watch=Stopwatch.StartNew();
        Saves Open(Saves.Test test)=>new(new Saves.Request(folder,test,7),vfs,index,inputs,output,line=>{lock(log)log.Add(line);Console.WriteLine(line);});
        (string Dat,string Sth) Files(string name)
        {
            bool mine=name.StartsWith("user",StringComparison.Ordinal);int n=int.Parse(mine?name[4..]:name);string dat=Path.Combine(mine?user:Path.Combine(inputs,"SAVE"),Sys4NativeSaveListing.SlotFileName(n));
            return(dat,Path.ChangeExtension(dat,"STH"));
        }
        var targets=to.Split(',');var saves=Open(Saves.Test.Save);
        // The target files go into slots 0.. of the isolated folder; slot numbers 7.. stay free for saves.
        for(int n=0;n<targets.Length;n++)
        {
            var file=Files(targets[n]);File.WriteAllBytes(Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(n)),S.Read(file.Dat));
            if(File.Exists(file.Sth))File.WriteAllBytes(Path.Combine(folder,Path.ChangeExtension(Sys4NativeSaveListing.SlotFileName(n),"STH")),S.Read(file.Sth));
        }
        Play956? play=null;
        try
        {
            // The oracle of each target: loaded with a caller that runs nothing, as the Title does.
            var expected=new Seen973[targets.Length];
            for(int n=0;n<targets.Length;n++)
            {
                var alone=new Play956(root,output,"title",S.Read(Files(targets[n]).Dat),saves,index,true,menuLoad970:true);
                expected[n]=Settle973(alone,"title-loaded "+targets[n]);saves.Finish(false);alone.Dispose();saves.Close();saves=Open(Saves.Test.Save);
            }
            if(refused){Refused973(c,root,output,from,folder,saves,index,Files(targets[0]).Dat,()=>Open(Saves.Test.Save),Files);}
            else
            {
                bool town=from=="town5",choice=from.EndsWith("+choice",StringComparison.Ordinal);string source=town?"5":choice?from[..^7]:from;
                play=new Play956(root,output,"story",S.Read(Files(source).Dat),saves,index,true,menuLoad970:true);
                for(int n=0;n<targets.Length;n++)
                {
                    var at=Story973(c,play,n==0&&town,n==0&&choice,"before load "+n);
                    Load973(c,play,saves,n,expected[n],targets[n],from);
                    if(n+1<targets.Length&&play.Session.G(0)!=Story971)throw new InvalidOperationException("The next load needs a story.");
                }
            }
            saves.Close();c.Check(saves.LastClosing is null or{State:Store.State.Saved},"quitting writes the shared files: "+saves.LastClosing?.State+"/"+saves.LastClosing?.Reason);
        }
        catch(Exception e){c.Check(false,selection+": "+e);}
        finally{try{saves.Close();}finally{play?.Dispose();File.WriteAllLines(Path.Combine(output,"log.txt"),log);}}
        c.Count+=checks.Count;c.Failures.AddRange(failures);foreach(string f in c.Failures)Console.WriteLine("FAIL973 "+f);
        Console.WriteLine((c.Failures.Count==0?"PASS":"FAIL")+"973 story-load "+selection+" checks="+c.Count+" failures="+c.Failures.Count+" seconds="+watch.Elapsed.TotalSeconds.ToString("F0"));if(c.Failures.Count!=0)Environment.ExitCode=1;
    }
    // The route of the player driver (--canonical-drive972=inside:) without Unity: the same input fixture. from: an original slot or userN;
    // to: the targets, each into its own slot.
    private static void Drive973(string root,string output,string selection)
    {
        timeBeginPeriod(1);var c=new S.Checks();checks.Clear();failures.Clear();string[] part=selection.Split(':');
        string inputs=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA"),user=Path.Combine(root,"Ported Game/Saves/DevelopmentSlots949/profile-manual956"),folder=Path.Combine(output,"Tools","Artifacts","drive973");
        Directory.CreateDirectory(output);var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var log=new List<string>();
        byte[] File_(string name)=>S.Read(Path.Combine(name.StartsWith("user",StringComparison.Ordinal)?user:Path.Combine(inputs,"SAVE"),Sys4NativeSaveListing.SlotFileName(int.Parse(name.StartsWith("user",StringComparison.Ordinal)?name[4..]:name))));
        var saves=new Saves(new Saves.Request(folder,Saves.Test.Save,7),vfs,index,inputs,output,line=>{lock(log)log.Add(line);Console.WriteLine(line);});
        var targets=part[1].Split(',');for(int n=0;n<targets.Length;n++)File.WriteAllBytes(Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(n)),File_(targets[n]));
        Play956? play=null;var watch=Stopwatch.StartNew();
        try
        {
            play=new Play956(root,output,"story",File_(part[0]),saves,index,true,menuLoad970:true);
            for(int n=0;n<=targets.Length;n++)
            {
                if(play.Session.G(0)==Story971)Waiting971(play);else{int ready=0;play.Drive(()=>ready>=40,t=>{if(Ready970(play,t))ready++;},"town");}
                Console.WriteLine("DRIVE973 session="+n+" mode="+play.Session.G(0)+" at="+CanonicalStoryLoad972.Message(play.Live));
                if(n==targets.Length)break;
                using var inside=new CanonicalLoadInside973(play.Live,play.Input,name=>Console.WriteLine("DRIVE973 look="+name+" "+CanonicalStoryLoad972.Message(play.Live)),n);
                var running=play;running.Drive(()=>running.Handoff970,t=>inside.Step(t),"inside "+n);
                c.Check(play.Handoff970,"load "+n+" reaches the handoff");play.Commit970();
            }
            saves.Close();c.Check(saves.LastClosing is null or{State:Store.State.Saved},"quitting writes the shared files");
        }
        catch(Exception e){c.Check(false,selection+": "+e);}
        finally{try{saves.Close();}finally{play?.Dispose();File.WriteAllLines(Path.Combine(output,"log.txt"),log);}}
        c.Count+=checks.Count;c.Failures.AddRange(failures);foreach(string f in c.Failures)Console.WriteLine("FAIL973 "+f);
        Console.WriteLine((c.Failures.Count==0?"PASS":"FAIL")+"973 drive "+selection+" checks="+c.Count+" failures="+c.Failures.Count+" seconds="+watch.Elapsed.TotalSeconds.ToString("F0"));if(c.Failures.Count!=0)Environment.ExitCode=1;
    }
    // Bring the running session to the moment at which the menu is opened.
    private static Sys4VmTrace Story973(S.Checks c,Play956 play,bool fromTown,bool atChoice,string what)
    {
        Sys4VmTrace at;
        if(fromTown)
        {
            var hands=new MenuEntries957Tests.Player(play.Session.Client);hands.Settle();int[] point=CanonicalWorkshop674.Point(hands.L,2,0xB,0xF,0x19F,0x203,0x267);hands.Hover(point);hands.Press(false,point);hands.Detach();
            at=Waiting971(play);for(int n=0;n<3;n++)at=Next971(play);play.Reroute964();
        }
        else at=Waiting971(play);
        if(atChoice){for(int n=0;n<40&&!Chooses971(at);n++)at=Next971(play);c.Check(Chooses971(at),what+": the story reaches a choice");}
        c.Check(play.Session.G(0)==Story971&&Waits971(at),what+": inside a story: mode "+play.Session.G(0)+" at "+at.ActiveScriptName);
        var ahead=play.Live.StoryAhead971;Console.WriteLine("BEFORE973 "+what+" "+at.ActiveScriptName+"@"+at.StopByteOffset.ToString("X")+" story="+play.Live.RestoredStory964?.Running+" ahead="+(ahead==null?"none":"read="+ahead.Read+" decoded="+ahead.Decoded+" unused="+ahead.Unused)+" music="+play.Session.Observe().Scalars["music track"]);
        return at;
    }
    // The loaded session at its first controllable moment, then two moments further.
    private static Seen973 Settle973(Play956 p,string what)
    {
        int mode=p.Session.G(0);Sys4VmTrace at=default!;
        if(mode==Story971)at=Waiting971(p);
        else{int ready=0;p.Drive(()=>ready>=40,t=>{at=t;if(Ready970(p,t))ready++;},what);}
        var look=See971(p,what,at);var contexts=Contexts971(p.Vm);var strings=p.Session.Observe().Strings.Where(x=>x.Key<p.Session.SavedStrings).OrderBy(x=>x.Key).Select(x=>x.Key+"="+x.Value).ToArray();
        var integers=Live956(p);var lines=p.Vm.CaptureNativeHistory950().Records.ToArray();
        string history=lines.Length+":"+HashOf(lines.Select(r=>r.Flags+" "+r.Size+" "+Convert.ToHexString(r.Text.ToArray())))[..12]+" text="+Records972(p,55000)+" name="+Records972(p,59000);string records=p.Vm.NativeAdvText!.InspectCurrentMessageRecords680();Console.WriteLine("RECORDS973 "+what+" "+records);var scalars=p.Session.Observe().Scalars;string music=scalars["music requested"]+"/"+scalars["music track"];var next=new List<string>();
        if(mode==Story971)for(int n=0;n<2;n++){at=On971(p);var l=See971(p,what+" +"+(n+1),at);next.Add(l.Script+"@"+l.Block+"/"+l.Stop+" "+l.Text+"/"+l.Records+"/"+l.Glyphs);}
        return new(mode,integers,strings,look,contexts,music,records,history,next.ToArray());
    }
    private static void Load973(S.Checks c,Play956 play,Saves saves,int slot,Seen973 expected,string name,string from)
    {
        string where="load of "+name+" inside "+from+": ";string carried=play.Vm.NativeAdvText!.InspectCurrentMessageRecords680();
        var old=play.Session.Client;var owner=play.Owner;var ahead=play.Live.StoryAhead971;uint random=play.Vm.RandomState;string shared=Play956.SharedState970(play.Vm);
        bool handed=play.LoadSlot970(slot);c.Check(handed,where+"the row reaches the verified handoff; route idle="+play.Route.Idle+" refusals="+play.Vm.NativeLoadRefusals970);
        if(!handed)throw new InvalidOperationException("no handoff");
        c.Check(play.Route.Asked,where+"the script asked");
        c.Check(old.Game.HasCanonicalSession&&!old.Sound.Retired729&&!old.Lifetime.Started&&ReferenceEquals(saves.Owner,owner),where+"until the handoff the story keeps its session, sound and save owner");
        double built=play.BuildMs970;play.Commit970();var next=play.Session.Client;
        c.Check(old.Lifetime.Complete&&old.Lifetime.Stages.SequenceEqual(new[]{"session","sound","timing"})&&!old.Game.HasCanonicalSession&&old.Sound.Retired729&&next.Game.HasCanonicalSession&&!next.Sound.Retired729,
            where+"the old session, sound and clock retire once: "+string.Join(",",old.Lifetime.Stages));
        c.Check(ReferenceEquals(saves.Owner,next.Session.SaveOwner956)&&!ReferenceEquals(saves.Owner,owner),where+"the save folder has the new owner only");
        c.Check(shared==Play956.SharedState970(next.Session.Core.Vm),where+"the shared values and read marks continue from the story");
        Console.WriteLine("LOAD973 "+name+" buildMs="+built.ToString("F0")+" randomCarried="+(random==next.Session.Core.Vm.RandomState));
        var seen=Settle973(play,"loaded "+name+" inside "+from);
        if(ahead!=null){var until=Stopwatch.StartNew();while(!ahead.Idle&&until.ElapsedMilliseconds<5000)Thread.Sleep(10);c.Check(ahead.Unused==0&&!ReferenceEquals(play.Live.StoryAhead971,ahead),where+"the look-ahead of the story holds no picture and is not the new one: "+ahead.Unused+" idle="+ahead.Idle);}
        // The ten text layouts belong to the process (44EE10, Save972Text): where the loaded screen writes no message,
        // the revealed count of the current layout stays the one of the story. Nothing of its records stays.
        if(seen.Mode!=Story971&&seen.Records!=expected.Records)
        {
            string Revealed(string s)=>s.Split(' ').Single(x=>x.StartsWith("revealed=",StringComparison.Ordinal));
            c.Check(seen.Records==expected.Records.Replace(Revealed(expected.Records),Revealed(carried))&&seen.Records.EndsWith("records=",StringComparison.Ordinal),where+"only the carried revealed count differs: "+seen.Records+" story="+carried);
            Console.WriteLine("CARRIED973 "+where+Revealed(seen.Records)+" (from the story), title load "+Revealed(expected.Records));
            expected=expected with{Look=expected.Look with{Records=seen.Look.Records}};
        }
        Same973(c,expected,seen,where);
        c.Check(!play.Vm.NativeRestoreFaulted817,where+"no fault");
    }
    private static void Same973(S.Checks c,Seen973 a,Seen973 b,string where)
    {
        c.Check(a.Mode==b.Mode,where+"mode "+b.Mode+" expected "+a.Mode);
        var cells=Enumerable.Range(0,a.Integers.Length).Where(n=>a.Integers[n]!=b.Integers[n]).ToArray();
        c.Check(a.Integers.Length==b.Integers.Length&&cells.Length==0,where+"saved integers different: "+cells.Length+" "+string.Join(" ",cells.Take(16).Select(n=>n.ToString("X")+":"+a.Integers[n]+">"+b.Integers[n])));
        var words=a.Strings.Except(b.Strings).Concat(b.Strings.Except(a.Strings)).Select(x=>x.Split('=')[0]).Distinct().ToArray();
        c.Check(words.Length==0,where+"saved strings different: "+string.Join(",",words.Take(16)));
        c.Check(a.Contexts.SequenceEqual(b.Contexts),where+"contexts "+string.Join(" | ",b.Contexts)+" expected "+string.Join(" | ",a.Contexts));
        c.Check(a.Music==b.Music,where+"music "+b.Music+" expected "+a.Music);
        c.Check(a.Log==b.Log,where+"message log, glyph and name records "+b.Log+" expected "+a.Log);
        c.Check((a.Look.Script,a.Look.Block,a.Look.Stop,a.Look.Text,a.Look.Records,a.Look.Glyphs)==(b.Look.Script,b.Look.Block,b.Look.Stop,b.Look.Text,b.Look.Records,b.Look.Glyphs),
            where+"message "+b.Look.Script+"@"+b.Look.Block+"/"+b.Look.Stop+" "+b.Look.Text+"/"+b.Look.Records+"/"+b.Look.Glyphs+" expected "+a.Look.Script+"@"+a.Look.Block+"/"+a.Look.Stop+" "+a.Look.Text+"/"+a.Look.Records+"/"+a.Look.Glyphs);
        c.Check(a.Look.Pictures.Intersect(b.Look.Pictures).Any(),where+"picture "+string.Join(",",b.Look.Pictures)+" expected "+string.Join(",",a.Look.Pictures));
        c.Check(a.Next.SequenceEqual(b.Next),where+"the next moments "+string.Join(" | ",b.Next)+" expected "+string.Join(" | ",a.Next));
    }
    // Every refused candidate leaves the story as it was: it goes on exactly as an uninterrupted one of the same file.
    private static void Refused973(S.Checks c,string root,string output,string from,string folder,Saves first,byte[] index,string target,Func<Saves> open,Func<string,(string Dat,string Sth)> files)
    {
        var saves=first;byte[] source=S.Read(files(from).Dat),good=S.Read(target),bad=(byte[])good.Clone();for(int n=bad.Length/2;n<bad.Length/2+64;n++)bad[n]^=0x5A;
        string path=Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(0));
        List<string> Run(Action<Play956>? between)
        {
            var seen=new List<string>();var play=new Play956(root,output,"story",source,saves,index,true,menuLoad970:true);
            try
            {
                var at=Waiting971(play);void Note(string what){var l=See971(play,what,at);seen.Add(l.Script+"@"+l.Block+"/"+l.Stop+" "+l.Text+"/"+l.Records+"/"+l.Glyphs);}
                Note("start");between?.Invoke(play);
                for(int n=1;n<=3;n++){at=On971(play);Note("moment "+n);}
                seen.Add("music "+play.Session.Observe().Scalars["music requested"]+"/"+play.Session.Observe().Scalars["music track"]);
            }
            finally{saves.Finish(false);play.Dispose();saves.Close();saves=open();}
            return seen;
        }
        var alone=Run(null);
        var refused=Run(play=>
        {
            var client=play.Session.Client;var vm=play.Vm;var notices=new List<string>();saves.ShowNotice959=n=>{notices.Add(n.Slot+"|"+n.Kind+"|"+n.Body.Replace('\n','/'));return ()=>true;};
            void Refuse(string what,Action arm,Action undo,bool atRow,string reason)
            {
                var before=Live956(play);int count=notices.Count,refusals=vm.NativeLoadRefusals970;uint random=vm.RandomState;string shared=Play956.SharedState970(vm);arm();
                bool gone=play.LoadSlot970(0);
                c.Check(!gone&&play.Route.Idle=="SAVE.BIN"&&ReferenceEquals(play.Session.Client,client)&&client.Game.HasCanonicalSession&&!client.Sound.Retired729,what+": the story stays, its list is open: "+play.Route.Idle);
                c.Check(notices.Count==count+1&&notices[^1].StartsWith("0|LoadRefused|",StringComparison.Ordinal)&&notices[^1].Contains(reason,StringComparison.OrdinalIgnoreCase),what+": one notice: "+(notices.Count>count?notices[^1]:"none"));
                c.Check(vm.NativeLoadRefusals970==refusals+(atRow?0:1),what+": "+(atRow?"the press never reaches the script":"the load command is refused"));
                c.Check(saves.Owner==client.Session.SaveOwner956&&vm.RandomState==random&&Play956.SharedState970(vm)==shared,what+": save owner, random stream and shared state stay");
                undo();play.Leave();c.Check(Waits971(Last971(play))&&!vm.NativeRestoreFaulted817,what+": back at the same moment");
                var after=Live956(play);var changed=Enumerable.Range(0,before.Length).Where(n=>before[n]!=after[n]).ToArray();Console.WriteLine("REFUSED973 "+what+" menuCells="+string.Join(" ",changed.Select(n=>n.ToString("X")))+" "+notices[^1]);
            }
            Refuse("a damaged file",()=>File.WriteAllBytes(path,bad),()=>File.WriteAllBytes(path,good),true,"");
            Sys4CanonicalRestoreClient832? candidate=null;
            Refuse("a failure after the complete candidate",()=>play.BeforeHandoff970=next=>{candidate=next;throw new InvalidOperationException("Test failure after the complete candidate.");},()=>play.BeforeHandoff970=null,false,"Test failure after the complete candidate.");
            c.Check(candidate is{Lifetime:{Complete:true},Sound:{Retired729:true}}&&!candidate.Game.HasCanonicalSession,"the unused candidate is retired completely");
        });
        c.Check(alone.SequenceEqual(refused),"the story goes on as without the refused loads: "+string.Join(" | ",refused)+" expected "+string.Join(" | ",alone));
    }
}
