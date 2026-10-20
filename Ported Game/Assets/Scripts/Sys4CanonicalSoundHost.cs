using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Kamidori.Scripting;
using Kamidori.Vfs;

namespace Kamidori.Runtime
{
// Shared runtime first-run Sound owner, lifted from the verified Editor seam (Tools/Probes/CombatBoundaryProbe/NativeStartupSound.cs), same construction order: native 00415A20 Sound slice for the
// canonical startup VM (physical Sound boot, music base selector from first-run stored sound:Music, PCM backend 0046DE80, SE manager 0048A0B0). The explicit diagnostic
// mute and an owned hidden non-activating tool window stand in for the native main window; neither is native behavior.
internal class Sys4CanonicalSoundHost : IDisposable
{
    internal sealed class ConstructionCleanupFailure : AggregateException
    {
        internal Sys4CanonicalSoundHost PartialOwner {get;}
        internal ConstructionCleanupFailure(Sys4CanonicalSoundHost owner,Exception setup,Exception cleanup)
            :base("Sound construction and retirement both failed.",setup,cleanup) { PartialOwner=owner; }
    }
    [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    private static extern IntPtr CreateWindowExW(uint exStyle,string className,string name,uint style,int x,int y,int w,int h,IntPtr parent,IntPtr menu,IntPtr instance,IntPtr param);
    [DllImport("user32.dll")] private static extern bool DestroyWindow(IntPtr window);
    private sealed class BootHost : ISys4NativeSoundBootHost
    {
        public void ReportLibraryFailure(IntPtr window)=>throw new InvalidOperationException("Native Sound library failure");
        public bool ConfirmDisableAfterBootstrapFailure(IntPtr window)=>throw new InvalidOperationException("Native Sound bootstrap failure");
        public void ClearEngineFlag24()=>throw new InvalidOperationException("Native Sound flag24");
        public void WriteStored(string key,int value)=>throw new InvalidOperationException("Native Sound stored write");
    }
    [Serializable] internal sealed class LoadSample
    {
        public int pass,phase,channel,sourceId,bytes,result;public string logicalId="";public bool completed;
        public double milliseconds;public long codecExchanges;public int[] readinessBefore=Array.Empty<int>(),readinessAfter=Array.Empty<int>();
        public int outcomesBefore;public string[] outcomesAfter=Array.Empty<string>();
        internal long began,exchangeBefore;
    }
    internal readonly List<LoadSample> LoadSamples=new();
    private Sys4NativeDirectSoundPcmSound pcmSound=null!;
    internal ISys4NativePcmSound PcmSound=>pcmSound;
    internal void EnableLoadTrace(Func<(int Pass,int Phase)> context)
    {
        LoadSample? open=null;
        int[] Ready(){var s=Streams.Readiness();return new[]{s.Started,s.Complete,s.Unclaimed,s.Failed};}
        pcmSound.ObserveLoad=(channel,resource,result)=>{
            if(!result.HasValue){
                if(LoadSamples.Count>=2048)throw new InvalidOperationException("Owned sound-load trace limit");
                if(open!=null)throw new InvalidOperationException("Nested sound-load trace requires an explicit owner");
                var c=context();open=new LoadSample{pass=c.Pass,phase=c.Phase,channel=channel,sourceId=resource.SourceId,logicalId=resource.LogicalId,bytes=resource.Length,
                    readinessBefore=Ready(),outcomesBefore=Streams.Outcomes.Count,exchangeBefore=Sys4NativeOggCodecWorker.ExchangeCount,began=System.Diagnostics.Stopwatch.GetTimestamp()};
                LoadSamples.Add(open);
            }else{
                if(open==null||open.channel!=channel||open.sourceId!=resource.SourceId)throw new InvalidOperationException("Sound-load diagnostic owner mismatch");
                open.milliseconds=(System.Diagnostics.Stopwatch.GetTimestamp()-open.began)*1000.0/System.Diagnostics.Stopwatch.Frequency;
                open.codecExchanges=Sys4NativeOggCodecWorker.ExchangeCount-open.exchangeBefore;open.result=result.Value;open.completed=true;open.readinessAfter=Ready();
                open.outcomesAfter=Streams.Outcomes.GetRange(open.outcomesBefore,Streams.Outcomes.Count-open.outcomesBefore).ToArray();open=null;
            }
        };
    }
    private readonly IntPtr window;
    internal IntPtr WindowHandle=>window;
    internal bool OwnsWindow=>ownsWindow;
    private readonly bool ownsWindow;private bool retired;private Exception? retirementFailure;
    private static readonly List<Sys4CanonicalSoundHost> failedRetirements=new();
    [DllImport("user32.dll",ExactSpelling=true)]private static extern uint GetWindowThreadProcessId(IntPtr window,out uint process);
    internal readonly List<string> Diagnostics=new List<string>(),CodecDiagnostics=new List<string>();
    internal readonly List<(int Channel,int Attenuation)> Attenuations=new List<(int,int)>();
    internal readonly List<double> WorkerStartMs=new List<double>();
    internal Sys4NativeOggWorkerPool Workers {get;}
    internal Sys4NativeOggPreparedStreams Streams {get;}
    internal int InteropStubs {get;}
    // Starts preparing the first-buffer decode of a flat music ID resolved exactly as the PCM backend's start resolves it; false when it resolves to no plain resource.
    internal bool PrepareMusic(int soundId,int loopMode)=>PrepareMusic(soundId,loopMode,out _);
    internal bool PrepareMusic(int soundId,int loopMode,out System.Threading.Tasks.Task? completion)
    {
        completion=null;var resource=Pcm.ResolveForPreparation(soundId);if(resource==null)return false;
        completion=Streams.PrepareWithCompletion(resource,Bank,loopMode);return true;
    }
    private readonly Dictionary<(int Id,int Mode),(Sys4NativePcmResource Resource,System.Threading.Tasks.Task Completion)> battleCandidates=new();
    internal bool PrepareBattleMusicCandidate(int soundId,int loopMode)
        =>PrepareBattleMusicCandidate(soundId,loopMode,out _);
    internal bool PrepareBattleMusicCandidate(int soundId,int loopMode,out System.Threading.Tasks.Task? completion)
    {
        completion=null;var resource=Pcm.ResolveForPreparation(soundId);if(resource==null)return false;
        completion=Streams.PrepareWithCompletion(resource,Bank,loopMode);
        battleCandidates[(soundId,loopMode)]=(resource,completion);return true;
    }
    internal bool PrepareSelectedBattleMusic(int soundId,int loopMode,out System.Threading.Tasks.Task? completion,out bool reused)
    {
        completion=null;reused=false;var resource=Pcm.ResolveForPreparation(soundId);if(resource==null)return false;
        if(battleCandidates.TryGetValue((soundId,loopMode),out var candidate)&&
            candidate.Resource.SourceId==resource.SourceId&&candidate.Resource.LogicalId==resource.LogicalId&&
            ReferenceEquals(candidate.Resource.SharedBytes,resource.SharedBytes)&&Streams.IsPendingOrUnclaimed(candidate.Completion))
        {completion=candidate.Completion;reused=true;return true;}
        completion=Streams.PrepareWithCompletion(resource,Bank,loopMode);return true;
    }
    internal Sys4NativeStartupSoundConfig Config {get;}
    internal Sys4NativeSoundBankProtocol Protocol {get;}
    internal Sys4NativeDirectSoundBank Bank {get;}
    internal Sys4NativePcmBgmBackend Pcm {get;}
    internal Sys4NativeVfsPcmCatalog Catalog {get;}
    internal ISys4NativeBgmFadeBackend Music {get;}
    internal Sys4NativeSeManager Se {get;}
    internal int BootResult {get;}

    internal Sys4CanonicalSoundHost(IReadOnlyVfs vfs,byte[] settings,string worker,string workerSha,string codecDll,IntPtr gameWindow,bool allowHiddenFixtureWindow,bool diagnosticMute,Sys4NativePcmPrecision mainThreadPrecision)
    {
        if(gameWindow==IntPtr.Zero&&!allowHiddenFixtureWindow)throw new InvalidOperationException("A supplied game-owned window is required for runtime Sound.");
        Config=Sys4NativeStartupSoundConfig.ResolveFirstRun(settings);
        if(gameWindow!=IntPtr.Zero)
        {
            using var process=System.Diagnostics.Process.GetCurrentProcess();
            if(GetWindowThreadProcessId(gameWindow,out var owner)==0||owner!=unchecked((uint)process.Id))
                throw new InvalidOperationException("Sound window must belong to this process.");
            window=gameWindow;ownsWindow=false;
        }
        else
        {
            // Explicit fixture profile only: owned hidden non-activating window.
            window=CreateWindowExW(0x08000080,"STATIC",null,0x80000000,0,0,1,1,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);
            if(window==IntPtr.Zero)throw new InvalidOperationException("Owned hidden Sound window");ownsWindow=true;
        }
        try
        {
        Sys4NativeDirectSoundBank bank=null;
        Protocol=new Sys4NativeSoundBankProtocol((c,s)=>Diagnostics.Add("invalid:"+c),(c,m)=>throw new InvalidOperationException("Native Sound readiness"),(c,v)=>bank.ApplyVolume(c,v));
        Bank=bank=new Sys4NativeDirectSoundBank(Protocol,Diagnostics.Add){DiagnosticMute=diagnosticMute,MainThreadPrecision=mainThreadPrecision};
        bank.ObserveAttenuation=(c,a)=>{lock(Attenuations)Attenuations.Add((c,a));};
        BootResult=Sys4NativeSoundBoot.Run(Protocol,bank,Sys4NativeSoundPreferences.Resolve(_=>null),window,new BootHost());
        // 535 host warm-up: interop stubs of every DirectSound COM slot delegate type, generated without invoking any (no device state change).
        InteropStubs=Sys4DirectSoundCom.WarmInteropStubs(bank.Device408);
        var catalog=Catalog=new Sys4NativeVfsPcmCatalog(vfs);
        // Diagnostic timing of each codec worker start (identity hashing + process start), recorded apart from the decode work (533 TITLE entry stall).
        // 535: one pre-started worker at Sound boot (native loads its codec library at boot); WorkerStartMs records the wait for the ready worker at each decoder creation.
        Workers=new Sys4NativeOggWorkerPool(()=>Sys4NativeOggCodecWorker.Start(worker,workerSha,codecDll,24,CodecDiagnostics.Add));
        // 535: prepared streams (verified transcript replay of an eligible first-buffer decode); without a prepared transcript a decoder gets a pool worker directly.
        Streams=new Sys4NativeOggPreparedStreams(Workers.Take,CodecDiagnostics.Add);
        var factory=new Sys4NativeOggSoundFactory(bank,()=>{var at=System.Diagnostics.Stopwatch.GetTimestamp();var started=Streams.CreateCodec();
            WorkerStartMs.Add((System.Diagnostics.Stopwatch.GetTimestamp()-at)*1000.0/System.Diagnostics.Stopwatch.Frequency);return started;},Diagnostics.Add);
        pcmSound=new Sys4NativeDirectSoundPcmSound(Protocol,bank,factory,Diagnostics.Add);
        // 00415A20 order: 00469DB0 selector, 0046DE80 PCM bind, 0048A0B0 SE bind and +414.
        Pcm=new Sys4NativePcmBgmBackend(new Sys4NativePcmInitialMusicTables(Sys4IndexReader.ReadNativeMusic(settings).PcmBackendWords)){MusicControl408=catalog.ResourceManager};
        Music=Config.SelectMusicBackend(Pcm);
        Pcm.Bind(pcmSound,catalog);
        Se=new Sys4NativeSeManager();Se.Bind(new object(),pcmSound,catalog);Se.Enabled414=Config.SeEnabled414;
        if(Config.AppliesMasterVolume)throw new NotSupportedException("Stored master volume reapply is not modelled.");
        }
        catch(Exception setup)
        {
            try{Dispose();}catch(Exception cleanup){throw new ConstructionCleanupFailure(this,setup,cleanup);}throw;
        }
    }
    // Dependency order is explicit. Failure retains this owner and the still-live
    // downstream resources/window; never destroy a borrowed main window or report
    // successful retirement after an unjoined bank/stream/worker.
    public void Dispose()
    {
        if(retired){if(retirementFailure!=null)throw new InvalidOperationException("Sound retirement previously failed.",retirementFailure);return;}
        retired=true;
        try
        {
            if(Bank!=null)for(var c=0;c<13;c++)if(Protocol.ReadKnownChannel(c)!=null)Protocol.Unload(c);
            // Preparation decoders still consult the bank's thread/precision
            // owner. Join/discard them before retiring that dependency.
            Streams?.Dispose();Bank?.Dispose();Workers?.Dispose();
            if(ownsWindow&&!DestroyWindow(window))throw new InvalidOperationException("Owned Sound fixture window retirement failed.");
        }
        catch(Exception e){retirementFailure=e;failedRetirements.Add(this);throw;}
    }
}
}
