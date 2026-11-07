"""Actual guarded Title/slot66private frame/one dialogue action;no adoption."""
from pathlib import Path
import hashlib,json,re,runpy,subprocess,sys,time,traceback
ROOT=Path(__file__).resolve().parents[2];build,name=sys.argv[1:]
assert all(re.fullmatch('[A-Za-z0-9_-]+',x) for x in (build,name))
OUT=ROOT/'Tools/Artifacts/Frontend576'/name;OUT.mkdir(exist_ok=False);BUILD=ROOT/'Tools/Artifacts/Frontend576'/build
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
identity=read(BUILD/'execution.json');assert identity['status']=='PASS' and not identity['violations']
cmd=list(read(ROOT/'Tools/Artifacts/Frontend576/CodexTitle688PlayerTitleC/intent.json')['command']);cmd[0]=str(BUILD/'Build/KamidoriPort.exe')
cmd+=['--canonical-title-restore790-test','--canonical-shared-startup767-test','--canonical-title-restore836-startup-test','--canonical-original-story888-construction','--canonical-original-story896-continuation']
assert '--canonical-diagnostic-quiet' in cmd and '-batchmode' not in cmd and '-nographics' not in cmd and '--user-room-presentation700' not in cmd and '--canonical-user-room-presentation700' not in cmd
for flag,value in (('-logFile',OUT/'Player.log'),('--canonical-field-report',OUT/'Reference'),('--canonical-frame-journal',OUT/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
pins=read(BUILD/'intent.json');sources=pins['sources'];protected=pins['protected']
assert all(sha(ROOT/x['path'])==x['sha256'] for x in sources+protected)
assert sha(Path(cmd[0]))==identity['executableSha256'] and sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
create('intent.json',dict(command=cmd,buildIdentity=identity,sources=sources,protected=protected,timeoutSeconds=600,
    scope='Actual guarded manual startup/Title/LoadData/page6row6/absolute66/production confirmation;private canonical construction,guarded firstPresent/one dialogue acknowledgement/settledchoice/allowner retirement. Exact pre1A1guard remains blocked. No normalUnityUpdate/activeadoption/user/native/writer/2s/C3acceptance.',
    capturePolicy='Only existing safe title688.png may exist. Story text is opaque,voices suppressed,newimages header-only black,frame evidence generated black before real pixel readback. Private frame/movie owners retire with session/Sound/Timing. No real scene/rawframe capture,protectedtext/CG/voice/desktop/focus/globalinput or adoption.'))
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
process=None;began=time.monotonic();status='FAIL_TIMEOUT';cleanup=None;outcome=None;rawFailure=None
try:
    with (OUT/'stdout.log').open('wb') as stdout,(OUT/'stderr.log').open('wb') as stderr:
        process=subprocess.Popen(cmd,cwd=ROOT,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=stdout,stderr=stderr)
        create('owned-process.json',dict(pid=process.pid,command=cmd))
        while time.monotonic()-began<600:
            log=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else ''
            terminal='Development SAVE listing guard failed closed before authored effects: opcode 0x1A1 at 0x2D28'
            if terminal in log:
                assert 'CANONICAL_MANUAL836_TITLE_READY visible=True initializing=False inputHandedOff=True manualStartupBranch=True guarded=True' in log
                match=re.search(r'CANONICAL_STORY888_CONSTRUCTION status=PASS slot=66 mode=1 days=0 resourceSlot=4 resource=68 packedKey=0 callback=(\d+) sourceInstructions=(\d+) markers=2 callers=1 nextOpcode=71 nextByte=84728 regions=(\d+) tracking=(\d+) alpha=(\d+) ordinaryFrames=0 actualTitleCaller=True callerUnchanged=True guarded=True sceneCapture=False adoption=False shippingLoad=False',log)
                assert match,'Missing complete actualTitle construction proof'
                outcome=dict(zip(('callbackInstructions','sourceInstructions','regions','tracking','alpha'),map(int,match.groups())))
                assert outcome['callbackInstructions']>0 and outcome['sourceInstructions']>0 and outcome['regions']==11 and outcome['tracking']==1
                continuation=re.search(r'CANONICAL_STORY896_CONTINUATION status=PASS firstOpcode=6E firstByte=84808 before=0 after=1 outcome=authored-choice-wait source=BUNKI.BIN opcode=C8 byte=3272 complete=(\d+) captures=(\d+) guarded=True blackEvidence=True sceneReadback=False adoption=False shippingLoad=False',log)
                assert continuation,'Missing authentic guarded story frame/one-click/choice readiness proof'
                assert int(continuation[1])>0 and int(continuation[2])>=2
                assert 'CANONICAL_STORY896_OWNER_RETIRED frameOwner=True session=True sound=True timing=True callerUnchanged=True guarded=True adoption=False shippingLoad=False' in log
                outcome.update(completeActionFrames=int(continuation[1]),captures=int(continuation[2]),ordinaryAcknowledgements=1,settled='authored-choice-wait')
                assert 'CANONICAL_STORY888_SESSION_RETIRED session=True sound=True timing=True indexedOwner=True callerUnchanged=True guarded=True sceneCapture=False adoption=False shippingLoad=False' in log
                assert 'callerUnchanged=True privateOwnersRetired=True guarded=True shippingLoad=False' in log
                assert re.search(r'CANONICAL_TITLE_LOAD736_BOUNDARY opcode=1A1 byte=2D28 slot=66 ',log)
                assert 'CANONICAL_RESTORE834_COMMITTED' not in log and 'CANONICAL_RESTORE828_FRAME' not in log
                status='PASS_ACTUAL_TITLE_PRIVATE_GUARDED_STORY_CONTINUATION';break
            if 'Exception:' in log or 'Exception ' in log:status='FAIL_EXCEPTION';rawFailure=log;break
            if process.poll() is not None:status='FAIL_EXIT';rawFailure=log;break
            time.sleep(.25)
except BaseException:
    rawFailure=traceback.format_exc();status='FAIL_ASSERTION'
finally:
    if process is not None and process.poll() is None:
        try:
            retired=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(process.pid),'/T','/F'],capture_output=True,timeout=20)
            (OUT/'owned-cleanup.log').write_bytes(retired.stdout+retired.stderr);process.wait(timeout=20)
        except Exception as e:cleanup=repr(e);status='FAIL_CLEANUP'
    changed=[p['path'] for p in sources+protected if not (ROOT/p['path']).is_file() or sha(ROOT/p['path'])!=p['sha256']]
    if changed:status='FAIL_PIN_CHANGED'
    pictures=[p.relative_to(OUT).as_posix() for p in (OUT/'Reference').rglob('*') if p.is_file() and p.suffix.lower() in ('.png','.rgba','.bmp','.jpg')]
    if any(p!='Reference/title688.png' for p in pictures):status='FAIL_CAPTURE_POLICY'
    result=dict(status=status,seconds=time.monotonic()-began,outcome=outcome,cleanupError=cleanup,ownedProcessRetired=process is None or process.poll() is not None,changedPins=changed,frames=pictures,
        scope='Original66actualTitle/privatecompletecallback/source/caller/input/config/image owners,retirement and retained pre1A1guard only. Private guarded firstframe andone native acknowledgement/settledchoice;no normalUnityUpdate/adoption/user/native/writers/2s/C3acceptance.')
    create('execution.json',result)
    if not status.startswith('PASS'):
        rawFailure=rawFailure or ((OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else 'No player log')
        create('failure.json',dict(status=status,raw=rawFailure))
        h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='896actualTitle guarded story continuation',build=identity['assemblySha256'],subsystem='native-save-load',classification='Retained exact-player construction failure',normalized_signature=status,raw_signature=rawFailure,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
    print(json.dumps(dict(status=status,outcome=outcome,artifacts=OUT.relative_to(ROOT).as_posix())))
sys.exit(0 if status.startswith('PASS') else 1)
