"""Numeric cleanup-entry projections; synthetic progress and callback faults only."""
from pathlib import Path
import ast,copy,hashlib,json,runpy,time,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save752/UnwindA';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
began=time.perf_counter();cases=checks=0;current=None
try:
    parent=ROOT/'Tools/Automation/Test-NativeArrayNormal751.py';base=ROOT/'Tools/Automation/NativeBufferMachine751.py';old=read(ROOT/'Tools/Artifacts/Save751/ArrayNormalA/intent.json')
    for p in (parent,base):assert any(x['path']==p.relative_to(ROOT).as_posix() and x['sha256']==sha(p) for x in old['sources'])
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];rows=[];pins=[]
    for x in old['sources']:
        if x['path'].endswith('.txt'):
            p=ROOT/x['path'];assert sha(p)==x['sha256'];rows+=parse(p.read_text(encoding='utf-8'));pins.append(x)
    folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/93decd6477b44a54b1e5de55bc6c9d4c';d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
    f=next(x for x in d['acceptance']['functions'] if x['address']=='00558230');p=folder/'exports/function-00558230.txt';assert sha(p)==f['disassembly_sha256'];rows+=parse(p.read_text(encoding='utf-8'));pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)));assert len(rows)==104
    # Extract only the frozen class definition, not the older test's main body.
    # Two reviewed deltas: admit558230 and inject an explicit callback hook.
    node=copy.deepcopy(next(x for x in ast.walk(ast.parse(parent.read_text(encoding='utf-8'))) if isinstance(x,ast.ClassDef) and x.name=='Normal'))
    class Extend(ast.NodeTransformer):
        admitted=hooks=0
        def visit_Tuple(self,n):
            if [x.value if isinstance(x,ast.Constant) else None for x in n.elts]==[0x5605c0,0x560605,0x5582d9,0x55833e]:n.elts.append(ast.Constant(0x558230));self.admitted+=1
            return self.generic_visit(n)
        def visit_If(self,n):
            n=self.generic_visit(n)
            if isinstance(n.test,ast.Compare) and ast.unparse(n.test)=='target in (4233296, 4233328)':
                n.body.insert(0,ast.Expr(ast.Call(ast.Attribute(ast.Name('self',ast.Load()),'before_callback',ast.Load()),[ast.Name('target',ast.Load())],[])));self.hooks+=1
            return n
    extension=Extend();node=extension.visit(node);assert extension.admitted==1 and extension.hooks==1
    code=ast.fix_missing_locations(ast.Module(body=[node],type_ignores=[]));generated=ast.unparse(code)
    with (OUT/'normal-class-extended.py').open('x',encoding='utf-8') as stream:stream.write(generated+'\n')
    module=runpy.run_path(str(base));environment=dict(Base=module['Machine'],MASK=module['MASK'],rows=rows)
    exec(compile(code,'<pinned-normal-class-752>','exec'),environment);Normal=environment['Normal']
    for p in (Path(__file__),parent,base,ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'):
        pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
        with (OUT/p.name).open('xb') as stream:stream.write(p.read_bytes())
    create('intent.json',dict(sources=pins,nativeInstructions=104,modelDelta='Only fixed558230call admission and callbackhook added to frozen751Normalclass via verifiedAST transform;originalclass/test unchanged.',scope='Explicit synthetic cleanup entries and callback-fault frontier,not OSexceptiondelivery/registeredhandler/termination/nativeCPU/actual object allocation/nativecaller preservation. Unknowncall/access refuses.'))
    class CallbackFault(Exception):pass
    class Projection(Normal):
        def __init__(self,entry,n,progress,stride,cookie,previous,complete=0,faultAt=None):
            super().__init__(entry,n,stride,cookie,previous);self.faultAt=faultAt;self.attempts=[]
            if entry==0x558230:
                self.write(self.start+4,4,self.DATA+n*stride);self.arguments=4
            else:
                self.arguments=0;frame=self.STACK+512;self.r['EBP']=frame;self.preserved['EBP']=frame
                values={8:self.DATA+progress*stride,12:stride,16:progress if entry==0x5582d9 else n,20:0x409870 if entry==0x5582d9 else 0x409850,24:0x409870}
                values.update({-0x1c:complete if entry==0x5582d9 else progress,-0x20:complete})
                for offset,v in values.items():self.write(frame+offset,4,v)
        def before_callback(self,target):
            self.attempts.append((target,self.r['ECX']))
            if self.faultAt is not None and len(self.callbacks)==self.faultAt:raise CallbackFault('Synthetic destructor failure;OSdispatch/termination remains unadmitted.')
    def check(yes,why):
        global checks
        checks+=1
        if not yes:raise AssertionError(why)
    visited=set();faults=[]
    def accept(m,entry,progress,complete):
        global cases
        m.run(entry);cases+=1;visited.update(m.visited)
        expected=[] if complete else [(0x409870,m.DATA+k*current['stride']) for k in reversed(range(progress))]
        check(m.callbacks==expected,'only completed/remaining objects destroyed,reverse order,no failed-object retry')
        check(m.fs==m.previous and len(m.fsWrites)==(0 if complete else 2),'incoming temporaryFSchain restored')
        check(m.r['ESP']==m.start+4+4*m.arguments,'caller stack restored')
        check(all(m.r[k]==v for k,v in m.preserved.items()),'callee-preserved registers and parent frame restored')
        check(not m.writes and not m.df,'no object/game-data write or direction flag mutation')
        check((0x558230 in m.calls)==(entry!=0x558230 and not complete),'completion flags gate unwindwalker')
    for entry in (0x55833e,0x5582d9):
        for n in (1,2,7,16,63):
            for progress in range(n):
                for stride in (0,1,4,0x1c,64):
                    for cookie in (0,0xffffffff):
                        for previous in (0x12345678,0xffffffff):
                            for complete in (0,1):
                                current=dict(entry=entry,n=n,progress=progress,stride=stride,cookie=cookie,previous=previous,complete=complete)
                                accept(Projection(**current),entry,progress,complete)
    for n in (0,1,2,7,16,63):
        for stride in (0,1,4,0x1c,64):
            for cookie in (0,0xffffffff):
                current=dict(entry=0x558230,n=n,progress=n,stride=stride,cookie=cookie,previous=0xffffffff)
                accept(Projection(**current),0x558230,n,0)
    # This deliberately stops at fault injection. It must not claim to emulate
    # the still-unreviewed OS handler or invent destructor-failure continuation.
    for entry in (0x558230,0x55833e,0x5582d9):
        for n in (1,2,7,16):
            for faultAt in range(n):
                current=dict(entry=entry,n=n,progress=n,stride=0x1c,cookie=0xcafebabe,previous=0x12345678,faultAt=faultAt)
                m=Projection(**current)
                try:m.run(entry);raise AssertionError('Injected failure disappeared')
                except CallbackFault:
                    cases+=1;visited.update(m.visited)
                    check(len(m.callbacks)==faultAt and len(m.attempts)==faultAt+1,'stop exactly at failed callback without extra cleanup')
                    check(m.read(m.r['EBP']+0x10,4)==n-faultAt-1,'remaining count advanced before callback')
                    check(m.read(m.r['EBP']+8,4)==m.DATA+(n-faultAt-1)*0x1c,'current pointer advanced before callback')
                    check(m.fs!=m.previous and not m.writes,'native frame remains pending;no invented successful unwind or data writes')
                    faults.append(dict(entry=entry,count=n,faultAt=faultAt,successfulCallbacks=len(m.callbacks),remaining=n-faultAt-1))
    assert all(sha(ROOT/x['path'])==x['sha256'] for x in pins)
    create('result.json',dict(status='PASS_SCOPED_CLEANUP_PROJECTION',checks=checks,cases=cases,faultFrontiers=len(faults),faults=faults,visitedInstructions=len(visited),unvisitedInstructions=[a for a,_,_ in rows if int(a,16) not in visited],seconds=time.perf_counter()-began,scope='Synthetic nativecleanup-entry callbacksequence/ABI/frameeffects and explicit callbackfault refusal. Constructorprogress k excludesfailed/uninitializedobjects;destructorremaining excludesfailed/alreadydestroyedobjects. OSexceptiondelivery/catchfilter/termination/actual constructor-destructor behavior unverified;R09notclosed.'))
    print(json.dumps(dict(status='PASS_SCOPED_CLEANUP_PROJECTION',checks=checks,cases=cases,faultFrontiers=len(faults),seconds=time.perf_counter()-began)))
except Exception:
    diagnostic=traceback.format_exc()
    with (OUT/'failure.txt').open('x',encoding='utf-8') as stream:stream.write(diagnostic)
    create('result.json',dict(status='FAIL',checks=checks,cases=cases,current=current,diagnostic=diagnostic));print(diagnostic);raise SystemExit(1)
