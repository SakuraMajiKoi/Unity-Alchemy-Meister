using System.Diagnostics;
using System.Security.Cryptography;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// 669Q: wall time of one runtime movie source preparation through the shipped helper (same calls as Sys4PreparedBattleMovieRuntime.Prepare:
// PrepareRuntimeAsync until the first native frame, then ControlAsync(key,0)), sequentially, per resource. Measurement only.
internal static class MovieBridgeTiming669Tests
{
    internal static void Run(string root,string output,string helper,int[] resources,int repeats)
    {
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var lines=new List<string>();long epoch=1;
        foreach(var spec in resources)
        {
            var entry=vfs.ResolveNumeric(spec);var bytes=entry.ReadAllBytes();var sha=Convert.ToHexString(SHA256.HashData(bytes));
            var (w,h)=spec switch{13585 or 13586=>(768,400),13346=>(512,200),_=>(280,352)};
            for(var n=0;n<repeats;n++)
            {
                var key=new Sys4PreparedMovieFrames.Identity(entry.LogicalId,sha,spec,0,epoch++,w,h);
                var watch=Stopwatch.StartNew();
                var bridge=Sys4NativeMovieBridgeProbe.PrepareRuntimeAsync(helper,key,bytes,CancellationToken.None).GetAwaiter().GetResult();
                var first=watch.Elapsed.TotalMilliseconds;
                bridge.ControlAsync(key,0).GetAwaiter().GetResult();
                var control=watch.Elapsed.TotalMilliseconds;
                bridge.RetireAsync().GetAwaiter().GetResult();
                var line=$"resource={spec} bytes={bytes.Length} firstFrameMs={first:F0} afterControlMs={control:F0} retiredMs={watch.Elapsed.TotalMilliseconds:F0}";
                lines.Add(line);Console.WriteLine(line);
            }
        }
        File.WriteAllLines(Path.Combine(output,"movie-bridge-timing669.txt"),lines);
    }
}
