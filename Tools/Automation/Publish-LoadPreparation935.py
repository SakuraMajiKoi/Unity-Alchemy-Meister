"""Publish measured935 scope; retain every existing requirement and proof stage."""
from pathlib import Path
import hashlib,json,re,runpy

ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save935'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
canonical=lambda d:json.dumps(d,sort_keys=True,separators=(',',':'),ensure_ascii=True)

def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')

def costs(name):
    run=ROOT/'Tools/Artifacts/Frontend576'/name
    execution=read(run/'execution.json');assert execution['status'].startswith('PASS')
    assert execution['ownedProcessRetired'] and not execution['changedPins']
    log=(run/'Player.log').read_text(encoding='utf-8-sig')
    stages={}
    for m in re.finditer(r'CANONICAL_LOAD934_STAGE mode=(\d+) stage=([a-z-]+) milliseconds=([0-9.]+) elapsed=([0-9.]+) complete=True numericOnly=True guarded=True',log):
        mode=m[1];stage=m[2];stages.setdefault(mode,{})
        assert stage not in stages[mode]
        stages[mode][stage]=dict(milliseconds=float(m[3]),elapsed=float(m[4]))
    setup=re.search(r'CANONICAL_FIELD_DEVELOPMENT_PREPARED setupMs=([0-9.]+)',log);assert setup
    return dict(run=run.relative_to(ROOT).as_posix(),setupMilliseconds=float(setup[1]),stages=stages,
        scope='Monotonic preparation stages, not complete launch/action-to-controllable-readiness or a native timing oracle.')

baseline=costs('CodexLoad934CostsA');current=costs('CodexLoad935CostsA');story=costs('CodexLoad935MessageA')
assert set(current['stages'])==set(baseline['stages'])=={'6','3'}
for mode in current['stages']:assert list(current['stages'][mode])==list(baseline['stages'][mode])
comparison=dict(status='MEASURED_SAME_ROUTE_PREPARATION_REDUCTION',baseline=baseline,current=current,story=story,
    modes={mode:dict(beforeFactoryMs=baseline['stages'][mode]['factory-exit']['elapsed'],afterFactoryMs=current['stages'][mode]['factory-exit']['elapsed'],
        beforeFontRegionMs=baseline['stages'][mode]['font-region']['milliseconds'],afterFontRegionMs=current['stages'][mode]['font-region']['milliseconds']) for mode in current['stages']},
    scope='Fresh exact binaries on the same guarded32-to05 route; stage evidence, not a controlled statistical benchmark or2s acceptance. No loading deferred into an active draw.')
create(OUT/'preparation-comparison-A.json',comparison)

check=dict(status='PASS_ACTUAL_NEW_CMD_CHECK_ONLY',command='C:/Windows/System32/cmd.exe /d /c "Play Original Saves Workshop Mode Reload Development 935.cmd" --check-only',
    stdout='PASS935 user-only manual32->05 profile/exact verified binary/immutable inputs;no player launched',exit=0,
    provenance='Recorded successful tool invocation during935 publication; no unguarded player launched or user output inspected.',
    launcher='Play Original Saves Workshop Mode Reload Development 935.cmd',helper='Tools/Automation/Launch-OriginalSaveRepeat935.py',
    scope='New935 helper/adoption/exact binary and immutable fixtures checked by actual CMD. Previous nine launchers reused only by unchanged pinned identity.')
for p in read(ROOT/'Tools/Artifacts/Save933/adopted-user-profiles-A.json')['pins']:
    assert sha(ROOT/p['path'])==p['sha256'],p['path']
create(OUT/'check-only-A.json',check)

