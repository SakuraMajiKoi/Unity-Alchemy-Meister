"""Generate the reviewed, attributed documentation intake; never reads game data.

Classification is a human-reviewed topic ledger, not keyword inference.
"""
import hashlib
import json
import os
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
DOC = ROOT / 'Doc'
SRC = DOC / 'Darkshade'
D = 'kamidori-databases-analysis.md'
E = 'kamidori-native-engine-analysis.md'
S = 'kamidori-scenes-analysis.md'
OLD = 'Doc/Readable_BIN_Files/Docs/kamidori-databases-analysis.md'
GS = 'Doc/Game Systems/README.md'
FMT = 'Doc/Sys4ScriptFormat.md'
NATIVE = 'Doc/NativeOpcodeEvidence.md'
CENSUS = 'Doc/OpcodeCensus.md'
SAVE = 'Doc/SaveFormat.md'
VFS = 'Doc/VfsAndPrologue.md'
READ = 'Doc/ReadableBinReference.md'
RNG = 'Doc/Game Systems/RNG/NativeRngContract.md'
ROLL = 'Doc/Game Systems/RNG/StoredRollBuffer.md'
ARM = 'Doc/Game Systems/Tables/CALCARM-equipment-vector.md'
REV = 'Doc/Game Systems/Tables/FieldMeanings/RevisionFields.md'
BOUNDS = 'Doc/Game Systems/Tables/FieldMeanings/InitializerBounds.md'
IDENTITY = 'Doc/Game Systems/AI/ParticipantDefinitionLinkage.md'
COLLECTION = 'Doc/EushullyRoomCollection.md'

