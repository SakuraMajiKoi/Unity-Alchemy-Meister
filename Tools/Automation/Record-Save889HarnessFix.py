"""Retain the prelaunch harness failure and a read-only search error."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2]
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'))
r=h['load'](ROOT,'Doc/WorkflowFailures.json')
records=[('Tools/Artifacts/Frontend576/CodexLoad889StoryConstructionA/failure.json',dict(
    test='889actualTitle story construction prelaunch',subsystem='test-harness',classification='Prelaunch assertion;no process started',
    normalized_signature='Title688command template lacks required batchmode',
    raw_signature="Test-TitleStory888.py line13: assert '-batchmode' in cmd and '-nographics' not in cmd and '--user-room-presentation700' not in cmd\nAssertionError",
    cause='The reused688command has windowed render flags but no batchmode. The new story hook explicitly requires batchmode. Assertion prevented process launch.',
    correction='Append batchmode explicitly;retain exact already-built889player and use fresh run artifact. No native/runtime source change.')),
 ('Tools/Artifacts/Save889/search-error-A.json',dict(test='889voice-owner path discovery',subsystem='workflow',classification='Read-only search path error',
    normalized_signature='PowerShell rg literal wildcard filename rejected',raw_signature='rg: Ported Game/Assets/Scripts/Sys4Vm.VoiceTextPlayback*: IO error: filename, directory name, or volume label syntax incorrect (os error123)',
    cause='A wildcard was passed as a literal rg path instead of directory plus -g.',correction='rg --files located Sys4VoiceTextPlaybackState.cs. Use existing directory with -g;no runtime/file mutation from failed search.'))]
for name,data in records:
    p=ROOT/name
    with p.open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
    item={k:data[k] for k in ('test','subsystem','classification','normalized_signature','raw_signature')}
    item.update(build='exactUnity889;no player launched',evidence=dict(path=name,sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
    h['record_failure'](ROOT,item,r)
h['save'](ROOT,'Doc/WorkflowFailures.json',r)
print('Retained prelaunch harness/search failures;exact889binary unchanged.')
