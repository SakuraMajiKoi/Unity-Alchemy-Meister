# C0 combat boundary evidence — 2026-10-01

## Result and scope

The user's working checkpoint and the existing deterministic cursor/click driver reproduce **unsupported `0x191 @ SELACT.BIN 0x3B48`**. Two fresh headless sessions produce identical recorded integer state. The unchanged built player reaches the same stop and passes its FIELD clock/save roundtrip and four cached-versus-full composition comparisons.

This closes the initial C0 boundary investigation. Gameplay code, build, original installation, and existing saves were not changed. Added a reproducible headless research probe and documentation. Native evidence was exported from the existing Ghidra project in read-only mode; the original executable was not launched.

This is not forecast, cancellation, or battle parity. Dynamic candidate graphs, integer fixtures, and opcode counts do not prove effects, animation, mounted startup execution, or full-game state ownership.

## Reproduction and artifacts

```powershell
dotnet run --project Tools/Probes/CombatBoundaryProbe -- . Tools/Artifacts/CombatC0/Probe
```

- `Tools/Artifacts/CombatC0/Probe/result.txt`: repeated replay and all 732 corpus-source hash checks PASS.
- `forecast-state.json`: integer globals, SELACT-referenced integer locals, frontier operands, RNG state/count/phase, callback bank, clock, and script transitions. SHA-256 `C3FA6E3BB6A4FA2DD8ADC8D6D1BD8B0B1604019D489AF7A7B9E93B741473E39D`.
- `effective-sources.json`, `call-graph.json`, `opcode-coverage.json`: 180 scripts, 685 call sites, including 26 dynamic sites explicitly marked unresolved. Native syntax counts agree with census for every emitted script/opcode group (zero mismatches).
- `callback-producers.json`: initializer writes across the authored callback banks, including base and mounted candidates.
- `callback-bank-direct-references.json`: complete-corpus direct references to the BTL callback bank. This is a direct-operand inventory; it does not prove absence of pointer aliases or broad memory writes.
- `Tools/Artifacts/CombatC0/Player/result.txt` and `player.log`: unchanged built-player integration replay, `-batchmode -nographics`, input injected inside Unity. No desktop input/capture.
- `Tools/Artifacts/CombatC0/Native/` and `SurfaceOwnership/`: native handler and surface producer/lifetime evidence. Other exported arithmetic neighbors are research evidence only.

Headless host substitutes an empty font catalog and workspace save-directory discovery. It claims deterministic numeric continuation, not font/rendered parity. Fixture includes integer banks, not a complete snapshot of floats, pointers, strings, suspended contexts, services, or original-engine memory. The production parser is retained for checkpoint replay; structural graph scanning reads no string contents.

Player identity: `KamidoriPort.exe` SHA-256 `0FB7BC201BDEF9341359DB95C319B489C1C46D2F70A081BC548F46BF03DF4C90`; `Assembly-CSharp.dll` `3223221434A090EF9318495C44EAC5122D5335D987FD65EEA9D15CF2184A1C3C`. Original `age.exe` remains pinned by `CombatRequirements.md` and prior SYS4433 evidence.

## Saved route and numeric boundary

Start: `FIELD.BIN @ 0x5284`. The driver visits ten authored logical cursor locations in 100-tick spans. At frame 520, cursor `(455,250)` starts a physical-down interval through frame 554 with one confirm-mask edge. FIELD-only script bursts drain to the same ownership boundaries as the player; SELACT is never drained past its boundary.

At outer driver frame **607**:

| Observation | Value |
| --- | --- |
| Stop | SELACT / `0x191` / `0x3B48` / UnsupportedOpcode |
| Destination/source | local-int `0x402`, global-int `0xF29CD` |
| Source value | `9`; proven operation will write `9` |
| Participant selection globals | `0xF29C8=10`, `0xF29C9=1`, `0x538C2=1`, `0x538C3=10` |
| Selection locals | `0x3FD=1`, `0x408=0`, `0x416=2`, `0x417=1`, `0x418=5`, `0x419=0` |
| Related prepared globals | `0xF29CC=8`, `0xF29CA=0`, `0xF29CB=0`, `0x3B2BAC=0` |
| RNG before/after route | `2888055511`; draw counter `5158` before and after |
| Final RNG phase / last result | `10` / `0` |
| Final virtual clock / recorded input count | `135986 ms` / `142983` |
| Active BTL callback bank | `global[0x3D41A0]=0x3438`, `BTANINIT.BIN`; other 31 cells zero |

The observed route adds no RNG draws. This proves only this preparation sequence, not arbitrary hover/cancel purity. Participant cells are recorded by authored usage; their entity-versus-unit-definition mappings and resource/stat ownership still require C2 producer traces. Locals without a written value are absent from the fixture rather than invented as initialized state.

Quicksave SHA-256 unchanged: `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2`; backup unchanged: `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C`.

## Native `0x191` contract: ready for C1

Pinned SYS4433 dispatch: handler **`0x00427B60`**, slot `ctx+0x9FD44`.

- Two operands. Set current script entry progress to **5**.
- Evaluate operand 2 through integer reader `0x004198D0` before writing operand 1 through `0x00426750`.
- Native instructions `CDQ; XOR EAX,EDX; SUB EAX,EDX` implement signed 32-bit absolute value with modulo-2^32 arithmetic.
- Zero and positive values stay unchanged. Negative values negate. `INT_MIN` stays `0x80000000`; native code does not throw or saturate.
- Destination/source aliasing therefore reads the old source first. Use established typed integer/pointer operand rules; do not introduce a separate operand evaluator.
- SELACT has five calls; BTL has two. Mnemonics in old decompiler listings can embed addresses from another engine revision; use opcode and pinned native dispatch as identity.