# Category, title, incoming file, first/last line, comparison, local references.
TOPICS = [
('New', 'Trainer reference and fourteen human stat labels', D, 220, 296,
 'Incoming CP932 SpoilerAL correlation attributes working v2.0 addresses to an external user. Proposed order: Hit, Evade, Strength, Constitution, Intelligence, Resistance, Speed, Luck, Move, Service, maximum HP/SP/FS, CP. Existing SETEN14-cell copy is established; additional names, aliases and trainer anomalies require independent consumers. Trainer control ranges are not native bounds.', [OLD, ARM]),
('New', 'Initial Slot25 live character snapshot', D, 297, 326,
 'Reported30 characters/420 permanent values equal initial definitions, with zero EXP and differing initial levels. External capture provenance and snapshots are missing. These are not our immutable save fixtures; do not transfer external process IDs or user actions into our acceptance.', [GS, SAVE]),
('New', 'Canonical, roster, participant and field joins', D, 312, 399,
 'Additional SETCH alias route and candidate level0x6432D, EXP0x64391, permanent0x64715+canonical*14, cap0x64C8D+canonical*14 and equipment0x63905+roster*3. Incoming66-field inventory reports63 identified routes, candidate Move cap and unresolved permanent Critical/cap. Four selected slots, eight defaults and eleven working skills remain different.', [IDENTITY, GS]),
('New', 'Equipment removal and effective default attacks', D, 327, 348,
 'Reported Yuela/Crayl comparisons distinguish stored weapon0 from effective item1951/default0x2B91A4. Unequip delta is not the full removed weapon vector. Clothing restrictions and live status comparisons are external observations requiring missing artifacts.', [ARM, GS]),
('New', 'Resistance names, permanent state and rank display', D, 349, 358,
 'Candidate0x643F5+canonical*8; SETCH adds5 into0x53D42. Display columns1..7 are claimed Physical/Earth/Ice/Fire/Wind/Holy/Dark; rank0..11 maps F-/F/E/D/C/B/A/A+/S/S+/immunity/absorption. Column0 remains unknown. Our numeric clamp does not independently prove these labels.', [REV]),
('New', 'Natural cap consumers and saved-cap fallback', D, 400, 419,
 'INIT2 arrays already agree with local evidence. Added claims: row0 is natural fallback, ADDEXP/UNITECH consume it, saved nonzero caps override it and promotions add caps. Field labels and edited-limit behavior remain uninvestigated; no local bounds are replaced.', [BOUNDS]),
('New', 'Ordinary growth accumulator formula', D, 420, 478,
 'For exercised nonnegative inputs: T=A+G; Q=T/100; H=T%100; threshold=H*P/100; bonus=(R<threshold); nextStat=min(S+Q+bonus,C); nextAccumulator=0 on bonus else H. Candidate accumulator0x65205+canonical*14 and increment0x2C222C+canonical*14. Guaranteed gain alone does not reset the accumulator. Negative/overflow/cap paths remain unproved.', [ROLL, GS]),
('New', 'Marwen scaling, reused rolls and transition captures', D, 434, 605,
 'Claimed ordinary100/single-Ring150 multiplier acts on remainder threshold, not guaranteed quotient; Necklace200 is static and stacking unverified. Wil/Suina captures claim prepared-roll reuse/regeneration, accumulator persistence and separately applied promotion bonuses. Combined map/equipment intervals do not isolate equipment-only RNG triggers. External bounded results and later collector failure require missing artifacts.', [RNG, ROLL]),
('New', 'Title identity, effects, assignments and availability', D, 479, 535,
 'Reported30 initial/127 promotion titles, composite key(canonical,slot) at0x7E269+canonical*20+slot. CALCCC scratch stat0x2D201F/cap0x2D202D/resistance0x2D2017/Command0x2D2015..16 routes;414 skill assignments/245 grants. Defaults0x657E1 and availability0x65B01 differ from current selection. Equal translated names must not merge identities.', [GS, FMT]),
('New', 'Special title unlocks and source/reference differences', D, 536, 565,
 'Reported16 special keys/17 numeric scene writers, alternate producer paths, distinct wiki/native quest IDs and two original-versus-English Service differences. Wiki/native disagreements concern external references, not a proven local contract. Scheduler meanings and external editor priorities/user decisions are not adopted.', [GS, READ]),
('New', 'Enemy encyclopedia, scaling, caps and drop expansion', D, 90, 90,
 'Reported333 selected/282 original definitions, spawn/cap joins, highest-five exploration-level average and ordered drop claims extend our bounded linkage.445 shared named definitions are not all enemies. Supporting enemy/map/drop reports are absent; full AI is explicitly open.', [IDENTITY, 'Doc/Game Systems/AI/EnemyDecisionFrontier.md', OLD]),
('New', 'Recipe meanings, Evaluation and capability gates', D, 165, 183,
 'Additional labels: exclusion0x390759 versus required0x38E049, Guild/Synthesis ranks, facility and Knowledge/Sense gates.0x3A0159 is claimed Evaluation, repeat value/10, distinct from Synthesis EXP. Old wording was unresolved, so this is a provisional refinement, not a confirmed contradiction.', [OLD, GS]),
('New', 'Settlement, workshop, clothing and item progression', D, 152, 218,
 'Claims include492 recipes/27 mutations,26 clothing layouts,65 levelable items/363 levels,40 facilities,315 furniture/88 production records and settlement/Mastery formulas. Detailed linked reports and verifiers are missing. Source-qualified counts and external editor scope are leads, not production coverage.', [OLD, GS]),
('New', 'Supplementary semantic table leads', D, 606, 641,
 'Voice/history/configuration, profiles/bestiary, quest journal, objectives/glossary, animation timelines and opaque collection/substitution fields. Claimed26 regions/50 programs do not prove capacities. Original/Japanese versus selected English totals are profile-qualified. Protected content remains quarantined.', [OLD, COLLECTION, 'Doc/ConfigurationCharacterParity.md']),
('New', 'Native append opener qualification', E, 170, 177,
 'Base patch/root/archive path already agrees. Additional claim: append0x401410 tries record loose filename then archive, without the base trampoline;0x44E840 mounts selector catalogs. Native append behavior and our mod/remaster/translation selection contract have different scopes. Independently verify before changing precedence.', [VFS, READ]),
('New', 'Registration restrictions and external export coverage', E, 5, 43,
 'Incoming436 exported/decompiled handlers,425 comparable advances and39 annotations are external artifact claims.0x415A20 set:CreateObject restrictions qualify availability beyond constructor registration. Native catalog/IDA database/helpers were not supplied; matching input does not validate all semantics.', [CENSUS, 'Doc/Game Systems/Opcodes/DispatchInitialization.md']),
('New', 'Observer layout, bank swaps and side-effect constraints', E, 44, 112,
 'Additional six-bank swap0x6D, padding/sentinel allocation,28-byte string object layout, allocation-capable address resolver and locking handle accessor. The complete observer layout/design is not locally validated. Allocated extra cells are not automatically semantic or persisted fields; native helpers must not be invoked merely for inspection.', [SAVE, FMT]),
('New', 'Scene candidate census and conditional body footprints', S, 5, 32,
 'Incoming317 filename candidates,1797 SCINIT registrations/1794 joined roots in262 sources, three unresolved roots/55 unregistered candidates. Walker reports11105444 states,166459 local call/return edges,263154 destination candidates and4961 external call sites. Both branches are retained; instruction-run metadata is not story reachability, actual mutations or execution.', [CENSUS, READ]),
('New', 'Unregistered and hypothetical callback metadata', S, 39, 76,
 'Inactive-AE55-root walks and312 hypothetical7B target walks extend source metadata. Active restoration, dynamic local calls, service outcomes and live flags remain boundaries. Preserve local frame/continuation ownership as authority.', [FMT, NATIVE]),
('New', 'Two remap banks and catalog AGF joins', S, 78, 112,
 'Whole-corpus extension: candidate32-slot banks0x3D4220/0x3D4240,405 guards/890 mappings joined to AGF catalog IDs. Source guards and IDs do not prove current mount state, visuals or scene content. Keep resources opaque.', [SAVE, COLLECTION]),
('New', 'ADDITEM constant packets and append definitions', S, 113, 126,
 'Incoming120 calls/50 sources retain item/quantity constants, including SUB-encoded negatives. Base-only missing definitions have separate append writers. Category is an internal lookup; packet adjacency does not prove native inventory success.', [OLD, GS]),
('New', 'Entry latches and quest/item flag joins', S, 127, 150,
 'Incoming1723 ordinary latches,39 shared-cell entries/32 other prefixes and394 scalar quest-reference sites. Category-gated indirect item flag store is quantity-independent in the inspected slice. Stores do not establish eligibility suppression, quest completion or rewards.', [SAVE, GS]),
('New', 'Spawn, roster and removal caller packets', S, 151, 177,
 '114 ADDEN three-cell packets,62 roster calls,21 DELEN selectors and12 DELENMASS inclusive rectangle/filter packets. Spawn selectors remain distinct from definition IDs; raw93/service effects qualify stable roster inputs. Caller syntax is not runtime allocation, placement or removal.', [IDENTITY, 'Doc/Game Systems/Combat/OccupancyCoordinateSchema.md']),
('New', 'Literal helper packet and graph closure inventory', S, 178, 220,
 '1081 literal scene calls comprise1028 helper packets/53 numbered calls. Literal-only closure reaches92 sources/174 sites/138 edges without SCC cycles;25 dynamic sites remain unresolved. Zero direct quest-cell matches excludes only the named scalar filter, not indirect/bulk/native effects.', [CENSUS, GS]),
('New', 'ALLMAP, CLOSE and remaining provider candidates', S, 221, 283,
 'ALLMAP0x3D40C0 loop, four CLOSE sources/three conditional quest joins,24 same-pointer raw61 pairs across13 bases/38 candidate sources. Arbitrary32-cell scan windows do not prove table allocation. Evaluated indices, callback preservation, resource selection and invocation remain unknown.', [FMT, SAVE, GS]),
('New', 'Selected dynamic calls and index/writer provenance', S, 284, 311,
 '732 selected sources:7678 raw03=3733 literal+3945 dynamic;3944 immediate same-pointer binders (3939 raw61/five raw12C), plus SYSTEM4 global1270.3880 registered-body calls are a subset. Local/global index inventories,1944 remap scaffolds and bulk non-overlap claims remain static/external; aliases and native writes are not excluded.', [CENSUS, FMT, SAVE]),
('New', 'Physical call shapes and HMODE replay-grid candidates', S, 301, 316,
 '1265 physical scripts/1267 manifest rows/4609099 instructions/16381 calls (7655 literal/8726 dynamic),533 nonselected sources. Corrected comparison has zero new nonselected immediate shapes but one historical shape; prior binders are not reaching-definition proof.52 HMODE registrations in20x50 candidate grid do not prove native allocation.', [CENSUS, COLLECTION]),
('New', 'Description reference joins and missing literal cases', S, 317, 343,
 '37 initializer variants/14 targets,2181 selected writers/2173 resource-qualified joins and eight absent exact literal cases. Missing case is not empty text. Review numeric storage/control metadata only; do not display protected scene text. Full output/render helpers remain qualified.', [OLD, NATIVE, COLLECTION]),
('New', 'AGERC DLL callback and host service linkage', S, 49, 70,
 'Static selector8 callback/export/provider/vtable claims, including LABEL versus ABEL service tokens. Require supplied DLL/EXE identities and independent native checks. External GUI choice and callback return are unobserved; no modal UI is launched.', [NATIVE, FMT]),
('New', 'Complete direct raw93 and raw09 context effects', S, 33, 70,
 'Raw09/0x423B90 claimed40-frame reset/resource-zero load extends our deliberately incomplete reset boundary. Raw93 direct leaf effects are further detailed at report line347: numeric clears/-1 assignments, meanings unresolved. Do not infer stable roster inputs or complete native reset from local flag proof.', [NATIVE, FMT]),
('New', 'External writer and additive append feasibility', D, 578, 581,
 'Reported Rust writer reconstructs1265 versions/1210 hashes byte-identically. Engine report lines178..193 separately attributes selector4 autorun edits to definition761. External successful tests/user acceptance establish attributed feasibility only; no local compiler/package/native edit support or acceptance is added.', [GS, READ]),
('Existing', 'Authored definitions and addressing domains', D, 7, 27,
 'Four representations, typed bank cells, sparse writes and file byte60+4*word already documented; absence is not an initialized default.', [OLD, FMT]),
('Existing', 'Named catalogs and initializer families', D, 28, 54,
 'Fourteen named catalog bases/counts already in the Readable report; structural initializer inventory at lines185..218 also pre-exists. New semantic/completion claims are separately classified.', [OLD]),
('Existing', 'EBINIT numeric layout and SETEN copy', D, 55, 89,
 '0x2BEB7C definition and0x54062 participant14-cell copy already independently documented. Additional human stat labels remain New.', [OLD, IDENTITY]),
('Existing', 'Speaker forms, item matrices and examples', D, 92, 133,
 'CNINIT five-wide forms, distinct speaker IDs, item14/8/3-wide matrices, duplicate-name identity and item231/234/235 examples already in the older reference.', [OLD, ARM]),
('Existing', 'Conditional stock and three price columns', D, 134, 151,
 'SHINIT progression guards and SHOP purchase/sell-back versus CALCSETTLE own-store percentage arithmetic already present. Extended settlement/user statements remain New.', [OLD]),
('Existing', 'ALINIT counts and concrete recipe joins', D, 156, 180,
 '369 base/492 selected outputs, four ingredient slots and sample recipes already present. New semantic rank/gate/Evaluation labels remain provisional.', [OLD]),
('Existing', 'Native dispatch and269 active opcode census', E, 21, 29,
 '1024 defaults,437 slots/436 distinct handlers,AF/1A8 shared entry, non-NOP fallback and269 corpus-active opcodes agree with local evidence. These are scoped counts, not semantic completion.', ['Doc/Game Systems/Opcodes/DispatchInitialization.md', CENSUS]),
('Existing', 'Runtime/save vectors and integer storage codec', E, 71, 103,
 'Matching catalog runtime4014849/2/55284/2/2/2 differs deliberately from saved subset1037327/1/802/1/1/1. Rotate-XOR encode/decode is equivalent to local proof; plain on-disk BIN literals remain plain.', [SAVE, FMT]),
('Existing', 'Branch, pointer and frame identities', E, 113, 169,
 'Native code addresses versus word/file offsets, external versus intra-script calls, branch-1 behavior and40 frame slots agree. More precise local evaluation details remain authoritative.', [FMT, NATIVE]),
('Existing', 'Base override path and CRT identity', E, 170, 205,
 'Base trampoline patch/root/archive and per-thread CRT LCG214013/2531011,15-bit output, tick/key/reseed agree. Additional append path is New; exact RNG ordering is Less Detailed.', [VFS, RNG]),
('Existing', 'Authored stat bound arrays', D, 400, 417,
 'INIT2 hash, array words and three14-cell row values match our independent bounds audit. Additional cap consumers/labels are New.', [BOUNDS]),
('Existing', 'SC0000 guards and current-data primitives', S, 78, 94,
 'Existing SaveFormat pins39 SC0000 remap guards/bindings and post-load uncertainty. Raw1A2/1A3 current-data map primitives at incoming lines342..345 also agree with local opcode contracts; broader inventories are New.', [SAVE, NATIVE]),
('Less Detailed', 'Six native supplemental opcodes', E, 31, 43,
 'Our census supplies texture-mask/color-key/media-time purposes for24B/24C/2CA/2CB and synthetic contracts where incoming purposes remain open. Both agree on2D4 fmod/2D6 conversion.', [CENSUS]),
('Less Detailed', 'Arithmetic and operand evaluation order', E, 113, 169,
 'Local evidence includes native evaluation order, typed side effects, widths, fault priority and synthetic/authentic samples. Equation-level incoming summaries cannot replace it.', [NATIVE, FMT]),
('Less Detailed', 'Random primitive, seed and stored-roll ownership', E, 194, 205,
 'Local byte pins prove draw-before-bound-read, negative-bound remainder, phase/error order, thread-local setter/reseed and COMMITBTL writer/route qualifications beyond the incoming overview.', [RNG, ROLL]),
('Less Detailed', 'C8/AE timing and continuation', S, 39, 47,
 'Incoming conditional walker omits our host/graphics clocks, authored waits/input, producer timing, persistence and integration boundaries; static continuation is not live timing acceptance.', ['Doc/CombatNativeGraphicsWait.md', 'Doc/CombatContinuationClock.md', FMT]),
('Less Detailed', 'Graphics sources, queries and presentation', S, 95, 112,
 'Local1F9/216 meanings, source/target/device lifetimes, raw producers, range passes and intermediate output proofs are more comprehensive than wrappers/catalog remaps.', ['Doc/CombatNativeTargetCommands.md', 'Doc/CombatNativeRangePresentation.md', NATIVE]),
('Less Detailed', 'Text and font helper semantics', E, 135, 163,
 'Incoming21 wrappers leave helper/raster behavior open. Local font/GDI/ADV/metrics/wait evidence is richer; incoming Boolean21B agrees rather than conflicts.', ['Doc/CombatNativeFontProducer.md', 'Doc/NativeAdvText.md', NATIVE]),
('Less Detailed', 'Native saves and restoration', E, 167, 169,
 'Our container/CRC framing,152-slot bounds, decoded saved-word contract and high-bank restoration blockers exceed the incoming load/encryption caveat. External statement that native fixtures are absent (database line578) does not describe this workspace.', [SAVE]),
('Less Detailed', 'Callback transfer and persistence', S, 72, 76,
 'Local199/7C two-route cycle, input callbacks, producer ownership and continuation/persistence qualifications exceed the register/consumer relation in the incoming report.', [FMT, 'Doc/NativePresentationSaveMigration.md']),
('Less Detailed', 'Equipment, modifiers and combat calculations', D, 65, 119,
 'Our CALCARM/CALCREVISE ordered numeric audits add signed condition levels, clamp precedence, copy direction and counterexamples. Hit/critical/damage and CALCDMG/CALCILL contracts exceed incoming database/enemy summaries.', [ARM, REV, 'Doc/Game Systems/Combat/HitCriticalDamageContract.md', 'Doc/Game Systems/Combat/Modifiers/CALCDMG-ratio-band-contract.md', 'Doc/Game Systems/Combat/Modifiers/CALCILL-roll-gate-contract.md']),
('Less Detailed', 'AI frontier and collection shell safety', D, 185, 218,
 'Existing FIELD eligibility/decision-owner evidence pins scan order and unresolved full AI. Collection documentation proves shell/navigation guards and pre-resolution quarantine; incoming initializer candidates do not replace those contracts or authorize protected-content exposure.', ['Doc/Game Systems/AI/Ranking/FieldEligibilityScans.md', 'Doc/Game Systems/AI/Ranking/DecisionOwnerFrontier.md', COLLECTION]),
]


