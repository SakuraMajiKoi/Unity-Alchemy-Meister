#nullable enable
using System;
using System.IO;

namespace Kamidori.Runtime
{
    // KMB5 diagnostic payload only. Null means an older transport did not
    // report the split; nullable components distinguish unexecuted calls.
    internal sealed class Sys4MovieControlTiming
    {
        internal readonly double? RunMilliseconds, MuteMilliseconds;
        internal readonly double? PostCurrentMilliseconds, PostStopMilliseconds, PostRateMilliseconds;
        private Sys4MovieControlTiming(uint flags, double run, double mute, double current, double stop, double rate)
        {
            RunMilliseconds = (flags & 1) != 0 ? run : (double?)null;
            MuteMilliseconds = (flags & 1) != 0 ? mute : (double?)null;
            PostCurrentMilliseconds = (flags & 2) != 0 ? current : (double?)null;
            PostStopMilliseconds = (flags & 2) != 0 ? stop : (double?)null;
            PostRateMilliseconds = (flags & 2) != 0 ? rate : (double?)null;
        }
        internal static Sys4MovieControlTiming? Read(BinaryReader input, bool present)
        {
            if (!present) return null; // No bytes consumed from KMB1..4.
            var flags = input.ReadUInt32();
            if ((flags & ~3u) != 0) throw new InvalidDataException("Unknown movie control timing flags");
            var run = ReadDuration(input); var mute = ReadDuration(input);
            var current = ReadDuration(input); var stop = ReadDuration(input); var rate = ReadDuration(input);
            if ((flags & 1) == 0 && (run != 0 || mute != 0) || (flags & 2) == 0 && (current != 0 || stop != 0 || rate != 0))
                throw new InvalidDataException("Unexecuted movie control operation has a duration");
            return new Sys4MovieControlTiming(flags, run, mute, current, stop, rate);
        }
        private static double ReadDuration(BinaryReader input)
        {
            var value = input.ReadDouble();
            if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
                throw new InvalidDataException("Invalid movie control duration");
            return value;
        }
    }
}
