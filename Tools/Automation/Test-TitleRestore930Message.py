"""Exact guarded Title66→verifiedreplacement→normalUnity dialogue→choice→retirement."""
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
cmd+=['--canonical-title-restore790-test','--canonical-shared-startup767-test','--canonical-title-restore836-startup-test','--canonical-original-story897','--canonical-restore-message-preference930','--registered-scene-safety']
assert '--canonical-diagnostic-quiet' in cmd and '-batchmode' not in cmd and '-nographics' not in cmd and '--canonical-user-room-presentation700' not in cmd and '--user-room-presentation700' not in cmd and '--user-original-story-presentation899' not in cmd
for flag,value in (('-logFile',OUT/'Player.log'),('--canonical-field-report',OUT/'Reference'),('--canonical-frame-journal',OUT/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
pins=read(BUILD/'intent.json');sources=pins['sources'];protected=pins['protected'];assert all(sha(ROOT/x['path'])==x['sha256'] for x in sources+protected)
assert sha(Path(cmd[0]))==identity['executableSha256'] and sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
create('intent.json',dict(command=cmd,buildIdentity=identity,sources=sources,protected=protected,timeoutSeconds=600,scope='ActualguardedTitle66/independentraw mode-day/firstframe/livepre-readbackblackpublisher/receiptbeforereplacement/oldretirement/samedevicewindowbind/normalUnityUpdate/nativeoneack/choice/totalretirement. No normaluserpixels/voices/native/allcorpus/repeatedLoad/persistence/writers/2s/C3acceptance.',capturePolicy='Only existing safeTitle688PNG may be written. Allstoryframepublication and witness use immutableblackbefore realreadback;only blackhash/metadata,no rawscene/frame/imagefiles. No protectedtext/CG/voice/focus/globalinput/desktopcapture.'))
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
process=None;start=time.monotonic();status='FAIL_TIMEOUT';cleanup=None;outcome=None;rawFailure=None
try:
    with (OUT/'stdout.log').open('wb') as stdout,(OUT/'stderr.log').open('wb') as stderr:
        process=subprocess.Popen(cmd,cwd=ROOT,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=stdout,stderr=stderr);create('owned-process.json',dict(pid=process.pid,command=cmd))
        while time.monotonic()-start<600:
            log=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else ''
            if 'CANONICAL_RESTORE834_COMPLETE newOwnerRetired=True soundRetired=True timingRetired=True guarded=True shippingLoad=False' in log:
                for marker in ['CANONICAL_MANUAL836_TITLE_READY visible=True initializing=False inputHandedOff=True manualStartupBranch=True guarded=True',
                    'CANONICAL_RESTORE834_VERIFIED savedMode=1 savedDay=0 receiptReady=True firstUnityFrameReady=True callerUnchanged=True guarded=True shippingLoad=False',
                    'CANONICAL_RESTORE834_COMMITTED oldOwnerRetired=True firstFrameReady=True guarded=True shippingLoad=False',
                    'CANONICAL_RESTORE835_WINDOW boundAfterOldRetirement=True sameDevice=True guarded=True shippingLoad=False',
                    'CANONICAL_RESTORE835_REJECT rejected=True oldOwnerUnchanged=True candidateOnlyIntervention=True guarded=True shippingLoad=False',
                    'CANONICAL_RESTORE835_DUPLICATE rejected=True activeOwnerUnchanged=True guarded=True shippingLoad=False']:
                    assert marker in log,marker
                action=re.search(r'CANONICAL_RESTORE897_STORY_ACTION savedMode=1 before=0 after=1 outcome=authored-choice-wait captures=(\d+) ordinaryInput=True livePublisherGuarded=True sceneReadback=False guarded=True shippingLoad=False',log);assert action
                assert 'CANONICAL_MESSAGE930_CHANGED before=8 changed=16 sameLiveTitleOwner=True diagnosticPreference=True configMouseInput=False diskWrite=False guarded=True' in log
                alpha=re.search(r'CANONICAL_MESSAGE930_RESTORED expected=16 actual=16 known=True getterReads=(\d+) setterWrites=(\d+) beforeReplacement=True guarded=True',log);assert alpha and int(alpha[1])>0
                message=(OUT/'Reference/restore930-message-result.txt').read_text();assert 'pass=True' in message and 'beforeReplacement=True' in message and 'configMouseInput=False' in message
                m=re.search(r'CANONICAL_RESTORE834_OUTCOME before=0 after=0 updates=(\d+) complete=(\d+) ordinal=(\d+) publications=(\d+) source=BUNKI.BIN opcode=C8 byte=3272 sha256=([0-9a-f]{64}) milliseconds=([0-9.]+) ordinaryUnityUpdate=True guarded=True shippingLoad=False',log);assert m
                outcome=dict(zip(('updates','complete','ordinal','publications','sha256','milliseconds'),m.groups()));outcome['captures']=int(action[1]);outcome['alpha']=16;outcome['getterReads']=int(alpha[1]);outcome['setterWrites']=int(alpha[2])
                assert all(int(outcome[k])>0 for k in ('updates','complete','ordinal','publications')) and outcome['captures']>=2
                assert outcome['sha256']==hashlib.sha256(bytes([0,0,0,255])*1024*576).hexdigest(),'Expected generated black witness,not sourcepixels'
                assert 'Exception:' not in log and 'Exception ' not in log
                assert log.index('CANONICAL_RESTORE834_VERIFIED')<log.index('CANONICAL_RESTORE834_COMMITTED')<log.index('CANONICAL_RESTORE897_STORY_ACTION')<log.index('CANONICAL_RESTORE834_COMPLETE')
                status='PASS_ACTUAL_GUARDED_STORY_REPLACEMENT_AND_UNITY_GAMEPLAY';break
            if 'Exception:' in log or 'Exception ' in log:status='FAIL_EXCEPTION';rawFailure=log;break
            if process.poll() is not None:status='FAIL_EXIT';rawFailure=log;break
            time.sleep(.25)
except BaseException:rawFailure=traceback.format_exc();status='FAIL_VERIFIER'
finally:
    if process is not None and process.poll() is None:
        try:
            p=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(process.pid),'/T','/F'],capture_output=True,timeout=20);(OUT/'owned-cleanup.log').write_bytes(p.stdout+p.stderr);process.wait(timeout=20)
        except BaseException as e:cleanup=repr(e);status='FAIL_CLEANUP'
    changed=[x['path'] for x in sources+protected if not (ROOT/x['path']).is_file() or sha(ROOT/x['path'])!=x['sha256']]
    if changed:status='FAIL_PIN_CHANGED'
    pictures=[x.relative_to(OUT).as_posix() for x in (OUT/'Reference').rglob('*') if x.is_file() and x.suffix.lower() in ('.png','.rgba','.bmp','.jpg')]
    if any(x!='Reference/title688.png' for x in pictures):status='FAIL_CAPTURE_POLICY'
    create('execution.json',dict(status=status,seconds=time.monotonic()-start,outcome=outcome,cleanupError=cleanup,ownedProcessRetired=process is None or process.poll() is not None,changedPins=changed,frames=pictures,scope='ExactguardedTitle66/verifiedcandidate-before-replacement/normalUnityGameSession/input/one dialogueack/choice/liveblackpublication/allownerretirement. No normaluser/nativescene/audio/timing/allcorpus/repeatedLoad/persistence/writers/2s/C3acceptance.'))
    if not status.startswith('PASS'):
        rawFailure=rawFailure or ((OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else status);create('failure.json',dict(status=status,raw=rawFailure))
        h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json';h['record_failure'](ROOT,dict(test='930actualTitle nondefault alpha original66 load/normalUnity',build=identity['assemblySha256'],subsystem='native-save-load',classification='Retained actualTitle/replacement/normalUnity failure',normalized_signature=status,raw_signature=rawFailure,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
    print(json.dumps(dict(status=status,outcome=outcome,artifacts=OUT.relative_to(ROOT).as_posix())))
sys.exit(0 if status.startswith('PASS') else 1)
