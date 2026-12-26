using System.Diagnostics;
using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// 971: the retirement of a session whose movie preparations failed, were cancelled, or still run. The helper is this program itself
// (--bridge-runtime): it speaks the bridge protocol and misbehaves as the movie width says. No movie, no pixels, no game data.
// New members are reached by reflection, so that the file also builds and fails on the sources before 971.
internal static class MovieRetire971Tests
{
    internal const int Good=1,Silent=2,Crash=3,Stuck=4,Deaf=5,BadExit=6,StuckAfterDelivery=7,Late=8,NoSecondPass=9;
    private const BindingFlags Any=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;

    // ---- the helper ----
    internal static bool Helper(string[] args)
    {
        if(args.Length!=4||args[0]!="--bridge-runtime")return false;
        // Whatever the parent does, no helper outlives the test for long.
        new Thread(()=>{Thread.Sleep(45000);Environment.Exit(9);}){IsBackground=true}.Start();
        int mode=int.Parse(args[1]);long generation=long.Parse(args[3]);
        if(mode==Deaf)Thread.Sleep(Timeout.Infinite);
        using var input=new BinaryReader(Console.OpenStandardInput());using var output=new BinaryWriter(Console.OpenStandardOutput());
        input.ReadBytes(input.ReadInt32());if(mode==Crash)Environment.Exit(3);
        output.Write(0x35424D4Bu);output.Flush();
        void Frame(long pass){output.Write(1u);output.Write(generation);output.Write(pass);output.Write(0L);output.Write(0L);output.Write(0L);output.Write(0.0);output.Write(mode*4);output.Write(new byte[mode*4]);output.Flush();}
        if(mode==Late)Thread.Sleep(400);
        if(mode is not (Silent or Stuck))Frame(1);
        long pass=1;
        while(true)
        {
            int command;try{command=input.ReadByte();}catch(EndOfStreamException){break;}
            if(command==2){if(mode is Stuck or StuckAfterDelivery)Thread.Sleep(Timeout.Infinite);break;}
            int kind=input.ReadInt32();input.ReadInt32();input.ReadInt64();long id=input.ReadInt64();if(kind==12)input.ReadDouble();
            if(kind==7)pass++;
            output.Write(5u);output.Write(generation);output.Write(id);output.Write(pass);output.Write(kind);for(int n=0;n<4;n++)output.Write(0);
            for(int n=0;n<4;n++)output.Write(1.0);output.Write(0u);for(int n=0;n<5;n++)output.Write(0.0);output.Flush();
            if(kind==7&&mode!=NoSecondPass)Frame(pass);
        }
        output.Write(4u);output.Write(generation);output.Write(0);output.Flush();
        Environment.Exit(mode==BadExit?7:0);return true;
    }

    // ---- one runtime with its helpers ----
    private sealed class OneFile : IReadOnlyVfs
    {
        private readonly VfsEntry entry;
        internal OneFile(string path)=>entry=new VfsEntry("TEST971.DAT",VfsSourceKind.OriginalLoose,path,0,(int)new FileInfo(path).Length);
        public VfsEntry ResolveNumeric(int id)=>entry;public VfsEntry Resolve(string id)=>entry;
        public bool TryResolve(string id,out VfsEntry found){found=entry;return true;}public byte[] ReadAllBytes(string id)=>entry.ReadAllBytes();
    }
    private static HashSet<int> StartedIds()
    {
        var type=typeof(Sys4OwnedProcessStart);object gate=type.GetField("gate",Any)!.GetValue(null)!;
        lock(gate)return new((HashSet<int>)type.GetField("started",Any)!.GetValue(null)!);
    }
    private static bool Alive(int id){try{using var p=Process.GetProcessById(id);return !p.HasExited;}catch(ArgumentException){return false;}catch(InvalidOperationException){return false;}}
    // False on the sources before 971, whose limit is fixed at 10 s.
    internal static bool Limit(Sys4PreparedBattleMovieRuntime runtime,int milliseconds)
    {
        var p=typeof(Sys4PreparedBattleMovieRuntime).GetProperty("FirstPacketMilliseconds971",Any);p?.SetValue(runtime,milliseconds);return p!=null;
    }
    internal static int Settled(Sys4PreparedBattleMovieRuntime runtime)=>typeof(Sys4PreparedBattleMovieRuntime).GetProperty("RetiredPreparationFailures971",Any)?.GetValue(runtime) is int n?n:-1;
    internal static System.Collections.IList Leases(Sys4PreparedBattleMovieRuntime runtime,Sys4BattleMovieCatalog.Source s)
        =>(System.Collections.IList)((System.Collections.IDictionary)typeof(Sys4PreparedBattleMovieRuntime).GetField("pools",Any)!.GetValue(runtime)!)[(s.ResourceId,s.Width,s.Height)]!;

