#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{

public sealed class SrpgObjectivePresentationModel
{
    private static readonly uint[] VictorySlots = { 0x27B, 0x27C, 0x27D };
    private static readonly uint[] DefeatSlots = { 0x27E, 0x27F, 0x280 };

    public string StageTitle { get; }
    public IReadOnlyList<string> VictoryConditions { get; }
    public IReadOnlyList<string> DefeatConditions { get; }

    private SrpgObjectivePresentationModel(string stageTitle, IReadOnlyList<string> victoryConditions,
        IReadOnlyList<string> defeatConditions)
    {
        StageTitle = stageTitle;
        VictoryConditions = victoryConditions;
        DefeatConditions = defeatConditions;
    }

    public static bool TryCreate(Sys4Vm vm, out SrpgObjectivePresentationModel model)
    {
        if (!vm.TryGetGlobalString(0x278, out var title) || string.IsNullOrWhiteSpace(title))
        {
            model = null!;
            return false;
        }

        var victory = ReadConditions(vm, VictorySlots);
        var defeat = ReadConditions(vm, DefeatSlots);
        if (victory.Count == 0 || defeat.Count == 0)
        {
            model = null!;
            return false;
        }

        model = new SrpgObjectivePresentationModel(title.Trim(), victory, defeat);
        return true;
    }

    private static IReadOnlyList<string> ReadConditions(Sys4Vm vm, IReadOnlyList<uint> slots)
    {
        var conditions = new List<string>(slots.Count);
        foreach (var slot in slots)
        {
            if (!vm.TryGetGlobalString(slot, out var value) || string.IsNullOrWhiteSpace(value))
                continue;
            var normalized = value.Trim();
            if (!conditions.Contains(normalized))
                conditions.Add(normalized);
        }
        return conditions;
    }
}

}
