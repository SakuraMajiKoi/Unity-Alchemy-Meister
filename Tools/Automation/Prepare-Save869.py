"""Retain868Unity compilation failure; pin a Unity-only API correction and unchanged core proof."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save869';OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
build=ROOT/'Tools/Artifacts/Frontend576/CodexLoad868A'
assert read(build/'execution.json')['status']=='FAIL_EDITOR'
log=(build/'build.log').read_text(encoding='utf-8-sig')
error="Assets\\Scripts\\Sys4CanonicalRestoreViewDriver834.cs(35,42): error CS0117: 'Application' does not contain a definition for 'GetCommandLineArgs'"
assert error in log
create('compiler-failure-A.json',dict(status='RETAINED_COMPILER_FAILURE',diagnostic=error,
    log=dict(path=(build/'build.log').relative_to(ROOT).as_posix(),sha256=sha(build/'build.log')),
    correction='Use System.Environment.GetCommandLineArgs, as existing canonical development host does. The driver is entirely under UNITY_5_3_OR_NEWER; headless does not compile this path. No868player was produced or offered.'))
driver='Ported Game/Assets/Scripts/Sys4CanonicalRestoreViewDriver834.cs'
before=(build/'Sources'/driver).read_bytes();after=(ROOT/driver).read_bytes()
assert before.startswith(b'#if UNITY_5_3_OR_NEWER')
assert after==before.replace(b'UnityEngine.Application.GetCommandLineArgs()',b'Environment.GetCommandLineArgs()')
pins=read(build/'intent.json')['sources'];changed=[p['path'] for p in pins if sha(ROOT/p['path'])!=p['sha256']]
assert changed==[driver],changed
core=read(ROOT/'Tools/Artifacts/Save868/VerifiedA/execution.json')
assert core['sourcePinsStable'] and len(core['stages'])==10 and all(x['exit']==0 for x in core['stages'])
create('test-intent-A.json',dict(status='FROZEN_UNITY_ONLY_API_CORRECTION',changed=changed,
    beforeDriverSha256=hashlib.sha256(before).hexdigest(),afterDriverSha256=sha(ROOT/driver),
    reusedHeadless=dict(path='Tools/Artifacts/Save868/VerifiedA/execution.json',sha256=sha(ROOT/'Tools/Artifacts/Save868/VerifiedA/execution.json')),
    rationale='All affected core code and test identities unchanged from ten-stage868pass; sole delta is Unity-conditional command-line API spelling. Reuse scoped868headless instead of repeating unchanged expensive reconstruction. Build fresh869Unity once; test that exact binary in guarded Field pixels/Field normal/Map/Town profiles. No stale868player or failure retry.',
    limits='Physical minimap retest/fullgraph/native/wholecorpus/persistence/writers/2s/C3 remain separate. No protected/global-input/desktop/original-write permission expanded.'))
create('lookup-failures-A.json',dict(failures=[
    'Sys4CanonicalColdData.cs guessed and missing; actual class was discovered with rg.',
    'Sys4NativeOverlay.cs guessed and missing during optional read; no state change.',
    'NativeAdvResetTests.cs guessed and missing; actual oracle discovered in NativeJoinedRawBinding.cs.',
    'Tools/Automation/Publish-Field862.py guessed and missing; rg discovered Publish-Field862Exchange.py.'
],correction='All occurrences retained. Discover exact paths with rg before reading; do not repeat nonexistent path reads. No original/process/content mutation.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,test,signature in [('compiler-failure-A.json','868Unity diagnostic flag compile',error),('lookup-failures-A.json','863–869 filename discovery','Guessed source/test/exchange paths absent')]:
    p=OUT/name;h['record_failure'](ROOT,dict(test=test,build='CodexLoad868A',subsystem='workflow' if name.startswith('lookup') else 'native-save-load',classification='Retained compiler failure' if name.startswith('compiler') else 'Retained discovery failures',normalized_signature=signature,raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Retained868compile failure;869sole Unity-only API correction pinned;ten-stage868core proof reused.')
