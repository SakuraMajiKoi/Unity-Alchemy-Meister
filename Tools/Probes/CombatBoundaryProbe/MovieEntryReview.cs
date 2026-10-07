using System.Reflection;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Numeric observation only. Never executes movie entry, decodes frames, reads
// text or attaches audio. Reflection is confined to this research executable.
internal static class MovieEntryReview
{
    internal static (int? Value, object? Address) Integer(Sys4Vm vm, Sys4Argument argument)
    {
        if (argument.Type == 0) return (unchecked((int)argument.RawValue), null);
        if (argument.Type == 3)
            return (vm.TryGetGlobalInteger(argument.RawValue, out var global) ? global : 0, null);
        if (argument.Type == 9)
            return (vm.TryGetLocalInteger(argument.RawValue, out var local) ? local : 0, null);
        if (argument.Type is not (6 or 12)) return (null, null);
        var field = typeof(Sys4Vm).GetField(argument.Type == 6 ? "_globalIntegerPointers" : "_localIntegerPointers",
            BindingFlags.Instance | BindingFlags.NonPublic)!;
        var pointers = (Sys4IntegerPointers)field.GetValue(vm)!;
        if (!pointers.TryGetValue(argument.RawValue, out var target)) return (null, new { bound = false });
        var value = target.IsGlobal
            ? vm.TryGetGlobalInteger(target.Index, out var g) ? g : 0
            : vm.TryGetLocalInteger(target.Index, out var l) ? l : 0;
        return (value, new { bound = true, target.IsGlobal, cell = $"0x{target.Index:X}" });
    }

    internal static object Capture(Sys4Vm vm, IReadOnlyVfs vfs, Sys4Instruction instruction)
    {
        var operands = instruction.Arguments.Select(argument => {
            var read = Integer(vm, argument);
            return new { argument.Type, raw = $"0x{argument.RawValue:X}", value = read.Value, address = read.Address };
        }).ToArray();
        var resource = operands[0].value ?? throw new InvalidOperationException("Movie resource pointer unbound.");
        var surface = operands[1].value ?? throw new InvalidOperationException("Movie surface unresolved.");
        var entry = vfs.ResolveNumeric(resource);
        var bytes = entry.ReadAllBytes();
        var sequences = new List<object>();
        var starts = new SortedDictionary<string, int>();
        for (var index = 0; index + 3 < bytes.Length; index++)
        {
            if (bytes[index] != 0 || bytes[index + 1] != 0 || bytes[index + 2] != 1) continue;
            var code = bytes[index + 3];
            var key = $"0x{code:X2}";
            starts[key] = starts.GetValueOrDefault(key) + 1;
            if (code == 0xB3 && index + 7 < bytes.Length)
                sequences.Add(new { offset = index, width = (bytes[index + 4] << 4) | (bytes[index + 5] >> 4),
                    height = ((bytes[index + 5] & 15) << 8) | bytes[index + 6],
                    aspectCode = bytes[index + 7] >> 4, frameRateCode = bytes[index + 7] & 15 });
        }
        var hasSurface = vm.RenderState.TryGetTexture(surface, out var texture);
        return new { operands, resource, surface, hasSurface,
            texture = hasSurface ? (object)texture : null,
            existingMovie = vm.RenderState.MovieState.TryGet(surface, out _),
            clock = vm.TimerState.VirtualTimeMilliseconds,
            asset = new { entry.LogicalId, entry.SourceKind, entry.Offset, entry.Length,
                sha256 = Convert.ToHexString(SHA256.HashData(bytes)),
                header = Convert.ToHexString(bytes.AsSpan(0, Math.Min(16, bytes.Length))), sequences, startCodes = starts },
            scope = "structural-only:no-frame-decode:no-audio:no-movie-execution" };
    }
}
