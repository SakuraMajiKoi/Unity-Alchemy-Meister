# Documentation authority and search scope

Reviewed 2026-10-19. Permanent routing and trust policy for all documentation, local and external. It decides **where to look first and which claim to prefer**; it never replaces verification. Status stays in [ProjectProgress](ProjectProgress.md)/[Plan](Plan.md); topic intake stays in [DarkshadeReconciliation](DarkshadeReconciliation.md) and [the uninvestigated intake](<Game Systems/DarkshadeUninvestigated.md>).

Purpose: reduce reasoning, search time and mistakes. External references (Darkshade, OpenMaid Engine) are **starting points to go deeper**, never acceptance. When they are detailed enough, their claims are still verified; when they are not, continue from native evidence.

## Trust hierarchy

Higher tiers are preferred. Rank selects a starting point and the default when time-boxing; it does **not** resolve a conflict. Conflicts are resolved only by tier-1/2 evidence under the reconciliation rules, either side can win, and the rejected claim is retained.

| Tier | Source | Use | Never |
|---|---|---|---|
| 0 | Recorded user decisions and user-supplied native observations (native video, manual steps, confirmed timings) | Behavior/timing oracle within the recorded scope | Extrapolate beyond the recorded state/scope |
| 1 | Primary native evidence: effective VFS bytes (hash-pinned), `Original Translated Game/age.exe` through trusted Ghidra, our recorded native traces/golden masters | Proof of contracts | Run the original executable outside approved isolation |
| 2 | Our verified documentation, tests and artifacts with pinned identity: opcode index/inventory V entries, [NativeOpcodeEvidence](NativeOpcodeEvidence.md), subsystem specs, `Tools/Artifacts` | Reuse within recorded source/profile/preconditions | Treat historical "current/latest" labels, superseded claims or unrelated passes as present proof |
| 2r | `Doc/Readable_BIN_Files/` (immutable conversions) | Tier-1-equivalent **only** after its BIN SHA-256 matches the effective VFS ([ReadableBinReference](ReadableBinReference.md)); otherwise tier 3 | Edit, bulk-expose strings |
| 3 | Darkshade hand-written analysis (`Doc/Darkshade/docs/Game_Files/*.md`) and its core scripts (`.AI/Scripts&Tools`) | Best external lead for Kamidori: targets the **identical** `age.exe` (SHA-256 `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`, verified 2026-10-19) and the same Aroduc/Append build family; respect its own labels: *Verified structure* > *Semantic inference* > *Open* | Promote to acceptance; reuse its live/Frida or modified-EXE methods |
| 4 | Darkshade generated JSON/JSONL/CSV, `docs/`-root older intake, `.AI/Memory` | Machine indexes / pointers; query by key after re-pinning the source hash | Read in full; treat a layout or join as semantics; cite Memory as evidence (it calls itself subordinate) |
| 5 | OpenMaid Engine (`OpenMaidEngine/`) | Engine-generic hypotheses (SYS4/AGE structure, naming) | Transfer Himegari (SYS4422, save 3.10) addresses, `u004...` labels, counts or confidence to Kamidori (SYS4433, save 3.20) |
| 6 | Community material: Darkshade `docs/Wiki` (Fandom export), XLS workbook (`dokumen.tips_kamidori20130105new.xls`, states its data was *not* taken from game files), KamiModTools | Coverage prompts / checklists | Use any value as an ID, constant or formula without native proof |

Within one tier prefer: pinned hash over unpinned; static byte evidence over inference; newer dated revision over older copy (Darkshade `docs/Game_Files` supersedes the `docs/`-root intake, see below); independent oracle over self-consistency.

Darkshade scoping notes (source: Darkshade `.AI/Memory`, verified spot checks 2026-10-19):

- Its runtime results came from Frida attach/spawn on the running original, a user-run portable copy, or a **modified** test EXE (Overflow-Bug). Use them as documented observations scoped to their capture; they cannot be reproduced here and do not authorize those methods.
- Its toolkit VFS order (ALF → root → patch; append opener without a patch layer; no `.aroduc` tier) differs from ours. Our proven precedence governs; their differences are leads already in the intake.
- 82 of 85 `verify_*` scripts read their own `.AI/TEMP` outputs; only a few use independent oracles (e.g. clothing shortest-path, attack geometry, raw-word skill checks). A Darkshade "verified" result is self-consistency unless the script names an independent oracle.
- Skill-rule parts rest on player screenshots (`analyze_kamidori_skill_rules.py`), i.e. tier 6 strength.

## Darkshade search scope

Never grep, read or list-recursively these by default (≈14 GB / multi-hundred-MB files that drown searches):

- `Doc/Darkshade/.AI/TEMP/**` — **always excluded** (scratch/output; deletion candidate, see below).
- `Doc/Darkshade/docs/Wiki/**` — saved HTML; tier 6.
- Darkshade files ≥ 1 MB (31 files: `*.json`, `*.jsonl`, the 517 KB XLS is binary). Query only with targeted streaming probes (`python -I`, select keys/IDs, print numbers), never a full Read or unbounded grep.
- `Doc/Darkshade/.AI/Scripts&Tools/__pycache__/`.

