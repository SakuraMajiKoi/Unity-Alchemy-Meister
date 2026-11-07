"""Retain corrected Field acceptance and select genuine Workshop metadata without replay."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save870';OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
create('user-confirmation-A.json',dict(status='USER_CONFIRMED869_MINIMAP_PHYSICAL_RETEST',reply='Minimap disappears and returns correctly',
    question=['request_user_input_async','call_e4bea62a45074f228bb4c6205a4b619b',0],
    scope='Corrected869selected originalField01physical minimap disappearance/restoration confirmed. Clears this reported-mismatch retest only;native/corpus/writer/2s/C3 remain open.',
    prior=dict(path='Tools/Artifacts/Save869/component-result-A.json',sha256=sha(ROOT/'Tools/Artifacts/Save869/component-result-A.json'))))
corpus=read(ROOT/'Tools/Artifacts/Save783/HeadlessB/corpus783/restore-corpus783.json')
cases=[c for c in corpus['cases'] if not c['Failure'] and c['LastSource']=='STUDIO.BIN' and c['Fixture'].startswith('Ported Game')]
selected=min(cases,key=lambda c:(c['Resources'],c['Frames'],c['Records'],c['Bytes'],c['Fixture']))
assert sha(ROOT/selected['Fixture'])==selected['DatSha256']
create('selection-A.json',dict(status='AUTHENTICATED_METADATA_ONLY',selected=selected,currentWorkshopCases=len(cases),
    scope='Native corpus source/resource/frame/record rank only. Rawmode/day/root context/readiness and ordinary execution require independent proof. No native gameplay/adoption/writer grant.'))
create('test-intent-A.json',dict(scope='Pure870originalWorkshop32audit:immutable DAT/INI/saved mode-day/caller-resume/source identities/authored SYSTEM4mode6call and STUDIOinputboundary. No instructions/device/audio/input/frame/adoption.',
    division='Fresh explicit Luna/low/no-history read-only preparation/action review;primary independently validates save metadata and owns integration/tests/acceptance. Child model recorded assignment verified in resolvedturn_context;no inferred physical backend/cost.',
    next='Reuse canonicalWorkshoppreparation and single restored owner;reach firstframe/ordinarysafe interaction,then scopedTitleLoadUI. Do not fabricate state or require fullgraph/native audit before a selected functional route.'))
rollout=Path('C:/Users/patri/.codex/sessions/2026/11/04/rollout-2026-11-04T11-22-21-01a1a614-c642-7382-935e-d0593ea6ae52.jsonl')
contexts=[];usage=None;meta=None
for n,line in enumerate(rollout.open(encoding='utf-8'),1):
    row=json.loads(line)
    if row['type']=='session_meta':meta=row['payload']
    if row['type']=='turn_context':contexts.append(dict(line=n,model=row['payload'].get('model'),effort=row['payload'].get('effort')))
    if row['type']=='event_msg' and row['payload'].get('type')=='token_count' and row['payload'].get('info'):usage=(n,row['payload']['info'])
assert meta['agent_path']=='/root/luna870_workshop_contract' and contexts and all(c['model']=='gpt-6-luna' and c['effort']=='low' for c in contexts)
create('delegation-review-A.json',dict(requested=dict(model='gpt-6-luna',reasoningEffort='low',contextInheritance='none'),observed=dict(agent=meta['agent_path'],session=meta['id'],contexts=contexts,
    usageLine=usage[0] if usage else None,totalTokenUsage=usage[1].get('total_token_usage') if usage else None,lastTokenUsage=usage[1].get('last_token_usage') if usage else None,
    source=str(rollout),sha256=sha(rollout)),
    primaryReview='Mode6source/readiness guard absence independently confirmed. Existing674preparation andWorkshopmenu/cancel are reuse candidates;WorkshopProfile676generateddebug mount must not replace originalVFS/saved state. Craft fixture spans more systems than necessary:first ordinary safe menu/cancel will be selected after raw save/source review. No child edits/tests/nativecollection;backend/cost/savings not inferred.'))
for src,dst in [('Build-Save854.py','Build-Save870.py'),('Verify-Save854.py','Verify-Save870.py')]:
    s=(ROOT/'Tools/Automation'/src).read_text().replace('Save854','Save870').replace('BUILT854','BUILT870').replace('frozen854','frozen870')
    if src.startswith('Verify'):s=s.replace("('fieldAudit','--restore-field854-audit')","('workshopAudit','--restore-workshop870-audit')").replace('PASS_FIELD_METADATA_AUDIT_ONLY','PASS_WORKSHOP_METADATA_AUDIT_ONLY')
    with (ROOT/'Tools/Automation'/dst).open('x',encoding='utf-8') as f:f.write(s)
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==138;d['document_version']+=1;d['session']='20261104-870'
for row in d['requirements']:
    if row['id'] in ('X16','X23','X24','X25','E01','I02','L05'):
        row['evidence'].append('Tools/Artifacts/Save870/user-confirmation-A.json')
        row['stages']['gameplay']+=';2026-11-04user confirmed corrected869minimap disappears and returns correctly. Selected physical Field visibility retest clears;fullnative/corpus/writing/2s/C3 unchanged.'
d['critical_path']['selected_route']='Metadata-ranked original SAVE32→STUDIO17736,zero saved resources,2frames/144records. Raw mode/day/readiness audit pending;selected by actual source,not slot number.'
d['critical_path']['first_concrete_failure']='Existing canonical restored mode/source/readiness admits2/3/4,not Workshop6. Audit rawWorkshop32before extending;no failed execution or unsupported source bypass.'
d['critical_path']['milestones']['L2']+=';869correctedFieldminimap physicalret​est confirmed byuser2026-11-04.'
d['session_status']='ACTIVE870:corrected869physicalFieldretest confirmed.153known63scopedDONE90outstanding14blocked/5P0;newsession starts90,0new/0closed. Metadata-ranked originalWorkshop32audit;graph/native/corpus/writing/2s/C3remainopen.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
print('Recorded869physicalret​est;selected originalWorkshop32;verified freshLunaLow metadata;checklist139/90outstanding.')
