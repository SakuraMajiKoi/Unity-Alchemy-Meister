# C2h2 — BTL duration writeback and clock ownership

## Plan — 2026-10-03

Recover native pointer setup0x61/0x12C, destination writer00426750, sampled clock0x23C and direct clock0xD0. Numeric-only BTL scan identifies duration storage and callers/local4098 timeline producers. Original checkpoint must remain at unsupported0x236; no bypass or host-invented battle progression.

Native00429C80 evaluates row operand4 before width3, then column5/base2/destination1. Correct managed row/width ordering and test invalid operand priority. Prepared completed stop-time sample is written through actual VM pointer machinery in an explicitly isolated contract test, never by skipping movie entry in live session.

Prove original checkpoint row/slot/table provenance, untouched neighboring cells/RNG, duration/start/deadline arithmetic and callback ordering. Keep integer timeline separate from exact graph EOF. Run headless proof first; rebuild exact Unity6000.5.8f1 and verify prepared first picture/fresh EOF/forecast/RMB/load. Unknown text/images/audio stay quarantined; no opcode coverage claim from isolated slices.

## Result — C2h2 complete

Recovered destination/table ownership, authored timeline arithmetic, callback registry and clock dependencies. Corrected `Sys4Vm.TryIndexPointer2D` to evaluate row before width, matching native error priority. No movie opcode enabled. Authentic checkpoint still stops at unsupported `0x236 @ BTL 0x10D24`; no battle continuation, damage or new RNG draws claimed.

Proof selection: mandatory headless numeric/VM proof plus exact rebuilt Unity regression for shared VM/input/presentation. Optional manual smoke check because existing visible behavior and hashes remain unchanged. First playable battle requires a mandatory original comparison.

## Pinned sources and native contracts

- SYS4433 SHA-256: `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`.
- BTL.BIN SHA-256: `8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404`; numeric scan covers 3,076 instructions without reading text or imagery.
- Read-only exports: `Tools/Artifacts/CombatC2h2/NativeContract`, `NativePointerClock`, `NativeTimedCallbacks`.
- `0x61 / 004277A0`: evaluate index operand3, resolve base2, assign destination1; advances seven words.
- `0x12C / 00429C80`: evaluate row4, width3, column5; wrapping signed multiplication/addition; resolve base2, assign destination1; advances eleven words. Managed row/width order corrected; unbound row takes precedence over unbound width.
- Pointer assignment `00416900`, type0xC: local pointer contains resolved base address plus index times four. Writer `00426750`, type0xC: resolves destination pointer at write time, then writes encoded native integer. Managed VM's existing logical integer representation remains intact.
- `0x23C / 00417E50`: sample timeGetTime, move previous sampled time to field55DF4, new sample to55DF0; no wait. `0xD0 / 004295C0`: fresh timeGetTime to destination1; no wait. Both wrap as unsigned32 clock values.
- `0x21C / 00417DF0`: presentation coordination flag0x400, not a timer wait. Periodic manager `0xCD / 00418810` is separate from BTL's D3/D4/D5 registry.
- `0xD4 / 004295F0`: count2 first, then timestamp step1 plus preceding record timestamp, targets3/4; count is re-read each iteration. Native D5 `00425FC0` initializes/sorts timed records; its completion uses last index, while manager `004085D0` bounds vector count. No generalized final-record dispatch claim follows from registry proof.
- Manager `004085D0` chooses overdue target when next timestamp is strictly less than elapsed. Its native sleeps are authored scheduling behavior; replacing them with visible partial calculations would violate instant publication.

## Actual stopped-checkpoint timeline

| Field | Authored source | Current value |
|---|---|---|
| Row | local0x1000 | 1 |
| Movie slot | local11 | 43 |
| Duration destination | `0x61 @ 0x10D48`: base0x3B6E5B + row | global0x3B6E5C = 0 |
| Timeline marker | `0x61 @ 0x10D78`: base0x3B6E37 + row | global0x3B6E38 = 1 |
| Matrix width | global0x3B3B61 | 10 |
| Scheduled action time | base0x3B52D3, row6, column selected row1 | global0x3B5310 = 0 |
| Planned timeline | local0x1002 | 1100 ms |
| Host clock | original VM timer | 136186 ms |

The marker's producer/meaning before entry remains open: do not name it actual graph start time. `0x23F @ 0x10D64` follows movie entry and writes the duration pointer. Review does not execute this opcode.

Authored helper `0x10E30..0x10F04` computes marker plus duration, compares planned timeline with strict signed less-than, and only on that branch sets planned timeline to scheduled action time plus duration. These are different fields. Completed C2h muted backend sample0.9970056 seconds converts to997 ms: marker1+997 gives deadline998; planned1100 does not extend. Isolated forced branch with planned997 extends to scheduled0+997, yielding997. Preserve this distinction and signed overflow.

Other planned timeline producers: initialization0 at0xD1C4, local0x1001+local0x1000 at0xE8B8, movie extension0x10EE8, and local0x1001+600 at0x13FC8. Integer authored scheduling is separate from exact-double graph EOF.

