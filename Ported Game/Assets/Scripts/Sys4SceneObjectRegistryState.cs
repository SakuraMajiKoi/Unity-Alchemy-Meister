#nullable enable
using System.Collections.Generic;

namespace Kamidori.Scripting
{

public sealed class Sys4SceneObjectRecord
{
    private readonly List<Sys4SceneObjectRecord> _children = new();

    public int Id { get; }
    public IReadOnlyList<Sys4SceneObjectRecord> Children => _children;

    public Sys4SceneObjectRecord(int id)
    {
        Id = id;
    }

    public Sys4SceneObjectRecord AddChild(int id)
    {
        var child = new Sys4SceneObjectRecord(id);
        _children.Add(child);
        return child;
    }
}

public sealed class Sys4SceneObjectRegistryState
{
    private readonly List<Sys4SceneObjectRecord> _roots = new();

    public IReadOnlyList<Sys4SceneObjectRecord> Roots => _roots;
    public int NativeTopLevelCount => _roots.Count;
    public bool SentinelLinksRestored { get; private set; } = true;
    public int ResetCount { get; private set; }
    public int RecursiveCleanupCount { get; private set; }
    public int FreedNodeCount { get; private set; }

    public Sys4SceneObjectRecord AddRoot(int id)
    {
        SentinelLinksRestored = false;
        var root = new Sys4SceneObjectRecord(id);
        _roots.Add(root);
        return root;
    }

    public void Reset()
    {
        var removed = 0;
        foreach (var root in _roots)
            removed += CountTree(root);
        RecursiveCleanupCount += removed;
        FreedNodeCount += removed;
        _roots.Clear();
        SentinelLinksRestored = true;
        ResetCount++;
    }

    private static int CountTree(Sys4SceneObjectRecord node)
    {
        var count = 1;
        foreach (var child in node.Children)
            count += CountTree(child);
        return count;
    }
}

}
