# Frame budget ledger

Generated from [FrameBudgetLedger.json](FrameBudgetLedger.json) by `Tools/Automation/Frame-Budget-Ledger.py render`; edit the JSON, not this file.

User decision 2026-10-14: active gameplay frames must stay below 33 ms (hard gate). Every active frame above the 16.67 ms (60 FPS) target is recorded here with where it happens, measurements, evidence, likely cause and likely solution. Edit this file, then run Tools/Automation/Frame-Budget-Ledger.py render; check maps a driver report's slowFrames to entries.

Target 16.67 ms; hard gate below 33.0 ms.

| ID | Status | Where | Worst ms | Samples |
|---|---|---|---|---|
| FB-001 | open | TITLE entry pass: first SE and BGM loads | 30.05 | 27 |
| FB-002 | open | LOGO modal movie single-pass spike | 27.36 | 19 |
| FB-003 | historical | Legacy route final FIELD return and tutorial redraw (historical) | 27.15 | 7 |
| FB-004 | open | Scenario-load boundary (SYSTEM4 0x13E0 preparation inside the pass) | 3149.44 | 70 |
| FB-005 | resolved | Scenario/FIELD frame composition (record matrix updates) | 44.50 | 2 |
| FB-006 | open | ENTERMAP map-entry pass | 30.74 | 13 |
| FB-007 | open | Scenario frames: audio refill or just-written texture uploads | 17.70 | 2 |
| FB-008 | resolved | BTL entry: battle movie preparation inside the entering pass (loading boundary) | 15295.30 | 2 |
| FB-009 | open | FIELD passes that present several frames (move/scroll and enemy-phase loops) | 54.99 | 201 |
| FB-010 | open | Scenario text-reveal frames (0x6E timed text) with large sprites | 52.43 | 49 |
| FB-011 | open | MES.BIN message box opening frame | 18.86 | 8 |
| FB-012 | open | Battle exchange start: no presented frame while two movie Runs are acknowledged | 186.00 | 2 |
| FB-013 | open | TITLE release pass with a sound-effect start | 23.27 | 1 |
| FB-014 | open | GAMESTART Start release pass with a sound-effect start | 19.84 | 1 |
| FB-015 | open | BTL intro active frame with sound-load stall | 86.61 | 2 |
| FB-016 | open | Active route 1.37second wall stall with global codec activity | 1372.59 | 1 |
| FB-017 | open | Opening wait publication above target | 28.53 | 5 |
| FB-018 | open | Shared bootstrap first complete Unity publication | 98.67 | 3 |
| FB-019 | open | Shared bootstrap SC0000 recurring BGM start intervals143–146ms | 146.12 | 3 |
| FB-020 | open | Shared bootstrap GAMESTART cross-fade interval above target | 18.16 | 1 |
| FB-021 | open | Guarded FirstBattle actual Unity view publication updates | 84.87 | 3 |
| FB-022 | open | Actual player frontend first complete canonical native LOGO publication | 90.92 | 1 |
| FB-023 | open | Actual FirstBattle-profile frontend first LOGO complete publication | 99.96 | 2 |
| FB-024 | open | Actual selected frontend safeTITLE route attempts | 92.16 | 30 |
| FB-025 | open | Actual composed firstbattle frontend588 | 16552.97 | 741 |
| FB-026 | open | Focused native LOGO observer failure590 raw body | 90.91 | 6 |
| FB-027 | open | Recurring dynamic scenario boundary VM stall at11543@107724 | 1647.63 | 4 |
| FB-028 | open | Battle-entry VM stall terminating at BTL graphics-wait boundary | 16552.97 | 2 |
| FB-029 | open | .NET native bootstrap first LOGO step and presentation component | 65.84 | 2 |
| FB-030 | open | Canonical first FIELD to Party entry623 frontier | 412.83 | 76 |
| FB-031 | open | Canonical first FIELD to Party entry623 frontier | 276.09 | 46 |
| FB-032 | open | Canonical first FIELD to Party entry623 frontier | 276.86 | 42 |
| FB-033 | open | Canonical first FIELD to Party entry623 frontier | 423.13 | 73 |
| FB-034 | open | Canonical Party actual-draw observation627 | 268.71 | 80 |
| FB-035 | open | Canonical Party actual-draw publication628 | 270.12 | 46 |

## FB-001: TITLE entry pass: first SE and BGM loads (open)

**Where:** Unity canonical session driver, phase 4 (one pass: OP cleanup, root INIT, TITLE prefix to the authored 0x21C fade wait at offset 9936; 63 instructions). Once per session.

**Likely cause:** First-execution cost of the session's first sound loads inside the one immediate pass that native also runs immediately. Per-instruction attribution (Title535Q): 0xB4 first SE load 8.8 ms (protocol load 4.7 ms, of which DirectSound secondary buffer creation 1.2 ms and WAV initialize 1.3 ms; about 3.9 ms first-execution SE path) and 0xB9 first BGM 6.2 ms (load 1.9, start 2.5, PCM conversion 1.2). Falsified: codec transport latency, first-call JIT via PrepareMethod, GC during the pass; Debug code generation inconclusive.

**Likely solution:** Extend 535 eligible preparation to the TITLE script's literal 0xB4 SE operand: resolve and decode the WAV and create the DirectSound secondary buffer off-frame, adopt on exact identity match (fail closed to the live path otherwise). Pre-run the BGM start/conversion path once on a dry owner. Expected result: entry pass near 3-5 ms.

