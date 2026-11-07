"""Verify frozen proof identities and retain failures before scoped integration closure."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save768';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
head=OUT/'HeadlessB';i=read(head/'intent.json');e=read(head/'execution.json');assert e['status']=='PASS_SCOPED_SHARED_STARTUP' and all(x['exit']==0 for x in e['stages'])
for pin in i['sources']+i['fixtures']:assert sha(ROOT/pin['path'])==pin['sha256']
assert sha(head/'Build/CombatBoundaryProbe.dll')==e['assemblySha256']
checks=0;results=[]
for directory,name in [('sharedText768','sharedText768.json'),('workshop677','result.json'),('startup767','shared767.json'),('shared762','shared762.json'),('boundary737','boundary737.json'),('preparation733','load-preparation733.json'),('owners764','owners764.json'),('guard','canonical-guard-lifetime567.json')]:
    p=head/directory/name;d=read(p);assert d['status'].startswith('PASS');checks+=d['checks'];results.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),checks=d['checks']))
assert checks==873317
build=ROOT/'Tools/Artifacts/Frontend576/CodexLoad768A';b=read(build/'execution.json');assert b['status']=='PASS' and b['buildMarkerVerified'] and b['outputsVerified'] and not b['violations']
run=ROOT/'Tools/Artifacts/Frontend576/CodexLoad768PlayerA';p=read(run/'execution.json');assert p['status']=='PASS_OBSERVED_BINDING_PRIVATE_PREFIX' and p['ownedProcessRetired'] and not p['changedPins'] and not p['frames']
log=(run/'Player.log').read_text(encoding='utf-8-sig');markers=[r for r in log.splitlines() if r.startswith(('CANONICAL_SHARED_','CANONICAL_TITLE_LOAD762_SHARED','CANONICAL_TITLE_LOAD764_OWNERS','CANONICAL_TITLE_LOAD737_PRIVATE','CANONICAL_TITLE_LOAD738_PRIVATE_TOTAL','CANONICAL_FIELD_DEVELOPMENT_PREPARED'))]
assert any(r.startswith('CANONICAL_SHARED_TEXT768 inputs=460 added=') for r in markers)
raw=log[log.index('InvalidOperationException:'):];assert 'Development SAVE listing guard failed closed before authored effects: opcode 0x1A1 at 0x2D28' in raw
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
events=[('wrong-isolation-spec-path','Get-Content Doc/Game Systems/ToolingIsolation/TrustedGhidra/IsolationContract.md -ErrorAction SilentlyContinue returned failure/nonzero; no content emitted. The existing contract is at ToolingIsolation/IsolationContract.md. No retry/native operation.','Guessed isolation contract path','workflow',None),('inline-marker-inspection','Inline Python marker inspection failed before reading the log with SyntaxError: unmatched closing parenthesis. Replaced by this file-based reviewer; no player rerun.','Inline Python unmatched parenthesis','workflow',None),('expected-full-load-refusal',raw,'768B7@228 and outer1A1@2D28 remain refused; no full load/adoption acceptance','native-save-load','CodexLoad768A')]
for key,rawText,signature,subsystem,buildName in events:
    name=key+'.json';create(name,dict(raw=rawText));q=OUT/name
    h['record_failure'](ROOT,dict(test='Save768 '+key,build=buildName,subsystem=subsystem,classification='Retained unfulfilled full-load acceptance;expected guarded test outcome' if buildName else 'Retained tooling failure',normalized_signature=signature,raw_signature=rawText,evidence=dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
frames=read(OUT/'CodexLoad768PlayerA-slow-frames.json');assert frames['rows']==1461 and frames['truncatedRows']==0 and frames['above33']==3
create('component-review-A.json',dict(status='PASS_SCOPED_SHARED_TEXT_INTEGRATION',checks=checks,results=results,headlessAssemblySha256=e['assemblySha256'],unityAssemblySha256=b['assemblySha256'],markers=markers,frameLedger='FB-097',frameScope=frames,acceptance='X11preparedshared-labelvocabulary/glyph-ownerintegration only. Fourauthentic sets/effectiveS4IC/rawbytes/owner/thread/budget/private-use tests, existingWorkshoptextplanning;actualguardedSAVEtext-pathnowreachesprivatecallbackprefix/refusal. Existingglyph/font/nativefull204semantics andfirstrestoredgameplayframe remainX06/X09/V10;no new pixelgolden or nativefullfont acceptance.',limits='M09fullcaller/lifecycle/sourcefallback/catalog/RT/config/backup/audio/clock/input/AE/outcome/adoption/writes/gameplay/2s/33ms remain. No fullgraphclosure.'))
for marker in markers:print(marker)
print(raw)
print('PASS873317componentchecks/exactguardedUnity/shared-textintegration;full-loadguardretained.')