C1 tests must cover zero, both signs, `INT_MAX`, `INT_MIN`, same-cell aliasing, pointer destinations/sources, progress, and the authentic `0x3B48` call. This contract does not authorize guessed neighboring arithmetic opcodes.

## Native `0x216`: owner discrepancy confirmed

SYS4433 handler **`0x0042B010`** reads operand 2 as a slot and writes operand 1 from:

`ctx + 0x4AF9C + slot * 0x14`.

The older local note called this a five-word scalar table. Field width was correct; ownership was not. Renderer manager starts at `ctx+0x4A884`; its resource record begins at manager `+0x718`, giving exactly `ctx+0x4AF9C`. Native producer/lifetime evidence:

- Ordinary load (`0x1F9 → 0x0047E4F0`) writes the requested resource ID into that record after successful loading. A different load mode writes `-1`; failed loading also writes `-1`.
- Created surface (`0x1F8 → 0x0047D980`) writes `-1` as resource identity.
- Release (`0x1FA → 0x0047B6B0`) writes `-1` and retires the surface when manager lock/reference field `+0xB638 + slot*4` is zero. When nonzero, this helper preserves the record. Do not claim unconditional release behavior.
- `0x23D` visits transient slots `0x2A..0x3E7` and uses the same release helper.
- Query itself does not test an entity-active flag, surface existence, or slot bounds before reading the inline word. Missing/invalid-slot policy must follow established initialization/domain evidence, not the current dictionary's default zero.

Our current `SceneEntityState.ReadScalarTable` has no surface producer and returns zero for missing entries. BTL saves the old resource at `0x30E0` from slot `0xC2+side`, replaces the surface at `0x3188`, then reloads the saved resource at `0x319D` into `0x2B+side`. Returning zero can select SYSTEM4.BIN as an image resource.

Correction belongs to the renderer resource owner, with ordinary/created/released/failed/locked cases reviewed. Before implementation, audit construction of missing records and whether current managed release/load records can express the native lock and load-mode distinctions. `0x216` is a C2 prerequisite; it does not block the current C1 forecast opcode.

## Dependency graph and mounted callbacks

Resolved base literal edges include:

- SELACT → CALCBTPARAM, CALCSCOPE, BTRTN.
- CALCBTPARAM → CALCSUPPORT; CALCDMG → CALCBTPARAM, CALCILL.
- BTL → CALCBTPARAM, DRAWCHP, CALCDMG, COMMITBTL, plus two dynamic animation calls.
- ADDEXP → SHOWGROW, CALCCC, SHOWCC, MES, CALCREVISE.

BTL calls at `0xEC14` and `0xEE4C` iterate 32 cells of bank `0x3D41A0`. Complete-corpus direct producers are:

| Producer | Cell / resource | Target |
| --- | --- | --- |
| INIT2 `0x1A0` | `0x3D41A0 / 0x3438` | BTANINIT.BIN |
| $1$AUTORUN `0x1A0` | `0x3D41A1 / 0x0100022A` | $1$BTANINIT.BIN |
| $2$AUTORUN `0x1C8` | `0x3D41A2 / 0x0200010E` | $2$BTANINIT.BIN |
| $3$AUTORUN `0x1DC` | `0x3D41A3 / 0x03000248` | $3$BTANINIT.BIN |

The current checkpoint contains only the base entry. Current VFS numeric resolution accepts only base ordinals and GameSession directly uses that resolver; mounted IDs/autorun execution are not established runtime features. The full census already includes mounted scripts, but census coverage does not execute their initialization. Audit this before claiming installed-content combat coverage; determine whether first exchange needs mounted animation rows, rather than assuming every append branch must execute.

CALCCC and CALCARM dynamic calls use other initializer callback banks (`0x3D4260`, `0x3D4280`); their producer targets are included structurally. BTRTN's dynamic local-bank call has five authored reaction candidates in locals `b..f` (`0x44B6..0x44BA`), also included. Its exact index predicates still require live branch proof. FIELD/menu/event dynamic sites remain explicit unknowns outside this immediate forecast slice. **180 scripts is a conservative candidate closure, not a complete semantic proof or 180 mandatory manual gates.**

## Reviewed immediate implementation order

1. **C1a:** implement only proven `0x191`; synthetic/native-width operand tests; replay current checkpoint to the next honest forecast boundary; record any new gap. Preserve FIELD scheduling and current save route.
2. **C1b:** review authored forecast publication/input/cancel paths at the resulting boundary, then prove forecast values and cancellation. Compare original hidden-information behavior before calling blank regions defects. User comparison is mandatory when this becomes testable.
3. **C2:** correct `0x216` ownership after lifecycle audit; bound current participant/stat/equipment/action effects and resolution; inspect mounted initialization need; recover movie/delayed voice/animation flags and other reached gaps. Keep `0x23A`, `0x2C0`, `0x193`, and reward/growth dependencies visible.
4. **C3:** enter one exchange only after costs/RNG/services are proven; include rewards needed by that route, cleanup and controllable FIELD return.

No no-op, guessed arithmetic, host-side battle engine, or automatic Engage is approved by this review. Display/fullscreen work remains separately deferred.

**Next actionable step:** C1a — implement native `0x191` and advance the saved forecast to its next honest boundary. **Agent test:** native-width/alias/pointer synthetic tests plus unchanged-checkpoint replay, source/save hashes, and targeted built-player proof. **User test — optional for C0:** launch `Ported Game/Build/KamidoriPort.exe`, Load Data, repeat the known leftward action, inspect the existing forecast and avoid Engage; visible baseline is unchanged. C1 forecast/cancel comparison will be **must** once implementation makes it testable.
