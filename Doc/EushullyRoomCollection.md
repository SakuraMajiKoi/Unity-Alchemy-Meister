# Eushully room collection gate

## Status 2026-12-24: guards withdrawn

The user withdrew the scene protection on 2026-12-24 (workspace policy, section "Scene content"). Build 964 removes the guards (`Tools/Artifacts/Save964Story/save964-unguard.patch`, `unguard-summary.md`). The optional safety filter stays a player setting, default off. The guard passages below, including "Quarantine", are history and record the former predicates; they bind no new work. Room, Gallery, Replay and Appendix still do not run from a normal Title start, because their owners are missing (checklist row X69).

## Quarantine (former, withdrawn)

This investigation is structural only. Do not render, capture, OCR, quote, or classify Gallery/Replay content, and do not audition its voices. `Original Save Games/神採りアルケミーマイスター/` is immutable evidence. Its fixture set is known by the user to contain configuration and collection progress, but the native file-to-role/layout mapping remains evidence-gated.

## Proven dispatch

`ROOM.BIN` dispatches opaque content modules through these effective SYS4 ordinals:

| ROOM offset | Ordinal | Effective script |
| ---: | ---: | --- |
| `0x1084` | `0x4534` | `CGMODE.BIN` |
| `0x10D4` | `0x4535` | `HMODE.BIN` |
| `0x1124` | `0x4536` | `MMODE.BIN` |
| `0x11A4` | `0x4537` | `HOSOKU.BIN` |
| `0x1598` | `0x4538` | `EUSHMES.BIN` |

Gallery/Replay shell entry and authored cancel are enabled behind mandatory protected-layer blackening. Replay confirmation may execute only through the registered-scene guard; no agent test may present, capture, read, or audition its content. Registration writes and the default-off scene-playback safety hooks are closed; no real collection content was presented.

## Gallery catalog/resource predicate

`INIT2.BIN` calls ordinal `0x4515` (`CGINIT.BIN`) during normal bootstrap. `CGINIT.BIN` is a 5,071-assignment catalog initializer; its sparse two-column records begin at `global 0xFEC76`. This is authored catalog metadata, not save-derived registration state.

`INIT2.BIN` calls ordinal `0x4515 = CGINIT.BIN`. CGINIT directly authors the resource table plus all three parallel Gallery layout arrays; they are initializer metadata, not restored progress or flat save offsets. `CGMODE.BIN` then loops rows `1..2999`. Exact admission is `global[0x101B56 + row] != 0`. Cell identity is `(global[0x1003E6 + row], global[0x100F9E + row] * 100 + global[0x101B56 + row])`; first row owns duplicate cells. Each first-owned cell reads opaque resource ID `global[0xFEC76 + row*2 + 0]`, then executes opcode `0x19D` at `0x2F38`. True permits confirmation; false leaves cell present but unavailable.

Native handler `0x00428570` resolves operand two to an integer, then calls `0x00416170` on the object at `engine+0xA0700`. Independent native calls prove this object owns numeric resource/archive resolution (`0x0044EAB0`), open/reset (`0x0044E650`), and logical-name resolution (`0x0044E170`). The marker checked by `0x00416170` is therefore a resource-table entry marker, not a script variable/current-data initialization marker. Typed IDs are rejected for native save versions older than 3.10 before lookup.

Managed opcode `0x19D` now forwards the resolved integer resource ID to a read-only VFS predicate. Synthetic tests prove literal, local, and resolved-pointer forwarding plus present/absent results. Production ROOM/CONFIG/gameplay bootstrap and runtime VMs all use the effective VFS, so loose patch/mod precedence remains intact. Typed resource banks and the pre-3.10 compatibility branch remain unclaimed until their host tables/save-version import exist.

## Replay scene marker evidence

`HMODE.BIN` scans categories `1..19` and slots `1..49` in `global 0x136331[category,slot]` with stride `0x32`. A cell enters the selectable list exactly when its scene ID is nonzero and opcode `0x19D` confirms that numeric resource exists. HMODE calls the selected script ID directly. Authentic first-entry execution proves that call ID itself (`0x432E` for category one/slot one) is the Replay identity at the entry boundary; its wrapper does not first populate `global 0xFEC10`.

