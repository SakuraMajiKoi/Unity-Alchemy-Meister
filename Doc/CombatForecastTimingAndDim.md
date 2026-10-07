# C1d — Forecast host clock and authored dim canvas

2026-10-01. User confirms forecast numbers appear to match original, reports small transparency mismatch and several-second RMB return delay. Supplied original screenshot also shows a large selected-unit portrait missing from Unity. Reference turn/control values differ from the workspace checkpoint; do not claim whole-frame equality from those screenshots.

## Reproduction and clock repair

Exact prior player was exercised with the existing in-process forecast/action/hover/RMB hold-release driver. `Tools/Artifacts/CombatC1d/Baseline/` retains result, Player.log and game-owned frames. Forecast/cancel hashes equal prior C1c observations, so they were not reopened. The old host Update advances FIELD by elapsed milliseconds but gives SELACT only one logical millisecond per displayed frame. SELACT authors a 50 ms mouse callback; this stretches polling into many displayed frames. Old automation proved logical completion, not display-time responsiveness.

`ForecastHostClock` now advances SELACT using the host elapsed-millisecond budget already used by FIELD. Catch-up ticks retain sampled physical buttons/held actions, flush repeated trigger edges, and stop when SELACT transfers ownership. SELACT uses the native physical mouse lifecycle; RMB release is not synthesized as a message Confirm. On cancel, FIELD's existing bounded burst drain publishes its next input wait rather than intermediate redraw slices. No battle/scenario clock was generalized.

Headless display grouping at 8/16/33 ms gives release times 32/32/33 ms. All groupings restore identical integer globals and RNG; RMB hold remains in forecast. The one-ms baseline requires 30 displayed frames in that fixture, which would be 480 ms at a 16 ms render interval, in addition to the stretched down-sampling interval. Actual physical timing/focus still needs manual confirmation.

## Transparency cause; native check

SELACT creates dim layer **70000** at byte **0x281C**, texture **3**, logical rectangle **1024×576**, and authors `0xC0000000` through its color property. Texture 3 was absent in gameplay. Renderer correctly reported it missing and skipped the layer. Do not add a missing-texture solid-fill fallback: pinned SYS4433 object blit `0x0047DAC0` checks the surface bank and reports an error when the slot is null.

Structural inventory identifies the producer in **SYSTEM4.BIN**:

- Byte **0x85C**, `0x1F8`: `(3, 1024, 576, 0)` creates the canvas.
- Byte **0x880**, `0x20B`: `(3, 0, 0, 1024, 576, 255, 0xFFFFFF)` fills it opaque white.
- GAMESTART, FIELD, AIM and SELACT reuse that canvas; it is not an image archive ID or guessed black pixel.

Native evidence: `0x20B @ 0x00420D60` resolves rectangle width/height to right/bottom, clamps alpha only above 255 and calls `0x0047F960`; exports were already pinned in `Tools/Artifacts/OpcodeBatch/native-sc0000-next-20a/opcode-20B.txt` and `Tools/Artifacts/SrpgBoundary/native-field-20b-helper.txt`. This milestone's read-only Ghidra exports under `Native/` pin object binding/drawing/surface-bank checks. Native image SHA-256: `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`. SYSTEM4 SHA-256: `5849E286AFEA8DEFE5A8D7612330277433B4636B14F888290E437BDE638BA7BF`.

OpenMaidEngine blend notes helped locate the surface distinction. Their surfaceless interpretation was a hypothesis, rejected for this route by native SYS4433 evidence. Original remains the oracle.

## Bounded implementation

