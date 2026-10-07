using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class PreferenceContractTests
{
    public static void Run(LegacyGameVfs vfs, string output)
    {
        var defaults = new Sys4Vm {
            ExternalScriptResolver = id => {
                var entry = vfs.ResolveNumeric(id);
                return new Sys4ResolvedScript(id, entry.LogicalId, Sys4ScriptParser.Parse(entry.ReadAllBytes()));
            },
            ResourceExistsResolver = id => {
                try { vfs.ResolveNumeric(id); return true; }
                catch (IOException) { return false; }
            }
        };
        var sources = new List<object>();
        foreach (var name in new[] { "INITCONFIG.BIN", "INITCONFIG2.BIN", "CHECKCONFIG.BIN" })
        {
            var entry = vfs.Resolve(name);
            var bytes = entry.ReadAllBytes();
            defaults.StartRootScript(Sys4ScriptParser.Parse(bytes), entry.LogicalId);
            var trace = defaults.StepFrame(10_000_000);
            if (trace.StopReason != Sys4VmStopReason.Completed)
                throw new InvalidOperationException($"Preference source {name} did not complete.");
            sources.Add(new { name, entry.Provenance, sha256 = Convert.ToHexString(SHA256.HashData(bytes)) });
        }
        var preferences = defaults.CapturePreferenceGlobalDataSnapshot();
        var fresh = new GameSession(vfs).StartNewGame().Vm;
        foreach (var pair in preferences.Integers)
            if (!fresh.TryGetGlobalInteger(pair.Key, out var value) || value != pair.Value)
                throw new InvalidOperationException($"Default preference integer {pair.Key:X} lost.");
        foreach (var pair in preferences.Strings)
            if (!fresh.TryGetGlobalString(pair.Key, out var value) || value != pair.Value)
                throw new InvalidOperationException($"Default preference string {pair.Key:X} lost.");

        var session = new GameSession(vfs);
        var config = session.StartConfiguration().Vm;
        // Use another authored face, rather than introducing a host font fallback.
        var configText = Sys4ScriptParser.Parse(vfs.ReadAllBytes("CONFIG2.BIN"));
        // CONFIG2 game-font Default's non-Meiryo branch supplies this source.
        var fontAssignment = configText.Instructions.Last(instruction =>
            instruction.Arguments.Count == 2 && instruction.Arguments[0].Type == 5 &&
            instruction.Arguments[0].RawValue == 0x279 && instruction.Arguments[1].Type == 2);
        var authoredAlternateFace = configText.DataStrings[fontAssignment.Arguments[1].RawValue];
        if (string.IsNullOrWhiteSpace(authoredAlternateFace)) throw new InvalidOperationException("Missing authored face.");
        if (fresh.TryGetGlobalString(0x279, out var defaultFace) && defaultFace == authoredAlternateFace)
            throw new InvalidOperationException("Preference override must differ from normalized default.");
        config.SetGlobalString(0x279, authoredAlternateFace);
        // Cell zero belongs to GAMESTART, never to the current-data preference bank.
        var expectedState = fresh.CaptureGlobalDataSnapshot().Integers.GetValueOrDefault(0u);
        config.SetGlobalInteger(0, ~expectedState);
        config.AudioState.TrySetNativeVolumeBank(2, 2500);
        session.ReturnToTitle();
        var game = session.StartNewGame().Vm;
        game.AudioState.TryGetNativeVolumeBank(2, out var volume);
        if (!game.TryGetGlobalString(0x279, out var selectedFace) || selectedFace != authoredAlternateFace ||
            game.CaptureGlobalDataSnapshot().Integers.GetValueOrDefault(0u) != expectedState ||
            volume != 2500)
            throw new InvalidOperationException($"CONFIG transfer: face={selectedFace}; expected={authoredAlternateFace}; state={game.CaptureGlobalDataSnapshot().Integers.GetValueOrDefault(0u)} expected={expectedState}; volume={volume}.");
        session.ReturnToTitle();
        var reopened = session.StartConfiguration().Vm;
        if (!reopened.TryGetGlobalString(0x279, out var reopenedFace) || reopenedFace != authoredAlternateFace)
            throw new InvalidOperationException("CONFIG reentry lost selected face.");

        var saves = new List<object>();
        foreach (var path in new[] { WorkspaceSaveService.QuickSavePath, WorkspaceSaveService.QuickSavePath + ".bak" })
        {
            var before = SHA256.HashData(File.ReadAllBytes(path));
            var restored = new GameSession(vfs) { InstructionLimitPerFrame = 500, InteractiveMessageWaits = true };
            WorkspaceSaveService.Load(restored, vfs, path);
            if (!restored.Prologue!.Vm.TryGetGlobalString(0x27A, out var face) || string.IsNullOrWhiteSpace(face) ||
                !before.SequenceEqual(SHA256.HashData(File.ReadAllBytes(path))))
                throw new InvalidOperationException("Existing checkpoint/font restoration failed.");
            saves.Add(new { path = Path.GetFileName(path), sha256 = Convert.ToHexString(before),
                script = restored.Prologue.VmTrace.ActiveScriptName, offset = restored.Prologue.VmTrace.StopByteOffset });
        }
        File.WriteAllText(Path.Combine(output, "preference-contracts.json"), JsonSerializer.Serialize(new {
            result = "PASS", sources, integerAddresses = preferences.Integers.Keys.OrderBy(index => index).Select(index => $"0x{index:X}"),
            stringAddresses = preferences.Strings.Keys.OrderBy(index => index).Select(index => $"0x{index:X}"),
            selectedFace, fontAssignmentOffset = $"0x{fontAssignment.ByteOffset:X}",
            fontAssignmentSourceSha256 = Convert.ToHexString(SHA256.HashData(vfs.ReadAllBytes("CONFIG2.BIN"))),
            scratchGlobalsExcluded = true, audioPreferenceRetained = true, saves
        }, new JsonSerializerOptions { WriteIndented = true }));
    }
}


