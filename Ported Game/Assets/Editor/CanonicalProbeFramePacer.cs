using System.Diagnostics;
using System.Threading;

namespace Kamidori.Editor
{
    // Editor-driver fixture for the recorded 60 Hz presentation target. Every
    // returned stamp is observed wall time: no backdating or catch-up passes.
    internal sealed class CanonicalProbeFramePacer
    {
        internal const double TargetHz = 60.0;
        private long origin, slot;
        private bool initialized;

        internal long WaitForNext(bool unpaced)
        {
            var now = Stopwatch.GetTimestamp();
            if (!initialized || unpaced)
            {
                initialized = true; origin = now; slot = 1;
                return now;
            }
            var due = origin + (long)(slot * (double)Stopwatch.Frequency / TargetHz);
            while (now < due)
            {
                Thread.Sleep(0);
                now = Stopwatch.GetTimestamp();
            }
            // Advance the deadline, not the reported stamp. If descheduled,
            // skip elapsed slots rather than replay several stale frames.
            slot++;
            var following = origin + (long)(slot * (double)Stopwatch.Frequency / TargetHz);
            if (following <= now)
                slot = (long)((now - origin) * TargetHz / Stopwatch.Frequency) + 1;
            return now;
        }
    }
}
