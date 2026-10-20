using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CanonicalSelectedMusic602Tests
{
    [DllImport("user32.dll")]private static extern bool IsWindow(IntPtr window);
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool yes,string label){checks++;if(!yes)throw new InvalidOperationException("SelectedMusic602: "+label);}
        var raw=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var registry=Sys4CanonicalRegisteredSources.Read(raw);var vfs=registry.Guard(raw);var settings=vfs.ReadAllBytes("SYS4INI.BIN");
        var files=Sys4CanonicalRuntimeFiles.Load(Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32"));
        var watch=Stopwatch.StartNew();
        var sound=new Sys4CanonicalSoundHost(vfs,settings,files.CodecWorker,Sys4CanonicalRuntimeFiles.WorkerSha256,files.CodecDll,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24);
        var constructMs=watch.Elapsed.TotalMilliseconds;var window=sound.WindowHandle;
        double callMs=0,joinMs=0,startMs=0,retireMs;int sourceId=0,payloadBytes=0,adopted=0,rebuilt=0;string payloadSha="";
        try
        {
            Check(sound.OwnsWindow&&IsWindow(window)&&sound.Bank.DiagnosticMute&&sound.BootResult==1,"owned hidden muted Sound profile");
            Check(sound.Streams.Readiness().Started==0,"fresh owner has no candidate or prepared transcript");
            watch.Restart();var eligible=sound.PrepareSelectedBattleMusic(32,1,out var completion,out var reused);callMs=watch.Elapsed.TotalMilliseconds;
            Check(eligible&&completion!=null&&!reused,"direct selected path creates fresh exact task without candidate preparation");
            watch.Restart();Check(completion!.Wait(60000),"exact selected completion bounded");completion.GetAwaiter().GetResult();joinMs=watch.Elapsed.TotalMilliseconds;
            Check(sound.Streams.Readiness()==(1,1,1,0),"one ready unclaimed transcript, no failed preparation");
            var resource=sound.Pcm.ResolveForPreparation(32)??throw new InvalidOperationException("Prepared resource identity absent");
            sourceId=resource.SourceId;payloadBytes=resource.SharedBytes.Length;payloadSha=Convert.ToHexString(SHA256.HashData(resource.SharedBytes)).ToLowerInvariant();
            var before=sound.Streams.Adopted;var beforeRebuilt=sound.Streams.Rebuilt;
            watch.Restart();sound.Pcm.Start(32,1);startMs=watch.Elapsed.TotalMilliseconds;
            Check(sound.Protocol.ReadKnownChannel(11)!=null&&sound.Streams.Adopted==before+1&&sound.Streams.Rebuilt==beforeRebuilt,"actual muted start adopts prepared transcript without rebuild");
            Check(sound.Bank.WorkerFailure==null&&sound.Diagnostics.Count==0&&sound.Bank.DiagnosticMute,"notification owner healthy and muted");
            adopted=sound.Streams.Adopted;rebuilt=sound.Streams.Rebuilt;sound.Pcm.Stop();
        }
        finally{watch.Restart();sound.Dispose();retireMs=watch.Elapsed.TotalMilliseconds;}
        Check(sound.Streams.RetirementCompleted&&sound.Workers.RetirementCompleted&&!sound.Bank.WorkerAlive&&sound.Bank.Device408==IntPtr.Zero&&!IsWindow(window),"joined stream/pool/bank retirement before owned window destruction");
        File.WriteAllText(Path.Combine(output,"selected-music602.json"),JsonSerializer.Serialize(new{status="PASS",checks,id=32,mode=1,sourceId,payloadBytes,payloadSha,constructMs,callMs,joinMs,startMs,retireMs,adopted,rebuilt,diagnosticMute=true,originalExecuted=false,
            scope="Focused direct selected-music preparation/adoption on fresh existing guarded Sound owner; recorded599later BgmStart32 and source561loop1 fixture provenance. No candidate API use, audition, VM or gameplay-frame timing, selected-at-entry ID proof or attribution of599614ms."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} direct selected music preparation/adoption checks");
    }
}
