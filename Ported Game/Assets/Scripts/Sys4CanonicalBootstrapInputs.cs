#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
// Shared supported first-battle startup input recipe, previously in the Editor
// client. Read/hash/parse the same VFS buffer once; never hash a later reread.
// Offsets are effective SYSTEM4 literal calls already proved360–364, not native
// executable addresses. Unsupported authored shapes fail before session creation.
internal sealed class Sys4CanonicalBootstrapInputs
{
    internal sealed class Identity
    {
        internal readonly string LogicalId,SourcePath,Sha256;
        internal readonly VfsSourceKind Kind;
        internal readonly long Offset;
        internal readonly int Length;
        internal Identity(VfsEntry entry,byte[] bytes)
        {
            LogicalId=entry.LogicalId;SourcePath=entry.SourcePath;Kind=entry.SourceKind;Offset=entry.Offset;Length=bytes.Length;
            using var hash=SHA256.Create();Sha256=BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
        }
    }
    private readonly byte[] settings;
    private readonly List<Identity> identities;
    internal IReadOnlyList<Identity> Identities=>identities.AsReadOnly();
    internal Sys4CanonicalScriptIdentityCatalog Scripts {get;}=new();
    internal Sys4Script System4 {get;}
    internal Sys4Script? Op {get;}
    internal Sys4Script? Title {get;}
    internal int DrawMode {get;}
    internal int OpScriptResource {get;}
    internal int OpMovieResource {get;}
    internal int InitResource {get;}
    internal int TitleResource {get;}
    internal byte[] CopySettings()=>(byte[])settings.Clone();
    private Sys4CanonicalBootstrapInputs(IReadOnlyVfs vfs,bool followOp,bool followTitle)
    {
        if(followTitle&&!followOp)throw new ArgumentException("TITLE bootstrap requires preceding OP recipe.");
        identities=new List<Identity>();
        byte[] Read(VfsEntry entry){var bytes=entry.ReadAllBytes();identities.Add(new Identity(entry,bytes));return bytes;}
        Sys4Script Script(VfsEntry entry,int? resource)
        {var parsed=Sys4ScriptParser.Parse(Read(entry));Scripts.Record(parsed,resource,identities[identities.Count-1]);return parsed;}
        System4=Script(vfs.Resolve("SYSTEM4.BIN"),null);
        settings=Read(vfs.Resolve("SYS4INI.BIN"));
        DrawMode=Sys4IndexReader.ReadStartupInteger(settings,"DrawMode")??throw new NotSupportedException("Compiled DrawMode is unavailable.");
        if(DrawMode!=1)throw new NotSupportedException("Canonical first-battle bootstrap supports compiled DrawMode1.");
        int Called(int offset)
        {
            var call=System4.Instructions.Single(i=>i.ByteOffset==offset);
            if(call.Opcode!=3||call.ArgumentCount!=1||call.Argument(0).Type!=0)throw new NotSupportedException("Unsupported authored SYSTEM4 bootstrap call shape.");
            return unchecked((int)call.Argument(0).RawValue);
        }
        if(followOp)
        {
            OpScriptResource=Called(2608);Op=Script(vfs.ResolveNumeric(OpScriptResource),OpScriptResource);
            var movie=Op.Instructions.Single(i=>i.Opcode==0x20f);
            if(movie.ArgumentCount<1||movie.Argument(0).Type!=0)throw new NotSupportedException("Unsupported authored OP modal resource.");
            OpMovieResource=unchecked((int)movie.Argument(0).RawValue);
        }
        if(followTitle)
        {
            InitResource=Called(2620);TitleResource=Called(2632);
            Title=Script(vfs.ResolveNumeric(TitleResource),TitleResource);
        }
    }
    internal static Sys4CanonicalBootstrapInputs Read(IReadOnlyVfs vfs,bool followOp,bool followTitle)
        =>new(vfs??throw new ArgumentNullException(nameof(vfs)),followOp,followTitle);
}
}
