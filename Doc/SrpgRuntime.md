# SRPG runtime evidence

## Boundary contract

- Source scene: translated loose `SC0000.BIN`.
- Final interactive wait: message 142, `Okay, let's go!`, byte `0x12E90`.
- Scene completion: `0x02 @ 0x18FC`.
- Scheduler globals: current/previous `4/1`.
- Stage selectors: `global[0x378B]=1`, `global[0x428E]=0`, `global[0x428F]=0`.
- Native scheduler target: archived `FIELD.BIN`, ordinal `0x4547`.
- Required bootstrap: execute `INIT.BIN`, then `INIT2.BIN`, snapshot global integer/string stores, and apply them to a fresh gameplay VM before `GAMESTART.BIN`.
- First FIELD completion: `0x02 @ 0x33784`, 73,449 instructions, scheduler state `1/4`.
- Tutorial dispatch: FIELD's `SCJUMP.BIN` callback sets `global[0xFEC10]=0x7D0`; native ownership is translated loose `SC2000.BIN`, ordinal `0x2D17`.
- Noninteractive SC2000 completion: `0x02 @ 0x18FC`, 4,447 instructions, scheduler state `4/1`.
- AIM boundary: external `AIM.BIN` (`0x4474`) cooperative `0xC8 @ 0x3FC`, released only by proven physical mouse down/latch/release.
- Current honest stop: root `FIELD.BIN` cooperative `0xC8 @ 0x5284`, 66,704 instructions in the active slice, after retained contexts 31 then 29 return.

The prior managed SC0000 restart was a host-scheduler defect: SC0000 does not own selector `0x7D0`, so its default branch replayed the prologue. SC2000 dispatch now follows the script-owned selector and emits the supplied original comparison line at `0x2BE4`.

## FIELD inventory

`FIELD.BIN` is 212,636 bytes and parses through its final `exit @ 0x32ED0`. It immediately consumes the stage/lab/floor selectors and contains calls for contract flags, map entry/rendering, stage clear, sound, input, and battle state. `STAGEREADY.BIN` and `STAGEROUND.BIN` also index stage `global[0x378B]`; they are downstream modules, not substitutes for FIELD root dispatch.

Parser support includes every opcode signature used by FIELD that is present in the pinned Eushully-Decompiler catalog. Recognition only establishes instruction boundaries and arguments. Runtime behavior remains unsupported until native evidence proves it.

## Recovered initialization contracts

- Native `0x1AD` (`0x004172F0`) directly writes active-context progress `1` and publishes the active context index. It has no progress-5 prerequisite.
- `CALCREVISE.BIN` (`0x343D`) fully parses and returns. Native `0x132/0x133/0x134` reset, enqueue, and FIFO-dequeue one of eleven integer queues; synthetic reset/order/empty/range tests pass.
- `SETROOM.BIN` (`0x4472`) fully parses and returns across bounded cooperative frames. `0x58` is signed arithmetic right shift. `0x10D` consumes and clears the Win32 mouse-wheel delta accumulator; Unity supplies native ±120 units.
- `SETMAPTEX`, `SETHALLTEX`, `DRAWMAP`, `DRAWOBJ`, and `DRAWCHALL` fully parse and return. `0x249` forwards source/slot/color-key as a mode-1 tiled load in the shared renderer surface bank; `0x230/0x231` forward exact argument payloads to the FIELD renderer state. C1f native verification supersedes the earlier separate-image-bank interpretation; FIELD texture associations now describe presentation metadata. See `Doc/CombatForecastPortrait.md`.
- `DRAWMINIMAP.BIN` (`0x4473`) executes its initialized drawing branch. `0x20B` fills a rectangle and `0x207` blits source/destination rectangles with native operand order; the managed FIELD state records 49 blits on the authentic route.
- `DRAWCHP.BIN` completes after native HUD setup and present-range `0x222`; the earlier divide was a diagnostic artifact caused by skipping `INIT2`, not missing FIELD data.
- Root FIELD executes range-color `0x232`, view/vector setup `0x229/0x22A/0x22C`, and completes naturally. Scheduler reads `global[0xFEC10]`; exact selector `0x7D0` enters SC2000 from root without a hardcoded internal jump.
- Second FIELD calls `AIM.BIN`; its twelve-argument renderer command `0x251` is native-proven and recorded before the module reaches cooperative sleep.

## Retained native service contexts and current blocker

The AIM timer reads physical left/right buttons. Down sets a latch; later release clears it and selects exit. Exact automation reproduces that gesture and leaves AIM without auto-release.

Opcode `0x08` activates an engine-owned retained context. Full-corpus decompilation of 533/535 scripts found no opcode `0x06/0x07` loaders and only FIELD's six `0x08` sites, proving preload is engine-owned. A read-only live original-engine snapshot during FIELD identifies slots `29=ATSEEK.BIN (0x453D)`, `30=SETROUTE.BIN (0x453E)`, and `31=MVSEEK.BIN (0x453F)`. Managed contexts restart at script entry, preserve local stores across activations, and return to their suspended caller. Synthetic double activation proves local `1→2` retention; missing slots fail without mutation.

