from pathlib import Path
import json,runpy,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save736';OUT.mkdir(exist_ok=False)
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text());assert d['document_version']==23
create('checklist-before.json',d)
d.update(document_version=24,session='20261026-736',session_status='Guarded slot-selection/caller integration;NEW I05earlyTitleSAVEinput-owner binding dependency. No native load/adoption/gameplay acceptance.')
d['requirements'].append(dict(id='I05',group='input',state='unfinished',requirement='Development Title-to-SAVE must bind its input guard before the first row gesture; default rows/modes reject, explicit isolated load diagnostic admits only its pinned safe slot/mode/page.',target_level='integration',stages=dict(implementation='736in progress',component='not yet verified',integration='not yet verified;735onlyneutralmenuinput',gameplay='not applicable to guard-only target;originalsave resumption remainsI04/E01'),evidence=['Doc/NativeLoadCaller736.md'],introduced_session='20261026-736',revealed_by=['L02','I03'],blocking_dependencies=[]))
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
create('risk.json',dict(question='BindSAVEguardbeforeTitleentry;prove default row rejection and isolatedsafeTownslot selection→actualpre1A1caller without executingload.',scope='Same input owner;no globalinput/focus/desktopcapture,pixels/voices/protectedscene resolution,originalwrites,load/adoption or shipping changes.',provenance=['Doc/NativeSaveThumbnail735.md','Tools/Artifacts/Save733/HeadlessB/preparation/load-preparation733.json','Tools/Artifacts/Save709/SourceD/SAVE.BIN.numeric.json'],delegation='Primary owns coupled canonicalinput/caller lifetime and finalacceptance;no delegatedsession.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
for n,path in enumerate(['Tools/Artifacts/Save735PlayerA/execution.json','Ported Game/Assets/Editor/SaveListingInputTests.cs'],1):
    raw='Read-only optional lookup failed: '+path+' does not exist. SilentlyContinue hid diagnostic;exit1retained. Correct files discovered with rg subsequently.'
    create('lookup-failure-'+str(n)+'.json',dict(raw=raw,scope='No mutation or runtime effect.'))
    p=OUT/('lookup-failure-'+str(n)+'.json')
    print(h['record_failure'](ROOT,dict(test='Save736 discovery',build=None,subsystem='workflow',classification='Tool invocation failure',normalized_signature='Undiscovered optional path',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),registry))
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
