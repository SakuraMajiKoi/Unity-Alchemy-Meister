"""Existing numeric x86 fixture comparison; never runs collection/original code."""
from pathlib import Path
import hashlib,json,runpy,subprocess,time,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save939/OraclesA'
OUT.mkdir(exist_ok=False);BUILD=ROOT/'Tools/Artifacts/Save939/HeadlessB';SDK='C:/Program Files/dotnet/dotnet.exe'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
stages=[]
try:
    result=read(BUILD/'execution.json');assert result['status']=='PASS939_PRIVATE_GLYPH_STORAGE_AND_ORIGINAL_OUTCOME'
    pins=read(BUILD/'intent.json')['sources'];assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    fixtures=[('direct','--native-direct-glyph','Tools/Artifacts/CombatC3Animated/NativeDirectGlyph282Verified/x86'),('fontGpu','--native-font-gpu','Tools/Artifacts/CombatC3Animated/NativeDirectGlyph282Unity/native-gdi-session/font')]
    fixture_pins=[]
    for name,flag,base in fixtures:
        for f in ('input.bin','repeat-0.bin','repeat-1.bin'):
            p=ROOT/base/f;fixture_pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    create('intent.json',dict(assembly=sha(BUILD/'Build/CombatBoundaryProbe.dll'),fixtures=fixture_pins,scope='Owned .NET direct and offscreen GPU glyph byte/oracle/zero-allocation checks against existing numeric x86 data;no original/native probe execution,scene/game assets,input/focus/capture or acceptance promotion.'))
    for name,flag,base in fixtures:
        dest=OUT/name;dest.mkdir();cmd=[SDK,str(BUILD/'Build/CombatBoundaryProbe.dll'),str(ROOT),str(dest),flag,str(ROOT/base)]
        started=time.monotonic();p=subprocess.run(cmd,cwd=ROOT,capture_output=True,timeout=180,creationflags=subprocess.CREATE_NO_WINDOW)
        (OUT/(name+'.stdout.log')).write_bytes(p.stdout);(OUT/(name+'.stderr.log')).write_bytes(p.stderr)
        stages.append(dict(name=name,command=cmd,exit=p.returncode,seconds=time.monotonic()-started))
        if p.returncode:raise RuntimeError(name+'\n'+p.stdout.decode(errors='replace')+'\n'+p.stderr.decode(errors='replace'))
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins+fixture_pins)
    create('execution.json',dict(status='PASS_EXISTING_NUMERIC_FONT_ORACLES',stages=stages,pinsStable=True,scope='Component/native-data fixture and offscreen glyph transport only;normalUnity/modes/2s/33ms/fullnative/persistence acceptance separate.'))
    print('PASS939 exact frozen .NET binary: existing direct/GPU numeric oracles and original warm zero-allocation gates')
except BaseException:
    raw=traceback.format_exc();create('failure.json',dict(status='FAIL',raw=raw,stages=stages))
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
    h['record_failure'](ROOT,dict(test='939existingglyphoracles',build='frozen939HeadlessB',subsystem='native-font',classification='Retained exact-byte/ownership/GPU/zeroallocation failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw);raise SystemExit(1)
