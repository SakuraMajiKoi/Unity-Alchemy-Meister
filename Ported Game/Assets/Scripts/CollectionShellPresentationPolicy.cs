using System;

namespace Kamidori.Scripting
{

// Layer ownership comes directly from CGMODE.BIN labels 0x373C/0x73B0/0x4574 and
// HMODE.BIN label 0x50D4. Chrome/category layers remain script-authored;
// entry thumbnails and Gallery's full-size display are opaque black.
public static class CollectionShellPresentationPolicy
{
    public const int EntryLayerBase = 0x992;
    // CGMODE operands are hexadecimal: local 0x282 is 0x10 on every full page.
    public const int GalleryEntryLayerCount = 0x10;
    public const int ReplayEntryLayerCount = 8;
    public const int GalleryFullDisplayLayer = 0x15F90;

    public static bool IsCollectionShell(string? scriptName) =>
        string.Equals(scriptName, "CGMODE.BIN", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(scriptName, "HMODE.BIN", StringComparison.OrdinalIgnoreCase);

    public static bool MustBlacken(string? scriptName, Sys4LayerRecord layer)
    {
        if (string.Equals(scriptName, "CGMODE.BIN", StringComparison.OrdinalIgnoreCase))
            return layer.LayerId == GalleryFullDisplayLayer ||
                   layer.LayerId >= EntryLayerBase &&
                   layer.LayerId < EntryLayerBase + GalleryEntryLayerCount;
        if (string.Equals(scriptName, "HMODE.BIN", StringComparison.OrdinalIgnoreCase))
            return layer.LayerId >= EntryLayerBase &&
                   layer.LayerId < EntryLayerBase + ReplayEntryLayerCount;
        return false;
    }
}
}
