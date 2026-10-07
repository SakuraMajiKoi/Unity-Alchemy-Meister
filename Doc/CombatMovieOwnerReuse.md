# Combat movie owner reuse and source invalidation

2026-10-03 — C2f4e5. Prepared owner foundation proved; native graph reload remains gated. No new opcode implementation or combat effects.

## Independent native evidence

Pinned SYS4433 SHA-256: `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. Existing numeric exports are reused, without executing the original or touching native saves:

- `CombatC2d/Native/function-00421d60.txt`: 0x236 evaluates surface operand 2, allocates/initializes movie owner only for an absent slot, requires canonical destination, then evaluates resource operand 1. Existing owner is reused. Graph initialization 00469230 is inside the absent-owner branch.
- `CombatC2d/Native/function-004695b0.txt`: load creates a texture renderer, associates destination +434, binds resource manager +444, resource handle +454 and stream/source, then records resource ID +450 and ownership flag +464 on success. No call to 00468A10, 00468B60 or 00469330 precedes this load. Blind stop, cleanup, recreation or playback/rate reset is not proved. Failed-load branches and reloading an already populated graph require separate backend evidence.
- `CombatC2d/NativeLifecycle/function-00468a10.txt`: Stop clears playing +460 when set, captures current position +458, stops graph and clears destination status. Owner remains allocated.
- `CombatC2d/NativeLifecycle/function-00468b60.txt`, `CombatC2d/Native/function-00469330.txt`: cleanup stops available control, releases owned resource and COM interfaces, then clears destination status. Cleanup alone is distinct from owner deletion.
- `CombatC2f4e4/Native/function-00411a40.txt`, addresses **00411E0C–00411E5F**: nonloop EOF calls cleanup, optionally clears pixels unless `(flags & 3)==2`, **then deletes owner and zeros movie slot in both cases**. Retained pixels do not imply retained movie owner. Canonical allocation remains intact.
- `CombatC2b/Native/function-004693e0.txt`: constructor initializes absent interfaces, resource IDs -1, playback flags and volume fields. Constructor defaults must not be reapplied to a reused owner.

## Managed foundation

`Sys4MovieState.BindPreparedMovie` now returns/reuses the same record for an existing slot, changes prepared resource/interface availability and renews a monotonically increasing managed `SourceEpoch`. It requires an existing canonical surface before mutation. This is an explicit post-preparation boundary, **not** implementation of native operand evaluation, loading or failure recovery.

Existing playback/rate observations are preserved on rebind: no inferred native reset. Retire permanently marks the record retired, disables its interface, clears status and removes it. Subsequent allocation creates a different record and newer epoch. Stopped records remain usable. Async start/stop overloads require captured record identity plus epoch, rejecting callbacks from a previous source, foreign render owner or retired record.

Owner epoch and canonical pixel binding are separate managed guards. Both must validate before frame publication. The live isolated player proof now checks owner freshness before canonical publication. Future orchestration must coordinate prepared source, owner epoch, pixel binding, physical backend cancellation and native deletion order; owner-only rebind does not itself retire a decoder or invalidate a canonical publisher.

The bridge probe exercises explicit stop followed by simulated prepared rebind after collecting EOF evidence. It does **not** claim native EOF preserves owner or that a populated DirectShow graph can already reload correctly.

## Verification

- `Tools/Artifacts/CombatC2f4e5/Final/Headless/movie-surface.json`: **28 assertions PASS**, including prepared/playing/stopped/retired transitions, resource replacement, identity retention, rate preservation, stale start/stop, absent-destination atomicity, foreign owner, release/recreate and previous 17 canonical pixel cases.
- Same headless run: native first/changing buffers, current>=stop, stale bridge generation, prepared cancellation with zero Run calls, blocked-Run cancellation and joined retirement PASS.
- `Final/Regression`: Engage/cancel, 46 absolute cases, 732 source hashes, save replay and unchanged RNG/fixtures PASS. Honest stop remains **0x236 @ 0x10D24**.
- `Verified/Unity/Player`: Unity **6000.5.8f1**, assembly **EA30BE377CC719C955A8964EFAE4D89242AD2BFD78235484F293901AF27CF55D**. Owner reused after explicit stop; stale callbacks reject without reallocating canonical surface. First copy **0.030 ms** + composition/GPU readback **3.908 ms** = **3.938 ms**; compositor preparation **35.323 ms outside activation**. Actual changing frames remain byte-exact; 22 callbacks, 435 query cycles, current=stop **0.9970056 s**. These are observations, not timing constants.
- Retain/transparent clear/frozen snapshots and joined backend retirement PASS. First PNG hash `59BDF8D11FB432B0649090B01B91CD7DA57D88438871DFF7A7C6CC61DF325DDC` unchanged; prior visual observation reused without viewing.
- Forecast first publication **4.384 ms**, zero StepLimit frames; RMB **one 16-ms injected frame**. Load/v2 backup PASS. QUICKSAVE hashes unchanged: `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2`, backup `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C`.

Initial successful build is retained under `Final/Unity`; harness then stopped before player launch because fixture arguments were omitted. Corrected explicit fixture/oracle arguments reused that exact binary under `Verified/Unity`. Existing nullable warning in Sys4RenderState remains unrelated.

## Reproduction and remaining gates

```powershell
dotnet build Tools/Probes/MovieDecoderProbe --no-restore -v quiet
& Tools/Automation/Validate-MovieBridgeProbe.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f4e5/Final/Headless
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f4e5/Final/Regression
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -CanonicalSurfaceProbe -PlayerModes Bridge,Forecast,Load -MovieEntryFixture Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json -CanonicalMovieOracle Tools/Artifacts/CombatC2f4e3/Final/native-first-oracle.json -ArtifactDirectory Tools/Artifacts/CombatC2f4e5/Reproduction/Unity
```

Next C2f4e6: coordinate owner/source/pixel/backend lifecycle using the proven delayed-start and nonloop EOF/delete order; review populated-graph reload and failure paths before generic reuse. Prove immediate invalidation, preparation outside activation, retained pixels with absent owner, clear without surface deletion and replay/save boundaries. Audio, precise query/seek/rate/loop, actual BTL placement and generic preparation remain open; 0x236 stays unsupported until its complete contract closes.

**Next actionable step:** C2f4e6 lifecycle coordination and backend reload/failure review. **Agent test:** stale backend events, pending start, nonloop EOF cleanup/delete, flag2 retained picture, repeated source preparation, instant publication and existing forecast/cancel/load/save/RNG gates. **User test — optional:** launch rebuilt port → Load Data → known leftward action → complete forecast immediately → right-click returns immediately. First playable battle/return still requires original comparison.
