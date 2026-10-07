#nullable enable

namespace Kamidori.Scripting
{

// Engine-neutral record of SYS4's sprite/control batch submission. Geometry remains owned by
// the native-format control records once their construction opcodes are recovered.
public sealed class Sys4SpriteBatchState
{
    public int CurrentGroupId { get; set; }
    public int CurrentCellIndex { get; set; }
    public bool UseActiveScriptControlFlags { get; set; }
    public uint ActiveScriptControlFlags { get; set; }
    public int GroupRenderCount { get; private set; }
    public int CellRenderCount { get; private set; }
    public int LastGroupId { get; private set; }
    public int LastCellIndex { get; private set; }
    public int LastCellMode { get; private set; }

    public uint SelectControlFlags(uint engineControlFlags) =>
        UseActiveScriptControlFlags ? ActiveScriptControlFlags : engineControlFlags;

    public int ResolveGroupId(int groupId) => groupId == 0 ? CurrentGroupId : groupId;

    internal void RenderGroup(int groupId)
    {
        LastGroupId = ResolveGroupId(groupId);
        GroupRenderCount++;
    }

    internal void RenderCell(int groupId, int cellIndex, int mode)
    {
        LastGroupId = ResolveGroupId(groupId);
        LastCellIndex = cellIndex;
        LastCellMode = mode;
        CellRenderCount++;
    }
}
}
