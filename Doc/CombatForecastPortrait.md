# C1f: authored forecast portrait and auxiliary publication — 2026-10-01

## Scope and accepted baseline

User confirms C1e instant forecast publication. C1f recovers the missing selected-unit portrait and reviews auxiliary text/layer destinations before C2 exchange work. Baseline evidence is the user-reviewed C1e forecast PNG `968B103CAB84E8FB0369C9EB5E336BB6C96FC3D0C244C83B8EEAF1403556A151`, retained with matching player log under `Tools/Artifacts/CombatAtomic/Player/Atomic`. It has readable stats/actions but no large portrait. Identical baseline images were not reopened.

No Engage/battle, original-process execution, installed save access or reference-data mutation occurred. Portrait manual comparison remains required for this new build.

## Source contracts

Effective `DRAWCHP.BIN` SHA-256: `BFFFA1786768C86990D63225EE91BA2487814373FBDD544CADC2840D97654793`.

The authored script selects portrait from global `0x538C4`, row `global[0x428B]`, stride 15, variant chosen from HP percentage. It loads only when the record permits a portrait and its resource is nonzero. Geometry is derived from the actual loaded surface, not screenshot measurements:

- `0x216 @ 0x358`: query current resource identity of surface `69`.
- `0x249 @ 0x418`: load selected resource into surface `69`, color key `-1`, mode 1.
- `0x208 @ 0x434`: read width/height of surface `69`.
- `0x1FB @ 0x4A4`: bind layer `50100`, source rectangle `(0,0,width,height)`, destination `(1024-width,576-height)`.

Current checkpoint selects ordinal **14172 / `CS001AZA.AGF`**, effective source Archive. Source SHA-256: `063CD9802EE229A5EAD331CA3377B409846AC50282A46DBAE9BC97BFD0E9A5A7`. Header dimensions are **400×576**, so authored placement is **(624,0)**. This is ordinary selected-unit status art, not a Gallery/Replay entry.

Auxiliary names/class/weapon text belongs to created surface `71`, **1024×576**, published by `DRAWCHP 0x1FB @ 0x3548` through layer `50700` at `(0,0)` with the complete canvas source rectangle. These layers remain below SELACT's dim layer `70000`; forecast name/action surfaces `43/42` publish through `70070/70100` above it. No text relocation, artificial crop or forecast-specific draw rule is needed.

## Native ownership correction

OpenMaidEngine's mode-1 notes suggested shared ownership; its addresses/semantics were treated as hypotheses and independently checked against pinned SYS4433. Native executable SHA-256 remains `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. Read-only Ghidra exports: `Tools/Artifacts/CombatC1f/Native` plus existing `Tools/Artifacts/OpcodeBatch/native-1F4-1FB`.

- Native `0x249` handler **0x00422940** and `0x1F9` handler **0x00420390** call the **same 0x0047E4F0 loader** with final mode operand 1 or 0. Their `ctx+0x56E60` cleanup concerns auxiliary/movie ownership, not an alternative image bank.
- Worker **0x0047B700** allocates a 0x450-byte ordinary surface or 0x460-byte tiled surface, then installs either at **renderer+0xA5A8+slot*4**.
- Metrics worker **0x0047BA80** reads that same surface pointer and its fields `+0x410/+0x414`. Invalid/unloaded metrics remain zero.
- `0x216` handler **0x0042B010** reads **ctx+0x4AF9C+slot*0x14**. Loader **0x0047E4F0** writes the source resource for mode 0 and **-1 for mode 1** to renderer reload-record `+0x718`; these are the same records under renderer base ctx+0x4A884.
- Existing release export **0x0047B6B0** resets resource to -1 and clears the surface when its lock field is zero. Locked-release behavior remains an explicit open contract.

The earlier interpretation of separate FIELD/ADV image banks was wrong. Managed `0x249` loaded only FIELD metadata, so `0x208` saw no canonical texture, returned 0×0, and authored layer 50100 became a zero-sized draw at (1024,576). Renderer lookup could resolve the FIELD asset later, but could not restore missing geometry. Independent scalar-table seeding for `0x216` was also wrong.

## Implementation

- Canonical `Sys4TextureRecord` now records load mode and derives native resource identity independently of the decodable asset ID. Loaded mode 1 still retains its actual VFS source for CPU composition; native query correctly reports -1.
- `0x249` installs its loaded image/dimensions in `Sys4RenderState` while retaining FIELD presentation metadata. `0x208` and ordinary layer drawing therefore see the real shared surface.
- `0x216` reads canonical resource ownership, including mode-0 resources, mode-1/blank/released sentinels. Existing 0x215/0x214 implementations are unchanged and retain their separate audit scope.
- Ordinary create/load/release and transient sweep retire obsolete FIELD associations. Immutable scenario/FIELD snapshots retain mode/resource identity. Protected-only sources are excluded from FIELD metadata decoding as well as the general texture path.
- Existing scalar-table regression seeds are replaced with real surface ownership; historical read-counter reporting now reads the renderer's query counter.

