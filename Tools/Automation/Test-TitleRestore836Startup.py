"""Exact built guarded player:actual Title→verified replacement→normal Unity Update action→retirement."""
from pathlib import Path
import hashlib,json,re,subprocess,sys,time,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];build,name,mode=sys.argv[1:]
assert mode in ("manual","legacy")
assert all(re.fullmatch('[A-Za-z0-9_-]+',x) for x in (build,name))
OUT=ROOT/'Tools/Artifacts/Frontend576'/name;OUT.mkdir(exist_ok=False);BUILD=ROOT/'Tools/Artifacts/Frontend576'/build
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
identity=read(BUILD/'execution.json');assert identity['status']=='PASS' and not identity['violations']
template=read(ROOT/'Tools/Artifacts/Frontend576/CodexTitle688PlayerTitleC/intent.json');cmd=list(template['command']);cmd[0]=str(BUILD/'Build/KamidoriPort.exe')
assert '--canonical-title-development' in cmd and '--canonical-title-extra688-test' not in cmd
cmd+=['--canonical-title-restore790-test','--canonical-shared-startup767-test','--canonical-title-restore836-startup-test' if mode=='manual' else '--canonical-title-restore836-legacy-repro']
assert '--canonical-user-room-presentation700' not in cmd
for flag,value in (('-logFile',OUT/'Player.log'),('--canonical-field-report',OUT/'Reference'),('--canonical-frame-journal',OUT/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
pins=read(BUILD/'intent.json');sources=pins['sources'];protected=pins['protected']
assert all(sha(ROOT / x['path'])==x['sha256'] for x in sources+protected)
assert sha(Path(cmd[0]))==identity['executableSha256'] and sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
create('intent.json',dict(command=cmd,buildIdentity=identity,sources=sources,protected=protected,timeoutSeconds=600,
    scope='Actual guarded Title/originalTown05/independent raw mode-day outcome receipt/pre1A1pause/candidate already-rendered/old activation retirement/ordinary newUnityUpdate pointer day action/settled complete native frame/new composite retirement. No shippingSaveLoad/writer/native/wholecorpus/2s/33ms acceptance.',
    capturePolicy='Only existing safe title688.png plus guarded game-owned settledTown restore834.rgba. No protected scene/CG/voice/desktop capture or focus/global input.'))
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
process=None;start=time.monotonic();status='FAIL_TIMEOUT';cleanup=None;outcome=None;rawFailure=None;stageSeenAt=None
try:
    with (OUT/'stdout.log').open('wb') as stdout,(OUT/'stderr.log').open('wb') as stderr:
        process=subprocess.Popen(cmd,cwd=ROOT,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=stdout,stderr=stderr)
        create('owned-process.json',dict(pid=process.pid,command=cmd))
        while time.monotonic()-start<600:
            log=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else ''
            stages=re.findall(r'CANONICAL_MANUAL836_STAGE source=(\S+) opcode=([0-9A-F]+) byte=(\d+) initializing=(True|False) handedOff=(True|False) publications=(\d+) legacy=(True|False) guarded=True',log)
            if stages and stageSeenAt is None:stageSeenAt=time.monotonic()
            if mode=='legacy' and stageSeenAt is not None and time.monotonic()-stageSeenAt>8:
                assert 'CANONICAL_MANUAL836_TITLE_READY' not in log and stages[-1][3]=='True' and stages[-1][4]=='False'
                outcome=dict(stage=stages[-1],visibleTitle=False,loadingOverlay=True,manualStartupBranch=True)
                status='REPRODUCED_835_MANUAL_STARTUP_STALL';break
            if 'CANONICAL_RESTORE834_COMPLETE newOwnerRetired=True soundRetired=True timingRetired=True guarded=True shippingLoad=False' in log:
                assert 'CANONICAL_RESTORE834_VERIFIED savedMode=3 savedDay=0 receiptReady=True firstUnityFrameReady=True callerUnchanged=True guarded=True shippingLoad=False' in log
                assert 'CANONICAL_RESTORE834_COMMITTED oldOwnerRetired=True firstFrameReady=True guarded=True shippingLoad=False' in log
                match=re.search(r'CANONICAL_RESTORE834_OUTCOME before=(-?\d+) after=(-?\d+) updates=(\d+) complete=(\d+) ordinal=(\d+) publications=(\d+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) sha256=([0-9a-f]{64}) milliseconds=([0-9.]+) ordinaryUnityUpdate=True guarded=True shippingLoad=False',log)
                assert match is not None
                outcome=dict(zip(('before','after','updates','complete','ordinal','publications','source','opcode','byte','sha256','milliseconds'),match.groups()))
                assert int(outcome['before'])==0 and int(outcome['after'])==1 and int(outcome['updates'])>1 and int(outcome['ordinal'])>0 and int(outcome['publications'])>1
                assert outcome['source']=='TOWN.BIN' and outcome['opcode']=='C8' and int(outcome['byte'])==0xBAC
                raw=OUT/'Reference/restore834.rgba';assert raw.is_file() and raw.stat().st_size==1024*576*4 and sha(raw)==outcome['sha256']
                assert 'Exception:' not in log and 'Exception ' not in log
                assert mode=='manual' and 'CANONICAL_MANUAL836_TITLE_READY visible=True initializing=False inputHandedOff=True manualStartupBranch=True guarded=True' in log
                assert 'CANONICAL_RESTORE835_WINDOW boundAfterOldRetirement=True sameDevice=True guarded=True shippingLoad=False' in log
                assert 'CANONICAL_RESTORE835_REJECT rejected=True oldOwnerUnchanged=True candidateOnlyIntervention=True guarded=True shippingLoad=False' in log
                assert 'CANONICAL_RESTORE835_DUPLICATE rejected=True activeOwnerUnchanged=True guarded=True shippingLoad=False' in log
                status='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY';break
            if 'Exception:' in log or 'Exception ' in log:status='FAIL_EXCEPTION';break
            if process.poll() is not None:status='FAIL_EXIT';break
            time.sleep(.25)
except BaseException:rawFailure=traceback.format_exc();status='FAIL_VERIFIER'
finally:
    if process is not None and process.poll() is None:
        try:
            p=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(process.pid),'/T','/F'],capture_output=True,timeout=20)
            (OUT/'owned-cleanup.log').write_bytes(p.stdout+p.stderr);process.wait(timeout=20)
        except BaseException as e:cleanup=repr(e);status='FAIL_CLEANUP'
    changed=[x['path'] for x in sources+protected if not (ROOT / x['path']).is_file() or sha(ROOT / x['path'])!=x['sha256']]
    if changed:status='FAIL_PIN_CHANGED'
    frames=[x.name for x in (OUT/'Reference').glob('*.png')]
    if any(x!='title688.png' for x in frames):status='FAIL_CAPTURE_POLICY'
    create('execution.json',dict(status=status,seconds=time.monotonic()-start,outcome=outcome,cleanupError=cleanup,rawFailure=rawFailure,
        ownedProcessRetired=process is None or process.poll() is not None,changedPins=changed,frames=frames,
        scope='Selected real originalTown05 actualTitle→verified candidate before replacement→oldowner retired→same restoredGameSession normalUnityUpdate/input/day0→1/settledframe→newgraphSoundTimingretirement. No native/fulloutcome/allprofiles/physicalinput/fullrollback/persistence/2s/33ms acceptance.'))
    print(json.dumps(dict(status=status,outcome=outcome,artifacts=OUT.relative_to(ROOT).as_posix())))
if status not in ('PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY','REPRODUCED_835_MANUAL_STARTUP_STALL'):
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'execution.json'
    raw=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else status
    h['record_failure'](ROOT,dict(test='Actual verified original-save836manualstartup',build=build,subsystem='native-save-load',classification='Retained actualTitle/replacement/Unitygameplay failure',normalized_signature=status,raw_signature=raw+'\n'+(rawFailure or ''),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
sys.exit(0 if status in ('PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY','REPRODUCED_835_MANUAL_STARTUP_STALL') else 1)
