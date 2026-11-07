"""Exact frozen911: narrow component, failed-save firstframe, ten continuations."""
from pathlib import Path
import hashlib,json,runpy,subprocess,time,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save911/VerifiedA';BUILD=ROOT/'Tools/Artifacts/Save911/HeadlessA'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    result=read(BUILD/'execution.json');assert result['status']=='BUILT_ONLY'
    pins=read(BUILD/'intent.json')['sources'];assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    OUT.mkdir(exist_ok=False);binary=BUILD/'Build/CombatBoundaryProbe.dll';identity=sha(binary);assert identity==result['assemblySha256']
    fixture='Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE00.DAT'
    create(OUT/'intent.json',dict(assemblySha256=identity,reason='910test-intent-A; no runtime mutations after freeze. New1A6preflight plus failedSAVE61 positivecallback then ordinary productionbridge/GameSession continuation per10families. Guard/userpolicy regressions;908metadata/corpus profile unchanged.',scope='Privatephysical hidden muted guarded owners;syntheticcaller. Not actualTitle/adoption/user/native/normalperformance.'))
    stages=[]
    for name,args,timeout in [('request',['--story-request911'],60),('caller',['--native-caller736'],120),('text',['--restore-text910'],60),('guard',['--canonical-guard567'],120),('userPolicy',['--user-story-policy899'],60),('failedFamily',['--restore-story-action911',fixture],240)]:
        dest=OUT/name;dest.mkdir();command=['C:/Program Files/dotnet/dotnet.exe',str(binary),str(ROOT),str(dest),*args]
        start=time.perf_counter();print('START911 '+name,flush=True)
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
        print('PASS911 '+name,flush=True)
    create(OUT/'execution.json',dict(status='PASS_NARROW_CALLBACK_AND_TEN_PRIVATE_CONTINUATIONS',assemblySha256=identity,sourcePinsStable=True,stages=stages))
    return 0
if __name__=='__main__':
    try:raise SystemExit(main())
    except Exception:
        raw=traceback.format_exc();path=OUT/'failure.json';create(path,dict(status='FAIL',raw=raw))
        h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
        h['record_failure'](ROOT,dict(test='910narrowcallbackandfamilycontinuation',build='frozen911HeadlessA',subsystem='native-save-load',classification='Retained focused integration failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=path.relative_to(ROOT).as_posix(),sha256=sha(path))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
        print(raw,flush=True);raise SystemExit(1)
