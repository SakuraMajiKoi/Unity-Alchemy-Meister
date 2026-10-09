# Native codec coefficient math

## Native dependencies and unknowns392

Window builder0054F880 calls allocation/free and sine00559650. MDCT initialization0054FB10 additionally calls allocation, cosine00559520, log00559C20, rounding00559E80 and truncation00557C30. Neither original initializer has been executed by these probes. Allocators, live global state, CRT exceptional paths and original initialization remain outside the existing arithmetic permit.

Sine/cosine wrappers use SSE2 only if runtime global005CE844 is nonzero, MXCSR masked/nearest control bits match1F80, and the x87 exception-mask bits match7F. Otherwise they enter x87 paths with FSIN/FCOS, temporary control-word changes, range reduction and CRT exception globals/helpers. The wrapper predicate does not constrain DAZ; deterministic fixtures must specify it. CPU support or an executable file value does not establish original live branch selection.

Public Vorbis1.0 `os.h` defines M_PI as **3.1415926536f**. Native window0054F8CE reads0057FDD0 as double **3.1415927410125732**, exactly that float promoted to double. The first double-precision-pi assumption failed and is retained. Native005816F8 likewise holds the corresponding half-pi. Replacing these with full double-precision pi would change the coefficient contract.

Readable `Docs/kamidori-game-files-analysis.md` inventories Ogg signatures but explicitly does not establish codec fidelity. OpenMaid `godot/Main.Audio.cs` uses Godot `AudioStreamOggVorbis.LoadFromBuffer`; that is a reference for routing, not an independent oracle for this native CRT/precision path. Relevant public source, effective binary identity and native numeric evidence remain authoritative; protected media were not inspected or auditioned.

## Finite SSE2 arithmetic isolation

Audit `NativeSseTrig392FloatPiAudit` covers four complete spans: x87 argument wrappers00566640/005667F0 and SSE2 cosine/sine cores0056665E/0056680E. Capstone5.0.7 independently matches all201 instructions/868 bytes, two direct wrapper-to-core calls,24 absolute data/address operands and two external large-input exits.

For finite absolute input bounded by named native float pi, sign-stripped upper16 IEEE754 bits h are0..4009. If h>=3030, h-3030<=0FD9<=10C5, so unsigned JA to the small/large-input split is false. Otherwise subtraction wraps to a negative signed16 value; comparison subtracts10C5 without signed overflow, so JG to the large-input exit is false. Zero is included. This proof applies to the guarded domain only; no generic exceptional-input coverage is claimed.

Each core indexes64 rows of32 bytes using a reduction index masked with3F then shifted5. Row reads are within offsets0..31. Cosine snapshot005A3C90..005A4528 contains its2048-byte table and all referenced constants; sine005A4540..005A4DC8 does likewise. Original sections are writable; file snapshots are explicit inputs and live values stay unknown. Owned storage preserves16-byte alignment and original relative offsets, is hash-checked and made read-only.

The helper reads the original PE as inert bytes, copies only audited code spans into anonymous memory with trap-filled gaps, preserves relative calls, and redirects only audited absolute data operands. The two unreachable external JMP operands target a local trap as a fail-closed guard. It does not load/start the PE, touch original globals, call CRT exceptions/allocators, start the game, or access audio/input/windows/AppData/saves. No original code/table payloads are stored in tracked source; generated headers contain numeric span/hash/operand metadata only. The old overlap entrypoint compiled for owned helper reuse is never invoked.

Each invocation validates finite |x|<=named pi. Explicit x87 nearest24/53 and MXCSR1F80 mask exceptions and disable DAZ/FTZ; aligned FXSAVE/FXRSTOR restores complete caller x87/SSE state. Processor control bits are checked after calls. Exact build/source/header/audit/public/protected identities are pinned; the hidden owned helper has60-second timeout and popup-suppressed terminating fault handling.

## Completed393 comparison

After independent safety review and primary verification, `NativeTrig393Compared` passes **62732 cases twice**,15683 inputs each over both precision contexts and both functions. Inputs include signed zero, finite signed dyadics and public MDCT/window formula arguments for sizes256/2048 at both precisions. Rounded float outputs match current public CRT `sin`/`cos` exactly. Each report also records **zero raw double differences** on this dataset; no general double-math equivalence is inferred. Caller context and protected original/checkpoint/shipping hashes remain unchanged.

This is one explicit SSE2/file-snapshot profile. It does not establish original live wrapper selection, live constants, x87 fallback, whole coefficient construction, complete synthesis/PCM, physical audio, persistence, managed/Unity integration, gameplay performance or C3 acceptance. Earlier static audit without named-pi metadata remains historical; wrong double-pi failure remains retained.

```powershell
python Tools/Automation/Audit-NativeSseTrig392.py --output Tools/Artifacts/CombatC3Animated/FRESH_AUDIT/audit.json
& Tools/Automation/Build-NativeTrig393.ps1 -ArtifactDirectory Tools/Artifacts/CombatC3Animated/FRESH_BUILD
& Tools/Automation/Test-NativeTrig393.ps1 -PreparedDirectory Tools/Artifacts/CombatC3Animated/FRESH_BUILD -ArtifactDirectory Tools/Artifacts/CombatC3Animated/FRESH_RUN
```

## Next evidence boundary

Recover writes/initialization of005CE844, CRT control/exception state and coefficient initialization. File005CE844 starts0; static reference394 finds a write at0055E2F2 with no recovered enclosing function. This cannot yet identify live SSE selection. Keep branch profiles explicit until the actual canonical initialization and worker/main contexts are recovered. Then compare full coefficient arrays and remaining synthesis before canonical audio/persistence activation.
