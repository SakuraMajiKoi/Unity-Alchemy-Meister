"""Publish guarded899 functional integration; retain the failed Map budget gate."""
from pathlib import Path
import collections
import hashlib
import json

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / 'Tools/Artifacts/Save900'
read = lambda p: json.loads((ROOT / p).read_text(encoding='utf-8-sig'))
sha = lambda p: hashlib.sha256((ROOT / p).read_bytes()).hexdigest()

def create(path, value):
    with (ROOT / path).open('x', encoding='utf-8') as stream:
        json.dump(value, stream, indent=2, ensure_ascii=False)
        stream.write('\n')

verified = 'Tools/Artifacts/Save899/VerifiedA/execution.json'
story = 'Tools/Artifacts/Frontend576/CodexLoad899StoryPlayerA/execution.json'
budget = 'Tools/Artifacts/Save899/UnityBudgetB/execution.json'
regressions = 'Tools/Artifacts/Save899/UnityRegressionsA/execution.json'
assert read(verified)['status'] == 'PASS_GUARDED_STORY_GAMESESSION_AND_SHARED_REGRESSIONS'
assert len(read(verified)['stages']) == 17 and read(verified)['sourcePinsStable']
assert read(story)['status'] == 'PASS_ACTUAL_GUARDED_STORY_REPLACEMENT_AND_UNITY_GAMEPLAY'
assert read(story)['ownedProcessRetired'] and not read(story)['changedPins']
assert read(regressions)['status'] == 'PASS_SAME_BINARY_FOUR_EXISTING_PROFILE_REGRESSIONS'
assert not read(budget)['activeHardBudgetPassed']
assert not (ROOT / 'Tools/Artifacts/Save899/adopted-user-profiles-A.json').exists()

# Record the completed focused child session using resolved routing records,
# not its self-description.  Cumulative usage is not per-task usage or money.
rollout = Path('C:/Users/patri/.codex/sessions/2026/11/04/rollout-2026-11-04T21-08-23-01a1a82d-4ae7-7d90-a020-0440902248b5.jsonl')
records = [json.loads(line) for line in rollout.read_text(encoding='utf-8').splitlines()]
assert records[0]['payload']['agent_path'] == '/root/luna899_adoption_script'
observed = [dict(line=i+1, model=row['payload'].get('model'), effort=row['payload'].get('effort'))
            for i, row in enumerate(records) if row.get('type') == 'turn_context']
assert len(observed) == 3 and all(row['model'] == 'gpt-6-luna' and row['effort'] == 'medium' for row in observed)
usage = [(i+1, row['payload']['info']) for i, row in enumerate(records)
         if row.get('type') == 'event_msg' and row.get('payload', {}).get('type') == 'token_count' and row['payload'].get('info')]
line, last = usage[-1]
delegation = dict(task='/root/luna899_adoption_script', requestedModel='gpt-6-luna', requestedEffort='medium',
    contextInheritance='none', observed=observed, source=str(rollout), sha256=hashlib.sha256(rollout.read_bytes()).hexdigest(),
    usage=dict(line=line, cumulative=last['total_token_usage'], lastTurn=last['last_token_usage'],
               firstReported=dict(line=usage[0][0], counters=usage[0][1])),
    tasks=['Isolated adoption script', 'Related isolated budget-ledger script', 'Read-only Map performance triage'],
    authoredFiles=['Tools/Automation/Adopt-Story899.py', 'Tools/Automation/Ledger-Story899Unity.py'],
    primaryReview='Adoption preflight reviewed; unsafe old shared-helper extension reversed and versioned helper899 retained. Primary added normal FieldB/private costs and fixed activeGate classification. Ledger duplicate phase-key failure retained, corrected before freshBudgetB. Adopter remains unexecuted because Map normal39.917ms hard gate failed. Triage found no attributable handler; prior875VM7.82ms versus899VM33.297ms checked against journals. No speculative optimization accepted.',
    limitation='Recorded model assignment only, no physical backend attestation, per-task cost or savings claim. Three related tasks accumulated substantial reported context/usage; do not extend this completed child further. Use a fresh bounded context only if a further delegation is economically justified.',
    currentReviewedFiles=[dict(path=p, sha256=sha(p)) for p in ['Tools/Automation/Adopt-Story899.py', 'Tools/Automation/Ledger-Story899Unity.py']])
create('Tools/Artifacts/Save900/delegation-review-A.json', delegation)

