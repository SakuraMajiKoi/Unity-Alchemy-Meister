#nullable enable
using System;
using System.Runtime.InteropServices;

namespace Kamidori.Scripting
{

// Opcode 0x147 (native handler, six operands, progress marker 13): point-in-polygon through the OS GDI region API, exactly the
// calls the original makes (codex-response-0efa1bda/c5d05f0e/d0ecf44d, request claude-request-5c96917a).
//   reads N2 (x) and N3 (y) as integers, then N4/N5 as tag-12 local integer-pointer addresses of the X/Y cell arrays, then N6 (count);
//   allocates unsigned 8*N6 bytes (high-word overflow requests FFFFFFFF) before the signed count check; N6 <= 0 only skips the decode loop;
//   decodes each X[i]/Y[i] cell into an interleaved POINT; CreatePolygonRgn(points, N6, 2 = WINDING);
//   a NULL region goes to diagnostic 004034E0 (unrecovered) and then writes N1 = 0 if that returns;
//   otherwise N1 = PtInRegion(region, x, y) normalised to 0/1, then DeleteObject, then the buffer is freed.
// Fail-closed where the native path is unrecovered: the NULL-region diagnostic, an allocation request that overflows 32 bits
// (including every negative count), and operand tags other than the proven ones (pointer tag 12 for N4/N5, local integer tag 9 for N1).
public sealed partial class Sys4Vm
{
    public int PolygonHitCount { get; private set; }

    [StructLayout(LayoutKind.Sequential)]
    private struct Sys4GdiPoint { public int X, Y; }

    [DllImport("gdi32.dll")] private static extern IntPtr CreatePolygonRgn(Sys4GdiPoint[] points, int count, int fillMode);
    [DllImport("gdi32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool PtInRegion(IntPtr region, int x, int y);
    [DllImport("gdi32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool DeleteObject(IntPtr gdiObject);

    private const int Sys4PolygonWinding = 2;

    private bool TryPolygonHitInstruction(Sys4Instruction instruction, out string? error)
    {
        error = null;
        if (instruction.ArgumentCount != 6) return InvalidArity("polygon hit 0x147", 6, instruction.ArgumentCount, out error);
        EntryControlState.SetProgress(13);
        var x = Read(instruction.Argument(1), out error); if (error != null) return false;
        var y = Read(instruction.Argument(2), out error); if (error != null) return false;
        if (!TryPolygonCellArray(instruction.Argument(3), out var xs, out error) || !TryPolygonCellArray(instruction.Argument(4), out var ys, out error)) return false;
        var count = Read(instruction.Argument(5), out error); if (error != null) return false;
        var output = instruction.Argument(0);
        if (output.Type != 9) { error = $"polygon hit 0x147 output tag 0x{output.Type:X} unrecovered (only local integer tag 9 is proven)"; return false; }
        var bytes = (ulong)unchecked((uint)count) * 8;
        if (bytes > uint.MaxValue) { error = $"polygon hit 0x147 count {count} requests an overflowed allocation (native FFFFFFFF request unrecovered)"; return false; }
        var points = new Sys4GdiPoint[Math.Max(count, 0)];
        for (var i = 0; i < count; i++) { points[i].X = ReadIntegerAddress(xs.Offset(i)); points[i].Y = ReadIntegerAddress(ys.Offset(i)); }
        var region = CreatePolygonRgn(points, count, Sys4PolygonWinding);
        if (region == IntPtr.Zero) { error = $"polygon hit 0x147 CreatePolygonRgn returned NULL (count {count}); native diagnostic 004034E0 unrecovered"; return false; }
        int inside;
        try { inside = PtInRegion(region, x, y) ? 1 : 0; }
        finally { DeleteObject(region); }
        _localIntegers[output.RawValue] = inside;
        PolygonHitCount++;
        return true;
    }

    // Native 4261A0 tag-12 route (42623D): the raw pointer word from the local pointer array, not dereferenced there; the X/Y cells are the
    // consecutive integer cells it addresses.
    private bool TryPolygonCellArray(Sys4Argument argument, out Sys4IntegerAddress address, out string? error)
    {
        address = default;
        if (argument.Type != 12) { error = $"polygon hit 0x147 address tag 0x{argument.Type:X} unrecovered (only local pointer tag 12 is proven)"; return false; }
        if (!_localIntegerPointers.TryGetValue(argument.RawValue, out address)) { error = $"unbound integer pointer type 0xC index 0x{argument.RawValue:X}"; return false; }
        error = null;
        return true;
    }
}
}