Navigation is two-stage. Nonzero `0xFEC4E[category,0]` rows enter category selection. Every nonzero `0x136331[category,slot]` enters page navigation, including absent resources; confirmation separately checks its `0x19D` availability matrix and rejects unavailable cells. `ReplaySceneCatalog` therefore retains populated and confirmable entries separately.

Normal scenario prologues mark `0xF35A3[0xFEC10] = 1` and persist it. This proves a persistent “scene has run” mutation and the normal-play identity fallback. It does not replace HMODE's selected external-call identity, and `0xF35A3` is not HMODE's selectable gate: the complete entry-building loop never reads it.

`INIT2.BIN` calls VFS ordinal `0x4516`, resolved as `SPINIT.BIN`. That initializer directly writes the Replay matrix. Its first authored cell is `global 0x136364 = 0x432E`, exactly `0x136331 + 1 * 0x32 + 1`; subsequent direct writes follow the category/slot geometry consumed by HMODE. `INIT2.BIN` also calls ordinal `0x451B = EUINIT.BIN`, which authors pairs rooted at `0xFEC4E`; first category row begins at `0xFEC50 = 0x3788`. HMODE reads column zero as a category asset/source and column one as an optional presentation asset. Earlier “category enable table” wording was wrong; no unlock predicate is inferred from it.

The clean-room safety boundary resolves a registered ID first from the active external-script call chain, then from `0xFEC10` for normal scenario flow. Its registry is populated during normal-game bootstrap as well as Room bootstrap, so the same rule covers both routes. Default is off; temporary opt-in is launch flag `--registered-scene-safety`. A matching call yields after context switch but before its first child opcode. Render composition is then black before resource decode, voice requests cannot reach backend load/play, and message presentation emits only opaque IDs with no speaker label. VM control flow and persistent state are otherwise unchanged.

## Native save evidence

The reference directory contains 152 numbered `.DAT` slot files with 152 matching `.STH` thumbnails, plus shared `SAVE.DAT`, runtime `RT.DAT`, their backups, and `SYS4REG.INI`. `SAVE.DAT` is `S4SD433F`; `RT.DAT` is `S3RT433F`. These facts do not yet prove which payload owns collection initialization markers. Do not infer that mapping from filenames.

Native `0x004309C0` now proves the `S4SD` transport. It reads a `0x124`-byte metadata header plus five little-endian words, validates the encoded payload with MSB-first CRC-32 (`0x04C11DB7`) and reflected CRC-32 (`0xEDB88320`), decodes word pairs through the exact divisor/XOR progression, then expands the inner block with the `0x0042FAE0` 4 KiB LZSS ring (`0xFEE` initial cursor). The expanded payload carries the same two CRCs over its bytes after the first eight. `Tools/Probes/NativeSaveProbe` implements only this proven read-only boundary and passes both `SAVE.DAT` and `SAVE.BAK` without writing either.

Header fields prove shared `SAVE.DAT` uses type/subtype `3/20`. Raw instructions in analyzed `age.exe` load type 3 by reading word zero as an object count, then computing `count*0x414+0x5718` before six variable-bank counts. The immutable fixture decodes with both CRC layers intact but begins with `18407`; that formula yields `19,239,204` bytes against a `2,095,244`-byte payload. `SAVE.BAK` has the same result. Thus these fixtures do **not** conform to the analyzed executable's type-3 prefix contract at byte zero. The probe reports this bounds failure instead of manufacturing a bank offset. Possible executable/save provenance or format variation remains open; script addresses must not be treated as flat payload offsets.

## Safety boundary status

`ReplaySceneCatalog` reproduces HMODE's structural scan without resolving presentation assets. `GameSession` registers only its distinct selectable opaque IDs with `RegisteredSceneSafetyPolicy`. The policy remains default-off; when enabled, HMODE identity is the registered active call ID and normal-play fallback is registered `0xFEC10`. Both connect before CG decode, voice backend load/play, and message presentation. The persistent seen mutation `0xF35A3[id]` remains separate.

## Content-neutral shell control flow

