"""Reverify completed945C player evidence after correcting an inapplicable marker. No process launch."""
from pathlib import Path
import hashlib,json,re,sys,traceback,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save945'/sys.argv[1];OUT.mkdir(exist_ok=False)
RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad945SaveC'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
try:
    old=read(RUN/'execution.json');failure=read(RUN/'failure.json');intent=read(RUN/'intent.json');log=(RUN/'Player.log').read_text(encoding='utf-8-sig')
    assert old['status']=='FAIL_VERIFIER' and old['ownedProcessRetired'] and not old['changedPins']
    assert 'AssertionError: CANONICAL_RESTORE834_COMMITTED oldOwnerRetired=True firstFrameReady=True guarded=True shippingLoad=False' in failure['raw']
    cmd=intent['command'];assert '--canonical-workshop-save-capture945' in cmd and '--registered-scene-safety' in cmd and '--canonical-diagnostic-quiet' in cmd
    assert not any(x.startswith(('--user-','--canonical-user-')) for x in cmd)
    for pin in intent['sources']+intent['protected']:assert sha(ROOT/pin['path'])==pin['sha256'],pin['path']
    build=read(ROOT/'Tools/Artifacts/Frontend576/CodexLoad945A/execution.json');assert build['status']=='PASS' and not build['violations']
    assert sha(Path(cmd[0]))==build['executableSha256']
    assert sha(Path(cmd[0]).parent/'KamidoriPort_Data/Managed/Assembly-CSharp.dll')==build['assemblySha256']
    markers=['CANONICAL_MANUAL836_TITLE_READY visible=True initializing=False inputHandedOff=True manualStartupBranch=True guarded=True',
        'CANONICAL_TITLE_LOAD873_PAGE page=3 row=2 slot=32 guarded=True',
        'CANONICAL_RESTORE834_VERIFIED savedMode=6 savedDay=0 receiptReady=True firstUnityFrameReady=True callerUnchanged=True guarded=True shippingLoad=False',
        'CANONICAL_RESTORE835_WINDOW boundAfterOldRetirement=True sameDevice=True guarded=True shippingLoad=False',
        'CANONICAL_SECOND932_FIRST_COMMITTED mode=6 firstSlot=32 guarded=True',
        'CANONICAL_SAVE945_COMPLETE ownerRetired=True soundRetired=True timingRetired=True guarded=True']
    for marker in markers:assert marker in log,marker
    m=re.search(r'CANONICAL_SAVE945_STAGED source=SAVE.BIN byte=13296 cutoff=(\d+) inputSlot=(\d+) slot=0 frames=(\d+) valueBytes=(\d+) hash=([0-9a-f]{64}) childExcluded=True nativeReader=True quarantinedCopy=True writerRefused=True completePacket=False stateFileWritten=False ordinaryUnityUpdate=True guarded=True',log);assert m
    cutoff,slot,frames,size=map(int,m.groups()[:4]);assert cutoff<slot and frames==cutoff+1 and size>0
    assert log.index('CANONICAL_RESTORE834_VERIFIED')<log.index('CANONICAL_RESTORE835_WINDOW')<log.index('CANONICAL_SECOND932_FIRST_COMMITTED')<log.index('CANONICAL_SAVE945_STAGED')<log.index('CANONICAL_SAVE945_COMPLETE')
    assert log.count('CANONICAL_RESTORE835_WINDOW boundAfterOldRetirement=True sameDevice=True guarded=True shippingLoad=False')==1
    metadata=(RUN/'Reference/save945-stage.txt').read_text(encoding='utf-8-sig')
    assert 'completePacket=False stateFileWritten=False writerRefused=True' in metadata and 'source=17736 parent=0 block=0 code=-1' in metadata
    assert not any((RUN/'Reference/EmptyListing945').iterdir())
    assert 'Exception:' not in log and 'Exception ' not in log
    pictures=sorted(p.relative_to(RUN).as_posix() for p in (RUN/'Reference').rglob('*') if p.is_file() and p.suffix.lower() in ('.png','.rgba','.bmp','.jpg'))
    assert pictures==['Reference/save945-first-workshop.rgba','Reference/title688.png']
    assert (RUN/pictures[0]).stat().st_size==1024*576*4
    result=dict(status='PASS_REVERIFIED_COMPLETED_ACTUAL_945C_PLAYER',run=RUN.relative_to(ROOT).as_posix(),assemblySha256=build['assemblySha256'],cutoff=cutoff,inputSlot=slot,frames=frames,valueBytes=size,valueHash=m[5],
        evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in [RUN/'execution.json',RUN/'failure.json',RUN/'Player.log',RUN/'Reference/save945-stage.txt',RUN/pictures[0]]],
        scope='Corrected offline verifier for actual completed exact945A Title/Workshop/System/Save19E player runC. Missing marker belonged to another driver;actual driver verifies old retirement before window binding and FirstCommitted. Original failing verifier retained. No new native/player execution,gameplay packet,writer/restart/2s/C3 acceptance.')
    (OUT/'execution.json').write_text(json.dumps(result,indent=2)+'\n',encoding='utf8');print(json.dumps({k:result[k] for k in ['status','cutoff','inputSlot','frames','valueBytes']}))
except BaseException:
    raw=traceback.format_exc();p=OUT/'failure.json';p.write_text(json.dumps(dict(status='FAIL_REVERIFICATION',raw=raw),indent=2)+'\n',encoding='utf8')
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='945 completed-player offline reverification',build='CodexLoad945A',subsystem='native-save-load',classification='Retained verifier failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw);raise SystemExit(1)
