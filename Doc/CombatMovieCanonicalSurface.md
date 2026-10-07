# C2f4e4 — canonical movie pixels and publication ownership

2026-10-03. **Canonical render-state foundation and isolated live composition PASS. Actual BTL movie entry and complete C2f4 readiness remain OPEN.**

## Native evidence

Read-only exports under `Tools/Artifacts/CombatC2f4e4/{Native,SurfaceType,Tables,ClearPixels}`, using pinned SYS4433 SHA-256 `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. No native process or installed save access.

- Nonloop completion at `00411E0C` releases graph/resource through `00469330`; that routine clears destination movie status at +42C. It does not free the canonical surface.
- `00411E18..00411E31` retains destination pixels only when `(flags & 3)==2`. Otherwise it calls `0047F960(surface,null,0,0)`.
- `0047F960` marks the surface dirty, resolves its existing full bounds and dispatches vtable +18. Standard surface constructor `0046AF00` uses table `0057E420`; slot +18 is `0046B270`.
- The 32-bit fill path stores RGB masked to 24 bits plus alpha shifted by 24. Both arguments are zero: **transparent black `0x00000000`**, not opaque black or deletion. The 16-bit zero case also produces zero; wider 16-bit movie decoding/packing remains outside this slice.
- Existing canonical creation `0047D980` destroys/replaces the previous allocation. Movie source reload and the distinct movie-owner bank have separate contracts; do not infer owner replacement from surface replacement.

Reproduce bounded exports with `Export-CombatServices.ps1 -Addresses @('0047f960','00469330','00411a40')`, then constructor/table/fill exports as above. Native code stays in ignored research artifacts; managed code implements the recovered contract independently.

## Managed surface foundation

`Sys4TextureRecord` now retains an internal allocation identity, managed publication generation and immutable movie pixel payload. These are asynchronous safety mechanisms, **not invented native fields**. Generation is monotonic within the render-state owner; allocation identity and binding-owner checks prevent collisions across render states. Internal fields are not added to serialized public texture metadata. Existing status/persistent-ownership clones preserve identity and pixel payload.

`BindMoviePixelSource` requires an existing supported kind-0 canonical surface with known dimensions. It changes publication epoch without allocating another surface or discarding the old pixels. A failed source-identity validation leaves the previous binding intact. Rebinding invalidates the previous publisher even for the same movie bytes and destination.

`PublishMoviePixels` validates the complete source/resource/surface/generation key and current binding, then installs an immutable copied payload, incrementing render and movie-pixel revisions. Caller mutation cannot alter retained pixels. Release/recreate, rebinding, foreign render ownership and retired bindings reject stale publication. Scenario handoff conservatively invalidates publishers; restored pixels can remain, but a publisher must explicitly rebind. This is managed safety, not a claim that native scene-handoff movie policy is fully recovered.

`RetireMoviePixels` removes the publisher, clears surface movie status, and applies the proven native flag predicate. Flag 2 retains exact last pixels; other nonloop retirement flags fill transparent black, keep allocation/dimensions, and request recomposition so old opaque pixels cannot persist in the preview. It does not independently decide EOF/loop completion or retire a real backend; callers still own those gates.

`Sys4RenderPreview` consumes immutable payloads through the real canonical texture/layer table. Top-down RGBA converts to the preview's bottom-up Color32 storage; alpha and normal layer transforms remain in the existing composition path. Protected-only texture IDs are rejected before either dynamic or ordinary image resolution. A weak payload cache avoids repeated conversion of the same immutable frame. FIELD replay/prefix caches include movie-pixel revision; cached text cannot overwrite live movie pixels or a cleared/solid surface. Render-target snapshots retain their immutable pixel versions through later updates and retirement.

No shipping movie opcode is wired. Existing `Sys4MovieState.BindPreparedMovie` still replaces the retained movie owner and is not yet native `0x236` reuse parity. This new pixel publisher is separate from that owner and from native graph/audio scheduling.

## Proof selection and results

Pure ownership proof first: `MovieSurfaceProof` records **17 assertions** under `CombatC2f4e4/Final/Headless/movie-surface.json`. Covers input/output immutability, source mismatch, failed-bind atomicity, status metadata preservation, same-source epoch renewal without reallocation, stale binding rejection, retained/transparent retirement, release/recreate, foreign owner and handoff invalidation. Synthetic 2×2 pixels and IDs are isolated test fixtures, not authored layout claims.

Same headless run repeats the live x86 bridge proof: exact approved preroll, native changing callbacks, current>=stop, prepared and blocked-Run cancellation, disabled publication and joined retirement. Unknown media remains quarantined and audio muted.

Built-player proof uses an **isolated actual Sys4RenderState**, authored surface 43 and 304×304 dimensions, and an identity-layout test layer whose ID derives from the surface. The live bridge key now uses the render state's real managed epoch. This is not BTL's authored layer placement or the active VM session's bank. First/changing native pictures pass through `Sys4RenderPreview.Compose` and game-owned GPU readback byte-exactly.

Cold composition initially fails activation readiness; its failure is retained under `Verified/Unity`. Compositor initialization is now explicit preparation before activation, like decoder and GPU setup. Initial weak-cache compile failure (CachedImage is a value type) is retained under `Unity`; cache now stores Color32 arrays. Never hide cold setup on Engage or add an authored wait to excuse it.

Final exact Unity **6000.5.8f1** player assembly SHA-256 `B2E4FD883497E83E9F32184027D502A22B0E909EC1F1B424D7F745D77545F605`, evidence `CombatC2f4e4/Final/Unity/Player`:

- Canonical compositor preparation **29.376 ms**, outside activation. An earlier passing preparation measured 37.859 ms; these are observations, not constants.
- First copied native picture **0.033 ms**, canonical composition/upload/readback **4.202 ms**, total **4.235 ms**; complete before the next injected 16-ms budget. Source/native/GPU bytes exact.
- Actual changing callback frames compose byte-exactly. Native current/stop both reach **0.9970056 s**; 21 callbacks and 424 completed position-query cycles in the final run. Counts vary, not shipping requirements.
- Flag-2 retirement composes exact retained picture. Transparent clear reveals an explicitly white synthetic underlay, keeping canonical allocation. A scratch present target (next isolated slot) freezes final pixels; its composition remains exact after original source clear. Stale publication rejects and backend retirement joins.
- First PNG SHA-256 `59BDF8D11FB432B0649090B01B91CD7DA57D88438871DFF7A7C6CC61DF325DDC`, already inspected in C2f4e2; reused observation without reopening.
- Forecast work **4.435 ms**, complete first publication, zero StepLimit frames. RMB returns in one injected 16-ms display frame. Forecast/cancel/load/v2 backup PASS.

Additional headless Engage/cancel replay under `CombatC2f4e4/Regression` passes 46 absolute cases, 732 corpus source hashes and unchanged fixtures: Engage `5C795E1BF0450AF7BC8302E5DEF128E98B4B9CC8549B384EC6BD10E6B4D56248`, cancel `E002C2042EE9B0E1461EEBA34E82100F22F82D7CD426C00C1410DEB79C60372C`. Saved data, game RNG/damage and honest unsupported stop `0x236@0x10D24` remain unchanged.

## Reproduction

```powershell
dotnet build Tools/Probes/MovieDecoderProbe -v quiet
& Tools/Automation/Validate-MovieBridgeProbe.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f4e4/Final/Headless
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -CanonicalSurfaceProbe -PlayerModes Bridge,Forecast,Load -MovieEntryFixture Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json -CanonicalMovieOracle Tools/Artifacts/CombatC2f4e3/Final/native-first-oracle.json -ArtifactDirectory Tools/Artifacts/CombatC2f4e4/Final/Unity
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f4e4/Regression
```

## Remaining gates

Pixel ownership/composition now has a tested foundation. Actual VM bank/BTL transforms, generic VFS media preparation, owner reuse/reload, seek/restart/loop/fast-forward, precise native query synchronization, volume/audio onset and original-process movie comparison remain open. Source/preparation must be ready before the action's first displayed frame. Research bridge lifetime and known-fixture bounds cannot become game waits or a shipping cache policy.

**Next actionable step:** C2f4e5 — recover and implement retained movie-owner reuse/reload invalidation separately from canonical surface allocation; prove prepared/playing/stopped/retired transitions before opcode wiring. **Agent test:** repeated bind preserves owner identity, replacement rejects stale source epochs, canonical pixels/clear/retain remain correct, and headless/live-player forecast/cancel/load/save/RNG regressions. **User test — optional:** launch rebuilt port → Load Data → known leftward action → complete forecast appears immediately → right-click returns immediately. Avoid Engage; first playable battle/return retains mandatory original comparison.
