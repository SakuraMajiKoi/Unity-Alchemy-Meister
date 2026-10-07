using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{

public readonly struct ReplaySceneEntry
{
    public int Category { get; }
    public int Slot { get; }
    public int SceneId { get; }
    public bool ResourceAvailable { get; }

    public ReplaySceneEntry(int category, int slot, int sceneId, bool resourceAvailable)
    {
        Category = category;
        Slot = slot;
        SceneId = sceneId;
        ResourceAvailable = resourceAvailable;
    }
}

// Structural HMODE.BIN catalog only. It never resolves presentation assets and
// never enters a scene. HMODE scans [1,20) x [1,50), rejects zero cells, then
// applies opcode 0x19D (resource-table existence) before exposing an entry.
public sealed class ReplaySceneCatalog
{
    public const uint TableBase = 0x136331;
    public const int CategoryStride = 0x32;
    public const int FirstCategory = 1;
    public const int CategoryLimit = 0x14;
    public const int FirstSlot = 1;
    public const int SlotLimit = 0x32;
    public const uint CategoryMetadataBase = 0xFEC4E;
    public const int CategoryMetadataStride = 2;

    private readonly List<int> _navigableCategories = new();
    private readonly List<ReplaySceneEntry> _populatedEntries = new();
    private readonly List<ReplaySceneEntry> _selectableEntries = new();

    public int PopulatedCellCount { get; private set; }
    public IReadOnlyList<int> NavigableCategories => _navigableCategories;
    public IReadOnlyList<ReplaySceneEntry> PopulatedEntries => _populatedEntries;
    public IReadOnlyList<ReplaySceneEntry> SelectableEntries => _selectableEntries;

    public static ReplaySceneCatalog Read(Sys4Vm vm, Func<int, bool> resourceExists)
    {
        if (vm == null)
            throw new ArgumentNullException(nameof(vm));
        if (resourceExists == null)
            throw new ArgumentNullException(nameof(resourceExists));

        var result = new ReplaySceneCatalog();
        for (var category = FirstCategory; category < CategoryLimit; category++)
        {
            var metadataIndex = checked(CategoryMetadataBase + (uint)(category * CategoryMetadataStride));
            if (vm.TryGetGlobalInteger(metadataIndex, out var metadataId) && metadataId != 0)
                result._navigableCategories.Add(category);
        }
        for (var category = FirstCategory; category < CategoryLimit; category++)
        for (var slot = FirstSlot; slot < SlotLimit; slot++)
        {
            var index = checked(TableBase + (uint)(category * CategoryStride + slot));
            if (!vm.TryGetGlobalInteger(index, out var sceneId) || sceneId == 0)
                continue;
            result.PopulatedCellCount++;
            var available = resourceExists(sceneId);
            var entry = new ReplaySceneEntry(category, slot, sceneId, available);
            result._populatedEntries.Add(entry);
            if (available)
                result._selectableEntries.Add(entry);
        }
        return result;
    }
}
}
