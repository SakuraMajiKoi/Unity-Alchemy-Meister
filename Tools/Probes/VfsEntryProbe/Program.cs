using System.Buffers.Binary;
using System.Security.Cryptography;
using Kamidori.Legacy;
using Kamidori.Vfs;

if (args.Length is < 2 or > 3)
{
    Console.Error.WriteLine("Usage: VfsEntryProbe <game-data-root> <logical-id|0xnumeric-id|--list-init|--find|--find-size|--aai-entry> [output-file|name-fragment|WIDTHxHEIGHT|NAMESPACE:LOCAL_INDEX]");
    return 2;
}

var root = Path.GetFullPath(args[0]);
var sys4Index = Sys4IndexReader.Read(File.ReadAllBytes(Path.Combine(root, "SYS4INI.BIN")));
var vfs = new LegacyGameVfs(root, Path.Combine(root, "Mods"), Path.Combine(root, "Remaster"));
if (string.Equals(args[1], "--aai-entry", StringComparison.OrdinalIgnoreCase))
{
    if (args.Length != 3)
        throw new ArgumentException("--aai-entry requires NAMESPACE:LOCAL_INDEX in decimal.");
    var parts = args[2].Split(':');
    if (parts.Length != 2 || !int.TryParse(parts[0], out var wantedNamespace) ||
        !int.TryParse(parts[1], out var localIndex) || wantedNamespace is < 1 or > 255 || localIndex < 0)
        throw new ArgumentException("--aai-entry requires NAMESPACE:LOCAL_INDEX in decimal.");
    var matches = Directory.EnumerateFiles(root, "*.AAI", SearchOption.TopDirectoryOnly)
        .Select(path => (Path: path, Bytes: File.ReadAllBytes(path)))
        .Where(source => source.Bytes.Length >= 0x10C &&
            source.Bytes.AsSpan(0, 4).SequenceEqual("S4AC"u8) &&
            BinaryPrimitives.ReadUInt32LittleEndian(source.Bytes.AsSpan(0x108, 4)) == wantedNamespace)
        .ToArray();
    if (matches.Length != 1)
        throw new InvalidDataException($"Expected one S4AC mount for namespace {wantedNamespace}; found {matches.Length}.");
    var index = Sys4IndexReader.Read(matches[0].Bytes);
    if (localIndex >= index.Entries.Count)
        throw new ArgumentOutOfRangeException(nameof(localIndex), "AAI local index exceeds entry table.");
    var mountedEntry = index.Entries[localIndex];
    Console.WriteLine($"namespace={wantedNamespace} mount={Path.GetFileName(matches[0].Path)} local_index={localIndex} entries={index.Entries.Count} logical_id={mountedEntry.Name} archive={index.Archives[mountedEntry.ArchiveIndex]} offset={mountedEntry.Offset} length={mountedEntry.Length}");
    return 0;
}
if (string.Equals(args[1], "--find", StringComparison.OrdinalIgnoreCase))
{
    if (args.Length != 3)
    {
        Console.Error.WriteLine("--find requires a case-insensitive name fragment.");
        return 2;
    }
    for (var ordinal = 0; ordinal < sys4Index.Entries.Count; ordinal++)
    {
        var item = sys4Index.Entries[ordinal];
        if (item.Name.Contains(args[2], StringComparison.OrdinalIgnoreCase))
            Console.WriteLine($"0x{ordinal:X4} archive={item.ArchiveIndex} length={item.Length} {item.Name}");
    }
    return 0;
}
if (string.Equals(args[1], "--find-size", StringComparison.OrdinalIgnoreCase))
{
    if (args.Length != 3)
    {
        Console.Error.WriteLine("--find-size requires WIDTHxHEIGHT.");
        return 2;
    }

    var sizeParts = args[2].Split('x', 'X');
    if (sizeParts.Length != 2 || !int.TryParse(sizeParts[0], out var wantedWidth) ||
        !int.TryParse(sizeParts[1], out var wantedHeight) || wantedWidth <= 0 || wantedHeight <= 0)
    {
        Console.Error.WriteLine("--find-size requires positive integer WIDTHxHEIGHT.");
        return 2;
    }

    for (var ordinal = 0; ordinal < sys4Index.Entries.Count; ordinal++)
    {
        var item = sys4Index.Entries[ordinal];
        if (!item.Name.EndsWith(".AGF", StringComparison.OrdinalIgnoreCase) &&
            !item.Name.EndsWith(".BMP", StringComparison.OrdinalIgnoreCase))
            continue;

        try
        {
            var candidate = vfs.ResolveNumeric(ordinal);
            var candidateBytes = candidate.ReadAllBytes();
            if (LegacyImageMetadata.TryRead(candidateBytes, out var candidateDimensions) &&
                candidateDimensions.Width == wantedWidth && candidateDimensions.Height == wantedHeight)
            {
                Console.WriteLine($"0x{ordinal:X4} archive={item.ArchiveIndex} length={item.Length} {item.Name} provenance={candidate.Provenance}");
            }
        }
        catch (Exception exception) when (exception is IOException or InvalidDataException or ArgumentException or OverflowException)
        {
            Console.Error.WriteLine($"skip 0x{ordinal:X4} {item.Name}: {exception.Message}");
        }
    }
    return 0;
}
if (string.Equals(args[1], "--list-init", StringComparison.OrdinalIgnoreCase))
{
    for (var ordinal = 0; ordinal < sys4Index.Entries.Count; ordinal++)
    {
        var item = sys4Index.Entries[ordinal];
        if (item.Name.EndsWith("INIT.BIN", StringComparison.OrdinalIgnoreCase) ||
            item.Name.EndsWith("INIT2.BIN", StringComparison.OrdinalIgnoreCase))
            Console.WriteLine($"0x{ordinal:X4} archive={item.ArchiveIndex} length={item.Length} {item.Name}");
    }
    return 0;
}

