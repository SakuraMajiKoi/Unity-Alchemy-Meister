# Blur CPU-fallback divide-by-zero: port status and guard requirements

Source: the user's defensive investigation report (2026-10-13, "Defensive blur arithmetic investigation"), done in a separate workspace on `age.exe` SHA-256 `977923a7…84f4`, the same executable the port's research pins. Supporting native facts come from research responses `codex-response-71df0c30`, `d8789d6d` and `40d6ea5a` (request `claude-request-5b7dbdb4`).

## The native defect

The type-3 blur consumer `486D50` uses the shader path normally. Its CPU fallback `481200` handles Length as follows:
- Length 0 is treated as a copy (`47E670`);
- a negative Length is reported as an error;
- a positive Length has no upper check.

The directional kernel dimension is computed as `lea edx,[ecx+ecx+1]`, which wraps at 32 bits. With Length `INT_MAX` the dimension becomes −1. Kernel helper `47CE20` then generates no samples and the weight total stays 0. The caller's integer normalisation `idiv ebx` at `004819DE` has no zero check.

In the user's controlled live test, two bounded changes forced the CPU fallback and directional mode 0: an edited test copy of `AIM.BIN` set both Length endpoints to `INT_MAX`. The engine's error dialog then showed `C0000094 (INT_DIVIDE_BY_ZERO)` at `EXEC_ADDRESS=4819DE` with `EBX=0`, twice: answering Yes repeated the same fault.

What is not established:
- natural reachability in the unmodified game (authored Length endpoints are 100→0 immediates or local integers);
- save effects;
- a practical upper Length limit;
- the radial mode-1 behaviour.

## Port status

The port cannot reach this fault today:
- The managed runtime draws type-3 blurs only through the native shader techniques (milestone 522), which have no integer normalisation. That draw isn't wired into the route yet; it waits on `claude-request-c06bce5d`.
- The CPU fallback `481200` is not implemented. A path needing it fails closed, as an unsupported route, instead of dividing.

So there is nothing to guard yet. Adding a guard to the shader path would change correct native behaviour.

## Implemented now

[Sys4NativeBlurKernelBounds.cs](../Ported%20Game/Assets/Scripts/Sys4NativeBlurKernelBounds.cs) implements the investigation's requirements as checked, wider arithmetic, ready for the fallback. It classifies a Length as one of:

| Verdict | Condition |
|---|---|
| `Copy` | Length 0 (native copy path) |
| `NegativeLength` | negative Length (native error return) |
| `DimensionOverflow` | `2L+1` doesn't fit 32 bits (Length > 1,073,741,823; this is where `INT_MAX` falls) |
| `SquareOverflow` | the dimension squared doesn't fit 32 bits (dimension > 46,340) |
| `AllocationOverflow` | `4·dim²` exceeds 32 bits, so native requests `FFFFFFFF` (Length 16,384 to 23,169) |
| `Valid` | none of the above |

It also rejects an empty kernel (no sample, or a non-positive weight total) before any averaging.

`NativeDimension` reproduces the native wrapped value for the vanilla path. Checks are in the `--mod-system` probe tests, including the boundaries 16,383/16,384, 23,169/23,170 and 1,073,741,823, and AIM's authored Length 100.

## Requirements for the future fallback implementation

- **Vanilla (default) reproduces native behaviour.** That includes the wrapped dimension, the skipped sample loops and the zero-denominator fault. The native error-dialog and continuation behaviour after `C0000094` is not recovered, so vanilla must stop fail-closed with the native fault identity rather than invent a result.
- **The guard is an opt-in mod/compatibility layer**, off by default and selected through the mod system once it gains options. When enabled, it uses `Sys4NativeBlurKernelBounds`:
  - zero stays the copy case;
  - negative stays the native error;
  - overflowing or empty kernels never reach averaging.
- **The guarded outcome is still a decision to make**, for example skip the blur or copy the source unblurred. It must be documented and tested as a divergence.
- **Validate every value**, not just the endpoints: interpolated values too, because the consumer's signed timing and endpoint-difference arithmetic produce intermediate Lengths.
- **Respect a work budget.** About `16·dim²` bytes plus per-pixel work, so even valid Lengths far below the arithmetic ceilings can be impractical. No universal safe maximum is established.
