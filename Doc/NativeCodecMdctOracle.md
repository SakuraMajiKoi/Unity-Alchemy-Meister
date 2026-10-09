# Native MDCT arithmetic oracle

## Static recovery390

The pinned original executable remains inert read-only input. [NativeCodecOracleIsolation](NativeCodecOracleIsolation.md) governs isolation; no original game, PE loader, imports, entrypoint, installed saves, audio, windows or input may be started or accessed by this numeric probe.

Complete native MDCT backward closure:

| Entry | Public-source correspondence | Direct callees |
| --- | --- | --- |
|00550620|`mdct_backward`|005503B0,005504B0|
|005503B0|`mdct_butterflies`|005500E0,00550240,0054FEC0|
|005504B0|`mdct_bitreverse`|none|
|005500E0|first butterfly stage|none|
|00550240|generic butterfly stage|none|
|0054FEC0|32-point butterfly|0054FDC0|
|0054FDC0|16-point butterfly|0054FD10|
|0054FD10|8-point butterfly|none|

Public names describe corroborated operation/call structure, not complete codec revision identity. `Audit-NativeMdct390.py` independently decodes the pinned executable with Capstone5.0.7 and matches all1062 Ghidra instruction addresses/mnemonics/direct control targets across ten body spans,2810 bytes. No listing reaches the500-instruction export limit. All calls target these eight entries; all branches target decoded instructions. No indirect call, OS/FPU-control operation or absolute write is allowed. Four absolute double reads and five operands remain.

The four file snapshots at00574620,0059E788,0059E790,0059E798 decode to0.5 and the public float constants cPI2_8/cPI3_8/cPI1_8 promoted exactly to double. Their original PE sections are writable. Known Ghidra references show reads, but this cannot prove absence of dynamic writes or establish live native values. Audit records `originalSectionWritable=true` and `liveNativeValueKnown=false`. The first immutable-section assertion failure is retained in `NativeMdct390Rejected`; the earlier snapshot audit used ambiguous “immutable” wording and remains historical, superseded by `NativeMdct390ExplicitSnapshotAudit`.

## Scoped helper391 argument and relocation proof

The owned helper copies only the ten separately hash-checked spans into an anonymous cluster at their original relative offsets. All unaudited gaps contain trap bytes. Direct relative calls/branches retain identical displacement. Only the five audited absolute double-read operands are redirected, after checking their original displacement, to four byte-exact hash-checked **file snapshot inputs** in separately allocated read-only memory. Code is RX; snapshots are read-only. No original writable globals are adopted, and live-value knownness is not inferred.

Lookup ABI is20 bytes, trig pointer+8, bitreverse pointer+12. Public `mdct_init` constructs explicitly owned synthetic tables at selected precision; it is not an execution or proof of native initialization. Supported fixtures have n256/log2n8 or n2048/log2n11. Trig capacity is n+n/4; bitreverse capacity n/4, with each pair index validated0..n/2-2. Native reads use those owned arrays only. The helper checks lookup/table immutability after each comparison.

Initial rotation reads n/2 input samples and writes the second output half. Butterfly calls receive points n/2; the first/generic stages subdivide that region into bounded power-of-two blocks and finish with32/16/8-point blocks. Bitreverse indices address adjacent pairs in the second half; output and trig walks consume at most n/2 and n/4 entries respectively. Final rotations/copies publish n output samples. The2048-sample array has16 canaries at each end; the entire unused suffix beyond n must remain canary-valued. Both separate input/output and in-place aliasing are explicit fixture cases.

Comparisons cover two nearest24/53 x87 contexts, two sizes, separate/aliased buffers and32 finite sample seeds =256 cases per repeat. Full x87/SSE environment is saved/restored with aligned FXSAVE/FXRSTOR; caller control word and clear direction flag are checked. Protected identities and the exact fresh source/audit/header/binary hashes are verified. Owned hidden helper timeout is60 seconds and faults terminate without popups. Renamed prior overlap entrypoint is never called.

`NativeMdct391CLinkageBuild` succeeded; after independent safety review and primary verification, `NativeMdct391Compared` passes256 cases twice,2129920 raw float bytes per repeat. Inputs/lookup/tables/canaries and protected original/checkpoint/shipping hashes remain unchanged. Earlier C++ header linkage build failure is retained; no original MDCT instructions executed during either build. Runner summary calls this a “leaf”; the actual reviewed workload is the eight-function call closure described above. This arithmetic comparison cannot establish native table construction, live constant/thread context, whole synthesis/PCM, physical audio, persistence, managed/Unity integration, performance or C3 acceptance.

```powershell
python Tools/Automation/Audit-NativeMdct390.py --output Tools/Artifacts/CombatC3Animated/FRESH_AUDIT/audit.json
& Tools/Automation/Build-NativeMdct391.ps1 -ArtifactDirectory Tools/Artifacts/CombatC3Animated/FRESH_BUILD
& Tools/Automation/Test-NativeMdct391.ps1 -PreparedDirectory Tools/Artifacts/CombatC3Animated/FRESH_BUILD -ArtifactDirectory Tools/Artifacts/CombatC3Animated/FRESH_RUN
```

Execution requires complete independent safety review of these arguments, call closure, snapshots and relocation steps. No broader native routine is authorized by this scoped audit.
