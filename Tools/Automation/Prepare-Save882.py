"""Propagate observed window-alpha config for the reached mode1callback getter."""
from pathlib import Path
import copy,hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save882';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
stopped=json.loads((ROOT/'Tools/Artifacts/Save881/VerifiedA/sourceInitialization/story879-callback-stop.json').read_text());assert stopped['Opcode']==0x131 and stopped['ByteOffset']==0x82C
create('test-intent-A.json',dict(reason='881reset VM13checks pass and actual mode1callback now crosses137to131@82C.131reads unsaved caller message/MesWinAlpha;capture/compare/bind the actual nullable observed scalar before admitting existing getter. Missing config remains unknown/refused,never defaulted.',
    verification='Frozen882owner reset regression plus same actual saved66source initializer with deliberately nondefault synthetic observed alpha16(native permitted upper bound). Inspect numeric stops/definedstate only. No ordinaryframe/adoption/Unity/nativegameplay claim.',
    sources=[dict(path=p,sha256=sha(ROOT/p)) for p in ('Doc/NativeOpcodeEvidence.md','Tools/Artifacts/Save881/VerifiedA/sourceInitialization/story879-callback-stop.json','Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreCaller788.cs')],
    limits='131native config registration default8 and unsigned range0..16 are retained in NativeOpcodeEvidence;route uses observed caller value. Fullsettings precedence/native/player/2s/writing/C3 open. Current userbuild875unchanged.'))
create('workflow-failures-A.json',dict(failures=[
    'Missing guessed Sys4NativeRestoreCaller788.cs;actual discovered owner type lives in Sys4Vm.NativeRestoreCaller788.cs.',
    'Missing guessed NativeMessageLayout.md,Sys4NativeMessageConfig.cs,Sys4NativeAdvTextService.cs;actual MessageConfig.Snapshot819 and Sys4NativeAdvText were discovered.',
    'Invalid literal rg path Doc/Configuration*.md;directory/-g must be used. Repeated family is a workflow-policy deviation;no failed runtime route was rerun unchanged.',
    'apply_patch verification failed: RestoreSession788Tests.cs expected hostGate802 line was not present at proposed hunk. No file changed;inspected actual lines then applied corrected patch.'
],effect='Read-only lookup/atomic patch preflight failures;no protected content exposed or originals changed.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'workflow-failures-A.json'
h['record_failure'](ROOT,dict(test='881–882discovery/patch preflight',build='metadata-only',subsystem='workflow',classification='Retained workflow deviations',normalized_signature='Missing guessed paths/literal glob/patch context mismatch',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
for kind in ('Build','Verify'):
    source=(ROOT/f'Tools/Automation/{kind}-Save881.py').read_text().replace('Save881','Save882').replace('BUILT881','BUILT882')
    with (ROOT/f'Tools/Automation/{kind}-Save882.py').open('x',encoding='utf-8') as f:f.write(source)
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==146;d['document_version']+=1
row=copy.deepcopy(d['requirements'][-1]);row.update(id='X34',group='VM execution restoration',state='unfinished',target_level='integration',requirement='Capture,validate,compare and independently bind actual caller message-window alpha for mode1CALLBACK_LOAD131@82C. Refuse unavailable configuration instead of substituting constructor default;verify nondefault configuration survives the getter and actual restored UI.',introduced_session=d['session'],revealed_by=['X31','X32'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Actual881callback131stop and native131reads caller configuration absent from saved slot/current caller snapshot.')
row['stages']=dict(implementation='882nullable observed caller alpha/capture-unchanged/bind/knownness-gated existing getter underverification.',component='881observed stop pinned;882nondefault16synthetic constructor/callback check pending.',integration='ActualTitle/restoredUI notverified.',gameplay='Not verified.')
row['evidence']=['Tools/Artifacts/Save881/VerifiedA/sourceInitialization/story879-callback-stop.json','Tools/Artifacts/Save882/test-intent-A.json'];d['requirements'].append(row)
for row in d['requirements']:
    if row['id']=='X32':row['stages']['component']='881normalVMreset13checks pass;actual same-owner mode1callback crosses137to131@82C,stillno ordinaryframe/Title/Unity.';row['evidence'].append('Tools/Artifacts/Save881/VerifiedA/indexedReset/indexed-owner-reset881.json')
d['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements'])
d['critical_path']['first_concrete_failure']='881actualcallback131@82Crequires observed callerwindowalpha;882propagates nullable captured config and admits getter only whenknown. Fullstorycallback/source/frame/adoption remain unverified.'
d['session_status']='ACTIVE882:162known67scopedDONE95outstanding14blocked/9P0;session90start+5new-0closed=95.878savedresourceconstruction/881reset13componentchecks pass;882observed message config underverification. Fullgraph/native/writing/2s/C3open.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
print('Prepared882observed alpha;162known95outstanding9P0;all historical gates retained.')
