#nullable enable
using System;
using System.Buffers.Binary;
using System.IO;
using Kamidori.Vfs;

namespace Kamidori.Legacy
{

public readonly struct LegacyImageDimensions
{
    public int Width { get; }
    public int Height { get; }

    public LegacyImageDimensions(int width, int height)
    {
        Width = width;
        Height = height;
    }
}

// Pure, read-only header probe used by VM texture state. No Unity texture allocation.
public static class LegacyImageMetadata
{
    public static bool TryRead(ReadOnlySpan<byte> data, out LegacyImageDimensions dimensions)
    {
        dimensions = default;
        if (data.Length >= 26 && data[0] == (byte)'B' && data[1] == (byte)'M')
        {
            var width = ReadInt32(data, 18);
            var rawHeight = ReadInt32(data, 22);
            if (width <= 0 || rawHeight == 0 || rawHeight == int.MinValue)
                return false;
            dimensions = new LegacyImageDimensions(width, Math.Abs(rawHeight));
            return true;
        }

        if (!IsAcgfContainer(data) || data.Length < 24)
            return false;
        var expandedLength = ReadInt32(data, 12);
        var duplicateLength = ReadInt32(data, 16);
        var storedLength = ReadInt32(data, 20);
        if (expandedLength < 28 || expandedLength != duplicateLength || expandedLength > 0x1000000 ||
            storedLength < 0 || storedLength > data.Length - 24)
            return false;
        byte[] header;
        try
        {
            header = storedLength == expandedLength
                ? data.Slice(24, storedLength).ToArray()
                : Lzss.Decompress(data.Slice(24, storedLength), expandedLength);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or InvalidDataException)
        {
            return false;
        }
        var acgfWidth = ReadInt32(header, 20);
        var acgfHeight = ReadInt32(header, 24);
        if (acgfWidth <= 0 || acgfHeight <= 0)
            return false;
        dimensions = new LegacyImageDimensions(acgfWidth, acgfHeight);
        return true;
    }

    internal static bool IsAcgfContainer(ReadOnlySpan<byte> data)
    {
        if (data.Length < 12)
            return false;
        var tagged = data[0] == (byte)'A' && data[1] == (byte)'C' &&
                     data[2] == (byte)'G' && data[3] == (byte)'F';
        var legacyUntagged = data[0] == 0 && data[1] == 0 && data[2] == 0 && data[3] == 0;
        var type = ReadInt32(data, 4);
        return (tagged || legacyUntagged) && type is 1 or 2 && ReadInt32(data, 8) == 0;
    }

    private static int ReadInt32(ReadOnlySpan<byte> data, int offset) =>
        BinaryPrimitives.ReadInt32LittleEndian(data.Slice(offset, 4));
}

}
