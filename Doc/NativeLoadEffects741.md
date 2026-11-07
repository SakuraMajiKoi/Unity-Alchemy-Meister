# Native load image-call and clock evidence741

This continuation identifies previously unknown import/interface calls and joins the image-helper destructor route. It changes research tooling and evidence, not runtime behavior. The verified runtime remains740A; the current user player remains709C. B7, full callback/AE, candidate adoption and shipping save/load remain disabled.

The read-only research MCP identity matched its pinned20-function catalog and native image977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4. The new functions are outside that catalog, so two reviewed fixed Ghidra operations used separate fresh projects. Both passed20synthetic safety checks before execution, repeated their decompiler hashes and retired all four owned processes. No original game process, foreign tool, asset pixels or voices were used. The731OpenMaid/Darkshade comparison and effective SAVE/CALLBACK_LOAD source pins remain applicable; no new script semantics or external implementation were imported.

The fixed PE metadata probe establishes these exact import identities in the unchanged native image:

| IAT slot | Imported API | Relevance |
|---|---|---|
|574210|KERNEL32.ReadFile|Image-header read; its import identity is no longer inferred from an address.|
|574320|USER32.wsprintfA|Renderer/error formatting.|
|574208 /57422C /574234|LocalAlloc /GlobalAlloc /GlobalFree|Separate allocation APIs; do not conflate their ownership.|
|57409C|KERNEL32.LocalFree|Image-helper pixel-buffer release.|
|5740B8|KERNEL32.Sleep|The image path repeatedly supplies zero.|

Sleep(0) can yield to another ready thread and does not imply zero elapsed wall time. Microsoft documents this behavior and distinguishes SleepEx as the alertable API. This narrows the call classification; it does not prove a frozen clock, native timer preservation or complete host-manager noninterference. No timestamp/epoch was synthesized. [Microsoft Sleep documentation](https://learn.microsoft.com/windows/win32/api/synchapi/nf-synchapi-sleep).

The16-byte native GUID at59DF80 matches `IDirectDrawSurface3`. Its ordered SDK interface makes offsets64/80 the Lock/Unlock slots. Native435B80 queries that interface into the same indexed surface owner subsequently used by435E90; native arguments match the wait-enabled lock and null-pointer unlock signatures. This is a static receiver/ABI connection, not an original driver execution or a proof of every error path. [Microsoft SDK header](https://raw.githubusercontent.com/microsoft/win32metadata/main/generation/WinSDK/RecompiledIdlHeaders/um/ddraw.h), observed2026-10-26; the mutable URL is recorded as a dated observation, not a commit-pinned SDK mirror.

Numeric evidence now joins574850's first vtable target403A70 →403A60 →403680. The final helper calls LocalFree on its pixel pointer and clears that pointer. The deleting-destructor wrapper can additionally call556960; its tail55B5EB is still unreviewed. The renderer's type formatter uses shared5C91F0; result formatting uses shared5C9208. Those scratch buffers are explicit ownership observations, not restored gameplay state.

The first renderer-error export contained114instructions and two unresolved indexed jumps. A separately reviewed fixed operation disassembled exactly18+25case pointers, with both byte-index maps independently checked against their bounds. All43targets appear in the expanded497-instruction listing; all its direct branch destinations are listed. It copies/formats error descriptions and has only the identified formatter import call. No error-string bytes were inspected/exported. This closes those named table-coverage holes, not the separate476650error callback.

Across both operations there are nine retained exports and eight distinct final functions:754instructions in their final listings. The repeated renderer listing is not counted twice. The memory-fill/copy exports expose remaining CPU-specific tails55CBB8/55DFC2 and copy-case tables; the delete wrapper exposes55B5EB. Their names/main loops are insufficient to assert complete effects. X10 retains these edges alongside renderer/allocation aliases, other formats/animation and error callbacks. A16/A18/R03 retain the native preservation, pre-load control/host40 and clock-domain dependencies. The complete restoration graph remains unestablished.

Agent verification:19synthetic PE-reader checks cover explicit/fallback import tables, ordinals, bounds, malformed layouts, ambiguous mappings and rejection of bound function addresses as names. Forty operation-safety tests passed across the two operations. Both native jobs passed; input/install/source/research metadata stayed stable and all eight owned processes across the separate jobs retired. Fixed PE/ABI/numeric linkage checks passed, including all43renderer case targets. These are research/tool/component checks. No new Unity player, resumed gameplay or performance sample was run; unchanged740runtime proof is retained rather than rerun.

Four tooling failures are registered and preserved: the PE reader initially rejected a valid omitted lookup table, an OpenMaid source path was wrong, and two literal Windows wildcard paths were passed to rg. The corrected parser passed its checks. No unchanged failure was run more than twice. The wildcard-path error was avoidable and was not repeated further. No native collection failure occurred.

Checklistv35 preserves all113requirements and their separate implementation/component/integration/gameplay stages:34scopedDONE,79outstanding,15blocked. Session79start+0new-0closed=79end. No requirement is completed by these research passes. Named transitive edges and the unestablished graph remain explicit in X10/A16/R03/R07/U04. The earlier startup/2s and frame-budget failures remain open; no new frame measurement or performance acceptance follows.

Agent test:59synthetic tool checks, two fixed native jobs,754final distinct-function instructions and bounded PE/ABI/case-linkage review PASS within the scopes above. Current User test **optional**: existing709CWorkshop Mode System Save/Load pages and return; no new save-resume test is ready. Next actionable step: establish the native pre-load D3/D4/D5 and host40 clock/audio pump contract for the pinned Title caller, retaining the now-named X10 tails/error dependencies before any B7 transfer.
