#nullable enable
using System;
using System.Linq;
using System.Collections.Generic;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
// Explicit development mount profile. Source/namespace admission stays fail-closed.
internal static class Sys4CanonicalWorkshopProfile676
{
    internal static LegacyGameVfs BaseGame(string data,string mods,string remaster,IReadOnlyList<VfsLayer> generated)
    {
        if(generated==null||!generated.Any(l=>l.Mounts.Count>0))throw new ArgumentException("Generated debug layer mount required.");
        var layers=new List<VfsLayer>(generated);
        layers.Add(new VfsLayer("",VfsLayerKind.Mod,false,mods));
        layers.Add(new VfsLayer(PortLayerConfiguration.BuiltInPatchName,VfsLayerKind.Patch,true,data));
        return new LegacyGameVfs(data,layers,remaster,gateAppendNames:true);
    }
}
}
