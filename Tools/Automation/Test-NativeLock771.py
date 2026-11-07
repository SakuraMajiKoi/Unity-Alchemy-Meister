"""Pinned lazy lock initialization with explicit synthetic runtime/API boundaries."""
from pathlib import Path
import json,hashlib,runpy,traceback,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save771/LockA';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    OUT.mkdir(exist_ok=False);g=json.loads((OUT.parent/'restoration-graph-U.json').read_text());parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];rows=[];pins=[]
    for address in ('00561b95','00561c57','00561b7e','005605c0','00560605'):
        pin=next(n['source'] for n in g['nodes'] if n['address']==address);p=ROOT/pin['path'];assert sha(p)==pin['sha256'];rows+=parse(p.read_text());pins.append(dict(path=pin['path'],sha256=sha(p)))
    base=ROOT/'Tools/Automation/NativeStringRecordMachine756.py';ns={};exec(compile(base.read_text(),'lock771-synthetic','exec'),ns);Machine=ns['Machine'];Boundary=ns['Boundary'];checks=0;visited=set();facts=[]
    def check(ok,why):
        nonlocal checks
        checks+=1
        if not ok:raise AssertionError(why)
    def setup(index,warm,lockReady=True,heapReady=True):
        m=Machine(rows);target=0x5c69e8+index*8;gate=0x5c69e8+10*8
        for at in sorted({target,gate}):m.map(at,8);m.write(at,4,0x320000 if at==gate and lockReady else 0);m.write(at+4,4,0x76543210)
        if warm:m.write(target,4,0x320000 if index==10 else 0x320100)
        for at,value in [(0x5cd5e0,int(heapReady)),(0x574078,0x710001),(0x57418c,0x710002),(0x57407c,0x710003),(0x330000,0xa5a5a5a5)]:m.map(at,4);m.write(at,4,value)
        m.map(0x310000,24);return m,target,gate
    cases=[dict(name=f'warm-{i}',index=i,warm=True) for i in (1,8,10)]
    cases += [dict(name='cold-success',index=8,warm=False,init=1),dict(name='cold-highbit-success',index=8,warm=False,init=0x80000000),
              dict(name='allocation-fails',index=8,warm=False,allocation=0),dict(name='initialization-fails',index=8,warm=False,init=0),dict(name='publisher-before-locked-recheck',index=8,warm=False,race=True)]
    for c in cases:
        m,target,gate=setup(c['index'],c['warm']);events=[];allocs=[];inits=[];frees=[];finals=[];enters=[];leaves=[]
        def arg(mm,i=0):return mm.read(mm.r['ESP']+4+4*i,4)
        def allocate(mm):check(arg(mm)==24,'allocate exactly24byte candidate');allocs.append(arg(mm));events.append('allocate');return 0,c.get('allocation',0x310000)
        def enter(mm):
            check(arg(mm)==0x320000,'warm lock10 pointer passed to EnterCriticalSection boundary');enters.append(arg(mm));events.append('enter10')
            if c.get('race'):mm.write(target,4,0x320200)
            return 4,0
        def initialize(mm):
            check([arg(mm,0),arg(mm,1)]==[0x310000,4000],'candidate/spin literal from native call')
            inits.append(arg(mm));events.append('initialize')
            # This write is an explicit synthetic API effect, not Windows CS
            # layout, initialization/thread-safety or host-heap acceptance.
            for i in range(24):mm.write(0x310000+i,1,(i+17)&255)
            return 8,c.get('init',1)
        def free(mm):check(arg(mm)==0x310000,'free losing/failed candidate');frees.append(arg(mm));events.append('free');return 0,0x11111111
        def error(mm):events.append('record-owner');return 0,0x330000
        def final(mm):
            check(mm.read(mm.r['EBP']-4,4)==0xfffffffe,'caller publishes cleanup-state-2 before opaque finally boundary');finals.append(True);events.append('finally-boundary');return 0,0x22222222
        def leave(mm):leaves.append(arg(mm));return 4,0
        m.hooks={0x5604ac:allocate,0x710001:enter,0x710002:initialize,0x55b5eb:free,0x55e2a1:error,0x561c4e:final,0x710003:leave}
        saved=dict(m.r);sp=m.r['ESP'];fs=m.fs;initial=m.read(target,4);result=m.run(0x561b95,(c['index'],),0)
        failed=not c.get('allocation',0x310000) or c.get('init',1)==0
        expected=initial if c['warm'] else 0 if failed else 0x320200 if c.get('race') else 0x310000
        check(result==int(not failed) and m.read(target,4)==expected,'warm/cold/failure/race result and single-pointer publication')
        check(m.read(target+4,4)==0x76543210 and m.read(gate+4,4)==0x76543210,'slot companion words untouched')
        check(len(allocs)==int(not c['warm']),'warm path bypasses allocation')
        check(len(enters)==int(not c['warm'] and bool(c.get('allocation',0x310000))),'allocation precedes warm serialization gate')
        check(len(inits)==int(not c['warm'] and bool(c.get('allocation',0x310000)) and not c.get('race')),'losing race bypasses CS initialization')
        check(len(frees)==int(c.get('race',False) or c.get('init',1)==0),'free exactly failed/losing candidate')
        check(len(finals)==len(enters),'opaque finally boundary only after locked initialization/recheck paths')
        if failed:check(m.read(0x330000,4)==12,'allocation/init failure writes literal12 to returned record')
        else:check(m.read(0x330000,4)==0xa5a5a5a5,'success leaves synthetic failure record unchanged')
        check(m.r['ESP']==sp+4 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'actual numeric EH prolog/epilog normal ABI/FS/nonvolatile restoration')
        allowed=set(range(m.STACK,m.STACK+0x10000))|set(range(target,target+4))|set(range(0x310000,0x310018))|set(range(0x330000,0x330004))
        check(m.writes<=allowed,'normal writes confined to stack/selected slot/explicit synthetic candidate and failure record')
        if expected:
            saved=dict(m.r);sp=m.r['ESP'];m.run(0x561b7e,(c['index'],),0)
            check(leaves==[expected] and m.r['ESP']==sp+4 and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'release wrapper forwards selected slot pointer/normal ABI only')
        visited.update(m.visited);facts.append(dict(case=c,result=result,events=events,published=expected))
    # Stop before unknown global diagnostic/failure helpers; do not invent a
    # benign return/fatal behavior for the missing CRT bootstrap path.
    m,target,gate=setup(8,False,heapReady=False);seen=False
    def globalBoundary(mm):raise Boundary(0x566e2b)
    m.hooks={0x566e2b:globalBoundary}
    try:m.run(0x561b95,(8,),0)
    except Boundary as e:seen=e.target==0x566e2b
    check(seen and m.read(target,4)==0,'absent heap stops at first unproved diagnostic boundary before slot publication');visited.update(m.visited)
    # Cold index10 recurses under explicit nonmutating setup/callee contracts.
    # One recursive call is enough; never run an unbounded failure loop.
    m,target,gate=setup(10,False,lockReady=False);seen=False
    def allocated(mm):return 0,0x310000
    def recursiveBoundary(mm):raise Boundary(0x561b95)
    m.hooks={0x5604ac:allocated,0x561b95:recursiveBoundary}
    try:m.run(0x561b95,(10,),0)
    except Boundary as e:seen=e.target==0x561b95
    check(seen and m.read(target,4)==0,'cold index10 reenters initializer before publication under admitted synthetic setup assumptions');visited.update(m.visited)
    create('result.json',dict(status='PASS_SCOPED_NATIVE_LOCK_INITIALIZATION',checks=checks,cases=len(cases),prefixCases=2,visitedInstructions=len(visited),sources=pins,machine=dict(path=base.relative_to(ROOT).as_posix(),sha256=sha(base)),facts=facts,
        scope='Numeric561B95/561C57/561B7Ewithactualpinned5605C0/560605normalEHhelperinstructions;syntheticallocation/EnterCS/InitializeCS/LeaveCS/error/finallycontracts. Single-threadedinterleavingfixture,not nativeOS/threading/raceproof. Heapbootstrapabsence/coldlock10stopatboundedunknown/recursiveboundaries. Nativeglobalbootstrap/lock10preinitialization/criticalsectioneffects/exceptions/alias/callerlifetimeremainunestablished;opaque561C4Enotassumedrelease/no-op.'))
    print(json.dumps(dict(status='PASS_SCOPED_NATIVE_LOCK_INITIALIZATION',checks=checks,cases=len(cases),prefixCases=2,visitedInstructions=len(visited))))
if __name__=='__main__':
    try:main()
    except Exception:
        raw=traceback.format_exc()
        if OUT.is_dir():create('failure.json',dict(raw=raw))
        print(raw);sys.exit(1)
