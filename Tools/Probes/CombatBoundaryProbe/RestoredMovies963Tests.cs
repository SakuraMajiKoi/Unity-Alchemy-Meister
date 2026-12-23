using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// Party actions after a load of an original save, by real clicks under the live
// player's own listing guard. Every accepted action plays the authored feedback
// movie FELLOW@F2C0 (0x236, resource 17515 into surface 197). User report of
// build 960B: save 5, equip item 1853 -> the restored session had no movie owner.
// Prints numeric IDs only.
internal static class RestoredMovies963Tests
{
    private const uint Roster=0x2D2843,Gear=0x63905,Stock=0x7EA4F,Assigned=0x318D48,Type=0x2DD428,Rows=0x3C9BD5,Names=0x4228;
    private const int Ring=1853,FirstRow=26,VisibleRows=18,WeaponTab=16,AccessoryTab=17,WeaponSlot=44;
    // The input route of the player test (CanonicalPartyEquip963), both halves in one restored session of save 5.
    internal static void Route(string root,string output)
    {
        ThreadPool.GetMaxThreads(out int maxWorkers,out int maxIo);ThreadPool.SetMinThreads(Math.Min(256,maxWorkers),Math.Min(256,maxIo));
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Route5"),5,(client,mode)=>
        {
            var vm=client.Session.Core.Vm;var input=Sys4InputSnapshot.AvailableIdle;int weapon=0;string kept="";
            foreach(bool again in new[]{false,true})
            {
                using var party=new CanonicalPartyEquip963(client.Session,value=>input=value,Ring,again?weapon:0);var clock=System.Diagnostics.Stopwatch.StartNew();double worst=0;int passes=0;
                if(again&&CanonicalPartyEquip963.State(vm,Ring,weapon)!=kept)throw new InvalidDataException("equipment changed between the halves");
                while(!party.Completed)
                {
                    if(clock.Elapsed.TotalSeconds>60)throw new TimeoutException("Route963");
                    var at=clock.Elapsed.TotalMilliseconds;var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:client.Session.RestoreInputBridge834!.Observe(input));
                    if(tick.Status!=GameTickStatus.Advanced)throw new InvalidDataException("stopped "+tick.Trace.ActiveScriptName+"/"+tick.Trace.StopByteOffset.ToString("X")+"/"+tick.Trace.StopLabel);
                    if(!client.Game.CanonicalWorkPending)client.Game.PresentCanonicalFrame();worst=Math.Max(worst,clock.Elapsed.TotalMilliseconds-at);passes++;
                    if(tick.Trace.FrameExecutedInstructionCount==0||Sys4CanonicalFrameHost.IsBlockedHostPass(tick.Trace))Thread.Sleep(1);
                    party.Step(tick.Trace);
                }
                if(!again){weapon=party.TakenOff;if(party.Picture.Length!=Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4)throw new InvalidDataException("no picture of the equip");}
                kept=CanonicalPartyEquip963.State(vm,Ring,weapon);
                Console.WriteLine("ROUTE "+(again?"second":"first")+" "+kept+" passes="+passes+" ms="+clock.ElapsedMilliseconds+" worst="+worst.ToString("F1")+" actions="+string.Join(" ",party.Actions.Select(a=>a.Name+":"+a.Item+":"+a.AcceptedMs.ToString("F0")+"/"+a.IdleMs.ToString("F0"))));
            }
        });
        Console.WriteLine("PASS963_EQUIP_ROUTE save=5");
    }
    // "5" runs every case, "5:ring" only the reported action.
    internal static void Run(string root,string output,string selection)
    {
        var part=selection.Split(':');int slot=int.Parse(part[0]);bool only=part.Length>1;int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Restored movies 963, save "+slot+": "+why);}
        // The player's own host setting (669Q): every live movie helper keeps a pool thread busy.
        ThreadPool.GetMaxThreads(out int maxWorkers,out int maxIo);ThreadPool.SetMinThreads(Math.Min(256,maxWorkers),Math.Min(256,maxIo));
        var closing=new System.Diagnostics.Stopwatch();int helpers=0;
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,mode)=>
        {
            var session=client.Session;var vm=session.Core.Vm;var movies=session.Movies!.Runtime;var p=new MenuEntries957Tests.Player(client);
            int G(uint k)=>vm.TryGetGlobalInteger(k,out int n)?n:0;
            int[] Worn()=>Enumerable.Range(0,3).Select(n=>G(Gear+(uint)(G(Roster)*3+n))).ToArray();
            int Row(int id){int row=Enumerable.Range(0,VisibleRows).FirstOrDefault(n=>G(Rows+(uint)n)==id,-1);Check(row>=0,"item "+id+" is listed");return FirstRow+row;}
            void Act(string name,int entry,int movie)
            {
                int loads=movies.LoadCount,frames=movies.PublishedFrameCount;var clock=System.Diagnostics.Stopwatch.StartNew();
                p.Click(new('T',entry));string at=p.Settle();
                Console.WriteLine("ACT "+name+" at "+at+" roster="+G(Roster)+" worn="+string.Join(",",Worn())+" movies="+(movies.LoadCount-loads)+" frames="+(movies.PublishedFrameCount-frames)+" ends="+movies.EofCount+"/"+movies.LoadCount+" ms="+clock.ElapsedMilliseconds+" waits="+string.Join(" ",movies.DevelopmentLoadWaits)+" worst="+p.Worst.ToString("F0")+" ready="+session.FeedbackMoviesReady963+" field="+string.Join("|",session.FieldMovieBatches)+" failure="+session.RestoredMovieFailure963?.Message);if(movies.LoadCount>loads)Console.WriteLine("  "+string.Join("\n  ",movies.TimingEvidence.TakeLast(1)));
                Check(at.StartsWith("FELLOW.BIN"),name+" stays in the Party page");
                Check(movies.LoadCount-loads==movie,name+" plays "+movie+" feedback movie(s)");
                Check(movie==0||movies.PublishedFrameCount>frames,name+" shows movie pictures");
            }
            void Exchange(string name,int item,int entry,int[] before)
            {
                int free=G(Stock+(uint)item),used=G(Assigned+(uint)item);Act(name,entry,1);var after=Worn();
                var changed=Enumerable.Range(0,3).Where(n=>before[n]!=after[n]).ToArray();
                Check(changed.Length==1&&after[changed[0]]==item&&G(Stock+(uint)item)==free-1&&G(Assigned+(uint)item)==used+1,name+": one slot, one item from the stock");
            }
            p.Settle();if(mode==4)p.Click(new('F',10));else if(mode==6)p.Click(new('W',3));else p.Press(true);Check(p.Settle().StartsWith("FELLOW.BIN"),"Party opens");
            uint random=vm.RandomState;
            if(slot==5)
            {
                Check(vm.TryGetGlobalString(Names+Ring,out string? name)&&name=="Iron Wall Ring","reported item identity");Check(G(Type+Ring)==10,"accessory type");
                p.Click(new('T',AccessoryTab));p.Settle();Exchange("equip reported ring",Ring,Row(Ring),Worn());
            }
            if(!only)
            {
                foreach(int member in new[]{0,1})
                {
                    if(member>0)
                    {
                        int first=G(Roster);
                        // Member entries 9..14; an entry without a member has no rectangle, and one of them is the selected member.
                        for(int entry=9;entry<15&&G(Roster)==first;entry++){try{p.Click(new('T',entry));}catch(InvalidOperationException){continue;}p.Settle();}
                        if(G(Roster)==first){Check(slot==1,"another member is selected");Console.WriteLine("ONE member in this save");continue;}
                    }
                    p.Click(new('T',WeaponTab));p.Settle();int weapon=Worn()[0];Check(weapon>0,"a weapon is worn");int free=G(Stock+(uint)weapon);
                    Act("remove weapon",WeaponSlot,1);Check(Worn()[0]==0&&G(Stock+(uint)weapon)==free+1,"removed weapon is in the stock");
                    // A long stock list may show the removed weapon on a later page; then another one of its kind is taken.
                    var listed=Enumerable.Range(0,VisibleRows).Select(n=>G(Rows+(uint)n)).ToArray();
                    if(!listed.Contains(weapon))weapon=listed.First(id=>id!=0&&G(Type+(uint)id)==G(Type+(uint)weapon)&&G(Stock+(uint)id)>0);
                    Exchange("equip weapon",weapon,Row(weapon),Worn());
                }
                // A usable item: either the feedback movie or the authored "no effect" message.
                p.Click(new('T',15));p.Settle();int loads=movies.LoadCount,item=G(Rows);
                if(item!=0){p.Click(new('T',FirstRow));string at=p.Settle();Console.WriteLine("USE item="+item+" type="+G(Type+(uint)item)+" at "+at+" movies="+(movies.LoadCount-loads)+" stock="+G(Stock+(uint)item));for(int n=0;n<8&&p.last=="MES.BIN";n++){p.Press(false);p.Settle();}Check(p.last=="FELLOW.BIN","item use returns to the Party page");}
                Check(vm.RandomState==random,"the actions draw no random number");
                var clock=System.Diagnostics.Stopwatch.StartNew();
                while(clock.ElapsedMilliseconds<15000&&!session.FeedbackMoviesReady963)p.Settle(5);
                Check(session.FeedbackMoviesReady963&&session.RestoredMovieFailure963==null&&session.FeedbackMovies963.Count==5,"five feedback movies are prepared");
            }
            Check(!vm.NativeRestoreFaulted817,"session is not faulted");
            for(int n=0;n<4&&p.last=="FELLOW.BIN";n++){p.Press(true);p.Settle();}Check(p.last!="FELLOW.BIN","Party closes");
            if(mode==4&&!only)
            {
                var clock=System.Diagnostics.Stopwatch.StartNew();while(clock.ElapsedMilliseconds<60000&&session.FieldMoviesMilliseconds==0&&session.RestoredMovieFailure963==null)p.Settle(5);
                Console.WriteLine("FIELD movies ms="+session.FieldMoviesMilliseconds.ToString("F0")+" batches="+session.FieldMovieBatches.Count+" failure="+session.RestoredMovieFailure963);
                Check(session.FieldMoviesMilliseconds>0&&session.RestoredMovieFailure963==null,"FIELD movies are prepared");
            }
            if(mode==6&&!only)
            {
                // ARRANGE@2BB8: taking a piece away plays resource 17487.
                int[] Placed()=>Enumerable.Range(0,100).Select(n=>G(0x369B+(uint)n)).ToArray();
                p.Settle();p.Click(new('W',0));p.Settle();Check(p.last=="ARRANGE.BIN","Arrange opens");
                int pieces=Placed().Count(n=>n!=0),loads=movies.LoadCount,frames=movies.PublishedFrameCount;p.ArrangeCell();
                Console.WriteLine("ARRANGE take away at "+p.last+" pieces="+pieces+">"+Placed().Count(n=>n!=0)+" movies="+(movies.LoadCount-loads)+" frames="+(movies.PublishedFrameCount-frames));
                Check(p.last=="ARRANGE.BIN"&&Placed().Count(n=>n!=0)==pieces-1&&movies.LoadCount==loads+1&&movies.PublishedFrameCount>frames,"a piece is taken away with its movie");
                p.ArrangeCell();Check(p.last=="SELORN.BIN","the list of pieces opens");int piece=p.FittingPiece();
                Console.WriteLine("ARRANGE place item="+piece+" at "+p.last+" pieces="+Placed().Count(n=>n!=0)+" movies="+(movies.LoadCount-loads));
                Check(p.last=="ARRANGE.BIN"&&Placed().Count(n=>n!=0)==pieces&&!vm.NativeRestoreFaulted817,"a piece is placed");
            }
            helpers=System.Diagnostics.Process.GetProcessesByName("movie_graph_probe").Length;p.Detach();closing.Start();
        });
        Console.WriteLine("CLOSE helpers="+helpers+" ms="+closing.ElapsedMilliseconds);
        Console.WriteLine("PASS963_RESTORED_MOVIES save="+selection+" checks="+checks);
    }
}
