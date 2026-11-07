"""Owned hidden768canonicalsharedtextplusfresh shared-map startup and existing guarded private Title-load diagnostic;allguardsretained."""
from pathlib import Path
import hashlib,json,re,subprocess,sys,time

ROOT=Path(__file__).resolve().parents[2]
build,name,mode=sys.argv[1:]
assert mode in ("load","reject")
assert all(re.fullmatch('[A-Za-z0-9_-]+',v) for v in (build,name))
OUT=ROOT/'Tools/Artifacts/Frontend576'/name;OUT.mkdir(exist_ok=False)
BUILD=ROOT/'Tools/Artifacts/Frontend576'/build
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def save(name,d):
    with (OUT/name).open('x',encoding='utf-8') as stream:json.dump(d,stream,indent=2);stream.write('\n')

identity=read(BUILD/'execution.json');assert identity['status']=='PASS' and not identity['violations']
template=read(ROOT/'Tools/Artifacts/Frontend576/CodexTitle688PlayerTitleC/intent.json')
cmd=list(template['command']);cmd[0]=str(BUILD/'Build/KamidoriPort.exe')
assert '--canonical-title-development' in cmd and '--canonical-title-extra688-test' not in cmd
cmd.append('--canonical-title-restore790-test' if mode=='load' else '--canonical-title-reject736-test')
assert mode=='load' and '--canonical-user-room-presentation700' not in cmd
cmd.append('--canonical-shared-startup767-test')
cmd.append('--canonical-title-restore829-test')
cmd.append('--canonical-title-restore831-test')
for flag,value in (('-logFile',OUT/'Player.log'),('--canonical-field-report',OUT/'Reference'),('--canonical-frame-journal',OUT/'frame-journal.tsv')):
    cmd[cmd.index(flag)+1]=str(value)
sources=read(BUILD/'intent.json')['sources'];protected=read(BUILD/'intent.json')['protected']
assert all(sha(ROOT/p['path'])==p['sha256'] for p in sources+protected)
assert sha(Path(cmd[0]))==identity['executableSha256']
assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
save('intent.json',dict(command=cmd,buildIdentity=identity,timeoutSeconds=600,
    scope='767opt-in immutable shared-map packet bound before root installation;backup refresh retained pending and never written;not full native startup/lifecycle or M09 closure. Actual canonical fresh startup;input-only native TITLE item1 to populated read-only DAT header listing;736early input guard:default row5rejection or explicit input-onlypinnedTownslot5→pre1A1effect guard. 750binds observed caller fields to existing canonical audio/flags with saved track and no clock invocation;738applies original stored gains to same candidateSound before12instruction callback prefix/B7guard;no1A1dispatch/adoption/normalframes/writes. 762samecanonicalcandidatecurrent-datamapsboundfromobservedcallerbeforeVFS;actualauthored4F1storepresent;no nativepreservationgrant. No frame exports.',
    capturePolicy='Existing safe TITLE PNG plus exact private guarded Town first framebuffer restore828.rgba and post-one-day restore829.rgba; no registered scene entry/CG/voice/desktop output. All guards retained.',sources=sources,protected=protected))
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
process=None;began=time.monotonic();status='FAIL_TIMEOUT';cleanup=None;boundary=None
try:
    with (OUT/'stdout.log').open('wb') as stdout,(OUT/'stderr.log').open('wb') as stderr:
        process=subprocess.Popen(cmd,cwd=ROOT,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=stdout,stderr=stderr)
        save('owned-process.json',dict(pid=process.pid,command=cmd))
        while time.monotonic()-began<600:
            log=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else ''
            if mode=='load':
                marker=re.search(r'CANONICAL_TITLE_LOAD736_BOUNDARY opcode=([0-9A-F]+) byte=([0-9A-F]+) slot=(-?\d+) flags=([0-9A-F]+) bgm=(-?\d+) progress=(-?\d+) step=(-?\d+) D3=(\d+) D4=(\d+) D5=(\d+) inputSlot=(-?\d+) guarded=True shippingLoad=False',log)
                if marker:
                    boundary=dict(zip(('opcode','offset','slot','flags','bgm','progress','step','D3','D4','D5','inputSlot'),marker.groups()))
                    joined=re.search(r'CANONICAL_RESTORE790_ENTRY opcode=([0-9A-F]+) byte=(\d+) executed=(\d+) blockResets=(\d+) sameVmRegistry=True actualTitleCaller=True recordedSound=True callbackReturned=True callerUnchanged=True guarded=True adoption=False shippingLoad=False',log)
                    if joined is None or 'CANONICAL_RESTORE829_INIT blockResets=9 beforeOrdinary=True guarded=True adoption=False' not in log or 'CANONICAL_RESTORE791_AUX sources=' not in log:
                        status='FAIL_RESTORE_BOUNDARY';break
                    boundary['restore']=dict(zip(('opcode','offset','executed','blockResets'),joined.groups()))
                    first=re.search(r'CANONICAL_RESTORE828_FRAME presents=(\d+) polls=(\d+) complete=(\d+) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) sha256=([0-9a-f]{64}) width=(\d+) height=(\d+) milliseconds=([0-9.]+) guarded=True adoption=False shippingLoad=False',log)
                    if first is None or int(first[1])<1 or first[4]!='TOWN.BIN':
                        status='FAIL_FIRST_PRIVATE_FRAME';break
                    boundary['frame828']=dict(zip(('presents','polls','complete','source','opcode','byte','sha256','width','height','milliseconds'),first.groups()))
                    raw=OUT/'Reference/restore828.rgba'
                    if not raw.is_file() or raw.stat().st_size!=int(first[8])*int(first[9])*4 or sha(raw)!=first[7]:
                        status='FAIL_FRAMEBUFFER_WITNESS';break
                    action=re.search(r'CANONICAL_RESTORE829_ACTION before=(-?\d+) after=(-?\d+) click=(True|False) settled=(True|False) presents=(\d+) hit=(-?\d+) x=(-?\d+) y=(-?\d+) sha256=([0-9a-f]{64}) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) milliseconds=([0-9.]+) completePasses=(\d+) callerUnchanged=True guarded=True adoption=False shippingLoad=False',log)
                    if action is None or int(action[2])!=int(action[1])+1 or action[3]!='True' or action[4]!='True' or int(action[5])<1 or action[10]!='TOWN.BIN' or action[11]!='C8' or int(action[12])!=2988:
                        status='FAIL_SETTLED_RESTORED_ACTION';break
                    boundary['action829']=dict(zip(('before','after','click','settled','presents','hit','x','y','sha256','source','opcode','byte','milliseconds','completePasses'),action.groups()))
                    changed=OUT/'Reference/restore829.rgba'
                    if not changed.is_file() or changed.stat().st_size!=raw.stat().st_size or sha(changed)!=action[9] or action[9]==first[7]:
                        status='FAIL_ACTION_FRAMEBUFFER_WITNESS';break
                    game=re.search(r'CANONICAL_RESTORE831_GAME inputOrdinals=(\d+) continuations=(\d+) sameVm=True gameBacked=True interactive=True callerUnchanged=True guarded=True adoption=False shippingLoad=False',log)
                    if game is None or int(game[1])<=0 or 'CANONICAL_RESTORE831_RETIRED gameEnded=True guarded=True adoption=False shippingLoad=False' not in log:
                        status='FAIL_RESTORED_GAMESESSION_JOIN';break
                    boundary['game831']=dict(inputOrdinals=int(game[1]),continuations=int(game[2]),sameVm=True,gameBacked=True,interactive=True,retired=True)
                    if 'callerUnchanged=True privateOwnersRetired=True guarded=True shippingLoad=False' not in log:
                        status='FAIL_RESTORE_RETIREMENT';break
                    if 'Development SAVE listing guard failed closed before authored effects: opcode 0x1A1 at 0x2D28' in log:
                        status='PASS_ACTUAL_RESTORED_TOWN_INPUT_AND_FRAME';break
            elif 'CANONICAL_TITLE_LOAD736_DEFAULT_DENIED' in log:
                boundary=dict(defaultRowDenied=True,inputBound=True)
                status='PASS_DEFAULT_ROW_REJECTED';break
            if 'Exception:' in log or 'Exception ' in log:
                status='FAIL_EXCEPTION';break
            if process.poll() is not None:status='FAIL_EXIT';break
            time.sleep(.25)
