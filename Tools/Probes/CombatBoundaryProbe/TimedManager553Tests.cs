using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;

internal static class TimedManager553Tests
{
    private sealed class Clock : ISys4RecordedHostClock
    {
        public ulong Time{get;private set;} internal uint Now;internal int Overshoot;
        internal readonly List<(int Purpose,int Duration)> Sleeps=new();
        public uint Observe(Sys4ClockOperation purpose){Time=Now;return Now;}
        public void Sleep(Sys4ClockOperation purpose,int duration){Sleeps.Add(((int)purpose,duration));Now+=unchecked((uint)(duration+(duration>0?Overshoot:0)));}
        public bool ShortSleepCompleted()=>true;
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;var failures=new List<string>();var observations=new List<object>();
        void Check(bool c,string name){checks++;if(!c)failures.Add(name);}
        var bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(0x20,4),0x1c);
        static Sys4Argument Lit(int v)=>new(0,unchecked((uint)v));
        static Sys4Instruction Op(int at,uint code,params Sys4Argument[] args)=>new(at,code,"numeric-manager553",args);
        var script=new Sys4Script(Sys4Header.Parse(bytes),new[]{Op(0x3c,0xd5,Lit(-1)),Op(0x48,2),Op(0x100,0x55,new Sys4Argument(9,1),Lit(1)),Op(0x114,5),Op(0x140,0x55,new Sys4Argument(9,1),Lit(2)),Op(0x154,5)},0x158);
        Sys4Vm New(Clock clock,int first,int second){var vm=new Sys4Vm();vm.Start(script);vm.TimerState.AttachNativeClock(clock);vm.TextState.ResetTimedBranches();int Word(int n)=>(n-Sys4Header.Size)/4;vm.TextState.AddTimedBranch(first,0,Word(0x100),Word(0x140));vm.TextState.AddTimedBranch(second,0,Word(0x100),Word(0x140));vm.TextState.AddTimedBranch(second+16,0,Word(0x100),Word(0x140));return vm;}
        foreach(var delay in new[]{1,9,10,16,49}){
            var clock=new Clock{Overshoot=33};var vm=New(clock,delay,delay+16);var rng=vm.RandomState;
            var start=vm.StepFrame(1);
            Check(vm.TextState.NativeField63984==1,$"delay{delay}:dispatch in same manager invocation");
            Check(clock.Sleeps.SequenceEqual(new[]{(28,delay),(28,0)}),$"delay{delay}:manager purpose exact positive then zero sleep");
            Check(vm.TimerState.VirtualTimeMilliseconds==0,$"delay{delay}:sleep does not sample or invent virtual elapsed");
            vm.StepFrame(1);vm.TryGetLocalInteger(1,out var selected);
            Check(selected==1,$"delay{delay}:pre-sleep sample selects on-time despite overshoot");
            Check(vm.RandomState==rng&&vm.RandomModuloCount==0,$"delay{delay}:no RNG");
            observations.Add(new{delay,selected,clock.Now,sleeps=clock.Sleeps.Select(x=>new{x.Purpose,x.Duration}),start=start.StopReason.ToString()});
        }
        {
            var clock=new Clock();var vm=New(clock,50,66);vm.StepFrame(1);
            Check(vm.TextState.NativeField63984==0&&clock.Sleeps.SequenceEqual(new[]{(28,1)}),"delay50:poll Sleep1 no dispatch");
            Check(vm.TimerState.VirtualTimeMilliseconds==0,"far poll sleep does not sample");
            vm.StepFrame(1);Check(vm.TextState.NativeField63984==1&&clock.Sleeps.SequenceEqual(new[]{(28,1),(28,49),(28,0)}),"delay49 next pass:exact held-sample dispatch");
        }
        try{
            var (journal,clock)=WorkspaceHostClockJournal.Record(0,0,()=>100u,_=>{});
            var purpose=(WorkspaceHostClockJournal.Purpose)28;clock.Sleep(0,purpose,16);
            Check(clock.Time==0,"journal sleep retains unsampled virtual time");
            using var data=new MemoryStream();using(var writer=new BinaryWriter(data,System.Text.Encoding.UTF8,true))journal.Write(writer,0);
            data.Position=0;WorkspaceHostClockJournal restored;using(var reader=new BinaryReader(data,System.Text.Encoding.UTF8,true))restored=WorkspaceHostClockJournal.Read(reader,0);
            var replay=restored.Replay();replay.Sleep(0,purpose,16);replay.RequireConsumed();Check(replay.Time==0,"new sleep purpose binary roundtrip/replay");
            var rejected=false;try{restored.Replay().Sleep(0,purpose,17);}catch(InvalidDataException){rejected=true;}Check(rejected,"replay rejects mismatched duration");
            var corrupt=data.ToArray();System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(corrupt.AsSpan(26,4),50);
            rejected=false;try{using var invalid=new BinaryReader(new MemoryStream(corrupt));WorkspaceHostClockJournal.Read(invalid,0);}catch(InvalidDataException){rejected=true;}Check(rejected,"serialized manager sleep50 rejected");
        }catch(Exception e){failures.Add("journal manager sleep contract: "+e);}
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status=failures.Count==0?"PASS":"FAIL",checks,failures,observations,scope="Current VM with supplied recorded clock and simulated oversleep; exact manager sleep/order/sample/branch and journal byte/replay checks. No OS sleeps, native execution, media/device/Unity or live mismatch cause proof. Legacy synthetic-clock route remains separate."},new JsonSerializerOptions{WriteIndented=true}));
        if(failures.Count!=0)throw new InvalidOperationException(string.Join(Environment.NewLine,failures));
        Console.WriteLine($"PASS {checks} recorded manager/journal checks");
    }
}
