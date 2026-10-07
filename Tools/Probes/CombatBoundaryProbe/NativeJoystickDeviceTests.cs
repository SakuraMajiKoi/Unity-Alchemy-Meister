using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeJoystickDeviceTests
{
    private sealed class Api : ILegacyJoystickApi
    {
        internal uint Slots=1,CapabilityResult,InitialResult,PollResult,Buttons=8;
        internal bool PartialPoll;
        internal LegacyJoystickPosition Position=new(){X=300,Y=300};
        internal readonly List<string> Calls=new();
        public uint GetDeviceSlotCount(){Calls.Add("slots");return Slots;}
        public uint GetCapabilities(uint id,ref LegacyJoystickCapabilities caps,uint size)
        {
            Calls.Add($"caps:{id}:{size:X}");
            caps.XMin=100;caps.XMax=500;caps.YMin=100;caps.YMax=500;caps.ButtonCount=Buttons;
            return CapabilityResult;
        }
        public uint GetPosition(uint id,ref LegacyJoystickPosition position)
        {
            Calls.Add($"position:{id}:{position.Size:X}:{position.Flags:X}");
            var initial=position.Flags==0x8FF;
            if(!PartialPoll||initial){position.X=Position.X;position.Y=Position.Y;}
            position.Buttons=Position.Buttons;
            return initial?InitialResult:PollResult;
        }
    }
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Native joystick device: "+name);}
        foreach(var slots in new[]{0u,1u,uint.MaxValue})
        foreach(var capsResult in new[]{0u,1u})
        foreach(var initialResult in new[]{0u,1u})
        foreach(var buttons in new[]{0u,8u,0x80000000u})
        {
            var api=new Api{Slots=slots,CapabilityResult=capsResult,InitialResult=initialResult,Buttons=buttons};
            var input=new Sys4InputState();var device=new Sys4NativeJoystickDevice(api,input,()=>100);
            var attempted=unchecked((int)slots)>0;var caps=attempted&&capsResult==0;
            var success=caps&&initialResult==0;
            Check(device.InitializationSucceeded==success&&device.NativeButtonCount==(success?unchecked((int)buttons):0),
                "signed slot guard and capability/initial position failure ownership");
            Check(api.Calls.SequenceEqual(attempted?(caps?new[]{"slots","caps:0:194","position:0:34:8FF"}:
                new[]{"slots","caps:0:194"}):new[]{"slots"}),"exact device0 initialization API order and ABI sizes");
            Check(device.ReportedDeviceSlots==(caps&&initialResult!=0?0:slots),"initial position failure clears native slot count");
            var initialCalls=api.Calls.Count;
            device.ReadHeldActionMask();device.ReadEdgeActionMask();
            Check(api.Calls.Count==initialCalls+(success&&unchecked((int)buttons)>0?2:0),
                "no polling when native hardware button count is nonpositive");
        }
        uint now=21;var liveApi=new Api();var bindings=new Sys4InputState();
        for(var index=0;index<7;index++)bindings.TrySetNativeBinding(index,index);
        var live=new Sys4NativeJoystickDevice(liveApi,bindings,()=>now);
        liveApi.Position=new(){X=300,Y=300,Buttons=1};
        Check(live.ReadHeldActionMask()==16&&live.ReadEdgeActionMask()==16&&liveApi.Calls.Count==5,
            "independent first held/edge device0 snapshots");
        bindings.TrySetNativeBinding(0,1);
        Check(live.ReadHeldActionMask()==0&&live.ReadEdgeActionMask()==0&&liveApi.Calls.Count==5,
            "live authored configuration changes binding without invalidating physical snapshot");
        bindings.TrySetNativeBinding(0,32); // Native x86 SHL wraps rather than suppresses.
        Check(live.ReadHeldActionMask()==16&&live.ReadEdgeActionMask()==16,"live shift32 wraps bit0");
        liveApi.PollResult=1;liveApi.PartialPoll=true;liveApi.Position.Buttons=2;now=42;
        Check(live.ReadHeldActionMask()==32&&live.ReadEdgeActionMask()==32,
            "failed later poll preserves prior X/Y and honors partially written buttons");
        Check(liveApi.Calls.Skip(3).All(call=>call=="position:0:34:FF"),"polls always use native ABI size and flags");
        File.WriteAllText(Path.Combine(output,"native-joystick-device-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,physicalDevicePolled=false,
            nativeEvidence="NativeJoystickInitialization142/004658E0,NativeInputQueues141/00465CC0,NativeWaitDevices118/00465DC0",
            scope="fake WinMM ABI startup failures/signed guards, device0 order, partial later writes, separate caches, live seven native bindings"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
