using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Full existing Field-development preparation, without ticking a script or
// exporting content. Measures the actual preload instead of inferring its cost.
internal static class SetupCosts941Tests
{
    private sealed class Bgm:ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>0;public bool IsPlaying()=>false;
        public void SetBaseAndPhysicalVolume(int value)=>throw new InvalidOperationException("Unexpected fallback BGM");
        public void StoreBaseVolume(int value)=>throw new InvalidOperationException("Unexpected fallback BGM");
        public void ApplyPhysicalVolume(int value)=>throw new InvalidOperationException("Unexpected fallback BGM");
        public void Start(int id,int loop)=>throw new InvalidOperationException("Unexpected fallback BGM");
        public void Stop()=>throw new InvalidOperationException("Unexpected fallback BGM");
    }
    internal static Sys4CanonicalBootstrapClient Fresh963(string root,bool defer=false,Action<Sys4CanonicalDevelopmentProfile>? room964=null,string? mods=null)
    {
        var host=new Sys4CanonicalBootstrapClient.Host {
            DeviceInput=new Sys4NativeDeviceInput(false,false),FallbackBgm=new Bgm(),RangeHost=Sys4CanonicalSetupRange.Create,
            QueueAlpha201=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeQueueEffectPayload188Final/rcdata-201-1041.bin")),
            QueueBlur203=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeQueueEffectPayload188Final/rcdata-203-1041.bin")),
            OriginProvenance="Explicit development constructor0/pass16; setup measurement only",
            InputProvenance="Idle native device; no physical/global input",RangeProvenance="Canonical setup-only range",
            AllowHiddenSoundFixtureWindow=true,DiagnosticMute=true,MainThreadPrecision=Sys4NativePcmPrecision.Single24,
            PresentHooks=new Sys4CanonicalDeviceStack.PresentHooks{Presented=(_,_)=>{}},
            Development=new Sys4CanonicalDevelopmentProfile(0,16,true,"Same paired Field-development inputs; not native timing acceptance",recordInitializationObservations:false) {
                PrepareTownTransition=true,PrepareMapTransition=true,PrepareWorkshopTransition=true,UseNativeType3=true,DeferImages963=defer
            }
        };
        room964?.Invoke(host.Development!);
        Sys4CanonicalRuntimeFiles.LoadMovieVideo657(Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32Movie657")).Configure(host);
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),mods??Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        return Sys4CanonicalBootstrapClient.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.FieldDevelopment,250000,10);
    }
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);
        using var images=new Sys4ImagePreparationCosts938();
        var stages=new List<(string Name,double Milliseconds,int Images)>();
        var watch=Stopwatch.StartNew();
        var host=new Sys4CanonicalBootstrapClient.Host {
            DeviceInput=new Sys4NativeDeviceInput(false,false),FallbackBgm=new Bgm(),RangeHost=Sys4CanonicalSetupRange.Create,
            QueueAlpha201=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeQueueEffectPayload188Final/rcdata-201-1041.bin")),
            QueueBlur203=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeQueueEffectPayload188Final/rcdata-203-1041.bin")),
            OriginProvenance="Explicit development constructor0/pass16; setup measurement only",
            InputProvenance="Idle native device; no physical/global input",RangeProvenance="Canonical setup-only range",
            AllowHiddenSoundFixtureWindow=true,DiagnosticMute=true,MainThreadPrecision=Sys4NativePcmPrecision.Single24,
            PresentHooks=new Sys4CanonicalDeviceStack.PresentHooks{Presented=(_,_)=>{}},
            Development=new Sys4CanonicalDevelopmentProfile(0,16,true,"Same paired Field-development inputs; not native timing acceptance",recordInitializationObservations:false) {
                PrepareTownTransition=true,PrepareMapTransition=true,PrepareWorkshopTransition=true,UseNativeType3=true
            },
            StageReached=name=>stages.Add((name,watch.Elapsed.TotalMilliseconds,images.Samples.Count))
        };
        Sys4CanonicalRuntimeFiles.LoadMovieVideo657(Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32Movie657")).Configure(host);
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        using var client=Sys4CanonicalBootstrapClient.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.FieldDevelopment,250000,10);
        stages.Add(("prepared",watch.Elapsed.TotalMilliseconds,images.Samples.Count));
        if(images.Dropped!=0||images.Samples.Any(s=>!s.Complete||s.Stages.Any(p=>!double.IsFinite(p.Milliseconds)||p.Milliseconds<0)))throw new InvalidDataException("Incomplete startup image observation.");
        var session=client.Prepared;var map=session.MapImages!;
        string Sha(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
        string Facts(IEnumerable<Sys4CanonicalMapImages.Fact> facts)=>Sha(string.Join(";",facts.Select(f=>$"{f.Kind}:{f.Site}:{f.Resource}:{f.Divided}:{f.Key}:{f.Image?.Width}:{f.Image?.Height}:{f.Image?.SourceSha256}")));
        var state=new {closure=session.Closure.Count,map.MapPixels,map.MapSummaryPixels,map.Portraits,map.Sprites,map.Column8,map.TargetCreations,map.Battlers,map.Column9Count,map.Column15Count,
            mapFacts=Facts(map.MapFacts),battleFacts=Facts(map.BattleFacts),minimap=Sha(string.Join(";",map.MinimapRecipes)),literalCreations=Sha(string.Join(";",map.LiteralCreations)),
            appendUnprepared=map.AppendUnprepared.ToArray(),battlerAppendUnprepared=map.BattlerAppendUnprepared.ToArray(),
            fontPackets=session.Fonts!.Session.Shared.PacketCount,fontDigest=PreparedPacketDigest940.Compute(session.Fonts.Session.Shared),
            directPackets=session.Direct!.Packets,directProfiles=session.Direct.Profiles};
        client.Dispose();
        if(client.Game.HasCanonicalSession)throw new InvalidDataException("Startup measurement retained its canonical owner.");
        File.WriteAllText(Path.Combine(output,"setup-cost941.json"),JsonSerializer.Serialize(new {
            status="MEASURED_GUARDED_FULL_FIELD_PREPARATION941",state,retired=true,
            stages=stages.Select((p,i)=>new{p.Name,p.Milliseconds,deltaMs=p.Milliseconds-(i==0?0:stages[i-1].Milliseconds),p.Images}),
            samples=images.Samples.Select((s,i)=>new {phase=stages.LastOrDefault(p=>p.Images<=i).Name,s.Resource,s.Key,s.Divided,s.Width,s.Height,s.TotalMilliseconds,
                stages=s.Stages.Select(p=>new{p.Stage,p.Milliseconds})}),
            scope="Headless full Field-development preload and owned retirement, identical paired inputs and original guarded bootstrap. No VM tick, gameplay publication, voices, scene/CG output or native/Unity/2s acceptance. Images remain internal; only numeric IDs/dimensions/times and hashes exported."
        },new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS941 full startup preparation measurement; no VM execution or gameplay acceptance");
    }
}
