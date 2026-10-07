using System;
using System.Buffers.Binary;
using UnityEngine;

namespace Kamidori.Legacy
{

public static class BmpDecoder
{
    public static Texture2D Decode(byte[] data, string name)
    {
        if (data.Length < 54 || data[0] != (byte)'B' || data[1] != (byte)'M')
            throw new ArgumentException($"{name}: expected Windows BMP data.");

        var pixelOffset = ReadInt32(data, 10);
        var dibSize = ReadInt32(data, 14);
        var width = ReadInt32(data, 18);
        var rawHeight = ReadInt32(data, 22);
        var planes = ReadInt16(data, 26);
        var bitsPerPixel = ReadInt16(data, 28);
        var compression = ReadInt32(data, 30);
        if (dibSize < 40 || width <= 0 || rawHeight == 0 || planes != 1 || compression != 0 ||
            bitsPerPixel is not (24 or 32))
            throw new NotSupportedException(
                $"{name}: unsupported BMP {width}x{rawHeight}, {bitsPerPixel}bpp, compression {compression}.");

        var height = Math.Abs(rawHeight);
        var topDown = rawHeight < 0;
        var bytesPerPixel = bitsPerPixel / 8;
        var stride = checked((width * bytesPerPixel + 3) & ~3);
        if (pixelOffset < 0 || checked(pixelOffset + stride * height) > data.Length)
            throw new ArgumentException($"{name}: truncated BMP pixel data.");

        var pixels = new Color32[checked(width * height)];
        for (var fileRow = 0; fileRow < height; fileRow++)
        {
            var unityY = topDown ? height - fileRow - 1 : fileRow;
            var source = pixelOffset + fileRow * stride;
            var destination = unityY * width;
            for (var x = 0; x < width; x++)
            {
                var p = source + x * bytesPerPixel;
                var alpha = bytesPerPixel == 4 ? data[p + 3] : (byte)255;
                pixels[destination + x] = new Color32(data[p + 2], data[p + 1], data[p], alpha);
            }
        }

        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false, false)
        {
            name = name,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        texture.SetPixels32(pixels);
        // Keep pixels readable for deterministic headless visual snapshots.
        texture.Apply(false, false);
        return texture;
    }

    private static int ReadInt32(ReadOnlySpan<byte> data, int offset) =>
        BinaryPrimitives.ReadInt32LittleEndian(data.Slice(offset, 4));

    private static short ReadInt16(ReadOnlySpan<byte> data, int offset) =>
        BinaryPrimitives.ReadInt16LittleEndian(data.Slice(offset, 2));
}
}
