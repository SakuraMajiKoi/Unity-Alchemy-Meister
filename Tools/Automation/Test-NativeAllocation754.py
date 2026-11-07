"""Bounded normal allocation projection with explicit API/error boundaries."""
from pathlib import Path
import hashlib,json,re,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save754/AllocationB';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
checks=cases=0
try:
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];code={};pins=[]
    for ident,address in [('a860620fa8714201abf01669cc25bccc','00556878'),('7010a6522beb49528b280b300d467069','0055c713')]:
        folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident;d=json.loads((folder/'result.json').read_text(encoding='utf-8'));assert d['status']=='PASS' and d['process']['active_processes_after']==0
        f=next(x for x in d['acceptance']['functions'] if x['address']==address);p=folder/'exports'/('function-'+address+'.txt');assert sha(p)==f['disassembly_sha256']
        for a,op,v in parse(p.read_text(encoding='utf-8')):code[int(a,16)]=(op,v)
        pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    pins.append(dict(path=Path(__file__).relative_to(ROOT).as_posix(),sha256=sha(Path(__file__))))
    create('intent.json',dict(sources=pins,scope='Numericnormalwrapper/allocator instructions;HeapAllocisexplicitstdcallsyntheticAPIresult,notactualallocation. Knownheapnonnull is a precondition,not an observed nativevalue. Unknownerror/init/handler/TLS callsstop.'))
    ordered=sorted(code);nexts={a:b for a,b in zip(ordered,ordered[1:])}
    class Boundary(Exception):
        def __init__(self,target):self.target=target
    class Model:
        def __init__(self,size,heap,result,policy):
            self.r={k:0x11110000+i*0x101 for i,k in enumerate(('EAX','EBX','ECX','EDX','ESI','EDI','EBP','ESP'))};self.r['ESP']=0x200800
            self.initial=dict(self.r);self.mem={0x200800:0xffffffff,0x200804:size,0x5cd5e0:heap,0x5cd688:policy,0x57417c:0x730000};self.api=[];self.result=result;self.calls=[];self.visited=set();self.cf=self.zf=False
        def address(self,x):
            x=x[x.index('[')+1:x.index(']')].replace(' ','');terms=x.split('+');return sum(self.r[t] if t in self.r else int(t,16) for t in terms)&0xffffffff
        def get(self,x):
            if x in self.r:return self.r[x]
            if '[' in x:return self.mem[self.address(x)]
            return int(x,16)&0xffffffff
        def put(self,x,v):
            if x not in self.r:raise AssertionError('Unexpectednonstackwritedestination:'+x)
            self.r[x]=v&0xffffffff
        def push(self,x):self.r['ESP']-=4;self.mem[self.r['ESP']]=x
        def pop(self):x=self.mem[self.r['ESP']];self.r['ESP']+=4;return x
        def run(self):
            pc=0x556878
            for _ in range(200):
                self.visited.add(pc);op,v=code[pc];following=nexts.get(pc);args=v.split(',')
                if op=='MOV':self.put(args[0],self.get(args[1]))
                elif op=='PUSH':self.push(self.get(v))
                elif op=='POP':self.put(v,self.pop())
                elif op in ('CMP','TEST'):
                    a,b=map(self.get,args);self.cf=op=='CMP' and a<b;self.zf=(a==b if op=='CMP' else (a&b)==0)
                elif op in ('SUB','ADD'):
                    a,b=map(self.get,args);value=a-b if op=='SUB' else a+b;self.cf=a<b if op=='SUB' else value>0xffffffff;self.zf=(value&0xffffffff)==0;self.put(args[0],value)
                elif op in ('XOR','INC'):
                    value=self.get(args[0])^self.get(args[1]) if op=='XOR' else self.get(v)+1;self.put(args[0],value);self.zf=(value&0xffffffff)==0
                elif op=='LEAVE':self.r['ESP']=self.r['EBP'];self.r['EBP']=self.pop()
                elif op in ('JMP','JA','JNZ','JZ'):
                    if op=='JMP' or op=='JA' and not self.cf and not self.zf or op=='JNZ' and not self.zf or op=='JZ' and self.zf:following=self.get(v)
                elif op=='CALL':
                    target=self.get(v);self.calls.append(target)
                    if target==0x55c713:self.push(following);following=target
                    elif target==0x730000:
                        sp=self.r['ESP'];self.api.append(tuple(self.mem[sp+4*k] for k in range(3)));self.r['EAX']=self.result;self.r['ESP']+=12
                    else:raise Boundary(target)
                elif op=='RET':
                    following=self.pop()
                    if following==0xffffffff:return
                else:raise AssertionError('Unadmittednumericopcode:'+op)
                pc=following
            raise AssertionError('Syntheticallocationlimit')
    def check(yes,why):
        global checks
        checks+=1
        if not yes:raise AssertionError(why)
    outcomes={};visited=set()
    for size in (0,1,4,28,32768,17607428,0x7fffffff,0xffffffe0,0xffffffe1,0xffffffff):
        for heap in (0,0x12340000):
            for result in (0,0x330000):
                for policy in (0,1):
                    m=Model(size,heap,result,policy);boundary=None
                    try:m.run()
                    except Boundary as b:boundary=b.target
                    expected=0x55848f if size>0xffffffe0 else 0x566e2b if heap==0 else (0x55848f if policy else 0x55e2a1) if result==0 else None
                    check(boundary==expected,'exactnormalreturn/oversize/heapinit/nullfailure boundary')
                    check(m.api==([] if size>0xffffffe0 or not heap else [(heap,0,max(size,1))]),'actualHeapAllocargumentorder/zero-to-one/flagszero')
                    if expected is None:
                        check(m.r['EAX']==result and m.r['ESP']==m.initial['ESP']+4,'normalreturnpointer/cdeclstack')
                        check(all(m.r[k]==m.initial[k] for k in ('EBX','ESI','EDI','EBP')),'normalcallee-preservedregisters')
                        check(m.calls==[0x55c713,0x730000],'successfulfirstallocation skipsnewhandler/error/TLS callbacks')
                    visited.update(m.visited);cases+=1;key='return' if boundary is None else f'{boundary:08x}';outcomes[key]=outcomes.get(key,0)+1
    assert all(sha(ROOT/x['path'])==x['sha256'] for x in pins)
    create('result.json',dict(status='PASS_SCOPED_ALLOCATION',checks=checks,cases=cases,outcomes=outcomes,visitedInstructions=len(visited),scope='Normalnumericwrapper/allocatorABI+actualargumentorder,withsyntheticHeapAllocreturn. Successdoesnotexecuteerror/newhandler/TLSbranch. Missingheap/oversize/nullallocationstopat explicitunprovedboundary. Noactualheapallocation/physicalalias/heapinitialization/nativeerror/RNG/clock/B7/adoption acceptance.'))
    print(json.dumps(dict(status='PASS_SCOPED_ALLOCATION',checks=checks,cases=cases,outcomes=outcomes)))
except Exception:
    diagnostic=traceback.format_exc();create('result.json',dict(status='FAIL',checks=checks,cases=cases,diagnostic=diagnostic));(OUT/'failure.txt').write_text(diagnostic,encoding='utf-8');print(diagnostic);raise SystemExit(1)
