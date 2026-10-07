#nullable enable
using System;
using System.IO;
using System.Collections.Generic;
using Kamidori.Scripting;

internal static partial class NativeConfiguredViewVmTests
{
    private sealed class CommandClock : ISys4RecordedHostClock
    {
        public ulong Time=>17; // Deliberately different from native DWORD origin.
        internal uint Tick=0xfffffff0u;internal int Samples;
        public uint Observe(Sys4ClockOperation operation)
        {if(operation==Sys4ClockOperation.ClockSample){Samples++;Tick=unchecked(Tick+3);}return Tick;}
        public void Sleep(Sys4ClockOperation operation,int milliseconds)=>throw new InvalidOperationException("Unexpected authored sleep");
        public bool ShortSleepCompleted()=>true;
    }
    private sealed class CommandHost : ISys4NativeRangeRenderHost,ISys4NativeTargetClearHost
    {
        internal readonly List<string> Events=new();internal readonly Sys4NativeGraphicsWaitState Manager;
        internal int Selected=70,Mode;internal bool FailBegin;
        internal CommandHost(Sys4NativeGraphicsWaitState manager){Manager=manager;}
        public int SelectedTargetB548=>Selected;public int OuterCompositeB61C=>1;
        public int DeviceMode48C=>Mode;public int OverlayB634=>0;
        public int PhysicalBeginScene(){Events.Add("begin:"+Manager.ClockB56C);return FailBegin?-1:0;}
        public int PhysicalEndScene(){Events.Add("end");return 0;}
        public void SelectTarget(int id){Events.Add("select:"+id);Selected=id;}
        public void ClearSelectedTargetAndDepth()=>Events.Add("clear3:"+Selected);
        public void SaveAndResetOuterMatrix()=>Events.Add("save");
        public void RestoreOuterMatrix()=>Events.Add("restore");
        public void UpdateConfiguredView()=>Events.Add("view");
        public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState manager)=>Events.Add("queue:"+clock);
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState manager)=>Events.Add("draw:"+id);
        public void DrawOverlay()=>throw new InvalidOperationException("Unexpected overlay");
        public void PublishTarget38()=>Events.Add("publish38");
        public void PresentBackbuffer()=>Events.Add("present");
        public void ClearQueuedWork()=>Events.Add("clearQueue");
    }
    private static void RunNativePresentationCommands(Sys4Header header,string output)
    {
        int checks=0;void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native commands301: "+name);}
        Sys4Argument L(int v)=>new Sys4Argument(0,unchecked((uint)v));
        Sys4Script Script(params (int opcode,Sys4Argument[] args)[] commands)
        {
            var items=new List<Sys4Instruction>();var at=60;
            foreach(var command in commands){items.Add(new Sys4Instruction(at,(uint)command.opcode,"numeric-command",command.args));at+=4+8*command.args.Length;}
            items.Add(new Sys4Instruction(at,2,"end",Array.Empty<Sys4Argument>()));return new Sys4Script(header,items.ToArray(),at+4);
        }
        var none=Array.Empty<Sys4Argument>();
        (Sys4Vm vm,CommandHost host,CommandClock clock) Make(Sys4Script script)
        {
            var vm=new Sys4Vm();vm.TimerState.AdvanceHostTime(17);vm.EnableNativeInputBankShadow();vm.StartRootScript(script,"NATIVE_COMMANDS.BIN");
            var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var host=new CommandHost(manager);var clock=new CommandClock();
            var range=new Sys4NativeRangeRenderPass(vm.RenderState,new Sys4NativeDeviceSceneState(0,0,0),manager,host);range.PrepareRecordTraversal();
            var queue=new Sys4NativeSurfaceTransitionQueue(manager);var wait=new Sys4PreparedGraphicsWaitHost(vm,manager,range,()=>0);
            vm.AttachRecordedNativePresentation(clock,new Input(),new Bgm(),()=>true,wait,queue,_=>{},range);return(vm,host,clock);
        }
        var test=Make(Script((0x1f4,none),(0x1f4,none),(0x20c,none),(0x1f5,none),(0x1f5,none),(0x20c,none),(0x1f5,none)));
        var rng=test.vm.RandomState;
        test.vm.StepFrame(1);Check(test.vm.NativeHostField635D8==1&&test.vm.NativeHostField635DC==0&&test.clock.Samples==1,"outer begin samples exactly once");
        Check(test.vm.EntryControlState.Progress==1&&test.vm.TimerState.NativeField55DF0==0xfffffff3&&test.host.Manager.ClockB56C==0xfffffff3&&test.vm.TimerState.NativeField55DF4==0,"raw native clock shared with manager, not rebased17");
        Check(test.vm.RenderState.AtomicUpdateDepth==0,"legacy atomic owner untouched");
        test.vm.StepFrame(1);Check(test.vm.NativeHostField635DC==1&&test.clock.Samples==1,"nested begin increments only");
        test.vm.StepFrame(1);Check(test.host.Events.Count>0&&test.host.Events[0]=="begin:4294967283"&&test.clock.Samples==1&&test.vm.RenderState.PresentCount==0,"explicit present draws even inside atomic with retained clock and no legacy publication");
        test.vm.StepFrame(1);Check(test.vm.NativeHostField635DC==0&&test.vm.NativeHostField635D8==1,"nested end leaves outer hold");
        test.vm.StepFrame(1);Check(test.vm.NativeHostField635D8==0,"outer end releases hold");
        test.vm.StepFrame(1);Check(test.clock.Samples==2&&test.host.Manager.ClockB56C==0xfffffff6&&test.host.Manager.PreviousClockB570==0xfffffff3&&test.vm.TimerState.NativeField55DF4==0xfffffff3,"unheld present samples native clock once");
        test.vm.StepFrame(1);Check(test.clock.Samples==2&&test.vm.NativeHostField635D8==0&&test.vm.NativeHostField635DC==0,"unmatched end no sample or negative nesting");
        Check(test.vm.RandomState==rng&&test.vm.RandomModuloCount==0,"commands preserve RNG");
        var callback=Make(Script((0x1f4,none),(0x1f4,none),(0x1f5,none),(0x1f5,none),(0x55,new[]{new Sys4Argument(3,8),L(88)})));
        callback.vm.ExternalScriptResolver=id=>new Sys4ResolvedScript(id,"CALLBACK.BIN",Script((0x55,new[]{new Sys4Argument(3,7),L(77)})));
        callback.vm.StepFrame(1);Check(callback.vm.QueueNativeHostCallback(5,out _)&&!callback.vm.NativeHostCallbackActive,"atomic queues callback");
        callback.vm.StepFrame(2);Check(!callback.vm.NativeHostCallbackActive&&callback.vm.NativeHostCallbackQueueCount==1,"nested end does not dispatch");
        callback.vm.StepFrame(1);Check(callback.vm.NativeHostCallbackActive&&callback.vm.NativeInputSlot==37&&callback.vm.NativeHostCallbackQueueCount==0,"outer end dispatches callback immediately");
        callback.vm.StepFrame(1);Check(callback.vm.TryGetGlobalInteger(7,out var value)&&value==77&&!callback.vm.TryGetGlobalInteger(8,out _),"callback first PC preserved through atomic handler tail");
        callback.vm.StepFrame(1);Check(!callback.vm.NativeHostCallbackActive&&callback.vm.NativeInputSlot==0,"callback return restores caller context");
        callback.vm.StepFrame(1);Check(callback.vm.TryGetGlobalInteger(8,out value)&&value==88,"caller resumes after atomic end without replay");
        foreach(var operand in new[]{0,70,999,1000,-1,int.MinValue,int.MaxValue})
        {
            var target=Make(Script((0x20d,new[]{L(operand)}),(0x20e,none)));target.vm.StepFrame(1);
            var selected=unchecked((uint)operand)<1000u?operand:-1;
            Check(target.host.Selected==selected&&target.vm.EntryControlState.Progress==3&&target.vm.RenderState.CurrentRenderTargetId==null,"unsigned target selection and separate legacy state");
            target.host.Events.Clear();target.vm.StepFrame(1);
            Check(string.Join(",",target.host.Events)=="clear3:"+selected&&target.vm.EntryControlState.Progress==1&&target.clock.Samples==0,"selected color/depth clear without clock or implicit present");
        }
        var window=Make(Script((0x20d,new[]{L(-1)}),(0x20e,none)));window.host.Mode=1;window.vm.StepFrame(2);
        Check(string.Join(",",window.host.Events)=="select:-1,select:38,clear3:38,select:-1,clear3:-1","window backbuffer clear sequence and final selection");
        var invalid=Make(Script((0x20d,new[]{new Sys4Argument(99,0)})));var invalidTrace=invalid.vm.StepFrame(1);
        Check(invalidTrace.StopReason==Sys4VmStopReason.InvalidOperand&&invalid.vm.EntryControlState.Progress==3&&invalid.host.Events.Count==0,"progress before bad operand; no physical mutation");
        var failed=Make(Script((0x20c,none)));failed.host.FailBegin=true;failed.vm.StepFrame(1);
        Check(failed.clock.Samples==1&&failed.host.Events.Count==1&&!failed.host.Manager.ManagerPassActive,"failed device begin keeps sampled clock without traversal");
        var wrapped=Make(Script((0x20c,none),(0x20c,none),(0x20c,none),(0x20c,none),(0x20c,none),(0x20c,none)));
        wrapped.vm.StepFrame(6);Check(wrapped.clock.Samples==6&&wrapped.host.Manager.ClockB56C==2&&wrapped.host.Manager.PreviousClockB570==0xffffffff&&wrapped.vm.TimerState.NativeField55DF0==2,"native DWORD wrap preserved independently of virtual time");
        var zero=Make(Script((0x1f4,none),(0x1f5,none),(0x55,new[]{new Sys4Argument(3,8),L(88)})));
        zero.vm.ExternalScriptResolver=id=>new Sys4ResolvedScript(id,"ZERO_FOLLOWING_CALLBACK.BIN",Script((0x55,new[]{new Sys4Argument(3,7),L(77)})));
        zero.vm.StepFrame(1);zero.vm.QueueNativeHostCallback(0,out _);zero.vm.QueueNativeHostCallback(5,out _);zero.vm.StepFrame(1);
        Check(!zero.vm.NativeHostCallbackActive&&zero.vm.NativeHostCallbackQueueCount==1,"atomic end pops one zero without draining following callback");
        zero.vm.StepFrame(1);Check(zero.vm.TryGetGlobalInteger(8,out value)&&value==88,"zero callback preserves immediate caller continuation");
        var legacy=new Sys4Vm();legacy.StartRootScript(Script((0x1f4,none),(0x20c,none),(0x1f5,none)),"LEGACY_COMMANDS.BIN");legacy.StepFrame(3);
        Check(legacy.RenderState.AtomicUpdateDepth==0&&legacy.RenderState.PresentCount==1&&legacy.TimerState.ClockSampleCount==0,"legacy replay route preserved");
        File.WriteAllText(Path.Combine(output,"native-presentation-commands301-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"scope\":\"Actual1F4/1F5/20C/20D/20E, native DWORD clock, nesting/callback PC, unsigned target and color/depth sequencing; explicit synthetic host only, physical target/source factory and saves remain gated\"}");
    }
}
