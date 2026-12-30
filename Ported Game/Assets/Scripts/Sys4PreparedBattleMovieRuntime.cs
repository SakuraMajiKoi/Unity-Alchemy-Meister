#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Kamidori.Scripting;
using Kamidori.Vfs;

namespace Kamidori.Runtime
{
// Native graph and control work stays on owned worker threads. Load consumes
// already prepared immutable sources; no future gameplay/RNG is executed.
public sealed class Sys4PreparedBattleMovieRuntime : ISys4MovieRuntime, ISys4MovieHostWork, ISys4PreparedMovieSourceIdentity,ISys4AuthoredMoviePass,ISys4NativeMovieEffectsRuntime,ISys4NativeDirectMovieRuntime
{
    private sealed class Prepared
    {
        internal Sys4PreparedMovieFrames.Identity Key=null!;
        internal Sys4NativeMovieBridgeProbe Bridge=null!;
        internal double Stop;
        internal long Pass;
        internal byte[] Pixels=null!;
    }
    private sealed class Pool
    {
        internal Task<Prepared> Ready=null!;
        internal bool Leased;
        internal readonly Sys4NativeMovieBridgeProbe.Helper971 Helper=new();
    }
    private sealed class Playback
    {
        internal Prepared Prepared=null!;
        internal int Delay973;internal int? Attenuation973;
        internal Pool Pool=null!;
        internal Sys4MovieSurfaceBinding Binding=null!;
        internal Sys4PreparedMovieFrames.Identity PublicationKey=null!;
        internal Sys4PreparedNativeMoviePicture? CanonicalPicture;
        internal Sys4PreparedMovieLifecycle Lifecycle=null!;
        internal Sys4PreparedMovieAudio Audio=null!;
        internal byte[] Pixels=null!;
        internal Task Gain=Task.CompletedTask;
        internal int Flags;
        internal long Sequence=-1;
        internal int Ordinal;
        internal double SubmittedWall,RunMilliseconds,RunAcknowledgementMilliseconds;
        internal Sys4MovieControlTiming? RunTiming;
        internal uint ScheduledClock,SubmittedClock;
        internal bool TimingRecorded;
        internal long TimingOrder;
        internal double FirstRenderedWall;
        internal uint OnsetStart,OnsetDelay;
        internal Action NativeMute=null!;
        internal Func<Task<double>> NativeStop=null!;
        internal Func<double,Task> NativeSeek=null!;
    }
    private readonly Sys4Vm vm;
    private readonly IReadOnlyVfs vfs;
    private readonly string executable;
    private readonly bool muteResearch;
    internal Action<string>? Ran973; // the line of a movie that starts: what, where, when
    private readonly bool systemClock;
    private readonly Func<uint> managerClock;
    private Sys4NativeSurfaceGeometryRegistry? canonicalSources;
    private Sys4PreparedNativeSurfaceWriter? canonicalWriter;
    // Native00411A40@00411C4A samples this external clock for the whole
    // ascending movie pass. VM catch-up milliseconds are not its time source.
    [DllImport("winmm.dll",ExactSpelling=true)]
    private static extern uint timeGetTime();
    private readonly List<(long Order,string Text)> audioEvidence=new();
    private readonly List<Playback> timingHistory=new();
    private long evidenceOrder;
    //Diagnostic formatting belongs to explicit evidence retrieval, never the
    //first active movie callback. Scalar capture retains original event order.
    public List<string> TimingEvidence
    {
        get
        {
            var entries=new List<(long Order,string Text)>(audioEvidence);
            string N(double? value)=>value?.ToString("0.###",System.Globalization.CultureInfo.InvariantCulture)??"unknown";
            foreach(var playback in timingHistory)
                if(playback.TimingRecorded)
                    entries.Add((playback.TimingOrder,
                        $"movie_timing=load{playback.Ordinal}:resource{playback.Prepared.Key.ResourceId}:surface{playback.PublicationKey.SurfaceId}:system_clock{systemClock}:scheduled_clock{playback.ScheduledClock}:start_clock{playback.OnsetStart}:delay{playback.OnsetDelay}:submitted_clock{playback.SubmittedClock}:submit_ms{playback.SubmittedWall:0.###}:first_render_ms{playback.FirstRenderedWall:0.###}:run_worker_ms{playback.RunMilliseconds:0.###}:run_ack_ms{playback.RunAcknowledgementMilliseconds:0.###}:run_ms{N(playback.RunTiming?.RunMilliseconds)}:run_mute_ms{N(playback.RunTiming?.MuteMilliseconds)}:run_post_current_ms{N(playback.RunTiming?.PostCurrentMilliseconds)}:run_post_stop_ms{N(playback.RunTiming?.PostStopMilliseconds)}:run_post_rate_ms{N(playback.RunTiming?.PostRateMilliseconds)}"));
            entries.Sort((a,b)=>a.Order.CompareTo(b.Order));
            var lines=new List<string>(entries.Count);foreach(var entry in entries)lines.Add(entry.Text);
            return lines;
        }
    }
    // Operational spare permits instant replacement while a retired lease is
    // still completing Stop/Seek/Pause on its worker. Not authored timing.
    private const int PreparedLeasesPerSource=2;
    private readonly Dictionary<(int,int,int),List<Pool>> pools=new();
    private readonly Dictionary<int,Playback> playbacks=new();
    private readonly List<Sys4PreparedMovieLifecycle> orderedOwners=new();
    private Task<int>? managerWork;
    private Playback? directStart;
    private Task? modalCancellation;
    internal bool ProfileNativeFrameCosts {get;set;}
    internal long LastNativeMovieTicks {get;private set;}
    internal long LastNativeCopyTicks {get;private set;}
    internal long LastNativePublicationTicks {get;private set;}
    internal long LastNativePositionTicks {get;private set;}
    private Sys4NativeMovieWaitManagerPass? nativeWaitPass;
    private Func<uint>? nativeManagerClock;
    private uint nativePassClock;
    private int nativeEffectCursor=-1;
    private bool nativeEffectSubmitted;
    private readonly Action<Sys4PreparedMovieLifecycle> nativeSubmitted;
    private readonly Func<Sys4PreparedMovieLifecycle,bool> nativePosition;
    private readonly CancellationTokenSource cancellation=new();
    private long generation;
    private bool retiring;
    private Task? retirement;
    private readonly Dictionary<Sys4NativeMovieBridgeProbe,Task> bridgeRetirements=new();
    public int LoadCount {get;private set;}
    // 667 development-only first-use wait for sources admitted by DevelopmentWaitAllowed (FIELD map-effect plan); 0 disables.
    internal int DevelopmentLoadWaitMilliseconds{get;set;}
    internal Func<int,int,int,bool>? DevelopmentWaitAllowed{get;set;}
    internal readonly List<string> DevelopmentLoadWaits=new();
    // 964: a movie that plays once for every grown value, 330 ms apart (SHOWGROW D4@5E0: ten steps of 33 ms), and keeps every lease
    // until the last one ended. A start of its helper takes 150 to 500 ms, so two unused leases stay in preparation. Host bounds.
    internal int RepeatedResource964{get;set;}
    private const int RepeatedAhead964=2,RepeatedLeases964=16;
    private int legacyRunCount,nativeRunCount;
    public int RunCount => legacyRunCount+Volatile.Read(ref nativeRunCount);
    public int EofCount {get;private set;}
    public int PublishedFrameCount {get;private set;}
    // Read-only diagnostic of which HasPendingHostWork term holds (no state change).
    internal string PendingHostWorkReason=>string.Join(",",new[]{directStart!=null?"directStart":null,modalCancellation is {IsCompleted:false}?"modalCancellation":null,nativeEffectCursor>=0?"effectCursor"+nativeEffectCursor:null,
        nativeWaitPass?.Active==true?"waitPassActive":null,managerWork!=null?"managerWork":null}.Concat(playbacks.Where(p=>p.Value.Lifecycle.IsCurrent&&(p.Value.Lifecycle.Starting||p.Value.Lifecycle.NativeEffectsPending)).Select(p=>"slot"+p.Key+(p.Value.Lifecycle.Starting?":starting":"")+(p.Value.Lifecycle.NativeEffectsPending?":effects":""))).Where(x=>x!=null));
    public bool HasPendingHostWork => directStart!=null||modalCancellation is {IsCompleted:false}||nativeEffectCursor>=0||nativeWaitPass?.Active==true||managerWork!=null || playbacks.Values.Any(p=>p.Lifecycle.IsCurrent&&(p.Lifecycle.Starting||p.Lifecycle.NativeEffectsPending));
    // Read-only: current playbacks in the ctx+56E60 movie bank that native sound-setting propagation would visit (662).
    internal int CurrentPlaybackCount=>playbacks.Values.Count(p=>p.Lifecycle.IsCurrent);
    public bool DeferInstructionContinuation=>true;
    public Sys4PreparedBattleMovieRuntime(Sys4Vm vm,IReadOnlyVfs vfs,string executable,bool muteResearch=false,bool systemClock=false,
        Func<uint>? managerClock=null)
    {this.vm=vm;this.vfs=vfs;this.executable=executable;this.muteResearch=muteResearch;this.systemClock=systemClock;
        this.managerClock=managerClock??timeGetTime;nativeSubmitted=_=>{};nativePosition=AdvancePlayback;}

