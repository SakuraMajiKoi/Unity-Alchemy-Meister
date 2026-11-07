"""Bounded numeric startup-status and platform-config branches; APIs/callbacks synthetic."""
from pathlib import Path
import json,hashlib,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769/BranchesB';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    graph=json.loads((OUT.parent/'restoration-graph-R.json').read_text());parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];rows=[];pins=[]
    for address in ('004165c0','0049610f','0049616e','004052e0'):
        source=next(n['source'] for n in graph['nodes'] if n['address']==address);p=ROOT/source['path'];assert sha(p)==source['sha256'];rows.extend(parse(p.read_text()));pins.append(dict(path=source['path'],sha256=sha(p)))
    base=ROOT/'Tools/Automation/NativeStringRecordMachine756.py';text=base.read_text();mark="            elif op in ('INC','DEC'):";assert text.count(mark)==1
    text=text.replace(mark,"""            elif op=='ROL':
                x=self.get(a[0]);shift=self.get(a[1])&31
                if shift:
                    value=((x<<shift)|(x>>(32-shift)))&MASK;self.put(a[0],value);self.cf=bool(value&1)
                    if shift==1:self.of=bool((value>>31)^(value&1))
            elif op=='SETNZ':self.put(v,int(not self.zf))
            elif op=='LEAVE':self.r['ESP']=self.r['EBP'];self.r['EBP']=self.pop()
"""+mark)
    create('machine-scope.json',dict(base=dict(path=base.relative_to(ROOT).as_posix(),sha256=sha(base)),delta='ROL32/SETNZ/LEAVE only. Multi-bit ROL OF is not defined/modelled; no instruction consumes it before flags reset. Existing synthetic CALL contracts preserve nonvolatile registers and may clobber caller-save registers. Not nativeCPU/ABI/API/unwind verification.'))
    with (OUT/'restricted-machine.py').open('x',encoding='utf-8') as f:f.write(text)
    ns={};exec(compile(text,'startup769-restricted','exec'),ns);Machine=ns['Machine'];checks=cases=0;visited=set();facts=[]
    def check(ok,why):
        nonlocal checks
        checks+=1
        if not ok:raise AssertionError(why)
    # Expected rotation uses independent bit-string rearrangement.
    def rotated(x):
        bits=f'{x:032b}';return int(bits[11:]+bits[:11],2)
    owner=0x100000;callback=0x700001
    for seed in (0,1,0x80000000,0xffffffff,0x12345678):
      for guard in sorted({0,1,0x80000000,0xffffffff,rotated(seed)}):
       for present,result,change in [(False,0,0),(True,0,0),(True,0,1),(True,0,2),(True,1,0),(True,0xffffffff,0)]:
        m=Machine(rows);m.map(owner+0x593ac,16);m.write(owner+0x593ac,4,guard);m.write(owner+0x593b0,4,seed);m.write(owner+0x593b8,4,callback if present else 0)
        saved=dict(m.r);fs=m.fs;sp=m.r['ESP'];events=[]
        def call(mm):
            check(mm.r['ECX']==owner,'optional callback observes original ECX at call site; no signature inferred')
            events.append('callback')
            if change==1:mm.write(owner+0x593ac,4,rotated(seed))
            if change==2:mm.write(owner+0x593b0,4,seed^0x80000001)
            return 0,result
        m.hooks={callback:call};actual=m.run(0x4165c0,(),owner)
        afterGuard=rotated(seed) if change==1 else guard;afterSeed=seed^0x80000001 if change==2 else seed
        expected=1 if present and result!=0 else int(afterGuard==0 or rotated(afterSeed)!=afterGuard)
        check(actual==expected,'status reads callback result then current fields, not stale pre-callback guard values')
        check(events==(['callback'] if present else []),'callback absent versus exactly once')
        check(m.r['ESP']==sp+4 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'status normal-return ABI')
        allowed=set(range(m.STACK,m.STACK+0x10000))|(set(range(owner+0x593ac,owner+0x593b4)) if change else set())
        check(m.writes<=allowed,'status itself writes only its stack; field changes are explicit synthetic callback effects')
        cases+=1;visited.update(m.visited)
    # A successful nonzero callback exits before reading either validation field.
    m=Machine(rows);m.map(owner+0x593b8,4);m.write(owner+0x593b8,4,callback);m.hooks={callback:lambda mm:(0,1)}
    check(m.run(0x4165c0,(),owner)==1,'nonzero callback does not dereference unmapped validation fields');cases+=1;visited.update(m.visited)
    #4052E0's existing14-instruction producer rotates raw input left21;
    #4165C0 rotates that value left11, completing a full DWORD turn.
    for rawSeed in (0,1,0x7fffffff,0x80000000,0xffffffff,0x12345678):
        m=Machine(rows);m.map(owner+0x593ac,16);m.write(owner+0x593ac,4,rawSeed);m.write(owner+0x593b8,4,0)
        bits=f'{rawSeed:032b}';expectedEncoded=int(bits[21:]+bits[:21],2);saved=dict(m.r);sp=m.r['ESP'];fs=m.fs
        encoded=m.run(0x4052e0,(rawSeed,),owner)
        check(encoded==expectedEncoded,'pinned raw validation producer is exact rotate-left21')
        check(m.r['ESP']==sp+8 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'producer normal ABI')
        m.write(owner+0x593b0,4,encoded)
        check(m.run(0x4165c0,(),owner)==int(rawSeed==0),'inverse rotation pair accepts only matching nonzero raw seed when callback absent')
        cases+=1;visited.update(m.visited)
    statusCases=cases
    # Registry outcomes are explicit synthetic contracts, including adversarial
    # output writes before a failure/type mismatch; no real Windows call occurs.
    registryCases=[(0,0,4,0,4),(0,0,4,1,4),(0,0,4,0xffffffff,4),(0,0,1,0x13579bdf,4),(0,234,4,0x2468ace0,2),(5,0,4,0,4),(0,0,4,1,2)]
    cachePointers=(0x710001,0x710002);config=0x5b5d00;cache=0x5c9cf4
    for cacheMode in (0,1,2,3):
     for available in ((False,True) if cacheMode==0 else (False,)):
      for initial in (0xffffffff,0,1):
       for openResult,queryResult,valueType,value,size in (registryCases if initial==0xffffffff else [(0,0,4,0,4)]):
        m=Machine(rows);m.map(config,4);m.write(config,4,initial);m.map(cache,8)
        first=cachePointers[0] if cacheMode&1 else 0;second=cachePointers[1] if cacheMode&2 else 0
        m.write(cache+4,4,first);m.write(cache,4,second)
        for iat,n in [(0x574000,0x18),(0x5740c8,8),(0x574138,4)]:m.map(iat,n)
        ids=dict(open=0x720001,query=0x720002,close=0x720003,get=0x720004,load=0x720005,proc=0x720006)
        for iat,name in [(0x574000,'open'),(0x574010,'query'),(0x574014,'close'),(0x574138,'get'),(0x5740cc,'load'),(0x5740c8,'proc')]:m.write(iat,4,ids[name])
        events=[];arg=0x2468
        def args(mm,n):return [mm.read(mm.r['ESP']+4+i*4,4) for i in range(n)]
        def get(mm):
            (name,)=args(mm,1);check(name in (0x585d80,0x585d64),'fixed native module-name pointers, no string reads');events.append('get');return 4,(0x810000+(name==0x585d64)) if available else 0
        def load(mm):
            (name,)=args(mm,1);events.append('load');return 4,0x820000+(name==0x585d64)
        def proc(mm):
            handle,symbol=args(mm,2);check(symbol==0x585d70 and handle in (0x820000,0x820001),'resolved callback pointer and exact module handle');events.append('proc');return 8,cachePointers[handle-0x820000]
        def regOpen(mm):
            root,key,dest=args(mm,3);check(root==0x80000002 and key==0x585d38,'native registry root/subkey operands');events.append('open')
            if openResult==0:mm.write(dest,4,0x9999)
            return 12,openResult
        def query(mm):
            handle,name,reserved,kind,data,length=args(mm,6);check((handle,name,reserved,data)==(0x9999,0x585d54,0,config) and mm.read(length,4)==4,'native query inputs/size pointer and canonical cached config output')
            mm.write(kind,4,valueType);mm.write(data,4,value);mm.write(length,4,size);events.append('query');return 24,queryResult
        def close(mm):check(args(mm,1)==[0x9999],'close queried handle even when query/type fails');events.append('close');return 4,0
        def platform(mm):check(args(mm,1)==[arg],'native cached callback receives exact caller-pushed argument');events.append('callback');return 0,0
        m.hooks={ids['get']:get,ids['load']:load,ids['proc']:proc,ids['open']:regOpen,ids['query']:query,ids['close']:close,cachePointers[0]:platform,cachePointers[1]:platform}
        saved=dict(m.r);fs=m.fs;sp=m.r['ESP'];m.run(0x49616e,(arg,))
        resolved=(2 if available else 0) if cacheMode==0 else int(bool(first))+int(bool(second))
        helperSuccess=openResult==0 and queryResult==0 and valueType==4
        expected=initial if initial!=0xffffffff else int(value!=0) if helperSuccess else 0
        check(m.read(config,4)==expected,'selected caller resets failed/partial/type-mismatched query output, normalizes successful nonzero')
        check(events.count('get')==(2 if cacheMode==0 else 0) and events.count('load')==(2 if cacheMode==0 and available else 0),'only empty caches resolve; successful GetModuleHandle precedes LoadLibrary')
        check(events.count('open')==int(initial==0xffffffff) and events.count('query')==int(initial==0xffffffff and openResult==0) and events.count('close')==int(initial==0xffffffff and openResult==0),'registry query/close branch ordering')
        check(events.count('callback')==(resolved if expected==0 else 0),'config zero invokes present callbacks; nonzero suppresses them')
        check(m.r['ESP']==sp+8 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'complete config/callback normal ABI')
        check(m.writes<=set(range(m.STACK,m.STACK+0x10000))|set(range(config,config+4))|set(range(cache,cache+8)),'bounded stack/config/cache writes only')
        facts.append(dict(cacheMode=cacheMode,available=available,initial=initial,open=openResult,query=queryResult,type=valueType,size=size,final=expected,callbacks=events.count('callback')))
        cases+=1;visited.update(m.visited)
    create('result.json',dict(status='PASS_SCOPED_STARTUP_STATUS_CONFIG',checks=checks,cases=cases,statusCases=statusCases,configCases=cases-statusCases,visitedInstructions=len(visited),sources=pins+[dict(path=base.relative_to(ROOT).as_posix(),sha256=sha(base))],configFacts=facts,scope='Pinned31status+14inverseproducer+37registryhelper+70platformcaller numeric bodies, explicit synthetic callbacks/registry/module APIs and raw guard rotation. Normal ABI/bounded writes/branch/cache/type/output ordering only. No nativeCPU/OS/DLL/registry/callback ABI/exception/reentry/refcount/constructor/global lifecycle/caller isolation/persistence/gameplay acceptance. R16/R17 remain unfinished.'))
    print(json.dumps(dict(status='PASS_SCOPED_STARTUP_STATUS_CONFIG',checks=checks,cases=cases,statusCases=statusCases,configCases=cases-statusCases,visitedInstructions=len(visited))))
if __name__=='__main__':
    OUT.mkdir(exist_ok=False)
    try:main()
    except BaseException:
        raw=traceback.format_exc();create('failure.json',dict(status='FAIL',raw=raw));h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='Save769 native startup status/config branches',build='numeric-only',subsystem='native-save-load',classification='Restricted numeric fixture failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw,flush=True);raise SystemExit(1)
