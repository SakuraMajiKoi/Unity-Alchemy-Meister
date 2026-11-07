"""Record853user confirmation and prepare a bounded read-only Field metadata audit."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save854';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
create('user-confirmation-A.json',dict(status='USER_CONFIRMED_SELECTED_MAP_ENTRY_AND_TOWN',date='2026-10-30',reply='Map loaded and Town worked',
    question=['request_user_input_async','call_8b8c8000aedb4e33a3da7d359cc5ed91',0],
    scope='Offered853persistent originalMap02 load and physical navigation into Town. Clears this selected entry gate;not native audible/timing equivalence,whole corpus,writing,2s or C3 acceptance.',
    prior=dict(path='Tools/Artifacts/Save853/component-result-B.json',sha256=sha(ROOT/'Tools/Artifacts/Save853/component-result-B.json'))))
corpus=read=json.loads((ROOT/'Tools/Artifacts/Save783/HeadlessB/corpus783/restore-corpus783.json').read_text())
ranked=sorted((x for x in corpus['cases'] if x['LastSource']=='FIELD.BIN' and x['Resources']==0),key=lambda x:(x['Frames'],x['Records'],x['Bytes'],x['Fixture']))
selected=ranked[0];assert selected['DatSha256']=='a4796b5146c1fa2357e969efeb403f183a4c96696620ca5855e41b7ec5fa6fdf'
assert sha(ROOT/selected['Fixture'])==selected['DatSha256'];assert sha(ROOT/'Ported Game/Original Game/patch/FIELD.BIN')=='0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4'
create('selection-A.json',dict(status='METADATA_RANKED_FIELD_CANDIDATE_NOT_GAMEPLAY',fieldZeroResourceCases=len(ranked),selected=selected,
    rationale='Fewest sourceframes,then records,then bytes,thenpath;not numberedslot inference. First42case rawmode/return positions will be audited;prepare only first3distinct candidates without physical owners.',
    effectiveField=dict(path='Ported Game/Original Game/patch/FIELD.BIN',sha256=sha(ROOT/'Ported Game/Original Game/patch/FIELD.BIN'))))
create('test-intent-A.json',dict(scope='854metadata audit only:all42zero-resourceField records,3distinct admitted candidates,rawmode/day/source/footer/caller positions and source-proven readiness. No VM source execution/device/pixels/audio/input/adoption or gameplay claim.',
    next='Use actual metadata/source to extend the existing canonical owner profile. Prefer safe Field controls/minimap toggle and restore;do not invoke the turn/tutorial branch proposed by the source reviewer. Preserve snapshots/guards and verify before old-session replacement.',
    division='Fresh explicitLuna/low/no-history bounded source review;primary independently verifies effective source,selects action and owns integration/testing.'))
for src,dst in [('Build-Save853.py','Build-Save854.py'),('Verify-Save853.py','Verify-Save854.py')]:
    s=(ROOT/'Tools/Automation'/src).read_text().replace('Save853','Save854').replace('BUILT853','BUILT854').replace('frozen853','frozen854')
    if src.startswith('Verify'):
        needle="[('map837','--restore-map837'),('townRegression','--restore-owned832'),('caller','--native-caller736'),('boundary','--native-boundary737'),('normalHost','--canonical-budget562-regression'),('guard','--canonical-guard567')]"
        assert s.count(needle)==1;s=s.replace(needle,"[('fieldAudit','--restore-field854-audit')]").replace('PASS_SELECTED_MAP_CORE_AND_AFFECTED_REGRESSIONS','PASS_FIELD_METADATA_AUDIT_ONLY')
        s=s.replace('First execution of frozen854 binary outside sandbox because784 established stage3 HRESULT8876086A device-access restriction. Hidden owned Sound window, no focus/global input/desktop capture; protected content guard unchanged. No rebuild.','First frozen854metadata-only execution;no graphics/Sound/process owner or instruction execution. Sandbox device restriction is inapplicable. No rebuild/native/gameplay claim.')
    with (ROOT/'Tools/Automation'/dst).open('x',encoding='utf-8') as f:f.write(s)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==125;d['document_version']=126;d['session']='20261030-854'
for r in d['requirements']:
    if r['id'] in ('E01','I02','L05','X12','X13','X14','X15','V13','A23'):
        r['evidence'].append('Tools/Artifacts/Save854/user-confirmation-A.json');r['stages']['gameplay']+=';2026-10-30user confirms offered853originalMapload/Townentry physicalcheck. Selected entry gate clears;broader native/audio/corpus/persistence/writing/2s acceptance unchanged.'
d['critical_path']['selected_route']='Metadata-ranked SAVE01/SYSTEM4→FIELD17735,zero saved resources,2frames/292records;rawmode and readiness not yet independently audited.'
d['critical_path']['milestones']['L2']+=';853physicalMapload/Townentry confirmed byuser2026-10-30.'
d['critical_path']['first_concrete_failure']='No new Field execution yet;existing restore admission supports only Map/Town.854audits rawField metadata and required canonical preparation before extension.'
d['session_status']='ACTIVE854:853Map physicalentry confirmed;143known53scopedDONE90outstanding14blocked/5P0;newsession starts90,0new/0closed. Metadata-ranked originalField01 audit and batched dependency investigation underway. Fullgraph/native/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');first,_,rest=s.partition('\n');p.write_text(first+'\n\nCodex854 (2026-10-30): User confirmed853original Map Mode load and Town entry. Current work: metadata-ranked originalFieldSAVE01 (zero resource reloads,2frames,292records);audit rawmode/source/caller/readiness before extending the single canonical restored graph. Existing853player remains verified;no Field player offered yet. Checklist126retains143known53scopedDONE90outstanding14blocked;session starts90/new0/closed0. Fullgraph/native/writing/2s/C3 remain open.\n'+rest,encoding='utf-8')
rollout=Path('C:/Users/patri/.codex/sessions/2026/10/30/rollout-2026-10-30T15-21-32-01a18d2f-f3c6-7170-bffb-c16b66a15060.jsonl')
rows=[(i,json.loads(l)) for i,l in enumerate(rollout.open(encoding='utf-8'),1)];meta=next(x['payload'] for _,x in rows if x['type']=='session_meta');assert meta['agent_path']=='/root/luna854_field_restore_audit'
contexts=[(i,x['payload']) for i,x in rows if x['type']=='turn_context'];assert contexts and all(x['model']=='gpt-6-luna' and x['effort']=='low' for _,x in contexts)
usage=[(i,x['payload']['info']) for i,x in rows if x['type']=='event_msg' and x['payload'].get('type')=='token_count' and x['payload'].get('info')];last=usage[-1] if usage else None
create('delegation-review-A.json',dict(requested=dict(model='gpt-6-luna',reasoningEffort='low',contextInheritance='none'),observed=dict(session=meta['id'],agent=meta['agent_path'],contexts=[dict(line=i,model=x['model'],effort=x['effort']) for i,x in contexts],usageLine=last[0] if last else None,totalTokenUsage=last[1].get('total_token_usage') if last else None,lastTokenUsage=last[1].get('last_token_usage') if last else None,source=str(rollout),sha256=sha(rollout)),
    primaryReview='Accepted missing Field admission and existing source C8@5284/control-table/movie preparation references within scope. Rejected turn/tutorial-decline fixture as firstaction:it unnecessarily enters narrative and additional preparation. Primary selected only safe minimap toggle/restore from the existing focus19contract,subject to live readiness. EffectiveFieldhash independently matches patchedReadable;no inferred savedmode/source acceptance from child.',
    limits='Recorded Luna/low assignment only,not physicalbackend/cost/savings. No child edits/processes/tests/nativecollection.'))
create('source-read-boundary-A.json',dict(issue='A broad read of the existing controls fixture included a narrative choice annotation in its own source comments. No original scene body/CG/voice was opened or auditioned;no narrative wording is retained here.',correction='Do not exercise the turn/tutorial path or repeat its comments. Use bounded numeric/source-metadata reads and the public Field minimap controls only.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'source-read-boundary-A.json'
h['record_failure'](ROOT,dict(test='854source review output boundary',build='metadata/source-only',subsystem='workflow',classification='Unexpected narrative annotation in existing code comments;further source reads bounded',normalized_signature='Broad controls fixture read included unnecessary narrative annotation',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Recorded853user confirmation;selectedField01metadata;newsession/checklist126/90outstanding;freshverifiedLunaLow audit retained.')
