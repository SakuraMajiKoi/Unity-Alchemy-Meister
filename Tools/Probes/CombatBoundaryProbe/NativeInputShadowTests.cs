using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeInputShadowTests
{
    internal static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native input bank shadow: "+name);}
        static Sys4Argument L(int value)=>new(0,unchecked((uint)value));
        static Sys4Argument G(uint value)=>new(3,value);
        var root=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0xFB,"register-root",new[]{L(1),L(25)}),
            new Sys4Instruction(80,3,"call-child",new[]{L(2)}),
            new Sys4Instruction(92,0xFF,"begin",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(96,0x100,"dispatch",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(100,2,"end",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(160,0x55,"root-callback",new[]{G(7),L(111)}),
            new Sys4Instruction(180,5,"return",Array.Empty<Sys4Argument>())},184);
        var child=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0xFB,"register-child",new[]{L(1),L(26)}),
            new Sys4Instruction(80,2,"end",Array.Empty<Sys4Argument>())},84);
        Sys4Vm Make(bool shadow)
        {
            var vm=new Sys4Vm();if(shadow)vm.EnableNativeInputBankShadow();
            vm.InputState.TrySetNativeActionCount(2);
            vm.ExternalScriptResolver=id=>new Sys4ResolvedScript(id,"CHILD.BIN",child);
            vm.StartRootScript(root,"ROOT.BIN");return vm;
        }
        var original=Make(false);var tracked=Make(true);
        var oldTrace=original.StepFrame(2);var trackedTrace=tracked.StepFrame(2);
        Check(oldTrace.ActiveScriptName==trackedTrace.ActiveScriptName&&oldTrace.ExecutedInstructionCount==trackedTrace.ExecutedInstructionCount&&
            original.InputState.CallbackRegistrationCount==tracked.InputState.CallbackRegistrationCount,"shadow preserves legacy call/registration execution");
        Check(!tracked.CanPromoteNativeInputBank&&tracked.NativeInputSlot==1&&tracked.NativeInputCallbacks!.Target(0,1)==25,
            "suspended root bank retained independently of child");
        oldTrace=original.StepFrame(2);trackedTrace=tracked.StepFrame(2);
        Check(oldTrace.StopByteOffset==trackedTrace.StopByteOffset&&oldTrace.ExecutedInstructionCount==trackedTrace.ExecutedInstructionCount&&
            original.InputState.CallbackRegistrationCount==tracked.InputState.CallbackRegistrationCount&&tracked.CanPromoteNativeInputBank,
            "legacy return outcome and counters preserved, promotion only at root");
        Check(tracked.NativeInputCallbacks!.Target(0,1)==25&&tracked.NativeInputCallbacks.Target(1,1)==-1,
            "child disposal leaves root target intact rather than cloning last global callback");
        var physical=new Sys4NativeDeviceInput(false,false);physical.CaptureKeyboard(2,0);
        var (_,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>{});
        tracked.TimerState.AttachNativeClock(clock.Bind(()=>0));tracked.AttachNativeInputHost(clock.BindInput(()=>0,physical));
        Check(!tracked.CanPromoteNativeInputBank&&tracked.NativeInputCallbacks.Target(0,1)==25,
            "promotion keeps reconstructed context bank and cannot repeat");
        tracked.StepFrame(1);tracked.StepFrame(1);tracked.StepFrame(1);
        Check(tracked.TryGetGlobalInteger(7,out var value)&&value==111,
            "actual native callback dispatch uses reconstructed root target after legacy child overwrote global callback");
        tracked.StepFrame(1);Check(tracked.StepFrame(2).StopReason==Sys4VmStopReason.Completed,
            "native scan returns once and completes original root");
        try{tracked.EnableNativeInputBankShadow();throw new Exception("late shadow accepted");}
        catch(InvalidOperationException){checks++;}
        File.WriteAllText(Path.Combine(output,"native-input-shadow-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,
            scope="passive per-context registration/lifecycle reconstruction under legacy execution, promotion without cloning global callbacks, actual promoted root callback dispatch",
            remaining="versioned GameSession activation and replay/save migration, physical capture and reached managers"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