Registry setup `0xF1C0..0xF288`: interval16, count=planned/16+1=69; D3 reset, D4 registers69 frame records, another frame record16 ms later, then two terminal return records one ms apart. Total72 records: first16, regular last1104, extra1120, terminal1121/1122 ms. Frame target0xF52C, overdue target0xF65C, terminal target0x10768. D0 captures local0x1003 origin before D5(-1) authored wait. Overdue callback D0/subtract computes fresh elapsed time. **C2h3 correction:**0x10768 is plain0x5 return, not a media callback; separate helper begins0x1076C and later reaches gated0x236. Historical C2h2 JSON field `mediaTarget` was a mistaken label; operands/timestamps remain correct. Opcode0x5 requires a real return frame.

## Verification and limitations

`Tools/Probes/CombatBoundaryProbe/MovieDurationTimelineReview.cs` records original row/slot/cells and numeric contexts. `MovieDurationWritebackTests.cs` uses isolated VMs and authentic pointer/arithmetic/branch/return/registry instructions. Query output is supplied by an **explicit synthetic opcode0x55 service boundary** using recorded completed C2h reply; it is not live0x23F integration or authentic continuation through0x236.

Final `Verified/ValidatedRegression/TraceFinal/movie-duration-writeback.json`: **50 assertions PASS**, five duration values (997,0,-1,int.MinValue,int.MaxValue), fifteen branch boundary/wrap cases, pointer neighbors/RNG, row-before-width failure,72 callback records, clock origin/37-ms fallback elapsed, unsigned clock wrap, zero introduced waits, unchanged original VM. Registry targets/order proved; full callback execution/cadence and final-record scheduling remain open.

Engage/cancel regressions PASS:46 absolute cases,732 source hashes, identical replay/checkpoint fixtures, original QUICKSAVE and backup preserved. RNG remains2888055511, draws5158; actor HP/SP18/10, target12/0, FS15 unchanged.

Unity6000.5.8f1 rebuilt assembly SHA-256 `55B323CB5FFC00FDD9F4ED146FF34211D060E6C6A22A788BE5E9E98CAEAB42A7`, evidence `Tools/Artifacts/CombatC2h2/Verified/Unity/Player`:

- Canonical approved first picture byte-exact: copy0.036 ms plus GPU upload/readback4.353 ms; preparation33.997 ms outside activation. All changing captured buffers byte-exact.
- Run submission2.289 ms; host completed acknowledgment74.895 ms. This is not instant backend activation or COM-only duration. Earlier cold559.292-ms gate remains.
- Fresh completed EOF current/stop0.9970056 seconds,997/997 ms; nonloop owner deletion/retained allocation proof PASS.
- Complete forecast4.421 ms,18 populated texts,zero StepLimit frames; forecast/cancel image hashes unchanged. RMB release completes one injected16-ms display frame. Load/v2 backup PASS.
- Cursor composition samples include16.263/16.344 ms; these measurements do not prove universal frame-budget parity. No new sequential forecast behavior observed.

No image reopened, unknown text inspected or audio auditioned. Only approved MVB010 worker graph ran, muted. No opcode/effect ledger coverage changed.

Development failures retained: initial patch applied no edits; missing Legacy namespace corrected; expanded return test initially lacked synthetic caller and failed with `subroutine return stack is empty` in FinalRegression/DiagnosedRegression. Added explicit0x8F caller to preserve authentic0x5 semantics; final50 assertions pass. Earlier30-assertion regression is superseded by ValidatedRegression, not overwritten.

## Reproduction

```powershell
dotnet build Tools/Probes/CombatBoundaryProbe --no-restore -v quiet
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2h2/Reproduced/Regression
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -CanonicalSurfaceProbe -PlayerModes Bridge,Forecast,Load -NativeBridgeDirectory Tools/Artifacts/CombatC2g2/Verified/Native -CanonicalMovieOracle Tools/Artifacts/CombatC2f4e3/Final/native-first-oracle.json -MovieEntryFixture Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json -ArtifactDirectory Tools/Artifacts/CombatC2h2/Reproduced/Unity
```

Owned bounded processes: dotnet180 s, exact Unity build300 s, hidden player60 s. Runtime tests use disposable GUID saves; no installed native saves accessed.

## Next actionable step

**C2h3 — timed callback continuation:** review native D5/manager dispatch, on-time/overdue callback bodies, return/clock snapshot ownership and final-record boundaries; write `Doc/CombatMovieTimedCallbacks.md` before implementation. Prove isolated continuation/order and save replay before connecting BTL movie/query services. Keep0x236 gated until media readiness/audio/synchronization and atomic VM publication are proved.

**Agent test:** native dispatch comparison, isolated on-time/overdue/final-boundary and clock/save assertions; existing exact-player forecast/RMB/load/source/save/RNG regressions.

**User test — optional:** launch rebuilt `Ported Game/Build/KamidoriPort.exe`, choose Load Data, select known leftward action. Expect complete forecast immediately; right-click returns immediately. No new playable combat or sound yet. First playable battle/return remains a mandatory original comparison.
