#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using Kamidori.Vfs;
using UnityEngine;

namespace Kamidori.Legacy
{

public static class TitleAssetResolver
{
    public const string BackgroundLogicalId = "SO005.AGF";
    public const string SpriteSheetLogicalId = "SO004.AGF";

    public static string ResolveGameDataDirectory()
    {
        foreach (var candidate in CandidateDirectories())
        {
            if (File.Exists(Path.Combine(candidate, "SYS4INI.BIN")))
                return candidate;
        }

        throw new DirectoryNotFoundException(
            "Kamidori data not found. Populate 'Ported Game/Original Game/Kamidori' or pass --game-data <directory>.");
    }

    public static LegacyGameVfs CreateVfs()
    {
        var contentRoot = ResolveContentRoot();
        var remaster = ArgumentValue("--remaster") ?? Path.Combine(contentRoot, "Remaster");
        // An explicit --mods keeps the historical flat mods root; otherwise Ported Game/config.ini selects the Append, Patch
        // and Mods layers that load (PortLayerConfiguration).
        var flatMods = ArgumentValue("--mods");
        var gameData = ResolveGameDataDirectory();
        if (flatMods != null)
            return new LegacyGameVfs(gameData, flatMods, remaster);
        var configuration = PortLayerConfiguration.Load(contentRoot);
        return new LegacyGameVfs(gameData, configuration.ActiveLayers(contentRoot, gameData), remaster);
    }

    public static Texture2D LoadBmp(IReadOnlyVfs vfs, string logicalId) =>
        BmpDecoder.Decode(vfs.ReadAllBytes(logicalId), logicalId);

    public static Texture2D LoadLegacyImage(IReadOnlyVfs vfs, int sourceId)
    {
        var entry = vfs.ResolveNumeric(sourceId);
        return AgfDecoder.Decode(entry.ReadAllBytes(), entry.LogicalId);
    }

    private static IEnumerable<string> CandidateDirectories()
    {
        var args = Environment.GetCommandLineArgs();
        for (var i = 0; i + 1 < args.Length; i++)
            if (string.Equals(args[i], "--game-data", StringComparison.OrdinalIgnoreCase))
                yield return Path.GetFullPath(args[i + 1]);

        var environmentPath = Environment.GetEnvironmentVariable("KAMIDORI_GAME_DATA");
        if (!string.IsNullOrWhiteSpace(environmentPath))
            yield return Path.GetFullPath(environmentPath);

        // One subfolder per game inside Original Game; this port loads Original Game/Kamidori.
        yield return PortLayerConfiguration.GameDataDirectory(ResolveContentRoot());
        yield return PortLayerConfiguration.GameDataDirectory(Path.GetFullPath(Environment.CurrentDirectory));
    }

    public static string ResolveContentRoot() =>
        Kamidori.Runtime.WorkspaceContentRoot.Resolve(Application.dataPath,File.Exists);

    public static string ResolveWorkspaceSaveDirectory() =>
        Path.Combine(ResolveContentRoot(), "Saves");

    private static string? ArgumentValue(string name)
    {
        var args = Environment.GetCommandLineArgs();
        for (var i = 0; i + 1 < args.Length; i++)
            if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                return Path.GetFullPath(args[i + 1]);
        return null;
    }
}
}
