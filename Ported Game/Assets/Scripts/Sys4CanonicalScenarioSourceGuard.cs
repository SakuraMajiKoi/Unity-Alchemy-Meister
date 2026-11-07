#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
// One synchronous scenario-preparation boundary. Snapshot the maintained opaque
// Replay registry after the host's before-load hook; no VFS availability lookup,
// filename/content classification or protected payload is needed to construct it.
// This does not replace canonical image/destination/text/voice quarantine.
internal sealed class Sys4CanonicalScenarioSourceGuard
{
    private readonly HashSet<int> registered;
    private readonly IReadOnlyVfs vfs;
    internal Sys4CanonicalScenarioSourceGuard(Sys4Vm vm,IReadOnlyVfs vfs)
    {
        if(vm==null)throw new ArgumentNullException(nameof(vm));
        this.vfs=vfs??throw new ArgumentNullException(nameof(vfs));
        registered=ReplaySceneCatalog.Read(vm,_=>true).PopulatedEntries.Select(x=>x.SceneId).ToHashSet();
    }
    internal void DemandUnregistered(int resource)
    {
        if(registered.Contains(resource))throw new NotSupportedException("Registered scene dependency requires guarded playback; source resolution refused.");
    }
    internal bool IsRegistered(int resource)=>registered.Contains(resource);
    internal VfsEntry ResolveNumeric(int resource)
    {DemandUnregistered(resource);return vfs.ResolveNumeric(resource);}
}
}
