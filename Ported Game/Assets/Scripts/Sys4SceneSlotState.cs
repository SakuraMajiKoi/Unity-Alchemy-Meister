#nullable enable
using System;

namespace Kamidori.Scripting
{

public sealed class Sys4SceneSlotState
{
    public const int Capacity = 1000;
    private readonly byte[] _primaryFlags = new byte[Capacity];
    private readonly byte[] _mirrorFlags = new byte[Capacity];

    public int ResetCount { get; private set; }
    public int SetCount { get; private set; }

    public byte PrimaryFlags(int index) => _primaryFlags[index];
    public byte MirrorFlags(int index) => _mirrorFlags[index];

    public void Reset()
    {
        Array.Clear(_primaryFlags, 0, _primaryFlags.Length);
        Array.Clear(_mirrorFlags, 0, _mirrorFlags.Length);
        ResetCount++;
    }

    public bool TrySet(int index, int mask, out string? error)
    {
        if (index < 0 || index >= Capacity)
        {
            error = $"native slot index {index} outside 0..{Capacity - 1}";
            return false;
        }

        var flags = (byte)(mask & 3);
        _primaryFlags[index] = flags;
        _mirrorFlags[index] = flags;
        SetCount++;
        error = null;
        return true;
    }
}
}
