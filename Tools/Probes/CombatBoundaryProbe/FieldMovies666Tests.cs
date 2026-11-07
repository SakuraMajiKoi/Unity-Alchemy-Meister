using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 666 per-source native bridge preparation of the FIELD map-effect movies (Sys4CanonicalFieldMovies plan) with the deployed development helper,
// sequential and owned (each bridge retired). Records time to first frame or the failure per source. No pixels are viewed or written.
internal static class FieldMovies666Tests
{
    internal static void Run(string root,string output,bool keepAlive=false)
    {
        Directory.CreateDirectory(output);
        var helper=Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32Movie657/movie_graph_probe.exe");
        if(!File.Exists(helper))throw new Exception("FieldMovies666: development movie helper missing");
        var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(plain).Guard(plain);
        var scripts=new Dictionary<int,Sys4ResolvedScript>();
        foreach(var id in new[]{17735,17684}){var e=vfs.ResolveNumeric(id);scripts[id]=new Sys4ResolvedScript(id,e.LogicalId,Sys4ScriptParser.Parse(e.ReadAllBytes()));}
        var plan=Sys4CanonicalFieldMovies.Inspect(scripts);
        var rows=new List<object>();long epoch=0;var failures=0;var alive=new List<Sys4NativeMovieBridgeProbe>();
        foreach(var source in (keepAlive?plan.Sources.Concat(plan.Sources):plan.Sources))
        {
            var entry=vfs.ResolveNumeric(source.ResourceId);var bytes=entry.ReadAllBytes();
            var sha=Convert.ToHexString(SHA256.HashData(bytes));
            var key=new Sys4PreparedMovieFrames.Identity(entry.LogicalId,sha,source.ResourceId,0,++epoch,source.Width,source.Height);
            var watch=Stopwatch.StartNew();string status;
            try
            {
                var bridge=Sys4NativeMovieBridgeProbe.PrepareRuntimeAsync(helper,key,bytes,CancellationToken.None).GetAwaiter().GetResult();
                status="ready";if(keepAlive)alive.Add(bridge);else bridge.RetireAsync().GetAwaiter().GetResult();
            }
            catch(Exception e){status="FAIL "+e.GetBaseException().GetType().Name+": "+e.GetBaseException().Message;failures++;}
            rows.Add(new{id=source.ResourceId,logical=entry.LogicalId,bytes=bytes.Length,ms=Math.Round(watch.Elapsed.TotalMilliseconds),status});
            Console.WriteLine(source.ResourceId+" "+entry.LogicalId+" "+bytes.Length+" "+Math.Round(watch.Elapsed.TotalMilliseconds)+"ms "+status);
        }
        double idleCpuMs=-1;int helpers=0;
        if(keepAlive)
        {
            TimeSpan Cpu(){var t=TimeSpan.Zero;helpers=0;foreach(var p in Process.GetProcessesByName("movie_graph_probe"))try{t+=p.TotalProcessorTime;helpers++;}catch(InvalidOperationException){}return t;}
            var before=Cpu();Thread.Sleep(10000);idleCpuMs=(Cpu()-before).TotalMilliseconds;
            Console.WriteLine("idle helpers="+helpers+" cpuMsOver10s="+Math.Round(idleCpuMs));
        }
        foreach(var b in alive)b.RetireAsync().GetAwaiter().GetResult();
        File.WriteAllText(Path.Combine(output,keepAlive?"field-movies666-alive.json":"field-movies666.json"),JsonSerializer.Serialize(new{status=failures==0?"PASS":"FAIL",failures,idleHelpers=helpers,idleCpuMsOver10s=idleCpuMs,rows,scope="Sequential first-frame bridge preparation per FIELD movie source with the development helper; no Unity, publication or playback."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine((failures==0?"PASS":"FAIL")+" "+plan.Sources.Count+" FIELD movie sources, failures="+failures);
    }
}
