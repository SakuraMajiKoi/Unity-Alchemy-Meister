"""Retain the pre-execution lifetime correction;reuse unaffected frozen888regressions."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save889';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
proof=ROOT/'Tools/Artifacts/Save888/VerifiedA/execution.json';p=json.loads(proof.read_text(encoding='utf-8'));assert p['status']=='PASS_STORY_CONSTRUCTION_AND_SHARED_REGRESSIONS' and len(p['stages'])==13 and all(s['exit']==0 for s in p['stages'])
pins=json.loads((ROOT/'Tools/Artifacts/Save888/HeadlessA/intent.json').read_text(encoding='utf-8'))['sources']
changed=[v['path'] for v in pins if sha(ROOT/v['path'])!=v['sha256']]
expected={'Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs','Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.Story888.cs'}
assert set(changed)==expected
assert all((ROOT/x).read_text(encoding='utf-8').startswith('#if UNITY_5_3_OR_NEWER') for x in changed)
create('lifetime-review-A.json',dict(cause='Pre-execution review of the new888Unity-only construction helper found outer Sound using and unconditional Timing finally could retire lower dependencies if session construction/cleanup failed. No888Unityplayer was built/run;the headless build excluded those Unity-only helpers.',
    correction='New diagnostic composite owner reuses832ordered one-shot Retirement. Session/Sound cleanup failures retain their partial owner and all dependencies;ordinary setup/execution errors aggregate cleanup failures. Main caller transfers Sound factory ownership,not a using-owned live Sound.',
    priorSources=[dict(path='Tools/Artifacts/Save888/HeadlessA/Sources/'+x,sha256=sha(ROOT/'Tools/Artifacts/Save888/HeadlessA/Sources'/x)) for x in changed],
    currentSources=[dict(path=x,sha256=sha(ROOT/x)) for x in changed],
    limits='Source review correction,not a measured runtime failure or a claim to have exercised native cleanup faults. ActualUnitycompilation/construction/retirement pending.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json');f=OUT/'lifetime-review-A.json'
h['record_failure'](ROOT,dict(test='888Unity helper lifetime review',build='unexecuted-Unity-source',subsystem='runtime-ownership',classification='Pre-execution dependency-retirement correction',normalized_signature='Outer Sound using/Timing finally could retire beneath failed session',raw_signature=f.read_text(),evidence=dict(path=f.relative_to(ROOT).as_posix(),sha256=sha(f))),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
create('test-intent-A.json',dict(reason='888full13-stage exact binary regression batch passes.889changes only the two guarded Unity-only helper/hook sources above;reuse unchanged compiled shared runtime/probe/format/profile tests by their frozen identities. Rebuild889once and rerun caller static-source/guard checks;then guarded Unity889build and actualTitleconstruction/retirement,not ordinarystorygameplay.',
    reused=dict(path=proof.relative_to(ROOT).as_posix(),sha256=sha(proof),scope='Original66construction/globalcaller/mouse/slots/reset;caller408/boundary37/Workshop9/Field13/Map28/Town/normalhost/guard. Not fresh889Unityacceptance or a native/fullgraph/persistence/2s claim.'),
    changed=changed,limits='Four875userlaunchersunchanged;no mode1ordinaryframe/adoption or writer grant. No completed requirement solely from component pass.'))
for kind in ('Build','Verify'):
    text=(ROOT/f'Tools/Automation/{kind}-Save888.py').read_text(encoding='utf-8').replace('Save888','Save889').replace('BUILT888','BUILT889')
    if kind=='Verify':
        a=text.index('    for name,mode in [');b=text.index(':\n',a)
        text=text[:a]+"    for name,mode in [('caller','--native-caller736'),('guard','--canonical-guard567')]"+text[b:]
        text=text.replace('PASS_STORY_CONSTRUCTION_AND_SHARED_REGRESSIONS','PASS_UNITY_ONLY_DELTA_SOURCE_CHECKS')
    with (ROOT/f'Tools/Automation/{kind}-Save889.py').open('x',encoding='utf-8') as stream:stream.write(text)
print('Prepared889Unity-only ordered lifetime correction;888full shared regression proof retained;actualTitleconstruction next.')
