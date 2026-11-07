"""Numeric facade constructor alias/knownness with opaque child contracts."""
from pathlib import Path
import json,hashlib,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save776/ConstructorB';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    OUT.mkdir(exist_ok=False);g=json.loads((OUT.parent/'restoration-graph-X.json').read_text());parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];rows=[];pins=[]
    for address in ('00469be0','004034c0'):
        pin=next(n['source'] for n in g['nodes'] if n['address']==address);p=ROOT/pin['path'];assert sha(p)==pin['sha256'];rows+=parse(p.read_text());pins.append(dict(path=pin['path'],sha256=sha(p)))
    base=ROOT/'Tools/Automation/NativeStringRecordMachine756.py';ns={};exec(compile(base.read_text(),'music776-restricted','exec'),ns);Machine=ns['Machine'];checks=0;visited=set();facts=[]
    def check(ok,why):
        nonlocal checks
        checks+=1
        if not ok:raise AssertionError(why)
    sizes=(0x53c,0xd4c,0x744,0x540);constructors=(0x46ac10,0x404100,0x4663a0,0x46dd50)
    for mask in range(16):
        m=Machine(rows);owner=0x100000;reporter=0x5c7bc0;m.map(owner,0x440);m.map(0x5c7bc0,4);m.write(0x5c7bc0,4,reporter)
        pointers=[0x310000+i*0x10000 if mask&(1<<i) else 0 for i in range(4)]
        for ptr,size in zip(pointers,sizes):
            if ptr:m.map(ptr,size)
        before=dict(m.mem);saved=dict(m.r);sp=m.r['ESP'];fs=m.fs;allocations=[];children=[]
        def allocate(mm):
            i=len(allocations);size=mm.read(mm.r['ESP']+4,4);check(i<4 and size==sizes[i],'four allocation sizes and native order');allocations.append(size);return 0,pointers[i]
        def child(i):
            def execute(mm):check(mm.r['ECX']==pointers[i] and pointers[i]!=0,'constructor uses only matching nonnull allocation');children.append(i);return 0,pointers[i]
            return execute
        m.hooks={0x55768d:allocate,**{target:child(i) for i,target in enumerate(constructors)}}
        result=m.run(0x469be0,(),owner)
        fields={0:0x57e3a8,4:reporter,0x408:0xffffffff,0x40c:0,0x410:0,0x414:0,0x420:10000,0x424:10000,0x428:pointers[0],0x42c:pointers[0],0x430:pointers[0],0x434:pointers[1],0x438:pointers[2],0x43c:pointers[3]}
        expected={owner+offset+i:b for offset,value in fields.items() for i,b in enumerate(value.to_bytes(4,'little'))}
        if pointers[0]:
            for offset,value in ((0,0x57e35c),(0x538,0)):
                expected.update({pointers[0]+offset+i:b for i,b in enumerate(value.to_bytes(4,'little'))})
        check(result==owner and all(m.mem[a]==v for a,v in expected.items()),'exact parent facade/child post-constructor write-set: '+str({hex(a):(m.mem[a],v) for a,v in expected.items() if m.mem[a]!=v}))
        check(all(m.mem[a]==v for a,v in before.items() if not m.STACK<=a<m.STACK+0x10000 and a not in expected),'all other parent/child/global bytes preserved under opaque nonmutating callee contracts')
        check(m.read(owner+0x418,4)==m.read(owner+0x41c,4)==0xa5a5a5a5,'fade progress/step are not initialized by this body')
        check(m.read(owner+0x428,4)==m.read(owner+0x42c,4)==m.read(owner+0x430,4),'one child pointer alias triad including null branch')
        check(allocations==list(sizes) and children==[i for i,p in enumerate(pointers) if p],'all allocator returns and conditional child calls consumed exactly')
        check(m.r['ESP']==sp+4 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'normal no-argument constructor ABI/FS/nonvolatile preservation')
        check(m.writes<=set(expected)|set(range(m.STACK,m.STACK+0x10000)),'bounded caller writes')
        visited.update(m.visited);facts.append(dict(mask=mask,nonnullChildren=children))
    create('result.json',dict(status='PASS_SCOPED_NATIVE_MUSIC_CONSTRUCTOR',checks=checks,cases=16,visitedInstructions=len(visited),sources=pins,machine=dict(path=base.relative_to(ROOT).as_posix(),sha256=sha(base)),scope='Full469BE0plusactualbase4034C0numericnormalbodies;all16syntheticallocationnull/non-nullmasks,opaque nonmutatingchildconstructor/allocatorcontracts. Exactfacadewrites/aliastriad/untouched418/41C/ABI/FS/boundedwrites. No actualheap/childidentity/effects/exception/lifetime/livefadeknownness/backendselection/wholecaller/B7/nativeCPU/Unity/gameplayacceptance. 55768Dknown754HeapAllocwrapper,notGlobalAlloc.'))
    print(json.dumps(dict(status='PASS_SCOPED_NATIVE_MUSIC_CONSTRUCTOR',checks=checks,cases=16,visitedInstructions=len(visited))))
if __name__=='__main__':
    try:main()
    except BaseException:
        raw=traceback.format_exc()
        if OUT.is_dir():create('failure.json',dict(status='FAIL',raw=raw))
        h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='Save776 numeric music constructor',build='numeric-only',subsystem='native-save-load',classification='Restricted numeric fixture failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw,flush=True);raise SystemExit(1)
