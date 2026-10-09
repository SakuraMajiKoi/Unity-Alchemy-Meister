# Native floor and residue synthesis dependencies

## Dispatch399

Mapping005524C0 selects floor bundles through005BFDD0 and residue bundles through005BFDD8. Its floor inverse1/inverse2 slots are+14/+18; residue inverse is+1C. Public Vorbis1.0 `backends.h` defines the corresponding seven/eight pointer layouts. Numeric file registry snapshots are in audit400; writable live registry values remain unobserved.

Floor type0 file bundle005C620C points to inverse1/2 at00556430/00556560. Type1 bundle005C61F0 points to00555CA0/00555F40. Residue types0/1/2 bundles005C5D90/005C5DB0/005C5DD0 point to00553B70/00553E20/005540F0. This is static dispatch identification, not complete callback semantics or execution.

Read-only exports399 recover the five inverse roots, two floor0 roots, stack-probe entry and security-cookie check, plus relevant direct dependencies. Residue0/1 roots compact active-channel pointers and call shared00553990 with respective decode callbacks00551150/005513E0. Residue2 calls block allocation005474F0, codebook entry00551120 and interleaved vector addition00551690. Floor1 memo00555CA0 depends on bit reads0056EA10, block allocation, integer helper00552A60, codebook entries and point interpolation00554900. Floor1 application00555F40 calls line00554980 and zero-fill00556A50. These remaining dependencies are unassessed for complete bounded execution.

Do not execute the whole mapping/root closure yet. Its indirect callbacks, security/global reads, stack growth, allocations, malformed-packet paths and codebook/table bounds require explicit contracts. Header match or public version resemblance does not establish decoder fidelity.

Readable BIN game-files inventory reports Ogg framing/header counts; those do not establish stream integrity or codec equivalence. OpenMaid `godot/Main.Audio.cs` delegates to `AudioStreamOggVorbis.LoadFromBuffer`; this is a routing reference, not Kamidori numeric proof. No protected text/images/voices were exposed.

## Point/line400–401

Independent raw Capstone/Ghidra audit400 covers pure native point00554900..00554942 and line00554980..00554AD8: **167 instructions/412 bytes**, no calls or external branches. Six table operands, including a LEA-derived pointer, relocate to an exact1024-byte private read-only snapshot. All256 file lookup float entries match pinned public Vorbis1.0. Original table storage is writable; its live values remain unknown.

Point accepts y1 in EAX, y0 in EDX, x in ECX and stack x0/x1. It masks both heights to15 bits, divides the bounded absolute height difference times x offset by positive width, then adds/subtracts from y0. With0≤x0<x1≤1024 and x0≤x≤x1, the maximum product32767×1024=33553408 fits signed32.

Line accepts y1 in ECX and stack x0/x1/y0/output. It uses signed truncating quotient and remainder stepping; valid heights0..255 keep all intermediate lookup indices within endpoints. It multiplies only output[x0..x1); width1 still writes the first sample. Equal endpoints in x would divide by zero and are rejected before invocation. The line does not mask heights.

Owned C accessors include the pinned public `floor1.c` once instead of compiling a second standalone copy. Candidate helpers/table retain their public BSD provenance. Original instructions and data are read only into private memory, never saved or embedded in sources/distribution. Numeric headers carry hashes, ranges and relocations only.

`NativeFloor401Compared` passes **10752 point cases and2744 line cases twice**, **22874112 compared bytes per repeat**: endpoints/midpoints, flags, rising/falling/flat slopes, widths1/2/3/4/5/7/8/15/128/1024, prefix offsets and complete guarded2048-sample buffers. Explicit x87 precision24/53 and MXCSR1F80 preserve caller FXSAVE state. Exact build/source/public/auxiliary identities and protected originals/checkpoints/shipping remain unchanged. Initial static expected-relocation-count assertion7 was corrected to actual6 before execution and retained as failed assumption.

Tier1 covers these changed isolated contracts and their exact raw/public dependency identities; Tier2 dependency review covers the native calling ABI and public helper integration inside the owned oracle. No Assets, managed owners, shipping binary or runtime session changed. Managed/Unity/gameplay/full-regression acceptance remains uncovered; no leaf pass closes those gates.

## Reproduction and next work

Use fresh directories with `Audit-NativeFloor400.py`, `Build-NativeFloor401.ps1` and `Test-NativeFloor401.ps1`. Both exact hidden runs are bounded60seconds and fault termination suppresses error dialogs.

Next recover codebook entry/vector and floor memo bit-reader/allocation contracts, then compare complete owned packet synthesis. Live codec initialization, full PCM, physical audio, persistence, Unity, gameplay16.67ms and C3 acceptance remain open.
