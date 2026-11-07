using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
internal static class TimedOrigin742Tests
{
    private sealed class Clock:ISys4RecordedHostClock
    {
        public ulong Time{get;private set;} internal uint Now;
        internal readonly List<(Sys4ClockOperation Purpose,uint Tick)> Samples=new();
        internal readonly List<int> Sleeps=new();
        internal Action<Sys4ClockOperation>? OnSample;
        public uint Observe(Sys4ClockOperation purpose){OnSample?.Invoke(purpose);Time=Now;Samples.Add((purpose,Now));return Now;}
        public void Sleep(Sys4ClockOperation purpose,int duration){Sleeps.Add(duration);Now=unchecked(Now+(uint)duration);}
        public bool ShortSleepCompleted()=>true;
    }
    internal static void Run(string output)
    {
        int checks=0;var failures=new List<string>();
        void Check(bool value,string name){checks++;if(!value)failures.Add(name);}
        var bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(0x20,4),0x1c);
        static Sys4Argument Lit(int value)=>new(0,unchecked((uint)value));
        static Sys4Instruction Op(int at,uint code,params Sys4Argument[] args)=>new(at,code,"numeric-origin742",args);
        var script=new Sys4Script(Sys4Header.Parse(bytes),new[]{Op(0x3c,0xd5,Lit(-1)),Op(0x48,2),Op(0x100,5)},0x104);
        Sys4Vm New(ISys4RecordedHostClock clock,bool rows=true)
        {
            var vm=new Sys4Vm();vm.Start(script);vm.TimerState.AttachNativeClock(clock);vm.TextState.ResetTimedBranches();
            if(rows){vm.TextState.AddTimedBranch(100,0,(0x100-Sys4Header.Size)/4,(0x100-Sys4Header.Size)/4);vm.TextState.AddTimedBranch(200,0,-1,-1);vm.TextState.AddTimedBranch(300,0,-1,-1);}
            return vm;
        }
        foreach(uint origin in new uint[]{100,10000,0xfffffff0})
        {
            var clock=new Clock();var vm=New(clock);bool injected=false;
            vm.ManagedInstruction+=(owner,instruction)=>{if(instruction.Opcode==0xd5&&!injected){injected=true;clock.Now=origin;}};
            uint rng=vm.RandomState;vm.StepFrame(1);
            Check(clock.Samples.Any(x=>x.Purpose==Sys4ClockOperation.SleepOrigin&&x.Tick==origin),$"fresh origin at D5 after host sample: {origin}");
            Check(vm.TimerState.VirtualTimeMilliseconds==origin,$"fresh observation published without invented elapsed: {origin}");
            Check(vm.TextState.NativeField63984==0&&clock.Sleeps.SequenceEqual(new[]{1}),$"origin starts full100ms wait: {origin}");
            clock.Now=unchecked(origin+1);vm.StepFrame(1);
            Check(vm.TextState.NativeField63984==0,$"work before D5 must not expire wait: {origin}");
            Check(clock.Samples.Count(x=>x.Purpose==Sys4ClockOperation.SleepOrigin)==1,$"same wait does not resample origin: {origin}");
            clock.Now=unchecked(origin+100);vm.StepFrame(1);
            Check(vm.TextState.NativeField63984==1&&clock.Sleeps[^1]==0,$"dispatch at relative deadline including wrap: {origin}");
            Check(vm.RandomState==rng&&vm.RandomModuloCount==0,$"origin sampling preserves RNG: {origin}");
        }
        {
            var clock=new Clock();var vm=New(clock,false);
            vm.ManagedInstruction+=(_,instruction)=>{if(instruction.Opcode==0xd5)clock.Now=77;};vm.StepFrame(1);
            Check(clock.Samples.Count(x=>x.Purpose==Sys4ClockOperation.SleepOrigin)==1&&vm.TimerState.VirtualTimeMilliseconds==77,"empty list still performs native D5restart before completion");
            Check(clock.Sleeps.Count==0&&vm.EntryControlState.Progress==3,"empty list no manager sleep");
        }
        {
            var clock=new Clock();var vm=New(clock);vm.TextState.ResetTimedBranches();
            foreach(int timestamp in new[]{300,100,200})vm.TextState.AddTimedBranch(timestamp,0,-1,-1);
            bool beforeSort=false;clock.OnSample=purpose=>{if(purpose==Sys4ClockOperation.SleepOrigin)beforeSort=vm.TextState.TimedBranches[0].Timestamp==300;};
            vm.StepFrame(1);
            Check(beforeSort,"native timer restart precedes timed-row sorting");
            Check(vm.TextState.TimedBranches[0].Timestamp==100,"sorting follows origin sampling");
        }
        {
            uint tick=0;var (journal,clock)=WorkspaceHostClockJournal.Record(0,0,()=>tick,n=>tick=unchecked(tick+(uint)n));
            var vm=New(clock.Bind(()=>0));vm.ManagedInstruction+=(_,instruction)=>{if(instruction.Opcode==0xd5)tick=100;};vm.StepFrame(1);
            Check(journal.PurposeHistogram().TryGetValue("SleepOrigin",out int count)&&count==1,"actual journal records fresh D5origin");
            using var data=new MemoryStream();using(var writer=new BinaryWriter(data,System.Text.Encoding.UTF8,true))journal.Write(writer,0);
            data.Position=0;WorkspaceHostClockJournal stored;using(var reader=new BinaryReader(data,System.Text.Encoding.UTF8,true))stored=WorkspaceHostClockJournal.Read(reader,0);
            var replay=stored.Replay();var restored=New(replay.Bind(()=>0));restored.StepFrame(1);replay.RequireConsumed();
            Check(restored.TimerState.VirtualTimeMilliseconds==100&&restored.TextState.NativeField63984==0,"binary journal replay consumes same fresh origin without live clock");
        }
        File.WriteAllText(Path.Combine(output,"origin742.json"),JsonSerializer.Serialize(new{status=failures.Count==0?"PASS":"FAIL",checks,failures,scope="Synthetic live-clock work before D5,full relative wait,same-wait no resample,uint wrap,empty list,RNG and actual journal byte roundtrip/replay. No original epoch/adoption/gameplay claim."},new JsonSerializerOptions{WriteIndented=true}));
        if(failures.Count!=0)throw new InvalidOperationException(string.Join(Environment.NewLine,failures));
        Console.WriteLine($"PASS origin742: {checks} stale-clock/wait/journal checks");
    }
}
