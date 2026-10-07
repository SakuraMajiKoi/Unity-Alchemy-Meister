using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{

public readonly struct BgmRoomSourceEntry
{
    public int Index { get; }
    public int AvailabilityResourceId { get; }
    public int TrackId { get; }
    public bool AvailabilityResourceExists { get; }

    public BgmRoomSourceEntry(int index, int availabilityResourceId, int trackId,
        bool availabilityResourceExists)
    {
        Index = index;
        AvailabilityResourceId = availabilityResourceId;
        TrackId = trackId;
        AvailabilityResourceExists = availabilityResourceExists;
    }
}

// Structural MMODE.BIN catalog. The script authors forty resource/track pairs,
// applies opcode 0x19D plus its persisted availability state, then compacts the
// selectable track IDs into globals 0x136F53.. using count 0x136F52.
public sealed class BgmRoomCatalog
{
    public const uint AvailabilityResourceBase = 0x136EEC;
    public const uint TrackIdBase = 0x136F1E;
    public const uint SelectableCountIndex = 0x136F52;
    public const uint SelectableTrackBase = 0x136F53;
    public const int SourceEntryCount = 0x28;

    private readonly List<BgmRoomSourceEntry> _sourceEntries = new();
    private readonly List<int> _selectableTrackIds = new();

    public IReadOnlyList<BgmRoomSourceEntry> SourceEntries => _sourceEntries;
    public IReadOnlyList<int> SelectableTrackIds => _selectableTrackIds;

    public static BgmRoomCatalog Read(Sys4Vm vm, Func<int, bool> resourceExists)
    {
        if (vm == null)
            throw new ArgumentNullException(nameof(vm));
        if (resourceExists == null)
            throw new ArgumentNullException(nameof(resourceExists));

        var result = new BgmRoomCatalog();
        var authoredTracks = new HashSet<int>();
        for (var index = 0; index < SourceEntryCount; index++)
        {
            vm.TryGetGlobalInteger(AvailabilityResourceBase + (uint)index, out var resourceId);
            vm.TryGetGlobalInteger(TrackIdBase + (uint)index, out var trackId);
            result._sourceEntries.Add(new BgmRoomSourceEntry(index, resourceId, trackId,
                resourceId != 0 && resourceExists(resourceId)));
            if (trackId != 0)
                authoredTracks.Add(trackId);
        }

        vm.TryGetGlobalInteger(SelectableCountIndex, out var selectableCount);
        if (selectableCount < 0 || selectableCount > SourceEntryCount)
            throw new InvalidOperationException($"MMODE selectable count is outside 0..{SourceEntryCount}: {selectableCount}");
        for (var index = 0; index < selectableCount; index++)
        {
            vm.TryGetGlobalInteger(SelectableTrackBase + (uint)index, out var trackId);
            if (trackId == 0 || !authoredTracks.Contains(trackId))
                throw new InvalidOperationException($"MMODE compact track {index} is not in authored source table: 0x{trackId:X}");
            result._selectableTrackIds.Add(trackId);
        }
        return result;
    }
}
}
