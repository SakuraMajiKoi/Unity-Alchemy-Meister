#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
// Bounded preparation descriptors. Chronological creations are deliberately not
// deduplicated: repeated slots require fresh physical lifetimes/undefined bytes.
// No asset resolve/decode/upload, source adoption or native timestamp synthesis.
internal sealed class Sys4CompatibilitySourceRecipes
{
    internal sealed class ImageLoad
    {
        internal readonly Sys4CompatibilitySourceCapture.Command Command;
        internal readonly int Resource,Slot,DivisionEdge;
        internal readonly uint PackedKey;
        internal readonly bool Divided;
        internal ImageLoad(Sys4CompatibilitySourceCapture.Command command)
        {
            Command=command;Resource=command.Arguments[0];Slot=command.Arguments[1];
            var rawKey=command.Arguments[2];PackedKey=rawKey<0?0u:0xff000000u|(unchecked((uint)rawKey)&0xffffffu);
            Divided=command.Opcode==0x249;DivisionEdge=command.DivisionEdge;
            if((uint)Slot>=Sys4NativeSurfaceGeometryRegistry.SourceCount||Divided&&DivisionEdge<=0)
                throw new NotSupportedException("Compatibility image recipe has an unsupported slot/division domain.");
        }
    }
    internal sealed class Creation
    {
        internal readonly Sys4CompatibilitySourceCapture.Command Command;
        internal readonly int Slot,Width,Height,Kind;
        internal Creation(Sys4CompatibilitySourceCapture.Command command)
        {
            Command=command;Slot=command.Arguments[0];Width=command.Arguments[1];Height=command.Arguments[2];Kind=command.Arguments[3];
            if((uint)Slot>=Sys4NativeSurfaceGeometryRegistry.SourceCount||Width<=0||Height<=0)
                throw new NotSupportedException("Compatibility creation recipe cannot be physically prepared.");
        }
    }
    internal IReadOnlyList<ImageLoad> ImageLoads{get;}
    internal IReadOnlyList<Creation> Creations{get;}
    internal Sys4CompatibilitySourceRecipes(Sys4CompatibilitySourceCapture capture,Sys4CompatibilitySourceProvenance provenance)
    {
        if(capture==null)throw new ArgumentNullException(nameof(capture));
        if(provenance==null)throw new ArgumentNullException(nameof(provenance));
        if(!capture.IsDetached||capture.Failed)throw new InvalidOperationException("Preparation requires a detached, non-failed source capture and separately validated saved outcome.");
        var images=new List<ImageLoad>();var created=new List<Creation>();
        foreach(var command in capture.Commands)
        {
            provenance.ResolveScript(command);
            if(command.Opcode is 0x1f9 or 0x249)
            {
                if(command.Arguments.Count!=3)throw new InvalidOperationException("Image recipe requires the native three operands.");
                images.Add(new ImageLoad(command));
            }
            else if(command.Opcode==0x1f8)
            {
                if(command.Arguments.Count!=4)throw new InvalidOperationException("Creation recipe requires the native four operands.");
                created.Add(new Creation(command));
            }
        }
        ImageLoads=images.AsReadOnly();Creations=created.AsReadOnly();
    }
}
}
