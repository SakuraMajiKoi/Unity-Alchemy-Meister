"""Pinned local-unwind numeric projection; synthetic memory and callbacks only."""
from pathlib import Path
import ast,copy,hashlib,json,runpy,struct,time,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save752/LocalUnwindA';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8'))
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
checks=cases=0;current=None;began=time.perf_counter()
try:
    prior=read(ROOT/'Tools/Artifacts/Save752/DispatchA/intent.json');assert all(sha(ROOT/x['path'])==x['sha256'] for x in prior['sources'])
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];code={};pins=[]
    def add(p,pin):
        assert sha(p)==pin
        for a,op,v in parse(p.read_text(encoding='utf-8')):
            if a in code:assert code[a]==(op,v),'Overlapping instructions disagree'
            code[a]=(op,v)
        pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=pin))
    for x in prior['sources']:
        if x['path'].endswith('.txt'):add(ROOT/x['path'],x['sha256'])
    for ident,wanted in [('92da1bbe4f8c4a95957aad5c70d46c62',('0056bd9b',)),('cddb5c6e52d647c89a2c17b00a339ba8',('0056bc60','0055b905')),('de0020cd04c84d12b3195bcd2e5f57a5',('0055b924',))]:
        folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident;d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
        for f in d['acceptance']['functions']:
            if f['address'] in wanted:add(folder/'exports'/('function-'+f['address']+'.txt'),f['disassembly_sha256'])
    rows=[(a,*code[a]) for a in sorted(code)]
    scopes=read(ROOT/'Tools/Artifacts/Save752/fixed-scope-metadata-A.json');metadata={}
    for s in scopes['scopes']:
        words=[int(x,16) for x in s['header']]+[int(s['levelZero'][k],16) for k in ('parent','filter','handler')]
        metadata[int(s['address'],16)]=struct.pack('<7I',*words)
    parent=ROOT/'Tools/Artifacts/Save752/DispatchA/normal-class-dispatch.py';node=copy.deepcopy(ast.parse(parent.read_text(encoding='utf-8')).body[0])
    class Extend(ast.NodeTransformer):
        admissions=jumps=branches=0
        def visit_Tuple(self,n):
            values=[x.value if isinstance(x,ast.Constant) else None for x in n.elts]
            if values==[0x5605c0,0x560605,0x5582d9,0x55833e,0x558230,0x556eae,0x56bd52,0x558253]:
                n.elts += [ast.Constant(x) for x in (0x56bd9b,0x56bc60,0x55b905,0x55b924)];self.admissions+=1
            elif values==['JMP','JZ','JNZ','JS','JGE','JG']:n.elts.append(ast.Constant('JBE'));self.jumps+=1
            return self.generic_visit(n)
        def visit_Assign(self,n):
            if len(n.targets)==1 and isinstance(n.targets[0],ast.Name) and n.targets[0].id=='take':
                n.value=ast.parse("op=='JMP' or op=='JZ' and self.zf or op=='JNZ' and not self.zf or op=='JS' and self.sf or op=='JGE' and self.sf==self.of or op=='JG' and not self.zf and self.sf==self.of or op=='JBE' and (self.cf or self.zf)",mode='eval').body;self.branches+=1
            return self.generic_visit(n)
    extension=Extend();node=extension.visit(node);assert (extension.admissions,extension.jumps,extension.branches)==(1,1,1)
    tree=ast.fix_missing_locations(ast.Module(body=[node],type_ignores=[]))
    with (OUT/'normal-class-local-unwind.py').open('x',encoding='utf-8') as f:f.write(ast.unparse(tree)+'\n')
    base=ROOT/'Tools/Automation/NativeBufferMachine751.py';module=runpy.run_path(str(base));env=dict(Base=module['Machine'],MASK=module['MASK'],rows=rows);exec(compile(tree,'<pinned-local-unwind-752>','exec'),env);Normal=env['Normal']
    for p in (Path(__file__),parent,base,ROOT/'Tools/Artifacts/Save752/fixed-scope-metadata-A.json',ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'):
        pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
        if p.suffix=='.py':
            with (OUT/p.name).open('xb') as f:f.write(p.read_bytes())
    create('intent.json',dict(sources=pins,nativeInstructions=len(rows),scope='Actual helper-generated interrupted frames -> registered560620 ->56BD9B/56BC60 -> notification55B905 ->55B924 -> knownfinally -> reversewalker. No nativeCPU/OSdelivery/objectallocation. Processglobalwrites explicitly recorded,never seeded aszero or assumed private. Cleanupfault stops,not successfulnativeunwind.'))
    class Capture(Exception):pass
    class CleanupFault(Exception):pass
    class Model(Normal):
        def __init__(self,entry,count,stride,cookie,stop,faultAt=None):
            self.phase='root';self.stop=stop;self.faultAt=faultAt;self.cleanup=[];self.notifications=[];self.globalWrites=[];self.globalCells={}
            super().__init__(entry,count,stride,cookie,0x12345678)
            if entry==0x558230:self.write(self.start+4,4,self.DATA+count*stride)
        def read(self,a,n):
            for address,data in metadata.items():
                if address<=a and a+n<=address+len(data):return int.from_bytes(data[a-address:a-address+n],'little')
            if a in (0x5c6804,0x5c6808,0x5c680c) and n==4:
                if a not in self.globalCells:raise AssertionError('Read unknown process-global record')
                return self.globalCells[a]
            return super().read(a,n)
        def write(self,a,n,v,setup=False):
            if a in (0x5c6804,0x5c6808,0x5c680c) and n==4:
                self.globalCells[a]=v&0xffffffff;self.globalWrites.append((a,v&0xffffffff));return
            return super().write(a,n,v,setup)
        def before_callback(self,target):
            if self.phase=='root':
                if self.stop is not None and len(self.callbacks)==self.stop:raise Capture()
            else:
                assert target==0x409870 and self.read(self.rootRegistration+12,4)==0xfffffffe,'parentlevelpublished beforefinallycallback'
                if self.faultAt==len(self.cleanup):raise CleanupFault()
                self.cleanup.append(self.r['ECX'])
        def before_native_call(self,target):
            if self.phase=='root' and target==0x560605 and self.stop is None:raise Capture()
            if self.phase!='root' and target==0x55b924:
                self.notifications.append(dict(self.globalCells))
                assert self.r['ECX']==1 and self.r['EAX'] in (0x55833e,0x5582d9)
            if target in (0x55ddd3,0x56bd69,0x56bd82,0x56a950):raise AssertionError('Unadmitted native error/general-filter boundary')
    def check(yes,why):
        global checks
        checks+=1
        if not yes:raise AssertionError(why)
    visited=set();faults=0
    def one(entry,count,stride,cookie,stop,flags,faultAt=None):
        global cases,current,faults
        current=dict(entry=entry,count=count,stride=stride,cookie=cookie,stop=stop,flags=flags,faultAt=faultAt)
        m=Model(entry,count,stride,cookie,stop,faultAt)
        try:m.run(entry);raise AssertionError('Missing root capture')
        except Capture:pass
        frame=m.r['EBP'];registration=m.fs;m.rootRegistration=registration
        progress=0 if stop is None else stop if entry==0x5582f1 else count-stop-1
        expected=[] if entry==0x558230 else [m.DATA+k*stride for k in reversed(range(progress))]
        record=m.STACK+128;context=m.STACK+256;stack=m.STACK+1024
        m.write(record,4,0xc0000005);m.write(record+4,4,flags);m.r['ESP']=stack
        for n,v in enumerate((m.RETURN,record,registration,context,0)):m.write(stack+4*n,4,v)
        before={k:m.r[k] for k in ('EBX','ESI','EDI','EBP')};m.phase='unwind';fsWrites=len(m.fsWrites)
        try:
            m.run(0x560620)
            check(faultAt is None,'cleanupfault must not disappear')
            check(m.r['EAX']==1 and m.r['ESP']==stack+4,'handler disposition1 and cdecl ABI')
            check(all(m.r[k]==v for k,v in before.items()),'nonvolatile registers restored')
            check(m.fs==registration,'temporarylocalguard/walker FSchain restored to original interrupted registration')
            check(m.cleanup==expected,'partialconstruction/destruction excludesfailedobjects and cleans reverseorder')
            check(m.read(registration+12,4)==0xfffffffe,'published parentlevel minus2')
            notify=entry!=0x558230 and stop is not None
            check(len(m.notifications)==int(notify) and len(m.globalWrites)==3*int(notify),'exact notification writes onlyonfinallyroute')
            if notify:
                handler=0x55833e if entry==0x5582f1 else 0x5582d9
                check(m.notifications==[{0x5c6804:handler,0x5c6808:0x101,0x5c680c:frame}],'notificationphase/code/frame derivedfromnativeinstructions')
            check(not m.writes and not m.df,'no modeled game/object bytewrites or directionflagmutation')
            check(len(m.fsWrites)-fsWrites==(0 if stop is None else 2 if entry==0x558230 else 4),'exact localguard/walkerchain publications')
        except CleanupFault:
            faults+=1
            check(faultAt is not None and m.cleanup==expected[:faultAt],'stop at exact cleanupfault, no invented continuation')
            check(m.fs!=registration and m.read(registration+12,4)==0xfffffffe,'pending nestedwalker and advanced parentlevel retained')
            check(m.read(m.r['EBP']+0x10,4)==len(expected)-faultAt-1,'failedcleanup not counted as remaining object')
            check(len(m.globalWrites)==3 and len(m.notifications)==1,'notification precedes cleanupfault;processglobal sideeffect retained')
        cases+=1;visited.update(m.visited)
    for entry in (0x5582f1,0x55828e,0x558230):
        for count in (1,2,7):
            for stop in tuple(range(count))+(None,):
                for stride in (0,1,0x1c):
                    for cookie in (0,0xffffffff):
                        for flags in (2,4,0x66,0xff):one(entry,count,stride,cookie,stop,flags)
    for entry in (0x5582f1,0x55828e):
        for stop in range(7):
            progress=stop if entry==0x5582f1 else 6-stop
            for faultAt in range(progress):one(entry,7,0x1c,0xcafebabe,stop,2,faultAt)
    assert all(sha(ROOT/x['path'])==x['sha256'] for x in pins)
    create('result.json',dict(status='PASS_SCOPED_LOCAL_UNWIND',checks=checks,cases=cases,faultFrontiers=faults,visitedInstructions=len(visited),unvisitedInstructions=[a for a,_,_ in rows if int(a,16) not in visited],seconds=time.perf_counter()-began,scope='Numericregisteredhandler/localguard/finallynotification/dispatch/walker integration on actualnumeric-prologueframes. Syntheticcallbackfailures stopbeforeOSredispatch;guard56BCF0 reviewed but not executed here. Globals5C6804/8/C receiveactual modeledwrites andremain NEW R10owner/lifetime dependency,not harmless/private. No actualobjectcallbacks/OS/nativeCPU/B7/adoption/gameplay/performance or fullR09closure.'))
    print(json.dumps(dict(status='PASS_SCOPED_LOCAL_UNWIND',checks=checks,cases=cases,faultFrontiers=faults,seconds=time.perf_counter()-began)))
except Exception:
    diagnostic=traceback.format_exc()
    with (OUT/'failure.txt').open('x',encoding='utf-8') as f:f.write(diagnostic)
    create('result.json',dict(status='FAIL',checks=checks,cases=cases,current=current,diagnostic=diagnostic));print(diagnostic);raise SystemExit(1)
