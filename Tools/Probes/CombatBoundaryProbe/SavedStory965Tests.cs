using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Original saves that were made inside a story (965). Numeric ids, offsets,
// counts, states and hashes only; no text or picture is printed.
// selection: facts | reach:<missing opcodes, hex, comma separated> | <slot>[:end]
internal static class SavedStory965Tests
{
    internal static void Run(string root,string output,string selection)
    {
        if(selection=="facts"){Facts(root,output);return;}
        if(selection.StartsWith("reach:",StringComparison.Ordinal)){Reach(root,output,selection[6..].Split(',').Select(x=>Convert.ToUInt32(x,16)).ToHashSet());return;}
        var part=selection.Split(':');int slot=int.Parse(part[0]);bool end=part.Contains("end");string result="";
        ThreadPool.GetMaxThreads(out int workers,out int io);ThreadPool.SetMinThreads(Math.Min(256,workers),Math.Min(256,io));
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,mode)=>
        {
            if(mode!=1)throw new InvalidDataException("Save "+slot+" is no story save.");
            var p=new MenuEntries957Tests.Player(client);var voices=new VoiceSession968Tests.Watch(client);
            try{result=Play(client,p,end);}
            finally
            {
                Console.WriteLine(voices.Report());voices.Detach();
                var s=client.Session;var story=s.RestoredStory964;
                Console.WriteLine("AT "+s.Core.Vm.NativeRestoreActiveSource857+" faulted="+s.Core.Vm.NativeRestoreFaulted817+(story==null?"":" admitted="+string.Join(",",story.Admitted)+" pictures="+story.Pictures+" pictureWorst="+story.PictureWorstMilliseconds.ToString("F1")+" preparationWorst="+story.PreparationWorstMilliseconds.ToString("F0")));
                Console.WriteLine("SLOWCOUNT "+p.Slow.Count+" goal="+MenuEntries957Tests.Player.Goal+" worst="+p.Worst.ToString("F1"));
                foreach(var x in p.Slow)Console.WriteLine("SLOW "+x);
            }
            p.Detach();
        });
        Console.WriteLine("PASS965_SAVED_STORY "+selection+" "+result);
    }
    private static string Play(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,bool end)
    {
        var s=client.Session;var vm=s.Core.Vm;var story=s.RestoredStory964!;int G(uint k)=>vm.TryGetGlobalInteger(k,out int n)?n:0;
        void Check(bool ok,string why){if(!ok)throw new InvalidDataException("SavedStory965: "+why);}
        var profile=client.Preparation834.StoryProfile907;var pixels=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];
        string Frame(){s.CaptureNativeRestorePresentation897(pixels);int lit=0;for(int k=0;k<pixels.Length;k++)if(k%4!=3&&pixels[k]!=0)lit++;return "lit="+lit+" sha="+LoadAdmission946Tests.Hash(pixels)[..16];}
        int texts=0,voices=0,muted=0,images=0;var route=new List<string>{vm.NativeRestoreActiveSource857};
        void Watch(Sys4Script source,Sys4Instruction i)
        {
            string at=vm.NativeRestoreActiveSource857;if(at!=route[^1]&&route.Count<200)route.Add(at);
            if(!story.Running)return;
            if(i.Opcode is 0x6E or 0x196)texts++;else if(i.Opcode==0xC4){voices++;if(vm.AudioState.SuppressVoicePresentationRequests)muted++;}else if(i.Opcode is 0x1F9 or 0x249)images++;
        }
        vm.ManagedInstruction+=Watch;
        string first=Frame();
        Console.WriteLine("FIRST source="+profile.Source.Name+" id="+profile.Source.Id+" savedPictures="+profile.Source.Secondary+" active="+vm.NativeRestoreActiveSource857+"@"+vm.NativeSavedInstructionByte716.ToString("X")+" mode="+G(0)+" day="+G(Sys4CanonicalRestoreAction829.ElapsedDays)+" running="+story.Running+" track="+(vm.AudioState.NativeSavedMusicTrackKnown724?vm.AudioState.NativeSavedMusicIdentity785:-1)+" lines="+((Sys4NativeAdvText)vm.NativeAdvText!).TimedShowCount+" op1D5=["+G(0x306D)+","+G(0xFDC6C)+","+G(0xFE054)+","+G(0x2C84)+"] "+first);
        Check(story.Running&&G(0)==1&&!first.StartsWith("lit=0 ",StringComparison.Ordinal),"the first complete frame shows the running story");
        var clock=System.Diagnostics.Stopwatch.StartNew();double limit=double.TryParse(Environment.GetEnvironmentVariable("LIMIT965"),out var l)?l:end?170:40;
        int pass=0,clicked=-1,clicks=0,choices=0,held=0,away=0,left=0;Sys4VmTrace t=null!;string message="",returned="";int messageTexts=0;bool waiting=false;
        while(true)
        {
            if(clock.Elapsed.TotalSeconds>limit)throw new TimeoutException("story at "+p.last+"@"+t.StopByteOffset.ToString("X")+" op="+t.StopOpcode.ToString("X")+" label="+t.StopLabel+" reason="+t.StopReason+" pass="+pass+" clicks="+clicks+" waits="+vm.NativeMessageWaitCompletions+" texts="+texts+" route="+string.Join(">",route.TakeLast(12)));
            t=p.Step();pass++;
            if(!story.Running)
            {
                if(t.StopOpcode==0xC8&&p.last!="SYSTEM4.BIN")away++;
                if(away>200){returned=p.Settle();if(!story.Running)break;away=0;}
                continue;
            }
            away=0;
            if(t.StopLabel=="native-message-wait-pending"&&vm.NativeMessageWaitCompletions!=clicked)
            {
                if(message.Length==0){message="message ms="+clock.ElapsedMilliseconds+" pass="+pass+" at="+p.last+"@"+t.StopByteOffset.ToString("X")+" lines="+((Sys4NativeAdvText)vm.NativeAdvText!).TimedShowCount+" "+Frame();Console.WriteLine("MESSAGE "+message);Check(((Sys4NativeAdvText)vm.NativeAdvText!).TimedShowCount>0,"the saved line was shown before the first wait");messageTexts=texts;}
                clicked=vm.NativeMessageWaitCompletions;clicks++;waiting=true;s.RestoreDeviceInput788!.QueueMouseMessage(0,true);s.RestoreDeviceInput788.QueueMouseMessage(0,false);continue;
            }
            if(clicks==1&&waiting&&vm.NativeMessageWaitCompletions>clicked)
            {waiting=false;Console.WriteLine("CLICK answered ms="+clock.ElapsedMilliseconds+" pass="+pass+" at="+p.last+"@"+t.StopByteOffset.ToString("X"));}
            if(p.last=="BUNKI.BIN"&&t.StopByteOffset==0xCC8)
            {
                if(++held<120)continue;held=0;
                Check(choices<20,"choices end");int rows=G(0x136F85),row=choices++%Math.Max(1,rows);int L(int k)=>p.L((uint)k);
                int x=L(0x11+row)+(L(0x39+4*row)+L(0x3A+4*row))/2+L(0),y=L(0x25+row)+(L(0x3B+4*row)+L(0x3C+4*row))/2+L(1);
                Console.WriteLine("CHOICE rows="+rows+" row="+row+" point="+x+","+y+" texts="+texts);p.Hover(new[]{x,y});p.Press(false,new[]{x,y});
                if(!end&&clicks>0)break;
                continue;
            }
            // An ordinary place inside the story (a shop, the map) is left with the right button.
            if(p.last!="BUNKI.BIN"&&t.StopOpcode==0xC8&&!story.Admitted.Any(id=>s.Closure[id].LogicalId==p.last)){if(++held>200&&left<8){Console.WriteLine("INSIDE "+p.last+"@"+t.StopByteOffset.ToString("X")+" mode="+G(0));p.Press(true);held=0;left++;}}else held=0;
            if(!end&&clicks>=2)break; // the line after the click waits for its own click
        }
        vm.ManagedInstruction-=Watch;
        Check(clicks>0&&vm.NativeMessageWaitCompletions>0&&(texts>messageTexts||choices>0||returned.Length!=0),"the click showed the next line, a choice or the end");
        Check(muted==0&&vm.OpaqueNativeTextReads698==0&&!vm.NativeRestoreFaulted817,"ordinary presentation");
        string result="seconds="+clock.Elapsed.TotalSeconds.ToString("F1")+" passes="+pass+" clicks="+clicks+" choices="+choices+" left="+left+" texts="+texts+" voices="+voices+" images="+images+" route="+string.Join(">",route.Take(40));
        if(!end)return result;
        Console.WriteLine("RETURN "+returned+" mode="+G(0)+" day="+G(Sys4CanonicalRestoreAction829.ElapsedDays)+" "+Frame());
        Check(G(0)!=1||p.last!="SYSTEM4.BIN","the story returned to play");
        p.Press(true);returned=p.Settle();Console.WriteLine("AFTER "+returned+" mode="+G(0));
        return result+" returns to "+p.last;
    }
    // Admission only: what the saves say about themselves. No session is built.
    private static void Facts(string root,string output)
    {
        var vfs=new LoadAdmission946Tests.CountingVfs(LoadAdmission946Tests.Vfs(root,output));int admitted=0,refused=0,other=0;var clock=System.Diagnostics.Stopwatch.StartNew();
        string folder=Path.Combine(root,LoadAdmission946Tests.Inputs);byte[] ini=File.ReadAllBytes(Path.Combine(folder,"SYS4REG.INI"));var refusals=new List<string>();
        foreach(int slot in Slots(folder))
        {
            byte[] dat=LoadAdmission946Tests.Dat(root,slot);var d=LoadAdmission946Tests.Decide(vfs,Sys4NativeSaveListing.SlotFileName(slot),dat,ini);
            var saved=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(dat,64*1024*1024));bool story=saved.Integer(0)==1;
            if(d.Refusal!=null)refusals.Add(slot+": "+d.Refusal);
            if(story){if(d.Result=="admitted"&&d.Mode==1)admitted++;else refused++;}else other++;
            if(story||d.Refusal!=null)Console.WriteLine("SAVE "+slot+" mode="+saved.Integer(0)+" frames="+string.Join(">",saved.Frames.Select(f=>vfs.GetNumericLogicalId(unchecked((int)f.ScriptId))))+" pictures="+saved.Resources764.PrimaryReloadCount+"+"+saved.Resources764.SecondaryReloadCount+" "+d.Result+" "+d.Refusal);
        }
        Console.WriteLine("FACTS stories="+admitted+"+"+refused+" others="+other+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1"));
        if(admitted!=27||refused!=1||refusals.Count!=2||!refusals[0].StartsWith("39: NotSupportedException: Slot946 requires the two-frame",StringComparison.Ordinal)||!refusals[1].StartsWith("60: NotSupportedException: Slot946 refuses saved image",StringComparison.Ordinal))
            throw new InvalidDataException("SavedStory965 facts: "+string.Join(" | ",refusals));
        Console.WriteLine("PASS965_FACTS");
    }
    private static IEnumerable<int> Slots(string folder)=>Enumerable.Range(0,210).Where(n=>File.Exists(Path.Combine(folder,"SAVE",Sys4NativeSaveListing.SlotFileName(n))));
    // Static reading: every instruction that can follow the saved place, on both sides of each
    // condition, into subroutines and called scripts. It overstates what a playthrough reaches.
    private static void Reach(string root,string output,HashSet<uint> missing)
    {
        var vfs=LoadAdmission946Tests.Vfs(root,output);string folder=Path.Combine(root,LoadAdmission946Tests.Inputs);var scripts=new Dictionary<int,(Sys4Script Script,byte[] Bytes)>();
        (Sys4Script Script,byte[] Bytes) Load(int id){if(!scripts.TryGetValue(id,out var x)){var bytes=vfs.ResolveNumeric(id).ReadAllBytes();scripts[id]=x=(Sys4ScriptParser.Parse(bytes),bytes);}return x;}
        foreach(int slot in Slots(folder))
        {
            var saved=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(LoadAdmission946Tests.Dat(root,slot),64*1024*1024));if(saved.Integer(0)!=1||saved.Frames.Length!=2)continue;
            int source=unchecked((int)saved.Frames[1].ScriptId);var place=Sys4NativeSaveFrame710.Resolve(saved.Frames[1],Load(source).Bytes);
            var starts=place.ReturnWords.Select(w=>60+(int)w*4).ToList();int from=place.BlockWord is uint block?60+(int)block*4:60;starts.Add(from);
            // The whole script from its entry is the control: it shows that the reading finds these opcodes at all.
            var (hits,called,dynamic,lines)=Follow(source,starts);var whole=Follow(source,new List<int>{60});
            Console.WriteLine("REACH "+slot+" "+vfs.GetNumericLogicalId(source)+"@"+from.ToString("X")+" returns="+place.ReturnWords.Length+" lines="+lines+" dynamic="+dynamic+" scripts="+called.Count+" missing="+Sum(hits)+" | whole: lines="+whole.Lines+" missing="+Sum(whole.Hits));
            static string Sum(List<string> hits)=>hits.Count==0?"none":string.Join("; ",hits.GroupBy(h=>h.Split(':')[0]).Select(g=>g.Key+" sites="+g.Count()+" first="+g.OrderBy(h=>h.Length).First().Split('@',2)[1]));
        }
        (List<string> Hits,SortedSet<string> Called,int Dynamic,int Lines) Follow(int source,List<int> starts)
        {
            var hits=new List<string>();var called=new SortedSet<string>();int dynamic=0,lines=0;var done=new HashSet<int>();var open=new Queue<(int Id,List<int> At,string Via)>();open.Enqueue((source,starts,""));
            while(open.Count>0)
            {
                var (id,begin,via)=open.Dequeue();var script=Load(id).Script;string name=vfs.GetNumericLogicalId(id);var seen=new HashSet<int>();var todo=new Stack<int>(begin);
                while(todo.Count>0)
                {
                    int at=todo.Pop();if(!seen.Add(at)||!script.TryGetInstruction(at,out var i))continue;
                    void To(int n){if(i.Argument(n).Type==0)todo.Push(i.Argument(n).RawValue==0xFFFFFFFF?at+4+8*i.ArgumentCount:60+(int)i.Argument(n).RawValue*4);else dynamic++;}
                    if(missing.Contains(i.Opcode))hits.Add(i.Opcode.ToString("X")+"@"+name+":"+at.ToString("X")+via);
                    if(i.Opcode is 0x6E or 0x196)lines++;
                    if(i.Opcode is 2 or 5)continue;
                    if(i.Opcode==0x8C){To(0);continue;}
                    if(i.Opcode==0xA0){To(1);To(2);continue;}
                    if(i.Opcode==0xA3){To(1);continue;} // the names it may take were stored by A2
                    if(i.Opcode is 0x8F or 0x7B)To(0);else if(i.Opcode==0xA2)To(1);else if(i.Opcode==0x90){To(4);To(5);To(6);}
                    else if(i.Opcode==3){if(i.Argument(0).Type!=0)dynamic++;else{int child=unchecked((int)i.Argument(0).RawValue);called.Add(vfs.GetNumericLogicalId(child));if(done.Add(child))open.Enqueue((child,new List<int>{60}," via "+name+":"+at.ToString("X")+via));}}
                    todo.Push(at+4+8*i.ArgumentCount);
                }
            }
            return (hits,called,dynamic,lines);
        }
        Console.WriteLine("PASS965_REACH");
    }
}
