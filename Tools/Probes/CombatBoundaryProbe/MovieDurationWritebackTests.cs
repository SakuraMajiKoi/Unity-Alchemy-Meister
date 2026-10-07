using System.Diagnostics;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Legacy;

// Isolated numeric slices. Never resumes the stopped original BTL frame, starts
// media, bypasses0x236, reads text/images or changes the save/checkpoint.
internal static class MovieDurationWritebackTests
{
    internal static void Run(Sys4Vm original,Sys4Header header,IReadOnlyList<Sys4Instruction> instructions,string output)
    {
        var checks=0;void Check(bool ok,string message){if(!ok)throw new Exception(message);checks++;}
        Sys4Instruction At(int offset)=>instructions.Single(i=>i.ByteOffset==offset);
        int Local(uint key)=>original.TryGetLocalInteger(key,out var value)?value:0;
        int Global(uint key)=>original.TryGetGlobalInteger(key,out var value)?value:0;
        var row=Local(0x1000);var durationBase=At(0x10D48).Arguments[1].RawValue;var startBase=At(0x10D78).Arguments[1].RawValue;
        var matrixBase=At(0x10EA0).Arguments[1].RawValue;var widthCell=At(0x10EA0).Arguments[2].RawValue;
        var durationCell=unchecked(durationBase+(uint)row);var startCell=unchecked(startBase+(uint)row);
        var matrixCell=unchecked(matrixBase+(uint)(6*Global(widthCell)+row));
        var rng=original.RandomState;var draws=original.RandomModuloCount;var sourceDuration=Global(durationCell);
        var origin=new{row,durationBase,startBase,durationCell,startCell,matrixBase,widthCell,width=Global(widthCell),scheduledStart=Global(matrixCell),startMarker=Global(startCell),planned=Local(0x1002)};
        using var oracle=JsonDocument.Parse(File.ReadAllText(Path.Combine(TitleAssetResolver.WorkspaceRoot!,"Tools","Artifacts","CombatC2h","Verified","Bridge","completed-run-bridge.json")));
        var seconds=oracle.RootElement.GetProperty("stopSeconds").GetDouble();var duration=Sys4MovieQueryConversion.StoredDoubleMilliseconds(seconds);
        Check(duration==oracle.RootElement.GetProperty("stopMs").GetInt32(),"Recorded completed backend conversion differs");
        static Sys4Argument Lit(int value)=>new(0,unchecked((uint)value));
        static Sys4Instruction End(int offset)=>new(offset,2,"synthetic-completion",Array.Empty<Sys4Argument>());
        Sys4VmTrace Run(Sys4Vm vm,params Sys4Instruction[] rows)=>vm.Run(new Sys4Script(header,rows,rows[^1].ByteOffset+4));
        var samples=new List<object>();
        var branches=new List<object>();
        foreach(var milliseconds in new[]{duration,0,-1,int.MinValue,int.MaxValue})
        {
            var vm=new Sys4Vm();vm.SetLocalInteger(0x1000,row);vm.SetGlobalInteger(durationCell,sourceDuration);
            vm.SetGlobalInteger(durationCell-1,31);vm.SetGlobalInteger(durationCell+1,-7);
            var beforeRng=vm.RandomState;var watch=Stopwatch.StartNew();
            var trace=Run(vm,At(0x10D48),new(0x10D64,0x55,"synthetic-completed-query-write",new[]{At(0x10D64).Arguments[0],Lit(milliseconds)}),End(0x10D78));
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TryGetGlobalInteger(durationCell,out var written)&&written==milliseconds,"Pointer destination writeback differs");
            Check(vm.TryGetGlobalInteger(durationCell-1,out var left)&&left==31&&vm.TryGetGlobalInteger(durationCell+1,out var right)&&right==-7&&vm.RandomState==beforeRng,"Writeback damaged neighbor/RNG");
            // Deadline uses stored marker+duration, while extension uses authored
            // scheduled matrix time+duration. Do not silently equate these fields.
            vm.SetGlobalInteger(startCell,Global(startCell));vm.SetGlobalInteger(widthCell,Global(widthCell));vm.SetGlobalInteger(matrixCell,Global(matrixCell));
            vm.SetLocalInteger(0x1002,Local(0x1002));
            trace=Run(vm,At(0x10D78),End(0x10D94));Check(trace.StopReason==Sys4VmStopReason.Completed,"Start-marker pointer setup failed");
            trace=Run(vm,At(0x10E30),At(0x10E4C),At(0x10E68),End(0x10E84));
            var deadline=unchecked(Global(startCell)+milliseconds);
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TryGetLocalInteger(4077,out var actual)&&actual==deadline&&vm.TryGetLocalInteger(4081,out var less)&&less==(Local(0x1002)<deadline?1:0),"Signed deadline arithmetic/order differs");
            trace=Run(vm,At(0x10EA0),At(0x10ECC),At(0x10EE8),End(0x10F04));
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TryGetLocalInteger(0x1002,out var extended)&&extended==unchecked(Global(matrixCell)+milliseconds),"Scheduled-time extension differs");
            foreach(var planned in new[]{unchecked(deadline-1),deadline,unchecked(deadline+1)})
            {
                vm.SetLocalInteger(0x1002,planned);Run(vm,At(0x10D78),End(0x10D94));
                // Preserve real subroutine return semantics with an explicit
                // synthetic caller; the authored0x5 must have a return frame.
                var call=new Sys4Instruction(0x3C,0x8F,"isolated-caller",new[]{Lit((0x10E30-Sys4Header.Size)/4)});
                trace=Run(vm,new[]{call,End(0x48)}.Concat(instructions.Where(i=>i.ByteOffset is >=0x10E30 and <=0x10F04)).ToArray());
                var expected=planned<deadline?unchecked(Global(matrixCell)+milliseconds):planned;
                vm.TryGetLocalInteger(0x1002,out var result);
                Check(trace.StopReason==Sys4VmStopReason.Completed&&result==expected,$"Authored deadline branch/return differs: duration{milliseconds},planned{planned},expected{expected},actual{result},reason{trace.StopReason},label{trace.StopLabel}");
                branches.Add(new{milliseconds,planned,deadline,expected});
            }
            samples.Add(new{milliseconds,deadline,plannedBefore=Local(0x1002),needsExtension=Local(0x1002)<deadline,isolatedExtended=unchecked(Global(matrixCell)+milliseconds),workMs=watch.Elapsed.TotalMilliseconds});
        }
        {
            var vm=new Sys4Vm();var args=At(0x10EA0).Arguments.ToArray();args[2]=new(12,901);args[3]=new(12,902);
            var trace=Run(vm,new(0x10EA0,0x12C,"invalid-evaluation-priority",args),End(0x10ECC));
            Check(trace.StopReason==Sys4VmStopReason.InvalidOperand&&trace.StopLabel.Contains("0x386"),"Native row-before-width error priority differs");
        }
        object registry;
        {
            var vm=new Sys4Vm();vm.SetLocalInteger(0x1002,Local(0x1002));
            vm.TimerState.AdvanceHostTime(unchecked((uint)original.TimerState.VirtualTimeMilliseconds));
            var trace=Run(vm,instructions.Where(i=>i.ByteOffset is >=0xF1C0 and <0xF288).Append(End(0xF288)).ToArray());
            var records=vm.TextState.TimedBranches;
            var frames=Local(0x1002)/16+1;
            Check(trace.StopReason==Sys4VmStopReason.Completed&&records.Count==frames+3,"Authored timed registry record count differs");
            Check(records[0].Timestamp==16&&records[frames-1].Timestamp==frames*16&&records[frames].Timestamp==(frames+1)*16&&records[^1].Timestamp==(frames+1)*16+2,"Authored callback timestamps differ");
            Check(records[0].OnTimeTarget==15676&&records[0].OverdueTarget==15752&&records[^1].OnTimeTarget==16843&&records[^1].OverdueTarget==16843,"Frame/late/terminal callbacks conflated");
            Check(vm.TryGetLocalInteger(0x1003,out var originTime)&&originTime==unchecked((int)original.TimerState.VirtualTimeMilliseconds)&&vm.TimerState.SleepRequestCount==0,"Registry setup changed time or introduced wait");
            // Actual fallback callback's clock arithmetic; no media/animation body.
            vm.TimerState.AdvanceHostTime(37);
            trace=Run(vm,At(0xF65C),At(0xF668),End(0xF684));
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TryGetLocalInteger(0x1004,out var elapsed)&&elapsed==37,"Late callback elapsed clock differs");
            registry=new{records=records.Count,frameInterval=16,regularFrames=frames,lastTimestamp=records[^1].Timestamp,frameTarget="0xF52C",lateTarget="0xF65C",terminalReturnTarget="0x10768",originTime,elapsed=37,scope="registry-and-clock-only:callback-body-not-executed"};
        }
        {
            var vm=new Sys4Vm();vm.TimerState.AdvanceHostTime(uint.MaxValue-2);
            Run(vm,new(0x3C,0x23C,"sample",Array.Empty<Sys4Argument>()),End(0x40));
            vm.TimerState.AdvanceHostTime(5);
            var trace=Run(vm,new(0x3C,0x23C,"sample",Array.Empty<Sys4Argument>()),new(0x40,0xD0,"read",new[]{new Sys4Argument(9,4100)}),End(0x4C));
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TimerState.NativeField55DF4==uint.MaxValue-2&&vm.TimerState.NativeField55DF0==2&&vm.TryGetLocalInteger(4100,out var now)&&now==2,"Clock wrap/sample state differs");
            Check(vm.RandomModuloCount==0&&vm.TimerState.SleepRequestCount==0,"Clock sample/read introduced wait/RNG");
        }
        Check(original.RandomState==rng&&original.RandomModuloCount==draws&&Global(durationCell)==sourceDuration&&Local(0x1000)==row,"Isolated proof mutated original checkpoint");
        File.WriteAllText(Path.Combine(output,"movie-duration-writeback.json"),JsonSerializer.Serialize(new{status="PASS",checks,origin,seconds,duration,samples,branches,registry,originalCheckpoint="untouched:0x236-not-executed",queryWrite="explicit-synthetic-service-boundary:normal-VM-pointer-writer",vmQueryOpcodeWired=false},new JsonSerializerOptions{WriteIndented=true}));
    }
}
