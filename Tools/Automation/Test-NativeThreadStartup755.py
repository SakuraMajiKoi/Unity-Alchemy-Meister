"""Fixed FLS/TLS selection matrix through the first unreviewed startup call."""
from pathlib import Path
import ast,copy,hashlib,json,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save755/StartupA';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8'))
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
checks=cases=0;current=None
try:
    intent=read(ROOT/'Tools/Artifacts/Save755/ThreadHeapA/intent.json');assert all(sha(ROOT/x['path'])==x['sha256'] for x in intent['sources'])
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];code={};pins=list(intent['sources'])
    for x in pins:
        if x['path'].endswith('.txt'):
            for a,op,v in parse((ROOT/x['path']).read_text(encoding='utf-8')):code[int(a,16)]=(op,v)
    folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/9a576e181da241dcbbb45008fb142e9b';result=read(folder/'result.json');f=next(x for x in result['acceptance']['functions'] if x['address']=='0055dc58');p=folder/'exports/function-0055dc58.txt';assert sha(p)==f['disassembly_sha256']
    for a,op,v in parse(p.read_text(encoding='utf-8')):code[int(a,16)]=(op,v)
    pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    parent=ROOT/'Tools/Automation/Test-NativeThreadHeap755.py';tree=ast.parse(parent.read_text(encoding='utf-8'));node=copy.deepcopy(next(n for t in tree.body if isinstance(t,ast.Try) for n in t.body if isinstance(n,ast.ClassDef) and n.name=='Model'))
    class Extend(ast.NodeTransformer):
        count=0
        def visit_If(self,n):
            n=self.generic_visit(n)
            if ast.unparse(n.test)=="op == 'TEST'":
                n.test=ast.parse("op in ('CMP','TEST')",mode='eval').body
                n.body=ast.parse("a,b=map(self.get,args)\nself.zf=(a==b) if op=='CMP' else (a&b)==0\nself.cf=(a<b) if op=='CMP' else False").body;self.count+=1
            return n
    extension=Extend();node=extension.visit(node);assert extension.count==1
    generated=ast.fix_missing_locations(ast.Module(body=[node],type_ignores=[]));(OUT/'model-with-cmp.py').write_text(ast.unparse(generated)+'\n',encoding='utf-8')
    meta=read(ROOT/'Tools/Artifacts/Save755/fixed-thread-metadata-A.json');names={int(x['iat'],16):x['symbol'] for x in meta['imports']}
    api={name:0x710000+i*0x100 for i,name in enumerate(sorted(set(names.values())|{'FlsGetValue'}))};reverse={v:k for k,v in api.items()}
    class Boundary(Exception):
        def __init__(self,target):self.target=target
    ordered=sorted(code);env=dict(code=code,following={a:b for a,b in zip(ordered,ordered[1:])},api=api,reverse=reverse,names=names,Boundary=Boundary);exec(compile(generated,'<bounded-startup-model755>','exec'),env);Base=env['Model']
    for p in (parent,Path(__file__)):pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    create('intent.json',dict(sources=pins,scope='Actualnumeric55DC58startupthrough55C210frontier. All16FLSsymbolavailabilitycombinations plusTlsAlloc/initialcache-setfailure. SyntheticWinAPIresults;no fullCRTstartup/actualFLS/threadstate/seed/adoption grant.'))
    slots=(0x5cc9ec,0x5cc9f0,0x5cc9f4,0x5cc9f8);symbols={0x59eddc:0,0x59edd0:1,0x59edc4:2,0x59edbc:3};resolved=tuple(0x720000+i*0x100 for i in range(4))
    class Model(Base):
        def __init__(self,mask,index,setSuccess,module=True):
            super().__init__('fls',False,0,0,0);self.mask=mask;self.index=index;self.setSuccess=setSuccess;self.module=module
            for address in slots:self.mem.pop(address,None)
        def put(self,x,v):
            if '[' in x and self.address(x) in slots+(0x5c6834,):
                address=self.address(x);self.mem[address]=v&0xffffffff;self.writes.append((address,v&0xffffffff))
            else:super().put(x,v)
        def invoke(self,name):
            if name not in ('GetModuleHandleW','GetProcAddress','TlsAlloc','TlsSetValue'):return super().invoke(name)
            size={'GetModuleHandleW':1,'GetProcAddress':2,'TlsAlloc':0,'TlsSetValue':2}[name];sp=self.r['ESP'];args=tuple(self.mem[sp+4+4*k] for k in range(size));self.apiEvents.append((name,args))
            if name=='GetModuleHandleW':assert args==(0x59eda0,);value=0x505000 if self.module else 0
            elif name=='GetProcAddress':assert args[0]==0x505000;index=symbols[args[1]];value=resolved[index] if self.mask&(1<<index) else 0
            elif name=='TlsAlloc':value=self.index
            else:
                assert args[0]==self.index
                if self.setSuccess:self.cache=args[1]
                value=int(self.setSuccess)
            self.r['EAX']=value;self.r['ECX']=0xdeadbeef;self.r['EDX']=0xfeedface;ret=self.pop();self.r['ESP']+=size*4;return ret
    def check(yes,why):
        global checks
        checks+=1
        if not yes:raise AssertionError(why)
    visited=set()
    for mask in range(16):
        for index,setSuccess in ((0xffffffff,True),(9,False),(9,True)):
            current=dict(mask=mask,index=index,setSuccess=setSuccess);m=Model(mask,index,setSuccess);boundary=None
            try:m.run(0x55dc58)
            except Boundary as b:boundary=b.target
            expected=resolved if mask==15 else (0x55d968,api['TlsGetValue'],api['TlsSetValue'],api['TlsFree'])
            check(tuple(m.mem[a] for a in slots)==expected,'FLSonlyifallfoursymbolsavailable;otherwisecompleteTLSfallback')
            check(m.mem[0x5c6834]==index,'cacheindexpublishedfromTlsAllocresult')
            check(boundary==(0x55c210 if index!=0xffffffff and setSuccess else None),'stopbeforeunreviewedstartupnormalcall;index/cachefailure returns0')
            if boundary:check(m.cache==expected[1],'cachecontainsgetterfunction,notPTDobject')
            else:check(m.r['EAX']==0 and m.r['ESP']==m.initial['ESP']+4,'startupfailureflag/returnstack')
            check(m.apiEvents[0]==('GetModuleHandleW',(0x59eda0,)) and len([x for x in m.apiEvents if x[0]=='GetProcAddress'])==4,'actualmodule/symbollookuporder')
            visited.update(m.visited);cases+=1
    m=Model(15,9,True,False)
    try:m.run(0x55dc58);raise AssertionError('missingmodulecleanupfrontierlost')
    except Boundary as b:check(b.target==0x55d9a5 and not m.writes,'missingmodule stopsbeforeunreviewedcleanup')
    cases+=1;visited.update(m.visited)
    assert all(sha(ROOT/x['path'])==x['sha256'] for x in pins)
    create('result.json',dict(status='PASS_SCOPED_STARTUP_SELECTION',checks=checks,cases=cases,visitedInstructions=len(visited),scope='All16functionavailabilitymasks;TLScachecreation/setfailure;missingmodulestopsatcleanup. Successfulroute stopsbefore55C210,thenencoding/PTDallocation/init remainunexecuted. SyntheticAPI/modelonly;no actualFLS/TLS/heap/nativebootstrap/seedcontinuity/preservation/B7/adoption acceptance.'))
    print(json.dumps(dict(status='PASS_SCOPED_STARTUP_SELECTION',checks=checks,cases=cases,visitedInstructions=len(visited))))
except Exception:
    diagnostic=traceback.format_exc();create('result.json',dict(status='FAIL',checks=checks,cases=cases,current=current,diagnostic=diagnostic));(OUT/'failure.txt').write_text(diagnostic,encoding='utf-8');print(diagnostic);raise SystemExit(1)