- `AuthoredStartupSurface` structurally reads and executes exactly SYSTEM4's two pinned producer instructions against effective VFS bytes, using authored dimensions/color. Offset/opcode/literal contract changes fail explicitly. Earlier unsupported SYSTEM4 instructions are not executed or treated as no-ops; complete SYSTEM4 bootstrap remains open.
- `0x20B` keeps its existing draw stream and also records the uniform result of a full opaque fill on an existing created texture. Partial/translucent/general surface writes remain under their existing contracts; this does not close all 17 calls across four scripts.
- Immutable `SolidArgb` texture records survive snapshots. Only the explicitly retained startup canvas survives scenario isolation, then normal FIELD restoration preserves it. Release/recreate retires its fill.
- Renderer resolves that created surface through normal texture composition and existing RGB/alpha modulation. Solid pixel storage is cached weakly by immutable texture record to avoid repeated canvas allocation. No forecast-specific overlay/color was introduced.

## Acceptance evidence

Headless:

```powershell
dotnet run --project Tools/Probes/CombatBoundaryProbe -- . Tools/Artifacts/CombatC1d/ProbeFinal --cancel
```

`startup-surface-contracts.json`: authored canvas, RGB fill, native upper alpha clamp, partial/translucent exclusion, source-edit rejection, replacement retirement, scenario/FIELD retention, RNG/global sentinel preservation PASS. `forecast-clock.json`: host-time grouping, hold/release, identical globals/RNG PASS. Existing preference tests, 46 absolute cases, repeated forecast/action/hover/cancel, forecast/cancel save round trips, 180-script graph and 732 source hashes PASS. Sparse added zero cells remain recorded separately. Repeated fixture hash: `7646A96341EA8077FCDC7E587EC6032BA8667011D4B179FEAB331F2477CDCA39`.

Structural reproduction also accepts `--surface-scan`; `SurfaceScan/surface-three-producers.json` records numeric producers/consumers without decoding source strings.

Unity **6000.5.8f1** final build exit 0; final Assembly-CSharp SHA-256 **`8413D360BAA4392B05012432551ADD9FCCA4AEBBAAD633E30460A11301AA5EA0`**. An initial cache compile error was corrected before the successful build. Runtime command is the prior path probe plus `--combat-display-clock-probe`, with `-batchmode -nographics` and explicit workspace data/log/result/snapshot paths. `Player/result.txt` and `forecast.log`: PASS.

- Forecast: SELACT C8@58C; three absolute calls; all 18 nonempty text commands have faces.
- RMB release: **one 16 ms display test frame**, FIELD C8@5284; integer values and RNG unchanged. This is injected display-time proof, not a claim about measured physical hardware latency.
- Forecast game-owned logical 1024×576 hash: **`968B103CAB84E8FB0369C9EB5E336BB6C96FC3D0C244C83B8EEAF1403556A151`**. Hashed before one inspection: map/HUD now dim behind clear forecast/action panels, matching the supplied original's composition direction. Large portrait remains absent; auxiliary edge text remains open.
- Cancel hash: **`48E56CECB1DF249733AF8347A2A835431EB080CB1EE1F1D6EF74D5575D8C3EA8`**, identical to C1c; reused prior observation.
- FIELD clock/save and four cached/full image comparisons PASS with unchanged C1c FIELD hashes; warm cached composition approximately 11–13 ms in this run.
- Separate built-player load probe PASS: 142,371-input FIELD save, 144 messages, v2 round trip and backup load. Existing quicksave/backup unchanged at `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2` / `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C`.

No Engage or battle entered. Full native rendering/config/bootstrap parity is not claimed.

## Next actionable step

**C1e — Recover remaining forecast portrait/publication ownership:** trace authored selected-unit portrait resource/layers and auxiliary text destinations/clipping, including missing SYSTEM4/shared renderer state. Deliver native/source fixtures and repair only proven mismatches before C2 exchange work.

**Agent test:** resource/layer/publication fixtures, repeated forecast/cancel/RNG/save continuation, display-time cancel proof and game-owned captures.

**User test — must:** launch rebuilt `Ported Game/Build/KamidoriPort.exe` → Load Data → known leftward action. Compare dimmed map behind bright forecast panels with original; right-click should return promptly, without the former seconds-long pause. Move cursor afterward to confirm instant map response. Report any delay/transparency mismatch. Avoid Engage. Mandatory because this repairs user-reported timing/visual mismatches; physical timing feel cannot be fully proved by injected input.