def relative(path, base):
    return os.path.relpath(path, base).replace('\\', '/')


def link(label, path, base):
    return '[' + label + '](<' + relative(path, base) + '>)'


def local_refs(record, base):
    return ', '.join(link(Path(p).stem, ROOT / p, base) for p in record['local_refs'])


def incoming_ref(record, base):
    a, b = record['incoming_lines']
    return link(record['incoming_file'].replace('kamidori-', '') + ':' + str(a) + '–' + str(b), SRC / record['incoming_file'], base)


def main():
    records = []
    indexes = Counter()
    prefixes = {'New': 'N', 'Existing': 'E', 'Less Detailed': 'L', 'Conflicting': 'C'}
    for category, title, file, start, end, detail, refs in TOPICS:
        indexes[category] += 1
        records.append({'id': prefixes[category] + f'{indexes[category]:02}', 'category': category,
                        'title': title, 'incoming_file': file, 'incoming_lines': [start, end],
                        'detail': detail, 'local_refs': refs,
                        'status': 'not investigated yet' if category == 'New' else 'documentation comparison only'})
    counts = {k: indexes[k] for k in ('New', 'Conflicting', 'Existing', 'Less Detailed')}
    inputs = {p.name: {'bytes': p.stat().st_size, 'sha256': hashlib.sha256(p.read_bytes()).hexdigest()}
              for p in sorted(SRC.iterdir()) if p.is_file()}
    local_pins = {p: hashlib.sha256((ROOT / p).read_bytes()).hexdigest()
                  for p in sorted({p for r in records for p in r['local_refs']})}
    ledger = {'audit_date': '2026-10-11', 'scope': 'all five files; reviewed semantic topic groups, not atomic statements or runtime acceptance',
              'status': 'provisional-uninvestigated', 'counts': counts, 'conflicts_resolved': 0,
              'inputs': inputs, 'local_document_pins': local_pins, 'records': records}
    (DOC / 'DarkshadeReconciliation.json').write_text(json.dumps(ledger, indent=2) + '\n', encoding='utf-8')
    lines = ['# Darkshade documentation reconciliation', '',
             'Reviewed 2026-10-11. Own documentation remains the preferred authority until independent evidence resolves a conflict or establishes a new contract. This is a documentation comparison; no original game, runtime, save, image or voice was executed or inspected. Numeric scene metadata was reviewed without displaying embedded scene text.', '',
             '## Scope, counts and reliability', '', '| Classification | Topic groups |', '|---|---:|']
    lines += ['| ' + k + ' | ' + str(v) + ' |' for k, v in counts.items()]
    lines += ['| Conflicts resolved | 0 |', '',
              '**Status: provisional / not investigated yet for new information.** All732/732 incoming selected-script hashes match our effective-corpus manifest. The scene JSON hash matches the dynamic JSON baseline. This establishes source identity and internal consistency, not new field meanings or external experiment results.', '',
              'The denominator is **' + str(len(records)) + ' reviewed topic groups**, not every assertion, literal, scene or catalog entry. Related claims are grouped; different facts in a paragraph can belong to different categories. Existing includes pre-existing imported Readable reference material, distinguished from independent local proof. No native accuracy percentage or completion percentage is inferred.', '',
              'Reliability is reported with `(open conflicts, resolved conflicts, less-detailed topics, uninvestigated new topics)` = **(0, 0, ' + str(counts['Less Detailed']) + ', ' + str(counts['New']) + ')**. Zero confirmed conflicts does not prove accuracy. Less Detailed measures where local evidence should continue to govern and reduces the useful novelty of those portions; it is not an error count. Every New topic remains provisional until investigated.', '',
              'Future status rules: an open conflict makes its affected topic **contested**. Resolution needs source identity, independent native/format/recorded evidence, outcome and retained rejected claim; either source can win. Matching identities/claims can become **corroborated**, but new behavior becomes **verified in its stated scope** only after investigation. Always retain all four counts, unresolved New topics and resolution history. One resolved conflict never promotes an entire source.', '',
              '## Input inventory', '', '| Incoming file | Bytes | SHA-256 |', '|---|---:|---|']
    lines += ['| ' + link(n, SRC / n, DOC) + ' | ' + str(pin['bytes']) + ' | `' + pin['sha256'] + '` |' for n, pin in inputs.items()]
    lines += ['', 'All sections of the three Markdown reports were compared by topic. Both JSON files were completely parsed for schema/inventory and reviewed through numeric counts, source identities, control/index/provider metadata and report joins; embedded string catalogs were not displayed or interpreted. Revalidating millions of source/control tuples against raw binaries is outside this documentation comparison.', '',
              'The pre-existing [Readable database report](Readable_BIN_Files/Docs/kamidori-databases-analysis.md) is236 lines; incoming is653. Additions concentrate on trainer/live state, growth/title and later semantic follow-ups. Readable copies are immutable and were not edited.', '',
              '## New', '', 'Every New topic is copied into our [uninvestigated intake](<Game Systems/DarkshadeUninvestigated.md>) and linked from existing documentation, explicitly **not investigated yet**. These are research leads, not runtime changes, accepted behavior or permission to repeat external user actions.', '',
              '| ID | New topic and incoming claim | Incoming location | Local documentation / destination |', '|---|---|---|---|']
    for r in records:
        if r['category'] == 'New':
            lines.append('| ' + r['id'] + ' | ' + r['title'] + '. ' + r['detail'] + ' | ' + incoming_ref(r, DOC) + ' | ' + local_refs(r, DOC) + ' |')
    lines += ['', '## Conflicting', '', '**0 confirmed conflicts with established local contracts. No conflicting assertions were added to existing documentation; no conflicts were resolved during this review.** Unknown local meanings are not contradictory facts. Omitted detail, external-workspace statements and differing source profiles are not semantic contradictions.', '',
              'Potential disagreements retained as qualifications:', '',
              '- N15: native append opening versus our mod/remaster/translation VFS are different scopes; investigate before changing precedence or claiming universal native patch-first behavior.',
              '- N14: original/Japanese versus English/selected item, skill, recipe and growth totals are profile-qualified counts.',
              '- N07/N10: growth reset and title/wiki differences concern external references; our local evidence does not establish the rejected wiki arithmetic as native truth.',
              '- E08/N17: runtime allocation, extra sentinel cells and the saved subset are separate quantities, not contradictory capacities.',
              '- N27: corrected physical-call metadata distinguishes immediate binding from prior history.',
              '- N01/N02/N10/N31/L07: external user approvals, editor priorities, captures and absence of save fixtures are not statements about our workspace or acceptance.', '',
              '## Existing', '', '| ID | Already documented | Comparison | Local reference |', '|---|---|---|---|']
    for r in records:
        if r['category'] == 'Existing':
            lines.append('| ' + r['id'] + ' | ' + r['title'] + ' (' + incoming_ref(r, DOC) + ') | ' + r['detail'] + ' | ' + local_refs(r, DOC) + ' |')
    lines += ['', '## Less Detailed', '', 'Keep the more comprehensive local contract; no detail is removed to match incoming reports.', '',
              '| ID | Incoming topic | Why local documentation remains more comprehensive | Local reference |', '|---|---|---|---|']
    for r in records:
        if r['category'] == 'Less Detailed':
            lines.append('| ' + r['id'] + ' | ' + r['title'] + ' (' + incoming_ref(r, DOC) + ') | ' + r['detail'] + ' | ' + local_refs(r, DOC) + ' |')
    lines += ['', '## Evidence gaps and verification', '',
              'Many linked catalogs, IDA exports, snapshots, CSVs, verifiers and `.AI/TEMP` artifacts were not supplied. The included metadata preserves useful identities/relations but does not replace missing independent acquisition evidence. Incoming reported passes remain attributed historical claims. All protected collection/scene text, CG and voice quarantine restrictions remain binding.', '',
              '**Agent test:** `python -B Tools/Automation/Audit-DarkshadeDocumentation.py` checks all five input pins, ledger totals/IDs/references, every New intake entry, all732 source-hash joins, scene baseline and bounded JSON count/shape invariants. It does not validate the complete external CFG or execute game mechanics. Retained [audit result](DarkshadeReconciliation.audit.json).', '',
              '**User review (optional):** inspect this summary and linked intake. No new player build or gameplay test is produced by this documentation task.', '',
              '**Next actionable step:** independently trace the effective ADDEXP positive growth block for N07/N08, pin source/native operand order and compare the candidate reset/threshold formula with a bounded numeric oracle before promoting these entries. Runtime integration is a separate task.', '']
    (DOC / 'DarkshadeReconciliation.md').write_text('\n'.join(lines), encoding='utf-8')
    base = DOC / 'Game Systems'
    lines = ['# Darkshade information: not investigated yet', '',
             'Imported candidates, 2026-10-11. **Every entry below is not investigated yet in this workspace.** Existing local evidence remains authoritative. External tests and user approvals are attributed claims, not our tests, permissions or acceptance.', '',
             'See [reconciliation summary](../DarkshadeReconciliation.md) for classifications, source pins, counts and reliability rules. No confirmed conflicting claim is imported here. Runtime, gates and original inputs are unchanged.', '']
    for r in records:
        if r['category'] == 'New':
            lines += ['## ' + r['id'] + ' ' + r['title'], '', '**Status: not investigated yet.** ' + r['detail'], '',
                      'Incoming: ' + incoming_ref(r, base) + '. Local context: ' + local_refs(r, base) + '.', '']
    (base / 'DarkshadeUninvestigated.md').write_text('\n'.join(lines), encoding='utf-8')
    print(json.dumps({'generated_topic_groups': len(records), 'counts': counts}))


if __name__ == '__main__':
    main()
