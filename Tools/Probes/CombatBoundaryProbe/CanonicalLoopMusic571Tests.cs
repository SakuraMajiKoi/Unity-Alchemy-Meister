using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CanonicalLoopMusic571Tests
{
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool yes,string name){checks++;if(!yes)throw new InvalidOperationException("LoopMusic571: "+name);}
        var bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(0x20,4),0x1c);
        var header=Sys4Header.Parse(bytes);
        Sys4Instruction I(int n,uint op,params Sys4Argument[] args)=>new(n,op,"owned fixture",args);
        var literal=new Sys4Script(header,new[]{I(60,0xb7,new Sys4Argument(0,5)),I(72,0xbf,new Sys4Argument(0,3)),I(84,0xb7,new Sys4Argument(0,5)),I(96,0xbf,new Sys4Argument(3,14)),I(108,0xb9,new Sys4Argument(0,36)),I(120,0xbf,new Sys4Argument(0,14)),I(132,2)},136);
        Check(Sys4CanonicalLoopMusicPreparation.Collect(literal).SequenceEqual(new[]{5,3,14}),"distinct authored-order literal looping operands only; dynamic and once-only music untouched");
        var pending=new HashSet<Task>();var calls=new List<(int Id,int Mode)>();
        bool Prepare(int id,int mode,out Task? task){calls.Add((id,mode));task=Task.FromResult(id);pending.Add(task);return true;}
        var owner=new Sys4CanonicalLoopMusicPreparation(Prepare,pending.Contains,1000);
        owner.PrepareScript(literal);Check(owner.Started==3&&calls.All(x=>x.Mode==1),"exact loop1 task prepared and joined per literalID");
        owner.PrepareScript(literal);Check(owner.Started==3&&owner.Reused==3,"unclaimed completions reused across closure duplicates");
        pending.Clear();owner.PrepareScript(literal);Check(owner.Started==6,"consumed tasks require fresh preparation at a later reached boundary");
        var fallback=new Sys4CanonicalLoopMusicPreparation((int id,int mode,out Task? task)=>{task=null;return false;},_=>false,1000);
        fallback.PrepareScript(literal);Check(fallback.Ineligible==3&&fallback.Started==0,"ineligible resource leaves native live load fallback available");
        var missing=new Sys4CanonicalLoopMusicPreparation((int id,int mode,out Task? task)=>{task=null;return true;},_=>false,1000);
        var refused=false;try{missing.PrepareScript(literal);}catch(InvalidOperationException){refused=true;}Check(refused,"eligible success without completion owner rejects");
        var faultCalls=0;var failed=new Sys4CanonicalLoopMusicPreparation((int id,int mode,out Task? task)=>{faultCalls++;task=Task.FromException(new InvalidDataException("owned preparation fault"));return true;},_=>false,1000);
        for(var n=0;n<2;n++){refused=false;try{failed.PrepareScript(literal);}catch(Exception e)when(e is AggregateException or InvalidDataException){refused=true;}Check(refused,"original task failure retained");}
        Check(faultCalls==1,"failed preparation never silently retried");
        var never=new TaskCompletionSource<bool>();var timed=new Sys4CanonicalLoopMusicPreparation((int id,int mode,out Task? task)=>{task=never.Task;return true;},_=>true,1);
        refused=false;try{timed.PrepareScript(literal);}catch(TimeoutException){refused=true;}finally{never.SetResult(true);}Check(refused,"owned administrative timeout refuses incomplete readiness");

        var vfs0=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var registry=Sys4CanonicalRegisteredSources.Read(vfs0);var vfs=registry.Guard(vfs0);
        var sc=Sys4ScriptParser.Parse(vfs.ResolveNumeric(Sys4CanonicalColdResources.Sc0000Resource).ReadAllBytes());
        var ids=Sys4CanonicalLoopMusicPreparation.Collect(sc);Check(new[]{5,3,14}.All(ids.Contains),"same admitted SC0000authors the three observed music IDs");
        var deployed=Sys4CanonicalRuntimeFiles.Load(Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32"));
        var starts=new List<object>();int realPrepared,realReused,adopted,rebuilt;
        using(var sound=new Sys4CanonicalSoundHost(vfs,vfs.ReadAllBytes("SYS4INI.BIN"),deployed.CodecWorker,Sys4CanonicalRuntimeFiles.WorkerSha256,deployed.CodecDll,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24))
        {
            var prepared=new Sys4CanonicalLoopMusicPreparation(sound.PrepareMusic,sound.Streams.IsPendingOrUnclaimed,60000);
            prepared.PrepareScript(sc);realPrepared=prepared.Started;
            Check(realPrepared>0&&sound.Streams.Readiness().Failed==0,"real muted Sound joins actual guarded SC0000literal music work");
            prepared.PrepareScript(sc);realReused=prepared.Reused;Check(prepared.Started==realPrepared&&realReused==ids.Length,"second cold closure scan does not duplicate unclaimed tasks");
            foreach(var id in new[]{5,3,14})
            {
                var before=sound.Streams.Adopted;var watch=Stopwatch.StartNew();sound.Pcm.Start(id,1);var ms=watch.Elapsed.TotalMilliseconds;
                Check(sound.Protocol.ReadKnownChannel(11)!=null&&sound.Streams.Adopted==before+1,"exact completed SC0000music transcript adopted by actual native PCM start");
                starts.Add(new{id,milliseconds=ms});
            }
            adopted=sound.Streams.Adopted;rebuilt=sound.Streams.Rebuilt;
            Check(adopted==3&&rebuilt==0&&sound.Bank.WorkerFailure==null&&sound.Diagnostics.Count==0&&sound.Bank.DiagnosticMute,"three real muted starts preserve prepared ownership and healthy notification worker");
            sound.Pcm.Stop();
        }
        File.WriteAllText(Path.Combine(output,"canonical-loop-music571.json"),JsonSerializer.Serialize(new{status="PASS",checks,ids,realPrepared,realReused,adopted,rebuilt,starts,scope="Pure literal/task/dedupe/fallback/failure/deadline contracts plus actual guarded SC0000metadata and deployed shared muted Sound: exact preparation and three loop1PCM transcript adoptions. No VM StepFrame, graphics/Unity, gameplay-frame/native/audio audition/acceptance or full bootstrap rerun."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} loop music preparation checks");
    }
}
