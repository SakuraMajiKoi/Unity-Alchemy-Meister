using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// 973: the soundtrack of an animated battle movie reaches the helper at the native volume. The canonical factory, the real helper, one
// prepared lease, Load and Configure with the default volumes, then the helper's own answer about its volume. No Run: nothing sounds.
internal static class MovieSound973Tests
{
    private const BindingFlags Any=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    private const int Movie=13412,Surface=46; // BTL@433A loads this family (236); 46 is a free test surface.
    internal static void Run(string root,string output)
    {
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var files=Sys4CanonicalRuntimeFiles.LoadMovieVideo657(Path.Combine(root,"Tools/Artifacts/Frontend576/CodexLoad944A/Build/KamidoriPort_Data/StreamingAssets",Sys4CanonicalRuntimeFiles.MovieVideo657Directory));
        // The picture size from the file's own MPEG sequence header (000001B3: 12 bits width, 12 bits height).
        var data=vfs.ResolveNumeric(Movie).ReadAllBytes();int at=0;while(at+7<data.Length&&!(data[at]==0&&data[at+1]==0&&data[at+2]==1&&data[at+3]==0xB3))at++;
        int width=data[at+4]<<4|data[at+5]>>4,height=(data[at+5]&15)<<8|data[at+6];
        var failures=new List<string>();int checks=0;void Check(bool ok,string what){checks++;if(!ok)failures.Add(what);}
        var vm=new Sys4Vm();vm.RenderState.CreateTexture(Surface,width,height,0);
        // Sources before 973 have no switch: their factory mutes in every host. Here the factory is asked for the sound of a player.
        typeof(Sys4CanonicalMovieStack).GetField("Silent973",Any)?.SetValue(null,(bool?)false);
        var runtime=Sys4CanonicalMovieStack.Start963(vm,vfs,files.MovieHelper,new[]{new Sys4BattleMovieCatalog.Source(Movie,width,height)},out var ready);
        try
        {
            if(!ready.Wait(30000))throw new TimeoutException("MovieSound973 preparation");
            runtime.Load(Movie,Surface);runtime.Configure(Surface,0,vm.AudioState);
            var playbacks=(System.Collections.IDictionary)typeof(Sys4PreparedBattleMovieRuntime).GetField("playbacks",Any)!.GetValue(runtime)!;
            object playback=playbacks[Surface]!;object Field(object o,string name)=>o.GetType().GetField(name,Any)!.GetValue(o)!;
            var gain=(Task)Field(playback,"Gain");if(!gain.Wait(15000))throw new TimeoutException("MovieSound973 gain");
            var prepared=Field(playback,"Prepared");var bridge=(Sys4NativeMovieBridgeProbe)Field(prepared,"Bridge");var key=(Sys4PreparedMovieFrames.Identity)Field(prepared,"Key");
            var ask=bridge.ControlAsync(key,9);if(!ask.Wait(15000))throw new TimeoutException("MovieSound973 query");var reply=ask.Result;
            Console.WriteLine("MOVIE973 resource="+Movie+" size="+width+"x"+height+" hresult="+reply.Hresult.ToString("X8")+" query="+reply.AudioQueryHresult.ToString("X8")+" attenuation="+(reply.AttenuationAfter?.ToString()??"unknown"));
            Check(reply.Hresult>=0&&reply.AttenuationAfter.HasValue,"the helper answers its volume");
            Check(reply.AttenuationAfter==0,"the volume of default settings (master and music 10000) is the native one, 0 dB: "+reply.AttenuationAfter);
            // The volumes of the imported settings (Volume0=6100 master, Volume1=7100 music): 4331 of 10000, about -12 dB.
            vm.AudioState.TrySetNativeVolumeBank(0,6100);vm.AudioState.TrySetNativeVolumeBank(1,7100);runtime.Configure(Surface,0,vm.AudioState);
            gain=(Task)Field(playback,"Gain");if(!gain.Wait(15000))throw new TimeoutException("MovieSound973 gain 2");
            ask=bridge.ControlAsync(key,9);if(!ask.Wait(15000))throw new TimeoutException("MovieSound973 query 2");
            Sys4MovieAudioPolicy.TryAttenuation(Sys4MovieAudioPolicy.ScaleVolume(7100,6100),out int expected);
            Console.WriteLine("MOVIE973 settings master=6100 music=7100 expected="+expected+" attenuation="+ask.Result.AttenuationAfter);
            Check(expected is <0 and >-10000&&ask.Result.AttenuationAfter==expected,"the volume follows the sound settings: "+ask.Result.AttenuationAfter+" expected "+expected);
            // The quiet host keeps the helper silent.
            typeof(Sys4CanonicalMovieStack).GetField("Silent973",Any)?.SetValue(null,null);
            var factory=typeof(Sys4CanonicalMovieStack).GetMethod("SilentHost973",Any);
            Check(factory!=null&&(bool)factory.Invoke(null,null)!,"a host without Unity stays silent");
        }
        finally{var retire=runtime.RetireAsync();if(!retire.Wait(15000))throw new TimeoutException("MovieSound973 retirement");}
        foreach(string f in failures)Console.WriteLine("FAIL973 "+f);
        Console.WriteLine((failures.Count==0?"PASS":"FAIL")+"973 movie-sound checks="+checks+" failures="+failures.Count);if(failures.Count!=0)Environment.ExitCode=1;
    }
}