Ripgrep/Grep: pass `--glob '!Doc/Darkshade/.AI/TEMP/**' --glob '!Doc/Darkshade/docs/Wiki/**'`, and `--max-filesize 1M` when Darkshade is in scope. Note `Doc/Darkshade/` is git-ignored, so plain `rg` skips it entirely; add `--no-ignore` only together with these exclusions.

### Read order for a Darkshade question

1. `docs/Game_Files/<topic>-analysis.md` (hand-written, < 260 KB each) for claims and their labels.
2. The generating script (semantic source of truth for how a generated table was derived): see the map below.
3. Shared core modules, which encode the format/VM knowledge reused by 40–100 scripts: `analyze_kamidori_clothing.py` (corpus/layout, 102 importers), `verify_kamidori_skill_effects.py` (verifier base, 75), `verify_kamidori_clothing.py` (ClothingVM, 52), `analyze_kamidori_maps.py` (MapVM, 45), `analyze_readable_bin_corpus.py` (BIN parse/signatures, 44), `verify_kamidori_enemies.py` (SourceVM bytecode interpreter, 13), `generate_toolkit_opcode_table.py` (opcode widths, framing only).
4. Only then a key-targeted probe of the generated JSON/CSV.
5. Then go deeper with tier-1 evidence before any implementation.

Generated output names below omit their `kamidori-` prefix; all live in `docs/Game_Files/`.

| Topic | Hand-written analysis (`docs/Game_Files/`) | Generator → output |
|---|---|---|
| Databases, columns, capacities, stat limits | `kamidori-databases-analysis.md`, `kamidori-data-tables.md`, `kamidori-database-capacities-and-stat-limits.md` | `document_script_analysis.py`, `enrich_script_databases.py` → database/script index md/csv, `database-records.jsonl` |
| Script corpus, opcodes, variants | `kamidori-script-analysis.md`, `kamidori-script-opcode-analysis.md`, `kamidori-native-engine-analysis.md`, `kamidori-dialog8-technical-string-variant-analysis.md` | `analyze_readable_bin_corpus.py` → TEMP → `document_script_analysis.py`; `native-opcode-catalog.json`, `script-variant-*.json` have **no producer** |
| Skills, titles | `kamidori-skill-effects-analysis.md`, `kamidori-skill-enemy-special-cases-analysis.md` | `analyze_kamidori_skill_effects.py` → `analyze_kamidori_skill_rules.py` → `skill-effects.json`, `skill-catalog.csv`; `analyze_kamidori_titles.py` (uses live captures) |
| Enemies, drops, levels | `kamidori-enemy-database-analysis.md` | `analyze_kamidori_enemies.py`, `analyze_kamidori_enemy_levels.py` |
| Clothing, gems | `kamidori-clothing-system-analysis.md` | `analyze_kamidori_clothing.py` |
| Alchemy, workshop, buildings, furniture | `kamidori-alchemy-workshop-analysis.md`, `kamidori-buildings-settlement-analysis.md` | `analyze_kamidori_alchemy.py`, `analyze_kamidori_buildings.py` |
| Item progression | `kamidori-item-progression-analysis.md` | `analyze_kamidori_item_progression.py` |
| Global battle arithmetic, level-up | `kamidori-global-battle-analysis.md`, `kamidori-raised-stat-ui-bug-analysis.md` | `analyze_kamidori_global_battle.py`, `analyze_kamidori_levelup*.py` |
| Maps, AI, movement, control, arena, objectives | `kamidori-map-analysis.md` | `analyze_kamidori_maps.py` → `map-structures.json` → `analyze_kamidori_map_*`/`*_ai*`/`object_*` (chain) |
| Quests, events, scenes (**quarantine**) | `kamidori-quest-analysis.md`, `kamidori-events-analysis.md`, `kamidori-scenes-analysis.md`, `kamidori-quest-events-scenes-preflight.md` | `analyze_kamidori_quest_*`, scene `inventory_*`/`extract_*`; `scene-structures.json`, `dynamic-script-connections.json`, `event-selection.json` have **no producer** |
| Text drawing | `TextHandlerAndTextDrawFindings.md`, `kamidori-text-draw-reference-evaluation.md` | — |
| Saves (metadata only) | `kamidori-save-collection-analysis.md` | inventory CSVs have no producer |
| Live/runtime, evidence ledger | `kamidori-offline-evidence-ledger.md`, `kamidori-residual-live-test-matrix.md`, `kamidori-runtime-*.md` | `kamidori_runtime_dumper.py` (**forbidden to run**) |
| File/archive layout, project structure | `kamidori-game-files-analysis.md`, `Structure.md` | `extract_alf_archives.py`, `audit_payload_headers.py` |
| Fan workbook / wiki | `kamidori-reference-workbook-analysis.md` | `read_kamidori_reference_workbook.py`, `analyze_kamidori_wiki.py` (tier 6) |

