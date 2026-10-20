#nullable enable
using System;

namespace Kamidori.Scripting
{
internal enum Sys4NativePcmPrecision { Single24, Double53, Extended64 }

//0046DB18..DCAB /00557C30: caller-owned nearest x87 precision,32767 scale,
// truncate then signed16 clip. Does not infer decoder or thread FPU state.
internal static class Sys4NativePcmQuantization
{
    // Diagnostic accounting (Stopwatch ticks spent in Convert); measurement only (535).
    internal static long ConvertTicks;
    internal static int Integral(float sample, Sys4NativePcmPrecision precision)
    {
        // A float's24 significant bits times integer32767 has at most39 bits;
        // double53 and x87 extended64 therefore retain the same exact product.
        double product = (double)sample * 32767.0;
        switch (precision)
        {
            case Sys4NativePcmPrecision.Single24: product = (float)product; break;
            case Sys4NativePcmPrecision.Double53:
            case Sys4NativePcmPrecision.Extended64: break;
            default: throw new NotSupportedException("Uncaptured native PCM precision.");
        }
        if (double.IsNaN(product) || product < int.MinValue || product >= 2147483648.0)
            throw new NotSupportedException("PCM conversion requires proved finite signed32 domain.");
        return (int)product;
    }

    internal static int Convert(float[][] channels, int availableFrames,
        Sys4NativePcmPrecision precision, byte[] destination, out bool clipped)
    {
        var began = System.Diagnostics.Stopwatch.GetTimestamp();
        try { return ConvertCore(channels, availableFrames, precision, destination, out clipped); }
        finally { System.Threading.Interlocked.Add(ref ConvertTicks, System.Diagnostics.Stopwatch.GetTimestamp() - began); }
    }
    private static int ConvertCore(float[][] channels, int availableFrames,
        Sys4NativePcmPrecision precision, byte[] destination, out bool clipped)
    {
        Integral(0, precision); // Empty buffers still require a known profile.
        if (channels == null || channels.Length == 0 || channels.Length > 4096 || availableFrames < 0)
            throw new NotSupportedException("Uncaptured native PCM channel/frame allocation.");
        int frames = Math.Min(availableFrames, 4096 / channels.Length);
        int bytes = frames * channels.Length * 2;
        if (destination == null || destination.Length < bytes)
            throw new ArgumentException("PCM output allocation is incomplete.", nameof(destination));
        // Validate the whole explicit capability before mutating output.
        foreach (var samples in channels)
        {
            if (samples == null || samples.Length < frames)
                throw new NotSupportedException("Uncaptured native PCM sample allocation.");
            for (int frame = 0; frame < frames; frame++) Integral(samples[frame], precision);
        }
        clipped = false;
        for (int channel = 0; channel < channels.Length; channel++)
            for (int frame = 0; frame < frames; frame++)
            {
                int value = Integral(channels[channel][frame], precision);
                if (value > 32767) { value = 32767; clipped = true; }
                else if (value < -32768) { value = -32768; clipped = true; }
                int offset = (frame * channels.Length + channel) * 2;
                destination[offset] = unchecked((byte)value);
                destination[offset + 1] = unchecked((byte)(value >> 8));
            }
        return bytes;
    }
}
}
