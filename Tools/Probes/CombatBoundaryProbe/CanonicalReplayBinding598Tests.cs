// Focused canonical session binding-owner composition; full replay remains open.
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class CanonicalReplayBinding598Tests
{
    private sealed class Device:ISys4NativeDeviceInputHost,ISys4NativeDeviceBindingHost
    {
        internal readonly Sys4NativeDeviceInput State=new(false,false);
        internal bool ForbidPoll;internal int Polls,ScanWrites,MouseWrites;
        public bool BindingsAvailable=>true;
        public bool TryBindScanCode(int action,int scan,out string? error){ScanWrites++;return State.TryBindScanCode(action,scan,out error);}
        public bool TryBindMouse(int action,int index,out string? error){MouseWrites++;return State.TryBindMouse(action,index,out error);}
        private uint Poll(uint mask){Polls++;if(ForbidPoll)throw new InvalidOperationException("Replay must not query live device");return mask;}
        public uint ReadHeldActionMask()=>Poll(0x12);
        public uint ReadFlaggedActionMask()=>Poll(0x34);
        public uint ReadConsumingActionMask()=>Poll(0x56);
        public uint ReadRawMouseHeldMask()=>Poll(1);
        public void ConsumeEdges()=>Poll(0);
        public void SuppressNextMouseEvent()=>Poll(0);
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);int checks=0;var refusals=new List<string>();
        void Check(bool yes,string label){checks++;if(!yes)throw new InvalidOperationException("ReplayBinding598: "+label);}
        var bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);bytes[0x20]=0x1c;
        var header=Sys4Header.Parse(bytes);
        // Native347 proved scan2C -> VK5A; action4 and mouse action7 are owned
        // fixture inputs, not a guessed production configuration.
        var script=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x10c,"owned binding",new[]{new Sys4Argument(0,4),new Sys4Argument(0,0x2c)}),
            new Sys4Instruction(80,0x10b,"owned binding",new[]{new Sys4Argument(0,7),new Sys4Argument(0,1)}),
            new Sys4Instruction(100,2,"owned return",Array.Empty<Sys4Argument>())},104);
        void RunVm(WorkspaceHostClockJournal.Clock clock,ISys4NativeFlaggedInputHost host,Device device)
        {
            var vm=new Sys4Vm();vm.StartRootScript(script,"OWNED_REPLAY_BINDING598.BIN");
            vm.TimerState.AttachNativeClock(clock.Bind(()=>0));vm.AttachNativeInputHost(host);
            var stop=vm.StepFrame(2);
            Check(stop.StopReason==Sys4VmStopReason.StepLimit&&stop.FrameExecutedInstructionCount==2,"actual owned binding opcodes execute through native host");
            Check(device.State.VirtualKeyBinding(0x5a)==4&&device.State.MouseBinding(1)==7,"both opcode setters reach selected device state");
            Check(device.ScanWrites==1&&device.MouseWrites==1&&vm.EntryControlState.Progress==5,"native setters execute once and preserve progress contract");
        }
        void Polls(ISys4NativeFlaggedInputHost host)
        {
            Check(host.ReadHeldActionMask()==0x12&&host.ReadFlaggedActionMask()==0x34&&host.ReadConsumingActionMask()==0x56,"held flagged consuming observations preserved");
            var raw=(ISys4NativeDeviceInputHost)host;
            Check(raw.ReadRawMouseHeldMask()==1,"raw held observation preserved");host.ConsumeEdges();raw.SuppressNextMouseEvent();
        }
        var recorded=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new Exception("No binding fixture sleep"));
        var live=new Device();var seams=new Sys4CanonicalSession.Seams{DeviceInput=live,InputOrdinal=()=>0};
        var host=seams.BindInput(recorded.Clock,requireDevice:true);
        Check(((ISys4NativeDeviceBindingHost)host).BindingsAvailable,"recording has selected native binding owner");
        RunVm(recorded.Clock,host,live);Polls(host);
        int count=recorded.Journal.Count;
        Check(((ISys4NativeDeviceBindingHost)host).TryBindMouse(7,1,out _)&&recorded.Journal.Count==count,"binding setter does not synthesize a clock/input observation");
        using var stream=new MemoryStream();using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true))recorded.Journal.Write(writer,0);
        stream.Position=0;WorkspaceHostClockJournal copy;using(var reader=new BinaryReader(stream,System.Text.Encoding.UTF8,true))copy=WorkspaceHostClockJournal.Read(reader,0);
        Check(stream.Position==stream.Length&&copy.Count==count,"serialized poll/clock journal exact extent and count");
        var replay=copy.Replay();var replayDevice=new Device{ForbidPoll=true};
        var replaySeams=new Sys4CanonicalSession.Seams{DeviceInput=replayDevice,InputOrdinal=()=>0};
        var replayHost=replaySeams.BindInput(replay,requireDevice:true);
        Check(((ISys4NativeDeviceBindingHost)replayHost).BindingsAvailable,"canonical replay preserves explicit binding-state owner");
        RunVm(replay,replayHost,replayDevice);Polls(replayHost);replay.RequireConsumed(0);
        Check(replayDevice.Polls==0&&copy.Count==count,"replay consumes observations without hardware polls or journal growth");
        Check(!ReferenceEquals(live.State,replayDevice.State)&&live.ScanWrites==1,"replay binding state is distinct from live device");
        // Reproduce the omitted argument from the old two session call sites.
        var old=(ISys4NativeDeviceBindingHost)copy.Replay().BindInput(()=>0,replayDevice);
        Check(!old.BindingsAvailable&&!old.TryBindScanCode(4,0x2c,out _),"old replay composition lacks binding owner despite supplied device");
        var oldClock=copy.Replay();var oldDevice=new Device{ForbidPoll=true};
        var oldHost=(ISys4NativeFlaggedInputHost)oldClock.BindInput(()=>0,oldDevice);
        var oldVm=new Sys4Vm();oldVm.StartRootScript(script,"OWNED_OLD_BINDING598.BIN");
        oldVm.TimerState.AttachNativeClock(oldClock.Bind(()=>0));oldVm.AttachNativeInputHost(oldHost);
        var oldStop=oldVm.StepFrame(2);
        Check(oldStop.StopReason==Sys4VmStopReason.UnsupportedOpcode&&oldStop.StopOpcode==0x10c&&oldDevice.ScanWrites==0&&oldDevice.MouseWrites==0,"old composition fails actual VM native binding dispatch before device mutation");
        var preferred=new Device();var unused=new Device{ForbidPoll=true};
        var priorityClock=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>{}).Clock;
        var priority=new Sys4CanonicalSession.Seams{DeviceInput=preferred,FallbackInput=unused,InputOrdinal=()=>0}.BindInput(priorityClock);
        Check(priority.ReadHeldActionMask()==0x12&&preferred.Polls==1&&unused.Polls==0,"explicit device takes priority over fallback");
        var fallbackDevice=new Device();var fallbackClock=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>{}).Clock;
        var fallback=new Sys4CanonicalSession.Seams{FallbackInput=fallbackDevice,InputOrdinal=()=>0};
        Check(fallback.BindInput(fallbackClock).ReadHeldActionMask()==0x12&&fallbackDevice.Polls==1,"initial/non-resume fallback selection preserved");
        bool rejected=false;try{fallback.BindInput(fallbackClock,requireDevice:true);}catch(InvalidOperationException e){refusals.Add(e.ToString());rejected=true;}
        Check(rejected&&fallbackDevice.Polls==1,"resume requires explicit device and does not silently use fallback");
        int ordinal=0;var ordinalRecord=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>{});
        var ordinalHost=new Sys4CanonicalSession.Seams{DeviceInput=new Device(),InputOrdinal=()=>ordinal}.BindInput(ordinalRecord.Clock);
        ordinal=1;Check(ordinalHost.ReadHeldActionMask()==0x12,"live seam retains mutable ordinal callback");
        // Independent direct-clock oracle fixes ordinal1: recording a captured
        // ordinal0 would fail here even if both seam paths shared that bug.
        var directClock=ordinalRecord.Journal.Replay();
        var direct=directClock.BindInput(()=>1,replayBindings:new Device{ForbidPoll=true});
        Check(direct.ReadHeldActionMask()==0x12,"recorded observation belongs to changed ordinal1");directClock.RequireConsumed(1);
        ordinal=0;var ordinalReplay=ordinalRecord.Journal.Replay();
        var ordinalReplayHost=new Sys4CanonicalSession.Seams{DeviceInput=new Device{ForbidPoll=true},InputOrdinal=()=>ordinal}.BindInput(ordinalReplay);
        ordinal=1;Check(ordinalReplayHost.ReadHeldActionMask()==0x12,"replay seam retains mutable ordinal callback");ordinalReplay.RequireConsumed(1);
        File.WriteAllText(Path.Combine(output,"replay-binding598.json"),JsonSerializer.Serialize(new{status="PASS",checks,refusals,scope="Canonical session input-seam selection plus actual owned numeric binding opcodes, live/replay setter ownership, serialized native poll results and forbidden replay hardware access. No real session graph/GPU/player/save restore/physical input/native/full replay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} canonical replay binding seam checks");
    }
}
