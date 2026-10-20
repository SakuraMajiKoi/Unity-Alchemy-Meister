using Kamidori.Runtime.Fixtures;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class CanonicalRoute570Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool yes,string name){checks++;if(!yes)throw new InvalidOperationException("Route570: "+name);}
        var bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(0x20,4),0x1c);
        var header=Sys4Header.Parse(bytes);
        var script=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0xc8,"sleep",new[]{new Sys4Argument(0,1)}),
            new Sys4Instruction(72,0x55,"write",new[]{new Sys4Argument(3,7),new Sys4Argument(0,42)}),
            new Sys4Instruction(92,2,"return",Array.Empty<Sys4Argument>())},96);
        var done=false;var requests=0;var samples=0;var input=0;
        var recorded=WorkspaceHostClockJournal.Record(0,0,()=>{samples++;return 1000u;},_=>requests++,()=>done,_=>throw new Exception("Unexpected tail"));
        var vm=new Sys4Vm();vm.Start(script);vm.TimerState.AttachNativeClock(recorded.Clock.Bind(()=>input));
        var request=vm.StepFrame(20);
        Check(CanonicalRoutePass570.IsAuthoredShortSleep(request,60),"actual instruction-bearing asynchronous C8 is a route boundary");
        Check(!CanonicalRoutePass570.IsEmptyShortSleepPoll(request),"request is not an empty worker poll");
        Check(!CanonicalRoutePass570.IsAuthoredShortSleep(request,72),"other site cannot satisfy this route boundary");
        Check(CanonicalRoutePass570.IsMenuCallbackWait(request,0,60),"B counterexample: absent callback with instruction-bearing async Waiting stays in menu");
        Check(!CanonicalRoutePass570.IsMenuCallbackWait(request,1,60),"dispatched callback progresses route instead of waiting");
        var sampleCount=samples;input++;var poll=vm.StepFrame(20);
        Check(CanonicalRoutePass570.IsEmptyShortSleepPoll(poll),"actual pending zero-instruction pass never repeats a route decision");
        Check(!CanonicalRoutePass570.IsAuthoredShortSleep(poll,60),"empty poll cannot satisfy the authored decision boundary");
        Check(!CanonicalRoutePass570.IsMenuCallbackWait(poll,0,60),"empty polls are handled separately before phase decisions");
        Check(samples==sampleCount&&requests==1&&!vm.TryGetGlobalInteger(7,out _),"classification preserves blocked clock/state and exactly one worker request");
        done=true;input++;var end=vm.StepFrame(20);
        Check(end.StopReason==Sys4VmStopReason.Completed&&vm.TryGetGlobalInteger(7,out var value)&&value==42,"worker completion resumes original VM without skipping work");
        Check(!CanonicalRoutePass570.IsAuthoredShortSleep(end,60)&&!CanonicalRoutePass570.IsEmptyShortSleepPoll(end),"terminal trace is not a sleep boundary");
        var immediate=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>{},()=>true,_=>throw new Exception("Unexpected tail"));
        var sync=new Sys4Vm();sync.Start(script);sync.TimerState.AttachNativeClock(immediate.Clock.Bind(()=>0));var completed=sync.StepFrame(20);
        Check(CanonicalRoutePass570.IsAuthoredShortSleep(completed,60),"synchronous completed short sleep keeps historical boundary");
        Check(CanonicalRoutePass570.IsMenuCallbackWait(completed,0,60),"synchronous and asynchronous absent-callback waits use one contract");
        var state=vm.InputState;state.ApplyHostSnapshot(new Sys4InputSnapshot(true,true,true,true,317,211,0xffffffff,0xffffffff,7));
        var snapshot=CanonicalRoutePass570.Snapshot(state);
        Check(snapshot.IsAvailable&&snapshot.PhysicalLeftButtonDown&&snapshot.PhysicalRightButtonDown&&snapshot.SwapMouseButtons&&snapshot.CursorX==317&&snapshot.CursorY==211,"injected pointer and raw button state survive GameSession handoff");
        Check(snapshot.HeldActionMask==0&&snapshot.TriggeredActionMask==0&&snapshot.WheelDelta==0,"route does not duplicate native action masks or invent wheel input");
        state.ApplyHostSnapshot(new Sys4InputSnapshot(false,false,false,false,-101,77));snapshot=CanonicalRoutePass570.Snapshot(state);
        Check(!snapshot.IsAvailable&&!snapshot.PhysicalLeftButtonDown&&!snapshot.PhysicalRightButtonDown&&snapshot.CursorX==-101&&snapshot.CursorY==77,"availability/release and signed coordinates preserved");
        File.WriteAllText(Path.Combine(output,"canonical-route570.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Actual pure VM asynchronous C8 request/poll/resume and injected route snapshot handoff; no native/GPU/frame/player acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} route handoff checks");
    }
}
