# Visual Novel Mode679 — native controls

Current verified development build: **679L**. The complete Auto/Hide/all-text fast-forward/Backlog tour and independent106266-field initial Workshop reconstruction pass. Both Workshop launchers now use that exact binary; physical control/visual confirmation is required. Shipping save/load remains disabled. Native/C3/performance acceptance remains OPEN.

## Authored controls and native ownership

Effective/Readable `SC0000.BIN` SHA256 `54d6bc4d8cf85e32903808979d16ff851f10e62f06dcb8ab87bc8076a31c1e30`. Five adjacent native rectangles at authored y406, width28, height24; source-derived callback discovery is recorded numerically in `Tools/Artifacts/VisualNovel679/AuditB/buttons.json`. No dialogue/frame/text export was used.

| User control | Authored callback | Canonical work |
|---|---|---|
| Backlog | Local callback word26D, external script34/HISTORY | Shared native history group/query/metadata owner and bounded native history renderer. |
| Auto Play | Word29F,1B6 query/1B7 setter | Dedicated63784 timer; Time1 before unvoiced advancement, voice completion then Time0; native100ms zero-setting fallback. |
| All-text fast-forward | Word2D2,88(1) | Native13DC/inputFD4 alias and59388 persistent setting,71F20 latch, native cancel-on-click policy. |
| Read-text Skip | Word305,1CB query/1CA setter | Existing678 read-mark/setting implementation retained; user confirmed activation. |
| Hide | Word342,199 | Live A5198 save/clear into72070, first/second authored route and07C restore; native hover-selection cleanup. |

Native88 evidence is `Tools/Artifacts/OpcodeBatch/native-sc0000-region-lifecycle/opcode-088.txt`. DeviceFD4 aliases VM13DC because the input object begins at VM408; no parallel Boolean setting is permitted. Binding now has an owned, idempotently retired lease so engine-reset session recreation can reuse the device. Consuming/flagged input sees the alias; native held-input polling remains distinct. VM19A returns raw59388.

Auto native handlers: `Tools/Artifacts/CombatC3Animated/NativeStartup323AdvHandlers/function-0041c780.txt` and `NativeWait506Funcs/function-00411390.txt`. Constructor defaults are Time0=500/Time1=2000; authored INITCONFIG2 changes the profile's configured values. The dedicated timer preserves recorded clock/sleep ordering. Native click/hover dispatch falls through to Auto handling; key dispatch returns before Auto. Canonical voice-manager14908 is currently absent: the implemented absent-manager path must not be described as complete voice-synchronized Auto. A present nonloop manager requires the shared recorded channel12 query; unrecovered loop-voice completion refuses explicitly.

Hide source: retained `native-sc0000-transfer-result/opcode-199.txt` and `opcode-07C.txt`. First route publishes progress1, clears pending input, saves live flags and clears them only when a first target exists. Second route retains the return record;07C restores flags and clears the reached native mouse hover pair. The separate native13BD0/13BC8 selection pair has no recovered canonical owner yet; no invented shadow was added.

## Backlog scope and provenance

Effective `HISTORY.BIN` resource34 matches Readable ALF_ORIGINAL/DATA1, SHA256 `89a68c55f9a78e8983090d2b89faee5b9aad7307c2b4ab924e25f712a9ec07d6`. All instruction evidence is numeric, with string operands redacted to zero: `AuditB/history-numeric.json`.

The newly reviewed, fixed-address trusted Ghidra operation is documented in `Doc/Game Systems/ToolingIsolation/TrustedGhidra/History679.md`. The original trusted launcher/profile/owned-job/baseline guard were preserved. Static synthetic tool tests20 PASS; retained first two test-harness assertion failures are registered. Trusted attempt `093df762b4d74f7fb537b6c05ed728d7` PASS, owned processes retired, original inputs unchanged. Exports retain numeric instructions and matching independent decompilation hashes/lengths; proprietary C text was discarded.

