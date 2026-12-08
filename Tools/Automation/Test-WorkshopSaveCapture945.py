"""Exact guarded binary: actual two-load route with native frame subset capture before/after Town1Day; no writer."""
from pathlib import Path
import hashlib,json,re,runpy,subprocess,sys,time,traceback
ROOT=Path(__file__).resolve().parents[2];build,name=sys.argv[1:]
assert all(re.fullmatch('[A-Za-z0-9_-]+',x) for x in (build,name))
OUT=ROOT/'Tools/Artifacts/Frontend576'/name;OUT.mkdir(exist_ok=False);BUILD=ROOT/'Tools/Artifacts/Frontend576'/build
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,data):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
identity=read(BUILD/'execution.json');assert identity['status']=='PASS' and not identity['violations']
cmd=list(read(ROOT/'Tools/Artifacts/Frontend576/CodexTitle688PlayerTitleC/intent.json')['command']);cmd[0]=str(BUILD/'Build/KamidoriPort.exe')
cmd+=['--canonical-title-restore790-test','--canonical-shared-startup767-test','--canonical-title-restore836-startup-test','--canonical-original-workshop873','--canonical-restore-second-load932','--canonical-load-preparation-cost934','--registered-scene-safety','--canonical-workshop-save-capture945']
assert '--canonical-diagnostic-quiet' in cmd and '-batchmode' not in cmd and '-nographics' not in cmd
assert not any(a.startswith(('--user-','--canonical-user-','--canonical-original-story')) for a in cmd)
for flag,value in (('-logFile',OUT/'Player.log'),('--canonical-field-report',OUT/'Reference'),('--canonical-frame-journal',OUT/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
pins=read(BUILD/'intent.json');sources=pins['sources'];protected=pins['protected'];assert all(sha(ROOT/x['path'])==x['sha256'] for x in sources+protected)
assert sha(Path(cmd[0]))==identity['executableSha256'] and sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
create('intent.json',dict(command=cmd,buildIdentity=identity,sources=sources,protected=protected,timeoutSeconds=600,
    scope='Actual guarded Title32 then ordinary Workshop/System/Save/emptyrow0/confirmation/authored19E. Snapshot subset after execution/pin unwind,child exclusion,independent reader,complete packet/writer refusal and retirement. Quarantined black thumbnail substitution, no native32 parity or gameplay persistence acceptance.',
    capturePolicy='Only safe title688.png and save945-first-workshop.rgba. No framebuffer thumbnail copy, protected entry, focus, global input or desktop capture.'))
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
process=None;start=time.monotonic();status='FAIL_TIMEOUT';cleanup=None;outcome=None;rawFailure=None
try:
    with (OUT/'stdout.log').open('wb') as stdout,(OUT/'stderr.log').open('wb') as stderr:
        process=subprocess.Popen(cmd,cwd=ROOT,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=stdout,stderr=stderr)
        create('owned-process.json',dict(pid=process.pid,command=cmd))
        while time.monotonic()-start<600:
            log=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else ''
            if 'CANONICAL_FIELD_DEVELOPMENT_PREPARED' in log and not (OUT/'Reference/EmptyListing945').exists():
                (OUT/'Reference/EmptyListing945').mkdir(exist_ok=False)
            if 'CANONICAL_SAVE945_COMPLETE ownerRetired=True soundRetired=True timingRetired=True guarded=True' in log:
                for marker in [
                    'CANONICAL_MANUAL836_TITLE_READY visible=True initializing=False inputHandedOff=True manualStartupBranch=True guarded=True',
                    'CANONICAL_RESTORE834_VERIFIED savedMode=6 savedDay=0 receiptReady=True firstUnityFrameReady=True callerUnchanged=True guarded=True shippingLoad=False',
                    'CANONICAL_SECOND932_FIRST_COMMITTED mode=6 firstSlot=32 guarded=True']:
                    assert marker in log,marker
                m=re.search(r'CANONICAL_SAVE945_STAGED source=SAVE.BIN byte=13296 cutoff=(\d+) inputSlot=(\d+) slot=0 frames=(\d+) valueBytes=(\d+) hash=([0-9a-f]{64}) childExcluded=True nativeReader=True quarantinedCopy=True writerRefused=True completePacket=False stateFileWritten=False ordinaryUnityUpdate=True guarded=True',log);assert m
                cutoff,slot,frames,size=map(int,m.groups()[:4]);assert cutoff<slot and frames==cutoff+1 and size>0
                outcome=dict(cutoff=cutoff,inputSlot=slot,frames=frames,valueBytes=size,valueHash=m[5])
                assert (OUT/'Reference/save945-first-workshop.rgba').stat().st_size==1024*576*4
                metadata=(OUT/'Reference/save945-stage.txt').read_text(encoding='utf-8-sig')
                assert 'completePacket=False stateFileWritten=False writerRefused=True' in metadata and 'source=17736 parent=0 block=0 code=-1' in metadata
                assert 'Exception:' not in log and 'Exception ' not in log
                assert log.index('CANONICAL_SECOND932_FIRST_COMMITTED')<log.index('CANONICAL_SAVE945_STAGED')<log.index('CANONICAL_SAVE945_COMPLETE')
                assert log.count('CANONICAL_RESTORE835_WINDOW boundAfterOldRetirement=True sameDevice=True guarded=True shippingLoad=False')==1
                assert not (OUT/'Reference/EmptyListing945').exists() or not any((OUT/'Reference/EmptyListing945').iterdir())
                status='PASS_ACTUAL_TITLE_WORKSHOP_SAVE19E_CAPTURE_AND_RETIREMENT';break
            if 'Exception:' in log or 'Exception ' in log:status='FAIL_EXCEPTION';rawFailure=log;break
            if process.poll() is not None:status='FAIL_EXIT';rawFailure=log;break
            time.sleep(.25)
except BaseException:rawFailure=traceback.format_exc();status='FAIL_VERIFIER'
finally:
    if process is not None and process.poll() is None:
        try:
            p=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(process.pid),'/T','/F'],capture_output=True,timeout=20)
            (OUT/'owned-cleanup.log').write_bytes(p.stdout+p.stderr);process.wait(timeout=20)
        except BaseException as e:cleanup=repr(e);status='FAIL_CLEANUP'
    changed=[x['path'] for x in sources+protected if not (ROOT/x['path']).is_file() or sha(ROOT/x['path'])!=x['sha256']]
    if changed:status='FAIL_PIN_CHANGED'
    pictures=[x.relative_to(OUT).as_posix() for x in (OUT/'Reference').rglob('*') if x.is_file() and x.suffix.lower() in ('.png','.rgba','.bmp','.jpg')]
    if any(x not in ('Reference/title688.png','Reference/save945-first-workshop.rgba') for x in pictures):status='FAIL_CAPTURE_POLICY'
    create('execution.json',dict(status=status,seconds=time.monotonic()-start,outcome=outcome,cleanupError=cleanup,
        ownedProcessRetired=process is None or process.poll() is not None,changedPins=changed,frames=pictures,
        scope='Selected original32 actualTitle adoption and normalUnity Workshop/System/Save19E cutoff capture,independent value/native frame reading,child exclusion,complete-packet refusal and retirement. No gameplay save/restart/physical/fullcorpus/native/2s/C3 acceptance.'))
    if not status.startswith('PASS'):
        rawFailure=rawFailure or ((OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else status)
        create('failure.json',dict(status=status,raw=rawFailure))
        h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='945actual Workshop Save19E current cutoff capture',build=identity['assemblySha256'],subsystem='native-save-load',classification='Retained second-load/ownership/input failure',normalized_signature=status,raw_signature=rawFailure,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
    print(json.dumps(dict(status=status,outcome=outcome,artifacts=OUT.relative_to(ROOT).as_posix())))
sys.exit(0 if status.startswith('PASS') else 1)
