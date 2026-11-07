"""Publish scoped940 player and942 filesystem proof without gameplay-save promotion."""
from pathlib import Path
import hashlib,json,re
R=Path(__file__).resolve().parents[2];A=R/'Tools/Artifacts/Save942'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
canon=lambda d:json.dumps(d,sort_keys=True,separators=(',',':'),ensure_ascii=True)
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')

runs=['CodexLoad940CostsA','CodexLoad940MessageA','CodexLoad940MapA','CodexLoad940FieldA']
for name in runs:
    d=read(R/'Tools/Artifacts/Frontend576'/name/'execution.json')
    assert d['status'].startswith('PASS') and d['ownedProcessRetired'] and not d['changedPins']
fs=read(A/'HeadlessC/store/commit942.json');restart=read(A/'HeadlessC/store/restart942.json')
assert fs['checks']==92 and restart['checks']==10 and fs['processId']!=restart['processId']
assert read(A/'HeadlessC/execution.json')['sourcePinsStable']
summary=('VERIFIED940: exact player original32→SystemLoad05→Town0→1, guarded VisualNovel66 acknowledgement/choice, Map02→Town and Field01 minimap/retirement pass. '
 'Ordered210936glyph packets/digest match original scan; 939numeric/GPU oracles pass. Factory28.523/28.066→26.833/25.138s, but setup31.925→39.633s; no overall speedup or2s acceptance. '
 'Ordinary Title/SAVE and first-restored hard failures remain; Map36.855ms is a retained hard sample; all slow throughFB426. '
 '942unused opt-in file store passes92filesystem checks+10separate-process opaque-payload reads, including partial-failure recovery and conservative unknown publication. '
 'W08 closes only the isolated new-file storage integration contract; no GameSession writer, native DAT/STH/overwrite, gameplay packet or resumed-gameplay restart. '
 'Checklist184/matrix19:186known89scopedDONE97outstanding14blocked5P0; session98+0new−1closed=97.935physical shorter-load/gameplay confirmation accepted. '
 'Full graph completeness/native/corpus/remaining A-B-C semantics/writing/restart/2s/C3 stay open.')
paths=[R/'Doc/CanonicalLoadPreparation940.md',R/'Doc/CanonicalSaveCommit942.md',R/'Tools/Artifacts/Save940/HeadlessB/execution.json',R/'Tools/Artifacts/Save940/private-comparison-B.json',
 R/'Tools/Artifacts/Save939/OraclesA/execution.json',R/'Tools/Artifacts/Save940/BudgetA/execution.json',R/'Tools/Artifacts/Save941/HeadlessA/execution.json',
 R/'Tools/Artifacts/Save941/HeadlessA/startup/setup-cost941.json',A/'HeadlessC/execution.json',A/'HeadlessC/store/commit942.json',A/'HeadlessC/store/restart942.json',
 A/'correction-B.json',A/'delegation-A.json',R/'Tools/Artifacts/Save936/user-acceptance-A.json']
paths += [R/'Tools/Artifacts/Frontend576'/name/'execution.json' for name in runs]
result=dict(status='VERIFIED_SCOPED_PREPARATION_AND_NEW_FILE_STORAGE',summary=summary,
    scope='Five representative original-save mode continuations on exact940A;942Windows/.NET8 isolated filesystem integration only. All A/B/C new-save/gameplay-restart stages remain unverified. No user940/942 adoption.',
    known=186,scopedDone=89,outstanding=97,blocked=14,selectedP0=5,sessionStart=98,new=0,closed=1,criticalPathShrank=False,graphCompleteness='not established',
    failures=['All prior failures retained;936GDI lifetime prototype not adopted','939A13Editor compile errors corrected inB','940eager raw-font-input read caught and corrected beforeB/Unity',
        '941runner missing parent failed before launch; corrected parents creation','942Aexpected-corruption refusal exception missing in test helper; correctedB/C; original diagnostics/owned files retained',
        '940normalTitle/firstWorkshop/Map hard-frame samples retained FB412–426; no exemptions or acceptance'],
    evidence=[dict(path=p.relative_to(R).as_posix(),sha256=sha(p)) for p in paths])
create(A/'integration-result-A.json',result)

c=read(R/'Doc/SaveLoadChecklist.json');assert c['document_version']==183
before={x['id']:canon(x) for x in c['requirements']};c['document_version']=184;c['session_status']=summary
for row in c['requirements']:
    if row['id'] in ('E02','E03','L06'):
        row['stages']['integration']+=';940same-binary five selected mode continuations/guarded story/repeatedLoad/current maps/retirement verified. Factory26.833/25.138s,setup39.633s;2s open. OrdinaryTitle/Workshop/Map hard samples retained throughFB426;no new user adoption.942storage bytes do not promote gameplay persistence.'
        row['evidence'].append('Tools/Artifacts/Save942/integration-result-A.json')
    if row['id']=='W08':
        assert row['state']=='unfinished';row['state']='done'
        row['stages']['implementation']+=';942explicit unused development-only new-file store in fresh owned Saves namespace,versioned opaque envelope,independent capture,flush/readback/checksum,no-overwrite publication,retained failed private files and explicit unknown outcome. No current-progress serializer,GameSession/19E wiring,native overwrite or shipping writes.'
        row['stages']['component']+=';942C92checks for capture/root-name/refusal/envelope/partial-prefix/failure-phase/recovery/postpublication/real competing destination plus10distinct-process opaque-read checks PASS. Power-loss durability/hostile same-user races/hardware fault delivery remain unverified.'
        row['stages']['integration']+=';ScopedDONE:actual Windows/.NET8 filesystem new-file storage integration and refusal/recovery verified. This requirement closes the isolated file layer only;W03/W04/W06/W07/W10 and all complete-packet,UnitySaveUI,nativeformat/overwrite,and resumed-gameplay restart gates remain unchanged. Not actual gameplay save or restart acceptance.'
        row['evidence']+=['Doc/CanonicalSaveCommit942.md','Tools/Artifacts/Save942/integration-result-A.json']
