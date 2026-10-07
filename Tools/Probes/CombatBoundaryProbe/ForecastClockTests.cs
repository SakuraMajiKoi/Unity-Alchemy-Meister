using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class ForecastClockTests
{
    public static void Run(GameSession forecast, LegacyGameVfs vfs, string output)
    {
        var state = forecast.Prologue!.Vm.RenderState;
        File.WriteAllText(Path.Combine(output,"forecast-surfaces.json"), JsonSerializer.Serialize(new {
            textures = state.Textures, snapshots = state.RenderTargetSnapshots.Select(snapshot => new {
                snapshot.TextureId, snapshot.Width, snapshot.Height, layers = snapshot.Layers.Count })
        }, new JsonSerializerOptions { WriteIndented=true }));
        var path = Path.Combine(WorkspaceSaveService.SaveDirectory, $"CLOCKPROBE-{Guid.NewGuid():N}.KPS");
        var samples = new List<object>();
        try
        {
            WorkspaceSaveService.Save(forecast, vfs, path);
            KeyValuePair<uint,int>[]? baseline = null;
            foreach (var displayMs in new[] { 1, 8, 16, 33 })
            {
                var session = new GameSession(vfs) { InstructionLimitPerFrame = 500, InteractiveMessageWaits = true };
                WorkspaceSaveService.Load(session, vfs, path);
                var vm = session.Prologue!.Vm;
                var rng = vm.RandomState;
                var draws = vm.RandomModuloCount;
                GameTickResult result = default;
                void Frame(bool right)
                {
                    var input = new Sys4InputSnapshot(true, false, right, false, 455,250);
                    result = session.Tick(input);
                    ForecastHostClock.AdvanceMilliseconds(session, input, displayMs - 1, ref result);
                }
                var holdFrames = (70 + displayMs - 1) / displayMs;
                for (var index = 0; index < holdFrames; index++) Frame(true);
                if (result.Trace.ActiveScriptName != "SELACT.BIN") throw new InvalidOperationException("RMB hold canceled forecast.");
                var releaseFrames = 0;
                while (releaseFrames < 2000 && result.Trace.ActiveScriptName == "SELACT.BIN")
                { Frame(false); releaseFrames++; }
                if (result.Trace.ActiveScriptName != "FIELD.BIN" || vm.RandomState != rng || vm.RandomModuloCount != draws)
                    throw new InvalidOperationException("Forecast clock changed return/RNG.");
                var globals = vm.CaptureGlobalDataSnapshot().Integers.OrderBy(pair => pair.Key).ToArray();
                if (baseline == null) baseline = globals;
                else if (!baseline.SequenceEqual(globals)) throw new InvalidOperationException("Host-clock grouping changed globals.");
                if (displayMs > 1 && releaseFrames * displayMs > 100)
                    throw new InvalidOperationException("Forecast release exceeds authored 50 ms polling plus frame rounding.");
                samples.Add(new { displayMs, holdFrames, releaseFrames, releaseDisplayMilliseconds = releaseFrames * displayMs,
                    rng, draws, returnOffset = result.Trace.StopByteOffset });
            }
            File.WriteAllText(Path.Combine(output,"forecast-clock.json"), JsonSerializer.Serialize(new { result="PASS", samples },
                new JsonSerializerOptions { WriteIndented=true }));
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }
}
