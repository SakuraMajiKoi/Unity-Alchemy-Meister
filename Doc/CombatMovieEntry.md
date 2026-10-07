# C2d: retained movie entry review and backend readiness

2026-10-01. User confirmed C2c and authorized the next step. C2d completes numeric resource provenance, native entry/lifecycle review and a real Unity preparation capability check. Shipping combat `0x236` remains unsupported. No battle movie was played, presented, captured or auditioned; no damage/RNG behavior was added.

## Source identity and numeric provenance

Native SYS4433 SHA-256: `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. Exports under `Tools/Artifacts/CombatC2d/Native`, `NativeLifecycle`, `NativeQueries`, `NativeConstants`, `NativeVolumeMath`. Reproduce with `Export-CombatServices.ps1 -ArtifactDirectory <new stage> -Addresses @(<addresses below>)`. Dumps contain native numeric interfaces, not shipping proprietary implementation.

Two fresh numeric Engage replays match. Final fixture: `Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json`, SHA-256 **5C795E1BF0450AF7BC8302E5DEF128E98B4B9CC8549B384EC6BD10E6B4D56248**. Stop remains BTL **`0x236 @ 0x10D24`**. New fields are research observations; fixture hash change does not indicate a game-state change.

- Operand 1: local integer pointer 0 → global **0x3B6E2C → 13419 / 0x346B**. BTL `0x61 @ 0x10CDC` binds base 0x3B6E2B + local 0x1000=1.
- Operand 2: local 0xB → **43**; existing canonical surface **304×304**, native movie status 0, no retained movie owner.
- Operand 3: immediate **0** (movie flags).
- Operand 4: local pointer 1 → global **0x3B5310 → 0 ms**. BTL `0x12C @ 0x10CF8` binds base 0x3B52D3 + row 10 × stride 6 + column 1.
- Clock at entry: 136186 ms. Channel 3's separately authored 400 ms delayed SFX request remains pending.

Priority VFS numeric resolution selects **MVB010.MPG**, OriginalArchive, offset 16781392, length 466948, payload SHA-256 **426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11**. Header `000001BA210001000380492F000001BB`; MPEG sequence header at byte 2078: **368×368**, aspect code 1, frame-rate code 5. Structural start-code scan sees video E0 and audio C0. Header occurrences are structural evidence, not a decoded frame count or duration.

`MovieEntryReview.cs` reads pointer bank addresses through reflection confined to the research executable; never mutates VM pointers or executes entry. Operand observations occur before each instruction; pointer destinations of binding instructions still show their previous address there. The explicit movie-entry observation contains the final bound addresses. Do not mistake the pre-bind values for movie operands. Ancestor initialization of these tables remains a separate data-system audit; current read provenance is proved.

## Native contract

`0x236`, handler **00421D60**, progress **9**:

1. Evaluate operand **2**. Use the distinct retained movie bank `ctx+56E60`, not canonical texture bank `ctx+54E2C`.
2. Allocate 0x478-byte movie owner only if absent. Constructor 004693E0 / graph initialization 00469230; initialization failure throws native engine exception 0x10005. Existing owner is reused; blindly destroying/replacing it is not the demonstrated handler contract.
3. Require an existing canonical destination surface. Missing surface throws before evaluating resource operand 1.
4. Evaluate operand **1**, load through **004695B0** using resource manager `ctx+A0700`, indexed resource and destination. Loader connects the native custom source/texture renderer to a DirectShow graph and uses the destination's existing surface metadata. Resource bytes are not still-image decoding and are not a filename guess. The handler does not branch on the loader's returned status; exact failed-graph recovery remains open.
5. Evaluate operand **3**. Configure movie sound category/enabled state and scaled volume through 00405200 / 00405190 / 00407CE0 / 00468010 / 00468B40.
6. Evaluate operand **4**. **00467FE0 schedules start**, storing pending=1, start=0, raw uint32 delay and flags. Set engine movie-service work flag `ctx+9F6EC=1`. Script continues; this opcode does not wait for playback completion.

**00468AF0** services start under the same host suspension/override gate as delayed SFX/voice. First eligible host update captures the zero-sentinel clock. Wrapping unsigned elapsed >= delay clears pending before **004689C0** starts the graph. Start sets playing=1, loop=`flags & 1`, retained flags, and destination surface movie status=1. Delay 0 means next eligible host service, not an invented 1 ms game wait.

Native main loop **00411A40** scans 1000 movie slots while its work flag is active. It queries decoder **current position and stop time**; completion is current >= stop, not a fabricated duration timer. Nonloop completion releases graph/resource owner via **00469330**. When `(retained flags & 3) != 2`, it also clears the destination through 0047F960; the flag-2 case retains the surface. Loop completion stops, seeks position 0 through 00407BC0, then restarts. **00468A10** preserves current position at +458 when stopping; +458 is not a duration field. Whole-scene fast-forward **00469350** uses `(flags & 5)==4`, mutes and seeks to stop minus the directly recovered **0.001 seconds**, and starts a pending owner if necessary. These special flags require focused implementation tests.

The interface IID bytes at **0059E974** resolve to **IMediaPosition 56a868b2-0ad4-11ce-b03a-0020af0ba770**. Local Windows SDK `10.0.26100.0/um/control.h` SHA-256 **951ACDC8703DC9CC6DFF4974405794F58607096B44BAAC10466F837110F558C9** independently fixes vtable +20 put_CurrentPosition, +24 get_CurrentPosition, +28 get_StopTime, +38 put_Rate. Microsoft documents [current position](https://learn.microsoft.com/en-us/windows/win32/api/control/nf-control-imediaposition-get_currentposition) and [stop time](https://learn.microsoft.com/en-us/windows/win32/api/control/nf-control-imediaposition-get_stoptime) in seconds. Native `0x23E @ 0042B3E0` / `0x23F @ 0042B460` multiply by recovered **1000.0** before CRT integer conversion, write destination 1, or -1 for absent movie. **Disassembly is decisive:** decompilation omitted that multiply. Conversion widths/overflow and exceptional backend results require implementation tests.

Related entry variants reviewed: **0x240 / 00422430**, four arguments, seeks operand 4 in milliseconds then starts immediately and sets host flag 0x2000; **0x241 / 00422610**, five arguments, seeks operand 5 then schedules operand-4 delay. **0x245 / 00422830** seeks live owner, skipping position evaluation if absent. These differ from neighboring renderer opcodes 0x235/237/239/242; numerical adjacency is not a shared movie contract. `0x24D / 00422BE0` is a separate twelve-operand movie-mask transition and remains outside this entry slice.

### Movie audio

Flag priority: 0x10000→category 0, else 0x20000→1, else 0x40000→2, else 0x80000→3, otherwise native `set.DependMovieSound`. Enabled lookup uses native Music/SE/Voice/Movie settings. Category volume comes from the BGM owner or ctx+72080/+72084/+72088; master is ctx+4B68. Signed multiply/truncated division by 10000 precedes movie volume application. Native attenuation constants are **14.427**, **132.88**, multiplier **100**, silence **-10000**; CRT 00559C78 explicitly uses FLDLN2/FYL2X for natural logarithm. Do not substitute Unity's linear volume without proving the resulting gain mapping. Negative/overflow inputs, all configuration selectors and precise backend attenuation remain implementation gates. Preparation probe disables movie audio entirely.

## Actual backend capability and discovered cache defect

Unity **6000.5.8f1** preparation-only player check uses the fixture's resource and exact SHA-256 as arguments, resolves through VFS, materializes privately, creates `VideoPlayer` with APIOnly / audio None / playOnAwake false, calls Prepare, and checks it never starts. No VM movie implementation or presentation is hidden in this probe.

Final result: **prepared**, **227.302 ms** in this sample; 368×368, reported 21 frames / rate 30 / length 0.699999988079071 seconds, no backend error. This proves MPEG preparation support on this workstation. It does **not** prove decoded first-frame identity, dynamic surface integration, synchronized audio, native stop metadata, looping/seeking/rate, or another machine's codec support.

**Cold Unity Prepare on Engage is unacceptable for the instant-response requirement.** Readiness must be achieved before the action's first displayed frame, using authored-source preparation or a measured synchronous decoder path. Treat readiness as host work, not an invented authored wait. Do not accept a delayed first movie frame merely because MPEG preparation eventually succeeds. OpenMaidEngine's MIT movie interfaces and LGPL shared FFmpeg adapter are available as a primer; none was imported or made a port dependency in C2d. Any alternate decoder needs pinned build/license/source, VFS byte identity and independent native contract proof.

First capability run exposed **VfsMediaCache.Materialize** moving its temporary file while the FileShare.None output stream remained open. Windows rejected rename. Fixed explicit stream lifetime so flush/close precedes atomic rename. Six synthetic archive-slice/cache/source-immutability/collision assertions PASS, including a genuinely fresh Windows cache write. Reference/runtime input remains read-only. Earlier probe compile error was a test-only stale field name, corrected before the successful build. Initial failure artifacts remain under `CombatC2d/Player`; final evidence is separate under `CombatC2d/Final/Player`.

## Verification and next implementation gate

```powershell
dotnet build Tools/Probes/CombatBoundaryProbe --no-restore -v quiet
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2d/Final
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -ArtifactDirectory Tools/Artifacts/CombatC2d/Final -PlayerModes Movie,Forecast,Load
```

Final assembly SHA-256 **DF5650F66DF93D11C823614D8052E344329E10C98ACE41BB4A4F24017780528A**. Six cache assertions, existing 63 media/channel assertions, 46 absolute cases, repeated Engage, 732 corpus hashes, atomic forecast/save and separate cancel/save regression PASS. Built-player movie preparation/forecast/cancel/load PASS. New cache fix is shipping; movie entry implementation is not.

Forecast SHA-256 stays **4C8115E28D3D4F7DBA510A05F66789ED5CCEFBE53846853160BDFEBDC74E118E**, cancel **ADE63B7B0B8E540A9AE20947F83FECB5FDB9A4E6B206104F882650430AA13902**. Hashes checked before inspection and match accepted observations, so no repeated viewing. Forecast remains complete on first publication; RMB returns in one injected 16 ms frame. Load/replay/backup PASS; QUICKSAVE and backup hashes unchanged. RNG **2888055511 / 5158 draws**, no new damage. Numeric Engage still honestly stops at unsupported 0x236.

**Next actionable step — C2e:** build and measure retained MPEG decoder/surface readiness for this authored resource, then connect the proved 0x236 lifecycle only after its readiness gate passes. Preserve destination dimensions/layer order and dynamic invalidation, distinguish pending/prepared/playing/completed/retired owners, source-based preparation and backend failure, and test EOF/loop/replacement/host gate without guessed durations. Keep full combat formulas and FIELD return separate until execution reaches them.

**Agent test:** first-frame readiness and changing-frame proof from game-owned render targets, native-width lifecycle cases, movie audio/position readiness where integrated, deterministic Engage to next honest stop, forecast/cancel/load regressions.

**User test — optional now:** launch rebuilt player → Load Data → known leftward action → complete forecast immediately → RMB returns immediately. No new battle interaction yet. First rendered battle entry/return keeps mandatory original-game comparison.
