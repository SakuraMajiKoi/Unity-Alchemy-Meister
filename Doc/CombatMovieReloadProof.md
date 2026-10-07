# Movie graph repeated-load and partial-failure evidence

2026-10-03 — C2f4e7. Public DirectShow experiment plus native static error recovery. No Unity source, opcode implementation, combat effects or runtime save changes.

## Scope and proof selection

Native 00421D60/004695B0 reuse existing graph without calling Stop/cleanup before adding another renderer/source. Test corresponding public API operations using immutable approved ordinary MVB010 bytes, resource 13419, SHA-256 `426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11`.

New `movie_reload_probe.h` / `--reload` is **not original loader execution**. Microsoft pinned Async Reader byte transport and numeric CBaseVideoRenderer observe sample metadata only. No IMediaSample buffer reads, pixels, text, windows, device audition or native save access. Every DirectSound renderer is verified at volume -10000 before any Run. Streams outlive graphs, including partial load. The source container/subtype is the already reviewed MPEG1System transport.

Headless numeric proof is selected because no Unity/display behavior changes. Existing player identity and previous runtime proof are retained, rather than rebuilding unchanged code. Original-process resource-manager ownership, exact game renderer callback/destination behavior and installed error callback remain independent gates.

## Results

Final evidence: `Tools/Artifacts/CombatC2f4e7/BothBranches/Reload`. Sixteen scenarios: x86/x64 × two repeats × four cases, all PASS.

| Case | Filters before → after | Result |
| --- | --- | --- |
| Stopped repeated load | 6 → 12 | Old source/renderer remain; new source/renderer connect successfully |
| Paused AddFilter | 6 → 7 | Renderer add succeeds; probe stops before active source/audio connection |
| Running AddFilter | 6 → 7 | Renderer add succeeds; probe stops before active source/audio connection |
| Synthetic failure after renderer add | 6 → 7 | Partial added renderer remains, no new source; old branch remains |

Repeated renderer name returns **VFW_S_DUPLICATE_NAME = 0x0004022D = 262701**, a success status, in all cases. SDK primary declaration: Windows SDK 10.0.26100.0 `um/vfwmsgs.h:471`. It does not replace the existing filter. Graph IMediaPosition IUnknown identity remains identical after each attempted load. Original source/renderer remain enumerated. Stop time stays **0.9970056 seconds**; stopped current stays 0. Running current is measured and variable.

After successful stopped reload, both audio renderers are muted, then Run is submitted. **Both old and new video renderers receive numeric samples**, and current reaches stop. Example x86 final repeat: 17 samples each; counts vary and are not parity constants. Thus old branch retention is active behavior, not merely unused filter objects. A fresh-graph replacement backend is not a demonstrated equivalent for this reuse path. Pixel destination competition and original audio effects were not observed.

After Stop, filters remain in graph; Stop alone does not clear branches. Releasing graph interfaces and graph detaches every owned first/second filter. Stream/filter lifetimes and owned-child completion PASS; no implicit rollback inferred.

### Active and failure limits

Active **AddFilter succeeds**. Adding an unconnected renderer makes graph GetState return **E_FAIL**, while its reported state still reflects paused/running. The probe captures eligibility before AddFilter and stops before adding/rendering source. Its **E_ABORT = -2147467260 is a safety guard, not a native loader failure**. No conclusion about full active reload or its eventual HRESULT is justified. Completing active Render could introduce a new unmuted DirectSound renderer before volume can be set, so this experiment does not execute that path.

Synthetic partial failure **E_FAIL = -2147467259** is deliberately injected before source construction, after successful renderer addition. It proves public graph retains partial mutation; it does not prove a specific native resource failure or ownership rollback. Native resource manager +444/+454/+464 and stage-specific source cleanup still require targeted evidence. Loader return remains ignored by native handler; do not substitute throwing/reset behavior as parity.

## Native error fallback recovered