`ROOM.BIN` selection/release dispatch is exact: menu index `0` calls `0x4534 = CGMODE.BIN`, index `1` calls `0x4535 = HMODE.BIN`; each returns to ROOM's rebuild loop after its own authored cancel path. An isolated VM test now enters each shell, stops at its initial wait, and cancels back to `ROOM.BIN` at external depth zero. The test never composes either shell, synchronizes audio, reads emitted text, or selects an entry. It proves the safety toggle/registry and persistent-store count remain unchanged across both routes; `0xFEC10` also remains unchanged before selection.

HMODE exposed two decoder gaps before it could parse. Native handler `0x85 @ 0x00416B50` has zero operands, writes context presentation state `1`, then calls `0x00455130`, which commits/clears two pending presentation queues. Managed render operations are already retained eagerly, so the port records this exact commit boundary without inventing a second mutation. Native handler `0x21 @ 0x0041AA70` has two operands, writes context transition mode `5`, applies the same duration conversion used by the recovered transition family (`<=64`: raw ticks; `>64`: divide by 16), and uses control flag `8`. HMODE contains authored `0x21(2, 0x1E)` control flow. Both opcodes are now parsed and executed; a synthetic native-contract test asserts one commit plus the exact mode/source/duration mapping. The initial shell-entry/cancel route does not execute either opcode and does not claim otherwise.

Exact Unity `6000.5.8f1` build and full isolated hidden game-window suite pass with zero failures. Result: `Ported Game/TestArtifacts/collection-shell-final2/title-screen.result.txt`, SHA-256 `43DF6A87EF909C65460EFD7BA38CB11BAD1EF7FC70051B9EF61494407F54517B`; built managed assembly SHA-256 `063E97E4DDB2C68B297B5BD478D17CA57BBF83BE9960D13E7C79DB678301072F`. No Gallery/Replay render composition, audio presentation, text extraction, or entry selection occurred.

## Guarded Replay progression lifecycle

Native room Confirm uses manager action four; message wait opcode `0x72` consumes action six. The room scheduler now installs the same proven conditional bridge as gameplay only while a message acknowledgement is pending. Trigger flush after acknowledgement makes one press advance exactly one line. Runtime mouse routing produces action four only from an armed physical left release during a protected message wait, leaving ROOM/HMODE's own pointer polling untouched.

The first registered route (`0x432E`) advances through opaque counters only and returns naturally to HMODE after 417 acknowledgements. No BUNKI choice occurs on this route. An authored HMODE physical-right down/release then returns to ROOM at external depth zero and protection no longer resolves. Exact suite evidence is `Ported Game/TestArtifacts/replay-mouse-message-lifecycle/`, result SHA-256 `74AE28F0D1CACC9BD162E6DDCB813200FC2CAF23B167FF1F2E4F8B6A4D7FC6AA`. The proof never saves/views a protected frame, enumerates source text, or synchronizes audio.

The absence of a Replay choice is authored, not missing behavior. Structural inventory covers every selectable wrapper: 46 wrappers, 46 literal `0x35 = BUNKI.BIN` calls, and 46 matching `global 0xFD41D` conditionals whose Replay-mode false target skips past the call. Normal play may enter BUNKI; Replay mode must not. Evidence: `Ported Game/TestArtifacts/replay-choice-guard-inventory/`, result SHA-256 `1AE594A22511B754F99D96771827ADBCC39108D7A631980BF061B8F5725CBA8D`.

## Safe shell media boundary

Direct CGMODE/HMODE control-flow recovery closes presentation ownership without opening any collection media. CGMODE label `0x373C` sets full-page local `0x282` to hexadecimal `0x10`; label `0x741C` loops while entry index is below that value, uses four columns, and draws `0x992 + index`. Gallery therefore owns sixteen entry-media layers `0x992..0x9A1`, not ten. Label `0x4574` owns full-display layer `0x15F90`. `HMODE.BIN` label `0x50D4` owns eight entry-media layers `0x992..0x999`. Remaining background, header, category, page, navigation, and placeholder layers are authored shell chrome.

`CollectionShellPresentationPolicy` enforces those exact layer ranges. `Sys4RenderPreview.Compose` removes texture IDs used exclusively by protected layers before VFS resolution or AGF decode, then paints each protected destination rectangle opaque black. Shared texture IDs stay available because shell chrome and locked placeholders may share an atlas. Runtime ROOM presentation supplies this mandatory predicate whenever the active script is `CGMODE.BIN` or `HMODE.BIN`; it is independent of the optional registered-scene playback toggle.

