# Native codec CRT context

## Static initializer394

Native0055E2EA..0055E2F9 is five instructions/16 bytes: push feature10, call IAT00574164, store raw BOOL EAX to005CE844, clear EAX and return. Independent raw PE import parsing identifies **Kernel32!IsProcessorFeaturePresent** at that IAT slot. Feature10 is the Windows SDK `PF_XMMI64_INSTRUCTIONS_AVAILABLE` constant.

Native `__cinit`0055C267 first handles its optional floating initializer, then calls `__initterm_e`0055C243 with begin00574448/end00574464. The exclusive-end range contains seven cells; cell00574454 points to0055E2EA. `__initterm_e` skips null cells, advances four bytes after each callback and stops on nonzero callback result. The SSE initializer returns0, so it does not stop that walk.

Flag005CE844 is in a PE zero-filled virtual section tail: raw76800 versus virtual106496 bytes. Its initial image zero has **PE loader provenance**, not raw-file-byte provenance. Earlier `NativeCodecCoefficientMath` phrasing “File005CE844 starts0” refers to the Ghidra initial image word; this section provides the precise storage distinction. The first raw-file-reader assertion failure is retained. Neither initial zero nor static table membership alone establishes the later live value or that the original process executed its CRT startup.

Known Ghidra references contain this one explicit store plus wrapper reads. Absence of additional references is not proof against dynamic/external writes. Original file, initializer and game process remain unmodified and unexecuted. Static evidence is `NativeCoefficient394ZeroFillAudit`, with exports in `NativeCoefficient394Initializer`, `NativeCoefficient394InitTerm`, `NativeCoefficient394DispatchGlobals` and the bounded instruction window.

## Owned host observation

`owned_sse_feature_probe.cpp` calls the typed Windows API with the SDK enum, statically checked against native feature10. `OwnedSseFeature394` builds fresh x86 and x64 helpers and runs each twice hidden with exact source/binary/timestamp verification and bounded timeout. All four observations return raw BOOL **1**. Protected original/checkpoint/shipping hashes remain unchanged. No original instructions/CRT/global/game, audio, input, windows, AppData or saves are accessed.

This observes this host's API result; it is not a capture of original005CE844. It supports the recovered initializer's predicate input on this host. Canonical ownership must execute/record the recovered initialization contract in the fresh port startup, preserve raw BOOL and knownness, and version its provenance. Never replace it with a guessed default, normalize unrelated raw values or import legacy checkpoint state as initialization.

## Arithmetic profile consequences

For every reached native CRT math call, retain the relevant observed raw SSE flag, x87 control word and MXCSR. The dispatch predicate uses nonzero raw flag, x87 exception masks7F and MXCSR control mask7F80 equal1F80. The native predicate ignores DAZ bit6 and sticky status bits; explicit comparison fixtures separately specify DAZ/FTZ. Undefined observations cannot be seeded from successful helper fixtures.

CRT startup53-bit precision, subsequent graphics/device changes and later worker context are separate owners. Initial synchronous sound preparation and later worker decode may run at different precisions, and a loop rewind can reconstruct coefficient state in the worker's context. Any precomputed PCM/cache key must include the actual initialization/decode context and lifecycle; caching one hypothetical whole-stream result cannot substitute for that sequence. Full producer/save/replay state must preserve this provenance alongside cursor, decoder and readiness state.

The prior overlap386, window389, MDCT391 and SSE trig393 arithmetic comparisons remain independently scoped. This initializer/API evidence adds no complete coefficient/synthesis/PCM, physical audio, managed/Unity integration, performance or C3 acceptance. Next compare complete coefficient construction in explicit recovered profiles, then bind real decoder/resource/audio ownership on canonical startup.

```powershell
python Tools/Automation/Audit-NativeCrtSse394.py --output Tools/Artifacts/CombatC3Animated/FRESH_AUDIT/audit.json
& Tools/Automation/Test-OwnedSseFeature394.ps1 -ArtifactDirectory Tools/Artifacts/CombatC3Animated/FRESH_HOST
```
