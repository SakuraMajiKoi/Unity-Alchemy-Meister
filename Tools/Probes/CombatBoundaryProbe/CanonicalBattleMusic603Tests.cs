using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CanonicalBattleMusic603Tests
{
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool yes,string label){checks++;if(!yes)throw new InvalidOperationException("BattleMusic603: "+label);}
        var headerBytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(headerBytes,0);headerBytes[0x20]=0x1c;
        var overlap=new Sys4Script(Sys4Header.Parse(headerBytes),new[]{
            new Sys4Instruction(60,0xb7,"owned loop",new[]{new Sys4Argument(0,32)}),
            new Sys4Instruction(72,0xbf,"owned loop",new[]{new Sys4Argument(0,31)}),
            new Sys4Instruction(84,2,"end",Array.Empty<Sys4Argument>())},88);
        var tasks=new HashSet<Task>();var calls=new List<int>();
        bool Fake(int id,int mode,out Task? task){Check(mode==1,"loop mode stays1");calls.Add(id);task=Task.FromResult(id);tasks.Add(task);return true;}
        var pure=new Sys4CanonicalLoopMusicPreparation(Fake,tasks.Contains,1000);pure.PrepareIds(new[]{8,32,31});pure.PrepareScript(overlap);
        Check(calls.SequenceEqual(new[]{8,32,31})&&pure.Started==3&&pure.Reused==2,"overlapping candidates/literals use one shared task perID");
        var failures=0;var failed=new Sys4CanonicalLoopMusicPreparation((int id,int mode,out Task? task)=>{failures++;task=Task.FromException(new InvalidDataException("controlled candidate failure"));return true;},_=>false,1000);
        for(var n=0;n<2;n++){var refused=false;try{failed.PrepareIds(new[]{32});}catch(Exception e)when(e is InvalidDataException or AggregateException){refused=true;}Check(refused,"cold candidate failure surfaces before frames");}
        Check(failures==1,"faulted candidate task is not silently retried");
        var ineligible=new Sys4CanonicalLoopMusicPreparation((int id,int mode,out Task? task)=>{task=null;return false;},_=>false,1000);ineligible.PrepareIds(new[]{32});Check(ineligible.Started==0&&ineligible.Ineligible==1,"ineligible candidate preserves native fallback");
        var raw=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(raw).Guard(raw);var fieldEntry=vfs.ResolveNumeric(Sys4CanonicalMapImages.Field);var bytes=fieldEntry.ReadAllBytes();
        var fieldSha=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant();
        Check(fieldSha=="0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4","actual FIELD identity matches551source");
        var ids=Sys4BattleMusicPreparationCandidates.Collect(Sys4ScriptParser.Parse(bytes));Check(ids.SequenceEqual(new[]{8,32,31}),"actual literal alternatives retain authored order");
        var files=Sys4CanonicalRuntimeFiles.Load(Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32"));
        var sound=new Sys4CanonicalSoundHost(vfs,vfs.ReadAllBytes("SYS4INI.BIN"),files.CodecWorker,Sys4CanonicalRuntimeFiles.WorkerSha256,files.CodecDll,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24);
        double prepareMs=0,selectedMs=0,replenishMs=0;int started=0,reused=0;
        try
        {
            var exact=new Dictionary<int,Task>();
            bool Prepare(int id,int mode,out Task? task){var result=sound.PrepareBattleMusicCandidate(id,mode,out task);if(result&&task!=null)exact[id]=task;return result;}
            var owner=new Sys4CanonicalLoopMusicPreparation(Prepare,sound.Streams.IsPendingOrUnclaimed,60000);
            var watch=Stopwatch.StartNew();owner.PrepareIds(ids);prepareMs=watch.Elapsed.TotalMilliseconds;owner.PrepareScript(overlap);
            Check(owner.Started==3&&owner.Reused==2&&sound.Streams.Readiness()==(3,3,3,0),"real overlap reuses three completed unclaimed candidates");
            watch.Restart();Check(sound.PrepareSelectedBattleMusic(32,1,out var selected,out var wasReused)&&wasReused&&ReferenceEquals(selected,exact[32]),"selected BTL path gets exact cached candidate task");selected!.GetAwaiter().GetResult();selectedMs=watch.Elapsed.TotalMilliseconds;
            sound.Pcm.Start(32,1);Check(sound.Streams.Adopted==1&&sound.Streams.Rebuilt==0&&!sound.Streams.IsPendingOrUnclaimed(selected),"actual muted start claims prepared source without rebuild");
            watch.Restart();owner.PrepareIds(new[]{32});replenishMs=watch.Elapsed.TotalMilliseconds;
            Check(owner.Started==4&&!ReferenceEquals(selected,exact[32])&&sound.Streams.Readiness()==(4,4,3,0),"claimed task replenished once, other unclaimed candidates retained");
            Check(sound.PrepareSelectedBattleMusic(32,1,out var next,out wasReused)&&wasReused&&ReferenceEquals(next,exact[32]),"next selected task uses replenished owner");
            Check(sound.Bank.DiagnosticMute&&sound.Bank.WorkerFailure==null&&sound.Diagnostics.Count==0,"existing muted notification owner healthy");
            started=owner.Started;reused=owner.Reused;sound.Pcm.Stop();
        }
        finally{sound.Dispose();}
        Check(sound.Streams.RetirementCompleted&&sound.Workers.RetirementCompleted&&!sound.Bank.WorkerAlive&&sound.Bank.Device408==IntPtr.Zero,"all prepared and adopted work joined before bank/window retirement");
        File.WriteAllText(Path.Combine(output,"battle-music603.json"),JsonSerializer.Serialize(new{status="PASS",checks,fieldSha,ids,started,reused,prepareMs,selectedMs,replenishMs,
            scope="Pure overlap/fault/fallback coordinator plus actual guarded FIELD alternatives, exact Sound candidate task selection, muted adoption/replenishment/joined retirement. Shared bootstrap call site source-reviewed only; no VM/gameplay-frame/fullroute/native/audible acceptance or599cost attribution."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} shared candidate/loop music checks");
    }
}