Two boundaries pass. The synthetic boundary gives protected layer `0x992` a nonexistent exclusive source and proves composition succeeds with zero source resolution and an exact opaque-black rectangle. The authentic boundary enters both shells through ROOM, finds protected layers, composes only in memory through the policy, and proves no protected-exclusive source appears in the resolved source list. It saves/views no collection frame, synchronizes no audio, extracts no text, and confirms no entry. Render revision, persistent-store count, safety registry, and active scene identity remain unchanged; authored cancel returns to ROOM.

User testing exposed Gallery slots 11 onward because initial policy misread script operand `10` as decimal instead of hexadecimal `0x10`. Corrected boundary explicitly accepts slot 16 and rejects slot 17. Exact Unity `6000.5.8f1` build/full isolated game-window suite passes. Result SHA-256 `96C38408776BEDF4722BFBEDF748C30F909E7A6E8694094AB75038D4FE23BBCB`; managed assembly SHA-256 `FBD058A266C4CEB3D5F3052427175615C80D463240CA8CB07B0F39CF7B562FCA`. Evidence: `Ported Game/TestArtifacts/collection-safe-16/`. No collection image artifact was produced.

## Guarded Replay entry proof

The isolated authentic route enters HMODE using ROOM's own pointer callbacks, selects authored first layer `0x992`, and confirms using the configured action. HMODE calls registered ID `0x432E`. The VM yields immediately after switching to `SP0807.BIN`, at external depth two, before any child opcode or text emission. At that boundary policy identity is `0x432E`, the composed 4×4 probe is entirely opaque black with zero resolved sources, voice mute is active, and registry/persistent/render state is unchanged. The test then resumes without rendering, text projection, or audio synchronization; `SP0807.BIN` returns cleanly to HMODE.

Voice requests now retain their protected-origin bit, so a child returning within one host tick cannot expose a queued voice after call-chain identity disappears. The authentic wrapper also closed native opcode gaps encountered before return: `0x1B6` reads normalized host field `+0x59390` and paired `0x1B7` writes it; `0x19A` reads mouse-region control field `+0x59388`; `0x1CB` queries configuration key `message_ReadTextSkip`; `0x0D9` clears control bit `0x1000` in the engine and active-script flag fields. Exact Unity `6000.5.8f1` build/full isolated suite passes. Result SHA-256 `D1A7F27C967C1844D9D19FF1F34BCCE03D74E5ACA6DD15747EC94F752E80F128`; managed assembly SHA-256 `440CBE2C59C6A87D4A88BE06867DC907351BCB851AD2C7C73891A034A2522F1C`. Evidence: `Ported Game/TestArtifacts/replay-entry-guard/`. No collection framebuffer was saved or viewed.

## Next proof

Catalog/navigation predicates closed 2026-09-09. `GalleryCgCatalog` reproduces row admission, first-owner duplicates, composite cell addresses, and `0x19D` confirmation without resource resolution/decoding. `ReplaySceneCatalog` preserves navigable categories, all nonzero page entries, and separate confirmation state. Synthetic fixtures prove duplicate handling, ignored zero subindices, available/unavailable separation, category admission, and exact VFS query counts. That milestone added no shell presentation or entry selection; the later safe-shell boundary above supersedes only its presentation status.

Exact Unity `6000.5.8f1` build/full hidden suite passes. Final result SHA-256 `C92F56EA24DD6CA20DEB2E4F9701346D938A5EDECE7FEF58194C885235D0FECD`; managed assembly SHA-256 `6D825DB4E83D1EE00EF16A7400D14CCB4244D33C07D1D1D5C22FA712851E6772`. Evidence: `Ported Game/TestArtifacts/collection-predicates/`. Gallery/Replay were never composed, audio-synchronized, read for text, or advanced into an entry.

ROOM overview remains noninteractive-message mode; HMODE's registered external call switches only that child frame to interactive mode and restores the caller's mode on return. Isolated execution now reaches the first authentic acknowledgement wait while registry identity `0x432E` remains active. The runtime draws the ID-only model independently of ROOM hover selection over a fully black protected composition. Exact Unity suite evidence: `Ported Game/TestArtifacts/replay-interactive-guard/`; result SHA-256 `3D34682F76B3DB4C382CD358CD190C48D4D2145A6113095E8399CF0540F2D475`, assembly SHA-256 `C1D910977CA65F6625A1143AD0FAFD79620885E1CAD587531740B319554260F2`.

