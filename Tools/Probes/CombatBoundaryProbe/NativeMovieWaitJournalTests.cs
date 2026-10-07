using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeMovieWaitJournalTests
{
    private sealed class EffectBackend : ISys4MovieRuntime,ISys4NativeMovieEffectsRuntime,ISys4MovieHostWork
    {
        private readonly Sys4Vm vm;
        internal int Effects;internal bool Immediate;
        internal EffectBackend(Sys4Vm vm)=>this.vm=vm;
        public bool NativeGraphicsWaitEnabled=>true;
        public bool HasPendingHostWork{get;private set;}
        public bool QueryNativeGraphicsWaitPending()=>true;
        public void BeginNativeEffectCompletion()
        {
            Effects++;HasPendingHostWork=!Immediate;
            foreach(var owner in vm.RenderState.MovieState.Movies.Values)
                if(((owner.NativePendingStart424?owner.NativeScheduledFlags430:owner.NativeRetainedFlags440??0)&5)==4)
                    owner.RequestedSoundVolume=0;
            if(Immediate)Update(0,true);
        }
        public void Load(int resource,int surface)=>vm.RenderState.MovieState.BindPreparedMovie(surface,resource,true);
        public void Configure(int surface,int flags,Sys4AudioState audio){}
        public void Schedule(int surface,int flags,int delay)
        {
            vm.RenderState.MovieState.TryGet(surface,out var owner);
            owner.NativeScheduledFlags430=flags;owner.NativeDelay428=unchecked((uint)delay);owner.NativePendingStart424=true;
        }
        public double QueryCurrentSeconds(int surface)=>throw new Exception("Unexpected query");
        public double QueryStopSeconds(int surface)=>throw new Exception("Unexpected query");
        public void Update(uint clock,bool eligible)
        {
            foreach(var owner in vm.RenderState.MovieState.Movies.Values)
            {
                owner.NativePendingStart424=false;owner.NativeRetainedFlags440=owner.NativeScheduledFlags430;
                vm.RenderState.MovieState.BeginBackendPlayback(owner.SurfaceId);
            }
            HasPendingHostWork=false;
        }
    }
    private sealed class Backend : ISys4MovieRuntime,ISys4NativeMovieWaitRuntime
    {
        internal bool Pending=true,Partial;internal int Queries;
        public bool QueryNativeGraphicsWaitPending(){Queries++;if(Partial)throw new InvalidOperationException("partial native movie pass");return Pending;}
        public void Load(int resource,int surface)=>throw new Exception("Unexpected asset load");
        public void Configure(int surface,int flags,Sys4AudioState audio)=>throw new Exception("Unexpected audio");
        public void Schedule(int surface,int flags,int delay)=>throw new Exception("Unexpected schedule");
        public double QueryCurrentSeconds(int surface)=>throw new Exception("Unexpected position query");
        public double QueryStopSeconds(int surface)=>throw new Exception("Unexpected Stop query");
        public void Update(uint clock,bool eligible){}
    }
    internal static void Run(Sys4Header header,IReadOnlyVfs vfs,string output)
    {
        var checks=0;void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native movie wait journal: "+name);}
        var script=new Sys4Script(header,Array.Empty<Sys4Instruction>(),60);var vm=new Sys4Vm();vm.Start(script);
        var backend=new Backend();var journal=new WorkspaceMovieJournal();var runtime=journal.Record(vm,vfs,backend);
        var rejected=false;try{((ISys4NativeMovieWaitRuntime)runtime).QueryNativeGraphicsWaitPending();}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&backend.Queries==0&&journal.Count==0,"unrecorded query rejects before backend observation");
        var (_,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new Exception("Unexpected sleep"));
        vm.TimerState.AttachNativeClock(clock.Bind(()=>0));
        Check(((ISys4NativeMovieWaitRuntime)runtime).QueryNativeGraphicsWaitPending()&&journal.Count==1,"cached pre-EOF true retained as typed observation");
        backend.Pending=false;Check(!((ISys4NativeMovieWaitRuntime)runtime).QueryNativeGraphicsWaitPending()&&journal.Count==2,"next completed false observation remains distinct");
        backend.Partial=true;rejected=false;try{((ISys4NativeMovieWaitRuntime)runtime).QueryNativeGraphicsWaitPending();}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&journal.Count==2,"partial manager cache cannot publish an observation");
        using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))journal.Write(writer);bytes.Position=0;
        WorkspaceMovieJournal decoded;using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))decoded=WorkspaceMovieJournal.Read(reader);
        var restored=new Sys4Vm();restored.Start(script);var (_,replayClock)=WorkspaceHostClockJournal.Record(0,0,()=>500000u,_=>throw new Exception("Unexpected sleep"));
        restored.TimerState.AttachNativeClock(replayClock.Bind(()=>0));var replay=decoded.Replay(restored,vfs);var queries=backend.Queries;
        Check(((ISys4NativeMovieWaitRuntime)replay).QueryNativeGraphicsWaitPending()&&
            !((ISys4NativeMovieWaitRuntime)replay).QueryNativeGraphicsWaitPending(),"serialized native pending queries replay in exact order without backend");
        WorkspaceMovieJournal.RequireConsumed(replay);Check(backend.Queries==queries,"replay performs no physical movie query");
        var wrong=new Sys4Vm();wrong.Start(script);wrong.TimerState.AdvanceHostTime(1);var (_,wrongClock)=WorkspaceHostClockJournal.Record(0,1,()=>0u,_=>{});
        wrong.TimerState.AttachNativeClock(wrongClock.Bind(()=>0));var wrongReplay=decoded.Replay(wrong,vfs);rejected=false;
        try{((ISys4NativeMovieWaitRuntime)wrongReplay).QueryNativeGraphicsWaitPending();}catch(InvalidDataException){rejected=true;}
        Check(rejected,"query at changed clock boundary rejects");
        var effectVm=new Sys4Vm();effectVm.Start(script);effectVm.RenderState.CreateTexture(43,304,304,0);
        var (_,effectClock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>{});effectVm.TimerState.AttachNativeClock(effectClock.Bind(()=>0));
        var effectBackend=new EffectBackend(effectVm);var effectJournal=new WorkspaceMovieJournal();var effectRecord=effectJournal.Record(effectVm,vfs,effectBackend);
        effectRecord.Load(13419,43);effectRecord.Configure(43,4,effectVm.AudioState);effectRecord.Schedule(43,4,60000);
        var effectPort=(ISys4NativeMovieEffectsRuntime)effectRecord;
        Check(effectPort.NativeGraphicsWaitEnabled,"native policy has typed load boundary");
        effectPort.BeginNativeEffectCompletion();
        Check(((ISys4MovieHostWork)effectRecord).HasPendingHostWork&&effectVm.RenderState.MovieState.Movies[43].RequestedSoundVolume==0,
            "effect command publishes mutation barrier and requested volume");
        effectRecord.Update(0,true);
        using var effectBytes=new MemoryStream();using(var writer=new BinaryWriter(effectBytes,System.Text.Encoding.UTF8,true))effectJournal.Write(writer);effectBytes.Position=0;
        WorkspaceMovieJournal effectDecoded;using(var reader=new BinaryReader(effectBytes,System.Text.Encoding.UTF8,true))effectDecoded=WorkspaceMovieJournal.Read(reader);
        var effectRestored=new Sys4Vm();effectRestored.Start(script);effectRestored.RenderState.CreateTexture(43,304,304,0);
        var (_,effectReplayClock)=WorkspaceHostClockJournal.Record(0,0,()=>500000u,_=>{});effectRestored.TimerState.AttachNativeClock(effectReplayClock.Bind(()=>0));
        var effectReplay=effectDecoded.Replay(effectRestored,vfs);effectReplay.Load(13419,43);effectReplay.Configure(43,4,effectRestored.AudioState);effectReplay.Schedule(43,4,60000);
        var replayOwner=effectRestored.RenderState.MovieState.Movies[43];
        Check(replayOwner.NativePendingStart424&&replayOwner.NativeScheduledFlags430==4&&replayOwner.NativeDelay428==60000,
            "native pending schedule fields replay without altering legacy policy");
        ((ISys4NativeMovieEffectsRuntime)effectReplay).BeginNativeEffectCompletion();
        Check(replayOwner.RequestedSoundVolume==0&&replayOwner.SoundEnabled&&replayOwner.NativePendingStart424&&((ISys4MovieHostWork)effectReplay).HasPendingHostWork,
            "recorded force command replays volume and barrier before Run acknowledgment");
        effectReplay.Update(0,true);WorkspaceMovieJournal.RequireConsumed(effectReplay);
        Check(replayOwner.IsPlaying&&!replayOwner.NativePendingStart424&&replayOwner.NativeRetainedFlags440==4&&!((ISys4MovieHostWork)effectReplay).HasPendingHostWork&&effectBackend.Effects==1,
            "Run acknowledgment restores native flags and ends barrier without backend replay");
        var instantVm=new Sys4Vm();instantVm.Start(script);instantVm.RenderState.CreateTexture(43,304,304,0);
        var (_,instantClock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>{});instantVm.TimerState.AttachNativeClock(instantClock.Bind(()=>0));
        var instantBackend=new EffectBackend(instantVm){Immediate=true};var instantJournal=new WorkspaceMovieJournal();var instant=instantJournal.Record(instantVm,vfs,instantBackend);
        instant.Load(13419,43);instant.Schedule(43,4,60000);((ISys4NativeMovieEffectsRuntime)instant).BeginNativeEffectCompletion();
        using var instantBytes=new MemoryStream();using(var writer=new BinaryWriter(instantBytes,System.Text.Encoding.UTF8,true))instantJournal.Write(writer);instantBytes.Position=0;
        WorkspaceMovieJournal instantDecoded;using(var reader=new BinaryReader(instantBytes,System.Text.Encoding.UTF8,true))instantDecoded=WorkspaceMovieJournal.Read(reader);
        var instantRestored=new Sys4Vm();instantRestored.Start(script);instantRestored.RenderState.CreateTexture(43,304,304,0);
        var (_,instantReplayClock)=WorkspaceHostClockJournal.Record(0,0,()=>900000u,_=>{});instantRestored.TimerState.AttachNativeClock(instantReplayClock.Bind(()=>0));
        var instantReplay=instantDecoded.Replay(instantRestored,vfs);instantReplay.Load(13419,43);instantReplay.Schedule(43,4,60000);
        ((ISys4NativeMovieEffectsRuntime)instantReplay).BeginNativeEffectCompletion();WorkspaceMovieJournal.RequireConsumed(instantReplay);
        var instantOwner=instantRestored.RenderState.MovieState.Movies[43];
        Check(instantOwner.IsPlaying&&!instantOwner.NativePendingStart424&&instantOwner.NativeRetainedFlags440==4&&instantOwner.RequestedSoundVolume==0&&!((ISys4MovieHostWork)instantReplay).HasPendingHostWork,
            "immediate completed force Run replays at command boundary without invented Update");
        File.WriteAllText(Path.Combine(output,"native-movie-wait-journal-tests.json"),JsonSerializer.Serialize(new{status="PASS",checks,
            scope="Typed cached movie pending observations, pre-EOF/next-pass distinction, partial-pass rejection, clock/order and device-free replay; physical manager scope separate"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
