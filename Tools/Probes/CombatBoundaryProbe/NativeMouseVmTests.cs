using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeMouseVmTests
{
    internal static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native mouse VM: "+name);}
        static Sys4Argument L(int value)=>new(0,unchecked((uint)value));
        static Sys4Argument G(uint value)=>new(3,value);
        var instructions=new List<Sys4Instruction>{
            new(60,0x55,"first",new[]{G(1),L(1)}),new(80,0x55,"second",new[]{G(2),L(2)}),
            new(100,2,"end",Array.Empty<Sys4Argument>())};
        for(var index=0;index<6;index++)
        {
            var start=104+index*24;
            instructions.Add(new(start,0x55,"callback",new[]{G((uint)(3+index)),L(10+index)}));
            instructions.Add(new(start+20,5,"return",Array.Empty<Sys4Argument>()));
        }
        var script=new Sys4Script(header,instructions.ToArray(),248);
        foreach(var click in new[]{false,true})
        {
            var physical=new Sys4NativeDeviceInput(true,false);var hidden=new List<int>();
            var (journal,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new Exception("unexpected sleep"));
            Sys4Vm Make(WorkspaceHostClockJournal.Clock source)
            {
                var vm=new Sys4Vm();vm.StartRootScript(script,"MOUSE_TEST.BIN");
                vm.TimerState.AttachNativeClock(source.Bind(()=>0));vm.AttachNativeInputHost(source.BindInput(()=>0,physical));
                vm.AttachNativeSkipInputPolicy(()=>0,()=>42,()=>{});vm.AttachNativeMouseRegionPolicy(layer=>hidden.Add(layer));
                vm.NativeHostFlagsA5198=0xC8000000;vm.TextState.NativeField13DC=1;vm.TextState.NativeField71F2C=17;
                vm.MouseRegionState.Reset();
                vm.MouseRegionState.TryRegister(new(10,20,30,40,11,17,23),"MOUSE_TEST.BIN",out _);
                vm.MouseRegionState.TryRegister(new(30,20,50,40,29,35,41),"MOUSE_TEST.BIN",out _);
                vm.MouseRegionState.BeginTracking(10000,20,30);return vm;
            }
            int Execute(Sys4Vm vm,bool verify)
            {
                var first=vm.StepFrame(1);
                if(verify)Check(first.ResumeByteOffset==(click?152:104)&&vm.TryGetGlobalInteger(1,out var v)&&v==1,
                    "authored instruction executes once before post-instruction mouse callback");
                if(click)
                {
                    if(verify)Check(vm.MouseRegionState.ActiveRegionIndex==-1&&hidden.Count==0&&
                        (vm.NativeInputCallbacks!.PendingMask&0x10)==0&&(vm.NativeInputCallbacks.PendingMask&0x40)!=0,
                        "click strips confirm, clears live hover, retains skip and does not hide caret");
                    vm.StepFrame(1);var returned=vm.StepFrame(1);
                    if(verify)Check(vm.TryGetGlobalInteger(5,out var value)&&value==12&&returned.ResumeByteOffset==80,
                        "third target executes then returns to exact post-instruction PC"); return returned.ResumeByteOffset;
                }
                else
                {
                    if(verify)Check(hidden.SequenceEqual(new[]{17})&&vm.NativeHostFlagsA5198==0x08000000,
                        "hover clears acknowledgement/caret flags and hides exact caret layer once");
                    vm.StepFrame(1);var returned=vm.StepFrame(1);
                    if(verify)Check(vm.TryGetGlobalInteger(3,out var value)&&value==10&&returned.ResumeByteOffset==80,
                        "enter target executes then returns to original next instruction");
                    vm.MouseRegionState.UpdateNativeLogicalHover(40,30);var left=vm.StepFrame(1);
                    if(verify)Check(left.ResumeByteOffset==128&&vm.MouseRegionState.NativeEnterPending,
                        "changed hover selects old leave after authored second instruction");
                    var entered=vm.StepFrame(1);
                    if(verify)Check(entered.ResumeByteOffset==176&&vm.TryGetGlobalInteger(4,out var leave)&&leave==11,
                        "following leave instruction dispatches pending new enter before leave return");
                    vm.StepFrame(1);var enterReturn=vm.StepFrame(1);var leaveReturn=vm.StepFrame(1);
                    if(verify)Check(enterReturn.ResumeByteOffset==148&&leaveReturn.ResumeByteOffset==100&&
                        vm.TryGetGlobalInteger(6,out var enter)&&enter==13,"nested enter returns through leave then exact original PC"); return leaveReturn.ResumeByteOffset;
                }
            }
            if(click)physical.CaptureKeyboard(16,0);
            var vm=Make(clock);var finalOffset=Execute(vm,true);var polls=physical.HeldPollCount;
            using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))journal.Write(writer,0);
            bytes.Position=0;WorkspaceHostClockJournal loaded;
            using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))loaded=WorkspaceHostClockJournal.Read(reader,0);
            hidden.Clear();var replay=loaded.Replay();var restored=Make(replay);var restoredOffset=Execute(restored,false);replay.RequireConsumed();
            Check(restoredOffset==finalOffset&&restored.SubroutineCallCount==vm.SubroutineCallCount&&
                restored.NativeHostFlagsA5198==vm.NativeHostFlagsA5198&&physical.HeldPollCount==polls,
                "fresh serialized replay preserves mouse callback nesting/PC/flags without physical queries");
        }
        {
            var physical=new Sys4NativeDeviceInput(false,false);
            var (_,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>{});
            var vm=new Sys4Vm();vm.StartRootScript(script,"ACTIVE.BIN");
            vm.TimerState.AttachNativeClock(clock.Bind(()=>0));vm.AttachNativeInputHost(clock.BindInput(()=>0,physical));
            vm.AttachNativeSkipInputPolicy(()=>0,()=>42,()=>{});vm.AttachNativeMouseRegionPolicy(_=>throw new Exception("foreign caret mutated"));
            vm.NativeHostFlagsA5198=0x08000000;vm.TextState.NativeField13DC=1;
            vm.MouseRegionState.TryRegister(new(0,0,10,10,11,17,23),"FOREIGN.BIN",out _);vm.MouseRegionState.BeginTracking(10000,5,5);
            var result=vm.StepFrame(1);
            Check(result.StopReason==Sys4VmStopReason.InvalidOperand&&result.StopLabel=="native mouse callback belongs to a different script"&&vm.SubroutineCallCount==0,
                "native owner mismatch rejects before return push or caret mutation");
        }
        File.WriteAllText(Path.Combine(output,"native-mouse-vm-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,
            scope="actual VM skip-path post-instruction enter/leave/click callbacks, nesting, caret action, owner rejection and serialized device-free replay",
            remaining="message acknowledgement manager, recorded physical position/mapping and real caret-render owner before GameSession activation"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