Replay one-message/full-route lifecycle and authored choice suppression are closed. Gallery full-display confirmation is now guarded before decode: first authored cell creates `0x15F90`, safe composition excludes its source and paints its destination opaque black, and physical-right down/release restores Gallery. Agent output is memory-only and never saved/viewed. Next: recover Gallery page/category/highlight and previous/next full-display navigation using opaque state only. Separately resolve immutable type-3 save versus analyzed `age.exe`; never flatten-map payload offsets.

## Gallery full-display guarded confirmation

ROOM→CGMODE first-cell confirmation now runs in isolated quarantine. Authored layer `0x15F90` is present; mandatory policy rejects its source before resolution/decode, then writes opaque black over its exact destination. Store/registry counts remain stable. First right-button lifecycle removes full display and returns to CGMODE shell at external depth one. No collection image was saved/viewed, no text was read, and no audio synchronization occurred.

Cancel encountered `0x87 @ 0x488C`. Native `0x00416B80` proves zero operands and progress one, then applies current configured cursor (`SetCursor(engine+0x408)`, mirror to `+0x40C`) plus conditional native window/cursor reset. Managed state records one presenter request without touching desktop cursor. Evidence: `Tools/Artifacts/OpcodeBatch/native-gallery-087/` and `Ported Game/TestArtifacts/gallery-full-display-087/`.

## Gallery opaque navigation

CGMODE's own locals and callbacks now drive the regression: `0x270` is selected hit index, `0x271` is prior selection, `0x27F/0x281` are page index/count, `0x282` is visible-entry count, and `0x30FDB/0x30FDA` are category index/count. Hovering first cell selects zero and creates authored highlight layer `0x9C4`. Direction actions are `0=Up, 1=Right, 2=Down, 3=Left`. A short Left edge at first cell wraps to previous page and column three; Right wraps back to original page. Wheel `+1/-1` wraps category backward/forward. Full-display Left/Right changes `0x285` by exactly four pixels with script-owned surface bounds derived from `0x264`; this family is image panning, not proven previous/next entry selection.

Exact Unity `6000.5.8f1` suite passes under `Ported Game/TestArtifacts/gallery-navigation-opaque/`. Result SHA-256: `902491B88FAA11A5D429ECB16AE40BF230D47300CFD8D6304E29E710DC4256A1`; managed assembly SHA-256: `067F1206966BA240634D310B3E0553FAB38F408F068F512126FAE20280D58A24`. Protected sources were excluded before decode; full display was composed only in memory, verified opaque black, destroyed, and never saved/viewed. No text or audio was accessed.

## Gallery viewer continuation and vertical pan

Exact CGMODE operands prove Up/Down change local `0x286` by four pixels, clamped to `min(0, 576 - local[0x265])..0`. Confirm sets debounce `0x276=1`, viewer state `0x2=3`, and scan sentinel `0x266=0x64`, then restarts the authored catalog scan. Runtime disproved the earlier close interpretation: Confirm advances from row/resource `1/0x7B` to next selectable `3/0x82`, skipping unavailable `2/0x7E` through opcode `0x19D`, and the new full display remains opaque black before decode. Cancel sets state `0x2=4`, invalidates layer `0x15F90`, and returns to the CGMODE shell.

`Tools/Automation/Test-CgmodeViewerControlFlow.ps1` pins CGMODE SHA-256 `4D56361E16AAF16F9477C318F81DFF104C9728C2266FA445D1F4718FF45B9401`. Fresh exact Unity `6000.5.8f1` suite: PASS. Result SHA-256 `84D9AABC46253631C9E84554960C3737574726C858ED72375F423919EBCDDB34`; evidence: `Ported Game/TestArtifacts/gallery-viewer-next-entry/`. No protected output was decoded, captured, read, or auditioned.

## BGM room catalog, playback, and return