- 451F00/1D0 queries relative to D70 without moving it; skips duplicates and mask2 records; forward latest-group sentinel, reverse zero/index boundaries and INT_MIN wrapping follow native branches.
- 450280/1D3 and450340/1D4 scan through the current group, stopping before the next flag1 record; last matching metadata wins. The unused slot operand is still evaluated in native order.
- 1D2/4552D0 stores operand2 at raw14 and operand1 at raw18 with flag20000000; C4/4551E0 records voice ID/mode with flag40000000 after playback and native operand reevaluation. Both consume the same group-start marker as ordinary text. Legacy DisplaySlotState is not used as a second canonical history owner.
- 456490/1D1 currently implements only the actual HISTORY flags0 path, D3D/current prepared aspect1 font, Native548!=0 and effects1–3. It clears logical layout height, preserves the pen vector, retains newline/empty-record behavior, draws prepared glyphs/line records and updates native counters. It never appends history while replaying it. Slot0 is indexed directly, unlike metadata producers. Ruby replay, other flags/aspects and voice replay remain explicit unknown/refusal domains.
- 7A/452700 now updates the actual last canonical glyph pen rather than only a disconnected legacy channel pair. Rendering uses the existing sealed font/surface/record owners; no gameplay GDI preparation or parallel UI is introduced.

Darkshade/Readable opcode documentation and OpenMaid `VirtualMachine.TextHistory.cs` were consulted as hypotheses. Native451F00 contradicts any interpretation that1D0 moves D70. The old external85 clear-history label does not establish its actual native ownership. No opcode coverage count or native acceptance gate is promoted here.

## Verification and retained failures

Headless ControlsG PASS57 focused control/alias/Hide/Auto checks and19 history-query cases, plus the existing exhaustive deadline arithmetic suite. Auto clock fixtures use recorded virtual time; the first new fixture incorrectly expected raw host ticks and failed, then was corrected from the existing clock contract. These checks do not replace player/timing/pixel/native acceptance.

| Exact build/run | Outcome |
|---|---|
|679A build | PASS43.38s. |
|679PlayerA | FAIL diagnostic phase4: changed-button click was queued before staging the new rectangle. |
|679B build | PASS. |
|679PlayerB | Auto on/autonomous completion/off PASS; Hide entry PASS; FAIL diagnostic phase5 because edges were supplied to a held-input FF/100 loop. |
|679C build | PASS113.67s; assembly778950dc327d39767cb2759316f611da2da86f03aa286090548b184854975926; exe ed6bda55ad55566d1c4e1af4498a0907fc2a7545a77a1651d08ac01026f402d3. |
|679PlayerC | FAIL diagnostic phase4: an assumed SC0000 helper name excluded the actual authored Hide helper. Snapshot-only staging also lacked raw-device held levels. No unchanged retry. |
|679D build / PlayerD | Build PASS36.34s; player FAIL214.61s at Hide phase5. Auto on/completion/off passed. Owned process retired; no retry. |
|679E build / PlayerE | Build PASS34.64s, assembly cb81845899e501124a44038bc6083b07535b93586d24b8d16cb44194c8ea56e0; player FAIL210.68s at Hide phase5 despite observed neutral gate and captured held-left input. Owned process retired; no retry. |
|679F build / PlayerF | Build PASS39.06s, assembly39580cb6c46d0b3f4bf8d9b6777e37b282fe9b3100ffb79b1de8de0fafb796b2; player FAIL109.62s with ambiguous fixture button predicate. Source sequence reaches the Backlog selector after Hide return and all-text skip/cancel; no completed control-event artifact was emitted. No unchanged retry. |
|679G build / PlayerG | Build PASS36.76s, assembly31d3dad14a129322594b1df2a0034f3606cf316bb33c1e604f7c52ba074fc979; player FAIL112.38s at authentic Backlog image17654 not prepared. Owned process retired, no changed pins/no retry. |
|679H build / PlayerH | Build PASS45.27s, assembly47d454f5be2bc690fbb3fae80edc21ad7d8848c9783e593dbdfbd2b5f418c002; player FAIL112.56s at computed image13707 after literal-image admission. Owned process retired, no changed pins/no retry; reader not run. |
|679I build / PlayerI | Build PASS37.07s, assemblya72c1f0ed258e826689a7aeaead2842b192e76737bd3b60d70dc1aabb965da93; player FAIL109.32s at HISTORY52@4E90 native6E, glyph node122 unprepared. Images admitted; owned process retired/no changed pins/no retry; reader not run. |
|679J build / PlayerJ | Build PASS39.43s; player FAIL110.91s at HISTORY52@4FB0 native1D1 body glyph preparation. Speaker-name draw passed. No retry; reader not run. |
|679K build / PlayerK | Build PASS31.77s; player FAIL231.67s at fixture phase11. Auto on/completion/off, Hide return, all-text skip7/cancel and Backlog retained rendering4 all passed; assumed0,0 outside point did not meet no-hit gate. No retry; reader not run. |
|679L build | PASS33.4184s; assembly34f7df50dee0552f18ac2665fb30a99494d8afbfbd5a161253f29d8aad105099; exe ed6bda55ad55566d1c4e1af4498a0907fc2a7545a77a1651d08ac01026f402d3. |
|679PlayerL | PASS151.7135s: complete12-event control tour, retained history rendering4, skip7, authored cancel/original-message return; RNG draws12106. Complete follow-up/Workshop return, item231−2/item234+1/tutorial16−1, all2000 stock/presence and money96970 unchanged. Owned process retired/no changed pins. |
|679StateReadL | PASS101.7964s: independent process, same binary,106266 expected/reconstructed fields equal before local control; comparison TSV empty. Owned process retired/no changed pins. |

