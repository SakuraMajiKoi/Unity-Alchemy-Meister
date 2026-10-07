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
            "Kamidori data not found. Populate 'Ported Game/Original Game' or pass --game-data <directory>.");
    }

    public static LegacyGameVfs CreateVfs()
    {
        var contentRoot = ResolveContentRoot();
        return new LegacyGameVfs(
            ResolveGameDataDirectory(),
            ArgumentValue("--mods") ?? Path.Combine(contentRoot, "Mods"),
            ArgumentValue("--remaster") ?? Path.Combine(contentRoot, "Remaster"));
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

        yield return Path.Combine(ResolveContentRoot(), "Original Game");
        yield return Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "Original Game"));
    }

    public static string ResolveContentRoot() => Application.dataPath.EndsWith("_Data", StringComparison.OrdinalIgnoreCase)
        ? Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".."))
        : Path.GetFullPath(Path.Combine(Application.dataPath, ".."));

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
