#nullable enable
using System;

namespace Kamidori.Runtime
{
// RGB24 movie samples are copied into the existing surface, without scaling.
// Both buffers here use top-down RGBA; the decoder replaces native bottom-up BGR.
// Evidence: SYS4433 00468230, bounds from 004695B0 and 0046B020.
// Masked samples, RGB32 alpha and A4R4G4B4 surfaces require separate contracts.
public static class Sys4MovieSurfaceCopy
{
    public static void CopyRgb24(byte[] sourceRgba, int sourceWidth, int sourceHeight,
        byte[] destinationRgba, int destinationWidth, int destinationHeight,
        int left, int top, int right, int bottom)
    {
        RequireBuffer(sourceRgba, sourceWidth, sourceHeight, nameof(sourceRgba));
        RequireBuffer(destinationRgba, destinationWidth, destinationHeight, nameof(destinationRgba));
        if (ReferenceEquals(sourceRgba, destinationRgba))
            throw new ArgumentException("Movie source and destination must be distinct.");
        // Native bounds intersect the destination's retained rectangle and sample size.
        // Validate the caller's rectangle against the owned destination allocation.
        if (right > destinationWidth || bottom > destinationHeight)
            throw new ArgumentOutOfRangeException(nameof(right), "Rectangle exceeds destination allocation.");
        var startX = Math.Max(0, left);
        var startY = Math.Max(0, top);
        var endX = Math.Min(sourceWidth, right);
        var endY = Math.Min(sourceHeight, bottom);
        if (endX <= startX || endY <= startY) return;
        for (var y = startY; y < endY; y++)
        {
            var source = checked((y * sourceWidth + startX) * 4);
            var destination = checked((y * destinationWidth + startX) * 4);
            for (var x = startX; x < endX; x++, source += 4, destination += 4)
            {
                destinationRgba[destination] = sourceRgba[source];
                destinationRgba[destination + 1] = sourceRgba[source + 1];
                destinationRgba[destination + 2] = sourceRgba[source + 2];
                destinationRgba[destination + 3] = 255;
            }
        }
    }
    private static void RequireBuffer(byte[] buffer, int width, int height, string name)
    {
        if (buffer == null) throw new ArgumentNullException(name);
        if (width <= 0 || height <= 0 || buffer.Length != checked(width * height * 4))
            throw new ArgumentException("RGBA buffer must match positive surface dimensions.", name);
    }
}
}
