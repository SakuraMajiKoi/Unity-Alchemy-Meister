# C2g3 — completed Run acknowledgment

## Review and plan (2026-10-03)

Native evidence: C2d `NativeLifecycle/function-004689c0.txt` calls Run before storing retained flags, playing and surface status. HRESULT is ignored. `00468af0` clears pending immediately before that synchronous call. The host cannot interleave configuration propagation during native Run. No initialized retained flags are proved before first start.

1. Keep prepared pixels publishable immediately. Submit Run without blocking display; commit flags/status only from a completed task on the host thread. A negative returned HRESULT still commits native state; transport failure does not pretend Run completed.
2. Preserve synchronous callback compatibility. Reject overlapping scheduling while Run is outstanding. Retired/rebound sources reject late acknowledgments.
3. Read actual pending/scheduled or completed/retained flags. Queue prepared-bank audio updates during outstanding Run, preserving order; never substitute invented retained zero. Configuration-bank dispatch remains a separate gate: callers must preserve configuration operand snapshots/order.
4. Use correlated KMB2 Run replies for canonical Unity lifecycle. Legacy KMB1 remains a separate frame-transport experiment.
5. Prove delayed/failing/canceled/rebound acknowledgment and ordered audio propagation headlessly; run muted real worker and canonical Unity GPU/forecast/load regressions. Unknown media stays quarantined; immutable saves and opcode coverage unchanged.

Proof levels: headless state/order tests plus owned worker and Unity runtime tests. User smoke optional if all pass. This milestone does not close normal audio, VM movie dispatch, generic readiness or combat entry.

## Delivered

`Sys4PreparedMovieLifecycle` accepts a completed-Run `Task<int>`. Submission clears pending and enters Starting, without writing new retained flags/playing/status. `CompleteStart` polls and commits on the host thread only. A returned negative HRESULT commits, matching native ignored HRESULT; task fault/cancel remains observable and cannot claim native completion. The synchronous Action overload requires an actually completed call, not asynchronous submission. Scheduling while Starting rejects explicitly. EOF cannot use prior playing state while a new Run is outstanding.

Prepared pixels remain publishable during Starting. Source/pixel epoch changes or retirement reject late acknowledgment. Retired backend cleanup remains asynchronous and idempotent. Cancellation does not attempt to undo an already executing COM call.

`TryReadAudioFlags` supplies scheduled flags only while pending and retained flags only after completed Run. Starting and unscheduled first-start state supply no valid snapshot. New audio-bank entries require the identical movie bank/owner/source epoch. A bounded 64-operation research queue defers whole-bank updates during Starting, preserves submission order, and reads operands only when drained on the host thread. Overflow is explicit. Caller configuration snapshots and complete VM bank dispatch remain separate gates; no production configuration setter is claimed. Pixel-only mismatch rejects rather than routing through unrelated flags.

Canonical Unity proof now uses KMB2 correlated Run acknowledgment; KMB1 remains a separate legacy frame experiment. Background bridge continuations do not mutate host movie state. Flags2 in canonical test and flags0x20002 in audio test are explicit synthetic retained-picture/category proof cases, not the authored first battle flags0.

## Evidence

Final artifacts: `Tools/Artifacts/CombatC2g3/Verified/CompletedHeadless`, `Verified/Unity/Player`, `Verified/Regression`.

- 43 acknowledgment assertions: delayed completion, negative HRESULT, pending versus retained flags, ordered deferred updates, bounded queue, cancellation/fault, retired/rebound/pixel-changed sources and foreign same-slot owner.
- Existing 40 lifecycle + 28 owner/pixel and 1,587 audio propagation assertions (1,568 routing combinations) PASS.
- Actual x86 Run acknowledgment: prepared publication0.4537 ms, submission0.9534 ms; approved first RGBA hash unchanged. Two deferred updates use real retained Music flags, retain requested5555, actual attenuation remains-10000; exactly one Run and joined retirement.
- Actual KMB2 cancellation while worker phase2/Run blocked: cancellation submit0.1288 ms, owner/pixels invalid immediately, Run acknowledgment canceled, no retained-flags commit, executing Run completes before worker joins. Existing KMB1 blocked-Run/zero-Run cancellation regressions PASS. Audio experiment and queued cancellation regressions PASS; no audio audition.
- Unity6000.5.8f1 assembly **D1A82242C6486769516A0D56E0B178B0421E69CC764F4F6817C51F22A425471E**: prepared copy+GPU4.393 ms, Start submit2.608 ms. Submission log proves playingFalse/retained unavailable; completed acknowledgment commits on host at70.175 ms. This elapsed acknowledgment includes host polling and is not a COM-only duration or instant activation claim. Cold compositor32.206 ms stays outside activation.
- All changing GPU buffers exact; first PNG hash59BDF8D11FB432B0649090B01B91CD7DA57D88438871DFF7A7C6CC61DF325DDC unchanged, not reopened. Forecast5.194 ms, zero StepLimit frames, all18 texts complete; immediate RMB one16-ms injected frame, load/v2 backup PASS. BridgeAudio submission1.814 ms/configure and1.083 ms/update batch PASS.
- Engage/cancel46 absolute cases,732 source hashes and fixture/RNG/damage unchanged. QUICKSAVE00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2 and backupD5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C unchanged.
- Native executable unchanged, reused pinned C2g2 x86 **CAA1FEEA31A5E5BEBD6BFC59E7119F6DCB13C03538E383E36983CFA102C5120B**. No source media modification or original save-location access.
- Development corrections: test build initially had a local-name collision, corrected. `Verified/FinalHeadless` retains failed cancellation test: it assumed wrapper task cancellation would propagate synchronously. Correct test awaits the wrapper completion before observing canceled acknowledgment; `CompletedHeadless` passes. Production cancellation behavior was unchanged. No failing run discarded or relabeled.

## Reproduction

```powershell
dotnet build Tools/Probes/MovieDecoderProbe --no-restore -v quiet
& Tools/Automation/Validate-MovieBridgeProbe.ps1 -AudioControls -NativeDirectory Tools/Artifacts/CombatC2g2/Verified/Native -ArtifactDirectory Tools/Artifacts/CombatC2g3/Reproduction/Headless
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -CanonicalSurfaceProbe -PlayerModes Bridge,BridgeAudio,Forecast,Load -NativeBridgeDirectory Tools/Artifacts/CombatC2g2/Verified/Native -CanonicalMovieOracle Tools/Artifacts/CombatC2f4e3/Final/native-first-oracle.json -MovieEntryFixture Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json -ArtifactDirectory Tools/Artifacts/CombatC2g3/Reproduction/Unity
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2g3/Reproduction/Regression
```

## Remaining gates

Prepared instant picture and completed Run ownership are proved for approved fixture. Actual generic readiness, audible onset/synchronization/production gain, VM configuration-bank dispatch, negative-volume CRT, fresh VM query conversion, raw-seek flushing, loop scheduling, physical active reload/native resource callback failures and actual BTL placement remain open. Opcode0x236 remains unsupported; no opcode/effect coverage or ledger regeneration.

**Next actionable step:** C2h — review native movie current/stop query units, integer conversion and authored wait ownership; document contract and prove fresh completed query consumption without blocking display or inventing Starting values. **Agent test:** native conversion/order, stale/canceled replies, lifecycle and exact-player picture/forecast/load/save/RNG regressions. **User test — optional:** rebuilt port → Load Data → known leftward action → complete forecast immediately → RMB returns immediately. No new playable combat or sound expected yet; first playable battle/return still requires original comparison.