`ROOM.BIN` menu index two calls ordinal `0x4536 = MMODE.BIN`. Effective MMODE SHA-256 is `ED374F2AB541CB3D7166F1C64EB71B59CC4FAF57B69E5202A63C7C62B863B7FA`. It authors forty availability-resource/track pairs at `0x136EEC/0x136F1E`, evaluates resource existence with opcode `0x19D`, merges script-owned masks, and compacts selectable track IDs into `0x136F53` using count `0x136F52`. Local `0x144` owns selection; layer `0x802` owns additive hover highlight. Confirm indexes the compact table and calls opcode `0x0BF`; invalid selection uses SFX `0x3446`. Cancel returns to ROOM through script-owned transition `0x25(1,2,0xA)`.

`BgmRoomCatalog` exposes only opaque IDs and rejects compact IDs absent from the authored source table. `Tools/Automation/Test-MmodeCatalogControlFlow.ps1` pins every structural boundary and passes. Fresh exact Unity `6000.5.8f1` suite proves ROOM entry, nonempty compact catalog, first-row hover/highlight, one additional BGM request for the exact selected ID, and Cancel return without synchronizing an agent audio backend. Result SHA-256 `B9238941CC244916E0AC50CAD48A012F8924DF946772FC1911EF2815E03F6F05`; managed assembly SHA-256 `138D1B3D44FC831FA772BDD5F63FBC4AC023E3933DF92EFA07AA4E250FD6152B`; evidence: `Ported Game/TestArtifacts/bgm-room-catalog-playback/`.

Navigation/audio lifecycle is now exact. Grid uses thirteen rows per column/page. Up/Down change local selection `0x144` by one and stop at row/catalog bounds; Left/Right change it by thirteen and stop at first/final page. Playing selection is local `0x14F`; layer `0x834` is invalidated and redrawn at script-owned `(0x37 + 0x12C*column, 0x2A + 0x21*row)`. Repeated Confirm creates another BGM request even for the same track. User oracle confirms RMB return restores ROOM music, matching original. Fresh runtime proves return to `ROOM.BIN`, exact track `0x1D`, and one new request after MMODE exit.

Fresh exact Unity `6000.5.8f1` suite: PASS. Result SHA-256 `D7FD4D6B3DA9920C1645016662F678E6386FE35709A62690F56DFF4365979EE4`; managed assembly SHA-256 `94B088BDFAFDAC82AB9722F80CB2B8F5A072F97613A425B149FCF7D2FB5A64E7`; evidence: `Ported Game/TestArtifacts/bgm-room-navigation-return/`.

## Appendix structural entry and return

User confirmed the BGM controls on 2026-09-29. `ROOM.BIN` menu index three calls effective `0x4537 = HOSOKU.BIN`, SHA-256 `7A02EA3FCD1C54346FAD23ABCB985979F091757576CDA37EEC7F5173A686459B`. `Tools/Automation/Test-HosokuAppendixStructure.ps1` pins its 1,276 structural instructions and proves 17 text-display calls, 11 input waits, 22 layer draws, zero direct `0x19D` checks, and calls to IDs `0x34..0x37` (`HISTORY`, `BUNKI`, `MENU`, `HIDEWIN`). Choice result global `0x136F86` has explicit one/two branches. Unknown text and image contents were not inspected.

The first choice uses effective `BUNKI.BIN` SHA-256 `CF81CB0CEABD3E79DECDBAD3428A7B0E5855BED4E85A1739DF5F27E212A8537C`. BUNKI registers Up/Right/Down/Left `0..3`, Confirm `4`, and mouse `10`. Local `0x9` owns selected index; Up/Down clamp to the authored choice count `global[0x136F85]`. Confirm maps selection through `global[0x136F87 + index]` into result `global[0x136F86]`; Cancel maps the final table entry. HOSOKU authors choice strings and values as opaque operands. The structural probe pins these control offsets without printing strings.

An isolated Unity route enters HOSOKU through the authored ROOM pointer release. Its first wait is in `BUNKI.BIN`, depth two with HOSOKU still active. One right-button down/release returns to ROOM at depth zero and requests `0x1D=BGM029.OGG` once. The route does not compose Appendix layers, project text, synchronize audio, or confirm a choice. Fresh suite PASS result SHA-256 `FFA350A00877C85DA2F88192999B9E5A0ED97D80887479CAB682D1B1FA74151C`; evidence: `Ported Game/TestArtifacts/appendix-structural-return-music/`.

