using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
internal static class TimedInput744Tests
{
    private sealed class Clock:ISys4RecordedHostClock
    {
        public ulong Time{get;private set;} internal uint Now;
        internal Action<Sys4ClockOperation>? Sample;
        public uint Observe(Sys4ClockOperation purpose){Sample?.Invoke(purpose);Time=Now;return Now;}
        public void Sleep(Sys4ClockOperation purpose,int milliseconds){Now=unchecked(Now+(uint)milliseconds);}
        public bool ShortSleepCompleted()=>true;
    }
    private sealed class Input:ISys4NativeDeviceInputHost
    {
        internal readonly List<string> Calls=new();internal uint Held;internal uint Queued=0xff;
        public uint ReadHeldActionMask()=>0;
        public void ConsumeEdges()=>throw new Exception("Wrong consuming family");
        public uint ReadFlaggedActionMask()=>0;
        public uint ReadConsumingActionMask(){Calls.Add("consume");uint result=Queued;Queued=0;return result;}
        public uint ReadRawMouseHeldMask(){Calls.Add("raw-held");return Held;}
        public void SuppressNextMouseEvent(){Calls.Add("suppress");}
    }
    internal static void Run(string output)
    {
        int checks=0;var failures=new List<string>();
        void Check(bool value,string name){checks++;if(!value)failures.Add(name);}
        byte[] bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(0x20,4),0x1c);
        static Sys4Argument Lit(int value)=>new(0,unchecked((uint)value));
        Sys4Script Script(Sys4Argument operand)=>new(Sys4Header.Parse(bytes),new[]{new Sys4Instruction(0x3c,0xd5,"numeric-input744",new[]{operand}),new Sys4Instruction(0x48,2,"exit",Array.Empty<Sys4Argument>())},0x4c);
        Sys4Vm Make(ISys4RecordedHostClock clock,ISys4NativeInputHost input,Sys4Argument? operand=null,bool rows=false)
        {
            var vm=new Sys4Vm();vm.Start(Script(operand??Lit(-1)));vm.TimerState.AttachNativeClock(clock);vm.AttachNativeInputHost(input);
            vm.TextState.ResetTimedBranches();if(rows){vm.TextState.AddTimedBranch(100,0,-1,-1);vm.TextState.AddTimedBranch(200,0,-1,-1);}
            return vm;
        }
        foreach(uint held in new uint[]{0,1,2,3})
        {
            var clock=new Clock();var input=new Input{Held=held};var vm=Make(clock,input,rows:true);
            var order=new List<string>();bool pendingClearedBeforeOrigin=false;
            clock.Sample=purpose=>{if(purpose==Sys4ClockOperation.SleepOrigin){order.AddRange(input.Calls);order.Add("origin");pendingClearedBeforeOrigin=vm.NativeInputCallbacks!.PendingMask==0;}};
            bool injected=false;vm.ManagedInstruction+=(_,at)=>{if(at.Opcode==0xd5&&!injected){injected=true;vm.NativeInputCallbacks!.AccumulatePendingMask(0x80);input.Calls.Clear();}};
            uint rng=vm.RandomState;vm.StepFrame(1);
            var expected=held==0?new[]{"consume","raw-held","origin"}:new[]{"consume","raw-held","suppress","origin"};
            Check(order.SequenceEqual(expected),"consume/raw-held/suppression before timer origin held="+held);
            Check(input.Queued==0&&vm.NativeInputCallbacks!.PendingMask==0,"all queued and pending edges discarded held="+held);
            Check(pendingClearedBeforeOrigin,"A519Cclear before origin held="+held);
            int rawCalls=input.Calls.Count(x=>x=="raw-held"),suppressCalls=input.Calls.Count(x=>x=="suppress");clock.Now=1;vm.StepFrame(1);
            Check(input.Calls.Count(x=>x=="raw-held")==rawCalls&&input.Calls.Count(x=>x=="suppress")==suppressCalls,"same managed waiting instruction must not repeat initialization flush held="+held);
            Check(vm.RandomState==rng&&vm.AudioState.BgmPlayRequestCount==0,"flush does not alter RNG/play music held="+held);
        }
        {
            var clock=new Clock();var input=new Input{Held=1};var vm=Make(clock,input,new Sys4Argument(0x7fff,0));
            vm.StepFrame(1);
            Check(input.Calls.SequenceEqual(new[]{"consume","raw-held","suppress"}),"input flush precedes invalid operand evaluation");
            Check(vm.TimerState.TimedBranchOriginSamples742==0,"invalid operand must not restart timer");
        }
        foreach(bool enabled in new[]{false,true})foreach(bool swapped in new[]{false,true})foreach(bool release in new[]{false,true})
        {
            var physical=new Sys4NativeDeviceInput(release,false){KeyboardMouseEnabled=enabled};
            physical.CaptureKeyboard(0,256);physical.CaptureMouseLevels(true,false,swapped);physical.QueueMouseMessage(0,!release);
            var vm=Make(new Clock(),physical);vm.StepFrame(1);
            Check(physical.QueuedKeyboardEdges==0&&physical.QueuedMouseEdges==0&&physical.EdgePollCount==1,"actual device edges consumed including empty list");
            Check(physical.SuppressNextMouseEvent==enabled,"actual held mouse suppression respects enable/swap/release");
            physical.QueueMouseMessage(0,release);Check(physical.SuppressNextMouseEvent==enabled,"wrong phase retains suppression");
            physical.QueueMouseMessage(0,!release);Check(!physical.SuppressNextMouseEvent&&physical.QueuedMouseEdges==(enabled?0u:1u),"one selected event suppressed");
            physical.QueueMouseMessage(0,!release);Check(physical.QueuedMouseEdges==1,"following selected event queues normally");
        }
        {
            var physical=new Input{Held=1};var (journal,clock)=WorkspaceHostClockJournal.Record(0,0,()=>42u,_=>{});
            var vm=Make(clock.Bind(()=>0),clock.BindInput(()=>0,physical));vm.StepFrame(1);
            using var data=new MemoryStream();using(var writer=new BinaryWriter(data,System.Text.Encoding.UTF8,true))journal.Write(writer,0);
            data.Position=0;WorkspaceHostClockJournal stored;using(var reader=new BinaryReader(data,System.Text.Encoding.UTF8,true))stored=WorkspaceHostClockJournal.Read(reader,0);
            var replay=stored.Replay();int calls=physical.Calls.Count;
            var restored=Make(replay.Bind(()=>0),replay.BindInput(()=>0,physical));restored.StepFrame(1);replay.RequireConsumed();
            Check(physical.Calls.Count==calls,"replay neither consumes physical edges nor suppresses real mouse event");
            Check(vm.NativeInputCallbacks!.PendingMask==restored.NativeInputCallbacks!.PendingMask&&restored.TimerState.VirtualTimeMilliseconds==vm.TimerState.VirtualTimeMilliseconds,"byte replay same pending input and clock state");
            Check(physical.Calls.SequenceEqual(new[]{"consume","raw-held","suppress"}),"actual journal contains D5input operations");
        }
        File.WriteAllText(Path.Combine(output,"input744.json"),JsonSerializer.Serialize(new{status=failures.Count==0?"PASS":"FAIL",checks,failures,scope="D5canonical input initialization ordering/one-shot/raw-held/suppression/invalid-operand/empty-list and device-free byte replay. No manager cancellation/native caller preservation/full load/gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        if(failures.Count!=0)throw new InvalidOperationException(string.Join(Environment.NewLine,failures));
        Console.WriteLine($"PASS input744: {checks} D5input checks");
    }
}
