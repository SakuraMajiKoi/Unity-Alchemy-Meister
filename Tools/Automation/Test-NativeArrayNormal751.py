"""Numeric compiler-array normal-path checks; synthetic callbacks/FS/cookie only."""
from pathlib import Path
import hashlib,json,runpy,time,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save751/ArrayNormalA';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
began=time.perf_counter();current=None;checks=cases=0
try:
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];rows=[];pins=[]
    for ident,wanted in [('d9a3f02054554c62b046ea790ea40103',('0055828e','005582f1')),('89b633be5cf24b83afb9993120d0d12c',('005605c0','00560605','005582d9','0055833e'))]:
        folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident;d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
        for f in d['acceptance']['functions']:
            if f['address'] not in wanted:continue
            p=folder/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];packet=parse(p.read_text(encoding='utf-8'));assert len(packet)==f['instructions'];rows+=packet;pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    assert len(rows)==90
    parent=ROOT/'Tools/Automation/NativeBufferMachine751.py';saved=read(ROOT/'Tools/Artifacts/Save751/BufferA/intent.json')['sources'];assert any(x['path']==parent.relative_to(ROOT).as_posix() and x['sha256']==sha(parent) for x in saved)
    for p in (Path(__file__),parent,ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'):
        pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
        with (OUT/p.name).open('xb') as f:f.write(p.read_bytes())
    create('intent.json',dict(sources=pins,scope='Exactly90numeric instructions on normal ctor/dtor routes;synthetic constructor/destructor callbacks obey callee-saveABI and clobber volatile registers. FS/cookie values synthetic;no exceptiondelivery/unwindhandler/nativeCPU/game/audio/clock/save activity. Unknowncall/access refuses.'))
    module=runpy.run_path(str(parent));Base=module['Machine'];MASK=module['MASK']
    class Normal(Base):
        COOKIE=0x5c6750
        def __init__(self,entry,count,stride,cookie,previous):
            super().__init__(rows,{},bytes(4096),self.DATA,self.DATA,0,0)
            self.fs=previous;self.previous=previous;self.cookie=cookie;self.sf=False;self.of=False;self.callbacks=[];self.calls=[];self.fsWrites=[]
            args=(self.DATA,stride,count,0x409850,0x409870) if entry==0x5582f1 else (self.DATA,stride,count,0x409870)
            self.arguments=len(args)
            for n,v in enumerate(args):self.write(self.start+4+n*4,4,v)
        def read(self,a,n):return self.cookie if a==self.COOKIE and n==4 else super().read(a,n)
        def get(self,v):return self.fs if v in ('FS:[0x0]','dword ptr FS:[0x0]') else super().get(v)
        def put(self,v,x):
            if v in ('FS:[0x0]','dword ptr FS:[0x0]'):self.fs=x&MASK;self.fsWrites.append(self.fs)
            else:super().put(v,x)
        def flags(self,a,b,value,kind):
            v=value&MASK;self.zf=v==0;self.sf=bool(v&0x80000000)
            if kind=='add':self.cf=value>MASK;self.of=bool((~(a^b)&(a^v))&0x80000000)
            elif kind=='sub':self.cf=a<b;self.of=bool(((a^b)&(a^v))&0x80000000)
            else:self.cf=False;self.of=False
        def run(self,entry):
            pc=entry
            for _ in range(100000):
                if pc not in self.code:raise ValueError(f'Unlisted normal instruction:{pc:08x}')
                self.visited.add(pc);op,v=self.code[pc];args=v.split(',') if v else [];following=self.next.get(pc)
                if op=='MOV':self.put(args[0],self.get(args[1]))
                elif op=='LEA':self.put(args[0],self.address(args[1]))
                elif op=='PUSH':self.push(self.get(v))
                elif op=='POP':self.put(v,self.pop())
                elif op=='CALL':
                    target=self.get(v);self.calls.append(target);self.push(following)
                    if target in (0x409850,0x409870):
                        self.callbacks.append((target,self.r['ECX']))
                        # Deliberately clobber all volatile integer registers.
                        self.r['EAX']=0x76543210;self.r['ECX']=0xfedcba98;self.r['EDX']=0xabcdef01
                        following=self.pop()
                    elif target in (0x5605c0,0x560605,0x5582d9,0x55833e):following=target
                    else:raise ValueError(f'Unadmitted normal-path call:{target:08x}')
                elif op=='RET':
                    following=self.pop()
                    if args:self.r['ESP']+=self.get(args[0])
                    if following==self.RETURN:return self
                elif op in ('JMP','JZ','JNZ','JS','JGE'):
                    take=op=='JMP' or op=='JZ' and self.zf or op=='JNZ' and not self.zf or op=='JS' and self.sf or op=='JGE' and self.sf==self.of
                    if take:following=self.get(v)
                elif op in ('ADD','SUB','CMP','AND','XOR'):
                    a,b=map(self.get,args);value=a+b if op=='ADD' else a-b if op in ('SUB','CMP') else a&b if op=='AND' else a^b
                    self.flags(a,b,value,'add' if op=='ADD' else 'sub' if op in ('SUB','CMP') else 'logic')
                    if op!='CMP':self.put(args[0],value)
                elif op=='IMUL':self.put(args[0],self.get(args[0])*self.get(args[1]))
                elif op in ('INC','DEC'):
                    a=self.get(v);carry=self.cf;value=a+1 if op=='INC' else a-1;self.flags(a,1,value,'add' if op=='INC' else 'sub');self.cf=carry;self.put(v,value)
                else:raise ValueError('Unadmitted normal opcode:'+op)
                if following is None:raise ValueError('Normal listing falloff')
                pc=following
            raise ValueError('Normal synthetic instruction limit')
    visited=set()
    def check(yes,why):
        global checks
        checks+=1
        if not yes:raise AssertionError(why)
    for entry in (0x5582f1,0x55828e):
        for count in (0,1,2,7,16,63,256):
            for stride in (0,1,4,0x1c,64):
                for cookie in (0,1,0xffffffff,0xcafebabe):
                    for previous in (0x12345678,0xffffffff):
                        current=dict(entry=entry,count=count,stride=stride,cookie=cookie,previousFs=previous)
                        m=Normal(**dict(entry=entry,count=count,stride=stride,cookie=cookie,previous=previous)).run(entry);cases+=1;visited.update(m.visited)
                        expected=[(0x409850 if entry==0x5582f1 else 0x409870,m.DATA+k*stride) for k in (range(count) if entry==0x5582f1 else reversed(range(count)))]
                        check(m.callbacks==expected,'constructor forward/destructor reverse callback sequence')
                        check(m.fs==previous and len(m.fsWrites)==2,'temporary FS chain restored')
                        check(m.r['ESP']==m.start+4+4*m.arguments,'root return stack restored')
                        check(all(m.r[k]==v for k,v in m.preserved.items()),'callee-preserved registers restored despite volatile callback clobbers')
                        check(not m.writes and not m.df,'no data/game-state writes or direction-flag mutation')
                        check(0x558230 not in m.calls,'normal completion does not invoke unwind walker')
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    create('result.json',dict(status='PASS_SCOPED_NORMAL',checks=checks,cases=cases,nativeInstructions=90,visitedInstructions=len(visited),unvisitedInstructions=[a for a,_,_ in rows if int(a,16) not in visited],seconds=time.perf_counter()-began,scope='Normal compiler-array ctor/dtor iteration and temporaryFS/stack/ABI verified against independent callbacksequence expectation on synthetic cookie/thread values. Constructor/destructor bodies stubbed,not verified by thissuite. Unwind558230/registered560620handler,OSexceptiondelivery,allocations/pointeraliases/error/nativeCPU and actualload/gameplay remain unverified. R09notclosed.'))
    print(json.dumps(dict(status='PASS_SCOPED_NORMAL',checks=checks,cases=cases,visited=len(visited),seconds=time.perf_counter()-began)))
except Exception:
    diagnostic=traceback.format_exc()
    with (OUT/'failure.txt').open('x',encoding='utf-8') as f:f.write(diagnostic)
    create('result.json',dict(status='FAIL',checks=checks,cases=cases,current=current,diagnostic=diagnostic));print(diagnostic);raise SystemExit(1)
