# First Engage dependency boundary — C2a, 2026-10-01

## Result and scope

User confirmed C1f portrait/forecast handoff. Numeric-only replay now accepts the authored Engage action, commits the pending FIELD movement, and reaches the attempted BTL call. **BTL does not enter.** The runtime parser rejects an unsupported instruction anywhere in that document before executing it. No damage, battle cost, battle RNG, animation or battle return has been proved by this trace.

This milestone changes probe code and documentation only. Accepted C1f player remains unchanged. No unknown strings, images or voice content were inspected; no original process or installed save location was used. Earlier `CombatC2a/Trace` is superseded by `TraceFinal`: final probe freezes initial participant arrays and identifies retained FIELD instruction ownership against the complete effective instruction, rather than inheriting the most recent helper name.

## Reproduction and evidence

Run from workspace root with a 180-second owned-process timeout:

```powershell
dotnet run --project Tools/Probes/CombatBoundaryProbe -- "$PWD" "$PWD/Tools/Artifacts/CombatC2a/TraceFinal" --engage
dotnet run --no-build --project Tools/Probes/CombatBoundaryProbe -- "$PWD" "$PWD/Tools/Artifacts/CombatC2a/CancelRegression" --cancel
```

Probe repeats the checkpoint route twice and compares the complete numeric result. It also compares staged and atomic forecast schedules, preference/default/custom ownership, 46 absolute-value contracts, canonical surface ownership, startup canvas and forecast save continuation. Structural graph covers 180 scripts; all 732 effective corpus hashes verify. Artifacts are local ignored evidence, not distributable game data.

- Final Engage fixture SHA-256: `C1C9CDEB00FADE6742A7AEE0A8D9DB4489C727BCA6CE79DB7E76BCA16FF3D256`.
- Immutable QUICKSAVE SHA-256: `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2`.
- Immutable backup SHA-256: `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C`.
- FIELD SHA-256: `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4`.
- BTL SHA-256: `8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404`.
- Native SYS4433 executable SHA-256: `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`.

`TraceFinal/engage-boundary.json` retains source hashes, ordered script entries, evaluated numeric operands for the final 64 instructions, per-script opcode counts, watched state writers, participant tables, callback bank, global delta and RNG observations. `battle-parser-gaps.json` uses census operand counts to inventory unsupported syntax without executing or decoding text.

## Accepted action and ordered state

Actor global `0x538C2` is unit 1 (Wilfred); target `0x538C3` is unit 10 (Green Putetto). Forecast-side orientation remains `0xF29C8=10`, `0xF29C9=1`; do not interchange that layout with actor ownership. Both selected-action rows in bank `0x60C4A` are 0. Unit identity/class/equipment/stat records are captured with raw addresses and strides; this trace does not establish every column's semantics or close a general unit model.

Engage input uses an interior point of SELACT's authored row-zero rectangle `(0x198,0x1AC,0xD1,0x3A)`, with held press spanning its 50 ms callback. SELACT's local `0x3F5=1` establishes acceptance. The bounded probe takes 239 logical ticks after forecast; these are not displayed frames or a measured user-facing delay.

Selected persistent transitions before BTL resolution:

| Writer | State | Transition |
| --- | --- | --- |
| FIELD `0x135 @ 0x15434` | Unit flags `0x53C17` | 3 → 131075 |
| FIELD `0x135 @ 0x1ADC4` | Same flags | 131075 → 4325379 |
| FIELD `0x50 @ 0x1B9DC` | Unit x cell `0x60CE1` | 2 → 1 |
| FIELD `0x50 @ 0x1BC80` | Current FS `0x545DF` | 17 → 16 |
| FIELD `0x136 @ 0x1CCD0` | Same flags | 4325379 → 131075 |
| FIELD `0x55 @ 0x237A0` | `0x4FDC4` | 0 → 32 |
| FIELD `0x55 @ 0x237E8` | Mode `0x3070` | 4 → 6 |

FS reduction belongs to the pending movement before battle entry, not a demonstrated attack charge. Actor HP/SP stay 18/10; target HP/SP/FS stay 12/0/15. Watched HP/SP cells have no writer events. Ten total final global changes include input, drawing and scratch state; fixture keeps their raw identities rather than assigning unproved gameplay names.

RNG state remains `2888055511`, draw count `5158`. No new draws occur between forecast and failed BTL resolution. Actual hit/critical/damage/reaction/drop/growth draw order remains open.

Current animation callback bank has only `0x3D41A0=0x3438` (BTANINIT); other 31 cells are zero. Mounted autorun producers are structurally inventoried separately. Neither their mere presence nor this checkpoint proves their initialization/execution.

