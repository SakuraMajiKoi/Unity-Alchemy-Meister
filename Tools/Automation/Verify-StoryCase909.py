"""One failed-family diagnostic on the frozen909 probe; no user player."""
from pathlib import Path
import hashlib,json,runpy,subprocess,time,traceback

ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save909/CaseA'
BUILD=ROOT/'Tools/Artifacts/Save909/HeadlessA'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))

def main():
    assert read(BUILD/'execution.json')['status']=='BUILT_ONLY'
    pins=read(BUILD/'intent.json')['sources']
    assert all(sha(ROOT/x['path'])==x['sha256'] for x in pins)
    fixture=read(ROOT/'Tools/Artifacts/Save909/test-intent-A.json')['case']['fixture']
    OUT.mkdir(exist_ok=False)
    binary=BUILD/'Build/CombatBoundaryProbe.dll';identity=sha(binary)
    command=['C:/Program Files/dotnet/dotnet.exe',str(binary),str(ROOT),str(OUT),'--restore-story-case909',fixture]
    with (OUT/'intent.json').open('x',encoding='utf-8') as f:
        json.dump(dict(command=command,assemblySha256=identity,timeoutSeconds=240,
          scope='Only priorfailedSC2810case. Opaqueheader/text/voice/pre-readback guarded private firstoutcome;syntheticcaller,notactualTitle/adoption/ordinaryinteraction/user/native/normalperformance. Numericcallbackstop diagnostic only.'),f,indent=2)
    start=time.perf_counter();proc=None
    try:
        with (OUT/'stdout.log').open('xb') as stdout,(OUT/'stderr.log').open('xb') as stderr:
            proc=subprocess.Popen(command,cwd=ROOT,stdout=stdout,stderr=stderr,creationflags=subprocess.CREATE_NO_WINDOW)
            with (OUT/'owned-process.json').open('x',encoding='utf-8') as f:json.dump(dict(pid=proc.pid,command=command),f,indent=2)
            try:code=proc.wait(timeout=240)
            except subprocess.TimeoutExpired:
                # Only the process we just started and its descendants are owned.
                killed=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(proc.pid),'/T','/F'],capture_output=True,timeout=30,creationflags=subprocess.CREATE_NO_WINDOW)
                (OUT/'timeout-kill.stdout.log').write_bytes(killed.stdout)
                (OUT/'timeout-kill.stderr.log').write_bytes(killed.stderr)
                proc.wait(timeout=30)
                raise
        assert sha(binary)==identity and all(sha(ROOT/x['path'])==x['sha256'] for x in pins)
        if code:raise RuntimeError((OUT/'stdout.log').read_text(errors='replace')+'\n'+(OUT/'stderr.log').read_text(errors='replace'))
        with (OUT/'execution.json').open('x',encoding='utf-8') as f:
            json.dump(dict(status='PASS_SINGLE_PRIVATE_GUARDED_FIRSTFRAME',seconds=time.perf_counter()-start,assemblySha256=identity,sourcePinsStable=True),f,indent=2)
        print('PASS909singleprivatefirstframe;notordinaryinteraction/Titleadoption',flush=True)
        return 0
    except BaseException:
        raw=traceback.format_exc();path=OUT/'failure.json'
        with path.open('x',encoding='utf-8') as f:json.dump(dict(status='FAIL',raw=raw,seconds=time.perf_counter()-start),f,indent=2)
        h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
        h['record_failure'](ROOT,dict(test='909singlefailedfamilycallbackdiagnostic',build=identity,subsystem='native-save-load',classification='Retained secondcallbackattempt;numericstop/opcode/source detail',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=path.relative_to(ROOT).as_posix(),sha256=sha(path))),reg)
        h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
        print(raw,flush=True)
        return 1

if __name__=='__main__':raise SystemExit(main())
