"""Record875Workshop acceptance and begin opaque original Visual Novel metadata/resource audit."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save876';OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
create('user-confirmation-A.json',dict(status='USER_CONFIRMED875_ORIGINAL_WORKSHOP_ENTRY_CITY_RETURN',question=['request_user_input_async','call_52000ce5fdd64704a2d829898f675131',0],reply='Workshop loads and City returns to Town at 0 Days',
    scope='OriginalWorkshop32physicalentry/Cityreturn/day0 offered875test confirmed. Clears this major entry gate only;not fullnative/allcorpus/persistence/writing/2s/C3acceptance.',
    prior=dict(path='Tools/Artifacts/Save875/component-result-A.json',sha256=sha(ROOT/'Tools/Artifacts/Save875/component-result-A.json'))))
corpus=read(ROOT/'Tools/Artifacts/Save783/HeadlessB/corpus783/restore-corpus783.json')
cases=[c for c in corpus['cases'] if not c['Failure'] and c['LastSource'] not in ('TOWN.BIN','ALLMAP.BIN','FIELD.BIN','STUDIO.BIN') and c['Fixture'].startswith('Ported Game') and all(s['LogicalId']!='SC5300.BIN' for s in c['Sources'])]
ranked=sorted(cases,key=lambda c:(c['Resources'],c['Frames'],c['Records'],c['Bytes'],c['Fixture']))
selected=ranked[0];assert sha(ROOT/selected['Fixture'])==selected['DatSha256']
create('selection-A.json',dict(status='METADATA_RANK_ONLY_NOT_STORY_ADMISSION',currentNonMenuCases=len(cases),selected=selected,
    rationale='Actual savedsource/resource/frame/record/byte rank;no protected content/source-name heuristic. All source admissions/registry guard remain intact. SC5300explicitly excluded.',
    scope='Opaque state and resource-table investigation only. Do not view scene text,CGs or voices;no source/body/image/audio execution in876audit. Native context/resources/readiness/guard must be established before any actual continuation.'))
rollout=Path('C:/Users/patri/.codex/sessions/2026/11/04/rollout-2026-11-04T14-40-15-01a1a6c9-f2b2-7773-a706-6e4e1087f06d.jsonl');contexts=[];usage=None;meta=None
for n,line in enumerate(rollout.open(encoding='utf-8'),1):
    row=json.loads(line)
    if row['type']=='session_meta':meta=row['payload']
    if row['type']=='turn_context':contexts.append(dict(line=n,model=row['payload'].get('model'),effort=row['payload'].get('effort')))
    if row['type']=='event_msg' and row['payload'].get('type')=='token_count' and row['payload'].get('info'):usage=(n,row['payload']['info'])
assert meta['agent_path']=='/root/luna876_resource_audit' and contexts and all(c['model']=='gpt-6-luna' and c['effort']=='low' for c in contexts)
create('delegation-review-A.json',dict(requested=dict(model='gpt-6-luna',reasoningEffort='low',contextInheritance='none'),observed=dict(session=meta['id'],agent=meta['agent_path'],contexts=contexts,usageLine=usage[0] if usage else None,totalTokenUsage=usage[1].get('total_token_usage') if usage else None,lastTokenUsage=usage[1].get('last_token_usage') if usage else None,source=str(rollout),sha256=sha(rollout)),
    primaryReview='Confirmed savedresource tables are immutable metadata only and canonicalconstruction has explicitzero-resource guard. No graphicsreload bridge demonstrated by inspected files. SoundSEreload is separate. Actualrow/type/parameter and canonical/nativeconstructor proof must be identified before widening. Child did not verify story state independently and guessed no resource type.',
    limits='No edits/tests/nativecollection/content viewed. Recorded assignment/context/counters only;not backendattestation/cost/savings.'))
create('test-intent-A.json',dict(scope='Pure876all current nonmenu/story metadata:slotmode/day/frame/context/sourceidentity/selected100/1000resourcerows/counts,plus atmost3distinct guardedpreparations. No ordinary instructions/device/images/audio/frame/input/adoption or protected sourcebody output.',
    next='Batch resource row families and existing native/canonical reload services,then implement the smallest reached necessary dependency. Preserve zero-resourceguard until the selected resource contract is demonstrated. Explicit story/guard/readiness admission remains separatelyrequired.',
    division='FreshLunaLow/nohistory read-only resourceintegrationreview;primary independentmetadata/nativeevidence/risk/implementation/testing/acceptance.'))
for kind in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{kind}-Save870.py').read_text().replace('Save870','Save876').replace('BUILT870','BUILT876').replace('frozen870','frozen876')
    if kind=='Verify':s=s.replace("('workshopAudit','--restore-workshop870-audit')","('storyAudit','--restore-story876-audit')").replace('PASS_WORKSHOP_METADATA_AUDIT_ONLY','PASS_STORY_METADATA_AUDIT_ONLY')
    with (ROOT/f'Tools/Automation/{kind}-Save876.py').open('x',encoding='utf-8') as f:f.write(s)
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==143;d['document_version']+=1;d['session']='20261104-876'
for row in d['requirements']:
    if row['id'] in ('X26','X27','X28','X29','E01','I02','L03','L05'):
        row['evidence'].append('Tools/Artifacts/Save876/user-confirmation-A.json');row['stages']['gameplay']+=';2026-11-04user confirms875originalWorkshoploads/CityreturnsTown/day0. Selected physicalentry gate clears;broader native/corpus/writing/2s/C3 acceptance unchanged.'
d['critical_path']['selected_route']='Metadata-ranked currentoriginalSAVE66/SC1150source10225,twoframes/26records/one selected savedresource. Raw mode/day/resource kind/context/readiness/guard audit pending;not execution admission.'
d['critical_path']['first_concrete_failure']='All story candidates require nonzero savedresource reconstruction;current canonical constructor deliberately admits onlyzero.876audits exact rows/contexts before choosing a safe resource bridge and story/source/readiness contract.'
d['critical_path']['milestones']['L2']+=';875originalWorkshopphysicalentry/Cityreturn/day0confirmed byuser2026-11-04.'
d['session_status']='ACTIVE876:875originalWorkshopphysicalentryconfirmed.157known67scopedDONE90outstanding14blocked/5P0;newsession starts90,0new/0closed. Purebatched originalVisualNovelMode/story/resource metadataaudit;no newplayer offered. Fullgraph/native/corpus/persistence/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
print('Confirmed875Workshopentry;selected opaqueStory66metadata;freshLunaLow verified;checklist144/90outstanding.')
