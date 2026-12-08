# Persistent-state acceptance matrix

Version 22; checklist version 187; 2026-11-07.

This document retains every requested A/B/C domain and six independent proof stages. The [complete save/load checklist](SaveLoadChecklist.md) retains all eleven system groups, their stable requirements, blockers and discoveries. The entire restoration dependency graph has **not** been audited.

`[DONE]` in a cell means only the scope named there. A successful scene entry, parsed bank or dictionary copy does not establish a gameplay effect, a written save or a process-restart round trip. See the [structured evidence and exact limits](PersistentStateAudit918.json) and [append-only version history](PersistentStateAudit918.history.jsonl).

## A. Numbered-save gameplay state

| Domain | Native storage/mapping | Canonical owner | Original restored | Values/gameplay effects | New save written | Restart round trip |
|---|---|---|---|---|---|---|
| item inventory | [DONE] scoped map | [DONE] scoped owner | [DONE] scoped values | [DONE] selected values/effects | Unverified | Unverified |
| item quantities | [DONE] scoped map | [DONE] scoped owner | [DONE] scoped values | [DONE] selected values/effects | Unverified | Unverified |
| character roster | [DONE] scoped map | [DONE] scoped owner | [DONE] scoped values | Values verified; effects unverified | Unverified | Unverified |
| levels | [DONE] scoped map | [DONE] scoped owner | [DONE] scoped values | Values verified; effects unverified | Unverified | Unverified |
| experience | Unverified | Unverified | Unverified | Unverified | Unverified | Unverified |
| equipment | Partial; unfinished | [DONE] scoped owner | [DONE] scoped values | Values verified; effects unverified | Unverified | Unverified |
| statistics | Unverified | Unverified | Unverified | Unverified | Unverified | Unverified |
| abilities | Partial; unfinished | [DONE] scoped owner | [DONE] scoped values | Values verified; effects unverified | Unverified | Unverified |
| crafting recipes | [DONE] scoped map | [DONE] scoped owner | [DONE] scoped values | [DONE] selected values/effects | Unverified | Unverified |
| currency | [DONE] scoped map | [DONE] scoped owner | [DONE] scoped values | [DONE] selected values/effects | Unverified | Unverified |
| debt | Unverified | Unverified | Unverified | Unverified | Unverified | Unverified |
| workshop development | Unverified | Unverified | Unverified | Unverified | Unverified | Unverified |
| mission progression | Unverified | Unverified | Unverified | Unverified | Unverified | Unverified |
| story flags | Unverified | Unverified | Unverified | Unverified | Unverified | Unverified |

Original SAVE00 and SAVE32 are meaningfully different. Their checked persisted values match their actual reconstructed canonical owners:

| Checked values | SAVE00 | SAVE32 |
|---|---:|---:|
| Nonzero inventory items / total quantity | 1 / 1 | 477 / 5,458 |
| Discovered recipes | 0 | 244 |
| Nonzero roster equipment IDs | 1 | 22 |
| Currency | 500 | 61,412 |

The initial comparison checks 2,000 quantities, 2,000 recipe flags, 297 equipment IDs and currency in each save. It checks persisted cells only. The 2,000 assignment-count cells are outside the saved bank; their existing SETEQUIP reconstruction must be verified separately rather than treated as saved zeros.

The selected SAVE32 crafting transaction is verified privately and through actual Title → Load → normal Unity input. It consumes item 231 from 11 to 10, creates item 234 from 0 to 1, accounts for all 2,000 quantity cells, preserves currency at 61,412, completes the notification and returns control to Workshop Mode at day 0. The private owner also records recipe count 244 → 245. The same binary passes City → Town and full owner retirement. This is selected transaction integration, not completion of every gameplay domain or native fidelity.

The 921 paired check also matches 99 roster masks, 99 definitions, 99 numeric clothing IDs, 396 selected ability IDs and source-remapped levels: 694 checks for SAVE00 and 706 for SAVE32, with zero differences or unknown level inputs. One eligible level is checked in SAVE00 and 13 in SAVE32. This verifies values, not recruitment, growth or ability effects.

