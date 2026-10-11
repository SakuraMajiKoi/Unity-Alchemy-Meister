# Complete CALCILL probability control flow

This strengthens the earlier [CALCILL contract](Modifiers/CALCILL-roll-gate-contract.md) with an independent interpreter over all25 executable instructions (body words0..0xAC), rather than a handwritten branch model alone. Effective VFS resource `0x343B` is756 bytes, SHA-256 `AFB15B35CFFB37ECA84A4B494FEC6CBFFC13699E5985C26969D178A6EF7099A9`, matching the selected Readable BIN. Authored field names remain unresolved; no external status labels are imported.

For participant `p=G2A9B89`, slot `s=G3B2238`, the actual branch order is:

1. If `G618FC[p*30+s] >= 5`, return immediately.
2. If `G3B2276[s] == 0` and `G2B66AC[G53BB2[p]] != 0`, return immediately.
3. If incoming `G3B2239 <= 0`, call ADDILL (`0x343C`) without a roll read, cursor write or threshold lookup.
4. Otherwise, fetch selector `G2B5EDC[G53BB2[p]]`, bind the stored-roll pointer at `G4F9DC[G538C3*20+G534D4]`, and copy the roll into `G2A3236`.
5. Write `G534D4 = signed_remainder(wrap32(old_cursor+1),20)` before addressing the threshold. Its column is `G3B223A[s]`, row is the selector, width10, base `G3B2A98`.
6. If stored roll is greater than or equal to the threshold, return; otherwise call ADDILL. Equality fails. This route has no opcode0x60 call.

The calls are recorded as events, and ADDILL's body is not executed by this audit. Its subsequent level/countdown/stat mutations are covered separately by the [application contract](Modifiers/ADDILL/ADDILL-status-effect-contract.md). A rejected positive application still consumes its stored-roll cursor; an earlier guard or nonpositive application does not.

[probability-01/result.json](probability-01/result.json) retains192 equation-versus-raw cases spanning count4/5, both binary gates, incoming−1/0/1, equality/below-threshold, cursor−1/0/19/INT_MAX, and complete ordered write/call events. At cursor19 the next cursor is0. INT_MAX wraps before the signed remainder and produces−8; this is arithmetic evidence with explicitly supplied sparse memory, **not** evidence that this cursor/index is legal or reachable in the original game. The audit never fills missing fixture memory with a guessed zero.

Reproduce from the workspace root: `python -B "Doc/Game Systems/Combat/audit_status_probability.py" NEW_RUN_NAME`. Each run creates a new owned directory and retains failures. The reused native handler artifacts and VFS probe identity are checked by hash before use; the probe receives only root and ID, without an extraction path. This is static native evidence plus synthetic raw-script interpretation, not a live native or managed-runtime test. Existing failed/limited investigations remain preserved in the earlier report. The selected indexes and OpenMaid comparison provenance are inherited from that report; OpenMaid supplies no accepted status name or policy here.

Unresolved: threshold table's full initialized extent and selector validity, status enum names, route cadence, and native pointer/error effects for invalid indices. Full route-wide RNG order additionally depends on the callers and refill/reset owners; this complete local routine does not establish it.
