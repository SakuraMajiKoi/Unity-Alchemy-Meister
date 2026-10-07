using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeInputFlushTests
{
    internal static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native input flush: "+name);}
        foreach(var left in new[]{false,true})foreach(var right in new[]{false,true})
        foreach(var swapped in new[]{false,true})foreach(var enabled in new[]{false,true})
        foreach(var release in new[]{false,true})
        {
            var physical=new Sys4NativeDeviceInput(release,false){KeyboardMouseEnabled=enabled,SkipActive=true};
            physical.CaptureMouseLevels(left,right,swapped);physical.CaptureKeyboard(4,256);
            physical.QueueMouseMessage(0,!release);physical.QueueMouseMessage(1,!release);
            var raw=enabled?((left?1u<<(swapped?1:0):0)|(right?1u<<(swapped?0:1):0)):0;
            Check(physical.ReadRawMouseHeldMask()==raw,"raw logical held bits obey enabled/swap without action bindings");
            var (journal,clock)=WorkspaceHostClockJournal.Record(0,0,()=>500u,_=>throw new Exception("unexpected sleep"));
            var script=new Sys4Script(header,new[]{new Sys4Instruction(60,2,"end",Array.Empty<Sys4Argument>())},64);
            Sys4Vm Make(WorkspaceHostClockJournal.Clock source)
            {
                var vm=new Sys4Vm();vm.StartRootScript(script,"FLUSH_TEST.BIN");
                vm.TimerState.AttachNativeClock(source.Bind(()=>0));vm.AttachNativeInputHost(source.BindInput(()=>0,physical));
                vm.NativeInputCallbacks!.ProcessFlaggedMask(0,1,out _);
                vm.NativeInputCallbacks.Begin(0,10,128);
                return vm;
            }
            var vm=Make(clock);vm.NativeHostFlagsA5198=0x08000000;
            vm.FlushNativeInput();
            Check(physical.QueuedKeyboardEdges==0&&physical.QueuedMouseEdges==0&&
                physical.SuppressNextMouseEvent==(raw!=0)&&physical.EdgePollCount==1,"full edge discard then held suppression");
            Check(vm.NativeInputCallbacks!.PendingMask==0&&vm.NativeInputCallbacks.NativeField71F1C==0&&
                vm.NativeInputCallbacks.NativeField71F28==1&&vm.NativeHostFlagsA5198==0x08000000&&clock.Time==0,
                "physical flush differs from101 and preserves phase/flags/clock");
            using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))journal.Write(writer,0);
            bytes.Position=0;WorkspaceHostClockJournal decoded;
            using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))decoded=WorkspaceHostClockJournal.Read(reader,0);
            var replay=decoded.Replay();var restored=Make(replay);var polls=physical.EdgePollCount;
            // Queue new physical events after recording; replay must leave them alone.
            physical.SuppressNextMouseEvent=false;physical.CaptureKeyboard(0,512);
            restored.NativeHostFlagsA5198=0x08000000;restored.FlushNativeInput();replay.RequireConsumed();
            Check(physical.EdgePollCount==polls&&physical.QueuedKeyboardEdges==512&&!physical.SuppressNextMouseEvent&&
                restored.NativeInputCallbacks!.PendingMask==0&&restored.NativeInputCallbacks.NativeField71F28==1,
                "fresh serialized actual-VM replay does not consume physical input or set physical suppression");
            physical.SuppressNextMouseEvent=raw!=0;
            physical.QueueMouseMessage(0,release);
            Check(physical.SuppressNextMouseEvent==(raw!=0),"wrong mouse event phase retains suppression");
            physical.QueueMouseMessage(0,!release);
            Check(!physical.SuppressNextMouseEvent&&physical.QueuedMouseEdges==(raw!=0?0u:1u),"one selected event consumes suppression once");
            physical.QueueMouseMessage(0,!release);
            Check(physical.QueuedMouseEdges==1,"next selected event queues normally");
        }
        File.WriteAllText(Path.Combine(output,"native-input-flush-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,
            scope="actual VM004050F0 full-edge/raw-held/suppression order, enable/swap/release matrix, phase and flag preservation, fresh device-free journal replay",
            remaining="live instruction skip cancellation and game-owned physical capture/session activation"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
