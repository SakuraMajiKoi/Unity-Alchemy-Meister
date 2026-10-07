using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Kamidori.Scripting;

internal static class NativeMoviePictureStateTests
{
    internal static void Run(string root, string output)
    {
        var path = Path.Combine(root, "Tools/Artifacts/CombatC3Animated/NativeMoviePictureState293Prepared");
        var input = File.ReadAllBytes(Path.Combine(path, "input.bin"));
        var oracle = File.ReadAllBytes(Path.Combine(path, "oracle.bin"));
        var checks = 0;
        void Check(bool yes, string label)
        {
            checks++;
            if (!yes) throw new InvalidOperationException("Native movie renderer state: " + label);
        }
        var state = new Sys4NativeMoviePictureState();
        Check(state.NewPicture5B4 == 0 && state.CopyInterlock5B8 == 0, "fresh native constructor zeros");
        Check(BitConverter.ToInt32(input, 0) == 4096 && input.Length == 4097 * 4 &&
            BitConverter.ToInt32(oracle, 0) == 4096 && oracle.Length == 12289 * 4, "complete independent trace");
        for (var n = 0; n < 4096; n++)
        {
            var op = BitConverter.ToInt32(input, 4 + n * 4);
            bool result;
            switch (op)
            {
                case 0: result = state.TryBeginCopy(); break;
                case 1: state.EndCopy(true); result = false; break;
                case 2: state.EndCopy(false); result = false; break;
                case 3: result = state.ConsumeNewPicture(); break;
                case 4: result = state.QueryCopyInterlocked(); break;
                default: throw new InvalidOperationException("Unknown numeric movie-state fixture operation");
            }
            Check((result ? 1 : 0) == BitConverter.ToInt32(oracle, 4 + n * 12), "exact native operation return");
            Check(state.NewPicture5B4 == BitConverter.ToInt32(oracle, 8 + n * 12), "exact retained/consumed5B4");
            Check(state.CopyInterlock5B8 == BitConverter.ToInt32(oracle, 12 + n * 12), "exact balanced5B8 including reentry/query");
        }
        // Real separate thread observes active copy without touching GPU/VM.
        state = new Sys4NativeMoviePictureState();
        using var release = new ManualResetEventSlim(false);
        using var seen = new ManualResetEventSlim(false);
        Check(state.TryBeginCopy(), "caller owns valid copy");
        var observed = Task.Run(() =>
        {
            var busy = state.QueryCopyInterlocked();
            var reentered = state.TryBeginCopy();
            seen.Set();
            if (!release.Wait(5000)) throw new TimeoutException("Movie-state observer deadline");
            return busy && !reentered;
        });
        Check(seen.Wait(5000), "observer completed while copy still owned");
        release.Set();
        Check(observed.Wait(5000) && observed.GetAwaiter().GetResult(), "concurrent guarded observation and rejected reentry");
        Check(state.CopyInterlock5B8 == 1 && state.NewPicture5B4 == 0, "only original copy owns interlock and no premature readiness");
        state.EndCopy(true);
        Check(state.ConsumeNewPicture() && !state.ConsumeNewPicture() && !state.QueryCopyInterlocked(), "successful completion and consumed ready flag");
        var times = new double[4096];
        void Warm()
        {
            if (!state.TryBeginCopy()) throw new InvalidOperationException("Unexpected warm copy reentry");
            state.EndCopy(true);
            if (!state.ConsumeNewPicture() || state.QueryCopyInterlocked())
                throw new InvalidOperationException("Unexpected warm renderer state");
        }
        for (var n = 0; n < 100; n++) Warm();
        var allocated = GC.GetAllocatedBytesForCurrentThread();
        for (var n = 0; n < times.Length; n++)
        {
            var start = Stopwatch.GetTimestamp(); Warm();
            times[n] = (Stopwatch.GetTimestamp() - start) * 1000.0 / Stopwatch.Frequency;
        }
        allocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
        Array.Sort(times);
        Check(allocated == 0 && times[4095] <= 16.67, "warm zero allocation and bounded complete state update");
        File.WriteAllText(Path.Combine(output, "native-movie-picture-state-tests.json"),
            "{\"status\":\"PASS\",\"cases\":4096,\"checks\":" + checks + ",\"samples\":4096," +
            "\"allocationBytes\":" + allocated + ",\"p95Ms\":" + times[3891].ToString("R", CultureInfo.InvariantCulture) +
            ",\"maxMs\":" + times[4095].ToString("R", CultureInfo.InvariantCulture) +
            ",\"scope\":\"Native fresh renderer5B4/5B8 valid copy/reentry/lock failure/consumption plus concurrent interlock observation. Null/media/pointer/error/manager/save/factory separate.\"}");
    }
}
