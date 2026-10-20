using System;
using System.Collections.Generic;
using System.IO;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEngine;

namespace Kamidori.Editor
{
// Invoked only by the explicit556fixture switch, before live canonical timing.
// Real Mono/VM/journal/GameSession, injected owned-window API: no OS hook/poll.
internal static class CanonicalInputUnity556Probe
{
    private sealed class Api : ISys4OwnedWindowApi
    {
        internal IntPtr Current=new IntPtr(1234);internal int Reads,Changes;
        public bool IsCurrentProcessWindow(IntPtr w)=>w==new IntPtr(556);
        public bool IsFocused(IntPtr w)=>true;
        public bool SwapMouseButtons=>false;
        public short KeyState(int key){Reads++;return key==0x5a?(short)0x100:(short)0;}
        public IntPtr Procedure(IntPtr w)=>Current;
        public IntPtr SetProcedure(IntPtr w,IntPtr p){Changes++;var old=Current;Current=p;return old;}
        public IntPtr CallProcedure(IntPtr p,IntPtr w,uint m,IntPtr a,IntPtr b)=>IntPtr.Zero;
        public void PostClose(IntPtr w)=>throw new InvalidOperationException("Fixture cannot close a window");
    }
    private sealed class Vfs : IReadOnlyVfs
    {
        public VfsEntry ResolveNumeric(int id)=>throw new InvalidOperationException("Fixture has no resource producer");
        public VfsEntry Resolve(string id)=>throw new InvalidOperationException("Fixture has no resource producer");
        public bool TryResolve(string id,out VfsEntry entry){entry=null;return false;}
        public byte[] ReadAllBytes(string id)=>throw new InvalidOperationException("Fixture has no resource producer");
    }
    private sealed class Owner : ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs{get;} public Sys4Vm Vm{get;}
        private readonly Sys4CanonicalHostInput pointer;private readonly Action release;
        internal Owner(IReadOnlyVfs vfs,Sys4Vm vm,Action release){Vfs=vfs;Vm=vm;pointer=new Sys4CanonicalHostInput(vm);this.release=release;}
        public void ApplyInput(Sys4InputSnapshot input)=>pointer.ApplySnapshot(input);
        public Sys4VmTrace StepFrame(int budget)=>Vm.StepFrame(budget);
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame()=>null;
        public void Dispose()=>release();
    }
    [Serializable] private sealed class Result
    {
        public string status="PASS",unity=Application.unityVersion;
        public int checks,hostReads,callbackValue;
        public bool physicalInputPolled=false,physicalWindowHookExecuted=false,productionActivated=false;
        public string scope="Unity Mono numeric VM10C/FE/FB/FF/100/101 dispatch and GameSession pointer/ordinal, serialized journal replay using injected window API; no physical input, native first-battle timing, production bootstrap or save acceptance.";
    }
    internal static void Verify(string output)
    {
        var result=new Result();
        void Check(bool yes,string name){result.checks++;if(!yes)throw new InvalidOperationException("Unity556input: "+name);}
        var headerBytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(headerBytes,0);
        headerBytes[0x20]=0x1c;
        var header=Sys4Header.Parse(headerBytes);
        Sys4Argument L(int n)=>new Sys4Argument(0,unchecked((uint)n));
        var script=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x10c,"key",new[]{L(4),L(0x2c)}),
            new Sys4Instruction(80,0xfe,"count",new[]{L(6)}),
            new Sys4Instruction(92,0xfb,"callback",new[]{L(4),L(49)}),
            new Sys4Instruction(112,0xff,"held",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(116,0x100,"dispatch",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(120,0x101,"flush",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(124,2,"end",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(256,0x55,"numeric",new[]{new Sys4Argument(3,77),L(42)}),
            new Sys4Instruction(276,5,"return",Array.Empty<Sys4Argument>())},280);
        Sys4Vm Make(WorkspaceHostClockJournal.Clock c,GameSession g,ISys4NativeInputHost input)
        {var vm=new Sys4Vm();vm.StartRootScript(script,"NUMERIC556.BIN");vm.TimerState.AttachNativeClock(c.Bind(()=>g.NativeInputOrdinal));vm.AttachNativeInputHost(input);return vm;}
        var vfs=new Vfs();var api=new Api();var device=new Sys4NativeDeviceInput(true,false);
        using(var window=new Sys4NativeWindowInput(new IntPtr(556),api,device))
        {
            var game=new GameSession(vfs,1);var recorded=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new Exception("Unexpected sleep"));
            var vm=Make(recorded.Clock,game,recorded.Clock.BindInput(()=>game.NativeInputOrdinal,window));
            game.AttachCanonicalOwner(new Owner(vfs,vm,window.Dispose));
            var snapshot=new Sys4InputSnapshot(true,true,false,false,31,47,uint.MaxValue,uint.MaxValue,120);
            var trace=game.Tick(snapshot).Trace;
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TryGetGlobalInteger(77,out result.callbackValue)&&result.callbackValue==42,"live remapped native callback executes/returns");
            Check(trace.SubroutineCallCount==1&&trace.ReturnCount==1,"one callback, no legacy confirmation dispatch");
            Check(device.VirtualKeyBinding(0x5a)==4&&api.Reads>0,"authored key binding used by window poll");
            Check(game.NativeInputOrdinal==1&&game.RecordedInputs.Count==1,"one host input ordinal");
            Check(vm.InputState.HeldActionMask==0&&vm.InputState.TriggeredActionMask==0,"legacy masks excluded");
            Check(vm.InputState.CursorX==31&&vm.InputState.CursorY==47&&vm.InputState.ReadButtonMask()==1&&vm.InputState.ConsumeWheelDelta()==120,"pointer/buttons/wheel delivered");
            using(var bytes=new MemoryStream())
            {
                using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))recorded.Journal.Write(writer,1);
                bytes.Position=0;WorkspaceHostClockJournal restored;using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))restored=WorkspaceHostClockJournal.Read(reader,1);
                var replayClock=restored.Replay();var replayDevice=new Sys4NativeDeviceInput(true,false);var replayGame=new GameSession(vfs,1);
                var replayVm=Make(replayClock,replayGame,replayClock.BindInput(()=>replayGame.NativeInputOrdinal,null,replayDevice));
                replayGame.AttachCanonicalOwner(new Owner(vfs,replayVm,()=>{}));var before=api.Reads;
                var replayTrace=replayGame.Tick(snapshot).Trace;replayClock.RequireConsumed(1);
                Check(replayTrace.StopReason==trace.StopReason&&replayTrace.ExecutedInstructionCount==trace.ExecutedInstructionCount&&replayVm.TryGetGlobalInteger(77,out var replayValue)&&replayValue==42,"serialized callback replay state/trace");
                Check(api.Reads==before&&replayVm.TimerState.VirtualTimeMilliseconds==vm.TimerState.VirtualTimeMilliseconds,"replay no physical poll/clock fabrication");
                replayGame.EndCanonicalSession();
            }
            game.EndCanonicalSession();
            Check(api.Current==new IntPtr(1234)&&api.Changes==2,"owned callback retired once");
            result.hostReads=api.Reads;
        }
        File.WriteAllText(Path.Combine(output,"canonical-input-unity556.json"),JsonUtility.ToJson(result,true));
    }
}
}
