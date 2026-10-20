using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CanonicalWindowInput556Tests
{
    private sealed class WindowApi : ISys4OwnedWindowApi
    {
        internal bool Focused=true,Swapped=true;
        internal IntPtr Current=new(1234);
        internal int KeyReads,Changes;
        internal readonly Dictionary<int,short> Keys=new();
        public bool IsCurrentProcessWindow(IntPtr window)=>window==new IntPtr(556);
        public bool IsFocused(IntPtr window)=>Focused;
        public bool SwapMouseButtons=>Swapped;
        public short KeyState(int key){KeyReads++;return Keys.GetValueOrDefault(key);}
        public IntPtr Procedure(IntPtr window)=>Current;
        public IntPtr SetProcedure(IntPtr window,IntPtr procedure){Changes++;var previous=Current;Current=procedure;return previous;}
        public IntPtr CallProcedure(IntPtr procedure,IntPtr window,uint message,IntPtr word,IntPtr longWord)=>IntPtr.Zero;
        public void PostClose(IntPtr window)=>throw new InvalidOperationException("Close not requested by this fixture");
    }
    private sealed class Vfs : IReadOnlyVfs
    {
        public VfsEntry ResolveNumeric(int id)=>throw new Exception("Unexpected resolution");
        public VfsEntry Resolve(string id)=>throw new Exception("Unexpected resolution");
        public bool TryResolve(string id,out VfsEntry entry){entry=null!;return false;}
        public byte[] ReadAllBytes(string id)=>throw new Exception("Unexpected read");
    }
    private sealed class Owner : ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs{get;} public Sys4Vm Vm{get;}
        private readonly Sys4CanonicalHostInput pointer;
        internal Action Retire=()=>{};
        internal Owner(IReadOnlyVfs vfs,Sys4Vm vm){Vfs=vfs;Vm=vm;pointer=new(vm);}
        public void ApplyInput(Sys4InputSnapshot input)=>pointer.ApplySnapshot(input);
        public Sys4VmTrace StepFrame(int budget)=>Vm.StepFrame(budget);
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame()=>null;
        public void Dispose()=>Retire();
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool condition,string name){checks++;if(!condition)throw new InvalidOperationException("CanonicalWindowInput556: "+name);}
        var headerBytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(headerBytes,0);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(headerBytes.AsSpan(0x20,4),0x1c);
        var header=Sys4Header.Parse(headerBytes);
        static Sys4Argument L(int n)=>new(0,unchecked((uint)n));
        var script=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x10c,"bind-key",new[]{L(6),L(0x2c)}),
            new Sys4Instruction(80,0x10b,"bind-mouse",new[]{L(3),L(1)}),
            new Sys4Instruction(100,2,"end",Array.Empty<Sys4Argument>())},104);
        Sys4Vm Make(WorkspaceHostClockJournal.Clock clock,Func<int> ordinal,ISys4NativeInputHost input)
        {var vm=new Sys4Vm();vm.StartRootScript(script,"NUMERIC556.BIN");vm.TimerState.AttachNativeClock(clock.Bind(ordinal));vm.AttachNativeInputHost(input);return vm;}
        var vfs=new Vfs();var api=new WindowApi();var device=new Sys4NativeDeviceInput(true,false);
        using var window=new Sys4NativeWindowInput(new IntPtr(556),api,device);
        var seam=new Sys4CanonicalSession.Seams{DeviceInput=window};
        Check(ReferenceEquals(seam.DeviceInput,window),"builder accepts the actual window device host");
        var game=new GameSession(vfs,1){InstructionLimitPerFrame=1};
        var (journal,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new Exception("Unexpected sleep"));
        var input=(ISys4NativeDeviceInputHost)clock.BindInput(()=>game.NativeInputOrdinal,window);
        var bindings=(ISys4NativeDeviceBindingHost)input;
        Check(bindings.BindingsAvailable,"window binding capability reaches recorded proxy");
        var vm=Make(clock,()=>game.NativeInputOrdinal,input);var owner=new Owner(vfs,vm){Retire=window.Dispose};game.AttachCanonicalOwner(owner);
        var snapshot=new Sys4InputSnapshot(true,true,false,true,31,47,uint.MaxValue,uint.MaxValue,120);
        var first=game.Tick(snapshot);
        Check(first.Status==GameTickStatus.Advanced&&device.VirtualKeyBinding(0x5a)==6,"actual10C remaps window-owned device through journal proxy");
        Check(vm.InputState.ReadButtonMask()==2&&vm.InputState.CursorX==31&&vm.InputState.CursorY==47,"pointer snapshot keeps raw buttons/swap/position");
        Check(vm.InputState.HeldActionMask==0&&vm.InputState.TriggeredActionMask==0,"legacy action snapshot cannot duplicate native action stream");
        Check(vm.InputState.ConsumeWheelDelta()==120&&vm.InputState.ConsumeWheelDelta()==0,"wheel delivered once without action conversion");
        Check(game.RecordedInputs.Count==1&&game.RecordedInputs[0].TriggeredActionMask==uint.MaxValue,"original host snapshot retained in input history");
        var second=game.Tick(default);
        Check(second.Status==GameTickStatus.Advanced&&device.MouseBinding(1)==3,"actual10B binds same window-owned device");
        vm.InputState.ReadPosition(out var x,out var y);
        Check(x==31&&y==47&&vm.InputState.ReadButtonMask()==2,"budget continuation retains first pointer snapshot");
        api.Keys[0x5a]=0x100;api.Keys[1]=unchecked((short)0x8000);
        window.CaptureMessage(0x100,new IntPtr(0x5a),IntPtr.Zero);
        window.CaptureMessage(0x100,new IntPtr(0x5a),new IntPtr(1L<<30));
        window.CaptureMessage(0x205,IntPtr.Zero,IntPtr.Zero);
        var held=input.ReadHeldActionMask();var flagged=input.ReadFlaggedActionMask();var edge=input.ReadConsumingActionMask();
        Check(held==192&&flagged==192&&edge==64,"live remapped held and independent queued keyboard/mouse edges");
        Check(input.ReadConsumingActionMask()==0,"repeat/consumed edges do not repeat");
        var reads=api.KeyReads;api.Focused=false;
        Check(input.ReadHeldActionMask()==0&&api.KeyReads==reads,"unfocused native host does not poll keys");
        var final=game.Tick(default);Check(final.Status==GameTickStatus.Terminal&&game.NativeInputOrdinal==1&&game.RecordedInputs.Count==1,"three budget chunks share one input ordinal and root completion");
        using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))journal.Write(writer,game.NativeInputOrdinal);
        bytes.Position=0;WorkspaceHostClockJournal fresh;using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))fresh=WorkspaceHostClockJournal.Read(reader,game.NativeInputOrdinal);
        var replayClock=fresh.Replay();var replayDevice=new Sys4NativeDeviceInput(true,false);var replayGame=new GameSession(vfs,1){InstructionLimitPerFrame=1};
        var replayInput=(ISys4NativeDeviceInputHost)replayClock.BindInput(()=>replayGame.NativeInputOrdinal,null,replayDevice);
        var replayVm=Make(replayClock,()=>replayGame.NativeInputOrdinal,replayInput);replayGame.AttachCanonicalOwner(new Owner(vfs,replayVm));
        replayGame.Tick(snapshot);replayGame.Tick(default);reads=api.KeyReads;
        Check(replayDevice.VirtualKeyBinding(0x5a)==6&&replayDevice.MouseBinding(1)==3,"replay reconstructs authored bindings without a window host");
        Check(replayInput.ReadHeldActionMask()==held&&replayInput.ReadFlaggedActionMask()==flagged&&replayInput.ReadConsumingActionMask()==edge&&replayInput.ReadConsumingActionMask()==0&&replayInput.ReadHeldActionMask()==0,"serialized native observations replay exactly at recorded GameSession ordinal");
        replayGame.Tick(default);replayClock.RequireConsumed(replayGame.NativeInputOrdinal);
        Check(api.KeyReads==reads&&replayVm.TimerState.VirtualTimeMilliseconds==vm.TimerState.VirtualTimeMilliseconds,"replay performs no physical input polling and preserves clock");
        game.EndCanonicalSession();replayGame.EndCanonicalSession();
        Check(api.Current==new IntPtr(1234)&&api.Changes==2,"GameSession explicit retirement restores borrowed input callback once");
        var rejected=false;try{window.TryBindScanCode(4,0x2c,out _);}catch(ObjectDisposedException){rejected=true;}
        Check(rejected,"retired window cannot accept new binding writes");
        File.WriteAllText(Path.Combine(output,"canonical-window-input556.json"),JsonSerializer.Serialize(new{status="PASS",checks,physicalInputPolled=false,physicalWindowHookExecuted=false,scope="Actual numeric VM10C/10B, GameSession ordinal/pointer routing and binary native-input journal with fake owned-window API; real kernel input, Unity dispatch, production bootstrap/player and persistence acceptance remain unproved."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} canonical window input integration checks");
    }
}
