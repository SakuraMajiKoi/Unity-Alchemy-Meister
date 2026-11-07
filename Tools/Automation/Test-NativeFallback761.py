"""Bounded cold/warm lookup/cleanup instructions, explicit synthetic callee contracts."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save761/FallbackA';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
paths=[ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/a91d4fa8d45f408c8cab925ddd1f49a6/exports/function-00424550.txt',ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/dc2e51d0bb9d436f8b6a1a78cf6fe95a/exports/function-00573290.txt']
rows=[]
for p in paths:
    d=json.loads((p.parent.parent/'result.json').read_text());f=next(x for x in d['acceptance']['functions'] if p.name=='function-'+x['address']+'.txt');assert sha(p)==f['disassembly_sha256'];rows+=parse(p.read_text())
source=(ROOT/'Tools/Automation/NativeStringRecordMachine756.py').read_text()
assert "'XOR','AND'):" in source and "else x^y" in source and "('TEST','XOR','AND')" in source
source=source.replace("'XOR','AND'):","'XOR','AND','OR'):").replace('else x^y','else x|y if op==\'OR\' else x^y').replace("('TEST','XOR','AND')","('TEST','XOR','AND','OR')")
ns={};exec(compile(source,'fallback761-restricted','exec'),ns);Machine=ns['Machine'];checks=cases=0;visited=set()
def check(ok,why):
    global checks
    checks+=1
    if not ok:raise AssertionError(why)
for guard in (0,2,0x80,1,3,0x81):
    for found in (False,True):
        for index in (0,0xffffffff):
            for registration in (0,0xffffffff):
                m=Machine(rows);owner=0x100000;m.map(0x5c8c3c,0x24);m.map(0x574320,4);m.write(0x574320,4,0x700000)
                m.write(0x5c8c58,4,guard)
                if guard&1:m.write(0x5c8c50,4,15);m.write(0x5c8c4c,4,0);m.write(0x5c8c3c,1,0)
                events=[]
                def arg(mm,offset):return mm.read(mm.r['ESP']+offset,4)
                def register(mm):
                    check(arg(mm,4)==0x573290,'fixed exit cleanup registration');events.append('register');return 0,registration
                def fmt(mm):
                    dest,formatid,tag,address=(arg(mm,4+4*i) for i in range(4));check(formatid==0x576e1c and tag==5 and address==index,'typed key arguments')
                    raw=bytes([tag])+format(address,'08x').encode('ascii')+b'\0'
                    for i,b in enumerate(raw):mm.write(dest+i,1,b)
                    events.append(('format',dest));return 0,len(raw)-1
                def lookup(mm):
                    check(mm.r['ECX']==owner+0x464 and arg(mm,4)==events[-1][1],'actual string map receiver/key');events.append('lookup');return 4,0x710000 if found else 0
                m.hooks={0x557eed:register,0x700000:fmt,0x424040:lookup,0x556eae:lambda mm:(0,mm.r['EAX'])}
                sp=m.r['ESP'];saved=dict(m.r);fs=m.fs;result=m.run(0x424550,(5,index),owner)
                check(result==(0x710000 if found else 0x5c8c3c),'present value or singleton identity')
                check(events.count('register')==(0 if guard&1 else 1),'warm skips registration,cold once even when registration fails')
                check(m.read(0x5c8c58,4)==guard|1,'other guard bits preserved')
                check(m.read(0x5c8c50,4)==15 and m.read(0x5c8c4c,4)==0 and m.read(0x5c8c3c,1)==0,'empty fallback initialized')
                allowed=set(range(0x5c8c58,0x5c8c5c))|set(range(0x5c8c50,0x5c8c54))|set(range(0x5c8c4c,0x5c8c50))|{0x5c8c3c}
                check(all(m.STACK<=a<m.STACK+0x10000 or a in allowed for a in m.writes),'only stack/explicit singleton writes')
                check(not any(a in allowed for a in m.writes) if guard&1 else True,'warm path has no singleton write')
                check(m.r['ESP']==sp+12 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'normal modeled ABI/FS restoration')
                visited.update(m.visited);cases+=1
for capacity in (0,15,16,31):
    m=Machine(rows);m.map(0x5c8c3c,0x24);m.write(0x5c8c50,4,capacity);m.write(0x5c8c3c,4,0x710000);m.write(0x5c8c58,4,0x81);frees=[]
    def free(mm):
        ptr=mm.read(mm.r['ESP']+4,4);check(ptr==0x710000,'cleanup passes owned synthetic pointer');frees.append(ptr);return 0,0
    m.hooks={0x556960:free};sp=m.r['ESP'];m.run(0x573290)
    check(len(frees)==int(capacity>=16),'cleanup capacity boundary')
    check(m.read(0x5c8c50,4)==15 and m.read(0x5c8c4c,4)==0 and m.read(0x5c8c3c,1)==0 and m.read(0x5c8c58,4)==0x81,'cleanup resets string but leaves guard')
    check(m.r['ESP']==sp+4,'cleanup modeled stack');visited.update(m.visited);cases+=1
create(OUT/'result.json',dict(status='PASS_SCOPED_FALLBACK_BRANCHES',checks=checks,cases=cases,visitedInstructions=len(visited),
    sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in paths],
    scope='Cold/warm lookup/registration-result ignored/guard highbits/present-missing/capacity cleanup numeric branches. Formatter/map/registration/free/cookie are explicit synthetic contracts;cookie preserves EAX. No nativeCRTregistration/OSdelivery/heap/alias/consumer graph/candidate caller-isolation proof. R12 unfinished.'))
print(json.dumps(dict(status='PASS_SCOPED_FALLBACK_BRANCHES',checks=checks,cases=cases,visitedInstructions=len(visited))))
