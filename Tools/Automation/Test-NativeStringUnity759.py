"""Exact fresh Unity/no-graphics saved-string owner fixture; opaque results only."""
from pathlib import Path
import hashlib,json,re,subprocess,sys,time
ROOT=Path(__file__).resolve().parents[2];build,name=sys.argv[1:];assert all(re.fullmatch('[A-Za-z0-9_-]+',v) for v in (build,name));BUILD=ROOT/'Tools/Artifacts/Frontend576'/build;OUT=ROOT/'Tools/Artifacts/Save759'/name;OUT.mkdir(exist_ok=False)
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
identity=read(BUILD/'execution.json');assert identity['status']=='PASS' and not identity['violations'];intent=read(BUILD/'intent.json');pins=intent['sources']+intent['protected'];assert all(sha(ROOT/e['path'])==e['sha256'] for e in pins)
reference=ROOT/'Tools/Artifacts/Save759/HeadlessB/reference759/string-reference759.bin';summary=read(ROOT/'Tools/Artifacts/Save759/HeadlessB/reference759/reference-result759.json');assert summary['status']=='PASS_SCOPED_REFERENCE_STRING_LIFETIME' and summary['slots']==331 and summary['prepared']==329 and summary['protectedRefusals']==2
assert sha(BUILD/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
cmd=[str(BUILD/'Build/KamidoriPort.exe'),'-batchmode','-nographics','-logFile',str(OUT/'Player.log'),'--registered-scene-safety','--canonical-diagnostic-quiet','--native-string759-test',reference.relative_to(ROOT).as_posix(),(OUT/'Probe').relative_to(ROOT).as_posix()]
create('intent.json',dict(command=cmd,buildIdentity=identity,sources=pins,reference=dict(path=reference.relative_to(ROOT).as_posix(),sha256=sha(reference)),timeoutSeconds=240,scope='ActualUnityCP932+PrepareSlot733owners,alladmittedsavedstrings/tails/bounds,independent.NETUnicodehash+rawbyteequivalence,inputbufferzero/otherownermutation/GC/candidateStepFramerefusal. Registeredprotectedframesrefuse. NoTitle/bootstrap/session/resource/audio/GPU/CG/voice/thumbnailview/globalinput/desktopcapture or savewriting.'))
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0;process=None;began=time.monotonic();status='FAIL_LAUNCH';code=None;detail=None
try:
    with (OUT/'stdout.log').open('wb') as stdout,(OUT/'stderr.log').open('wb') as stderr:
        process=subprocess.Popen(cmd,cwd=ROOT,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=stdout,stderr=stderr);create('owned-process.json',dict(pid=process.pid))
        try:code=process.wait(timeout=240)
        except subprocess.TimeoutExpired:
            status='FAIL_TIMEOUT';retired=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(process.pid),'/T','/F'],capture_output=True,timeout=20);(OUT/'owned-cleanup.log').write_bytes(retired.stdout+retired.stderr);process.wait(timeout=20)
        if code is not None:
            result=read(OUT/'Probe/result.json');log=(OUT/'Player.log').read_text(encoding='utf-8-sig',errors='replace')
            valid=code==0 and result['status']=='PASS_SCOPED_UNITY_STRING_LIFETIMES' and result['slots']==summary['slots'] and result['prepared']==summary['prepared'] and result['protectedRefusals']==summary['protectedRefusals'] and result['checkedCells']==summary['checkedCells'] and result['codec']=='I18N.CJK.CP932' and result['engine']=='6000.5.8f1' and not result['shippingLoad'] and not result['shippingWrites'] and 'LEGACY_GAMEPAD_STARTUP' not in log and 'CANONICAL_TITLE_LOAD737_PRIVATE' not in log and 'NATIVE_STRING759_RESULT' in log
            status='PASS_SCOPED_UNITY_STRING_LIFETIMES' if valid else 'FAIL_DIFFERENT_RESULT';detail=result
except Exception as error:detail=dict(error=type(error).__name__+':'+str(error));status='FAIL_EXCEPTION'
finally:
    if process is not None and process.poll() is None:
        retired=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(process.pid),'/T','/F'],capture_output=True,timeout=20);(OUT/'owned-final-cleanup.log').write_bytes(retired.stdout+retired.stderr);process.wait(timeout=20)
    changed=[e['path'] for e in pins if sha(ROOT/e['path'])!=e['sha256']]
    if changed or sha(reference)!=read(OUT/'intent.json')['reference']['sha256']:status='FAIL_PIN_CHANGED'
    captures=[p.relative_to(OUT).as_posix() for p in OUT.rglob('*.png')]
    if captures:status='FAIL_CAPTURE_POLICY'
    create('execution.json',dict(status=status,exit=code,seconds=time.monotonic()-began,ownedProcessRetired=process is None or process.poll() is not None,changedPins=changed,captures=captures,result=detail,scope='ActualUnityVMstringintegrationonly;no resumedgameplay/resource/audio/render/adoption/performanceacceptance.'))
print(json.dumps(dict(status=status,artifacts=OUT.relative_to(ROOT).as_posix(),result=detail)))
sys.exit(0 if status.startswith('PASS_') else 1)