Primary numeric source review established the diagnostic mistake: effective HIDEWIN1310 tests raw left bit1;1348 latches local4 bit0 and returns before FF. On physical release,136C tests that latch,13A4 clears it and13B8 sets exit local5. Indefinitely holding the mouse can never prove this release-driven exit. F changes the input-only fixture to release after observing the latch, with exact source assertions and additional numeric failure diagnostics. The delegated count-cutoff hypothesis remains rejected as a cause; no count or engine behavior was changed to fit it.

F's next fixture boundary matched any opcode3 external call, shared by several controls. First G prebuild AuditF found two HISTORY regions and stopped before Unity. The corrected fixture selects the literal authored button registration by its complete source rectangle and callback target, plus opcode3 with effective HISTORY resource0x34; it excludes the separate dynamic region sharing that call. The source audit asserts a unique literal authored matching click callback and exports all numeric registrations. Future selection failures include the accumulated opaque control events. No source data, expected outcome or engine callback behavior was changed to make the fixture proceed.

G reached the actual Backlog image-preparation frontier. New development-only `Sys4CanonicalHistoryImages679` classifies all three HISTORY image-load sites:3148 literal17654→192;4784 source pointer2 from global1037468 indexed local627;47E4 literal13752→194+local619. Every key writer (312C/4768/47C8) computes0−1. H admitted only the two literal images through the existing guarded VFS/prepared-cache owner and correctly refused the next unknown computed source. No script execution, slot creation or gameplay GDI preparation occurs during cold admission. Delegated arithmetic/opcode mistakes were rejected by primary numeric-source review and registered; no model assignment implies acceptance.

HeadlessT/U recovered the actual computed-source writer: CNINIT17673 at0x140 (byte320) writes global1037468+3=13707. The full redacted numeric initializer has765 instructions:456 literal global writes,308 string assignments (payloads never exported),one return. HISTORY2588 reads the next distinct table base1039468. Only actual initializer writers in the portrait interval1037468..1039468 are candidates:88 writers/68 distinct resource IDs, derived from source at runtime. I adds their cold admission with strict initializer-shape guards and existing VFS/prepared-cache reuse. It never hardcodes the failed13707 as an admission or expands the whole numeric resource domain. Voice lookup tables and replay remain outside this image-only scope.

