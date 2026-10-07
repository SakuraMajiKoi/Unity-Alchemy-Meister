# C2f4d: Run blocks queries while the media clock advances — 2026-10-02

## Decision

**Use actual native render-sample callbacks for changing-frame publication. Do not select a prepared FFmpeg frame solely from graph current position.** The reconstructed graph can finish Run with current already advanced while rendering its first sample, whose timestamp is still approximately zero. A current-time-only adapter would show a different frame at that boundary.

Preparation/host responsiveness foundations remain valid. Full C2f4 media/VM integration stays open, including native preroll pixels, canonical bank ownership, audio configuration and original audiovisual comparison. No movie opcode or new player/gameplay change in this substage.

## Measurement

`--worker-onset` adds a dedicated numeric position observer to the owned-worker experiment. Both COM threads initialize MTA; the position interface is retained until observer joins. Observer polls real get_CurrentPosition/get_StopTime and records call start/end/worker phase. The renderer independently stamps the first DoRenderSample metadata callback and sample start time. No sample-buffer read, image export, device audition, window or original process. DirectSound stays verified muted before Pause/Run.

MTA interface sharing follows the documented same-apartment model; object-level method locks can still block calls. The UI/test host never issues these COM queries. Observer joins before graph release. [Microsoft MTA contract](https://learn.microsoft.com/en-us/windows/win32/com/multithreaded-apartments).

Final four-process x86/x64 matrix:

| Architecture/repeat | Run call | First render callback | First sample start | First observed current | First position query cost |
|---|---:|---:|---:|---:|---:|
| x86 / 0 | 237.084 ms | 237.069 ms | -55 × 100 ns | 0.2369893 s | 235.562 ms |
| x86 / 1 | 93.687 ms | 93.689 ms | -55 × 100 ns | 0.0929893 s | 91.811 ms |
| x64 / 0 | 88.090 ms | 88.108 ms | -55 × 100 ns | 0.0869886 s | 86.471 ms |
| x64 / 1 | 88.693 ms | 88.685 ms | -55 × 100 ns | 0.0889899 s | 86.975 ms |

Each initial query begins during Starting but returns only after Run; **zero successful queries finish during blocked Run**. First render is essentially simultaneous with Run return at this measurement resolution, even though its sample time remains -55 ticks. Current has already advanced by roughly the blocking interval. Exploratory matrix retains a 510.673 ms cold Run with the same relation. Absolute timings are machine/load observations, never shipping constants.

This falsifies two tempting approaches:

1. Moving current queries to a second thread does not make them available during activation; they block too. Never call them from the display thread.
2. Taking the first post-Run current and selecting the latest normalized decoder PTS would skip the native first sample. Do not reset native current to zero either: the real query is already positive.

A cached native first picture may support immediate presentation, but subsequent updates must follow actual callback deliveries and ownership. Callback cadence/drops and graph current/stop queries are separate native behaviors. Preserve both rather than inventing a shared timer.

## Scope limits

GetTime timestamps, render callbacks and graph current are not physical audible-device onset. The probe remains silent and makes no claim about hardware latency or sound heard by the user. Likewise, callback timing does not yet prove exact RGB pixels or copying into the VM canonical surface. Those are the next concrete dependencies.

No shipping observer thread, ABI, playback loop or audio service added. Current frame-preparation service still exposes normalized decoder timestamps by their correct name; these are not used to drive a movie VM owner. Eight ordinary worker/cancel regressions, 24 stopped graph constructions and six sample/seek/EOF regressions PASS. Last validated player remains C2f4c assembly `EF513ACABB42235539614F33CC09D89DD2C350671EB19626D7FB5C6423B77B06`; forecast/cancel/load/save evidence unchanged.

## Reproduction

```powershell
& Tools/Automation/Build-MovieGraphProbe.ps1 -OutputDirectory Tools/Artifacts/CombatC2f4d/Final/Native
& Tools/Automation/Validate-MovieWorkerProbe.ps1 -ObserveOnset -NativeDirectory Tools/Artifacts/CombatC2f4d/Final/Native -ArtifactDirectory Tools/Artifacts/CombatC2f4d/Final/Onset
```

Final callback/sample/current JSON and source identities under `CombatC2f4d/Final/Onset`. Earlier exploratory matrix under `Onset`; worker/metadata/sample regressions under named directories. Hidden owned-process cap 60 seconds, preparation five seconds, worker lifetime ten seconds, observer max 4096 records. No source asset modification or installed-save access.

**Next actionable step:** C2f4e — recover actual preroll/render RGB24 pixels into retained canonical frame buffers, then prove callback-driven publication with graph clock/EOF preserved. **Agent test:** native first/changing-frame bytes, source/surface generations, cancellation/retirement, callback order and canonical first-frame upload; forecast/cancel/load/RNG when integrated. **User test — optional:** current rebuilt player → Load Data → known leftward action → complete forecast immediately → right-click returns immediately. Avoid Engage; first rendered battle/return retains mandatory original comparison.