The full writer/verifier/input map, script families and TEMP coverage are retained in `Tools/Artifacts/DarkshadeAudit-20261019/` (git-ignored, `SHA256SUMS.txt`).

### Superseded and duplicate copies

The `Doc/Darkshade/docs/`-root intake reviewed on 2026-10-11 is superseded by `docs/Game_Files/` for four files (different hashes): `kamidori-databases-analysis.md`, `kamidori-dynamic-script-connections.json` (57 MB → 190 MB), `kamidori-native-engine-analysis.md`, `kamidori-scenes-analysis.md`. `kamidori-scene-structures.json` is byte-identical. The [reconciliation](DarkshadeReconciliation.md) therefore covers older revisions; the newer revisions and the remaining `Game_Files` documents are **not reconciled yet**.

## Executing Darkshade scripts

User decision 2026-10-19: Darkshade remains **documentation first**; its tooling is help only when needed. Running Frida or any other Darkshade tool requires asking the user for permission **each time**, and the request is made only when really necessary, i.e. when the run would replace a significant chunk of hypothesis testing and reasoning that documentation, scripts-as-text and our own native evidence cannot settle cheaply. The request names the question, the exact tool/command, what it launches/attaches/reads/writes, the expected saving and the artifact location. Permission covers that run only.

Installed saves: the user placed Darkshade test saves in the installed Eushully save location under `%LOCALAPPDATA%` (2026-10-19), overwriting the current ones; the user's own saves are backed up in a sibling `神採りアルケミーマイスター - Copy` folder. This changes no agent permission: agents still never read or write `%LOCALAPPDATA%`, never touch the backup, and a permitted live Darkshade run may use the installed test saves only as stated in that permission.

Without such permission, do not execute Darkshade scripts; with it, still follow the tool-isolation contract. Even with permission, never casually run `kamidori_runtime_dumper.py` / `kamidori_runtime_agent.js` (spawns or attaches Frida to the original game), `verify_kamidori_native_filter.py` (attaches), `build_overflow_active_test.py` (writes a patched EXE), `annotate_ida_functions.py` (saves an IDA database), `setup_*.ps1` (installs packages), or toolkit GUI verifiers (visible windows). The scripts are not runnable here anyway: 146 expect `Doc/Darkshade/Game_Files/` (absent; mapping to our `Doc/Readable_BIN_Files` is unverified) and 43 import absent `Core`/`Modding_Toolkit` packages.

## Quarantine

Darkshade Memory and analyses quote dialogue; the workbook has a replay sheet; `scene-structures`, `script-variant-string-roles`, runtime captures and TEMP save copies may hold protected text. Apply the protected-content quarantine to all of Darkshade: numeric/ID/hash metadata only.

## `.AI/TEMP` deletion assessment (not deleted)

13.0 GiB, 5,379 files, 21 subdirectories. The scripts do **not** name all files: 123 exactly, 2,992 only by run-folder/template pattern, 2,188 only by directory, 13 weak basename matches, **63 unnamed** (45 root files such as `kamidori-script-globals.jsonl`, the `luna-*` folders, `kamidori-live-inputs-*`). No script deletes TEMP or uses the system temp directory.

TEMP is mostly output, but deleting it loses inputs that cannot be regenerated here:

| Content | Size | Consequence of deletion |
|---|---:|---|
| `kamidori-runtime-captures/` | 12.0 GiB | Live Frida captures of the original; irreproducible under our rules. Read by title/character/wiki-check scripts. |
| `kamidori-ida-analysis/` | 1,496 files, 7 MB | IDA exports read by 20 scripts; generator pinned to an absolute `F:\` path. |
| TEMP root analysis JSON | 64 files, 537 MiB | Inputs of `document_script_analysis.py`, which writes `docs/Game_Files`; regenerating needs the absent `Game_Files/Readable_BIN_Files`. |
| `kamidori-wiki-20261005*` | 45 MB | Re-derivable from `docs/Wiki`. |
| `kamidori-runtime-deps/` | 130 MB | pip-installed Frida; not data. |
| `kamidori-native-filter-tests/`, `kamidori-runtime-tests/` | 175 MB, 1,081 files | Run output only. |
| `kamidori-live-inputs-20261014-*` | 9.4 MB | Save-file copies (`SAVE*.DAT/.STH/.BAK`); unreferenced; save/quarantine rules apply. |

Recommendation for the user's decision: if Darkshade regeneration or its IDA/runtime evidence may be needed, first move `kamidori-ida-analysis/` and the TEMP root files (≈545 MB) outside TEMP; the remainder is either reproducible, run output or live captures whose findings are already summarized in the hand-written reports. Until deleted, TEMP stays excluded from search.
