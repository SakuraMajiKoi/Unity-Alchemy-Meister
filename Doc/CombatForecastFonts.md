# C1c — Authored gameplay font and preference ownership

2026-10-01. Agent proof PASS; original/readability comparison remains a mandatory user gate. No battle entered.

## Cause and bounded repair

`StartNewGame` executed INIT/INIT2 but omitted authored configuration initialization. Forecast retained 18 nonempty text commands with empty font faces; glyph rasterization correctly rejected those commands. CONFIG also transferred globals without its current-data bank. A custom-font test exposed this second problem: defaults survived, but a different selected face was lost on gameplay startup.

Gameplay now runs the effective VFS `INITCONFIG -> INITCONFIG2 -> CHECKCONFIG` chain in an isolated preference VM. Only addresses actually stored by current-data integer/string instructions are transferred into gameplay globals **and** current-data backing storage. CONFIG and ROOM transfer that backing ownership as well. CONFIG exit captures these preference addresses instead of its entire global snapshot. Scratch globals and initialized gameplay tables cannot overwrite a new game through CONFIG state.

Current installed scripts store 2,015 integer preference addresses and two string addresses. Character voice suppression/color arrays account for much of the integer bank. Exact address inventory is retained in `Tools/Artifacts/CombatC1c/Probe/preference-contracts.json`. CONFIG2 identifies **game font at string 0x279**, **system font at string 0x27A**. Forecast uses 0x27A; older probe metadata calls it `forecast_game_font`, an inaccurate label retained in that test hook. It is not an unknown-information mask.

Patched INITCONFIG seeds 0x27A with `ＭＳゴシック`; CHECKCONFIG normalizes the current request to `ＭＳ ゴシック` on this host. No replacement face is hardcoded into gameplay and no empty-face fallback was added. Gameplay receives the OS font catalog through the existing configured-font interface; existing GDI glyph rasterization remains unchanged.

This is a bounded preference/global repair. Existing replay engine timing and existing audio/input/text-setting transfer remain in place. It does not claim a complete native configuration bootstrap, disk-backed system preferences, portable font availability, or cross-session configuration serialization. Native save parity remains deferred. The isolated preference VM does not replace initialized gameplay tables or consume gameplay RNG.

## Effective sources

| Script | SHA-256 |
| --- | --- |
| INITCONFIG.BIN | `74FB09712622B2D267F3491258F2B7313E490D5E916A2667D3FE36396F1E08AC` |
| INITCONFIG2.BIN | `53FE68DB5531CAB0E2899D8EB4772CA2BB8E0805D226F5448F5A8B175037C957` |
| CHECKCONFIG.BIN | `1F18522EDD6EEBB212DD86A39E7A9E5B64989F48F89E9DC850FCF3AD2CDB72B0` |
| CONFIG2.BIN | `83D696F238B5B54CCC9EF6B050FE55634C71AB79FD710FACEBFE93652DF62595` |

Custom-font fixture uses CONFIG2's game-font Default non-Meiryo assignment at byte 0x282C: `ＭＳ 明朝`, different from the current normalized first-run default. It also changes Music to the authored Low value 2500 and poisons non-preference global zero to prove exclusion. Selected font/audio survive CONFIG exit and New Game; reopening CONFIG retains the font. No synthetic face name is introduced.

## Proof and artifacts

Headless reproduction:

```powershell
dotnet run --project Tools/Probes/CombatBoundaryProbe -- . Tools/Artifacts/CombatC1c/Probe --cancel
```

- All authored preference addresses match isolated script defaults at new-game startup.
- Custom game font, live audio preference, CONFIG reentry and scratch-global exclusion PASS.
- Existing quicksave and backup load without weakening strict script/offset/message validation. Their hashes remain `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2` and `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C`.
- 46 absolute contract tests, two identical forecast/action/hover/cancel replays, forecast/cancel checkpoint round trips, integer-value/RNG preservation, 180-script graph and 732 source hashes PASS.
- Headless repeated fixture SHA-256: `1DCC02B0A3D4FA3FE30361603A5F847BB04D02F96D30775C5536004EC55F32CD`.

Unity **6000.5.8f1**, final owned build exit 0. Final Assembly-CSharp SHA-256: `441C912C30A82B06DFCDE207E35BB2907DD45F6EAC35712225513549ADBC0A7E`. Built-player commands use `-batchmode -nographics --game-data "<workspace>/Ported Game/Original Game"` with explicit workspace log/result paths:

- `--workspace-path-probe --combat-forecast-probe --combat-cancel-probe --snapshot "<artifact>/forecast.png"`: PASS; SELACT C8@58C, three absolute calls; 18 nonempty commands, **zero empty faces**; RMB release restores FIELD C8@5284, integer values/RNG unchanged. FIELD clock/save and four cached/full image comparisons PASS.
- `--workspace-load-probe`: PASS; existing FIELD save has 142,371 inputs/144 acknowledged messages; v2 round trip and backup replay PASS.
- Logs/results under `Tools/Artifacts/CombatC1c/Player/`: `build-final.log`, `forecast-final.log`, `load-final.log`, `result.txt`, `load-result.txt`.
- Game-owned logical 1024×576 forecast SHA-256: `C69ECF53A54DBAB73957A9CD5F8F43C75052D2DBCF7B72350F7A0355DFCDA18A`.
- Game-owned cancel SHA-256: `48E56CECB1DF249733AF8347A2A835431EB080CB1EE1F1D6EF74D5575D8C3EA8`.

Both captures were hashed before one visual inspection. Final-build hashes match the earlier C1c captures, so observations were reused. Forecast visibly contains Green Putetto, Wilfred, Tackle, Iron Hammer and Defend. Cancel retires forecast panels and restores map/HUD. Some auxiliary text appears clipped at the right/bottom edges; its authored layer/placement/clipping ownership and original appearance remain open. This is readable rendered progress, not full C1 presentation parity.

## Next actionable step

**C1d — Review remaining forecast presentation against original:** pin system/game font requests, auxiliary text destinations/layer clipping and panel publication; repair only proven mismatches before C2 exchange work.

**Agent test:** current unchanged checkpoint, authored text/layer/clip fixtures, cached/full composition equality, repeated forecast/cancel/RNG/save proof, targeted game-owned captures.

**User test — must:** launch `Ported Game/Build/KamidoriPort.exe`, choose Load Data, repeat the known leftward action to open forecast. Compare names, action rows and text placement with the original. Expected readable names/actions and instant response; right-click returns to map. Report missing/clipped/misplaced text or font differences. Avoid Engage until C2/C3 dependencies are proven. Required by workspace proof protocol because this changes visible fonts and readability; full forecast gate remains open.
