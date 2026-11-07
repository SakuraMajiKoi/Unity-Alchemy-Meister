"""Execute pinned retirement caller with synthetic nonmutating normal callees."""
from pathlib import Path
import json,hashlib,runpy,traceback,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save771/RetirementA';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    OUT.mkdir(exist_ok=False);parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];g=json.loads((OUT.parent/'restoration-graph-U.json').read_text());rows=[];pins=[]
    for address in ('00412cf0','00413c40'):
        pin=next(n['source'] for n in g['nodes'] if n['address']==address);p=ROOT/pin['path'];assert sha(p)==pin['sha256'];rows+=parse(p.read_text());pins.append(dict(path=pin['path'],sha256=sha(p)))
    base=ROOT/'Tools/Automation/NativeStringRecordMachine756.py';source=base.read_text();ns={};exec(compile(source,'retirement771-synthetic','exec'),ns);Machine=ns['Machine'];checks=0;visited=set();facts=[]
    def check(ok,why):
        nonlocal checks
        checks+=1
        if not ok:raise AssertionError(why)
    owner=0x100000;head=0x300000;vtable=0x320000;callback=0x700001
    members=[(0x46a190,0xa4c2c),(0x470ad0,0xa4b78),(0x48d430,0xa4748),(0x44e490,0xa0700),
             (0x4849d0,0x4a884),(0x477680,0x4a39c),(0x46f100,0x49f24),(0x4545a0,0x14938),
             (0x48ff10,0x14500),(0x48a060,0x1401c),(0x464be0,0x13c08),(0x403aa0,0xc720),
             (0x403aa0,0x5238),(0x431690,0x4d7c),(0x48b350,0x4638),(0x48cec0,0x1c38),(0x466130,0x408),(0x4034d0,0)]
    for full,releaseResult,deleting in [(False,1,False),(True,1,False),(True,0,False),(True,1,True)]:
        m=Machine(rows);regions=[]
        def mapvm(offset,size):m.map(owner+offset,size);regions.append((owner+offset,size))
        mapvm(0,4);mapvm(0x737b4,4);mapvm(0x737c4,(41+41*6)*4);mapvm(0x593b4,4)
        for offset,size in [(0xa51c8,8),(0x73d44,8),(0x73d28,24),(0x73d08,8),(0x720a4,8),(0x6399c,52),(0x63970,12),(0x635c4,16),(0x57f90,12),(0x57f80,12)]:mapvm(offset,size)
        # Every field read by this caller is explicitly initialized. The rest
        # of native VM memory is unmapped; no invented known/default state.
        pointers=[owner+0x737b4]+[owner+0x737c4+i*4 for i in range(41+41*6)]
        objects=[]
        m.map(vtable,4);m.write(vtable,4,callback)
        for i,at in enumerate(pointers):
            obj=0x310000+i*16
            if full:m.map(obj,4);m.write(obj,4,vtable);objects.append(obj)
            m.write(at,4,obj if full else 0)
        module=0x99112233 if full else 0;m.write(owner+0x593b4,4,module)
        buffers={0xa51cc:0x350000,0x73d48:0x350100,0x720a8:0x350200,0x6399c+0x28:0x350300,0x63970:0x350400,0x635d0:0x350500,0x57f90:0x350600,0x57f80:0x350700}
        for offset,value in buffers.items():m.write(owner+offset,4,value if full else 0)
        m.write(owner+0x73d3c,4,16 if full else 15);m.write(owner+0x73d38,4,7 if full else 0);m.write(owner+0x73d28,4,0x350800 if full else 0)
        m.map(head,8);m.write(owner+0x73d08,4,head);m.write(owner+0x73d0c,4,2 if full else 0)
        listNodes=[0x330000,0x330100] if full else []
        for i,at in enumerate(listNodes):m.map(at,4);m.write(at,4,listNodes[i+1] if i+1<len(listNodes) else head)
        m.write(head,4,listNodes[0] if listNodes else head);m.write(head+4,4,listNodes[-1] if listNodes else head)
        vector=0x360000 if full else 0;count=2 if full else 0
        m.write(owner+0x6399c+0x18,4,vector);m.write(owner+0x6399c+0x1c,4,vector+count*28);m.write(owner+0x6399c+0x20,4,vector+count*28)
        m.map(0x5740c4,4);m.write(0x5740c4,4,0x700002);m.map(0x574424,4);m.write(0x574424,4,0x700003)
        events=[];virtual=[];freed=[];memberCalls=[];elementCalls=[]
        def virtualDelete(mm):
            check(mm.read(mm.r['ESP']+4,4)==1,'virtual deleting receiver receives flag1');virtual.append(mm.r['ECX']);events.append('virtual');return 4,0x12345678
        def moduleRelease(mm):
            check(mm.read(mm.r['ESP']+4,4)==module,'release actual selected module handle');events.append('module');return 4,releaseResult
        def comRelease(mm):events.append('COM');return 0,0
        def free(mm):freed.append(mm.read(mm.r['ESP']+4,4));events.append('free');return 0,0x12345678
        def member(target):
            def run(mm):memberCalls.append((target,mm.r['ECX']-owner));events.append('member');return 0,0x12345678
            return run
        def prelude(mm):check(mm.r['ECX']==owner,'initial40F750receiver is VM');events.append('prelude');return 0,0
        def array(mm):
            args=[mm.read(mm.r['ESP']+4+i*4,4) for i in range(4)]
            check(args==[owner+0x635e0,0x1c,0x20,0x44c8b0],'array cleanup raw callback/extent arguments retained,not a guessed destructor body');events.append('array');return 16,0
        def element(mm):
            args=[mm.read(mm.r['ESP']+4+i*4,4) for i in range(2)];elementCalls.append(args);return 0,0
        m.hooks={callback:virtualDelete,0x700002:moduleRelease,0x700003:comRelease,0x556960:free,0x557251:free,0x40f750:prelude,0x55828e:array,0x40b030:element,**{fn:member(fn) for fn,_ in members}}
        saved=dict(m.r);sp=m.r['ESP'];fs=m.fs;m.run(0x413c40,(int(deleting),),owner)
        check(virtual==objects,'single then41then41x6virtual receivers in exact array order')
        check(events.count('COM')==1 and events.count('module')==int(full),'COMcallonce/moduleonlynonnull')
        if full:check(events.index('module')>events.index('virtual') and events.index('module')<events.index('COM')<events.index('member'),'module release precedes COM then remaining member retirement')
        check(memberCalls==members,'member nativecall/receiver order retained')
        check(elementCalls==[[owner+0x6399c+0x24,vector+i*28] for i in range(count)],'28byte vector element traversal and raw helper args')
        expectedFree=[]
        if full:expectedFree+=[buffers[0xa51cc],buffers[0x73d48],0x350800]
        expectedFree+=listNodes+[head]
        if full:expectedFree+=[buffers[0x720a8],buffers[0x6399c+0x28],vector,buffers[0x63970]]
        expectedFree+=[buffers[0x635d0] if full else 0]
        if full:expectedFree+=[buffers[0x57f90],buffers[0x57f80]]
        if deleting:expectedFree+=[owner]
        check(freed==expectedFree,'normal selected frees including unconditional null635D0 and optional outer deletion')
        check(m.read(owner+0x593b4,4)==module,'native body leaves module field stale;no invented clear')
        check(all(m.read(at,4)==(objects[i] if full else 0) for i,at in enumerate(pointers)),'virtual receiver array fields not automatically nulled')
        check(m.read(owner+0x73d3c,4)==15 and m.read(owner+0x73d38,4)==0 and m.read(owner+0x73d28,1)==0,'string normal cleanup resets cap/length/first byte')
        check(m.read(head,4)==head and m.read(head+4,4)==head and m.read(owner+0x73d0c,4)==0,'linked head/counter reset before synthetic frees')
        for offset in (0xa51cc,0x73d48,0x720a8,0x63970,0x57f90,0x57f80):check(m.read(owner+offset,4)==0,'selected normal owned pointer clears')
        check(all(m.read(owner+0x6399c+off,4)==0 for off in (0x18,0x1c,0x20,0x28,0x2c,0x30)),'raw vector/scratch spans zeroed')
        check(m.r['EAX']==owner and m.r['ESP']==sp+8 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'normal wrapper ABI/FS/nonvolatile state')
        allowed=set(range(m.STACK,m.STACK+0x10000))|set(range(head,head+8))
        for at,size in regions:allowed.update(range(at,at+size))
        check(m.writes<=allowed,'normal caller writes only explicit mapped VM/list/stack cells under opaque nonmutating callee contracts')
        visited.update(m.visited);facts.append(dict(full=full,moduleResult=releaseResult,deleting=deleting,virtualReceivers=len(virtual),memberCalls=memberCalls,freeOrder=freed,elementCalls=elementCalls))
    create('result.json',dict(status='PASS_SCOPED_VM_RETIREMENT_CALLER',checks=checks,cases=len(facts),visitedInstructions=len(visited),sources=pins,machine=dict(path=base.relative_to(ROOT).as_posix(),sha256=sha(base)),facts=facts,
        scope='Pinned269instruction412CF0plus14instructionwrapper;syntheticinitializednonaliasreceivers/member/free/module/COM/arraynormalcontracts. Opaque callees do not mutate VM/alias/global state and preserve nonvolatile registers/FS. No realfree/moduleunload/COM/message/exception/reentry/callback/member/heap/hostnativeorcanonicalretirementclosure. Allretiredpointersremainonlyinexplicitisolatedsyntheticmemory.'))
    print(json.dumps(dict(status='PASS_SCOPED_VM_RETIREMENT_CALLER',checks=checks,cases=len(facts),visitedInstructions=len(visited))))
if __name__=='__main__':
    try:main()
    except Exception:
        raw=traceback.format_exc()
        if OUT.is_dir():create('failure.json',dict(raw=raw))
        print(raw);sys.exit(1)
