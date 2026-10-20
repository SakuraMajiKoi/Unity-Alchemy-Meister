#nullable enable
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
// Source identity only. Never executes scripts, decodes imagery or adopts state.
internal sealed class Sys4CompatibilitySourceProvenance
{
    private readonly IReadOnlyVfs vfs;
    private readonly Dictionary<string,byte[]> scripts=new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
    internal Sys4CompatibilitySourceProvenance(IReadOnlyVfs vfs){this.vfs=vfs??throw new ArgumentNullException(nameof(vfs));}
    private byte[] Bytes(string name)
    {
        if(!scripts.TryGetValue(name,out var bytes)){bytes=vfs.ReadAllBytes(name);scripts.Add(name,bytes);}
        return bytes;
    }
    internal string ResolveScript(Sys4CompatibilitySourceCapture.Command command)
    {
        if(command==null)throw new ArgumentNullException(nameof(command));
        if(command.ScriptName!="root")
        {
            if(!Matches(Bytes(command.ScriptName),command.OriginalInstruction))throw new InvalidOperationException("Captured source instruction differs from effective script bytes.");
            return command.ScriptName;
        }
        // AuthoredStartupSurface and GAMESTART both use the VM's anonymous root.
        // Require exactly one full raw numeric instruction match, as in proof300.
        string? matched=null;
        foreach(var name in new[]{"SYSTEM4.BIN","GAMESTART.BIN"})
        {
            if(!Matches(Bytes(name),command.OriginalInstruction))continue;
            if(matched!=null)throw new InvalidOperationException("Anonymous source instruction provenance is ambiguous.");
            matched=name;
        }
        return matched??throw new InvalidOperationException("Anonymous source instruction provenance is unresolved.");
    }
    internal string ScriptSha256(string name)
    {using(var hash=SHA256.Create())return BitConverter.ToString(hash.ComputeHash(Bytes(name))).Replace("-","").ToLowerInvariant();}
    private static bool Matches(byte[] bytes,Sys4Instruction instruction)
    {
        var at=instruction.ByteOffset;
        if(at<Sys4Header.Size||(long)at+4L+8L*instruction.ArgumentCount>bytes.Length||Sys4Header.ReadU32(bytes,at)!=instruction.Opcode)return false;
        for(var n=0;n<instruction.ArgumentCount;n++)
            if(Sys4Header.ReadU32(bytes,at+4+8*n)!=instruction.Arguments[n].Type||Sys4Header.ReadU32(bytes,at+8+8*n)!=instruction.Arguments[n].RawValue)return false;
        return true;
    }
}
}
