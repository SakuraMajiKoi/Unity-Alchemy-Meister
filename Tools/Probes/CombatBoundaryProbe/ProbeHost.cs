// Headless substitutes for font enumeration and save-directory discovery only.
namespace UnityEngine
{
    public static class Font
    {
        // Numeric probe does not claim font or rendered parity. VM requests stay recorded.
        public static string[] GetOSInstalledFontNames() => System.Array.Empty<string>();
    }
}
namespace Kamidori.Legacy
{
    public static class TitleAssetResolver
    {
        public static string WorkspaceRoot { get; set; } = "";
        public static string ResolveWorkspaceSaveDirectory() =>
            System.IO.Path.Combine(WorkspaceRoot, "Ported Game", "Saves");
    }
}
