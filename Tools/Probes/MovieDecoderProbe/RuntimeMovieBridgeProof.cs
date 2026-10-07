using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Vfs;

internal static class RuntimeMovieBridgeProof
{
    internal static async Task Run(string workspace,string executable,string destination)
    {
        var root=Path.GetFullPath(workspace);var output=Path.GetFullPath(destination);
        if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new ArgumentException("Output outside workspace");
        Directory.CreateDirectory(output);
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        using var catalog=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3b/VerifiedAnimation/animation-candidates.json")));
        var resources=catalog.RootElement.GetProperty("rows").EnumerateArray().SelectMany(r=>r.GetProperty("resources").EnumerateArray()).Where(r=>r.TryGetProperty("name",out _)).GroupBy(r=>r.GetProperty("resource").GetInt32()).Select(g=>g.First()).ToArray();
        var records=new List<object>();long generation=1;
        foreach(var resource in resources)
        {
            var id=resource.GetProperty("resource").GetInt32();var entry=vfs.ResolveNumeric(id);var bytes=entry.ReadAllBytes();
            var hash=Convert.ToHexString(SHA256.HashData(bytes));
            if(hash!=resource.GetProperty("sha256").GetString())throw new InvalidDataException("Catalog source identity changed");
            File.WriteAllBytes(Path.Combine(output,entry.LogicalId),bytes);
            foreach(var system in new[]{false,true})
            {
                using var cancellation=new CancellationTokenSource(TimeSpan.FromSeconds(12));
                var key=new Sys4PreparedMovieFrames.Identity(entry.SourcePath,hash,id,43,generation++,304,304);
                var watch=Stopwatch.StartNew();
                var bridge=await Sys4NativeMovieBridgeProbe.PrepareRuntimeAsync(executable,key,bytes,cancellation.Token,system);
                var prepareMs=watch.Elapsed.TotalMilliseconds;
                try
                {
                    var pixels=new byte[304*304*4];
                    if(!bridge.CopyPreroll(key,pixels,out var preroll))throw new InvalidOperationException("Generic preroll unavailable");
                    var first=Convert.ToHexString(SHA256.HashData(pixels));
                    File.WriteAllBytes(Path.Combine(output,$"{id}-{system}-first.rgba"),pixels);
                    var query=await bridge.ControlAsync(key,0);
                    if(query.Hresult<0||query.Stop<=0||bridge.Snapshot().RunCalls!=0)throw new InvalidOperationException("Prepared duration/start contract failed");
                    if(id==13419&&system)for(var n=0;n<140;n++)await bridge.ControlAsync(key,0);
                    var gain=await bridge.ControlAsync(key,11,-10000);
                    if(gain.Hresult<0||gain.AttenuationAfter!=-10000)throw new InvalidOperationException("Runtime mute readback failed");
                    var run=await bridge.ControlAsync(key,3);
                    if(run.Hresult<0||run.Stop!=query.Stop)throw new InvalidOperationException("Runtime Run/duration failed");
                    var began=Stopwatch.StartNew();
                    while(bridge.Snapshot().Phase!=4&&began.ElapsedMilliseconds<4000)await Task.Delay(1,cancellation.Token);
                    var end=await bridge.ControlAsync(key,0);var state=bridge.Snapshot();
                    if(state.Phase!=4||end.Current<end.Stop||end.Stop!=query.Stop||state.Callbacks<2)throw new InvalidOperationException("Generic EOF/frame contract failed");
                    bridge.CopyLatest(key,pixels,out var sequence,out var ticks);
                    records.Add(new{id,name=entry.LogicalId,hash,systemClock=system,prepareMs,first,preroll,query.Current,query.Stop,runMs=run.WorkerMilliseconds,eofMs=began.Elapsed.TotalMilliseconds,state.Callbacks,sequence,ticks});
                }
                finally { await bridge.RetireAsync(); }
            }
        }
        // Invalid generic source exercises graph failure with a live blocking
        // stdin reader. The owned process must cancel/join rather than hang.
        var invalid=new byte[]{0,0,1,0xBA};
        var invalidKey=new Sys4PreparedMovieFrames.Identity("synthetic-invalid-mpeg",
            Convert.ToHexString(SHA256.HashData(invalid)),0,43,generation++,304,304);
        var failureWatch=Stopwatch.StartNew();var rejected=false;
        using(var failureCancellation=new CancellationTokenSource(TimeSpan.FromSeconds(12)))
            try
            {
                var unexpected=await Sys4NativeMovieBridgeProbe.PrepareRuntimeAsync(executable,invalidKey,invalid,failureCancellation.Token);
                await unexpected.RetireAsync();
            }
            catch(Exception error)when(error is InvalidOperationException or TimeoutException or OperationCanceledException)
            {rejected=true;}
        if(!rejected||failureWatch.ElapsedMilliseconds>=10000)
            throw new InvalidOperationException("Invalid source failed to retire within owned preparation deadline.");
        File.WriteAllText(Path.Combine(output,"invalid-source-retirement.txt"),$"PASS\nwall_ms={failureWatch.Elapsed.TotalMilliseconds:0.###}\n");
        File.WriteAllText(Path.Combine(output,"runtime-bridge.json"),JsonSerializer.Serialize(records,new JsonSerializerOptions{WriteIndented=true}));
        File.WriteAllText(Path.Combine(output,"result.txt"),"PASS: six immutable VFS sources; default/system clocks; fresh duration, preroll, runtime gain, Run, callbacks, EOF, retirement; >128 correlated query replies consumed. Production clock adoption remains unproved.");
        Console.WriteLine("PASS: generic runtime transport six sources, duration/gain/frame/EOF/retirement and reply consumption.");
    }
}