At this structural stage, visible Appendix entry remained gated. The background-only guard below supersedes that presentation status.

## Appendix background-only guard

User reports Appendix hides the visible controls and leaves the same ROOM background; right-click returns. ROOM source `0x4294`, texture `0x3F`, and layer `0x3E8` author that background. `AppendixPresentationPolicy` isolates those exact records before Appendix entry. While call ID `0x4537` remains anywhere on the external-script stack, the Unity room presenter shows only that cached background; missing provenance yields opaque black. It never composes HOSOKU/BUNKI layers or projects their text. Voice requests are suppressed at origin and any active voice stops, including when the child call returns within one tick. BGM/SFX requests remain authored.

Fresh exact Unity `6000.5.8f1` suite proves one safe background source, zero text commands, VM voice suppression, and RMB return to ROOM with its BGM. No Appendix frame was saved or viewed. Result SHA-256 `5A2D9380FA3AC5B876EDF69A34D5F056B7F9FA5A42410CC27121AAADD61E98E9`; evidence: `Ported Game/TestArtifacts/appendix-background-guard/`. Manual visible confirmation is mandatory before deeper Appendix choice progression.

## Appendix opaque choice outcomes

User confirmed background-only presentation and RMB return. BUNKI's authored `0x12E` rectangle table gives numeric centers for choice rows `0` and `1`; no rendered choice surface is needed to derive them. An isolated VM global-write probe watches only integer `0x136F86`. Two fresh sessions produce exact sequences `[-1,1,-1,1,-1,1,-1]` and `[-1,1,-1,1,-1,2,-1]`: `1` and `2` are authored non-cancel results, and `-1` is each subsequent BUNKI reset. Both results continue to a protected BUNKI wait at external depth two; voice suppression remains active. RMB returns each run to ROOM at depth zero with one new `0x1D=BGM029.OGG` request. Current-data store count stays one through the first choice. No Appendix framebuffer was saved/viewed, no unknown text was printed, and no protected audio was synchronized.

Structural HOSOKU/BUNKI probe PASS. Fresh exact Unity `6000.5.8f1` full suite PASS; result SHA-256 `EAB9C53263C5BDA9FC1070684BEF8CB0A483C8E782B89D4EA8A325518E6F7E6E`. Evidence: `Ported Game/TestArtifacts/appendix-both-outcomes-return-final/`. Next: map numeric loop and Cancel conditions after each result, then prove repeat-selection boundaries under the same guard.

## Appendix loop and Cancel boundaries

Structural result dispatch at HOSOKU offsets `0x27EC/0x2824` sends result `1` and `2` through separate opaque continuations; both jump back to the shared second-choice setup at `0x310C/0x3784 → 0x61F`. Result `0` takes cleanup `0x285C` and exit `0x2D20`. The first BUNKI's result `0` instead exits at `0x1578`. The structural probe pins these branches and exits by operands only.

Fresh Unity proof repeats result `1`, exercises result `2`, and confirms a protected BUNKI wait at depth two after each. Down selects `0,1,2,2` on both first and nested menus, proving the final-row clamp. Confirm on row two writes result `0`; top-level sequence is `[-1,0]`, nested sequence is `[-1,1,-1,1,-1,1,-1,0]`. Both exit to ROOM at depth zero and restore `0x1D=BGM029.OGG` with exactly one request. The result `2` run also proves RMB return. No Appendix framebuffer was saved or viewed, no unknown text was printed, and no protected audio was synchronized.

Structural probe PASS; fresh exact Unity `6000.5.8f1` full suite PASS. Result SHA-256 `1F328C4CEF91000B49B03069743274387BB32827C930CD4821F6A3D33671EB87`; evidence: `Ported Game/TestArtifacts/appendix-loop-cancel-final/`. Appendix's opaque navigation, loop, and Cancel lifecycle is now closed under the background-only guard. Replay table provenance, selection predicate, and default-off safety filter were already closed 2026-09-09. Current collection gate is the corrected mandatory Gallery/Replay all-page safe-chrome and Cancel user check.

User confirmed the corrected Gallery/Replay all-page safe-chrome and Cancel check on 2026-09-29. Room collection guard remains active; next broad Unity parity phase is PP3 native save/config persistence. Read-only slot transport proof is recorded in `Doc/SaveFormat.md`.
