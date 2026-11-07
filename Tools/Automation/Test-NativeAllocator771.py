"""Pinned realloc/retry caller branches; explicit synthetic OS/helper contracts."""
from pathlib import Path
import json,hashlib,runpy,traceback,sys,math
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save771/AllocatorA';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    OUT.mkdir(exist_ok=False);g=json.loads((OUT.parent/'restoration-graph-U.json').read_text());parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];rows=[];pins=[]
    for address in ('0055c998','0056053d'):
        pin=next(n['source'] for n in g['nodes'] if n['address']==address);p=ROOT/pin['path'];assert sha(p)==pin['sha256'];rows+=parse(p.read_text());pins.append(dict(path=pin['path'],sha256=sha(p)))
    base=ROOT/'Tools/Automation/NativeStringRecordMachine756.py';source=base.read_text();mark="            elif op in ('INC','DEC'):";assert source.count(mark)==1
    source=source.replace(mark,"""            elif op=='OR':
                x,y=map(self.get,a);value=x|y;self.put(a[0],value);self.zf=(value&0xffffffff)==0;self.sf=bool(value&0x80000000);self.cf=self.of=False
"""+mark)
    with (OUT/'restricted-machine.py').open('x',encoding='utf-8') as f:f.write(source)
    ns={};exec(compile(source,'allocator771-synthetic','exec'),ns);Machine=ns['Machine'];Boundary=ns['Boundary'];checks=0;visited=set();facts=[]
    def check(ok,why):
        nonlocal checks
        checks+=1
        if not ok:raise AssertionError(why)
    def setup():
        m=Machine(rows)
        for at,value in [(0x5cd5e0,0x880001),(0x5cd688,0),(0x5ccd2c,0),(0x5741b8,0x710001),(0x574094,0x710002),(0x5740b8,0x710003),(0x330000,0xa5a5a5a5)]:m.map(at,4);m.write(at,4,value)
        return m
    cases=[dict(name='null-size0',old=0,size=0,allocationResult=0),dict(name='null-size8',old=0,size=8,allocationResult=0x123400),
           dict(name='nonnull-size0',old=0x120000,size=0),dict(name='heap-success',old=0x120000,size=8,heap=[0x123400]),
           dict(name='heap-max-size-success',old=0x120000,size=0xffffffe0,heap=[0x123400]),
           dict(name='heap-failure',old=0x120000,size=8,heap=[0]),
           dict(name='handler-declines',old=0x120000,size=8,heap=[0],mode=1,handler=[0]),
           dict(name='handler-retries-success',old=0x120000,size=8,heap=[0,0x123400],mode=1,handler=[1]),
           dict(name='handler-retries-twice',old=0x120000,size=8,heap=[0,0,0x123400],mode=1,handler=[1,1])]
    for size in (0xffffffe1,0xffffffff):
        for handler in (0,1):cases.append(dict(name=f'oversize-{size}-{handler}',old=0x120000,size=size,handler=[handler]))
    for maximum in (0,1,999,1000,1001,1999,2000):
        attempts=maximum//1000+1
        cases.append(dict(name=f'outer-fails-{maximum}',wrapper=True,old=0x120000,size=8,maximum=maximum,heap=[0]*attempts))
    cases.extend([dict(name='outer-second-success',wrapper=True,old=0x120000,size=8,maximum=1000,heap=[0,0x123400]),
                  dict(name='outer-zero-size-no-sleep',wrapper=True,old=0x120000,size=0,maximum=2000)])
    for c in cases:
        m=setup();mode=c.get('mode',0);maximum=c.get('maximum',0);m.write(0x5cd688,4,mode);m.write(0x5ccd2c,4,maximum)
        events=[];heap=[];handlers=[];sleeps=[];new=[];frees=[];records=0
        def arg(mm,i):return mm.read(mm.r['ESP']+4+i*4,4)
        def allocate(mm):new.append(arg(mm,0));events.append('allocate');return 0,c['allocationResult']
        def free(mm):frees.append(arg(mm,0));events.append('free');return 0,0x778899
        def heaprealloc(mm):
            values=[arg(mm,i) for i in range(4)];check(values==[0x880001,0,c['old'],c['size']],'HeapReAlloc argument order/heap/flags/pointer/size')
            i=len(heap);check(i<len(c.get('heap',[])),'bounded expected heap attempt');heap.append(values);events.append('heap');return 16,c['heap'][i]
        def handler(mm):
            check(arg(mm,0)==c['size'],'callback receives requested size');i=len(handlers);check(i<len(c.get('handler',[])),'bounded expected handler attempt');handlers.append(arg(mm,0));events.append('handler');return 0,c['handler'][i]
        def errorowner(mm):
            nonlocal records
            records+=1;events.append('record-owner');return 0,0x330000
        def last(mm):events.append('last-error');return 0,0x2468
        def convert(mm):check(arg(mm,0)==0x2468,'converter consumes explicit synthetic OS error');events.append('convert');return 0,0x369a
        def sleep(mm):sleeps.append(arg(mm,0));events.append('sleep');return 4,0
        m.hooks={0x55c713:allocate,0x55b5eb:free,0x710001:heaprealloc,0x55848f:handler,0x55e2a1:errorowner,0x710002:last,0x55e25f:convert,0x710003:sleep}
        saved=dict(m.r);sp=m.r['ESP'];fs=m.fs;result=m.run(0x56053d if c.get('wrapper') else 0x55c998,(c['old'],c['size']),0)
        if c['old']==0:
            expected=c['allocationResult'];check(new==[c['size']] and not heap and not frees,'null pointer delegates to allocation helper without guessing result')
        elif c['size']==0:
            expected=0;check(frees==[c['old']] and not heap and not handlers,'nonnull zero-size delegates release then returns zero')
        elif c['size']>0xffffffe0:
            expected=0;check(not heap and len(handlers)==1 and records==1 and m.read(0x330000,4)==12,'oversize no heap call/callback then literal12 record')
            check(events==['handler','record-owner'],'oversize ignores callback result and does not query last error')
        else:
            expected=c['heap'][-1];check(len(heap)==len(c['heap']),'all modeled heap attempts observed')
            failures=sum(x==0 for x in c['heap']);expectedRecords=failures-len(handlers) if mode and expected!=0 else failures
            if mode and expected==0:expectedRecords=1
            check(records==expectedRecords,'error records occur only after an inner attempt returns failure')
            for i,event in enumerate(events):
                if event=='record-owner':check(events[i:i+3]==['record-owner','last-error','convert'],'failure record pointer/query/conversion order')
            if records:check(m.read(0x330000,4)==0x369a,'converted error writes returned record')
        if c.get('wrapper') and c['size']!=0 and maximum>0:
            expectedSleeps=[0] if expected else list(range(0,maximum+1,1000));check(sleeps==expectedSleeps,'outer retry counter/sleep order for finite tested maximum')
        else:check(not sleeps,'no outer retry callback on unsupported/inactive branch')
        check(result==expected,'native wrapper/helper result')
        check(m.r['ESP']==sp+4 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'normal cdecl ABI/FS/nonvolatile preservation')
        check(m.writes<=set(range(m.STACK,m.STACK+0x10000))|set(range(0x330000,0x330004)),'normal caller writes only stack and explicit synthetic failure record')
        visited.update(m.visited);facts.append(dict(case=c,result=result,events=events,heapCalls=len(heap),handlerCalls=len(handlers),sleepCounters=sleeps,errorRecords=records))
    # Decisive bounded counterexample to wrap-implies-stop. This starts at the
    # admitted PUSH ESI instruction, with an explicit synthetic caller frame;
    # it stops at the next inner allocation call rather than running forever.
    m=setup();m.write(0x5ccd2c,4,0xfffffffe);m.r['EBP']=m.STACK+0x7000;m.r['ESI']=0xfffffc18;m.write(m.r['EBP']+8,4,0x120000);m.write(m.r['EBP']+12,4,8);delays=[]
    def delayed(mm):delays.append(mm.read(mm.r['ESP']+4,4));return 4,0
    def stop(mm):raise Boundary(0x55c998)
    m.hooks={0x710003:delayed,0x55c998:stop};reentered=False
    try:m.run(0x560566)
    except Boundary as e:reentered=e.target==0x55c998
    check(reentered and delays==[0xfffffc18] and m.r['ESI']==0,'wrapped counter passes unsigned max and reenters allocation,not sentinel stop')
    check(math.gcd(1000,1<<32)==8 and 0xffffffff%8!=0 and 0xfffffff8<=0xfffffffe,'conditional perpetual-failure residue proof;native maximum/writerdomainstillunknown')
    visited.update(m.visited)
    create('result.json',dict(status='PASS_SCOPED_NATIVE_ALLOCATOR_RETRY',checks=checks,cases=len(facts),wrapPrefixCases=1,visitedInstructions=len(visited),sources=pins,machineBase=dict(path=base.relative_to(ROOT).as_posix(),sha256=sha(base)),facts=facts,
        scope='Pinned68instruction55C998/32instruction56053D with explicit synthetic allocation/free/HeapReAlloc/new-handler/error-record/GetLastError/conversion/Sleepcontracts. Normal caller argument/order/branch/write/ABI only;oneboundedmidfunctionwrapprefix,not nativeOOM/infinite-run. No actual heap/API/callback/exception/refcount/fiberstate/nativeconfigdomain/callerretirement/runtimeadoption/gameplayclosure. Zero-normalizationINCbranchunreachablefromnormalnonzero-entryunderpreservedESIcalleecontracts;not an unconditional semantic proof.'))
    print(json.dumps(dict(status='PASS_SCOPED_NATIVE_ALLOCATOR_RETRY',checks=checks,cases=len(facts),wrapPrefixCases=1,visitedInstructions=len(visited))))
if __name__=='__main__':
    try:main()
    except Exception:
        raw=traceback.format_exc()
        if OUT.is_dir():create('failure.json',dict(raw=raw))
        print(raw);sys.exit(1)