    private sealed class Session
    {
        internal readonly Sys4Vm Vm=new();internal readonly Sys4PreparedBattleMovieRuntime Runtime;internal readonly Sys4CanonicalMovieStack Stack;
        private readonly HashSet<int> before=StartedIds();internal bool Limited;internal Sys4BattleMovieCatalog.Source Source=null!;
        internal int[] Ids=>StartedIds().Except(before).ToArray();
        internal Session(IReadOnlyVfs vfs,int limit)
        {
            Runtime=new(Vm,vfs,Environment.ProcessPath!,true,false);Limited=Limit(Runtime,limit);
            Stack=(Sys4CanonicalMovieStack)typeof(Sys4CanonicalMovieStack).GetConstructors(Any).Single(c=>!c.IsStatic).Invoke(new object[]{Runtime,WorkspaceMovieJournal.CreateRestoreFrameOnly817(),true});
        }
        internal Task Prepare(int mode){Source=new(mode,mode,1);return Runtime.PrepareSourcesAsync(new[]{Source});}
        internal (Exception? Error,double Ms) Retire(){var watch=Stopwatch.StartNew();Exception? error=null;try{Stack.Dispose();}catch(Exception e){error=e;}return(error,watch.Elapsed.TotalMilliseconds);}
    }

    // The real helper: how long a retirement takes that starts while the movie is still being prepared, and that nothing is left.
    internal static void Cancel(string root,int resource,int width,int height)
    {
        string helper=Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32Movie657/movie_graph_probe.exe");int failed=0;
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        foreach(int delay in new[]{0,30,100,300,800,1500})
        {
            var before=StartedIds();var runtime=new Sys4PreparedBattleMovieRuntime(new Sys4Vm(),vfs,helper,true,false);var ready=runtime.PrepareSourcesAsync(new[]{new Sys4BattleMovieCatalog.Source(resource,width,height)});
            Thread.Sleep(delay);bool running=!ready.IsCompleted;var watch=Stopwatch.StartNew();string error="none";try{runtime.RetireAsync().Wait(30000);}catch(AggregateException e){error=e.GetBaseException().Message;}
            double ms=watch.Elapsed.TotalMilliseconds;var ids=StartedIds().Except(before).ToArray();int alive=ids.Count(Alive);if(error!="none"||alive!=0)failed++;
            Console.WriteLine("cancelAfterMs="+delay+" stillPreparing="+running+" helpers="+ids.Length+" retireMs="+ms.ToString("F0")+" error="+error+" alive="+alive);
        }
        Console.WriteLine((failed==0?"PASS":"FAIL")+" MovieCancel971 failures="+failed);if(failed!=0)Environment.ExitCode=1;
    }