The authentic noninteractive route reaches FIELD's input loop and sleeps at `0x5284`. Native `0x25` consumes destination target 2 before script releases temporary targets 1/2. Unity retains that immutable destination, then the FIELD→SC2000 handoff retires FIELD live layers/textures while preserving committed pixels. Current raw SRPG entry capture is deterministic at SHA-256 `337444512348266A4B641E1BD781E1CF306DB4D640192730FC1057F8366C09FB` (4,694 nonblack pixels).

Original screenshots prove the black dungeon center is expected. FIELD surfaces 64→66/67/68 remain renderer evidence, not missing center artwork. The composition fault was live FIELD ownership surviving scheduler return—not stale layer 90000 alone. Exact foreground proof loads message 142 and reaches SC2000 message 143 in 7.35 seconds with Leguna source `0x75`, dungeon/unit composition, CNINIT nameplate, correct final-exam line, and no diagnostic overlay. Capture/log: `Ported Game/TestArtifacts/fast-sc2000-entry-clean/`.

Native opcode `0x60` is recovered: handler `0x004276F0` advances a phase counter, calls the MSVCRT generator `state = state*0x343FD + 0x269EC3`, takes `(state >> 16) & 0x7FFF`, and writes remainder by operand two. Gameplay uses a deterministic seed for repeatable quicksave replay.

## Proof ladder

1. Headless: prove SC0000/SC2000 background, portrait, render-target and layer mutations at the FIELD→VN boundaries; pin which operation replaces versus composites the backbuffer.
2. Automated runtime: foreground replay to message 179 and SC2000 first spoken line; require full VN composition, portrait/nameplate, no FIELD HUD residue, and no white flash.
3. Headless: expose stage title and objective strings initialized by `STINIT2`/`STINIT` (`Guild Test Area`, Victory and three Defeat conditions) through a presentation model.
4. Automated runtime: activate the authentic skip route and capture the objective overlay; manual user check is mandatory before battle interaction work.

Current deterministic proof: AIM waits after 39,560 instructions; authentic click release then reaches root FIELD wait `0x5284` after 66,704 instructions. Retained context synthetic tests and exact `Build-And-Test.ps1` pass. Offscreen entry capture has 557,406 nonblack pixels and SHA-256 `7F9199F54B86F3916BB245089EE63EA5E9259D09954D3F2C18D464BF4D57587F`, but visual inspection rejects it as parity because stale Game Settings/backbuffer remains. Evidence lives under `Tools/Artifacts/SrpgBoundary/`, `Tools/Artifacts/OpcodeBatch/native-context-006-00B/`, and `Ported Game/TestArtifacts/`.

## Committed FIELD ordering

Texture `83` is archive ordinal `0x4389`, `MP001A.AGF` (500x500 terrain atlas); it is not a render target. Texture `62` is ordinal `0x341B`, `SO011A.AGF`, containing terrain borders and route overlays. FIELD submits these families out of numeric order, but native renderer presentation is layer-ID ordered. Capturing dictionary insertion order made terrain layers `1..27` replay after boundary layers `5500+` beneath SC2500/BUNKI, causing brown terrain rectangles above tile borders.

Snapshot capture and defensive replay now sort by `LayerId`. Synthetic proof deliberately submits `25500` before `5500` and requires ordered committed IDs. Real foreground proof loads unchanged message-142 quicksave, uses physical objective/movement clicks, and reaches BUNKI with terrain under the blue unit-cell outline. Evidence: `Ported Game/TestArtifacts/srpg-terrain-order-visible/`.

## SC2000 entity placement and transition presentation

The first tutorial portrait uses source `0x75` on layer/entity 2. SC2000 reads primary/secondary vectors through `0x218/0x21A`, computes the delta required to move its anchor from `(512,576)` to `(768,576)`, then writes secondary `(256,0)` through `0x219`. This vector is a displacement: adding it to authored layer `(292,-14)` produces native screen top-left `(548,-14)`. Treating it as an absolute coordinate incorrectly centered the portrait at `(256,0)`.

Native vector records store float bits, while script arithmetic expects numeric values through the float-destination helper. The managed VM bridges integral coordinates across that boundary. Exact fractional semantics remain open until VM cells gain typed numeric storage; do not claim sprite movement/animation parity before that work.

For non-immediate `0x25`, Unity snapshots the completed source presentation and exposes the already-implemented eight-tick lifecycle as source→black→destination. The fade is drawn after VN, objective, HUD, and diagnostic controls so no hosted layer remains bright through the transition. Foreground checkpoint proof logs `VM_TRANSITION_PRESENTATION_FRAME step=0..7`, contains no white frame, and ends with `entity_positions=layer2:292,-14->548,-14`. Evidence: `Ported Game/TestArtifacts/sprite-transition-family-final4/` and `Tools/Artifacts/OpcodeBatch/native-transition-025-handler.txt`.
