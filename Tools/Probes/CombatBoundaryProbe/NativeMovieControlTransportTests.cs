using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;

internal static class NativeMovieControlTransportTests
{
    internal static async Task RunAsync(string root,string executable,string output)
    {
        var checks=0;var summaries=new List<object>();
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native movie control transport: "+name);}
        var media=Path.Combine(root,"Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg");
        var bytes=File.ReadAllBytes(media);var hash=Convert.ToHexString(SHA256.HashData(bytes));
        Check(hash==Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,"approved immutable MPEG identity");
        using var metadata=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"Tools/Artifacts/CombatC2e/DecoderVerified/decoder.json")));
        var width=metadata.RootElement.GetProperty("metadata").GetProperty("Width").GetInt32();
        var height=metadata.RootElement.GetProperty("metadata").GetProperty("Height").GetInt32();
        foreach(var runtime in new[]{false,true})
        {
            var key=new Sys4PreparedMovieFrames.Identity("approved native-control fixture",hash,13419,43,runtime?2:1,width,height);
            using var cancellation=new CancellationTokenSource(TimeSpan.FromSeconds(20));
            Sys4NativeMovieBridgeProbe? bridge=null;
            try
            {
                bridge=runtime?await Sys4NativeMovieBridgeProbe.PrepareRuntimeAsync(executable,key,bytes,cancellation.Token):
                    await Sys4NativeMovieBridgeProbe.PrepareAsync(executable,key,bytes,cancellation.Token,true);
                var initialPass=bridge.PlaybackPass;
                var stop=await bridge.QueryNativeStopSecondsAsync(key);
                Check(stop==0.9970056,"fresh native StopTime differs from decoder duration estimate");
                var seek=await bridge.SeekNativeSecondsAsync(key,0.250123456789);
                Check(seek.Hresult>=0,"native fractional seek accepted");
                Check(runtime ? seek.Timing!=null&&seek.Timing.RunMilliseconds==null&&seek.Timing.PostCurrentMilliseconds==null : seek.Timing==null,
                    "KMB5 unexecuted calls absent; legacy timing remains unknown");
                var query=await bridge.ControlAsync(key,0);
                Check(Math.Abs(query.Current-0.250123456789)<=1.00001e-7,"double payload preserved through binary transport to native100ns position");
                Check(runtime ? query.Timing!=null&&query.Timing.RunMilliseconds==null&&query.Timing.PostCurrentMilliseconds.HasValue&&query.Timing.PostStopMilliseconds.HasValue&&query.Timing.PostRateMilliseconds.HasValue : query.Timing==null,
                    "KMB5 completed query split and legacy unknownness");
                var negative=await bridge.SeekNativeSecondsAsync(key,-0.001);
                Check(negative.Hresult==unchecked((int)0x80070057),"negative native seek HRESULT preserved without clamp or transport fault");
                var fresh=await bridge.QueryNativeStopSecondsAsync(key);
                Check((await bridge.SeekNativeSecondsAsync(key,fresh-0.001)).Hresult>=0,"exact native stop-minus0.001 seek accepted");
                query=await bridge.ControlAsync(key,0);
                Check(Math.Abs(query.Current-(fresh-0.001))<=1.00001e-7,"effect position is actual native query, not host duration fabrication");
                var firstRun=await bridge.RunNativeAsync(key,4);
                Check(firstRun.Hresult>=0&&(await bridge.RunNativeAsync(key,6)).Hresult>=0,
                    "retained graph accepts repeated native Run without Stop/Seek/Pause replacement");
                Check(runtime ? firstRun.Timing!=null&&firstRun.Timing.RunMilliseconds.HasValue&&firstRun.Timing.MuteMilliseconds.HasValue&&firstRun.Timing.PostCurrentMilliseconds==null&&firstRun.Timing.PostStopMilliseconds==null&&firstRun.Timing.PostRateMilliseconds==null : firstRun.Timing==null,
                    "KMB5 native Run split excludes unexecuted postqueries; legacy unknown");
                var gain=await bridge.ControlAsync(key,9);
                Check(gain.Hresult>=0&&gain.AttenuationAfter==-10000&&!gain.AudioAttempted,"audio-query packet retains muted ordinary graph");
                Check(runtime ? gain.Timing!=null&&gain.Timing.PostCurrentMilliseconds.HasValue : gain.Timing==null,"timing/audio payload alignment across KMB4 and KMB5");
                if(runtime)
                {
                    gain=await bridge.ControlAsync(key,11,-10000);
                    Check(gain.Hresult>=0&&gain.AudioAttempted&&gain.AttenuationAfter==-10000&&gain.Timing!=null&&gain.Timing.RunMilliseconds==null&&gain.Timing.PostRateMilliseconds.HasValue,
                        "runtime gain stays muted with aligned split telemetry");
                }
                Check(bridge.PlaybackPass==initialPass,"native commands do not invent playback-pass/source epochs");
                var rejected=false;
                try{await bridge.ControlAsync(key,3);}catch(InvalidOperationException){rejected=true;}
                Check(rejected,"legacy prepared-start guard remains unchanged");
                var stale=new Sys4PreparedMovieFrames.Identity(key.SourceIdentity,hash,13419,43,key.SurfaceGeneration+1,width,height);
                rejected=false;try{await bridge.SeekNativeSecondsAsync(stale,0);}catch(InvalidOperationException){rejected=true;}
                Check(rejected,"stale generation rejects before native transport write");
                summaries.Add(new{runtime,stop,fractionalPosition=.250123456789,effectPosition=query.Current,negativeHresult=negative.Hresult,playbackPass=initialPass});
            }
            finally
            {
                if(bridge!=null){await bridge.RetireAsync();Check(bridge.Snapshot().RunCalls==2,"joined retirement proves exactly two native Run calls");}
            }
        }
        // A playing graph's native NewSegment owns timestamp rewinds. Sequence
        // and source/pass epochs remain ordered; do not relax all PTS checks.
        var liveKey=new Sys4PreparedMovieFrames.Identity("approved live-seek fixture",hash,13419,43,3,width,height);
        Sys4NativeMovieBridgeProbe? live=null;
        try
        {
            using var cancellation=new CancellationTokenSource(TimeSpan.FromSeconds(20));
            live=await Sys4NativeMovieBridgeProbe.PrepareRuntimeAsync(executable,liveKey,bytes,cancellation.Token);
            Check((await live.RunNativeAsync(liveKey,4)).Hresult>=0,"native live Run accepted");
            var deadline=System.Diagnostics.Stopwatch.StartNew();
            while(live.Snapshot().Callbacks<3){if(deadline.ElapsedMilliseconds>5000)throw new TimeoutException("Native playing callbacks missing");await Task.Delay(1);}
            var beforeSegment=live.LatestNativeSegmentEpoch;var beforeCallbacks=live.Snapshot().Callbacks;var beforePass=live.PlaybackPass;
            Check((await live.SeekNativeSecondsAsync(liveKey,0.05)).Hresult>=0,"playing backward seek accepted without Stop/Pause");
            deadline.Restart();
            while(live.LatestNativeSegmentEpoch<=beforeSegment||live.Snapshot().Callbacks<=beforeCallbacks)
            {if(deadline.ElapsedMilliseconds>5000)throw new TimeoutException("Native NewSegment callback missing");await Task.Delay(1);}
            Check(live.PlaybackPass==beforePass&&live.LatestNativeSegmentEpoch>beforeSegment,
                "actual native NewSegment admits timestamp rewind without inventing source/playback pass");
        }
        finally{if(live!=null){await live.RetireAsync();Check(live.Snapshot().RunCalls==1,"live-seek retirement joins one actual Run");}}
        Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(media)))==hash,"original media unchanged");
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,workerSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(executable))),summaries,
            scope="actual retained KMB4 controls and KMB5 runtime timing/audio/NewSegment transport; native command order retained; muted ordinary graph only; no game/native timing acceptance",
            productionActivated=false,nativeVisualParity=false
        },new JsonSerializerOptions{WriteIndented=true}));
        File.WriteAllText(Path.Combine(output,"result.txt"),$"PASS: {checks} actual managed/native transport checks; protected approved source unchanged.\n");
        Console.WriteLine(File.ReadAllText(Path.Combine(output,"result.txt")));
    }
}
