# Original first-battle recordings — 2026-10-03

User supplied two original-engine recordings. These fulfill the previous request for ordinary battle entry, presentation and return evidence. Outcomes can differ from the Unity checkpoint because difficulty and RNG differ; do not overwrite the deterministic C2 oracle with recorded damage or HP.

## Immutable identities

| Recording under Doc | User-confirmed setting | SHA-256 | Duration |
| --- | --- | --- | --- |
| 神採りアルケミーマイスター 2026-10-03 15-25-26.mp4 | Combat animations enabled; includes item drop and dialogue | EC9DD2416A7E4D076D637EAB0C621260DDEFB8D86720C86CD480F3C427C9781D | 28.595534 s |
| 神採りアルケミーマイスター 2026-10-03 15-23-54.mp4 | Combat animations disabled | 7E9FDB83C00301F18E1A8BADF654078A907686E5F4EB5A4272E70EE12B4FAC6C | 29.389200 s |

Both containers report H.264, 1920×1080, 60000/1001 fps, AAC 48000 Hz stereo. These describe recording capture, not native simulation or MPEG cadence. The game occupies only part of the recording; capture dimensions must not become runtime resolution constants.

Read-only extraction: `Tools/Automation/Review-CombatReference.py`. Evidence under `Tools/Artifacts/CombatC3Reference/Metadata`, `FirstFrames`, `Coarse`; source hashes checked before/after. Lower dialogue area blackened before inspection. No OCR, audio audition or original-game execution. Coarse samples cannot establish exact onset, frame drops or graph clock policy.

## Observed presentation sequence

Samples are recording-relative times, at two-second spacing; they are not event durations.

- Animations enabled: map at 2/4 s; complete forecast at 6 s; map action/weapon transition at 8 s; large combatants and damage presentation at 10/12 s; item-drop panel at 14 s; map restoration transition at 16 s.
- Animations disabled: map at 2/4 s; complete forecast at 6 s; compact VS cards with resources/order at 8 s; resolved cards at 10 s; restored map at 12 s; known tutorial portrait/dialogue presentation at 14/16 s. Dialogue body remains masked.
- Disabling combat animation selects a real compact authored presentation. It does not remove calculations, outcomes, authored presentation waits, rewards or dialogue.
- Visible outcomes differ from C2's checkpoint and are not treated as exact numeric oracle. Compare presentation/state sequencing separately from seed-specific numerical results.

## Source contract and implementation plan

Effective CONFIG1.BIN SHA-256 654E913DB1891A244283DC3F7B549177BC2DB9C107D90AA3178ABC688758DF38 sets global0x321D bit0 at0x17D4 and stores that preference at0x17E8. INITCONFIG defaults this bank to zero. BTL@0x3054 reads bit0 to choose its authored compact branch. Global0x1372DA is a separate debug/test selector; never substitute it for the graphics setting.

`CombatBoundaryProbe --compact-engage` executes the unchanged CONFIG1 setter/store in an explicitly isolated preference fragment and transfers only the captured preference bank into a disposable replay. Only the research fragment has a synthetic terminal. The actual BTL runs unchanged; no movie instruction is skipped and no production default/user save changes.

First recover compact BTL calculations, COMMITBTL/experience, reward input and cleanup/return independently of the full movie backend. Review every reached service and state writer. Then close animated movie/readiness/audio integration and exercise the same outcome owners. Compact-route success alone does not close C3 or authorize C4.

Full C3 gate remains an agent-tested exact Unity6000.5.8f1 build plus mandatory user comparison of actual entry, authored result/drop/dialogue handling and controllable instant FIELD return. Preserve replay saves, no duplicate costs/rewards and stale-owner cleanup. Native save compatibility and fullscreen/window sizing remain deferred.
