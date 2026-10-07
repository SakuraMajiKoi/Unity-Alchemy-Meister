using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Vfs;

internal static class MovieReadinessTimingProof
{
    public static async Task Run(string root,string fixture,string executable,string output)
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(fixture));var e=doc.RootElement.GetProperty("movieEntry");
        var resource=e.GetProperty("resource").GetInt32();var surface=e.GetProperty("surface").GetInt32();
        var width=e.GetProperty("texture").GetProperty("Width").GetInt32();var height=e.GetProperty("texture").GetProperty("Height").GetInt32();
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game","Original Game"),Path.Combine(root,"Ported Game","Mods"),Path.Combine(root,"Ported Game","Remaster"));
        var source=vfs.ResolveNumeric(resource);var bytes=source.ReadAllBytes();var hash=Convert.ToHexString(SHA256.HashData(bytes));
        var key=new Sys4PreparedMovieFrames.Identity(source.Provenance,hash,resource,surface,1,width,height);
        var checks=0;void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException(name);}
        Check(hash==Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,"Unapproved readiness fixture");
        var trials=new List<object>();var workerTimes=new List<double>();
        for(var process=0;process<2;process++)
        {
            var watch=Stopwatch.StartNew();
            var bridge=await Sys4NativeMovieBridgeProbe.PrepareAsync(executable,key,bytes,CancellationToken.None,true);
            var prepareMs=watch.Elapsed.TotalMilliseconds;
            try
            {
                Check(bridge.Snapshot().RunCalls==0,"Preparation secretly ran graph");
                for(var epoch=0;epoch<3;epoch++)
                {
                    if(epoch>0)
                    {
                        var oldPass=bridge.PlaybackPass;watch.Restart();
                        var reposition=bridge.ControlAsync(key,7,0);var scratch=new byte[width*height*4];
                        Check(!bridge.CopyPlaybackPass(key,oldPass,scratch,true,out _,out _),"Old pass survived readiness renewal");
                        var prepared=await reposition;
                        File.WriteAllText(Path.Combine(output,$"reprepare-{process}-{epoch}.json"),JsonSerializer.Serialize(new{prepared.Hresult,prepared.Current,prepared.Stop,prepared.Rate,prepared.PlaybackPass,prepared.WorkerMilliseconds},new JsonSerializerOptions{WriteIndented=true}));
                        // Pause may return S_FALSE while transition completes;
                        // accept SUCCEEDED and separately require actual preroll.
                        Check(prepared.Hresult>=0&&prepared.Current==0&&prepared.Stop==.9970056,"Same-graph research reprepare changed clock");
                    }
                    var pass=bridge.PlaybackPass;var pixels=new byte[width*height*4];watch.Restart();
                    while(!bridge.CopyPlaybackPass(key,pass,pixels,true,out _,out _)&&watch.ElapsedMilliseconds<5000)await Task.Delay(1);
                    Check(bridge.CopyPlaybackPass(key,pass,pixels,true,out _,out _),"Readiness first frame missing");
                    var first=Convert.ToHexString(SHA256.HashData(pixels));
                    Check(first=="29B1CC6FFDB3C7551DDCAA4938E9EE59F54CFF7F6D9CC5B3B10D9F74476C091B","Reprepared zero first frame differs");
                    var q=await bridge.ControlAsync(key,0);
                    Check(q.Current==0&&q.Stop==.9970056&&q.PlaybackPass==pass,"Prepared metadata differs");
                    var before=await bridge.ControlAsync(key,9);Check(before.AttenuationAfter==-10000,"Readiness unmuted graph");
                    watch.Restart();var task=bridge.ControlAsync(key,3);var submitMs=watch.Elapsed.TotalMilliseconds;
                    var run=await task;var ackMs=watch.Elapsed.TotalMilliseconds;workerTimes.Add(run.WorkerMilliseconds);
                    Check(run.Hresult==0&&run.PlaybackPass==pass,"Run reply differs");
                    var stop=await bridge.ControlAsync(key,4);var muted=await bridge.ControlAsync(key,9);
                    Check(stop.Hresult==0&&muted.AttenuationAfter==-10000,"Stop/restart changed silence");
                    trials.Add(new{process,epoch,pass,kind=epoch==0?"fresh-process-graph":"same-graph-Stop-Seek-Pause-research",prepareMs=epoch==0?(double?)prepareMs:null,submitMs,ackMs,workerMs=run.WorkerMilliseconds,first,stopSeconds=q.Stop});
                }
                // Snapshot counters are asynchronous diagnostics, not fresh
                // completed control replies. Correlated Run replies above own proof.
            }
            finally{await bridge.RetireAsync();}
        }
        var cancel=await Sys4NativeMovieBridgeProbe.PrepareAsync(executable,key,bytes,CancellationToken.None,true);
        var pending=cancel.ControlAsync(key,7,0);var activePass=cancel.PlaybackPass;var retirement=cancel.RetireAsync();
        Check(!cancel.CopyPlaybackPass(key,activePass,new byte[width*height*4],true,out _,out _),"Canceled preparation published");
        var canceled=false;try{await pending;}catch(TaskCanceledException){canceled=true;}
        await retirement;Check(canceled&&cancel.Snapshot().RunCalls==0,"Readiness cancellation ran graph or lost joined cleanup");
        File.WriteAllText(Path.Combine(output,"movie-readiness-timing.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="approved-muted-worker:fresh-process-and-diagnostic-same-graph:not-native-reload:not-OS-cache-cold",trials,workerOver16ms=workerTimes.Count(t=>t>16),activationBudgetPassed=workerTimes.All(t=>t<=16),cancellation="publication-disabled:reply-canceled:zero-Run:joined"},new JsonSerializerOptions{WriteIndented=true}));
        File.WriteAllText(Path.Combine(output,"result.txt"),"PASS: readiness ordering, exact stopped pixels/metadata, muted trials and cancellation; activation budget reported separately.");
    }
}
