#nullable enable
using System.Linq;

namespace Kamidori.Scripting
{
// FIELD 0x236E8/0x237A0/0x237C0 explicitly assign this global; BTL 0x3FB0 consumes it.
// Collect eligible literal alternatives from the actual parsed FIELD, without executing it.
internal static class Sys4BattleMusicPreparationCandidates
{
    internal const uint SelectedBattleMusicGlobal=0x4FDC4;
    internal static int[] Collect(Sys4Script field)
        => field.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&
            i.Argument(0).Type==3&&i.Argument(0).RawValue==SelectedBattleMusicGlobal&&i.Argument(1).Type==0)
            .Select(i=>unchecked((int)i.Argument(1).RawValue)).Distinct().ToArray();
}
}