finally:
    if process is not None and process.poll() is None:
        try:
            retired=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(process.pid),'/T','/F'],capture_output=True,timeout=20)
            (OUT/'owned-cleanup.log').write_bytes(retired.stdout+retired.stderr);process.wait(timeout=20)
        except Exception as error:cleanup=repr(error);status='FAIL_CLEANUP'
    changed=[p['path'] for p in sources+protected if not (ROOT/p['path']).is_file() or sha(ROOT/p['path'])!=p['sha256']]
    if changed:status='FAIL_PIN_CHANGED'
    frames=[p.name for p in (OUT/'Reference').glob('*.png')]
    if any(p!='title688.png' for p in frames):status='FAIL_CAPTURE_POLICY'
    save('execution.json',dict(status=status,seconds=time.monotonic()-began,boundary=boundary,cleanupError=cleanup,
        ownedProcessRetired=process is None or process.poll() is not None,changedPins=changed,frames=frames,
        scope='Actual canonical Title caller to private saved VM/device/input/ADV/font/Sound graph; authored callback return/source initialization until first unadmitted operation. First native frame plus ordinary authored one-day pointer/hit/press/release action,+1elapsed state,and distinct fresh ownedTownframebuffer. Actual private gameplay continuation;no activeTitle adoption/native/persistence/performance acceptance.'))
    print(json.dumps(dict(status=status,boundary=boundary,artifacts=OUT.relative_to(ROOT).as_posix())))

if status not in ('PASS_ACTUAL_RESTORED_TOWN_INPUT_AND_FRAME','PASS_DEFAULT_ROW_REJECTED'):
    import runpy
    hygiene=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=hygiene['load'](ROOT,'Doc/WorkflowFailures.json')
    failure=OUT/'execution.json';rawFailure=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else status
    hygiene['record_failure'](ROOT,dict(test='Actual original-save829Towninput/action',build=build,subsystem='native-save-load',classification='Retained actual player/input/outcome failure',normalized_signature=status,raw_signature=rawFailure,
        evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=sha(failure))),registry);hygiene['save'](ROOT,'Doc/WorkflowFailures.json',registry)
sys.exit(0 if status in ('PASS_ACTUAL_RESTORED_TOWN_INPUT_AND_FRAME','PASS_DEFAULT_ROW_REJECTED') else 1)