The 924 original SAVE32 first Workshop outcome matches all 2,000 derived equipment-assignment counts against the independent existing 621 accounting rule: 6,198 checks, 21 counted roster references, zero nonzero linked references, no unknown inputs or differences. That bank is outside the persisted numbered span. The probe adds no helper entry or gameplay-state writes; it verifies the existing reconstructed owner. Actual equipment/statistics effects, other original derived states and writing/restart remain unverified.

XP, derived statistics, general recruitment/growth, full learned/permanent abilities, debt, Workshop development, mission progression and broad story-flag semantics remain unverified unless a later cell explicitly records a narrower verified subset. No adjacent-table semantics are inferred.

## B. System configuration

| Domain | Native storage/mapping | Canonical owner | Original restored | Values/gameplay effects | New save written | Restart round trip |
|---|---|---|---|---|---|---|
| audio | [DONE] scoped map | [DONE] scoped owner | [DONE] scoped values | [DONE] selected values/effects | Unverified | Unverified |
| message/text | [DONE] scoped map | Partial; unfinished | [DONE] scoped values | [DONE] selected values/effects | Unverified | Unverified |
| display | [DONE] scoped map | Unverified | Unverified | Unverified | Unverified | Unverified |
| input | Partial; unfinished | Unverified | Unverified | Unverified | Unverified | Unverified |

Both original INI snapshots retain 46 keys: 17 display, 15 sound, 10 message and 4 system keys. A 97-check component test changes only Volume0 in memory while preparing the same older numbered save; all other preference values remain exact. It establishes input separation, not live/native precedence.

| Storage/lifetime class | Established scope | Still unverified |
|---|---|---|
| Global INI | Raw audio, message/font/alpha, display and mouse-related preference keys are retained. | Effective application/order and preference changes surviving an older-save load. |
| Script current-data/configuration | Existing character RGB/voice globals and current-data operations; typed sound settings; caller message/input captures. | Complete key classification, native precedence and disk/restart lifetime. |
| Numbered state | Saved globals can contain configuration mirrors alongside gameplay data. | Which mirror wins against each current global preference on load. |
| Transient runtime | Callback/held-input queues, message waits/reveal/skip latches, graphics/device/clock owners have separate capture/reset contracts. | Complete lifetime and physical/OS behavior. |

The actual 922 test changed the live Title master setting from 6100 to 0 and safely failed coherence before candidate preparation. Correction 923 carries the current immutable Sound input and native setting writes through reconstruction. On the same once-built player, old SAVE32 reconstructs physical master 0 and C5 query 0 before replacement, then ordinary City input reaches Town at day 0 and all owners retire. Components also verify two owner generations and all known stored C5 banks. This closes selected X50 integration, while M14 remains unfinished.

The admitted complete enabled-PCM/nonmovie profile and master-setting effect have actual changed-preference integration. The nondefault message-window caller value has guarded930/931 integration and the user has confirmed normal CONFIG input, retained opacity after loading SAVE66 and dialogue advancement. Selected master/alpha transfer through a second live load is verified932/933 below. Other audio/message settings, complete native precedence, display/input, new games, disk preferences and restart remain unverified.

## C. Shared/global persistence

| Domain | Native storage/mapping | Canonical owner | Original restored | Values/gameplay effects | New save written | Restart round trip |
|---|---|---|---|---|---|---|
| global unlocks | [DONE] acquired-item keys only | [DONE] dictionaries only | [DONE] acquired-item metadata only | Unverified | Unverified | Unverified |
| CG gallery records | Partial; unfinished | Partial; unfinished | Metadata only; domain unverified | Unverified | Unverified | Unverified |
| scene/replay records | Partial; unfinished | Partial; unfinished | Metadata only; domain unverified | Unverified | Unverified | Unverified |
| ending completion | Partial; unfinished | Partial; unfinished | Metadata only; domain unverified | Unverified | Unverified | Unverified |
| New Game+ eligibility | Partial; unfinished | Partial; unfinished | Metadata only; domain unverified | Partial; unfinished | Unverified | Unverified |

The four verified shared inputs are primary SAVE.DAT and backup SAVE.BAK in each of two immutable corpora. They are not four semantic owners. Integer and string current-data dictionaries remain distinct from catalog, selector, extended and tail blocks.

All 125,251 integer and 460 string entries from the imported shared profile match the actual canonical owners after SAVE32 callbacks, source initialization and first frame. Four-file metadata tests verify the source-proved acquired-item family G7F21F + item: 1,212 keys in the imported pair and 1,201 in the older reference pair. An actual 1A3 component consumer reads shared data over a deliberately different numbered value without changing the shared value. The Gallery clothing consumer uses this acquired-item family.

