using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;

internal static class PreparedGraphicsWaitHostTests
{
    private sealed class Raster : ISys4NativeRangeRenderHost
    {
        internal Action Begin=()=>{};
        public int SelectedTargetB548=>-1;public int OuterCompositeB61C=>0;public int DeviceMode48C=>0;public int OverlayB634=>0;
        public int PhysicalBeginScene(){Begin();return -1;} // Explicit failed native device Begin.
        public int PhysicalEndScene()=>throw new Exception("Unreached End");
        public void SelectTarget(int id)=>throw new Exception("Unreached select");
        public void SaveAndResetOuterMatrix()=>throw new Exception("Unreached matrix");
        public void UpdateConfiguredView()=>throw new Exception("Unreached view");
        public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState manager)=>throw new Exception("Unreached queue");
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState manager)=>throw new Exception("Unreached draw");
        public void DrawOverlay()=>throw new Exception("Unreached overlay");
        public void PublishTarget38()=>throw new Exception("Unreached publish");
        public void PresentBackbuffer()=>throw new Exception("Unreached present");
        public void RestoreOuterMatrix()=>throw new Exception("Unreached restore");
        public void ClearQueuedWork()=>throw new Exception("Unreached clear");
    }
    private sealed class Movie : ISys4MovieRuntime,ISys4NativeMovieEffectsRuntime
    {
        private readonly Sys4Vm vm;
        internal Movie(Sys4Vm vm)=>this.vm=vm;
        internal Action Complete=()=>{};internal int Queries,Completions;
        public bool NativeGraphicsWaitEnabled=>true;
        public bool QueryNativeGraphicsWaitPending(){Queries++;return true;}
        public void BeginNativeEffectCompletion(){Completions++;Complete();}
        public void Load(int resource,int surface)=>vm.RenderState.MovieState.BindPreparedMovie(surface,resource,true);
        public void Configure(int surface,int flags,Sys4AudioState audio){}
        public void Schedule(int surface,int flags,int delay){}public void Update(uint clock,bool eligible){}
        public double QueryCurrentSeconds(int surface)=>throw new Exception("Unreached query");
        public double QueryStopSeconds(int surface)=>throw new Exception("Unreached query");
    }
    internal static void Run(IReadOnlyVfs vfs,string output)
    {
        var checks=0;void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("Prepared graphics wait: "+label);}
        var vm=new Sys4Vm();var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);manager.ObserveClock(333);
        var raster=new Raster();var frame=new Sys4NativeRangeRenderPass(vm.RenderState,new(0,0,0),manager,raster);
        var host=new Sys4PreparedGraphicsWaitHost(vm,manager,frame,()=>7);
        Check(!host.QueryMoviesPending()&&host.ReadEffectSkipOnClick()==7,"empty native movie bank and required skip setting");
        var movie=new Movie(vm);vm.MovieRuntime=movie;var rejected=false;
        try{host.QueryMoviesPending();}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&movie.Queries==0,"raw native backend cannot bypass movie journal");
        var (_,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new Exception("Unreached sleep"));vm.TimerState.AttachNativeClock(clock.Bind(()=>0));
        var journal=new WorkspaceMovieJournal();vm.MovieRuntime=journal.Record(vm,vfs,movie);
        Check(host.QueryMoviesPending()&&movie.Queries==1,"recorded pre-load cache remains valid before typed Load policy");
        host.CompleteMovieEffects();Check(movie.Completions==0,"empty force bank adds no invented movie command");
        vm.RenderState.CreateTexture(43,1,1,0);vm.MovieRuntime.Load(13419,43);
        Check(host.QueryMoviesPending()&&movie.Queries==2,"wait consumes typed recorded native movie observation");
        vm.AudioState.Play(80,3);vm.AudioState.Restart(3);vm.AudioState.DelayedChannels.Schedule(3,1,60000,out _);
        for(var channel=0;channel<10;channel++)vm.AudioState.DelayedChannels.Schedule(channel,channel-5,int.MaxValue-channel,out _);
        vm.AudioState.DelayedChannels.Advance(100,vm.AudioState);var before=vm.AudioState.DelayedChannels.CaptureSlots();
        vm.DelayedVoiceState.Schedule(0,-7,int.MaxValue,true);vm.DelayedVoiceState.Advance(100,vm.VoiceTextPlaybackState,vm.AudioState);var voice=vm.DelayedVoiceState.Capture();
        raster.Begin=()=>Check(vm.AudioState.DelayedChannels.HasPendingWork&&vm.DelayedVoiceState.Active&&manager.ForceB578==1,"force draw precedes scheduler cancellation");
        movie.Complete=()=>Check(!vm.AudioState.DelayedChannels.HasPendingWork&&!vm.DelayedVoiceState.Active&&manager.ForceB578==1,"both cancels precede movie completion despite failed Begin");
        host.RequestForceCompletion();host.UpdateForcedManagers();host.CompleteMovieEffects();
        for(var channel=0;channel<10;channel++)
        {
            var after=vm.AudioState.DelayedChannels.GetSlot(channel);
            Check(!after.Active&&after.Start==before[channel].Start&&after.Delay==before[channel].Delay&&after.LoopMode==before[channel].LoopMode,"cancel only scheduler active words");
        }
        var retained=vm.DelayedVoiceState.Capture();
        Check(!retained.Active&&retained.StartMilliseconds==voice.StartMilliseconds&&retained.DelayMilliseconds==voice.DelayMilliseconds&&retained.ResourceId==voice.ResourceId&&retained.LoopMode==voice.LoopMode&&retained.SuppressPresentation==voice.SuppressPresentation,"voice cancel preserves retained words");
        Check(vm.AudioState.QueryChannelPlaying(3)&&movie.Completions==1&&manager.ClockB56C==333,"cancel does not stop playing audio or resample frame clock");
        var other=new Sys4NativeGraphicsWaitState();rejected=false;
        try{new Sys4PreparedGraphicsWaitHost(vm,other,frame,()=>0);}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"foreign transition/manager graph rejects");
        File.WriteAllText(Path.Combine(output,"prepared-graphics-wait-host-tests.json"),JsonSerializer.Serialize(new{status="PASS",checks,
            scope="Recorded movie wait/force host ownership, failed-device force tail order, ten SFX/voice cancels preserving metadata/playback/clock; physical frame/movie proofs separate"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
