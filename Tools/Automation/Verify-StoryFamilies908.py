"""Serial guarded physical private-family firstframes on exact frozen908."""
from pathlib import Path
import hashlib,json,runpy,subprocess,time,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save908/FamilyA';BUILD=ROOT/'Tools/Artifacts/Save908/HeadlessA'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
assert read(ROOT/'Tools/Artifacts/Save908/VerifiedA/execution.json')['status']=='PASS_SOURCE_BOUND_GUARD_AND_SHARED_REGRESSIONS'
pins=read(BUILD/'intent.json')['sources'];assert all(sha(ROOT/x['path'])==x['sha256'] for x in pins)
OUT.mkdir(exist_ok=False);binary=BUILD/'Build/CombatBoundaryProbe.dll';identity=sha(binary)
cmd=['C:/Program Files/dotnet/dotnet.exe',str(binary),str(ROOT),str(OUT),'--restore-story-families907']
with (OUT/'intent.json').open('x',encoding='utf-8') as f:json.dump(dict(command=cmd,assemblySha256=identity,timeoutSeconds=1500,
    scope='Serial10reviewedunregisteredfamilies,genuineprivatefirstframe/mode-day/resource/independentreceipt/GameSession/allretirement underopaqueheader/text/voice/pre-readbackguard. Constructedcaller is synthetic;notactualTitleadoption/ordinarycontinuation/user/native/normalperfacceptance. Per-safe-failure continue;cleanupuncertainty aborts. Existinguserlaunchers unchanged.'),f,indent=2)
start=time.perf_counter()
try:
    p=subprocess.run(cmd,cwd=ROOT,capture_output=True,timeout=1500,creationflags=subprocess.CREATE_NO_WINDOW)
    (OUT/'stdout.log').write_bytes(p.stdout);(OUT/'stderr.log').write_bytes(p.stderr)
    assert sha(binary)==identity and all(sha(ROOT/x['path'])==x['sha256'] for x in pins)
    if p.returncode:raise RuntimeError(p.stdout.decode(errors='replace')+'\n'+p.stderr.decode(errors='replace'))
    with (OUT/'execution.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_TEN_PRIVATE_GUARDED_FAMILY_FIRSTFRAMES',seconds=time.perf_counter()-start,assemblySha256=identity,sourcePinsStable=True),f,indent=2)
    print('PASS908tenprivateguardedfamilyfirstframes;notordinarygameplay/Titleadoption/useracceptance',flush=True)
except BaseException:
    raw=traceback.format_exc();path=OUT/'failure.json'
    with path.open('x',encoding='utf-8') as f:json.dump(dict(status='FAIL',raw=raw,seconds=time.perf_counter()-start),f,indent=2)
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
    h['record_failure'](ROOT,dict(test='908guardedfamilyfirstframebatch',build=identity,subsystem='native-save-load',classification='Retained familymatrix failure;fullper-case diagnostics preserved',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=path.relative_to(ROOT).as_posix(),sha256=sha(path))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
    print(raw);raise SystemExit(1)
