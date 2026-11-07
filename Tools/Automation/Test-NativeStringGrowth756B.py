"""Normal numeric growth/assignment with explicit synthetic allocator contract."""
from pathlib import Path
import hashlib,json,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save756/GrowthB';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text())
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
checks=cases=0;current=None
try:
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];rows=[];pins=[]
    for ident,address in [('f179960892d54dbd9dcd5a1fa49b034d','00409990'),('0fc27019c4824e7fb3211bb7fcb0776e','0040aa90'),('521ab4d41dd440a2a21944d58cf783cc','00408f40')]:
        folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident;d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
        fact=next(f for f in d['acceptance']['functions'] if f['address']==address);p=folder/'exports'/('function-'+address+'.txt');assert sha(p)==fact['disassembly_sha256'];rows+=parse(p.read_text());pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    module=ROOT/'Tools/Automation/NativeStringRecordMachine756.py';source=module.read_text()
    # Reviewed fixed extension of the same bounded interpreter, retained for audit.
    source=source.replace("'TEST','XOR','AND'):","'TEST','XOR','AND','OR'):").replace("else x^y\n","else x|y if op=='OR' else x^y\n").replace("('TEST','XOR','AND'):","('TEST','XOR','AND','OR'):")
    mark="            elif op in ('INC','DEC'):\n";assert mark in source
    source=source.replace(mark,"            elif op=='SHR':\n                x,y=map(self.get,a);assert 0<y<32;value=x>>y;self.put(a[0],value);self.zf=value==0;self.sf=False;self.cf=bool(x&(1<<(y-1)))\n            elif op=='MUL':\n                value=self.r['EAX']*self.get(v);self.r['EAX']=value&0xffffffff;self.r['EDX']=value>>32;self.cf=self.of=bool(self.r['EDX'])\n"+mark)
    source=source.replace("'JBE','JGE'):","'JBE','JGE','JA'):").replace("'JGE':self.sf==self.of}","'JGE':self.sf==self.of,'JA':not self.cf and not self.zf}")
    with (OUT/'derived-machine.py').open('x',encoding='utf-8') as f:f.write(source)
    ns={};exec(compile(source,'synthetic-growth-machine','exec'),ns);Machine=ns['Machine'];Boundary=ns['Boundary']
    for p in (module,Path(__file__),OUT/'derived-machine.py'):pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    create('intent.json',dict(pins=pins,scope='Numeric409990 capacity/growth andjoined40AA90 initializedsyntheticmemory;Actual408F40wrapper;55768Dallocation/free/copy contracts synthetic. Failure/EHcatch/unwind not emulated. Largecapacities stopbefore55768D;nohugeallocation/nativeCPU/heap/callerpreservation/adoption grant.'))
    def check(ok,why):
        global checks
        checks+=1
        if not ok:raise AssertionError(why)
    def expected(cap,n):
        rounded=n|15
        if rounded>0xfffffffe:return n
        return min(0xfffffffe,cap+cap//2) if cap//2>rounded//3 else rounded
    visited=set();capacities=set();frontiers=0
    # Large arithmetic probes stop at the unknown allocator, before touching buffers.
    for cap in (15,16,31,64,0x7fffffff,0xbfffffff,0xfffffffd,0xfffffffe):
        for n in (16,17,31,32,65,0x7fffffff,0x80000000,0xffffffef,0xfffffff0,0xfffffffe):
            if n<=cap:continue
            current=dict(kind='capacity',old=cap,requested=n);m=Machine(rows);obj=0x100000;m.map(obj,28);m.write(obj+16,4,0);m.write(obj+20,4,cap)
            boundary=None
            try:m.run(0x409990,(n,0),obj)
            except Boundary as e:boundary=e.target
            check(boundary==0x55768d,'explicit allocator frontier');size=m.read(m.r['ESP']+4,4);check(size==expected(cap,n)+1 and m.r['ECX']==size,'independent growth capacity/request/context')
            check(m.read(obj+16,4)==0 and m.read(obj+20,4)==cap,'allocation frontier preserves object')
            visited.update(m.visited);frontiers+=1;cases+=1
    for cap in (15,16,31,64,127):
        for n in (16,17,31,32,65,128,255,256,1023):
            if n<=cap:continue
            for oldlength in sorted({0,1,min(cap,15)}):
                for joined in (False,True):
                    if joined and oldlength:continue # admitted numbered-load route clears logical length first
                    current=dict(kind='growth',old=cap,requested=n,oldlength=oldlength,joined=joined)
                    m=Machine(rows);obj=0x100000;oldheap=0x110000;newheap=0x120000;src=0x130000
                    for a,size in ((obj,28),(oldheap,cap+1),(src,n+1)):m.map(a,size)
                    m.write(obj+16,4,oldlength);m.write(obj+20,4,cap)
                    if cap>=16:m.write(obj,4,oldheap)
                    oldbuf=oldheap if cap>=16 else obj
                    for i in range(oldlength):m.write(oldbuf+i,1,(i*13+7)&255)
                    for i in range(n):m.write(src+i,1,(i*19+29)&255)
                    prior=dict(m.mem);events=[];copies=[];newcap=expected(cap,n)
                    def allocate(mm):
                        size=mm.read(mm.r['ESP']+4,4);assert size==newcap+1 and mm.r['ECX']==size;mm.map(newheap,size);events.append(('allocate',size));return 0,newheap
                    def free(mm):
                        a=mm.read(mm.r['ESP']+4,4);assert a==oldheap;events.append(('free',a));return 0,0
                    def copy(mm):
                        sp=mm.r['ESP'];d,s,count=(mm.read(sp+4+4*i,4) for i in range(3));data=[mm.read(s+i,1) for i in range(count)]
                        for i,b in enumerate(data):mm.write(d+i,1,b)
                        copies.append((d,s,count));return 0,d
                    m.hooks={0x55768d:allocate,0x556960:free,0x556ef0:copy};old=dict(m.r);start=m.r['ESP'];fs=m.fs
                    result=m.run(0x40aa90 if joined else 0x409990,(src,n) if joined else (n,oldlength),obj)
                    final=n if joined else oldlength;expectedbytes=[prior[src+i] for i in range(n)] if joined else [prior[oldbuf+i] for i in range(oldlength)]
                    check(m.read(obj,4)==newheap and m.read(obj+20,4)==newcap and m.read(obj+16,4)==final,'pointer/capacity/length publication')
                    check([m.read(newheap+i,1) for i in range(final)]==expectedbytes and m.read(newheap+final,1)==0,'independent bytes/terminator')
                    check(events==[('allocate',newcap+1)]+([('free',oldheap)] if cap>=16 else []),'allocate before free;inline storage never freed')
                    check(copies==([(newheap,src,n)] if joined else [(newheap,oldbuf,oldlength)] if oldlength else []),'exact old-length copy or saved-source assignment')
                    check(all(m.r[k]==old[k] for k in ('EBX','ESI','EDI','EBP')) and m.r['ESP']==start+12 and m.fs==fs,'normal ABI/FS restoration')
                    if joined:check(result==obj,'joined assignment return')
                    allowed=set(range(obj,obj+4))|set(range(obj+16,obj+24))|set(range(newheap,newheap+newcap+1));check(all(a in allowed or m.STACK<=a<m.STACK+0x10000 for a in m.writes),'bounded object/newheap writes')
                    check(all(m.mem[a]==v for a,v in prior.items() if oldheap<=a<oldheap+cap+1 or src<=a<src+n+1),'source/retired-storage byte preservation under synthetic free')
                    capacities.add(newcap);visited.update(m.visited);cases+=1
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    create('result.json',dict(status='PASS_SCOPED_STRING_GROWTH',checks=checks,cases=cases,allocationFrontiers=frontiers,capacities=sorted(capacities),visitedInstructions=len(visited),visited=[f'{x:08x}' for x in sorted(visited)],scope='Normalnumeric growth/assignment with explicit successful synthetic55768D/free/copy contracts. Actualallocator/errorcatch/unwind/alias/lifetime/wholecallerpreservation notclosed;runtime753Bunchanged.'))
    print(json.dumps(dict(status='PASS_SCOPED_STRING_GROWTH',checks=checks,cases=cases,visitedInstructions=len(visited))))
except Exception:
    diagnostic=traceback.format_exc();create('result.json',dict(status='FAIL',checks=checks,cases=cases,current=current,diagnostic=diagnostic));print(diagnostic);raise SystemExit(1)
