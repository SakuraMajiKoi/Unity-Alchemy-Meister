"""Retain graphics dependency failure and finish independent checks on the same DLL."""
from pathlib import Path
import hashlib,json,runpy,subprocess,sys,time
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save762';HEAD=OUT/'HeadlessA';DEST=OUT/'RemainingA'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
execution=read(HEAD/'execution.json');assert execution['status']=='FAIL' and execution['stages'][-1]['stage']=='observed750'
assert next(s for s in execution['stages'] if s['stage']=='build')['exit']==0
raw=(HEAD/'observed750.stdout.log').read_text()+(HEAD/'observed750.stderr.log').read_text();assert 'Prepared target initialization stage3 HRESULT0x8876086A.' in raw
p=OUT/'observed750-device-failure-A.json';create(p,dict(status='RETAINED_DEVICE_CREATION_FAILURE',raw=raw,
    stdoutSha256=sha(HEAD/'observed750.stdout.log'),stderrSha256=sha(HEAD/'observed750.stderr.log'),
    scope='Shared76212checks/boundary73730checks passed onfresh762DLL. Existing750integration reachedQueryParameters->nativeHALCreateDevice andfailedbeforecallback. No sourcefix/fallback or nativecaller acceptance;cause not established. Continue independent checks on this exact DLL.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save762 observed audio graphics prerequisite',build='762HeadlessA',subsystem='native-render-device',classification='Prepared target device creation failure',normalized_signature='Prepared target stage3 HRESULT0x8876086A',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry);h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
pins=read(HEAD/'intent.json')['sources'];assert all(sha(ROOT/e['path'])==e['sha256'] for e in pins)
assembly=HEAD/'Build/CombatBoundaryProbe.dll';identity=sha(assembly);DEST.mkdir(exist_ok=False);stages=[]
create(DEST/'intent.json',dict(assemblySha256=identity,sourceIntentSha256=sha(HEAD/'intent.json'),scope='Finish onlynot-yet-run preparation/guard checks onexactcompiled762DLL. OriginalHeadlessAfaileddevice stage retained,not changed toPASS. No rebuild,graphics retry or weakened device check.'))
for name,mode in [('preparation733','--native-load-preparation733'),('guard','--canonical-guard567')]:
    dest=DEST/name;dest.mkdir();cmd=['C:/Program Files/dotnet/dotnet.exe',str(assembly),str(ROOT),str(dest),mode];began=time.perf_counter();r=subprocess.run(cmd,cwd=ROOT,capture_output=True,timeout=180)
    for suffix,raw in [('stdout',r.stdout),('stderr',r.stderr)]:
        with (DEST/(name+'.'+suffix+'.log')).open('xb') as f:f.write(raw)
    stages.append(dict(stage=name,command=cmd,exit=r.returncode,seconds=time.perf_counter()-began))
    if r.returncode:create(DEST/'execution.json',dict(status='FAIL',stages=stages));raise RuntimeError('Remaining stage failed;full logs retained:'+name)
    print(r.stdout.decode('utf-8').strip(),flush=True);assert sha(assembly)==identity
assert all(sha(ROOT/e['path'])==e['sha256'] for e in pins)
create(DEST/'execution.json',dict(status='PASS_REMAINING_SCOPED_CHECKS',assemblySha256=identity,stages=stages,sourcePinsStable=True,
    scope='Independentnot-yet-runchecks only;HeadlessAobserved750devicefailure remainsFAIL. ActualUnity/render/audio/B7/adoption/gameplay/performanceacceptance absent.'))
