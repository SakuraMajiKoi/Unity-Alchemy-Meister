"""Pinned found-key getter/lookup/compare chain with isolated synthetic maps."""
from pathlib import Path
import json,hashlib,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save774/LookupA';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    OUT.mkdir(exist_ok=False);addresses=['0046fdc0','00423f30','00401000'];index=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'](addresses)
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];rows=[];pins=[]
    for a in addresses:
        pin=index['addresses'][a][0];p=ROOT/pin['path'];assert sha(p)==pin['sha256'];rows+=parse(p.read_text());pins.append(dict(path=pin['path'],sha256=sha(p)))
    base=ROOT/'Tools/Automation/NativeStringRecordMachine756.py';source=base.read_text();mark="            elif op in ('INC','DEC'):";assert source.count(mark)==1
    source=source.replace(mark,"""            elif op in ('MOVSX','MOVZX'):
                value=self.get(a[1]);bits=8*self.size(a[1])
                if op=='MOVSX' and value&(1<<(bits-1)):value-=1<<bits
                self.put(a[0],value)
            elif op in ('SHL','SAR'):
                value=self.get(a[0]);count=self.get(a[1])&31
                if count:
                    if op=='SHL':result=value<<count
                    else:result=(value-(1<<32) if value&0x80000000 else value)>>count
                    self.put(a[0],result);self.zf=(result&0xffffffff)==0;self.sf=bool(result&0x80000000)
            elif op=='DIV':
                dividend=(self.r['EDX']<<32)|self.r['EAX'];divisor=self.get(v)
                if divisor==0 or dividend//divisor>0xffffffff:raise ValueError('Native DIV fault boundary')
                self.r['EAX'],self.r['EDX']=divmod(dividend,divisor)
            elif op=='OR':
                value=self.get(a[0])|self.get(a[1]);self.put(a[0],value);self.zf=value==0;self.sf=bool(value&0x80000000);self.cf=self.of=False
            elif op=='SETNZ':self.put(v,int(not self.zf))
"""+mark)
    with (OUT/'restricted-machine-A.py').open('x',encoding='utf-8') as f:f.write(source)
    ns={};exec(compile(source,'lookup774-restricted','exec'),ns);Machine=ns['Machine'];checks=cases=0;visited=set();facts=[]
    def check(ok,why):
        nonlocal checks
        checks+=1
        if not ok:raise AssertionError(why)
    def hashkey(key):
        h=0
        for b in key:h=(h*33+(b if b<128 else b-256))&0xffffffff
        return h
    # Test bytes are synthetic keys, never decoded original configuration or
    # protected script text. Collision prefixes force probe and length paths.
    for key in (b'a',b'abc',b'abcd',b'abcde',b'0123456789abcde',b'0123456789abcdef',b'\x80x\xff',b'long-synthetic-key-1234567890'):
      for value in (0,1,2,0x80000000,0xffffffff):
       for collisions in (0,1,3):
        m=Machine(rows);owner=0x100000;recordBase=0x310000;valueBase=0x320000;query=0x330000;heap=0x340000;capacity=8
        m.map(owner,0xb0);m.write(owner+4+8,4,capacity);m.write(owner+4+0x18,4,recordBase);m.write(owner+4+0x28,4,valueBase)
        m.map(recordBase,capacity*28,0);m.map(valueBase,capacity*4);m.map(query,len(key)+1,0)
        for i,b in enumerate(key):m.write(query+i,1,b)
        bucket=hashkey(key)%capacity
        for n in range(collisions+1):
            slot=(bucket+n)%capacity;at=recordBase+slot*28
            stored=key if n==collisions else key+b'X'*(n+1)
            m.write(at+0x10,4,len(stored));m.write(at+0x14,4,max(15,len(stored)))
            if len(stored)>=16:
                p=heap;heap+=0x100;m.map(p,len(stored)+1,0);m.write(at,4,p)
            else:p=at
            for i,b in enumerate(stored):m.write(p+i,1,b)
            m.write(valueBase+slot*4,4,value if n==collisions else 0x76543210)
        before=dict(m.mem);saved=dict(m.r);sp=m.r['ESP'];fs=m.fs;result=m.run(0x46fdc0,(query,),owner)
        check(result==value,'found-key result preserves all DWORD bits')
        check(m.r['ESP']==sp+8 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'getter stdcall ABI/nonvolatile/FS')
        check(m.writes<=set(range(m.STACK,m.STACK+0x10000)),'getter/lookup/actual compare make no nonstack writes')
        check(all(m.mem[a]==v for a,v in before.items() if not m.STACK<=a<m.STACK+0x10000),'all map/key/value/opaque bytes preserved')
        check(all(target==0x423f30 or target==0x401000 for target in m.calls),'found path has no API/allocator/clock callback')
        visited.update(m.visited);cases+=1
    create('result.json',dict(status='PASS_SCOPED_NATIVE_SETTINGS_LOOKUP',checks=checks,cases=cases,visitedInstructions=len(visited),sources=pins,machine=dict(path=base.relative_to(ROOT).as_posix(),sha256=sha(base)),scope='Full pinned46FDC0found-key→423F30lookup→401000numericcompare chain;synthetic valid8bucketmaps,linear collisions0/1/3,signedbytehash,inline/heapkeys,fullDWORDvalues,readonlywrite-set andnormalABI. Not nativeCPU/mapconstruction/allcapacity/malformed/fulltable/missingkeyMessageBox/effectiveINI/registry/runtimevtablemutation/wholecallerpreservation/B7/Unity/gameplayacceptance.'))
    print(json.dumps(dict(status='PASS_SCOPED_NATIVE_SETTINGS_LOOKUP',checks=checks,cases=cases,visitedInstructions=len(visited))))
if __name__=='__main__':
    try:main()
    except BaseException:
        raw=traceback.format_exc()
        if OUT.is_dir():create('failure.json',dict(status='FAIL',raw=raw))
        h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='Save774 native settings lookup',build='numeric-only',subsystem='native-save-load',classification='Restricted numeric fixture failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw,flush=True);raise SystemExit(1)
