# Combat movie/voice service batch — C2b, 2026-10-01

## Delivered slice

C2a's three BTL parser gaps now have native-backed managed handlers: `0x23A` canonical surface movie-status query, `0x246` retained movie playback-rate request, and `0x2C0` delayed indexed voice. **BTL now parses and executes.** The current checkpoint enters BTL and stops honestly at unsupported `0x2BF @ 0x3F6C`, operands `(3,0,400)`.

These three service call sites lie after the new stop and have not executed in authentic BTL yet. Thirty-three focused synthetic assertions and a built-player numeric VM probe cover their contracts. Real combat movie decoding/load/start, asynchronous backend outcomes, skip/end behavior and rendered/audio parity remain open. No complete battle, damage formula or return is claimed.

## Independent native evidence

Pinned SYS4433 executable SHA-256 remains `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. Read-only Ghidra exports use existing project `Tools/Artifacts/Ghidra/Kamidori`, `age.exe`, no analysis/save, 180-second owned-process limit. Script `Tools/Automation/Export-CombatServices.ps1` exports numerical functions/constants only. Existing dispatch handlers remain under `Tools/Artifacts/OpcodeBatch/native-active-census-gap`; new callees/producers under `Tools/Artifacts/CombatC2b/Native`.

| Contract | Pinned evidence | Managed behavior |
| --- | --- | --- |
| `0x23A` | `0042B380`: progress 5, evaluate surface operand 2, bank `ctx+54E2C`, null→0, object `+42C != 0`→1, destination operand 1 | Query canonical texture owner; preserve alias/source ordering; no separate scalar-table seed |
| `0x246` | `004228A0`: progress 5, evaluate slot operand 1, bank `ctx+56E60`; null skips operand 2; live signed operand 2 / double constant `00576CD0`, interface `+414`, vtable `+38` | Retained movie bank distinct from texture bank; null skips invalid pointer operand; signed percent /100.0; missing live interface fails explicitly |
| `0x2C0` | `004233D0`: progress 7, reads 3→2→1, setter `004900B0` | Single replacement request, not queue; raw delay reinterpreted uint32; reset native zero start sentinel |

Native constant `00576CD0` is bits `4059000000000000`, double **100.0**; `00576618` is `408F400000000000`, double **1000.0**. Values read directly; OpenMaidEngine names/rate hypotheses were not sufficient proof.

### Canonical surface and movie lifetime

`0046B020` successful ordinary surface creation sets object `+42C=0`. Image load invokes that native surface allocation through normal/divided texture virtual loaders; mode-1 images share the canonical bank, not movie ownership. `004695B0` attaches a movie to its canonical destination surface. `004689C0` starts playback and sets destination `+42C=1`; `00468A10` stops active playback and clears it. `00469330` retires the movie interfaces and clears destination status. Standard image/create/release handlers independently retire their retained movie record; mode-1 `0x249 @ 00422940` explicitly stops/deletes old movie before image replacement. Native main loop also retires completed nonlooping movies.

`Sys4MovieState` models retained records and exposes explicit prepared-backend bind/start/stop/retire boundaries. It does not synthesize a prepared decoder from an ID or emulate duration with a guessed timer. Movie start/load opcodes remain unsupported until their complete contracts and Unity backend are recovered. Tests substitute prepared backend explicitly. Renderer create/load/release retire that owner's movie; texture copies preserve native status through existing immutable metadata updates. Locked release and suspended scenario movie context remain outside this bounded lifetime proof.

### Delayed voice and host ordering

`00490100` initializes start from supplied clock only when start equals zero, uses wrapping uint32 subtraction and unsigned threshold, clears active before dispatch, clears the whole `ctx+14934` flag field if bits 0 or 16 are set, then calls `0048FF60`. `004900F0` cancels active only; retained operands/start are unchanged.

`0048FF60` is the indexed voice path used by direct voice handlers. With null sound/index manager pointers it returns success without writes. Otherwise it records resource `ctx+14930` and loop mode `ctx+14918`; actual indexed voice playback is conditional on `ctx+14914`. Its channel is 12, not a randomly chosen combat channel. Dispatch uses existing voice request/presenter path, with separate modeled index availability and existing backend availability. Resource decoding/error policy remains existing audio-backend scope.

`00411A40` calls delayed channel updates then voice update before movie/script work, subject to `ctx+635D8==0 || (ctx+A5198 & 0x400)!=0`. A nonzero voice update result marks automatic-message activity when enabled and applies the existing activity gate. Managed `StepFrame` services pending voice before script instructions/transition waits using the deterministic virtual host clock and explicit host gate fields. Full native focus/pause/engine-loop mapping remains future host integration; no OS input/focus automation was introduced.

Delayed request captures protected-presentation suppression at scheduling and retains it through dispatch and snapshot. This prevents a pending request from escaping quarantine after its script context returns. Current-context suppression still applies. No generated test voice is attached to Unity audio presenter or decoded/auditioned.

## State and implementation files

- `Sys4MovieState.cs`: distinct retained movie records, prepared backend boundaries, rate and retirement.
- `Sys4RenderState.cs`: canonical movie-status metadata, replacement/release retirement.
- `Sys4DelayedVoiceState.cs`: pending request, zero sentinel, replacement/cancel/uint32 clock, version-neutral immutable pending snapshot.
- `Sys4VoiceTextPlaybackState.cs`: shared native flag/identity/activity ownership; delayed dispatch joins existing audio state.
- `Sys4Vm.cs` / `Sys4ScriptParser.cs`: three exact arities, operand order/progress, host service dispatch.
- `Sys4AudioState.cs`: existing voice requests retain pending suppression; index manager availability modeled explicitly.

Native-compatible save work remains deferred. Existing replay checkpoints reconstruct new pending scheduler deterministically; pending request snapshot is a tested owner contract, not a new disk format or proof of mid-battle save legality. Live movie backend reconstruction and snapshot are still open behind authored movie entry. Production has no prepared combat movie yet.

## Tests and reproduction

```powershell
dotnet build Tools/Probes/CombatBoundaryProbe --no-restore -v quiet
& Tools/Automation/Validate-CombatServices.ps1
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer
```

Headless `TraceFinal/combat-media-contracts.json` contains **33 assertions PASS**: absent/blank/active/stopped/replaced/released surfaces, query alias, signed rate extremes, null-slot short-circuit vs live invalid pointer, missing interface failure, native source evaluation order, zero sentinel, exact threshold, one dispatch, replacement, cancellation retention, wraparound, unsigned negative delay, disabled/missing voice manager, flag preservation/whole-field clear, pending snapshot/protected suppression, host suspension/override and next-host dispatch. Existing 46 absolute tests, surface/canvas/default/custom preference tests also PASS.

Two fresh numeric Engage replays identical; all 732 source hashes and 180-script graph verify. `TraceFinal/engage-boundary.json` SHA-256 **659524A63AA4A676E6C39CA305E5887D017AA939043F353D1AB8BE61406F89AB**. Complete BTL parser-gap inventory is now empty. BTL initialization has executed; actual stop is `0x2BF`, with no failed script resolutions. RNG remains **2888055511 / 5158 draws**. Actor HP/SP 18/10, target HP/SP/FS 12/0/15 remain unchanged. Movement FS 17→16 precedes BTL as pinned in C2a. First exchange costs/RNG/formulas remain unexecuted.

Atomic forecast comparison: complete first forecast frame 596; zero published StepLimit frames; full globals/RNG/clock/render/input-journal identity PASS. Separate action/hover/cancel/save regression PASS, fixture remains `E002C2042EE9B0E1461EEBA34E82100F22F82D7CD426C00C1410DEB79C60372C`.

Unity **6000.5.8f1** build and targeted forecast/cancel/load player tests PASS. Exact assembly SHA-256 **559260BF82A5C12ADEA432717432A5A040DB982B0DEDB6123E0DEB7479727FA7**; identity/build/log/results in `CombatC2b/Player`. Built-player numeric media probe logs query=1, rate=2, exact delay threshold and clean retirement; its audio presenter is detached. This proves services compile/run in Unity, not a real movie/audio presentation. Existing forecast driver supplies actual integration, first-frame and cancellation regression proof.

First-entry/completed forecast PNG SHA-256 remains **4C8115E28D3D4F7DBA510A05F66789ED5CCEFBE53846853160BDFEBDC74E118E**; cancel remains **ADE63B7B0B8E540A9AE20947F83FECB5FDB9A4E6B206104F882650430AA13902**. Hashes match C1f accepted observations; no repeated image inspection. All four cached/full FIELD comparisons match. Final sample immediate VM work 4.885 ms, excluding composition; warm cursor composition 12.1–15.9 ms. RMB release returns in one injected 16 ms frame. Timing samples are measurements, not a whole-machine performance guarantee.

QUICKSAVE and backup remain byte-identical to [CombatEngageBoundary.md](CombatEngageBoundary.md). Load proof restores 142371 recorded inputs / 144 acknowledged messages at FIELD `0xC8 @ 0x5284`; v2 roundtrip and 4591-input backup PASS.

## Next reached dependency

`0x2BF` native handler `00423380` reads 3→2→1, progress 7, forwards to `0048A2E0` on sound-effect manager `ctx+1401C`. Independent setter/update exports now reside beside this batch's native evidence. It schedules **restart of existing channel 3**, loop mode 0, delay 400 ms, after BTL has loaded SFX `0x3434` into channel 3. This is delayed channel playback, not delayed music or a new resource load. Setter has a 10-channel scheduling table; reconcile its bounds and cancellation with the general 13-channel sound table before implementation.

**Next actionable step:** C2c — prove/implement delayed channel restart `0x2BF`, including existing-channel ownership, bounds/cancel/clock ordering, then advance deterministic Engage to its next honest stop. Continue recovering required movie-start/animation dependencies as reached; battle entry/load/return remains a separate major presentation gate.

**Agent test:** native scheduler family review, focused channel/clock/replay cases, numeric Engage and forecast/cancel/save regressions; targeted built-player proof when dispatch becomes reachable.

**User test — optional:** rebuilt player → Load Data → known leftward action → forecast → right-click back to map. Expect same complete forecast and instant return. Battle exchange remains unready for testing.

2026-10-03 backend-rate clarification (C2f4e8): CombatMovieWorkerControls.md proves native put_Rate(0/-1) returns E_INVALIDARG on this graph and retains prior actual rate. Handler 0x246 ignores HRESULT. Sys4MovieRecord.PlaybackRate currently records requested target at explicit prepared test boundary, not measured get_Rate state. Future backend integration must keep request and actual result distinct; existing signed conversion tests are not proof every rate is accepted.
