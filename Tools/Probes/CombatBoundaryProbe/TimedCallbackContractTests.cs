using System.Text.Json;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class TimedCallbackContractTests
{
    public static void Run(string root, IReadOnlyVfs vfs, string output)
    {
        var bytes = vfs.ReadAllBytes("BTL.BIN");
        var header = Sys4Header.Parse(bytes);
        var results = new List<object>();
        var failures = new List<string>();
        var checks = 0;
        void Check(bool condition, string name)
        {
            checks++;
            if (!condition) failures.Add(name);
        }
        static Sys4Argument Lit(int value) => new(0, unchecked((uint)value));
        static Sys4Argument Local(uint value) => new(9, value);
        static Sys4Instruction Op(int offset, uint code, params Sys4Argument[] args) => new(offset, code, "isolated-timed-contract", args);
        // All callbacks are synthetic numeric bodies. Never run BTL media or unknown content.
        var script = new Sys4Script(header, new[] {
            Op(0x3C,0xD5,Lit(-1)), Op(0x48,2),
            Op(0x100,0x55,Local(1),Lit(1)), Op(0x114,0x8F,Lit((0x180-Sys4Header.Size)/4)), Op(0x120,5),
            Op(0x140,0x55,Local(1),Lit(2)), Op(0x154,5),
            Op(0x180,0x55,Local(2),Lit(3)), Op(0x194,5)
        },0x198);
        int Word(int offset) => (offset-Sys4Header.Size)/4;
        Sys4Vm New(int timestamp=10, int next=20, int target=0x100, uint origin=0)
        {
            var vm = new Sys4Vm();
            vm.Start(script);
            vm.TimerState.AdvanceHostTime(origin);
            vm.TextState.ResetTimedBranches(); // Authored D3 resets last index to -1.
            vm.TextState.AddTimedBranch(timestamp,100,target == -1 ? -1 : Word(target),Word(0x140));
            vm.TextState.AddTimedBranch(next,100,Word(0x100),Word(0x140));
            vm.TextState.AddTimedBranch(unchecked(next+10),100,Word(0x100),Word(0x140));
            return vm;
        }
        object Replay(uint origin, uint elapsed, int first, int next, int expected, string name)
        {
            var vm=New(first,next,origin:origin);var rng=vm.RandomState;
            var initial=vm.StepFrame(1); // Initialize clock once, honoring initial authored sleep.
            vm.TimerState.AdvanceHostTime(elapsed);
            if (elapsed==uint.MaxValue) vm.TimerState.AdvanceHostTime(1);
            var dispatch=vm.StepFrame(1);
            var continuation=vm.StepFrame(100);
            vm.TryGetLocalInteger(1,out var selected);
            vm.TryGetLocalInteger(2,out var nested);
            Check(initial.StopReason==Sys4VmStopReason.Waiting,name+":initial wait");
            Check(selected==expected,name+":target arithmetic");
            Check(continuation.StopReason==Sys4VmStopReason.Waiting && continuation.StopOpcode==0xD5,name+":callback return to wait");
            Check(vm.ReturnCount==(expected==1?2:1),name+":nested return ownership");
            Check(expected!=1 || nested==3,name+":nested callback body");
            Check(vm.RandomState==rng&&vm.RandomModuloCount==0,name+":RNG unchanged");
            return new{name,origin,elapsed,first,next,expected,selected,nested,dispatch=dispatch.StopReason.ToString(),continuation=continuation.StopReason.ToString(),continuation.StopLabel,vm.ReturnCount,clock=vm.TimerState.VirtualTimeMilliseconds};
        }
        results.Add(Replay(0,0,10,20,1,"on-time"));
        results.Add(Replay(0,10,10,20,1,"next-equal-not-overdue"));
        results.Add(Replay(0,11,10,20,2,"next-strictly-overdue"));
        results.Add(Replay(uint.MaxValue-5,0,10,20,1,"origin-wrap"));
        // After initial sleep10, elapsed wraps to10 again at uint32 overflow.
        results.Add(Replay(0,uint.MaxValue,10,20,1,"elapsed-wrap"));
        // Native signed subtraction interprets this wrapped delay as positive;
        // it must wait instead of dispatching a callback far beyond half-range.
        {
            var vm=New();vm.StepFrame(1);vm.TimerState.AdvanceHostTime(0x80000001);
            var trace=vm.StepFrame(1);
            Check(trace.StopReason==Sys4VmStopReason.Waiting && vm.TextState.NativeField63984==0,"signed-delay-wrap:must-wait");
        }
        {
            var vm=New(target:-1);vm.StepFrame(1);var trace=vm.StepFrame(1);
            Check(trace.StopReason==Sys4VmStopReason.Waiting&&vm.TextState.NativeField63984==1&&vm.ReturnCount==0,"absent-target:advance-without-return-frame");
        }
        {
            var vm=New();vm.StepFrame(1);vm.StepFrame(1);vm.StepFrame(100);
            vm.StepFrame(1);var trace=vm.StepFrame(100);
            results.Add(new{name="final-boundary",reason=trace.StopReason.ToString(),trace.StopLabel,trace.StopByteOffset,cursor=vm.TextState.NativeField63984,vm.ReturnCount});
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TextState.NativeField63984==2,"D5-last-index-boundary");
            Check(vm.ReturnCount==4,"successive-callbacks:balanced-nested-stack");
        }
        var replayA=Replay(123,0,10,20,1,"deterministic-reconstruction");
        var replayB=Replay(123,0,10,20,1,"deterministic-reconstruction");
        Check(JsonSerializer.Serialize(replayA)==JsonSerializer.Serialize(replayB),"same-input-clock-journal:identical-reconstruction");
        results.Add(replayA);
        var numeric=MovieDurationTimelineReview.Scan(root,bytes);
        {
            var terminal=numeric.Single(i=>i.ByteOffset==0x10768);
            Check(terminal.Opcode==5&&terminal.Arguments.Count==0,"authored-terminal-is-return:not-media");
            var vm=new Sys4Vm();
            vm.Start(new Sys4Script(header,new[]{Op(0x3C,0xD5,Lit(-1)),Op(0x48,2),terminal},0x1076C));
            vm.TextState.ResetTimedBranches();
            foreach(var time in new[]{10,20,30}) vm.TextState.AddTimedBranch(time,100,Word(terminal.ByteOffset),Word(terminal.ByteOffset));
            Sys4VmTrace trace=null!;
            for(var frame=0;frame<8;frame++) { trace=vm.StepFrame(100); if(trace.StopReason!=Sys4VmStopReason.Waiting) break; }
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.ReturnCount==2,"authored-terminal-return:balanced-dispatch");
            Check(vm.MaxCallDepth==1&&vm.TextState.NativeField63984==2,"authored-terminal:last-index-boundary");
            Check(vm.RandomModuloCount==0&&vm.TimerState.VirtualTimeMilliseconds==20,"authored-terminal:no-RNG-or-extra-time");
            results.Add(new{name="authored-terminal-return",callback="0x10768",vm.ReturnCount,vm.MaxCallDepth,clock=vm.TimerState.VirtualTimeMilliseconds});
        }
        var bodies=numeric.Where(i=>i.ByteOffset>=0xF52C&&i.ByteOffset<=0x10F04).Select(i=>new {offset=$"0x{i.ByteOffset:X}",opcode=$"0x{i.Opcode:X}",args=i.Arguments.Select(a=>new{a.Type,a.RawValue})});
        File.WriteAllText(Path.Combine(output,"timed-callback-contract.json"),JsonSerializer.Serialize(new{status=failures.Count==0?"PASS":"FAIL",checks,failures,results,source=Convert.ToHexString(SHA256.HashData(bytes)),scope="synthetic-callbacks:numeric-BTL-inventory-only:no-movie:no-direct-VM-snapshot",bodies},new JsonSerializerOptions{WriteIndented=true}));
        if(failures.Count>0) throw new InvalidOperationException(string.Join("; ",failures));
        Console.WriteLine($"PASS timed_callbacks={checks} assertions");
    }
}
