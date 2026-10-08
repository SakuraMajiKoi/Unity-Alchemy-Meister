#nullable enable
using System;
namespace Kamidori.Scripting
{
internal interface ISys4NativeDeviceBindingHost
{
    bool BindingsAvailable {get;}
    bool TryBindScanCode(int action,int scan,out string? error);
    bool TryBindMouse(int action,int index,out string? error);
}
internal sealed partial class Sys4NativeDeviceInput
{
    public bool BindingsAvailable=>true;
    internal static bool TryNativeScanCode(int scan,out int virtualKey)
    {
        //465540 writes only these entries. Unwritten table slots stay unknown.
        virtualKey=scan switch {
            0x01=>0x1b,
            0x02=>0x31,
            0x03=>0x32,
            0x04=>0x33,
            0x05=>0x34,
            0x06=>0x35,
            0x07=>0x36,
            0x08=>0x37,
            0x09=>0x38,
            0x0a=>0x39,
            0x0b=>0x30,
            0x0c=>0x6d,
            0x0e=>0x08,
            0x0f=>0x09,
            0x10=>0x51,
            0x11=>0x57,
            0x12=>0x45,
            0x13=>0x52,
            0x14=>0x54,
            0x15=>0x59,
            0x16=>0x55,
            0x17=>0x49,
            0x18=>0x4f,
            0x19=>0x50,
            0x1c=>0x0d,
            0x1d=>0x11,
            0x1e=>0x41,
            0x1f=>0x53,
            0x20=>0x44,
            0x21=>0x46,
            0x22=>0x47,
            0x23=>0x48,
            0x24=>0x4a,
            0x25=>0x4b,
            0x26=>0x4c,
            0x2a=>0x10,
            0x2c=>0x5a,
            0x2d=>0x58,
            0x2e=>0x43,
            0x2f=>0x56,
            0x30=>0x42,
            0x31=>0x4e,
            0x32=>0x4d,
            0x36=>0x10,
            0x38=>0x12,
            0x39=>0x20,
            0x3b=>0x70,
            0x3c=>0x71,
            0x3d=>0x72,
            0x3e=>0x73,
            0x3f=>0x74,
            0x40=>0x75,
            0x41=>0x76,
            0x42=>0x77,
            0x43=>0x78,
            0x44=>0x79,
            0x45=>0x90,
            0x46=>0x91,
            0x47=>0x67,
            0x48=>0x68,
            0x49=>0x69,
            0x4a=>0x6d,
            0x4b=>0x64,
            0x4c=>0x65,
            0x4d=>0x66,
            0x4e=>0x6b,
            0x4f=>0x61,
            0x50=>0x62,
            0x51=>0x63,
            0x52=>0x60,
            0x53=>0x6e,
            0x57=>0x7a,
            0x58=>0x7b,
            0x70=>0x15,
            0x79=>0x1c,
            0x7b=>0x1d,
            0x94=>0x19,
            0x9c=>0x0d,
            0x9d=>0x11,
            0xb5=>0x6f,
            0xb8=>0x12,
            0xc7=>0x12,
            0xc8=>0x26,
            0xc9=>0x21,
            0xcb=>0x25,
            0xcd=>0x27,
            0xcf=>0x23,
            0xd0=>0x28,
            0xd1=>0x22,
            0xd2=>0x2d,
            0xdb=>0x5b,
            0xdc=>0x5c,
            0xdd=>0x5d,
            _=>-1
        };return virtualKey>=0;
    }
    public bool TryBindScanCode(int action,int scan,out string? error)
    {
        error=null;if((uint)action>=32){error="Native keyboard action outside0..31";return false;}
        if(!TryNativeScanCode(scan,out var key))return false;
        BindVirtualKey(key,action);return true;
    }
    public bool TryBindMouse(int action,int index,out string? error)
    {
        error=null;if((uint)action>=32)return true; //41F740 ignores invalid unsigned actions.
        if((uint)index>=32)return false; //Native unchecked outside-bank policy unrecovered.
        BindMouse(index,action);return true;
    }
}
public sealed partial class Sys4Vm
{
    private bool TryNativeDeviceBinding(Sys4Instruction instruction,out string? error)
    {
        error=null;if(instruction.ArgumentCount!=2){error="Native device binding expects two arguments";return false;}
        EntryControlState.SetProgress(5);
        var index=Read(instruction.Argument(1),out error);if(error!=null)return false;
        var action=Read(instruction.Argument(0),out error);if(error!=null)return false;
        var owner=(ISys4NativeDeviceBindingHost)_nativeInputHost!;
        return instruction.Opcode==0x10c?owner.TryBindScanCode(action,index,out error):owner.TryBindMouse(action,index,out error);
    }
}
}
