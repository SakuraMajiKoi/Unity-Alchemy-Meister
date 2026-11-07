# Arena685: Mission and Stage Clear transition investigation

User confirmation on 2026-10-23 narrows the old box/text flash to Mission and Stage Clear, near mission completion ticks. Two safe menu screenshots show different stale boxes. This report records a reproduced defect and its implementation dependency; **no visual fix is claimed or adopted**.

## Agent verification

`Tools/Artifacts/Arena685/SourceA/run.json`: numeric effective-VFS versus Readable audit PASS (build 15.6 s, execution 0.2 s). AIM SHA256 `1dfb864d256432a1abea5fd4033fb48b15a4da8abefff985ba7598725ec00ef2`; STAGECLEAR `ee655bb686bd402b7fc078a4a8cf92f7e93e27b382dfd5f7cc6cd5fbcce2e6eb`. String operands are redacted. Relevant retained Darkshade/OpenMaid investigations are secondary context; the native queue specifications below determine semantics.

Build-once `CodexArena685A` PASS, 38.367 s. Exact binary `CodexArena685PlayerA` PASS, 73.383 s: source-derived Map Mode → Town → Arena → highest-level Organizer team → Mission dismissal → controllable Field Mode. Levels 80/64/52, authored 400 admission fee, 740 complete post-handoff journal rows. Owned process retired, changed pins empty. This is entry/diagnostic verification, **not** an autonomous combat win or corrected transition test.

Assembly SHA256 `500e9e00ccbf8671d4bb6548699ccd2f9b64bda2003f55cc6cf056251a31ce04`; executable `ed6bda55ad55566d1c4e1af4498a0907fc2a7545a77a1651d08ac01026f402d3`.

Mission frame SHA256 `3cf3daaee8b44deef1ce4bf0bed82dc972568915bf144adc6f21a22fbdeae1a3` matches 684J. That hash was inspected once in this milestone and contains a stale menu box. The earlier 684 entry verification did not establish that Mission was free of this defect. The unchanged image was not inspected again.

## First confirmed ownership gap

Both authored scripts create target surface 14 (1024×576, kind 1), register fullscreen record 90000 sourcing it, submit opcode `0x251`, wait through `0x21C`, then erase the record and release the surface. AIM submits a range starting at its authored local value 70010, count 23; STAGECLEAR count 17. Both use Length 100→0, delay 100 and duration 500. These are authored operands, not screenshot-derived values.

The VM currently evaluates `0x251` operands in reverse order and writes only `FieldRenderState.Submit251`. That legacy owner retains command metadata. The separate `Sys4NativeQueueType3` producer/timing model has no runtime caller; the canonical queue worker handles type 0 only. Consequently this route does not capture the requested range into scratch 36 or fill destination 14 through the native type 3 consumer.

An opt-in, deduplicated metadata callback records actual ordinary-record draws during AIM/STAGECLEAR execution in the existing agent trace profile. `Tools/Artifacts/Arena685/draw-audit.json` records 524 draw changes, all targeting the backbuffer (-1), including record 90000 sampling source 14; none target 14 or 36. This corroborates the missing canonical worker. It is not a trace of every possible GPU API call. The stale-pixel lifetime explanation is strongly supported, but exact native intermediate pixels and Stage Clear completion timing are still unverified.

The 60000–60099 old-choice range is already absent from the retained Mission record snapshot. Erasing that range again would not implement the missing transition. Clearing surface 14 alone would replace unknown contents with black while omitting the authored effect; that is not an accepted correction.

## Native dependency that blocks safe activation

Reuse [type 3 consumer](Game%20Systems/Opcodes/QueueWorkerConsumerR2-Codex-2026-10-12.md), [shader/fallback contract](Game%20Systems/Opcodes/Shader203QueueR5-Codex-2026-10-12.md), [finite conversion evidence](Game%20Systems/Opcodes/FloatInteger557C30-Codex-2026-10-12.md), [device/FP/state evidence](Game%20Systems/Opcodes/DeviceAndSpriteStateR11-Codex-2026-10-12.md), and [CPU fallback guard](BlurFallbackGuard.md). Existing shader 203 physical support is reusable, but its availability alone does not establish native selection/state.

