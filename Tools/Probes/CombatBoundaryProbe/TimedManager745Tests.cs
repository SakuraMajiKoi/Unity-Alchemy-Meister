using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
internal static class TimedManager745Tests
{
    private sealed class Clock:ISys4RecordedHostClock
    {
        public ulong Time{get;private set;} internal uint Now;internal int Overshoot;
        internal readonly List<int> Sleeps=new();internal Action<Sys4ClockOperation>? Sample;
        public uint Observe(Sys4ClockOperation purpose){Sample?.Invoke(purpose);Time=Now;return Now;}
        public void Sleep(Sys4ClockOperation purpose,int ms){Sleeps.Add(ms);Now=unchecked(Now+(uint)(ms+(ms>0?Overshoot:0)));}
        public bool ShortSleepCompleted()=>true;
    }
    private sealed class Input:ISys4NativeDeviceInputHost
    {
        internal int Consumes,Raw;internal uint PollMask;internal Action<int>? Consuming;
        public uint ReadHeldActionMask()=>0;
        public uint ReadFlaggedActionMask()=>0;
        public void ConsumeEdges()=>throw new Exception("Wrong consuming family");
        public uint ReadConsumingActionMask(){Consumes++;Consuming?.Invoke(Consumes);return Consumes==1?0:PollMask;}
        public uint ReadRawMouseHeldMask(){Raw++;return 0;}
        public void SuppressNextMouseEvent()=>throw new Exception("No held mouse in this fixture");
    }
    internal static void Run(string output)
    {
        int checks=0;var failures=new List<string>();
        void Check(bool yes,string name){checks++;if(!yes)failures.Add(name);}
        byte[] bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(0x20,4),0x1c);
        static Sys4Argument Lit(int n)=>new(0,unchecked((uint)n));static Sys4Argument Local(int n)=>new(9,unchecked((uint)n));
        static Sys4Instruction Op(int at,uint op,params Sys4Argument[] args)=>new(at,op,"numeric-manager745",args);
        static int Word(int at)=>(at-Sys4Header.Size)/4;
        Sys4Vm Make(ISys4RecordedHostClock clock,ISys4NativeInputHost input,int cancel,int first=100,int second=116,bool callback=true)
        {
            var script=new Sys4Script(Sys4Header.Parse(bytes),new[]{Op(0x3c,0xd5,Lit(cancel)),Op(0x48,2),Op(0x100,0x55,Local(1),Lit(1)),Op(0x114,5),Op(0x140,0x55,Local(1),Lit(2)),Op(0x154,5),Op(0x180,0x55,Local(2),Lit(7)),Op(0x194,2)},0x198);
            var vm=new Sys4Vm();vm.Start(script);vm.TimerState.AttachNativeClock(clock);vm.AttachNativeInputHost(input);vm.TextState.ResetTimedBranches();
            vm.TextState.AddTimedBranch(first,0,callback?Word(0x100):-1,callback?Word(0x140):-1);
            vm.TextState.AddTimedBranch(second,0,-1,-1);vm.TextState.AddTimedBranch(second+16,0,-1,-1);return vm;
        }
        foreach(uint origin in new[]{0u,10000u,0xfffffff0u})
        {
            var clock=new Clock();var input=new Input();var vm=Make(clock,input,-1);bool originSeen=false;int elapsedSamples=0;
            clock.Sample=purpose=>{if(purpose==Sys4ClockOperation.SleepOrigin){clock.Now=origin;originSeen=true;}else if(originSeen&&purpose==Sys4ClockOperation.Manager)elapsedSamples++;};
            input.Consuming=n=>{if(n>1)clock.Now=unchecked(origin+150);};
            uint rng=vm.RandomState;vm.StepFrame(1);ulong sampled=vm.TimerState.VirtualTimeMilliseconds;vm.StepFrame(1);vm.TryGetLocalInteger(1,out int choice);
            Check(input.Consumes==2&&input.Raw==1,"initial flush then manager consume at origin "+origin);
            Check(elapsedSamples>=1&&unchecked((uint)sampled)==unchecked(origin+150),"elapsed sampled after consuming input at origin "+origin);
            Check(choice==2,"post-input fresh sample selects overdue callback including wrap "+origin);
            Check(clock.Sleeps.SequenceEqual(new[]{0}),"already-overdue callback has only Sleep0 "+origin);
            Check(vm.RandomState==rng&&vm.AudioState.BgmPlayRequestCount==0,"poll preserves RNG/music requests "+origin);
        }
        {
            var clock=new Clock();var input=new Input{PollMask=0x20};var vm=Make(clock,input,-1,1000,2000);
            bool beforeElapsed=false;
            clock.Sample=purpose=>{if(purpose==Sys4ClockOperation.SleepOrigin)vm.NativeInputCallbacks!.AccumulatePendingMask(0x100);if(purpose==Sys4ClockOperation.Manager&&input.Consumes>1)beforeElapsed=vm.NativeInputCallbacks!.PendingMask==0;};
            vm.StepFrame(1);Check(beforeElapsed&&vm.NativeInputCallbacks!.PendingMask==0,"pending mask cleared even when cancel target is absent");
            Check((vm.NativeHostFlagsA5198&0x40)!=0,"absent cancel target retains timed wait flag");
            vm.StepFrame(1);Check(input.Consumes==3&&input.Raw==1,"each far poll consumes once without repeating raw-held initialization");
        }
        {
            var clock=new Clock();var input=new Input{PollMask=1};var vm=Make(clock,input,Word(0x180),1000,2000);
            bool sampledAfterCancel=false;clock.Sample=purpose=>{if(purpose==Sys4ClockOperation.Manager&&input.Consumes>1)sampledAfterCancel=(vm.NativeHostFlagsA5198&0x40)==0&&vm.NativeInputCallbacks!.PendingMask==0;};
            vm.StepFrame(1);Check(sampledAfterCancel,"cancel clears flag and pending before fresh elapsed sample");
            Check(clock.Sleeps.SequenceEqual(new[]{1}),"cancel does not bypass native far-record Sleep1");
            vm.StepFrame(1);vm.TryGetLocalInteger(2,out int cancelled);
            Check(cancelled==7&&!vm.TimedBranchWaitActive,"far cancel resumes authored target without a callback return");
        }
        foreach(bool callback in new[]{false,true})foreach(int overshoot in new[]{0,50})
        {
            var clock=new Clock{Overshoot=overshoot};var input=new Input{PollMask=1};var vm=Make(clock,input,Word(0x180),16,32,callback);
            vm.StepFrame(1);Check(clock.Sleeps.SequenceEqual(new[]{16,0}),"cancel still performs short sleep and due dispatch callback="+callback+" overshoot="+overshoot);
            for(int n=0;n<(callback?3:1);n++)vm.StepFrame(1);
            vm.TryGetLocalInteger(1,out int selected);vm.TryGetLocalInteger(2,out int cancelled);
            Check(cancelled==7,"due callback returns to cancel target,or absent callback leaves cancel PC callback="+callback+" overshoot="+overshoot);
            Check(selected==(callback?1:0),"pre-sleep elapsed sample chooses on-time branch despite overshoot callback="+callback+" overshoot="+overshoot);
            Check(vm.NativeInputCallbacks!.PendingMask==0&&(vm.NativeHostFlagsA5198&0x40)==0,"cancelled action mask/flag retained cleared");
        }
        {
            uint tick=0;var physical=new Input{PollMask=1};var (journal,clock)=WorkspaceHostClockJournal.Record(0,0,()=>tick,n=>tick=unchecked(tick+(uint)n));
            var vm=Make(clock.Bind(()=>0),clock.BindInput(()=>0,physical),Word(0x180),16,32);
            for(int n=0;n<4;n++)vm.StepFrame(1);
            using var data=new MemoryStream();using(var writer=new BinaryWriter(data,System.Text.Encoding.UTF8,true))journal.Write(writer,0);
            data.Position=0;WorkspaceHostClockJournal decoded;using(var reader=new BinaryReader(data,System.Text.Encoding.UTF8,true))decoded=WorkspaceHostClockJournal.Read(reader,0);
            var replay=decoded.Replay();int calls=physical.Consumes;
            var restored=Make(replay.Bind(()=>0),replay.BindInput(()=>0,physical),Word(0x180),16,32);
            for(int n=0;n<4;n++)restored.StepFrame(1);replay.RequireConsumed();
            restored.TryGetLocalInteger(1,out int selected);restored.TryGetLocalInteger(2,out int cancelled);
            Check(selected==1&&cancelled==7,"serialized replay preserves due callback then cancel return");
            Check(physical.Consumes==calls,"replay never consumes physical input");
            Check(restored.RandomState==vm.RandomState&&restored.TimerState.VirtualTimeMilliseconds==vm.TimerState.VirtualTimeMilliseconds,"replay preserves RNG and recorded clock");
        }
        File.WriteAllText(Path.Combine(output,"manager745.json"),JsonSerializer.Serialize(new{status=failures.Count==0?"PASS":"FAIL",checks,failures,scope="Native-input timed poll consumption/clear-before-fresh-clock,cancel-before-sleep/callback and return address,uint wrap/oversleep,serialized replay. Not complete host/sort/physical/native-save preservation or resumed-gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        if(failures.Count!=0)throw new InvalidOperationException(string.Join(Environment.NewLine,failures));
        Console.WriteLine($"PASS manager745: {checks} input/clock/cancel ordering checks");
    }
}