I then reached the native speaker-name draw. HISTORY4E64 indexes global-string bank802 with stride5, local627 row/local628 variant, and4E90 draws it in slot8. CNINIT's308 literal string assignments all belong to the88 initialized portrait rows (columns0/1/2/4); no text payload is exported or viewed. J adds those opaque UI names to the existing ADV packet preparation, extending its sealed-graph closure with the authored size20/22,weight1,global-string633 face states. Font sites4304/4360/436C and5110/516C/5178 are asserted exactly. Scenario/dialogue preparation is unchanged; no runtime glyph allocation or parallel font owner is introduced.

K extends the existing guarded scenario-load packet preparation to the already-sealed HISTORY20/22-point nodes, because replay uses HISTORY's font rather than the original dialogue font. Common GSMES/SC0000 literals receive the same cold preparation. This changes packet readiness only; scenario admission, quarantine and script state are unchanged. L derives an outside point from all live authored12E rectangle bounds/origins, then verifies the native no-hit result before the right-button press/release cancel. No coordinate is guessed.

All relevant source, tool, prebuild-review and player failures remain in `Doc/WorkflowFailures.json`; no unchanged failed action ran more than twice. Prebuild review corrected the input-alias lifetime, history newline/rectangle/slot/height differences and delegated diagnostic button/phase mistakes. Source-discovery/encoding/tool-command errors are registered separately from game failures.

FB-044 records every measured row above16.67ms, including failed tours: A23617rows/708slow/62at-or-above33ms/max1868.803ms; B23456rows/770slow/56at-or-above33ms/max2153.752ms; C23678rows/722slow/61at-or-above33ms/max2015.885ms; D23743complete rows/721slow/59at-or-above33ms/max1786.311ms plus one retained partial tail; E23706rows/725slow/56at-or-above33ms/max1750.504ms. Mixed setup/capture/loading and active costs retain their scope. Hard33ms/native performance/C3 acceptance remains OPEN; no unmeasured user-play timing claim is made.

Delegation correction and actual requested/observed model/context/token evidence: [DelegationModelAudit20261022](DelegationModelAudit20261022.md). Existing Sol agents were not resumed after the restriction. Primary owns architecture/integration/review; an explicitly selected, runtime-verified fresh Luna/Low session performs the bounded fixture task and dependent exact-binary test. Model identity does not waive output review or any existing gate.

Final FB-044 evidence includes every completed679 player/reader run, including failures. L has13956 complete rows/708 above16.67ms/59 at-or-above33ms/max1803.393ms; reader5250/693/53/max1811.384ms. All per-row details and mixed setup/capture/loading/active scope are retained in slow-frames679.json, indexed by Tools/Artifacts/VisualNovel679/ledger-final.json. No hard-budget acceptance is claimed. The final safe Workshop hash586efd6d591bd0a8f6e570b67d439377f3e1e1719cc3417937076a609fd5c718 matches the previously inspected678 menu and was not viewed again. No dialogue frame/text or voice was captured for inspection.

Both existing Python launchers pass `--check-only` after adoption; these are admission checks, not another wrapper player run. The opt-in state remains a named **initial Workshop recipe**, written only under Ported Game/Saves/DevelopmentWorkshop675; arbitrary current-progress saving, native saves and active-session replacement remain unsupported.

Agent test: HeadlessY57 controls+19 history queries, authored-source/image/name-plan checks, exact679L tour and independent state reconstruction PASS. Current User test **must**: run `Play Workshop Mode Development State.cmd`, enter Alchemy, craft/leave for the follow-up dialogue; confirm Auto Play on/off, Hide and restoration, Backlog display/close, and both fast-forward buttons (all-text versus read-text; Ctrl remains held unread skip). Confirm the display and real local input, not native timing parity. Physical voice-synchronized Auto, Backlog voice/ruby/other-profile replay, both sprite-offset reports and native performance remain open. Next actionable step: after this control confirmation, bounded Map Mode ALLMAP audit and the highest-value authored entry/return; remaining Workshop/furniture/mutation and Visual Novel Mode alignment gates remain queued.
