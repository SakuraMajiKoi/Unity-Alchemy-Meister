#nullable enable

namespace Kamidori.Scripting
{

public sealed class Sys4SceneControlState
{
    public int NativeField9D73C { get; private set; }
    public int Opcode21BWriteCount { get; private set; }
    public int Opcode21BTrueWriteCount { get; private set; }
    public int Opcode21BFalseWriteCount { get; private set; }

    public void WriteNativeField9D73C(int value)
    {
        NativeField9D73C = value == 0 ? 0 : 1;
        Opcode21BWriteCount++;
        if (NativeField9D73C == 0)
            Opcode21BFalseWriteCount++;
        else
            Opcode21BTrueWriteCount++;
    }
}

}