This proves current image/metrics/query paths with unlocked release. Full tiled allocation settings, device reload, masks/color-key pixel behavior, movie detach, locked release and general surface reuse remain open. It does not close all of `0x249`, `0x216` or adjacent retained-object opcodes. Opcode ledger confidence remains bounded.

## Proof

Artifacts: `Tools/Artifacts/CombatC1f/ProbeFinal` and `Tools/Artifacts/CombatC1f/Player`.

Headless PASS:

- Mode-1 image and dimensions share the canonical surface bank; native resource is -1.
- Mode-0 replacement reports its real resource; ordinary replacement/create/release retires stale FIELD metadata.
- Blank and released metrics/identity, source-before-destination aliasing, progress and RNG preservation.
- Suspended FIELD context restores immutable mode-1 ownership.
- Authentic portrait resource, header-derived geometry, full auxiliary canvas and publication records.
- Same sampled-input staged/atomic schedules have identical globals, RNG, virtual clock, instruction count, render commands and complete input journal. Atomic forecast has zero published instruction slices.
- Repeated forecast/action/hover/cancel, forecast/post-cancel checkpoint round trips, display-clock groupings, preferences/default/custom, startup canvas, 46 absolute contracts, 180-script dependency graph and all 732 corpus source hashes.

Unity **6000.5.8f1** final build PASS. An initial Unity compile found an implicit LINQ import hidden by the .NET probe; explicit collection iteration fixed it before final build. Targeted forecast/cancel and load runs both exit 0 and retain matching `Player.log`.

Final Assembly-CSharp SHA-256:

`53FFAA2293CCDB028559D53735C6AFC95BB3C82A31F206B6488D981D3222909E`

Runtime results:

- First forecast frame contains all 18 text commands at SELACT Waiting `0x58C`; no empty font faces; zero published StepLimit frames.
- Immediate VM work **4.925 ms** in this sample, excluding composition/OS latency.
- First-entry/completed forecast hashes identical: **`4C8115E28D3D4F7DBA510A05F66789ED5CCEFBE53846853160BDFEBDC74E118E`**. Hashed before one inspection: large authored portrait, full forecast names/actions/stats, readable unit class/skill text and correct dimming. Auxiliary text follows authored destinations; the previous clipping concern was not reproduced in this corrected frame. Underlying FIELD name/weapon panel is intentionally occluded/dimmed by forecast layers, matching source order.
- RMB release still takes one injected 16 ms display frame; FIELD `0xC8 @ 0x5284`; numeric globals/RNG preserved. Cancel hash **`ADE63B7B0B8E540A9AE20947F83FECB5FDB9A4E6B206104F882650430AA13902`**, hashed before one inspection: FIELD portrait, readable name/weapon/class, map/HUD restored.
- Four cursor compositions match full recomposition byte-for-byte with the newly restored portrait. Warm cached costs **10.6–13.4 ms**; image hashes are in the player result. Their changes from C1e are expected because the missing FIELD portrait is also repaired.
- Current quicksave/backup load, v2 roundtrip, clock/save roundtrip PASS. Files retain hashes `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2` and `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C`.

Captures are game-owned logical 1024×576 compositions. First-entry capture was not reopened because its hash equals the inspected completed forecast. Identity records: `Player/identity.json`; final build log: `Player/build-final.log`.

## Reproduction and remaining gate

```powershell
dotnet run --project 'Tools/Probes/CombatBoundaryProbe' -- "$((Get-Location).Path)" 'Tools/Artifacts/CombatC1f/ProbeFinal' --cancel
```

Use the C1e bounded player command with `--workspace-path-probe --combat-forecast-probe --combat-cancel-probe --combat-display-clock-probe`, explicit game-data/result/snapshot/log paths, `-batchmode -nographics`, and a 60-second owned-process timeout.

**User test — must:** launch rebuilt `Ported Game/Build/KamidoriPort.exe`, choose **Load Data**, repeat the known leftward action. Compare large Wilfred portrait and complete readable forecast against the original. All data must appear together; RMB must instantly restore FIELD, including portrait/name/class/weapon. Avoid **Engage** until C2's exchange dependencies are reviewed. This checks new rendered presentation; C1e timing confirmation is already accepted.

**Next actionable step:** C2a — review and numerically trace the first Engage boundary; inventory actor/target/action records, costs/order/RNG writers, animation/resource dependencies and the next unsupported contract before implementing one exchange. **Agent test:** deterministic numeric trace, native/script provenance and forecast/cancel/save regression. **User test — optional during research:** repeat the now-complete forecast and RMB; full first battle/return will require its own mandatory comparison.