    internal void EnableNativeGraphicsWait(Func<uint> captureClock)
    {
        if(captureClock==null)throw new ArgumentNullException(nameof(captureClock));
        if(nativeWaitPass!=null||LoadCount!=0||managerWork!=null||retiring)
            throw new InvalidOperationException("Native movie wait policy must be prepared before movie ownership begins.");
        nativeManagerClock=captureClock;nativeWaitPass=new Sys4NativeMovieWaitManagerPass(vm.RenderState.MovieState);
        nativeWaitPass.Advance(orderedOwners,0,false,nativeSubmitted,nativePosition);
    }
    //Explicit internal preparation mode. Production VM0x236/factory/save path
    //does not select it until its complete native presentation contract closes.
    internal void EnableCanonicalPictures(Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeSurfaceWriter writer)
    {
        if(canonicalSources!=null||LoadCount!=0||retiring||nativeWaitPass==null||HasPendingHostWork||
            !vm.OwnsNativeSourceTable(sources)||!sources.SourceSetupAllowed||!writer.IsOwnedBy(sources))
            throw new InvalidOperationException("Canonical movie mode requires prepared same VM/source/native manager before loading.");
        canonicalSources=sources;canonicalWriter=writer;
    }
    internal void QueryNativeFrameSignals(out bool newPicture,out bool copyInterlocked)
    {
        if(nativeWaitPass==null)throw new InvalidOperationException("Native movie frame signals are unavailable.");
        if(directStart!=null)throw new InvalidOperationException("Native frame signals cannot cross direct Run acknowledgment.");
        nativeWaitPass.QueryCachedFrameSignals(out newPicture,out copyInterlocked);
    }
    //Internal prepared backend service, not a VM20F/modal implementation.
    //Native20F marks presence only after direct689C0 has returned.
    internal bool DirectStartPending=>directStart!=null;
    void ISys4NativeDirectMovieRuntime.SubmitNativeDirectStart(int slot,int flags)=>SubmitNativeDirectStart(slot,flags);
    bool ISys4NativeDirectMovieRuntime.CompleteNativeDirectStart()=>CompleteNativeDirectStart();
    bool ISys4NativeDirectMovieRuntime.OwnsCanonicalDestination(Sys4Vm candidate,Sys4NativeSurfaceGeometryRegistry? table,int slot)=>OwnsCanonicalDestination(candidate,table,slot);
    internal void SubmitNativeDirectStart(int surfaceId,int flags)
    {
        if(retiring||nativeWaitPass==null||canonicalSources==null||HasPendingHostWork)
            throw new InvalidOperationException("Direct native Run requires inactive prepared canonical movie bank.");
        if((flags&1)!=0)throw new NotSupportedException("Direct backend loop manager remains unrecovered.");
        if(!playbacks.TryGetValue(surfaceId,out var playback)||!playback.Lifecycle.IsCurrent)
            throw new InvalidOperationException("Direct native Run requires current prepared movie owner.");
        playback.Flags=flags;
        if(!playback.Lifecycle.SubmitNativeDirectStart(flags))throw new InvalidOperationException("Direct native Run interface unavailable.");
        directStart=playback;
    }
    internal bool CompleteNativeDirectStart()
    {
        var playback=directStart??throw new InvalidOperationException("No direct native Run acknowledgment pending.");
        if(retiring||!playback.Lifecycle.IsCurrent)throw new InvalidOperationException("Direct native Run owner retired.");
        if(playback.Lifecycle.Starting&&!playback.Lifecycle.CompleteStart())return false;
        if(playback.Lifecycle.CompletedRunHresult==null)throw new InvalidOperationException("Direct native Run has no completed result.");
        vm.RenderState.MovieState.MarkNativePresence();directStart=null;return true;
    }
    internal bool OwnsCanonicalDestination(Sys4Vm candidate,Sys4NativeSurfaceGeometryRegistry? table,int slot)=>
        ReferenceEquals(candidate,vm)&&canonicalSources!=null&&ReferenceEquals(canonicalSources,table)&&
        canonicalSources.SourceSetupAllowed&&canonicalSources.TryReadTextSource(slot,out var geometry)&&geometry!=null&&geometry.NativeKind418==0;
    void ISys4NativeModalMovieBank.ValidateModalBank()
    {
        if(retiring||canonicalSources==null||nativeWaitPass==null||HasPendingHostWork)
            throw new InvalidOperationException("Native modal scan requires completed canonical movie bank.");
        vm.RenderState.MovieState.ValidatePreparedNativeOwners(orderedOwners);
    }
    bool ISys4NativeModalMovieBank.HasModalOwner(int slot)=>vm.RenderState.MovieState.TryGet(slot,out _);
    Task ISys4NativeModalMovieBank.CancelModalOwner(int slot)
    {
        if(retiring||canonicalSources==null||nativeWaitPass==null||HasPendingHostWork||
            !playbacks.TryGetValue(slot,out var playback)||!playback.Lifecycle.IsCurrent)
            throw new InvalidOperationException("Native modal cancellation requires current completed movie owner.");
        //00407BE0: test scheduled430 when424, otherwise retained440.
        //Only flags&5==4 query fresh StopTime and seek EXACTLY to stop.
        //No muted volume, stop-minus0.001, pending Run or invented EOF.
        if(!playback.Lifecycle.QueryNativeGraphicsWaitPending())return Task.CompletedTask;
        modalCancellation=CancelNativeModal(playback);return modalCancellation;
    }
    private async Task CancelNativeModal(Playback playback)
    {
        var stop=await playback.NativeStop().ConfigureAwait(false);
        if(retiring||!playback.Lifecycle.IsCurrent)return;
        await playback.NativeSeek(stop).ConfigureAwait(false);
    }
    bool ISys4NativeMovieWaitRuntime.QueryNativeGraphicsWaitPending()
    {
        if(HasPendingHostWork)throw new InvalidOperationException("Native graphics wait cannot cross outstanding movie work.");
        return (nativeWaitPass??throw new InvalidOperationException("Native movie wait policy is unavailable.")).QueryCachedGraphicsWaitPending();
    }

