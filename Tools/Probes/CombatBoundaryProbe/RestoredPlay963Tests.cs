using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// Ordinary play after a load of an original save, by real clicks: a battle on the
// Field map, a stage entered from the Town or the Workshop, buying, selling and
// crafting. Prints script names, offsets and numeric IDs only.
internal static class RestoredPlay963Tests
{
    private sealed class Reached:Exception{internal Reached(string m):base(m){}}
    // Field saves with units of the opposing side (category 2), read from the containers only.
    private static void FieldSaves(string root)
    {
        foreach(string path in Directory.GetFiles(Path.Combine(root,LoadAdmission946Tests.Inputs,"SAVE"),"SAVE*.DAT").OrderBy(x=>x,StringComparer.Ordinal))
        {
            Sys4NativeSaveSlot710 slot;try{slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(File.ReadAllBytes(path),64*1024*1024));}catch(Exception e)when(e is InvalidDataException or NotSupportedException or ArgumentException){continue;}
            int V(int cell)=>slot.Integer((uint)cell);if(V(0)!=4)continue;var live=Enumerable.Range(1,48).Where(n=>(V(0x53C16+n)&1)!=0).ToArray();
            Console.WriteLine("FIELDSAVE "+Path.GetFileName(path)+" stage="+V(0x378B)+" phase="+V(0x4FDCB)+" units="+string.Join(" ",live.GroupBy(n=>V(0x60CAE+n)).Select(g=>g.Key+"x"+g.Count()))+" option="+V(0x321E).ToString("X"));
        }
    }
    internal static void Run(string root,string output,string selection)
    {
        if(selection=="list"){FieldSaves(root);return;}
        var part=selection.Split(':');int slot=int.Parse(part[0]);string what=part[1];string result="";
        ThreadPool.GetMaxThreads(out int maxWorkers,out int maxIo);ThreadPool.SetMinThreads(Math.Min(256,maxWorkers),Math.Min(256,maxIo));
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,mode)=>
        {
            var p=new MenuEntries957Tests.Player(client);var vm=client.Session.Core.Vm;var blur=Blur964Tests.Last=new Blur964Tests.Seen(client.Session);
            var first=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];client.Session.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,first);
            Console.WriteLine("FIRSTFRAME slot="+slot+" sha256="+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(first)));
            try{result=what switch{"battle"=>Battle(client,p),"lost"=>Battle(client,p,true),"stage"=>Stage(client,p,mode),"shop"=>Shop(client,p),"drag"=>Drag(client,p,mode),"move"=>Move(client,p),"pictures"=>Pictures(client,p),"place"=>Place(client,p),"copies"=>Copies(client,p),_=>throw new ArgumentException(what)};}
            finally
            {
                Console.WriteLine("BLUR251 "+blur);
                Console.WriteLine("PLAY at "+p.last+" worst="+p.Worst.ToString("F0")+" faulted="+vm.NativeRestoreFaulted817+" movies="+client.Session.Movies!.Runtime.LoadCount+" waits="+string.Join(" ",client.Session.Movies.Runtime.DevelopmentLoadWaits)+" feedbackReady="+client.Session.FeedbackMoviesReady963+(client.Session.MenuImages957 is {} m?" onDemand="+m.OnDemand+" ms="+m.OnDemandMilliseconds.ToString("F0")+" worst="+m.OnDemandWorstMilliseconds.ToString("F0"):"")+Images(client.Session));
                foreach(var s in p.Slow.OrderByDescending(x=>double.Parse(x[(x.IndexOf(" ms=")+4)..].Split(' ')[0],System.Globalization.CultureInfo.InvariantCulture)).Take(6))Console.WriteLine("SLOW "+s);
            }
            p.Detach();
        });
        Console.WriteLine("PASS963_RESTORED_PLAY "+selection+" "+result);
    }
    private static string Images(Sys4CanonicalSession s)
        =>s.Cold.Images!.Deferred963 is {} d?" playImages="+d.OnDemand+"/"+s.PlayImagesPlanned963+" worst="+d.OnDemandWorstMilliseconds.ToString("F1"):"";
    // 964: the large battle frame sheets are decoded by the worker from the first Field pass on; their commands take the result.
    // Their pixels, and those of a sample of the other waiting pictures, equal an independent decode of the same file.
    private static string Pictures(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p)
    {
        const System.Reflection.BindingFlags Any=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public;
        void Must(bool ok,string what){if(!ok)throw new InvalidDataException(what);}
        var s=client.Session;var d=s.Cold.Images!.Deferred963!;
        p.Settle();Must(p.last=="FIELD.BIN","not on the Field: "+p.last);var clock=System.Diagnostics.Stopwatch.StartNew();
        while(!d.LargeDone964){if(clock.Elapsed.TotalSeconds>30)throw new TimeoutException("large sheets");Thread.Sleep(5);}
        int ready=d.LargeReady964;Must(ready>0,"no large sheet");
        var waiting=((System.Collections.IDictionary)d.GetType().GetField("pending",Any)!.GetValue(d)!).Values.Cast<object>().ToArray();int large=0,compared=0;double worst=0,small=0;var bytes=0L;
        for(int n=0;n<waiting.Length;n++)
        {
            object w=waiting[n];object F(string name)=>w.GetType().GetField(name,Any)!.GetValue(w)!;
            int id=(int)F("Resource");uint key=(uint)F("Key");bool divided=(bool)F("Divided"),kept=(bool)F("Kept964");var lazy=(Lazy<(Sys4NativeImageRgba Image,byte[] Pixels)>)F("Decoded");
            Must(kept==lazy.IsValueCreated,"decoded without need: "+id);if(!kept&&n%25!=0)continue;
            var plain=Sys4NativeImageRgba.Decode(s.Vfs.ResolveNumeric(id).ReadAllBytes(),32);var want=key==0?plain.Pixels:plain.WithColorKey(key);
            var (image,pixels)=lazy.Value;Must(image.Width==plain.Width&&image.Height==plain.Height&&image.SourceSha256==plain.SourceSha256&&pixels.AsSpan(0,want.Length).SequenceEqual(want),"pixels differ: "+id);
            Must(kept==(divided&&(long)image.Width*image.Height>=Sys4CanonicalDeferredImages963.LargePixels964||d.BattleLiterals964.Contains(id)),"choice: "+id); // the battle's own literals too
            var one=System.Diagnostics.Stopwatch.StartNew();s.PreparePictureForCommand964(id,key,divided);double ms=one.Elapsed.TotalMilliseconds;if(kept){large++;bytes+=pixels.Length;worst=Math.Max(worst,ms);}else small=Math.Max(small,ms);
            Must(!d.Has(id,key,divided)&&s.Cold.Loader!.HasVariant(id,key,divided),"not prepared: "+id);compared++;
        }
        Must(large==ready,"large "+large+" of "+ready);
        // A picture without a file stops the command that asks for it, with its number.
        const int Missing=0x00FFFFF0;d.Plan(Missing,0,false,s.Keys.Next());string? error=null;try{s.PreparePictureForCommand964(Missing,0,false);}catch(Exception e){error=e.GetType().Name+": "+e.Message;}
        Must(error?.Contains("resource="+Missing+":")==true&&d.Has(Missing,0,false),"missing picture: "+error);
        return "waiting="+waiting.Length+" compared="+compared+" large="+large+" keptMB="+(bytes>>20)+" largeUploadWorst="+worst.ToString("F1")+" otherUploadWorst="+small.ToString("F1")+" missing=<"+error+">";
    }
    // 964: the pictures of a chosen place are decoded by the worker; a new choice forgets the unused ones; a picture without a
    // file stays silent there and stops its command with its number; every command gets the same pixels as without the worker.
    private static string Place(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p)
    {
        const System.Reflection.BindingFlags Any=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public;
        void Must(bool ok,string what){if(!ok)throw new InvalidDataException(what);}
        var s=client.Session;var d=s.Cold.Images!.Deferred963!;p.Settle();
        object F(object w,string name)=>w.GetType().GetField(name,Any)!.GetValue(w)!;
        var pending=(System.Collections.IDictionary)d.GetType().GetField("pending",Any)!.GetValue(d)!;object W((int,uint,bool) key)=>pending[key]!;
        bool Made((int,uint,bool) key)=>((Lazy<(Sys4NativeImageRgba Image,byte[] Pixels)>)F(W(key),"Decoded")).IsValueCreated;
        void Wait(){if(d.GetType().GetField("place964",Any)!.GetValue(d) is Task t&&!t.Wait(30000))throw new TimeoutException("place");}
        const int Missing=0x00FFFFF1;d.Plan(Missing,0,false,s.Keys.Next());
        var some=pending.Keys.Cast<(int Id,uint Key,bool Divided)>().Where(k=>k.Id!=Missing&&!d.BattleLiterals964.Contains(k.Id)&&!Made(k)).GroupBy(k=>k.Id).Where(g=>g.Count()==1).Select(g=>g.Single()).Take(6).ToArray();Must(some.Length==6,"too few waiting pictures");
        int first=d.PlaceAhead964(some.Take(4).Select(k=>k.Id).Append(Missing).ToArray());Wait();
        Must(first==5&&some.Take(4).All(Made)&&!some.Skip(4).Any(Made),"first choice: "+first);
        int second=d.PlaceAhead964(some.Skip(2).Select(k=>k.Id).ToArray());Wait();
        Must(second==4&&some.Skip(2).All(Made)&&!some.Take(2).Any(Made),"second choice: "+second);
        foreach(var k in some)
        {
            bool made=Made(k);var plain=Sys4NativeImageRgba.Decode(s.Vfs.ResolveNumeric(k.Id).ReadAllBytes(),32);var want=k.Key==0?plain.Pixels:plain.WithColorKey(k.Key);
            var (image,pixels)=((Lazy<(Sys4NativeImageRgba Image,byte[] Pixels)>)F(W(k),"Decoded")).Value;
            Must(image.SourceSha256==plain.SourceSha256&&pixels.AsSpan(0,want.Length).SequenceEqual(want),"pixels differ: "+k.Id);if(made)Must(pixels.Length==want.Length,"length kept: "+k.Id);
            s.PreparePictureForCommand964(k.Id,k.Key,k.Divided);Must(!d.Has(k.Id,k.Key,k.Divided)&&s.Cold.Loader!.HasVariant(k.Id,k.Key,k.Divided),"not prepared: "+k.Id);
        }
        string? error=null;try{s.PreparePictureForCommand964(Missing,0,false);}catch(Exception e){error=e.Message;}
        Must(error?.Contains("resource="+Missing+":")==true&&d.Has(Missing,0,false),"missing picture: "+error);
        Must(d.PlaceAhead964(Array.Empty<int>())==0,"empty choice");
        return "chosen="+first+","+second+" missing=<"+error+">";
    }
    // 964: at most six decoded beginnings of music wait; the oldest one gives way, and the session still ends without a late error.
    private static string Copies(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p)
    {
        void Must(bool ok,string what){if(!ok)throw new InvalidDataException(what);}
        p.Settle();var sound=client.Sound!;int before=sound.Streams.Released964,most=0;var made=new List<Sys4NativePcmResource>();
        for(int id=2;made.Count<9&&id<40;id++)
        {
            if(sound.Pcm.ReadForPreparation964(id) is not {} read)continue;
            var resource=read();if(sound.Streams.HasSpare964(resource,1,out bool refused)||refused)continue;
            sound.Streams.PrepareAhead964(resource,sound.Bank,1);made.Add(resource);var clock=System.Diagnostics.Stopwatch.StartNew();
            while(sound.Streams.Pending964(resource,1)!=null){if(clock.Elapsed.TotalSeconds>30)throw new TimeoutException("copy "+id);Thread.Sleep(5);}
            Must(sound.Streams.HasSpare964(resource,1,out _),"copy waits: "+id);most=Math.Max(most,made.Count(r=>sound.Streams.HasSpare964(r,1,out _)));
        }
        int released=sound.Streams.Released964-before;Must(made.Count==9&&released>=3&&most<=Sys4NativeOggPreparedStreams.WaitingCopies964,"bound: made="+made.Count+" released="+released+" most="+most);
        Must(!sound.Streams.HasSpare964(made[0],1,out _)&&sound.Streams.HasSpare964(made[8],1,out _),"the oldest gave way");
        return "made="+made.Count+" released="+released+" most="+most;
    }
    private static int G(Sys4Vm vm,uint k)=>vm.TryGetGlobalInteger(k,out int n)?n:0;
    // lost: the party is handed over to the other side, which counts as a lost map in this stage; its scenario 11911 ends in SYSTEM4's 009.
    // FIELD's own AI plays the party (fixture 670); the run ends after the first complete exchange back on the map.
    internal static string Battle(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,bool lost=false)
    {
        var vm=client.Session.Core.Vm;Sys4Script? live=null;void Find(Sys4Script source,Sys4Instruction i){if(i.ByteOffset==0x5284&&i.Opcode==0xC8)live=source;}
        vm.ManagedInstruction+=Find;p.Settle();vm.ManagedInstruction-=Find;var own=client.Session.Closure[17735];Console.WriteLine("FIELD same object as the prepared one="+ReferenceEquals(live,own.Script));
        var field=ReferenceEquals(live,own.Script)?own:new Sys4ResolvedScript(own.NumericId,own.LogicalId,live!);
        // Test input only: the fixture copies the rules of an opponent that walks to its nearest enemy (movement method 6).
        const uint Active=0x53C16,Category=0x60CAE,Rule=0x61ED8,Methods=0x14D09E;
        var units=Enumerable.Range(1,48).Where(n=>(G(vm,Active+(uint)n)&1)!=0).ToArray();bool Six(int row){for(int e=0;e<50;e++){int m=G(vm,Methods+(uint)(row*50+e));if(m==0)return false;if(m==6)return true;}return false;}
        Console.WriteLine("UNITS "+string.Join(" ",units.Select(n=>n+":"+G(vm,Category+(uint)n)+":"+G(vm,Rule+(uint)n*3)))+" phase="+G(vm,0x4FDCB)+" stage="+G(vm,0x378B));
        int six=Enumerable.Range(0,400).First(Six);foreach(int n in units.Where(n=>G(vm,Category+(uint)n)==2))vm.SetGlobalInteger(Rule+(uint)n*3,six);
        // The party stays on the player's side: handing it over counts as a lost map in some stages. The opponents come to it.
        var party=units.Where(n=>G(vm,Category+(uint)n)==1).ToArray();void Mine(){foreach(int n in party)if(G(vm,Category+(uint)n)==3)vm.SetGlobalInteger(Category+(uint)n,1);}
        using var auto=new CanonicalDebugAutoPlay670(vm,field,3,3,true,p.Stage,_=>{},_=>{}){Logged=e=>Console.WriteLine("AUTO "+e)};
        bool begun=false,battle=false;int page=0,ended=0,shown=0,clicked=-1;string was="";var pixels=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];var clock=System.Diagnostics.Stopwatch.StartNew();
        while(true)
        {
            if(clock.Elapsed.TotalSeconds>(lost?150:75))throw new TimeoutException("battle="+battle+" at "+p.last);
            Sys4VmTrace t;
            try{t=p.Step();}
            catch(MenuEntries957Tests.Stopped e)when(lost&&ended>0)
            {
                var story=client.Session.RestoredStory964!;Console.WriteLine("END "+e.Message+" admitted="+string.Join(",",story.Admitted)+" texts="+ended+" shown="+shown+" pictures="+story.Pictures);
                if(!story.Admitted.Contains(11911)||!e.Message.Contains("native-engine-reset")||shown==0)throw;
                return "lost map: 11911 runs and SYSTEM4 restarts the engine (009)";
            }
            if(lost&&client.Session.RestoredStory964!.Running)
            {
                if(ended++==0)Console.WriteLine("LOST story="+string.Join(",",client.Session.RestoredStory964.Admitted)+" after "+clock.Elapsed.TotalSeconds.ToString("F1")+" s");
                if(ended%40==0){client.Session.CaptureNativeRestorePresentation897(pixels);if(pixels.Where((b,k)=>k%4!=3&&b!=0).Any())shown++;}
                if(t.StopLabel=="native-message-wait-pending"&&vm.NativeMessageWaitCompletions!=clicked){clicked=vm.NativeMessageWaitCompletions;client.Session.RestoreDeviceInput788!.QueueMouseMessage(0,true);client.Session.RestoreDeviceInput788.QueueMouseMessage(0,false);}
                continue;
            }
            if(!begun){if(vm.IsExecutingScript(field.Script)&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0x5284)){auto.Begin(t);if(!lost)Mine();begun=true;}continue;}
            if(ended==0&&!auto.Completed)auto.Step(t);if(!lost)Mine();
            // The pages of the raised values and of the reward wait for the player's click.
            if(p.last is "SHOWGROW.BIN" or "REWARD.BIN"){if(++page%40==0)p.Press(false);continue;}
            if(lost){if(vm.NativeRestoreActiveSource857!=was){was=vm.NativeRestoreActiveSource857;Console.WriteLine("NOW "+was);}continue;}
            if(p.last=="BTL.BIN")battle=true;else if(battle&&p.last=="FIELD.BIN")return "battle returns to FIELD";
            if(auto.Completed)throw new InvalidDataException("autoplay ended "+auto.Outcome+" without a battle");
        }
    }
    internal static string Stage(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,int mode,int skip972=0)
    {
        var vm=client.Session.Core.Vm;string at=p.Settle();Console.WriteLine("START "+at);
        if(mode==6){p.Press(true);at=p.Settle();Console.WriteLine("LEAVE "+at);}
        if(p.last=="TOWN.BIN"){int row=p.L(0x298);int[] world=CanonicalWorkshop674.Point(p.L,2+row,0xB,0xF,0x19F,0x203,0x267);p.Hover(world);p.Press(false,world);at=p.Settle();Console.WriteLine("WORLD "+at);}
        if(p.last!="ALLMAP.BIN")throw new InvalidDataException("no world map: "+at);
        for(int e=4;e<p.L(0x27F);e++)
        {
            int[] place;try{place=CanonicalWorkshop674.Point(p.L,e,0xD,0x11,0x1A1,0x205,0x27F);}catch(InvalidOperationException){continue;}
            p.Hover(place);p.Press(false,place);at=p.Settle();Console.WriteLine("PLACE "+e+" "+at);if(p.last!="SELSTAGE.BIN")continue;
            for(int r=2;r<p.L(0x27F);r++)
            {
                int[] row;try{row=CanonicalWorkshop674.Point(p.L,r,0xE,0x12,0x1A2,0x206,0x27F);}catch(InvalidOperationException){continue;}
                if(skip972-->0)continue; // 972: a later stage of the lists
                p.Hover(row);p.Press(false,row);at=p.Settle();Console.WriteLine("ROW "+r+" "+at+" stage="+G(vm,0x378B)+" mode="+G(vm,0));
                for(int n=0;n<12&&p.last is "MES.BIN" or "AIM.BIN";n++){p.Press(false);at=p.Settle();Console.WriteLine("NEXT "+at+" mode="+G(vm,0));}
                if(p.last=="ORGANIZE.BIN")
                {
                    // Entries 3..8 are the listed units, 28 begins the battle once L[424] allows it.
                    Console.WriteLine("LIST "+string.Join(",",Enumerable.Range(0,6).Select(n=>G(vm,0x3C5D45+(uint)n)))+" pages="+G(vm,0x3C5D44)+" ready="+p.L(0x424)+" count="+p.L(0x422)+" at="+p.L(0x423)+" panel="+p.L(0x425)+" entries="+string.Join(" ",Enumerable.Range(0,40).Select(e=>{try{var q=CanonicalWorkshop674.Point(p.L,e,1,5,0x195,0x1F9,0);return e+"="+q[0]+","+q[1];}catch(InvalidOperationException){return "";}}).Where(x=>x!="")));
                    for(int n=0;n<6&&p.L(0x424)==0;n++){if(G(vm,0x3C5D45+(uint)n)==0)continue;Slide(3+n);Console.WriteLine("UNIT "+n+" "+p.last+" ready="+p.L(0x424)+" count="+p.L(0x422)+" at="+p.L(0x423));}
                    try{Slide(28);}catch(InvalidOperationException){Slide(27);}at=p.Settle();Console.WriteLine("BEGIN "+at+" mode="+G(vm,0));
                    void Slide(int entry){int[] q=CanonicalWorkshop674.Point(p.L,entry,1,5,0x195,0x1F9,0);q[0]+=p.L(0x425);p.Hover(q);p.Press(false,q);p.Settle();}
                    for(int n=0;n<12&&p.last is "MES.BIN" or "AIM.BIN";n++){p.Press(false);at=p.Settle();Console.WriteLine("NEXT "+at+" mode="+G(vm,0));}
                }
                if(p.last=="FIELD.BIN")return "stage "+G(vm,0x378B)+" entered, "+at;
                if(p.last!="SELSTAGE.BIN")break;
            }
            if(p.last!="SELSTAGE.BIN")throw new InvalidDataException("stage list leads to "+at);
            p.Press(true);at=p.Settle();Console.WriteLine("BACK "+at);
        }
        throw new InvalidDataException("no stage entered; at "+at);
    }
    // Select a unit of the player's side with the left button, then a listed free cell.
    internal static string Move(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p)
    {
        var vm=client.Session.Core.Vm;const uint Active=0x53C16,Category=0x60CAE,Column=0x60CE0,Row=0x60D12;p.Settle();
        var units=Enumerable.Range(1,9).Where(n=>(G(vm,Active+(uint)n)&1)!=0&&G(vm,Category+(uint)n)==1).ToArray();
        (int X,int Y) At(int n)=>(G(vm,Column+(uint)n),G(vm,Row+(uint)n));
        List<(int Entry,(int X,int Y) Cell,int[] Point)> Cells()
        {
            var r=new List<(int,(int,int),int[])>();
            for(int e=p.L(0x5338);e<p.L(0x2EE4);e++){int[] q;try{q=CanonicalPartyEntry623.ReadFieldPoint(vm,e);}catch(InvalidOperationException){continue;}uint k=(uint)p.L(0x4B68u+(uint)e);r.Add((e,(p.L(0x467Fu+k),p.L(0x48F0u+k)),q));}
            return r;
        }
        foreach(int unit in units)
        {
            var from=At(unit);var mine=Cells().Where(c=>c.Cell==from).ToArray();Console.WriteLine("UNIT "+unit+" cell="+from+" listed="+mine.Length);if(mine.Length==0)continue;
            p.Hover(mine[0].Point);p.Press(false,mine[0].Point);string at=p.Settle();var cells=Cells();Console.WriteLine("SELECTED "+at+" cells="+cells.Count);
            foreach(var c in cells.Where(c=>c.Cell!=from).OrderBy(c=>Math.Abs(c.Cell.X-from.X)+Math.Abs(c.Cell.Y-from.Y)).Take(4))
            {
                p.Hover(c.Point);p.Press(false,c.Point);at=p.Settle();Console.WriteLine("CELL "+c.Cell+" "+at+" unit="+At(unit));
                if(At(unit)!=from)return "unit "+unit+" "+from+" > "+At(unit);
                if(p.last!="FIELD.BIN"){p.Press(true);p.Settle();}
            }
            p.Press(true);p.Settle();
        }
        throw new InvalidDataException("no unit moved");
    }
    // The Field map and the world map follow the pointer while the left button is held.
    internal static string Drag(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,int mode)
    {
        var vm=client.Session.Core.Vm;string at=p.Settle();var seen=new List<string>();
        void Cursor(Sys4Script source,Sys4Instruction i){if(i.Opcode is 0x86 or 0x87)seen.Add(vm.NativeRestoreActiveSource857+"@"+i.ByteOffset.ToString("X")+":"+i.Opcode.ToString("X"));}
        if(mode==3){int[] world=CanonicalWorkshop674.Point(p.L,2+p.L(0x298),0xB,0xF,0x19F,0x203,0x267);p.Hover(world);p.Press(false,world);at=p.Settle();}
        vm.ManagedInstruction+=Cursor;string home=p.last;Console.WriteLine("HOME "+at);
        foreach(var from in new[]{(X:300,Y:200),(X:700,Y:380),(X:512,Y:120)})
        {
            void Hold(int x,int y,bool down,int passes){p.Stage(new Sys4InputSnapshot(true,down,false,false,x,y));for(int n=0;n<passes;n++)p.Step();}
            Hold(from.X,from.Y,false,20);Hold(from.X,from.Y,true,20);for(int n=1;n<=12;n++)Hold(from.X-8*n,from.Y-4*n,true,6);Hold(from.X-96,from.Y-48,false,30);
            p.Stage(Sys4InputSnapshot.AvailableIdle);at=p.Settle();Console.WriteLine("DRAG "+from.X+","+from.Y+" "+at+" cursor="+string.Join(" ",seen));
            if(p.last!=home){p.Press(true);p.Settle();}
            if(seen.Count(x=>x.EndsWith(":86"))>0&&seen[^1].EndsWith(":87"))return "dragged, "+string.Join(" ",seen);
        }
        throw new InvalidDataException("no drag started: "+string.Join(" ",seen));
    }
    private static string Shop(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p)
    {
        var vm=client.Session.Core.Vm;const uint Money=0x7EA39,Items=0x7EA4F;
        int[] Stock()=>Enumerable.Range(0,2000).Select(n=>G(vm,Items+(uint)n)).ToArray();
        int Changed(int[] a,int[] b)=>Enumerable.Range(0,2000).Count(n=>a[n]!=b[n]);var log=new List<string>();
        foreach(var (name,tab,script) in new[]{("sale",0,"SALE.BIN"),("alchemy",1,"ALCHEMY.BIN")})
        {
            p.Settle();p.Click(new('W',2));p.Settle();p.Click(new('T',tab));string at=p.Settle();for(int n=0;n<8&&p.last=="MES.BIN";n++){p.Press(false);at=p.Settle();}if(p.last!=script)throw new InvalidDataException(name+": "+at);
            Console.WriteLine("HITS "+string.Join(" ",client.Session.Closure.Values.Single(x=>x.LogicalId==script).Script.Instructions.Where(i=>i.Opcode==0x12E).Select(i=>i.ByteOffset.ToString("X")+"("+string.Join(",",i.Arguments.Select(a=>a.Type+":"+a.RawValue.ToString("X")))+")"))+" n="+p.L(0)+" points="+string.Join(" ",Enumerable.Range(0,60).Select(e=>{try{var q=CanonicalWorkshop674.Point(p.L,e,1,5,0x195,0x1F9,0);return e+"="+q[0]+","+q[1];}catch(InvalidOperationException){return "";}}).Where(x=>x!="")));
            var stock=Stock();int money=G(vm,Money);int count=p.L(0x3E8+4);Console.WriteLine("OPEN "+name+" "+at+" money="+money);
            foreach(int e in tab==0?new[]{28,29,30,10,11,52}:new[]{19,20,21,34,35,53,54,4})
            {
                int[] q;try{q=CanonicalWorkshop674.Point(p.L,e,1,5,0x195,0x1F9,0);}catch(InvalidOperationException){continue;}
                p.Hover(q);p.Press(false,q);at=p.Settle();
                for(int n=0;n<8&&p.last=="MES.BIN";n++){p.Press(false);at=p.Settle();}
                int now=G(vm,Money),items=Changed(stock,Stock());if(now!=money||items!=0||p.last!=script){Console.WriteLine("ENTRY "+name+" "+e+" "+at+" money="+(now-money)+" items="+items);log.Add(name+e);money=now;stock=Stock();}
                if(p.last!=script&&p.last!="SELNUM.BIN")break;
            }
            for(int n=0;n<5&&p.last!="STUDIO.BIN";n++){p.Press(true);p.Settle();}
            if(p.last!="STUDIO.BIN")throw new InvalidDataException(name+" does not return: "+p.last);
        }
        return string.Join(",",log);
    }
}
