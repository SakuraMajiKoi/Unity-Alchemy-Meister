"""Numeric431C00 log receiver with synthetic byte arrays/WriteFile; no actual log I/O."""
from pathlib import Path
import hashlib,json,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save765/ErrorLogA';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/91ed0f7238ff424698b42ca6582d52dd/exports/function-00431c00.txt'
    d=json.loads((p.parent.parent/'result.json').read_text());f=next(f for f in d['acceptance']['functions'] if f['address']=='00431c00');assert d['status']=='PASS' and sha(p)==f['disassembly_sha256']
    rows=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'](p.read_text());ns=runpy.run_path(str(ROOT/'Tools/Automation/NativeStringRecordMachine756.py'));Machine=ns['Machine'];checks=cases=0;visited=set()
    def check(ok,why):
        nonlocal checks
        checks+=1
        if not ok:raise AssertionError(why)
    for handle in (0xffffffff,0,0x1234):
      for raw in (b'\0',b'A\0',bytes([0x80,0xff,0,0x41]),bytes([0x41])*2048+b'\0'):
       for success in (False,True):
        m=Machine(rows);owner=0x100000;data=0x300000;m.map(owner,8);m.write(owner+4,4,handle);m.map(data,len(raw))
        for i,b in enumerate(raw):m.write(data+i,1,b)
        m.map(0x57420c,4);m.write(0x57420c,4,0x700000);events=[];saved=dict(m.r);sp=m.r['ESP'];fs=m.fs
        def write_(mm):
            a=[mm.read(mm.r['ESP']+4+4*i,4) for i in range(5)];check(a[0]==handle and a[1]==data and a[2]==raw.index(0) and a[4]==0,'exact handle/bytes/strlen/not-overlapped arguments')
            check(a[3]==sp+4,'bytesWritten is caller argument stack slot,not liveowner')
            mm.write(a[3],4,a[2] if success else 0);events.append(a[:3]);return 20,int(success)
        m.hooks={0x700000:write_};m.run(0x431c00,(data,),owner)
        check(len(events)==int(handle!=0xffffffff),'only invalid-handle sentinel suppresses writes')
        check(m.r['ESP']==sp+8 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'normal-return stack/FS/nonvolatile preservation')
        check(all(m.STACK<=a<m.STACK+0x10000 for a in m.writes),'receiver and source bytes are not rewritten')
        check(bytes(m.mem[data+i] for i in range(len(raw)))==raw,'whole opaque synthetic input unchanged')
        cases+=1;visited.update(m.visited)
    create('result.json',dict(status='PASS_SCOPED_ERROR_LOG_RECEIVER',checks=checks,cases=cases,visitedInstructions=len(visited),source=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)),
        scope='431C00normal invalid/otherhandle branches,byte strlen/embeddedNUL/highbytes andWriteFileargument/return/stack effects only. WriteFileisexplicit synthetic contract,not actualfilelogging/OSfailure/unwind/handleownerinitialization/retirement/callbackbehavior/nativepreservation. No game strings or protected text inspected;R04/X10/error-owner dependency remains.'))
    print(json.dumps(dict(status='PASS_SCOPED_ERROR_LOG_RECEIVER',checks=checks,cases=cases,visitedInstructions=len(visited))),flush=True)
if __name__=='__main__':
    OUT.mkdir(exist_ok=False)
    try:main()
    except BaseException:
        raw=traceback.format_exc();create('failure.json',dict(status='FAIL',raw=raw));h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='Save765 native error log receiver',build='numeric-only',subsystem='native-save-load',classification='Restricted numeric fixture failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw,flush=True);raise SystemExit(1)
