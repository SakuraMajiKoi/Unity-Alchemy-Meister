using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Vfs;

static class NativeBridgeProof
{
    public static async Task Run(string root,string fixture,string executable,string output)
    {
        Directory.CreateDirectory(output);
        using var document=JsonDocument.Parse(File.ReadAllText(fixture));var entry=document.RootElement.GetProperty("movieEntry");
        var resource=entry.GetProperty("resource").GetInt32();var surface=entry.GetProperty("surface").GetInt32();
        var width=entry.GetProperty("texture").GetProperty("Width").GetInt32();var height=entry.GetProperty("texture").GetProperty("Height").GetInt32();
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game","Original Game"),Path.Combine(root,"Ported Game","Mods"),Path.Combine(root,"Ported Game","Remaster"));var source=vfs.ResolveNumeric(resource);var bytes=source.ReadAllBytes();
        var digest=Convert.ToHexString(SHA256.HashData(bytes));
        if(digest!=entry.GetProperty("asset").GetProperty("sha256").GetString())throw new Exception("Source differs.");
        var results=new List<object>();
        foreach(var cancel in new[]{false,true})
        {
            var key=new Sys4PreparedMovieFrames.Identity(source.Provenance,digest,resource,surface,1,width,height);
            var stale=new Sys4PreparedMovieFrames.Identity(source.Provenance,digest,resource,surface,2,width,height);
            var watch=Stopwatch.StartNew();var bridge=await Sys4NativeMovieBridgeProbe.PrepareAsync(executable,key,bytes,CancellationToken.None);
            var preparationMs=watch.Elapsed.TotalMilliseconds;var pixels=new byte[width*height*4];
            if(!bridge.CopyPreroll(key,pixels,out var prerollTicks))throw new Exception("No prepared pixels.");
            var first=Convert.ToHexString(SHA256.HashData(pixels));
            if(first!="29B1CC6FFDB3C7551DDCAA4938E9EE59F54CFF7F6D9CC5B3B10D9F74476C091B")throw new Exception("Native x86 first oracle differs.");
            pixels[0]^=255;bridge.CopyPreroll(key,pixels,out _);
            if(Convert.ToHexString(SHA256.HashData(pixels))!=first)throw new Exception("Caller mutation escaped.");
            var staleRejected=false;try{bridge.CopyPreroll(stale,pixels,out _);}catch(InvalidOperationException){staleRejected=true;}
            if(!staleRejected)throw new Exception("Stale generation accepted.");
            var frames=new List<object>();long last=-1;double startMs=0;var doubleStartRejected=false;
            if(!cancel)
            {
                watch.Restart();bridge.Start(key);startMs=watch.Elapsed.TotalMilliseconds;
                try{bridge.Start(key);}catch(InvalidOperationException){doubleStartRejected=true;}
                if(!doubleStartRejected)throw new Exception("Duplicate start accepted.");
                watch.Restart();
                while(watch.ElapsedMilliseconds<5000)
                {
                    if(bridge.CopyLatest(key,pixels,out var sequence,out var ticks)&&sequence!=last)
                    {
                        var hash=Convert.ToHexString(SHA256.HashData(pixels));
                        if(sequence==0&&hash!=first)throw new Exception("First live callback differs from preroll.");
                        frames.Add(new{sequence,ticks,sha256=hash});last=sequence;
                    }
                    if(bridge.Snapshot().Phase==4)break;await Task.Delay(1);
                }
                var state=bridge.Snapshot();
                if(state.Phase!=4||state.ClockQueries<=0||state.Current<state.Stop||state.Stop!=.9970056||frames.Count<2)throw new Exception("Live callbacks/native EOF incomplete.");
            }
            var retirement=bridge.RetireAsync();
            if(bridge.CopyPreroll(key,pixels,out _))throw new Exception("Retiring owner published.");
            await retirement;var end=bridge.Snapshot();
            if(end.RunCalls!=(cancel?0:1))throw new Exception("Retirement Run count differs.");
            results.Add(new{cancel,preparationMs,startMs,prerollTicks,first,staleRejected,doubleStartRejected,frames,runCalls=end.RunCalls,current=end.Current,stop=end.Stop,clockQueries=end.ClockQueries});
        }
        {
            var key=new Sys4PreparedMovieFrames.Identity(source.Provenance,digest,resource,surface,3,width,height);
            var bridge=await Sys4NativeMovieBridgeProbe.PrepareAsync(executable,key,bytes,CancellationToken.None);
            bridge.Start(key);var watch=Stopwatch.StartNew();
            while(bridge.Snapshot().Phase!=2&&watch.ElapsedMilliseconds<5000)await Task.Delay(1);
            if(bridge.Snapshot().Phase!=2)throw new Exception("Starting-phase cancellation not reached.");
            watch.Restart();var retirement=bridge.RetireAsync();var submitMs=watch.Elapsed.TotalMilliseconds;
            var pixels=new byte[width*height*4];
            if(bridge.CopyLatest(key,pixels,out _,out _)||bridge.CopyPreroll(key,pixels,out _))throw new Exception("Cancelled starting owner publishes.");
            await retirement;
            if(bridge.Snapshot().RunCalls!=1)throw new Exception("Starting cancellation Run count differs.");
            results.Add(new{cancelDuringRun=true,submitMs,retired=true,publicationDisabled=true});
        }
        File.WriteAllText(Path.Combine(output,"bridge.json"),JsonSerializer.Serialize(results,new JsonSerializerOptions{WriteIndented=true}));
        File.WriteAllText(Path.Combine(output,"result.txt"),"PASS: live x86 preroll/callback pixels, native EOF, generation rejection, cancellation and joined retirement.\n");
        Console.WriteLine(File.ReadAllText(Path.Combine(output,"result.txt")));
    }
}
