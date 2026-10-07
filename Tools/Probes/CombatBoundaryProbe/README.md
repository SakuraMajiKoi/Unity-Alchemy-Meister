# Combat boundary probe

Run from workspace root:

```powershell
dotnet run --project Tools/Probes/CombatBoundaryProbe -- . Tools/Artifacts/CombatC0/Probe
```

After implementing `0x191`, use `--advance` with a new milestone directory:

```powershell
dotnet run --project Tools/Probes/CombatBoundaryProbe -- . Tools/Artifacts/CombatC1a/Probe --advance
```

This runs 46 VM absolute-value operand/boundary tests, requires three authentic calls and the reviewed SELACT `0xC8 @ 0x58C` input wait without RNG draws, and checks forecast workspace-save continuation twice. Temporary saves use unique names under `Ported Game/Saves` and are removed; existing quicksave/backup are untouched. Historical C0 output remains retained; the default C0 stop assertion is intentionally invalid after the implementation and must not be used to claim regression.

For C1b interaction review use `--cancel` and a new artifact directory. After the same forecast wait, this checks idle/disabled-action/ordinary-action/hover/RMB hold-release, FIELD return, numerical integer/RNG preservation and post-cancel saves twice. It records sparse added zero cells separately: key presence is not treated as identical to unwritten state. An isolated INITCONFIG VM records authored font defaults for investigation without applying them to the game. See `Doc/CombatForecastCancellation.md` for input provenance and open presentation/configuration ownership.

C1c now applies the authored configuration chain's current-data preferences to gameplay. The same probe additionally checks every stored default address, a distinct authored game-font override, CONFIG reentry, audio retention, scratch-global exclusion and unchanged quicksave/backup loads. Font requests are numeric/state proof only; the headless font catalog remains empty. Reproduce with `Tools/Artifacts/CombatC1c/Probe --cancel`; built-player captures and scope limits are documented in `Doc/CombatForecastFonts.md`. Full native configuration bootstrap and disk-backed preferences remain open.

C1d `--cancel` also checks the authored startup canvas and host-time forecast clock at 8/16/33 ms display intervals. `--surface-scan` emits startup/dim canvas producer/consumer operands without running the forecast route. Built-player `--combat-display-clock-probe` exercises the same production clock helper during RMB hold/release. Evidence and remaining portrait/publication scope: `Doc/CombatForecastTimingAndDim.md`.

C1e `--advance`/`--cancel` compares staged and atomic scheduling while holding the pointer through immediate construction. Globals (integer/float/string), RNG, virtual clock, instruction count, render commands and complete input journal must match; both replay their forecast saves. `atomic-presentation.txt` requires zero published `StepLimit` frames. In the player, `--combat-forecast-probe` captures and checks the first forecast frame using the production drain. `--combat-staged-baseline` retains the previous scheduler only inside the deterministic probe to reproduce the reported mismatch. Both retain `first-forecast.png` and matching `Player.log`; see `Doc/CombatForecastAtomicPresentation.md`.

C1f adds `shared-surface-contracts.json` and `forecast-portrait.json`: native mode-1 shared-bank metrics/resource identity, mode-0 replacement, blank/released state, aliasing and context restoration; authentic DRAWCHP portrait provenance/geometry and full auxiliary canvas publication. `--cancel` retains atomic forecast, RNG, save and clock gates. See `Doc/CombatForecastPortrait.md` for read-only native evidence, player captures and bounded remaining lifecycle scope.

Links current engine source without changing the player. Loads the workspace quicksave, repeats the numeric cursor/click route from `RunWorkspacePathProbe`, and requires identical full recorded integer state at `SELACT.BIN / 0x191 / 0x3B48`. Stops before implementing or skipping the unknown opcode. No native process, text display, image decode, audio, or installed save access.

Outputs source hashes, structural call graph, opcode counts, callback producers/references, and numeric state under the supplied workspace artifact directory. All 732 corpus source hashes are checked. Native dispatch census supplies operand counts for structural inspection of scripts the runtime cannot yet parse. String pointers narrow the code boundary; string bytes are never decoded by the structural scan. Normal checkpoint replay still uses the existing production parser.

The graph includes FIELD's broad literal closure, all initializer callback candidates, and BTRTN's five authored reaction candidates. A candidate edge does not prove a branch executes. Dynamic edges remain marked until producer/branch evidence resolves them. Mounted entries are read from verified generated corpus files and identified through their AAI indexes; this does not implement mounted VFS resolution in the player.

Headless font enumeration returns an empty catalog. This probe claims numeric continuation and deterministic repetition, not font, text, image, audio, or whole-state native parity. It uses the player's existing I18N assemblies, so a current player build is required. The existing built-player path probe provides the integration comparison. Save-directory discovery is explicitly restricted to `Ported Game/Saves`; the probe only loads the existing quicksave.
