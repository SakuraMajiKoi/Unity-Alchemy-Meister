"""Numeric warm-thread lookup/heap creation with explicit synthetic APIs."""
from pathlib import Path
import hashlib,json,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save755/ThreadHeapA';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8'))
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
checks=cases=0;current=None
try:
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];code={};pins=[]
    for ident,wanted in [('e33482cc3d154746a2e78a127504b949',('0055da96','00568b19','0055a4b4')),('9a576e181da241dcbbb45008fb142e9b',('0055d971',))]:
        folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident;d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
        for f in d['acceptance']['functions']:
            if f['address'] not in wanted:continue
            p=folder/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256']
            for a,op,v in parse(p.read_text(encoding='utf-8')):code[int(a,16)]=(op,v)
            pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    meta=ROOT/'Tools/Artifacts/Save755/fixed-thread-metadata-A.json';names={int(x['iat'],16):x['symbol'] for x in read(meta)['imports']}
    for p in (meta,Path(__file__),ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'):pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    create('intent.json',dict(sources=pins,scope='Numeric55DA96+55D971warmlookup/cachefill;568B19heapcreationand55A4B4callerfragment. ExplicitAPIresult/state model,not liveTLS/heap. Startup55DC58/newPTD5604F1/fatal55A417stopexplicitly;no fullCRTstartup/nativepreservation grant.'))
    ordered=sorted(code);following={a:b for a,b in zip(ordered,ordered[1:])};api={name:0x710000+i*0x100 for i,name in enumerate(sorted(set(names.values())|{'FlsGetValue'}))};reverse={v:k for k,v in api.items()}
    class Boundary(Exception):
        def __init__(self,target):self.target=target
    class Model:
        def __init__(self,mode,cached,ptd,error,heapResult):
            self.r={k:0x11110000+i*0x101 for i,k in enumerate(('EAX','EBX','ECX','EDX','ESI','EDI','EBP','ESP'))};self.r['ESP']=0x200800;self.initial=dict(self.r)
            self.lookup=api['FlsGetValue' if mode=='fls' else 'TlsGetValue'];self.cache=self.lookup if cached else 0;self.ptd=ptd;self.error=error;self.heapResult=heapResult
            self.mem={0x200800:0xffffffff,0x5c6830:7,0x5c6834:9,0x5cc9f0:0x12345678,**{a:api[n] for a,n in names.items()}};self.apiEvents=[];self.calls=[];self.writes=[];self.visited=set();self.cf=self.zf=False
        def address(self,x):
            x=x[x.index('[')+1:x.index(']')].replace(' ','');return sum(self.r[t] if t in self.r else int(t,16) for t in x.split('+'))&0xffffffff
        def get(self,x):
            if x in self.r:return self.r[x]
            if x=='CL':return self.r['ECX']&255
            if '[' in x:return self.mem[self.address(x)]
            return int(x,16)&0xffffffff
        def put(self,x,v):
            v&=0xffffffff
            if x in self.r:self.r[x]=v
            elif x=='CL':self.r['ECX']=(self.r['ECX']&0xffffff00)|(v&255)
            else:
                address=self.address(x)
                if address!=0x5cd5e0:raise AssertionError('Unadmittedglobal/objectwrite')
                self.mem[address]=v;self.writes.append((address,v))
        def push(self,v):self.r['ESP']-=4;self.mem[self.r['ESP']]=v
        def pop(self):v=self.mem[self.r['ESP']];self.r['ESP']+=4;return v
        def invoke(self,name):
            sizes={'GetLastError':0,'SetLastError':1,'HeapCreate':3,'TlsGetValue':1,'TlsSetValue':2,'DecodePointer':1,'FlsGetValue':1}
            if name not in sizes:raise AssertionError('UnadmittedAPI:'+name)
            count=sizes[name];sp=self.r['ESP'];args=tuple(self.mem[sp+4+4*k] for k in range(count));self.apiEvents.append((name,args))
            if name=='GetLastError':value=self.error
            elif name=='SetLastError':self.error=args[0];value=0
            elif name=='HeapCreate':assert args==(0,0x1000,0);value=self.heapResult
            elif name=='DecodePointer':assert args==(0x12345678,);value=self.lookup;self.error=0xbad00001
            elif name=='TlsSetValue':assert args[0]==9;self.cache=args[1];value=1;self.error=0xbad00002
            elif name=='TlsGetValue':
                assert args[0] in (7,9);value=self.cache if args[0]==9 else self.ptd;self.error=0xbad00003
            else:assert args==(7,);value=self.ptd;self.error=0xbad00004
            self.r['EAX']=value;self.r['ECX']=0xdeadbeef;self.r['EDX']=0xfeedface
            ret=self.pop();self.r['ESP']+=count*4;return ret
        def run(self,entry):
            pc=entry
            for _ in range(500):
                self.visited.add(pc);op,v=code[pc];args=v.split(',');nextpc=following.get(pc)
                if op=='MOV':self.put(args[0],self.get(args[1]))
                elif op=='PUSH':self.push(self.get(v))
                elif op=='POP':self.put(v,self.pop())
                elif op=='TEST':a,b=map(self.get,args);self.zf=(a&b)==0;self.cf=False
                elif op=='XOR':value=self.get(args[0])^self.get(args[1]);self.put(args[0],value);self.zf=value==0;self.cf=False
                elif op=='SETNZ':self.put(v,int(not self.zf))
                elif op in ('JMP','JNZ','JZ'):
                    if op=='JMP' or op=='JNZ' and not self.zf or op=='JZ' and self.zf:nextpc=self.get(v)
                elif op=='CALL':
                    target=self.get(v);self.calls.append(target);self.push(nextpc)
                    if target in reverse:nextpc=self.invoke(reverse[target])
                    elif target in code:nextpc=target
                    else:raise Boundary(target)
                elif op=='RET':
                    nextpc=self.pop()
                    if nextpc==0xffffffff:return
                else:raise AssertionError('Unadmittednumericopcode:'+op)
                pc=nextpc
            raise AssertionError('Syntheticthreadheaplimit')
    def check(yes,why):
        global checks
        checks+=1
        if not yes:raise AssertionError(why)
    visited=set();frontiers={}
    for mode in ('fls','tls'):
        for cached in (False,True):
            for ptd in (0,0x330000,0x450000):
                for error in (0,1,0x80000000,0xffffffff):
                    current=dict(mode=mode,cached=cached,ptd=ptd,error=error);m=Model(mode,cached,ptd,error,0);boundary=None
                    try:m.run(0x55da96)
                    except Boundary as b:boundary=b.target
                    check(boundary==(0x5604f1 if ptd==0 else None),'nullPTDstopsbeforeallocation;warmPTDreturns')
                    check(m.cache==m.lookup,'APIgettercacheinstalledorretained')
                    check(not m.writes,'threadlookup hasno modeleddirectglobal/objectwrite')
                    events=[name for name,args in m.apiEvents]
                    expected=['GetLastError','TlsGetValue']+([] if cached else ['DecodePointer','TlsSetValue'])+['FlsGetValue' if mode=='fls' else 'TlsGetValue']+([] if ptd==0 else ['SetLastError'])
                    check(events==expected,'exactnativecache/lookup/errorrestoreAPIorder')
                    if ptd:
                        check(m.r['EAX']==ptd and m.error==error,'normalpointerandlast-errorrestorationdespiteAPIclobbers')
                        check(m.r['ESP']==m.initial['ESP']+4 and all(m.r[k]==m.initial[k] for k in ('EBX','ESI','EDI','EBP')),'normalstack/nonvolatileABI')
                    else:
                        check(m.mem[m.r['ESP']+4]==1 and m.mem[m.r['ESP']+8]==0x214,'explicitnewPTDallocation operands;no inventedcontinuation')
                    cases+=1;visited.update(m.visited)
    for entry in (0x568b19,0x55a4b4):
        for handle in (0,1,0x12340000,0xffffffff):
            current=dict(entry=entry,heapResult=handle);m=Model('fls',True,0x330000,0,handle);boundary=None
            try:m.run(entry)
            except Boundary as b:boundary=b.target
            expected=None if entry==0x568b19 else 0x55dc58 if handle else 0x55a417
            check(boundary==expected,'heapcreatorreturn/callercheckedfailureorsuccessfrontier')
            check(m.writes==[(0x5cd5e0,handle)] and m.apiEvents==[('HeapCreate',(0,0x1000,0))],'exactheapwordpublication/APIarguments')
            if entry==0x568b19:check(m.r['EAX']==int(handle!=0) and m.r['ESP']==m.initial['ESP']+4,'heapinitializersuccessflag/ABI')
            key='return' if boundary is None else f'{boundary:08x}';frontiers[key]=frontiers.get(key,0)+1;cases+=1;visited.update(m.visited)
    assert all(sha(ROOT/x['path'])==x['sha256'] for x in pins)
    create('result.json',dict(status='PASS_SCOPED_THREAD_HEAP',checks=checks,cases=cases,visitedInstructions=len(visited),heapFrontiers=frontiers,scope='ActualnumericwarmTLSgetter/cachefill/HeapCreatewordpublication/startupcheckedfrontierswithsyntheticWinAPIresults andopaqueDecodePointermapping. NativeTLS/FLS/privateheap/OS/threadconcurrency/fullCRTstartup/destructor/fatalreturn behavior unverified. ExplicitnullPTDcallocfrontier,not no-op. Runtime753B/B7/adoptionunchanged.'))
    print(json.dumps(dict(status='PASS_SCOPED_THREAD_HEAP',checks=checks,cases=cases,visitedInstructions=len(visited))))
except Exception:
    diagnostic=traceback.format_exc();create('result.json',dict(status='FAIL',checks=checks,cases=cases,current=current,diagnostic=diagnostic));(OUT/'failure.txt').write_text(diagnostic,encoding='utf-8');print(diagnostic);raise SystemExit(1)