    public Task PrepareCurrentUnitsAsync()
    {
        var catalog=new Sys4BattleMovieCatalog(Sys4ScriptParser.Parse(vfs.ReadAllBytes("BTANINIT.BIN")));
        return PrepareSourcesAsync(catalog.CurrentUnitSources(vm));
    }
    // 541: per-source readiness (the leases of one source), so a host waits for exactly the sources a battle needs, not every pool in flight.
    internal bool HasPool(Sys4BattleMovieCatalog.Source source)=>pools.ContainsKey((source.ResourceId,source.Width,source.Height));
    internal Task SourceReady(Sys4BattleMovieCatalog.Source source)
        =>pools.TryGetValue((source.ResourceId,source.Width,source.Height),out var leases)?Task.WhenAll(leases.Select(p=>p.Ready)):throw new InvalidOperationException("Movie source has no prepared pool.");
    internal Task PrepareSourcesAsync(IReadOnlyList<Sys4BattleMovieCatalog.Source> sources)=>PrepareSourcesAsync(sources,PreparedLeasesPerSource);
    // 666: FIELD map-effect movies play one at a time into surface 42 and a returned lease re-prepares its own bridge, so they use one lease per source
    // (every extra live helper slows later bridge starts; 48 extra live helpers timed out first frames in the player, 666F/H).
    internal Task PrepareSourcesAsync(IReadOnlyList<Sys4BattleMovieCatalog.Source> sources,int leasesPerSource)
    {
        if(leasesPerSource<1||leasesPerSource>PreparedLeasesPerSource)throw new ArgumentOutOfRangeException(nameof(leasesPerSource));
        if(retiring)throw new InvalidOperationException("Movie runtime retired.");
        foreach(var source in sources)
        {
            var key=(source.ResourceId,source.Width,source.Height);
            if(pools.ContainsKey(key))continue;
            var leases=new List<Pool>();
            for(var n=0;n<leasesPerSource;n++)leases.Add(NewPool971(source));
            pools.Add(key,leases);
        }
        return Task.WhenAll(pools.Values.SelectMany(p=>p).Select(p=>p.Ready));
    }
    internal int FirstPacketMilliseconds971{get;set;}=Sys4NativeMovieBridgeProbe.FirstPacketMilliseconds;
    private Pool NewPool971(Sys4BattleMovieCatalog.Source source)
    {var pool=new Pool();pool.Ready=Prepare(source,checked(++generation),pool.Helper);return pool;}
    private async Task<Prepared> Prepare(Sys4BattleMovieCatalog.Source source,long epoch,Sys4NativeMovieBridgeProbe.Helper971 helper)
    {
        var data=await Task.Run(()=>
        {
            var entry=vfs.ResolveNumeric(source.ResourceId);var bytes=entry.ReadAllBytes();
            var sha=BitConverter.ToString(Sys4Sha256Bytes961.Hash(bytes)).Replace("-","");
            return (entry.LogicalId,bytes,sha);
        },cancellation.Token).ConfigureAwait(false);
        var key=new Sys4PreparedMovieFrames.Identity(data.LogicalId,data.sha,source.ResourceId,0,epoch,source.Width,source.Height);
        var bridge=await Sys4NativeMovieBridgeProbe.PrepareOwned971(executable,key,data.bytes,cancellation.Token,systemClock,helper,FirstPacketMilliseconds971).ConfigureAwait(false);
        try
        {
            var query=await bridge.ControlAsync(key,0).ConfigureAwait(false);
            var pixels=new byte[checked(key.Width*key.Height*4)];
            if(!bridge.CopyPlaybackPass(key,bridge.PlaybackPass,pixels,true,out _,out _))
                throw new InvalidOperationException("Completed native preparation lacks matching preroll.");
            WarmCanonicalPublication(key,pixels);helper.Bridge=bridge;
            return new Prepared{Key=key,Bridge=bridge,Stop=query.Stop,Pass=bridge.PlaybackPass,Pixels=pixels};
        }
        catch{await bridge.RetireAsync().ConfigureAwait(false);throw;}
    }
    private static void WarmCanonicalPublication(Sys4PreparedMovieFrames.Identity key,byte[] pixels)
    {
        // Exercise only pure managed media plumbing on an isolated owner during
        // preparation. No gameplay VM, script, clock advance or native Run.
        var renderer=new Sys4RenderState();
        renderer.CreateTexture(key.SurfaceId,key.Width,key.Height,0);
        var binding=renderer.BindMoviePixelSource(key.SurfaceId,key.SourceIdentity,key.PayloadSha256,key.ResourceId);
        var owner=renderer.MovieState.BindPreparedMovie(key.SurfaceId,key.ResourceId,true);
        var lifecycle=new Sys4PreparedMovieLifecycle(renderer,owner,binding,
            (Func<Task<int>>)(()=>throw new InvalidOperationException("Preparation must never start a movie.")),()=>Task.CompletedTask);
        if(!lifecycle.Publish(binding.Key,pixels))throw new InvalidOperationException("Isolated prepared publication failed.");
        var audio=new Sys4PreparedMovieAudio(renderer.MovieState,owner,_=>{});
        audio.SetEnabled(false);audio.SetVolume(0);
        lifecycle.Retire(0).GetAwaiter().GetResult(); // Pure synchronous completed cleanup only.
    }
    public void Load(int resourceId,int surfaceId)
    {
        if(retiring)throw new InvalidOperationException("Movie runtime retired.");
        if(nativeWaitPass!=null&&HasPendingHostWork)throw new InvalidOperationException("Movie load cannot mutate an outstanding native manager bank.");
        if(playbacks.TryGetValue(surfaceId,out var old)&&old.Lifecycle.IsCurrent)
            throw new NotSupportedException("Live movie reload requires native reload recovery.");
        int width,height;Sys4NativeSurfaceGeometry? geometry=null;
        if(canonicalSources!=null)
        {
            if(!canonicalSources.SourceSetupAllowed||!canonicalSources.TryReadTextSource(surfaceId,out geometry)||geometry==null||geometry.NativeKind418!=0)
                throw new InvalidOperationException("Prepared canonical movie destination absent or unavailable.");
            canonicalWriter!.RequireTextBinding(surfaceId,geometry);width=geometry.Width;height=geometry.Height;
        }
        else
        {
            if(!vm.RenderState.TryGetTexture(surfaceId,out var texture))throw new InvalidOperationException("Movie destination absent.");
            width=texture.Width;height=texture.Height;
        }
        pools.TryGetValue((resourceId,width,height),out var leases);
        Pool? pool=null;
        if(leases!=null)
            foreach(var candidate in leases)
                if(!candidate.Leased&&candidate.Ready.IsCompleted){pool=candidate;break;}
        if(pool==null&&DevelopmentLoadWaitMilliseconds>0&&DevelopmentWaitAllowed!=null&&DevelopmentWaitAllowed(resourceId,width,height))
        {
            // 667 development profile only: a FIELD source still in background preparation (or not yet started) is prepared/awaited here once,
            // bounded, and the pause is recorded. Default sessions keep the strict refusal below.
            var watch=System.Diagnostics.Stopwatch.StartNew();
            if(leases==null){PrepareSourcesAsync(new[]{new Sys4BattleMovieCatalog.Source(resourceId,width,height)},1);pools.TryGetValue((resourceId,width,height),out leases);}
            var pending=leases!.Find(candidate=>!candidate.Leased);
            if(pending==null){pending=NewPool971(new Sys4BattleMovieCatalog.Source(resourceId,width,height));leases.Add(pending);} // 963: every lease plays (one movie per grown value)
            if(pending!=null&&pending.Ready.Wait(DevelopmentLoadWaitMilliseconds)&&pending.Ready.Status==TaskStatus.RanToCompletion)pool=pending;
            DevelopmentLoadWaits.Add(resourceId+":"+Math.Round(watch.Elapsed.TotalMilliseconds)+"ms"+(pool==null?":timeout":""));
        }
        if(pool==null)
            throw new InvalidOperationException($"Authored movie source not ready: resource={resourceId}, surface={surfaceId}, dimensions={width}x{height}, loads={LoadCount}, eof={EofCount}, leases={leases?.Count??0}.");
        var prepared=pool.Ready.GetAwaiter().GetResult();pool.Leased=true;
        if(resourceId==RepeatedResource964&&resourceId>0)
            for(int free=leases!.Count(p=>!p.Leased);free<RepeatedAhead964&&leases!.Count<RepeatedLeases964;free++)
                leases.Add(NewPool971(new Sys4BattleMovieCatalog.Source(resourceId,width,height)));
        if(nativeWaitPass!=null&&!prepared.Bridge.SupportsNativeSegmentControls)
        {pool.Leased=false;throw new NotSupportedException("Native movie wait/effect mode requires prepared KMB4 controls.");}
        Sys4MovieRecord owner;
        var playback=new Playback{Prepared=prepared,Pool=pool,Pixels=prepared.Pixels};
        if(canonicalSources!=null)
        {
            owner=vm.BindPreparedCanonicalMovie(canonicalSources,surfaceId,geometry!,resourceId);
            playback.PublicationKey=new Sys4PreparedMovieFrames.Identity(prepared.Key.SourceIdentity,prepared.Key.PayloadSha256,
                resourceId,surfaceId,owner.SourceEpoch,width,height);
            playback.CanonicalPicture=new Sys4PreparedNativeMoviePicture(vm,owner,canonicalSources,geometry!,canonicalWriter!,
                playback.PublicationKey,width,height);
            playback.Lifecycle=new Sys4PreparedMovieLifecycle(vm.RenderState,owner,playback.CanonicalPicture,()=>Start(playback),()=>Return(playback));
            playback.Lifecycle.ServiceNativePicture=()=>PublishLatest(playback);
            canonicalSources.BindMovieRetirementForSetup(surfaceId,geometry!,()=>{_ = playback.Lifecycle.DetachForSourceRelease();});
        }
        else
        {
            playback.Binding=vm.RenderState.BindMoviePixelSource(surfaceId,prepared.Key.SourceIdentity,prepared.Key.PayloadSha256,resourceId);
            playback.PublicationKey=playback.Binding.Key;
            owner=vm.RenderState.MovieState.BindPreparedMovie(surfaceId,resourceId,true);
            playback.Lifecycle=new Sys4PreparedMovieLifecycle(vm.RenderState,owner,playback.Binding,()=>Start(playback),()=>Return(playback));
        }
        playback.Audio=new Sys4PreparedMovieAudio(vm.RenderState.MovieState,owner,
            attenuation=>{int given=muteResearch?-10000:attenuation;playback.Attenuation973=given;playback.Gain=ApplyGain(playback.Gain,prepared,given);});
        playback.NativeMute=()=>playback.Audio.SetVolume(0);
        playback.NativeStop=()=>prepared.Bridge.QueryNativeStopSecondsAsync(prepared.Key);
        playback.NativeSeek=async seconds=>{await playback.Gain.ConfigureAwait(false);await prepared.Bridge.SeekNativeSecondsAsync(prepared.Key,seconds).ConfigureAwait(false);};
        //Decoded preroll delivery does not prove native DoRenderSample. The new
        //canonical path retains existing texture until an actual rendered callback.
        if(playback.CanonicalPicture==null&&!playback.Lifecycle.Publish(playback.PublicationKey,playback.Pixels))
            throw new InvalidOperationException("Prepared preroll ownership differs.");
        playbacks[surfaceId]=playback;LoadCount++;playback.Ordinal=LoadCount;
        timingHistory.Add(playback);
        var index=0;
        while(index<orderedOwners.Count&&orderedOwners[index].SurfaceId<surfaceId)index++;
        if(index<orderedOwners.Count&&orderedOwners[index].SurfaceId==surfaceId)
            orderedOwners[index]=playback.Lifecycle;
        else orderedOwners.Insert(index,playback.Lifecycle);
    }
    private static async Task ApplyGain(Task prior,Prepared source,int attenuation)
    {
        await prior.ConfigureAwait(false);
        await source.Bridge.ControlAsync(source.Key,11,attenuation).ConfigureAwait(false);
    }
    private async Task<int> Start(Playback playback)
    {
        await playback.Gain.ConfigureAwait(false);
        playback.SubmittedWall=1000.0*System.Diagnostics.Stopwatch.GetTimestamp()/System.Diagnostics.Stopwatch.Frequency;
        playback.SubmittedClock=unchecked((uint)vm.TimerState.VirtualTimeMilliseconds);
        Ran973?.Invoke("CANONICAL_MOVIE973_RUN resource="+playback.PublicationKey.ResourceId+" surface="+playback.PublicationKey.SurfaceId+" flags="+playback.Flags+
            " delay="+playback.Delay973+" attenuation="+playback.Attenuation973+" clockMs="+playback.SubmittedClock+" wallMs="+playback.SubmittedWall.ToString("F0",System.Globalization.CultureInfo.InvariantCulture));
        var reply=await (nativeWaitPass!=null?playback.Prepared.Bridge.RunNativeAsync(playback.Prepared.Key,playback.Flags):
            playback.Prepared.Bridge.ControlAsync(playback.Prepared.Key,3,playback.Flags)).ConfigureAwait(false);
        playback.RunAcknowledgementMilliseconds=1000.0*System.Diagnostics.Stopwatch.GetTimestamp()/System.Diagnostics.Stopwatch.Frequency-playback.SubmittedWall;
        playback.RunMilliseconds=reply.WorkerMilliseconds;playback.RunTiming=reply.Timing;
        if(nativeWaitPass!=null)Interlocked.Increment(ref nativeRunCount);
        return reply.Hresult;
    }
    private Task Return(Playback playback)
    {
        if(retiring)return RetireBridge(playback.Prepared.Bridge);
        // Install future stopped preparation immediately, but keep lease closed
        // until a completed Stop/Seek/Pause reply and exact pass preroll exist.
        var ready=Reprepare(playback.Prepared);
        playback.Pool.Ready=ready;playback.Pool.Leased=false;
        return ready;
    }
    private async Task<Prepared> Reprepare(Prepared prepared)
    {
        var reply=await prepared.Bridge.ControlAsync(prepared.Key,7).ConfigureAwait(false);
        var pixels=prepared.Pixels;
        while(!prepared.Bridge.CopyPlaybackPass(prepared.Key,reply.PlaybackPass,pixels,true,out _,out _))
            await Task.Delay(1,cancellation.Token).ConfigureAwait(false);
        prepared.Pass=reply.PlaybackPass;prepared.Stop=reply.Stop;return prepared;
    }
    public void Configure(int surfaceId,int flags,Sys4AudioState audio)
    {
        var playback=playbacks[surfaceId];
        int Bank(int category){audio.TryGetNativeVolumeBank(category,out var value);return value;}
        int Enable(string name)
        {
            if(name=="sound.Music"&&audio.TryGetNativeStoredMusic(out var storedMusic))return storedMusic; // Sys4MovieAudioPolicy compares the stored selector >=0.
            var category=name=="sound.Music"?1:name=="sound.SE"?2:name=="sound.Voice"?3:4;
            audio.TryGetNativeEnableBank(category,out var value);return value;
        }
        // Constructor00471270 set.DependMovieSound=1; no installed INI override
        // exists in current source. Generic runtime INI persistence remains open.
        playback.Audio.Configure(flags,()=>1,Enable,()=>Bank(0),Bank);
        vm.RenderState.MovieState.TryGet(surfaceId,out var owner);
        audioEvidence.Add((++evidenceOrder,$"movie_audio=load{playback.Ordinal}:surface{surfaceId}:flags{flags}:master{Bank(0)}:music{Bank(1)}:requested{owner.RequestedSoundVolume}:enabled{owner.SoundEnabled}:research_muted{muteResearch}:bgm_fades{audio.BgmFadeRequestCount}:voice_fades{audio.VoiceFadeRequestCount}:keep_music{audio.KeepMusicVolume}"));
    }
    public void Schedule(int surfaceId,int flags,int rawDelay)
    {
        var playback=playbacks[surfaceId];playback.Flags=flags;
        playback.ScheduledClock=unchecked((uint)vm.TimerState.VirtualTimeMilliseconds);playback.Delay973=rawDelay;
        if(!playback.Lifecycle.Schedule(flags,rawDelay))throw new InvalidOperationException("Movie schedule owner stale.");
        vm.RenderState.MovieState.MarkNativePresence(); //00421EF1 after successful load/configure/schedule.
    }
    public double QueryCurrentSeconds(int surfaceId)
        => throw new NotSupportedException("Live VM current query requires completed per-opcode observation.");
    public string LoadedPayloadSha256(int resourceId,int surfaceId)
    {
        var playback=playbacks[surfaceId];
        if(!playback.Lifecycle.IsCurrent||playback.Prepared.Key.ResourceId!=resourceId)
            throw new InvalidOperationException("Loaded movie source identity differs.");
        return playback.Prepared.Key.PayloadSha256;
    }
    public double QueryStopSeconds(int surfaceId)
    {
        var playback=playbacks[surfaceId];
        if(playback.Lifecycle.Starting)throw new NotSupportedException("VM Stop query during outstanding Run is unproved.");
        return playback.Prepared.Stop; // Completed immutable paused native metadata.
    }
    public void Update(uint clock,bool startEligible)
    {
        if(directStart!=null)throw new InvalidOperationException("Complete direct native Run before manager traversal.");
        if(modalCancellation is {IsCompleted:false})throw new InvalidOperationException("Complete native modal cancellation before manager traversal.");
        modalCancellation?.GetAwaiter().GetResult();modalCancellation=null;
        if(nativeWaitPass!=null)
        {
            if(retiring)throw new InvalidOperationException("Native movie manager is retired.");
            AdvanceNativeEffectBank();
            if(nativeEffectCursor>=0)return;
            // Preserve one captured clock and slot cursor across asynchronous
            // Run acknowledgments. Even a fully retired bank needs its next
            // pass to clear the pre-EOF pending observation.
            if(!nativeWaitPass.Active)nativePassClock=nativeManagerClock!();
            if(ProfileNativeFrameCosts){
                LastNativeCopyTicks=LastNativePublicationTicks=LastNativePositionTicks=0;
                var began=System.Diagnostics.Stopwatch.GetTimestamp();
                try{nativeWaitPass.Advance(orderedOwners,nativePassClock,startEligible,nativeSubmitted,nativePosition);}
                finally{LastNativeMovieTicks=System.Diagnostics.Stopwatch.GetTimestamp()-began;}
            }else nativeWaitPass.Advance(orderedOwners,nativePassClock,startEligible,nativeSubmitted,nativePosition);
            return;
        }
        if(LoadCount==EofCount)return;
        // Savev4 records completed backend observations at the supplied VM
        // update ordinal/clock. Replay consumes those inputs without wall time.
        if(managerWork==null)
            managerWork=Sys4PreparedMovieManagerPass.ExecuteAsync(orderedOwners,managerClock(),startEligible);
        if(!managerWork.IsCompleted)return;
        legacyRunCount+=managerWork.GetAwaiter().GetResult();managerWork=null;
        foreach(var owner in orderedOwners)owner.CompleteStart();
        // Native Run blocks the host before its next script/frame pass. Keep
        // COM asynchronous, but do not expose a false stopped status to scripts.
        if(HasPendingHostWork)return;
        foreach(var playback in playbacks.Values)
        {
            var lifecycle=playback.Lifecycle;if(!lifecycle.IsCurrent)continue;
            AdvancePlayback(lifecycle);
        }
    }
    internal void BeginNativeEffectCompletion()
    {
        if(nativeWaitPass==null||nativeWaitPass.Active||HasPendingHostWork)
            throw new InvalidOperationException("Native effect completion requires a completed owned movie manager pass.");
        nativeEffectCursor=0;nativeEffectSubmitted=false;
        AdvanceNativeEffectBank();
    }
    private void AdvanceNativeEffectBank()
    {
        while(nativeEffectCursor>=0&&nativeEffectCursor<orderedOwners.Count)
        {
            var owner=orderedOwners[nativeEffectCursor];
            if(!owner.IsCurrent){nativeEffectCursor++;nativeEffectSubmitted=false;continue;}
            var playback=playbacks[owner.SurfaceId];
            if(!nativeEffectSubmitted)
            {
                nativeEffectSubmitted=true;
                owner.CompleteNativeEffects(playback.NativeMute,playback.NativeStop,playback.NativeSeek);
            }
            owner.AdvanceNativeEffects();
            if(owner.NativeEffectsPending)return;
            owner.NativeEffectsCompletion!.GetAwaiter().GetResult();
            nativeEffectCursor++;nativeEffectSubmitted=false;
        }
        nativeEffectCursor=-1;
    }
    bool ISys4NativeMovieEffectsRuntime.NativeGraphicsWaitEnabled=>nativeWaitPass!=null;
    void ISys4NativeMovieEffectsRuntime.BeginNativeEffectCompletion()=>BeginNativeEffectCompletion();
    private bool AdvancePlayback(Sys4PreparedMovieLifecycle lifecycle)
    {
            var began=ProfileNativeFrameCosts?System.Diagnostics.Stopwatch.GetTimestamp():0;
            var playback=playbacks[lifecycle.SurfaceId];
            if(!ReferenceEquals(playback.Lifecycle,lifecycle))throw new InvalidOperationException("Native movie lifecycle slot changed during manager pass.");
            var source=playback.Prepared;
            var firstWall=source.Bridge.FirstRenderedWallMilliseconds;
            if(!playback.TimingRecorded&&firstWall!=0)
            {
                playback.TimingRecorded=true;
                playback.TimingOrder=++evidenceOrder;playback.FirstRenderedWall=firstWall;
                playback.OnsetStart=lifecycle.StartMilliseconds;playback.OnsetDelay=lifecycle.DelayMilliseconds;
            }
            if(playback.CanonicalPicture==null)PublishLatest(playback);
            var position=source.Bridge.Snapshot(); // Fresh completed worker GetCurrent/GetStop, no host timer.
            if(lifecycle.ObserveNonloopPosition(position.Current,position.Stop))EofCount++;
            if(ProfileNativeFrameCosts)LastNativePositionTicks+=System.Diagnostics.Stopwatch.GetTimestamp()-began;
            return true;
    }
    private void PublishLatest(Playback playback)
    {
        var source=playback.Prepared;
        var began=ProfileNativeFrameCosts?System.Diagnostics.Stopwatch.GetTimestamp():0;
        var copied=source.Bridge.CopyPlaybackPass(source.Key,source.Pass,playback.Pixels,false,out var sequence,out _);
        if(ProfileNativeFrameCosts)LastNativeCopyTicks+=System.Diagnostics.Stopwatch.GetTimestamp()-began;
        if(copied&&sequence!=playback.Sequence){
            began=ProfileNativeFrameCosts?System.Diagnostics.Stopwatch.GetTimestamp():0;
            if(playback.Lifecycle.Publish(playback.PublicationKey,playback.Pixels)){playback.Sequence=sequence;PublishedFrameCount++;}
            if(ProfileNativeFrameCosts)LastNativePublicationTicks+=System.Diagnostics.Stopwatch.GetTimestamp()-began;
        }
    }
    // 974: nothing is under way that a retirement would have to wait for, except the end of the helper processes: RetireAsync has then done its
    // whole part on this runtime, its VM and its pictures when it returns.
    internal bool OnlyHelpersLeft974
    {
        get
        {
            if(retirement!=null||modalCancellation!=null||managerWork!=null&&!managerWork.IsCompletedSuccessfully)return false;
            foreach(var leases in pools.Values)foreach(var pool in leases)if(!pool.Ready.IsCompleted)return false;return true;
        }
    }
    public Task RetireAsync()
    {
        if(retirement!=null)return retirement;
        retiring=true;cancellation.Cancel();
        retirement=RetireAll();return retirement;
    }
    private Task RetireBridge(Sys4NativeMovieBridgeProbe bridge)
    {
        TaskCompletionSource<object?> completion;
        lock(bridgeRetirements)
        {
            if(bridgeRetirements.TryGetValue(bridge,out var existing))return existing;
            completion=new(TaskCreationOptions.RunContinuationsAsynchronously);
            bridgeRetirements.Add(bridge,completion.Task);
        }
        // Mono may run a canceled control continuation inside RetireAsync.
        // Publish the shared task before calling that reentrant boundary.
        _=FinishBridgeRetirement(bridge,completion);
        return completion.Task;
    }
    private static async Task FinishBridgeRetirement(Sys4NativeMovieBridgeProbe bridge,TaskCompletionSource<object?> completion)
    {
        try{await bridge.RetireAsync().ConfigureAwait(false);completion.TrySetResult(null);}
        catch(OperationCanceledException){completion.TrySetCanceled();}
        catch(Exception error){completion.TrySetException(error);}
    }
    private async Task RetireAll()
    {
        var errors=new List<Exception>();
        var leases=new List<Task>();
        if(modalCancellation!=null)
            try{await modalCancellation.ConfigureAwait(false);}catch(Exception error){errors.Add(error);}
        if(managerWork!=null)
            try{await managerWork.ConfigureAwait(false);}catch(Exception error){errors.Add(error);}
        if(nativeWaitPass!=null)
        {
            foreach(var playback in playbacks.Values)leases.Add(playback.Lifecycle.Retire(0));
        }
        foreach(var playback in playbacks.Values)
            if(playback.Lifecycle.IsCurrent)
            {
                if(playback.CanonicalPicture!=null)leases.Add(playback.Lifecycle.Retire(0));
                else
                {
                    vm.RenderState.RetireMoviePixels(playback.Binding,0);
                    vm.RenderState.MovieState.Retire(playback.PublicationKey.SurfaceId);
                }
            }
        var bridges=new HashSet<Sys4NativeMovieBridgeProbe>();
        foreach(var playback in playbacks.Values)bridges.Add(playback.Prepared.Bridge);
        // Cancel already submitted control requests before joining their lease
        // continuations. No stale owner can issue its next seek/Run afterward.
        if(nativeWaitPass!=null)foreach(var bridge in bridges)_=RetireBridge(bridge);
        var unprepared=new List<(int Resource,Pool Pool,Exception Error)>();var settled=new List<Exception>();
        foreach(var source in pools)
            foreach(var pool in source.Value)
            {
                try{await pool.Ready.ConfigureAwait(false);}catch(Exception error){unprepared.Add((source.Key.Item1,pool,error));}
                // Also when a returned lease failed or was cancelled while it prepared its next pass: its helper still runs.
                if(pool.Helper.Bridge!=null)bridges.Add(pool.Helper.Bridge);
            }
        try{await Task.WhenAll(bridges.Select(RetireBridge)).ConfigureAwait(false);}
        finally
        {
            cancellation.Dispose();
            // 971: nobody can ask for these movies any more. A preparation that failed is no failed retirement, once its helper is proved
            // gone. Whoever needed the movie in the live session has met the same error there (Load, SourceReady).
            var report=new System.Text.StringBuilder();
            foreach(var (resource,pool,error) in unprepared)
                if(pool.Helper.Owned)errors.Add(new InvalidOperationException("Movie preparation "+resource+" ended, but its helper process "+pool.Helper.ProcessId+" is not proved retired.",error));
                else
                {
                    settled.Add(error);if(error is OperationCanceledException)continue;
                    RetiredPreparationFailures971++;report.Append("\n resource=").Append(resource).Append(" helperRetired=True ").Append(error);
                }
            if(report.Length!=0)Report971("MOVIE_PREPARATION971_FAILED_BEFORE_RETIREMENT count="+RetiredPreparationFailures971+report);
        }
        foreach(var lease in leases)
            try{await lease.ConfigureAwait(false);}catch(OperationCanceledException){}catch(Exception error){if(!settled.Contains(error))errors.Add(error);} // the same preparation, seen by its lease
        if(errors.Count!=0)throw new AggregateException("Movie preparation failed before joined retirement.",errors);
    }
    internal int RetiredPreparationFailures971{get;private set;}
    private static void Report971(string text)
    {
#if UNITY_5_3_OR_NEWER
        UnityEngine.Debug.LogWarning(text);
#else
        Console.Error.WriteLine(text);
#endif
    }
}
}
