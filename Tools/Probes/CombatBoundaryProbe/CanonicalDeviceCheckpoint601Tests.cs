using System.Text.Json;
using Kamidori.Scripting;
internal static class CanonicalDeviceCheckpoint601Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool yes,string label){checks++;if(!yes)throw new InvalidOperationException("DeviceCheckpoint601: "+label);}
        byte[] Capture(Sys4NativeDeviceInput d){using var s=new MemoryStream();using(var w=new BinaryWriter(s,System.Text.Encoding.UTF8,true))d.WriteWorkspaceState(w);return s.ToArray();}
        Sys4NativeDeviceInput Restore(byte[] bytes,bool release=false){using var s=new MemoryStream(bytes);using var reader=new BinaryReader(s);var d=Sys4NativeDeviceInput.ReadWorkspaceState(reader,release);if(s.Position!=s.Length)throw new InvalidDataException("Component envelope has trailing bytes.");Check(true,"component exact extent");return d;}
        var live=new Sys4NativeDeviceInput(false,false){SkipActive=true};live.BindVirtualKey(0x5A,9);live.BindMouse(0,3);live.BindMouse(1,5);
        live.CaptureKeyboard(0x200,0x400);live.CaptureMouseLevels(true,false,false);live.QueueMouseMessage(0,true);live.QueueKeyDown(0x26,false);
        var data=Capture(live);Check(data.Length==1176,"owned version1 fixed bounded extent");
        live.BindVirtualKey(0x5A,0);var copy=Restore(data);
        Check(copy.VirtualKeyBinding(0x5A)==9&&copy.MouseBinding(0)==3&&copy.MouseBinding(1)==5,"captured maps independent of later live mutation");
        Check(copy.HeldPollCount==0&&copy.EdgePollCount==0,"poll counters are diagnostic and start fresh");
        Check(copy.ReadHeldActionMask()==0x280&&copy.ReadRawMouseHeldMask()==1,"independent expected held and raw masks");
        Check(copy.ReadFlaggedActionMask()==0x2C0,"flagged combines held and skip, drains mouse edges only");
        Check(copy.QueuedMouseEdges==0&&copy.QueuedKeyboardEdges==0x401,"flagged preserves queued keyboard edges");
        Check(copy.ReadConsumingActionMask()==0x441&&copy.ReadConsumingActionMask()==0x40,"remaining keyboard edges consume once, skip level persists");
        Check(copy.ReadHeldActionMask()==0x280,"edge consumption does not erase held state");
        copy.CaptureMouseLevels(true,false,true);Check(copy.ReadHeldActionMask()==0x200&&copy.ReadRawMouseHeldMask()==2,"swapped left samples right binding and logical raw bit");
        var release=new Sys4NativeDeviceInput(true,true);release.BindMouse(0,3);var released=Restore(Capture(release),true);
        released.QueueMouseMessage(0,true);Check(released.SuppressNextMouseEvent&&released.QueuedMouseEdges==0,"wrong phase preserves pending suppression");
        released.QueueMouseMessage(0,false);Check(!released.SuppressNextMouseEvent&&released.QueuedMouseEdges==0,"selected release consumes exactly one suppression");
        released.QueueMouseMessage(0,false);Check(released.ReadConsumingActionMask()==0x80&&released.ReadConsumingActionMask()==0,"next release maps and consumes once");
        var disabled=new Sys4NativeDeviceInput(false,false){KeyboardMouseEnabled=false,SkipActive=true};disabled.CaptureKeyboard(0x400,0x800);disabled.CaptureMouseLevels(true,true,false);disabled.QueueMouseMessage(0,true);
        var off=Restore(Capture(disabled));Check(off.ReadHeldActionMask()==0&&off.ReadRawMouseHeldMask()==0,"disabled keyboard/mouse suppresses held and raw levels");
        Check(off.ReadFlaggedActionMask()==0x50&&off.ReadConsumingActionMask()==0x840,"disabled levels preserve queued input and skip semantics");
        var high=new Sys4NativeDeviceInput(false,false);high.QueueMouseMessage(31,true);var highCopy=Restore(Capture(high));Check(highCopy.QueuedMouseEdges==0x80000000&&highCopy.ReadConsumingActionMask()==0&&highCopy.QueuedMouseEdges==0x80000000,"out-of-traversal queued bits remain exact");
        var originalState=Capture(live);
        void Reject(byte[] packet,bool policy,string name){var rejected=false;try{Restore(packet,policy);}catch(Exception e)when(e is InvalidDataException or EndOfStreamException){rejected=true;}Check(rejected,name);Check(Capture(live).SequenceEqual(originalState),"invalid restore never mutates original semantic state");}
        byte[] Change(int at,byte value){var x=(byte[])data.Clone();x[at]=value;return x;}
        Reject(data.Concat(new byte[]{0}).ToArray(),false,"bounded component envelope rejects trailing bytes");
        Reject(Change(0,0),false,"bad magic");Reject(Change(4,2),false,"unknown version");Reject(Change(5,2),false,"noncanonical flag");Reject(data,true,"host edge policy mismatch");
        var badKey=(byte[])data.Clone();System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(badKey.AsSpan(24,4),-2);Reject(badKey,false,"invalid keyboard binding");
        var badMouse=(byte[])data.Clone();System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(badMouse.AsSpan(1048,4),32);Reject(badMouse,false,"invalid mouse binding");
        foreach(var length in new[]{0,4,5,11,23,24,1048,1175})Reject(data[..length],false,"truncated field at "+length);
        foreach(var edge in new[]{false,true})
        {
            using var stream=new MemoryStream();using var writer=new BinaryWriter(stream);
            var external=new Sys4NativeDeviceInput(false,false,edge?null:()=>0,edge?()=>0:null);var refused=false;
            try{external.WriteWorkspaceState(writer);}catch(NotSupportedException){refused=true;}
            Check(refused&&stream.Length==0,"external joystick owner rejected before component write");
        }
        File.WriteAllText(Path.Combine(output,"device-checkpoint601.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Pure input component version1 only; numeric independent poll continuation and malformed packet checks. No active window/message/joystick/global VM/producer capture or canonical save admission/Unity/native acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} pure input component checkpoint checks");
    }
}
