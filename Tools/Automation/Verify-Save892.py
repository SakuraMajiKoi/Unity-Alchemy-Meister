"""Frozen892 guarded story first Present,then applicable shared regressions."""
from pathlib import Path
import hashlib,json,os,subprocess,traceback,runpy,time
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save892/VerifiedA';BUILD=ROOT/'Tools/Artifacts/Save892/HeadlessA';SDK='C:/Program Files/dotnet/dotnet.exe'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
buildResult=json.loads((BUILD/'execution.json').read_text());assert buildResult['status']=='BUILT_ONLY' and buildResult['sourcePinsStable']
OUT.mkdir(exist_ok=False)
pins=json.loads((BUILD/'intent.json').read_text())['sources'];assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
assembly=BUILD/'Build/CombatBoundaryProbe.dll';identity=sha(assembly);assert identity==buildResult['assemblySha256']
(OUT/'intent.json').write_text(json.dumps(dict(assemblySha256=identity,sourcesStable=True,reason='892private guarded66scenario preparation/firstPresent with black evidence supplied before scene readback,then one applicable shared regression batch. SeeSave892/test-intent-A.json for changed contracts/reachability/reuse. Build-script copied historical scope text is superseded by this explicit892intent;the build executed no tests. No actualTitle/newUnity/native/storygameplay/adoption/writer/2s/C3acceptance;currentuserplayer875.'),indent=2))
try:
    stages=[];failures=[]
    # First the newly guarded story boundary. Shared ADV/preparation/capture
    # and conditional frame admission justify the existing broader chain once.
    for name,mode in [('storyFrame','--restore-story-frame892'),('globalCaller','--saved-global-caller887'),('loadMouse','--native-load-mouse886'),('mirroredSlots','--scene-slots884'),('indexedReset','--indexed-owner-reset881'),('sourceInitialization','--restore-story-initialization879'),('caller','--native-caller736'),('boundary','--native-boundary737'),('workshop','--restore-workshop871'),('field','--restore-field855'),('map','--restore-map837'),('town','--restore-owned832'),('normalHost','--canonical-budget562-regression'),('guard','--canonical-guard567')]:
        dest=OUT/name;dest.mkdir();cmd=[SDK,str(assembly),str(ROOT),str(dest),mode]
        start=time.perf_counter();p=subprocess.run(cmd,cwd=ROOT,capture_output=True,timeout=180)
        (OUT/(name+'.stdout.log')).write_bytes(p.stdout);(OUT/(name+'.stderr.log')).write_bytes(p.stderr)
        stages.append(dict(stage=name,exit=p.returncode,command=cmd,seconds=time.perf_counter()-start));assert sha(assembly)==identity
        if p.returncode:failures.append(name+': '+p.stdout.decode(errors='replace')+'\n'+p.stderr.decode(errors='replace'));break
        print(p.stdout.decode(errors='replace').strip(),flush=True)
    if failures:raise RuntimeError('\n'.join(failures))
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    (OUT/'execution.json').write_text(json.dumps(dict(status='PASS_GUARDED_STORY_FRAME_AND_SHARED_REGRESSIONS',assemblySha256=identity,sourcePinsStable=True,stages=stages),indent=2))
except BaseException:
    raw=traceback.format_exc();p=OUT/'failure.json';p.write_text(json.dumps(dict(status='FAIL',raw=raw)))
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save892 exact binary restoration controls',build=identity,subsystem='native-save-load',classification='Retained retry failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
    print(raw);raise SystemExit(1)
