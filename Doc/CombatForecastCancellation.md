# C1b forecast interaction review — 2026-10-01

## Result

User confirmed the preceding C1a forecast/manual handoff. C1b now proves the current checkpoint's authored mouse interaction: unavailable action rejection, ordinary-action reselection, row hover, right-button hold/release, forecast teardown, FIELD return, RNG/resource preservation and workspace save continuation. No gameplay behavior changed in this batch; only research/test drivers changed. Full forecast presentation remains open because gameplay startup never establishes its font defaults.

## Reproduction and evidence

```powershell
dotnet run --project Tools/Probes/CombatBoundaryProbe -- . Tools/Artifacts/CombatC1b/Probe --cancel
```

`ForecastCancelTests.cs` receives the same SELACT input-wait session as C1a and repeats the entire sequence in two fresh sessions. Result: PASS, including 46 existing absolute-value cases, deterministic interaction fixture, forecast/cancel saves and all 732 corpus-source hashes. Final interaction fixture SHA-256 `676DA73A62ADC2E041B6B21B2C9F3F5240105CB6C642BB0D15CD8E01CA043A0C`.

Artifacts under `Tools/Artifacts/CombatC1b/Probe/`: `result.txt`, `forecast-state.json`, `cancel-stages.json`, `config-font-defaults.json`. Capture integer global differences, sparse zero writes, local action/hover state, script/offset, timer count, RNG, retained layer identities, text length/hash/font and authored sound requests. This remains an integer-state fixture, not complete native-state or audio-backend parity.

The built-player path driver adds `--combat-cancel-probe` beside `--workspace-path-probe --combat-forecast-probe`. Unity `6000.5.8f1` build exit 0. Targeted player result and matching log: `Tools/Artifacts/CombatC1b/Player/`. Updated `Assembly-CSharp.dll` SHA-256 `50263D1FF5BE2587608B1EFF763F5AB743D2C1F7EC2612FC0F4826D6034333C5`. Normal runtime input/scheduling/simulation code was untouched.

## Authored contracts and tested sequence

SELACT registers a 50 ms mouse callback (`mouse_callback 0x32 → 0x5A4`). It samples physical buttons into local `0x3F2` and latches them in `0x3F3`. A right-button **release**, after a sampled down, executes `0x12A8`. Cancellation is guarded by `global[0x428A]` bit 0 being clear and `global[0x60CAE + global[0x538C2]] == 1`. The admitted branch requests SFX resource `0x3444` and sets exit local `0x3F5=1`; no host-only scene switch substitutes for it.

The checkpoint's two action rows come from local bank `0x40D`: row 1 action `21`, availability `0`; row 2 ordinary action `0`, availability `1`. Authored navigation rectangles use local banks `0x196` / `0x1FA`: row x `0x276`, row y `0x12E` / `0x142`, dimensions `0x10F × 0x14`. Test interior coordinates `(650,312)` and `(650,332)` derive from those rectangles. They avoid Engage's distinct rectangle at x `0x198`; no Engage/battle input was issued.

| Stage | Observed result |
| --- | --- |
| Forecast entry and 80 idle ticks | SELACT `0xC8 @ 0x58C`, no integer-value/RNG change |
| Disabled row click, down 70 / release 200 ticks | Remains in forecast; executes authored rejection SFX `0x3446` |
| Available ordinary-action click, same lifecycle | Remains in forecast; recalculation/reselection executes SFX `0x3445` |
| Hover row 1, row 2, then map | Local `0x3F8`: `1 → 2 → -1`; no integer-value/RNG change |
| RMB held for 70 ticks | Remains in forecast |
| RMB release | Returns to FIELD `0xC8 @ 0x5284` after 24 release ticks in this driver |
| Post-cancel save/load | Same integer globals restored; temporary save removed |

Exit `0x7968` maintains the authored remembered-action resource bank, then invalidates forecast layer range beginning `0x11170` with operand `0x82` and releases texture slots `0x2A` / `0x2B`. FIELD resumes its own timer/input owner. The return fixture explicitly records one newly materialized sparse zero cell, `0x6419E`, from this remembered-action cleanup. All integer **values** agree before/after under the VM's proven unwritten-read-as-zero semantics; key presence is not claimed unchanged. No nonzero global value changes, costs or RNG draws occur during this tested sequence. RNG stays `2888055511`, draw count `5158`.

