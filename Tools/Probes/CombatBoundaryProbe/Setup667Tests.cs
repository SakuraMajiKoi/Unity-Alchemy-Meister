using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 667 headless setup profile: the real canonical bootstrap (FirstBattle profile, same host as 612) with a stage timeline and a digest of the
// direct-text planner output (strings, characters, consumers, direct globals and the ordered direct-bank list), so planner/setup optimizations can be
// shown output-identical before any Unity run. No VM tick, presentation or scenario execution.
internal static class Setup667Tests
{
    private sealed class Bgm:ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>0;public bool IsPlaying()=>false;
        public void SetBaseAndPhysicalVolume(int value)=>throw new InvalidOperationException("Unexpected fallback BGM");
        public void StoreBaseVolume(int value)=>throw new InvalidOperationException("Unexpected fallback BGM");
        public void ApplyPhysicalVolume(int value)=>throw new InvalidOperationException("Unexpected fallback BGM");
        public void Start(int id,int loop)=>throw new InvalidOperationException("Unexpected fallback BGM");public void Stop()=>throw new InvalidOperationException("Unexpected fallback BGM");
    }
    internal static void Run(string root,string output,bool appends=false)
    {
        Directory.CreateDirectory(output);var stages=new List<object>();var watch=Stopwatch.StartNew();
        Sys4CanonicalBootstrapClient? client=null;object? digest=null;object? appendClosure=null;
        try
        {
            // 668: optionally the shipped installation's appends (built-in APPEND01..03 mounts).
            var vfs=appends?LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"))
                :new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
            var host=new Sys4CanonicalBootstrapClient.Host{DeviceInput=new Sys4NativeDeviceInput(false,false),FallbackBgm=new Bgm(),RangeHost=Sys4CanonicalSetupRange.Create,
                InitialHostTimeAdvance=0,OriginProvenance="Explicit development projection0; setup profile only",InputProvenance="Pure idle native device; no physical input",
                RangeProvenance="Shared setup-only range",AllowHiddenSoundFixtureWindow=true,DiagnosticMute=true,MainThreadPrecision=Sys4NativePcmPrecision.Single24,
                PresentHooks=new Sys4CanonicalDeviceStack.PresentHooks{Presented=(_,_)=>{}},
                StageReached=name=>{stages.Add(new{stage=name,ms=Math.Round(watch.Elapsed.TotalMilliseconds)});Console.WriteLine("stage "+name+" "+Math.Round(watch.Elapsed.TotalMilliseconds));}};
            Sys4CanonicalRuntimeFiles.Load(Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32")).Configure(host);
            client=Sys4CanonicalBootstrapClient.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.FirstBattle,250000,10);
            stages.Add(new{stage="prepared",ms=Math.Round(watch.Elapsed.TotalMilliseconds)});
            var d=client.Prepared.Direct!;
            string Sha(string text)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
            digest=new{
                strings=d.Strings.Count,stringsSha=Sha(string.Join("\u0001",d.Strings)),characters=d.Characters.Count,charactersSha=Sha(string.Join(",",d.Characters)),
                consumersSha=Sha(string.Join(";",d.Consumers.Select(c=>c.NumericId+":"+c.Draws+":"+c.Numeric+":"+c.AddedStrings+":"+c.Unresolved+":"+c.ConcatStrings+":"+string.Join(",",c.Banks)))),
                directGlobalsSha=Sha(string.Join(",",client.Prepared.DirectGlobals)),directBanksSha=Sha(string.Join(";",client.Prepared.DirectBanks.Select(b=>b[0]+"-"+b[1]))),directBanks=client.Prepared.DirectBanks.Count,
                d.Signatures,d.Packets,d.Profiles,d.Metrics,plannerMs=Math.Round(d.PlannerMilliseconds),plannerIndexMs=Math.Round(d.PlannerIndexMilliseconds),literalVisits=d.PlannerLiteralVisits,sourceVisits=d.PlannerSourceVisits,concatStrings=d.Consumers.Sum(c=>(long)c.ConcatStrings),topConsumers=string.Join(" ",d.PlannerConsumerMilliseconds.OrderByDescending(c=>c.Milliseconds).Take(6).Select(c=>c.Id+":"+Math.Round(c.Milliseconds))),bankVisits=d.PlannerBankVisits,packetsMs=Math.Round(d.PacketsMilliseconds),profilesMs=Math.Round(d.ProfilesMilliseconds)};
            Console.WriteLine("digest "+JsonSerializer.Serialize(digest));
            var closure=client.Prepared.Closure;
            appendClosure=new{scripts=closure.Count,namespaced=closure.Keys.Count(k=>(unchecked((uint)k)>>24)!=0),
                byNamespace=closure.Keys.Where(k=>(unchecked((uint)k)>>24)!=0).GroupBy(k=>unchecked((uint)k)>>24).OrderBy(g=>g.Key).Select(g=>new{ns=g.Key,count=g.Count()}),
                names=closure.Where(p=>(unchecked((uint)p.Key)>>24)!=0).Select(p=>p.Key.ToString("X8")+"="+p.Value.LogicalId).OrderBy(x=>x).ToArray(),
                mounted=(vfs as IReadOnlyVfsAppendMounts)?.MountedAppendNamespaces,mapAppendUnprepared=client.Prepared.MapImages?.AppendUnprepared.Select(x=>x.ToString("X8")).ToArray(),battlerAppendUnprepared=client.Prepared.MapImages?.BattlerAppendUnprepared.Select(x=>x.ToString("X8")).ToArray(),mapPixels=client.Prepared.MapImages?.MapPixels,mapFacts=client.Prepared.MapImages?.MapFacts.Count,battleFacts=client.Prepared.MapImages?.BattleFacts.Count};
            Console.WriteLine("closure "+closure.Count+" namespaced "+closure.Keys.Count(k=>(unchecked((uint)k)>>24)!=0));
        }
        finally{client?.Dispose();}
        File.WriteAllText(Path.Combine(output,"setup667.json"),JsonSerializer.Serialize(new{status="MEASURED",appends,stages,digest,appendClosure,scope="Headless FirstBattle-profile bootstrap timeline and direct-text planner digest; no VM tick, presentation, Unity or FIELD development profile."},new JsonSerializerOptions{WriteIndented=true}));
    }
}
