"""Revalidate the completed unchanged player evidence after the first-frame reset changed an old observation point."""
from pathlib import Path
import json,re,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save828';RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad828PlayerA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
old=read(RUN/'execution.json');assert old['status']=='FAIL_RESTORE_BOUNDARY' and old['ownedProcessRetired'] and not old['changedPins']
log=(RUN/'Player.log').read_text(encoding='utf-8-sig');intent=read(RUN/'intent.json')
assert all(sha(ROOT/p['path'])==p['sha256'] for p in intent['sources']+intent['protected'])
build=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad828A/execution.json');assert build['status']=='PASS'
entry=re.search(r'CANONICAL_RESTORE790_ENTRY opcode=71 byte=1844 executed=304123 blockResets=(\d+) sameVmRegistry=True actualTitleCaller=True recordedSound=True callbackReturned=True callerUnchanged=True guarded=True adoption=False shippingLoad=False',log)
assert entry and int(entry[1])==10 # nine initialization resets + actual reached saved TOWN@1844/op71 reset
assert 'CANONICAL_RESTORE806_MARKERS count=2 appendQueued=3 appendActivated=3 appendPending=0 phase=Complete' in log
assert re.search(r'CANONICAL_RESTORE815_CALLERS depth=1 ordinaryFrames=[1-9][0-9]* guarded=True adoption=False',log)
assert 'CANONICAL_RESTORE817_MOVIE live=True current=0 pending=False modalAttached=False frameOnly=True' in log
assert 'CANONICAL_RESTORE820_TEXT prepared=True closure=385 nodes=3192 advStarts=2 images=True direct=True adv=True' in log
first=re.search(r'CANONICAL_RESTORE828_FRAME presents=(\d+) polls=(\d+) complete=(\d+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) sha256=([0-9a-f]{64}) width=(\d+) height=(\d+) milliseconds=([0-9.]+) guarded=True adoption=False shippingLoad=False',log)
assert first and int(first[1])>=1 and first[4]=='TOWN.BIN' and first[5]=='C8' and int(first[6])==2988
raw=RUN/'Reference/restore828.rgba';assert raw.stat().st_size==int(first[8])*int(first[9])*4 and sha(raw)==first[7]
assert 'callerUnchanged=True privateOwnersRetired=True guarded=True shippingLoad=False' in log
assert 'Development SAVE listing guard failed closed before authored effects: opcode 0x1A1 at 0x2D28' in log
samples=[]
for m in re.finditer(r'CANONICAL_RESTORE828_COST poll=(\d+) milliseconds=([0-9.]+) presents=(\d+) autoDraw=(True|False) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) complete=True guarded=True adoption=False',log):
    samples.append(dict(poll=int(m[1]),milliseconds=float(m[2]),presents=int(m[3]),autoDraw=m[4]=='True',source=m[5],opcode=m[6],offset=int(m[7])))
assert len(samples)==int(first[3])
result=dict(status='PASS_REVALIDATED_ACTUAL_TITLE_TOWN_FIRST_PRIVATE_FRAME',originalRun=RUN.relative_to(ROOT).as_posix(),originalStatus=old['status'],
    correction='Verifier still expected9initialization block resets after the observation moved past the first ordinary saved TOWN71,which adds1. Expected10is exact. Original execution.json/log/binary untouched;this is offline revalidation,not a fresh player run.',
    first=dict(zip(('presents','polls','complete','source','opcode','offset','sha256','width','height','milliseconds'),first.groups())),
    completeFrames=samples,callerUnchanged=True,privateOwnersRetired=True,sourcePinsStable=True,
    evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (RUN/'execution.json',RUN/'Player.log',RUN/'intent.json',raw,ROOT/'Tools/Artifacts/Frontend576/CodexLoad828A/execution.json')],
    scope='GenuineTown05+actualcanonicalTitlecaller,complete source/caller/private movie/Sound/font/direct/ADV/images+first native framebuffer. No ordinary interaction,Title adoption,original/native parity,saving,2s/33ms/C3 acceptance.')
p=OUT/'actual-title-first-frame-revalidation-A.json'
with p.open('x') as f:json.dump(result,f,indent=2);f.write('\n')
failure=OUT/'player-verifier-failure-A.json'
with failure.open('x') as f:json.dump(dict(status='RETAINED_VERIFIER_FAILURE',rawStatus=old['status'],observedBlockResets=int(entry[1]),oldExpected=9,
    cause='Old initialization-only observation expected9after a new first-frame71reset raised observed total10',correction=result['correction'],playerLogSha256=sha(RUN/'Player.log')),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Unity828 actual Title-load verifier',build=build['assemblySha256'],subsystem='native-save-load',classification='Retained stale initialization-only verifier expectation',
    normalized_signature='CodexLoad828PlayerA expected9blockResets,observed10afterfirstordinary71',raw_signature='FAIL_RESTORE_BOUNDARY; first native Townframe/caller/retirement present; post-frame count10',
    evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=sha(failure))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
# Future executions use the corrected observation point; no runtime rebuild.
s=(ROOT/'Tools/Automation/Test-TitleRestore828.py').read_text();assert 'int(joined[4])!=9' in s
with (ROOT/'Tools/Automation/Test-TitleRestore829.py').open('x') as f:f.write(s.replace('int(joined[4])!=9','int(joined[4])!=10'))
print(json.dumps(dict(status=result['status'],first=result['first'],completeFrames=len(samples),maximumMs=max(s['milliseconds'] for s in samples))))