d = read('Doc/SaveLoadChecklist.json')
assert d['document_version'] == 156 and len(d['requirements']) == 172
rows = {r['id']: r for r in d['requirements']}
proofs = [verified, story, regressions, budget, 'Tools/Artifacts/Save900/delegation-review-A.json']
implementations = {
    'X31': 'Explicit selected mode1 profile joins canonical client/GameSession, independent saved mode/day readiness receipt, verified first outcome before replacement and same-device input/window handoff. Unsupported or unprepared modes/sources remain refused.',
    'X35': 'Observed nullable59390 and native-known19A/1CB/243 callback owners are compared/bound to the private candidate; no constructor default is substituted.',
    'X36': 'Actual observed7207C/73D14 values bind before native101edge flush/19Cclose. Production input bridge requires neutral release; 897 test skipped Observe and failed, 898 corrects the driver without weakening admission.',
    'X39': 'Immutable observed caller mouse/pointer packet, direct403EA0load reset distinct from093, and existing source90/97/94 handlers retain one canonical input owner.',
    'X42': 'Pinned immutable guarded story origin prepares opaque text/glyph/direct closure, header-only black images and suppressed voice; every selected movie/live capture uses the common pre-readback guard.',
    'X44': 'Shared CaptureNativeRestorePresentation897 routes private and live Unity consumers through guard.Capture before real pixel readback. Story frame exports/minimap paths are refused. Fresh explicit user-only origin899/cache is separate and cannot toggle an active guard; policy14checks pass; normal user output was not agent-run.'}
integrations = {
    'X31': 'Actual Title page6/row6 SAVE66 independently verifies rawmode1/day0/first native6E, rejects forged candidate with old session unchanged, commits after readiness, rejects duplicate adoption, continues through normal Unity Update to one native dialogue acknowledgement0to1 and BUNKI C8@CC8 choice, then retires newGameSession/Session/Sound/Timing. Old graph retired on commit. Guarded functional selected-route integration only.',
    'X35': 'Actual Title captured caller59390 and callback getters/flag owners reach complete callback and source chain, first guarded presentation, normal Unity acknowledgement/choice and allowner retirement without mutating caller before replacement. No independent whole-native59390-family closure claimed.',
    'X36': 'Actual Title confirmation is admitted only to load; callback nativeflush/close and production neutral-release guard prevent entering click leakage. Later separate injected native left press/release traverses normalUnity bridge and acknowledges exactly once; allowners retire.',
    'X39': 'Actual Title observed pointer/config constructs11regions/tracking1, reaches independent firstframe, then normalUnity native left-edge pair at a source-derived non-control point advances one dialogue to authored choice. Same canonical owner throughout; physical coordinates/window/native timing remain unverified.',
    'X42': 'Actual Title/normal adopted Unity produces107live publications and109guard captures with generated-black SHAe2005a6ab25eeb157251f882b0ca533f335f90a0ce933b09c5307390849916a1, one acknowledgement and authored choice; no scene pixels/voice/text exposed. Full17-stage managed regression and all4existing Unity profiles functionally pass on899.',
    'X44': 'Actual guarded Title replacement/normalUnity Update/input/live generated-black publication/outcome/allowner retirement passes; only safe title688.png emitted, no story raster file. Same899binary fourexisting profiles pass. Fresh normal user origin is separately admitted by policy/implementation; physical normal presentation remains a future must gate.'}
closed = list(implementations)
for ident in closed:
    row = rows[ident]
    assert row['state'] == 'unfinished' and row['target_level'] == 'integration'
    row['state'] = 'done'
    row['stages']['implementation'] = implementations[ident]
    row['stages']['component'] += ';899full17-stage frozen regression PASS, including14userpolicy/6ownedstory/6firstframe/21mouse/408caller/13guard scoped checks. Individual integration evidence below establishes this row target, not another component pass.'
    row['stages']['integration'] = integrations[ident]
    row['stages']['gameplay'] = 'Not accepted for normal user story, nondefault physical UI, native pixel/audio/timing parity, broad corpus/repeated loads/persistence/writing/2s/C3. Consolidated user launchers remain875: failed899Map frame budget must be corrected before adoption.'
    row['evidence'] += [p for p in proofs if p not in row['evidence']]
rows['X34']['stages']['integration'] += ';899actualTitle observedalpha8 now reaches guarded normalUnity acknowledgement/choice; earlier nondefaultalpha16 remains component-only. Actual nondefault restoredUI/native/user acceptance is still not verified, so X34 stays unfinished.'
rows['X34']['evidence'] += [verified, story]

