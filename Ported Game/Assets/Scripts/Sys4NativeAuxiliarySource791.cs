#nullable enable
using System;
namespace Kamidori.Scripting
{
// Immutable, guarded source input. Fresh local owners are allocated per call,
// never cached as mutable frame state or borrowed from the running caller.
internal sealed class Sys4NativeAuxiliarySource791
{
    internal readonly Sys4ResolvedScript Resolved;
    internal readonly Sys4NativeInstructionBoundaries711 Boundaries;
    internal readonly int MaximumNativeWords;
    private readonly byte[] bytes;private readonly Sys4NativeLocalBanks714.Extent972 extent972;
    internal Sys4NativeAuxiliarySource791(int id,string name,ReadOnlySpan<byte> source,int maximumNativeWords,Func<Sys4Script>? parse953=null)
    {
        bytes=source.ToArray();MaximumNativeWords=maximumNativeWords;
        int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
        Boundaries=Sys4NativeInstructionBoundaries711.Read(bytes,Arity);
        extent972=new Sys4NativeLocalBanks714.Extent972(bytes,Boundaries,maximumNativeWords);
        var script=parse953!=null?parse953():Sys4ScriptParser.Parse(bytes);
        if(!script.TryGetInstruction(Sys4Header.Size,out _))throw new InvalidOperationException("Auxiliary source lacks authored entry.");
        Resolved=new Sys4ResolvedScript(id,name,script);
    }
    internal Sys4NativeLocalBanks714 CreateLocals()=>extent972.Create();
}
}
