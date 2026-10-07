#nullable enable
using System;
using System.Runtime.InteropServices;
using Kamidori.Runtime;

namespace Kamidori.Scripting
{
// Immutable canonical pixel payload; no decoder, clock or movie opcode owner.
internal sealed class Sys4MovieSurfacePixels
{
    private readonly byte[] rgba;
    internal Sys4MovieSurfacePixels(byte[] source){rgba=(byte[])source.Clone();}
    internal byte Read(int index)=>rgba[index];
    internal ReadOnlySpan<byte> Bytes=>rgba;
    internal int ByteLength=>rgba.Length;
    // Synchronous read-only compositor pin; immutable array is never exposed.
    internal GCHandle Pin()=>GCHandle.Alloc(rgba,GCHandleType.Pinned);
    internal void CopyTo(byte[] destination)=>Buffer.BlockCopy(rgba,0,destination,0,rgba.Length);
}
public sealed class Sys4MovieSurfaceBinding
{
    internal readonly Sys4RenderState Owner;
    internal readonly object Lifetime;
    public Sys4PreparedMovieFrames.Identity Key {get;}
    internal Sys4MovieSurfaceBinding(Sys4RenderState owner,object lifetime,Sys4PreparedMovieFrames.Identity key)
    {Owner=owner;Lifetime=lifetime;Key=key;}
}
}
