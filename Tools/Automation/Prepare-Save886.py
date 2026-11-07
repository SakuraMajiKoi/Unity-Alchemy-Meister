"""Join the reached source mouse declarations and native load reset/pointer owners."""
from pathlib import Path
import copy,hashlib,json,runpy,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save886';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
stop=json.loads((ROOT/'Tools/Artifacts/Save885/VerifiedA/sourceInitialization/story879-initialization.json').read_text(encoding='utf-8'));assert stop['Opcode']==0x90 and stop['ByteOffset']==0x2F0
review=json.loads((ROOT/'Tools/Artifacts/Save747/native-review-A.json').read_text(encoding='utf-8'))
reset=next(f for f in review['functions'] if f['address']=='00403ea0');assert sha(ROOT/reset['path'])==reset['sha256']
native=['Doc/NativeLoadReceivers747.md','Doc/NativeOpcodeEvidence.md',reset['path'],'Tools/Artifacts/OpcodeBatch/native-sc0000-selector/opcode-090.txt','Tools/Artifacts/OpcodeBatch/native-sc0000-selector/helper-create.txt','Tools/Artifacts/OpcodeBatch/native-sc0000-region-lifecycle/opcode-094.txt','Tools/Artifacts/OpcodeBatch/native-sc0000-region-lifecycle/helper-094.txt','Tools/Artifacts/OpcodeBatch/native-sc0000-region-lifecycle/opcode-093.txt','Tools/Artifacts/OpcodeBatch/native-sc0000-region-lifecycle/helper-093.txt','Tools/Artifacts/OpcodeBatch/native-sc0000-region-lifecycle/helper-hit-test.txt']
create('native-reuse-A.json',dict(evidence=[dict(path=p,sha256=sha(ROOT/p)) for p in native],
    contract='90handler41DD90usesVM+5238;403AF0count408and74A4=0afterregistration. Loader410DA6/410DB1resets5238/C720afterSEbeforecallback.403EA0clears408/F00/74A8/74A0andsetsEFC/74AC/74B0=-1.403FD0uses74A4forfirstcursorquery,F00is timeout;94writesengineC6D4=1.093extraC6D4/C6D0branch is not the direct loader reset. Preserve caller canonical latch/deferred/initialized/control roles,clear proved table/hover/timeout roles,then actual90registration and94tracking.',
    pointer='Capture actual canonical caller logical pointer/availability independently;no button/action/wheel import. This is an observed development snapshot,not fresh Win32 GetCursorPos/ScreenToClient/403520 timing or full native window/coordinate acceptance.',
    limits='Only existing canonical5238mouse owner is joined;nativeC720other receiver and unrepresented native fields/physical transform/native ABI/fullgraphremain open under broader input/runtime requirements. No native collection or protected content. No claim that complete input parity is closed.'))
create('test-intent-A.json',dict(reason='885callbackcomplete;SC1150stops90@2F0. Batch existing90/97/93/94handlers with source target/operand preflight,explicit loader reset capability and observed pointer. Native reset is separate from093lifecycle;captured fields never defaulted. Pure reset/retainedfields/firsttracking/noTitleclickleak tests precede slots/reset and actual66initializer/caller-stage. No ordinaryscene/frame/adoption.',
    changes=['Sys4MouseRegionState.NativeLoad886.cs','Sys4MouseRegionState.cs','Sys4InputState.cs','Sys4Vm.NativeRestoreCaller788.cs','Sys4NativeLoadPreparation733.cs','Sys4Vm.NativeRestoreState786.cs','Sys4Vm.cs'],limits='Current875userbuildunchanged. Native full input/physical pointer timing,Title/Unity/story/gameplay/persistence/writers/2s/C3 acceptance remains distinct.'))
meta=ROOT/'Ported Game/Assets/Scripts/Sys4MouseRegionState.NativeLoad886.cs.meta'
with meta.open('x',encoding='utf-8') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
for kind in ('Build','Verify'):
    source=(ROOT/f'Tools/Automation/{kind}-Save885.py').read_text(encoding='utf-8').replace('Save885','Save886').replace('BUILT885','BUILT886')
    if kind=='Verify':source=source.replace("[('mirroredSlots','--scene-slots884'),('indexedReset','--indexed-owner-reset881'),('sourceInitialization','--restore-story-initialization879')]","[('loadMouse','--native-load-mouse886'),('mirroredSlots','--scene-slots884'),('indexedReset','--indexed-owner-reset881'),('sourceInitialization','--restore-story-initialization879')]")
    with (ROOT/f'Tools/Automation/{kind}-Save886.py').open('x',encoding='utf-8') as f:f.write(source)
