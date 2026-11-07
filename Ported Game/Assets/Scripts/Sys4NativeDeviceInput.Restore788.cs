#nullable enable
using System;
using System.IO;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeDeviceInput
{
    // Reuse the existing versioned pure component packet. This captures no OS
    // input and retains no device, joystick delegate or caller skip alias.
    internal sealed class Snapshot788
    {
        private readonly byte[] bytes;
        private readonly bool release;
        internal Snapshot788(byte[] bytes,bool release){this.bytes=(byte[])bytes.Clone();this.release=release;}
        internal Sys4NativeDeviceInput Create788()
        {
            using var stream=new MemoryStream(bytes,false);using var reader=new BinaryReader(stream);
            var result=ReadWorkspaceState(reader,release);
            if(stream.Position!=stream.Length)throw new InvalidDataException("Trailing native device packet.");
            return result;
        }
        internal bool Matches788(Sys4NativeDeviceInput source)
        {
            using var stream=new MemoryStream();using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true))source.WriteWorkspaceState(writer);
            return stream.ToArray().AsSpan().SequenceEqual(bytes);
        }
    }
    internal Snapshot788 Capture788(int maximumLogicalBytes)
    {
        int length=sizeof(uint)+sizeof(byte)+7*sizeof(byte)+3*sizeof(uint)+(keyboardBindings.Length+mouseBindings.Length)*sizeof(int);
        if(maximumLogicalBytes<length)throw new InvalidOperationException("Native device snapshot exceeds logical budget.");
        using var stream=new MemoryStream();using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true))WriteWorkspaceState(writer);
        if(stream.Length!=length)throw new InvalidDataException("Native device packet extent changed.");
        return new Snapshot788(stream.ToArray(),mouseEdgesOnRelease);
    }
}
}