Registered failures: `442a1e06`, `163954a9`, `02e91b1e`, `a09065fc`, `98f9318a`, `f8911592`, `b9c1f83f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionTitle535S | 18.369 | published 535 run |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionTitle535R | 17.776 |  |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart536A | 20.572 | pass 793, vm 18.01 ms, frame 2.55 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart536B | 19.877 | pass 797, vm 18.28 ms, frame 1.60 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart536C | 22.801 | pass 791, vm 21.04 ms, frame 1.75 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionTitle536 | 18.403 | pass 787, vm 16.79 ms, frame 1.61 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart536D | 17.565 | pass 791, vm 16.18 ms, frame 1.38 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionTitle536B | 17.594 | pass 794, vm 16.17 ms, frame 1.42 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart536E | 17.448 | pass 779, vm 16.12 ms, frame 1.33 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537L | 17.383 | pass 793, vm 17.11 ms, frame 0.27 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537 | 21.346 | pass 792, vm 21.05 ms, frame 0.29 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart537 | 18.427 | pass 792, vm 18.13 ms, frame 0.29 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionTitle537 | 19.258 | pass 792, vm 19.02 ms, frame 0.24 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 17.914 | pass 791, vm 17.64 ms, frame 0.27 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionTitle538 | 30.053 | pass 773, vm 29.85 ms, frame 0.20 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart538 | 18.604 | pass 790, vm 18.41 ms, frame 0.19 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField538 | 17.607 | pass 792, vm 17.35 ms, frame 0.25 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 25.111 | pass 808, vm 24.74 ms, frame 0.36 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 17.371 | pass 782, vm 17.11 ms, frame 0.26 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 18.213 | pass 796, vm 18.01 ms, frame 0.20 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 17.766 | pass 832, vm 17.52 ms, frame 0.24 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 24.722 | pass 837, vm 24.45 ms, frame 0.27 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 20.394 | pass 857, vm 20.06 ms, frame 0.32 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 20.863 | pass 832, vm 20.66 ms, frame 0.20 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 20.341 | pass 832, vm 20.14 ms, frame 0.20 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityB | 18.170 | pass 834, vm 17.96 ms, frame 0.20 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 17.492 | pass 832, vm 17.04 ms, frame 0.45 ms, gen0 GCs 0 |

## FB-002: LOGO modal movie single-pass spike (open)

**Where:** Unity canonical session driver, phase 1 (LOGO modal movie 17458 playing; caller parked at 0x20F offset 792). One pass per run at a varying position (passes 8-252), about 1 run in 3.

**Likely cause:** Leading hypothesis (CanonicalGameSessionHost.md, "isolated live-movie frame stalls"; not established): the main thread is descheduled for about one default Windows timer tick (15.6 ms) under CPU contention while the movie frame copy or publication runs; the attributed stalls sit in movie copy/publication (normally about 0.2 ms) and last 13.9-15.7 ms. Ruled out: bridge lock contention (frame bytes are read outside the lock). GC: none in the attributed probe samples; one Unity sample (Gamestart536C pass 430, 18.4 ms) coincided with a gen-0 collection.

**Likely solution:** First confirm descheduling: record per-frame main-thread CPU time (GetThreadTimes) next to wall time; a wall-minus-CPU gap of about 15 ms proves it. If confirmed, keep owned background work (codec worker starts, prepared-stream recording, asset-import workers) from overlapping modal movie playback, or run it at below-normal priority; if GC-related, avoid per-frame allocation in the movie publication path. Native picture cadence and draw decisions stay unchanged.

Registered failures: `0bf563be`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionTitle535R | 25.691 |  |
| registry | 27.360 | pass252, vm 26.41 ms |
| registry | 25.310 | pass218, render 19.14 ms |
| registry | 24.920 | pass250, movie publish 20.50 ms |
| registry | 23.290 | pass123, movie publish 14.8 ms |
| registry | 22.030 | pass8, vm 20.43 ms |
| registry | 17.560 | pass117, render 16.34 ms |
| registry | 16.920 | pass196, movie copy 9.6 ms, publish 5.0 ms |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionGamestart536C | 18.444 | pass 430, vm 17.55 ms, frame 0.90 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537 | 26.721 | pass 750, vm 26.70 ms, frame 0.02 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 16.671 | pass 335, vm 15.91 ms, frame 0.57 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 18.056 | pass 593, vm 18.04 ms, frame 0.02 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexCanonicalFrontend557C | 19.341 | pass 784, vm 0.80 ms, frame 18.54 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexCatalogInput560B | 21.010 | pass 413, vm 0.72 ms, frame 20.29 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexCatalogInput560B | 18.608 | pass 503, vm 2.32 ms, frame 16.29 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexCatalogInput560B | 21.165 | pass 557, vm 2.25 ms, frame 18.92 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexCatalogInput560B | 19.307 | pass 747, vm 0.70 ms, frame 18.60 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexAtomicBudget562UnityLogo | 18.515 | pass 545, vm 0.81 ms, frame 17.70 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap563Unity | 17.835 | pass 717, vm 2.74 ms, frame 15.09 ms, gen0 GCs 1 |

## FB-003: Legacy route final FIELD return and tutorial redraw (historical) (historical)

**Where:** Legacy GameSession route (C3 gameplay budget gate, Builds 90-110): final REWARD-to-FIELD return; tutorial SC4500 redraw (Build 90).

**Likely cause:** Final composition and interop cost on the legacy path (CombatC3Timing Build108/110 note). Not re-measured on the canonical native path, which supersedes it.

**Likely solution:** Re-measure when the canonical Unity driver reaches the FIELD return; ledger it there as a new entry if it recurs. No work on the superseded legacy path.

| Run | ms | Note |
|---|---|---|
| Build97 | 27.150 |  |
| Build97 | 25.332 |  |
| Build108 | 22.541 |  |
| Build108 | 21.780 |  |
| Build110 | 20.096 |  |
| Build110 | 17.192 |  |
| Build90 | 21.329 | tutorial SC4500 redraw |

## FB-004: Scenario-load boundary (SYSTEM4 0x13E0 preparation inside the pass) (open)

**Where:** The pass that reaches SYSTEM4 0x13E0 (loader 0040E6B0 parses the scheduled event scenario synchronously, as native does). The port then also prepares the scenario closure, text packets at the reachable font nodes, string banks and picture-routine images inside that pass.

**Likely cause:** Port-owned preparation work at the load call: native only parses the script there, while the port rasterizes text packets and decodes images for the whole scenario before the first instruction runs. Probe evidence: SC2000 897 ms, SC2500 35 ms (native-scenario506-preparation-timing.json). Treated as an isolated loading boundary under the workspace policy (measured, ledgered, not hard-gated).

**Likely solution:** Prepare the next scheduled scenario ahead of its load: the scenario id is a literal SCINIT event-table entry known before the call, so its closure, text and images can be prepared in the background (as 535 does for the TITLE music) and adopted at 0x13E0 on exact identity, falling back to the synchronous path otherwise. Then only the native parse remains in the pass.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/NativeSelect523With536Binary | 896.761 | probe, SC2000.BIN |
| Tools/Artifacts/CombatC3Animated/NativeSelect523With536Binary | 34.834 | probe, SC2500.BIN |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537L | 1472.895 | pass 14128, vm 1467.36 ms, frame 5.48 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537 | 1519.273 | pass 14137, vm 1513.92 ms, frame 5.35 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 1470.739 | pass 14126, vm 1466.87 ms, frame 3.87 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 75.718 | pass 15835, vm 71.91 ms, frame 3.80 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 409.717 | pass 17659, vm 406.12 ms, frame 3.59 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 206.047 | pass 18396, vm 202.19 ms, frame 3.85 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 423.893 | pass 21456, vm 419.15 ms, frame 4.74 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 152.392 | pass 26222, vm 148.52 ms, frame 3.87 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField538 | 1663.530 | pass 14144, vm 1659.81 ms, frame 3.71 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 1577.708 | pass 14196, vm 1573.23 ms, frame 4.47 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 72.659 | pass 15908, vm 69.51 ms, frame 3.14 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 428.881 | pass 17741, vm 425.50 ms, frame 3.38 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 192.206 | pass 18482, vm 188.71 ms, frame 3.49 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 457.560 | pass 21550, vm 454.02 ms, frame 3.53 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 19.654 | pass 25672, vm 15.13 ms, frame 35.50 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 188.120 | pass 26013, vm 184.29 ms, frame 3.83 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 1506.447 | pass 14165, vm 1503.00 ms, frame 3.44 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 112.845 | pass 15875, vm 108.48 ms, frame 4.36 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 407.864 | pass 17707, vm 403.96 ms, frame 3.90 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 167.905 | pass 18446, vm 164.31 ms, frame 3.59 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 436.950 | pass 21510, vm 433.43 ms, frame 3.51 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 199.334 | pass 26039, vm 195.41 ms, frame 3.92 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 1484.223 | pass 14329, vm 1480.90 ms, frame 3.32 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 73.817 | pass 16049, vm 70.35 ms, frame 3.46 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 398.837 | pass 17907, vm 395.72 ms, frame 3.12 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 170.341 | pass 18668, vm 166.13 ms, frame 4.21 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 415.498 | pass 21791, vm 411.66 ms, frame 3.83 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 173.242 | pass 26375, vm 169.07 ms, frame 4.17 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 1521.516 | pass 14324, vm 1517.89 ms, frame 3.63 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 71.207 | pass 16044, vm 67.84 ms, frame 3.37 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 403.995 | pass 17906, vm 400.46 ms, frame 3.53 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 177.666 | pass 18664, vm 174.23 ms, frame 3.43 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 423.772 | pass 21782, vm 420.01 ms, frame 3.76 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 29.983 | pass 25929, vm 25.31 ms, frame 18.26 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 196.851 | pass 26620, vm 193.09 ms, frame 3.76 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 3066.410 | pass 14319, vm 3063.07 ms, frame 3.34 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 74.418 | pass 16035, vm 71.10 ms, frame 3.31 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 433.223 | pass 17892, vm 429.91 ms, frame 3.31 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 257.224 | pass 18656, vm 253.25 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 517.802 | pass 21789, vm 514.23 ms, frame 3.57 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 19.588 | pass 25930, vm 15.02 ms, frame 17.26 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 194.621 | pass 26615, vm 190.94 ms, frame 3.67 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 1791.704 | pass 14388, vm 1788.27 ms, frame 3.43 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 81.670 | pass 16107, vm 78.46 ms, frame 3.20 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 434.152 | pass 17966, vm 430.78 ms, frame 3.37 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 271.271 | pass 18734, vm 267.78 ms, frame 3.49 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 511.109 | pass 21882, vm 507.10 ms, frame 4.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 640.581 | pass 26030, vm 635.56 ms, frame 19.28 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 186.632 | pass 26465, vm 182.97 ms, frame 3.66 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 3149.436 | pass 14367, vm 3145.98 ms, frame 3.45 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 75.008 | pass 16088, vm 71.58 ms, frame 3.43 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 420.274 | pass 17951, vm 416.87 ms, frame 3.40 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 255.827 | pass 18718, vm 252.22 ms, frame 3.61 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 481.701 | pass 21868, vm 478.24 ms, frame 3.46 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 197.646 | pass 26462, vm 194.11 ms, frame 3.53 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 1494.623 | pass 14364, vm 1491.00 ms, frame 3.62 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 84.949 | pass 16081, vm 81.53 ms, frame 3.42 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 479.618 | pass 17923, vm 476.28 ms, frame 3.33 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 175.240 | pass 18688, vm 171.48 ms, frame 3.75 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 438.465 | pass 21818, vm 434.17 ms, frame 4.29 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 227.822 | pass 26277, vm 224.07 ms, frame 3.75 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 1611.830 | pass 14341, vm 1608.41 ms, frame 3.41 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 87.556 | pass 16071, vm 84.35 ms, frame 3.20 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 459.539 | pass 17925, vm 456.21 ms, frame 3.33 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 365.536 | pass 18700, vm 361.86 ms, frame 3.67 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 513.927 | pass 21857, vm 510.07 ms, frame 3.85 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 640.821 | pass 25970, vm 635.34 ms, frame 5.47 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 226.808 | pass 26599, vm 223.15 ms, frame 3.66 ms, gen0 GCs 0 |

## FB-005: Scenario/FIELD frame composition (record matrix updates) (resolved)

**Where:** Range pass record draws in SC2000, FIELD and AIM frames (700-760 records per frame).

**Likely cause:** Measured (537F): the per-record composition matrix update cost 12-13 ms per SC2000 frame (about 17 us per record: five 4x4 single-precision products through non-inlined, domain-checked rounding helpers); sprite submit about 10 ms.

**Likely solution:** Done (537): content-addressed cache of the non-ambient composition (anchor + 48 prepared words -> matrix), bit-identical by construction and verified on every hit over the whole FIELD route (1,077,797 hits, Field537G). SC2000 frames dropped from 23-45 ms to below 16.67 ms.

Registered failures: `3f1f471df3b674d24307cbce`, `d46d1441c72f31630174279a`, `b38d7f7d8b3794b11720e2fb`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537C | 44.500 | before: SC2000 frame |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537F | 26.500 | before: SC2000 frame, composition 13.1 ms |

## FB-006: ENTERMAP map-entry pass (open)

**Where:** The ENTERMAP.BIN pass (script 17525) that builds the first map: 89,579 instructions to its wait at 0x6E0, including one in-pass 0x20C present of the new map (567 records).

**Likely cause:** Measured (537L): VM about 11 ms for the instructions and services, in-pass present about 13 ms (sprite submit 7-8 ms for 563 draws, composition 3 ms), frame 5.7 ms. Fixed on the way: first-use managed-pool texture uploads (preload, 537I) and a driver observer that disabled the native integer kernel (537L). 538: with sprite batching the pass measured 25.3-29.7 ms (538C/D). 539/540: the pass is the whole map initialization before ENTERMAP's 0x21C (89,579 instructions; ENTERMAP itself is about 60). Tap attribution with the integer kernel on (540C, 27.3 ms): record drawing 10.0 ms for 567 records (composition 3.1, sprite 4.9 of which coordinate transform 2.3 and native flush 1.8, matrix 1.4), then 0x20C present 6.2 incl. its records, 0x204 draw-string 2.4 (5 calls), 0x195 1.4 (2000 calls), 0x2DA 1.4, 0x132 1.2, 0x1CE 1.0, 0x222 0.9, 0x207 0.9, 0xB4 SE start 0.8, 0x22C 0.7 (each incl. the kernel instructions after it). Run-to-run spread on unchanged code 25.1-33.4 ms (539 regression run crossed the gate, failure 64f0795d).

**Likely solution:** 540 done: sprite coordinate transform reads its matrix once per call and reuses the hardware rcpss result for identical input bits (exact, 4096-case native oracle), transform 2.3 -> 1.5 ms, pass 24.5 ms in 540D. Next: composition cache key without hashing 51 words per record (record version stamp), cheaper Single domain checks in the transform, prepare the pass's SE (0xB4) like BGM, and glyph caching for 0x204.

Registered failures: `0390e2908e3cee5b3a75750a`, `70d8f7c144a99ad0794a21e2`, `0ea06b4e3ad28cec1624ef68`, `ecee1895953b07b3bcb1cd65`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537L | 30.619 | pass 14081, vm 24.92 ms, frame 5.70 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField537 | 30.743 | pass 14091, vm 24.65 ms, frame 6.09 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 25.353 | pass 14080, vm 20.95 ms, frame 4.40 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionField538 | 28.241 | pass 14098, vm 24.30 ms, frame 3.94 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 29.731 | pass 14151, vm 24.71 ms, frame 5.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 26.582 | pass 14118, vm 23.12 ms, frame 3.46 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 25.677 | pass 14279, vm 22.01 ms, frame 3.66 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 23.633 | pass 14274, vm 19.74 ms, frame 3.89 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 26.299 | pass 14269, vm 22.75 ms, frame 3.55 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 26.868 | pass 14338, vm 23.41 ms, frame 3.46 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 27.304 | pass 14317, vm 23.05 ms, frame 4.25 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 25.873 | pass 14314, vm 22.20 ms, frame 3.67 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 26.998 | pass 14291, vm 23.01 ms, frame 3.98 ms, gen0 GCs 0 |

## FB-007: Scenario frames: audio refill or just-written texture uploads (open)

**Where:** Single scenario passes (SC0000/SC2000) outside the map entry.

**Likely cause:** Two attributed kinds (537I): (a) a pass with no instructions but 22.7 ms VM time while 95 codec worker exchanges ran (a BGM refill decode overlapping or blocking the pass); (b) frames whose few draws cost about 260 us each right after their textures were written (glyph/text sources re-uploaded at first draw).

**Likely solution:** (a) Confirm whether the refill decode runs on the main thread or holds a lock the pass needs; move it fully to the sound event worker as native 48A570 does. (b) Preload a source right after its CPU write (same PreLoad warm-up, at write time instead of draw time).

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 17.695 | pass 1790, vm 17.48 ms, frame 0.21 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 17.455 | pass 14485, vm 0.38 ms, frame 17.07 ms, gen0 GCs 0 |

## FB-008: BTL entry: battle movie preparation inside the entering pass (loading boundary) (resolved)

**Where:** Phase 19, the pass whose BTL.BIN entry instruction runs the battle-entry preparation (Sys4CanonicalMovieStack.AttachBattleEntryPreparation): the 8 current-unit BTANINIT movie sources, one at a time, plus the battle BGM (G4FDC4) stream preparation.

**Likely cause:** Measured 538B-D: 13.8-15.3 s inside one pass, almost all of it the movie bridge helpers starting and decoding their first frames (probe 528: 120 ms to 2.06 s per source, 9.25 s total). Sources are prepared one at a time because 16 bridges together missed the 10 s first-frame deadline (528 Explore4).

**Likely solution:** Done (541): Sys4CanonicalMovieStack prepares battle movie sources through a bounded queue (3 sources in flight) and starts them speculatively from ObserveBattleCandidates (host, once per FIELD pass outside BTL; reads the CALCDMG-written globals only). BTL entry computes its own set, adopts the ready sources and waits for the rest as before. 541A: all 8 sources prepared ahead, entry wait 2 ms (was 13.8-15.3 s); the entry pass no longer exceeds 16.67 ms. Open: unused speculative pools are kept until session retirement (no per-source retirement API yet).

Registered failures: `9ccb2ffb2078bddc71c9ca39`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 15295.303 | pass 25555, vm 15290.33 ms, frame 4.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle541A | 2.000 | BTL entry movie wait after speculative preparation (8/8 prepared ahead) |

## FB-009: FIELD passes that present several frames (move/scroll and enemy-phase loops) (open)

**Where:** Phase 19, FIELD.BIN passes stopping at 0x21C@0x1C640/0x14DF0 (and 0x25@0x31890) during player moves and the enemy phase: 42k-79k instructions and 4-7 presents per pass, 1,100-1,974 record draws.

**Likely cause:** Measured 538C/D: 23-46 ms per pass, but the longest displayed frame inside a pass is 6.6-12.9 ms (every displayed frame below the 16.67 ms target). Per displayed frame the cost is the record dispatch (~15 us per record: composition 4 us, sprite submit, clip/matrix) for a full map redraw of about 280 records. Before batching (538B) each sprite packet cost about 8 us in a separate native call (device state-block capture/apply).

**Likely solution:** Done (538): consecutive same-state sprite packets are submitted as one native call (4.08M packets in 687k calls; probe 528 route equivalent incl. presented-frame hashes). Next: cheaper per-record dispatch (cache the composition key per record version instead of hashing 51 words; skip unchanged records' clip/matrix work), which would also lower the pass totals.

Registered failures: `9ccb2ffb2078bddc71c9ca39`, `d2648af634bfa4aa5800fdcd`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 19.446 | pass 15825, vm 19.44 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 41.137 | pass 17396, vm 36.98 ms, frame 4.16 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 22.907 | pass 17416, vm 18.85 ms, frame 4.05 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 44.460 | pass 17491, vm 39.89 ms, frame 4.56 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 24.703 | pass 17511, vm 20.88 ms, frame 3.82 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 38.233 | pass 18044, vm 34.26 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 27.236 | pass 18064, vm 22.91 ms, frame 4.32 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 37.944 | pass 18103, vm 33.61 ms, frame 4.33 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 28.278 | pass 18142, vm 24.30 ms, frame 3.98 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 19.921 | pass 18386, vm 19.91 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 39.480 | pass 19183, vm 35.11 ms, frame 4.36 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 23.804 | pass 19222, vm 19.32 ms, frame 4.48 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 45.688 | pass 19436, vm 41.35 ms, frame 4.33 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 22.863 | pass 19475, vm 18.76 ms, frame 4.10 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 41.777 | pass 20032, vm 37.50 ms, frame 4.27 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 28.488 | pass 20071, vm 24.06 ms, frame 4.43 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 38.598 | pass 20121, vm 34.53 ms, frame 4.07 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 25.146 | pass 20180, vm 20.68 ms, frame 4.46 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 40.330 | pass 27282, vm 35.99 ms, frame 4.33 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 23.035 | pass 27341, vm 18.63 ms, frame 4.40 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 40.476 | pass 17476, vm 36.35 ms, frame 4.12 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 22.034 | pass 17496, vm 17.36 ms, frame 4.67 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 40.892 | pass 17574, vm 36.90 ms, frame 3.99 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 24.079 | pass 17594, vm 20.61 ms, frame 3.46 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 37.074 | pass 18126, vm 32.89 ms, frame 4.18 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 24.207 | pass 18146, vm 20.62 ms, frame 3.58 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 36.042 | pass 18186, vm 32.14 ms, frame 3.90 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 26.118 | pass 18226, vm 21.33 ms, frame 4.79 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 16.691 | pass 18472, vm 16.69 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 35.700 | pass 19268, vm 31.73 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 21.923 | pass 19307, vm 17.95 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 41.140 | pass 19524, vm 37.23 ms, frame 3.91 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 30.109 | pass 19565, vm 25.33 ms, frame 4.78 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 37.945 | pass 20123, vm 33.86 ms, frame 4.08 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 27.364 | pass 20162, vm 23.22 ms, frame 4.14 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 35.430 | pass 20212, vm 31.55 ms, frame 3.88 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 21.588 | pass 20272, vm 17.50 ms, frame 4.09 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 39.066 | pass 27075, vm 35.12 ms, frame 3.94 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 21.655 | pass 27134, vm 17.95 ms, frame 3.70 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 42.617 | pass 17444, vm 38.19 ms, frame 4.42 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 21.164 | pass 17464, vm 17.17 ms, frame 3.99 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 43.747 | pass 17540, vm 39.38 ms, frame 4.37 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 25.195 | pass 17560, vm 21.47 ms, frame 3.72 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 36.931 | pass 18093, vm 33.30 ms, frame 3.62 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 27.210 | pass 18113, vm 23.41 ms, frame 3.80 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 36.197 | pass 18151, vm 31.89 ms, frame 4.30 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 24.338 | pass 18190, vm 20.60 ms, frame 3.74 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 18.665 | pass 18436, vm 18.66 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 36.362 | pass 19232, vm 32.51 ms, frame 3.85 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 23.148 | pass 19271, vm 19.09 ms, frame 4.06 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 40.812 | pass 19487, vm 37.16 ms, frame 3.65 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 22.199 | pass 19527, vm 18.49 ms, frame 3.71 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 38.703 | pass 20081, vm 35.06 ms, frame 3.64 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 28.163 | pass 20120, vm 24.20 ms, frame 3.96 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 36.293 | pass 20170, vm 32.34 ms, frame 3.95 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 22.325 | pass 20229, vm 18.55 ms, frame 3.77 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 39.726 | pass 27103, vm 35.81 ms, frame 3.91 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 20.989 | pass 27162, vm 16.95 ms, frame 4.04 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 42.093 | pass 17628, vm 38.27 ms, frame 3.82 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 21.550 | pass 17650, vm 17.55 ms, frame 4.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 41.777 | pass 17732, vm 38.17 ms, frame 3.61 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 23.936 | pass 17754, vm 20.05 ms, frame 3.88 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 38.065 | pass 18299, vm 34.36 ms, frame 3.70 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 24.939 | pass 18321, vm 20.76 ms, frame 4.17 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 36.306 | pass 18362, vm 32.62 ms, frame 3.68 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 25.046 | pass 18404, vm 21.16 ms, frame 3.88 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 35.764 | pass 19456, vm 31.73 ms, frame 4.03 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 20.948 | pass 19498, vm 17.03 ms, frame 3.92 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 39.384 | pass 19721, vm 35.60 ms, frame 3.78 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 21.640 | pass 19764, vm 17.56 ms, frame 4.08 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 37.269 | pass 20333, vm 33.30 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 24.898 | pass 20375, vm 20.86 ms, frame 4.03 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 36.886 | pass 20430, vm 33.19 ms, frame 3.69 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 21.872 | pass 20493, vm 17.75 ms, frame 4.12 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 40.059 | pass 27442, vm 36.32 ms, frame 3.74 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 20.996 | pass 27506, vm 16.61 ms, frame 4.38 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 16.681 | pass 16034, vm 16.68 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 38.547 | pass 17624, vm 34.45 ms, frame 4.09 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 21.192 | pass 17646, vm 17.62 ms, frame 3.56 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 38.406 | pass 17730, vm 34.68 ms, frame 3.72 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 25.312 | pass 17752, vm 21.71 ms, frame 3.60 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 36.383 | pass 18297, vm 32.73 ms, frame 3.65 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 24.629 | pass 18318, vm 21.01 ms, frame 3.62 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 34.359 | pass 18359, vm 30.81 ms, frame 3.54 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 24.744 | pass 18401, vm 21.08 ms, frame 3.66 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 17.036 | pass 18654, vm 17.02 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 36.044 | pass 19453, vm 31.63 ms, frame 4.41 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 20.980 | pass 19495, vm 16.91 ms, frame 4.07 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 39.614 | pass 19715, vm 35.88 ms, frame 3.73 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 21.817 | pass 19758, vm 17.43 ms, frame 4.38 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 37.678 | pass 20327, vm 33.64 ms, frame 4.04 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 25.774 | pass 20369, vm 22.00 ms, frame 3.77 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 36.276 | pass 20423, vm 31.90 ms, frame 4.37 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 21.488 | pass 20486, vm 17.73 ms, frame 3.76 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 39.599 | pass 27688, vm 35.56 ms, frame 4.03 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 20.712 | pass 27752, vm 17.04 ms, frame 3.67 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 43.790 | pass 17612, vm 39.86 ms, frame 3.92 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 22.425 | pass 17634, vm 18.25 ms, frame 4.17 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 38.644 | pass 17716, vm 35.00 ms, frame 3.64 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 27.069 | pass 17738, vm 22.91 ms, frame 4.16 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 37.763 | pass 18282, vm 33.90 ms, frame 3.86 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 27.224 | pass 18304, vm 23.47 ms, frame 3.75 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 34.385 | pass 18346, vm 30.39 ms, frame 3.99 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 24.388 | pass 18388, vm 20.75 ms, frame 3.64 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 19.868 | pass 18646, vm 19.86 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 36.853 | pass 19446, vm 32.64 ms, frame 4.21 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 23.337 | pass 19488, vm 19.08 ms, frame 4.25 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 40.156 | pass 19713, vm 36.33 ms, frame 3.83 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 21.448 | pass 19756, vm 17.56 ms, frame 3.88 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 38.348 | pass 20328, vm 34.26 ms, frame 4.09 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 24.320 | pass 20371, vm 20.56 ms, frame 3.76 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 35.176 | pass 20425, vm 31.19 ms, frame 3.99 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 21.383 | pass 20488, vm 17.47 ms, frame 3.91 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 37.461 | pass 27683, vm 33.31 ms, frame 4.14 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 21.286 | pass 27746, vm 17.22 ms, frame 4.07 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 43.152 | pass 17685, vm 39.30 ms, frame 3.85 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 24.075 | pass 17707, vm 20.09 ms, frame 3.98 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 40.666 | pass 17791, vm 36.97 ms, frame 3.69 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 25.774 | pass 17813, vm 21.69 ms, frame 4.08 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 39.110 | pass 18359, vm 35.51 ms, frame 3.60 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 26.916 | pass 18381, vm 23.20 ms, frame 3.71 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 19.195 | pass 18399, vm 14.71 ms, frame 4.48 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 38.710 | pass 18423, vm 34.98 ms, frame 3.73 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 25.304 | pass 18466, vm 21.74 ms, frame 3.56 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 17.042 | pass 18724, vm 17.04 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 35.613 | pass 19524, vm 31.80 ms, frame 3.81 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 22.807 | pass 19566, vm 17.86 ms, frame 4.95 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 43.827 | pass 19790, vm 40.20 ms, frame 3.62 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 22.260 | pass 19833, vm 18.02 ms, frame 4.24 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 17.611 | pass 19985, vm 7.95 ms, frame 9.65 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 37.851 | pass 20414, vm 33.73 ms, frame 4.12 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 26.732 | pass 20456, vm 22.65 ms, frame 4.08 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 36.175 | pass 20510, vm 32.20 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 23.876 | pass 20573, vm 19.38 ms, frame 4.49 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 40.162 | pass 27532, vm 35.85 ms, frame 4.31 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 21.608 | pass 27596, vm 17.82 ms, frame 3.78 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 40.317 | pass 17669, vm 36.62 ms, frame 3.69 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 22.401 | pass 17691, vm 18.76 ms, frame 3.64 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 42.918 | pass 17773, vm 39.18 ms, frame 3.74 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 24.652 | pass 17795, vm 21.07 ms, frame 3.58 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 45.421 | pass 18344, vm 41.10 ms, frame 4.32 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 24.800 | pass 18366, vm 21.07 ms, frame 3.73 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 34.459 | pass 18409, vm 30.69 ms, frame 3.76 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 24.921 | pass 18451, vm 21.15 ms, frame 3.76 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 17.655 | pass 18708, vm 17.65 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 38.499 | pass 19508, vm 34.58 ms, frame 3.91 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 22.485 | pass 19551, vm 18.11 ms, frame 4.37 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 44.176 | pass 19775, vm 40.31 ms, frame 3.86 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 22.635 | pass 19818, vm 18.73 ms, frame 3.91 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 38.466 | pass 20397, vm 34.60 ms, frame 3.86 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 26.866 | pass 20440, vm 23.17 ms, frame 3.69 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 35.747 | pass 20495, vm 31.54 ms, frame 4.21 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 19.828 | pass 20531, vm 0.05 ms, frame 19.77 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 19.095 | pass 20544, vm 0.06 ms, frame 19.03 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 22.924 | pass 20558, vm 18.84 ms, frame 4.08 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 37.667 | pass 27531, vm 33.47 ms, frame 4.19 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 21.534 | pass 27595, vm 17.55 ms, frame 3.98 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 39.550 | pass 17641, vm 35.21 ms, frame 4.34 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 21.961 | pass 17663, vm 18.17 ms, frame 3.78 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 41.507 | pass 17746, vm 37.38 ms, frame 4.13 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 24.930 | pass 17768, vm 21.03 ms, frame 3.90 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 38.255 | pass 18314, vm 34.07 ms, frame 4.18 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 26.516 | pass 18336, vm 22.12 ms, frame 4.39 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 35.479 | pass 18377, vm 31.55 ms, frame 3.93 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 24.851 | pass 18419, vm 21.24 ms, frame 3.61 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 16.903 | pass 18678, vm 16.90 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 40.926 | pass 19477, vm 36.52 ms, frame 4.40 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 22.771 | pass 19520, vm 18.87 ms, frame 3.89 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 40.887 | pass 19746, vm 37.14 ms, frame 3.74 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 22.227 | pass 19789, vm 17.93 ms, frame 4.29 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 39.148 | pass 20361, vm 35.06 ms, frame 4.08 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 25.168 | pass 20403, vm 20.78 ms, frame 4.38 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 39.686 | pass 20458, vm 35.58 ms, frame 4.10 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 21.020 | pass 20522, vm 17.25 ms, frame 3.77 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 16.951 | pass 20560, vm 12.26 ms, frame 4.69 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 36.841 | pass 27346, vm 33.04 ms, frame 3.80 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 22.208 | pass 27409, vm 18.41 ms, frame 3.79 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 20.383 | pass 16061, vm 20.37 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 41.551 | pass 17639, vm 37.37 ms, frame 4.18 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 21.477 | pass 17661, vm 17.50 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 39.431 | pass 17744, vm 35.49 ms, frame 3.94 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 24.755 | pass 17766, vm 21.06 ms, frame 3.69 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 38.103 | pass 18318, vm 33.59 ms, frame 4.51 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 25.487 | pass 18339, vm 21.87 ms, frame 3.62 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 36.704 | pass 18381, vm 32.51 ms, frame 4.19 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 24.800 | pass 18423, vm 21.12 ms, frame 3.68 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 20.412 | pass 18690, vm 20.41 ms, frame 0.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 46.098 | pass 19491, vm 42.25 ms, frame 3.84 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 17.235 | pass 19511, vm 0.13 ms, frame 17.11 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 32.761 | pass 19534, vm 28.79 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 37.243 | pass 19573, vm 33.40 ms, frame 3.84 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 54.993 | pass 19765, vm 51.20 ms, frame 3.79 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.512 | pass 19808, vm 27.51 ms, frame 4.00 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 20.877 | pass 19847, vm 17.25 ms, frame 3.62 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 17.913 | pass 19920, vm 13.43 ms, frame 4.48 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 36.865 | pass 20391, vm 32.74 ms, frame 4.12 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 24.820 | pass 20432, vm 20.77 ms, frame 4.05 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 36.372 | pass 20489, vm 32.16 ms, frame 4.21 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 22.253 | pass 20552, vm 18.21 ms, frame 4.04 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 44.181 | pass 27668, vm 39.28 ms, frame 4.90 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 22.491 | pass 27732, vm 18.15 ms, frame 4.34 ms, gen0 GCs 0 |

## FB-010: Scenario text-reveal frames (0x6E timed text) with large sprites (open)

**Where:** Phase 19 scenario passes with no instructions at a timed-text 0x6E wait (SC4000 0x3FE0/0x44E8, SC4500 0x30E4): one present, 250-338 records.

**Likely cause:** Measured 538D: 16.4-21.6 ms; the native sprite submit is 4.0-7.3 ms for about 52 calls (80-140 us per call, against about 10 us elsewhere), so the time is in the device: likely first draws of large, just-written scenario sources (texture upload at first use, as FB-007b) or fill rate of full-screen layers. 570C three D5 intervals include recorded timed-branch sleep requests33/25/26ms while historical sleepTicks counters are not connected to the shared timing host. Requested duration is not measured sleep wall time. Raw failed gates remain failed; correct telemetry needs separate evidence, never silent subtraction/acceptance.

**Likely solution:** Attribute with a GPU timestamp query per call; if it is first-use upload, PreLoad sources after their CPU write (FB-007b); if it is fill, nothing to remove (native draws the same layers).

Registered failures: `b967990128dc831b0c372eb9`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 21.608 | pass 22279, vm 0.06 ms, frame 21.55 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 21.439 | pass 22509, vm 0.05 ms, frame 21.39 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 16.973 | pass 22510, vm 0.11 ms, frame 16.86 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 17.562 | pass 26449, vm 0.11 ms, frame 17.45 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 26.006 | pass 16281, vm 22.74 ms, frame 3.26 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 16.954 | pass 17359, vm 12.80 ms, frame 3.93 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 25.335 | pass 17392, vm 21.64 ms, frame 3.67 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 22.608 | pass 17415, vm 19.05 ms, frame 3.56 ms, gen0 GCs 1 |
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 27.313 | pass 23783, vm 0.09 ms, frame 27.22 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 26.136 | pass 21633, vm 0.10 ms, frame 26.03 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 22.553 | pass 23613, vm 0.11 ms, frame 22.44 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff551C | 17.301 | pass 22251, vm 11.87 ms, frame 5.43 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 23.021 | pass 17325, vm 0.05 ms, frame 22.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 17.310 | pass 16356, vm 17.26 ms, frame 0.04 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 17.697 | pass 16374, vm 17.67 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 19.562 | pass 16416, vm 19.53 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 17.872 | pass 19239, vm 14.21 ms, frame 3.66 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 23.717 | pass 20268, vm 18.84 ms, frame 4.45 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 17.985 | pass 22145, vm 17.94 ms, frame 0.04 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 24.039 | pass 22205, vm 24.01 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 26.584 | pass 24051, vm 26.56 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 25.500 | pass 24112, vm 25.48 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 18.625 | pass 24141, vm 18.60 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 18.714 | pass 25699, vm 18.69 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 16.721 | pass 25701, vm 16.70 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 19.286 | pass 25739, vm 19.27 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 32.855 | pass 26092, vm 32.83 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 26.015 | pass 26200, vm 25.99 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 26.898 | pass 26313, vm 26.88 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 52.428 | pass 26438, vm 52.41 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.183 | pass 26439, vm 31.12 ms, frame 0.05 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 29.709 | pass 26440, vm 29.67 ms, frame 0.03 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.772 | pass 26441, vm 30.75 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.658 | pass 26442, vm 30.64 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.460 | pass 26443, vm 30.44 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.961 | pass 26444, vm 31.91 ms, frame 0.04 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 45.492 | pass 26445, vm 45.46 ms, frame 0.03 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.830 | pass 26446, vm 30.77 ms, frame 0.04 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.203 | pass 26447, vm 31.17 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.155 | pass 26448, vm 30.14 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.557 | pass 26449, vm 30.53 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.355 | pass 26450, vm 30.34 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.002 | pass 26451, vm 30.99 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.544 | pass 26452, vm 30.53 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.700 | pass 26453, vm 31.68 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 46.290 | pass 26454, vm 46.27 ms, frame 0.02 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.233 | pass 26455, vm 31.21 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 30.165 | pass 26456, vm 30.14 ms, frame 0.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 31.260 | pass 26457, vm 31.22 ms, frame 0.04 ms, gen0 GCs 0 |

## FB-011: MES.BIN message box opening frame (open)

**Where:** Phase 19, MES.BIN (script 13375) pass at 0x21C@0x13F0 that lays out the message box: 36k instructions, 2 presents, 515 glyph writes.

**Likely cause:** Measured 538D: 17.3 ms for the pass, longest displayed frame 12.4 ms (below the target); the pass cost is VM work and 515 glyph source writes.

**Likely solution:** None needed for the displayed frames; the pass total falls with cheaper glyph writes (batch glyph writes per source).

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattle538D | 17.284 | pass 18232, vm 13.00 ms, frame 4.28 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545D | 16.958 | pass 18318, vm 12.98 ms, frame 3.97 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff545H | 18.265 | pass 18282, vm 13.80 ms, frame 4.45 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff546C | 16.818 | pass 18499, vm 12.83 ms, frame 3.99 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleSound549C | 16.752 | pass 18484, vm 11.68 ms, frame 5.06 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff550C | 17.967 | pass 18563, vm 13.18 ms, frame 4.79 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 18.861 | pass 18515, vm 14.85 ms, frame 4.01 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 16.954 | pass 18522, vm 12.44 ms, frame 4.51 ms, gen0 GCs 0 |

## FB-012: Battle exchange start: no presented frame while two movie Runs are acknowledged (open)

**Where:** Phase 19, BTL.BIN at each exchange start (0xD5 wait at 0xF288 entered): the setup pass (about 32k instructions, 0x236 Runs of the zero-delay movie sources) followed by 22-25 blocked host passes waiting for the helper acknowledgments (movie-host-work); no pass presents in between.

**Likely cause:** Measured 539F (presentation capture): 155-186 ms between presented frames at the first and third exchange starts; movie_timing run_worker_ms 29-50 ms per Run, two zero-delay Runs per exchange acknowledged one after the other, plus the setup pass. Native Run also blocks its host before the next pass, but the native recording shows no frame step above about 33 ms there, so the port cost is the helper round trip (IPC plus DirectShow Run on the prepared graph). Not counted by the per-pass hard gate (blocked host passes present nothing and are not frames). 541 read-only review: the runtime bridge and the graph worker are event-driven (condition variables, no Sleep(1) polling at runtime); run_worker_ms is measured inside the helper from request pop to reply publish and covers IMediaControl::Run on the graph thread plus the reply's GetCurrent/GetStop/GetRate. Native also calls Run synchronously on its own graph, so part of this cost may be native-equivalent; the reply protocol does not yet carry runMs separately. 2026-10-15 C020 source review (Doc/AgentCoordination/codex-c020-movie-ack-source-review-20261015.md) distinguishes current canonical command13 from legacy command3: canonical native-wait Start selects RunNativeAsync/13, whose worker path deliberately skips those three post-command queries. Helper172 worker/queue/runtime-bridge source identities match. Run/mute remain measured internally but not transported separately; actual current acknowledgement split remains unknown. Do not attribute command13 cost to the skipped queries.

**Likely solution:** First split the measurement: send the worker's runMs (already measured in MovieControlReply) and the post-query times through the KMB4 reply, then compare with the native frame step at exchange starts (the reference shows no step above about 33 ms). If Run itself dominates, look at the graph clock/audio renderer start; if the queries do, drop the diagnostic ones the native 0x236 sequence does not make.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityBattleCapture539F | 155.000 | first exchange start: present-to-present interval (setup pass + 22 blocked passes) |
| Tools/Artifacts/CombatC3Animated/UnityBattleCapture539F | 186.000 | third exchange start: present-to-present interval (setup pass + 24 blocked passes) |

## FB-013: TITLE release pass with a sound-effect start (open)

**Where:** Phase 10, TITLE (script 17738) release pass stopping at 0x25@0xAC8 (1,093 instructions, 3 presents): label_327 -> GAMESTART prologue -> cross-fade start, with the selection SE start.

**Likely cause:** Measured 543C (first and only occurrence in eight runs on unchanged code): the pass starts a sound effect through the shared Sound owner: resolve 2.5 ms (the SE bytes read from disk inside the frame), load 3.3 ms, start 2.4 ms, DirectSound buffer preparation 2.2 ms; GC 0. Earlier runs found the bytes in the OS file cache. Pass 23.3 ms, longest displayed frame 16.5 ms.

**Likely solution:** 543: literal 0xB4 sound-effect operands of TITLE, the script closure, SC0000 and the route scenarios are read at setup and served from the PCM catalog (RetainResource), removing the disk read. Remaining: per-start load/start/buffer preparation (2-5 ms), a candidate for prepared SE channel buffers.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattleCancel543C | 23.274 | pass; displayed 16.457 ms |

## FB-014: GAMESTART Start release pass with a sound-effect start (open)

**Where:** Phase 15, GAMESTART Start release pass stopping at 0x24@0x67AC (47 instructions, 1 present): Start item release, SE start, white fade begin.

**Likely cause:** Measured 543C (first and only occurrence in eight runs on unchanged code): the pass starts a sound effect through the shared Sound owner: resolve 7.1 ms (the SE bytes read from disk inside the frame), load 4.9 ms, start 4.4 ms, DirectSound buffer preparation 4.0 ms; GC 0. Earlier runs found the bytes in the OS file cache. Pass 19.8 ms, longest displayed frame 19.0 ms.

**Likely solution:** 543: literal 0xB4 sound-effect operands of TITLE, the script closure, SC0000 and the route scenarios are read at setup and served from the PCM catalog (RetainResource), removing the disk read. Remaining: per-start load/start/buffer preparation (2-5 ms), a candidate for prepared SE channel buffers.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/UnityCanonicalSessionBattleCancel543C | 19.842 | pass; displayed 19.048 ms |

## FB-015: BTL intro active frame with sound-load stall (open)

**Where:** 548C pass25992: BTL stop0x21C@0x49E8, one present,1438instructions, noGC, not a loading boundary. Displayed86.5473ms; VM80.4273ms, soundload69.2009ms,222codec exchanges, main-threadCPU26.564ms.

**Likely cause:** Sound load dominates the recorded active pass; exact source, cache/adoption path, worker versus main-thread and concurrent scheduling cause remain unknown. This is separate from movie Run acknowledgment FB-012; do not infer shared cause or blame the telemetry merely from temporal proximity.

**Likely solution:** Inspect the existing prepared-source adoption and per-operation codec/source identity for this pass. Reuse frozen548 evidence and identify the actual sound operation before changing readiness or rerunning a full route. Preserve immediate publication and native order; no relabeling as loading.

Registered failures: `59dd9b0bb23a1e4217cfb71a`, `b967990128dc831b0c372eb9`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexBattle548C | 86.612 | pass 25992, vm 80.43 ms, frame 14.60 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 43.288 | pass 26034, vm 37.86 ms, frame 5.42 ms, gen0 GCs 0 |

## FB-016: Active route 1.37second wall stall with global codec activity (open)

**Where:** Unity phase19, script17535, stopC8@0x58C; failed pass20629. The stop is not proven to be the cause.

**Likely cause:** Unknown.1372.5894ms active work interval,21.185ms main-thread CPU,613global codec exchanges,one gen0GC. Concurrent codec activity does not prove main-thread codec blocking; same-pass SE020 load0.4818ms is small. Background BGM014 was last loaded well before this pass. Do not infer descheduling, GC, refill or common cause with548.

**Likely solution:** Bounded focused in-memory codec/refill and muted Sound/SE heartbeat fixtures with per-operation wall/CPU/counter evidence; retain nonreproduction and any recurring stalls. No full battle replay solely to optimize timing. Continue canonical GameSession integration with release/acceptance gates open.

Registered failures: `b514c6f31e2fa36792eb4774`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexBattleOff553F | 1372.589 | pass 20629, vm 1372.57 ms, frame 0.01 ms, gen0 GCs 1 |

## FB-017: Opening wait publication above target (open)

**Where:** 557C short GameSession LOGO opening, phase0/script17731/21C@28C: three active passes18.8612/24.9453/20.5716ms with new full Unity backbuffer publication included.

**Likely cause:** Unknown complete cause. Added real D3D readback/row conversion/Unity upload is included in active work. Raster reads4.7/5.1/6.3ms in the three samples; main-thread CPU3.864/3.835/6.006ms. Remaining wall delay is not isolated. No proven common cause with prior LOGO/battle stalls.

**Likely solution:** Keep target overruns recorded and account full frontend publication through focused fixtures. Before representative production acceptance measure publication components and actual visible Unity frame boundaries. Do not change native intervals or rerun full battle for isolated timing optimization.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexCanonicalFrontend557C | 18.861 | pass 235, vm 0.10 ms, frame 18.76 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexCanonicalFrontend557C | 24.945 | pass 254, vm 0.03 ms, frame 24.91 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexCanonicalFrontend557C | 20.572 | pass 268, vm 0.08 ms, frame 20.49 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexCatalogInput560B | 19.244 | pass 263, vm 0.04 ms, frame 19.21 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexAtomicBudget562UnityLogo | 28.530 | pass 51, vm 0.03 ms, frame 28.50 ms, gen0 GCs 0 |

## FB-018: Shared bootstrap first complete Unity publication (open)

**Where:** 564 actual engine Update1, LOGO script17731 stop652 opcode0x21C; full Tick/native composition/Present/capture/upload. First complete publication only, not representative sustained gameplay.575shared runtime factory/activation reaches the same first-publication boundary with one observed actual Update;98.6703ms rawFAIL retained.

**Likely cause:** Unknown.565reproduces first publication93.5904ms: GameSession/VM69.4624ms, native frame/publication24.1262ms including capture11.5563ms and upload1.3768ms. VM dominates; no instruction/JIT/GC/explicit-wait causal attribution. FirstUpdate96.1789ms564remains failed. No link to553F/FB016 is established.575VM74.9171/frame23.7517ms; recurring boundary symptom, not a proven common cause. No timing-only replay.

**Likely solution:** Use one focused first-publication fixture with phase timing to isolate VM, native composition/Present, capture and Unity upload. Move only proven eligible preparation to loading; preserve complete immediate publication and native state/timing.Continue frontend functional integration with this gate open; reserve one focused cause-directed fixture for a demonstrated change or mandatory acceptance, not repeated unchanged route intervals.

Registered failures: `3abab3fce3e48b069f9dfbda`, `77876b36539cf03c9328fd41`, `f1d74da248a270d2bfb38024`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexBootstrap564UnityA | 96.179 | Update1, script17731, offset652, opcode21C; complete active Update, no diagnostic subtraction |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap565UnityA | 93.590 | Update1 script17731@652; VM69.4624ms frame24.1262ms capture11.5563ms upload1.3768ms nativePresent0.3934ms; hard FAIL |
| Tools/Artifacts/CombatC3Animated/CodexUnityBootstrap575UnityA | 98.670 | 575new shared runtime factory/activation Update1 LOGO17731@652; VM74.9171/frame23.7517ms, complete observation/input/publication. Raw hardFAIL; no diagnostic subtraction or proven common cause. |

## FB-019: Shared bootstrap SC0000 recurring BGM start intervals143–146ms (open)

**Where:** 570C phase17/script109, passes1745/3377/10305; stop offsets are not proven causes. Recorded same-pass BGM IDs5/3/14, no recorded sleep requests.

**Likely cause:** Not proved. Three intervals143.55–146.12ms, Sound start119.42–121.77ms, mainCPU24.89–27.74ms, GC0; old controller prepared literal SC0000 loop1 BGM, shared bootstrap currently prepares TITLE only. Missing eligible preparation is a source-backed hypothesis, not proof of whole interval causation or relationship to553F.

**Likely solution:** Reuse established literal music preparation and exact completion/identity adoption at legal cold/admitted scenario loading boundaries. Focused muted Sound fixtures and live journal/counter audit before any necessary broad integration. Preserve all raw failed samples; no full battle retiming loop.

Registered failures: `b967990128dc831b0c372eb9`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 146.120 | pass 1745, vm 145.94 ms, frame 0.18 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 144.430 | pass 3377, vm 144.19 ms, frame 0.23 ms, gen0 GCs 0 |
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 143.547 | pass 10305, vm 142.89 ms, frame 0.66 ms, gen0 GCs 0 |

## FB-020: Shared bootstrap GAMESTART cross-fade interval above target (open)

**Where:** 570C pass937/phase11 GAMESTART0x25cross-fade;18.164ms pass,17.989ms longest displayed interval.

**Likely cause:** Unknown. One observed above-target cross-fade interval; source/trace and VM/frame split retained. No inferred relation to BGM start or1.37secondoutlier.

**Likely solution:** Keep the above-target sample and cross-fade/native timing gate open. Focused shared-clock attribution and production publication work, no full battle interval-tuning loop.

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexBootstrap570UnityC | 18.164 | pass 937, vm 18.14 ms, frame 0.01 ms, gen0 GCs 0 |

## FB-021: Guarded FirstBattle actual Unity view publication updates (open)

**Where:** 572FirstBattle-profile actual engine Update to safe TITLE idle/item0hover. Observed updates1/1496/2980; first84.8715ms FAIL33. Fixture polls LastTick; absence of skipped timing observations is not independently established.

**Likely cause:** Unknown. First Update VM61.013/frame23.8567ms, later modal frame19.5814ms and TITLE entry VM16.7132ms. No proven JIT/GC/device cause or common cause with553F. All three observed rows retained; do not infer complete timing collection from input/pass equality.

**Likely solution:** Collect each actual Update synchronously at its owner boundary and verify bounded numeric/budget/capture/retirement fixtures. Continue production composition/input/texture work with raw frame/native/manual gates open; no unchanged first-frame or battle interval optimization loop.

Registered failures: `9051d3e0d6c1da3b6950eb43`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexFirstBattleView572UnityA | 84.871 | observed Update1, script17731@28C, VM61.0130ms/frame23.8567ms; raw failure retained |
| Tools/Artifacts/CombatC3Animated/CodexFirstBattleView572UnityA | 20.297 | observed Update1496, script17731@318, VM0.7158ms/frame19.5814ms; raw failure retained |
| Tools/Artifacts/CombatC3Animated/CodexFirstBattleView572UnityA | 25.757 | observed Update2980, script17733@26D0, VM16.7132ms/frame9.0435ms; raw failure retained |

## FB-022: Actual player frontend first complete canonical native LOGO publication (open)

**Where:** 577new actual TitleScreen/shared native factory in isolated release player; Update1 script17731@652, one complete native/GPU texture publication. Full actual Update observed, raw90.9177ms hardFAIL.

**Likely cause:** Unknown. VM68.7067/frame22.2096ms, no proven JIT/GC/device/explicit-wait cause or common cause with Editor FB018/other outliers. Same first-publication boundary symptom is recurring across integrations.

**Likely solution:** Continue functional full-profile bootstrap/input/audio/save integration with this formal gate open. Use only a cause-directed focused fixture or mandatory acceptance after a relevant change; no timing-only route replay. Do not subtract setup/diagnostic guesses or waive raw failure.

Registered failures: `29629d054567e745343642a6`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexFrontend577PlayerA/native-logo | 90.918 | Actual player native Update1 LOGO17731@652; VM68.7067/frame22.2096ms, one observed input/publication. Raw hardFAIL retained; GPU diagnostic comparison runs afterward, not production acceptance. |

## FB-023: Actual FirstBattle-profile frontend first LOGO complete publication (open)

**Where:** 579actual player TitleScreen/shared FirstBattle factory, full muted Sound ready; first safe LOGO publication only, complete per-Update observations.

**Likely cause:** Unknown; measured VM/frame split retained. No proven cause/common cause with earlier first-publication failures and no subtraction of guessed setup/JIT/GC/waits.

**Likely solution:** Keep formal gate open while continuing functional integration; cause-directed focused fixture after relevant evidence/change, no repeated full battle timing replay.

Registered failures: `4dd0b871f13a5366bf794880`, `07224540223a5a83e70e5625`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexFrontend579PlayerA/native-firstbattle-bootstrap | 99.957 | {"attempt": 1, "frameMs": 37.0065, "milliseconds": 99.9565, "offset": 652, "script": 17731, "vmMs": 62.9486} |
| Tools/Artifacts/Frontend576/CodexFrontend604PlayerA/native-firstbattle-bootstrap | 91.075 | {"attempt": 1, "frameMs": 33.0977, "milliseconds": 91.0752, "offset": 652, "script": 17731, "vmMs": 57.9759} |

## FB-024: Actual selected frontend safeTITLE route attempts (open)

**Where:** 581Afailed beforeOP/TITLE at host10000pass guard;10001Update observations; six over-target rows retained. TITLE/retirement not reached/proved.581BsafeTITLEhover functional integration; every new row appended without accepting A or weakening33ms.;584actual GAMESTART menu controller integration, every over-target Update retained; common cause not assumed.

**Likely cause:** Unknown raw Update cause; VM/frame split measured. Route stop is independently source-supported administrative host pass ceiling, not a native wait duration or proof of native stall.

**Likely solution:** Retain every failure. Improve terminal snapshot and one-shot failure cleanup, independently verify bounded fixture scheduling before retry. Preserve hard33ms/native requirements; no pacing guesses or timing-only route replay.

Registered failures: `f8bba4b28e4960255fccb178`, `defd2e1b1c379b25c4a5ebb6`, `7d4ea699b94cc67bf6873ee8`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerA/native-title-hover | 81.398 | {"attempt": 1, "frameMs": 27.652, "milliseconds": 81.3976, "offset": 652, "script": 17731, "vmMs": 53.7441} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerA/native-title-hover | 30.576 | {"attempt": 10, "frameMs": 30.5538, "milliseconds": 30.576, "offset": 652, "script": 17731, "vmMs": 0.0221} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerA/native-title-hover | 16.775 | {"attempt": 14, "frameMs": 16.7539, "milliseconds": 16.7754, "offset": 652, "script": 17731, "vmMs": 0.0214} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerA/native-title-hover | 24.789 | {"attempt": 16, "frameMs": 24.7675, "milliseconds": 24.7886, "offset": 652, "script": 17731, "vmMs": 0.0209} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerA/native-title-hover | 17.608 | {"attempt": 34, "frameMs": 17.5835, "milliseconds": 17.6076, "offset": 652, "script": 17731, "vmMs": 0.024} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerA/native-title-hover | 17.402 | {"attempt": 372, "frameMs": 17.3816, "milliseconds": 17.4021, "offset": 652, "script": 17731, "vmMs": 0.0204} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 81.162 | {"attempt": 1, "frameMs": 25.7951, "milliseconds": 81.1624, "offset": 652, "script": 17731, "vmMs": 55.3659} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 26.472 | {"attempt": 24, "frameMs": 26.4538, "milliseconds": 26.4724, "offset": 652, "script": 17731, "vmMs": 0.0185} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 27.290 | {"attempt": 42, "frameMs": 27.2708, "milliseconds": 27.2897, "offset": 652, "script": 17731, "vmMs": 0.0188} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 18.272 | {"attempt": 584, "frameMs": 18.2543, "milliseconds": 18.272, "offset": 652, "script": 17731, "vmMs": 0.0176} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 17.930 | {"attempt": 24184, "frameMs": 17.1984, "milliseconds": 17.9298, "offset": 792, "script": 17731, "vmMs": 0.7313} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 20.223 | {"attempt": 31151, "frameMs": 19.1715, "milliseconds": 20.2229, "offset": 792, "script": 17731, "vmMs": 1.0512} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 28.071 | {"attempt": 32911, "frameMs": 27.1878, "milliseconds": 28.071, "offset": 792, "script": 17731, "vmMs": 0.883} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 21.918 | {"attempt": 44520, "frameMs": 21.0288, "milliseconds": 21.918, "offset": 792, "script": 17731, "vmMs": 0.8891} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 28.953 | {"attempt": 61405, "frameMs": 8.3207, "milliseconds": 28.9528, "offset": 9936, "script": 17733, "vmMs": 20.632} |
| Tools/Artifacts/Frontend576/CodexFrontend581PlayerD/native-title-hover | 45.380 | {"attempt": 61439, "frameMs": 45.3576, "milliseconds": 45.3803, "offset": 9936, "script": 17733, "vmMs": 0.0225} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 92.159 | {"attempt": 1, "frameMs": 29.3307, "milliseconds": 92.1594, "offset": 652, "script": 17731, "vmMs": 62.8271} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 16.760 | {"attempt": 22, "frameMs": 16.7384, "milliseconds": 16.7602, "offset": 652, "script": 17731, "vmMs": 0.0217} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 17.145 | {"attempt": 49, "frameMs": 17.1243, "milliseconds": 17.1452, "offset": 652, "script": 17731, "vmMs": 0.0207} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 17.481 | {"attempt": 494, "frameMs": 17.4591, "milliseconds": 17.4812, "offset": 652, "script": 17731, "vmMs": 0.022} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 22.718 | {"attempt": 552, "frameMs": 22.6961, "milliseconds": 22.7181, "offset": 652, "script": 17731, "vmMs": 0.0219} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 17.688 | {"attempt": 15431, "frameMs": 16.9548, "milliseconds": 17.6877, "offset": 792, "script": 17731, "vmMs": 0.7326} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 34.619 | {"attempt": 54595, "frameMs": 10.9667, "milliseconds": 34.6192, "offset": 9936, "script": 17733, "vmMs": 23.6524} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 18.352 | {"attempt": 54608, "frameMs": 18.3288, "milliseconds": 18.3518, "offset": 9936, "script": 17733, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 19.431 | {"attempt": 54617, "frameMs": 19.4074, "milliseconds": 19.4314, "offset": 9936, "script": 17733, "vmMs": 0.0234} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 29.657 | {"attempt": 54641, "frameMs": 29.6314, "milliseconds": 29.6569, "offset": 9936, "script": 17733, "vmMs": 0.0254} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 29.848 | {"attempt": 63123, "frameMs": 0.0143, "milliseconds": 29.848, "offset": 2760, "script": 17738, "vmMs": 29.8337} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 17.136 | {"attempt": 63719, "frameMs": 0.0141, "milliseconds": 17.1357, "offset": 2760, "script": 17738, "vmMs": 17.1214} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 19.264 | {"attempt": 66533, "frameMs": 0.0148, "milliseconds": 19.2638, "offset": 2760, "script": 17738, "vmMs": 19.2488} |
| Tools/Artifacts/Frontend576/CodexFrontend584PlayerA/native-gamestart-menu | 16.938 | {"attempt": 77138, "frameMs": 0.0142, "milliseconds": 16.9383, "offset": 2760, "script": 17738, "vmMs": 16.9241} |

## FB-025: Actual composed firstbattle frontend588 (open)

**Where:** Every raw ViewUpdate over16.67ms from explicit composed startup/Start/FIELD/battle attempt; exact phase/script/offset in rows, failed prefix and raw gates remain failed.;590corrected release callback profile attempt, every new row retained and original588not accepted.;592passive administrative accounting profile attempt, every new row retained and original588not accepted.;594tutorial/BUNKI input-order correction attempt, every new row retained and original588not accepted.;596retained BUNKI readiness attempt, every new row retained and original588not accepted.

**Likely cause:** Unknown per-row cause; VM/frame split and actual route failure retained independently. No cause inferred from similar startup symptoms.

**Likely solution:** Fix blocking route/state/input/resource defects with focused fixtures before further meaningful integration; preserve raw/native timing gates. No timing-only fullroute replay.

Registered failures: `0d195e9dc770cdcc6ad1d929`, `cf144da8bb00c57556404383`, `0232830f4b9ea018857c5119`, `e32b7bc689eb8874bcf27804`, `c1980097681f2f5abed1932d`, `c1e35b3cf59406731bd64031`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 104.756 | {"attempt": 1, "frameMs": 40.6271, "milliseconds": 104.7556, "offset": 652, "script": 17731, "vmMs": 64.1269} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 16.974 | {"attempt": 5, "frameMs": 16.9451, "milliseconds": 16.9744, "offset": 652, "script": 17731, "vmMs": 0.0293} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 17.810 | {"attempt": 13, "frameMs": 17.7752, "milliseconds": 17.8096, "offset": 652, "script": 17731, "vmMs": 0.0343} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 17.527 | {"attempt": 9303, "frameMs": 16.8543, "milliseconds": 17.527, "offset": 792, "script": 17731, "vmMs": 0.6726} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 21.920 | {"attempt": 17156, "frameMs": 20.9183, "milliseconds": 21.9202, "offset": 792, "script": 17731, "vmMs": 1.0016} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 19.164 | {"attempt": 17175, "frameMs": 14.7236, "milliseconds": 19.1642, "offset": 792, "script": 17731, "vmMs": 4.4403} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 17.580 | {"attempt": 17189, "frameMs": 12.011, "milliseconds": 17.5799, "offset": 792, "script": 17731, "vmMs": 5.5687} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 27.866 | {"attempt": 17346, "frameMs": 26.9825, "milliseconds": 27.8662, "offset": 792, "script": 17731, "vmMs": 0.8837} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 28.463 | {"attempt": 18980, "frameMs": 27.5932, "milliseconds": 28.4633, "offset": 792, "script": 17731, "vmMs": 0.87} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 17.055 | {"attempt": 20733, "frameMs": 16.2735, "milliseconds": 17.0549, "offset": 792, "script": 17731, "vmMs": 0.7813} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 20.151 | {"attempt": 21734, "frameMs": 19.2947, "milliseconds": 20.151, "offset": 792, "script": 17731, "vmMs": 0.8561} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 24.554 | {"attempt": 29484, "frameMs": 23.2797, "milliseconds": 24.5541, "offset": 792, "script": 17731, "vmMs": 1.274} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 20.059 | {"attempt": 40476, "frameMs": 19.0545, "milliseconds": 20.0587, "offset": 792, "script": 17731, "vmMs": 1.004} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 27.142 | {"attempt": 58248, "frameMs": 8.6058, "milliseconds": 27.1425, "offset": 9936, "script": 17733, "vmMs": 18.5364} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 30.199 | {"attempt": 67201, "frameMs": 0.0132, "milliseconds": 30.1987, "offset": 2760, "script": 17738, "vmMs": 30.1854} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 20.246 | {"attempt": 82350, "frameMs": 0.0109, "milliseconds": 20.2457, "offset": 2760, "script": 17738, "vmMs": 20.2347} |
| Tools/Artifacts/Frontend576/CodexFrontend588PlayerA/native-firstbattle-route | 22.824 | {"attempt": 88879, "frameMs": 0.0163, "milliseconds": 22.8237, "offset": 3124, "script": 17738, "vmMs": 22.8071} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 92.105 | {"attempt": 1, "frameMs": 32.9558, "milliseconds": 92.1046, "offset": 652, "script": 17731, "vmMs": 59.1473} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 16.828 | {"attempt": 51, "frameMs": 16.8096, "milliseconds": 16.8285, "offset": 652, "script": 17731, "vmMs": 0.0188} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 20.449 | {"attempt": 166, "frameMs": 20.4306, "milliseconds": 20.449, "offset": 652, "script": 17731, "vmMs": 0.0183} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 18.389 | {"attempt": 282, "frameMs": 18.3631, "milliseconds": 18.3893, "offset": 652, "script": 17731, "vmMs": 0.0261} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 17.108 | {"attempt": 417, "frameMs": 17.0861, "milliseconds": 17.1084, "offset": 652, "script": 17731, "vmMs": 0.0222} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 24.706 | {"attempt": 54664, "frameMs": 7.9096, "milliseconds": 24.7055, "offset": 9936, "script": 17733, "vmMs": 16.7958} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 26.708 | {"attempt": 54751, "frameMs": 26.6887, "milliseconds": 26.7081, "offset": 9936, "script": 17733, "vmMs": 0.0192} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 27.077 | {"attempt": 63118, "frameMs": 0.0117, "milliseconds": 27.0773, "offset": 2760, "script": 17738, "vmMs": 27.0656} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 19.787 | {"attempt": 68884, "frameMs": 0.0129, "milliseconds": 19.7871, "offset": 2760, "script": 17738, "vmMs": 19.7741} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 17.926 | {"attempt": 76487, "frameMs": 0.0122, "milliseconds": 17.9262, "offset": 2760, "script": 17738, "vmMs": 17.9139} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 27.350 | {"attempt": 87305, "frameMs": 0.013, "milliseconds": 27.3499, "offset": 26540, "script": 17738, "vmMs": 27.3369} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 19.182 | {"attempt": 87862, "frameMs": 19.1574, "milliseconds": 19.182, "offset": 536348, "script": 109, "vmMs": 0.0244} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 28.383 | {"attempt": 88063, "frameMs": 28.3603, "milliseconds": 28.3834, "offset": 536348, "script": 109, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 17.156 | {"attempt": 89076, "frameMs": 17.1275, "milliseconds": 17.1561, "offset": 536348, "script": 109, "vmMs": 0.0284} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 18.828 | {"attempt": 89225, "frameMs": 5.5029, "milliseconds": 18.828, "offset": 536348, "script": 109, "vmMs": 13.325} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 17.930 | {"attempt": 96570, "frameMs": 17.887, "milliseconds": 17.9302, "offset": 13776, "script": 109, "vmMs": 0.043} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 16.710 | {"attempt": 101048, "frameMs": 16.6863, "milliseconds": 16.7105, "offset": 15564, "script": 109, "vmMs": 0.024} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 19.664 | {"attempt": 105156, "frameMs": 19.6036, "milliseconds": 19.664, "offset": 16924, "script": 109, "vmMs": 0.0602} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 45.457 | {"attempt": 106162, "frameMs": 5.7129, "milliseconds": 45.4571, "offset": 536348, "script": 109, "vmMs": 39.744} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 17.560 | {"attempt": 106609, "frameMs": 11.7686, "milliseconds": 17.5604, "offset": 17652, "script": 109, "vmMs": 5.7917} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 18.737 | {"attempt": 107616, "frameMs": 18.6916, "milliseconds": 18.7368, "offset": 17856, "script": 109, "vmMs": 0.0451} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 20.828 | {"attempt": 109556, "frameMs": 20.7741, "milliseconds": 20.8281, "offset": 18296, "script": 109, "vmMs": 0.0539} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 18.167 | {"attempt": 111283, "frameMs": 18.1404, "milliseconds": 18.1673, "offset": 18704, "script": 109, "vmMs": 0.0267} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 18.964 | {"attempt": 111777, "frameMs": 18.9387, "milliseconds": 18.9638, "offset": 536348, "script": 109, "vmMs": 0.0249} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 19.625 | {"attempt": 111840, "frameMs": 19.5993, "milliseconds": 19.6254, "offset": 536348, "script": 109, "vmMs": 0.026} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 22.736 | {"attempt": 111942, "frameMs": 22.6964, "milliseconds": 22.7364, "offset": 19012, "script": 109, "vmMs": 0.0399} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 18.359 | {"attempt": 128509, "frameMs": 18.3335, "milliseconds": 18.359, "offset": 536348, "script": 109, "vmMs": 0.0254} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 19.565 | {"attempt": 135146, "frameMs": 17.3831, "milliseconds": 19.5648, "offset": 536348, "script": 109, "vmMs": 2.1815} |
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-firstbattle-route | 25.867 | {"attempt": 148976, "frameMs": 25.8319, "milliseconds": 25.867, "offset": 30360, "script": 109, "vmMs": 0.035} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 92.492 | {"attempt": 1, "frameMs": 37.6714, "milliseconds": 92.4924, "offset": 652, "script": 17731, "vmMs": 54.8197} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 26.048 | {"attempt": 102, "frameMs": 26.0308, "milliseconds": 26.0483, "offset": 652, "script": 17731, "vmMs": 0.0174} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.374 | {"attempt": 222, "frameMs": 19.3532, "milliseconds": 19.3742, "offset": 652, "script": 17731, "vmMs": 0.0209} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.350 | {"attempt": 249, "frameMs": 19.3333, "milliseconds": 19.3503, "offset": 652, "script": 17731, "vmMs": 0.0169} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.740 | {"attempt": 275, "frameMs": 20.7177, "milliseconds": 20.7396, "offset": 652, "script": 17731, "vmMs": 0.0218} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.983 | {"attempt": 328, "frameMs": 18.9654, "milliseconds": 18.9828, "offset": 652, "script": 17731, "vmMs": 0.0173} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.724 | {"attempt": 354, "frameMs": 18.7058, "milliseconds": 18.7239, "offset": 652, "script": 17731, "vmMs": 0.018} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.602 | {"attempt": 409, "frameMs": 18.5807, "milliseconds": 18.6023, "offset": 652, "script": 17731, "vmMs": 0.0215} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.694 | {"attempt": 490, "frameMs": 21.6727, "milliseconds": 21.6944, "offset": 652, "script": 17731, "vmMs": 0.0216} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.653 | {"attempt": 571, "frameMs": 21.6343, "milliseconds": 21.6526, "offset": 652, "script": 17731, "vmMs": 0.0182} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.137 | {"attempt": 5280, "frameMs": 22.4121, "milliseconds": 23.1371, "offset": 792, "script": 17731, "vmMs": 0.7249} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.432 | {"attempt": 19732, "frameMs": 19.492, "milliseconds": 20.4323, "offset": 792, "script": 17731, "vmMs": 0.9401} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.631 | {"attempt": 26637, "frameMs": 16.8549, "milliseconds": 17.6309, "offset": 792, "script": 17731, "vmMs": 0.7759} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.434 | {"attempt": 40684, "frameMs": 0.1407, "milliseconds": 17.4345, "offset": 792, "script": 17731, "vmMs": 17.2937} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.133 | {"attempt": 40707, "frameMs": 15.659, "milliseconds": 17.1325, "offset": 792, "script": 17731, "vmMs": 1.4733} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.699 | {"attempt": 47987, "frameMs": 7.8113, "milliseconds": 23.6993, "offset": 9936, "script": 17733, "vmMs": 15.8879} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.594 | {"attempt": 48063, "frameMs": 17.5678, "milliseconds": 17.5938, "offset": 9936, "script": 17733, "vmMs": 0.0259} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 33.432 | {"attempt": 56342, "frameMs": 0.013, "milliseconds": 33.432, "offset": 2760, "script": 17738, "vmMs": 33.419} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.682 | {"attempt": 68503, "frameMs": 0.0162, "milliseconds": 20.6824, "offset": 2760, "script": 17738, "vmMs": 20.6661} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.759 | {"attempt": 69801, "frameMs": 0.0176, "milliseconds": 16.7589, "offset": 2760, "script": 17738, "vmMs": 16.7412} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.656 | {"attempt": 80654, "frameMs": 0.0139, "milliseconds": 20.6564, "offset": 26540, "script": 17738, "vmMs": 20.6424} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.070 | {"attempt": 80821, "frameMs": 25.0435, "milliseconds": 25.0703, "offset": 27116, "script": 17738, "vmMs": 0.0267} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.431 | {"attempt": 80889, "frameMs": 18.4077, "milliseconds": 18.4308, "offset": 536348, "script": 109, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.820 | {"attempt": 80944, "frameMs": 24.7967, "milliseconds": 24.8197, "offset": 536348, "script": 109, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.237 | {"attempt": 81258, "frameMs": 24.2139, "milliseconds": 24.2367, "offset": 536348, "script": 109, "vmMs": 0.0227} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.411 | {"attempt": 81450, "frameMs": 19.3899, "milliseconds": 19.4106, "offset": 536348, "script": 109, "vmMs": 0.0206} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.534 | {"attempt": 81904, "frameMs": 19.508, "milliseconds": 19.5336, "offset": 536348, "script": 109, "vmMs": 0.0255} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.750 | {"attempt": 81989, "frameMs": 19.7249, "milliseconds": 19.7499, "offset": 536348, "script": 109, "vmMs": 0.0248} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.535 | {"attempt": 82045, "frameMs": 18.4555, "milliseconds": 18.5346, "offset": 536348, "script": 109, "vmMs": 0.079} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.309 | {"attempt": 82070, "frameMs": 5.9505, "milliseconds": 17.309, "offset": 536348, "script": 109, "vmMs": 11.3584} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.217 | {"attempt": 82226, "frameMs": 21.1933, "milliseconds": 21.2171, "offset": 536348, "script": 109, "vmMs": 0.0237} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.569 | {"attempt": 88663, "frameMs": 24.5003, "milliseconds": 24.5688, "offset": 13744, "script": 109, "vmMs": 0.0684} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.385 | {"attempt": 88915, "frameMs": 20.3509, "milliseconds": 20.3854, "offset": 13776, "script": 109, "vmMs": 0.0343} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.209 | {"attempt": 89727, "frameMs": 23.1715, "milliseconds": 23.2093, "offset": 13980, "script": 109, "vmMs": 0.0377} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.700 | {"attempt": 89754, "frameMs": 16.6651, "milliseconds": 16.6998, "offset": 13980, "script": 109, "vmMs": 0.0346} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.339 | {"attempt": 92471, "frameMs": 19.3137, "milliseconds": 19.3388, "offset": 15564, "script": 109, "vmMs": 0.025} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.215 | {"attempt": 92931, "frameMs": 20.1718, "milliseconds": 20.2147, "offset": 16008, "script": 109, "vmMs": 0.0428} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.912 | {"attempt": 94276, "frameMs": 20.8772, "milliseconds": 20.912, "offset": 16292, "script": 109, "vmMs": 0.0346} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.429 | {"attempt": 94626, "frameMs": 18.3945, "milliseconds": 18.4293, "offset": 16464, "script": 109, "vmMs": 0.0347} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 26.185 | {"attempt": 94652, "frameMs": 26.1462, "milliseconds": 26.1846, "offset": 16464, "script": 109, "vmMs": 0.0384} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.462 | {"attempt": 94867, "frameMs": 19.4162, "milliseconds": 19.4621, "offset": 16496, "script": 109, "vmMs": 0.0458} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.584 | {"attempt": 96413, "frameMs": 25.5618, "milliseconds": 25.5843, "offset": 536348, "script": 109, "vmMs": 0.0224} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.438 | {"attempt": 96965, "frameMs": 19.2225, "milliseconds": 19.4375, "offset": 17684, "script": 109, "vmMs": 0.2148} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.933 | {"attempt": 98402, "frameMs": 23.8926, "milliseconds": 23.9326, "offset": 18092, "script": 109, "vmMs": 0.0398} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.508 | {"attempt": 98427, "frameMs": 22.4674, "milliseconds": 22.5083, "offset": 18092, "script": 109, "vmMs": 0.0407} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.948 | {"attempt": 98892, "frameMs": 19.9102, "milliseconds": 19.9483, "offset": 18264, "script": 109, "vmMs": 0.0379} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.176 | {"attempt": 99261, "frameMs": 22.1351, "milliseconds": 22.1759, "offset": 18296, "script": 109, "vmMs": 0.0407} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.792 | {"attempt": 99301, "frameMs": 16.7531, "milliseconds": 16.7923, "offset": 18296, "script": 109, "vmMs": 0.039} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.063 | {"attempt": 99411, "frameMs": 18.0264, "milliseconds": 18.0633, "offset": 18468, "script": 109, "vmMs": 0.0368} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.514 | {"attempt": 99464, "frameMs": 19.4346, "milliseconds": 19.5137, "offset": 18468, "script": 109, "vmMs": 0.0337} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.116 | {"attempt": 100449, "frameMs": 21.9479, "milliseconds": 22.1159, "offset": 18704, "script": 109, "vmMs": 0.1679} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.336 | {"attempt": 100455, "frameMs": 20.2163, "milliseconds": 20.3357, "offset": 18704, "script": 109, "vmMs": 0.1193} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.661 | {"attempt": 101383, "frameMs": 17.6253, "milliseconds": 17.6612, "offset": 19044, "script": 109, "vmMs": 0.0358} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.008 | {"attempt": 104946, "frameMs": 22.9678, "milliseconds": 23.0075, "offset": 19876, "script": 109, "vmMs": 0.0396} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.268 | {"attempt": 105290, "frameMs": 20.2257, "milliseconds": 20.2685, "offset": 20048, "script": 109, "vmMs": 0.0426} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.452 | {"attempt": 106587, "frameMs": 0.0137, "milliseconds": 19.4524, "offset": 20912, "script": 109, "vmMs": 19.4386} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.314 | {"attempt": 110913, "frameMs": 0.0135, "milliseconds": 17.3136, "offset": 20912, "script": 109, "vmMs": 17.3} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.265 | {"attempt": 115412, "frameMs": 19.2119, "milliseconds": 19.2649, "offset": 21316, "script": 109, "vmMs": 0.0528} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.996 | {"attempt": 117474, "frameMs": 18.9499, "milliseconds": 18.9963, "offset": 22272, "script": 109, "vmMs": 0.0462} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 27.898 | {"attempt": 119385, "frameMs": 27.8637, "milliseconds": 27.8984, "offset": 22904, "script": 109, "vmMs": 0.0346} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.467 | {"attempt": 120326, "frameMs": 17.4424, "milliseconds": 17.4668, "offset": 536348, "script": 109, "vmMs": 0.0243} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.836 | {"attempt": 120351, "frameMs": 16.8046, "milliseconds": 16.8357, "offset": 536348, "script": 109, "vmMs": 0.031} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.221 | {"attempt": 122079, "frameMs": 25.183, "milliseconds": 25.2205, "offset": 24832, "script": 109, "vmMs": 0.0374} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.498 | {"attempt": 123884, "frameMs": 22.4585, "milliseconds": 22.4985, "offset": 25508, "script": 109, "vmMs": 0.0399} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.196 | {"attempt": 125730, "frameMs": 18.163, "milliseconds": 18.1959, "offset": 536348, "script": 109, "vmMs": 0.0327} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.335 | {"attempt": 125822, "frameMs": 22.3085, "milliseconds": 22.3353, "offset": 536348, "script": 109, "vmMs": 0.0267} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.368 | {"attempt": 125847, "frameMs": 24.3438, "milliseconds": 24.3677, "offset": 536348, "script": 109, "vmMs": 0.0237} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 26.152 | {"attempt": 126906, "frameMs": 26.1114, "milliseconds": 26.1519, "offset": 27680, "script": 109, "vmMs": 0.0404} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.904 | {"attempt": 128885, "frameMs": 21.8684, "milliseconds": 21.9044, "offset": 29104, "script": 109, "vmMs": 0.0359} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.000 | {"attempt": 129577, "frameMs": 18.9608, "milliseconds": 18.9998, "offset": 29544, "script": 109, "vmMs": 0.0388} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.503 | {"attempt": 130112, "frameMs": 22.4398, "milliseconds": 22.5034, "offset": 29716, "script": 109, "vmMs": 0.0635} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 30.338 | {"attempt": 133442, "frameMs": 30.3046, "milliseconds": 30.3376, "offset": 536348, "script": 109, "vmMs": 0.0329} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.110 | {"attempt": 133954, "frameMs": 17.0576, "milliseconds": 17.1103, "offset": 536348, "script": 109, "vmMs": 0.0526} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.951 | {"attempt": 134416, "frameMs": 17.9248, "milliseconds": 17.9511, "offset": 536348, "script": 109, "vmMs": 0.0261} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 28.043 | {"attempt": 134442, "frameMs": 28.0176, "milliseconds": 28.0434, "offset": 536348, "script": 109, "vmMs": 0.0256} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.662 | {"attempt": 135650, "frameMs": 25.6228, "milliseconds": 25.6622, "offset": 41124, "script": 109, "vmMs": 0.0393} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.388 | {"attempt": 137980, "frameMs": 20.3511, "milliseconds": 20.3879, "offset": 42636, "script": 109, "vmMs": 0.0366} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.590 | {"attempt": 138007, "frameMs": 17.5541, "milliseconds": 17.5895, "offset": 42636, "script": 109, "vmMs": 0.0353} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.413 | {"attempt": 145184, "frameMs": 22.3618, "milliseconds": 22.4125, "offset": 47504, "script": 109, "vmMs": 0.0503} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.603 | {"attempt": 146714, "frameMs": 24.564, "milliseconds": 24.6028, "offset": 48852, "script": 109, "vmMs": 0.0387} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.994 | {"attempt": 146740, "frameMs": 16.9455, "milliseconds": 16.994, "offset": 48852, "script": 109, "vmMs": 0.0484} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.382 | {"attempt": 149286, "frameMs": 19.3429, "milliseconds": 19.3819, "offset": 536348, "script": 109, "vmMs": 0.0388} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.710 | {"attempt": 149339, "frameMs": 21.6805, "milliseconds": 21.7102, "offset": 536348, "script": 109, "vmMs": 0.0296} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.687 | {"attempt": 149365, "frameMs": 17.663, "milliseconds": 17.687, "offset": 536348, "script": 109, "vmMs": 0.0239} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.470 | {"attempt": 149406, "frameMs": 20.4292, "milliseconds": 20.4703, "offset": 50928, "script": 109, "vmMs": 0.041} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.181 | {"attempt": 149762, "frameMs": 23.1424, "milliseconds": 23.1813, "offset": 51336, "script": 109, "vmMs": 0.0387} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.842 | {"attempt": 151169, "frameMs": 19.8028, "milliseconds": 19.842, "offset": 53028, "script": 109, "vmMs": 0.039} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.481 | {"attempt": 151191, "frameMs": 22.4337, "milliseconds": 22.4811, "offset": 53028, "script": 109, "vmMs": 0.0471} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.685 | {"attempt": 152102, "frameMs": 23.6481, "milliseconds": 23.6853, "offset": 53936, "script": 109, "vmMs": 0.0371} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.800 | {"attempt": 152578, "frameMs": 17.7634, "milliseconds": 17.8001, "offset": 54344, "script": 109, "vmMs": 0.0365} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.265 | {"attempt": 154738, "frameMs": 20.2293, "milliseconds": 20.265, "offset": 56040, "script": 109, "vmMs": 0.0356} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.500 | {"attempt": 155130, "frameMs": 18.4623, "milliseconds": 18.4998, "offset": 56448, "script": 109, "vmMs": 0.0373} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.794 | {"attempt": 155156, "frameMs": 17.7522, "milliseconds": 17.7938, "offset": 56448, "script": 109, "vmMs": 0.0414} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.625 | {"attempt": 155181, "frameMs": 18.5803, "milliseconds": 18.6255, "offset": 56448, "script": 109, "vmMs": 0.0451} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.295 | {"attempt": 156770, "frameMs": 19.2605, "milliseconds": 19.2953, "offset": 57724, "script": 109, "vmMs": 0.0347} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.406 | {"attempt": 157059, "frameMs": 19.3387, "milliseconds": 19.4064, "offset": 57756, "script": 109, "vmMs": 0.0675} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 26.273 | {"attempt": 157812, "frameMs": 26.2309, "milliseconds": 26.273, "offset": 58388, "script": 109, "vmMs": 0.042} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.196 | {"attempt": 157850, "frameMs": 18.1451, "milliseconds": 18.1961, "offset": 58388, "script": 109, "vmMs": 0.0508} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.787 | {"attempt": 158105, "frameMs": 25.7343, "milliseconds": 25.7866, "offset": 58420, "script": 109, "vmMs": 0.052} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.039 | {"attempt": 158410, "frameMs": 17.9913, "milliseconds": 18.0392, "offset": 58592, "script": 109, "vmMs": 0.0478} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.621 | {"attempt": 158870, "frameMs": 17.5828, "milliseconds": 17.6208, "offset": 59216, "script": 109, "vmMs": 0.0379} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.687 | {"attempt": 159345, "frameMs": 17.6446, "milliseconds": 17.6867, "offset": 59624, "script": 109, "vmMs": 0.042} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.480 | {"attempt": 160069, "frameMs": 18.3885, "milliseconds": 18.4795, "offset": 59828, "script": 109, "vmMs": 0.0908} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.858 | {"attempt": 161105, "frameMs": 21.6687, "milliseconds": 21.8575, "offset": 536348, "script": 109, "vmMs": 0.1887} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.388 | {"attempt": 161140, "frameMs": 17.3646, "milliseconds": 17.3876, "offset": 536348, "script": 109, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.836 | {"attempt": 161180, "frameMs": 18.7961, "milliseconds": 18.8356, "offset": 60780, "script": 109, "vmMs": 0.0393} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.744 | {"attempt": 163299, "frameMs": 17.7035, "milliseconds": 17.7443, "offset": 62748, "script": 109, "vmMs": 0.0407} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.549 | {"attempt": 164656, "frameMs": 21.511, "milliseconds": 21.5493, "offset": 63732, "script": 109, "vmMs": 0.0382} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 28.269 | {"attempt": 165098, "frameMs": 28.2266, "milliseconds": 28.2688, "offset": 64140, "script": 109, "vmMs": 0.0421} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.679 | {"attempt": 165124, "frameMs": 16.6409, "milliseconds": 16.679, "offset": 64140, "script": 109, "vmMs": 0.0379} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.861 | {"attempt": 165381, "frameMs": 18.8157, "milliseconds": 18.8612, "offset": 64172, "script": 109, "vmMs": 0.0454} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.244 | {"attempt": 166103, "frameMs": 22.2166, "milliseconds": 22.2435, "offset": 536348, "script": 109, "vmMs": 0.0267} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.383 | {"attempt": 167829, "frameMs": 21.3429, "milliseconds": 21.3826, "offset": 66380, "script": 109, "vmMs": 0.0396} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.802 | {"attempt": 169212, "frameMs": 24.7772, "milliseconds": 24.8015, "offset": 536348, "script": 109, "vmMs": 0.0242} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.536 | {"attempt": 169336, "frameMs": 20.5076, "milliseconds": 20.5356, "offset": 551544, "script": 109, "vmMs": 0.0279} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.373 | {"attempt": 169389, "frameMs": 19.3445, "milliseconds": 19.3732, "offset": 551544, "script": 109, "vmMs": 0.0286} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.716 | {"attempt": 169415, "frameMs": 21.6918, "milliseconds": 21.7158, "offset": 551544, "script": 109, "vmMs": 0.0238} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.897 | {"attempt": 169498, "frameMs": 23.8744, "milliseconds": 23.8974, "offset": 536348, "script": 109, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.515 | {"attempt": 169523, "frameMs": 18.4923, "milliseconds": 18.5155, "offset": 536348, "script": 109, "vmMs": 0.0231} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.391 | {"attempt": 169577, "frameMs": 23.3672, "milliseconds": 23.3907, "offset": 536348, "script": 109, "vmMs": 0.0234} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.942 | {"attempt": 169585, "frameMs": 19.9173, "milliseconds": 19.942, "offset": 536348, "script": 109, "vmMs": 0.0246} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.277 | {"attempt": 169599, "frameMs": 22.2503, "milliseconds": 22.277, "offset": 536348, "script": 109, "vmMs": 0.0266} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.400 | {"attempt": 169625, "frameMs": 17.3769, "milliseconds": 17.3998, "offset": 536348, "script": 109, "vmMs": 0.0228} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.246 | {"attempt": 170130, "frameMs": 22.2104, "milliseconds": 22.2457, "offset": 67236, "script": 109, "vmMs": 0.0352} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.413 | {"attempt": 171598, "frameMs": 19.3709, "milliseconds": 19.4131, "offset": 67644, "script": 109, "vmMs": 0.0421} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.929 | {"attempt": 172572, "frameMs": 22.8924, "milliseconds": 22.929, "offset": 67848, "script": 109, "vmMs": 0.0365} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.196 | {"attempt": 173260, "frameMs": 24.1594, "milliseconds": 24.1961, "offset": 68052, "script": 109, "vmMs": 0.0366} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.608 | {"attempt": 173298, "frameMs": 21.5647, "milliseconds": 21.6082, "offset": 68052, "script": 109, "vmMs": 0.0434} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.983 | {"attempt": 174009, "frameMs": 16.9213, "milliseconds": 16.983, "offset": 68492, "script": 109, "vmMs": 0.0615} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.131 | {"attempt": 176436, "frameMs": 18.0657, "milliseconds": 18.1313, "offset": 70184, "script": 109, "vmMs": 0.0655} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 26.079 | {"attempt": 177124, "frameMs": 26.0242, "milliseconds": 26.0788, "offset": 536348, "script": 109, "vmMs": 0.0544} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.031 | {"attempt": 177174, "frameMs": 16.9925, "milliseconds": 17.0312, "offset": 70760, "script": 109, "vmMs": 0.0386} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.471 | {"attempt": 177201, "frameMs": 20.4335, "milliseconds": 20.4706, "offset": 70760, "script": 109, "vmMs": 0.037} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.432 | {"attempt": 177507, "frameMs": 18.399, "milliseconds": 18.4318, "offset": 70792, "script": 109, "vmMs": 0.0327} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.988 | {"attempt": 177923, "frameMs": 19.9526, "milliseconds": 19.9876, "offset": 71200, "script": 109, "vmMs": 0.0349} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.492 | {"attempt": 177948, "frameMs": 21.457, "milliseconds": 21.4917, "offset": 71200, "script": 109, "vmMs": 0.0345} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.306 | {"attempt": 178323, "frameMs": 17.1276, "milliseconds": 17.3064, "offset": 71372, "script": 109, "vmMs": 0.1783} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.795 | {"attempt": 178348, "frameMs": 20.7097, "milliseconds": 20.795, "offset": 71372, "script": 109, "vmMs": 0.085} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.204 | {"attempt": 179374, "frameMs": 19.1417, "milliseconds": 19.2037, "offset": 71748, "script": 109, "vmMs": 0.0619} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.598 | {"attempt": 180676, "frameMs": 22.5761, "milliseconds": 22.5978, "offset": 536348, "script": 109, "vmMs": 0.0215} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.154 | {"attempt": 180688, "frameMs": 20.123, "milliseconds": 20.1543, "offset": 536348, "script": 109, "vmMs": 0.0312} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.367 | {"attempt": 180697, "frameMs": 17.3415, "milliseconds": 17.3669, "offset": 536348, "script": 109, "vmMs": 0.0253} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.275 | {"attempt": 184088, "frameMs": 22.2388, "milliseconds": 22.275, "offset": 74700, "script": 109, "vmMs": 0.0361} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.470 | {"attempt": 184830, "frameMs": 18.4276, "milliseconds": 18.4699, "offset": 75140, "script": 109, "vmMs": 0.0421} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 29.338 | {"attempt": 188565, "frameMs": 29.3125, "milliseconds": 29.3383, "offset": 536348, "script": 109, "vmMs": 0.0257} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.978 | {"attempt": 188684, "frameMs": 17.9403, "milliseconds": 17.9783, "offset": 536348, "script": 109, "vmMs": 0.0375} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 30.265 | {"attempt": 188698, "frameMs": 9.5534, "milliseconds": 30.2647, "offset": 1760, "script": 17525, "vmMs": 20.7112} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.277 | {"attempt": 188725, "frameMs": 17.2553, "milliseconds": 17.2773, "offset": 1760, "script": 17525, "vmMs": 0.0219} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 1641.551 | {"attempt": 188775, "frameMs": 26.322, "milliseconds": 1641.5511, "offset": 107724, "script": 11543, "vmMs": 1615.229} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.712 | {"attempt": 188800, "frameMs": 22.687, "milliseconds": 22.7121, "offset": 107724, "script": 11543, "vmMs": 0.025} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.679 | {"attempt": 188838, "frameMs": 20.6452, "milliseconds": 20.6789, "offset": 11248, "script": 11543, "vmMs": 0.0336} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.903 | {"attempt": 189165, "frameMs": 17.8604, "milliseconds": 17.903, "offset": 11656, "script": 11543, "vmMs": 0.0424} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 27.437 | {"attempt": 189572, "frameMs": 27.3953, "milliseconds": 27.4367, "offset": 12064, "script": 11543, "vmMs": 0.0413} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.961 | {"attempt": 189960, "frameMs": 16.924, "milliseconds": 16.9614, "offset": 12472, "script": 11543, "vmMs": 0.0373} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.879 | {"attempt": 189978, "frameMs": 20.8384, "milliseconds": 20.8787, "offset": 12472, "script": 11543, "vmMs": 0.0402} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.840 | {"attempt": 190399, "frameMs": 16.8137, "milliseconds": 16.8401, "offset": 107724, "script": 11543, "vmMs": 0.0263} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.442 | {"attempt": 194028, "frameMs": 20.4071, "milliseconds": 20.4425, "offset": 14720, "script": 11543, "vmMs": 0.0349} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.994 | {"attempt": 194894, "frameMs": 17.9527, "milliseconds": 17.9935, "offset": 14924, "script": 11543, "vmMs": 0.0406} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.516 | {"attempt": 195209, "frameMs": 21.4993, "milliseconds": 21.5162, "offset": 14956, "script": 11543, "vmMs": 0.0168} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 22.350 | {"attempt": 195229, "frameMs": 22.3076, "milliseconds": 22.3503, "offset": 14956, "script": 11543, "vmMs": 0.0426} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.654 | {"attempt": 195581, "frameMs": 19.5721, "milliseconds": 19.6537, "offset": 107724, "script": 11543, "vmMs": 0.0816} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.944 | {"attempt": 195598, "frameMs": 19.9175, "milliseconds": 19.9443, "offset": 107724, "script": 11543, "vmMs": 0.0266} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.656 | {"attempt": 195600, "frameMs": 18.6186, "milliseconds": 18.6561, "offset": 107724, "script": 11543, "vmMs": 0.0373} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.495 | {"attempt": 196680, "frameMs": 18.4442, "milliseconds": 18.4947, "offset": 107724, "script": 11543, "vmMs": 0.05} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.450 | {"attempt": 197308, "frameMs": 20.455, "milliseconds": 21.4499, "offset": 16956, "script": 11543, "vmMs": 0.9948} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.680 | {"attempt": 198106, "frameMs": 16.5949, "milliseconds": 16.6798, "offset": 17160, "script": 11543, "vmMs": 0.0848} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.887 | {"attempt": 198988, "frameMs": 16.8456, "milliseconds": 16.8872, "offset": 18144, "script": 11543, "vmMs": 0.0415} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.610 | {"attempt": 199925, "frameMs": 18.5706, "milliseconds": 18.6103, "offset": 19504, "script": 11543, "vmMs": 0.0396} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.305 | {"attempt": 201141, "frameMs": 0.0131, "milliseconds": 17.3047, "offset": 19936, "script": 17735, "vmMs": 17.2916} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.864 | {"attempt": 201158, "frameMs": 10.6821, "milliseconds": 23.8642, "offset": 860, "script": 17524, "vmMs": 13.182} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.638 | {"attempt": 201166, "frameMs": 17.5836, "milliseconds": 17.6384, "offset": 860, "script": 17524, "vmMs": 0.0546} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.457 | {"attempt": 201179, "frameMs": 20.2729, "milliseconds": 20.4568, "offset": 860, "script": 17524, "vmMs": 0.1834} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.793 | {"attempt": 206598, "frameMs": 13.9751, "milliseconds": 25.7932, "offset": 7220, "script": 17524, "vmMs": 11.8176} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.218 | {"attempt": 206625, "frameMs": 10.5748, "milliseconds": 23.2177, "offset": 152240, "script": 17735, "vmMs": 12.6428} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 37.162 | {"attempt": 213478, "frameMs": 0.0255, "milliseconds": 37.162, "offset": 202896, "script": 17735, "vmMs": 37.1364} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.977 | {"attempt": 213490, "frameMs": 0.0165, "milliseconds": 17.9773, "offset": 202896, "script": 17735, "vmMs": 17.9608} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 104.276 | {"attempt": 213491, "frameMs": 10.4758, "milliseconds": 104.2764, "offset": 28256, "script": 11684, "vmMs": 93.8005} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.851 | {"attempt": 213537, "frameMs": 16.8009, "milliseconds": 16.8505, "offset": 10744, "script": 11684, "vmMs": 0.0495} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.964 | {"attempt": 214008, "frameMs": 16.9283, "milliseconds": 16.964, "offset": 11152, "script": 11684, "vmMs": 0.0356} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.613 | {"attempt": 214258, "frameMs": 20.5739, "milliseconds": 20.6128, "offset": 11184, "script": 11684, "vmMs": 0.0387} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 29.730 | {"attempt": 214690, "frameMs": 29.7055, "milliseconds": 29.73, "offset": 28256, "script": 11684, "vmMs": 0.0243} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.574 | {"attempt": 215724, "frameMs": 0.0125, "milliseconds": 25.5737, "offset": 1656, "script": 17623, "vmMs": 25.5611} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.505 | {"attempt": 215751, "frameMs": 0.0159, "milliseconds": 20.5052, "offset": 3272, "script": 53, "vmMs": 20.4892} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 26.420 | {"attempt": 219146, "frameMs": 0.0131, "milliseconds": 26.4202, "offset": 3272, "script": 53, "vmMs": 26.407} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.210 | {"attempt": 221022, "frameMs": 0.0138, "milliseconds": 17.2096, "offset": 3272, "script": 53, "vmMs": 17.1957} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 39.064 | {"attempt": 223103, "frameMs": 0.0139, "milliseconds": 39.0642, "offset": 3272, "script": 53, "vmMs": 39.0502} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.408 | {"attempt": 226195, "frameMs": 0.0183, "milliseconds": 20.408, "offset": 3272, "script": 53, "vmMs": 20.3897} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.771 | {"attempt": 226196, "frameMs": 0.0239, "milliseconds": 16.771, "offset": 3272, "script": 53, "vmMs": 16.7471} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.087 | {"attempt": 261977, "frameMs": 0.0184, "milliseconds": 17.0865, "offset": 3272, "script": 53, "vmMs": 17.068} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.405 | {"attempt": 264802, "frameMs": 0.0136, "milliseconds": 18.4053, "offset": 3272, "script": 53, "vmMs": 18.3917} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 24.195 | {"attempt": 280126, "frameMs": 0.0128, "milliseconds": 24.1955, "offset": 3272, "script": 53, "vmMs": 24.1827} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 27.039 | {"attempt": 281756, "frameMs": 0.0123, "milliseconds": 27.0393, "offset": 3272, "script": 53, "vmMs": 27.0269} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.324 | {"attempt": 306628, "frameMs": 0.0164, "milliseconds": 21.3244, "offset": 3272, "script": 53, "vmMs": 21.3079} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.748 | {"attempt": 311939, "frameMs": 0.0121, "milliseconds": 20.7477, "offset": 3272, "script": 53, "vmMs": 20.7355} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.256 | {"attempt": 319900, "frameMs": 0.0116, "milliseconds": 25.2561, "offset": 3272, "script": 53, "vmMs": 25.2444} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 28.628 | {"attempt": 323365, "frameMs": 0.0232, "milliseconds": 28.6278, "offset": 3272, "script": 53, "vmMs": 28.6045} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.650 | {"attempt": 324941, "frameMs": 0.0236, "milliseconds": 17.6496, "offset": 3272, "script": 53, "vmMs": 17.626} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.662 | {"attempt": 324942, "frameMs": 0.0155, "milliseconds": 19.6616, "offset": 3272, "script": 53, "vmMs": 19.646} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.457 | {"attempt": 342271, "frameMs": 0.0118, "milliseconds": 17.4574, "offset": 3272, "script": 53, "vmMs": 17.4456} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 23.137 | {"attempt": 349205, "frameMs": 0.0133, "milliseconds": 23.137, "offset": 3272, "script": 53, "vmMs": 23.1237} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.549 | {"attempt": 351062, "frameMs": 0.011, "milliseconds": 18.5492, "offset": 3272, "script": 53, "vmMs": 18.5382} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 19.165 | {"attempt": 366921, "frameMs": 0.0128, "milliseconds": 19.1646, "offset": 3272, "script": 53, "vmMs": 19.1517} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 21.218 | {"attempt": 367804, "frameMs": 0.0167, "milliseconds": 21.2182, "offset": 3272, "script": 53, "vmMs": 21.2015} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 18.822 | {"attempt": 368337, "frameMs": 0.0199, "milliseconds": 18.8216, "offset": 3272, "script": 53, "vmMs": 18.8017} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 17.137 | {"attempt": 368552, "frameMs": 0.0158, "milliseconds": 17.1369, "offset": 3272, "script": 53, "vmMs": 17.1209} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 25.239 | {"attempt": 377238, "frameMs": 0.015, "milliseconds": 25.2395, "offset": 3272, "script": 53, "vmMs": 25.2244} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.772 | {"attempt": 377318, "frameMs": 0.0197, "milliseconds": 16.7724, "offset": 3272, "script": 53, "vmMs": 16.7526} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 16.978 | {"attempt": 386433, "frameMs": 0.018, "milliseconds": 16.9779, "offset": 3272, "script": 53, "vmMs": 16.9598} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 20.135 | {"attempt": 387572, "frameMs": 0.0117, "milliseconds": 20.1354, "offset": 3272, "script": 53, "vmMs": 20.1237} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 28.729 | {"attempt": 391758, "frameMs": 0.0125, "milliseconds": 28.729, "offset": 3272, "script": 53, "vmMs": 28.7164} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 149.668 | {"attempt": 1, "frameMs": 93.6072, "milliseconds": 149.6679, "offset": 652, "script": 17731, "vmMs": 56.0594} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 25.414 | {"attempt": 41313, "frameMs": 24.6739, "milliseconds": 25.4144, "offset": 792, "script": 17731, "vmMs": 0.7404} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.212 | {"attempt": 47843, "frameMs": 16.4602, "milliseconds": 17.2116, "offset": 792, "script": 17731, "vmMs": 0.7512} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 22.039 | {"attempt": 48197, "frameMs": 21.1423, "milliseconds": 22.039, "offset": 792, "script": 17731, "vmMs": 0.8965} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.276 | {"attempt": 49522, "frameMs": 16.6207, "milliseconds": 17.2763, "offset": 792, "script": 17731, "vmMs": 0.6555} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.583 | {"attempt": 50895, "frameMs": 16.8496, "milliseconds": 17.583, "offset": 792, "script": 17731, "vmMs": 0.7331} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 19.530 | {"attempt": 52424, "frameMs": 18.7582, "milliseconds": 19.5302, "offset": 792, "script": 17731, "vmMs": 0.7719} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 20.823 | {"attempt": 53871, "frameMs": 20.164, "milliseconds": 20.8232, "offset": 792, "script": 17731, "vmMs": 0.6591} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 16.682 | {"attempt": 55669, "frameMs": 15.389, "milliseconds": 16.6817, "offset": 792, "script": 17731, "vmMs": 1.2924} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 16.678 | {"attempt": 56101, "frameMs": 15.8613, "milliseconds": 16.6781, "offset": 792, "script": 17731, "vmMs": 0.8167} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 16.842 | {"attempt": 59200, "frameMs": 15.7399, "milliseconds": 16.8423, "offset": 792, "script": 17731, "vmMs": 1.1023} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 16.866 | {"attempt": 59570, "frameMs": 15.6969, "milliseconds": 16.8664, "offset": 792, "script": 17731, "vmMs": 1.1694} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.939 | {"attempt": 62261, "frameMs": 17.2027, "milliseconds": 17.9393, "offset": 792, "script": 17731, "vmMs": 0.7364} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 19.426 | {"attempt": 64611, "frameMs": 18.5895, "milliseconds": 19.4256, "offset": 792, "script": 17731, "vmMs": 0.836} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 19.598 | {"attempt": 65010, "frameMs": 18.7996, "milliseconds": 19.5977, "offset": 792, "script": 17731, "vmMs": 0.798} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 21.564 | {"attempt": 66301, "frameMs": 20.7171, "milliseconds": 21.564, "offset": 792, "script": 17731, "vmMs": 0.8468} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 20.855 | {"attempt": 70449, "frameMs": 20.0447, "milliseconds": 20.855, "offset": 792, "script": 17731, "vmMs": 0.8102} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 26.090 | {"attempt": 81518, "frameMs": 9.2025, "milliseconds": 26.09, "offset": 9936, "script": 17733, "vmMs": 16.8873} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 29.561 | {"attempt": 90355, "frameMs": 0.0171, "milliseconds": 29.561, "offset": 2760, "script": 17738, "vmMs": 29.5439} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 16.939 | {"attempt": 106192, "frameMs": 0.0119, "milliseconds": 16.939, "offset": 2760, "script": 17738, "vmMs": 16.927} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.458 | {"attempt": 120098, "frameMs": 17.436, "milliseconds": 17.4576, "offset": 536348, "script": 109, "vmMs": 0.0216} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.783 | {"attempt": 128251, "frameMs": 18.7489, "milliseconds": 18.7834, "offset": 13776, "script": 109, "vmMs": 0.0344} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.755 | {"attempt": 141474, "frameMs": 17.7402, "milliseconds": 17.7552, "offset": 18092, "script": 109, "vmMs": 0.0149} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 19.353 | {"attempt": 163638, "frameMs": 0.0135, "milliseconds": 19.3527, "offset": 20912, "script": 109, "vmMs": 19.3392} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.637 | {"attempt": 191098, "frameMs": 17.5788, "milliseconds": 17.6367, "offset": 40684, "script": 109, "vmMs": 0.0578} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.152 | {"attempt": 191829, "frameMs": 17.0872, "milliseconds": 17.1522, "offset": 41124, "script": 109, "vmMs": 0.0649} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.451 | {"attempt": 199435, "frameMs": 17.4117, "milliseconds": 17.4509, "offset": 45004, "script": 109, "vmMs": 0.039} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 28.005 | {"attempt": 202083, "frameMs": 27.9837, "milliseconds": 28.0053, "offset": 536348, "script": 109, "vmMs": 0.0215} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.893 | {"attempt": 206160, "frameMs": 18.8565, "milliseconds": 18.8931, "offset": 49428, "script": 109, "vmMs": 0.0365} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 34.480 | {"attempt": 221317, "frameMs": 4.9167, "milliseconds": 34.4795, "offset": 536348, "script": 109, "vmMs": 29.5627} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 22.880 | {"attempt": 254979, "frameMs": 22.8477, "milliseconds": 22.88, "offset": 75344, "script": 109, "vmMs": 0.0322} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.324 | {"attempt": 255422, "frameMs": 18.2831, "milliseconds": 18.3242, "offset": 75376, "script": 109, "vmMs": 0.041} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 29.274 | {"attempt": 258468, "frameMs": 8.1613, "milliseconds": 29.2737, "offset": 1760, "script": 17525, "vmMs": 21.1123} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 1647.628 | {"attempt": 258557, "frameMs": 25.1676, "milliseconds": 1647.6278, "offset": 107724, "script": 11543, "vmMs": 1622.4601} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.064 | {"attempt": 259515, "frameMs": 18.0334, "milliseconds": 18.0635, "offset": 12064, "script": 11543, "vmMs": 0.0299} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.593 | {"attempt": 260057, "frameMs": 18.5532, "milliseconds": 18.5925, "offset": 12472, "script": 11543, "vmMs": 0.0392} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 19.613 | {"attempt": 260079, "frameMs": 19.5662, "milliseconds": 19.6127, "offset": 12472, "script": 11543, "vmMs": 0.0463} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 27.931 | {"attempt": 261741, "frameMs": 27.8924, "milliseconds": 27.9306, "offset": 13392, "script": 11543, "vmMs": 0.0381} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 29.984 | {"attempt": 262077, "frameMs": 29.6135, "milliseconds": 29.9844, "offset": 107724, "script": 11543, "vmMs": 0.3708} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 28.282 | {"attempt": 262078, "frameMs": 28.2352, "milliseconds": 28.282, "offset": 107724, "script": 11543, "vmMs": 0.0464} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 20.707 | {"attempt": 262085, "frameMs": 20.6548, "milliseconds": 20.707, "offset": 107724, "script": 11543, "vmMs": 0.0521} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.730 | {"attempt": 262104, "frameMs": 18.6925, "milliseconds": 18.7302, "offset": 13936, "script": 11543, "vmMs": 0.0375} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.629 | {"attempt": 262115, "frameMs": 17.5911, "milliseconds": 17.6292, "offset": 13936, "script": 11543, "vmMs": 0.038} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 28.602 | {"attempt": 262473, "frameMs": 28.5619, "milliseconds": 28.6016, "offset": 14344, "script": 11543, "vmMs": 0.0395} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.167 | {"attempt": 262900, "frameMs": 18.0466, "milliseconds": 18.1673, "offset": 14516, "script": 11543, "vmMs": 0.1206} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.708 | {"attempt": 263799, "frameMs": 17.6712, "milliseconds": 17.7077, "offset": 14720, "script": 11543, "vmMs": 0.0364} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 21.843 | {"attempt": 265117, "frameMs": 21.8071, "milliseconds": 21.8433, "offset": 14956, "script": 11543, "vmMs": 0.0361} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.098 | {"attempt": 265644, "frameMs": 17.0606, "milliseconds": 17.0982, "offset": 15500, "script": 11543, "vmMs": 0.0375} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 20.520 | {"attempt": 268069, "frameMs": 20.4788, "milliseconds": 20.5201, "offset": 16956, "script": 11543, "vmMs": 0.0412} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.603 | {"attempt": 268721, "frameMs": 18.499, "milliseconds": 18.6031, "offset": 17160, "script": 11543, "vmMs": 0.104} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 19.719 | {"attempt": 268742, "frameMs": 19.6532, "milliseconds": 19.719, "offset": 17160, "script": 11543, "vmMs": 0.0657} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 20.301 | {"attempt": 269509, "frameMs": 20.228, "milliseconds": 20.3014, "offset": 17600, "script": 11543, "vmMs": 0.0732} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 16.741 | {"attempt": 269918, "frameMs": 16.7148, "milliseconds": 16.7407, "offset": 107724, "script": 11543, "vmMs": 0.0258} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 23.151 | {"attempt": 269965, "frameMs": 23.1144, "milliseconds": 23.1505, "offset": 18144, "script": 11543, "vmMs": 0.036} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.375 | {"attempt": 270375, "frameMs": 18.3342, "milliseconds": 18.3747, "offset": 18552, "script": 11543, "vmMs": 0.0404} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.278 | {"attempt": 270787, "frameMs": 17.2537, "milliseconds": 17.2777, "offset": 107724, "script": 11543, "vmMs": 0.0239} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 24.346 | {"attempt": 272853, "frameMs": 10.3368, "milliseconds": 24.3456, "offset": 860, "script": 17524, "vmMs": 14.0086} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 19.720 | {"attempt": 278972, "frameMs": 10.1878, "milliseconds": 19.7196, "offset": 7220, "script": 17524, "vmMs": 9.5317} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 21.691 | {"attempt": 279004, "frameMs": 8.9056, "milliseconds": 21.6911, "offset": 152240, "script": 17735, "vmMs": 12.7854} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 34.020 | {"attempt": 287080, "frameMs": 0.01, "milliseconds": 34.0204, "offset": 202896, "script": 17735, "vmMs": 34.0103} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 106.106 | {"attempt": 287097, "frameMs": 9.2239, "milliseconds": 106.1059, "offset": 28256, "script": 11684, "vmMs": 96.8819} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.469 | {"attempt": 287120, "frameMs": 17.4467, "milliseconds": 17.4694, "offset": 28256, "script": 11684, "vmMs": 0.0226} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 21.834 | {"attempt": 288522, "frameMs": 21.8071, "milliseconds": 21.8337, "offset": 28256, "script": 11684, "vmMs": 0.0265} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.915 | {"attempt": 289358, "frameMs": 0.0076, "milliseconds": 18.915, "offset": 3272, "script": 53, "vmMs": 18.9073} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.149 | {"attempt": 330607, "frameMs": 0.0119, "milliseconds": 17.1488, "offset": 3272, "script": 53, "vmMs": 17.1368} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.341 | {"attempt": 349607, "frameMs": 0.0141, "milliseconds": 17.3412, "offset": 3272, "script": 53, "vmMs": 17.327} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.231 | {"attempt": 362387, "frameMs": 0.0094, "milliseconds": 18.2307, "offset": 3272, "script": 53, "vmMs": 18.2213} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 20.456 | {"attempt": 372020, "frameMs": 0.0115, "milliseconds": 20.4557, "offset": 3272, "script": 53, "vmMs": 20.4441} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 24.736 | {"attempt": 387982, "frameMs": 0.0122, "milliseconds": 24.7362, "offset": 3272, "script": 53, "vmMs": 24.724} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.258 | {"attempt": 532730, "frameMs": 0.0129, "milliseconds": 18.2581, "offset": 3272, "script": 53, "vmMs": 18.2451} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.538 | {"attempt": 533832, "frameMs": 0.0125, "milliseconds": 17.5381, "offset": 3272, "script": 53, "vmMs": 17.5255} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 22.023 | {"attempt": 536706, "frameMs": 0.0118, "milliseconds": 22.0229, "offset": 3272, "script": 53, "vmMs": 22.0111} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.418 | {"attempt": 538226, "frameMs": 0.0111, "milliseconds": 17.4183, "offset": 3272, "script": 53, "vmMs": 17.4072} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 18.125 | {"attempt": 538227, "frameMs": 0.0111, "milliseconds": 18.1246, "offset": 3272, "script": 53, "vmMs": 18.1134} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 29.475 | {"attempt": 538634, "frameMs": 0.0115, "milliseconds": 29.4748, "offset": 3272, "script": 53, "vmMs": 29.4632} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 17.684 | {"attempt": 539112, "frameMs": 0.0166, "milliseconds": 17.6837, "offset": 3272, "script": 53, "vmMs": 17.667} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 89.156 | {"attempt": 1, "frameMs": 28.165, "milliseconds": 89.1564, "offset": 652, "script": 17731, "vmMs": 60.9899} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.335 | {"attempt": 86961, "frameMs": 7.5557, "milliseconds": 25.3348, "offset": 9936, "script": 17733, "vmMs": 17.779} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.827 | {"attempt": 94685, "frameMs": 0.013, "milliseconds": 25.8272, "offset": 2760, "script": 17738, "vmMs": 25.8141} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.401 | {"attempt": 108636, "frameMs": 0.0118, "milliseconds": 19.4012, "offset": 2760, "script": 17738, "vmMs": 19.3893} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.185 | {"attempt": 121549, "frameMs": 22.1599, "milliseconds": 22.1847, "offset": 536348, "script": 109, "vmMs": 0.0247} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.016 | {"attempt": 121736, "frameMs": 4.7387, "milliseconds": 22.0161, "offset": 536348, "script": 109, "vmMs": 17.2773} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.472 | {"attempt": 175005, "frameMs": 18.4484, "milliseconds": 18.4717, "offset": 536348, "script": 109, "vmMs": 0.0232} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.959 | {"attempt": 175393, "frameMs": 20.923, "milliseconds": 20.9592, "offset": 27272, "script": 109, "vmMs": 0.0361} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.513 | {"attempt": 175883, "frameMs": 23.4676, "milliseconds": 23.5126, "offset": 27680, "script": 109, "vmMs": 0.0449} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.925 | {"attempt": 179119, "frameMs": 17.8901, "milliseconds": 17.925, "offset": 29512, "script": 109, "vmMs": 0.0348} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.817 | {"attempt": 184989, "frameMs": 22.7932, "milliseconds": 22.8168, "offset": 36116, "script": 109, "vmMs": 0.0235} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.189 | {"attempt": 189233, "frameMs": 22.3323, "milliseconds": 23.189, "offset": 42432, "script": 109, "vmMs": 0.8566} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.242 | {"attempt": 193545, "frameMs": 18.21, "milliseconds": 18.2419, "offset": 43632, "script": 109, "vmMs": 0.0318} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.220 | {"attempt": 225252, "frameMs": 18.1824, "milliseconds": 18.2198, "offset": 63732, "script": 109, "vmMs": 0.0374} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.876 | {"attempt": 226589, "frameMs": 16.8378, "milliseconds": 16.8761, "offset": 64580, "script": 109, "vmMs": 0.0382} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.130 | {"attempt": 239740, "frameMs": 18.0848, "milliseconds": 18.1298, "offset": 70184, "script": 109, "vmMs": 0.0449} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.764 | {"attempt": 245045, "frameMs": 19.7363, "milliseconds": 19.7642, "offset": 536348, "script": 109, "vmMs": 0.0278} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.063 | {"attempt": 245429, "frameMs": 21.0012, "milliseconds": 21.063, "offset": 72700, "script": 109, "vmMs": 0.0617} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 28.168 | {"attempt": 245455, "frameMs": 28.1078, "milliseconds": 28.1684, "offset": 72700, "script": 109, "vmMs": 0.0605} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 29.747 | {"attempt": 254509, "frameMs": 8.4913, "milliseconds": 29.7471, "offset": 1760, "script": 17525, "vmMs": 21.2556} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 1447.372 | {"attempt": 254595, "frameMs": 29.4283, "milliseconds": 1447.3719, "offset": 107724, "script": 11543, "vmMs": 1417.9435} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.052 | {"attempt": 261578, "frameMs": 17.0289, "milliseconds": 17.0523, "offset": 107724, "script": 11543, "vmMs": 0.0233} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.976 | {"attempt": 268039, "frameMs": 11.102, "milliseconds": 24.9763, "offset": 860, "script": 17524, "vmMs": 13.8741} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.525 | {"attempt": 274065, "frameMs": 9.7824, "milliseconds": 19.525, "offset": 7220, "script": 17524, "vmMs": 9.7425} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.620 | {"attempt": 274096, "frameMs": 9.5052, "milliseconds": 20.6198, "offset": 152240, "script": 17735, "vmMs": 11.1145} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 36.131 | {"attempt": 282036, "frameMs": 0.0105, "milliseconds": 36.1311, "offset": 202896, "script": 17735, "vmMs": 36.1206} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.809 | {"attempt": 282051, "frameMs": 0.0164, "milliseconds": 16.8092, "offset": 202896, "script": 17735, "vmMs": 16.7928} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 76.105 | {"attempt": 282052, "frameMs": 8.9389, "milliseconds": 76.105, "offset": 28256, "script": 11684, "vmMs": 67.166} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.157 | {"attempt": 282100, "frameMs": 25.1142, "milliseconds": 25.1565, "offset": 10744, "script": 11684, "vmMs": 0.0422} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.871 | {"attempt": 282600, "frameMs": 18.8352, "milliseconds": 18.8709, "offset": 11152, "script": 11684, "vmMs": 0.0356} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.721 | {"attempt": 282631, "frameMs": 23.6865, "milliseconds": 23.7207, "offset": 11152, "script": 11684, "vmMs": 0.0341} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.245 | {"attempt": 282996, "frameMs": 19.2091, "milliseconds": 19.2454, "offset": 11184, "script": 11684, "vmMs": 0.0362} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.545 | {"attempt": 284435, "frameMs": 0.0135, "milliseconds": 18.5446, "offset": 1656, "script": 17623, "vmMs": 18.531} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.845 | {"attempt": 284466, "frameMs": 0.0079, "milliseconds": 18.845, "offset": 3272, "script": 53, "vmMs": 18.8371} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.787 | {"attempt": 287297, "frameMs": 0.01, "milliseconds": 24.7868, "offset": 2304, "script": 17623, "vmMs": 24.7767} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.561 | {"attempt": 287319, "frameMs": 0.0213, "milliseconds": 19.561, "offset": 1504, "script": 17623, "vmMs": 19.5395} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.407 | {"attempt": 287331, "frameMs": 0.0278, "milliseconds": 17.4072, "offset": 1504, "script": 17623, "vmMs": 17.3792} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 30.090 | {"attempt": 287339, "frameMs": 9.1555, "milliseconds": 30.0897, "offset": 28256, "script": 11684, "vmMs": 20.9341} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.888 | {"attempt": 290144, "frameMs": 18.8515, "milliseconds": 18.8878, "offset": 14920, "script": 11684, "vmMs": 0.0362} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.457 | {"attempt": 296743, "frameMs": 0.0135, "milliseconds": 17.4568, "offset": 19936, "script": 17735, "vmMs": 17.4433} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.976 | {"attempt": 296760, "frameMs": 13.0518, "milliseconds": 16.9757, "offset": 116288, "script": 17735, "vmMs": 3.9238} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 78.271 | {"attempt": 296790, "frameMs": 9.5034, "milliseconds": 78.2714, "offset": 116288, "script": 17735, "vmMs": 68.7678} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 45.535 | {"attempt": 296820, "frameMs": 10.9591, "milliseconds": 45.5352, "offset": 116288, "script": 17735, "vmMs": 34.576} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.480 | {"attempt": 296851, "frameMs": 9.6855, "milliseconds": 23.4799, "offset": 85488, "script": 17735, "vmMs": 13.7943} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.396 | {"attempt": 296872, "frameMs": 9.6806, "milliseconds": 19.3964, "offset": 161824, "script": 17735, "vmMs": 9.7157} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.576 | {"attempt": 296874, "frameMs": 8.8117, "milliseconds": 24.5761, "offset": 152240, "script": 17735, "vmMs": 15.7643} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.457 | {"attempt": 304934, "frameMs": 10.4769, "milliseconds": 22.4568, "offset": 116288, "script": 17735, "vmMs": 11.9798} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 82.089 | {"attempt": 313439, "frameMs": 8.7669, "milliseconds": 82.0889, "offset": 116288, "script": 17735, "vmMs": 73.3219} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 53.422 | {"attempt": 313467, "frameMs": 8.6349, "milliseconds": 53.4216, "offset": 85488, "script": 17735, "vmMs": 44.7866} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.295 | {"attempt": 313489, "frameMs": 9.55, "milliseconds": 21.2949, "offset": 161824, "script": 17735, "vmMs": 11.7447} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.088 | {"attempt": 313491, "frameMs": 9.8378, "milliseconds": 25.0884, "offset": 152240, "script": 17735, "vmMs": 15.2505} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.390 | {"attempt": 351930, "frameMs": 0.0167, "milliseconds": 17.3901, "offset": 21124, "script": 17735, "vmMs": 17.3733} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.311 | {"attempt": 367911, "frameMs": 18.2865, "milliseconds": 18.3106, "offset": 33004, "script": 17735, "vmMs": 0.0239} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.427 | {"attempt": 369138, "frameMs": 10.9599, "milliseconds": 23.427, "offset": 116288, "script": 17735, "vmMs": 12.467} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 28.784 | {"attempt": 369196, "frameMs": 0.0111, "milliseconds": 28.7837, "offset": 202896, "script": 17735, "vmMs": 28.7726} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 989.829 | {"attempt": 369212, "frameMs": 8.3986, "milliseconds": 989.8294, "offset": 64820, "script": 11685, "vmMs": 981.4307} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.425 | {"attempt": 371557, "frameMs": 0.0102, "milliseconds": 17.4247, "offset": 19936, "script": 17735, "vmMs": 17.4145} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 74.532 | {"attempt": 371574, "frameMs": 10.6423, "milliseconds": 74.532, "offset": 116288, "script": 17735, "vmMs": 63.8896} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 50.864 | {"attempt": 371604, "frameMs": 8.3564, "milliseconds": 50.8635, "offset": 85488, "script": 17735, "vmMs": 42.5071} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.405 | {"attempt": 371625, "frameMs": 10.0666, "milliseconds": 21.4047, "offset": 161824, "script": 17735, "vmMs": 11.338} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.091 | {"attempt": 371627, "frameMs": 9.8322, "milliseconds": 25.0908, "offset": 152240, "script": 17735, "vmMs": 15.2584} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.286 | {"attempt": 387469, "frameMs": 12.5542, "milliseconds": 24.2862, "offset": 50576, "script": 17735, "vmMs": 11.7319} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 83.123 | {"attempt": 387471, "frameMs": 10.7124, "milliseconds": 83.123, "offset": 116288, "script": 17735, "vmMs": 72.4105} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.901 | {"attempt": 387472, "frameMs": 18.876, "milliseconds": 18.9009, "offset": 116288, "script": 17735, "vmMs": 0.0248} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 58.967 | {"attempt": 387529, "frameMs": 11.1327, "milliseconds": 58.9665, "offset": 85488, "script": 17735, "vmMs": 47.8337} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.240 | {"attempt": 387550, "frameMs": 11.2344, "milliseconds": 21.2402, "offset": 161824, "script": 17735, "vmMs": 10.0056} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.535 | {"attempt": 387552, "frameMs": 9.7221, "milliseconds": 25.5353, "offset": 152240, "script": 17735, "vmMs": 15.8131} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.672 | {"attempt": 429515, "frameMs": 11.8777, "milliseconds": 24.672, "offset": 116288, "script": 17735, "vmMs": 12.7942} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.431 | {"attempt": 429520, "frameMs": 23.4084, "milliseconds": 23.4312, "offset": 116288, "script": 17735, "vmMs": 0.0227} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.456 | {"attempt": 429536, "frameMs": 20.4309, "milliseconds": 20.4557, "offset": 116288, "script": 17735, "vmMs": 0.0247} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 28.259 | {"attempt": 429540, "frameMs": 10.2693, "milliseconds": 28.2595, "offset": 5104, "script": 13375, "vmMs": 17.99} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.303 | {"attempt": 433524, "frameMs": 0.0105, "milliseconds": 23.3028, "offset": 2240, "script": 17534, "vmMs": 23.2922} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.175 | {"attempt": 538381, "frameMs": 0.0121, "milliseconds": 17.1752, "offset": 2240, "script": 17534, "vmMs": 17.163} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 39.209 | {"attempt": 542685, "frameMs": 0.0121, "milliseconds": 39.2092, "offset": 202896, "script": 17735, "vmMs": 39.197} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.438 | {"attempt": 542696, "frameMs": 0.0122, "milliseconds": 18.4376, "offset": 202896, "script": 17735, "vmMs": 18.4254} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 240.699 | {"attempt": 542697, "frameMs": 15.509, "milliseconds": 240.6991, "offset": 63128, "script": 11703, "vmMs": 225.19} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 73.094 | {"attempt": 548433, "frameMs": 11.9502, "milliseconds": 73.0945, "offset": 116288, "script": 17735, "vmMs": 61.1442} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 44.489 | {"attempt": 548493, "frameMs": 9.4306, "milliseconds": 44.4889, "offset": 116288, "script": 17735, "vmMs": 35.0581} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.346 | {"attempt": 548524, "frameMs": 8.8506, "milliseconds": 22.3463, "offset": 85488, "script": 17735, "vmMs": 13.4956} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.041 | {"attempt": 548545, "frameMs": 9.8146, "milliseconds": 19.0408, "offset": 161824, "script": 17735, "vmMs": 9.2261} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.961 | {"attempt": 548547, "frameMs": 9.7034, "milliseconds": 24.961, "offset": 152240, "script": 17735, "vmMs": 15.2575} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.409 | {"attempt": 564077, "frameMs": 10.2344, "milliseconds": 22.4093, "offset": 50576, "script": 17735, "vmMs": 12.1747} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.564 | {"attempt": 635906, "frameMs": 0.0113, "milliseconds": 17.5644, "offset": 2240, "script": 17534, "vmMs": 17.553} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 119.252 | {"attempt": 636009, "frameMs": 10.9159, "milliseconds": 119.2516, "offset": 116288, "script": 17735, "vmMs": 108.3356} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.430 | {"attempt": 636034, "frameMs": 24.4079, "milliseconds": 24.4303, "offset": 116288, "script": 17735, "vmMs": 0.0223} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 65.080 | {"attempt": 636051, "frameMs": 10.8339, "milliseconds": 65.0804, "offset": 116288, "script": 17735, "vmMs": 54.2463} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 35.831 | {"attempt": 636072, "frameMs": 10.799, "milliseconds": 35.8312, "offset": 85488, "script": 17735, "vmMs": 25.0322} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.158 | {"attempt": 636087, "frameMs": 11.1023, "milliseconds": 24.1581, "offset": 161824, "script": 17735, "vmMs": 13.0557} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 38.484 | {"attempt": 636089, "frameMs": 11.2619, "milliseconds": 38.4845, "offset": 152240, "script": 17735, "vmMs": 27.2225} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.975 | {"attempt": 636091, "frameMs": 0.0094, "milliseconds": 17.9754, "offset": 21124, "script": 17735, "vmMs": 17.966} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 28.262 | {"attempt": 675575, "frameMs": 13.3342, "milliseconds": 28.262, "offset": 116288, "script": 17735, "vmMs": 14.9277} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 26.317 | {"attempt": 675661, "frameMs": 0.0099, "milliseconds": 26.3174, "offset": 202896, "script": 17735, "vmMs": 26.3075} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.394 | {"attempt": 678009, "frameMs": 0.0106, "milliseconds": 18.3938, "offset": 19936, "script": 17735, "vmMs": 18.3832} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 74.591 | {"attempt": 678026, "frameMs": 9.8473, "milliseconds": 74.5911, "offset": 116288, "script": 17735, "vmMs": 64.7437} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 53.258 | {"attempt": 678085, "frameMs": 8.1083, "milliseconds": 53.2584, "offset": 85488, "script": 17735, "vmMs": 45.15} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.319 | {"attempt": 678107, "frameMs": 9.6872, "milliseconds": 20.3194, "offset": 161824, "script": 17735, "vmMs": 10.6321} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 26.139 | {"attempt": 678128, "frameMs": 9.8687, "milliseconds": 26.1388, "offset": 152240, "script": 17735, "vmMs": 16.27} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.081 | {"attempt": 694351, "frameMs": 10.1156, "milliseconds": 20.0811, "offset": 50576, "script": 17735, "vmMs": 9.9654} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 74.466 | {"attempt": 694353, "frameMs": 9.5794, "milliseconds": 74.4661, "offset": 116288, "script": 17735, "vmMs": 64.8865} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 26.042 | {"attempt": 694383, "frameMs": 10.0786, "milliseconds": 26.0424, "offset": 116288, "script": 17735, "vmMs": 15.9637} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 44.377 | {"attempt": 694444, "frameMs": 9.1523, "milliseconds": 44.3765, "offset": 116288, "script": 17735, "vmMs": 35.224} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.945 | {"attempt": 694474, "frameMs": 9.5382, "milliseconds": 22.9446, "offset": 85488, "script": 17735, "vmMs": 13.4063} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.569 | {"attempt": 694495, "frameMs": 9.8191, "milliseconds": 21.5692, "offset": 161824, "script": 17735, "vmMs": 11.75} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.700 | {"attempt": 694497, "frameMs": 9.86, "milliseconds": 25.7002, "offset": 152240, "script": 17735, "vmMs": 15.8401} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.707 | {"attempt": 753418, "frameMs": 0.0112, "milliseconds": 16.7069, "offset": 1420, "script": 17535, "vmMs": 16.6957} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 33.748 | {"attempt": 758167, "frameMs": 12.6067, "milliseconds": 33.7475, "offset": 116288, "script": 17735, "vmMs": 21.1407} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.683 | {"attempt": 758225, "frameMs": 0.0101, "milliseconds": 25.6835, "offset": 202896, "script": 17735, "vmMs": 25.6733} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.257 | {"attempt": 759369, "frameMs": 17.2204, "milliseconds": 17.2573, "offset": 19456, "script": 11685, "vmMs": 0.0368} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.881 | {"attempt": 760219, "frameMs": 16.8426, "milliseconds": 16.8813, "offset": 19896, "script": 11685, "vmMs": 0.0386} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.202 | {"attempt": 760239, "frameMs": 17.1645, "milliseconds": 17.202, "offset": 19896, "script": 11685, "vmMs": 0.0374} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.977 | {"attempt": 760258, "frameMs": 25.9389, "milliseconds": 25.9767, "offset": 19896, "script": 11685, "vmMs": 0.0377} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.970 | {"attempt": 760581, "frameMs": 17.9355, "milliseconds": 17.9702, "offset": 19928, "script": 11685, "vmMs": 0.0346} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.279 | {"attempt": 764185, "frameMs": 24.2341, "milliseconds": 24.2785, "offset": 24572, "script": 11685, "vmMs": 0.0443} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 31.898 | {"attempt": 764997, "frameMs": 31.8729, "milliseconds": 31.8983, "offset": 25248, "script": 11685, "vmMs": 0.0253} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.831 | {"attempt": 765017, "frameMs": 21.8095, "milliseconds": 21.8313, "offset": 25248, "script": 11685, "vmMs": 0.0217} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.588 | {"attempt": 765039, "frameMs": 0.0131, "milliseconds": 17.5881, "offset": 19936, "script": 17735, "vmMs": 17.5749} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 503.317 | {"attempt": 765074, "frameMs": 11.515, "milliseconds": 503.317, "offset": 56008, "script": 11754, "vmMs": 491.8019} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.901 | {"attempt": 767543, "frameMs": 0.0119, "milliseconds": 17.9013, "offset": 1656, "script": 17623, "vmMs": 17.8893} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.498 | {"attempt": 767584, "frameMs": 0.0112, "milliseconds": 19.4976, "offset": 3272, "script": 53, "vmMs": 19.4863} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.564 | {"attempt": 769751, "frameMs": 0.0074, "milliseconds": 24.5637, "offset": 2304, "script": 17623, "vmMs": 24.5562} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.667 | {"attempt": 769773, "frameMs": 0.0135, "milliseconds": 18.667, "offset": 1504, "script": 17623, "vmMs": 18.6535} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 28.889 | {"attempt": 769793, "frameMs": 9.5048, "milliseconds": 28.8885, "offset": 56008, "script": 11754, "vmMs": 19.3835} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.904 | {"attempt": 771090, "frameMs": 16.8691, "milliseconds": 16.904, "offset": 56008, "script": 11754, "vmMs": 0.0348} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.342 | {"attempt": 774145, "frameMs": 22.3054, "milliseconds": 22.342, "offset": 17232, "script": 11754, "vmMs": 0.0365} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 23.605 | {"attempt": 774557, "frameMs": 23.5687, "milliseconds": 23.6051, "offset": 17640, "script": 11754, "vmMs": 0.0363} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.788 | {"attempt": 783359, "frameMs": 0.0122, "milliseconds": 19.7881, "offset": 1656, "script": 17623, "vmMs": 19.7759} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.948 | {"attempt": 783377, "frameMs": 0.0135, "milliseconds": 19.9476, "offset": 1656, "script": 17623, "vmMs": 19.934} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.160 | {"attempt": 783400, "frameMs": 0.0099, "milliseconds": 22.1604, "offset": 3272, "script": 53, "vmMs": 22.1504} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 26.498 | {"attempt": 785661, "frameMs": 0.0147, "milliseconds": 26.4981, "offset": 2304, "script": 17623, "vmMs": 26.4834} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.971 | {"attempt": 785683, "frameMs": 0.0113, "milliseconds": 21.9708, "offset": 1504, "script": 17623, "vmMs": 21.9594} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 28.091 | {"attempt": 785703, "frameMs": 8.5887, "milliseconds": 28.0913, "offset": 24416, "script": 11754, "vmMs": 19.5025} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.875 | {"attempt": 789446, "frameMs": 22.8471, "milliseconds": 22.8746, "offset": 56008, "script": 11754, "vmMs": 0.0274} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.976 | {"attempt": 789457, "frameMs": 17.9471, "milliseconds": 17.9755, "offset": 56008, "script": 11754, "vmMs": 0.0283} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.234 | {"attempt": 789461, "frameMs": 20.1938, "milliseconds": 20.2337, "offset": 18656, "script": 11754, "vmMs": 0.0398} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.763 | {"attempt": 789870, "frameMs": 16.7208, "milliseconds": 16.7626, "offset": 19064, "script": 11754, "vmMs": 0.0417} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.988 | {"attempt": 791333, "frameMs": 19.9446, "milliseconds": 19.9875, "offset": 19944, "script": 11754, "vmMs": 0.0429} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.623 | {"attempt": 791939, "frameMs": 19.5831, "milliseconds": 19.623, "offset": 20384, "script": 11754, "vmMs": 0.0398} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.333 | {"attempt": 795723, "frameMs": 0.0125, "milliseconds": 17.333, "offset": 1656, "script": 17623, "vmMs": 17.3204} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.604 | {"attempt": 795764, "frameMs": 0.0129, "milliseconds": 19.6044, "offset": 3272, "script": 53, "vmMs": 19.5915} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.191 | {"attempt": 797978, "frameMs": 0.0091, "milliseconds": 25.1912, "offset": 2304, "script": 17623, "vmMs": 25.1821} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.852 | {"attempt": 798000, "frameMs": 0.0122, "milliseconds": 18.8524, "offset": 1504, "script": 17623, "vmMs": 18.8402} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 33.284 | {"attempt": 798020, "frameMs": 11.4533, "milliseconds": 33.2842, "offset": 56008, "script": 11754, "vmMs": 21.8307} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.317 | {"attempt": 798041, "frameMs": 18.2949, "milliseconds": 18.3174, "offset": 56008, "script": 11754, "vmMs": 0.0224} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.069 | {"attempt": 799024, "frameMs": 0.0135, "milliseconds": 18.0691, "offset": 19936, "script": 17735, "vmMs": 18.0555} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16552.972 | {"attempt": 799041, "frameMs": 13.5267, "milliseconds": 16552.9716, "offset": 16268, "script": 17551, "vmMs": 16539.4448} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.666 | {"attempt": 799207, "frameMs": 0.0152, "milliseconds": 20.6655, "offset": 62088, "script": 17551, "vmMs": 20.6502} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.905 | {"attempt": 805586, "frameMs": 0.0259, "milliseconds": 16.9051, "offset": 62088, "script": 17551, "vmMs": 16.8792} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.768 | {"attempt": 805588, "frameMs": 0.0223, "milliseconds": 16.7683, "offset": 62088, "script": 17551, "vmMs": 16.7459} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.752 | {"attempt": 805592, "frameMs": 0.0264, "milliseconds": 16.7521, "offset": 62088, "script": 17551, "vmMs": 16.7257} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.830 | {"attempt": 805614, "frameMs": 0.012, "milliseconds": 16.83, "offset": 62088, "script": 17551, "vmMs": 16.8179} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.121 | {"attempt": 805616, "frameMs": 0.0121, "milliseconds": 19.1207, "offset": 62088, "script": 17551, "vmMs": 19.1086} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.616 | {"attempt": 805623, "frameMs": 0.0135, "milliseconds": 17.6163, "offset": 62088, "script": 17551, "vmMs": 17.6027} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.480 | {"attempt": 805634, "frameMs": 0.0133, "milliseconds": 17.4805, "offset": 62088, "script": 17551, "vmMs": 17.4672} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.778 | {"attempt": 811302, "frameMs": 0.0127, "milliseconds": 17.7778, "offset": 62088, "script": 17551, "vmMs": 17.7651} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.796 | {"attempt": 811304, "frameMs": 0.0134, "milliseconds": 16.7958, "offset": 62088, "script": 17551, "vmMs": 16.7824} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.491 | {"attempt": 811315, "frameMs": 0.0134, "milliseconds": 17.4912, "offset": 62088, "script": 17551, "vmMs": 17.4778} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.941 | {"attempt": 811323, "frameMs": 0.03, "milliseconds": 16.9413, "offset": 62088, "script": 17551, "vmMs": 16.9112} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.890 | {"attempt": 811329, "frameMs": 0.0186, "milliseconds": 16.8903, "offset": 62088, "script": 17551, "vmMs": 16.8716} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.554 | {"attempt": 811336, "frameMs": 0.0143, "milliseconds": 18.5544, "offset": 62088, "script": 17551, "vmMs": 18.54} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.740 | {"attempt": 811348, "frameMs": 0.0143, "milliseconds": 16.7401, "offset": 62088, "script": 17551, "vmMs": 16.7257} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.669 | {"attempt": 811353, "frameMs": 0.0155, "milliseconds": 17.6688, "offset": 62088, "script": 17551, "vmMs": 17.6532} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.741 | {"attempt": 816914, "frameMs": 0.0183, "milliseconds": 16.7406, "offset": 62088, "script": 17551, "vmMs": 16.7223} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.107 | {"attempt": 816920, "frameMs": 0.0084, "milliseconds": 18.1066, "offset": 62088, "script": 17551, "vmMs": 18.0981} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.912 | {"attempt": 816932, "frameMs": 0.0258, "milliseconds": 16.9119, "offset": 62088, "script": 17551, "vmMs": 16.886} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.326 | {"attempt": 816936, "frameMs": 0.0117, "milliseconds": 21.3255, "offset": 62088, "script": 17551, "vmMs": 21.3137} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 17.399 | {"attempt": 816944, "frameMs": 0.0135, "milliseconds": 17.3988, "offset": 62088, "script": 17551, "vmMs": 17.3852} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.702 | {"attempt": 816967, "frameMs": 0.0121, "milliseconds": 16.7016, "offset": 62088, "script": 17551, "vmMs": 16.6895} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 21.926 | {"attempt": 816970, "frameMs": 21.9017, "milliseconds": 21.9259, "offset": 53564, "script": 17551, "vmMs": 0.024} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 44.689 | {"attempt": 816997, "frameMs": 0.0139, "milliseconds": 44.6889, "offset": 2104, "script": 13376, "vmMs": 44.6749} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 31.101 | {"attempt": 816998, "frameMs": 0.0138, "milliseconds": 31.1006, "offset": 2104, "script": 13376, "vmMs": 31.0867} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 32.951 | {"attempt": 816999, "frameMs": 0.0138, "milliseconds": 32.9514, "offset": 2104, "script": 13376, "vmMs": 32.9375} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 31.093 | {"attempt": 817000, "frameMs": 0.0121, "milliseconds": 31.0931, "offset": 2104, "script": 13376, "vmMs": 31.081} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 44.671 | {"attempt": 817001, "frameMs": 0.0122, "milliseconds": 44.671, "offset": 2104, "script": 13376, "vmMs": 44.6588} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.346 | {"attempt": 817002, "frameMs": 0.013, "milliseconds": 20.3459, "offset": 2104, "script": 13376, "vmMs": 20.3329} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 33.052 | {"attempt": 817003, "frameMs": 0.0135, "milliseconds": 33.0516, "offset": 2104, "script": 13376, "vmMs": 33.0381} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 32.687 | {"attempt": 817004, "frameMs": 0.0137, "milliseconds": 32.6872, "offset": 2104, "script": 13376, "vmMs": 32.6734} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 31.860 | {"attempt": 817005, "frameMs": 0.0135, "milliseconds": 31.8601, "offset": 2104, "script": 13376, "vmMs": 31.8466} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 34.025 | {"attempt": 817006, "frameMs": 0.0137, "milliseconds": 34.0245, "offset": 2104, "script": 13376, "vmMs": 34.0107} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 32.196 | {"attempt": 817007, "frameMs": 0.0133, "milliseconds": 32.196, "offset": 2104, "script": 13376, "vmMs": 32.1827} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 28.735 | {"attempt": 817008, "frameMs": 0.0137, "milliseconds": 28.7349, "offset": 2104, "script": 13376, "vmMs": 28.7212} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 34.894 | {"attempt": 817009, "frameMs": 0.0209, "milliseconds": 34.8935, "offset": 2104, "script": 13376, "vmMs": 34.8725} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 31.232 | {"attempt": 817010, "frameMs": 0.0149, "milliseconds": 31.2315, "offset": 2104, "script": 13376, "vmMs": 31.2166} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 31.887 | {"attempt": 817011, "frameMs": 0.0136, "milliseconds": 31.887, "offset": 2104, "script": 13376, "vmMs": 31.8734} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 33.466 | {"attempt": 817012, "frameMs": 0.0132, "milliseconds": 33.4659, "offset": 2104, "script": 13376, "vmMs": 33.4526} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 32.104 | {"attempt": 817013, "frameMs": 0.0152, "milliseconds": 32.1042, "offset": 2104, "script": 13376, "vmMs": 32.0889} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 30.407 | {"attempt": 817014, "frameMs": 0.0137, "milliseconds": 30.4066, "offset": 2104, "script": 13376, "vmMs": 30.3929} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 32.626 | {"attempt": 817015, "frameMs": 0.0269, "milliseconds": 32.6261, "offset": 2104, "script": 13376, "vmMs": 32.5991} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 32.210 | {"attempt": 817016, "frameMs": 0.0143, "milliseconds": 32.2098, "offset": 2104, "script": 13376, "vmMs": 32.1955} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.729 | {"attempt": 819475, "frameMs": 0.0095, "milliseconds": 16.7292, "offset": 4436, "script": 13376, "vmMs": 16.7197} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 31.036 | {"attempt": 821486, "frameMs": 15.68, "milliseconds": 31.0356, "offset": 532, "script": 13378, "vmMs": 15.3555} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.178 | {"attempt": 821488, "frameMs": 19.1546, "milliseconds": 19.1777, "offset": 532, "script": 13378, "vmMs": 0.023} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 22.434 | {"attempt": 831965, "frameMs": 11.5472, "milliseconds": 22.4336, "offset": 9872, "script": 13378, "vmMs": 10.8863} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 101.896 | {"attempt": 832081, "frameMs": 9.5012, "milliseconds": 101.8962, "offset": 48268, "script": 11802, "vmMs": 92.3949} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.714 | {"attempt": 836285, "frameMs": 16.6907, "milliseconds": 16.7138, "offset": 48268, "script": 11802, "vmMs": 0.023} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 19.477 | {"attempt": 838332, "frameMs": 19.4393, "milliseconds": 19.4775, "offset": 15228, "script": 11802, "vmMs": 0.0381} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16.761 | {"attempt": 840547, "frameMs": 16.7181, "milliseconds": 16.7611, "offset": 16652, "script": 11802, "vmMs": 0.0429} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 18.711 | {"attempt": 841063, "frameMs": 0.0137, "milliseconds": 18.7112, "offset": 19936, "script": 17735, "vmMs": 18.6974} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 73.753 | {"attempt": 841101, "frameMs": 8.8975, "milliseconds": 73.7528, "offset": 116288, "script": 17735, "vmMs": 64.8552} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 24.121 | {"attempt": 841131, "frameMs": 9.7312, "milliseconds": 24.1209, "offset": 116288, "script": 17735, "vmMs": 14.3896} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 45.117 | {"attempt": 841193, "frameMs": 8.8813, "milliseconds": 45.1169, "offset": 85488, "script": 17735, "vmMs": 36.2355} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 20.440 | {"attempt": 841214, "frameMs": 9.4574, "milliseconds": 20.4399, "offset": 161824, "script": 17735, "vmMs": 10.9824} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 25.267 | {"attempt": 841216, "frameMs": 9.8429, "milliseconds": 25.2674, "offset": 152240, "script": 17735, "vmMs": 15.4244} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 79.018 | {"attempt": 1, "frameMs": 25.2666, "milliseconds": 79.018, "offset": 652, "script": 17731, "vmMs": 53.7497} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 27.100 | {"attempt": 89797, "frameMs": 7.4245, "milliseconds": 27.0997, "offset": 9936, "script": 17733, "vmMs": 19.6751} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.952 | {"attempt": 98833, "frameMs": 0.0105, "milliseconds": 29.9517, "offset": 2760, "script": 17738, "vmMs": 29.9412} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.743 | {"attempt": 114559, "frameMs": 0.01, "milliseconds": 18.7434, "offset": 2760, "script": 17738, "vmMs": 18.7334} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 23.068 | {"attempt": 174199, "frameMs": 20.7737, "milliseconds": 23.0677, "offset": 536348, "script": 109, "vmMs": 2.2939} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.578 | {"attempt": 178553, "frameMs": 18.5346, "milliseconds": 18.5783, "offset": 25980, "script": 109, "vmMs": 0.0435} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.521 | {"attempt": 179298, "frameMs": 18.4969, "milliseconds": 18.5214, "offset": 536348, "script": 109, "vmMs": 0.0244} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.199 | {"attempt": 179325, "frameMs": 21.1761, "milliseconds": 21.1993, "offset": 536348, "script": 109, "vmMs": 0.0231} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.947 | {"attempt": 188563, "frameMs": 21.9065, "milliseconds": 21.9474, "offset": 31920, "script": 109, "vmMs": 0.0407} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.019 | {"attempt": 189092, "frameMs": 21.9611, "milliseconds": 22.0189, "offset": 536348, "script": 109, "vmMs": 0.0577} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.551 | {"attempt": 189245, "frameMs": 18.5248, "milliseconds": 18.5506, "offset": 36116, "script": 109, "vmMs": 0.0257} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.754 | {"attempt": 189274, "frameMs": 16.7328, "milliseconds": 16.7538, "offset": 38912, "script": 109, "vmMs": 0.0209} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.184 | {"attempt": 200404, "frameMs": 19.1185, "milliseconds": 19.1843, "offset": 47064, "script": 109, "vmMs": 0.0657} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.995 | {"attempt": 201112, "frameMs": 20.9555, "milliseconds": 20.9946, "offset": 47504, "script": 109, "vmMs": 0.039} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.591 | {"attempt": 202882, "frameMs": 19.5517, "milliseconds": 19.5909, "offset": 48852, "script": 109, "vmMs": 0.039} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.531 | {"attempt": 203764, "frameMs": 16.3876, "milliseconds": 17.5307, "offset": 49428, "script": 109, "vmMs": 1.143} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.605 | {"attempt": 203791, "frameMs": 21.5542, "milliseconds": 21.6052, "offset": 49428, "script": 109, "vmMs": 0.0505} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.037 | {"attempt": 203815, "frameMs": 21.9987, "milliseconds": 22.0371, "offset": 49428, "script": 109, "vmMs": 0.0383} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.015 | {"attempt": 204546, "frameMs": 17.9823, "milliseconds": 18.0154, "offset": 49868, "script": 109, "vmMs": 0.033} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.925 | {"attempt": 204990, "frameMs": 17.886, "milliseconds": 17.9248, "offset": 50276, "script": 109, "vmMs": 0.0387} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.885 | {"attempt": 205371, "frameMs": 20.8191, "milliseconds": 20.8853, "offset": 50448, "script": 109, "vmMs": 0.0661} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.735 | {"attempt": 205398, "frameMs": 18.6544, "milliseconds": 18.7346, "offset": 50448, "script": 109, "vmMs": 0.0801} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 26.451 | {"attempt": 206589, "frameMs": 26.4124, "milliseconds": 26.4507, "offset": 51336, "script": 109, "vmMs": 0.0382} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 23.673 | {"attempt": 207586, "frameMs": 23.6329, "milliseconds": 23.6726, "offset": 52620, "script": 109, "vmMs": 0.0395} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.378 | {"attempt": 207995, "frameMs": 20.3435, "milliseconds": 20.3784, "offset": 53028, "script": 109, "vmMs": 0.0348} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.790 | {"attempt": 208661, "frameMs": 16.7595, "milliseconds": 16.7895, "offset": 536348, "script": 109, "vmMs": 0.0298} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.102 | {"attempt": 209105, "frameMs": 20.0678, "milliseconds": 20.1022, "offset": 54344, "script": 109, "vmMs": 0.0343} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 23.472 | {"attempt": 213910, "frameMs": 23.4344, "milliseconds": 23.472, "offset": 57756, "script": 109, "vmMs": 0.0375} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.840 | {"attempt": 214623, "frameMs": 20.8007, "milliseconds": 20.8404, "offset": 58388, "script": 109, "vmMs": 0.0396} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.473 | {"attempt": 214977, "frameMs": 21.4376, "milliseconds": 21.4734, "offset": 58420, "script": 109, "vmMs": 0.0357} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.974 | {"attempt": 243394, "frameMs": 21.9358, "milliseconds": 21.9743, "offset": 75172, "script": 109, "vmMs": 0.0384} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.672 | {"attempt": 243952, "frameMs": 17.6138, "milliseconds": 17.6722, "offset": 75344, "script": 109, "vmMs": 0.0583} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 31.281 | {"attempt": 247082, "frameMs": 9.7042, "milliseconds": 31.2807, "offset": 1760, "script": 17525, "vmMs": 21.5764} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 1556.927 | {"attempt": 247161, "frameMs": 24.7165, "milliseconds": 1556.9271, "offset": 107724, "script": 11543, "vmMs": 1532.2105} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.709 | {"attempt": 261432, "frameMs": 0.0109, "milliseconds": 18.7087, "offset": 19936, "script": 17735, "vmMs": 18.6977} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.712 | {"attempt": 261446, "frameMs": 0.012, "milliseconds": 16.712, "offset": 19936, "script": 17735, "vmMs": 16.7} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.691 | {"attempt": 261447, "frameMs": 11.5321, "milliseconds": 25.6912, "offset": 860, "script": 17524, "vmMs": 14.159} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.214 | {"attempt": 267443, "frameMs": 9.7535, "milliseconds": 19.2142, "offset": 7220, "script": 17524, "vmMs": 9.4607} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.745 | {"attempt": 267475, "frameMs": 8.93, "milliseconds": 19.7451, "offset": 152240, "script": 17735, "vmMs": 10.815} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 36.243 | {"attempt": 273077, "frameMs": 0.0414, "milliseconds": 36.2432, "offset": 202896, "script": 17735, "vmMs": 36.2017} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 83.649 | {"attempt": 273094, "frameMs": 10.3206, "milliseconds": 83.6486, "offset": 28256, "script": 11684, "vmMs": 73.3279} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.856 | {"attempt": 275061, "frameMs": 0.0344, "milliseconds": 16.8561, "offset": 1656, "script": 17623, "vmMs": 16.8217} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.497 | {"attempt": 275072, "frameMs": 0.0437, "milliseconds": 17.4965, "offset": 1656, "script": 17623, "vmMs": 17.4528} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.322 | {"attempt": 275102, "frameMs": 0.0324, "milliseconds": 21.3216, "offset": 3272, "script": 53, "vmMs": 21.2891} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.878 | {"attempt": 276439, "frameMs": 0.0369, "milliseconds": 25.878, "offset": 2304, "script": 17623, "vmMs": 25.8411} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.103 | {"attempt": 276461, "frameMs": 0.0381, "milliseconds": 20.1027, "offset": 1504, "script": 17623, "vmMs": 20.0645} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.826 | {"attempt": 276470, "frameMs": 0.0383, "milliseconds": 18.8255, "offset": 1504, "script": 17623, "vmMs": 18.7872} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.002 | {"attempt": 276481, "frameMs": 8.3931, "milliseconds": 29.002, "offset": 28256, "script": 11684, "vmMs": 20.6088} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.941 | {"attempt": 283533, "frameMs": 0.0431, "milliseconds": 16.9409, "offset": 19936, "script": 17735, "vmMs": 16.8978} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 82.623 | {"attempt": 283580, "frameMs": 9.3206, "milliseconds": 82.6234, "offset": 116288, "script": 17735, "vmMs": 73.3027} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 45.755 | {"attempt": 283608, "frameMs": 8.7739, "milliseconds": 45.7545, "offset": 116288, "script": 17735, "vmMs": 36.9806} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.302 | {"attempt": 283639, "frameMs": 8.8174, "milliseconds": 22.3024, "offset": 85488, "script": 17735, "vmMs": 13.4849} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.089 | {"attempt": 283661, "frameMs": 9.55, "milliseconds": 19.0892, "offset": 161824, "script": 17735, "vmMs": 9.5391} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 28.072 | {"attempt": 283663, "frameMs": 12.5004, "milliseconds": 28.0715, "offset": 152240, "script": 17735, "vmMs": 15.5711} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 23.695 | {"attempt": 290203, "frameMs": 10.992, "milliseconds": 23.6954, "offset": 116288, "script": 17735, "vmMs": 12.7033} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 79.475 | {"attempt": 296784, "frameMs": 8.2669, "milliseconds": 79.4751, "offset": 116288, "script": 17735, "vmMs": 71.2082} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 54.650 | {"attempt": 296816, "frameMs": 8.8044, "milliseconds": 54.6499, "offset": 85488, "script": 17735, "vmMs": 45.8454} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.773 | {"attempt": 296837, "frameMs": 10.321, "milliseconds": 20.7731, "offset": 161824, "script": 17735, "vmMs": 10.452} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 27.375 | {"attempt": 296839, "frameMs": 9.8311, "milliseconds": 27.3749, "offset": 152240, "script": 17735, "vmMs": 17.5437} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 26.061 | {"attempt": 340519, "frameMs": 12.814, "milliseconds": 26.0607, "offset": 116288, "script": 17735, "vmMs": 13.2467} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 30.498 | {"attempt": 340575, "frameMs": 0.0365, "milliseconds": 30.4984, "offset": 202896, "script": 17735, "vmMs": 30.4618} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 511.108 | {"attempt": 340589, "frameMs": 11.0568, "milliseconds": 511.1078, "offset": 64820, "script": 11685, "vmMs": 500.0509} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 28.315 | {"attempt": 340629, "frameMs": 28.2921, "milliseconds": 28.315, "offset": 64820, "script": 11685, "vmMs": 0.0228} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.616 | {"attempt": 340638, "frameMs": 20.5821, "milliseconds": 20.6159, "offset": 11248, "script": 11685, "vmMs": 0.0337} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.764 | {"attempt": 340878, "frameMs": 16.7412, "milliseconds": 16.7641, "offset": 1912, "script": 11547, "vmMs": 0.0227} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.222 | {"attempt": 341958, "frameMs": 17.1986, "milliseconds": 17.2224, "offset": 1912, "script": 11547, "vmMs": 0.0237} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.750 | {"attempt": 342326, "frameMs": 0.0463, "milliseconds": 16.7505, "offset": 19936, "script": 17735, "vmMs": 16.7042} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 71.197 | {"attempt": 342343, "frameMs": 8.7191, "milliseconds": 71.1973, "offset": 116288, "script": 17735, "vmMs": 62.4781} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 55.802 | {"attempt": 342373, "frameMs": 9.6137, "milliseconds": 55.8019, "offset": 85488, "script": 17735, "vmMs": 46.1881} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.172 | {"attempt": 342392, "frameMs": 10.964, "milliseconds": 22.1718, "offset": 161824, "script": 17735, "vmMs": 11.2077} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.881 | {"attempt": 342394, "frameMs": 11.2221, "milliseconds": 29.8815, "offset": 152240, "script": 17735, "vmMs": 18.6593} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.621 | {"attempt": 353065, "frameMs": 9.9976, "milliseconds": 21.6209, "offset": 50576, "script": 17735, "vmMs": 11.6233} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 78.767 | {"attempt": 353067, "frameMs": 9.3529, "milliseconds": 78.7672, "offset": 116288, "script": 17735, "vmMs": 69.4142} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 53.498 | {"attempt": 353125, "frameMs": 8.6714, "milliseconds": 53.4975, "offset": 85488, "script": 17735, "vmMs": 44.826} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.222 | {"attempt": 353147, "frameMs": 9.0902, "milliseconds": 21.222, "offset": 161824, "script": 17735, "vmMs": 12.1317} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.645 | {"attempt": 353149, "frameMs": 8.7574, "milliseconds": 25.6455, "offset": 152240, "script": 17735, "vmMs": 16.888} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 30.193 | {"attempt": 366748, "frameMs": 13.1009, "milliseconds": 30.1928, "offset": 116288, "script": 17735, "vmMs": 17.0918} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 51.880 | {"attempt": 366772, "frameMs": 11.2064, "milliseconds": 51.88, "offset": 5104, "script": 13375, "vmMs": 40.6734} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.339 | {"attempt": 366806, "frameMs": 0.0601, "milliseconds": 29.339, "offset": 2240, "script": 17534, "vmMs": 29.2788} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 37.921 | {"attempt": 418781, "frameMs": 0.0389, "milliseconds": 37.9211, "offset": 202896, "script": 17735, "vmMs": 37.8822} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.110 | {"attempt": 418793, "frameMs": 0.0406, "milliseconds": 18.1101, "offset": 202896, "script": 17735, "vmMs": 18.0695} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 257.441 | {"attempt": 418794, "frameMs": 11.2905, "milliseconds": 257.4408, "offset": 63128, "script": 11703, "vmMs": 246.1501} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.538 | {"attempt": 423017, "frameMs": 0.0373, "milliseconds": 19.5381, "offset": 19936, "script": 17735, "vmMs": 19.5007} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 78.829 | {"attempt": 423031, "frameMs": 10.566, "milliseconds": 78.8288, "offset": 116288, "script": 17735, "vmMs": 68.2627} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 44.771 | {"attempt": 423091, "frameMs": 9.0232, "milliseconds": 44.7712, "offset": 116288, "script": 17735, "vmMs": 35.7479} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 24.819 | {"attempt": 423096, "frameMs": 24.7611, "milliseconds": 24.8194, "offset": 116288, "script": 17735, "vmMs": 0.0581} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.035 | {"attempt": 423114, "frameMs": 21.0095, "milliseconds": 21.0351, "offset": 116288, "script": 17735, "vmMs": 0.0255} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 23.648 | {"attempt": 423118, "frameMs": 9.4778, "milliseconds": 23.6478, "offset": 85488, "script": 17735, "vmMs": 14.1698} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.992 | {"attempt": 423133, "frameMs": 19.9689, "milliseconds": 19.9925, "offset": 85488, "script": 17735, "vmMs": 0.0235} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.986 | {"attempt": 423138, "frameMs": 9.4564, "milliseconds": 18.986, "offset": 161824, "script": 17735, "vmMs": 9.5295} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.899 | {"attempt": 423140, "frameMs": 10.0105, "milliseconds": 25.8994, "offset": 152240, "script": 17735, "vmMs": 15.8888} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.907 | {"attempt": 434188, "frameMs": 9.7248, "milliseconds": 19.9074, "offset": 50576, "script": 17735, "vmMs": 10.1825} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.500 | {"attempt": 468406, "frameMs": 0.0411, "milliseconds": 25.5005, "offset": 2240, "script": 17534, "vmMs": 25.4593} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.690 | {"attempt": 475425, "frameMs": 0.0379, "milliseconds": 17.6896, "offset": 2240, "script": 17534, "vmMs": 17.6517} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 96.409 | {"attempt": 532513, "frameMs": 11.0583, "milliseconds": 96.4091, "offset": 116288, "script": 17735, "vmMs": 85.3507} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.000 | {"attempt": 532514, "frameMs": 18.9779, "milliseconds": 19.0001, "offset": 116288, "script": 17735, "vmMs": 0.0221} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 50.148 | {"attempt": 532568, "frameMs": 9.5114, "milliseconds": 50.1482, "offset": 116288, "script": 17735, "vmMs": 40.6367} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 26.683 | {"attempt": 532596, "frameMs": 11.2583, "milliseconds": 26.6825, "offset": 85488, "script": 17735, "vmMs": 15.4241} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.598 | {"attempt": 532616, "frameMs": 10.3392, "milliseconds": 20.5977, "offset": 161824, "script": 17735, "vmMs": 10.2584} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.602 | {"attempt": 532618, "frameMs": 10.6535, "milliseconds": 29.6016, "offset": 152240, "script": 17735, "vmMs": 18.948} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.311 | {"attempt": 570911, "frameMs": 12.8074, "milliseconds": 29.3108, "offset": 116288, "script": 17735, "vmMs": 16.5033} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 28.194 | {"attempt": 571000, "frameMs": 0.0498, "milliseconds": 28.194, "offset": 202896, "script": 17735, "vmMs": 28.1442} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.601 | {"attempt": 571712, "frameMs": 25.5632, "milliseconds": 25.6007, "offset": 15300, "script": 11685, "vmMs": 0.0374} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.078 | {"attempt": 572677, "frameMs": 21.0513, "milliseconds": 21.0776, "offset": 16628, "script": 11685, "vmMs": 0.0262} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.625 | {"attempt": 572725, "frameMs": 0.0411, "milliseconds": 17.6245, "offset": 19936, "script": 17735, "vmMs": 17.5834} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.284 | {"attempt": 572733, "frameMs": 0.0401, "milliseconds": 18.2843, "offset": 19936, "script": 17735, "vmMs": 18.2441} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 72.349 | {"attempt": 572741, "frameMs": 9.0266, "milliseconds": 72.3485, "offset": 116288, "script": 17735, "vmMs": 63.3219} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 52.862 | {"attempt": 572803, "frameMs": 9.6392, "milliseconds": 52.862, "offset": 85488, "script": 17735, "vmMs": 43.2227} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.599 | {"attempt": 572822, "frameMs": 11.1184, "milliseconds": 22.599, "offset": 161824, "script": 17735, "vmMs": 11.4804} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 28.811 | {"attempt": 572841, "frameMs": 10.7186, "milliseconds": 28.8109, "offset": 152240, "script": 17735, "vmMs": 18.0923} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.475 | {"attempt": 584178, "frameMs": 10.9208, "milliseconds": 21.4752, "offset": 50576, "script": 17735, "vmMs": 10.5544} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 82.374 | {"attempt": 584180, "frameMs": 10.186, "milliseconds": 82.3739, "offset": 116288, "script": 17735, "vmMs": 72.1878} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 24.418 | {"attempt": 584208, "frameMs": 8.938, "milliseconds": 24.4176, "offset": 116288, "script": 17735, "vmMs": 15.4795} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 43.117 | {"attempt": 584271, "frameMs": 8.8696, "milliseconds": 43.1169, "offset": 116288, "script": 17735, "vmMs": 34.2472} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.640 | {"attempt": 584302, "frameMs": 9.5939, "milliseconds": 22.6404, "offset": 85488, "script": 17735, "vmMs": 13.0464} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.228 | {"attempt": 584324, "frameMs": 9.7101, "milliseconds": 19.2276, "offset": 161824, "script": 17735, "vmMs": 9.5175} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.331 | {"attempt": 584326, "frameMs": 9.6319, "milliseconds": 25.3311, "offset": 152240, "script": 17735, "vmMs": 15.6991} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.356 | {"attempt": 631767, "frameMs": 12.4965, "milliseconds": 29.3557, "offset": 116288, "script": 17735, "vmMs": 16.8591} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 28.933 | {"attempt": 631822, "frameMs": 0.0347, "milliseconds": 28.9331, "offset": 202896, "script": 17735, "vmMs": 28.8983} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.869 | {"attempt": 634945, "frameMs": 18.5952, "milliseconds": 18.8693, "offset": 64820, "script": 11685, "vmMs": 0.274} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 26.481 | {"attempt": 635020, "frameMs": 26.431, "milliseconds": 26.4811, "offset": 20988, "script": 11685, "vmMs": 0.05} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.754 | {"attempt": 635705, "frameMs": 17.7285, "milliseconds": 17.7538, "offset": 64820, "script": 11685, "vmMs": 0.0251} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.331 | {"attempt": 635713, "frameMs": 19.2927, "milliseconds": 19.3309, "offset": 22884, "script": 11685, "vmMs": 0.0381} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.976 | {"attempt": 637736, "frameMs": 0.0386, "milliseconds": 17.9758, "offset": 19936, "script": 17735, "vmMs": 17.9372} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 464.305 | {"attempt": 637770, "frameMs": 9.5297, "milliseconds": 464.3054, "offset": 56008, "script": 11754, "vmMs": 454.7757} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.933 | {"attempt": 639651, "frameMs": 0.0404, "milliseconds": 17.933, "offset": 1656, "script": 17623, "vmMs": 17.8925} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.933 | {"attempt": 639672, "frameMs": 0.0419, "milliseconds": 17.9325, "offset": 2304, "script": 17623, "vmMs": 17.8905} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.358 | {"attempt": 639692, "frameMs": 0.036, "milliseconds": 19.3583, "offset": 3272, "script": 53, "vmMs": 19.3222} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 32.433 | {"attempt": 641135, "frameMs": 0.0406, "milliseconds": 32.4329, "offset": 2304, "script": 17623, "vmMs": 32.3923} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.864 | {"attempt": 641157, "frameMs": 0.062, "milliseconds": 20.8643, "offset": 1504, "script": 17623, "vmMs": 20.8022} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.376 | {"attempt": 641167, "frameMs": 0.0338, "milliseconds": 17.3764, "offset": 1504, "script": 17623, "vmMs": 17.3425} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.341 | {"attempt": 641177, "frameMs": 8.966, "milliseconds": 29.3407, "offset": 56008, "script": 11754, "vmMs": 20.3747} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.192 | {"attempt": 645797, "frameMs": 17.1698, "milliseconds": 17.1916, "offset": 56008, "script": 11754, "vmMs": 0.0217} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.256 | {"attempt": 651462, "frameMs": 0.0345, "milliseconds": 20.2556, "offset": 3272, "script": 53, "vmMs": 20.221} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 29.113 | {"attempt": 653000, "frameMs": 0.0346, "milliseconds": 29.1125, "offset": 2304, "script": 17623, "vmMs": 29.0779} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.834 | {"attempt": 653022, "frameMs": 0.0405, "milliseconds": 19.8339, "offset": 1504, "script": 17623, "vmMs": 19.7933} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.074 | {"attempt": 653036, "frameMs": 0.0429, "milliseconds": 18.0738, "offset": 1504, "script": 17623, "vmMs": 18.0309} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 31.129 | {"attempt": 653042, "frameMs": 9.7538, "milliseconds": 31.1287, "offset": 24416, "script": 11754, "vmMs": 21.3749} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.187 | {"attempt": 653045, "frameMs": 17.1647, "milliseconds": 17.187, "offset": 24416, "script": 11754, "vmMs": 0.0222} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.080 | {"attempt": 653117, "frameMs": 20.0556, "milliseconds": 20.0804, "offset": 56008, "script": 11754, "vmMs": 0.0247} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 27.961 | {"attempt": 653148, "frameMs": 27.9036, "milliseconds": 27.9607, "offset": 16320, "script": 11754, "vmMs": 0.057} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 27.703 | {"attempt": 653210, "frameMs": 27.6605, "milliseconds": 27.703, "offset": 16352, "script": 11754, "vmMs": 0.0424} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.052 | {"attempt": 653229, "frameMs": 17.0123, "milliseconds": 17.0518, "offset": 16352, "script": 11754, "vmMs": 0.0394} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.860 | {"attempt": 653600, "frameMs": 18.8269, "milliseconds": 18.8598, "offset": 16760, "script": 11754, "vmMs": 0.0329} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.662 | {"attempt": 653619, "frameMs": 21.6237, "milliseconds": 21.662, "offset": 16760, "script": 11754, "vmMs": 0.0382} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.648 | {"attempt": 653628, "frameMs": 20.6159, "milliseconds": 20.648, "offset": 16760, "script": 11754, "vmMs": 0.032} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.458 | {"attempt": 656475, "frameMs": 21.4189, "milliseconds": 21.4578, "offset": 19064, "script": 11754, "vmMs": 0.0388} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.387 | {"attempt": 656806, "frameMs": 22.3483, "milliseconds": 22.387, "offset": 19096, "script": 11754, "vmMs": 0.0386} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.182 | {"attempt": 661615, "frameMs": 0.1149, "milliseconds": 17.1818, "offset": 1656, "script": 17623, "vmMs": 17.0667} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.055 | {"attempt": 661656, "frameMs": 0.0369, "milliseconds": 22.0548, "offset": 3272, "script": 53, "vmMs": 22.0179} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 26.833 | {"attempt": 663054, "frameMs": 0.036, "milliseconds": 26.8329, "offset": 2304, "script": 17623, "vmMs": 26.7968} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 21.422 | {"attempt": 663076, "frameMs": 0.0409, "milliseconds": 21.4216, "offset": 1504, "script": 17623, "vmMs": 21.3806} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 36.339 | {"attempt": 663096, "frameMs": 13.7852, "milliseconds": 36.3388, "offset": 56008, "script": 11754, "vmMs": 22.5535} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.305 | {"attempt": 663100, "frameMs": 18.2816, "milliseconds": 18.3049, "offset": 56008, "script": 11754, "vmMs": 0.0232} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.043 | {"attempt": 663101, "frameMs": 17.0202, "milliseconds": 17.0427, "offset": 56008, "script": 11754, "vmMs": 0.0222} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 19.605 | {"attempt": 664059, "frameMs": 0.0445, "milliseconds": 19.6045, "offset": 19936, "script": 17735, "vmMs": 19.5599} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 633.129 | {"attempt": 664076, "frameMs": 13.2098, "milliseconds": 633.1286, "offset": 16268, "script": 17551, "vmMs": 619.9187} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.601 | {"attempt": 664164, "frameMs": 10.944, "milliseconds": 17.6006, "offset": 18920, "script": 17551, "vmMs": 6.6565} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 20.708 | {"attempt": 664244, "frameMs": 0.0162, "milliseconds": 20.7081, "offset": 62088, "script": 17551, "vmMs": 20.6918} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.998 | {"attempt": 672068, "frameMs": 0.0082, "milliseconds": 16.9976, "offset": 62088, "script": 17551, "vmMs": 16.9893} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.646 | {"attempt": 672104, "frameMs": 0.0139, "milliseconds": 17.6459, "offset": 62088, "script": 17551, "vmMs": 17.632} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.722 | {"attempt": 672113, "frameMs": 0.0184, "milliseconds": 17.7221, "offset": 62088, "script": 17551, "vmMs": 17.7037} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.183 | {"attempt": 679024, "frameMs": 0.0156, "milliseconds": 17.1833, "offset": 62088, "script": 17551, "vmMs": 17.1676} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.440 | {"attempt": 679030, "frameMs": 0.0109, "milliseconds": 17.4403, "offset": 62088, "script": 17551, "vmMs": 17.4294} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.745 | {"attempt": 679043, "frameMs": 0.0189, "milliseconds": 16.7455, "offset": 62088, "script": 17551, "vmMs": 16.7265} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 24.755 | {"attempt": 679047, "frameMs": 0.0138, "milliseconds": 24.755, "offset": 62088, "script": 17551, "vmMs": 24.7412} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.102 | {"attempt": 679061, "frameMs": 0.0152, "milliseconds": 17.102, "offset": 62088, "script": 17551, "vmMs": 17.0867} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.275 | {"attempt": 679077, "frameMs": 0.0138, "milliseconds": 17.2748, "offset": 62088, "script": 17551, "vmMs": 17.261} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.693 | {"attempt": 685612, "frameMs": 0.0173, "milliseconds": 16.693, "offset": 62088, "script": 17551, "vmMs": 16.6757} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.203 | {"attempt": 685621, "frameMs": 0.0081, "milliseconds": 17.2026, "offset": 62088, "script": 17551, "vmMs": 17.1945} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.918 | {"attempt": 685627, "frameMs": 0.0148, "milliseconds": 16.9175, "offset": 62088, "script": 17551, "vmMs": 16.9027} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.401 | {"attempt": 685634, "frameMs": 0.0145, "milliseconds": 17.4007, "offset": 62088, "script": 17551, "vmMs": 17.3862} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.749 | {"attempt": 685636, "frameMs": 0.0169, "milliseconds": 16.7491, "offset": 62088, "script": 17551, "vmMs": 16.7321} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.055 | {"attempt": 685640, "frameMs": 0.0133, "milliseconds": 18.0549, "offset": 62088, "script": 17551, "vmMs": 18.0415} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 28.689 | {"attempt": 685647, "frameMs": 0.0129, "milliseconds": 28.6888, "offset": 62088, "script": 17551, "vmMs": 28.6758} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.081 | {"attempt": 685653, "frameMs": 0.0267, "milliseconds": 17.0806, "offset": 62088, "script": 17551, "vmMs": 17.0537} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 16.838 | {"attempt": 685657, "frameMs": 0.0112, "milliseconds": 16.838, "offset": 62088, "script": 17551, "vmMs": 16.8268} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.141 | {"attempt": 685663, "frameMs": 0.0127, "milliseconds": 17.1413, "offset": 62088, "script": 17551, "vmMs": 17.1286} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 45.008 | {"attempt": 685699, "frameMs": 0.1299, "milliseconds": 45.0079, "offset": 2104, "script": 13376, "vmMs": 44.8776} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 33.097 | {"attempt": 685700, "frameMs": 0.0519, "milliseconds": 33.0967, "offset": 2104, "script": 13376, "vmMs": 33.0447} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 33.424 | {"attempt": 685701, "frameMs": 0.0516, "milliseconds": 33.4239, "offset": 2104, "script": 13376, "vmMs": 33.3722} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 27.668 | {"attempt": 685702, "frameMs": 0.0392, "milliseconds": 27.6675, "offset": 2104, "script": 13376, "vmMs": 27.6282} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 35.429 | {"attempt": 685703, "frameMs": 0.0457, "milliseconds": 35.4295, "offset": 2104, "script": 13376, "vmMs": 35.3837} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 32.892 | {"attempt": 685704, "frameMs": 0.0425, "milliseconds": 32.8921, "offset": 2104, "script": 13376, "vmMs": 32.8495} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 28.214 | {"attempt": 685705, "frameMs": 0.0506, "milliseconds": 28.2142, "offset": 2104, "script": 13376, "vmMs": 28.1635} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 32.843 | {"attempt": 685706, "frameMs": 0.0404, "milliseconds": 32.8425, "offset": 2104, "script": 13376, "vmMs": 32.802} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 31.532 | {"attempt": 685707, "frameMs": 0.0401, "milliseconds": 31.532, "offset": 2104, "script": 13376, "vmMs": 31.4918} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 35.295 | {"attempt": 685708, "frameMs": 0.0421, "milliseconds": 35.2951, "offset": 2104, "script": 13376, "vmMs": 35.2529} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 30.892 | {"attempt": 685709, "frameMs": 0.0439, "milliseconds": 30.8918, "offset": 2104, "script": 13376, "vmMs": 30.8478} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 31.158 | {"attempt": 685710, "frameMs": 0.0397, "milliseconds": 31.1579, "offset": 2104, "script": 13376, "vmMs": 31.1181} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 33.421 | {"attempt": 685711, "frameMs": 0.1805, "milliseconds": 33.4206, "offset": 2104, "script": 13376, "vmMs": 33.2394} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 30.216 | {"attempt": 685712, "frameMs": 0.0512, "milliseconds": 30.2162, "offset": 2104, "script": 13376, "vmMs": 30.1649} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 34.129 | {"attempt": 685713, "frameMs": 0.0446, "milliseconds": 34.1286, "offset": 2104, "script": 13376, "vmMs": 34.0839} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 32.470 | {"attempt": 685714, "frameMs": 0.0382, "milliseconds": 32.4701, "offset": 2104, "script": 13376, "vmMs": 32.4318} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 32.057 | {"attempt": 685715, "frameMs": 0.0374, "milliseconds": 32.0571, "offset": 2104, "script": 13376, "vmMs": 32.0196} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 32.640 | {"attempt": 685716, "frameMs": 0.0462, "milliseconds": 32.6404, "offset": 2104, "script": 13376, "vmMs": 32.5941} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 30.574 | {"attempt": 685717, "frameMs": 0.0379, "milliseconds": 30.5739, "offset": 2104, "script": 13376, "vmMs": 30.536} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 32.374 | {"attempt": 685718, "frameMs": 0.0388, "milliseconds": 32.3745, "offset": 2104, "script": 13376, "vmMs": 32.3356} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 25.532 | {"attempt": 690049, "frameMs": 11.6352, "milliseconds": 25.5317, "offset": 532, "script": 13378, "vmMs": 13.8964} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 22.565 | {"attempt": 698130, "frameMs": 11.1501, "milliseconds": 22.5646, "offset": 9872, "script": 13378, "vmMs": 11.4144} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 98.847 | {"attempt": 698244, "frameMs": 9.5244, "milliseconds": 98.8474, "offset": 48268, "script": 11802, "vmMs": 89.3229} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 17.404 | {"attempt": 704846, "frameMs": 0.0376, "milliseconds": 17.404, "offset": 19936, "script": 17735, "vmMs": 17.3664} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 75.518 | {"attempt": 704885, "frameMs": 8.7126, "milliseconds": 75.5179, "offset": 116288, "script": 17735, "vmMs": 66.8052} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 24.227 | {"attempt": 704917, "frameMs": 9.357, "milliseconds": 24.2275, "offset": 116288, "script": 17735, "vmMs": 14.8705} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 42.490 | {"attempt": 704977, "frameMs": 8.2784, "milliseconds": 42.4896, "offset": 85488, "script": 17735, "vmMs": 34.2111} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 18.962 | {"attempt": 704999, "frameMs": 9.1903, "milliseconds": 18.9616, "offset": 161824, "script": 17735, "vmMs": 9.7712} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 27.790 | {"attempt": 705001, "frameMs": 10.2059, "milliseconds": 27.7903, "offset": 152240, "script": 17735, "vmMs": 17.5843} |

## FB-026: Focused native LOGO observer failure590 raw body (open)

**Where:** One actual native Update before intended observer fault; journal/readback/cleanup contract only. Expected fault does not accept raw frame cost.

**Likely cause:** Unknown raw body VM/frame cost; expected observer fault occurs after measured body.

**Likely solution:** Preserve raw/native gates and investigate recurring startup cost with focused fixtures, no timing-only fullbattle replay.

Registered failures: `32b454fb5df24dae6335a86b`, `3daa339d67f89f217726248b`, `8070f03e813d02cd07b520b0`, `a4963540e07a4b8a45d96ab2`, `81be9c618bd32518bf8590be`, `0378a87d4564d7408e17ea5d`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexFrontend590PlayerA/native-observer-failure | 88.834 | {"attempt": 1, "frameMs": 21.5895, "milliseconds": 88.8337, "offset": 652, "script": 17731, "vmMs": 67.2428} |
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-observer-failure | 79.104 | {"attempt": 1, "frameMs": 19.6914, "milliseconds": 79.1036, "offset": 652, "script": 17731, "vmMs": 59.4109} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-observer-failure | 90.907 | {"attempt": 1, "frameMs": 26.5718, "milliseconds": 90.9067, "offset": 652, "script": 17731, "vmMs": 64.3333} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-observer-failure | 78.660 | {"attempt": 1, "frameMs": 20.0086, "milliseconds": 78.6603, "offset": 652, "script": 17731, "vmMs": 58.65} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-observer-failure | 76.808 | {"attempt": 1, "frameMs": 20.1035, "milliseconds": 76.8084, "offset": 652, "script": 17731, "vmMs": 56.7031} |
| Tools/Artifacts/Frontend576/CodexFrontend604PlayerA/native-observer-failure | 81.964 | {"attempt": 1, "frameMs": 20.3606, "milliseconds": 81.9637, "offset": 652, "script": 17731, "vmMs": 61.6015} |

## FB-027: Recurring dynamic scenario boundary VM stall at11543@107724 (open)

**Where:** Actual selected canonical firstbattle attempts592/594, before first FIELD; all raw rows also retained in FB025. Repeated same script/offset is not shared cause with553F.

**Likely cause:** Unknown subsystem.1641.5511/1647.6278ms at same VM boundary, VM1615.229/1622.4601ms;592same-input clock gap1615ms. Aggregate fresh allocation1 and dynamic preparation are candidates, not attribution. No CPU/descheduling/common553Fcause proven.

**Likely solution:** Focused numeric ScenarioLoaded preparation/outer callback metadata and per-update allocation delta during next meaningful functional integration; if attributed, separate eligible preparation from immediate publication while preserving VM state/RNG/input/clocks/native sequencing. No timing-only full-route replay.

Registered failures: `0232830f4b9ea018857c5119`, `e32b7bc689eb8874bcf27804`, `c1980097681f2f5abed1932d`, `c1e35b3cf59406731bd64031`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexFrontend592PlayerA/native-firstbattle-route | 1641.551 | {"attempt": 188775, "frameMs": 26.322, "milliseconds": 1641.5511, "offset": 107724, "script": 11543, "vmMs": 1615.229} |
| Tools/Artifacts/Frontend576/CodexFrontend594PlayerA/native-firstbattle-route | 1647.628 | {"attempt": 258557, "frameMs": 25.1676, "milliseconds": 1647.6278, "offset": 107724, "script": 11543, "vmMs": 1622.4601} |
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 1447.372 | {"attempt": 254595, "frameMs": 29.4283, "milliseconds": 1447.3719, "offset": 107724, "script": 11543, "vmMs": 1417.9435} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 1556.927 | {"attempt": 247161, "frameMs": 24.7165, "milliseconds": 1556.9271, "offset": 107724, "script": 11543, "vmMs": 1532.2105} |

## FB-028: Battle-entry VM stall terminating at BTL graphics-wait boundary (open)

**Where:** 596actual standalone canonical firstbattle, attempt799041/script17551@16268; final0x21Cwait identifies terminal boundary, not instruction cost. All rows also retained FB025.

**Likely cause:** Unknown.16552.9716ms total/16539.4448msTick/13.5267msframe, same-input host Manager gap16540ms. No fresh Creator source allocation delta on this Update. Existing movie/music preparation hooks were not measured; no FB012/553Fcommon cause inferred.

**Likely solution:** Inspect current shared preparation owners and use focused producer/music/pool fixtures with retained authentic parameter provenance. Measure callback/substage costs only at a meaningful integration boundary; preserve ordering/state/RNG/native timing. No timing-only fullbattle replay or gate waiver.

Registered failures: `c1980097681f2f5abed1932d`, `c1e35b3cf59406731bd64031`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexFrontend596PlayerB/native-firstbattle-route | 16552.972 | {"attempt": 799041, "frameMs": 13.5267, "milliseconds": 16552.9716, "offset": 16268, "script": 17551, "vmMs": 16539.4448} |
| Tools/Artifacts/Frontend576/CodexFrontend599PlayerA/native-firstbattle-route | 633.129 | {"attempt": 664076, "frameMs": 13.2098, "milliseconds": 633.1286, "offset": 16268, "script": 17551, "vmMs": 619.9187} |

## FB-029: .NET native bootstrap first LOGO step and presentation component (open)

**Where:** 612guarded FirstBattle fixture: one GameSession Tick plus PresentCanonicalFrame at LOGO17731@652, excluding Unity/OnGUI overhead.

**Likely cause:** Unknown; no VM/frame split or common cause with Unity/scenario stalls established.

**Likely solution:** Keep gate open; focused cause-directed work at meaningful integration boundaries, no timing-only fullbattle replay.

Registered failures: `c3b0635d55aa1b11e9ff5b0f`, `9db84a99304fa2b3609ad8fd`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/CombatC3Animated/CodexScenarioPreparation612A/Result | 65.838 | Single measured component sample, all intervals above16.67ms retained. Direct scenario preparation is separate diagnostic work, not a displayed frame. |
| Tools/Artifacts/CombatC3Animated/CodexScenarioPreparation614A/Result | 64.684 | Post613 traversal change, same612cold fixture; one firstLOGO Tick+Present component, excludes Unity/OnGUI. Direct preparations are separate diagnostics, not displayed frames. No common cause inferred. |

## FB-030: Canonical first FIELD to Party entry623 frontier (open)

**Where:** Every over-target raw View.Update from623PlayerA; source/phase/VM/frame split retained. Observer/controller cost excluded; no full-frame acceptance.

**Likely cause:** Unresolved per-row raw VM/presentation cost; one new branch workload does not establish recurring cause or resolve prior outliers.

**Likely solution:** Use focused owner/preparation/presentation diagnostics at affected instructions; no unchanged full route or isolated interval optimization.

Registered failures: `ba4c45d21d154d49a6d02b61`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 91.072 | {"attempt": 1, "frameMs": 34.7988, "milliseconds": 91.0715, "offset": 652, "script": 17731, "vmMs": 56.2714} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 21.879 | {"attempt": 2, "frameMs": 21.0708, "milliseconds": 21.8794, "offset": 652, "script": 17731, "vmMs": 0.8085} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.217 | {"attempt": 12, "frameMs": 18.199, "milliseconds": 18.2166, "offset": 652, "script": 17731, "vmMs": 0.0175} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.598 | {"attempt": 27, "frameMs": 17.5782, "milliseconds": 17.5978, "offset": 652, "script": 17731, "vmMs": 0.0195} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.757 | {"attempt": 46783, "frameMs": 18.9088, "milliseconds": 19.7568, "offset": 792, "script": 17731, "vmMs": 0.8479} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.899 | {"attempt": 58910, "frameMs": 19.902, "milliseconds": 20.8993, "offset": 792, "script": 17731, "vmMs": 0.997} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.681 | {"attempt": 62094, "frameMs": 16.6407, "milliseconds": 17.681, "offset": 792, "script": 17731, "vmMs": 1.0402} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.924 | {"attempt": 73099, "frameMs": 18.732, "milliseconds": 19.9245, "offset": 792, "script": 17731, "vmMs": 1.1924} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 30.214 | {"attempt": 74590, "frameMs": 29.0865, "milliseconds": 30.214, "offset": 792, "script": 17731, "vmMs": 1.1274} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 16.911 | {"attempt": 75246, "frameMs": 16.1968, "milliseconds": 16.9111, "offset": 792, "script": 17731, "vmMs": 0.7142} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 16.800 | {"attempt": 78939, "frameMs": 15.9085, "milliseconds": 16.7997, "offset": 792, "script": 17731, "vmMs": 0.891} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 35.156 | {"attempt": 82423, "frameMs": 9.8781, "milliseconds": 35.1558, "offset": 9936, "script": 17733, "vmMs": 25.2776} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.999 | {"attempt": 82425, "frameMs": 19.9712, "milliseconds": 19.9988, "offset": 9936, "script": 17733, "vmMs": 0.0275} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.517 | {"attempt": 82457, "frameMs": 17.493, "milliseconds": 17.5167, "offset": 9936, "script": 17733, "vmMs": 0.0237} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.527 | {"attempt": 82505, "frameMs": 17.503, "milliseconds": 17.5269, "offset": 9936, "script": 17733, "vmMs": 0.0239} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 28.539 | {"attempt": 88972, "frameMs": 0.0109, "milliseconds": 28.5392, "offset": 2760, "script": 17738, "vmMs": 28.5283} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.473 | {"attempt": 100217, "frameMs": 0.0109, "milliseconds": 19.473, "offset": 2760, "script": 17738, "vmMs": 19.462} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.341 | {"attempt": 109856, "frameMs": 0.0128, "milliseconds": 20.3408, "offset": 26540, "script": 17738, "vmMs": 20.3279} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.530 | {"attempt": 109881, "frameMs": 0.0129, "milliseconds": 20.5303, "offset": 26540, "script": 17738, "vmMs": 20.5174} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 21.005 | {"attempt": 109905, "frameMs": 0.0127, "milliseconds": 21.0054, "offset": 26540, "script": 17738, "vmMs": 20.9926} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.642 | {"attempt": 110144, "frameMs": 18.6167, "milliseconds": 18.6416, "offset": 27116, "script": 17738, "vmMs": 0.0248} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 23.736 | {"attempt": 111799, "frameMs": 5.9976, "milliseconds": 23.7364, "offset": 536348, "script": 109, "vmMs": 17.7387} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.588 | {"attempt": 122542, "frameMs": 20.5519, "milliseconds": 20.5882, "offset": 14388, "script": 109, "vmMs": 0.0361} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.061 | {"attempt": 128836, "frameMs": 17.0394, "milliseconds": 17.0607, "offset": 536348, "script": 109, "vmMs": 0.0211} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 16.760 | {"attempt": 129962, "frameMs": 16.712, "milliseconds": 16.7598, "offset": 17684, "script": 109, "vmMs": 0.0478} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 29.500 | {"attempt": 133080, "frameMs": 29.4654, "milliseconds": 29.5003, "offset": 18468, "script": 109, "vmMs": 0.0348} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.827 | {"attempt": 134117, "frameMs": 17.7897, "milliseconds": 17.8267, "offset": 18672, "script": 109, "vmMs": 0.037} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.004 | {"attempt": 134169, "frameMs": 19.9712, "milliseconds": 20.0043, "offset": 18672, "script": 109, "vmMs": 0.0329} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 32.277 | {"attempt": 134456, "frameMs": 32.2422, "milliseconds": 32.2767, "offset": 18704, "script": 109, "vmMs": 0.0344} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.883 | {"attempt": 138531, "frameMs": 17.8304, "milliseconds": 17.8828, "offset": 19672, "script": 109, "vmMs": 0.0523} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.599 | {"attempt": 138903, "frameMs": 17.5654, "milliseconds": 17.5985, "offset": 19704, "script": 109, "vmMs": 0.033} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.166 | {"attempt": 163437, "frameMs": 19.127, "milliseconds": 19.166, "offset": 22304, "script": 109, "vmMs": 0.0389} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.801 | {"attempt": 166102, "frameMs": 18.5644, "milliseconds": 20.8014, "offset": 536348, "script": 109, "vmMs": 2.2369} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.582 | {"attempt": 173050, "frameMs": 17.561, "milliseconds": 17.5819, "offset": 536348, "script": 109, "vmMs": 0.0209} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.142 | {"attempt": 174901, "frameMs": 18.0702, "milliseconds": 18.1422, "offset": 28120, "script": 109, "vmMs": 0.0719} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.030 | {"attempt": 174911, "frameMs": 16.9642, "milliseconds": 17.0296, "offset": 28120, "script": 109, "vmMs": 0.0653} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 23.454 | {"attempt": 182320, "frameMs": 23.3662, "milliseconds": 23.4539, "offset": 536348, "script": 109, "vmMs": 0.0874} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 33.088 | {"attempt": 182348, "frameMs": 32.9882, "milliseconds": 33.0883, "offset": 536348, "script": 109, "vmMs": 0.0999} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 22.477 | {"attempt": 182366, "frameMs": 22.4005, "milliseconds": 22.4768, "offset": 36116, "script": 109, "vmMs": 0.076} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.166 | {"attempt": 182580, "frameMs": 20.1368, "milliseconds": 20.1658, "offset": 38912, "script": 109, "vmMs": 0.0289} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.403 | {"attempt": 182615, "frameMs": 17.3797, "milliseconds": 17.4027, "offset": 38912, "script": 109, "vmMs": 0.023} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.778 | {"attempt": 184847, "frameMs": 18.7447, "milliseconds": 18.7778, "offset": 536348, "script": 109, "vmMs": 0.033} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 22.714 | {"attempt": 189787, "frameMs": 22.6746, "milliseconds": 22.7143, "offset": 43632, "script": 109, "vmMs": 0.0395} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.294 | {"attempt": 189798, "frameMs": 19.2406, "milliseconds": 19.2943, "offset": 43632, "script": 109, "vmMs": 0.0536} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 16.697 | {"attempt": 191233, "frameMs": 16.6164, "milliseconds": 16.6974, "offset": 45004, "script": 109, "vmMs": 0.0809} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.879 | {"attempt": 191748, "frameMs": 17.7932, "milliseconds": 17.8787, "offset": 45412, "script": 109, "vmMs": 0.0855} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.408 | {"attempt": 196630, "frameMs": 18.3664, "milliseconds": 18.408, "offset": 48412, "script": 109, "vmMs": 0.0414} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 25.855 | {"attempt": 199738, "frameMs": 25.8145, "milliseconds": 25.855, "offset": 50448, "script": 109, "vmMs": 0.0404} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.273 | {"attempt": 201735, "frameMs": 17.2354, "milliseconds": 17.2728, "offset": 52620, "script": 109, "vmMs": 0.0373} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 16.904 | {"attempt": 205430, "frameMs": 16.8707, "milliseconds": 16.9035, "offset": 55192, "script": 109, "vmMs": 0.0328} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 22.390 | {"attempt": 207155, "frameMs": 22.3469, "milliseconds": 22.3899, "offset": 56448, "script": 109, "vmMs": 0.0429} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.738 | {"attempt": 211712, "frameMs": 19.7156, "milliseconds": 19.7381, "offset": 536348, "script": 109, "vmMs": 0.0224} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 22.389 | {"attempt": 211736, "frameMs": 22.3678, "milliseconds": 22.3893, "offset": 536348, "script": 109, "vmMs": 0.0215} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 22.252 | {"attempt": 212102, "frameMs": 22.2158, "milliseconds": 22.2518, "offset": 59624, "script": 109, "vmMs": 0.0359} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.484 | {"attempt": 218096, "frameMs": 17.4448, "milliseconds": 17.484, "offset": 63292, "script": 109, "vmMs": 0.0391} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 16.791 | {"attempt": 222224, "frameMs": 16.7502, "milliseconds": 16.7905, "offset": 65564, "script": 109, "vmMs": 0.0403} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.987 | {"attempt": 224529, "frameMs": 20.9655, "milliseconds": 20.9871, "offset": 551544, "script": 109, "vmMs": 0.0216} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.088 | {"attempt": 227923, "frameMs": 20.0458, "milliseconds": 20.0879, "offset": 67848, "script": 109, "vmMs": 0.042} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.739 | {"attempt": 233598, "frameMs": 19.7055, "milliseconds": 19.7394, "offset": 70760, "script": 109, "vmMs": 0.0336} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 21.794 | {"attempt": 238456, "frameMs": 21.7723, "milliseconds": 21.794, "offset": 536348, "script": 109, "vmMs": 0.0216} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 20.803 | {"attempt": 248219, "frameMs": 20.7725, "milliseconds": 20.8033, "offset": 536348, "script": 109, "vmMs": 0.0307} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 29.003 | {"attempt": 248282, "frameMs": 9.089, "milliseconds": 29.0025, "offset": 1760, "script": 17525, "vmMs": 19.9132} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 412.834 | {"attempt": 248366, "frameMs": 8.3468, "milliseconds": 412.8342, "offset": 107724, "script": 11543, "vmMs": 404.4873} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.646 | {"attempt": 250415, "frameMs": 17.6202, "milliseconds": 17.6463, "offset": 107724, "script": 11543, "vmMs": 0.0256} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.413 | {"attempt": 250716, "frameMs": 18.3557, "milliseconds": 18.4134, "offset": 13188, "script": 11543, "vmMs": 0.0576} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 33.412 | {"attempt": 253118, "frameMs": 33.3515, "milliseconds": 33.4119, "offset": 14516, "script": 11543, "vmMs": 0.0603} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 16.932 | {"attempt": 253797, "frameMs": 16.8961, "milliseconds": 16.9318, "offset": 14720, "script": 11543, "vmMs": 0.0357} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.744 | {"attempt": 255028, "frameMs": 17.5859, "milliseconds": 17.7443, "offset": 107724, "script": 11543, "vmMs": 0.1582} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.757 | {"attempt": 255035, "frameMs": 18.7347, "milliseconds": 18.7567, "offset": 107724, "script": 11543, "vmMs": 0.0219} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.073 | {"attempt": 256300, "frameMs": 17.0482, "milliseconds": 17.0725, "offset": 107724, "script": 11543, "vmMs": 0.024} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.705 | {"attempt": 260677, "frameMs": 18.6727, "milliseconds": 18.7053, "offset": 19504, "script": 11543, "vmMs": 0.0324} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 18.846 | {"attempt": 261918, "frameMs": 18.8219, "milliseconds": 18.8462, "offset": 19852, "script": 11543, "vmMs": 0.0242} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 17.376 | {"attempt": 261959, "frameMs": 0.0107, "milliseconds": 17.3761, "offset": 19936, "script": 17735, "vmMs": 17.3654} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 23.885 | {"attempt": 261975, "frameMs": 10.844, "milliseconds": 23.885, "offset": 860, "script": 17524, "vmMs": 13.041} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 22.033 | {"attempt": 267558, "frameMs": 10.4718, "milliseconds": 22.0333, "offset": 7220, "script": 17524, "vmMs": 11.5613} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerA/native-party-entry623 | 19.966 | {"attempt": 267588, "frameMs": 9.0864, "milliseconds": 19.966, "offset": 152240, "script": 17735, "vmMs": 10.8794} |

## FB-031: Canonical first FIELD to Party entry623 frontier (open)

**Where:** Every over-target raw View.Update from624PlayerC; source/phase/VM/frame split retained. Observer/controller cost excluded; no full-frame acceptance.

**Likely cause:** Unresolved per-row raw VM/presentation cost; one new branch workload does not establish recurring cause or resolve prior outliers.

**Likely solution:** Use focused owner/preparation/presentation diagnostics at affected instructions; no unchanged full route or isolated interval optimization.

Registered failures: `ac209469fdb217a3ccbcaf2f`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 87.132 | {"attempt": 1, "frameMs": 31.843, "milliseconds": 87.1315, "offset": 652, "script": 17731, "vmMs": 55.2871} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 16.678 | {"attempt": 5, "frameMs": 16.6516, "milliseconds": 16.6783, "offset": 652, "script": 17731, "vmMs": 0.0266} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 20.395 | {"attempt": 22249, "frameMs": 19.4027, "milliseconds": 20.3949, "offset": 792, "script": 17731, "vmMs": 0.9921} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 26.636 | {"attempt": 24319, "frameMs": 25.9462, "milliseconds": 26.6355, "offset": 792, "script": 17731, "vmMs": 0.6892} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 22.463 | {"attempt": 28693, "frameMs": 21.7421, "milliseconds": 22.4632, "offset": 792, "script": 17731, "vmMs": 0.7209} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 31.198 | {"attempt": 31044, "frameMs": 30.3893, "milliseconds": 31.1979, "offset": 792, "script": 17731, "vmMs": 0.8085} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.845 | {"attempt": 31522, "frameMs": 17.0764, "milliseconds": 17.8449, "offset": 792, "script": 17731, "vmMs": 0.7684} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 21.115 | {"attempt": 34496, "frameMs": 20.4034, "milliseconds": 21.1151, "offset": 792, "script": 17731, "vmMs": 0.7115} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 19.337 | {"attempt": 40492, "frameMs": 18.6563, "milliseconds": 19.3372, "offset": 792, "script": 17731, "vmMs": 0.6808} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 19.003 | {"attempt": 40786, "frameMs": 18.3139, "milliseconds": 19.0034, "offset": 792, "script": 17731, "vmMs": 0.6893} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.381 | {"attempt": 41135, "frameMs": 16.654, "milliseconds": 17.3806, "offset": 792, "script": 17731, "vmMs": 0.7264} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 27.591 | {"attempt": 45660, "frameMs": 26.9124, "milliseconds": 27.5909, "offset": 792, "script": 17731, "vmMs": 0.6784} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 24.828 | {"attempt": 60922, "frameMs": 8.1546, "milliseconds": 24.8275, "offset": 9936, "script": 17733, "vmMs": 16.6728} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.613 | {"attempt": 60926, "frameMs": 17.5854, "milliseconds": 17.613, "offset": 9936, "script": 17733, "vmMs": 0.0275} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.059 | {"attempt": 60939, "frameMs": 17.0334, "milliseconds": 17.0595, "offset": 9936, "script": 17733, "vmMs": 0.026} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.205 | {"attempt": 60954, "frameMs": 18.1787, "milliseconds": 18.205, "offset": 9936, "script": 17733, "vmMs": 0.0262} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 19.811 | {"attempt": 61006, "frameMs": 19.7873, "milliseconds": 19.8105, "offset": 9936, "script": 17733, "vmMs": 0.0231} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 26.774 | {"attempt": 69767, "frameMs": 0.0098, "milliseconds": 26.7744, "offset": 2760, "script": 17738, "vmMs": 26.7646} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.203 | {"attempt": 85422, "frameMs": 0.0136, "milliseconds": 18.2035, "offset": 2760, "script": 17738, "vmMs": 18.1898} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 20.667 | {"attempt": 98038, "frameMs": 20.6422, "milliseconds": 20.667, "offset": 536348, "script": 109, "vmMs": 0.0245} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.669 | {"attempt": 99332, "frameMs": 18.6451, "milliseconds": 18.6685, "offset": 536348, "script": 109, "vmMs": 0.0232} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 25.735 | {"attempt": 99350, "frameMs": 5.5858, "milliseconds": 25.7354, "offset": 536348, "script": 109, "vmMs": 20.1495} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 20.755 | {"attempt": 109716, "frameMs": 20.7231, "milliseconds": 20.755, "offset": 14388, "script": 109, "vmMs": 0.0318} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 26.839 | {"attempt": 110514, "frameMs": 26.8018, "milliseconds": 26.8388, "offset": 14592, "script": 109, "vmMs": 0.0369} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 22.133 | {"attempt": 110539, "frameMs": 22.0989, "milliseconds": 22.133, "offset": 14592, "script": 109, "vmMs": 0.034} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 16.962 | {"attempt": 112990, "frameMs": 16.9264, "milliseconds": 16.9616, "offset": 16260, "script": 109, "vmMs": 0.0351} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 23.482 | {"attempt": 156696, "frameMs": 23.4034, "milliseconds": 23.4824, "offset": 24800, "script": 109, "vmMs": 0.0789} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.958 | {"attempt": 157068, "frameMs": 17.9232, "milliseconds": 17.9582, "offset": 24832, "script": 109, "vmMs": 0.0349} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 23.713 | {"attempt": 187097, "frameMs": 23.6758, "milliseconds": 23.7128, "offset": 48412, "script": 109, "vmMs": 0.0368} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.514 | {"attempt": 198981, "frameMs": 18.4747, "milliseconds": 18.5144, "offset": 56888, "script": 109, "vmMs": 0.0396} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.253 | {"attempt": 210214, "frameMs": 18.2155, "milliseconds": 18.2532, "offset": 63732, "script": 109, "vmMs": 0.0376} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.527 | {"attempt": 215748, "frameMs": 17.5007, "milliseconds": 17.5266, "offset": 551544, "script": 109, "vmMs": 0.0258} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.841 | {"attempt": 220528, "frameMs": 18.8072, "milliseconds": 18.8413, "offset": 68052, "script": 109, "vmMs": 0.034} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 29.620 | {"attempt": 239124, "frameMs": 7.7423, "milliseconds": 29.6204, "offset": 1760, "script": 17525, "vmMs": 21.878} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 276.088 | {"attempt": 239208, "frameMs": 16.2595, "milliseconds": 276.0881, "offset": 107724, "script": 11543, "vmMs": 259.8285} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.909 | {"attempt": 242369, "frameMs": 17.8875, "milliseconds": 17.9091, "offset": 107724, "script": 11543, "vmMs": 0.0215} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 21.250 | {"attempt": 247569, "frameMs": 21.2004, "milliseconds": 21.2496, "offset": 16516, "script": 11543, "vmMs": 0.0491} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.276 | {"attempt": 247620, "frameMs": 18.2351, "milliseconds": 18.2761, "offset": 16516, "script": 11543, "vmMs": 0.0409} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 27.478 | {"attempt": 249672, "frameMs": 27.4045, "milliseconds": 27.4782, "offset": 17600, "script": 11543, "vmMs": 0.0735} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 18.200 | {"attempt": 249691, "frameMs": 18.1666, "milliseconds": 18.1998, "offset": 17600, "script": 11543, "vmMs": 0.0331} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 17.881 | {"attempt": 252172, "frameMs": 17.8675, "milliseconds": 17.8807, "offset": 19536, "script": 11543, "vmMs": 0.0131} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 21.172 | {"attempt": 253201, "frameMs": 21.1479, "milliseconds": 21.172, "offset": 19852, "script": 11543, "vmMs": 0.024} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 20.417 | {"attempt": 253225, "frameMs": 0.0143, "milliseconds": 20.417, "offset": 19936, "script": 17735, "vmMs": 20.4026} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 23.445 | {"attempt": 253242, "frameMs": 10.5147, "milliseconds": 23.4454, "offset": 860, "script": 17524, "vmMs": 12.9306} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 21.878 | {"attempt": 259230, "frameMs": 10.9428, "milliseconds": 21.8776, "offset": 7220, "script": 17524, "vmMs": 10.9347} |
| Tools/Artifacts/Frontend576/CodexParty623PlayerC/native-party-entry623 | 24.711 | {"attempt": 259260, "frameMs": 12.3943, "milliseconds": 24.7112, "offset": 152240, "script": 17735, "vmMs": 12.3168} |

## FB-032: Canonical first FIELD to Party entry623 frontier (open)

**Where:** Every over-target raw View.Update from625PlayerD; source/phase/VM/frame split retained. Observer/controller cost excluded; no full-frame acceptance.

**Likely cause:** Unresolved per-row raw VM/presentation cost; one new branch workload does not establish recurring cause or resolve prior outliers.

**Likely solution:** Use focused owner/preparation/presentation diagnostics at affected instructions; no unchanged full route or isolated interval optimization.

Registered failures: `516594895ea251e7bbcdaec2`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 99.371 | {"attempt": 1, "frameMs": 44.9102, "milliseconds": 99.3715, "offset": 652, "script": 17731, "vmMs": 54.4595} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 18.642 | {"attempt": 5, "frameMs": 18.6096, "milliseconds": 18.6416, "offset": 652, "script": 17731, "vmMs": 0.0318} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 22.198 | {"attempt": 43046, "frameMs": 21.3874, "milliseconds": 22.198, "offset": 792, "script": 17731, "vmMs": 0.8105} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 19.134 | {"attempt": 49622, "frameMs": 18.3255, "milliseconds": 19.1339, "offset": 792, "script": 17731, "vmMs": 0.8082} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 19.726 | {"attempt": 50936, "frameMs": 18.8325, "milliseconds": 19.7264, "offset": 792, "script": 17731, "vmMs": 0.8938} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 19.668 | {"attempt": 57968, "frameMs": 18.9368, "milliseconds": 19.6679, "offset": 792, "script": 17731, "vmMs": 0.731} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 20.161 | {"attempt": 65388, "frameMs": 19.4803, "milliseconds": 20.1611, "offset": 792, "script": 17731, "vmMs": 0.6807} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 18.955 | {"attempt": 70806, "frameMs": 18.1487, "milliseconds": 18.9553, "offset": 792, "script": 17731, "vmMs": 0.8065} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.465 | {"attempt": 73191, "frameMs": 16.647, "milliseconds": 17.4655, "offset": 792, "script": 17731, "vmMs": 0.8184} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 20.505 | {"attempt": 77008, "frameMs": 19.661, "milliseconds": 20.5047, "offset": 792, "script": 17731, "vmMs": 0.8436} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 38.773 | {"attempt": 81943, "frameMs": 21.2341, "milliseconds": 38.7726, "offset": 9936, "script": 17733, "vmMs": 17.5384} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 16.886 | {"attempt": 81997, "frameMs": 16.8627, "milliseconds": 16.8856, "offset": 9936, "script": 17733, "vmMs": 0.0228} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 25.248 | {"attempt": 90024, "frameMs": 0.0111, "milliseconds": 25.2483, "offset": 2760, "script": 17738, "vmMs": 25.2371} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 19.785 | {"attempt": 92461, "frameMs": 0.0118, "milliseconds": 19.785, "offset": 2760, "script": 17738, "vmMs": 19.7731} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 16.903 | {"attempt": 103231, "frameMs": 0.0119, "milliseconds": 16.9032, "offset": 2760, "script": 17738, "vmMs": 16.8913} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 18.931 | {"attempt": 117659, "frameMs": 18.8924, "milliseconds": 18.9313, "offset": 13572, "script": 109, "vmMs": 0.0388} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.673 | {"attempt": 126831, "frameMs": 17.6283, "milliseconds": 17.673, "offset": 14356, "script": 109, "vmMs": 0.0446} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.456 | {"attempt": 127774, "frameMs": 17.4187, "milliseconds": 17.4557, "offset": 14560, "script": 109, "vmMs": 0.0369} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 21.684 | {"attempt": 134243, "frameMs": 21.6609, "milliseconds": 21.6845, "offset": 536348, "script": 109, "vmMs": 0.0235} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 21.053 | {"attempt": 134596, "frameMs": 7.364, "milliseconds": 21.0526, "offset": 17652, "script": 109, "vmMs": 13.6885} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 18.036 | {"attempt": 134644, "frameMs": 18.0046, "milliseconds": 18.036, "offset": 17652, "script": 109, "vmMs": 0.0313} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.280 | {"attempt": 144214, "frameMs": 17.2688, "milliseconds": 17.2803, "offset": 19672, "script": 109, "vmMs": 0.0114} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 19.020 | {"attempt": 145527, "frameMs": 18.9611, "milliseconds": 19.02, "offset": 20048, "script": 109, "vmMs": 0.0588} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 23.963 | {"attempt": 173137, "frameMs": 23.9437, "milliseconds": 23.9627, "offset": 24800, "script": 109, "vmMs": 0.0189} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.488 | {"attempt": 177770, "frameMs": 17.4658, "milliseconds": 17.4881, "offset": 536348, "script": 109, "vmMs": 0.0222} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 21.040 | {"attempt": 186526, "frameMs": 20.9988, "milliseconds": 21.0398, "offset": 31376, "script": 109, "vmMs": 0.041} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 19.881 | {"attempt": 187935, "frameMs": 19.8559, "milliseconds": 19.8807, "offset": 38912, "script": 109, "vmMs": 0.0247} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 27.159 | {"attempt": 195641, "frameMs": 27.135, "milliseconds": 27.1593, "offset": 536348, "script": 109, "vmMs": 0.0242} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 22.733 | {"attempt": 213307, "frameMs": 22.687, "milliseconds": 22.7328, "offset": 55224, "script": 109, "vmMs": 0.0457} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.123 | {"attempt": 232374, "frameMs": 17.0991, "milliseconds": 17.123, "offset": 551544, "script": 109, "vmMs": 0.0237} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.262 | {"attempt": 241387, "frameMs": 17.2058, "milliseconds": 17.262, "offset": 70184, "script": 109, "vmMs": 0.0562} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 29.527 | {"attempt": 257873, "frameMs": 7.7246, "milliseconds": 29.5266, "offset": 1760, "script": 17525, "vmMs": 21.8019} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 276.856 | {"attempt": 257956, "frameMs": 17.6236, "milliseconds": 276.8565, "offset": 107724, "script": 11543, "vmMs": 259.2328} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 18.439 | {"attempt": 259748, "frameMs": 18.4122, "milliseconds": 18.439, "offset": 107724, "script": 11543, "vmMs": 0.0267} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 33.288 | {"attempt": 260736, "frameMs": 32.403, "milliseconds": 33.288, "offset": 13360, "script": 11543, "vmMs": 0.8849} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 30.857 | {"attempt": 260755, "frameMs": 30.7975, "milliseconds": 30.8571, "offset": 13360, "script": 11543, "vmMs": 0.0596} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 25.926 | {"attempt": 261600, "frameMs": 25.8885, "milliseconds": 25.9262, "offset": 13936, "script": 11543, "vmMs": 0.0376} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 19.188 | {"attempt": 272184, "frameMs": 0.0122, "milliseconds": 19.1876, "offset": 19936, "script": 17735, "vmMs": 19.1753} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 22.504 | {"attempt": 272201, "frameMs": 9.9098, "milliseconds": 22.5039, "offset": 860, "script": 17524, "vmMs": 12.5935} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 18.212 | {"attempt": 277808, "frameMs": 9.1109, "milliseconds": 18.2125, "offset": 7220, "script": 17524, "vmMs": 9.1015} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 20.505 | {"attempt": 277839, "frameMs": 9.3413, "milliseconds": 20.5049, "offset": 152240, "script": 17735, "vmMs": 11.1635} |
| Tools/Artifacts/Frontend576/CodexParty625PlayerD/native-party-entry623 | 17.372 | {"attempt": 282867, "frameMs": 0, "milliseconds": 17.3723, "offset": -1, "script": -1, "vmMs": 0} |

## FB-033: Canonical first FIELD to Party entry623 frontier (open)

**Where:** Every over-target raw View.Update from626PlayerE; source/phase/VM/frame split retained. Observer/controller cost excluded; no full-frame acceptance.

**Likely cause:** Unresolved per-row raw VM/presentation cost; one new branch workload does not establish recurring cause or resolve prior outliers.

**Likely solution:** Use focused owner/preparation/presentation diagnostics at affected instructions; no unchanged full route or isolated interval optimization.

Registered failures: `ce55f531a1e0da3c36495032`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 94.099 | {"attempt": 1, "frameMs": 39.0091, "milliseconds": 94.0987, "offset": 652, "script": 17731, "vmMs": 55.088} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 23.088 | {"attempt": 18882, "frameMs": 22.338, "milliseconds": 23.0877, "offset": 792, "script": 17731, "vmMs": 0.7496} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.037 | {"attempt": 29236, "frameMs": 18.6281, "milliseconds": 20.0365, "offset": 792, "script": 17731, "vmMs": 1.4082} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 23.863 | {"attempt": 34263, "frameMs": 23.0546, "milliseconds": 23.8626, "offset": 792, "script": 17731, "vmMs": 0.8079} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.401 | {"attempt": 45713, "frameMs": 17.5916, "milliseconds": 18.4006, "offset": 792, "script": 17731, "vmMs": 0.8089} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 25.465 | {"attempt": 52021, "frameMs": 7.747, "milliseconds": 25.4653, "offset": 9936, "script": 17733, "vmMs": 17.7181} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 25.239 | {"attempt": 52037, "frameMs": 25.2183, "milliseconds": 25.2386, "offset": 9936, "script": 17733, "vmMs": 0.0202} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 28.657 | {"attempt": 52055, "frameMs": 28.6342, "milliseconds": 28.6575, "offset": 9936, "script": 17733, "vmMs": 0.0231} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 29.570 | {"attempt": 60417, "frameMs": 0.0143, "milliseconds": 29.5698, "offset": 2760, "script": 17738, "vmMs": 29.5554} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 26.167 | {"attempt": 91808, "frameMs": 26.1438, "milliseconds": 26.1674, "offset": 536348, "script": 109, "vmMs": 0.0234} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 32.054 | {"attempt": 91906, "frameMs": 32.0308, "milliseconds": 32.0541, "offset": 536348, "script": 109, "vmMs": 0.0231} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 19.469 | {"attempt": 92470, "frameMs": 19.4487, "milliseconds": 19.4688, "offset": 536348, "script": 109, "vmMs": 0.02} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 26.082 | {"attempt": 92768, "frameMs": 26.0579, "milliseconds": 26.0816, "offset": 536348, "script": 109, "vmMs": 0.0236} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.551 | {"attempt": 92940, "frameMs": 20.5254, "milliseconds": 20.5511, "offset": 536348, "script": 109, "vmMs": 0.0256} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 30.246 | {"attempt": 93121, "frameMs": 4.78, "milliseconds": 30.2461, "offset": 536348, "script": 109, "vmMs": 25.4657} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 19.450 | {"attempt": 93688, "frameMs": 19.4198, "milliseconds": 19.4496, "offset": 13572, "script": 109, "vmMs": 0.0297} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 22.508 | {"attempt": 100678, "frameMs": 22.4692, "milliseconds": 22.5082, "offset": 14152, "script": 109, "vmMs": 0.0389} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 23.566 | {"attempt": 103574, "frameMs": 23.5182, "milliseconds": 23.5663, "offset": 16008, "script": 109, "vmMs": 0.0481} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 19.339 | {"attempt": 103867, "frameMs": 19.3002, "milliseconds": 19.3386, "offset": 16040, "script": 109, "vmMs": 0.0383} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.427 | {"attempt": 104603, "frameMs": 20.3881, "milliseconds": 20.4265, "offset": 16260, "script": 109, "vmMs": 0.0383} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 23.867 | {"attempt": 105415, "frameMs": 23.8056, "milliseconds": 23.8675, "offset": 16464, "script": 109, "vmMs": 0.0617} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.899 | {"attempt": 105822, "frameMs": 20.8576, "milliseconds": 20.8987, "offset": 16496, "script": 109, "vmMs": 0.041} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 22.694 | {"attempt": 105847, "frameMs": 22.6525, "milliseconds": 22.6942, "offset": 16496, "script": 109, "vmMs": 0.0416} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 16.923 | {"attempt": 107071, "frameMs": 16.8987, "milliseconds": 16.9231, "offset": 536348, "script": 109, "vmMs": 0.0243} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.794 | {"attempt": 107129, "frameMs": 17.7688, "milliseconds": 17.7943, "offset": 536348, "script": 109, "vmMs": 0.0255} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.393 | {"attempt": 107258, "frameMs": 17.3656, "milliseconds": 17.3929, "offset": 536348, "script": 109, "vmMs": 0.0273} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 35.839 | {"attempt": 107301, "frameMs": 35.8213, "milliseconds": 35.8394, "offset": 536348, "script": 109, "vmMs": 0.018} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.628 | {"attempt": 107354, "frameMs": 17.6066, "milliseconds": 17.628, "offset": 536348, "script": 109, "vmMs": 0.0214} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.668 | {"attempt": 107380, "frameMs": 20.6451, "milliseconds": 20.668, "offset": 536348, "script": 109, "vmMs": 0.0227} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.649 | {"attempt": 108637, "frameMs": 17.6109, "milliseconds": 17.6486, "offset": 17856, "script": 109, "vmMs": 0.0376} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 25.738 | {"attempt": 111871, "frameMs": 25.7036, "milliseconds": 25.7377, "offset": 18500, "script": 109, "vmMs": 0.034} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 26.000 | {"attempt": 112747, "frameMs": 25.9635, "milliseconds": 26.0002, "offset": 18704, "script": 109, "vmMs": 0.0366} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 27.536 | {"attempt": 115573, "frameMs": 27.4951, "milliseconds": 27.5364, "offset": 19468, "script": 109, "vmMs": 0.0412} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 42.622 | {"attempt": 135110, "frameMs": 39.5109, "milliseconds": 42.6217, "offset": 536348, "script": 109, "vmMs": 3.1107} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.082 | {"attempt": 145424, "frameMs": 18.0158, "milliseconds": 18.0825, "offset": 29716, "script": 109, "vmMs": 0.0666} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.593 | {"attempt": 145453, "frameMs": 20.5277, "milliseconds": 20.5928, "offset": 29716, "script": 109, "vmMs": 0.0649} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 16.781 | {"attempt": 146800, "frameMs": 16.7374, "milliseconds": 16.7809, "offset": 30328, "script": 109, "vmMs": 0.0434} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.358 | {"attempt": 151074, "frameMs": 20.3173, "milliseconds": 20.358, "offset": 40684, "script": 109, "vmMs": 0.0403} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.327 | {"attempt": 151344, "frameMs": 17.2791, "milliseconds": 17.3268, "offset": 40716, "script": 109, "vmMs": 0.0476} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 27.132 | {"attempt": 151357, "frameMs": 27.0928, "milliseconds": 27.1316, "offset": 40716, "script": 109, "vmMs": 0.0387} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.762 | {"attempt": 152207, "frameMs": 18.7118, "milliseconds": 18.7625, "offset": 536348, "script": 109, "vmMs": 0.0506} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 19.963 | {"attempt": 152232, "frameMs": 19.9109, "milliseconds": 19.963, "offset": 536348, "script": 109, "vmMs": 0.052} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.038 | {"attempt": 152730, "frameMs": 19.9511, "milliseconds": 20.0377, "offset": 41852, "script": 109, "vmMs": 0.0865} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 22.250 | {"attempt": 153126, "frameMs": 22.1888, "milliseconds": 22.25, "offset": 42260, "script": 109, "vmMs": 0.0612} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.611 | {"attempt": 153528, "frameMs": 17.576, "milliseconds": 17.6114, "offset": 42432, "script": 109, "vmMs": 0.0351} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.528 | {"attempt": 154970, "frameMs": 18.4924, "milliseconds": 18.5278, "offset": 42840, "script": 109, "vmMs": 0.0353} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.404 | {"attempt": 156591, "frameMs": 17.3818, "milliseconds": 17.4037, "offset": 536348, "script": 109, "vmMs": 0.0217} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 36.508 | {"attempt": 160403, "frameMs": 36.4835, "milliseconds": 36.5076, "offset": 536348, "script": 109, "vmMs": 0.024} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.562 | {"attempt": 166891, "frameMs": 18.5255, "milliseconds": 18.5621, "offset": 50928, "script": 109, "vmMs": 0.0365} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 23.447 | {"attempt": 167432, "frameMs": 23.4087, "milliseconds": 23.4468, "offset": 51336, "script": 109, "vmMs": 0.038} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 22.662 | {"attempt": 167964, "frameMs": 22.636, "milliseconds": 22.6616, "offset": 536348, "script": 109, "vmMs": 0.0255} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 20.226 | {"attempt": 196228, "frameMs": 20.192, "milliseconds": 20.2257, "offset": 69400, "script": 109, "vmMs": 0.0336} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 19.718 | {"attempt": 209184, "frameMs": 19.6775, "milliseconds": 19.718, "offset": 75376, "script": 109, "vmMs": 0.0403} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 21.539 | {"attempt": 209213, "frameMs": 21.4746, "milliseconds": 21.5394, "offset": 75376, "script": 109, "vmMs": 0.0646} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 29.199 | {"attempt": 212221, "frameMs": 7.6531, "milliseconds": 29.1986, "offset": 1760, "script": 17525, "vmMs": 21.5454} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 423.130 | {"attempt": 212310, "frameMs": 7.9941, "milliseconds": 423.1297, "offset": 107724, "script": 11543, "vmMs": 415.1355} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.248 | {"attempt": 213288, "frameMs": 15.9742, "milliseconds": 17.2483, "offset": 12064, "script": 11543, "vmMs": 1.274} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.770 | {"attempt": 213316, "frameMs": 18.7272, "milliseconds": 18.77, "offset": 12064, "script": 11543, "vmMs": 0.0427} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.836 | {"attempt": 213755, "frameMs": 18.802, "milliseconds": 18.8358, "offset": 12472, "script": 11543, "vmMs": 0.0336} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.999 | {"attempt": 214054, "frameMs": 18.9774, "milliseconds": 18.9987, "offset": 107724, "script": 11543, "vmMs": 0.0212} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.973 | {"attempt": 214062, "frameMs": 18.952, "milliseconds": 18.9734, "offset": 107724, "script": 11543, "vmMs": 0.0212} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 23.934 | {"attempt": 219235, "frameMs": 23.8969, "milliseconds": 23.9336, "offset": 14956, "script": 11543, "vmMs": 0.0366} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.349 | {"attempt": 219637, "frameMs": 17.3179, "milliseconds": 17.349, "offset": 107724, "script": 11543, "vmMs": 0.0309} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.602 | {"attempt": 219639, "frameMs": 17.5786, "milliseconds": 17.6016, "offset": 107724, "script": 11543, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 17.629 | {"attempt": 219641, "frameMs": 17.6032, "milliseconds": 17.6287, "offset": 107724, "script": 11543, "vmMs": 0.0254} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 21.159 | {"attempt": 219656, "frameMs": 21.1223, "milliseconds": 21.159, "offset": 15500, "script": 11543, "vmMs": 0.0367} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 23.737 | {"attempt": 219675, "frameMs": 23.7001, "milliseconds": 23.7367, "offset": 15500, "script": 11543, "vmMs": 0.0365} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 19.388 | {"attempt": 220366, "frameMs": 19.3525, "milliseconds": 19.3884, "offset": 15940, "script": 11543, "vmMs": 0.0358} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.946 | {"attempt": 226653, "frameMs": 0.0157, "milliseconds": 18.9456, "offset": 19936, "script": 17735, "vmMs": 18.9299} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 24.416 | {"attempt": 226670, "frameMs": 11.5569, "milliseconds": 24.4158, "offset": 860, "script": 17524, "vmMs": 12.8588} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 18.892 | {"attempt": 232130, "frameMs": 9.1028, "milliseconds": 18.8921, "offset": 7220, "script": 17524, "vmMs": 9.7892} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 21.098 | {"attempt": 232160, "frameMs": 9.7198, "milliseconds": 21.0975, "offset": 152240, "script": 17735, "vmMs": 11.3775} |
| Tools/Artifacts/Frontend576/CodexParty626PlayerE/native-party-entry623 | 19.922 | {"attempt": 237129, "frameMs": 0.0352, "milliseconds": 19.9217, "offset": 3776, "script": 17527, "vmMs": 19.8864} |

## FB-034: Canonical Party actual-draw observation627 (open)

**Where:** All over-target raw View.Update samples from627PlayerG; observer excluded, not complete-frame acceptance

**Likely cause:** Unresolved per-row VM/presentation cost; isolated frontier does not establish recurring cause or close prior failures.

**Likely solution:** Focused owner/preparation/presentation diagnostics; no unchanged route or isolated interval replay.

Registered failures: `586fb9fb111004a267416279`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 88.266 | {"attempt": 1, "frameMs": 29.1309, "milliseconds": 88.2657, "offset": 652, "script": 17731, "vmMs": 59.1334} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 27.445 | {"attempt": 574, "frameMs": 27.4125, "milliseconds": 27.4445, "offset": 652, "script": 17731, "vmMs": 0.0319} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.169 | {"attempt": 26399, "frameMs": 18.4208, "milliseconds": 19.1687, "offset": 792, "script": 17731, "vmMs": 0.7479} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 35.529 | {"attempt": 37633, "frameMs": 34.7198, "milliseconds": 35.5288, "offset": 792, "script": 17731, "vmMs": 0.8089} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 45.090 | {"attempt": 43780, "frameMs": 43.8873, "milliseconds": 45.0901, "offset": 792, "script": 17731, "vmMs": 1.2027} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 28.950 | {"attempt": 64994, "frameMs": 11.462, "milliseconds": 28.95, "offset": 9936, "script": 17733, "vmMs": 17.4879} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.921 | {"attempt": 73693, "frameMs": 0.0141, "milliseconds": 25.9206, "offset": 2760, "script": 17738, "vmMs": 25.9065} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.357 | {"attempt": 82885, "frameMs": 0.0121, "milliseconds": 17.3574, "offset": 2760, "script": 17738, "vmMs": 17.3453} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.251 | {"attempt": 89729, "frameMs": 0.0103, "milliseconds": 18.2506, "offset": 2760, "script": 17738, "vmMs": 18.2402} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.151 | {"attempt": 103417, "frameMs": 17.1223, "milliseconds": 17.1511, "offset": 536348, "script": 109, "vmMs": 0.0288} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 30.971 | {"attempt": 103865, "frameMs": 6.7118, "milliseconds": 30.9709, "offset": 536348, "script": 109, "vmMs": 24.259} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 20.138 | {"attempt": 112440, "frameMs": 20.1033, "milliseconds": 20.1381, "offset": 13980, "script": 109, "vmMs": 0.0348} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.814 | {"attempt": 113621, "frameMs": 18.7705, "milliseconds": 18.8135, "offset": 14356, "script": 109, "vmMs": 0.0429} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 16.728 | {"attempt": 119143, "frameMs": 16.6845, "milliseconds": 16.7279, "offset": 16496, "script": 109, "vmMs": 0.0434} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.371 | {"attempt": 119552, "frameMs": 18.295, "milliseconds": 18.3706, "offset": 16924, "script": 109, "vmMs": 0.0756} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 20.991 | {"attempt": 120894, "frameMs": 20.9274, "milliseconds": 20.9909, "offset": 536348, "script": 109, "vmMs": 0.0635} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.220 | {"attempt": 122889, "frameMs": 19.1853, "milliseconds": 19.2195, "offset": 18060, "script": 109, "vmMs": 0.0341} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.134 | {"attempt": 131081, "frameMs": 18.0851, "milliseconds": 18.1337, "offset": 19704, "script": 109, "vmMs": 0.0485} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 16.929 | {"attempt": 152839, "frameMs": 16.8897, "milliseconds": 16.9291, "offset": 21316, "script": 109, "vmMs": 0.0394} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 23.639 | {"attempt": 152865, "frameMs": 23.6046, "milliseconds": 23.6389, "offset": 21316, "script": 109, "vmMs": 0.0342} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 27.362 | {"attempt": 153175, "frameMs": 27.313, "milliseconds": 27.3616, "offset": 21724, "script": 109, "vmMs": 0.0486} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 20.791 | {"attempt": 164543, "frameMs": 20.7583, "milliseconds": 20.7905, "offset": 536348, "script": 109, "vmMs": 0.0322} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.324 | {"attempt": 168210, "frameMs": 19.2776, "milliseconds": 19.3236, "offset": 29072, "script": 109, "vmMs": 0.046} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 31.224 | {"attempt": 172802, "frameMs": 31.1862, "milliseconds": 31.2236, "offset": 30904, "script": 109, "vmMs": 0.0373} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 22.724 | {"attempt": 175617, "frameMs": 22.6961, "milliseconds": 22.7236, "offset": 536348, "script": 109, "vmMs": 0.0275} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.171 | {"attempt": 176330, "frameMs": 17.1391, "milliseconds": 17.171, "offset": 40684, "script": 109, "vmMs": 0.0318} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 16.811 | {"attempt": 205465, "frameMs": 16.7809, "milliseconds": 16.8105, "offset": 58388, "script": 109, "vmMs": 0.0295} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.252 | {"attempt": 209708, "frameMs": 19.2301, "milliseconds": 19.2517, "offset": 536348, "script": 109, "vmMs": 0.0216} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.531 | {"attempt": 220384, "frameMs": 18.5077, "milliseconds": 18.5306, "offset": 536348, "script": 109, "vmMs": 0.0229} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 21.047 | {"attempt": 223843, "frameMs": 21.0077, "milliseconds": 21.0473, "offset": 67676, "script": 109, "vmMs": 0.0395} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 22.173 | {"attempt": 224277, "frameMs": 22.1325, "milliseconds": 22.1729, "offset": 67848, "script": 109, "vmMs": 0.0404} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.012 | {"attempt": 230164, "frameMs": 18.9615, "milliseconds": 19.0118, "offset": 70760, "script": 109, "vmMs": 0.0503} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 28.404 | {"attempt": 244698, "frameMs": 8, "milliseconds": 28.4038, "offset": 1760, "script": 17525, "vmMs": 20.4037} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 268.712 | {"attempt": 244785, "frameMs": 9.2065, "milliseconds": 268.7124, "offset": 107724, "script": 11543, "vmMs": 259.5058} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.408 | {"attempt": 248388, "frameMs": 18.3714, "milliseconds": 18.4084, "offset": 13936, "script": 11543, "vmMs": 0.0369} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.788 | {"attempt": 255550, "frameMs": 19.7544, "milliseconds": 19.7879, "offset": 17600, "script": 11543, "vmMs": 0.0335} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 21.945 | {"attempt": 256423, "frameMs": 21.9062, "milliseconds": 21.9446, "offset": 18552, "script": 11543, "vmMs": 0.0383} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 29.114 | {"attempt": 258477, "frameMs": 29.0857, "milliseconds": 29.1136, "offset": 107724, "script": 11543, "vmMs": 0.0279} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.457 | {"attempt": 258481, "frameMs": 0.0114, "milliseconds": 18.4568, "offset": 19936, "script": 17735, "vmMs": 18.4454} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.078 | {"attempt": 258498, "frameMs": 11.9289, "milliseconds": 25.078, "offset": 860, "script": 17524, "vmMs": 13.1491} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.385 | {"attempt": 264290, "frameMs": 12.7744, "milliseconds": 25.3854, "offset": 7220, "script": 17524, "vmMs": 12.6109} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 20.319 | {"attempt": 264320, "frameMs": 9.1258, "milliseconds": 20.3189, "offset": 152240, "script": 17735, "vmMs": 11.193} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.508 | {"attempt": 270017, "frameMs": 0.0441, "milliseconds": 18.5084, "offset": 3776, "script": 17527, "vmMs": 18.4642} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.333 | {"attempt": 328671, "frameMs": 0.0375, "milliseconds": 19.3329, "offset": 3776, "script": 17527, "vmMs": 19.2953} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.556 | {"attempt": 338410, "frameMs": 0.0488, "milliseconds": 17.5556, "offset": 3776, "script": 17527, "vmMs": 17.5067} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 16.996 | {"attempt": 341399, "frameMs": 0.0386, "milliseconds": 16.9957, "offset": 3776, "script": 17527, "vmMs": 16.957} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 16.762 | {"attempt": 350581, "frameMs": 0.041, "milliseconds": 16.7625, "offset": 3776, "script": 17527, "vmMs": 16.7215} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.148 | {"attempt": 360839, "frameMs": 0.0378, "milliseconds": 18.1479, "offset": 3776, "script": 17527, "vmMs": 18.11} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.315 | {"attempt": 384075, "frameMs": 0.2255, "milliseconds": 17.3146, "offset": 3776, "script": 17527, "vmMs": 17.089} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 22.151 | {"attempt": 384400, "frameMs": 0.1772, "milliseconds": 22.1507, "offset": 3776, "script": 17527, "vmMs": 21.9734} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.461 | {"attempt": 401280, "frameMs": 0.0352, "milliseconds": 17.4612, "offset": 3776, "script": 17527, "vmMs": 17.426} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 21.428 | {"attempt": 402567, "frameMs": 0.043, "milliseconds": 21.4281, "offset": 3776, "script": 17527, "vmMs": 21.385} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.261 | {"attempt": 410433, "frameMs": 0.0378, "milliseconds": 17.2608, "offset": 3776, "script": 17527, "vmMs": 17.2229} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 20.421 | {"attempt": 423334, "frameMs": 0.0407, "milliseconds": 20.421, "offset": 3776, "script": 17527, "vmMs": 20.3803} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.742 | {"attempt": 424538, "frameMs": 0.0381, "milliseconds": 19.7422, "offset": 3776, "script": 17527, "vmMs": 19.7041} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 34.345 | {"attempt": 428892, "frameMs": 0.0405, "milliseconds": 34.3446, "offset": 3776, "script": 17527, "vmMs": 34.304} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.063 | {"attempt": 447054, "frameMs": 0.0363, "milliseconds": 17.063, "offset": 3776, "script": 17527, "vmMs": 17.0266} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.811 | {"attempt": 468302, "frameMs": 0.0364, "milliseconds": 25.8108, "offset": 3776, "script": 17527, "vmMs": 25.7744} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.740 | {"attempt": 506220, "frameMs": 0.0379, "milliseconds": 25.7399, "offset": 3776, "script": 17527, "vmMs": 25.7019} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.499 | {"attempt": 508448, "frameMs": 0.0428, "milliseconds": 25.4988, "offset": 3776, "script": 17527, "vmMs": 25.456} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 28.719 | {"attempt": 524820, "frameMs": 0.0417, "milliseconds": 28.7189, "offset": 3776, "script": 17527, "vmMs": 28.6772} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.759 | {"attempt": 528546, "frameMs": 0.0381, "milliseconds": 18.7586, "offset": 3776, "script": 17527, "vmMs": 18.7205} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 22.647 | {"attempt": 541500, "frameMs": 0.0406, "milliseconds": 22.6467, "offset": 3776, "script": 17527, "vmMs": 22.6061} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 24.104 | {"attempt": 566422, "frameMs": 0.0529, "milliseconds": 24.1036, "offset": 3776, "script": 17527, "vmMs": 24.0507} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 16.979 | {"attempt": 573879, "frameMs": 0.0398, "milliseconds": 16.9791, "offset": 3776, "script": 17527, "vmMs": 16.9393} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.165 | {"attempt": 584841, "frameMs": 0.0436, "milliseconds": 19.1649, "offset": 3776, "script": 17527, "vmMs": 19.1213} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 16.904 | {"attempt": 656421, "frameMs": 0.0385, "milliseconds": 16.9036, "offset": 3776, "script": 17527, "vmMs": 16.865} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.453 | {"attempt": 697315, "frameMs": 0.0385, "milliseconds": 19.453, "offset": 3776, "script": 17527, "vmMs": 19.4145} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.770 | {"attempt": 700204, "frameMs": 0.0384, "milliseconds": 19.7698, "offset": 3776, "script": 17527, "vmMs": 19.7313} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.800 | {"attempt": 706612, "frameMs": 0.0367, "milliseconds": 17.7996, "offset": 3776, "script": 17527, "vmMs": 17.7628} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.021 | {"attempt": 709730, "frameMs": 0.0363, "milliseconds": 17.0213, "offset": 3776, "script": 17527, "vmMs": 16.985} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 17.313 | {"attempt": 712831, "frameMs": 0.0377, "milliseconds": 17.313, "offset": 3776, "script": 17527, "vmMs": 17.2752} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 31.822 | {"attempt": 718920, "frameMs": 0.0436, "milliseconds": 31.8217, "offset": 3776, "script": 17527, "vmMs": 31.778} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.830 | {"attempt": 788904, "frameMs": 0.0416, "milliseconds": 25.83, "offset": 3776, "script": 17527, "vmMs": 25.7883} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 30.585 | {"attempt": 790013, "frameMs": 0.0358, "milliseconds": 30.5849, "offset": 3776, "script": 17527, "vmMs": 30.5491} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 25.388 | {"attempt": 803063, "frameMs": 0.0516, "milliseconds": 25.3884, "offset": 3776, "script": 17527, "vmMs": 25.3367} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 18.528 | {"attempt": 819279, "frameMs": 0.0366, "milliseconds": 18.528, "offset": 3776, "script": 17527, "vmMs": 18.4913} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 20.172 | {"attempt": 841335, "frameMs": 0.0412, "milliseconds": 20.1724, "offset": 3776, "script": 17527, "vmMs": 20.1312} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 19.556 | {"attempt": 949573, "frameMs": 0.0406, "milliseconds": 19.5563, "offset": 3776, "script": 17527, "vmMs": 19.5157} |
| Tools/Artifacts/Frontend576/CodexParty627PlayerG/native-party-entry623 | 24.229 | {"attempt": 983704, "frameMs": 0.0329, "milliseconds": 24.2289, "offset": 3776, "script": 17527, "vmMs": 24.1959} |

## FB-035: Canonical Party actual-draw publication628 (open)

**Where:** All over-target raw View.Update samples from628PlayerH; observer excluded, not complete-frame acceptance

**Likely cause:** Unresolved per-row VM/presentation cost; isolated frontier does not establish recurring cause or close prior failures.

**Likely solution:** Focused owner/preparation/presentation diagnostics; no unchanged route or isolated interval replay.

Registered failures: `78ea2b211de013ad5b4dc086`

| Run | ms | Note |
|---|---|---|
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 86.318 | {"attempt": 1, "frameMs": 26.7606, "milliseconds": 86.3178, "offset": 652, "script": 17731, "vmMs": 59.5553} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.607 | {"attempt": 450, "frameMs": 17.5872, "milliseconds": 17.6069, "offset": 652, "script": 17731, "vmMs": 0.0197} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 19.803 | {"attempt": 16378, "frameMs": 19.1226, "milliseconds": 19.8034, "offset": 792, "script": 17731, "vmMs": 0.6807} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.591 | {"attempt": 34111, "frameMs": 16.8736, "milliseconds": 17.5914, "offset": 792, "script": 17731, "vmMs": 0.7177} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 16.773 | {"attempt": 36302, "frameMs": 16.042, "milliseconds": 16.7734, "offset": 792, "script": 17731, "vmMs": 0.7313} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.433 | {"attempt": 38934, "frameMs": 17.4971, "milliseconds": 18.4334, "offset": 792, "script": 17731, "vmMs": 0.9362} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.052 | {"attempt": 40663, "frameMs": 17.1665, "milliseconds": 18.0521, "offset": 792, "script": 17731, "vmMs": 0.8855} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.401 | {"attempt": 41019, "frameMs": 16.637, "milliseconds": 17.4015, "offset": 792, "script": 17731, "vmMs": 0.7644} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 19.031 | {"attempt": 41852, "frameMs": 17.8168, "milliseconds": 19.0311, "offset": 792, "script": 17731, "vmMs": 1.2143} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 21.825 | {"attempt": 58111, "frameMs": 7.5431, "milliseconds": 21.8252, "offset": 9936, "script": 17733, "vmMs": 14.282} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 22.687 | {"attempt": 58142, "frameMs": 22.6636, "milliseconds": 22.6873, "offset": 9936, "script": 17733, "vmMs": 0.0235} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 20.569 | {"attempt": 58166, "frameMs": 20.5478, "milliseconds": 20.5689, "offset": 9936, "script": 17733, "vmMs": 0.021} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 25.195 | {"attempt": 58190, "frameMs": 25.1721, "milliseconds": 25.1953, "offset": 9936, "script": 17733, "vmMs": 0.0232} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 31.306 | {"attempt": 66484, "frameMs": 0.0125, "milliseconds": 31.3062, "offset": 2760, "script": 17738, "vmMs": 31.2937} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.797 | {"attempt": 80688, "frameMs": 0.0102, "milliseconds": 18.7966, "offset": 2760, "script": 17738, "vmMs": 18.7863} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.595 | {"attempt": 95242, "frameMs": 6.3081, "milliseconds": 18.5952, "offset": 536348, "script": 109, "vmMs": 12.2871} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 20.458 | {"attempt": 109313, "frameMs": 20.4463, "milliseconds": 20.4581, "offset": 16008, "script": 109, "vmMs": 0.0117} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 16.686 | {"attempt": 111877, "frameMs": 16.6348, "milliseconds": 16.6857, "offset": 16496, "script": 109, "vmMs": 0.0507} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 19.105 | {"attempt": 113363, "frameMs": 19.0816, "milliseconds": 19.1053, "offset": 536348, "script": 109, "vmMs": 0.0237} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.219 | {"attempt": 114795, "frameMs": 18.1797, "milliseconds": 18.2194, "offset": 17856, "script": 109, "vmMs": 0.0396} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 20.835 | {"attempt": 120044, "frameMs": 20.7946, "milliseconds": 20.8349, "offset": 19044, "script": 109, "vmMs": 0.0403} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.127 | {"attempt": 142325, "frameMs": 0.0135, "milliseconds": 17.1272, "offset": 20912, "script": 109, "vmMs": 17.1137} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.071 | {"attempt": 158974, "frameMs": 17.0362, "milliseconds": 17.071, "offset": 25948, "script": 109, "vmMs": 0.0347} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 16.709 | {"attempt": 183597, "frameMs": 16.6256, "milliseconds": 16.7085, "offset": 536348, "script": 109, "vmMs": 0.0828} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.446 | {"attempt": 192613, "frameMs": 18.4063, "milliseconds": 18.4461, "offset": 52620, "script": 109, "vmMs": 0.0398} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 21.623 | {"attempt": 194237, "frameMs": 21.5794, "milliseconds": 21.623, "offset": 53936, "script": 109, "vmMs": 0.0435} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.855 | {"attempt": 196989, "frameMs": 17.8167, "milliseconds": 17.8549, "offset": 55632, "script": 109, "vmMs": 0.038} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.516 | {"attempt": 204194, "frameMs": 18.4441, "milliseconds": 18.5157, "offset": 59796, "script": 109, "vmMs": 0.0715} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.330 | {"attempt": 206091, "frameMs": 18.3059, "milliseconds": 18.3296, "offset": 536348, "script": 109, "vmMs": 0.0236} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 20.532 | {"attempt": 208806, "frameMs": 20.4961, "milliseconds": 20.5319, "offset": 62748, "script": 109, "vmMs": 0.0357} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 25.544 | {"attempt": 234483, "frameMs": 25.5042, "milliseconds": 25.5438, "offset": 73716, "script": 109, "vmMs": 0.0396} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 21.066 | {"attempt": 237862, "frameMs": 21.0305, "milliseconds": 21.0658, "offset": 75344, "script": 109, "vmMs": 0.0352} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 28.626 | {"attempt": 241818, "frameMs": 7.9486, "milliseconds": 28.626, "offset": 1760, "script": 17525, "vmMs": 20.6773} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 270.119 | {"attempt": 241906, "frameMs": 9.012, "milliseconds": 270.1192, "offset": 107724, "script": 11543, "vmMs": 261.1071} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 16.758 | {"attempt": 242113, "frameMs": 15.7691, "milliseconds": 16.758, "offset": 11656, "script": 11543, "vmMs": 0.9887} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 19.938 | {"attempt": 242121, "frameMs": 19.8943, "milliseconds": 19.9377, "offset": 11656, "script": 11543, "vmMs": 0.0434} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 29.167 | {"attempt": 243327, "frameMs": 29.1429, "milliseconds": 29.1668, "offset": 107724, "script": 11543, "vmMs": 0.0238} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.689 | {"attempt": 243343, "frameMs": 17.6628, "milliseconds": 17.6888, "offset": 107724, "script": 11543, "vmMs": 0.0259} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 16.732 | {"attempt": 246266, "frameMs": 16.6686, "milliseconds": 16.7317, "offset": 14516, "script": 11543, "vmMs": 0.0631} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.204 | {"attempt": 248870, "frameMs": 17.1691, "milliseconds": 17.2037, "offset": 107724, "script": 11543, "vmMs": 0.0344} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.442 | {"attempt": 250255, "frameMs": 18.4171, "milliseconds": 18.4416, "offset": 107724, "script": 11543, "vmMs": 0.0244} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 17.242 | {"attempt": 255182, "frameMs": 0.0164, "milliseconds": 17.2421, "offset": 19936, "script": 17735, "vmMs": 17.2257} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 23.383 | {"attempt": 255199, "frameMs": 10.1567, "milliseconds": 23.3832, "offset": 860, "script": 17524, "vmMs": 13.2264} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 18.811 | {"attempt": 260771, "frameMs": 9.5087, "milliseconds": 18.8111, "offset": 7220, "script": 17524, "vmMs": 9.3023} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 21.203 | {"attempt": 260801, "frameMs": 9.7493, "milliseconds": 21.2034, "offset": 152240, "script": 17735, "vmMs": 11.4541} |
| Tools/Artifacts/Frontend576/CodexParty628PlayerH/native-party-entry623 | 20.029 | {"attempt": 266159, "frameMs": 0.0337, "milliseconds": 20.0291, "offset": 3776, "script": 17527, "vmMs": 19.9953} |
