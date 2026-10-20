using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class CanonicalBattlePump597Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;var calls=0;
        void Check(bool yes,string name){checks++;if(!yes)throw new InvalidOperationException("BattlePump597: "+name);}
        var bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(0x20,4),0x1c);
        var header=Sys4Header.Parse(bytes);
        Sys4Vm Wait(string name,int offset,bool complete=true)
        {
            var vm=new Sys4Vm();vm.StartRootScript(new Sys4Script(header,new[]{
                new Sys4Instruction(offset,0xC8,"numeric wait",new[]{new Sys4Argument(0,1)}),
                new Sys4Instruction(offset+12,2,"end",Array.Empty<Sys4Argument>())},offset+16),name);
            var clock=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>{},()=>complete,_=>throw new Exception("Unexpected tail"));
            vm.TimerState.AttachNativeClock(clock.Clock.Bind(()=>0));return vm;
        }
        var pump=new Sys4CanonicalGameSessionOwner.BattlePreparationPump(()=>calls++);
        var noDraw=new Sys4CanonicalFrameHost.GatedResult(false,false,false,false);
        var draw=new Sys4CanonicalFrameHost.GatedResult(true,true,true,true);
        void Pass(Sys4CanonicalGameSessionOwner.BattlePreparationPump p,Sys4VmTrace t)=>p.AfterFramePass(t,noDraw);
        foreach(var name in new[]{"SYSTEM4.BIN","GAMESTART.BIN","BTL.BIN","AIM.BIN"})
        {Pass(pump,Wait(name,0x5284).StepFrame(20));Check(calls==0,"other script cannot arm: "+name);}
        Pass(pump,Wait("FIELD.BIN",60).StepFrame(20));Check(calls==0,"other FIELD wait cannot arm");
        var field=Wait("FIELD.BIN",0x5284);var trace=field.StepFrame(20);var random=field.RandomState;var time=field.TimerState.VirtualTimeMilliseconds;
        Check(trace.StopReason==Sys4VmStopReason.StepLimit&&trace.StopLabel=="native-short-sleep-completed"&&trace.StopOpcode==0xC8&&trace.StopByteOffset==0x5284,"actual VM emits synchronous FIELD boundary");
        Pass(pump,trace);Check(calls==0,"arming pass does not pump before old route eligibility");
        Check(field.RandomState==random&&field.TimerState.VirtualTimeMilliseconds==time,"policy does not advance clock/RNG");
        Pass(pump,Wait("BUNKI.BIN",60).StepFrame(20));Check(calls==1,"external wait keeps queue moving");
        Pass(pump,Wait("BTL.BIN",60).StepFrame(20));Check(calls==1,"BTL retains exact-entry readiness");
        Pass(pump,Wait("FIELD.BIN",60).StepFrame(20));Check(calls==2,"FIELD return remains eligible");
        var budget=new Sys4Vm();budget.StartRootScript(new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x55,"numeric move",new[]{new Sys4Argument(3,7),new Sys4Argument(0,42)}),
            new Sys4Instruction(80,2,"end",Array.Empty<Sys4Argument>())},84),"FIELD.BIN");
        var partial=budget.StepFrame(1);Check(Sys4CanonicalFrameHost.IsInstructionBudgetPass(partial),"real instruction-budget counterexample");
        Pass(pump,partial);Check(calls==2,"partial state cannot start work");
        Pass(pump,budget.StepFrame(1));Check(calls==2,"completion cannot launch work");
        Sys4VmTrace Controlled(Sys4VmStopReason reason,string label)=>new(0,0,0,0,0,reason,0xC8,0x5284,label,0,0,0,0,0,0,0,0,0,
            field.RenderState,field.TransitionState,field.AudioState,field.InputState,field.TimerState,field.TextState,0,0,0,0,0,0,0,0,null,"FIELD.BIN");
        foreach(var reason in new[]{Sys4VmStopReason.EngineTermination,Sys4VmStopReason.InvalidOperand,Sys4VmStopReason.UnsupportedOpcode,Sys4VmStopReason.MissingInstruction})
        {Pass(pump,Controlled(reason,"failure"));Check(calls==2,"failed trace cannot launch: "+reason);}
        Pass(pump,Controlled(Sys4VmStopReason.Waiting,"movie-host-work"));Check(calls==2,"blocked helper pass cannot enqueue work");
        var failure=new Sys4CanonicalGameSessionOwner.BattlePreparationPump(()=>throw new InvalidOperationException("controlled preparation failure"));
        Pass(failure,trace);
        var propagated=false;try{Pass(failure,Wait("BUNKI.BIN",60).StepFrame(20));}catch(InvalidOperationException e){propagated=e.Message=="controlled preparation failure";}
        Check(propagated,"failure propagates without retry");
        pump.AfterFramePass(trace,null);Check(calls==2,"absent frame procedure cannot pump");
        pump.AfterFramePass(trace,draw);Check(calls==3,"drawing complete gate remains eligible");
        pump.AfterFramePass(trace,noDraw);Check(calls==4,"non-drawing complete gate remains eligible without starving queue");
        var asyncCalls=0;var asyncPump=new Sys4CanonicalGameSessionOwner.BattlePreparationPump(()=>asyncCalls++);
        var pending=Wait("FIELD.BIN",0x5284,false);var request=pending.StepFrame(20);var poll=pending.StepFrame(20);
        Check(request.StopReason==Sys4VmStopReason.Waiting&&request.FrameExecutedInstructionCount>0&&poll.FrameExecutedInstructionCount==0,"actual pending request and empty worker poll");
        Pass(asyncPump,poll);Pass(asyncPump,Wait("BUNKI.BIN",60).StepFrame(20));Check(asyncCalls==0,"empty sleep poll cannot arm preparation");
        Pass(asyncPump,request);Check(asyncCalls==0,"pending authored request arms without pumping");
        Pass(asyncPump,Wait("BUNKI.BIN",60).StepFrame(20));Check(asyncCalls==1,"next complete pass pumps after pending request");
        File.WriteAllText(Path.Combine(output,"battle-pump597.json"),JsonSerializer.Serialize(new{status="PASS",checks,calls,
            scope="Shared policy with actual numeric VM wait/budget/completion and controlled blocked/failure traces; fake preparation action. No movie helper/Unity/timing/native acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} battle preparation eligibility checks");
    }
}
