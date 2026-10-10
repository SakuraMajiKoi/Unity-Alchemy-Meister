#nullable enable
using System;

namespace Kamidori.Scripting
{
// 0048ACD0 attenuation tail: signed wrapped master*volume/10000; zero loads m64
// -10000.0; otherwise FILD, CRT00559C20 log (SSE2 libm path: CRT initializer
// 0055E2EA stores IsProcessorFeaturePresent(10)), FMUL 14.427, FSUB 132.88,
// FMUL 100.0 at the caller's x87 precision, CRT00557C30 truncation.
// Analyze-SoundGain491 proves this emulation exact for v=0..100000 in PC24 and
// PC53 for any log within +-1ulp. Precision is the caller's live main-thread
// context and is never defaulted. Negative or larger v reject as uncaptured.
internal static class Sys4NativeSoundGain
{
    internal const int ProvenMaximum = 100000;
    internal const double Multiply = 14.427, Subtract = 132.88, Scale = 100.0, Silent = -10000.0;

    internal static int ScaleVolume(int master, int volume) => unchecked(master * volume) / 10000;

    internal static bool TryAttenuation(int master, int volume, Sys4NativePcmPrecision context, out int attenuation)
    {
        attenuation = 0;
        int v = ScaleVolume(master, volume);
        if (v == 0) { attenuation = (int)Silent; return true; }
        if (v < 0 || v > ProvenMaximum) return false;
        double log = Math.Log(v);
        switch (context)
        {
            case Sys4NativePcmPrecision.Single24:
                float t = (float)(log * Multiply);
                t = (float)(t - Subtract);
                t = (float)(t * Scale);
                attenuation = (int)t;
                return true;
            case Sys4NativePcmPrecision.Double53:
                attenuation = (int)Math.Truncate((log * Multiply - Subtract) * Scale);
                return true;
            default:
                throw new NotSupportedException("Sound gain precision context is not a proven live x87 context.");
        }
    }
}
}
