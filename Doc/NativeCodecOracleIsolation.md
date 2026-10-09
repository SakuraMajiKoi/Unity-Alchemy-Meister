# Isolated native codec arithmetic oracle

## Scope and authorization

Workspace rules grant read-only research/runtime access to original files and require any original execution to be demonstrably non-mutating. This oracle reads the pinned original executable as inert bytes, copies only one fully audited arithmetic function into anonymous memory and supplies bounded synthetic state. It never loads the PE, resolves its imports, invokes entrypoint/TLS/CRT initialization, starts the original game, accesses installed/AppData saves, or sends audio/input/window operations. No original bytes or proprietary source are embedded in tracked code or distributed. This is a numeric probe, not a production codec or a full native-save/PCM fidelity claim.

## Overlap leaf385 safety evidence

Original SHA256: `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. Leaf00547C40..00548278 is1593 bytes at immutable PE raw offset1339456; SHA256 `0AE349F1833CE7438E1677C8E3F681A12416C9870CCD3E7B9D3BBA563D45DE3E`.

Original378 export stops after500 instructions and is insufficient for whole-function safety. Fresh385 complete/tail listings combine576 distinct instructions. Independent Capstone5.0.7 decoding of the actual pinned file bytes matches every address/mnemonic/branch destination and covers all1593 bytes. Allowed instructions are integer/stack/branch and x87 FLD/FADD/FSTP. No calls, indirect/outside branches, absolute/global/segment memory, FPU control/environment or OS instructions. Six index-only LEAs compute integers without memory dereference; initial overly broad no-base assertion failure is retained. Static audit does not by itself prove safe arguments.

## Bounded owned argument graph386

The driver uses public1.0 x86 structures, with compile-time112-byte DSP/block and key offsets matching379. All initialization belongs to explicit synthetic fixtures; zeroed fields do not claim original constructor knownness. `DSP.vi → Info.codec_setup` and `Block.vd → DSP` point exclusively to owned structures. Each has exactly two channels; block-size entries256/2048, current/previous window indices0/1 and center0/1024 are validated before calls. Input/output arrays have2048 usable floats plus16 canaries on each side. Source samples use deterministic finite raw float patterns, not game RNG or media.

For each overlap branch, previous center is0 or1024; large addition/copy touches at most1024 floats per half-buffer, short additions128. Mixed-window start offsets are bounded within those2048 floats. Copy sources use half current block128/1024 plus at most that same half, within2048. Granule/sequence/error paths only update integer metadata after the bounded sample loops; selected64-bit positions are far from signed64 overflow. Pending unread PCM exercises early rejection; fresh/consumed states cover successful publication. No pointer graph supplied by external saves or original heap is adopted.

The driver compares raw DSP state (normalizing only independently allocated pointer addresses), entire output arrays and return statuses against public candidate `vorbis_synthesis_blockin`. It also verifies original input arrays/block/info/setup remain unchanged and all canaries survive. No primitive family beyond this exact span is authorized by this audit; any expansion needs a fresh complete audit and bounded argument proof.

## Host isolation and execution

Build uses pinned public sources and exact fresh x86 MSVC binary. Private code transitions from RW to RX and is hash-checked before invocation. Complete x87/SSE environment is saved/restored with aligned FXSAVE/FXRSTOR; explicit nearest24/53 control words mask floating exceptions for the fixture. The leaf may change owned x87 status but cannot leak it into the caller. Hidden helper has error mode0x8003, a terminating exception handler and60-second owned-process timeout; a fault must not create a user pop-up or continue with uncertain state. Protected original/checkpoint/shipping identities are checked before and after.

Commands:

```powershell
python Tools/Automation/Audit-NativeOverlap385.py --output Tools/Artifacts/CombatC3Animated/FRESH/audit.json
& Tools/Automation/Build-NativeOverlap386.ps1 -ArtifactDirectory Tools/Artifacts/CombatC3Animated/FRESH_BUILD
& Tools/Automation/Test-NativeOverlap386.ps1 -PreparedDirectory Tools/Artifacts/CombatC3Animated/FRESH_BUILD -ArtifactDirectory Tools/Artifacts/CombatC3Animated/FRESH_RUN
```

Build-only does not execute original code. Execution requires the reviewed exact source/audit/binary identities and pointer bounds above.864 fixture cases cover two precision contexts, four window combinations, two center locations, three PCM states, six granule modes and three sequence modes, twice. A pass establishes only original overlap arithmetic/state on those synthetic cases, not complete original synthesis/compiler/CRT/FPU-thread context, native streams, physical audio, Unity, save/replay or C3 acceptance.

## Completed386 result

Independent read-only pre-execution review found no concrete blocker; primary independently verified raw bytes/control flow and bounded arguments. `NativeOverlap386ComparedTimestamp` passes864 cases twice, comparing14473728 DSP/output bytes per repeat. Inputs/block/info/setup and PCM canaries remain unchanged; caller control word027F and full x87/SSE environment are restored. The audited leaf contains no SIMD instructions and helper uses `/arch:IA32`; no AVX-state preservation is claimed or needed by this workload. Protected original/checkpoint/shipping hashes remain unchanged. No original PE or game process starts.

Retained failures: raw audit initially rejected six index-only LEA arithmetic operands; C-header member named `class` failed C++ compilation, fixed with a spelling-only include macro preserving ABI; timestamp guard compared an ISO string with PowerShell's deserialized DateTime and rejected an identical hash/instant, fixed using UTC ticks. These attempts executed no original code. Build identity and protected hashes were checked again before the reviewed exact binary ran. Evidence: `NativeOverlap386Acceptance.json`. C3 remains open; other codec/math/physical audio/persistence/runtime gates are unchanged.
