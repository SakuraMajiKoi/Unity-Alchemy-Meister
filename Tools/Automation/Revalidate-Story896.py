"""Revalidate the exact retained896player after correcting scratch-capture oracle."""
from pathlib import Path
import hashlib,json,re
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save896/VerifierCorrectionA'
run=ROOT/'Tools/Artifacts/Frontend576/CodexLoad896StoryContinuationA';build=ROOT/'Tools/Artifacts/Frontend576/CodexLoad896A'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
old=read(run/'execution.json');assert old['status']=='FAIL_ASSERTION' and old['ownedProcessRetired'] and not old['changedPins'] and old['cleanupError'] is None
failure=read(run/'failure.json');assert 'assert int(continuation[1])>0 and int(continuation[2])>=3' in failure['raw']
identity=read(build/'execution.json');assert identity['status']=='PASS' and identity['outputsVerified'] and identity['buildMarkerVerified'] and not identity['violations']
intent=read(run/'intent.json');pins=read(build/'intent.json');assert intent['buildIdentity']==identity
assert all(sha(ROOT/x['path'])==x['sha256'] for x in pins['sources']+pins['protected'])
assert sha(build/'Build/KamidoriPort.exe')==identity['executableSha256'] and sha(build/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
log=(run/'Player.log').read_text(encoding='utf-8-sig')
assert 'CANONICAL_MANUAL836_TITLE_READY visible=True initializing=False inputHandedOff=True manualStartupBranch=True guarded=True' in log
construction=re.search(r'CANONICAL_STORY888_CONSTRUCTION status=PASS slot=66 mode=1 days=0 resourceSlot=4 resource=68 packedKey=0 callback=(\d+) sourceInstructions=(\d+) markers=2 callers=1 nextOpcode=71 nextByte=84728 regions=11 tracking=1 alpha=(\d+) ordinaryFrames=0 actualTitleCaller=True callerUnchanged=True guarded=True sceneCapture=False adoption=False shippingLoad=False',log);assert construction
continuation=re.search(r'CANONICAL_STORY896_CONTINUATION status=PASS firstOpcode=6E firstByte=84808 before=0 after=1 outcome=authored-choice-wait source=BUNKI.BIN opcode=C8 byte=3272 complete=(\d+) captures=(\d+) guarded=True blackEvidence=True sceneReadback=False adoption=False shippingLoad=False',log);assert continuation
assert int(continuation[1])>0 and int(continuation[2])>=2
assert 'CANONICAL_STORY888_SESSION_RETIRED session=True sound=True timing=True indexedOwner=True callerUnchanged=True guarded=True sceneCapture=False adoption=False shippingLoad=False' in log
assert 'CANONICAL_STORY896_OWNER_RETIRED frameOwner=True session=True sound=True timing=True callerUnchanged=True guarded=True adoption=False shippingLoad=False' in log
assert 'callerUnchanged=True privateOwnersRetired=True guarded=True shippingLoad=False' in log
assert re.search(r'CANONICAL_TITLE_LOAD736_BOUNDARY opcode=1A1 byte=2D28 slot=66 ',log)
terminal='Development SAVE listing guard failed closed before authored effects: opcode 0x1A1 at 0x2D28';assert terminal in log
assert 'CANONICAL_RESTORE834_COMMITTED' not in log and 'CANONICAL_RESTORE828_FRAME' not in log
assert old['frames']==['Reference/title688.png']
assert all(p.relative_to(run).as_posix()=='Reference/title688.png' for p in (run/'Reference').rglob('*') if p.is_file() and p.suffix.lower() in ('.png','.rgba','.bmp','.jpg'))
assert re.search(r'CANONICAL_STORY896_COST phase=first milliseconds=([0-9.]+) source=',log)
assert re.search(r'CANONICAL_STORY896_COST phase=action milliseconds=([0-9.]+) source=',log)
result=dict(status='PASS_EXACT_RETAINED_PLAYER_CORRECTED_CAPTURE_ORACLE',runtimeRun=run.relative_to(ROOT).as_posix(),buildIdentity=identity,ordinaryAcknowledgements=1,outcome='authored-choice-wait',completeActionFrames=int(continuation[1]),captures=int(continuation[2]),privateOwnersRetired=True,callerUnchanged=True,sourcePinsStable=True,
    evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in [run/'execution.json',run/'failure.json',run/'intent.json',run/'Player.log',build/'execution.json',OUT/'Test-TitleStory896.before.py',ROOT/'Tools/Automation/Test-TitleStory896.py']],
    scope='Offline revalidation of exact already executed896UnityTitle/66/private firstPresent/one native dialogue acknowledgement/choice wait and ordered retirement. Original runner failure retained;no repeated execution or new build. No normalUnityUpdate/activeTitleadoption/user/native/persistence/writing/2s/C3 acceptance.')
with (OUT/'execution.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2)
print(json.dumps({k:result[k] for k in ('status','ordinaryAcknowledgements','outcome','completeActionFrames','captures')}))
