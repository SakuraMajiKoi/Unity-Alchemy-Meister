"""Exact compiled762 regression in approved normal-user context; no build/retry loop."""
from pathlib import Path
import hashlib,json,subprocess,time,runpy
ROOT=Path(__file__).resolve().parents[2];HEAD=ROOT/'Tools/Artifacts/Save762/HeadlessA';OUT=ROOT/'Tools/Artifacts/Save762/ObservedNormalA'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
OUT.mkdir(exist_ok=False);pins=read(HEAD/'intent.json')['sources'];assert all(sha(ROOT/e['path'])==e['sha256'] for e in pins)
assembly=HEAD/'Build/CombatBoundaryProbe.dll';identity=sha(assembly);assert read(HEAD/'execution.json')['stages'][-1]['stage']=='observed750'
probe=OUT/'Probe';probe.mkdir();cmd=['C:/Program Files/dotnet/dotnet.exe',str(assembly),str(ROOT),str(probe),'--native-observed-audio750']
create(OUT/'intent.json',dict(command=cmd,assemblySha256=identity,sources=pins,timeoutSeconds=180,
    scope='Approvednormal-usercontext forpreviouslycompiledexact762DLL. Existing observed750privateSound/graphics/12instructioncallback/B7guard regression;no globalinput/focus/desktopcapture/protectedscene/voiceoutput/originalprocess/savewrite/adoption. Device-dependentverification only,notnewruntimechange or nativepreservation.'))
# Preserve the earlier Editor preflight refusal; it did not launch a build.
p=ROOT/'Tools/Artifacts/Frontend576/CodexLoad762A';preflight=read(p/'preflight.json');assert preflight['status']=='BLOCKED_CONTEXT' and not read(p/'execution.json')['editorLaunched']
q=ROOT/'Tools/Artifacts/Save762/unity-context-refusal-A.json';create(q,dict(status='RETAINED_CONTEXT_REFUSAL',preflight=preflight,executionSha256=sha(p/'execution.json'),scope='SandboxWMIrefused;Editorneverlaunched,no compiledUnitybinary accepted. Requestnormal-usercontext underworkspace rule112,noactivationchange.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save762 Unity context preflight',build='762UnityApreflight',subsystem='Unity-build-context',classification='Sandbox read-only WMI context denied before Editor',normalized_signature='Unity preflight BLOCKED_CONTEXT WMI denied',raw_signature=json.dumps(preflight),evidence=dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q))),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
began=time.monotonic();process=None;status='FAIL_LAUNCH';code=None;detail=None
try:
    process=subprocess.Popen(cmd,cwd=ROOT,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=subprocess.PIPE,stderr=subprocess.PIPE)
    create(OUT/'owned-process.json',dict(pid=process.pid))
    try:stdout,stderr=process.communicate(timeout=180)
    except subprocess.TimeoutExpired:
        cleanup=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(process.pid),'/T','/F'],capture_output=True,timeout=20)
        (OUT/'owned-cleanup.log').write_bytes(cleanup.stdout+cleanup.stderr);stdout,stderr=process.communicate(timeout=20);status='FAIL_TIMEOUT'
    (OUT/'stdout.log').write_bytes(stdout);(OUT/'stderr.log').write_bytes(stderr);code=process.returncode
    if code==0:
        detail=read(probe/'observed750.json');assert detail['status']=='PASS_SCOPED' and detail['checks']==2615
        status='PASS_SCOPED_OBSERVED_GRAPH_NORMAL_CONTEXT'
    elif status!='FAIL_TIMEOUT':status='FAIL_REGRESSION'
finally:
    if process is not None and process.poll() is None:
        cleanup=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(process.pid),'/T','/F'],capture_output=True,timeout=20)
        (OUT/'owned-final-cleanup.log').write_bytes(cleanup.stdout+cleanup.stderr);process.wait(timeout=20)
    changed=[e['path'] for e in pins if sha(ROOT/e['path'])!=e['sha256']]
    if changed or sha(assembly)!=identity:status='FAIL_PIN_CHANGED'
    create(OUT/'execution.json',dict(status=status,exit=code,seconds=time.monotonic()-began,assemblySha256=identity,
        changedPins=changed,ownedProcessRetired=process is None or process.poll() is not None,result=detail,
        scope='Exact762componentDLL normal-context regression only;notactualUnitygameplay/nativepreservation/B7/adoption/performanceacceptance. Original restricted-contextfailure retained.'))
print(json.dumps(dict(status=status,result=detail)))
if not status.startswith('PASS_'):raise RuntimeError('Normalcontextregressionfailed;fulloutput retained.')
