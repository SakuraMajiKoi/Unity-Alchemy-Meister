"""Batch final callback input/message lifecycle and saved-source slot setup."""
from pathlib import Path
import copy,hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save884';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
stop=json.loads((ROOT/'Tools/Artifacts/Save883/VerifiedA/sourceInitialization/story879-callback-stop.json').read_text(encoding='utf-8'));assert stop['Opcode']==0x101 and stop['Executed']==232
create('test-intent-A.json',dict(reason='883genuine66callback crosses232instructions and ends at101flush. Reuse native input flush and19Cclose only with captured caller7207C/73D14 and reached88/19Bknownness. Batch source-established SC1150initial259/258mirrored slot setup using existing owner;correct normal258mask-before-index/progress and259progress from native contract.',
    stages=['Pure normalVMmirrored slots/masks/capacity/progress/RNG','Unchanged resetowner13checks','Genuine66bounded callback/source initialization;no ordinary frames'],
    evidence=[dict(path=p,sha256=sha(ROOT/p)) for p in ('Doc/NativeOpcodeEvidence.md','Ported Game/Assets/Scripts/Sys4SceneSlotState.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeSaveControl721.cs','Tools/Artifacts/Save879/VerifiedA/sourceInitialization/story879-source-metadata.json','Tools/Artifacts/Save883/VerifiedA/sourceInitialization/story879-callback-stop.json')],
    limits='Nullable absent caller fields remain unadmitted. No content presentation,normal scene frame,mode1Title admission/adoption,writer/native/Unity/gameplay/2s/C3 claim. Current875userbuild unchanged.'))
create('workflow-failure-A.json',dict(raw='rg: Ported Game/Assets/Scripts/Sys4Vm.NativeRestore*.cs: IO error: filename/directory syntax incorrect(os error123)',cause='Repeated invalid literal glob in a source query;workspace workflow deviation retained. Other exact-file reads completed. No failed runtime route rerun unchanged.',correction='Only existing directory paths with separate -g patterns for searches. No protected output or reference mutation.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'workflow-failure-A.json'
h['record_failure'](ROOT,dict(test='883source-state search',build='metadata-only',subsystem='workflow',classification='Retained literal-glob deviation',normalized_signature='Invalid literal Sys4Vm.NativeRestore glob',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
for kind in ('Build','Verify'):
    source=(ROOT/f'Tools/Automation/{kind}-Save883.py').read_text(encoding='utf-8').replace('Save883','Save884').replace('BUILT883','BUILT884')
    if kind=='Verify':source=source.replace("[('indexedReset','--indexed-owner-reset881'),('sourceInitialization','--restore-story-initialization879')]","[('mirroredSlots','--scene-slots884'),('indexedReset','--indexed-owner-reset881'),('sourceInitialization','--restore-story-initialization879')]")
    with (ROOT/f'Tools/Automation/{kind}-Save884.py').open('x',encoding='utf-8') as f:f.write(source)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text(encoding='utf-8'));assert d['document_version']==148;d['document_version']+=1
for ident,group,text,parents in [
    ('X36','input','Execute mode1callback final101input-edge flush and19Cpaired message close through the candidate native input/text/flags owners,with required unsaved7207C/73D14 caller values independently captured/compared/bound before effects.',['X31','X35']),
    ('X37','VM execution restoration','Execute genuine selectedSC1150saved-source259/258mirrored slot initialization before AE redirect,with native operand order/progress and the same canonical1000-slot owner. Verify source/hash/marker/knownness without scene presentation.',['X31','V07'])]:
    row=copy.deepcopy(d['requirements'][-1]);row.update(id=ident,group=group,state='unfinished',target_level='integration',requirement=text,introduced_session=d['session'],revealed_by=parents,blocking_dependencies=[],selected_route_priority='P0',priority_scope='883actual101callback stop plus native19Cread dependencies;876/879numeric selectedsource entry establishes259/258beforeitsAE.')
    row['stages']=dict(implementation='884canonical existing-handler reuse/nullable observed message fields/slot order and progress underverification.',component='884pure slots/reset then actual66source initialization pending.',integration='ActualTitle/Unity notverified.',gameplay='Not verified.')
    row['evidence']=['Tools/Artifacts/Save883/VerifiedA/sourceInitialization/story879-callback-stop.json','Tools/Artifacts/Save884/test-intent-A.json'];d['requirements'].append(row)
for row in d['requirements']:
    if row['id']=='X35':row['stages']['component']='883actualmode1callback1B6/19A/1CB/243crossed through232instructions and reached101;caller59390explicitlybound,19A/1CBreadreached88/1CAstate. No ordinaryframe/Title/Unity.';row['evidence'].append('Tools/Artifacts/Save883/VerifiedA/sourceInitialization/story879-callback-stop.json')
d['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements'])
d['critical_path']['first_concrete_failure']='883callback101@6FC/232instructions.884closes candidate input edges and paired message lifecycle with explicit observed caller fields,then attempts genuine selectedsource initialization;no ordinaryframe permit/adoption yet.'
d['session_status']='ACTIVE884:165known67scopedDONE98outstanding14blocked/12P0;session90start+8new-0closed=98. Earlierresource/reset/config/hostgetters scopedpasses;finalcallback/source initializer underverification. Fullgraph/native/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
print('Prepared884;165known98outstanding12P0;8new0closed. No ordinaryscene frame admitted.')
