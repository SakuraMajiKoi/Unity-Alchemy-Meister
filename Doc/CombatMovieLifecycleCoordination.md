# Prepared movie lifecycle coordination

2026-10-03 — C2f4e6. Delayed start and nonloop completion foundation; no movie opcode wiring or battle effects.

## Recovered boundaries

Original SYS4433 SHA-256 remains `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. Read-only native exports; no original process, save access or unknown media execution.

- `CombatC2d/Native/function-00467fe0.txt`: pending +424=1, start +428=0, raw delay +42C and scheduled flags +430. Scheduling does not run backend.
- `CombatC2d/NativeLifecycle/function-00468af0.txt`: first eligible service captures zero-sentinel start; unsigned wrapping elapsed >= delay clears pending **before** Run. Suspension is decided by caller in 00411A40; coordinator receives explicit eligibility rather than guessing host state.
- `CombatC2d/NativeLifecycle/function-004689c0.txt`: available control Run precedes retained flags +440, playing +460, loop bit +43C and surface status. Absent control returns before those mutations; Run HRESULT is not branched on. Research bridge submits Run asynchronously; this does not prove native blocking/query timing parity.
- `CombatC2f4e4/Native/function-00411a40.txt`: current>=stop detects EOF. Nonloop cleanup 00469330, conditional transparent clear, owner destructor/delete, then slot zero. Flag2 retains pixels while deleting owner. Loop has a separate Stop/Seek(0)/Run path, never this deletion policy.

## Reload and failure review

New exports under `Tools/Artifacts/CombatC2f4e6/Native` and `NativeFailure` narrow unresolved behavior:

- Destructor **00469110** calls 00468B60 then releases remaining interface members/base owner. It is distinct from an ordinary Stop.
- Immediate-start variant **00420E80** shares allocate-if-absent and 004695B0 load, ignores loader return, applies audio and calls Run. It provides no hidden rollback before load.
- Renderer constructor **00468DC0** initializes renderer state. Loader stores the new renderer +420 before checking constructor result. Destination +434, renderer interface +41C, resource manager +444 and handle +454 are assigned at different stages; final resource ID +450 and ownership +464 are written on successful completion. Failed preparation cannot be assumed to leave previous owner untouched.
- Error reporting **004034E0 → 00476650** dispatches an installed callback when enabled; callback zero invokes fallback 00431C00 and disables that callback mode, otherwise fallback runs directly. This wrapper itself neither throws nor restores the graph. Exact installed callback/fallback effects remain unproved. Error text was not read.
- Existing 004695B0 failure branches return zero after stage-specific cleanup/reporting. Handler ignores that return. A managed exception or automatic graph reset would need independent parity proof. Populated-graph repeated-load/filter retention remains open; this milestone does not claim it solved.

## Implementation

New `Sys4PreparedMovieLifecycle` coordinates an **already prepared** movie owner, captured source epoch and canonical pixel binding. Constructor validates ownership and surface/resource agreement before use. It does not allocate native owners, load resources, evaluate opcode operands, select audio, restore saves or prepare a codec.

`Schedule` and `AdvanceStart` preserve native raw uint32 delay, zero sentinel, wrapping threshold, eligibility gate, replacement schedule and clear-before-Run order. Flags are captured before invoking backend delegate, avoiding reentrant schedule changing the flags being started. Loop scheduling fails explicitly before mutation until its restart contract has a backend implementation.

Publication requires both current owner/source and current canonical binding. Completed finite backend positions drive nonloop EOF; no invented host-duration timer. Invalid/nonfinite query values remain explicit recovery gates. Callers must supply a completed backend query, not stale Starting snapshots.

Retirement disables publication/pending immediately, applies the reviewed clear/retain policy and retires owner; decoder cleanup is submitted asynchronously and exposed as one idempotent task. Stale coordinator cleanup releases only its own backend, leaving new owner/pixels untouched. Backend failures remain observable on that task. Managed invalidation precedes physical cleanup to keep display thread responsive; this architecture does not claim native COM callback/thread equivalence. Delegates must submit without blocking.

Live isolated canonical player now uses this coordinator for pending start, publication and actual EOF. Test deliberately chooses **flag2** to prove retained-picture/absent-owner branch; authored first battle flags are **0**. Both branches have headless proof. After EOF, a new prepared record differs from deleted owner while canonical allocation remains unchanged. No active VM BTL placement or generic graph reload is implied.

## Verification

Evidence `Tools/Artifacts/CombatC2f4e6/Final`:

- Headless **40 lifecycle assertions** plus **28 owner/pixel assertions PASS**. Includes zero delay, suspension, zero sentinel, unsigned threshold/wrap/raw negative delay, reschedule, clear-before-Run, early EOF rejection, both pixel policies, absent owner after EOF, async/idempotent cleanup, stale reload, prepared cancellation, cleanup failure, absent interface and explicit loop/nonfinite-query gates.
- Existing real x86 bridge first/changing pixels, native EOF, prepared/blocked-Run cancellation and joined retirement PASS. Source bytes remain approved ordinary MVB010, audio muted.
- Exact Unity **6000.5.8f1** assembly SHA-256 **62FC6C90B8945ED382EF8AF71A023F8E5614D366A84BD738AAA3935D1E1C655B**. No failed build or runtime retry in this milestone.
- Compositor preparation **31.385 ms outside activation**. First copy **0.046 ms**, composition/GPU readback **4.390 ms**, total **4.436 ms**. Start submit **0.645 ms**. Actual changing callbacks compose byte-exactly; current=stop **0.9970056 s**, 22 callbacks, 419 completed query cycles. Observations, not timing constants.
- EOF deletes owner, late frames reject, retained composition remains exact, later transparent clear keeps allocation, frozen present snapshot survives and backend retirement joins. First PNG hash remains `59BDF8D11FB432B0649090B01B91CD7DA57D88438871DFF7A7C6CC61DF325DDC`; previous observation reused without reopening.
- Forecast first complete publication **5.348 ms**, zero StepLimit frames; RMB one injected **16-ms** frame. Load/v2 backup PASS.
- Headless Engage/cancel: 46 absolute cases, 732 source hashes, fixture identities unchanged, RNG/damage unchanged. Honest boundary remains **0x236 @ 0x10D24**. QUICKSAVE `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2`, backup `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C` unchanged.

```powershell
dotnet build Tools/Probes/MovieDecoderProbe --no-restore -v quiet
& Tools/Automation/Validate-MovieBridgeProbe.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f4e6/Final/Headless
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f4e6/Final/Regression
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -CanonicalSurfaceProbe -PlayerModes Bridge,Forecast,Load -MovieEntryFixture Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json -CanonicalMovieOracle Tools/Artifacts/CombatC2f4e3/Final/native-first-oracle.json -ArtifactDirectory Tools/Artifacts/CombatC2f4e6/Reproduction/Unity
```

## Remaining gates

C2f4e7: focused owned native numeric experiment for repeated loading into a populated graph and stage-specific failure, using only approved ordinary movie bytes and muted audio. Establish retained filters/interfaces, resource ownership, query results and cleanup behavior before generic reuse. Follow with query/seek/rate/loop/fast-forward, movie audio, generic VFS readiness and actual BTL lifecycle integration. Research child limits cannot become game waits/cache policy. Opcode 0x236 remains unsupported until complete entry contract closes.

**Next actionable step:** C2f4e7 native repeated-load/failure proof. **Agent test:** pinned numeric graph/interface/resource/cleanup evidence, stale callbacks and instant prepared publication; current forecast/cancel/load/save/RNG gates after integration. **User test — optional:** rebuilt port → Load Data → known leftward action → complete forecast immediately → right-click returns immediately. First playable battle/return still requires original comparison.
