#nullable enable
using System;
using System.IO;
using System.Text.Json;
using Kamidori.Scripting;

internal static partial class NativeConfiguredViewVmTests
{
    internal static void RunPartyExplicit628(Sys4Header header,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("Party explicit628: "+why);}
        foreach(var mode in new[]{0,1,2})
        {
            var command=new Sys4Instruction(60,0x20C,"synthetic-explicit-frame",Array.Empty<Sys4Argument>());
            var script=new Sys4Script(header,new[]{command,new Sys4Instruction(64,2,"end",Array.Empty<Sys4Argument>())},68);
            var vm=new Sys4Vm();vm.TimerState.AdvanceHostTime(17);vm.EnableNativeInputBankShadow();vm.StartRootScript(script,"SYNTHETIC_EXPLICIT628.BIN");
            var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var host=new CommandHost(manager){Selected=mode==2?70:-1,FailBegin=mode==1};var clock=new CommandClock();
            var range=new Sys4NativeRangeRenderPass(vm.RenderState,new Sys4NativeDeviceSceneState(0,0,0),manager,host);range.PrepareRecordTraversal();
            var queue=new Sys4NativeSurfaceTransitionQueue(manager);var wait=new Sys4PreparedGraphicsWaitHost(vm,manager,range,()=>0);
            vm.AttachRecordedNativePresentation(clock,new Input(),new Bgm(),()=>true,wait,queue,_=>{},range);
            manager.MarkCommandCreated();var gate=new Sys4NativeFrameRenderGate(manager,vm.RenderState);
            Check(vm.SceneControlState.NativeField9D73C==0&&vm.NativeHostFlagsA5198==0,"authentic default view/host flags remain closed");
            Check(!gate.Prepare(123,1,0,0,0,0,false,false,out var requested)&&!requested&&manager.DirtyB574!=0,"dirty state does not override closed automatic gate");
            var trace=vm.StepFrame(1);
            Check(trace.StopReason==Sys4VmStopReason.StepLimit&&clock.Samples==1&&vm.EntryControlState.Progress==1,"actual VM20C executes with one authored native clock sample");
            Check(host.Events.Contains("present")== (mode==0),"only successful explicit backbuffer draw publishes; failed begin and offscreen target do not");
            Check(vm.SceneControlState.NativeField9D73C==0&&vm.RenderState.PresentCount==0,"explicit native path neither opens automatic gate nor uses legacy Present");
        }
        File.WriteAllText(Path.Combine(output,"party-explicit-native628.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Actual synthetic VM20C native range/device host with automatic view gate closed, successful/failed/offscreen Present cases. No original images or physical GPU/native display acceptance."}));
    }
}