    internal static void Run(string output,string only)
    {
        Directory.CreateDirectory(output);string file=Path.Combine(output,"movie971.bin");File.WriteAllBytes(file,new byte[1<<20]); // larger than any pipe buffer
        var vfs=new OneFile(file);int checks=0;var failures=new List<string>();var real=Console.Error;var log=new StringWriter();Console.SetError(TextWriter.Synchronized(log));
        string Log(){lock(log)return log.ToString();}
        void Check(bool yes,string what){checks++;if(!yes){failures.Add(what);Console.WriteLine("FAIL "+what);}}
        bool Failed(Task task,int milliseconds){try{task.Wait(milliseconds);}catch(AggregateException){}return task.IsFaulted;}
        void Gone(Session s,int count,string what)
        {
            var ids=s.Ids;var watch=Stopwatch.StartNew();while(ids.Any(Alive)&&watch.ElapsedMilliseconds<2000)Thread.Sleep(20);
            Check(ids.Length==count,what+": "+count+" helpers were started: "+ids.Length);Check(!ids.Any(Alive),what+": no helper is left: "+string.Join(",",ids.Where(Alive)));
        }
        void Case(string name,Action<Action<string>> body)
        {
            if(only.Length!=0&&!only.Split(',').Contains(name))return;var watch=Stopwatch.StartNew();int had=failures.Count;string note="";
            try{body(x=>note+=" "+x);}catch(Exception e){checks++;failures.Add(name+": "+e);Console.WriteLine("FAIL "+name+": "+e);}
            Console.WriteLine((failures.Count==had?"ok   ":"BAD  ")+name+" s="+watch.Elapsed.TotalSeconds.ToString("F1")+note);
        }
        Case("timeout",note=>
        {
            var s=new Session(vfs,500);var ready=s.Prepare(Silent);Check(Failed(ready,14000),"timeout: the preparation fails");
            var live=s.Runtime.SourceReady(s.Source);Check(live.IsFaulted&&live.Exception!.InnerExceptions.All(x=>x is TimeoutException),"timeout: the live session sees the failure at the source");
            s.Vm.RenderState.CreateTexture(43,Silent,1,0);Exception? refused=null;try{s.Runtime.Load(Silent,43);}catch(Exception e){refused=e;}
            Check(refused is TimeoutException&&s.Runtime.LoadCount==0,"timeout: the live command that needs the movie is refused with the same error: "+refused?.GetType().Name);note("live="+refused?.Message);
            int before=Log().Length;var (error,ms)=s.Retire();note("retireMs="+ms.ToString("F0"));
            Check(error==null,"timeout: the old session retires although its preparation failed: "+error?.GetBaseException().Message);
            string text=Log()[before..];Check(text.Split("MOVIE_PREPARATION971_FAILED_BEFORE_RETIREMENT").Length==2&&text.Split("System.TimeoutException: Native bridge preparation timed out.").Length==3&&text.Contains("PrepareCore"),"timeout: both failures stand once in one report, with their full text");
            Check(Settled(s.Runtime)==2,"timeout: two failed preparations are counted: "+Settled(s.Runtime));Gone(s,2,"timeout");
        });
        Case("cancelled",note=>
        {
            var s=new Session(vfs,10000);var ready=s.Prepare(Silent);Check(!ready.Wait(1500),"cancelled: the preparation still runs");int before=Log().Length;var (error,ms)=s.Retire();note("retireMs="+ms.ToString("F0"));
            Check(error==null&&ms<5000,"cancelled: the retirement ends the running preparation: "+ms.ToString("F0")+" ms "+error?.GetBaseException().Message);
            Check(ready.IsCanceled&&Log().Length==before,"cancelled: a cancelled preparation is no failure and is not reported");Gone(s,2,"cancelled");
        });
        Case("deaf",note=>
        {
            var s=new Session(vfs,10000);var ready=s.Prepare(Deaf);Check(!ready.Wait(1500),"deaf: the helper has not taken its movie");var (error,ms)=s.Retire();note("retireMs="+ms.ToString("F0"));
            Check(error==null&&ms<5000,"deaf: the retirement does not wait for the helper to read: "+ms.ToString("F0")+" ms "+error?.GetBaseException().Message);Gone(s,2,"deaf");
        });
        Case("crash",note=>
        {
            var s=new Session(vfs,10000);var ready=s.Prepare(Crash);Check(Failed(ready,8000),"crash: the preparation fails");var live=s.Runtime.SourceReady(s.Source);Check(live.IsFaulted,"crash: the live session sees it");
            int before=Log().Length;var (error,_)=s.Retire();Check(error==null,"crash: the old session retires: "+error?.GetBaseException().Message);Check(Log().Length>before&&Settled(s.Runtime)==2,"crash: the failure is reported");Gone(s,2,"crash");
        });
        Case("starved",note=>
        {
            // The picture arrives while every pool thread is busy for longer than the limit. The movie is there, so the preparation is good.
            ThreadPool.GetMaxThreads(out int workers,out int io);var s=new Session(vfs,1500);var ready=s.Prepare(Late);while(s.Ids.Length<2)Thread.Sleep(1);Thread.Sleep(150);
            using var open=new ManualResetEventSlim();int busy=0,count=Environment.ProcessorCount;ThreadPool.SetMaxThreads(count,io);
            try{for(int n=0;n<count*2;n++)ThreadPool.UnsafeQueueUserWorkItem(_=>{Interlocked.Increment(ref busy);open.Wait();},null);Thread.Sleep(s.Limited?2500:11000);note("busy="+busy+"/"+count);}
            finally{open.Set();ThreadPool.SetMaxThreads(workers,io);}
            Failed(ready,8000);Check(ready.IsCompletedSuccessfully,"starved: a picture that is there is no time-out: "+ready.Exception?.GetBaseException().Message);
            var (error,_)=s.Retire();Check(error==null,"starved: retires: "+error?.GetBaseException().Message);Gone(s,2,"starved");
        });
        Case("mixed",note=>
        {
            var s=new Session(vfs,2500);var good=s.Prepare(Good);Check(good.Wait(8000),"mixed: the good source is ready");Check(Failed(s.Prepare(Silent),14000),"mixed: the other one fails");
            Check(s.Runtime.SourceReady(new(Good,Good,1)).IsCompletedSuccessfully,"mixed: the good source stays usable");
            var (error,_)=s.Retire();Check(error==null&&Settled(s.Runtime)==2,"mixed: the old session retires: "+error?.GetBaseException().Message);Gone(s,4,"mixed");
        });
        Case("returned",note=>
        {
            // A lease that prepares its next pass when the session ends: its helper has to retire too.
            var s=new Session(vfs,10000);Check(s.Prepare(NoSecondPass).Wait(8000),"returned: ready");
            foreach(object pool in Leases(s.Runtime,s.Source))
            {
                var ready=pool.GetType().GetField("Ready",Any)!;object prepared=ready.FieldType.GetProperty("Result")!.GetValue(ready.GetValue(pool))!;
                ready.SetValue(pool,typeof(Sys4PreparedBattleMovieRuntime).GetMethod("Reprepare",Any)!.Invoke(s.Runtime,new[]{prepared}));
            }
            Thread.Sleep(200);var (error,ms)=s.Retire();note("retireMs="+ms.ToString("F0"));Check(error==null,"returned: retires: "+error?.GetBaseException().Message);Gone(s,2,"returned");
        });
        Case("construction",note=>
        {
            var s=new Session(vfs,500);var setup=s.Prepare(Silent);Check(Failed(setup,14000),"construction: the preparation fails");Exception? error=null;
            try{Sys4CanonicalMovieStack.RetireFailedConstruction(s.Runtime,setup.Exception!.GetBaseException());}catch(Exception e){error=e;}
            Check(error==null,"construction: only the setup failure is left for the caller: "+error?.Message);Gone(s,2,"construction");
        });
        // ---- true retirement failures ----
        Case("bad-exit",note=>
        {
            var s=new Session(vfs,10000);Check(s.Prepare(BadExit).Wait(8000),"bad-exit: ready");var (error,_)=s.Retire();
            Check(error!=null&&error.ToString().Contains("Native retirement failed"),"bad-exit: a delivered movie whose helper ends wrongly fails the retirement: "+error?.GetBaseException().Message);Gone(s,2,"bad-exit");
        });
        Case("stuck-delivered",note=>
        {
            var s=new Session(vfs,10000);Check(s.Prepare(StuckAfterDelivery).Wait(8000),"stuck-delivered: ready");var (error,ms)=s.Retire();note("retireMs="+ms.ToString("F0"));
            Check(error?.GetBaseException()is TimeoutException,"stuck-delivered: the retirement fails: "+error?.GetBaseException().Message);Gone(s,2,"stuck-delivered");
        });
        Case("stuck-preparing",note=>
        {
            // It never delivered and does not leave when asked. It is ended after the 10 s of the retirement, and proved gone.
            var s=new Session(vfs,10000);var ready=s.Prepare(Stuck);ready.ContinueWith(_=>{});Thread.Sleep(1500);var (error,ms)=s.Retire();note("retireMs="+ms.ToString("F0"));
            Check(error==null&&Settled(s.Runtime)==2,"stuck-preparing: the old session retires once the helper is gone: "+error?.GetBaseException().Message);Gone(s,2,"stuck-preparing");
        });
        Case("not-proved",note=>
        {
            var s=new Session(vfs,500);Check(Failed(s.Prepare(Silent),14000),"not-proved: the preparation fails");
            foreach(object pool in Leases(s.Runtime,s.Source))
            {
                object? helper=pool.GetType().GetField("Helper",Any)?.GetValue(pool);if(helper==null){Check(false,"not-proved: these sources keep no owned state");return;}
                helper.GetType().GetField("state",Any)!.SetValue(helper,1); // as if its exit had not been observed
            }
            var (error,_)=s.Retire();Check(error!=null&&error.ToString().Contains("not proved retired")&&error.ToString().Contains("timed out")&&Settled(s.Runtime)==0,"not-proved: a helper without proof of its end fails the retirement: "+error?.GetBaseException().Message);Gone(s,2,"not-proved");
        });
        Console.SetError(real);File.WriteAllText(Path.Combine(output,"reports971.txt"),Log());
        Console.WriteLine((failures.Count==0?"PASS":"FAIL")+" MovieRetire971 checks="+checks+" failures="+failures.Count);if(failures.Count!=0)Environment.ExitCode=1;
    }
}

