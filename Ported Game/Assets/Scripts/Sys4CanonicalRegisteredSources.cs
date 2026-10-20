#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Kamidori.Scripting;
using Kamidori.Vfs;

namespace Kamidori.Runtime
{
// Explicit first-battle development admission, not full protected playback or
// vanilla Appendix support. IDs come only from the maintained registry geometry
// and strict user-supplied initializer metadata. No content/name heuristics.
internal sealed class Sys4CanonicalRegisteredSources
{
    internal sealed class AdmissionFailure : InvalidOperationException
    {
        internal AdmissionFailure(string why):base(why) { }
    }
    private readonly HashSet<int> registered=new();
    private readonly HashSet<string> aliases=new(StringComparer.OrdinalIgnoreCase);
    private readonly SortedSet<int> deferred=new();
    private readonly List<Sys4CanonicalBootstrapInputs.Identity> sources=new();
    internal IReadOnlyList<Sys4CanonicalBootstrapInputs.Identity> Sources=>sources.AsReadOnly();
    internal IReadOnlyCollection<int> DeferredColdResources=>deferred;
    internal int RegisteredCount=>registered.Count;
    internal int AliasCount=>aliases.Count;
    private Sys4CanonicalRegisteredSources() { }
    internal static Sys4CanonicalRegisteredSources Read(IReadOnlyVfs vfs)
    {
        if(vfs==null)throw new ArgumentNullException(nameof(vfs));
        if(vfs is not IReadOnlyVfsResourceCatalog catalogue)throw new NotSupportedException("Canonical source admission requires catalogue-only alias metadata.");
        if(catalogue.HasActiveAppendLayers)throw new NotSupportedException("This first-battle development profile does not support active Append layers.");
        var result=new Sys4CanonicalRegisteredSources();
        // Known registry initializer roles from the retained Readable/native
        // metadata evidence568. Append raw-ID union is conservative; typed-bank
        // equivalence remains open, so this profile refuses Append asset access.
        foreach(var role in new[]{"SPINIT.BIN","$1$SPINIT.BIN","$2$SPINIT.BIN","$3$SPINIT.BIN"})
        {
            VfsEntry entry;
            if(role=="SPINIT.BIN")entry=vfs.Resolve(role);
            else if(!vfs.TryResolve(role,out entry!))continue;
            var bytes=entry.ReadAllBytes();result.sources.Add(new Sys4CanonicalBootstrapInputs.Identity(entry,bytes));
            var script=Sys4ScriptParser.Parse(bytes);var ins=script.Instructions;
            if(ins.Count==0||ins[ins.Count-1].Opcode!=2||ins[ins.Count-1].ArgumentCount!=0||
                !ins.Take(ins.Count-1).All(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0))
                throw new NotSupportedException("Unsupported registry initializer shape; source admission is unavailable.");
            var metadata=new Sys4Vm();
            foreach(var i in ins.Take(ins.Count-1))metadata.SetGlobalInteger(i.Argument(0).RawValue,unchecked((int)i.Argument(1).RawValue));
            foreach(var cell in ReplaySceneCatalog.Read(metadata,_=>true).PopulatedEntries)result.registered.Add(cell.SceneId);
        }
        foreach(var id in result.registered)
        {
            // Namespaced candidates have no base logical alias. All Append
            // access is explicitly unsupported below, never treated as absent.
            if((unchecked((uint)id)>>24)!=0)continue;
            result.aliases.Add(catalogue.GetNumericLogicalId(id));
        }
        return result;
    }
    internal bool CanPrepareCold(int resource)
    {
        if(!registered.Contains(resource))return true;
        deferred.Add(resource);return false;
    }
    internal void DemandNumeric(int resource)
    {
        if(registered.Contains(resource))throw new AdmissionFailure("Registered scene execution requires guarded playback; source access refused.");
        if(resource>=0&&(unchecked((uint)resource)>>24)!=0)throw new AdmissionFailure("Append resource access is unsupported by this first-battle development profile.");
    }
    internal IReadOnlyVfs Guard(IReadOnlyVfs vfs)=>new Guarded(vfs,this);
    private sealed class Guarded : IReadOnlyVfs,IReadOnlyVfsResourceCatalog
    {
        private readonly IReadOnlyVfs inner;private readonly Sys4CanonicalRegisteredSources admission;
        internal Guarded(IReadOnlyVfs inner,Sys4CanonicalRegisteredSources admission){this.inner=inner;this.admission=admission;}
        private void DemandName(string logicalId)
        {
            var normalized=LegacyGameVfs.Normalize(logicalId);
            // Windows trims trailing dots/spaces and accepts alternate path/ADS
            // spellings. This development profile accepts canonical logical IDs
            // only; never pass an ambiguous alias through to filesystem lookup.
            if(normalized.Split('/').Any(part=>part.Length==0||part.EndsWith(".",StringComparison.Ordinal)||part.EndsWith(" ",StringComparison.Ordinal)||part.Contains(":")))
                throw new AdmissionFailure("Noncanonical logical source spelling refused before asset resolution.");
            if(admission.aliases.Contains(normalized))throw new AdmissionFailure("Registered scene logical alias refused before source resolution.");
            if(LegacyGameVfs.AppendNamespaceOf(normalized)!=0)throw new AdmissionFailure("Append logical source access is unsupported by this first-battle development profile.");
        }
        public VfsEntry ResolveNumeric(int id)
        {
            admission.DemandNumeric(id);
            // A second ordinal may share a protected logical alias/override.
            // Catalogue lookup is metadata only; reject before asset resolution.
            DemandName(((IReadOnlyVfsResourceCatalog)inner).GetNumericLogicalId(id));
            return inner.ResolveNumeric(id);
        }
        public VfsEntry Resolve(string id){DemandName(id);return inner.Resolve(id);}
        public bool TryResolve(string id,out VfsEntry entry){DemandName(id);return inner.TryResolve(id,out entry);}
        public byte[] ReadAllBytes(string id)=>Resolve(id).ReadAllBytes();
        public string GetNumericLogicalId(int id)=>((IReadOnlyVfsResourceCatalog)inner).GetNumericLogicalId(id);
        public bool HasActiveAppendLayers=>((IReadOnlyVfsResourceCatalog)inner).HasActiveAppendLayers;
    }
}
}
