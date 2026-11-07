using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Vfs;

internal static class Arena686Audit
{
    internal static void Run(string root, string output)
    {
        var vfs = new LegacyGameVfs(Path.Combine(root, "Ported Game/Original Game"), Path.Combine(root, "Ported Game/Mods"), Path.Combine(root, "Ported Game/Remaster"));
        var settings = vfs.ReadAllBytes("SYS4INI.BIN");
        var requested = Sys4IndexReader.ReadStartupInteger(settings, "display:PixelShader");
        File.WriteAllText(Path.Combine(output, "shader-request.json"), JsonSerializer.Serialize(new {
            status = requested.HasValue ? "PRESENT" : "ABSENT_REQUIRES_NATIVE_MISS_CONTRACT",
            settingsSha256 = Convert.ToHexString(SHA256.HashData(settings)).ToLowerInvariant(),
            requestedPixelShader = requested,
            nativeCaller = "004067BB..004067D0: key574CBC -> configuration vtable+4 -> EAX pushed as 481D70 second argument",
            scope = "One numeric effective startup setting only; no unrelated settings/text, original execution or inferred missing-key default"
        }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine("Arena686 startup shader request: " + (requested?.ToString() ?? "absent"));
    }
}
