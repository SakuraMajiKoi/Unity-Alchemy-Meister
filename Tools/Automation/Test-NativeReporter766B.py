"""Numeric reporter constructor/default and explicit callback/log contracts, no OS or strings."""
from pathlib import Path
import hashlib,json,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save766/ReporterB';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];Machine=runpy.run_path(str(ROOT/'Tools/Automation/NativeStringRecordMachine756.py'))['Machine'];graph=json.loads((OUT.parent/'restoration-graph-O.json').read_text());rows=[];pins=[]
    for address in ('004034c0','004034e0','00476650','00431c00'):
        source=next(n['source'] for n in graph['nodes'] if n['address']==address);p=ROOT/source['path'];assert sha(p)==source['sha256'];rows.extend(parse(p.read_text()));pins.append(dict(path=source['path'],sha256=sha(p)))
    for job,address in [('d918a142ff6c4fc995a8bee8d87c60a2','004765a0'),('4461c793c72c490486a33458eab28938','00431b60')]:
        base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/job;p=base/'exports'/('function-'+address+'.txt');d=json.loads((base/'result.json').read_text());f=next(f for f in d['acceptance']['functions'] if f['address']==address);assert d['status']=='PASS' and sha(p)==f['disassembly_sha256'];rows.extend(parse(p.read_text()));pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    checks=cases=0;visited=set();reporter=0x5c7bc0;obj=0x100000;data=0x300000
    def check(ok,why):
        nonlocal checks
        checks+=1
        if not ok:raise AssertionError(why)
    for handle in (0xffffffff,0x1234):
     for flag in (0,1,0xffffffff):
      for callbackResult in (0,1,0xffffffff):
        m=Machine(rows);m.map(reporter,0x424);m.map(obj,8);fs=m.fs;sp=m.r['ESP'];saved=dict(m.r);before=dict(m.mem)
        m.run(0x4765a0,(),reporter)
        expected={reporter+off+i:b for off,v in [(0,0x57f76c),(4,0xffffffff),(0x420,0)] for i,b in enumerate(v.to_bytes(4,'little'))}
        check(all(m.mem[a]==v for a,v in expected.items()),'derived/base ctor initialize exact vtable/invalid handle/disabled callback flag')
        check(all(m.mem[a]==before[a] for a in range(reporter,reporter+0x424) if a not in expected),'ctor leaves callback slot/buffer/other bytes opaque')
        check(m.r['ESP']==sp+4 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'constructor normal ABI')
        m.run(0x4034c0,(),obj);check(m.read(obj+4,4)==reporter,'base object points to same global reporter')
        # Default fresh reporter has invalid handle/flag0: no callback, message
        # dereference or file call, even with an intentionally unmapped message.
        callerSp=m.r['ESP'];m.run(0x4034e0,(0xdead1234,),obj)
        check(m.r['ESP']==callerSp+8 and m.read(reporter+0x410,4)==0xa5a5a5a5 and m.read(reporter+0x420,4)==0,'fresh default report needs no message bytes/callback and does not initialize opaque slot')
        m.map(data,3)
        for i,b in enumerate(bytes([0x80,0xff,0])):m.write(data+i,1,b)
        m.write(reporter+4,4,handle);m.write(reporter+0x410,4,0x700001);m.write(reporter+0x420,4,flag);m.map(0x57420c,4);m.write(0x57420c,4,0x700002);events=[]
        def callback(mm):
            check(mm.read(mm.r['ESP']+4,4)==data and mm.read(reporter+0x420,4)==flag,'callback receives same opaque pointer before flag mutation');events.append('callback');return 4,callbackResult
        def write(mm):
            a=[mm.read(mm.r['ESP']+4+4*i,4) for i in range(5)]
            check(a[:3]==[handle,data,2] and a[4]==0,'logger explicit synthetic WriteFile handle/source/byte length')
            check(mm.read(reporter+0x420,4)==flag,'flag clears after logging, not before')
            mm.write(a[3],4,2);events.append('log');return 20,1
        m.hooks={0x700001:callback,0x700002:write};callerSp=m.r['ESP'];saved=dict(m.r);objectBefore=bytes(m.mem[obj+i] for i in range(8));m.run(0x4034e0,(data,),obj)
        shouldLog=flag==0 or callbackResult==0;expectedEvents=(['callback'] if flag else [])+(['log'] if shouldLog and handle!=0xffffffff else [])
        check(events==expectedEvents,'callback result controls log fallthrough and nonzero skips it')
        check(m.read(reporter+0x420,4)==(0 if flag and callbackResult==0 else flag),'zero callback result clears flag, nonzero preserves it')
        check(m.r['ESP']==callerSp+8 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'whole object-report chain normal ABI')
        check(bytes(m.mem[obj+i] for i in range(8))==objectBefore and bytes(m.mem[data+i] for i in range(3))==bytes([0x80,0xff,0]),'base object and raw synthetic message bytes unchanged')
        allowed=set(range(m.STACK,m.STACK+0x10000))|set(range(reporter+0x420,reporter+0x424));check(m.writes<=allowed,'normal numeric chain writes only stack and explicit reporter flag')
        cases+=1;visited.update(m.visited)
    create('result.json',dict(status='PASS_SCOPED_REPORTER_CHAIN',checks=checks,cases=cases,visitedInstructions=len(visited),sources=pins,scope='Normal numeric ctor and object->reporter->callback/log chain,18synthetic handle/flag/result combinations,opaque untouched bytes/default unmapped message safety. Callback and WriteFile are explicit synthetic contracts,not realOS/reentrant/throwing callback/CRT startup/handle lifecycle/native preservation/private canonical failure isolation. R14 remainsunfinished.'))
    print(json.dumps(dict(status='PASS_SCOPED_REPORTER_CHAIN',checks=checks,cases=cases,visitedInstructions=len(visited))))
if __name__=='__main__':
    OUT.mkdir(exist_ok=False)
    try:main()
    except BaseException:
        raw=traceback.format_exc();create('failure.json',dict(status='FAIL',raw=raw));h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='Save766 native reporter chain',build='numeric-only',subsystem='native-save-load',classification='Restricted numeric fixture failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw,flush=True);raise SystemExit(1)
