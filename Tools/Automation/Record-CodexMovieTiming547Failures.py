"""Retain and register setup failures; do not infer runtime defects."""
from pathlib import Path
import json,hashlib,subprocess,sys
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
cases=[('NativeMovieTiming547','execution.stderr.log','Native helper shell prerequisite','Windows PowerShell child could not resolve Get-FileHash; no compilation', 'Get-FileHash CommandNotFoundException'),
 ('CodexMovieTiming547B','build.log','Managed isolated build configuration','isolated BaseIntermediateOutputPath includes historical project obj assembly attributes','CS0579 duplicate generated assembly attributes; runner also stopped with WindowsPath subscript TypeError before result write'),
 ('CodexMovieTiming547D','build.log','Managed isolated build configuration','encoded semicolon exclusion did not remove historical project obj generated attributes','CS0579 duplicate generated assembly attributes; two-pattern encoded exclude ineffective')]
for dirname,log,test,signature,raw in cases:
    d=a/dirname;p=d/log
    ev=dict(test=test,build=None,subsystem='C020 movie telemetry setup',classification='build/setup failure; no integration execution',normalized_signature=signature,raw_signature=raw,evidence=dict(path=p.relative_to(r).as_posix(),sha256=sha(p)),measurements=dict(exitCode=1,integrationExecuted=False),manifests=[])
    path=d/'failure-event.json';save(path,ev)
    p=subprocess.run([sys.executable,str(r/'Tools/Automation/Workflow-Hygiene.py'),'record-failure','--input',str(path)],capture_output=True,text=True)
    (d/'failure-registration.txt').write_text(p.stdout+p.stderr,encoding='utf-8');assert p.returncode==0,p.stdout+p.stderr
    print(dirname+': '+p.stdout.strip())
# Reconstruct the first runner source by exact reverse patch, and verify its recorded identity.
d=a/'CodexMovieTiming547B';old=(a/'CodexMovieTiming547D/runner.before.py').read_bytes()
old=old.replace(b'CodexMovieTiming547D',b'CodexMovieTiming547B').replace(b" '-p:DefaultItemExcludes=**/bin/**%3B**/obj/**',",b'').replace(b"sha(r/x['path'])",b"sha(r[x['path']])")
intent=json.loads((d/'intent.json').read_text(encoding='utf-8'));expected=next(x['sha256'] for x in intent['sources'] if x['path'].endswith('Build-CodexMovieTiming547Managed.py'))
assert hashlib.sha256(old).hexdigest()==expected
with (d/'runner.before.py').open('xb') as f:f.write(old)
save(d/'execution-recovery.json',dict(status='BUILD_FAILED_RUNNER_RESULT_FAILED',buildExit=1,buildLog='build.log',resultFailure="TypeError: 'WindowsPath' object is not subscriptable",sourceRecovery='Exact original runner bytes reconstructed by reverse patch and matched to pre-build intent SHA256; no stale assembly executed.',recordedAtRecovery=True))
