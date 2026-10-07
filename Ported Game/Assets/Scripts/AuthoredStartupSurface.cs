#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
public static class AuthoredStartupSurface
{
    // SYSTEM4 creates/fills surface 3 at 0x85C/0x880. FIELD, AIM and
    // SELACT reuse it for RGB/alpha-modulated rectangles throughout gameplay.
    public const int SharedCanvasId = 3;
    private const int AuthoredCreateOffset = 0x85C;
    private const int AuthoredDivisionOffset = 0x814;

    public static void Initialize(Sys4Vm vm, byte[] systemBytes)
    {
        var header = Sys4Header.Parse(systemBytes);
        Sys4Instruction ReadInstruction(int offset, uint expectedOpcode, int count)
        {
            if (Sys4Header.ReadU32(systemBytes, offset) != expectedOpcode)
                throw new InvalidDataException("SYSTEM4 shared canvas opcode changed.");
            var arguments = new List<Sys4Argument>();
            for (var index = 0; index < count; index++)
                arguments.Add(new Sys4Argument(Sys4Header.ReadU32(systemBytes, offset + 4 + index * 8),
                    Sys4Header.ReadU32(systemBytes, offset + 8 + index * 8)));
            return new Sys4Instruction(offset, expectedOpcode, "authored-startup-surface", arguments);
        }
        // Bounded structural read: earlier SYSTEM4 opcodes remain unsupported.
        // Offsets/counts are pinned in CombatForecastTimingAndDim.md; fail on edits.
        var create = ReadInstruction(AuthoredCreateOffset, 0x1F8, 4);
        var fill = ReadInstruction(AuthoredCreateOffset + 4 + 4 * 8, 0x20B, 7);
        var division = ReadInstruction(AuthoredDivisionOffset, 0x248, 1);
        if (create.Arguments[0].Type != 0 || create.Arguments[0].RawValue != SharedCanvasId ||
            fill.Arguments[0].Type != 0 ||
            fill.Arguments[0].RawValue != SharedCanvasId ||
            create.Arguments.Concat(fill.Arguments).Concat(division.Arguments).Any(argument => argument.Type != 0))
            throw new InvalidDataException("SYSTEM4 shared canvas initialization contract changed.");
        //248 is an earlier, separately bounded startup service. Execute its
        // authored operand before canvas creation; retain the existing canvas
        // run/counters and legacy replay boundary.
        var divisionTrace=vm.Run(new Sys4Script(header,new[]{division},AuthoredDivisionOffset+12),1);
        if(divisionTrace.StopReason!=Sys4VmStopReason.StepLimit||divisionTrace.FrameExecutedInstructionCount!=1)
            throw new InvalidDataException("SYSTEM4 tiled surface edge did not initialize.");
        // Execute the authored operands; do not substitute host dimensions/colors.
        var trace = vm.Run(new Sys4Script(header, new[] { create, fill }, fill.ByteOffset + 4 + 7 * 8), 2);
        if (trace.StopReason != Sys4VmStopReason.StepLimit || trace.FrameExecutedInstructionCount != 2 ||
            !vm.RenderState.TryGetTexture(SharedCanvasId, out var canvas) || canvas.SolidArgb == null)
            throw new InvalidDataException("SYSTEM4 shared canvas did not initialize.");
        vm.RenderState.RetainTextureAcrossScenarioHandoff(SharedCanvasId);
    }
}
}
