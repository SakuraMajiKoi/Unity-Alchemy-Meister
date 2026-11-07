"""Batch the observed callback host/config getters using canonical owners."""
from pathlib import Path
import copy,hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save883';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
stop=json.loads((ROOT/'Tools/Artifacts/Save882/VerifiedA/sourceInitialization/story879-callback-stop.json').read_text(encoding='utf-8'));assert stop['Opcode']==0x1B6 and stop['alphaResult']==16 and stop['NativeIndexedOwnerResets881']==1
create('test-intent-A.json',dict(reason='882actual66callback crosses131with observed nondefaultalpha16 and resetowner,stops1B6@C3C after154steps. Capture/unchanged-check/bind native59390;batch native19A/1CB/243 using existing handlers and required knownness.19Auses actual88write;1CBuses actual1CAwrite,never constructor defaults. Reuse existing791memory/call driver for callback.',
    changes=['Sys4Vm.NativeRestoreCaller788.cs','Sys4Vm.NativeRestoreState786.cs','RestoreStoryInitialization879Tests.cs','RestoreSession788Tests.cs'],
    evidence=[dict(path=p,sha256=sha(ROOT/p)) for p in ('Doc/NativeOpcodeEvidence.md','Ported Game/Assets/Scripts/Sys4Vm.NativeSaveState719.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeSaveConfiguration720.cs','Tools/Artifacts/Save882/VerifiedA/sourceInitialization/story879-callback-stop.json')],
    scope='Frozen reset regression+same saved66bounded initialization only;all scene source/frame/adoption/writer guards remain. Existing875userbuildunchanged. Native fullgraph/Unity/gameplay/persistence/2s/C3unaccepted.'))
create('workflow-failures-A.json',dict(failures=[
    'ProjectProgress metadata inspection failed: UnicodeDecodeError cp932 byte0x92 at112785. Read command omitted -Xutf8/explicit encoding;corrected read uses both and passed.',
    'rg missing guessed Sys4Vm.NativeState719.cs;actual discovered Sys4Vm.NativeSaveState719.cs.'],scope='Read-only metadata/source discovery only;no protected content or original writes.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'workflow-failures-A.json'
h['record_failure'](ROOT,dict(test='882metadata/source inspection',build='metadata-only',subsystem='workflow',classification='Retained encoding/path failures',normalized_signature='cp932 metadata decode and guessed native-state filename',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
for kind in ('Build','Verify'):
    source=(ROOT/f'Tools/Automation/{kind}-Save882.py').read_text(encoding='utf-8').replace('Save882','Save883').replace('BUILT882','BUILT883')
    with (ROOT/f'Tools/Automation/{kind}-Save883.py').open('x',encoding='utf-8') as f:f.write(source)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text(encoding='utf-8'));assert d['document_version']==147;d['document_version']+=1
row=copy.deepcopy(d['requirements'][-1]);row.update(id='X35',group='runtime ownership',state='unfinished',target_level='integration',requirement='Reconstruct the reached mode1callback host59390 value from its actual caller,compare unchanged and bind independently before1B6. Admit neighboring19A/1CB/243 only through native-known existing owners;preserve getter/flag/input and caller lifetime before gameplay.',introduced_session=d['session'],revealed_by=['X31','X34'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Actual882callback1B6@C3Cneeds unsaved host59390;native19A/1CBstate writers are already reached at callback88/1CA.')
row['stages']=dict(implementation='883nullable captured59390and knownness-gated callback getter family underverification.',component='882actual131returns observed16;883callback family test pending.',integration='ActualTitle/restoredUI notverified.',gameplay='Not verified.')
row['evidence']=['Tools/Artifacts/Save882/VerifiedA/sourceInitialization/story879-callback-stop.json','Tools/Artifacts/Save883/test-intent-A.json'];d['requirements'].append(row)
for row in d['requirements']:
    if row['id']=='X34':row['stages']['component']='882actual saved66callback131writes observed nondefault16toG4FD;154callback instructions then honest1B6stop/no ordinaryframe. Owner reset13checks stillpass.';row['evidence'].append('Tools/Artifacts/Save882/VerifiedA/sourceInitialization/story879-callback-stop.json')
d['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements'])
d['critical_path']['first_concrete_failure']='882actual66callback1B6@C3Crequires captured host59390.883batch getter family underverification;ordinaryscene/frame/adoption still refused.'
d['session_status']='ACTIVE883:163known67scopedDONE96outstanding14blocked/10P0;session90start+6new-0closed=96. Resource/ownerreset/nondefaultalpha componentchecks pass;883callbackhostfamily underverification. Fullgraph/native/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
print('Prepared883callbackfamily;163known96outstanding10P0;6new0closed.')
