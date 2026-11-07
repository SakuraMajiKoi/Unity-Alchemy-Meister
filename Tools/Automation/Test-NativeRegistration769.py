"""Pinned native registration-vector instructions with explicit synthetic API contracts."""
from pathlib import Path
import json,hashlib,runpy,sys,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769/RegistrationA'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    OUT.mkdir(exist_ok=False)
    review=json.loads((OUT.parent/'native-review-B.json').read_text());pin=next(f for f in review['functions'] if f['address']=='00557dca');p=ROOT/pin['path'];assert sha(p)==pin['sha256']
    rows=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'](p.read_text())
    base=ROOT/'Tools/Automation/NativeStringRecordMachine756.py';source=base.read_text();mark="            elif op in ('INC','DEC'):";assert source.count(mark)==1
    source=source.replace(mark,"""            elif op=='SAR':
                x=self.get(a[0]);shift=self.get(a[1])&31
                if shift:self.put(a[0],((x if x<0x80000000 else x-0x100000000)>>shift)&MASK)
            elif op=='LEAVE':self.r['ESP']=self.r['EBP'];self.r['EBP']=self.pop()
"""+mark)
    # SAR flags are not consumed by this body before a synthetic API call;
    # the model deliberately does not claim general CPU flag fidelity.
    with (OUT/'restricted-machine.py').open('x',encoding='utf-8') as f:f.write(source)
    ns={};exec(compile(source,'registration769-synthetic','exec'),ns);Machine=ns['Machine']
    cases=[]
    for used in (0,4,12):
        for argument in (0,0x573290,0xffffffff):cases.append(dict(name=f'spare-{used}-{argument}',used=used,capacity=16,argument=argument,alloc=[]))
    for cap in (16,64,2048,4096):cases.append(dict(name=f'grow-{cap}',used=cap,capacity=cap,argument=0x573290,alloc=[True]))
    cases.extend([
        dict(name='first-fails-fallback-succeeds',used=64,capacity=64,argument=0x573290,alloc=[False,True]),
        dict(name='both-fail',used=64,capacity=64,argument=0x573290,alloc=[False,False]),
        dict(name='end-before-base',used=-4,capacity=16,argument=0x573290,alloc=[]),
        dict(name='required-wrap',base=0,used=0xfffffffe,capacity=0,argument=0x573290,alloc=[]),
        dict(name='both-growth-sizes-wrap',base=0,used=0xfffffff8,capacity=0xfffffff0,argument=0x573290,alloc=[]),
        dict(name='first-size-wrap-fallback-fails',base=0,used=0xfffff804,capacity=0xfffff800,argument=0x573290,alloc=[False]),
        dict(name='misaligned-synthetic-precondition-counterexample',used=13,capacity=13,argument=0x573290,alloc=[True]),
    ])
    checks=0;visited=set();facts=[];mask=0xffffffff;key=0x13579bdf
    def enc(x):return (x^key)&mask
    def dec(x):return (x^key)&mask
    def check(ok,why):
        nonlocal checks
        checks+=1
        if not ok:raise AssertionError(why)
    for case in cases:
        m=Machine(rows);baseAddress=case.get('base',0x100000);end=(baseAddress+case['used'])&mask;capacity=case['capacity'];argument=case['argument'];newBase=0x120000
        m.map(0x5ce850,8);m.write(0x5ce854,4,enc(baseAddress));m.write(0x5ce850,4,enc(end));before=bytes(m.mem[a] for a in range(0x5ce850,0x5ce858))
        for at,target in ((0x5741d4,0x730001),(0x5741d8,0x730002)):
            m.map(at,4);m.write(at,4,target)
        if baseAddress==0x100000:
            m.map(baseAddress,max(4,capacity));
            for i in range(max(0,case['used'])):m.mem[baseAddress+i]=(i*37+11)&255
        prefix=bytes((i*37+11)&255 for i in range(case['used'])) if 0<=case['used']<=4096 else None
        allocations=[];decodeCalls=[];encodeCalls=[];capacityCalls=[]
        def decode(mm):
            x=mm.read(mm.r['ESP']+4,4);decodeCalls.append(x);return 4,dec(x)
        def encode(mm):
            x=mm.read(mm.r['ESP']+4,4);encodeCalls.append(x);return 4,enc(x)
        def getsize(mm):
            capacityCalls.append(mm.read(mm.r['ESP']+4,4));return 0,capacity
        def resize(mm):
            old=mm.read(mm.r['ESP']+4,4);size=mm.read(mm.r['ESP']+8,4);index=len(allocations);check(index<len(case['alloc']),'unexpected synthetic realloc call')
            success=case['alloc'][index];allocations.append(dict(old=old,size=size,success=success))
            if not success:return 0,0
            check(0<size<=6144 and prefix is not None and len(prefix)<=size,'synthetic allocation contract requires bounded preserved prefix')
            mm.map(newBase,size)
            for i,b in enumerate(prefix):mm.write(newBase+i,1,b)
            return 0,newBase
        m.hooks={0x730001:decode,0x730002:encode,0x56058b:getsize,0x56053d:resize};saved=dict(m.r);fs=m.fs;sp=m.r['ESP'];result=m.run(0x557dca,(argument,),0)
        valid=end>=baseAddress and ((end-baseAddress+4)&mask)>=4
        used=(end-baseAddress)&mask;required=(used+4)&mask;expectedSizes=[];moved=False;success=valid
        if valid and capacity<required:
            candidate=capacity+min(capacity,2048)
            if candidate<=mask:expectedSizes.append(candidate)
            success=bool(expectedSizes and case['alloc'][0])
            if not success:
                fallback=capacity+16
                if fallback<=mask:
                    expectedSizes.append(fallback);success=case['alloc'][len(expectedSizes)-1]
            moved=bool(success)
        check([x['size'] for x in allocations]==expectedSizes,'growth sizes and retry order match independent arithmetic model')
        check(all(x['old']==baseAddress for x in allocations),'all retries retain original allocation pointer')
        check(decodeCalls==[enc(baseAddress),enc(end)],'decode base before end exactly once')
        check(capacityCalls==([baseAddress] if valid else []),'invalid bounds refuse before allocator query')
        check(result==(argument if success else 0),'return original callback on append; zero does not by itself prove no writes')
        if success:
            destination=newBase+(used//4)*4 if moved else end
            check(m.read(destination,4)==enc(argument),'append encoded callback at native insertion address')
            check(m.read(0x5ce854,4)==enc(newBase if moved else baseAddress),'publish base only after successful relocation')
            check(m.read(0x5ce850,4)==enc((destination+4)&mask),'publish encoded end after callback slot')
            check(encodeCalls==([newBase] if moved else [])+[argument,(destination+4)&mask],'base/entry/end encoding and publication order')
            if prefix is not None:
                preserved=used//4*4 if moved else used
                check(bytes(m.mem[(newBase if moved else baseAddress)+i] for i in range(preserved))==prefix[:preserved],'valid retained prefix; misalignment case scoped as unproved native precondition')
        else:
            check(bytes(m.mem[a] for a in range(0x5ce850,0x5ce858))==before and not encodeCalls,'failure has no vector-global publication under stated synthetic callees')
        check(m.r['ESP']==sp+4 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'normal cdecl ABI/FS/nonvolatile preservation')
        allowed=set(range(m.STACK,m.STACK+0x10000))|set(range(0x5ce850,0x5ce858))
        if success:allowed.update(range(destination,destination+4))
        if moved:allowed.update(range(newBase,newBase+len(prefix)))
        check(m.writes<=allowed,'writes confined to stack/explicit global vector/append/synthetic reallocation copy')
        visited.update(m.visited);facts.append(dict(case=case,result=result,success=bool(success),allocations=allocations,encodeCalls=encodeCalls))
    create('result.json',dict(status='PASS_SCOPED_REGISTRATION_VECTOR',checks=checks,cases=len(cases),visitedInstructions=len(visited),source=dict(path=pin['path'],sha256=pin['sha256']),machineBase=dict(path=base.relative_to(ROOT).as_posix(),sha256=sha(base)),facts=facts,scope='Pinned74instruction557DCA normal paths;synthetic invertible XOR pointer codec/size/realloc preserving prefix. Nullcallbackzero-returncanstillappend;misalignmentcase exposes implicit vector alignment precondition. No native Windows Encode/DecodePointer/allocator/lock/unwind/alias/consumer/exit ordering/lifetime/caller isolation or runtime integration acceptance.'))
    print(json.dumps(dict(status='PASS_SCOPED_REGISTRATION_VECTOR',checks=checks,cases=len(cases),visitedInstructions=len(visited))))
if __name__=='__main__':
    try:main()
    except Exception:
        raw=traceback.format_exc()
        if OUT.is_dir():create('failure.json',dict(raw=raw))
        print(raw);sys.exit(1)