The bounded 925 audit reuses only TITLE and GAMESTART menu sources and all four shared inputs: 19 direct and 30 pointer-key current-data restores. GAMESTART imports G320C/D/E before its menu; G320E gates conditional inheritance and G320F bit 8 gates importing shared currency G7EA39. The imported shared currency is 1,536,969, while the ordinary restored SAVE32 correctly retains numbered currency 61,412. The same numeric key has distinct owners and source-controlled precedence. This is source/metadata evidence, not new-game eligibility or persistence acceptance.

[NEW] X51 retains a conditional dependency: a current-versus-shared G3D401F mask difference can clear G320E. Its producer, mask meaning and mismatch-profile outcome remain unverified; the matching-mask live menu outcome is verified below. All 30 pointer-key dependencies remain explicitly unevaluated.

The 926/928 actual player tests now verify selected initial menu application: genuine shared values G320C/D/E = 1/3/1, current/shared masks 14/14, applied G320E = 1, and selected shared records preserved. Normal input toggles Party Members bonus on/off (G321E bit 0) and currency carryover on/off (G320F bit 3), each with a fresh publication. The session and Sound owner retire before any story starts. All 9,583 GAMESTART update/interval rows, including transitions and option publication, stay below 33 ms (maximum 22.658 ms). This does not establish complete New Game+ eligibility, ending meanings or gameplay/global lifetime after starting a game.

The same diagnostic run retains separate Title idle intervals of 378.067 and 66.560 ms; their cause is unestablished and may include diagnostic observer/export costs. Every slow interval is ledgered through FB359. Whole Title, startup/loading, normal-user performance and C3 acceptance remain open. The failed 927 fixture treated an action latch as an item index; the source-corrected 928 driver passes without changing native behavior.

Catalog flag updates are parsed, but baseline/application and flag meanings are unfinished. CG records, scene records, endings, complete New Game+ keys and actual eligibility are not established by dictionary equality or these menu predicates. Their lifetime across repeated numbered loads, new games and process restarts remains unverified. Tests inspect metadata only; no protected CG/scene content or voices are selected, rendered, captured or exposed.

## Verified continuation929–931

The [bounded continuation report](CanonicalPersistentState931.md) retains exact proof and limits. Four shared-input metadata checks pass: imported/older catalog updates17,750/16,921 all match the native low16 marker formula; Gallery stored markers1,111/1,043 over1,121distinct IDs; Replay52/47 over52 IDs. Separate scene-seen integers1,459/1,408 all equal1, survive canonical binding and a representative actual1A3 consumer. Baseline404A50 application, full unlock/ending/New Game+ semantics and lifetime remain unverified; absent updates are not proved locked. No selected resource/content was resolved.

Actual930/931Title supplies message alpha8→16, then loads original SAVE66. Candidate known16/nativegetter1/setterwrites0 are checked before replacement; normal guarded dialogue acknowledgement reaches choice and all owners retire. The user subsequently confirmed normal931 CONFIG most-opaque input → SAVE66 retained opacity and advancement to choice. [DONE] X34 closes only this selected integration target. INI precedence/writing, every message setting, native pixel parity and restart remain unverified. See Tools/Artifacts/Save932/user-acceptance-A.json.

931 removes only the zero-color-key scan after a fresh independent clone. Existing979image checks,12output/isolation checks against frozen930 and25strictrole checks pass. Same guarded route startup preparation46.038→35.541s;private load51.608→53.481s. The2s target remains open. Restoredactive maxima14.909/19.928ms staybelow33;allslowsFB360–365. MixedTitle journals retain normalidle62.091/56.082ms and930Savepoll208.063/86.144ms;private931firstoutcome34.8143ms is distinct. Causes/earlierperformance failures remain unresolved.

## Selected successive loading932–933

Actual guarded932C and933A pass: Title original32 → normal Workshop System Load → original05 → independently verified replacement → Town ordinary day0-to1 → retirement. Current master0 and alpha16,all125251integer/460string current-data entries and authored page3-to0 are compared before second replacement;old first-restored Session/Sound/Timing retire. New933 manual profile observes the same boundary while existinglive835 captures physical input;it has no autoplay,forcedpreferences,timeout or syntheticcandidate interventions. User subsequently confirms the933physicalmanualroute and1Daycontrol;selectedmanualinputgateaccepted atTools/Artifacts/Save934/user-acceptance-A.json.

