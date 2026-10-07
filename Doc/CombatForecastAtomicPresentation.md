# C1e: atomic forecast publication — 2026-10-01

## Report and contract

User confirms C1d RMB return is instant and opacity is correct, but forecast data appears sequentially. All originally instant actions must finish their immediate work before the next displayed frame. This is now mandatory in `.github/workspace.instructions.md`.

Many VM instructions can execute in one displayed frame. An instruction budget is not a native wait. Original explicit waits, animations, fades and timed polling retain their timing. No battle/Engage was entered for this milestone.

## Reproduction and cause

The unchanged checkpoint starts at FIELD `0xC8 @ 0x5284`. The deterministic cursor/click route enters SELACT at probe frame 596. The previous `DrainFieldScriptBurst` stopped on the script name `SELACT.BIN`, even at `StepLimit`. Calculation then crossed SELACT, CALCSUPPORT and CALCBTPARAM over 17 published instruction slices and 13 script changes. Entering a helper or UI owner was incorrectly treated as sufficient reason to publish incomplete construction.

The final player retains the previous scheduler only behind `--combat-staged-baseline` in its test driver. `Player/Baseline/first-forecast.png` and `Player.log` reproduce the unpopulated first entry: `StepLimit @ 0x1864`, six existing text commands. The complete forecast arrives later with 18 commands. Existing C1d runtime logs also record the staged helper sequence. Final-state screenshots alone did not prove publication timing; this milestone adds an explicit first-frame check.

## Repair

- `ImmediatePresentationWork.Drain` continues computational `StepLimit` slices across FIELD → SELACT → calculation helpers until an actual VM wait. The existing FIELD safeguard remains 256 continuation ticks; exhaustion throws explicitly instead of silently displaying unfinished UI.
- FIELD retains its established neutral continuation input. Forecast continuation retains sampled held physical/controller state; triggered edges occur only on the initial tick. Every logical tick remains in the checkpoint journal.
- `TitleScreen.Update` drains the immediate work before `RefreshVmRenderPreviewIfChanged`. SELACT elapsed-clock catch-up also drains computational continuations, including FIELD return construction.
- AIM, BUNKI and scenario ownership boundaries retain their prior evidence gates. This closes the current FIELD/forecast route, not every untested action in the game. The universal responsiveness rule applies to each later system as it is recovered.
- VM opcodes, formulas, authored waits, instruction slice size, RNG and save validation are unchanged. No guessed forecast delay or screenshot-specific drawing was added.

## Proof

Artifacts: `Tools/Artifacts/CombatAtomic/HeadlessFinal` and `Tools/Artifacts/CombatAtomic/Player`.

Headless staged/atomic comparison holds the pointer through construction so both schedulers receive the same sampled input. An initial moving-pointer fixture crossed its next sweep location during the old 17-frame delay; that changed only pointer samples in the journal. The controlled comparison now proves exact integer/float/string globals, RNG, virtual milliseconds, cumulative instruction count, layer/text commands and complete input journal equality. Both schedules replay their forecast saves. Atomic construction reaches the same SELACT `0xC8 @ 0x58C` wait in the first entry frame (596), with zero published `StepLimit` slices.

Additional PASS: 46 absolute-value contracts, startup canvas, authored preferences/default/custom retention, repeated forecast/action/hover/cancel, forecast and post-cancel checkpoint continuation, display-clock groupings, 180-script structural graph, and all 732 corpus hashes. Existing quicksave and backup stay byte-identical.

Unity **6000.5.8f1** final build PASS. Three owned, bounded in-player runs PASS: staged baseline, atomic forecast/cancel, and existing checkpoint/load roundtrip. Final assembly SHA-256:

`25B87ACBB4D3F4F6B68AB9DDF648B23FBDEA2488BC3E3807C654637BAA18647E`

Atomic player results:

- First forecast publication: frame 596, Waiting `0x58C`, all 18 text commands, zero empty faces.
- Immediate VM work: **5.602 ms** in this run; excludes composition and OS/display latency. This is a measured sample, not a universal FPS claim.
- First-frame and completed forecast PNG hashes both `968B103CAB84E8FB0369C9EB5E336BB6C96FC3D0C244C83B8EEAF1403556A151`; identical to the reviewed C1d completed image. Existing visual observations reused without reopening identical images.
- RMB release: one injected 16 ms display frame; FIELD Waiting `0x5284`; numeric globals and RNG unchanged.
- Cancel PNG `48E56CECB1DF249733AF8347A2A835431EB080CB1EE1F1D6EF74D5575D8C3EA8`, unchanged.
- Quicksave `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2`; backup `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C`.

The baseline first-entry image equals the previously reviewed FIELD/cancel image; the atomic first-entry image equals the fully reviewed forecast image. All capture hashes precede inspection; no duplicate image was reopened. Each player run retains matching `Player.log`. Identity records are in `Player/identity.json`, build evidence in `Player/build-final.log`.

## Reproduction

Headless, from workspace root:

```powershell
dotnet run --project 'Tools/Probes/CombatBoundaryProbe' -- "$((Get-Location).Path)" 'Tools/Artifacts/CombatAtomic/HeadlessFinal' --cancel
```

Built player arguments, with absolute workspace-local output paths:

```text
-batchmode -nographics --workspace-path-probe --combat-forecast-probe --combat-cancel-probe --combat-display-clock-probe --game-data "<workspace>/Ported Game/Original Game" --test-result "<artifact>/result.txt" --snapshot "<artifact>/forecast.png" -logFile "<artifact>/Player.log"
```

For the staged baseline, omit cancel/display-clock flags and add `--combat-staged-baseline`. This affects the deterministic test driver only. Each output directory must exist. Automation uses no desktop capture, foreground focus, global input, original process or installed native saves.

## Remaining gate

**User test — must:** launch `Ported Game/Build/KamidoriPort.exe`, choose **Load Data**, repeat the known leftward action that opens the forecast. Numbers, names and action rows must appear together immediately; RMB must return instantly. Avoid **Engage**. Hardware timing remains user-confirmed evidence.

**Next actionable step:** C1f — recover authored selected-unit portrait and auxiliary text/layer destinations/clipping before C2 exchange work. **Agent test:** numeric resource/layer ownership, complete first-frame forecast publication, cancel/RNG/save and game-owned captures. **User test — must:** compare the restored portrait and complete readable forecast with the original, then RMB back to FIELD.
