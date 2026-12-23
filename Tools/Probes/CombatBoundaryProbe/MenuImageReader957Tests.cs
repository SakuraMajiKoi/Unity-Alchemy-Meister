using System.Collections;
using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;

// The workers behind the menu images of a restored session: a failed load, a
// disposed session and a damaged file; and every stage list of a restored Map.
// Prints script names, offsets, numeric IDs and counts only.
internal static class MenuImageReader957Tests
{
    private static void Check(bool ok,string why){if(!ok)throw new InvalidDataException("Menu image reader 957: "+why);}
    // "2:failed-load", "2:memory", "2:dispose", "2:second-load", "2:truncated" (or missing, locked, garbage, empty, and sheet: a damaged menu sheet, which the load itself adopts).
    internal static void Run(string root,string output,string item)
    {
        var part=item.Split(':');int slot=int.Parse(part[0]);string kind=part[1];
        if(kind=="failed-load")FailedLoad(root,output,slot);
        else if(kind=="memory")OutOfMemory(root,output,slot);
        else if(kind=="dispose")Disposed(root,output,slot);
        else if(kind=="second-load")
        {
            // A failed load, a complete load ended early, and a third load, all in one process: the last one must be complete.
            FailedLoad(root,Path.Combine(output,"A"),slot);Disposed(root,Path.Combine(output,"B"),slot);
            Load(root,Path.Combine(output,"C"),slot,(load,_)=>{using var client=load();var player=new MenuEntries957Tests.Player(client);string at=player.Settle();Complete(client,player);var menu=client.Session.MenuImages957!;
                Check(menu.Classified.Resources.Where(menu.Admits).All(id=>client.Session.Cold.Loader!.HasVariant(id,0,false)),"the later load prepares every image");Console.WriteLine("THIRD at "+at+" adopted="+menu.Adopted);player.Detach();});
        }
        else BadFile(root,output,slot,kind);
        Console.WriteLine("PASS957_MENU_IMAGE_READER "+item);
    }
    private static void Load(string root,string output,int slot,Action<Func<Sys4CanonicalRestoreClient832>,LoadAdmission946Tests.CountingVfs> use)
    {
        Directory.CreateDirectory(output);string fixture="Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE"+slot.ToString("00")+".DAT";
        RestoreSession788Tests.Run(root,output,true,true,owned832:true,fixture907:fixture,live946:(prep,caller,music,sound,files,catalog,vfs)=>
        {
            string empty=Path.Combine(output,"Listing");Directory.CreateDirectory(empty);
            use(()=>Sys4CanonicalRestoreClient832.Prepare(prep,caller,music,sound,files,catalog,beforeFirst834:s=>
            {
                var v=s.Core.Vm;var field=s.Closure[Sys4CanonicalSaveListingGuard.Field].Script;var save=Sys4CanonicalSaveListingGuard.ValidateSource(field,s.Closure[Sys4CanonicalSaveListingGuard.Save]);
                var b=s.RestoreInputBridge834!;b.EnableFieldGuard(v,field);b.EnableSaveListing(save);b.SuppressEnteringConfirm834();v.AttachNativeSaveListing(new Sys4NativeSaveListing(empty));
            },prepareHostInput834:true),vfs);
        });
    }
    // The files of the menu reader itself, in its order. Other workers read files during a load too, so the thread alone does not tell them apart.
    private static int[] ReaderFiles(string root,string output,int slot)
    {
        var files=Array.Empty<int>();
        Load(root,output,slot,(load,_)=>{using var client=load();var menu=client.Session.MenuImages957!;var read=Private<System.Collections.Concurrent.ConcurrentDictionary<int,byte[]>>(menu,"files");files=menu.Classified.Order.Where(read.ContainsKey).ToArray();});
        Check(files.Length>1000,"the reader's own files");return files;
    }
    // A later preparation step fails while the reader works: the load reports that step's error and leaves no reader behind.
    private static void FailedLoad(string root,string output,int slot)
    {
        const string injected="injected failure of a later preparation step";Exception? error=null;int returned=0,later=0;var own=ReaderFiles(root,Path.Combine(output,"Files"),slot).ToHashSet();int ownReads=0,active961=0,most961=0,left961=-1;
        // The shared restore harness ends with a check that only a completed load can meet; that one refusal is expected here.
        try{Load(root,output,slot,(load,vfs)=>
        {
            int main=Environment.CurrentManagedThreadId,reads=0;
            vfs.Replace=id=>
            {
                if(Environment.CurrentManagedThreadId!=main){Interlocked.Increment(ref reads);if(!own.Contains(id)){Thread.Sleep(5);return null;}
                // 961: several readers; each holds its file for a different time, so that a reader that is not joined is seen at work.
                int number=Interlocked.Increment(ref ownReads),now=Interlocked.Increment(ref active961);lock(own)most961=Math.Max(most961,now);
                Thread.Sleep(5+number%4*40);Interlocked.Decrement(ref active961);return null;}
                // The SAVE sheet is the first file the load itself opens after it started the reader: hold it until the reader is at work, then fail.
                if(id==Sys4CanonicalSaveImages.Image&&SpinWait.SpinUntil(()=>Volatile.Read(ref active961)>=Math.Min(4,Environment.ProcessorCount-1),3000))throw new InvalidDataException(injected);return null;
            };
            try{using var client=load();}catch(Exception e){error=e;}
            left961=Volatile.Read(ref active961);returned=Volatile.Read(ref reads);Thread.Sleep(500);later=Volatile.Read(ref reads);
            Console.WriteLine("FAILEDLOAD error="+error?.GetType().Name+": "+error?.Message+" files read by workers when the load returned="+returned+" (menu reader "+ownReads+" of "+own.Count+", at once="+most961+", still at work="+left961+") read in the 500 ms after="+(later-returned));
        });}
        catch(InvalidDataException e)when(e.Message=="Restore788: property-admitted play installs its story refusal and never meets it"){}
        Check(error is InvalidDataException&&error.Message==injected,"the load reports its own error");Check(ownReads>0&&ownReads<own.Count,"the reader was at work");Check(most961>1,"several readers were at work");Check(left961==0,"a reader is still at work after the failed load");Check(later==returned,"the reader still runs after the failed load");
    }
    // One reader runs out of memory: the load reports that error, and the other readers do not read the rest of the list first.
    private static void OutOfMemory(string root,string output,int slot)
    {
        const string injected="injected memory failure of one reader";Exception? error=null;int reads=0,active=0,left=-1;var files=ReaderFiles(root,Path.Combine(output,"Files"),slot);var own=files.ToHashSet();
        try{Load(root,output,slot,(load,vfs)=>
        {
            int main=Environment.CurrentManagedThreadId;
            vfs.Replace=id=>
            {
                if(Environment.CurrentManagedThreadId==main||!own.Contains(id))return null;
                Interlocked.Increment(ref reads);Interlocked.Increment(ref active);
                try{if(id==files[30])throw new OutOfMemoryException(injected);Thread.Sleep(5);return null;}finally{Interlocked.Decrement(ref active);}
            };
            try{using var client=load();}catch(Exception e){error=e;}
            left=Volatile.Read(ref active);
        });}
        catch(InvalidDataException e)when(e.Message=="Restore788: property-admitted play installs its story refusal and never meets it"){}
        Console.WriteLine("MEMORY error="+error?.GetType().Name+": "+error?.Message+" menu reader files="+reads+" of "+own.Count+" still at work="+left);
        Check(error is OutOfMemoryException&&error.Message==injected,"the load reports the memory failure");Check(left==0,"a reader is still at work after the failed load");Check(reads<own.Count/2,"the other readers go on after the memory failure");
    }
    private static T Private<T>(object owner,string name)=>(T)owner.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(owner)!;
    // The session ends while its worker decodes images.
    private static void Disposed(string root,string output,int slot)
    {
        int unobserved=0;EventHandler<UnobservedTaskExceptionEventArgs> watch=(_,_)=>Interlocked.Increment(ref unobserved);TaskScheduler.UnobservedTaskException+=watch;
        Load(root,output,slot,(load,_)=>
        {
            var client=load();var menu=client.Session.MenuImages957!;var player=new MenuEntries957Tests.Player(client);Task[] open;var clock=System.Diagnostics.Stopwatch.StartNew();
            Check(Private<Task>(menu,"reading").IsCompleted,"the load joins its reader");
            do{player.Step();open=Private<IEnumerable>(menu,"decoding").Cast<Task>().Where(t=>!t.IsCompleted).ToArray();}while(open.Length<2&&clock.Elapsed.TotalSeconds<30);
            player.Detach();client.Dispose();int running=open.Count(t=>!t.IsCompleted);
            Console.WriteLine("DISPOSE adopted="+menu.Adopted+" decoding batches at disposal="+open.Length+" still running after it="+running);
            Check(open.Length>0,"a batch was in work");Check(running==0,"a batch still runs after the disposal");
        });
        Thread.Sleep(300);GC.Collect();GC.WaitForPendingFinalizers();TaskScheduler.UnobservedTaskException-=watch;Check(unobserved==0,"unobserved worker errors");
    }
    private static void Complete(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player player)
    {
        var clock=System.Diagnostics.Stopwatch.StartNew();while(!client.Session.MenuImages957!.AheadComplete){Check(clock.Elapsed.TotalSeconds<120,"the worker comes to an end");player.Step();}
    }
    // One unreadable or damaged image: its neighbours are prepared, and its own command raises the real error.
    private static void BadFile(string root,string output,int slot,string kind)
    {
        var expected=kind switch{"missing"=>typeof(FileNotFoundException),"locked"=>typeof(IOException),"garbage" or "empty" or "sheet"=>typeof(NotSupportedException),"truncated"=>typeof(ArgumentException),_=>throw new ArgumentOutOfRangeException(nameof(kind))};
        // Any ordinary image from the reader's own list; the 21st of its order lies inside a batch of eight.
        int bad=kind=="sheet"?-1:ReaderFiles(root,Path.Combine(output,"A"),slot)[20];
        if(kind=="sheet")Load(root,Path.Combine(output,"A"),slot,(load,_)=>{using var client=load();bad=client.Session.MenuImages957!.Classified.Order[0];});
        string file=Path.Combine(output,"bad.bin");var data=kind=="empty"?Array.Empty<byte>():new byte[4096];new Random(1).NextBytes(data);
        Load(root,Path.Combine(output,"B"),slot,(load,vfs)=>
        {
            FileStream? held=null;var played=new List<int>();
            if(kind=="truncated"){var good=vfs.ResolveNumeric(bad).ReadAllBytes();data=good.Take(good.Length/2).ToArray();}
            if(kind!="missing")File.WriteAllBytes(file,data);if(kind=="locked")held=new FileStream(file,FileMode.Open,FileAccess.ReadWrite,FileShare.None);
            try
            {
                vfs.Replace=id=>{lock(played)played.Add(id);return id==bad?new VfsEntry("BAD",VfsSourceKind.Mod,file,0,data.Length):null;};
                using var client=load();lock(played)played.Clear();var player=new MenuEntries957Tests.Player(client);Complete(client,player);var menu=client.Session.MenuImages957!;
                var open=menu.Classified.Resources.Where(id=>menu.Admits(id)&&!client.Session.Cold.Loader!.HasVariant(id,0,false)).ToArray();
                // 963: after a load the session also prepares its audited feedback movies (Sys4CanonicalAuthoredMovies963); their files, and no others, may be read during play.
                var feedback963=client.Session.FeedbackMovies963.Select(s=>s.ResourceId).ToHashSet();
                Exception? error=null;try{menu.Demand(bad,0);}catch(Exception e){error=e;}player.Detach();
                Console.WriteLine("BADFILE "+kind+" id="+bad+" not prepared ahead=["+string.Join(",",open)+"] files read during play=["+string.Join(",",played)+"] feedback movies=["+string.Join(",",feedback963)+"] command: "+error?.GetType().Name+": "+(error is NotSupportedException or ArgumentException?error.Message:"(file error)"));
                Check(open.SequenceEqual(new[]{bad}),"only the damaged image is left out");Check(feedback963.Count==5,"five feedback movies");Check(played.All(id=>id==bad||feedback963.Contains(id)),"no other file is read during play");Check(error?.GetType()==expected,"the command raises the real error");
            }
            finally{held?.Dispose();}
        });
    }
    // Every location of a restored Map that offers stages: open its list by a click, point at every row (preview, unit icons), return by a right click.
    internal static void StageLists(string root,string output,string slots)
    {
        var failures=new List<string>();
        foreach(int slot in slots.Split(',').Select(int.Parse))MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,mode)=>
        {
            Check(mode==2,"a Map save is needed");var session=client.Session;var vm=session.Core.Vm;var icon=session.Closure.Values.Single(x=>x.LogicalId=="READICON.BIN").Script;var icons=new SortedSet<int>();
            vm.ManagedInstruction+=(source,i)=>{if(ReferenceEquals(source,icon)&&i.ByteOffset==0x1B0)icons.Add(vm.ReadReplayOperand698(i.Argument(0)));};
            var p=new MenuEntries957Tests.Player(client);p.Settle();int lists=0,rows=0,entries=p.L(0x27F);string at="";
            try
            {
                for(int e=3;e<entries;e++)
                {
                    int[] place;try{place=CanonicalWorkshop674.Point(p.L,e,0xD,0x11,0x1A1,0x205,0x27F);}catch(InvalidOperationException){continue;}
                    at="location "+e;p.Hover(place);p.Press(false,place);p.Settle();if(p.last!="SELSTAGE.BIN")throw new InvalidDataException("a click opened "+p.last);lists++;
                    for(int r=2;r<p.L(0x27F);r++){int[] row;try{row=CanonicalWorkshop674.Point(p.L,r,0xE,0x12,0x1A2,0x206,0x27F);}catch(InvalidOperationException){continue;}at="location "+e+" row "+r;p.Hover(row);rows++;}
                    at="location "+e+" return";for(int n=0;p.last!="ALLMAP.BIN"&&n<4;n++){p.Press(true);p.Settle();}if(p.last!="ALLMAP.BIN")throw new InvalidDataException("no return from "+p.last);
                }
                Check(lists>0&&rows>0,"no stage list was reached");Console.WriteLine("PASS stage lists save "+slot+": lists="+lists+" rows="+rows+" unit icons="+string.Join(",",icons));
            }
            catch(Exception x){failures.Add("save "+slot+" "+at+": "+x);Console.WriteLine("FAIL stage lists save "+slot+" "+at+" after lists="+lists+" rows="+rows+": "+x.GetType().Name+": "+x.Message+" unit icons="+string.Join(",",icons));}
            p.Detach();
        });
        Console.WriteLine((failures.Count==0?"PASS":"FAIL")+"957_MENU_STAGE_LISTS saves="+slots+" failures="+failures.Count);
        if(failures.Count!=0)throw new InvalidDataException("Stage lists 957:\n"+string.Join("\n",failures));
    }
    // The unit selection behind a stage row (ORGANIZE): point at every place and click it twice (list scrolling, a unit joins or leaves the group G7EA40..,
    // a group place is chosen or emptied), except the last two places, which start the stage; then return to the Map by right clicks.
    internal static void Organize(string root,string output,string slots)
    {
        var failures=new List<string>();
        foreach(int slot in slots.Split(',').Select(int.Parse))
        {
            int at=3,attempt=0;bool done=false;string report="no location opens ORGANIZE";
            while(!done&&attempt<8)MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot+"-"+attempt++),slot,(client,mode)=>
            {
                Check(mode==2,"a Map save is needed");var session=client.Session;var vm=session.Core.Vm;var icon=session.Closure.Values.Single(x=>x.LogicalId=="READICON.BIN").Script;var organize=session.Closure.Values.Single(x=>x.LogicalId=="ORGANIZE.BIN").Script;
                var icons=new SortedSet<int>();var portraits=new SortedSet<int>();
                vm.ManagedInstruction+=(source,i)=>{if(i.Opcode!=0x1F9)return;if(ReferenceEquals(source,icon))icons.Add(vm.ReadReplayOperand698(i.Argument(0)));else if(ReferenceEquals(source,organize))portraits.Add(vm.ReadReplayOperand698(i.Argument(0)));};
                var p=new MenuEntries957Tests.Player(client);string step="";
                try
                {
                    p.Settle();int entries=p.L(0x27F);
                    for(;at<entries;at++)
                    {
                        int[] place;try{place=CanonicalWorkshop674.Point(p.L,at,0xD,0x11,0x1A1,0x205,0x27F);}catch(InvalidOperationException){continue;}
                        step="location "+at;p.Hover(place);p.Press(false,place);p.Settle();
                        if(p.last=="SELSTAGE.BIN"){var row=CanonicalWorkshop674.Point(p.L,2,0xE,0x12,0x1A2,0x206,0x27F);p.Hover(row);p.Press(false,row);p.Settle();}
                        if(p.last=="ORGANIZE.BIN")
                        {
                            int places=p.L(0),clicked=0;string group()=>string.Join(",",Enumerable.Range(0,9).Select(n=>vm.TryGetGlobalInteger((uint)(0x7EA40+n),out int v)?v:0));var states=new HashSet<string>{group()};
                            for(int e=0;e<places-2;e++)
                            {
                                int[] point;try{point=CanonicalWorkshop674.Point(p.L,e,1,5,0x195,0x1F9,0);}catch(InvalidOperationException){continue;}
                                step="location "+at+" place "+e;p.Hover(point);for(int n=0;n<2&&p.last=="ORGANIZE.BIN";n++){p.Press(false,point);p.Settle();states.Add(group());}
                                clicked++;if(p.last!="ORGANIZE.BIN")throw new InvalidDataException("the click left for "+p.last);
                            }
                            step="location "+at+" return";for(int n=0;p.last!="ALLMAP.BIN"&&n<5;n++){p.Press(true);p.Settle();}if(p.last!="ALLMAP.BIN")throw new InvalidDataException("no return from "+p.last);
                            Check(clicked>0&&icons.Count>0,"places and unit icons were reached");Check(states.Count>1,"a click changed the group");
                            report="PASS organize save "+slot+": location="+at+" places="+places+" clicked="+clicked+" different groups="+states.Count+" unit icons="+string.Join(",",icons)+" ORGANIZE images="+string.Join(",",portraits);done=true;return;
                        }
                        for(int n=0;p.last=="SELSTAGE.BIN"&&n<4;n++){p.Press(true);p.Settle();}
                        if(p.last!="ALLMAP.BIN"){at++;return;} // this stage starts at once with another scene; a fresh session tries the next place
                    }
                    done=true;
                }
                catch(MenuEntries957Tests.Stopped x)when(x.Message.Contains("ENTERMAP")||x.Message.Contains("SCJUMP")){at++;}
                catch(Exception x){failures.Add("save "+slot+" "+step+": "+x);report="FAIL organize save "+slot+" "+step+": "+x.GetType().Name+": "+x.Message;done=true;}
                finally{p.Detach();}
            });
            Console.WriteLine(report);if(!report.StartsWith("PASS")&&!report.StartsWith("FAIL"))Console.WriteLine("NOTE save "+slot+" next location "+at+" attempts "+attempt);
        }
        Console.WriteLine((failures.Count==0?"PASS":"FAIL")+"957_MENU_ORGANIZE saves="+slots+" failures="+failures.Count);
        if(failures.Count!=0)throw new InvalidDataException("Organize 957:\n"+string.Join("\n",failures));
    }
}
