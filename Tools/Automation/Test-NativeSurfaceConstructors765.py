"""Pinned numeric constructor chains; synthetic opaque buffers, no native execution."""
from pathlib import Path
import hashlib,json,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save765/ConstructorsA'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
    Machine=runpy.run_path(str(ROOT/'Tools/Automation/NativeStringRecordMachine756.py'))['Machine']
    rows=[];pins=[]
    for job,addresses in [('ae9dcafb3f384a28a4d94db174aeec6b',['004034c0']),('91ed0f7238ff424698b42ca6582d52dd',['0046af00','004334f0'])]:
        base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/job;result=json.loads((base/'result.json').read_text())
        assert result['status']=='PASS' and result['process']['active_processes_after']==0
        for address in addresses:
            f=next(f for f in result['acceptance']['functions'] if f['address']==address);p=base/'exports'/('function-'+address+'.txt')
            assert sha(p)==f['disassembly_sha256'];rr=parse(p.read_text());assert len(rr)==f['instructions'];rows.extend(rr)
            pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    checks=cases=0;visited=set()
    def check(ok,why):
        nonlocal checks
        checks+=1
        if not ok:raise AssertionError(why)
    values=(0,1,0x7fffffff,0x80000000,0xffffffff,0x13579bdf)
    for entry,size,vtable in [(0x4034c0,8,0x574848),(0x46af00,0x450,0x57e420),(0x4334f0,0x460,0x5782b4)]:
      for renderer in values:
       for slot in values:
        m=Machine(rows);owner=0x100010;m.map(owner-16,size+32)
        expected={0:vtable,4:0x5c7bc0}
        if entry!=0x4034c0:
            expected.update({0x438:renderer,0x408:slot,0x40c:0,0x43c:0,0x440:0,0x444:0,0x448:0,0x44c:0})
        if entry==0x4334f0:expected.update({0x450:0,0x454:0,0x458:0})
        before=dict(m.mem);saved=dict(m.r);sp=m.r['ESP'];fs=m.fs
        args=() if entry==0x4034c0 else (renderer,slot)
        result=m.run(entry,args,owner)
        expected_bytes={owner+offset+i:b for offset,v in expected.items() for i,b in enumerate(v.to_bytes(4,'little'))}
        check(result==owner,'constructor returns exact receiver')
        check(m.r['ESP']==sp+4+4*len(args),'exact native callee cleanup')
        check(m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'FS and nonvolatile preservation')
        check(all(m.mem[a]==v for a,v in expected_bytes.items()),'named fields, raw arguments and exact vtable')
        check(all(m.mem[a]==before[a] for a in range(owner-16,owner+size+16) if a not in expected_bytes),'all uninitialized bytes and redzones remain opaque')
        check(m.writes <= set(expected_bytes)|set(range(m.STACK,m.STACK+0x10000)),'writes limited to documented object bytes and stack')
        check(m.calls==([] if entry==0x4034c0 else [0x4034c0] if entry==0x46af00 else [0x46af00,0x4034c0]),'full constructor chain, no opaque helper hooks')
        cases+=1;visited.update(m.visited)
    create('result.json',dict(status='PASS_SCOPED_SURFACE_CONSTRUCTORS',checks=checks,cases=cases,visitedInstructions=len(visited),sources=pins,scope='Normal constructor returns with all six-by-six raw argument patterns and opaque A5 bytes/redzones. Full three-function numeric chain, no API/helper hooks. Does not prove allocator failure, exception unwind, reporter initialization/lifetime, GPU resources, upload/destruction, native CPU execution or runtime load acceptance.'))
    print(json.dumps(dict(status='PASS_SCOPED_SURFACE_CONSTRUCTORS',checks=checks,cases=cases,visitedInstructions=len(visited))))
if __name__=='__main__':
    OUT.mkdir(exist_ok=False)
    try:main()
    except BaseException:
        raw=traceback.format_exc();create('failure.json',dict(status='FAIL',raw=raw));h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='Save765 native surface constructors',build='numeric-only',subsystem='native-save-load',classification='Restricted numeric fixture failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw,flush=True);raise SystemExit(1)
