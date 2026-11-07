"""Run exact frozen764 DLL in approved normal context; hidden private graphics only."""
from pathlib import Path
import hashlib,json,subprocess,time
ROOT=Path(__file__).resolve().parents[2];HEAD=ROOT/'Tools/Artifacts/Save764/HeadlessA';OUT=ROOT/'Tools/Artifacts/Save764/NormalA';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
assert read(HEAD/'execution.json')['status']=='PASS_SCOPED_READTEXT_METADATA_OWNERS';pins=read(HEAD/'intent.json')['sources'];assert all(sha(ROOT/e['path'])==e['sha256'] for e in pins)
assembly=HEAD/'Build/CombatBoundaryProbe.dll';identity=sha(assembly);assert identity==read(HEAD/'execution.json')['assemblySha256']
create('intent.json',dict(assemblySha256=identity,scope='Twoalreadycompiled764DLLregressions in normal-usergraphicscontext:750privateSound/graphics/B7guard and606ownedno-text/no-image scenarios with exactread-text reference/foreign-owner refusal. Hidden,ownedtimeouts,game-ownedrasteronly;no globalinput/focus/desktopcapture/protectedcontent/savewriting/nativegameprocess. No rebuild.',sourceIntentSha256=sha(HEAD/'intent.json')))
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0;stages=[]
for name,mode,result in [('observed750','--native-observed-audio750','observed750.json'),('scenario606','--scenario-stages606','canonical-scenario-stages606.json')]:
    dest=OUT/name;dest.mkdir();cmd=['C:/Program Files/dotnet/dotnet.exe',str(assembly),str(ROOT),str(dest),mode];began=time.monotonic();process=None;code=None;timedout=False
    try:
        process=subprocess.Popen(cmd,cwd=ROOT,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=subprocess.PIPE,stderr=subprocess.PIPE)
        create(name+'-owned-process.json',dict(pid=process.pid,command=cmd))
        try:stdout,stderr=process.communicate(timeout=180)
        except subprocess.TimeoutExpired:
            cleanup=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(process.pid),'/T','/F'],capture_output=True,timeout=20);(OUT/(name+'-cleanup.log')).write_bytes(cleanup.stdout+cleanup.stderr);stdout,stderr=process.communicate(timeout=20);timedout=True
        (OUT/(name+'.stdout.log')).write_bytes(stdout);(OUT/(name+'.stderr.log')).write_bytes(stderr);code=process.returncode
    finally:
        if process is not None and process.poll() is None:
            cleanup=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(process.pid),'/T','/F'],capture_output=True,timeout=20);(OUT/(name+'-final-cleanup.log')).write_bytes(cleanup.stdout+cleanup.stderr);process.wait(timeout=20)
    stages.append(dict(stage=name,exit=code,timeout=timedout,seconds=time.monotonic()-began,ownedProcessRetired=process is None or process.poll() is not None))
    if code!=0 or timedout:create('execution.json',dict(status='FAIL',stages=stages));raise RuntimeError('Full diagnostic retained:'+name)
    stages[-1]['result']=read(dest/result);assert stages[-1]['result']['status'].startswith('PASS')
    print(name+': '+str(stages[-1]['result']['checks'])+' checks PASS',flush=True)
assert all(sha(ROOT/e['path'])==e['sha256'] for e in pins) and sha(assembly)==identity
create('execution.json',dict(status='PASS_SCOPED_NORMAL_CONTEXT_OWNERS',assemblySha256=identity,sourcePinsStable=True,stages=stages,scope='Device-dependent componentregressions only;notUnity or fullnative/B7/adoption/resumed-gameplay/performance acceptance.'))