Pinned SYS4433 SHA-256 `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. New read-only export `NativeFailure/function-00431c00.txt` closes prior fallback uncertainty:

- 004034E0 dispatches through 00476650.
- Enabled installed callback receives error buffer; zero return invokes fallback and disables callback mode. Otherwise fallback runs directly.
- **00431C00 only computes buffer length and WriteFile to existing handle +4 when handle != -1.** No graph rollback or throw occurs in this fallback. Error strings were not read. Installed callback behavior remains unproved; fallback alone cannot establish whole error policy.

## Build and regressions

Final research binaries under `BothBranches/Native`, SDK 10.0.26100.0, pinned Microsoft MIT commit `434f6002bdf9cf9829406c3ff2b33387982d6168`. Build identity now hashes new reload header as well as existing transport/sample/lifecycle/activation/worker/capture/bridge headers.

- x86 exe SHA-256 `AA2130586EEF4784888011EA97C0DD5296E8E0F50245C896A0E5EE4D77F2ED8E`.
- x64 exe SHA-256 `8B622CFF00D6556DACA27D782CF0A130231CC758C6DDD4794C5A63EE868DBCFF`.
- Module provenance verifies actual x86 SysWOW64 quartz, machine 014C, revision 10.0.26100.8972, SHA `D3020B659E0A3ABEF94783163099317DED00E8761543E8013548453B735E79FB`; x64 System32 quartz, machine 8664, revision 10.0.26100.8875, SHA `73130B6585BD86886AC23DE09469DD61E0CF78EEF8B0F5C7BB203817C8A7674C`. Same conclusions on these two revisions; not a universal codec claim.
- New exact x86 binary passes prior live bridge, prepared/blocked-Run cancellation, stale-generation rejection, native EOF and joined retirement. **40 lifecycle + 28 owner/pixel assertions PASS**, under `BothBranches/Headless`.
- Unity assembly remains `62FC6C90B8945ED382EF8AF71A023F8E5614D366A84BD738AAA3935D1E1C655B`; no new runtime test claimed. C2f4e6 first native picture 4.436 ms, forecast 5.348 ms, instant RMB/load proof still applies to that unchanged binary.
- QUICKSAVE `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2`, backup `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C` unchanged. No VM execution/RNG/damage changes.

Initial `Verified/Reload` failed when post-AddFilter GetState was incorrectly assumed to succeed. Evidence retained. Captured pre-add state fixes probe's eligibility decision. `Final/Reload` is earlier passing metadata-only matrix; `BothBranches/Reload` adds decisive dual-branch playback. First compilation under `Native` preceded active-source guard and was not executed.

```powershell
& Tools/Automation/Build-MovieGraphProbe.ps1 -OutputDirectory Tools/Artifacts/CombatC2f4e7/Reproduction/Native
& Tools/Automation/Validate-MovieReloadProbe.ps1 -NativeDirectory Tools/Artifacts/CombatC2f4e7/Reproduction/Native -ArtifactDirectory Tools/Artifacts/CombatC2f4e7/Reproduction/Reload
& Tools/Automation/Read-MovieDecoderProvenance.ps1 -CaptureDirectory Tools/Artifacts/CombatC2f4e7/Reproduction/Reload
& Tools/Automation/Validate-MovieBridgeProbe.ps1 -NativeDirectory Tools/Artifacts/CombatC2f4e7/Reproduction/Native -ArtifactDirectory Tools/Artifacts/CombatC2f4e7/Reproduction/Headless
```

## Next implementation gate

C2f4e8: recover and implement owned-worker current/stop query, seek/rate and loop restart command boundaries, with numeric operation/order/EOF proof and stale source rejection. Preserve original waits and instant complete publication. Active repeated-load completion, native resource failure/callback, audio, generic readiness and actual BTL placement remain explicit further gates; existing owner reuse foundation does not decide whether to discard native retained branches. Opcode 0x236 stays unsupported.

**Next actionable step:** C2f4e8 worker query/seek/rate/loop controls. **Agent test:** completed native queries, seek/rate/restart order, retained ownership/cancellation, source generations and prepared first/changing-frame proof; runtime forecast/cancel/load/save/RNG after integration. **User test — optional:** unchanged port → Load Data → known leftward action → forecast immediately → right-click returns immediately. First playable battle/return retains mandatory original comparison.
