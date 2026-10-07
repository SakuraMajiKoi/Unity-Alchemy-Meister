using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Vfs;

internal static class MediaCacheContractTests
{
    internal static void Run(string output)
    {
        var owned = Path.GetFullPath(Path.Combine(output, "media-cache-" + Guid.NewGuid().ToString("N")));
        Directory.CreateDirectory(owned);
        var cases = 0;
        void Check(bool value) { if (!value) throw new InvalidOperationException("Media cache contract failed."); cases++; }
        try
        {
            // Synthetic archive framing: only the requested slice is materialized.
            var source = Path.Combine(owned, "synthetic.archive");
            byte[] original = { 10, 20, 30, 40, 50, 60 };
            File.WriteAllBytes(source, original);
            var entry = new VfsEntry("SYNTHETIC.MPG", VfsSourceKind.OriginalArchive, source, 2, 3);
            var cache = Path.Combine(owned, "cache");
            var path = VfsMediaCache.Materialize(entry, cache);
            Check(File.ReadAllBytes(path).SequenceEqual(new byte[] { 30, 40, 50 }));
            // Fresh Windows rename must succeed after closing FileShare.None output.
            Check(File.Exists(path) && Directory.GetFiles(cache).Length == 1);
            Check(VfsMediaCache.Materialize(entry, cache) == path);
            Check(File.ReadAllBytes(source).SequenceEqual(original));
            var expected = Convert.ToHexString(SHA256.HashData(new byte[] { 30, 40, 50 }));
            Check(Path.GetFileName(path).Contains(expected));
            File.WriteAllBytes(path, new byte[] { 1 });
            var rejected = false;
            try { VfsMediaCache.Materialize(entry, cache); }
            catch (InvalidDataException) { rejected = true; }
            Check(rejected);
        }
        finally
        {
            // Sole target is the absolute GUID directory created by this test.
            Directory.Delete(owned, true);
        }
        File.WriteAllText(Path.Combine(output, "media-cache-contracts.json"),
            JsonSerializer.Serialize(new { status = "PASS", cases }));
    }
}
