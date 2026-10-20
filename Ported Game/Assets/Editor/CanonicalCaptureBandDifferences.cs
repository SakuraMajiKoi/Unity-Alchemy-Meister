using System;

namespace Kamidori.Editor
{
    // Presentation diagnostics only. Row prefix sums preserve the former
    // per-pixel rectangle sums while avoiding rectangle tests per changed pixel.
    internal static class CanonicalCaptureBandDifferences
    {
        internal readonly struct Band
        {
            internal readonly int X0, Y0, X1, Y1;
            internal Band(int x0, int y0, int x1, int y1) { X0 = x0; Y0 = y0; X1 = x1; Y1 = y1; }
        }

        internal static void SumRgbAbsolute(byte[] current, byte[] previous, int width, int height, Band[] bands, long[] rowPrefix, long[] totals)
        {
            if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            var bytes = checked(width * height * 4);
            if (current.Length != bytes || previous.Length != bytes || rowPrefix.Length != width + 1 || totals.Length != bands.Length)
                throw new ArgumentException("Capture buffer dimensions differ");
            foreach (var band in bands)
                if (band.X0 < 0 || band.Y0 < 0 || band.X0 >= band.X1 || band.Y0 >= band.Y1 || band.X1 > width || band.Y1 > height)
                    throw new ArgumentException("Capture band outside image");
            Array.Clear(totals, 0, totals.Length);
            for (var y = 0; y < height; y++)
            {
                rowPrefix[0] = 0;
                var row = y * width * 4;
                for (var x = 0; x < width; x++)
                {
                    var at = row + x * 4;
                    var difference = Math.Abs(current[at] - previous[at]) + Math.Abs(current[at + 1] - previous[at + 1]) + Math.Abs(current[at + 2] - previous[at + 2]);
                    rowPrefix[x + 1] = rowPrefix[x] + difference;
                }
                for (var b = 0; b < bands.Length; b++)
                    if (y >= bands[b].Y0 && y < bands[b].Y1) totals[b] += rowPrefix[bands[b].X1] - rowPrefix[bands[b].X0];
            }
        }
    }
}
