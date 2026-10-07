using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Vfs;

static class NativeControlBridgeProof
{
    public static async Task Run(string root,string fixture,string executable,string output)
    {
        using var document=JsonDocument.Parse(File.ReadAllText(fixture));var entry=document.RootElement.GetProperty("movieEntry");
        var resource=entry.GetProperty("resource").GetInt32();var surface=entry.GetProperty("surface").GetInt32();
        var width=entry.GetProperty("texture").GetProperty("Width").GetInt32();var height=entry.GetProperty("texture").GetProperty("Height").GetInt32();
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game","Original Game"),Path.Combine(root,"Ported Game","Mods"),Path.Combine(root,"Ported Game","Remaster"));
        var source=vfs.ResolveNumeric(resource);var bytes=source.ReadAllBytes();var hash=Convert.ToHexString(SHA256.HashData(bytes));
        var key=new Sys4PreparedMovieFrames.Identity(source.Provenance,hash,resource,surface,1,width,height);
        var bridge=await Sys4NativeMovieBridgeProbe.PrepareAsync(executable,key,bytes,CancellationToken.None,true);
        var pixels=new byte[width*height*4];var results=new List<object>();
        string Digest()=>Convert.ToHexString(SHA256.HashData(pixels));
        async Task Frames(long pass,bool start)
        {
            var watch=Stopwatch.StartNew();while(!bridge.CopyPlaybackPass(key,pass,pixels,true,out _,out _)&&watch.ElapsedMilliseconds<5000)await Task.Delay(1);
            if(!bridge.CopyPlaybackPass(key,pass,pixels,true,out _,out var firstTicks))throw new Exception("Pass readiness missing");
            var first=Digest();if(pass==1&&first!="29B1CC6FFDB3C7551DDCAA4938E9EE59F54CFF7F6D9CC5B3B10D9F74476C091B")throw new Exception("First native oracle differs");
            if(start){var reply=await bridge.ControlAsync(key,3);if(reply.Hresult<0)throw new Exception("Pass start failed");}
            var hashes=new HashSet<string>();long last=-1;watch.Restart();
            while(watch.ElapsedMilliseconds<5000){if(bridge.CopyPlaybackPass(key,pass,pixels,false,out var seq,out _)&&seq!=last){hashes.Add(Digest());last=seq;}
                if(bridge.Snapshot().Phase==4)break;await Task.Delay(1);}
            var query=await bridge.ControlAsync(key,0);
            if(query.PlaybackPass!=pass||query.Current<query.Stop||query.Stop!=.9970056||hashes.Count<2)throw new Exception("Pass EOF/pictures incomplete");
            if(!bridge.CopyFirstRenderedPass(key,pass,pixels))throw new Exception("Pass first callback missing");
            var firstRendered=Digest();
            results.Add(new{pass,first,firstRendered,prerollMatchesFirstRendered=first==firstRendered,firstTicks,changing=hashes.Count,current=query.Current,stop=query.Stop});
        }
        try
        {
            var query=await bridge.ControlAsync(key,0);if(query.Current!=0||query.Stop!=.9970056)throw new Exception("Fresh prepared query differs");
            await Frames(1,true);
            var preparation=bridge.ControlAsync(key,7,250);var pass=bridge.PlaybackPass;
            if(pass!=2||bridge.CopyPlaybackPass(key,1,pixels,true,out _,out _))throw new Exception("Old pass survives reposition submit");
            var seek=await preparation;if(seek.Hresult<0||seek.Current!=.25||seek.PlaybackPass!=2)throw new Exception("Prepared seek reply differs");
            var rate=await bridge.ControlAsync(key,2,200);if(rate.Hresult<0||rate.Rate!=2)throw new Exception("Rate reply differs");
            var rejected=await bridge.ControlAsync(key,2,0);if(rejected.Hresult>=0||rejected.Rate!=2)throw new Exception("Rejected rate changed backend");
            await bridge.ControlAsync(key,2,100);await Frames(2,true);
            var restart=bridge.ControlAsync(key,5);if(bridge.PlaybackPass!=3||bridge.CopyPlaybackPass(key,2,pixels,false,out _,out _))throw new Exception("Old pass survives restart submit");
            var loop=await restart;if(loop.Hresult<0||loop.PlaybackPass!=3)throw new Exception("Loop reply differs");await Frames(3,false);
            File.WriteAllText(Path.Combine(output,"control-bridge.json"),JsonSerializer.Serialize(new{status="PASS",passes=results,oldPasses="rejected",rateFailure="preserves-actual"},new JsonSerializerOptions{WriteIndented=true}));
        }
        finally{await bridge.RetireAsync();}
        var cancelling=await Sys4NativeMovieBridgeProbe.PrepareAsync(executable,key,bytes,CancellationToken.None,true);
        var pending=cancelling.ControlAsync(key,7,250);var retirement=cancelling.RetireAsync();
        if(cancelling.CopyPlaybackPass(key,cancelling.PlaybackPass,pixels,true,out _,out _))throw new Exception("Retiring control pass published");
        var cancelled=false;try{await pending;}catch(TaskCanceledException){cancelled=true;}
        await retirement;if(!cancelled||cancelling.Snapshot().RunCalls!=0)throw new Exception("Pending pass cancellation differs");
        File.WriteAllText(Path.Combine(output,"control-cancellation.json"),JsonSerializer.Serialize(new{status="PASS",pendingReply="cancelled",publication="disabled",runCalls=0,retirement="joined"}));
    }
}