build=ROOT/'Tools/Artifacts/Frontend576/CodexLoad935A'
identity=read(build/'execution.json');assert identity['status']=='PASS' and not identity['violations']
assert sha(build/'Build/KamidoriPort.exe')==identity['executableSha256']
assert sha(build/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
pins=read(build/'intent.json')
assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins['sources']+pins['protected'])
prior={p['path']:p['sha256'] for p in read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad933A/intent.json')['sources']}
source_delta=[p for p in pins['sources'] if prior.get(p['path'])!=p['sha256']]
summary=('VERIFIED934–935: exact935A original32 → Workshop System Load05 → verified replacement → Town0→1; same binary guarded66 message/choice/alpha16 and all-owner retirement. '
    'Synchronous glyph-query memo keeps per-node packets independent;145 affected headless checks and original32 count equality pass. '
    f"Factory49.329/48.927→28.523/28.066s; font region33.539/33.736→{current['stages']['6']['font-region']['milliseconds']/1000:.3f}/{current['stages']['3']['font-region']['milliseconds']/1000:.3f}s. Setup31.925s;2s remains open. "
    'Town25.732ms and guardedVN13.241ms; Title/SAVE77.026/100.290ms and first-restored97.917ms remain hard failures; all slow FB386–403. '
    'User933 physical reload accepted. New935 CMD check-only passes; user timing/regression must. Checklist182/matrix17:186known88scopedDONE98outstanding14blocked5P0; session98+0new−0closed=98. '
    'All remaining A/B/C semantics, writers/restart/native/graph/corpus/C3 open.')
paths=[OUT/'preparation-comparison-A.json',OUT/'private-comparison-B.json',OUT/'check-only-A.json',OUT/'HeadlessB/execution.json',OUT/'BudgetA/execution.json',
    OUT/'delegation-A.json',OUT/'delegation-review936-A.json',OUT/'adopted-user-profiles-A.json',ROOT/'Tools/Artifacts/Save934/user-acceptance-A.json',
    ROOT/'Tools/Artifacts/Save934/preparation-costs-A.json',ROOT/'Tools/Artifacts/Frontend576/CodexLoad935CostsA/execution.json',ROOT/'Tools/Artifacts/Frontend576/CodexLoad935MessageA/execution.json',build/'execution.json',build/'intent.json']
result=dict(status='VERIFIED_SELECTED_LOAD_OPTIMIZATION_PERFORMANCE_TARGETS_OPEN',date='2026-11-06',summary=summary,build=build.relative_to(ROOT).as_posix(),identity=identity,
    implementation='Per synchronous Party text preparation batch only. Full explicit query key plus thread; successful supported descriptors only; private template and every hit independent clones; each node appends its original packet. Encoding/node-input memo preserves parsing/refusal and prefix order. No cross-session cache or writer.',
    sourceDeltaFrom933=source_delta,component=dict(checks=145,scope='Key completeness, thread identity, cloning, refusal/isolation, strict roles/current maps/resources/source/input; genuine32 graph/profile/packet/refusal count equality, not native raster parity.'),
    integration='Two original loads, live current master0/alpha16,125251 shared integers/460 strings, independent empty history, candidate before replacement, invalid/duplicate refusal, owner retirement, Town0→1; guarded66 native message getter/one acknowledgement/choice. Town hash equals933; no repeated image viewing.',
    resumedGameplayAcceptance='Physical933 selected second load/Town1Day confirmed.935 timing/physical regression pending. All writers and process-restart stages unverified.',
    requirements=dict(known=186,scopedDone=88,outstanding=98,blocked=14,selectedP0=5,sessionStart=98,new=0,closed=0,graphCompleteness='not established'),
    failures=['934 probe-hook patch context rejected atomically; preserved before corrected read','935 duplicate patch sections rejected atomically; preserved before corrected patch','All934/935 setup/private/ordinary hard frame observations retained FB386–403. Earlier failures remain open.'],
    delegation='Fresh-context explicit Luna/low reviews; observed turn_context identities and cumulative/last input/cache counters pinned. Source-only suggestions independently reviewed; provider-local GDI batching remains unimplemented and unverified.',
    evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in paths])
create(OUT/'integration-result-A.json',result)

checklist=read(ROOT/'Doc/SaveLoadChecklist.json');assert checklist['document_version']==181
original_rows={r['id']:canonical(r) for r in checklist['requirements']}
checklist['document_version']=182;checklist['session_status']=summary
for row in checklist['requirements']:
    if row['id'] in ('E02','E03','L06'):
        row['stages']['integration']+=';935 same selected two-load route preserves outcome/current data/owners; factory49.329/48.927s→28.523/28.066s, setup31.925s;guarded66 regression pass. All slow FB386–403;2s/ordinary hard intervals/writing/restart/native/fullgraph/corpus/C3 remain open.'
        row['evidence']+=['Tools/Artifacts/Save935/integration-result-A.json']
        if row['id'] in ('E02','E03'):
            row['stages']['implementation']+=';935 synchronous full-query glyph memo with independent captured packets; no cross-session cache, lazy gameplay work or writer.'
            row['stages']['component']+=';935145affectedchecks and genuine32 graph/profile/packet/refusal count equality pass;not native raster or full loading acceptance.'
critical=checklist['critical_path'];critical['selected_route']='Reduce measured preparation cost on same original32→Workshop System Load05→Town route and guarded66 regression, preserving all owner/refusal/state guards; next bounded selected-font GDI provider preparation.'
critical['milestones']['L6']+=';934userconfirms933manualsecondload/Town0Days/1Day.935samefunctionalrouteafterglyphmemoPASS;newtiming/manualregressionpending. NotgeneralL6completion.'
critical['first_concrete_failure']='935 selected two-load and guarded66 functional regressions pass;loading remains~32ssetup/~28sreconstruction versus2s. Ordinary Title/SAVE and first-restored hard intervals retained, not excused by diagnostic costs. New935 user timing confirmation pending. Next provider-local font batching requires exact output/failure/DPI proof before adoption.'
assert len(checklist['requirements'])==len(original_rows)==186
assert {r['id'] for r in checklist['requirements']}==set(original_rows)
assert all(canonical(r)==original_rows[r['id']] for r in checklist['requirements'] if r['id'] not in ('E02','E03','L06'))
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(checklist,indent=2)+'\n',encoding='utf-8')