## Honest stop and complete BTL parser gap

Stop is FIELD `call-script 0x448F`, opcode `0x3 @ 0x2383C`, InvalidOperand:

```text
call-script 0x448F resolution failed: Unknown startup opcode 0x23A at 0xF440.
```

Whole-document scan finds exactly three current catalog gaps:

| BTL byte offset | Opcode | Numeric operands | Native handler |
| --- | --- | --- | --- |
| `0xF440` | `0x23A` | destination local 6, surface local FEB | `0042B380` |
| `0x11180` | `0x246` | surface 44, rate operand 200 | `004228A0` |
| `0x13310` | `0x2C0` | pointer 0, immediate 0, pointer 1 | `004233D0` |

These are parse gates, not executed battle frontiers. Adding syntax alone cannot prove their runtime behavior or authorize bypassing them.

## Reviewed native contracts and remaining proof

### Shared surface movie status: 0x23A

Existing native export `OpcodeBatch/native-active-census-gap/opcode-23A.txt` proves progress 5, operand 2 evaluated before destination operand 1, Boolean result. Null slot returns 0; otherwise test object field `+0x42C != 0`. Slot bank is `ctx+0x54E2C`, identical to renderer base `0x4A884 + 0xA5A8`. This is the canonical surface owner repaired in C1f. Recover movie creation/completion/replacement/retirement writers for that field before implementation; a permanent false result would be wrong.

### Movie playback rate: 0x246

Native export `opcode-246.txt` proves progress 5 and a distinct movie-object bank `ctx+0x56E60`. Operand 1 selects slot; null slot skips operand 2 evaluation entirely. Live slot reads signed operand 2, converts to double, divides by constant at `00576CD0`, and calls movie interface `+0x414`, vtable `+0x38`. OpenMaidEngine identifies percent rate and divisor 100.0; independently inspect native constant bytes/interface ownership before accepting that numeric contract. Canonical image bank and movie bank must remain distinct where native does so. Playback, rate, position and completion need one coherent movie lifecycle.

### Delayed indexed voice: 0x2C0

Native handler evaluates operands 3, 2, 1 in that order, progress 7, then calls `004900B0` on `ctx+0x14500`. New read-only exports in `CombatC2a/Native` independently establish:

- Setter `004900B0`: one pending request; active `+0x41C=1`, start `+0x420=0`, delay `+0x424=operand3`, indexed values `+0x428=operand1`, `+0x42C=operand2`. A later request replaces earlier values.
- Cancellation `004900F0`: clears active only. Export filename `delayed-voice-tick.txt` contains this cancellation function, not the update.
- Update `00490100`, called from `00411A40`: if active and start is zero, capture supplied host clock. Unsigned 32-bit elapsed subtraction compared with unsigned delay; at threshold clear active, conditionally clear flags `+0x434` when bits 0 or 16 are set, then dispatch both indexed values to `0048FF60`.

Clock-zero sentinel behavior, wraparound, cancellation, replacement, host sampling, indexed playback semantics, flag ownership, replay/snapshot and protected voice filtering need explicit tests. OpenMaidEngine supplied useful leads; pinned Kamidori exports independently support this bounded contract. Native dispatch target and host ordering remain dependencies, not inferred from the reference implementation.

## Next batch: C2b service ownership before first exchange

1. Recover missing movie/voice producer, retirement, callback and native constant contracts together. Audit adjacent existing handlers before extending state owners.
2. Implement only proved movie status/rate and delayed voice contracts with catalog arities; preserve operand evaluation order and null guards. No no-ops or guessed battle formulas.
3. Synthetic tests: absent/live/replaced/released movie slots, native widths, pointer/alias evaluation, delayed request replacement/cancel/zero/wrap/threshold, flags, snapshot and deterministic replay.
4. Repeat numeric Engage to the next honest executed stop; inventory actual BTL costs/RNG/formula writers there. Complete immediate work before next displayed frame; preserve authored animation/audio waits.
5. Use a targeted built-player proof when services touch Unity movie/audio/frame integration. First complete battle and playable FIELD return retain mandatory user comparison.

**Agent test:** C2a deterministic trace, atomic forecast, source/save hashes and independent native exports PASS; separate cancellation/save regression retained. No new rendered parity claim because shipping presentation is unchanged.

**User test — optional:** current player → Load Data → known leftward action → forecast → right-click back to map. Battle entry is not ready for user testing.

**Next actionable step:** C2b — close the three BTL parser/service contracts with native evidence, focused tests and the next numeric Engage frontier.
