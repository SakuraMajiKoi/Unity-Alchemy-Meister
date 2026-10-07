#nullable enable

using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Kamidori.Scripting
{

// Evidence-backed speaker names keyed by SC0000's scene speaker ID global.
// Names come from CNINIT; never infer identity from voice samples, portrait
// position, or dialogue text.
public static class Sys4SpeakerNameResolver
{
    public static IReadOnlyDictionary<int, string> ExtractNameCatalog(Sys4Script script)
    {
        // CNINIT's canonical character loop writes literal IDs 1..N into a
        // consecutive global-int run. Choose the longest such run, then take
        // the first following set-string as that ID's short display name.
        var candidates = new Dictionary<uint, Dictionary<int, int>>();
        for (var i = 0; i < script.Instructions.Count; i++)
        {
            var instruction = script.Instructions[i];
            if (instruction.Opcode != 0x55 || instruction.Arguments.Count < 2)
                continue;
            var destination = instruction.Arguments[0];
            var source = instruction.Arguments[1];
            if (destination.Type != 3 || source.Type != 0 || source.RawValue is < 1 or > 200 ||
                destination.RawValue < source.RawValue - 1)
                continue;
            var baseAddress = destination.RawValue - (source.RawValue - 1);
            if (!candidates.TryGetValue(baseAddress, out var entries))
                candidates[baseAddress] = entries = new Dictionary<int, int>();
            entries.TryAdd((int)source.RawValue, i);
        }

        var canonical = candidates.Values.OrderByDescending(entries => entries.Count).FirstOrDefault();
        if (canonical == null || canonical.Count < 5)
            return new ReadOnlyDictionary<int, string>(new Dictionary<int, string>());

        var names = new Dictionary<int, string>();
        foreach (var entry in canonical)
        {
            var end = System.Math.Min(script.Instructions.Count, entry.Value + 6);
            for (var i = entry.Value + 1; i < end; i++)
            {
                var instruction = script.Instructions[i];
                if (instruction.Opcode != 0x192 || instruction.Arguments.Count < 2)
                    continue;
                if (script.TryGetDataString(instruction.Arguments[1].RawValue, out var name) &&
                    !string.IsNullOrWhiteSpace(name))
                    names[entry.Key] = name;
                break;
            }
        }
        return new ReadOnlyDictionary<int, string>(names);
    }

    public static string ResolveCurrentBlock(Sys4TextState textState, int speakerId,
        IReadOnlyDictionary<int, string> names)
    {
        // SC0000 prefixes spoken blocks with an empty mode-9 run. Narration is
        // mode 0 only; retained speaker state must not leak a prior name.
        foreach (var run in textState.CurrentBlockTextRuns)
        {
            if (run.Mode == 9)
                return names.TryGetValue(speakerId, out var name) ? name : "";
        }

        return "";
    }

}
}
