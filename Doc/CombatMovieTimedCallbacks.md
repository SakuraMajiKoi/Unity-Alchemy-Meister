# C2h3 — timed callback continuation

## Plan — 2026-10-03

Review pinned native D5/manager/return/clock contracts and numeric BTL callback bodies. Prove on-time/overdue selection, callback return to wait, nested subroutine ownership, final-record boundary, wrapped clocks and deterministic reconstruction. No movie entry/query bypass; original stopped checkpoint remains immutable.

Initial evidence: manager004085D0 calls00405090(0) before redirecting instruction pointer; this saves current instruction address on native return stack. Native004184F0 pops it on0x5. Managed timed dispatcher currently jumps without pushing. Native0044CA10 computes wrapping32 timeGetTime minus clock origin; manager uses wrapping signed32 timestamp subtraction. Managed comparisons currently widen to64 bits. Add isolated failing proofs, then correct these contracts only.

Native D5 completion compares cursor with last index, while manager compares cursor with vector count. Test observable managed boundary; do not invent final-record semantics without full host dispatch evidence. Review actual BTL callbacks structurally; execute only proven numeric/render-state paths with unknown imagery/audio/text quarantined.

Mandatory headless native/VM/order tests, followed by exact Unity6000.5.8f1 forecast/RMB/load regression for changed shared VM. Optional novice smoke check if captures/timing unchanged. Save proof distinguishes deterministic replay reconstruction from direct in-flight VM serialization, which is not implemented. No native save compatibility claim.

Deliverables: native exports under Tools/Artifacts/CombatC2h3, isolated callback test and numeric body inventory, corrected bounded VM contracts where proved, documentation and governing plan updates. Agent test must cover returns/nesting, strict overdue boundaries, large/wrapped elapsed times, no-target behavior, final-record boundary, repeat replay and unchanged original saves/RNG. User test optional: launch rebuilt port, Load Data, known leftward action; expect complete instant forecast and instant right-click return.

## Result — C2h3 bounded continuation complete

Two proven shared VM corrections implemented in `Sys4Vm.TryWaitTimedBranch`: push interrupted D5 address before a nonempty callback jump, and use wrapping32 elapsed/timestamp subtraction before signed delay/overdue tests. Nested authored0x5 returns now reach their own callers, then the wait. Missing target-1 still consumes record without creating a return frame. Existing native256-entry stack capacity guard remains.

No movie opcode enabled. Actual BTL entry remains unsupported0x236@0x10D24. Tests do not skip this boundary or run unknown pictures/text/audio. Full native interrupt manager, flag stack/source-switch errors, final-record host ordering, movie readiness/audio and live battle cadence remain separate gates.

## Native evidence

