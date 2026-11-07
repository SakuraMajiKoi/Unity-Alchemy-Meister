"""Exact frozen920: configuration/shared components and paired original-state values."""
from pathlib import Path
import hashlib,json,runpy,subprocess,time,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save920/VerifiedF';BUILD=ROOT/'Tools/Artifacts/Save920/HeadlessG'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    result=read(BUILD/'execution.json');assert result['status']=='BUILT_ONLY'
    pins=read(BUILD/'intent.json')['sources'];assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    OUT.mkdir(exist_ok=False);binary=BUILD/'Build/CombatBoundaryProbe.dll';identity=sha(binary);assert identity==result['assemblySha256']
    fixture='Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE00.DAT'
    create(OUT/'intent.json',dict(assemblySha256=identity,reason='919original craft failed at unprepared14358.920reuses canonicalPartyImages preparation for restoredWorkshop, with effectiveSALE/ALCHEMY consumer/source contract and fulloriginal32craft/shared-map-retention retest;default676profile and13guards. Affected contract is cold image readiness, no gameplay semantics/default change.',scope='Privatephysical hidden muted guarded owners;syntheticcaller. Effects limited to supported selected original Workshop transaction;no writing/processrestart/native-precedence/Unity/user acceptance inferred.'))
    stages=[]
    for name,args,timeout in [('images',['--restore-workshop-images920'],120),('sharedMetadata',['--persistent-shared920'],120),('effects',['--persistent-effects919'],240),('profile',['--workshop676-profile'],120),('guard',['--canonical-guard567'],120)]:
        dest=OUT/name;dest.mkdir();command=['C:/Program Files/dotnet/dotnet.exe',str(binary),str(ROOT),str(dest),*args]
        start=time.perf_counter();print('START920 '+name,flush=True)
        with (OUT/(name+'.stdout.log')).open('xb') as stdout,(OUT/(name+'.stderr.log')).open('xb') as stderr:
            p=subprocess.Popen(command,cwd=ROOT,stdout=stdout,stderr=stderr,creationflags=subprocess.CREATE_NO_WINDOW)
            create(OUT/(name+'-owned-process.json'),dict(pid=p.pid,command=command))
            try:code=p.wait(timeout=timeout)
            except subprocess.TimeoutExpired:
                q=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(p.pid),'/T','/F'],capture_output=True,timeout=30,creationflags=subprocess.CREATE_NO_WINDOW)
                (OUT/(name+'-timeout-kill.stdout.log')).write_bytes(q.stdout);(OUT/(name+'-timeout-kill.stderr.log')).write_bytes(q.stderr)
                p.wait(timeout=30);raise
        stages.append(dict(name=name,command=command,exit=code,seconds=time.perf_counter()-start))
        assert sha(binary)==identity and all(sha(ROOT/x['path'])==x['sha256'] for x in pins)
        create(OUT/(name+'-completed.json'),stages[-1])
        if code:raise RuntimeError(name+'\n'+(OUT/(name+'.stdout.log')).read_text(errors='replace')+'\n'+(OUT/(name+'.stderr.log')).read_text(errors='replace'))
        print('PASS920 '+name,flush=True)
    create(OUT/'execution.json',dict(status='PASS_GENUINE_WORKSHOP_INPUT_EFFECT_AND_SHARED_OWNER_RETENTION',assemblySha256=identity,sourcePinsStable=True,stages=stages))
    return 0
if __name__=='__main__':
    try:raise SystemExit(main())
    except Exception:
        raw=traceback.format_exc();path=OUT/'failure.json';create(path,dict(status='FAIL',raw=raw))
        h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
        h['record_failure'](ROOT,dict(test='919originalWorkshopeffectsandsharedretention',build='frozen920HeadlessA',subsystem='native-save-load',classification='Retained focused integration failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=path.relative_to(ROOT).as_posix(),sha256=sha(path))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
        print(raw,flush=True);raise SystemExit(1)
