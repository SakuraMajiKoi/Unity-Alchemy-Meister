using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// 966: the start at the Title in its split order (first what the first pass needs, then the rest) against the former complete order. No script
// runs here; ids, counts and hashes only.
internal static class StartSplit966Tests
{
    private const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    private static void Check(bool ok,string what){if(!ok)throw new InvalidDataException("StartSplit966: "+what);Console.WriteLine("ok   "+what);}
    private static string Sha(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
    // Everything a start prepares that a script can meet later, with the next physical key.
    private static string State(Sys4CanonicalBootstrapClient client)
    {
        var s=client.Prepared;var map=s.MapImages!;var d=s.Direct!;var adv=s.Adv!;
        string Facts(IEnumerable<Sys4CanonicalMapImages.Fact> facts)=>Sha(string.Join(";",facts.Select(f=>$"{f.Kind}:{f.Site}:{f.Resource}:{f.Divided}:{f.Key}")));
        return string.Join("|",s.Closure.Count,Sha(string.Join(",",s.Closure.Keys)),string.Join(",",s.Unparsable),string.Join(",",s.LocalTableTargets),
            Facts(map.MapFacts),Facts(map.BattleFacts),map.Portraits,map.Sprites,map.Column8,map.TargetCreations,map.Battlers,map.Column9Count,map.Column15Count,Sha(string.Join(";",map.MinimapRecipes)),Sha(string.Join(";",map.LiteralCreations)),
            s.Fonts!.Graph.Count,s.Fonts.Graph.CanonicalMergeCount,s.Fonts.ClosureNodes,string.Join(",",s.Fonts.SizedNodes),s.Fonts.Session.CurrentNode,s.Fonts.Session.Shared.PacketCount,PreparedPacketDigest940.Compute(s.Fonts.Session.Shared),
            d.Strings.Count,Sha(string.Join("\u0001",d.Strings)),Sha(string.Join(",",d.Characters)),d.Packets,d.Profiles,d.Signatures,d.Metrics,
            adv.Text.PreparedPacketCount,adv.Text.PreparedRubyExtents,adv.GsmesPrepared.Count,adv.Sc0000Shows,adv.Sc0000Refused,adv.Sc0000Packets,adv.Sc0000Ruby,adv.PartyShows,adv.PartyRefused,adv.PartyRuby,adv.PartyPackets,string.Join(",",adv.PartyNodes),
            string.Join(",",adv.EdgeRadii),Sha(string.Join(",",adv.EventScenarios946.OrderBy(x=>x))),client.StartupMusicPrepared,client.StartupSeRetained,client.LoopMusicPrepared,"key="+s.Keys.Next());
    }
    internal static void Run(string root)
    {
        string complete,split;
        Sys4CanonicalSession.DiagnosticComplete966=true;
        try{using var client=SetupCosts941Tests.Fresh963(root,true);complete=State(client);Check(client.StartSteps966.Report().IndexOf("first-fonts",StringComparison.Ordinal)<0,"the oracle start has the former order");}
        finally{Sys4CanonicalSession.DiagnosticComplete966=false;}
        Check(true,"closed right after the start, while pictures are still read ahead");
        using(var client=SetupCosts941Tests.Fresh963(root,true))
        {
            Check(client.StartSteps966.Report().IndexOf("first-fonts",StringComparison.Ordinal)>=0,"the start of the Title is split");
            split=State(client);if(split!=complete)Console.WriteLine("complete "+complete+"\nsplit    "+split);
            Check(split==complete,"closure, plans, fonts, packets, texts, music and the next physical key are equal "+Sha(split));
            Fonts(client.Prepared.Fonts!);
        }
        Behind(root);
        Console.WriteLine("PASS966 split start");
    }
    // The rest of the start behind the disclaimer: passes as a host runs them, with a file system whose reads for helpers can be held back or fail.
    internal interface Files966:IReadOnlyVfs,IReadOnlyVfsResourceCatalog,IReadOnlyVfsAppendMounts,IReadOnlyVfsConcurrentReads953,IReadOnlyVfsFileStamps953{}
    public class Proxy966:DispatchProxy
    {
        internal object Inner=null!;internal int Owner;internal Action? HelperRead;internal volatile bool Armed;internal int HelperReads;
        protected override object? Invoke(MethodInfo? method,object?[]? args)
        {
            if(Armed&&Environment.CurrentManagedThreadId!=Owner&&method!.Name.StartsWith("Resolve",StringComparison.Ordinal)){Interlocked.Increment(ref HelperReads);HelperRead?.Invoke();}
            try{return method!.Invoke(Inner,args);}catch(TargetInvocationException e){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException!).Throw();throw;}
        }
    }
    private sealed class Idle966:ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>0;public bool IsPlaying()=>false;public void SetBaseAndPhysicalVolume(int v)=>throw new InvalidOperationException();public void StoreBaseVolume(int v)=>throw new InvalidOperationException();
        public void ApplyPhysicalVolume(int v)=>throw new InvalidOperationException();public void Start(int id,int l)=>throw new InvalidOperationException();public void Stop()=>throw new InvalidOperationException();
    }
    private static (Sys4CanonicalBootstrapClient Client,Proxy966 Files) Title(string root,bool overlap,Action? helperRead)
    {
        string queue=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeQueueEffectPayload188Final");Proxy966 files=null!;
        var host=new Sys4CanonicalBootstrapClient.Host {
            DeviceInput=new Sys4NativeDeviceInput(false,false),FallbackBgm=new Idle966(),RangeHost=Sys4CanonicalSetupRange.Create,OverlapStart966=overlap,
            QueueAlpha201=File.ReadAllBytes(Path.Combine(queue,"rcdata-201-1041.bin")),QueueBlur203=File.ReadAllBytes(Path.Combine(queue,"rcdata-203-1041.bin")),
            OriginProvenance="Explicit development constructor0/pass16; start test only",InputProvenance="Idle native device; no physical/global input",RangeProvenance="Canonical setup-only range",
            AllowHiddenSoundFixtureWindow=true,DiagnosticMute=true,MainThreadPrecision=Sys4NativePcmPrecision.Single24,PresentHooks=new Sys4CanonicalDeviceStack.PresentHooks{Presented=(_,_)=>{}},
            Development=new Sys4CanonicalDevelopmentProfile(0,16,true,"Start test; not native timing acceptance",recordInitializationObservations:false){PrepareTownTransition=true,PrepareMapTransition=true,PrepareWorkshopTransition=true,UseNativeType3=true,DeferImages963=true},
            StageReached=name=>{if(name=="first-pass-ready")files.Armed=true;}
        };
        Sys4CanonicalRuntimeFiles.LoadMovieVideo657(Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32Movie657")).Configure(host);
        var vfs=DispatchProxy.Create<Files966,Proxy966>();files=(Proxy966)(object)vfs;files.Owner=Environment.CurrentManagedThreadId;files.HelperRead=helperRead;
        files.Inner=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var client=Sys4CanonicalBootstrapClient.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.FieldDevelopment,250000,int.MaxValue);client.Game.UseInteractiveCanonicalLifetime();
        return (client,files);
    }
    private static (Sys4VmTrace Trace,string Picture) Pass(Sys4CanonicalBootstrapClient client)
    {
        if(client.DevelopmentTiming!.IsInitializing)client.DevelopmentTiming.BeginInitializationPass(client.Game.CanonicalWorkPending,client.Prepared.Movies!.Runtime.HasPendingHostWork);
        var trace=client.Game.Tick(Sys4InputSnapshot.AvailableIdle).Trace;if(!client.Game.CanonicalWorkPending)client.Game.PresentCanonicalFrame();
        var pixels=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];client.Prepared.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,pixels);
        return (trace,trace.StopOpcode.ToString("X")+trace.StopLabel+Convert.ToHexString(SHA256.HashData(pixels)));
    }
    // To the end of the wait; the pictures of all its passes.
    private static string Wait(Sys4CanonicalBootstrapClient client,out int passes)
    {
        var all=new List<string>();passes=0;
        while(true){var (trace,picture)=Pass(client);all.Add(picture);passes++;if(trace.StopOpcode==0x21C&&!Sys4StartOverlap966.IsWait(trace))break;if(passes>2000)throw new InvalidDataException("the wait of the disclaimer does not end");}
        return passes+"/"+Sha(string.Join("\n",all));
    }
    private static void Behind(string root)
    {
        string pictures,state;
        {
            var (client,_)=Title(root,false,null);using(client){pictures=Wait(client,out int n);state=State(client);Console.WriteLine("     former order: passes and pictures "+pictures);}
        }
        // Ordinary start: finished during the disclaimer.
        {
            var (client,files)=Title(root,true,null);using(client)
            {
                Check(client.StartSteps966.Pending&&client.Prepared.Closure.Count<200,"only the first part is prepared before the first pass, scripts "+client.Prepared.Closure.Count);
                Check(Wait(client,out int n)==pictures,"same passes and pictures of the disclaimer");
                Console.WriteLine("     last step at pass "+client.StartOverlap966.FinishedDuringPass+" of "+n);
                while(client.StartOverlap966.Hold(30)){}
                Check(State(client)==state,"same state after the wait");Check(files.HelperReads>0,"the helper read files behind the disclaimer: "+files.HelperReads);
                var next=Pass(client).Trace;Check(next.StopOpcode!=0x21C,"the script goes on");
            }
        }
        // A helper that is slower than the disclaimer: the passes stay the same, no pass runs before the last step, nothing is missing.
        {
            using var gate=new ManualResetEventSlim(false);var (client,_)=Title(root,true,()=>gate.Wait(60000));using(client)
            {
                Check(Wait(client,out _)==pictures,"a held helper does not change the disclaimer");
                bool held=true;for(int n=0;n<20;n++)held&=client.StartOverlap966.Hold(5);Check(held&&client.StartSteps966.Pending,"the start waits at the end of the disclaimer");
                gate.Set();while(client.StartOverlap966.Hold(30)){}
                Check(State(client)==state,"same state after the held helper; held ms "+client.StartOverlap966.HeldMilliseconds.ToString("F0"));
            }
        }
        // A caller that knows nothing of this: the next pass prepares the rest first.
        {
            using var gate=new ManualResetEventSlim(false);var (client,_)=Title(root,true,()=>gate.Wait(60000));using(client)
            {
                Wait(client,out _);using var release=new Timer(_=>gate.Set(),null,300,Timeout.Infinite);var next=Pass(client).Trace;
                Check(client.StartSteps966.Completed&&next.StopOpcode!=0x21C,"a pass after the wait runs only after the last step");
            }
        }
        // A helper that fails: reported on the owner thread, latched, and the session still retires.
        {
            var (client,_)=Title(root,true,()=>throw new InvalidDataException("injected966"));string first="",second="";
            try{Wait(client,out _);while(client.StartOverlap966.Hold(30)){}}catch(Exception e){first=e.GetBaseException().Message;}
            try{client.StartSteps966.RunToEnd();}catch(Exception e){second=e.GetBaseException().Message;}
            var watch=System.Diagnostics.Stopwatch.StartNew();client.Dispose();
            Check(first=="injected966"&&second=="injected966","a failed helper stops the start and stays reported");Check(!client.Game.HasCanonicalSession,"and the session retires in ms "+watch.ElapsedMilliseconds);
        }
        // Closed at the first pass and in the middle, while helpers work.
        foreach(int at in new[]{1,45})
        {
            var (client,_)=Title(root,true,()=>Thread.Sleep(1));for(int n=0;n<at;n++)Pass(client);
            bool pending=client.StartSteps966.Pending;var watch=System.Diagnostics.Stopwatch.StartNew();client.Dispose();
            Check(pending&&!client.Game.HasCanonicalSession&&!client.StartSteps966.Pending,"closed at pass "+at+" in ms "+watch.ElapsedMilliseconds);
        }
    }
    private static byte[] Bytes(object owner)=>(byte[])owner.GetType().GetField("packet",F)!.GetValue(owner)!;
    private static void Fonts(Sys4CanonicalFonts fonts)
    {
        var whole=fonts.Graph;var first=fonts.FirstStates966();int states=first.Count;
        Check(states>1&&states<whole.Count,"the first states ("+states+") are a part of the complete graph ("+whole.Count+")");
        first.Adopt966(whole);Check(first.Count==whole.Count&&first.CanonicalMergeCount==whole.CanonicalMergeCount,"equal first states are continued by the complete graph");
        void Refused(string what,Action<Sys4PreparedNativeFontGraph> change)
        {
            var other=fonts.FirstStates966();change(other);bool refused=false;
            try{other.Adopt966(whole);}catch(InvalidOperationException){refused=true;}
            Check(refused&&other.Count==states,"refused and unchanged: "+what);
        }
        // Node 0 is the shared first node; every other object belongs to this graph alone.
        Refused("one byte of a layout",g=>Bytes(g.Node(states-1).Layout)[355]^=1);
        Refused("one byte of the first record",g=>Bytes(g.Node(1).Layout)[0]^=1);
        Refused("one byte of the font handles and metrics",g=>Bytes(g.Node(states/2).Gdi)[443]^=1);
        Refused("one family name byte",g=>{var h=Enumerable.Range(1,states-1).Select(n=>g.Node(n).History).First(x=>x.PrimaryCount>fonts.Initial.History.PrimaryCount);var rows=(byte[][])h.GetType().GetField("primary",F)!.GetValue(h)!;rows[^1][0]^=1;});
        Refused("one transition",g=>{var edges=(Dictionary<Sys4NativeFontTransitionKey,int>)g.GetType().GetProperty("edges",F)!.GetValue(g)!;var k=edges.Keys.First(x=>x.From==1);edges[k]=edges[k]==0?1:0;});
        var clean=fonts.FirstStates966();clean.Adopt966(whole);Check(clean.Count==whole.Count,"the unchanged states are still accepted afterwards");
    }
}