assert len(c['requirements'])==len(before)==186
assert all(canon(row)==before[row['id']] for row in c['requirements'] if row['id'] not in ('E02','E03','L06','W08'))
c['critical_path']['selected_route']='Prove the ordinary restored Workshop/Town authored save boundary and required current-progress owner capture;reuse existing value/context mappings and the separately verified new-file store. Preserve all import,performance and safety work.'
c['critical_path']['first_concrete_failure']='Complete canonical current-progress packet/owner admission is not established;canonical GameSession saving still refuses before payload/file IO.942isolated file storage verified but disconnected.940five modes functional;startup/loads remain tens of seconds andordinaryTitle/Workshop/Map hardframes remainopen. No graph/native/corpus/gameplay-writer/restart acceptance.'
c['critical_path']['milestones']['L5']+=';942opaque numeric envelope survives separate-process readback only;no gameplay save/L5completion.'
(R/'Doc/SaveLoadChecklist.json').write_text(json.dumps(c,indent=2)+'\n',encoding='utf-8')

m=read(R/'Doc/PersistentStateAudit918.json');assert m['document_version']==18
hp=R/'Doc/PersistentStateAudit918.history.jsonl';previous=json.loads(hp.read_text(encoding='utf-8').splitlines()[-1]);assert hashlib.sha256(canon(m).encode()).hexdigest()==previous['sha256']
m['document_version']=19;m['checklist_version']=184
assert all(row['proof'][stage]['status']=='unverified' for row in m['rows'] for stage in ('new_save_written','process_restart_roundtrip_verified'))
m['load_preparation940_and_storage942']=dict(summary=summary,evidence='Tools/Artifacts/Save942/integration-result-A.json',scope='No A/B/C writer/restart stage promotion;opaque storage fixture is not a gameplay save.')
m['progress_events'].append(dict(source='Tools/Artifacts/Save942/integration-result-A.json',scope=summary))
m['latest_agent_test']='Agent test:940exact five-mode original-save functional/refusal/ownership regressions PASS;210936ordered glyph packets match old-scan digest and939numeric/GPU fixtures PASS. Loading/ordinary hard-frame gates remain failed/open,all slow throughFB426.942C92isolated storage checks+10distinct-process opaque-payload checks PASS,not gameplay persistence. All A/B/C new-save and resumed-gameplay process-restart stages remain unverified.'
m['current_user_test']=dict(required=False,launcher='Play Original Saves Workshop Mode Reload Development 935.cmd',steps='Load Data fourth tab/third row SAVE32; Workshop System→Load first tab/sixth row SAVE05; Town1Day.',scope='Optional current selected regression;935physical shorter-load/gameplay confirmation accepted. No new940/942profile or user saving.2s remainsopen.',agentCommandCheck='Tools/Artifacts/Save935/check-only-A.json')
m['next_actionable_step']='Prove the authored current-progress save boundary on restored Workshop/Town and inventory versioned owner capture there,then connect only a complete admitted packet to the isolated storage layer.Continue remaining semantic/import/UI/performance gates;no broad new native investigation.'
(R/'Doc/PersistentStateAudit918.json').write_text(json.dumps(m,indent=2)+'\n',encoding='utf-8')
with hp.open('a',encoding='utf-8') as f:f.write(canon(dict(version=19,previous=previous['sha256'],sha256=hashlib.sha256(canon(m).encode()).hexdigest(),snapshot=m))+'\n')
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=R/rel;text=p.read_text(encoding='utf-8');head,body=text.split('\n',1)
    p.write_text(head+'\n\nCodex942 verified (2026-11-06): '+summary+' See Doc/CanonicalLoadPreparation940.md and Doc/CanonicalSaveCommit942.md. Next: authored current-progress boundary/complete-owner capture before writer wiring.\n'+body,encoding='utf-8')
metadata=read(R/'Doc/ProjectProgress.metadata.json');p=A/'integration-result-A.json'
metadata['boundaries'].append(dict(id='Save940–942 prepared text and isolated storage',manifest=p.relative_to(R).as_posix(),sha256=sha(p),scope=summary,
    stages=dict(native='Existing pinned native/source contracts reused;no new native collection or fidelity acceptance.',oracle='Ordered packet/bitmap digest differential and939existingnumeric/GPU fixtures;not new native gameplay oracle.',managed='940component/private comparison and942102filesystem/readbackchecks PASS within stated scope.',production='Exact940A five selected original-save mode continuations/retirement PASS.942unused file layer not wired to GameSession/UI.',acceptance='935physical selected shorter-load/gameplay accepted.940/942no new user adoption. All A/B/C gameplay writing/restart/native/fullgraph/corpus/2s/33ms/C3 gates retained.'),blockers='97knownoutstanding/14blocked/5P0;complete current-progress packet andgameplaywriter/restartunverified;graph completeness unknown.'))
metadata['test_evidence'].append(dict(path=p.relative_to(R).as_posix(),sha256=sha(p),category='Save940–942 selected preparation and isolated storage',scope=summary))
(R/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(metadata,indent=2)+'\n',encoding='utf-8')
print(json.dumps(dict(status='PUBLISHED_SCOPED942',known=186,scopedDone=89,outstanding=97,new=0,closed=1,criticalPathShrank=False)))
