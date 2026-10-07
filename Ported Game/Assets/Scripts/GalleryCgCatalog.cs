using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{

public readonly struct GalleryCgEntry
{
    public int Row { get; }
    public int Category { get; }
    public int Position { get; }
    public int ResourceId { get; }
    public bool ResourceAvailable { get; }

    public GalleryCgEntry(int row, int category, int position, int resourceId, bool resourceAvailable)
    {
        Row = row;
        Category = category;
        Position = position;
        ResourceId = resourceId;
        ResourceAvailable = resourceAvailable;
    }
}

// Structural CGMODE.BIN catalog only. No resource is resolved or decoded here.
// CGINIT.BIN authors the three parallel layout arrays. Rows [1,3000) require
// a nonzero subindex. The first row for each
// (category, page * 100 + subindex) owns that cell; opcode 0x19D then decides
// whether CGMODE permits confirmation of its opaque resource ID.
public sealed class GalleryCgCatalog
{
    public const uint ResourceTableBase = 0xFEC76;
    public const uint CategoryTableBase = 0x1003E6;
    public const uint PageTableBase = 0x100F9E;
    public const uint SubindexTableBase = 0x101B56;
    public const int FirstRow = 1;
    public const int RowLimit = 0xBB8;
    public const int PositionStride = 0x64;

    private readonly List<GalleryCgEntry> _entries = new();
    private readonly List<GalleryCgEntry> _selectableEntries = new();

    public int EligibleRowCount { get; private set; }
    public IReadOnlyList<GalleryCgEntry> Entries => _entries;
    public IReadOnlyList<GalleryCgEntry> SelectableEntries => _selectableEntries;

    public static GalleryCgCatalog Read(Sys4Vm vm, Func<int, bool> resourceExists)
    {
        if (vm == null)
            throw new ArgumentNullException(nameof(vm));
        if (resourceExists == null)
            throw new ArgumentNullException(nameof(resourceExists));

        var result = new GalleryCgCatalog();
        var occupied = new HashSet<(int Category, int Position)>();
        for (var row = FirstRow; row < RowLimit; row++)
        {
            if (!vm.TryGetGlobalInteger(SubindexTableBase + (uint)row, out var subindex) || subindex == 0)
                continue;
            result.EligibleRowCount++;
            vm.TryGetGlobalInteger(CategoryTableBase + (uint)row, out var category);
            vm.TryGetGlobalInteger(PageTableBase + (uint)row, out var page);
            var position = unchecked(page * PositionStride + subindex);
            if (!occupied.Add((category, position)))
                continue;
            vm.TryGetGlobalInteger(ResourceTableBase + (uint)(row * 2), out var resourceId);
            var available = resourceExists(resourceId);
            var entry = new GalleryCgEntry(row, category, position, resourceId, available);
            result._entries.Add(entry);
            if (available)
                result._selectableEntries.Add(entry);
        }
        return result;
    }
}
}
