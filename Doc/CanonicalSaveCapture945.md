# Authored Workshop Save capture945

Continued by [948/954](CanonicalSavePacket954.md): a complete save image in memory, its reload, and the same route in Town.

Implementation scope: an opt-in agent diagnostic follows Title → original SAVE32 → Workshop Mode → System → Save → empty slot0 → authored confirmation. It pauses at SAVE17529 opcode19E, byte33F0, before that command's effects. It stages only the current value/frame subset in memory and retires the held session. It never exports a gameplay packet, writes a slot, resumes an incomplete commit or enables shipping saving. Actual Unity staging is verified for the scope recorded below.

The pause unwinds the existing VM execution and native integer-pin leases. Staging uses the existing exclusive owner-capture lease; synchronous instruction-observer capture still refuses before writing caller bytes. The same host pass remains paused, including repeated polls, with no new manager/input/audio/clock advancement. The native cutoff selects the suspended Workshop context and its authenticated restored ancestor. The deeper System/SAVE owners are excluded; the value graph is rebound to the cutoff with global/context aliases and knownness retained. The full native packet, fresh candidate reconstruction and gameplay restart remain independent open requirements.

The new selected-row policy is inside the normal production input bridge, shared by injected and window input. It admits page/cancel and row0 only in Workshop Save mode/page0. Every exceptional SAVE effect separately requires the selected slot to remain empty; source identities, offsets and operands are checked. Existing listing/load policies retain their guards. Slot clear/copy/move/load/postcommit and unlisted child calls remain refused. Opcode32 at2F14 has an explicit quarantine substitution: its freshly created target stays black; framebuffer2 is never read/copied/exported. This is a documented diagnostic divergence, not native opcode32 or thumbnail persistence acceptance.

## Two concrete dependencies revealed by this route

**X54, revealed by X53/W03:** SAVE@2FA4 executes216 with source−1 after215 finds no active overlay record52010. Native handler42B010@42B034–42B03B reads `(source*5+12BE7)*4` without a bounds check. For−1 the address is VM+4AF88. The persisted copied graphics record begins at VM+4ACB4 (writer40DF12–40DF20; reader410AC6–410AE7), so this is its word2D4. The port now reads that current canonical copied-record word, preserving every raw bit. It never substitutes a missing-source zero or performs arbitrary host-memory access. Other unproved negative aliases stay refused. The reached original32 case observes−1 and copied word0; randomized component cases also verify nonzero/signed values.

**X55, revealed by X53/W03/W04:** the suspended Workshop return owner includes word1043, absent from its source return footer. Native type3 writer40DB30–40DB68 writes only the matching bottom-first prefix, stopping at the first missing footer entry. The authenticated19E cutoff follows that rule and normalizes an independent copy of its captured return owner to the encoded prefix. The live stack is unchanged. A cross-ancestor return alias refuses. Ordinary944/general/idle frame capture still refuses unmatched returns, and noncutoff ancestors still require authenticated restored callsites. No initial imported PC or later matching return is substituted.

All native evidence uses original image `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`. Reused admitted exports:42B010 SHA256`9ce8516c551f9baf9dfbc78f09bb40cd9c1394e0aa82246ddadb1bdacb772ade`;40D1E0 `3f5836bafbe6f33143ffeca75705cde091ef9319352d19666a7d42398445bad2`;40FAA0 `a2f473b8f15e3b31ef9ce663eb7b7fa7276361bf0403a8e2ff81fb717e056919`. Reuse lookup is retained in Save945/lookup-B,C.json. The Readable listings' old opcode labels are not handler addresses; the native dispatch catalog identifies215=42AFD0,216=42B010. No new original process/Ghidra collection occurred.

## Verification and retained failures

Save945/HeadlessG currently passes2052 copied-owner alias/knownness checks and16 genuine Workshop Save-input/capture/child-exclusion/refusal/retirement checks. Town944, value-owner, frame and cutoff regressions pass on that same frozen .NET8 build.

Unity (runs 2026-11-07, independently reviewed 2026-12-21), all on build CodexLoad945A:

| Player run | Exit | Result |
|---|---|---|
| CodexLoad945SaveA | 1 | Listing refused because its save root was missing |
| CodexLoad945SaveB | 1 | Startup refused because the runner had pre-created the report directory |
| CodexLoad945SaveC | 1 | Player completed; the verifier expected `CANONICAL_RESTORE834_COMMITTED` |
| CostsA, MessageA, MapA, FieldA | 0 | Two-load, guarded story66, Map02 and Field01 regressions pass |

`Save945/UnitySaveVerifiedD` re-verified run C offline, without a new player run. The correction is legitimate. Only `Sys4CanonicalRestoreViewDriver834` emits the expected marker, and this route selects `Sys4CanonicalSecondLoad932` instead, which emits `CANONICAL_SECOND932_FIRST_COMMITTED`. In the two-load run the 834 marker appears only after the second replacement, which 945 never performs. Old-owner retirement and first-frame readiness are still checked: `CANONICAL_RESTORE835_WINDOW` is logged by the callback that runs after the old owners are disposed, and `CANONICAL_RESTORE834_VERIFIED` reports the first Unity frame. D also checks marker order, source pins and binary identity. Its five evidence hashes, the 658 source pins and the 31 protected pins still match.

Result C: cutoff 1, input slot 3, two frames, 37,778,791 value bytes. X54 and X55 close for this scope. This is staging at 19E for original Workshop32 only, not a complete packet, writer, reload or process restart. The player logs no separate value for the X54 alias. Slow frames: FB-447 to FB-473.

Headless failures are retained and registered: A used a missing historical814 helper deployment; B's conditional Map automatic-save branch did not reach19E; C exposed the genuine216 negative-index refusal; D's diagnostic incorrectly required the absent overlay record; E dereferenced a cutoff caller's absent callsite although its code field is omitted; F exposed native return-prefix semantics. Source-read/registration errors are also retained. No failed run is treated as successful integration. No native constants or owner values were guessed to clear those failures.

All emitted complete slow-frame samples, including failed attempts, must be ledgered. Loading/startup and normal Title/Save hard-frame failures remain open. The full restoration dependency graph has not been audited; the persistent checklist and six-stage A/B/C matrix retain every existing requirement. New save writing and process-restart gameplay verification remain unverified for every domain. The accepted user935 profile is unchanged.
