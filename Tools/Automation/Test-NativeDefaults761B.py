"""Execute pinned settings-constructor instructions with explicit synthetic callees.

Only opaque key/value hashes, integer defaults and numeric call sites leave the
fixture. No setting is installed in the game; no native/OS code is executed.
"""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save761/DefaultsB';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def digest(raw):return hashlib.sha256(raw).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
module=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));image=module['IMAGE'].read_bytes();assert digest(image)==module['PIN'];pe=module['Pe'](image)
source=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/a91d4fa8d45f408c8cab925ddd1f49a6/exports/function-00471270.txt'
rows=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'](source.read_text())
review=json.loads((source.parent.parent/'result.json').read_text());fact=next(f for f in review['acceptance']['functions'] if f['address']=='00471270');assert sha(source)==fact['disassembly_sha256']
machine_source=(ROOT/'Tools/Automation/NativeStringRecordMachine756.py').read_text();assert "'JGE'):" in machine_source and "'JGE':self.sf==self.of}" in machine_source
machine_source=machine_source.replace("'JGE'):","'JGE','JL'):").replace("'JGE':self.sf==self.of}","'JGE':self.sf==self.of,'JL':self.sf!=self.of}")
ns={};exec(compile(machine_source,'settings-constructor761-restricted','exec'),ns);Machine=ns['Machine']
checks=0
def check(ok,why):
    global checks
    checks+=1
    if not ok:raise AssertionError(why)
m=Machine(rows);owner=0x100000;m.map(owner,0xb0);heap_next=0x300000;owned_heap=set();integers=[];strings=[];formats=[];ctor_events=[]
def arg(mm,offset):return mm.read(mm.r['ESP']+offset,4)
def raw_at(address):
    result=bytearray()
    for i in range(512):
        b=m.read(address+i,1) if address+i in m.mem else pe.va_bytes(address+i,1)[0]
        if b==0:return bytes(result)
        result.append(b)
    raise ValueError('Bounded constructor string has no terminator')
def key_at(address):
    raw=raw_at(address);check(0<len(raw)<256 and all(0x20<=b<0x7f for b in raw),'settings key ASCII and bounded,hash only');return raw
def ctor(mm):ctor_events.append(mm.r['ECX']);check(mm.r['ECX'] in (owner+4,owner+0x54),'native integer/string map constructor receiver');return 0,mm.r['ECX']
def int_set(mm):
    key=key_at(arg(mm,4));check(mm.r['ECX']==owner+4,'integer defaults receiver')
    integers.append(dict(keySha256=digest(key),keyBytes=len(key),value=mm.read(arg(mm,8),4),returnAt=mm.read(mm.r['ESP'],4)));return 8,0
def string_assign(mm):
    global heap_next
    dest=mm.r['ECX'];raw=raw_at(arg(mm,4));n=arg(mm,8);check(n==len(raw),'constructor literal assignment extent')
    mm.write(dest+0x10,4,n);mm.write(dest+0x14,4,max(15,n))
    if n>=16:
        target=heap_next;heap_next+=0x400;mm.map(target,n+1);owned_heap.add(target);mm.write(dest,4,target)
    else:target=dest
    for i,b in enumerate(raw+b'\0'):mm.write(target+i,1,b)
    return 8,dest
def string_set(mm):
    key=key_at(arg(mm,4));check(mm.r['ECX']==owner+0x54,'string defaults receiver');value=arg(mm,8);n=mm.read(value+0x10,4)
    ptr=mm.read(value,4) if mm.read(value+0x14,4)>=16 else value
    raw=bytes(mm.read(ptr+i,1) for i in range(n));check(mm.read(ptr+n,1)==0,'synthetic native string terminator')
    strings.append(dict(keySha256=digest(key),keyBytes=len(key),valueSha256=digest(raw),valueBytes=n,returnAt=mm.read(mm.r['ESP'],4)));return 8,0
def free(mm):
    ptr=arg(mm,4);check(ptr in owned_heap,'only fixture-owned temporary heap freed');owned_heap.remove(ptr);return 0,0
def fmt(mm):
    dest,maximum,address,index=(arg(mm,4+4*i) for i in range(4));check(maximum==256 and address in (0x57f230,0x57ed58),'two pinned bounded decimal key formats')
    raw=raw_at(address);check(raw.count(b'%')==1 and b'%d' in raw,'admitted positive decimal format only')
    value=raw%index;check(len(value)+1<=maximum,'key fits fixed constructor buffer')
    for i,b in enumerate(value+b'\0'):mm.write(dest+i,1,b)
    formats.append(dict(formatAddress=f'{address:08x}',formatSha256=digest(raw),index=index,keySha256=digest(value)));return 0,len(value)
m.hooks={0x413c70:ctor,0x431730:ctor,0x42dd80:int_set,0x40aa90:string_assign,0x42de80:string_set,0x556960:free,0x407ab0:fmt,0x55818f:fmt,0x556eae:lambda mm:(0,mm.r['EAX'])}
saved=dict(m.r);sp=m.r['ESP'];fs=m.fs;result=m.run(0x471270,(),owner)
check(result==owner and m.r['ESP']==sp+4 and m.fs==fs,'constructor result/stack/temporaryFS')
check(all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'normal constructor ABI')
check(not owned_heap,'every synthetic temporary string retired')
check(ctor_events==[owner+4,owner+0x54],'integer map then string map constructor order')
check(m.read(owner,4)==0x57ef00 and all(m.read(owner+x,4)==0 for x in (0xa4,0xa8,0xac)),'vtable and explicit additional vector fields')
# Independently count static call sites and authored loop extents (0..10 and0..4).
static_integer_sites=sum(op=='CALL' and v=='0x0042dd80' for _,op,v in rows)
check(static_integer_sites==89 and len(integers)==static_integer_sites+(11-1)+(5-1),'all integer registration sites and loop repeats')
check(len(strings)==15,'all static string registrations executed')
check([x['index'] for x in formats if x['formatAddress']=='0057f230']==list(range(11)),'first default-key loop ordering')
check([x['index'] for x in formats if x['formatAddress']=='0057ed58']==list(range(5)),'second default-key loop ordering')
check(len({x['keySha256'] for x in integers})==len(integers) and len({x['keySha256'] for x in strings})==len(strings),'no repeated key within either constructor map')
create(OUT/'result.json',dict(status='PASS_SCOPED_NATIVE_DEFAULT_REGISTRATION',checks=checks,source=dict(path=source.relative_to(ROOT).as_posix(),sha256=sha(source)),
    integerDefaults=integers,stringDefaults=strings,formattedKeys=formats,visitedInstructions=len(m.visited),listedInstructions=len(rows),
    executedInstructions=m.steps,mapConstructors=ctor_events,
    scope='Actual pinned constructor instruction ordering/scalar registrations and literal hashes with explicit synthetic map/string/format/free/cookie contracts. Cookie hook explicitly preserves EAX as a synthetic callee contract,not newly executed native cookie proof. No native heap/OS/CRT/default-map implementation,INI precedence/application,GameSession/Unity/audio behavior or load acceptance. Opaque metadata only.'))
print(json.dumps(dict(status='PASS_SCOPED_NATIVE_DEFAULT_REGISTRATION',checks=checks,integerDefaults=len(integers),stringDefaults=len(strings),formattedKeys=len(formats),visitedInstructions=len(m.visited))))
