"""Correct889 batchmode/window incompatibility; do not retry unchanged player."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save890';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
failure=ROOT/'Tools/Artifacts/Frontend576/CodexLoad889StoryConstructionB/execution.json'
assert json.loads(failure.read_text())['status']=='FAIL_EXCEPTION'
create('test-intent-A.json',dict(cause='889batchmode player has no process-owned client HWND. Existing canonical native Sound/window path requires one, so setup fails closed before Title.',
    evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=sha(failure)),
    correction='Require diagnostic-quiet and hidden normal rendered process, matching the verified875Window/Sound startup; explicitly refuse batchmode/nographics/user/adoption profiles. Existing STARTF_USESHOWWINDOW/SW_HIDE and owned-window quiet handling remain unchanged. No focus/global input/desktop capture.',
    changed=['Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs','Tools/Automation/Test-TitleStory888.py'],
    reused=['Tools/Artifacts/Save888/VerifiedA/execution.json','Tools/Artifacts/Save889/VerifiedA/execution.json'],
    scope='ActualTitle66private construction and orderedretirement only;no restored frame/adoption/writer/gameplay/2s/native/C3 acceptance. New890binary required,889is not rerun.'))
search=OUT/'search-error-A.json'
with search.open('x',encoding='utf-8') as f:json.dump(dict(raw='rg: Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment*: IO error: filename,directory name,or volume label syntax incorrect (os error123)',cause='Repeated literal wildcard path in read-only source search.',correction='Directory plus -g used in succeeding command;no file/process mutation.'),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='890owned-window source discovery',build='source only',subsystem='workflow',classification='Read-only path error',normalized_signature='PowerShell rg literal wildcard filename rejected',raw_signature=search.read_text(),evidence=dict(path=search.relative_to(ROOT).as_posix(),sha256=sha(search))),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
for kind in ('Build','Verify'):
    body=(ROOT/f'Tools/Automation/{kind}-Save889.py').read_text(encoding='utf-8').replace('Save889','Save890').replace('BUILT889','BUILT890').replace('Freeze889','Freeze890').replace('Verify889','Verify890').replace('frozen889','frozen890').replace('889 changes only guarded Unity helper lifetime','890 corrects only guarded Unity startup HWND profile').replace('889Unity-only lifetime correction','890Unity-only HWND profile correction')
    with (ROOT/f'Tools/Automation/{kind}-Save890.py').open('x',encoding='utf-8') as f:f.write(body)
print('Prepared890hidden rendered native-window profile;889failure preserved;no ordinary storyframe grant.')
