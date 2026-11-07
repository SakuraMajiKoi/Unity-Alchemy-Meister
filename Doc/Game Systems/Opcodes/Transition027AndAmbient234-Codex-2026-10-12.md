# Native advances for027 and234

Partial research under native input SHA256 `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`. Earlier handler/framing/effective BIN findings remain in [the scenario request evidence](scenario-requests-codex-f1c17d4d42b54a61a266b08226d36092/Findings.md). No original executable or Claude tests were run. No verified-opcode, runtime or visual acceptance is promoted.

##027 selected transition mode7

[Reviewed R3 operation](../ToolingIsolation/TrustedGhidra/CodexOpcodeWorkersR3/OperatingMode.md) completed in [fresh attempt](../ToolingIsolation/Attempts/f1b140934f3f4dfa8f0394bd76d74d7c/result.json). [Fresh primary-byte checks](numeric-identity-codex-5d01ffa5e87241bd8110545864b0211b/result.json) compare4668 unique instruction addresses directly with the pinned executable; eight narrow annotation checks pass. This is numeric extraction, not original execution or independent instruction-decoder proof. Setup's computed tables remain unresolved in R3; tick table43F068 has twelve independently pinned seeds. Importer warnings and all earlier failures remain retained.

Authentic SC1050 selects4th operand3, hence native mode7 (selector+4); count64, timer40. On the branch where global engine+9D738 equals1, tick43D6B0 dispatches mode7 at43DDDD. Unlike mode8/9 it does not advance per-strip counters at202C. Let state ownerS hold left/top/right/bottom at2000/2004/2008/200C, countN at2020, shared progressP at1FB8, sourceID at1FC0, and tick argumentr:

- Increment P by wrapped32(r+1).
- Compute H=wrapped32(bottom-top), interpreted signed, and q=IDIV(H,N), truncating toward zero. Native divide0 and quotient overflow are possible; no local guard precedes this tick division.
- Compare signedP with signedq; if P>=q, storeP=q and return pending0 after presentation. Otherwise pending1. Signed comparison and wrap matter even for positive counts.
- Before each strip i=0..N-1, set source RECT `(left, bottom-q*i-P, right, bottom-q*i)` at2010..201C. Draw position is `(float32(left+offsetX), float32(bottom-q*i-P+offsetY), +0)`, with wrapped integer intermediates, x87 addition and float32 stores. All strips use the sameP; no staggered per-strip age is present in this branch. Offsets originate from477350 only when managerB61C==0; otherwise initialized zero. They are captured before the draw loop.
- Call481CC0 and47B370 before drawing; draw47DAC0 receives sourceID, RECT and position; then47B510,484070 and478160 run at the common tail. Their device/source/clip/window/present failures remain separate contracts. Returned pending is the local byte, not proof a physical image was shown.

[Prepared progress projection](transition027-progress-codex-902ce8cddb3e4b6ebe0a40d988885657/result.json) checks1380 successful native-row projections and300 expected integer-divide exceptions against independent signed/wrapped equations. It stops before helpers at43DE0C. Counter boundary/negative height/count fixtures are arithmetic evidence, not proof setup admits those states. Existing retained setup assembly maps mode7 to43D07B: require exact signed H/N remainder zero; nonzero takes diagnostic path43D08E; success resets1FB8 and presents. This archived numeric path is not freshly closed by R3's unresolved setup dispatch. Other global-engine branches and modes remain open.

Handler41B070 still reads selector4 twice, duration/count3 conditionally, ID1, then selector4/count3/ID1 for timed setup; only successful setup reads timer2 and activates VM bit10/timer44C8C0. Invalid selector and returning diagnostics retain previous uncertainty. Timed transition is not an ordinary animation clock; timer producer/cancellation/input/save-replay and full renderer are unjoined.

##234 cyclic rotation consumer

Bounded read-only independent review identifies consumer47A400, body47A400..47B101, through outer486D50 -> copied-record4864E0 ->47A400. The existing185-word copied-record draw calls finite79170 first, then ambient47A400, and commits after the draw callback returns. Direct native exports and existing independent integer/rational24 evidence are reused by current hashes; they were not rerun here.

Setter485ED0 sets flag4, clears only start214, stores raw period228 and axis floats244/248/24C; ensure/accessor and dirtyB574 follow the previously published handler contract. This setter does not activate ordinary bit1. Ambient consumer's rotation block47AAF6..47AB8D:

- Signed period<=0 skips this rotation block. This branch is visible in numeric assembly; existing whole-channel numerical oracle covers positive periods only, so broader zero/negative-period lifecycle is not accepted.
- If start214 is zero, assign current managerB56C. Clock zero remains the sentinel.
- `phase = uint32(now-start) % uint32(period)` using unsigned DIV.
- `degrees = uint32(phase*360) / uint32(period)` using low32 IMUL followed by unsigned DIV. Integer degree quantization and product wrap are native; do not use a smooth floating phase angle.
- FILD interprets the computed degree word as signed32, multiplies by native double57FDD0=`3.1415927410125732`, divides by double57CC70=`180.0`, materializes float32 radians, then calls492E60 with axis244. Append the generated matrix via492265 and set managerB574=1. No finite PendingB57C is raised by this ambient channel and no finite endpoint retirement exists here.

Existing [ambient oracle report](../../../Tools/Artifacts/CombatC3Animated/NativeRecordAmbient226/x86/oracle-report.json) records2048 cases/503808 word checks/two identical outputs, explicitly supplied clocks and positive periods. [Ambient acceptance](../../../Tools/Artifacts/CombatC3Animated/NativeRecordAmbient226Acceptance.json) records prepared shared/current-Unity checks; it is historical evidence under its recorded source/domain, not a fresh current runtime result. Native CPU trig/normalization witnesses are not independent transcendental or physical projected-draw proofs.

Remaining boundaries: invalid/foreign owners, ordinary-tree initialization/allocation/error/unwind; complete float reader and exceptional axis/FPU/trig domains; captured live clock producer and save/replay ownership; mode2 IDs20..29 perspective/decomposition; resource/target/window/device/source retirement and actual transformed rendering. Positive-period arithmetic evidence does not close these dependencies or full opcode semantics.
