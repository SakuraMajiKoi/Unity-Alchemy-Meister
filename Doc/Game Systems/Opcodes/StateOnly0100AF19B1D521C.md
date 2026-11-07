# Native state-only handlers010,0AF,19B,1D5,21C

[Proof](state-only-01/result.json): **PASS960 prepared states**, with complete freshly decoded original handler windows and independent expected state/write-order equations. [Reproducer](audit_state_only_handlers.py). These are opcode-specific native contracts; field lifecycle meaning, dispatcher behavior and actual implementation remain separate. Every handler returns normally on prepared valid VM/frame memory and calls no helper, reads no authored operand and draws no RNG.

All five first compute the current frame from `VM+57FA0` using120-byte stride, then write its marker at `VM+58014+120*frame`. They have no prior-marker gate. Ordered later writes are shown below. Masks preserve all unrelated bits.

| Opcode | Handler | Exact ordered writes after frame lookup |
|---|---|---|
|010|416AB0|Frame marker9 only|
|0AF|416DD0|Frame marker1 only; **exact same registered handler as1A8**|
|19B|416CE0|Frame marker1; clear bit27 atVM+A5198; zeroVM+13DC; zeroVM+5938C; zeroVM+71F28|
|1D5|417430|Frame marker1; write1 atVM+14934|
|21C|417DF0|Frame marker1; set bit10 atVM+A5198|

19B leaves EAX0;1D5 leaves EAX1. All preserve ECX and the nonvolatile registers without stack work. The proof checks full prepared memory equality, adjacent guard words, exact write order and absence of reads from synthetic operand memory. Cases cross frames0/1/7/39, six flag patterns and eight previous marker/field values. Handler fetch/RET itself is decoded, not executed by the original process.

**Verified:** the listed state effects and alias, complete handler instruction coverage on prepared states, absence of opcode-specific calls/branches/operand reads. **Strong inference:** A5198 is a shared bitfield;19B resets three separate scalar storage locations. **Unknown:** names/lifecycle of those fields and bit27/bit10, purpose of marker9 or14934, scheduling/advance/caller interpretation, malformed-address faults and runtime implementation. No label such as “begin game,” “reset all state” or “enable input” is adopted as a verified behavior name merely from a catalog or runtime claim.

The [fresh numerical site audit](numeric-sites-01/result.json) found21C in the12 selected normal game-system scripts. It did not find010/0AF/19B/1D5 there; that is sample absence, not whole-corpus absence. Retained corpus counts/arity/labels are copied separately into the proof as provenance metadata, not promoted to semantic evidence. Do not fabricate authored call sites for the unobserved rows. Exports may lack a function definition for1D5; its independently decoded native start and RET establish this complete straight-line handler window.

Reproduce: `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_state_only_handlers.py" <new-run>`. Site evidence: `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_numeric_opcode_sites.py" <new-run>`.