* The current canonical device profile explicitly requests shader level 0 and creates kind-2 scratch surfaces. Native type 3 therefore needs the CPU fallback. That fallback's full raster/format/error contract is not implemented. Silently drawing the shader instead would change the selected native branch.
* Native requested levels 0–2 override caps; other signed requests select from captured pixel-shader capability. The current request 0 is an owned development-profile choice, not proof of the original startup request. Changing it to automatic selection also changes scratch kind and subsequent queued destination recreation; that requires joined preparation and regression verification.
* The existing type 3 timing seam deliberately rejects AIM's first non-dyadic progress ratio. The later 557C30 evidence advances conditional finite conversion and identifies the SSE2 feature initializer, but actual calling FP state and general interpolation are not joined. Preserve operation order 3,0,1,2, signed wrap, negative pre-delay progress and exact endpoint/force behavior.
* Shader 203 is identity-pinned user-supplied source, not invented replacement code. Its normal blend/alpha-test, resource/target epoch and restoration contracts remain separate from isolated shader tests. Zero Length must still execute the selected native branch.

Before activation, join type 3 to the **same signed-key queue**, including type replacement/collisions, target preparation, suppression, pending/wait flags and whole-tree retirement. Existing workspace queue serialization only covers type 0; refuse unsupported type 3 captures until separately versioned and proved. Do not introduce a parallel gameplay queue or silently serialize incomplete state.

## Changes and safety

New numeric AIM/STAGECLEAR audit/probe entry; opt-in record-draw callback in the canonical development trace; frame ledger script; evidence and coordination notes. The callback defaults null and is attached only to `arena-trace684`. It exports IDs, color/coordinate words and resource identity, not text or pixels. No native transition behavior was changed. No launcher was repointed to the diagnostic build. Ordinary Map Mode remains 683D, Workshop Mode remains 680B, and the separate Arena Trace command remains 684J.

Shipping save/load stays disabled. No original/save edits, original process, SC5300, protected scene capture/inspection, global input, focus change or desktop capture occurred. All uncommitted work and Claude records are preserved.

All new failures are pinned in `Tools/Artifacts/Arena685/failure-snapshot.json`, including source-path discovery errors. FB-050 retains **every** measured >16.67 ms row from 685A and both new user 684 journals: agent 32 slow/15 ≥33 ms (max 561.654 ms), first user 6124/41 (max 509.725), second user 3440/68 (max 475.194). These are mixed setup/diagnostic/active observations, not isolated representative-gameplay attribution. The hard 33 ms gate and C3 remain OPEN; no performance pass is claimed.

One bounded read-only delegate explicitly requested and observed `gpt-6-luna`/Medium, fresh context (`none`). The primary rejected its initial wrong-path missing-doc conclusion and required corrected literal reads. `delegation-usage.json` separates requested/observed identity and reported cumulative input/cache counts (537084/442752); counters establish neither context size, cost nor savings. Model observation is rollout metadata, not backend attestation.

## Current tests and next step

**Agent test:** numeric identity audit and exact 685A live entry/draw diagnostic PASS within the scopes above; stale Mission box reproduced. Corrected native transition remains blocked at the dependencies above.

**User test — optional:** the existing `Play Map Mode Development Arena Trace.cmd` still runs verified 684J. It can be used for existing Arena play; no repeat reproduction is needed and no visual correction is expected yet.

**Next actionable step:** recover the native startup shader request/call chain and type 3 FP/render-state join for C-014, then implement the selected branch in the shared queue and verify Mission plus Stage Clear on one corrected binary. Chest animation offsets, other Map Mode destinations, Workshop Mode furniture/mutation and broader persistence remain open.
