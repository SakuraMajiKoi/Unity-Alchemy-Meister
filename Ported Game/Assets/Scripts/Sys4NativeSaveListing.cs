#nullable enable
using System;
using System.Globalization;
using System.IO;

namespace Kamidori.Scripting
{
// 663: read-only slot metadata listing for opcode 0x1A0 (handler 00428900; trusted Ghidra attempt
// Doc/Game Systems/ToolingIsolation/Attempts/be380b3a304a4df687aa3a23bffebeb5, profile ClaudeSaveListing663R2;
// Doc/Game Systems/SaveScreenListing-Claude-2026-10-20.md). Native: root from 0040B680, path "%s\SAVE%2.2d.DAT",
// CreateFileA(GENERIC_READ, share0, OPEN_EXISTING). Open failure publishes status operand 1 = 1 and leaves the
// other outputs untouched. An existing file reaches header reader 004310C0 (S4SD/S3SD 0x124-byte header), which is
// not implemented here, so it fails closed. The native root helper creates a missing directory chain; this owner
// never creates anything and refuses a missing root.
internal interface ISys4NativeSaveListing
{
    // Returns the status operand for a slot with no file; throws for anything this owner cannot list.
    int ReadSlotStatus(int slot);
}

internal sealed class Sys4NativeSaveListing : ISys4NativeSaveListing
{
    internal const int MissingFileStatus = 1;
    private readonly string root;
    internal int Queries { get; private set; }

    internal Sys4NativeSaveListing(string root)
    {
        if (string.IsNullOrEmpty(root)) throw new ArgumentException("Save listing root required.", nameof(root));
        this.root = Path.GetFullPath(root);
    }

    // "%2.2d": at least two digits, sign kept (-1 -> "-01", 200 -> "200").
    internal static string SlotFileName(int slot) => "SAVE" + slot.ToString("00", CultureInfo.InvariantCulture) + ".DAT";

    public int ReadSlotStatus(int slot)
    {
        if (!Directory.Exists(root))
            throw new NotSupportedException("Native save root helper 0040B680 would create the missing save directory; the listing never writes.");
        Queries++;
        var path = Path.Combine(root, SlotFileName(slot));
        // A directory of that name fails CreateFileA (no backup semantics) and so lists as missing.
        if (File.Exists(path))
            throw new NotSupportedException("Save slot " + slot + " exists; native header reader 004310C0 is not implemented for listing.");
        return MissingFileStatus;
    }
}
}
