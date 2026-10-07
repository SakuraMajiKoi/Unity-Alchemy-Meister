# C1a forecast arithmetic — 2026-10-01

## Implemented contract

`Sys4Vm.TryIntegerAbsolute` implements only `0x191`, from the SYS4433 `0x00427B60` contract reviewed in [CombatBoundaryEvidence.md](CombatBoundaryEvidence.md). It sets progress 5, reads operand 2 before writing operand 1 through existing integer/address services, and preserves native signed 32-bit wrapping negation. `INT_MIN` stays unchanged; `Math.Abs(int)` is unsuitable because it throws there. No RNG or presentation logic is introduced by this arithmetic handler.

Headless proof links production VM source. Forty-six cases cover explicit zero/positive/negative/maximum/minimum vectors through literal, global/local integer and pointer sources; direct/pointer same-cell destinations; a pointer indexed into the local bank; progress and RNG preservation; and invalid source-pointer failure without destination mutation. This proves supported integer/address contracts, not unspecified float/string operand behavior.

## Authentic route

```powershell
dotnet run --project Tools/Probes/CombatBoundaryProbe -- . Tools/Artifacts/CombatC1a/Probe --advance
```

The same current quicksave/cursor/down-release sequence now crosses the previous `0x191 @ 0x3B48` stop. Its first authored result is local `0x402=9` from global `0xF29CD=9`. Three absolute-value calls execute; at driver frame 613, SELACT reaches **`0xC8 @ 0x58C`, Waiting**. No unknown service was skipped. RNG remains `2888055511`, count `5158`, matching checkpoint entry. This is a script input wait, not battle entry, forecast-value parity, or cancellation proof.

Two fresh replay sessions produce the same recorded integer fixture, SHA-256 `AFE39E6F5F95283DB07AA4E3A997F9C498B0E09BA2CCF70A2F571F979C844CBD`. Each session's forecast save/load roundtrip restores the same script/offset, RNG and integer global state. Temporary uniquely named saves are removed. Existing quicksave and backup retain C0 hashes. All 732 corpus-source hashes verify.

Artifacts: `Tools/Artifacts/CombatC1a/Probe/result.txt`, `forecast-state.json`, source/call/opcode inventories. The headless font-catalog substitution and integer-fixture limits remain as documented in C0; this is not complete native-state comparison.

## Built-player proof

`RunWorkspacePathProbe` accepts `--combat-forecast-probe` beside the existing `--workspace-path-probe`. It stops at the first input wait after authored absolute calls, requires the three-call SELACT `0x58C` boundary, and writes the logical 1024×576 image directly from `Sys4RenderPreview.Compose`. Capture includes authored game layers only, not desktop pixels or host diagnostics. It also retains FIELD clock/save and cached/full-composition checks.

Built successfully with exact project Unity `6000.5.8f1`; `Tools/Artifacts/CombatC1a/build.log` records editor exit 0. Updated `Assembly-CSharp.dll` SHA-256 is `B606B653E54642E378A89950DFE374A61D98822080B144B2E935B78885AD6FBD`. Targeted player proof PASS in `Tools/Artifacts/CombatC1a/Player/result.txt` and matching `player.log`: three absolute calls, SELACT `0xC8 @ 0x58C` Waiting, FIELD clock/save roundtrip PASS, and four cached/full image hashes unchanged from C0.

Game-owned capture `Player/forecast.png` SHA-256 `226D14010968C1DFE44A2E6DE391CB32447F3C757DB835B198730DB501443E4E`, 1024×576. Inspected once after process completion and hash validation. It now visibly contains both sides' numeric fields: LV 3/1, HP 12/18, Hit 95/100, Atk 8/9, Def 3/7, Spd 2/7. This is a rendered observation, not original-value parity. The action panel still needs resource/text/hidden-information review. Quicksave remains `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2`; backup remains `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C`.

## Remaining C1 review

Next inspect authored forecast publication and wait/input callback ownership, target/action changes, cancellation, prepared-field values and hidden-information predicates. Compare original forecast before treating blank/question-mark regions as errors. Avoid Engage until C2/C3 resolution and return dependencies are proven. Confirmed `0x216` surface ownership, mounted initialization, movie/voice services and reward/growth dependencies remain separate planned work.

**Next actionable step:** C1b — review forecast fields and cancellation from the new SELACT wait; produce numeric state/RNG/cost comparisons and targeted forecast/cancel captures. **Agent test:** unchanged checkpoint reaches the wait, target/action/cancel tests preserve proven state, save continuation passes. **User test — must before deeper combat:** launch the rebuilt player, Load Data, repeat the known leftward action, compare forecast with the original, then right-click back to the map. Record whether panels/values and return behavior match; do not press Engage.
