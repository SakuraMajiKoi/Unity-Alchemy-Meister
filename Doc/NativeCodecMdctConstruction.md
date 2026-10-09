# Native MDCT coefficient construction

## Controlled constructor397–398

Audit397 covers 310 instructions across five explicit spans: complete500-byte constructor0054FB10, x87 log argument wrapper00567020, positive-normal SSE2 log prefix0056703E..0056717D, SSE2 floor core00559EC0..00559FA0 and selected ST0-to-EAX truncation fragment00557C39..00557C4B. This bypasses original dispatch globals deliberately; it does not establish their live state.

Only n256/2048 are allowed. Native allocation order requests n bytes for n/4 bit-reversal integers, then5n bytes for n+n/4 float coefficients. Owned callbacks return guarded arrays. The complete20-byte lookup writes n, log2n, trig pointer, bitrev pointer and scale. Table loops and five lookup fields remain native instructions, using exact read-only file snapshots for numeric globals. Live writable native constants remain unknown.

Log receives exactly n then2, positive normal inputs; its exceptional branch is unreachable and redirects to a local trap. Floor receives positive finite8.5/11.5, returns8/11; its exception callback is trapped. Selected truncation consumes integral8/11 from ST0 and returns EAX. Sin/cos use audited finite SSE2 kernels393 with input guards. Their totals are **5n/8 each**: two calls per first-loop iteration and one per second-loop iteration. Callback bridges preserve recovered ST0 versus C stack-double argument contracts.

All copied code spans are hash checked, private RX and separated by trap-filled gaps. Exact snapshot blocks are aligned/read-only; absolute operands and external call targets are checked before relocation. No original allocator, CRT dispatcher, OS import, global state, entrypoint or game process executes. Caller FXSAVE state is restored, including explicit x87 precision24/53 and MXCSR1F80 fixture controls.

`NativeMdctCoefficients398IndexedCompared` passes **4 cases twice**, **27696 compared bytes per repeat**. Full trig/bitrev arrays and normalized scalar fields match public Vorbis1.0; pointer identities, callback counts, canaries and caller controls pass. Original/checkpoint/shipping hashes remain unchanged. No managed/Unity/gameplay run occurred.

## Retained failures and corrected audit

Initial static attempts omitted instruction classifications for FLDZ/CVTTSD2SI and misclassified arithmetic LEA; corrected before execution. First build's count assertion3n/8 was rejected by independent review, corrected to5n/8 and rebuilt before execution; old build never ran.

First reviewed run terminated through its owned exception filter with exit3; no comparison result completed. Generic filter did not retain exception address, so the sole cause remains unproved. Inspection found a concrete audit defect: three log-table MOVAPD operands use a base register plus absolute displacement, rather than an index register. They were missing relocation records. The superseding indexed audit explicitly classifies native0056708B/00567093/0056712D and rejects other nonstack math pointers. EAX&7F0 gives aligned table rows; EDX0/16 gives two aligned rows. All extents fit the snapshot005A57D0..005A64C0. A fresh independently reviewed build with those relocations and improved exception diagnostics passed twice. Earlier audit/build/failure artifacts remain separate and are not acceptance evidence.

## Limits and next dependency

This establishes controlled native constructor arithmetic/sequence with owned allocation, selected math fragments and file snapshots. It does not prove original allocator/CRT/live initialization, complete synthesis/PCM, physical audio, persistence, Unity, gameplay performance or C3 acceptance. Original dispatch selection and actual initialization/decode/rewind precision provenance remain separate gates.

Build and test fresh directories with `Build-NativeMdctCoefficients398.ps1` and `Test-NativeMdctCoefficients398.ps1`. Continue remaining mapping/floor/residue/codebook synthesis before claiming genuine decoder output; bind canonical resource/audio owners and versioned state afterwards.
