#nullable enable

namespace Kamidori.Scripting
{

public sealed class Sys4EngineQueryState
{
    public int Opcode1C7QueryCount { get; private set; }
    public int Opcode1CCQueryCount { get; private set; }

    public int QueryNativeControlFlag08000000(uint nativeControlFlags)
    {
        Opcode1C7QueryCount++;
        return (nativeControlFlags & 0x08000000u) == 0 ? 0 : 1;
    }

    public int QueryNativeField7207C(int nativeField7207C)
    {
        Opcode1CCQueryCount++;
        return nativeField7207C;
    }
}

}
