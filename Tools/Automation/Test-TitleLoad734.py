"""Owned hidden canonical TITLE->populated SAVE diagnostic; retain the existing effect guard."""
from pathlib import Path
import hashlib,json,re,subprocess,sys,time

ROOT=Path(__file__).resolve().parents[2]
build,name=sys.argv[1:]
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
cmd.append('--canonical-title-load734-test')
for flag,value in (('-logFile',OUT/'Player.log'),('--canonical-field-report',OUT/'Reference'),('--canonical-frame-journal',OUT/'frame-journal.tsv')):
    cmd[cmd.index(flag)+1]=str(value)
sources=read(BUILD/'intent.json')['sources'];protected=read(BUILD/'intent.json')['protected']
assert all(sha(ROOT/p['path'])==p['sha256'] for p in sources+protected)
assert sha(Path(cmd[0]))==identity['executableSha256']
assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
save('intent.json',dict(command=cmd,buildIdentity=identity,timeoutSeconds=600,
    scope='Actual canonical fresh startup;input-only native TITLE item1 to populated read-only DAT header listing;must stop at unchanged1AFthumbnail guard before protected resolution/decode or1A1load. No frames exported or shipping writes/adoption.',
    capturePolicy='No screenshot/readback requested;only existing safe TITLE capture would be allowed. All agent guards retained.',sources=sources,protected=protected))
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
process=None;began=time.monotonic();status='FAIL_TIMEOUT';cleanup=None;boundary=None
try:
    with (OUT/'stdout.log').open('wb') as stdout,(OUT/'stderr.log').open('wb') as stderr:
        process=subprocess.Popen(cmd,cwd=ROOT,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=stdout,stderr=stderr)
        save('owned-process.json',dict(pid=process.pid,command=cmd))
        while time.monotonic()-began<600:
            log=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace') if (OUT/'Player.log').exists() else ''
            marker=re.search(r'CANONICAL_TITLE_LOAD734_GUARDED_BOUNDARY opcode=([0-9A-F]+) byte=([0-9A-F]+) headerQueries=(\d+) headerBytes=(\d+) hostFlags=([0-9A-F]+) bgmTrack=(-?\d+) bgmProgress=(-?\d+) bgmStep=(-?\d+) inputSlot=(-?\d+) shippingLoad=False',log)
            if marker:
                boundary=dict(zip(('opcode','offset','queries','bytes','flags','track','progress','step','inputSlot'),marker.groups()))
                if marker[1]!='1AF' or marker[2]!='6C5C' or int(marker[3])<1:
                    status='FAIL_DIFFERENT_REACHED_GUARD';break
                if 'Development SAVE listing guard failed closed before authored effects: opcode 0x1AF at 0x6C5C' in log:
                    status='PASS_EXPECTED_GUARDED_BOUNDARY';break
            elif 'Exception:' in log or 'Exception ' in log:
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
        scope='Reached guarded boundary only;no thumbnail,complete menu,load commit,callback/adoption/resumed-gameplay or performance acceptance.'))
    print(json.dumps(dict(status=status,boundary=boundary,artifacts=OUT.relative_to(ROOT).as_posix())))
sys.exit(0 if status=='PASS_EXPECTED_GUARDED_BOUNDARY' else 1)
