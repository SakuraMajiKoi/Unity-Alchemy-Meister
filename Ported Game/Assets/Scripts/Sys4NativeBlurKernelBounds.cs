#nullable enable

namespace Kamidori.Scripting
{

// Checked arithmetic for the type3 CPU blur fallback (native 481200 / kernel 47CE20), from the user's defensive investigation
// (Doc/BlurFallbackGuard.md) and codex-response-71df0c30/40d6ea5a.
// Native behaviour, preserved by the vanilla path: Length 0 copies (47E670), negative Length is an error return, positive
// Length has no upper check; the kernel dimension is `lea edx,[ecx+ecx+1]` (wraps), half-dimension truncates toward zero,
// the dimension square uses a 32-bit imul and only the final *4 allocation multiply saturates to FFFFFFFF. With Length
// INT_MAX the dimension wraps to -1, no samples are generated, the weight total stays 0 and the first channel normalisation
// `idiv ebx` at 004819DE faults with INT_DIVIDE_BY_ZERO (user-run live test, error dialog C0000094).
// This type only classifies inputs; it does not decide the guarded behaviour (an opt-in mod/compatibility choice still open).
public enum Sys4BlurKernelVerdict
{
    Valid,
    Copy,               // Length 0: native copy path, no kernel
    NegativeLength,     // native error return
    DimensionOverflow,  // 2*Length+1 does not fit signed 32 bits (native wraps)
    SquareOverflow,     // dimension^2 does not fit signed 32 bits (native imul wraps)
    AllocationOverflow, // 4*dimension^2 exceeds 32 bits (native requests FFFFFFFF; allocator outcome unrecovered)
    EmptyKernel         // no generated sample or non-positive total weight: native normalisation would divide by zero
}

public static class Sys4NativeBlurKernelBounds
{
    // The native 32-bit kernel dimension, including its wraparound (lea edx,[ecx+ecx+1]).
    public static int NativeDimension(int length) => unchecked(length + length + 1);

    // Classifies a Length before kernel generation. Wider arithmetic models the native 32-bit steps without overflowing.
    public static Sys4BlurKernelVerdict CheckLength(int length)
    {
        if (length == 0) return Sys4BlurKernelVerdict.Copy;
        if (length < 0) return Sys4BlurKernelVerdict.NegativeLength;
        var dimension = 2L * length + 1;
        if (dimension > int.MaxValue) return Sys4BlurKernelVerdict.DimensionOverflow;
        var square = dimension * dimension;
        if (square > int.MaxValue) return Sys4BlurKernelVerdict.SquareOverflow;
        if (square * 4 > uint.MaxValue) return Sys4BlurKernelVerdict.AllocationOverflow;
        return Sys4BlurKernelVerdict.Valid;
    }

    // Classifies a generated kernel before the integer averaging that native performs without a zero check.
    public static Sys4BlurKernelVerdict CheckKernel(int sampleCount, long weightTotal) =>
        sampleCount > 0 && weightTotal > 0 ? Sys4BlurKernelVerdict.Valid : Sys4BlurKernelVerdict.EmptyKernel;

    // Approximate native allocation: four square arrays of 4-byte entries (before allocator overhead); a work budget, not a limit.
    public static long KernelBytes(int length)
    {
        var dimension = 2L * length + 1;
        return 16 * dimension * dimension;
    }
}
}
