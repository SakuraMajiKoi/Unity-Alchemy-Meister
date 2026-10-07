using System.Buffers.Binary;
using System.Text;

if (args.Length is < 2 or > 4)
{
    Console.Error.WriteLine("Usage: LegacyProbe <game-dir> <name-filter> [output-dir] [index-file-name]");
    return 2;
}

var gameDir = Path.GetFullPath(args[0]);
var filter = args[1];
var outputDir = args.Length > 2 && args[2] != "-" ? Path.GetFullPath(args[2]) : null;
var indexName = args.Length == 4 ? args[3] : "SYS4INI.BIN";
if (Path.GetFileName(indexName) != indexName)
    throw new ArgumentException("Index file must be a name in the game directory.");
var indexPath = Path.Combine(gameDir, indexName);
var index = Sys4Index.Read(File.ReadAllBytes(indexPath));
var requestedOrdinal = -1;
var numericFilter = filter.StartsWith("#", StringComparison.Ordinal) &&
    int.TryParse(filter.AsSpan(filter.StartsWith("#0x", StringComparison.OrdinalIgnoreCase) ? 3 : 1),
        filter.StartsWith("#0x", StringComparison.OrdinalIgnoreCase)
            ? System.Globalization.NumberStyles.HexNumber
            : System.Globalization.NumberStyles.Integer,
        System.Globalization.CultureInfo.InvariantCulture, out requestedOrdinal);
var matches = index.Entries
    .Select((entry, ordinal) => (entry, ordinal))
    .Where(item => numericFilter
        ? item.ordinal == requestedOrdinal
        : item.entry.Name.Contains(filter, StringComparison.OrdinalIgnoreCase))
    .OrderBy(item => numericFilter ? item.ordinal.ToString("D8") : item.entry.Name, StringComparer.OrdinalIgnoreCase)
    .ToArray();

foreach (var (entry, ordinal) in matches)
{
    Console.WriteLine($"0x{ordinal:X}\t{entry.Name}\t{index.Archives[entry.ArchiveIndex]}\t0x{entry.Offset:X}\t{entry.Length}");
    if (outputDir is null)
        continue;

    Directory.CreateDirectory(outputDir);
    var archivePath = Path.Combine(gameDir, index.Archives[entry.ArchiveIndex]);
    using var archive = File.OpenRead(archivePath);
    archive.Position = entry.Offset;
    var bytes = new byte[entry.Length];
    archive.ReadExactly(bytes);
    File.WriteAllBytes(Path.Combine(outputDir, Path.GetFileName(entry.Name)), bytes);
}

Console.Error.WriteLine($"Matched {matches.Length} of {index.Entries.Count} entries across {index.Archives.Count} archives.");
return matches.Length > 0 ? 0 : 1;

internal sealed record Sys4Entry(string Name, int ArchiveIndex, long Offset, int Length);

internal sealed record Sys4Index(IReadOnlyList<string> Archives, IReadOnlyList<Sys4Entry> Entries)
{
    public static Sys4Index Read(byte[] data)
    {
        if (data.Length < 16 || Encoding.ASCII.GetString(data, 0, 4) is not ("S4IC" or "S4AC"))
            throw new InvalidDataException("Only compressed SYS4 S4IC/S4AC indexes are supported.");

        var triple = FindCompressionTriple(data);
        var expandedLength = checked((int)ReadU32(data, triple));
        var compressedLength = checked((int)ReadU32(data, triple + 8));
        var blob = Lzss.Decompress(data.AsSpan(triple + 12, compressedLength), expandedLength);
        return ParseBlob(blob);
    }

    private static int FindCompressionTriple(byte[] data)
    {
        for (var offset = 8; offset + 12 <= data.Length && offset < 0x400; offset += 4)
        {
            var a = ReadU32(data, offset);
            var b = ReadU32(data, offset + 4);
            var c = ReadU32(data, offset + 8);
            var remaining = data.Length - offset - 12;
            if (a == b && a is > 0 and < 0x10000000 && c > 0 && c <= remaining && remaining - c < 0x40)
                return offset;
        }

        throw new InvalidDataException("SYS4 compression header not found.");
    }

    private static Sys4Index ParseBlob(byte[] blob)
    {
        var archiveCount = checked((int)ReadU32(blob, 0));
        if (archiveCount is < 1 or > 256)
            throw new InvalidDataException($"Invalid archive count: {archiveCount}");

        var archives = new List<string>(archiveCount);
        for (var i = 0; i < archiveCount; i++)
            archives.Add(ReadAsciiCompatibleName(blob.AsSpan(4 + i * 0x100, 0x100)));

        var entryCountOffset = 4 + archiveCount * 0x100;
        var entryCount = checked((int)ReadU32(blob, entryCountOffset));
        var entries = new List<Sys4Entry>(entryCount);
        var cursor = entryCountOffset + 4;
        for (var i = 0; i < entryCount; i++, cursor += 0x50)
        {
            if (cursor + 0x50 > blob.Length)
                throw new InvalidDataException($"Truncated entry table at {i}/{entryCount}.");
            var name = ReadAsciiCompatibleName(blob.AsSpan(cursor, 0x40));
            var archiveIndex = checked((int)ReadU32(blob, cursor + 0x40));
            var offset = ReadU32(blob, cursor + 0x48);
            var length = checked((int)ReadU32(blob, cursor + 0x4C));
            if (archiveIndex < 0 || archiveIndex >= archives.Count)
                throw new InvalidDataException($"Invalid archive index {archiveIndex} for {name}.");
            entries.Add(new Sys4Entry(name, archiveIndex, offset, length));
        }

        return new Sys4Index(archives, entries);
    }

    private static uint ReadU32(ReadOnlySpan<byte> data, int offset) =>
        BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset, 4));

    private static string ReadAsciiCompatibleName(ReadOnlySpan<byte> bytes)
    {
        var end = bytes.IndexOf((byte)0);
        if (end >= 0)
            bytes = bytes[..end];
        return Encoding.Latin1.GetString(bytes);
    }
}

internal static class Lzss
{
    public static byte[] Decompress(ReadOnlySpan<byte> input, int expectedLength)
    {
        const int windowSize = 4096;
        const int maxMatch = 18;
        var output = new byte[expectedLength];
        var window = new byte[windowSize];
        var windowCursor = windowSize - maxMatch;
        var inputCursor = 0;
        var outputCursor = 0;
        uint flags = 0;

        while (inputCursor < input.Length && outputCursor < output.Length)
        {
            flags >>= 1;
            if ((flags & 0x100) == 0)
                flags = (uint)(input[inputCursor++] | 0xFF00);

            if ((flags & 1) != 0)
            {
                var value = input[inputCursor++];
                output[outputCursor++] = value;
                window[windowCursor] = value;
                windowCursor = (windowCursor + 1) % windowSize;
                continue;
            }

            if (inputCursor + 1 >= input.Length)
                break;
            var first = input[inputCursor++];
            var second = input[inputCursor++];
            var position = first | ((second & 0xF0) << 4);
            var length = (second & 0x0F) + 3;
            for (var i = 0; i < length && outputCursor < output.Length; i++)
            {
                var value = window[(position + i) % windowSize];
                output[outputCursor++] = value;
                window[windowCursor] = value;
                windowCursor = (windowCursor + 1) % windowSize;
            }
        }

        if (outputCursor != output.Length)
            throw new InvalidDataException($"LZSS output short: {outputCursor}/{output.Length}.");
        return output;
    }
}
