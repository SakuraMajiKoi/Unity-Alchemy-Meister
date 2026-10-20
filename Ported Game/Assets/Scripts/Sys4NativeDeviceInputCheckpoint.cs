#nullable enable
using System;
using System.IO;
namespace Kamidori.Scripting
{
// Workspace component format only. Does not enable canonical save admission.
// Caller must capture at a quiescent input boundary. Window messages, joystick
// owners, VM/journal position and diagnostic poll counters are not this packet.
internal sealed partial class Sys4NativeDeviceInput
{
    private const uint WorkspaceInputMagic=0x3149504B; // owned format: KPI1
    private const byte WorkspaceInputVersion=1;
    internal void WriteWorkspaceState(BinaryWriter writer)
    {
        if(writer==null)throw new ArgumentNullException(nameof(writer));
        if(joystickLevels!=null||joystickEdges!=null)throw new NotSupportedException("Joystick state requires its own versioned owner.");
        writer.Write(WorkspaceInputMagic);writer.Write(WorkspaceInputVersion);
        writer.Write(mouseEdgesOnRelease);writer.Write(KeyboardMouseEnabled);writer.Write(SkipActive);writer.Write(SuppressNextMouseEvent);
        writer.Write(leftHeld);writer.Write(rightHeld);writer.Write(swap);
        writer.Write(keyboardHeld);writer.Write(keyboardEdges);writer.Write(mouseEdges);
        foreach(var action in keyboardBindings)writer.Write(action);
        foreach(var action in mouseBindings)writer.Write(action);
    }
    // Parse/validate before creating any owner; never mutate an active device.
    // The enclosing checkpoint owns extent/checksum/source/capability identity.
    internal static Sys4NativeDeviceInput ReadWorkspaceState(BinaryReader reader,bool expectedReleaseEdges)
    {
        if(reader==null)throw new ArgumentNullException(nameof(reader));
        if(reader.ReadUInt32()!=WorkspaceInputMagic||reader.ReadByte()!=WorkspaceInputVersion)
            throw new InvalidDataException("Unsupported workspace input component.");
        bool Flag(){var value=reader.ReadByte();if(value>1)throw new InvalidDataException("Noncanonical workspace input flag.");return value==1;}
        var release=Flag();var enabled=Flag();var skip=Flag();var suppress=Flag();var left=Flag();var right=Flag();var swapped=Flag();
        if(release!=expectedReleaseEdges)throw new InvalidDataException("Workspace input policy differs from selected host.");
        var held=reader.ReadUInt32();var keys=reader.ReadUInt32();var mouse=reader.ReadUInt32();
        var keyboard=new int[256];var buttons=new int[32];
        for(var n=0;n<keyboard.Length;n++){var action=reader.ReadInt32();if(action < -1||action>31)throw new InvalidDataException("Invalid workspace keyboard binding.");keyboard[n]=action;}
        for(var n=0;n<buttons.Length;n++){var action=reader.ReadInt32();if((uint)action>31)throw new InvalidDataException("Invalid workspace mouse binding.");buttons[n]=action;}
        var device=new Sys4NativeDeviceInput(release,suppress){KeyboardMouseEnabled=enabled,SkipActive=skip,leftHeld=left,rightHeld=right,swap=swapped,keyboardHeld=held,keyboardEdges=keys,mouseEdges=mouse};
        Array.Copy(keyboard,device.keyboardBindings,keyboard.Length);Array.Copy(buttons,device.mouseBindings,buttons.Length);
        return device;
    }
}
}
