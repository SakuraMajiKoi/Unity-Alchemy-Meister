#nullable enable
using System;
using System.Buffers.Binary;
using Kamidori.Vfs;
using UnityEngine;

namespace Kamidori.Legacy
{

public static class AgfDecoder
{
    public static Texture2D Decode(byte[] data, string name)
    {
        if (data.Length >= 2 && data[0] == (byte)'B' && data[1] == (byte)'M')
            return BmpDecoder.Decode(data, name);
        if (!LegacyImageMetadata.IsAcgfContainer(data))
            throw new ArgumentException($"{name}: expected ACGF or Windows BMP data.");

        var type = ReadInt32(data, 4);
        if (type is not (1 or 2))
            throw new NotSupportedException($"{name}: unsupported ACGF type {type}.");

        var cursor = 12;
        var bitmapHeader = ReadSection(data, ref cursor, name);
        var rgb = ReadSection(data, ref cursor, name);
        if (bitmapHeader.Length < 56)
            throw new ArgumentException($"{name}: truncated ACGF bitmap header.");

        var width = ReadInt32(bitmapHeader, 20);
        var rawHeight = ReadInt32(bitmapHeader, 24);
        var bitCount = ReadInt16(bitmapHeader, 30);
        var compression = ReadInt32(bitmapHeader, 32);
        var colorsUsed = ReadInt32(bitmapHeader, 48);
        if (width <= 0 || rawHeight <= 0 || bitCount is not (8 or 24) || compression != 0)
            throw new NotSupportedException(
                $"{name}: unsupported ACGF bitmap {width}x{rawHeight}, {bitCount}bpp, compression {compression}.");

        byte[]? alpha = null;
        if (type == 2)
        {
            if (cursor + 24 > data.Length || data[cursor] != (byte)'A' || data[cursor + 1] != (byte)'C' ||
                data[cursor + 2] != (byte)'I' || data[cursor + 3] != (byte)'F')
                throw new ArgumentException($"{name}: missing ACGF alpha header.");
            cursor += 24;
            alpha = ReadSection(data, ref cursor, name);
            if (alpha.Length < checked(width * rawHeight))
                throw new ArgumentException($"{name}: truncated ACGF alpha plane.");
        }

        var bytesPerPixel = bitCount / 8;
        var stride = checked((width * bytesPerPixel + 3) & ~3);
        if (rgb.Length < checked(stride * rawHeight))
            throw new ArgumentException($"{name}: truncated ACGF RGB plane.");
        var paletteCount = bitCount == 8 ? (colorsUsed == 0 ? 256 : colorsUsed) : 0;
        var paletteOffset = 56;
        if (paletteCount < 0 || bitmapHeader.Length < paletteOffset + paletteCount * 4)
            throw new ArgumentException($"{name}: truncated ACGF palette.");

        var pixels = new Color32[checked(width * rawHeight)];
        for (var y = 0; y < rawHeight; y++)
        {
            var rgbRow = y * stride;
            var alphaRow = (rawHeight - y - 1) * width;
            var outputRow = y * width;
            for (var x = 0; x < width; x++)
            {
                byte red;
                byte green;
                byte blue;
                if (bitCount == 8)
                {
                    var paletteIndex = rgb[rgbRow + x];
                    var palette = paletteOffset + paletteIndex * 4;
                    blue = bitmapHeader[palette];
                    green = bitmapHeader[palette + 1];
                    red = bitmapHeader[palette + 2];
                }
                else
                {
                    var source = rgbRow + x * 3;
                    blue = rgb[source];
                    green = rgb[source + 1];
                    red = rgb[source + 2];
                }
                pixels[outputRow + x] = new Color32(red, green, blue,
                    alpha == null ? (byte)255 : alpha[alphaRow + x]);
            }
        }

        var texture = new Texture2D(width, rawHeight, TextureFormat.RGBA32, false, false)
        {
            name = name,
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        texture.SetPixels32(pixels);
        texture.Apply(false, false);
        return texture;
    }

    private static byte[] ReadSection(byte[] data, ref int cursor, string name)
    {
        if (cursor + 12 > data.Length)
            throw new ArgumentException($"{name}: truncated ACGF section header.");
        var expandedLength = ReadInt32(data, cursor);
        var duplicateLength = ReadInt32(data, cursor + 4);
        var storedLength = ReadInt32(data, cursor + 8);
        cursor += 12;
        if (expandedLength < 0 || duplicateLength != expandedLength || storedLength < 0 ||
            cursor + storedLength > data.Length)
            throw new ArgumentException($"{name}: invalid ACGF section lengths.");
        var result = storedLength == expandedLength
            ? data.AsSpan(cursor, storedLength).ToArray()
            : Lzss.Decompress(data.AsSpan(cursor, storedLength), expandedLength);
        cursor += storedLength;
        return result;
    }

    private static int ReadInt32(ReadOnlySpan<byte> data, int offset) =>
        BinaryPrimitives.ReadInt32LittleEndian(data.Slice(offset, 4));

    private static short ReadInt16(ReadOnlySpan<byte> data, int offset) =>
        BinaryPrimitives.ReadInt16LittleEndian(data.Slice(offset, 2));
}
}