Pinned SYS4433 SHA-256 `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. Existing D5/manager exports: `Tools/Artifacts/CombatC2h2/NativeTimedCallbacks`. Additional read-only exports: `Tools/Artifacts/CombatC2h3/Native`, `NativeReturn`.

- Manager004085D0 at00408745..0040877A invokes00405090(0) before target assignment.00405090 saves current IP relative to active script base on per-context stack, then increments depth. Manager increments record cursor after target dispatch and requests Sleep(0).
- Return004184F0 pops per-context stack and restores saved IP; native also restores saved control flags when such stack exists. This milestone proves managed wait/callback return address ownership; complete native control-stack interruptions/source changes remain open.
- Clock initializer0044C8F0 stores fresh timeGetTime at timer+0x14. Reader0044CA10 subtracts that field in32-bit arithmetic. Manager subtracts elapsed from timestamp with x86 SUB and signed JGE/SETS. Preserve half-range/wrap behavior, including positive wrapped delay, rather than widening operands to64 bits.
- Overdue selection compares **next** record timestamp against elapsed, strictly negative after wrapping subtraction. Equal next timestamp selects current on-time target.
- D5 cursor>=last-index completion and manager cursor<vector-count are different contracts. Isolated managed D5 test confirms return after two callbacks in a three-record list. No claim that all native final records are skipped in every host/control path.
- Native host00411A40 invokes manager only with flag0x40 set and can interrupt active script/context. Existing managed wait combines polling with D5; broader interrupt-source and control restoration parity still requires integration proof.

## Authored BTL bodies and corrected terminology

BTL SHA-256 `8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404`. Numeric-only body inventory0xF52C..0x10F04 retained in final proof JSON; no strings decoded.

On-time entry0xF52C computes base52000+10 and selected layer from global0x3B2BAE*10, applies optional authored displacement, samples0x23C/presents0x20C and resets displacement. It falls through overdue entry0xF65C, which captures0xD0 elapsed relative to local0x1003, then follows authored table/arithmetic/position/alpha branches. Review is structural; full render/effect body not executed in this milestone.

**Correction to C2h2:** target0x10768 is a zero-operand0x5 return. Two terminal timed records point here, not to movie playback. Separate helper begins0x1076C and contains the gated movie path. Historical C2h2 `mediaTarget` label was wrong; target value/timestamps were correct. C2h2 documentation and future test metadata now use terminal return. Final C2h3 test dispatches actual authored0x5 through isolated numeric D5 registry and proves balanced returns; no media body executes.

## Agent proof and save scope

`TimedCallbackContractTests.cs`, `Validate-CombatServices.ps1 -TimedCallbacks`: **51 assertions PASS**, final evidence `Tools/Artifacts/CombatC2h3/Verified/CompletedFocused`.

- On-time, next timestamp equal/strictly overdue, nested calls/returns and repeated callbacks.
- Origin crosses uint32 boundary, elapsed wraps a full uint32 cycle, signed half-range delay wraps positive and waits.
- Target-1, D5 last-index boundary, real BTL terminal0x5 dispatch, balanced/max stack depth, no RNG/extra clock advance.
- Identical synthetic input/clock reconstruction repeats identically. This is deterministic replay proof, not direct in-flight VM snapshot serialization.

Existing Engage/cancel regression PASS:46 absolute cases,732 source hashes, repeat replay, forecast save roundtrip, unchanged physical QUICKSAVE/backup. C2h2 pointer/timeline50 assertions still PASS. Original RNG2888055511/draws5158 and actor/target HP/SP/FS unchanged.

Exact Unity6000.5.8f1 assembly `06270A93E78E4FC0B78B780501635414FFB98D4FD79A1B5358CB93A7EBD2D33F`, `Verified/Unity/Player`: complete forecast4.571 ms/18 populated texts/zero StepLimit; forecast/cancel hashes unchanged; RMB one injected16-ms display frame; FIELD clock replay and load/v2 backup PASS. No picture reopened/audio audition. No canonical movie player rerun required: modified contract is timed VM dispatch, movie backend unchanged. Earlier activation latency gate remains.

### Accepted trace differences — controlled evidence

Do not call numeric fixture hashes unchanged. Current Engage hash `32BD6D013A3D219703DAF83293B6C6B540F686DC6432DE2EA9DC671A62A2E16A`; cancel `EAB92D98AEAE482A23BB17E49753FDD0E74E0A0CD44AE25CEE5EB833C24575B5`.

`Verified/Regression/engage-differences.json` records61 changed leaves:47 executed-instruction counters (minus438), eight clocks (plus411 ms), six audio RestartCount fields (plus1). All other fixture leaves identical, including participants/RNG/movement/media operands. Delayed channel start shifts with clock; authored400-ms delay unchanged. These counters cannot be treated as original-engine timing proof.

Controlled private old-source reconstruction under `ControlledBaseline` reproduces prior Engage hash **exactly** (`5C795E1BF0450AF7BC8302E5DEF128E98B4B9CC8549B384EC6BD10E6B4D56248`). Instrumented private current source under `ControlledCurrent` reproduces new hash exactly and records588 BUNKIMOVE callback dispatches with balanced depth0 before entry. Source copies are diagnostic only; shipping source never reverted. This isolates changes to correction of prior callback return behavior during checkpoint reconstruction, rather than nondeterministic test timing. Backend/audio audition not performed; full native comparison of corrected earlier BUNKIMOVE timing remains open.

Save files themselves unchanged: QUICKSAVE `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2`, backup `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C`. V2 journal reconstructs clock/input state; direct timed-manager snapshot import/native save compatibility remains deferred.

### Development failures retained

BeforeFix47 assertions failed callback return/wrap as intended. AfterFix remaining boundary failure came from test omitting authored D3 reset: last index began0 instead of-1. BoundaryDiagnosis retained; inserted reset before registering records. Final51 assertions pass, including actual BTL terminal return. Existing nullable warning in Sys4RenderState remains unrelated.

## Reproduction

```powershell
& Tools/Automation/Validate-CombatServices.ps1 -TimedCallbacks -ArtifactDirectory Tools/Artifacts/CombatC2h3/Reproduced/Focused
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2h3/Reproduced/Regression
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -PlayerModes Forecast,Load -ArtifactDirectory Tools/Artifacts/CombatC2h3/Reproduced/Unity
```

Focused command builds current probe. Owned dotnet180 s, Unity build300 s, hidden player60 s. Disposable test saves only; installed Eushully location untouched. No opcode/effect ledger regeneration or increased battle coverage.

## Next actionable step

**C2i — movie entry coordination review:** document `Doc/CombatMovieEntryCoordinator.md` before implementation. Recover native entry-to-query/clock ordering and prepare a concrete integration contract for ready source/pixels, pending start, completed acknowledgment, duration destination and cancellation. Prove isolated atomic publication and stale/fault/retire ordering before enabling0x236. Explicitly retain activation/audio/unknown native failure gates rather than silently bypassing them.

**Agent test:** pinned native contracts and isolated entry/query/timed-owner ordering, first-frame completeness, exact-player/source/save/RNG regression.

**User test — optional:** launch rebuilt `Ported Game/Build/KamidoriPort.exe` → Load Data → known leftward action. Expect complete forecast immediately; right-click returns immediately. New playable battle entry/return will require mandatory comparison with original.