var entry = args[1].StartsWith("0x", StringComparison.OrdinalIgnoreCase)
    ? vfs.ResolveNumeric(Convert.ToInt32(args[1][2..], 16))
    : vfs.Resolve(args[1]);
var bytes = entry.ReadAllBytes();
if (!args[1].StartsWith("0x", StringComparison.OrdinalIgnoreCase))
{
    for (var ordinal = 0; ordinal < sys4Index.Entries.Count; ordinal++)
    {
        if (string.Equals(sys4Index.Entries[ordinal].Name, entry.LogicalId,
                StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($"ordinal=0x{ordinal:X4}");
            break;
        }
    }
}
if (args.Length == 3)
{
    var output = Path.GetFullPath(args[2]);
    Directory.CreateDirectory(Path.GetDirectoryName(output)!);
    File.WriteAllBytes(output, bytes);
    Console.WriteLine($"output={output}");
}
Console.WriteLine($"logical_id={entry.LogicalId}");
Console.WriteLine($"provenance={entry.Provenance}");
Console.WriteLine($"length={bytes.Length}");
Console.WriteLine($"sha256={Convert.ToHexString(SHA256.HashData(bytes))}");
Console.WriteLine($"header={Convert.ToHexString(bytes.AsSpan(0, Math.Min(bytes.Length, 64)))}");
if (bytes.Length >= 24 && (bytes.AsSpan(0, 4).SequenceEqual("ACGF"u8) || bytes.AsSpan(0, 4).SequenceEqual(new byte[4])))
{
    var firstStored = BitConverter.ToInt32(bytes, 20);
    var secondHeader = checked(24 + firstStored);
    if (secondHeader + 12 <= bytes.Length)
    {
        var secondStored = BitConverter.ToInt32(bytes, secondHeader + 8);
        var afterSecond = checked(secondHeader + 12 + secondStored);
        Console.WriteLine($"acgf_sections=first_stored:{firstStored},second_header:0x{secondHeader:X},second_stored:{secondStored},after_second:0x{afterSecond:X}");
        if (afterSecond < bytes.Length)
            Console.WriteLine($"acgf_tail={Convert.ToHexString(bytes.AsSpan(afterSecond, Math.Min(64, bytes.Length - afterSecond)))}");
    }
}
Console.WriteLine(LegacyImageMetadata.TryRead(bytes, out var dimensions)
    ? $"dimensions={dimensions.Width}x{dimensions.Height}"
    : "dimensions=unsupported");
return 0;
