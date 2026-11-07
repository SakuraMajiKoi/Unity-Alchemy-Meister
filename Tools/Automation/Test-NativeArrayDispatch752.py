"""Three pinned array-scope dispatch projections; native boundaries never executed."""
from pathlib import Path
import ast,copy,hashlib,json,runpy,struct,time,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save752/DispatchA';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
checks=cases=0;current=None;began=time.perf_counter()
try:
    prior=read(ROOT/'Tools/Artifacts/Save752/UnwindA/intent.json');assert all(sha(ROOT/x['path'])==x['sha256'] for x in prior['sources'])
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];code={};pins=[]
    def add(p,pin):
        assert sha(p)==pin
        for a,op,v in parse(p.read_text(encoding='utf-8')):
            if a in code:assert code[a]==(op,v),'Overlapping native instructions disagree'
            code[a]=(op,v)
        pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=pin))
    for x in prior['sources']:
        if x['path'].endswith('.txt'):add(ROOT/x['path'],x['sha256'])
    for ident,wanted in [('93decd6477b44a54b1e5de55bc6c9d4c',('00560620',)),('92da1bbe4f8c4a95957aad5c70d46c62',('00558253','00556eae','0056bd52'))]:
        folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/ident;d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
        for f in d['acceptance']['functions']:
            if f['address'] in wanted:add(folder/'exports'/('function-'+f['address']+'.txt'),f['disassembly_sha256'])
    rows=[(a,*code[a]) for a in sorted(code)];assert len(rows)==268
    scopes=read(ROOT/'Tools/Artifacts/Save752/fixed-scope-metadata-A.json');metadata={}
    for s in scopes['scopes']:
        words=[int(x,16) for x in s['header']]+[int(s['levelZero'][k],16) for k in ('parent','filter','handler')]
        metadata[int(s['address'],16)]=struct.pack('<7I',*words)
        assert words[0]==0xfffffffe and words[3]==0 and words[4]==0xfffffffe
    parent=ROOT/'Tools/Artifacts/Save752/UnwindA/normal-class-extended.py';node=copy.deepcopy(ast.parse(parent.read_text(encoding='utf-8')).body[0]);assert isinstance(node,ast.ClassDef)
    class Extend(ast.NodeTransformer):
        admissions=hooks=jumps=branches=arithmetic=0
        def visit_Tuple(self,n):
            values=[x.value if isinstance(x,ast.Constant) else None for x in n.elts]
            if values==[0x5605c0,0x560605,0x5582d9,0x55833e,0x558230]:n.elts += [ast.Constant(x) for x in (0x556eae,0x56bd52,0x558253)];self.admissions+=1
            elif values==['JMP','JZ','JNZ','JS','JGE']:n.elts.append(ast.Constant('JG'));self.jumps+=1
            return self.generic_visit(n)
        def visit_If(self,n):
            n=self.generic_visit(n);condition=ast.unparse(n.test)
            if condition=="op == 'CALL'":n.body.insert(3,ast.parse('self.before_native_call(target)').body[0]);self.hooks+=1
            elif condition=="op in ('ADD', 'SUB', 'CMP', 'AND', 'XOR')":
                n.test=ast.parse("op in ('ADD','SUB','CMP','AND','XOR','TEST')",mode='eval').body
                n.body=ast.parse("a,b=map(self.get,args)\nvalue=a+b if op=='ADD' else a-b if op in ('SUB','CMP') else a&b if op in ('AND','TEST') else a^b\nself.flags(a,b,value,'add' if op=='ADD' else 'sub' if op in ('SUB','CMP') else 'logic')\nif op not in ('CMP','TEST'):self.put(args[0],value)").body;self.arithmetic+=1
            return n
        def visit_Assign(self,n):
            if len(n.targets)==1 and isinstance(n.targets[0],ast.Name) and n.targets[0].id=='take':
                n.value=ast.parse("op=='JMP' or op=='JZ' and self.zf or op=='JNZ' and not self.zf or op=='JS' and self.sf or op=='JGE' and self.sf==self.of or op=='JG' and not self.zf and self.sf==self.of",mode='eval').body;self.branches+=1
            return self.generic_visit(n)
    extension=Extend();node=extension.visit(node);assert (extension.admissions,extension.hooks,extension.jumps,extension.branches,extension.arithmetic)==(1,1,1,1,1)
    tree=ast.fix_missing_locations(ast.Module(body=[node],type_ignores=[]));generated=ast.unparse(tree)
    with (OUT/'normal-class-dispatch.py').open('x',encoding='utf-8') as f:f.write(generated+'\n')
    base=ROOT/'Tools/Automation/NativeBufferMachine751.py';module=runpy.run_path(str(base));env=dict(Base=module['Machine'],MASK=module['MASK'],rows=rows);exec(compile(tree,'<pinned-array-dispatch-752>','exec'),env);Normal=env['Normal']
    for p in (Path(__file__),parent,base,ROOT/'Tools/Artifacts/Save752/fixed-scope-metadata-A.json',ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'):
        pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
        if p.name not in ('fixed-scope-metadata-A.json',):
            with (OUT/p.name).open('xb') as f:f.write(p.read_bytes())
    create('intent.json',dict(sources=pins,nativeInstructions=268,scope='Actual numeric helper-generated frames plus three pinned level-zero scope tables;all256low flagbytes. ExtraTEST/JG/native-call hook and exactlythreecall admissions in frozen numericmodel. Externalunwind/termination/securityfailure remain explicit stopping boundaries,not stubs/noops/native execution.'))
    class RootFault(Exception):pass
    class RootComplete(Exception):pass
    class NativeBoundary(Exception):
        def __init__(self,target):self.target=target
    class Model(Normal):
        def __init__(self,entry,cookie,stop):
            self.phase='root';self.stop=stop
            super().__init__(entry,4,0x1c,cookie,0x12345678)
            if entry==0x558230:self.write(self.start+4,4,self.DATA+4*0x1c)
        def read(self,a,n):
            for address,data in metadata.items():
                if address<=a and a+n<=address+len(data):return int.from_bytes(data[a-address:a-address+n],'little')
            return super().read(a,n)
        def get(self,v):
            if v=='0x0055debc':raise NativeBoundary(0x55debc)
            return super().get(v)
        def before_callback(self,target):
            if self.phase!='root':raise AssertionError('Unexpected object callback during search/guard projection')
            if self.stop is not None and len(self.callbacks)==self.stop:raise RootFault()
        def before_native_call(self,target):
            if self.phase=='root' and target==0x560605 and self.stop is None:raise RootComplete()
            if target in (0x55ddd3,0x56bd9b,0x56bd69,0x56bd82,0x56a950):raise NativeBoundary(target)
    def check(yes,why):
        global checks
        checks+=1
        if not yes:raise AssertionError(why)
    outcomes={};visited=set()
    scopeFor={0x5582f1:0x5b3030,0x55828e:0x5b3010,0x558230:0x5b2ff0}
    def one(entry,stop,exceptionCode,flags,cookie,badCookie=False):
        global cases,current
        current=dict(entry=entry,stop=stop,exceptionCode=exceptionCode,flags=flags,cookie=cookie,badCookie=badCookie)
        m=Model(entry,cookie,stop)
        try:m.run(entry);raise AssertionError('Root capture missing')
        except (RootFault,RootComplete):pass
        frame=m.r['EBP'];registration=m.fs;level=m.read(registration+12,4);scope=m.read(registration+8,4)^cookie
        check(registration==frame-0x10 and scope==scopeFor[entry],'native prologue generated expected registered frame and encodedscope')
        check(level==(0xfffffffe if stop is None else 0),'actual root state,not injected try level')
        header=struct.unpack('<7I',metadata[scope]);offset=header[2]-(1<<32) if header[2]&0x80000000 else header[2]
        check((m.read(frame+offset,4)^frame)==cookie,'native scope cookie offset matches prologue save')
        if badCookie:m.write(frame+offset,4,m.read(frame+offset,4)^1)
        record=m.STACK+128;context=m.STACK+256;stack=m.STACK+1024
        m.write(record,4,exceptionCode);m.write(record+4,4,flags)
        m.r['ESP']=stack
        for n,v in enumerate((m.RETURN,record,registration,context,0)):m.write(stack+4*n,4,v)
        before={k:m.r[k] for k in ('EBX','ESI','EDI','EBP')};count=len(m.callbacks);callAt=len(m.calls);fs=m.fs;fsWrites=len(m.fsWrites);m.phase='handler'
        expected=0x55debc if badCookie else 0x56bd9b if flags&0x66 and level!=0xfffffffe else 0x55ddd3 if not flags&0x66 and level==0 and entry==0x558230 and exceptionCode==0xe06d7363 else None
        observed=None
        try:
            m.run(0x560620)
            check(m.r['EAX']==1 and m.r['ESP']==stack+4,'native disposition1/cdecl return stack')
            check(all(m.r[k]==v for k,v in before.items()),'handler preserves interrupted nonvolatile registers')
        except NativeBoundary as boundary:observed=boundary.target
        cases+=1;visited.update(m.visited);key='return1' if observed is None else f'{observed:08x}';outcomes[key]=outcomes.get(key,0)+1
        check(observed==expected,'exact search/unwind/CPP/security boundary from pinnedprofiles')
        check(len(m.callbacks)==count and m.fs==fs and len(m.fsWrites)==fsWrites and not m.writes,'no object callbacks,threadchain mutation or game-data writes beforeboundary')
        check(not any(x in (0x56a950,0x56bd82,0x56bd69) for x in m.calls[callAt:]),'generic positive-filter/notification/global-unwind/handler-transfer path not reached for these scopes')
        if expected==0x56bd9b:
            check(m.r['ECX']==registration and m.r['EDX']==0xfffffffe and m.read(m.r['ESP']+4,4)==frame and m.read(m.r['ESP']+8,4)==0x5c6750,'localunwind target/frame/cookie-address operands')
        elif expected==0x55debc:check(0x56bd52 not in m.calls[callAt:],'security check precedes filterdispatch')
    for entry in (0x5582f1,0x55828e,0x558230):
        for stop in (0,1,3,None):
            for exceptionCode in (0xe06d7363,0xc0000005):
                for cookie in (0,0xffffffff):
                    for flags in range(256):one(entry,stop,exceptionCode,flags,cookie)
    for entry in (0x5582f1,0x55828e,0x558230):
        for stop in (0,None):
            for exceptionCode in (0xe06d7363,0xc0000005):
                for cookie in (0,0xffffffff):
                    for flags in (0,2,4,0xffffffff):one(entry,stop,exceptionCode,flags,cookie,True)
            for high in (0x100,0x80000000,0xffffff00):
                for low in (0,1,2,0x66,0xff):one(entry,stop,0xc0000005,high|low,0xcafebabe)
    assert all(sha(ROOT/x['path'])==x['sha256'] for x in pins)
    create('result.json',dict(status='PASS_SCOPED_ARRAY_DISPATCH',checks=checks,cases=cases,outcomes=outcomes,visitedInstructions=len(visited),unvisitedInstructions=[a for a,_,_ in rows if int(a,16) not in visited],seconds=time.perf_counter()-began,scope='Actual numeric-prologue frames;three pinned level-zero scopeprofiles;all256flagbytes/highword equivalence samples;CPP/nonCPP exceptions;cookiepass/fail. Positivefilter/generalcallback59ED80 paths absent for these profiles,not treatedaszero. Stops before native localunwind/termination/securityfailure. Not OSexceptiondelivery,physicaltermination/nativeCPU/actualobjectcallbacks/fullunwind/nativepreservation/B7/adoption/gameplay proof.'))
    print(json.dumps(dict(status='PASS_SCOPED_ARRAY_DISPATCH',checks=checks,cases=cases,outcomes=outcomes,seconds=time.perf_counter()-began)))
except Exception:
    diagnostic=traceback.format_exc()
    with (OUT/'failure.txt').open('x',encoding='utf-8') as f:f.write(diagnostic)
    create('result.json',dict(status='FAIL',checks=checks,cases=cases,current=current,diagnostic=diagnostic));print(diagnostic);raise SystemExit(1)
