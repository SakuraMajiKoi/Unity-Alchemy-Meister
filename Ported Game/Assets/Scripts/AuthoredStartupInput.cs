#nullable enable
using System.IO;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
internal static class AuthoredStartupInput
{
    // Effective SYSTEM4@6D0 declares the logical action count with FE. This
    // bounded read does not execute the still-unrecovered SYSTEM4 startup body.
    private const int ActionCountOffset=0x6D0;
    // Bounded startup metadata import for the internal recorded input owner.
    // No legacy device configuration or VM execution is changed.
    internal static void InitializeDevices(Sys4NativeDeviceInput input,byte[] systemBytes)
    {
        Sys4Header.Parse(systemBytes);
        var scans=new[]{0x2C,0x1C,0x39,0x2E,0x1D,0x2D,0xC9,0xD1};
        var keys=new[]{0x5A,0x0D,0x20,0x43,0x11,0x58,0x21,0x22};
        var actions=new[]{4,4,5,6,6,7,8,9};
        // Validate the complete contract before publishing any bindings.
        for(var index=0;index<scans.Length;index++)
            ValidatePair(systemBytes,0x6DC+index*20,0x10C,actions[index],scans[index]);
        ValidatePair(systemBytes,0x7F4,0x10B,3,1);
        for(var index=0;index<keys.Length;index++)input.BindVirtualKey(keys[index],actions[index]);
        input.BindMouse(1,3);
    }
    private static void ValidatePair(byte[] bytes,int offset,uint opcode,int first,int second)
    {
        if(bytes.Length<offset+20||Sys4Header.ReadU32(bytes,offset)!=opcode||
            Sys4Header.ReadU32(bytes,offset+4)!=0||Sys4Header.ReadU32(bytes,offset+8)!=(uint)first||
            Sys4Header.ReadU32(bytes,offset+12)!=0||Sys4Header.ReadU32(bytes,offset+16)!=(uint)second)
            throw new InvalidDataException("SYSTEM4 literal device binding contract changed.");
    }
    internal static void Initialize(Sys4Vm vm,byte[] systemBytes)
    {
        Sys4Header.Parse(systemBytes);
        if(systemBytes.Length<ActionCountOffset+12||Sys4Header.ReadU32(systemBytes,ActionCountOffset)!=0xFE||
            Sys4Header.ReadU32(systemBytes,ActionCountOffset+4)!=0)
            throw new InvalidDataException("SYSTEM4 literal input action-count contract changed.");
        var count=unchecked((int)Sys4Header.ReadU32(systemBytes,ActionCountOffset+8));
        if(!vm.InputState.TrySetNativeActionCount(count))
            throw new InvalidDataException("SYSTEM4 input action count exceeds native 0..31 range.");
    }
}
}
