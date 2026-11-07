# Opcode707 shared-build execution audit

**11 bounded guarded routes passed; one automatic combat-input attempt failed** on **CodexOpcode707C**, assembly `302bcfe93f493a324daf4d9779dfd79ae703921f4417b8c909dc1f6511d2ccb5`. The failed Arena attempt reached the highest-level roster and Field, then timed out before BTL. It is retained and excluded from successful coverage counts. Arena entry/Mission/controllable Field passed separately; autonomous combat remains open. At least **221/437 registered opcode IDs** executed in the successful routes; **216** were not observed. Managed dispatch recorded **3,914,292 successful instructions**, no returned unsupported/invalid dispatch in those successful routes; the unchanged native integer kernel executed **65,006,775 instructions**.

These are execution observations, not a claim that those opcodes are flawless. Complete reviewed native contracts remain **68/437**. The retained corpus uses269 IDs, omits168 constructor registrations;117 catalog-only IDs are separate. Historical219 source-reference candidates are not a fresh implementation-completion count. All437 rows, including unknown/unobserved, are in `Tools/Artifacts/Opcode707/opcode-coverage.csv`.

The observed221 IDs are all in the retained corpus-used set: **221/269**, leaving **48 retained corpus-used IDs unobserved**, plus168 constructor registrations unused in that retained corpus. Unobserved does not mean unimplemented. The full frequency-sorted frontier is `Tools/Artifacts/Opcode707/retained-corpus-frontier.json`; the highest-frequency unobserved ID is1D5 (already native-contract-verified). A fresh full installed-corpus census was not performed.

The native kernel stayed enabled in every route. Its internal per-op distribution is unavailable; only actual first-op entries supply unique-ID lower bounds. No missing internal counts were estimated. Canonical owners only; no operand, scene text, image or voice content in counters. Snapshots at successive handoffs are cumulative per process: the last snapshot is used once, never double counted.

| Route | Observed registered ID lower bound | Native integer instructions | Result |
|---|---:|---:|---|
| Church | 202 | 21355734 | PASS |
| VN | 208 | 20082086 | PASS |
| Map | 174 | 1081922 | PASS |
| ArenaEntry | 186 | 1979031 | PASS |
| Title | 76 | 95869 | PASS |
| Extra | 129 | 104862 | PASS |
| Gallery | 117 | 263186 | PASS |
| Replay | 169 | 275963 | PASS |
| Music | 113 | 194617 | PASS |
| Appendix | 149 | 95869 | PASS |
| Entry | 187 | 19477636 | PASS |

Church reproduction failed on first Shop image17480 after the full initial outfit and introduction. Corrected preparation follows reachability from Town, including Map/Shop/Arena/Workshop resources and existing purchase feedback. Optional protected children remain excluded before resolution and actual calls remain guarded; no opcode/gameplay state was bypassed. The corrected low-funds route proved two Shop visits/returns with funds6390 unchanged. Exact source/profile identities and counters are pinned in `coverage-summary.json`.

Source review also flags legacy fallback branches for143/1F9 and unavailable-media-clock zero for2CA. Primary qualification matters: canonical143 has a native queue path, canonical1F9 uses the prepared fail-closed surface loader, and opcode counts do not identify those branch choices. These are review boundaries, not three demonstrated canonical no-ops. See `provisional-handlers-review.md` and `primary-provisional-review.json`; no missing semantics were guessed or patched.

Limits: different operand/state combinations, later progression, unvisited menus/optional dependencies and all unobserved IDs remain open. This batch does not close native semantic/pixel/audio fidelity, original save/load compatibility, loading2s, hard33ms or C3. Save/Load/performance implementation stays after this audit and the reported Church correction. All failures and complete >16.67ms rows are retained separately.