matrix=read(ROOT/'Doc/PersistentStateAudit918.json');assert matrix['document_version']==16
history_path=ROOT/'Doc/PersistentStateAudit918.history.jsonl';last=json.loads(history_path.read_text(encoding='utf-8').splitlines()[-1])
assert hashlib.sha256(canonical(matrix).encode()).hexdigest()==last['sha256']
matrix['document_version']=17;matrix['checklist_version']=182
assert all(row['proof'][stage]['status']=='unverified' for row in matrix['rows'] for stage in ('new_save_written','process_restart_roundtrip_verified'))
matrix['load_preparation935']=dict(summary=summary,evidence='Tools/Artifacts/Save935/integration-result-A.json',native_or_whole_graph_acceptance=False)
matrix['progress_events'].append(dict(source='Tools/Artifacts/Save935/integration-result-A.json',scope=summary))
matrix['repeated_load933']['physical_confirmation934']=read(ROOT/'Tools/Artifacts/Save934/user-acceptance-A.json')
matrix['current_user_test']=dict(required=True,launcher='Play Original Saves Workshop Mode Reload Development 935.cmd',
    steps='Load Data → fourth tab → third row SAVE32; Workshop → System → Load → first tab → sixth row SAVE05; Town1Day should work and both loads should be shorter.',
    scope='Mandatory timing confirmation after correction. Agent setup~32s and reconstruction~29s;2s remains open.933physical path already accepted. User-only unguarded profile;agents never launch or inspect it.',agentCommandCheck='Tools/Artifacts/Save935/check-only-A.json')
matrix['latest_agent_test']='Agent test: exact935A original32→Workshop System Load05→verified replacement→Town0→1 plus same-binary guarded66 setting/acknowledgement/choice/all-owner retirement PASS;145 affected component checks and original32 graph/profile/packet/refusal count equality PASS. Factory cost falls49.329/48.927→28.523/28.066s;setup31.925s. Town25.732ms and guardedVN13.241ms, but ordinary Title/SAVE77.026/100.290ms and first-restored97.917ms stay hard failures;all slow FB386–403. Neither2s nor33ms/native/wholegraph/corpus/C3 acceptance closes. All new-save writing and process-restart stages remain unverified.'
matrix['next_actionable_step']='Verify provider-local selected-font preparation in a bounded byte/metrics/bitmap equivalence and failure/DPI-cleanup fixture, then integrate only if measured useful. Continue safe writing/restart and remaining semantic requirements;935manual timing check pending.'
(ROOT/'Doc/PersistentStateAudit918.json').write_text(json.dumps(matrix,indent=2)+'\n',encoding='utf-8')
record=dict(version=17,previous=last['sha256'],sha256=hashlib.sha256(canonical(matrix).encode()).hexdigest(),snapshot=matrix)
with history_path.open('a',encoding='utf-8') as f:f.write(canonical(record)+'\n')

for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;text=p.read_text(encoding='utf-8');heading,body=text.split('\n',1)
    p.write_text(heading+'\n\nCodex935 verified (2026-11-06): '+summary+' See Doc/CanonicalLoadPreparation935.md. Next: required935timing/regression check; bounded selected-font provider preparation and remaining save/load work.\n'+body,encoding='utf-8')
metadata=read(ROOT/'Doc/ProjectProgress.metadata.json');path=OUT/'integration-result-A.json'
metadata['boundaries'].append(dict(id='Save935 selected-load preparation reduction',manifest=path.relative_to(ROOT).as_posix(),sha256=sha(path),scope=summary,
    stages=dict(native='Existing source/native font contracts reused;no new native collection or fidelity acceptance.',oracle='Exact previous graph/profile/packet/refusal counts and sameTown hash;not native bitmap/audio oracle.',managed='145 affected checks plus genuine32 private numeric comparison PASS.',production='Exact935A actual two-load/Town and guarded66 setting/choice/retirement PASS.',acceptance='933selected physical path accepted;935timing/regression pending.2s/33ms andallretainedpersistence/native/graph/corpus/C3 gates open.'),blockers='98 known outstanding/14blocked/5P0;new-save writing/restart unverified;full graph completeness unknown.'))
metadata['test_evidence'].append(dict(path=path.relative_to(ROOT).as_posix(),sha256=sha(path),category='Save935 selected-load preparation',scope=summary))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(metadata,indent=2)+'\n',encoding='utf-8')
print(json.dumps(dict(status='PUBLISHED_SCOPED935',comparison=comparison['modes'],outstanding=98,new=0,closed=0)))
