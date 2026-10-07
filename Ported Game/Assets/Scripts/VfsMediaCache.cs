#nullable enable
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Kamidori.Vfs;

namespace Kamidori.Runtime
{

public static class VfsMediaCache
{
    public static string Materialize(VfsEntry entry, string cacheDirectory)
    {
        if (entry == null)
            throw new ArgumentNullException(nameof(entry));
        Directory.CreateDirectory(cacheDirectory);

        var extension = Path.GetExtension(entry.LogicalId);
        var safeName = SafeFileName(Path.GetFileNameWithoutExtension(entry.LogicalId));
        byte[] digest;
        using (var source = new FileStream(entry.SourcePath, FileMode.Open, FileAccess.Read, FileShare.Read))
        using (var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256))
        {
            source.Position = entry.Offset;
            var remaining = entry.Length;
            var buffer = new byte[1024 * 1024];
            while (remaining > 0)
            {
                var read = source.Read(buffer, 0, Math.Min(buffer.Length, remaining));
                if (read == 0)
                    throw new EndOfStreamException($"Short VFS media read for {entry.LogicalId}.");
                hash.AppendData(buffer, 0, read);
                remaining -= read;
            }
            digest = hash.GetHashAndReset();
        }

        var hashText = BitConverter.ToString(digest).Replace("-", string.Empty);
        var finalPath = Path.Combine(cacheDirectory, $"{safeName}-{hashText}{extension.ToLowerInvariant()}");
        if (File.Exists(finalPath))
        {
            if (new FileInfo(finalPath).Length != entry.Length)
                throw new InvalidDataException($"Media cache hash collision for {entry.LogicalId}.");
            return finalPath;
        }

        var temporaryPath = Path.Combine(cacheDirectory,
            $".{safeName}-{entry.Offset:X}-{entry.Length}-{Guid.NewGuid():N}.partial");
        try
        {
            using (var source = new FileStream(entry.SourcePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var destination = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write,
                FileShare.None, 1024 * 1024, FileOptions.SequentialScan))
            {
                source.Position = entry.Offset;
                var remaining = entry.Length;
                var buffer = new byte[1024 * 1024];
                while (remaining > 0)
                {
                    var read = source.Read(buffer, 0, Math.Min(buffer.Length, remaining));
                    if (read == 0)
                        throw new EndOfStreamException($"Short VFS media copy for {entry.LogicalId}.");
                    destination.Write(buffer, 0, read);
                    remaining -= read;
                }
                destination.Flush(true);
            }
            // Windows cannot rename our FileShare.None output while it is open.
            File.Move(temporaryPath, finalPath);
        }
        catch
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
            throw;
        }
        return finalPath;
    }

    private static string SafeFileName(string value)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var builder = new StringBuilder(value.Length);
        foreach (var character in value)
            builder.Append(Array.IndexOf(invalid, character) >= 0 ? '_' : character);
        return builder.Length == 0 ? "media" : builder.ToString();
    }
}
}