log=Path('C:/Users/patri/.codex/sessions/2026/11/04/rollout-2026-11-04T16-09-14-01a1a71b-6b6f-70d1-8b73-798fa3e143a1.jsonl');contexts=[];usage=None;agent=None
for n,line in enumerate(log.read_text(encoding='utf-8').splitlines(),1):
    row=json.loads(line);payload=row.get('payload',{})
    if row.get('type')=='session_meta':agent=payload.get('agent_path')
    if row.get('type')=='turn_context':contexts.append(dict(line=n,model=payload.get('model'),effort=payload.get('effort')))
    if row.get('type')=='event_msg' and payload.get('type')=='token_count' and payload.get('info'):usage=dict(line=n,total=payload['info'].get('total_token_usage'),last=payload['info'].get('last_token_usage'))
assert agent=='/root/luna886_mouse_reset' and contexts and all(c['model']=='gpt-6-luna' and c['effort']=='low' for c in contexts)
create('delegation-review-A.json',dict(task=agent,requestedModel='gpt-6-luna',requestedEffort='low',contextInheritance='none',observed=contexts,usage=usage,source=str(log),sha256=sha(log),
    review='Accepted clear-vs093distinction and pointer-capture direction. Primary independently read90/403AF0/94/403FD0/093/403EA0/403C00:TrackingInitializedmaps74A4retainedbyload,but90overwritesit;F00is timeout,not that initialization flag. Recorded model assignment only;no physical backend/cost/savings claim. Child edited/executed nothing.'))
create('scope-correction-A.json',dict(correction='Earlier884failedsource path stopped before RestoreSession post-success caller assertions;annotated calleruntouched was stronger than actual executed checks.885adds finally checks and emits PASS_CALLER_AND_IMMUTABLE_INPUTS_UNCHANGED with partialFailure=true;use that proof instead.',evidence=dict(path='Tools/Artifacts/Save885/VerifiedA/sourceInitialization/story885-caller-retention.json',sha256=sha(ROOT/'Tools/Artifacts/Save885/VerifiedA/sourceInitialization/story885-caller-retention.json'))))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'scope-correction-A.json'
h['record_failure'](ROOT,dict(test='884partial-path caller retention reporting',build='884',subsystem='evidence',classification='Retained proof-scope qualification',normalized_signature='Failed initializer skipped post-success caller assertions',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text(encoding='utf-8'));assert d['document_version']==150;d['document_version']+=1
row=copy.deepcopy(d['requirements'][-1]);row.update(id='X39',group='input',state='unfinished',target_level='integration',requirement='Reconstruct the selected saved-story mouse-region load reset and preserved canonical caller roles,actual source90/97declarations/updates and94tracking from independently observed pointer state;keep loader403EA0distinct from093and refuse unavailable required owner/pointer values before continuation.',introduced_session=d['session'],revealed_by=['X31','X38','I02'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Actual885SC1150mouse90stop;native403EA0/94receiver and pointer dependencies established by existing747/selector/lifecycle exports.')
row['stages']=dict(implementation='886immutable caller mouse/pointer packets,post-SE direct reset,knownness-gated existing mouse handlers underverification.',component='886pure reset/preservedfields/pointer-only/no-clickleak plus actual66source pending.',integration='ActualTitle/Unity notverified.',gameplay='Nativephysicalwindow/coordinate/timing and story gameplay notverified.')
row['evidence']=['Tools/Artifacts/Save885/VerifiedA/sourceInitialization/story879-initialization.json','Tools/Artifacts/Save886/native-reuse-A.json','Tools/Artifacts/Save886/test-intent-A.json'];d['requirements'].append(row)
for row in d['requirements']:
    if row['id'] in ('X32','X34','X35','X36'):
        row['stages']['component']+=';Scope correction886:old failed884didnotexecutepost-success caller assertions.885finally verifies caller/input immutability even on source failure;use that pinned proof.';row['evidence'].append('Tools/Artifacts/Save886/scope-correction-A.json')
    if row['id']=='X38':row['stages']['component']='885actual7Bsource-target registration crossed;next90@2F0/normalFrame0.885finally caller+immutableinputs checks pass on failed initialization;noUnity.'
d['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements'])
d['critical_path']['first_concrete_failure']='885source90@2F0after completecallback/rootAE/SC1150entry7B.886mouse declaration/reset/pointer/tracking batch underverification;normalframe/source readiness/adoption remain refused.'
d['session_status']='ACTIVE886:167known67scopedDONE100outstanding14blocked/14P0;session90start+10new-0closed=100. Genuine66callbackcomplete;source mouse owner underverification. Fullgraph/native/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
print('Prepared886;167known100outstanding14P0;LunaLowfreshrecordverified. No ordinaryframe/adoption grant.')
