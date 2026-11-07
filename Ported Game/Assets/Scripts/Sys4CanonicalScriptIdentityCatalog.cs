#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
// Active-source provenance only. Record at the actual successful parse, before
// diagnostic callbacks; never resolve/read again at capture. No payload retained.
// Prep-only recipe parses are outside this catalog's coverage.
internal sealed class Sys4CanonicalScriptIdentityCatalog
{
    private sealed class ReferenceComparer : IEqualityComparer<Sys4Script>
    {
        public bool Equals(Sys4Script? a,Sys4Script? b)=>ReferenceEquals(a,b);
        public int GetHashCode(Sys4Script script)=>RuntimeHelpers.GetHashCode(script);
    }
    internal sealed class Source
    {
        internal readonly int? Resource;
        internal readonly Sys4CanonicalBootstrapInputs.Identity Identity;
        internal Source(int? resource,Sys4CanonicalBootstrapInputs.Identity identity){Resource=resource;Identity=identity;}
    }
    private readonly Dictionary<Sys4Script,Source> sources=new(new ReferenceComparer());
    internal int Count=>sources.Count;
    internal Source? Find(Sys4Script script)=>script!=null&&sources.TryGetValue(script,out var source)?source:null;
    internal void Record(Sys4Script script,int? resource,VfsEntry entry,byte[] parsedBytes)
        =>Record(script,resource,new Sys4CanonicalBootstrapInputs.Identity(entry,parsedBytes));
    internal void Record(Sys4Script script,int? resource,Sys4CanonicalBootstrapInputs.Identity identity)
    {
        if(script==null||identity==null)throw new ArgumentNullException();
        if(sources.TryGetValue(script,out var old))
        {
            var a=old.Identity;var b=identity;
            if(old.Resource!=resource||a.LogicalId!=b.LogicalId||a.SourcePath!=b.SourcePath||a.Kind!=b.Kind||a.Offset!=b.Offset||a.Length!=b.Length||a.Sha256!=b.Sha256)
                throw new InvalidOperationException("Script object source identity cannot be rebound.");
            return;
        }
        sources.Add(script,new Source(resource,identity));
    }
    internal Source Require(Sys4Script script)
    {
        if(script==null)throw new ArgumentNullException(nameof(script));
        return sources.TryGetValue(script,out var source)?source:throw new NotSupportedException("Script source identity was not recorded at parse time.");
    }
}
}
