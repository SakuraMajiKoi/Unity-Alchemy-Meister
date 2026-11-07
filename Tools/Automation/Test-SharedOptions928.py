"""Exact frozen player: guarded original shared data -> unprotected New Game menu; no scene entry."""
from pathlib import Path
import hashlib,json,re,runpy,subprocess,sys,time,traceback
ROOT=Path(__file__).resolve().parents[2];build,name=sys.argv[1:]
assert all(re.fullmatch('[A-Za-z0-9_-]+',x) for x in (build,name))
OUT=ROOT/'Tools/Artifacts/Frontend576'/name;OUT.mkdir(exist_ok=False);BUILD=ROOT/'Tools/Artifacts/Frontend576'/build
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()

def create(name,data):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')

identity=read(BUILD/'execution.json');assert identity['status']=='PASS' and not identity['violations']
cmd=list(read(ROOT/'Tools/Artifacts/Frontend576/CodexTitle688PlayerTitleC/intent.json')['command']);cmd[0]=str(BUILD/'Build/KamidoriPort.exe')
cmd+=['--canonical-title-restore790-test','--canonical-shared-startup767-test','--canonical-title-restore836-startup-test','--canonical-original-workshop873','--registered-scene-safety','--canonical-shared-title926-test']
assert '--canonical-diagnostic-quiet' in cmd and '-batchmode' not in cmd and '-nographics' not in cmd
assert not any('user-' in x for x in cmd)
for flag,value in (('-logFile',OUT/'Player.log'),('--canonical-field-report',OUT/'Reference'),('--canonical-frame-journal',OUT/'frame-journal.tsv')):cmd[cmd.index(flag)+1]=str(value)
pins=read(BUILD/'intent.json');sources=pins['sources'];protected=pins['protected']+[dict(path=p,sha256=sha(ROOT/p)) for p in ('Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI','Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE.DAT')]
assert all(sha(ROOT/p['path'])==p['sha256'] for p in sources+protected)
assert sha(Path(cmd[0]))==identity['executableSha256'] and sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
create('intent.json',dict(command=cmd,buildIdentity=identity,sources=sources,protected=protected,timeoutSeconds=300,scope='Normal canonical Title item0 input through existing583controller to GAMESTART C8@C34;selected genuine shared/global mask application,complete safe menu,selected shared values retained,Session/Sound retirement. No scene/ending/fullNG+eligibility/secondload/writer/restart/native/2s/C3 acceptance.',capturePolicy='Only safe title688.png and shared-title926-menu.png with matching numeric registry records. No scene/CG/text/voice access,desktop capture,focus or global input.'))
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
process=None;start=time.monotonic();status='FAIL_TIMEOUT';failure=None;cleanup=None;outcome=None
try:
    with (OUT/'stdout.log').open('xb') as stdout,(OUT/'stderr.log').open('xb') as stderr:
        process=subprocess.Popen(cmd,cwd=ROOT,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=stdout,stderr=stderr)
        create('owned-process.json',dict(pid=process.pid,command=cmd))
        while time.monotonic()-start<300:
            log=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else ''
            if 'CANONICAL_SHARED926_COMPLETE' in log:
                assert 'CANONICAL_SHARED927_OPTIONS operations=4 masksRestored=True normalInput=True freshPublication=True guarded=True' in log
                events=(OUT/'Reference/shared-title927-options.txt').read_text(encoding='utf-8').splitlines();assert len(events)==4
                for event,(entry,key,value) in zip(events,[(17,'321E',1),(18,'321E',0),(11,'320F',8),(12,'320F',0)]):assert 'entry='+str(entry)+' key='+key+' expected='+str(value)+' actual='+str(value)+' ' in event
                m=re.search(r'CANONICAL_SHARED926_COMPLETE source=GAMESTART.BIN byte=3124 sharedC=(-?\d+) sharedD=(-?\d+) sharedE=(-?\d+) sharedMask=(-?\d+) currentMask=(-?\d+) appliedE=(-?\d+) sharedPreserved=True sameCanonicalOwner=True sessionRetired=True soundRetired=True sceneEntered=False guarded=True',log);assert m
                assert 'Exception:' not in log and 'Exception ' not in log
                result=OUT/'Reference/shared-title926-result.txt';assert result.is_file()
                frame=OUT/'Reference/shared-title926-menu.png';assert frame.is_file()
                outcome=dict(zip(('sharedC','sharedD','sharedE','sharedMask','currentMask','appliedE'),map(int,m.groups())))
                outcome.update(optionOperations=4,optionMasksRestored=True,menuPngSha256=sha(frame),menuPngBytes=frame.stat().st_size,resultSha256=sha(result),sessionRetired=True,soundRetired=True,sceneEntered=False)
                status='PASS_ACTUAL_ORIGINAL_SHARED_NEWGAME_MENU_OPTIONS';break
            if 'Exception:' in log or 'Exception ' in log:status='FAIL_EXCEPTION';break
            if process.poll() is not None:status='FAIL_EXIT';break
            time.sleep(.25)
except BaseException:failure=traceback.format_exc();status='FAIL_VERIFIER'
finally:
    if process is not None and process.poll() is None:
        try:
            p=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(process.pid),'/T','/F'],capture_output=True,timeout=20)
            (OUT/'owned-cleanup.log').write_bytes(p.stdout+p.stderr);process.wait(timeout=20)
        except BaseException:cleanup=traceback.format_exc();status='FAIL_CLEANUP'
    changed=[p['path'] for p in sources+protected if not (ROOT/p['path']).is_file() or sha(ROOT/p['path'])!=p['sha256']]
    if changed:status='FAIL_PIN_CHANGED'
    frames=[p.name for p in (OUT/'Reference').glob('*.png')]
    if any(p not in ('title688.png','shared-title926-menu.png') for p in frames):status='FAIL_CAPTURE_POLICY'
    create('execution.json',dict(status=status,seconds=time.monotonic()-start,outcome=outcome,rawFailure=failure,cleanupError=cleanup,changedPins=changed,frames=frames,ownedProcessRetired=process is None or process.poll() is not None,scope='Selected initial newgame-menu shared application only;not actual scene/gameplay/newgame-retention/ending/fullNG+eligibility/repeatedload/writing/restart/native/2s/C3 acceptance.'))
if not status.startswith('PASS_'):
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json');path=OUT/'execution.json'
    raw=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else status
    h['record_failure'](ROOT,dict(test='926actual original shared Title/newgame menu',build=build,subsystem='native-save-load',classification='Retained guarded menu/shared integration failure',normalized_signature=status,raw_signature=raw+'\n'+(failure or ''),evidence=dict(path=path.relative_to(ROOT).as_posix(),sha256=sha(path))),registry);h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
print(json.dumps(dict(status=status,outcome=outcome,artifacts=OUT.relative_to(ROOT).as_posix())))
sys.exit(0 if status.startswith('PASS_') else 1)
