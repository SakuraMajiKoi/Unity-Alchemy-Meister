"""Actual Title story construction admission,with ordinary-frame/adoption guard retained."""
from pathlib import Path
import copy,hashlib,json,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save888';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
proof=json.loads((ROOT/'Tools/Artifacts/Save887/VerifiedA/execution.json').read_text(encoding='utf-8'));assert proof['status']=='PASS_STORY_SOURCE_INITIALIZATION_ONLY' and len(proof['stages'])==5
create('test-intent-A.json',dict(reason='887private saved66resource/callback/allsourceAE/callerstack passes with synthetic caller.888adds exactDAT+INI66page6row6admission only for exclusive guarded rendered startup construction diagnostic. Reuses actual Titlecaptured config/input/source/audio/font owners and records metadata before fullretirement;no movie/frame/GameSession/adoption attachment.',
    stages='One frozen broad headless batch:focused story/image/input/owner/caller tests plus shared caller/boundary/Town/Map/Field/Workshop/normalhost/guard regressions. Then exactUnity guarded-build/player actualTitleconstruction only. No repeat fullintro or native collection.',
    limits='Current875fouruserlaunchersunchanged. No normalstoryframe/userprofile,writers/nativefullgraph/corpus/repeatedload/2s/C3 acceptance. Complete measured slowframes mustbe ledgered;private/setup costs not normalgameplaybudget proof.'))
meta=ROOT/'Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.Story888.cs.meta'
with meta.open('x',encoding='utf-8') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
for kind in ('Build','Verify'):
    text=(ROOT/f'Tools/Automation/{kind}-Save887.py').read_text(encoding='utf-8').replace('Save887','Save888').replace('BUILT887','BUILT888')
    if kind=='Verify':
        old="[('globalCaller','--saved-global-caller887'),('loadMouse','--native-load-mouse886'),('mirroredSlots','--scene-slots884'),('indexedReset','--indexed-owner-reset881'),('sourceInitialization','--restore-story-initialization879')]"
        new="[('globalCaller','--saved-global-caller887'),('loadMouse','--native-load-mouse886'),('mirroredSlots','--scene-slots884'),('indexedReset','--indexed-owner-reset881'),('sourceInitialization','--restore-story-initialization879'),('caller','--native-caller736'),('boundary','--native-boundary737'),('workshop','--restore-workshop871'),('field','--restore-field855'),('map','--restore-map837'),('town','--restore-owned832'),('normalHost','--canonical-budget562-regression'),('guard','--canonical-guard567')]"
        assert old in text;text=text.replace(old,new).replace('PASS_STORY_SOURCE_INITIALIZATION_ONLY','PASS_STORY_CONSTRUCTION_AND_SHARED_REGRESSIONS')
    with (ROOT/f'Tools/Automation/{kind}-Save888.py').open('x',encoding='utf-8') as f:f.write(text)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text(encoding='utf-8'));assert d['document_version']==152;d['document_version']+=1
row=copy.deepcopy(d['requirements'][-1]);row.update(id='X41',group='load execution',state='unfinished',target_level='integration',requirement='Reach hash-pinned originalVisualNovel66through actualTitleLoadData/page6row6/absolute66 and production confirmation guards,construct its private source/resource/caller/config/input owners using actualTitleobservations and retire them completely with caller unchanged;retain ordinary-frame/adoption/writer refusal until their separate requirements pass.',introduced_session=d['session'],revealed_by=['X31','X40','L03'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='887component caller is synthetic;actualTitle/UI/observed host integration required before selected storyload can progress to guarded frame/adoption.')
row['stages']=dict(implementation='888exclusive guarded construction-only selector/runner;four current user profiles unchanged.',component='887five focused stages pass;888shared headless regressions pending.',integration='Exact888Unitybuild/Titleconstruction pending.',gameplay='Not a normalstoryframe/gameplay test;newuserprofile remains absent.')
row['evidence']=['Tools/Artifacts/Save887/VerifiedA/execution.json','Tools/Artifacts/Save888/test-intent-A.json'];d['requirements'].append(row)
for row in d['requirements']:
    if row['id']=='X40':row['stages']['component']='887actualSYSTEM4global-call10checks plus same real66complete callback/source/caller stack7checks pass;globalG4F6=10225known,currentCallers1. No ordinaryframe/Title/Unity.';row['evidence'].append('Tools/Artifacts/Save887/VerifiedA/execution.json')
d['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements'])
d['critical_path']['first_concrete_failure']='No remaining887bounded construction failure.888actualTitle/page6row6/66observed caller integration is next;ordinary storyframe/guardedreadiness/adoption still refused.'
d['session_status']='ACTIVE888:169known67scopedDONE102outstanding14blocked/16P0;session90start+12new-0closed=102.887complete private source/caller construction passes;actualTitleconstruction/shared regressions underverification. No normalstoryframe;fullgraph/native/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
print('Prepared888actualTitleconstruction;169known102outstanding16P0;12new0closed. Ordinaryframe/adoption remainrefused.')
