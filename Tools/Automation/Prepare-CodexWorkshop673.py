from pathlib import Path
p=Path('Doc/WorkshopMode673.md')
p.write_text('''# Workshop Mode 673 — bounded audit and development transition

Codex implementation takeover, 2026-10-21. Baseline: verified ClaudeFieldDevelopment672B; dirty tree retained. C3 OPEN, shipping save/load disabled.

## Audit before implementation

**Field Mode victory → town.** Hash-matched effective FIELD (`0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4`) at word CADA (byte 32BA4) routes ordinary victory without G537F8 through labyrinth test word CB12 (byte 32C84). Labyrinth 2 sets G0=3 at word CB25 (byte 32CD0); other labyrinths set G0=2 at CB48 (byte 32D5C). SYSTEM4 byte 1BB8 calls TOWN17734 for mode3; byte 1B68 calls ALLMAP17567 for mode2; mode6 calls STUDIO17736 at byte1C58. Source: Readable indexes/manifest and exact effective hashes in Tools/Artifacts/Workshop673/Audit/numeric.json. The initial FIELD slice in that file mistakenly used byte CADA; it is metadata only and is not evidence for the exit contract. The matching Readable numeric listing supplies the correct word/byte pair.

**Missing preparation (671K3).** ScriptClosure currently seeds only the SYSTEM4 FIELD call, GAMESTART and optional TITLE DebugMap. TOWN is a different SYSTEM4 branch, so its script and transitive literal/table closure, images, text and music are outside the development plan. Failure671K3 is retained. Existing withdraw=title intentionally bypasses this by a generated STAGECLOSE reset; it is not a town transition. Use a fresh native-withdraw victory layer for this milestone.

**Owners.** Canonical GameSession selects prepared.Core.Vm; legacy Prologue uses the same Sys4Vm implementation through a different host. There is no independent TownState/WorkshopState. VM owns global/local integer/float/string storage, pointer aliases, current-data banks, RNG and return stack (Sys4Vm.cs). STUDIO→STUDIO3→ALCHEMY and CHECKRECIPE own crafting; available inventory G7EA4F, recipe flags G8115F/GF686B, discovery current-data writes and GF35A2 are documented in GameplayRecipeDiscovery620. Equipment assignment G318D48 is derived from persistent G63905 and linked items (GameplayItemAssignments621). Day/upkeep/debt/upgrade/furniture commit contracts remain unknown (GameplayReconstruction619 and Game Systems/GameplaySettlementBoundaryCandidates-Codex-2026-10-18). EXPENSE/CALCSETTLE are calculation/preview evidence, not day commit proof.

**Town state.** SIINIT authors town background/preview/music G13EACC/D/E, overlays G13EACF[30], positions G13EAED/G13EB0B and navigation G13EB29. TOWN clears location status G3679, event selectors G13EBA1 and marker rows G13EBBF, then invokes namespace providers in context11. G3677 gates first-entry travel; G3697 records elapsed travel days. Town location2 normally selects mode6, subject to event offers. See Darkshade docs/Game_Files/kamidori-map-analysis.md (documentation starting point, verified against effective numeric TOWN/SIINIT, not blanket acceptance); OpenMaid opcode-reference.md only supplies secondary opcode2D8 context.

**Native save boundary.** SaveFormat.md: saved integer bank [0,FD40F), runtime size3D4301; six banks, variable strings, context prefix and width740 records (record semantics incomplete). Loader clears runtime storage, restores the saved prefix and runs CALLBACK_LOAD before resumed context. In inspected native slots, root SYSTEM4 context0 continuation index13 calls TOWN, index15 STUDIO (G0=3/6). Native SAVE screen uses GFD40F; canonical writer/load guard remains closed (GameSession.ValidateNativeSavePolicy). CaptureGlobalDataSnapshot excludes aliases, contexts, current-data and RNG, so it cannot implement session resume.

**Development state design boundary.** Opt-in versioned recipe/input journal, bound to exact effective scripts, profile and generated-layer hashes, written only under Ported Game/Saves or an isolated test root. Reconstruct into a fresh canonical owner; compare logical gameplay bank presence/values, current-data, RNG, root/context/interactive stop, prepared presentation/Sound readiness and complete published outcome before replacing the active session. Refuse incompatible/incomplete reconstruction and retain the old session. No arbitrary VM/frame serializer or native writer activation. Implementation follows a verified reachable Workshop Mode boundary; no debug-state persistence exists yet.

## Verification plan and ownership

Primary owns runtime closure/image planning and an in-player fixture; delegated read-only review audited state/save owners. A second read-only review audits outstanding exchange dependencies. No concurrent Unity or native tool runs.

Tier1: source/closure/load-site tests using effective VFS bytes, no protected text. Tier2: one exact fresh Unity build and bounded hidden input-driven Field Mode victory → town, game-owned frame/logs, no focus/global input/desktop capture. All failures and all active frames above16.67ms retained; any frame above33ms blocks performance acceptance. Existing672 Field Mode evidence is reused only as historical baseline, not acceptance of the new transition. Required manual major-system entry follows a verified current build.
''',encoding='utf-8',newline='\r\n')
# Retain and register two read-only command errors, with no unchanged reruns.
import json,hashlib,runpy
root=Path.cwd();a=root/'Tools/Artifacts/Workshop673/Audit'
failures=[('glob-search','rg was passed a PowerShell wildcard in a literal path; rg reported missing path/invalid filename. Replaced by directory plus -g.'),('profile-location','Get-Content guessed Sys4CanonicalDevelopmentProfile.cs; type actually lives in Sys4CanonicalDevelopmentTiming.cs. Located with rg before reading.')]
h=runpy.run_path(str(root/'Tools/Automation/Workflow-Hygiene.py'))
registry=h['load'](root,'Doc/WorkflowFailures.json')
for test,detail in failures:
 path=a/(test+'-failure.txt');path.write_text(detail,encoding='utf-8')
 event=dict(test='Workshop673-'+test,subsystem='read-only audit tooling',classification='tool-command',normalized_signature=detail,raw_signature=detail,evidence=dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest()))
 h['record_failure'](root,event,registry)
h['save'](root,'Doc/WorkflowFailures.json',registry)
