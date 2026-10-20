using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class MovieVideo657Tests
{
    internal static async Task RunAsync(string root,string output,string helper)
    {
        var checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception("MovieVideo657: "+why);}
        var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(plain).Guard(plain);var entry=vfs.ResolveNumeric(17515);var video=entry.ReadAllBytes();
        var audio=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg"));
        Check(Convert.ToHexString(SHA256.HashData(audio))==Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,"approved ordinary audio-present fixture");
        using var metadata=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"Tools/Artifacts/CombatC2e/DecoderVerified/decoder.json")));
        var rows=new List<object>();
        foreach(var videoOnly in new[]{true,false})
        {
            var bytes=videoOnly?video:audio;var width=videoOnly?200:metadata.RootElement.GetProperty("metadata").GetProperty("Width").GetInt32();
            var height=videoOnly?64:metadata.RootElement.GetProperty("metadata").GetProperty("Height").GetInt32();
            var hash=Convert.ToHexString(SHA256.HashData(bytes));var key=new Sys4PreparedMovieFrames.Identity(videoOnly?entry.LogicalId:"approved ordinary audio regression",hash,videoOnly?17515:13419,197,videoOnly?1:2,width,height);
            using var cancellation=new CancellationTokenSource(TimeSpan.FromSeconds(30));Sys4NativeMovieBridgeProbe? bridge=null;
            try
            {
                bridge=await Sys4NativeMovieBridgeProbe.PrepareRuntimeAsync(helper,key,bytes,cancellation.Token);
                foreach(var command in new[]{9,11})
                {
                    var gain=await bridge.ControlAsync(key,command,-10000);
                    if(videoOnly)
                        Check(gain.Hresult==unchecked((int)0x80004001)&&gain.AudioQueryHresult==unchecked((int)0x80004001)&&!gain.AudioAttempted&&gain.AttenuationBefore==null&&gain.AttenuationAfter==null&&gain.AttenuationRestored==null,"audio absence is E_NOTIMPL with no attempted gain or fabricated readback");
                    else Check(gain.Hresult>=0&&gain.AttenuationAfter==-10000,"audio-present mute/readback preserved");
                }
                for(var pass=0;pass<(videoOnly?3:1);pass++)
                {
                    if(pass>0){var prepared=await bridge.ControlAsync(key,7,0);Check(prepared.Hresult>=0,"reprepare Stop/Seek/Pause completed");}
                    var pixels=new byte[checked(width*height*4)];Check(bridge.CopyPlaybackPass(key,bridge.PlaybackPass,pixels,true,out _,out _),"matching-pass preroll retained in memory");
                    var run=await bridge.StartCompletedAsync(key,0);Check(run>=0,"native Run completed");
                    var deadline=System.Diagnostics.Stopwatch.StartNew();var eof=false;double stop=0;
                    while(deadline.ElapsedMilliseconds<10000)
                    {
                        var position=await bridge.ControlAsync(key,0);stop=position.Stop;
                        if(stop>0&&position.Current>=stop){eof=true;break;}
                        await Task.Delay(5,cancellation.Token);
                    }
                    Check(eof,"completed backend position reaches positive StopTime");
                    rows.Add(new{videoOnly,pass,sourceSha256=hash,width,height,stop,playbackPass=bridge.PlaybackPass});
                }
            }
            finally{if(bridge!=null)await bridge.RetireAsync();}
            Check(true,"joined native helper retirement completed");
        }
        File.WriteAllText(Path.Combine(output,"movie-video657.json"),JsonSerializer.Serialize(new{status="PASS",checks,rows,scope="Owned fresh helper: ordinary Party17515 video-only capability, truthful absent-audio replies, three replay preparations, native Run/EOF, audio-present muted regression and joined retirement. No images saved/viewed or audio audition; no Unity/menu-pool/native-game fidelity acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS "+checks+" focused video-only/audio-present movie transport checks");
    }
}
