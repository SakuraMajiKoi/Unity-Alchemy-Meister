using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeHostCallbackVmTests
{
    internal static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Native host callback VM: "+name);}
        static Sys4Argument L(int value)=>new(0,unchecked((uint)value));
        static Sys4Argument G(uint value)=>new(3,value);
        Sys4Script Script(int value)=>new(header,new[]{
            new Sys4Instruction(60,0xFB,"register",new[]{L(1),L(value)}),
            new Sys4Instruction(80,0x55,"mov",new[]{G(7),L(value)}),
            new Sys4Instruction(100,2,"end",Array.Empty<Sys4Argument>())},104);
        Sys4Vm Make()
        {
            var vm=new Sys4Vm();vm.StartRootScript(Script(10),"ROOT.BIN");
            var (_,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new Exception("unexpected sleep"));
            vm.TimerState.AttachNativeClock(clock.Bind(()=>0));
            vm.AttachNativeInputHost(clock.BindInput(()=>0,new Sys4NativeDeviceInput(false,false)));
            vm.ExternalScriptResolver=id=>new Sys4ResolvedScript(id,$"CALLBACK{id}.BIN",Script(id));
            vm.NativeContextResolver=id=>new Sys4ResolvedScript(id,$"RETAINED{id}.BIN",Script(id+100));
            return vm;
        }
        foreach(var flags in new[]{0u,1u,0x4000u,0x200000u,0xFFFFFFFFu})
        foreach(var callbackFlags in new[]{0u,0x4000u,0x200000u,0xFFFFFFFFu})
        {
            var vm=Make();vm.NativeHostFlagsA5198=flags;
            Check(vm.QueueNativeHostCallback(1,out _)&&vm.NativeHostCallbackActive&&
                vm.NativeInputSlot==37&&vm.NativeHostFlagsA5198==0,"positive callback uses reserved37 and clears saved flags");
            var trace=vm.StepFrame(2);
            Check(trace.ActiveScriptName=="CALLBACK1.BIN"&&vm.NativeInputCallbacks!.Target(37,1)==1&&
                vm.NativeInputCallbacks.Target(0,1)==-1,"callback37 owns separate bank");
            vm.NativeHostFlagsA5198=callbackFlags;
            vm.StepFrame(1);
            Check(vm.NativeInputSlot==0&&!vm.NativeHostCallbackActive&&
                vm.NativeHostFlagsA5198==((callbackFlags&0x4000)|(flags&0xFFDFFFFF)),
                "sentinel return restores saved flags minus200000 plus current voice4000");
            Check(vm.NativeInputCallbacks.Target(37,1)==1&&vm.NativeInputCallbacks.Target(0,1)==-1,
                "sentinel return retains reserved bank");
            // Pending authored sleeps would block later work; verify caller PC
            // through a zero-flags root continuation independently below.
        }
        {
            var vm=Make();vm.StepFrame(1);
            Check(vm.NativeInputCallbacks!.Target(0,1)==10,"caller registration before host interrupt");
            Check(vm.QueueNativeHostCallback(1,out _)&&vm.QueueNativeHostCallback(2,out _)&&
                vm.NativeHostCallbackQueueCount==1&&vm.NativeHostCallbackActivationCount==1,
                "busy callback queues following resource without nesting activation");
            vm.StepFrame(3);
            Check(vm.NativeHostCallbackActive&&vm.NativeHostCallbackActivationCount==2&&
                vm.NativeInputSlot==37&&vm.NativeInputCallbacks.Target(37,1)==-1,
                "FIFO return starts next resource and disposes prior reserved callback bank");
            vm.StepFrame(3);
            Check(!vm.NativeHostCallbackActive&&vm.NativeInputSlot==0&&vm.NativeInputCallbacks.Target(37,1)==2,
                "second FIFO return retains last resource37");
            var trace=vm.StepFrame(2);
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TryGetGlobalInteger(7,out var value)&&value==10&&
                vm.NativeInputCallbacks.Target(0,1)==10,"caller resumes original PC, data and bank after callbacks");
        }
        {
            var vm=Make();vm.NativeHostField635D8=1;
            Check(vm.QueueNativeHostCallback(-1,out _)&&vm.NativeHostCallbackQueueCount==0,"minus1 ignored");
            Check(vm.QueueNativeHostCallback(0,out _)&&vm.QueueNativeHostCallback(3,out _)&&
                !vm.NativeHostCallbackActive&&vm.NativeHostCallbackQueueCount==2,"host gate defers FIFO activation");
            vm.NativeHostField635D8=0;vm.TryDispatchNativeHostCallback(out _);
            Check(!vm.NativeHostCallbackActive&&vm.NativeHostCallbackQueueCount==1,"zero consumes one queue entry without draining following entry");
            vm.TryDispatchNativeHostCallback(out _);vm.StepFrame(3);
            Check(vm.NativeInputCallbacks!.Target(37,1)==3,"next explicit dispatch activates pending positive resource");
            vm.NativeContextResolver=null;
            Check(vm.QueueNativeHostCallback(-37,out _)&&vm.NativeHostCallbackActive,
                "negative37 resolves mutable last-loaded callback resource without startup resolver");
            vm.StepFrame(2);
            Check(vm.TryGetGlobalInteger(7,out var value)&&value==3&&vm.NativeInputCallbacks.Target(37,1)==3,
                "negative retained callback reuses resource and bank");
            vm.StepFrame(1);
            Check(!vm.NativeHostCallbackActive&&vm.NativeInputSlot==0,"negative callback sentinel return");
        }
        {
            var vm=Make();
            Check(vm.QueueNativeHostCallback(-29,out _)&&vm.NativeInputSlot==29,"negative retained context uses explicit slot");
            vm.StepFrame(3);
            Check(vm.NativeInputCallbacks!.Target(29,1)==129&&vm.NativeInputSlot==0,
                "negative callback retains context bank on sentinel return");
            Check(!vm.QueueNativeHostCallback(int.MinValue,out var error)&&error!.Contains("10001"),
                "invalid signed retained slot rejects without integer overflow");
            Check(!vm.NativeHostCallbackActive,"invalid callback does not publish active context");
        }
        File.WriteAllText(Path.Combine(output,"native-host-callback-vm-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,flaggedInstructionPathIntegrated=false,
            nativeEvidence="NativeCallbackQueue143/0040F4D0,NativeFlaggedFlush143/0040F600,NativeInputContextSlots140/00418360",
            scope="native FIFO and gate, ignored minus1/consumed zero, reserved positive37 mutable resource, negative retained contexts, sentinel PC/bank/flags restore"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
