using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class CooperativeShortSleepTests
{
    internal static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool condition,string name)
        {checks++;if(!condition)throw new InvalidOperationException("Cooperative short sleep: "+name);}
        static Sys4Argument Lit(int n)=>new(0,(uint)n);
        var script=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0xC8,"short",new[]{Lit(1)}),
            new Sys4Instruction(72,0x55,"move",new[]{new Sys4Argument(3,7),Lit(42)}),
            new Sys4Instruction(92,2,"end",Array.Empty<Sys4Argument>())},96);
        var physical=1000u;var done=false;var sleepRequests=0;var polls=0;var samples=0;var input=0;
        var (journal,clock)=WorkspaceHostClockJournal.Record(0,99,()=>{samples++;return physical;},
            ms=>{Check(ms==1,"exact short request");sleepRequests++;},()=>{polls++;return done;},
            _=>throw new Exception("short wait must not invoke completion tail"));
        var vm=new Sys4Vm();vm.Start(script);vm.TimerState.AdvanceHostTime(99);
        vm.TimerState.AttachNativeClock(clock.Bind(()=>input));
        vm.AudioState.Play(123,1);vm.AudioState.DelayedChannels.Schedule(1,0,1,out _);
        vm.StepFrame(10);
        Check(vm.TimerState.NativeShortSleepPending&&vm.NativeHostFlagsA5198==0&&samples==2&&polls==1,
            "short sleep suspends without native flag1 or an invented clock sample");
        input++;physical+=3;
        var trace=vm.StepFrame(10);
        Check(trace.StopLabel=="native-short-sleep-pending"&&trace.FrameExecutedInstructionCount==0&&
            !vm.TryGetGlobalInteger(7,out _)&&samples==2&&vm.TimerState.VirtualTimeMilliseconds==99,
            "unfinished host request blocks instructions and manager sampling");
        Check(vm.AudioState.DelayedChannels.HasPendingWork,"short native Sleep blocks reached managers until completion");
        input++;done=true;physical+=2;
        trace=vm.StepFrame(10);
        Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TryGetGlobalInteger(7,out var value)&&value==42&&
            vm.TimerState.VirtualTimeMilliseconds==104&&!vm.TimerState.NativeShortSleepPending,
            "completed host request resumes actual elapsed and subsequent instructions");
        Check(vm.AudioState.QueryChannelPlaying(1)&&sleepRequests==1&&polls==3&&samples==3,
            "manager resumes once, no duplicate sleep or elapsed");
        using var bytes=new MemoryStream();
        using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))journal.Write(writer,2);
        bytes.Position=0;
        WorkspaceHostClockJournal fresh;
        using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))fresh=WorkspaceHostClockJournal.Read(reader,2);
        var replayClock=fresh.Replay();var replay=new Sys4Vm();replay.Start(script);replay.TimerState.AdvanceHostTime(99);
        var replayInput=0;replay.TimerState.AttachNativeClock(replayClock.Bind(()=>replayInput));
        replay.AudioState.Play(123,1);replay.AudioState.DelayedChannels.Schedule(1,0,1,out _);
        replay.StepFrame(10);replayInput++;replay.StepFrame(10);replayInput++;replay.StepFrame(10);
        replayClock.RequireConsumed();
        Check(replay.TryGetGlobalInteger(7,out value)&&value==42&&replay.TimerState.VirtualTimeMilliseconds==104&&
            sleepRequests==1&&polls==3&&samples==3,"serialized host completion replay invokes no host callbacks");
        var corrupt=bytes.ToArray();
        // Header21, manager observation9, short request9, completion input/kind5.
        BitConverter.GetBytes(2u).CopyTo(corrupt,44);
        var rejected=false;
        try{using var reader=new BinaryReader(new MemoryStream(corrupt));WorkspaceHostClockJournal.Read(reader,2);}
        catch(InvalidDataException){rejected=true;}
        Check(rejected,"nonboolean sleep completion rejected before replay");
        var host=new Sys4NativeTimingHost();
        try
        {
            Check(host.Ready.Wait(1000),"owned short-sleep worker ready before gameplay");
            for(uint duration=0;duration<10;duration++)
            {
                host.StartShortSleep(duration);
                Check(System.Threading.SpinWait.SpinUntil(host.ShortSleepCompleted,1000),"owned worker completes each actual authored request");
            }
            var invalid=false;
            try{host.StartShortSleep(10);}catch(ArgumentOutOfRangeException){invalid=true;}
            Check(invalid,"worker rejects scheduled durations");
            invalid=false;
            try{host.SleepTail(0);}catch(ArgumentOutOfRangeException){invalid=true;}
            Check(invalid,"tail rejects zero duration");
        }
        finally
        {
            if(!host.RetireAsync().Wait(1000))throw new InvalidOperationException("Owned short-sleep worker did not retire.");
        }
        Check(host.RetireAsync().IsCompleted,"retirement is idempotent after worker resource cleanup");
        File.WriteAllText(Path.Combine(output,"cooperative-short-sleep-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,realShortSleeps=10,realCompletionTails=0,productionActivated=false,
            saveV5Integrated=false,legacyPolicy="unchanged"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
