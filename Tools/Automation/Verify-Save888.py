"""One unchanged exact-binary retry for sandbox D3D denial; never rebuild."""
from pathlib import Path
import hashlib,json,os,subprocess,traceback,runpy,time
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save888/VerifiedA';BUILD=ROOT/'Tools/Artifacts/Save888/HeadlessA';SDK='C:/Program Files/dotnet/dotnet.exe'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
buildResult=json.loads((BUILD/'execution.json').read_text());assert buildResult['status']=='BUILT_ONLY' and buildResult['sourcePinsStable']
OUT.mkdir(exist_ok=False)
pins=json.loads((BUILD/'intent.json').read_text())['sources'];assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
assembly=BUILD/'Build/CombatBoundaryProbe.dll';identity=sha(assembly);assert identity==buildResult['assemblySha256']
(OUT/'intent.json').write_text(json.dumps(dict(assemblySha256=identity,sourcesStable=True,reason='878saved secondary row construction passed11pure+6physical checks. Now execute only the existing bounded callback/sequential source initialization interpreter against the same selected66metadata. Stop before any ordinary frame;retain all source/refusal/quarantine/adoption guards. Source-initializer numeric control metadata and reached marker only. No scene text/CG/voice output,ordinary frame/input/active replacement or native/gameplay acceptance. Current verified user player remains875.'),indent=2))
try:
    stages=[];failures=[]
    #809 changes only pure1BF restoration admission. Actual saved-source route,
    #guard-before-source, missing-guard, callback/voice/raw-clock and quarantine
    #are affected.807/808full frozen717/718/boundary/plain-graph proofs remain
    #unchanged dependencies, not fresh809 acceptance or native/gameplay proof.
    # Shared interpreter entry/owner delegate, canonical publication/witness,
    # and default candidate/guard semantics cross runtime boundaries here.
    # Run the existing applicable ordinary chain once on this exact binary.
    for name,mode in [('globalCaller','--saved-global-caller887'),('loadMouse','--native-load-mouse886'),('mirroredSlots','--scene-slots884'),('indexedReset','--indexed-owner-reset881'),('sourceInitialization','--restore-story-initialization879'),('caller','--native-caller736'),('boundary','--native-boundary737'),('workshop','--restore-workshop871'),('field','--restore-field855'),('map','--restore-map837'),('town','--restore-owned832'),('normalHost','--canonical-budget562-regression'),('guard','--canonical-guard567')]:
        dest=OUT/name;dest.mkdir();cmd=[SDK,str(assembly),str(ROOT),str(dest),mode]
        start=time.perf_counter();p=subprocess.run(cmd,cwd=ROOT,capture_output=True,timeout=180)
        (OUT/(name+'.stdout.log')).write_bytes(p.stdout);(OUT/(name+'.stderr.log')).write_bytes(p.stderr)
        stages.append(dict(stage=name,exit=p.returncode,command=cmd,seconds=time.perf_counter()-start));assert sha(assembly)==identity
        if p.returncode:failures.append(name+': '+p.stdout.decode(errors='replace')+'\n'+p.stderr.decode(errors='replace'));break
        print(p.stdout.decode(errors='replace').strip(),flush=True)
    if failures:raise RuntimeError('\n'.join(failures))
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    (OUT/'execution.json').write_text(json.dumps(dict(status='PASS_STORY_CONSTRUCTION_AND_SHARED_REGRESSIONS',assemblySha256=identity,sourcePinsStable=True,stages=stages),indent=2))
except BaseException:
    raw=traceback.format_exc();p=OUT/'failure.json';p.write_text(json.dumps(dict(status='FAIL',raw=raw)))
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save888 exact binary restoration controls',build=identity,subsystem='native-save-load',classification='Retained retry failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
    print(raw);raise SystemExit(1)