d['document_version'] += 1
metric = dict(known=len(d['requirements']), scopedDone=sum(r['state']=='done' for r in d['requirements']),
    outstandingStart=90, outstandingCurrent=sum(r['state']!='done' for r in d['requirements']),
    new=sum(r['introduced_session']==d['session'] for r in d['requirements']), closed=13,
    blocked=sum(r['state']=='blocked' for r in d['requirements']),
    P0=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements']))
assert metric == dict(known=172,scopedDone=80,outstandingStart=90,outstandingCurrent=92,new=15,closed=13,blocked=14,P0=6)
scope = '899selected originalVisualNovel66 actual guarded Title/verified candidate-before-replacement/normalUnityGameSession/input/dialogueack0to1/choice/liveblackpublication/allownerretirement PASS;fourexisting profiles functionalPASS.'
limits = '172known80scopedDONE92outstanding14blocked6P0;session90start+15new-13closed=92. Six selected functional integration rows closed;X34nondefaultUI remains open. Map normal39.917ms fails hardgate;allslow ledgered throughFB243,one controlled899MapBdiagnostic in progress. User launchers remain875. Fullgraph/native/corpus/repeatedloads/persistence/writers/2s/C3open.'
d['session_status'] = 'ACTIVE900: ' + scope + ' ' + limits
cp = d['critical_path']
cp['outstanding_p0'] = metric['P0']
cp['first_concrete_failure'] = '899functional guardedstory GameSession/Title replacement/normalinput/retirement succeeds. Consolidated adoption blocked by normal Map transition39.917ms (VM33.297ms) ENTERMAP0x6E0;cause not established. Prior875sameinstructionstopVM7.82ms;single controlled existing-hook diagnostic repeat inprogress,original failure retained. X34nondefaultUI and broader graph remain open.'
cp['milestones']['L1'] = 'Selected Town05/Map02/Field01/Workshop32 and guarded VisualNovel66 canonical firstframe/sameownedGameSession/Sound/Timing verified. Actual899Title rawmode1/day0/firstframe/source/resource/input/movie/guard/caller binding verified before replacement;otherprofiles/nativeknownness unknown.'
cp['milestones']['L2'] = 'Town05day0to1,Map02toTown/day0,Field01minimap hide/restore/day1,Workshop32furnituretoTown/day0 physical entries confirmed on earlier875. Same899binary functional regressions pass. VisualNovel66 actual guardedTitle/receipt/outcome-before-replacement/normalUnity native dialogue acknowledgement0to1/choice/allownerretirement verified;normaluser physicalentry not yet offered,899Map hardbudget fails. No fullnative/allcorpus/normalstory acceptance.'
(ROOT / 'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
manifest = 'Tools/Artifacts/Save900/functional-integration-A.json'
create(manifest, dict(status='PASS_SELECTED_GUARDED_STORY_FUNCTIONAL_INTEGRATION_WITH_OPEN_MAP_BUDGET',metrics=metric,
    closed=closed,discovered=[],reports=[dict(path=p,sha256=sha(p)) for p in proofs],scope=scope,limits=limits))

groups = collections.defaultdict(collections.Counter)
for row in d['requirements']:
    groups[row['group']][row['state']] += 1
    groups[row['group']]['new'] += row['introduced_session'] == d['session']
table = '\n'.join('| '+g+' | '+str(c['done'])+' | '+str(c['unfinished'])+' | '+str(c['blocked'])+' | '+str(c['new'])+' |' for g,c in groups.items())
doc = '''# Original Visual Novel Mode: guarded normal-session restoration899–900

SAVE66 now loads through actual Title, verifies its independent mode1/day0/first presentation before replacing the old graph, and resumes through the normal Unity GameSession. One ordinary native input pair acknowledges dialogue once and reaches the authored BUNKI choice. Forged and duplicate replacement attempts are rejected, old ownership retires on commit, and all new GameSession/Session/Sound/Timing owners retire at completion. All seventeen managed regression stages and the same binary's Workshop, Field, Map and Town functional checks pass. Plain FieldB verifies normal minimap input without diagnostic readback costs.

Agents retain the immutable story guard: opaque text, header-only black images, suppressed voice, and generated-black frame evidence before real GPU readback. The shared capture entry now covers the live Unity publisher as well as private witnesses. The Story run made107 publications/109 guard captures; no story frame file was emitted or viewed. User-only normal presentation has a separate fresh origin/cache and14 admission checks; agents have not launched it. SC5300 and registered-scene admission are unchanged. Shipping writes and unsupported loads stay refused.

The exact6000.5.8f1 build899 was built once. Its Story, Workshop, Town and normal Field active journals remain below33ms. Map functional continuation passes but one normal ENTERMAP0x6E0 frame takes39.917ms, with VM33.297ms/present6.475ms/zeroGC. The prior875 same25252instruction stop had VM7.82ms. No cause is established; one controlled same-binary numeric slow-instruction diagnostic is in progress. This failure is retained in FB237 and blocks consolidated launcher adoption. Every exported complete slow measurement is retained throughFB243; setup/private/minimap-diagnostic costs are separately scoped. A later passing sample cannot erase or explain the failed sample.

The first897 owned-session test skipped production neutral-release observation; the guard correctly rejected that input. The898 driver uses the production bridge. The898 shared batch then exposed an obsolete Map assertion that mode1 must remain unsupported;899 corrects the test for the explicit prepared story profile. Failed runs remain retained. A budget-ledger duplicate phase keyword and old-launcher helper pin risk were corrected before new evidence/adoption; the original875 helper and four root commands are intact. No user-only output was read.

Six requirements close only at their individual selected integration targets: X31 canonical story admission/outcome/adoption, X35 actual caller59390, X36 native flush/close and input boundary, X39 observed mouse/reset/source declarations, X42 pre-frame guarded preparation, X44 live guard/capture ownership. X34 actual nondefault restored UI remains unfinished. Implementation, component, integration and gameplay acceptance are separately retained; the passing integration does not close native/performance/user/corpus/writer parents.

Session20261104-876:90 starting outstanding +15 discovered -13 scoped completions =92 outstanding,80 scoped DONE of172 known;14 blocked and6 route P0. Counts are unweighted requirement rows. No requirement was removed or merged. The full dependency graph is not established exhaustive: all U01–U06 unknown-completeness rows remain, alongside native file/global parsing, save-state mapping, execution/gameplay/graphics/audio/input/runtime owners, saving, loading and acceptance requirements.

| Group | Scoped DONE | Unfinished | BLOCKED | NEW this session |
|---|---:|---:|---:|---:|
'''+table+'''

The [full retained checklist](SaveLoadChecklist.md), [versioned JSON](SaveLoadChecklist.json) and [history](SaveLoadChecklist.history.jsonl) preserve all eleven system groups plus completeness-unknown dependencies. Functional saving, process-restart reload, broad331-save acceptance, repeated loads/rollback, full native fidelity and C3 are still open. Startup and loading remain tens of seconds; the two-second target and background-playtesting prerequisite are unmet.

The focused Luna child used explicit gpt-6-luna/medium with fresh context; three resolved turn_context records and cumulative/last/first reported input/cache counters are retained in delegation-review-A. Primary reviewed and corrected the scripts. Accumulated context/usage was substantial, so this completed child will not receive further work. No physical-backend, monetary cost or savings claim is made.

Agent test: frozen899 seventeen-stage headless and five functional actual Unity profiles, plus plain FieldB and retained frame audit. User test optional: existing875 Workshop launcher, Title → Load Data → fourth page/third row SAVE32 → City → Town at0Days, already physically confirmed. No new story test is offered while the Map hard gate is unresolved. Next actionable step: attribute and correct the normal Map transition cost, verify the exact corrected binary, then offer the fresh normal Visual Novel Mode entry for mandatory physical acceptance. Work continues.
'''
with (ROOT / 'Doc/CanonicalRestoreStory900.md').open('x',encoding='utf-8') as stream: stream.write(doc)
meta = read('Doc/ProjectProgress.metadata.json')
meta['boundaries'].append(dict(id='Save900 original Visual Novel Mode guarded normal-session integration',manifest=manifest,
    sha256=sha(manifest),scope=scope,stages=dict(native='Pinned contracts reused;full native/UI/audio/pixel/timing unknown.',
    oracle='Independent original66metadata and actualTitle observed caller;guarded output only,not normal/native-pixel oracle.',
    managed='Frozen899full17stage PASS;individual requirement scopes retained.',
    unity='Exact899actualTitle/normalGameSession/outcome/adoption/input/choice/liveguard/allretirement PASS;fourexisting profiles functionalPASS.',
    production='Explicit development-only story profile implemented;user presentation separate and not agent-executed. Root four875launchers preserved;899adoption blocked by Map39.917ms.',
    acceptance=limits),blockers=limits))
meta['test_evidence'].append(dict(path=manifest,sha256=sha(manifest),category='Save900 guarded normal-session story integration',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
for path in ['Doc/Plan.md','Doc/Game Systems/ResearchIndex.md']:
    p=ROOT/path
    first,_,rest=p.read_text(encoding='utf-8-sig').partition('\n')
    p.write_text(first+'\n\nCodex900 (2026-11-04): '+scope+' '+limits+' See Doc/CanonicalRestoreStory900.md/full SaveLoadChecklist. Continue Map attribution/correction before consolidated adoption and mandatory normalstory entry.\n'+rest,encoding='utf-8')
print(json.dumps(dict(status='PUBLISHED_SELECTED_FUNCTIONAL_INTEGRATION',metrics=metric,closed=closed)))
