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
cmd+=['--canonical-title-restore790-test','--canonical-shared-startup767-test','--canonical-title-restore836-startup-test','--canonical-original-workshop873','--canonical-restore-second-load932','--canonical-load-preparation-cost934','--registered-scene-safety']
assert '--canonical-diagnostic-quiet' in cmd and '-batchmode' not in cmd and '-nographics' not in cmd
assert not any(a.startswith(('--user-','--canonical-user-','--canonical-original-story')) for a in cmd)
for flag,value in (('-logFile',OUT/'Player.log'),('--canonical-field-report',OUT/'Reference'),('--canonical-frame-journal',OUT/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
pins=read(BUILD/'intent.json');sources=pins['sources'];protected=pins['protected'];assert all(sha(ROOT/x['path'])==x['sha256'] for x in sources+protected)
assert sha(Path(cmd[0]))==identity['executableSha256'] and sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
create('intent.json',dict(command=cmd,buildIdentity=identity,sources=sources,protected=protected,timeoutSeconds=600,
    scope='Actual guarded Title32/first replacement/current master0+alpha16/liveWorkshop SystemLoad05/whole current shared maps and nonaliased read history before replacement/invalid and duplicate candidate refusal/first graph retirement/normal Town day0-to1/total retirement. No general user admission/native/fullcorpus/newgame/restart/writer/2s/C3 acceptance.',
    capturePolicy='Only safe title688.png and second932/restore834.rgba (Town). Header-only generated-black STH owner; no scene selection, protected content, focus, global input or desktop capture.'))
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
process=None;start=time.monotonic();status='FAIL_TIMEOUT';cleanup=None;outcome=None;rawFailure=None
try:
    with (OUT/'stdout.log').open('wb') as stdout,(OUT/'stderr.log').open('wb') as stderr:
        process=subprocess.Popen(cmd,cwd=ROOT,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=stdout,stderr=stderr)
        create('owned-process.json',dict(pid=process.pid,command=cmd))
        while time.monotonic()-start<600:
            log=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else ''
            if 'CANONICAL_RESTORE834_COMPLETE newOwnerRetired=True soundRetired=True timingRetired=True guarded=True shippingLoad=False' in log:
                markers=[
                    'CANONICAL_MANUAL836_TITLE_READY visible=True initializing=False inputHandedOff=True manualStartupBranch=True guarded=True',
                    'CANONICAL_RESTORE834_VERIFIED savedMode=6 savedDay=0 receiptReady=True firstUnityFrameReady=True callerUnchanged=True guarded=True shippingLoad=False',
                    'CANONICAL_RESTORE834_COMMITTED oldOwnerRetired=True firstFrameReady=True guarded=True shippingLoad=False',
                    'CANONICAL_SECOND932_FIRST_COMMITTED mode=6 firstSlot=32 guarded=True',
                    'CANONICAL_SECOND932_CHANGED currentRestoredOwner=True master=0 alpha=16 sharedPage=3 nativeC6=True diagnosticAlpha=True diskWrite=False guarded=True',
                    'CANONICAL_SECOND932_COMMITTED previousRestoredOwnerRetired=True session=True sound=True timing=True invalidCandidateRejected=True duplicateRejected=True secondFirstFrameReady=True sameWindow=True guarded=True']
                for marker in markers:assert marker in log,marker
                verified=re.search(r'CANONICAL_SECOND932_VERIFIED firstSlot=32 secondSlot=5 master=0 alpha=16 sharedPage=0 sharedIntegers=(\d+) sharedStrings=(\d+) allSharedMatch=True independentHistory=True beforeReplacement=True currentCallerUnchanged=True guarded=True',log);assert verified
                assert int(verified[1])>0 and int(verified[2])>0
                assert log.count('CANONICAL_RESTORE835_WINDOW boundAfterOldRetirement=True sameDevice=True guarded=True shippingLoad=False')==2
                assert 'CANONICAL_RESTORE835_REJECT rejected=True oldOwnerUnchanged=True candidateOnlyIntervention=True guarded=True shippingLoad=False' in log
                assert 'CANONICAL_RESTORE835_DUPLICATE rejected=True activeOwnerUnchanged=True guarded=True shippingLoad=False' in log
                m=re.search(r'CANONICAL_RESTORE834_OUTCOME before=0 after=1 updates=(\d+) complete=(\d+) ordinal=(\d+) publications=(\d+) source=TOWN.BIN opcode=C8 byte=2988 sha256=([0-9a-f]{64}) milliseconds=([0-9.]+) ordinaryUnityUpdate=True guarded=True shippingLoad=False',log);assert m
                outcome=dict(zip(('updates','complete','ordinal','publications','sha256','milliseconds'),m.groups()))
                assert all(int(outcome[k])>0 for k in ('updates','complete','ordinal','publications'))
                outcome.update(firstSlot=32,secondSlot=5,master=0,alpha=16,sharedIntegers=int(verified[1]),sharedStrings=int(verified[2]))
                raw=OUT/'Reference/second932/restore834.rgba';assert raw.stat().st_size==1024*576*4 and sha(raw)==outcome['sha256']
                evidence=(OUT/'Reference/second932-before-replacement.txt').read_text()
                for required in ('beforeReplacement=True','allSharedMatch=True','independentHistory=True','currentCallerUnchanged=True','master=0','alpha=16'):assert required in evidence
                assert 'Exception:' not in log and 'Exception ' not in log
                assert log.index('CANONICAL_SECOND932_VERIFIED')<log.index('CANONICAL_SECOND932_COMMITTED')<log.index('CANONICAL_RESTORE834_OUTCOME')<log.index('CANONICAL_RESTORE834_COMPLETE')
                assert log.count('CANONICAL_LOAD934_STAGE mode=6 stage=factory-exit')==1 and log.count('CANONICAL_LOAD934_STAGE mode=3 stage=factory-exit')==1
                for stage,day in [('before',0),('after',1)]:
                    expected='CANONICAL_CAPTURE944 stage='+stage+' frames=2 day='+str(day)+' cutoff=1 cutoffCode=-1 currentCallsite=True writerRefused=True completePacket=False stateFileWritten=False guarded=True beforeReplacement='+('True' if stage=='before' else 'False')+' ordinaryUnityUpdate='+('True' if stage=='after' else 'False')
                    assert expected in log
                    path=(OUT/'Reference' if stage=='before' else OUT/'Reference/second932')/('native-frames944-'+stage+'.txt')
                    data=path.read_text(encoding='utf-8-sig')
                    assert 'day='+str(day)+'\n' in data and 'writerRefused=True' in data and 'stateFileWritten=False' in data
                    assert 'slot=0 parent=-1 source=0 block=8 code=13 returns=' in data
                    assert 'slot=1 parent=0 source=17734 block=0 code=-1 returns=' in data
                assert log.index('CANONICAL_CAPTURE944 stage=before')<log.index('CANONICAL_SECOND932_VERIFIED')
                assert log.index('CANONICAL_SECOND932_COMMITTED')<log.index('CANONICAL_CAPTURE944 stage=after')<log.index('CANONICAL_RESTORE834_OUTCOME')
                status='PASS_ACTUAL_SECOND_LOAD_NATIVE_FRAME_CAPTURE_AND_TOWN_GAMEPLAY';break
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
    if any(x not in ('Reference/title688.png','Reference/second932/restore834.rgba') for x in pictures):status='FAIL_CAPTURE_POLICY'
    create('execution.json',dict(status=status,seconds=time.monotonic()-start,outcome=outcome,cleanupError=cleanup,
        ownedProcessRetired=process is None or process.poll() is not None,changedPins=changed,frames=pictures,
        scope='Selected original32 then original05 via current restored Workshop SystemLoad UI. Full current shared maps/readhistory/currentmaster+alpha,verified candidate before second replacement,retirement/invalid/duplicate checks,Town0-to1/complete frame/all owners retired. No physicalinput/native/fullcorpus/restart/writes/2s/C3 acceptance.'))
    if not status.startswith('PASS'):
        rawFailure=rawFailure or ((OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else status)
        create('failure.json',dict(status=status,raw=rawFailure))
        h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='932actual second restoredWorkshop Load05/normalTown',build=identity['assemblySha256'],subsystem='native-save-load',classification='Retained second-load/ownership/input failure',normalized_signature=status,raw_signature=rawFailure,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
    print(json.dumps(dict(status=status,outcome=outcome,artifacts=OUT.relative_to(ROOT).as_posix())))
sys.exit(0 if status.startswith('PASS') else 1)