This covers reselection of the already active ordinary action and rejection of this unavailable action. It does not prove selecting another skill, another target, controller navigation, tutorial-forbidden cancellation, or every item/SP/FS cost predicate. Those remain branch-family tests as their routes become available. No physical timing, audible SFX or whole-game save compatibility claim follows from logical-tick tests.

## Forecast field provenance

Original SELACT preparation/presentation reads the current participant indices `global[0xF29C8]=10` and `global[0xF29C9]=1`. Level is read from `0x53CDE + participant`; current HP from `0x545DA + participant*3 + 0`. The numeric forecast is drawn from prepared banks, not host formulas:

| Display | Left / right | Authored source |
| --- | --- | --- |
| Level | 3 / 1 | `0x53CDE + 10`, `0x53CDE + 1` |
| HP | 12 / 18 | `0x545DA + 10*3`, `0x545DA + 1*3` |
| Hit | 95 / 100 | globals `0xF29D2`, `0xF29D3` |
| Atk | 8 / 9 | signed globals `0xF29CC`, `0xF29CD`, absolute-value presentation |
| Def | 3 / 7 | globals `0xF29CE`, `0xF29CF` |
| Spd | 2 / 7 | globals `0xF29D0`, `0xF29D1` |

This joins script producers to the visible C1a numbers. It does not independently prove effective-stat arithmetic against native memory; C2 must audit equipment, support, terrain, hidden-information and branch effects beside these prepared values. Preserve script-authored `---`/`--` and unknown-information predicates; do not replace them with invented numbers.

## Game-owned visual proof

- Forecast PNG remains exactly the C1a hash `226D14010968C1DFE44A2E6DE391CB32447F3C757DB835B198730DB501443E4E`; reused prior observation rather than reopening it.
- Cancel PNG hash `0B0C93EF5F01CCA1B2750FD2B3773BDD879C399C6488F6756D9B448DAF966430`. Inspected once after process/result/hash completion: forecast panels and Engage retired; FIELD map/unit/highlight/Standby/HUD remain.
- Both are logical 1024×576 compositor images, directly from Unity-owned textures. No desktop input/capture.
- FIELD clock/save and cached/full composition checks still pass. Existing quicksave/backup retain `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2` / `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C`.

## Remaining presentation dependency: absent gameplay font defaults

Both numeric probe and actual player report **18 retained, nonempty forecast text commands, all with empty font face**. Player `global-string[0x27A]` is absent/empty. This explains missing names/action text: `Sys4GlyphRasterizer.Draw` rejects an empty face. It is not an intentional hidden-information condition and is not evidence that catalog strings are missing.

`GameSession.StartNewGame` runs INIT/INIT2 and transfers their data globals. Its configuration-state branch transfers engine preferences but does not apply `_configurationGlobals`. In contrast, the CONFIG entry path already runs INITCONFIG → INITCONFIG2 → CHECKCONFIG and applies preference-backed globals. Room also applies `_configurationGlobals`. These ownership differences need correction through an evidence-backed bootstrap/persistence contract, not a renderer font substitution.

Read-only, isolated execution of the effective patched INITCONFIG completes and produces game font `ＭＳゴシック` in global string `0x27A`. Source SHA-256 `74FB09712622B2D267F3491258F2B7313E490D5E916A2667D3FE36396F1E08AC`. That VM is research-only; its defaults were **not** applied to the loaded game. Remaining work must distinguish authored first-run defaults, user-selected fonts/config globals, normalization and checkpoint replay state. Do not inject an arbitrary font, import installed native saves, or bypass failed checkpoint validation.

**Next actionable step:** C1c — recover and restore authored gameplay font/config initialization and preference transfer while preserving v1/v2 workspace replay. Deliver readable forecast name/action captures and regression evidence; full C1 presentation closure waits on this fix. **Agent test:** default/custom font ownership, unchanged quicksave/backup load, forecast/cancel numeric/RNG/save checks and game-owned captures. **User test — optional now:** current rebuilt player → Load Data → known leftward action → hover/click action rows → RMB; disabled choice stays rejected, ordinary choice stays in forecast, RMB returns to map. Avoid Engage. After C1c changes visible text, original font/name/action comparison becomes **must**.
