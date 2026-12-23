using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// Restored Map, Town, Field and Workshop sessions under the live player's own
// listing guard: every menu entry the authored scripts offer without a story
// event is opened by a real click and left by a right click. Money, day, item
// stock and the random state must be unchanged, and a second identical visit
// must change no global cell at all (the first one fills the page's own cells).
// Prints script names, offsets and numeric IDs only.
internal static class MenuEntries957Tests
{
    private const int Map=2,Town=3,Field=4,Workshop=6;
    // kind: R = right click; W = Workshop command column; T = tab column shared by FELLOW/INFO/SYSTEM pages; F = live FIELD table;
    // S = right click on a unit of the FIELD list; M = ALLMAP location; H = point at every SELSTAGE row (stage previews).
    internal readonly record struct Act(char Kind,int Entry);
    internal sealed record Case(string Name,Act[] Path,string[] Expected);
    // Workshop: place owned furniture on empty cells by clicks, until DRAWBUILD has loaded a piece that the save had not placed.
    internal static void Furniture(string root,string output,string slot)
    {
        Restore(root,Path.Combine(output,"Save"+slot),int.Parse(slot),(client,mode)=>
        {
            var player=new Player(client);string result=player.Place(Sys4CanonicalWorkshopSavedImages872.Plan(client.Session.Core.Vm,client.Session.Closure));player.Detach();
            Console.WriteLine("PASS957_MENU_FURNITURE "+result);
        });
    }
    // Pieces placed in each Workshop save, to choose a case with free cells (the cell kinds themselves are not saved).
    internal static void FurnitureSaves(string root)
    {
        foreach(string path in Directory.GetFiles(Path.Combine(root,LoadAdmission946Tests.Inputs,"SAVE"),"SAVE*.DAT").OrderBy(x=>x,StringComparer.Ordinal))
        {
            Sys4NativeSaveSlot710 slot;try{slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(File.ReadAllBytes(path),64*1024*1024));}catch(Exception e)when(e is InvalidDataException or NotSupportedException or ArgumentException){continue;}
            int G(int cell)=>slot.Integer((uint)cell);if(G(0)!=Workshop)continue;
            Console.WriteLine("WORKSHOP pieces="+Enumerable.Range(0,100).Count(n=>G(0x369B+n)!=0)+" levels="+string.Join(",",Enumerable.Range(0,4).Select(n=>G(0x7EA4B+n)))+" "+Path.GetFileName(path));
        }
    }
    // ARRANGE@40E..4DA and @92A: four floors of 25 four-cornered cells; only cells of kind 2 react.
    private static int Kind(Func<int,int> G,int cell)=>G(0x13EF84+(20*(cell/25)+G(0x7EA4B+cell/25))*25+cell%25);
    // ARRANGE@25F4..289C: a click on a covered cell takes the piece away; the list of pieces opens only for a free cell.
    private static List<int> FreeCells(Func<int,int> G)=>Enumerable.Range(0,100).Where(cell=>
    {
        if(Kind(G,cell)!=2)return false;int floor=cell/25,x=4-cell%25%5,y=cell%25/5;
        for(int n=0;n<25;n++){int item=G(0x369B+floor*25+n);if(item==0)continue;int left=4-n%5,top=n/5;if(left<=x&&left+G(0x311818+item)>x&&top<=y&&top+G(0x311FE8+item)>y)return false;}
        return true;
    }).ToList();
    // Admission without a game: only the classified ordinary variants, never a protected picture, and an unprepared image stays a clear refusal.
    internal static void Admission(string root,string output,string slot)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Menu images 957: "+why);}
        Restore(root,Path.Combine(output,"Save"+slot),int.Parse(slot),(client,mode)=>
        {
            var s=client.Session;var menu=s.MenuImages957!;var loader=s.Cold.Loader!;menu.AheadEnabled=false;
            string? Refusal(Action a){try{a();return null;}catch(Exception e)when(e is NotSupportedException or InvalidOperationException){return e.Message;}}
            var sources=Sys4CanonicalMenuImages957.ProtectedSources(s.Core.Vm,s.Vfs);
            Check(sources.Full.Count>0&&sources.Thumbnails.Count>0&&sources.Replay696!.Thumbnails.Count>0,"protected lists are populated");
            Check(!sources.Full.Concat(sources.Thumbnails).Concat(sources.Replay696!.Thumbnails).Any(menu.Admits),"no protected picture is admitted");
            int foreign=Enumerable.Range(1,60000).First(id=>!menu.Admits(id)&&!loader.HasVariant(id,0,false)&&!Sys4CanonicalMenuImages957.ProtectedPicture(sources,id)&&!sources.IsProtected(id));
            int before=menu.OnDemand;menu.Demand(foreign,0);Check(menu.OnDemand==before&&!loader.HasVariant(foreign,0,false),"an unclassified id is not prepared");
            Check(Refusal(()=>loader.Resolve(foreign))=="Reached image source is not prepared: resource="+foreign,"the loader's refusal is unchanged");
            int picture=sources.Full.First(id=>!loader.HasVariant(id,0,false));menu.Demand(picture,0);Check(menu.OnDemand==before&&Refusal(()=>loader.Resolve(picture))!=null,"a protected picture stays refused");
            var open=menu.Classified.Resources.Where(id=>!loader.HasVariant(id,0,false)).Take(3).ToArray();Check(open.Length==3,"unprepared classified images");
            menu.Demand(open[0],0xFF00FF00u);Check(menu.OnDemand==before,"another colour key is not prepared");
            var images=s.Cold.Images!;var prior=images.ExcludedPixelSource693;images.ExcludedPixelSource693=id=>id==open[0]||prior?.Invoke(id)==true;
            Check(Refusal(()=>menu.Demand(open[0],0))?.StartsWith("Quarantined collection source refused before pixel VFS")==true,"the exclusion hook refuses before resolution");
            var decoded=images.Decode957(open[1],0);images.ExcludedPixelSource693=id=>id==open[1];
            Check(Refusal(()=>images.Adopt957(decoded,s.Keys.Next()))?.StartsWith("Quarantined collection source refused before adoption")==true,"the exclusion hook refuses the worker's result");
            images.ExcludedPixelSource693=prior;
            images.Adopt957(decoded,s.Keys.Next());menu.Demand(open[1],0);Check(menu.OnDemand==before&&loader.HasVariant(open[1],0,false),"an adopted image is not prepared again");
            menu.Demand(open[2],0);Check(menu.OnDemand==before+1&&loader.HasVariant(open[2],0,false)&&!loader.HasVariant(open[2],0,true),"the command prepares exactly the ordinary variant");
            var a=images.Decode957(open[2],0);var pixels=loader.CopyPreparedImageForSetup(open[2],0,s.Raster);Check(pixels.Width==a.Width&&pixels.Height==a.Height&&pixels.Pixels.AsSpan().SequenceEqual(a.Pixels),"worker and command give the same pixels");
        });
        Console.WriteLine("PASS957_MENU_ADMISSION checks="+checks);
    }
    private static readonly Act Right=new('R',0);
    private static Act W(int n)=>new('W',n);private static Act T(int n)=>new('T',n);private static Act F(int n)=>new('F',n);
    private static readonly string[] Party={"FELLOW"},Info={"INFO"},Save={"SAVE"},Config={"CONFIG"};
    private static readonly Case[] Menu={new("menu/Party",new[]{Right},Party),new("menu/Info",new[]{Right,T(1)},Info),new("menu/Save",new[]{Right,T(2)},Save),new("menu/Load",new[]{Right,T(3)},Save),new("menu/Config",new[]{Right,T(4)},Config)};
    internal static Case[] Cases(int mode)=>mode switch
    {
        Map=>Menu.Append(new("stage list",new[]{new Act('M',0),new Act('H',0)},new[]{"SELSTAGE"})).ToArray(),Town=>Menu,
        Field=>new[]{new Case("Party",new[]{F(10)},Party),new("Mission",new[]{F(11)},new[]{"AIM"}),new("Info",new[]{F(12)},Info),new("Save",new[]{F(13)},Save),new("Load",new[]{F(14)},Save),new("Config",new[]{F(15)},Config),new("unit status",new[]{new Act('S',0)},new[]{"STATUS"})},
        Workshop=>new[]{new Case("Arrange",new[]{W(0)},new[]{"ARRANGE"}),new("Info",new[]{W(1)},Info),new("Shop/Sale",new[]{W(2),T(0)},new[]{"SALE"}),new("Shop/Alchemy",new[]{W(2),T(1)},new[]{"ALCHEMY"}),new("Shop/Enhance",new[]{W(2),T(2)},new[]{"ENHANCE"}),new("Shop/Expense",new[]{W(2),T(3)},new[]{"EXPENSE"}),
            new("Party",new[]{W(3)},Party),new("System",new[]{W(4)},new[]{"STUDIO5"}),new("System/Save",new[]{W(4),T(0)},Save),new("System/Load",new[]{W(4),T(1)},Save),new("System/Config",new[]{W(4),T(2)},Config),
            new("right click to Town",new[]{Right},new[]{"TOWN"})},
        _=>throw new ArgumentOutOfRangeException(nameof(mode))
    };
    private static (string Script,int Offset) Home(int mode)=>mode switch{Map=>("ALLMAP.BIN",0x1CB0),Town=>("TOWN.BIN",-1),Field=>("FIELD.BIN",0x5284),_=>("STUDIO.BIN",0x10C0)};
    internal sealed class Stopped:Exception{internal Stopped(string m):base(m){}}
    internal static void Run(string root,string output,string slots)
    {
        var failures=new List<string>();int passed=0;
        // "133" runs every entry, "133:1" only entry 1.
        foreach(string item in slots.Split(','))
        {
            var part=item.Split(':');int slot=int.Parse(part[0]);
            int at=part.Length>1?int.Parse(part[1]):0,count=at+1,attempt=0;bool one=part.Length>1;
            while(at<count)
            {
                string folder=Path.Combine(output,"Save"+slot.ToString("000")+"-"+attempt++);Directory.CreateDirectory(folder);
                Restore(root,folder,slot,(client,mode)=>
                {
                    var player=new Player(client);
                    var cases=Cases(mode);if(!one)count=cases.Length;Console.WriteLine("SESSION save "+slot+" mode "+mode+" from entry "+at);
                    while(at<count)
                    {
                        var c=cases[at++];string label="save "+slot+" mode "+mode+" "+c.Name;player.Label=label;
                        try{Console.WriteLine("PASS "+label+": "+player.VisitTwice(c,mode));passed++;}
                        catch(Exception e){Report();failures.Add(label+": "+e);Console.WriteLine("FAIL "+label+": "+e.GetType().Name+": "+e.Message);return;} // the stopped session is not reused
                        if(c.Expected[0]=="TOWN")break;
                    }
                    void Report(){foreach(string slow in player.Slow)Console.WriteLine("SLOW "+slow);player.Slow.Clear();}
                    Report();player.Detach();
                    if(client.Session.MenuImages957 is {} used)Console.WriteLine("USED onDemand="+used.OnDemand+" ms="+used.OnDemandMilliseconds.ToString("F1")+" worst="+used.OnDemandWorstMilliseconds.ToString("F1")+" adopted="+used.Adopted+" ms="+used.AdoptedMilliseconds.ToString("F1")+" worst="+used.AdoptedWorstMilliseconds.ToString("F1")+" complete="+used.AheadComplete);
                });
            }
        }
        Console.WriteLine((failures.Count==0?"PASS":"FAIL")+"957_MENU_ENTRIES passed="+passed+" failures="+failures.Count);
        if(failures.Count!=0)throw new InvalidDataException("Menu entries 957:\n"+string.Join("\n",failures));
    }
    // The three ways an image can become ready must not be distinguishable by the
    // game: everything prepared before the first input (as a new game does), the
    // normal worker, and only the authored command itself. The same clicks must give
    // the same global state, random state, input loop and published frame.
    internal static void Equivalence(string root,string output,string slots)
    {
        var failures=new List<string>();int compared=0;
        foreach(string item in slots.Split(','))
        {
            // "1" compares every entry, "1:6" only entry 6.
            var part=item.Split(':');int slot=int.Parse(part[0]);int? only=part.Length>1?int.Parse(part[1]):null;
            var runs=new List<(string Name,List<(string Case,Player.Sample At)> Marks,int OnDemand)>();
            foreach(string way in new[]{"upfront","worker","command"})
            {
                var marks=new List<(string Case,Player.Sample At)>();int demanded=0;
                Restore(root,Path.Combine(output,"Save"+slot.ToString("000")+"-"+way),slot,(client,mode)=>
                {
                    var menu=client.Session.MenuImages957??throw new InvalidDataException("menu image owner");
                    if(way!="worker")menu.AheadEnabled=false;
                    if(way=="upfront")foreach(int id in menu.Classified.Resources)menu.Demand(id,0);
                    demanded=menu.OnDemand;
                    var player=new Player(client);
                    foreach(var c in Cases(mode).Where((c,n)=>c.Expected[0]!="TOWN"&&(only==null||n==only))){player.Marks=new();player.Visit(c,mode);marks.AddRange(player.Marks.Select(x=>(c.Name,x)));}
                    player.Detach();demanded=menu.OnDemand-(way=="upfront"?demanded:0);
                });
                runs.Add((way,marks,demanded));Console.WriteLine("RUN save "+slot+" "+way+" marks="+marks.Count+" prepared at the command="+demanded);
            }
            if(runs[0].OnDemand!=0||only==null&&runs[2].OnDemand==0)failures.Add("save "+slot+": the variants did not differ in preparation");
            foreach(var other in runs.Skip(1))for(int n=0;n<Math.Max(runs[0].Marks.Count,other.Marks.Count);n++)
            {
                compared++;if(n>=runs[0].Marks.Count||n>=other.Marks.Count){failures.Add("save "+slot+" "+other.Name+": number of states");break;}
                var a=runs[0].Marks[n];var b=other.Marks[n];int apart=a.At.Apart(b.At);
                string line="save "+slot+" "+other.Name+" "+a.Case+" "+a.At.State+" animated="+a.At.Animated+"/"+b.At.Animated+" apart="+apart+a.At.Where(b.At)+" frames="+a.At.Frames+"/"+b.At.Frames;
                if(a.Case!=b.Case||a.At.State!=b.At.State||apart!=0){failures.Add(line+" other state="+b.At.State);Console.WriteLine("DIFFERS "+failures[^1]);}else Console.WriteLine("SAME "+line);
            }
        }
        Console.WriteLine((failures.Count==0?"PASS":"FAIL")+"957_MENU_EQUIVALENCE compared="+compared+" failures="+failures.Count);
        if(failures.Count!=0)throw new InvalidDataException("Menu equivalence 957:\n"+string.Join("\n",failures));
    }
    internal static void Restore(string root,string output,int slot,Action<Sys4CanonicalRestoreClient832,int> use,Action<Sys4CanonicalSession>? beforeFirst962=null)
    {
        Directory.CreateDirectory(output);
        string fixture="Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE"+slot.ToString("00")+".DAT";
        RestoreSession788Tests.Run(root,output,true,true,owned832:true,fixture907:fixture,live946:(prep,caller,music,sound,files,catalog,_)=>
        {
            string empty=Path.Combine(output,"Listing");Directory.CreateDirectory(empty);var watch=System.Diagnostics.Stopwatch.StartNew();var costs=new Sys4CanonicalLoadCosts934();
            using var client=Sys4CanonicalRestoreClient832.Prepare(prep,caller,music,sound,files,catalog,beforeFirst834:s=>
            {
                var v=s.Core.Vm;var field=s.Closure[Sys4CanonicalSaveListingGuard.Field].Script;var save=Sys4CanonicalSaveListingGuard.ValidateSource(field,s.Closure[Sys4CanonicalSaveListingGuard.Save]);
                var b=s.RestoreInputBridge834!;b.EnableFieldGuard(v,field);b.EnableSaveListing(save);b.SuppressEnteringConfirm834();v.AttachNativeSaveListing(new Sys4NativeSaveListing(empty));beforeFirst962?.Invoke(s);
                v.ManagedInstruction+=(source,i)=>{if(ReferenceEquals(source,save)&&Sys4CanonicalSaveListingGuard.Forbidden(i))throw new InvalidOperationException("M957 live listing guard refused "+i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X"));};
            },prepareHostInput834:true,costs934:costs);
            Console.WriteLine("LOAD save "+slot+" mode "+prep.SavedMode834+" ms="+watch.ElapsedMilliseconds+" "+string.Join(" ",costs.Stages.Select(c=>c.Name+"="+c.Milliseconds.ToString("F0"))));
            if(client.Session.MenuImages957 is {} menu)Console.WriteLine("MENUIMAGES admitted="+menu.AdmittedCount+" protectedExcluded="+menu.ProtectedExcluded+" files="+menu.ReadFiles+" fileBytes="+menu.ReadBytes+" fileWaitMs="+menu.ReadWaitMilliseconds.ToString("F1")+" appendUnmounted="+menu.Classified.AppendUnprepared.Count+" beforeInput="+menu.OnDemand+"+"+menu.Adopted+" plans "+string.Join(" ",menu.Classified.PerPlan.Select(x=>x.Key+"="+x.Value)));
            use(client,prep.SavedMode834??throw new InvalidDataException("saved mode"));
            if(Directory.EnumerateFileSystemEntries(empty).Any())throw new InvalidDataException("A file was written to the listing folder.");
        });
    }
    internal sealed class Player
    {
        private readonly Sys4CanonicalRestoreClient832 client;private readonly Sys4Vm vm;private readonly RouteTrace trace;private Sys4InputSnapshot input=Sys4InputSnapshot.AvailableIdle;
        internal string last="";private readonly List<string> seen=new();private Sys4VmTrace? idle;private string idleScript="";
        internal Player(Sys4CanonicalRestoreClient832 client){this.client=client;vm=client.Session.Core.Vm;trace=new RouteTrace(vm);vm.ManagedInstruction+=Clock;}
        internal void Detach(){trace.Detach();vm.ManagedInstruction-=Clock;}
        // For the fixture drivers of play tests, which stage their own input (963).
        internal void Stage(Sys4InputSnapshot value)=>input=value;
        internal double Worst{get;private set;}
        // Passes above the 60 FPS goal, with their split: script work or presentation, the longest single instruction, collector and compiler time.
        internal const double Goal=16.67;
        internal readonly List<string> Slow=new();internal string Label="";
        private long instructionAt,longest;private string running="",longestName="";
        private void Clock(Sys4Script source,Sys4Instruction i)
        {
            long now=System.Diagnostics.Stopwatch.GetTimestamp();EndInstruction(now);running=i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X");instructionAt=now;
        }
        private void EndInstruction(long now){if(running.Length!=0&&now-instructionAt>longest){longest=now-instructionAt;longestName=running;}running="";}
        internal int L(uint key)=>vm.TryGetLocalInteger(key,out int n)?n:vm.ReadReplayOperand698(new Sys4Argument(9,key));
        internal Sys4VmTrace Step()
        {
            longest=0;longestName="";running="";string from=last;int before=GC.CollectionCount(0)+GC.CollectionCount(1)+GC.CollectionCount(2),full=GC.CollectionCount(2);long shown=Sys4RasterTiming.PresentTicks;var pause=GC.GetTotalPauseDuration();var jit=System.Runtime.JitInfo.GetCompilationTime();long methods=System.Runtime.JitInfo.GetCompiledMethodCount();
            var images=client.Session.MenuImages957;double prepared=images==null?0:images.OnDemandMilliseconds+images.AdoptedMilliseconds;
            var clock=System.Diagnostics.Stopwatch.StartNew();
            var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:client.Session.RestoreInputBridge834!.Observe(input));var t=tick.Trace;EndInstruction(System.Diagnostics.Stopwatch.GetTimestamp());double script=clock.Elapsed.TotalMilliseconds;
            if(tick.Status!=GameTickStatus.Advanced)throw new Stopped("stopped "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+"/"+t.StopLabel+" via "+string.Join(">",seen.TakeLast(6)));
            if(!client.Game.CanonicalWorkPending)client.Game.PresentCanonicalFrame();
            double all=clock.Elapsed.TotalMilliseconds;Worst=Math.Max(Worst,all);
            if(all>Goal)Slow.Add(Label+" "+from+">"+t.ActiveScriptName+"@"+t.StopByteOffset.ToString("X")+" ms="+all.ToString("F1")+" script="+script.ToString("F1")+" present="+(all-script).ToString("F1")+" instructions="+t.FrameExecutedInstructionCount+" longest="+longestName+" "+(longest*1000.0/System.Diagnostics.Stopwatch.Frequency).ToString("F1")
                +" nativePresent="+((Sys4RasterTiming.PresentTicks-shown)*1000.0/System.Diagnostics.Stopwatch.Frequency).ToString("F1")+" images="+((images==null?0:images.OnDemandMilliseconds+images.AdoptedMilliseconds)-prepared).ToString("F1")+" gc="+(GC.CollectionCount(0)+GC.CollectionCount(1)+GC.CollectionCount(2)-before)+"/full"+(GC.CollectionCount(2)-full)+" pause="+(GC.GetTotalPauseDuration()-pause).TotalMilliseconds.ToString("F1")+" jit="+(System.Runtime.JitInfo.GetCompilationTime()-jit).TotalMilliseconds.ToString("F1")+"/"+(System.Runtime.JitInfo.GetCompiledMethodCount()-methods));
            if(t.FrameExecutedInstructionCount==0||Sys4CanonicalFrameHost.IsBlockedHostPass(t))Thread.Sleep(1);
            string at=t.ActiveScriptName??"";if(at!=last){last=at;seen.Add(at);}
            return t;
        }
        private static bool Quiet(Sys4VmTrace t)=>!(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t));
        // An authored one-tick sleep repeated at the same place is an input loop.
        internal string Settle(int needed=60,double seconds=30)
        {
            var clock=System.Diagnostics.Stopwatch.StartNew();int same=0;string place="";
            while(same<needed)
            {
                if(clock.Elapsed.TotalSeconds>seconds)throw new TimeoutException("no input loop reached; at "+last+" "+place+" via "+string.Join(">",seen.TakeLast(6)));
                var t=Step();if(!Quiet(t))continue;string now=last+"@"+t.StopByteOffset.ToString("X");
                if(now==place)same++;else{same=0;place=now;}
            }
            return place;
        }
        internal void Press(bool right,int[]? point=null)
        {
            int x=point?[0]??4,y=point?[1]??4;input=new Sys4InputSnapshot(true,false,false,false,x,y);Quiets(6);
            input=new Sys4InputSnapshot(true,!right,right,false,x,y);Quiets(6);input=new Sys4InputSnapshot(true,false,false,false,x,y);Quiets(6);input=Sys4InputSnapshot.AvailableIdle;
        }
        internal List<string> Notes{get;}=new();
        internal (int X,int Y)? StatusCell;
        // FIELD@11454..120DC: G520AF[y*27+x] holds the step number of the previewed route to the pointed cell, G5293A its cost.
        private string Route()
        {
            var cells=Enumerable.Range(0,27*27).Where(n=>vm.TryGetGlobalInteger(0x520AFu+(uint)n,out int v)&&v!=0).Select(n=>(X:n%27,Y:n/27,Step:vm.TryGetGlobalInteger(0x520AFu+(uint)n,out int v)?v:0)).OrderBy(c=>c.Step).ToArray();
            return "route cells="+cells.Length+" ["+string.Join(" ",cells.Select(c=>c.X+","+c.Y+"="+c.Step))+"] cost="+(vm.TryGetGlobalInteger(0x5293A,out int cost)?cost:0);
        }
        internal List<Sample>? Marks;
        // Hashes only; the frame is neither stored nor shown.
        private void Mark(string at)
        {
            if(Marks==null)return;
            using var hash=System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
            foreach(var x in vm.CaptureGlobalDataSnapshot().Integers.OrderBy(x=>x.Key)){hash.AppendData(BitConverter.GetBytes(x.Key));hash.AppendData(BitConverter.GetBytes(x.Value));}
            string globals=Convert.ToHexString(hash.GetHashAndReset(),0,8);
            // Menus animate on the real clock. Each channel's range over 1.5 s is the comparable value of a frame.
            int size=Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4;var pixels=new byte[size];byte[] low=new byte[size],high=new byte[size];int frames=0;
            var clock=System.Diagnostics.Stopwatch.StartNew();
            while(frames<2||clock.ElapsedMilliseconds<1500)
            {
                client.Session.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,pixels);
                if(frames++==0){pixels.CopyTo(low,0);pixels.CopyTo(high,0);}
                else for(int n=0;n<size;n++){byte v=pixels[n];if(v<low[n])low[n]=v;else if(v>high[n])high[n]=v;}
                Step();
            }
            Marks.Add(new Sample(at+" globals="+globals+" random="+vm.RandomState.ToString("X8"),low,high,frames));
        }
        internal sealed record Sample(string State,byte[] Low,byte[] High,int Frames)
        {
            internal int Animated=>Enumerable.Range(0,Low.Length/4).Count(p=>Low[p*4]!=High[p*4]||Low[p*4+1]!=High[p*4+1]||Low[p*4+2]!=High[p*4+2]);
            // Pixels whose ranges do not even touch: no phase of one animation can explain them.
            internal int Apart(Sample other)=>Enumerable.Range(0,Low.Length/4).Count(p=>Enumerable.Range(0,3).Any(c=>Low[p*4+c]>other.High[p*4+c]||other.Low[p*4+c]>High[p*4+c]));
            // Where the two ranges do not touch, and the mean of each side there. Numbers only.
            internal string Where(Sample other)
            {
                int w=Sys4CanonicalDeviceStack.Width;var at=Enumerable.Range(0,Low.Length/4).Where(p=>Enumerable.Range(0,3).Any(c=>Low[p*4+c]>other.High[p*4+c]||other.Low[p*4+c]>High[p*4+c])).ToArray();if(at.Length==0)return "";
                double Mean(byte[] x)=>at.Average(p=>(x[p*4]+x[p*4+1]+x[p*4+2])/3.0);
                return " x="+at.Min(p=>p%w)+".."+at.Max(p=>p%w)+" y="+at.Min(p=>p/w)+".."+at.Max(p=>p/w)+" mean="+Mean(Low).ToString("F1")+".."+Mean(High).ToString("F1")+"/"+Mean(other.Low).ToString("F1")+".."+Mean(other.High).ToString("F1");
            }
        }
        internal void Hover(int[] p){input=new Sys4InputSnapshot(true,false,false,false,p[0]+1,p[1]);Quiets(6);input=new Sys4InputSnapshot(true,false,false,false,p[0],p[1]);Quiets(20);}
        private void Quiets(int n){var clock=System.Diagnostics.Stopwatch.StartNew();while(n>0){if(clock.Elapsed.TotalSeconds>30)throw new TimeoutException("no quiet pass at "+last);if(Quiet(Step()))n--;}}
        internal void Click(Act a)
        {
            if(a.Kind=='R'){Press(true);return;}
            if(a.Kind=='S')
            {
                // The right click centres the map on the unit's cell before it opens the page (FIELD@92FC..93A8, A465),
                // which moves every list entry. A repeated visit therefore asks for the same map cell, not for the first entry.
                int first=L(0x5338),end=L(0x2EE4);
                for(int e=first;e<end;e++)
                {
                    int[] unit;try{unit=CanonicalPartyEntry623.ReadFieldPoint(vm,e);}catch(InvalidOperationException){continue;}
                    int index=L(0x4B68u+(uint)e);var cell=(X:L(0x467Fu+(uint)index),Y:L(0x48F0u+(uint)index));
                    if(StatusCell is {} wanted&&wanted!=cell)continue;
                    Hover(unit);Press(true,unit);Settle();if(last!="STATUS.BIN")continue;
                    int G(uint key)=>vm.TryGetGlobalInteger(key,out int n)?n:0;
                    int Centre(int c,uint low,uint high)=>Math.Min(Math.Max(c*100+50,G(low)),G(high));
                    if((G(0x2A2DE0),G(0x2A2DE1))!=cell)throw new InvalidDataException("status opened for another map cell");
                    if(G(0x4291)!=Centre(cell.X,0x4295,0x4296)||G(0x4292)!=Centre(cell.Y,0x4297,0x4298))throw new InvalidDataException("the map view is not centred on the unit");
                    Notes.Add("entry "+e+" cell "+cell.X+","+cell.Y+" "+Route());StatusCell=cell;return;
                }
                throw new InvalidDataException("no listed unit opens its status; entries "+first+".."+end+" at "+last+(StatusCell==null?"":" for the first visit's cell"));
            }
            if(a.Kind=='M')
            {
                for(int e=3;e<L(0x27F);e++){int[] place;try{place=CanonicalWorkshop674.Point(L,e,0xD,0x11,0x1A1,0x205,0x27F);}catch(InvalidOperationException){continue;}Hover(place);Press(false,place);Settle();if(last=="SELSTAGE.BIN")return;if(last!="ALLMAP.BIN")throw new InvalidDataException("location "+e+" leads to "+last);}
                throw new InvalidDataException("no location opens the stage list; entries "+L(0x27F));
            }
            if(a.Kind=='H'){int rows=0;for(int e=2;e<L(0x27F);e++){int[] row;try{row=CanonicalWorkshop674.Point(L,e,0xE,0x12,0x1A2,0x206,0x27F);}catch(InvalidOperationException){continue;}Hover(row);rows++;client.Session.Core.Registry.Surfaces.TryReadResourceIdentity(66,out int preview);Notes.Add("row "+e+" slot66="+preview+(client.Session.MenuImages957?.Admits(preview)==true?" (menu plan)":""));}Notes.Add("stage rows="+rows);return;}
            var p=a.Kind=='W'?CanonicalWorkshop674.Point(L,a.Entry,0,0xCC,4,0x68,0x25C):a.Kind=='T'?CanonicalWorkshop674.Point(L,a.Entry,1,5,0x195,0x1F9,0):CanonicalPartyEntry623.ReadFieldPoint(vm,a.Entry);
            var click=new RouteTableClick("M957 "+a.Kind+a.Entry,p,a.Entry,1,s=>input=s,0,0);int passes=0;click.Step(vm,trace,passes,false);
            var clock=System.Diagnostics.Stopwatch.StartNew();
            while(!click.Complete){if(clock.Elapsed.TotalSeconds>30)throw new TimeoutException("click "+a.Kind+a.Entry+" at "+last+": "+string.Join(" ",click.Events));var t=Step();if(Quiet(t))click.Step(vm,trace,++passes);}
        }
        // Clicks the first Workshop cell that reacts; a covered cell gives its piece back, a free one opens the list of pieces.
        internal void ArrangeCell()
        {
            int cell=Enumerable.Range(0,100).First(c=>Kind(key=>vm.TryGetGlobalInteger((uint)key,out int n)?n:0,c)==2);
            int[] at={Enumerable.Range(0,4).Sum(k=>L(0x25Du+(uint)(cell*4+k)))/4,Enumerable.Range(0,4).Sum(k=>L(0x3EDu+(uint)(cell*4+k)))/4};
            Hover(at);Press(false,at);Settle();
        }
        // SELORN@1860..1A68: entries 0..3 are the category tabs, 4 and 5 the arrows, 6..23 the rows; a piece that does not fit has a negative cell in local BDF.
        internal int FittingPiece()
        {
            for(int tab=0;tab<4;tab++)
            {
                int[] at=CanonicalWorkshop674.Point(L,tab,1,5,0x195,0x1F9,0);Hover(at);Press(false,at);Settle();
                for(int row=0;row<18;row++)
                {
                    int item=L(0x40Eu+(uint)row);if(item<=0||L(0xBDFu+(uint)item)<0||!vm.TryGetGlobalInteger(0x7EA4Fu+(uint)item,out int stock)||stock<=0)continue;
                    at=CanonicalWorkshop674.Point(L,row+6,1,5,0x195,0x1F9,0);Hover(at);Press(false,at);Settle();return item;
                }
            }
            throw new InvalidDataException("no piece fits the cell");
        }
        internal string Place(int[] saved)
        {
            var drawn=new List<int>();
            try{return PlaceFirst(saved,drawn);}
            catch(Stopped e)
            {
                // Two separate facts: the image part, and the step at which arranging ends today.
                var added=drawn.Where(id=>!saved.Contains(id)).Distinct().ToArray();
                Console.WriteLine("FURNITURE957 DRAWBUILD@938 loads="+drawn.Count+" all ready, newly drawn images=["+string.Join(",",added)+"], saved pieces' images="+saved.Length);
                throw new InvalidDataException("arranging a piece does not complete: "+e.Message,e);
            }
        }
        private string PlaceFirst(int[] saved,List<int> drawn)
        {
            vm.ManagedInstruction+=(source,i)=>{if(i.Opcode==0x1F9&&i.ByteOffset==0x938&&vm.NativeRestoreActiveSource857=="DRAWBUILD.BIN")drawn.Add(vm.ReadReplayOperand698(i.Argument(0)));};
            Settle();Click(W(0));Settle();if(last!="ARRANGE.BIN")throw new InvalidDataException("Arrange did not open: "+last);
            int Stock(int item)=>vm.TryGetGlobalInteger(0x7EA4Fu+(uint)item,out int n)?n:0;var log=new List<string>();
            int G(int cell)=>vm.TryGetGlobalInteger((uint)cell,out int n)?n:0;
            for(int turn=0;turn<100;turn++)
            {
                var free=FreeCells(G).Skip(turn).ToArray();
                // A full Workshop: a click on a covered cell takes that piece away and frees its cells.
                int cell=free.Length>0?free[0]:Enumerable.Range(0,100).First(c=>Kind(G,c)==2);
                if(free.Length==0)log.Add("full, take away");
                int[] xs=Enumerable.Range(0,4).Select(k=>L(0x25Du+(uint)(cell*4+k))).ToArray(),ys=Enumerable.Range(0,4).Select(k=>L(0x3EDu+(uint)(cell*4+k))).ToArray();
                int[] at={xs.Sum()/4,ys.Sum()/4};
                Hover(at);Press(false,at);Settle();log.Add("cell"+cell+">"+last);
                if(last=="MES.BIN"){for(int n=0;n<8&&last=="MES.BIN";n++){Press(false);Settle();}continue;}
                if(last!="SELORN.BIN")continue;
                for(int row=0;row<24&&last=="SELORN.BIN";row++)
                {
                    int[] item;try{item=CanonicalWorkshop674.Point(L,row,1,5,0x195,0x1F9,0);}catch(InvalidOperationException){continue;}
                    // SELORN@4224 names the pointed item; a piece that shares a saved piece's image proves nothing here.
                    Hover(item);int pointed=G(0x2D2846),image=G(0x2DBCB8+pointed);if(pointed==0||saved.Contains(image)){log.Add("row"+row+" item"+pointed+" image already saved");continue;}
                    log.Add("row"+row+" item"+pointed+" image"+image);Console.WriteLine("PLACE "+string.Join(" ",log));
                    Press(false,item);Settle();
                }
                log.Add("item"+(vm.TryGetGlobalInteger(0x2D2846,out int chosen)?chosen:0)+" stock left "+Stock(chosen));
                if(last=="SELORN.BIN"){Press(true);Settle();continue;}
                var added=drawn.Where(id=>!saved.Contains(id)).Distinct().ToArray();
                if(added.Length>0)return "saved pieces="+saved.Length+", newly drawn image "+string.Join(",",added)+", script "+last+", "+string.Join(" ",log);
            }
            throw new InvalidDataException("no new piece was drawn: "+string.Join(" ",log)+" drawn "+string.Join(",",drawn.Distinct()));
        }
        internal string VisitTwice(Case c,int mode)
        {
            StatusCell=null;var before=vm.CaptureGlobalDataSnapshot();uint random=vm.RandomState;string text=Visit(c,mode);if(c.Expected[0]=="TOWN")return text;
            var first=vm.CaptureGlobalDataSnapshot();
            const uint Money=0x7EA39,Stock=0x7EA4F,Day=0x3697;const int Items=2000;
            foreach(uint cell in Enumerable.Range(0,Items).Select(n=>Stock+(uint)n).Append(Money).Append(Day))
                if((before.Integers.TryGetValue(cell,out int x)?x:0)!=(first.Integers.TryGetValue(cell,out int y)?y:0))throw new InvalidDataException("the visit changed gameplay cell "+cell.ToString("X"));
            if(vm.RandomState!=random)throw new InvalidDataException("the visit changed the random state");
            string firstListed=c.Path.Any(a=>a.Kind=='S')?FirstListed():"";
            Visit(c,mode);string again=Differences(first,vm.CaptureGlobalDataSnapshot());
            if(again!="changed globals=0 []")throw new InvalidDataException("a second visit changes the state: "+again);
            if(vm.RandomState!=random)throw new InvalidDataException("the second visit changed the random state");
            return text+", second visit unchanged"+firstListed;
        }
        // For the report only: which cell an unfocused repeat ("the first listed unit") would have taken after the view moved.
        private string FirstListed()
        {
            int count=0;string cells="";
            for(int e=L(0x5338);e<L(0x2EE4);e++){int index=L(0x4B68u+(uint)e);if((L(0x40CDu+(uint)(L(0x48F0u+(uint)index)*27+L(0x467Fu+(uint)index)))&0x100)==0)continue;count++;if(count<=2)cells+=" "+L(0x467Fu+(uint)index)+","+L(0x48F0u+(uint)index);}
            return ", unit cells listed after the first visit="+count+" first"+cells+" "+Route();
        }
        internal string Visit(Case c,int mode)
        {
            var home=Home(mode);seen.Clear();Notes.Clear();Worst=0;var images=client.Session.MenuImages957;int prepared=images?.OnDemand??0;string start=Settle();seen.Add(last);
            if(last!=home.Script||home.Offset>=0&&start!=home.Script+"@"+home.Offset.ToString("X"))throw new InvalidDataException("not at the mode's own input loop: "+start);
            var before=vm.CaptureGlobalDataSnapshot();string at=start;int messages=0;
            foreach(var a in c.Path){Click(a);at=Settle();
                // An authored message in front of a page waits for the player's ordinary click.
                for(int n=0;at.StartsWith("MES.BIN")&&n<8;n++){messages++;Press(false);at=Settle();}}
            string opened=at;double worst=Worst;Mark("open "+at);
            if(!c.Expected.Any(at.StartsWith))throw new InvalidDataException("expected "+string.Join("/",c.Expected)+", settled at "+at+" via "+string.Join(">",seen));
            if(c.Expected[0]=="TOWN")return "opens "+at+" via "+string.Join(">",seen);
            for(int n=0;at!=start;n++){if(n==4)throw new InvalidDataException("right clicks do not return; at "+at+" via "+string.Join(">",seen));Press(true);at=Settle();}
            // FIELD@52F4..5664 looks for the entry under the pointer again only when the pointer has moved. This driver's
            // pointer jumps when the right click ends, and the page may close before or after that. A frame is
            // therefore compared with the pointer moved to one fixed place.
            if(Marks!=null){Hover(new[]{640,360});at=Settle();}
            Mark("return "+at);
            return "opens "+opened+(messages==0?"":" after "+messages+" message click(s)")+", returns "+at+", worst pass ms="+worst.ToString("F1")+", images on demand="+((images?.OnDemand??0)-prepared)+" adopted total="+(images?.Adopted??0)+(images?.AheadComplete==true?" complete":"")+(Notes.Count==0?"":", "+string.Join(", ",Notes))+", via "+string.Join(">",seen)+", "+Differences(before,vm.CaptureGlobalDataSnapshot());
        }
        private static string Ranges(uint[] cells)
        {
            var parts=new List<string>();
            for(int n=0;n<cells.Length;){int e=n;while(e+1<cells.Length&&cells[e+1]-cells[e]<=32)e++;parts.Add(cells[n].ToString("X")+(e==n?"":"-"+cells[e].ToString("X")+"x"+(e-n+1)));n=e+1;}
            return string.Join(",",parts.Take(40));
        }
        private static string Differences(Sys4GlobalDataSnapshot a,Sys4GlobalDataSnapshot b)
        {
            var changed=a.Integers.Keys.Union(b.Integers.Keys).Where(k=>(a.Integers.TryGetValue(k,out int x)?x:0)!=(b.Integers.TryGetValue(k,out int y)?y:0)).OrderBy(k=>k).ToArray();
            return "changed globals="+changed.Length+" ["+Ranges(changed)+"]";
        }
    }
}
