using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// A story reached by play from a loaded original save, in the ordinary form:
// its text, pictures and voices run as in a session from the Title (user
// decision 2026-12-24). Prints numeric ids, offsets, counts and states only.
// noslide: the event chosen with FLAGS964=FEC10=<event> does not reach the slide blur of its script.
// selection: <slot>[:<town row>][:scene=<id>][:filter][:mutevoice][:noslide] or <slot>:admission
internal static class RestoredStory964Tests
{
    internal static void Run(string root,string output,string selection)
    {
        var part=selection.Split(':');int slot=int.Parse(part[0]);bool filter=part.Contains("filter");int row=part.Length>1&&int.TryParse(part[1],out int r)?r:0;string result="";
        int scene=part.Where(x=>x.StartsWith("scene=")).Select(x=>int.Parse(x[6..])).FirstOrDefault();
        ThreadPool.GetMaxThreads(out int maxWorkers,out int maxIo);ThreadPool.SetMinThreads(Math.Min(256,maxWorkers),Math.Min(256,maxIo));
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,mode)=>
        {
            var p=new MenuEntries957Tests.Player(client);var voices968=new VoiceSession968Tests.Watch(client);try{result=part.Contains("admission")?Admission(client):Play(client,p,row,scene,filter,part.Contains("mutevoice"),part.Contains("noslide"));}
            finally{Console.WriteLine(voices968.Report());voices968.Detach();var s=client.Session.RestoredStory964;Console.WriteLine("AT "+client.Session.Core.Vm.NativeRestoreActiveSource857+" faulted="+client.Session.Core.Vm.NativeRestoreFaulted817+(s==null?"":" admitted="+string.Join(",",s.Admitted)+" pictures="+s.Pictures+" pictureWorst="+s.PictureWorstMilliseconds.ToString("F1")+" preparationWorst="+s.PreparationWorstMilliseconds.ToString("F0")));
                foreach(var x in p.Slow.OrderByDescending(x=>double.Parse(x[(x.IndexOf(" ms=")+4)..].Split(' ')[0],System.Globalization.CultureInfo.InvariantCulture)).Take(8))Console.WriteLine("SLOW "+x);}
            p.Detach();
        },sceneSafety964:filter);
        Console.WriteLine("PASS964_RESTORED_STORY "+selection+" "+result);
    }
    // What a loaded session may call. Before the user decision 2026-12-24 this
    // case expected a refusal of SC5300 (11911) and of every registered scene.
    private static string Admission(Sys4CanonicalRestoreClient832 client)
    {
        var s=client.Session;var vm=s.Core.Vm;var story=s.RestoredStory964!;var names=(Kamidori.Vfs.IReadOnlyVfsResourceCatalog)s.Vfs;
        void Check(bool ok,string why){if(!ok)throw new InvalidDataException("Story964 admission: "+why);}
        Check(s.SceneSafety964==null,"the scene filter is off without its option");
        int[] end=s.Adv!.EventScenarios946.Where(id=>names.GetNumericLogicalId(id).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase)).ToArray();
        int[] scenes=ReplaySceneCatalog.Read(vm,_=>true).SelectableEntries.Select(e=>e.SceneId).Distinct().ToArray();Check(end.Contains(11911)&&scenes.Length>0,"event table and registry are present");
        var refused=new List<string>();var clock=System.Diagnostics.Stopwatch.StartNew();
        foreach(int id in end.Concat(scenes))
        {try{var source=vm.ExternalScriptResolver!(id);Check(source!=null&&source.NumericId==id&&story.Admitted.Contains(id),"prepared "+id);}catch(Exception e)when(e is NotSupportedException or InvalidOperationException or FileNotFoundException or InvalidDataException){refused.Add(id+" "+e.GetType().Name+": "+e.Message);}}
        foreach(string x in refused)Console.WriteLine("REFUSED "+x);
        // A script that is neither prepared nor a story keeps the technical refusal.
        int other=Enumerable.Range(1,20000).First(id=>{try{return names.GetNumericLogicalId(id).EndsWith(".BIN",StringComparison.OrdinalIgnoreCase)&&!s.Closure.ContainsKey(id)&&!s.Adv.IsStory964(id);}catch(FileNotFoundException){return false;}});
        string why="";try{vm.ExternalScriptResolver!(other);}catch(Exception e)when(e is NotSupportedException or InvalidOperationException){why=e.Message;}Check(why.Contains("unprepared"),"unprepared script "+other+": "+why);
        Check(refused.Count==0,"every story and registered scene is prepared: "+refused.Count+" refused");
        return "events="+s.Adv.EventScenarios946.Count+" sc5300="+string.Join(",",end)+" registered="+scenes.Length+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1");
    }
    // The lines that SHOWCC left for MES (global strings 2340..): length, number of ASCII characters, prepared by name, templates that fit. No text.
    private static string Texts965(Sys4CanonicalSession s)
    {
        var all=(System.Collections.IDictionary)typeof(Sys4Vm).GetField("_globalStrings",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(s.Core.Vm)!;var d=s.Direct!;var made=new Sys4PreparedNativeDirectText.PreparedNumericTemplates(d.NumericTemplates,Sys4CanonicalDirectText.IntegerSlot,Sys4CanonicalDirectText.PlainSlot965);int count=s.Core.Vm.TryGetGlobalInteger(0x137130,out int n)?n:0;
        return "textsAtDraw="+d.Missing965+" worst="+d.MissingWorstMilliseconds965.ToString("F1")+"ms templates="+d.NumericTemplates.Count+"/"+d.NumericTemplates.Count(x=>x.Contains(Sys4CanonicalDirectText.PlainSlot965))+" lines="+string.Join(" ",Enumerable.Range(0,Math.Min(count,8)).Select(k=>all[(uint)(0x2340+k)] is string x?x.Length+"/"+x.Count(c=>c<128)+"/"+d.Strings.Contains(x)+"/"+Enumerable.Range(0,made.Parts.Length).Count(q=>Sys4PreparedNativeDirectText.Matches(made.Parts[q],made.Plain965[q],0,x,0)):"none"));
    }
    internal static string Play(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,int row,int scene=0,bool filter=false,bool mute965=false,bool noSlide965=false)
    {
        var s=client.Session;var vm=s.Core.Vm;int G(uint k)=>vm.TryGetGlobalInteger(k,out int n)?n:0;void Check(bool ok,string why){if(!ok)throw new InvalidDataException("Story964: "+why);}
        var pixels=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];
        int Lit(){s.CaptureNativeRestorePresentation897(pixels);int n=0;for(int k=0;k<pixels.Length;k++)if(k%4!=3&&pixels[k]!=0)n++;return n;}
        string at=p.Settle();string home=p.last;Console.WriteLine("START "+at+" mode="+G(0)+" day="+G(Sys4CanonicalRestoreAction829.ElapsedDays)+" lit="+(Lit()>0));
        Check(Lit()>0,"ordinary play is shown before the story");
        int texts=0,voices=0,muted=0,images=0,saves=0,shown=0,samples=0,hidden=0,leaks=0;bool Hidden()=>s.SceneSafety964?.Active==true;bool swapped=false;var route=new List<string>();bool inside=false,entered=false;string prior="";
        void Watch(Sys4Script source,Sys4Instruction i)
        {
            // Test input: SYSTEM4's scheduled call gets this scene instead of the event that the click chose.
            if(scene!=0&&!swapped&&i.ByteOffset==0x13E0&&i.Opcode==3&&vm.NativeRestoreActiveSource857=="SYSTEM4.BIN"){swapped=true;Console.WriteLine("SCENE "+scene+" instead of "+G(i.Argument(0).RawValue));vm.SetGlobalInteger(i.Argument(0).RawValue,scene);
                // FLAGS964=2068=1: an authored story flag that the replaced event would have found set (hex=decimal, comma separated).
                foreach(string f in(Environment.GetEnvironmentVariable("FLAGS964")??"").Split(',',StringSplitOptions.RemoveEmptyEntries)){var v=f.Split('=');vm.SetGlobalInteger(Convert.ToUInt32(v[0],16),int.Parse(v[1]));Console.WriteLine("FLAG "+f);}}
            bool now=s.RestoredStory964?.Running==true;if(now&&!inside)entered=true;inside=now;
            string script=vm.NativeRestoreActiveSource857;if(entered&&script!=prior){prior=script;if(route.Count<400)route.Add(script);}
            if(!now)return;if(i.Opcode is 0x6E or 0x196)texts++;else if(i.Opcode==0xC4){voices++;if(vm.AudioState.SuppressVoicePresentationRequests)muted++;if(vm.AudioState.SuppressVoicePresentationRequests!=Hidden())leaks++;}else if(i.Opcode is 0x1F9 or 0x249)images++;else if(i.Opcode==0x20F)saves++;
        }
        bool wipe=scene!=0&&vm.ExternalScriptResolver!=null&&Sys4ScriptParser.Parse(s.Vfs.ResolveNumeric(scene).ReadAllBytes()).Instructions.Any(i=>i.Opcode==0x24F);var wiped=wipe?StripWipe24FTests.Watch(s):null;
        bool slide=scene!=0&&vm.ExternalScriptResolver!=null&&Sys4ScriptParser.Parse(s.Vfs.ResolveNumeric(scene).ReadAllBytes()).Instructions.Any(i=>i.Opcode==0x250);var slid=slide?SlideBlur250Tests.Watch(s):null;
        var formatted=new List<string>();vm.ManagedInstruction+=(_,i)=>{if(i.Opcode==0x1C8)formatted.Add(vm.NativeRestoreActiveSource857+"@"+i.ByteOffset.ToString("X")+"="+vm.ReadReplayOperand698(i.Argument(1)));};
        // mutevoice: the voice switch of every character is off, as CONFIG4 leaves it (table 2C84, 1000 entries in INITCONFIG).
        int marks965=0,silent965=0;bool voiced965=false;if(mute965)for(uint k=0;k<1000;k++)vm.SetGlobalInteger(0x2C84+k,1);
        vm.ManagedInstruction+=(_,i)=>{if(voiced965)silent965+=vm.VoiceTextPlaybackState.NativeSoundField56C965;voiced965=i.Opcode==0xC4;if(i.Opcode==0x1D5)marks965++;};
        vm.ManagedInstruction+=Watch;Console.WriteLine("ROWS "+string.Join(" ",Enumerable.Range(0,8).Select(n=>{try{var q=CanonicalWorkshop674.Point(p.L,2+n,0xB,0xF,0x19F,0x203,0x267);return n+"="+q[0]+","+q[1];}catch(InvalidOperationException){return "";}}).Where(x=>x!=""))+" entry="+p.L(0x298));
        int[] point=CanonicalWorkshop674.Point(p.L,2+row,0xB,0xF,0x19F,0x203,0x267);p.Hover(point);
        p.Press(false,point);
        var clock=System.Diagnostics.Stopwatch.StartNew();int pass=0;double limit=double.TryParse(Environment.GetEnvironmentVariable("LIMIT964"),out var l)?l:150;string last="";int same=0,clicked=-1,away=0,held=0,left=0;Sys4VmTrace t0=null!;
        while(true)
        {
            if(clock.Elapsed.TotalSeconds>limit)throw new TimeoutException("story at "+p.last+"@"+t0.StopByteOffset.ToString("X")+" op="+t0.StopOpcode.ToString("X")+" label="+t0.StopLabel+" reason="+t0.StopReason+" interactive="+vm.InteractiveMessageWaits+" pass="+pass+" same="+same+" ack="+vm.TextState.MessageAcknowledgementPending+" pending="+client.Game.CanonicalWorkPending+" route="+string.Join(">",route.TakeLast(12))+" texts="+texts+" event="+G(0xFEC10)+" waits="+vm.NativeMessageWaitCompletions);
            Sys4VmTrace t;try{t=p.Step();}catch(Exception)when(wiped!=null||slid!=null){foreach(var watch in new[]{wiped,slid}){if(watch==null)continue;string seen;try{seen=watch();}catch(InvalidDataException e){seen=e.Message;}Console.WriteLine("EFFECT before the stop: "+seen);}throw;}finally{if(formatted.Count>0&&t0!=null&&vm.NativeRestoreFaulted817)Console.WriteLine("NUMBER1C8 before the stop: "+string.Join(" ",formatted)+" "+Texts965(s));}pass++;t0=t;if(pass%40==0&&s.RestoredStory964?.Running==true){bool lit=Lit()>0;if(Hidden()){hidden++;if(lit)leaks++;}else{samples++;if(lit)shown++;}}
            if(entered&&!s.RestoredStory964!.Running){if(t.StopOpcode==0xC8&&p.last!="SYSTEM4.BIN")away++;if(away>200){at=p.Settle();if(!s.RestoredStory964.Running)break;}}else away=0;
            // An ordinary place that the story opened (a shop) is controllable play: the right button leaves it.
            if(s.RestoredStory964?.Running==true&&t.StopOpcode==0xC8&&p.last!="SYSTEM4.BIN"){if(++held>200&&left<8){Console.WriteLine("INSIDE "+p.last+"@"+t.StopByteOffset.ToString("X")+" mode="+G(0));p.Press(true);held=0;left++;continue;}}else held=0;
            string now=p.last+"@"+t.StopByteOffset.ToString("X")+"/"+t.StopLabel;if(now==last)same++;else{same=0;last=now;}
            if(same is 400 or 4000)Console.WriteLine("HOLD "+now+" waits="+vm.NativeMessageWaitCompletions+" n="+p.last);
            // A message is acknowledged by one owned mouse event pair, as the live window delivers it.
            if(t.StopLabel=="native-message-wait-pending"&&vm.NativeMessageWaitCompletions!=clicked){clicked=vm.NativeMessageWaitCompletions;s.RestoreDeviceInput788!.QueueMouseMessage(0,true);s.RestoreDeviceInput788.QueueMouseMessage(0,false);}
        }
        vm.ManagedInstruction-=Watch;p.Stage(Sys4InputSnapshot.AvailableIdle);var story=s.RestoredStory964!;
        Console.WriteLine("STORY seconds="+clock.Elapsed.TotalSeconds.ToString("F1")+" passes="+pass+" texts="+texts+" opaqueReads="+vm.OpaqueNativeTextReads698+" voices="+voices+"/"+muted+" shown="+shown+"/"+samples+" hidden="+hidden+" leaks="+leaks+" images="+images+" pictures="+story.Pictures+" targets="+story.Targets+" left="+left+" event="+G(0xFEC10)+" acknowledged="+vm.NativeMessageWaitCompletions+" route="+string.Join(">",route.Take(60)));
        Console.WriteLine("VOICE965 marks="+marks965+" silent="+silent965+"/"+voices);Check(marks965==silent965&&(!mute965||marks965>0),"every marked voice is silent and no other");
        Console.WriteLine("PLAINWAIT965 0xFA waits="+vm.NativePlainWaits965+" skips="+vm.NativePlainWaitSkips965+" indicatorDraws="+vm.NativeAdvText!.WaitIndicatorDrawCount);
        if(formatted.Count>0)Console.WriteLine("NUMBER1C8 "+string.Join(" ",formatted)+" "+Texts965(s));
        if(slid!=null&&!noSlide965)Console.WriteLine("SLIDE "+slid());
        if(wiped!=null)Console.WriteLine("WIPE "+wiped());
        bool registered=scene!=0;Check(!registered||swapped&&story.Admitted.Contains(scene),"the scene was the scheduled call");
        // The filter hides a registered scene only while it runs; everything else is presented as in a session from the Title.
        if(filter&&registered)Check(vm.OpaqueNativeTextReads698>0&&hidden>0&&muted>0&&leaks==0,"the player's filter hides the scene");
        else Check(vm.OpaqueNativeTextReads698==0&&muted==0&&shown>0,"ordinary presentation");
        Check(texts>0&&Lit()>0,"the story ran and play is shown afterwards");
        Console.WriteLine("RETURN "+at+" mode="+G(0)+" day="+G(Sys4CanonicalRestoreAction829.ElapsedDays));
        // Ordinary play goes on: another place of the screen answers the pointer and the right button.
        p.Press(true);for(int n=0;n<4&&p.last=="MES.BIN";n++){p.Settle();p.Press(false);}at=p.Settle();Console.WriteLine("AFTER "+at+" mode="+G(0));
        Check(!vm.NativeRestoreFaulted817,"session is alive");
        return "story "+string.Join(",",story.Admitted)+" returns to "+p.last;
    }
}
