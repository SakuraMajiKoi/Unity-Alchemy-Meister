using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class SurfaceOwnershipTests
{
    public static void Run(Sys4Header header, string output)
    {
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        static Sys4Argument Local(uint value) => new(9, value);
        var instructions = new List<Sys4Instruction>();
        var offset = Sys4Header.Size;
        void Add(uint opcode, params Sys4Argument[] args)
        {
            instructions.Add(new Sys4Instruction(offset, opcode, "surface-contract", args));
            offset += 4 + args.Length * 8;
        }
        Add(0x249, Literal(77), Literal(69), Literal(-1));
        Add(0x208, Literal(69), Local(0), Local(1));
        Add(0x216, Local(2), Literal(69));
        Add(0x1F9, Literal(88), Literal(69), Literal(-1));
        Add(0x216, Local(3), Literal(69));
        Add(0x55, Local(4), Literal(69));
        Add(0x216, Local(4), Local(4)); // Source evaluated before aliasing destination.
        Add(0x1F8, Literal(69), Literal(80), Literal(90), Literal(0));
        Add(0x208, Literal(69), Local(5), Local(6));
        Add(0x216, Local(7), Literal(69));
        Add(0x1FA, Literal(69));
        Add(0x208, Literal(69), Local(8), Local(9));
        Add(0x216, Local(10), Literal(69));
        Add(0x2);
        var vm = new Sys4Vm
        {
            TextureDimensionsResolver = id => id == 77 ? new LegacyImageDimensions(320, 384) :
                new LegacyImageDimensions(64, 96)
        };
        var rng = vm.RandomState;
        var stages = new List<object>();
        vm.AfterInstruction += item =>
        {
            if (item.Instruction.Opcode is not (0x249 or 0x1F9 or 0x1F8 or 0x1FA)) return;
            var found = vm.RenderState.TryGetTexture(69, out var record);
            stages.Add(new { opcode = $"0x{item.Instruction.Opcode:X}", found,
                mode = found ? record.LoadMode : -1, resource = found ? record.NativeResourceId : -1,
                source = found ? record.SourceId : null, fieldAssociation = vm.FieldRenderState.Textures.ContainsKey(69) });
            if (item.Instruction.Opcode == 0x249 && (!found || record.LoadMode != 1 ||
                record.NativeResourceId != -1 || record.SourceId != 77 || record.Width != 320 || record.Height != 384))
                throw new InvalidOperationException("Tiled load does not own the shared surface/metrics bank.");
            if (item.Instruction.Opcode != 0x249 && vm.FieldRenderState.Textures.ContainsKey(69))
                throw new InvalidOperationException("Replacement/release retained stale FIELD association.");
        };
        var trace = vm.Run(new Sys4Script(header, instructions, offset));
        var expected = new[] { 320, 384, -1, 88, 88, 80, 90, -1, 0, 0, -1 };
        for (uint index = 0; index < expected.Length; index++)
            if (!vm.TryGetLocalInteger(index, out var actual) || actual != expected[index])
                throw new InvalidOperationException($"Shared surface result {index} differs: {actual}.");
        if (trace.StopReason != Sys4VmStopReason.Completed || vm.RandomState != rng || vm.EntryControlState.Progress != 5)
            throw new InvalidOperationException("Shared surface VM/RNG/progress contract differs.");

        vm.RenderState.LoadTexture(77, 69, -1, 320, 384, loadMode: 1);
        vm.RenderState.PrepareScenarioSceneHandoff();
        vm.RenderState.LoadTexture(88, 69, -1, 64, 96);
        if (!vm.RenderState.RestoreScenarioFieldContext() || !vm.RenderState.TryGetTexture(69, out var restored) ||
            restored.LoadMode != 1 || restored.NativeResourceId != -1 || restored.SourceId != 77)
            throw new InvalidOperationException("Suspended FIELD context lost tiled surface identity.");
        File.WriteAllText(Path.Combine(output, "shared-surface-contracts.json"), JsonSerializer.Serialize(new {
            result = "PASS", stages, expected, aliasSourceBeforeWrite = true, contextRestoration = true
        }, new JsonSerializerOptions { WriteIndented = true }));
    }

    public static void RecordForecast(Sys4Vm vm, IReadOnlyVfs vfs, string output)
    {
        if (!vm.RenderState.TryGetLayer(50100, out var portrait) ||
            !vm.RenderState.TryGetTexture(portrait.TextureId, out var texture) || texture.SourceId == null ||
            texture.LoadMode != 1 || texture.Width <= 0 || texture.Height <= 0 ||
            portrait.Width != texture.Width || portrait.Height != texture.Height ||
            portrait.OffsetX != 1024 - texture.Width || portrait.OffsetY != 576 - texture.Height)
            throw new InvalidOperationException("Authored DRAWCHP portrait geometry/ownership differs.");
        var source = vfs.ResolveNumeric(texture.SourceId.Value);
        var producerBytes = vfs.ReadAllBytes("DRAWCHP.BIN");
        var producer = Sys4ScriptParser.Parse(producerBytes);
        if (!vm.RenderState.TryGetTexture(71, out var auxiliarySurface) ||
            auxiliarySurface.Width != 1024 || auxiliarySurface.Height != 576 ||
            !vm.RenderState.TryGetLayer(50700, out var auxiliaryLayer) ||
            auxiliaryLayer.TextureId != 71 || auxiliaryLayer.OffsetX != 0 || auxiliaryLayer.OffsetY != 0 ||
            auxiliaryLayer.Width != 1024 || auxiliaryLayer.Height != 576)
            throw new InvalidOperationException("Authored auxiliary text canvas/publication differs.");
        File.WriteAllText(Path.Combine(output, "forecast-portrait.json"), JsonSerializer.Serialize(new {
            result = "PASS", producer = "DRAWCHP.BIN", portrait.LayerId, portrait.TextureId,
            producerSha256 = Convert.ToHexString(SHA256.HashData(producerBytes)),
            producerInstructions = producer.Instructions.Where(instruction => instruction.Opcode is 0x249 or 0x208 or 0x216 ||
                instruction.Opcode == 0x1FB && instruction.Arguments[1].RawValue is 69 or 71).Select(instruction => new {
                offset = $"0x{instruction.ByteOffset:X}", opcode = $"0x{instruction.Opcode:X}",
                operands = instruction.Arguments.Select(argument => new { argument.Type, argument.RawValue }) }),
            source.LogicalId, source.SourceKind, sourceSha256 = Convert.ToHexString(SHA256.HashData(source.ReadAllBytes())),
            texture.SourceId, texture.LoadMode, texture.NativeResourceId, texture.Width, texture.Height,
            portrait.OffsetX, portrait.OffsetY,
            auxiliaryText = vm.RenderState.TextDrawCommands.Where(command => command.LayerId == 71).Select(command => new {
                command.LayerId, command.X, command.Y, command.FontSize, length = command.Text.Length
            }), auxiliaryLayer
        }, new JsonSerializerOptions { WriteIndented = true }));
    }
}
