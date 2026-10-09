# Native codec window application oracle

## Scope and safety

This extends the isolated arithmetic method in [NativeCodecOracleIsolation](NativeCodecOracleIsolation.md) to one separately audited window application leaf. It reads the immutable executable as inert bytes; it does not load the PE, run the original game, resolve imports or use original globals. No original code bytes are embedded in tracked source. Installed saves, reference files, audio, input and windows are untouched.

Original SHA256 is `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. Numeric registry387 identifies mapping inverse005524C0. Its calls identify MDCT backward00550620 and window application0054F920; mapping inverse itself is **not** authorized for execution: it uses allocation, indirect floor/residue callbacks and CRT dependencies. Window coefficient construction0054F880 and MDCT initialization0054FB10 likewise remain unassessed for isolated execution.

Audit388 covers all191 instructions and493 bytes of0054F920..0054FB0C, raw offset1371424, leaf SHA256 `96C21BAB2AECD6C1A1DB1718A7524F91FFBC1A539F142DF1A43DE5B90646DD48`. Independent Capstone5.0.7 decoding matches the complete Ghidra listing. There are no calls, indirect/external branches, absolute globals, FPU control or OS operations. Two `REP STOSD ES:EDI` operations at0054F9BE/0054FB04 require additional argument and processor preconditions; the earlier rejection is retained.

## Owned argument proof

The helper requires matching nonzero DS/ES and a clear direction flag before execution. Both block sizes are fixed synthetic256/2048, and previous/current/next indices must be0/1. Short windows force both neighbor sizes short. For current size n and effective neighbor sizes left/right, intervals are:

```
leftBegin  = n/4 - left/4
leftEnd    = leftBegin + left/2
rightBegin = n/2 + n/4 - right/4
rightEnd   = rightBegin + right/2
0 <= leftBegin <= leftEnd <= rightBegin <= rightEnd <= n <= 2048
```

Zero fills and multiplication destinations are therefore within the owned2048-float sample array. Coefficient reads use owned1024-float rows. Sixteen canaries guard each sample-array end. All samples are finite synthetic raw floats; coefficients are exact binary fractions in[0,1], not native sine-generated windows or game media. Inputs and coefficient/size arrays are checked unchanged.

Only the pinned493-byte span is copied into anonymous RW memory, then published RX. The renamed previous oracle entrypoint is compiled only to reuse owned helper functions and is never called. Explicit nearest24/53 x87 contexts use complete aligned FXSAVE/FXRSTOR restoration; control word and direction flag are checked. The hidden owned helper has error mode0x8003, terminating fault handling and a60-second timeout. Exact build/source/audit/public-source/protected-file identities are checked before execution.

## Result and limits

`NativeWindow389Compared` passes512 cases twice: two precision contexts, eight previous/current/next combinations and32 finite sample/coefficient seeds. Each repeat compares4259840 bytes against public Vorbis1.0 `_vorbis_apply_window`. Whole sample arrays match exactly, coefficient/size inputs and canaries remain unchanged, caller numeric context is restored, and protected original/checkpoint/shipping hashes are unchanged.

This proves this window application on bounded synthetic inputs. It does not establish original coefficient construction, MDCT, full synthesis/PCM, compiler/CRT/thread context, physical audio, managed/Unity integration, persistence, gameplay performance or C3 acceptance. The production factory remains uninstalled.

```powershell
python Tools/Automation/Audit-NativeWindow388.py --output Tools/Artifacts/CombatC3Animated/FRESH_AUDIT/audit.json
& Tools/Automation/Build-NativeWindow389.ps1 -ArtifactDirectory Tools/Artifacts/CombatC3Animated/FRESH_BUILD
& Tools/Automation/Test-NativeWindow389.ps1 -PreparedDirectory Tools/Artifacts/CombatC3Animated/FRESH_BUILD -ArtifactDirectory Tools/Artifacts/CombatC3Animated/FRESH_RUN
```

Audit and build alone execute no original instructions. Expansion to any other function requires its own complete call/memory audit, bounded argument proof and reviewed exact helper identity.