// The same through the whole session: --save956:menuload-... with MOVIE971=timeout or MOVIE971=running. The session that a menu load replaces
// gets one more movie source whose helper never delivers; every other check of the lane stays as it is.
internal static partial class NativeSaveReload954Tests
{
    private static void Leaving971(Sys4CanonicalRestoreClient832 old)
    {
        string? kind=Environment.GetEnvironmentVariable("MOVIE971");if(string.IsNullOrEmpty(kind))return;
        var session=old.Session;var runtime=session.Movies!.Runtime;var type=typeof(Sys4PreparedBattleMovieRuntime);const BindingFlags any=BindingFlags.Instance|BindingFlags.NonPublic;
        MovieRetire971Tests.Limit(runtime,kind=="timeout"?500:10000);type.GetField("executable",any)!.SetValue(runtime,Environment.ProcessPath!);
        var ready=runtime.PrepareSourcesAsync(new[]{new Sys4BattleMovieCatalog.Source(session.FeedbackMovies963[0].ResourceId,MovieRetire971Tests.Silent,1)});
        if(kind=="timeout"){try{Task.WhenAny(ready).Wait(14000);}catch(AggregateException){}}else Thread.Sleep(300);
        Console.WriteLine("MOVIE971 "+kind+" preparation="+ready.Status);
    }
}