Readhistory is independent but empty(0scripts);populated live history remains unverified. These dictionaries do not establish catalog/selector/extended/tail application or semanticCG/scene/ending/NewGame+lifetime. No thirdload/TitleReturn/generalUI/corpus/nativeC3,writing or processrestart acceptance. All23domain new-write/restartstages remainunverified.

933 startup setup33.936s and two load-update intervals52.893/52.181s remain far above2s. Ordinary restored Workshop/System/SAVE maximum27.650ms and finalTown19.732ms,none>=33;ordinaryTitle/SAVE59.564ms staysfailed. All completeexportedslowframes includingfailed932A/B andprivate/diagnosticcostsare ledgeredFB366–385. New902numericattribution narrowsTitle/SAVEVMcost,butno earlierperformancefailureisclosed.

[DONE] **X52**, at scoped resource integration: common restored preparation reuses the existing source-classified SAVE setup image before first publication. The failed932B missing17721 run and earlier inset-driver failure stay retained. The corrected actual route reaches selection, constructs a second candidate and resumes Town; this does not close native pixel, whole-corpus or performance acceptance.

## Dependencies whose completeness remains unestablished

- Assignment-bank reconstruction and its original-state consumers: G01, G11 and G12. Existing mechanics are reused; no replacement owner is requested.
- Effective global configuration, native precedence and changed-preference → older-save integration: M13, M14, R20, X34 and U02.
- Catalog baseline/application, semantic unlock/ending/New Game+ ownership and lifetime: M09, M10, M15 and G07.
- Remaining gameplay domains, source/native closure, whole-corpus continuation, writer formats/owners, crash/backup behavior and process-restart acceptance.
- Full restoration dependency completeness remains unknown; U01–U06 and every other retained requirement remain visible in the complete checklist.

[DONE] **X49**, at scoped integration: restore the existing shared menu image family before Workshop publication and verify original SAVE32 crafting through actual Unity. The reached resource 14358 is a roster portrait. The correction reuses the established Party image planner; it does not special-case that resource or alter gameplay values. Parent gameplay/persistence requirements remain unfinished.

[DONE] **X50**, at scoped integration: preserve the selected current Sound profile and changed master preference through older original SAVE32 reconstruction, before session replacement. Independent reconstruction and caller-coherence/refusal gates remain enabled. Full configuration and later persistence stages remain under M14, R20 and L06.

## Counts and current validation

Known requirements: **189**; scoped DONE: **89**; outstanding: **100** (including **14 blocked**); selected-route P0: **5**. This session discovered **2** requirements. Starting/ending outstanding counts and closures remain in the complete checklist history; these are unweighted rows, not a completion percentage.

Agent test:exact944Aactualoriginal32→SystemLoad05→verifiedreplacement→Town0→1,withnativeframecapturebeforeadoptionandafterordinaryUnityinput;guardedVisualNovel66/Map02/Field01regressionsandallretirementPASS.5133nativeframe-index+28privatecurrentcapture+3511existingownerchecksPASS. AllA/B/Cnew-save/gameplay-restartstagesremainunverified. Loading55.563ssetup/37.683and33.123sfactory;2stargetfails. OrdinaryTitle/Workshop hardframesremainfailed;allslowthroughFB446.

Current User test **optional**: run **Play Original Saves Workshop Mode Reload Development 935.cmd**. Load Data fourth tab/third row SAVE32; Workshop System→Load first tab/sixth row SAVE05; Town1Day. Optional current selected regression;935physical shorter-load/gameplay confirmation accepted. No new940/942profile or user saving.2s remainsopen. Agents only check the command; they never launch or inspect this unguarded user profile.

Next actionable step: Implement authenticated19E/cutoff-child complete-owner capture staging X53,then reconstruct/verify a new complete packet beforewriter/sessionreplacement. Reuseverifiednativeframes/valueowners/filecommit. Preserveperformance/native/fullgraph/corpusandallA/B/Cwriter/restartgates. Windowsnativeonly;WSLunavailable.
