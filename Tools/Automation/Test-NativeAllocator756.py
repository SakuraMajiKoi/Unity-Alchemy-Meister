"""Wrapper zero/success/explicit exception-construction frontiers, synthetic only."""
from pathlib import Path
import hashlib,json,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save756/AllocatorA';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
checks=cases=0;current=None
try:
    model=ROOT/'Tools/Artifacts/Save756/GrowthB/derived-machine.py';mtypes=runpy.run_path(str(model));Machine=mtypes['Machine'];Boundary=mtypes['Boundary'];parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];rows=[];pins=[]
    for ident,addr in [('521ab4d41dd440a2a21944d58cf783cc','00408f40'),('8b3a5cb93ef34e64b8477a11c0c14c81','0040af50')]:
        folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident;d=json.loads((folder/'result.json').read_text());fact=next(f for f in d['acceptance']['functions'] if f['address']==addr);p=folder/'exports'/('function-'+addr+'.txt');assert d['status']=='PASS' and sha(p)==fact['disassembly_sha256'];rows+=parse(p.read_text());pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    for p in (model,Path(__file__)):pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    create('intent.json',dict(pins=pins,scope='Numeric408F40zero/positive-success/null-result and40AF50nullresult stopbefore557F8Cexceptionconstruction. No actualOSallocator/error/unwindexecution.'))
    def check(ok,why):
        global checks
        checks+=1
        if not ok:raise AssertionError(why)
    visited=set()
    for size in (0,1,16,31,32,0x7fffffff,0xfffffffe,0xffffffff):
        for result in (0,0x330000):
            current=dict(size=size,result=result);m=Machine(rows);events=[]
            def allocate(mm):events.append(mm.read(mm.r['ESP']+4,4));return 0,result
            m.hooks[0x55768d]=allocate;old=dict(m.r);sp=m.r['ESP'];fs=m.fs;boundary=None
            try:ret=m.run(0x408f40,(size,),0x100000)
            except Boundary as b:boundary=b.target
            check(events==([size] if size else []),'zero avoids allocation;positive exact request')
            if size and not result:check(boundary==0x557f8c,'explicit allocation-error construction frontier')
            else:
                check(boundary is None and ret==(result if size else 0),'zero/success return')
                check(m.r['ESP']==sp+8 and m.fs==fs and all(m.r[k]==old[k] for k in ('EBX','ESI','EDI','EBP')),'normal wrapper ABI/FS')
            check(all(m.STACK<=a<m.STACK+0x10000 for a in m.writes),'no destination/global write')
            visited.update(m.visited);cases+=1
    current=dict(kind='node-null');m=Machine(rows);m.hooks[0x55768d]=lambda mm:(0,0);boundary=None
    try:m.run(0x40af50,(0x120000,),0x100000)
    except Boundary as b:boundary=b.target
    check(boundary==0x557f8c,'node null allocation explicit exception-construction frontier');check(all(m.STACK<=a<m.STACK+0x10000 for a in m.writes),'null node has no object writes');cases+=1;visited.update(m.visited)
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    create('result.json',dict(status='PASS_SCOPED_ALLOCATOR_FRONTIERS',checks=checks,cases=cases,visitedInstructions=len(visited),visited=[f'{x:08x}' for x in sorted(visited)],scope='Numericzero/successreturns/nullallocationexplicitfrontier;allocationresults synthetic.557F8C/5581E4error/unwind/lifetime notnoopandnotclosed.'))
    print(json.dumps(dict(status='PASS_SCOPED_ALLOCATOR_FRONTIERS',checks=checks,cases=cases)))
except Exception:
    diagnostic=traceback.format_exc();create('result.json',dict(status='FAIL',checks=checks,cases=cases,current=current,diagnostic=diagnostic));print(diagnostic);raise SystemExit(1)
