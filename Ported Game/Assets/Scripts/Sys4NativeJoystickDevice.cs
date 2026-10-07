#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// New-policy WinMM owner. LegacyGamepadDevice remains the v1-v4 replay path.
// Native initializer004658E0 and held/edge families00465CC0/00465DC0.
internal sealed class Sys4NativeJoystickDevice
{
    private readonly ILegacyJoystickApi api;
    private readonly Sys4NativeJoystickInput polls;
    internal uint ReportedDeviceSlots {get;private set;}
    internal int NativeButtonCount {get;private set;}
    internal bool InitializationSucceeded {get;private set;}
    private const int NativeBindingCount=7; // Input40C; independent of FE814.

    internal Sys4NativeJoystickDevice(ILegacyJoystickApi api,Sys4InputState bindings,Func<uint> time)
    {
        this.api=api??throw new ArgumentNullException(nameof(api));
        if(bindings==null)throw new ArgumentNullException(nameof(bindings));
        if(time==null)throw new ArgumentNullException(nameof(time));
        ReportedDeviceSlots=api.GetDeviceSlotCount();
        uint xLow=0,xHigh=0,yLow=0,yHigh=0;
        if(unchecked((int)ReportedDeviceSlots)>0)
        {
            var caps=new LegacyJoystickCapabilities();
            if(api.GetCapabilities(0,ref caps,0x194)==0)
            {
                NativeButtonCount=unchecked((int)caps.ButtonCount);
                var initial=new LegacyJoystickPosition{Size=0x34,Flags=0x8FF};
                if(api.GetPosition(0,ref initial)==0)
                {
                    InitializationSucceeded=true;
                    xLow=Sys4NativeJoystickInput.CalibrationMidpoint(caps.XMin,initial.X);
                    xHigh=Sys4NativeJoystickInput.CalibrationMidpoint(caps.XMax,initial.X);
                    yLow=Sys4NativeJoystickInput.CalibrationMidpoint(caps.YMin,initial.Y);
                    yHigh=Sys4NativeJoystickInput.CalibrationMidpoint(caps.YMax,initial.Y);
                }
                else {NativeButtonCount=0;ReportedDeviceSlots=0;}
            }
        }
        polls=new Sys4NativeJoystickInput(NativeButtonCount,new int[NativeBindingCount],
            xLow,xHigh,yLow,yHigh,time,ReadPosition,index=>
                bindings.TryGetNativeBinding(index,out var button)?button:0);
    }
    private Sys4NativeJoystickInput.Position ReadPosition(Sys4NativeJoystickInput.Position previous)
    {
        var position=new LegacyJoystickPosition{Size=0x34,Flags=0xFF,
            X=previous.X,Y=previous.Y,Buttons=previous.Buttons};
        // Later native poll return codes are ignored; retain untouched fields
        // and preserve partial writes to fields consumed by this owner.
        api.GetPosition(0,ref position);
        return new Sys4NativeJoystickInput.Position(position.X,position.Y,position.Buttons);
    }
    internal uint ReadHeldActionMask()=>polls.ReadHeldActionMask();
    internal uint ReadEdgeActionMask()=>polls.ReadEdgeActionMask();
}
}
