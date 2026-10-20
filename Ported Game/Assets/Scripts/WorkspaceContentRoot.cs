#nullable enable
using System;
using System.IO;

namespace Kamidori.Runtime
{
// Isolated workspace players live below Tools/Artifacts rather than Ported
// Game/Build. Their read-only selected state still belongs to Ported Game/Saves.
internal static class WorkspaceContentRoot
{
    internal static string Resolve(string dataPath,Func<string,bool> fileExists)
    {
        if(string.IsNullOrWhiteSpace(dataPath)||fileExists==null)throw new ArgumentNullException(nameof(dataPath));
        var full=Path.GetFullPath(dataPath);
        var fallback=Path.GetFullPath(Path.Combine(full,full.EndsWith("_Data",StringComparison.OrdinalIgnoreCase)?"../..":".."));
        for(var ancestor=new DirectoryInfo(full);ancestor!=null;ancestor=ancestor.Parent)
        {
            if(!fileExists(Path.Combine(ancestor.FullName,".github/workspace.instructions.md")))continue;
            var candidate=Path.Combine(ancestor.FullName,"Ported Game");
            if(!fileExists(Path.Combine(candidate,"ProjectSettings/ProjectVersion.txt")))
                throw new InvalidOperationException("Workspace marker has no matching Unity project; content root refused.");
            return candidate;
        }
        return fallback; // Preserve ordinary installed-player/editor discovery.
    }
}
}
