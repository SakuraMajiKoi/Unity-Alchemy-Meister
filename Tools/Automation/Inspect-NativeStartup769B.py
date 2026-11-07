"""Fixed engine API identifiers, config DWORD and raw field-displacement references only."""
from pathlib import Path
import hashlib,json,runpy,struct,re
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769'
module=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));data=module['IMAGE'].read_bytes();assert hashlib.sha256(data).hexdigest()==module['PIN'];pe=module['Pe'](data)
identifiers=[]
for address,kind in ((0x576434,'module'),(0x576420,'export')):
    block=pe.va_bytes(address,64);end=block.find(b'\0')
    if not 0<end<64:raise ValueError('Fixed engine API identifier is unadmitted')
    raw=block[:end]
    if not re.fullmatch(rb'[A-Za-z0-9_.@?$-]+',raw):raise ValueError('Fixed engine API identifier class refused')
    value=raw.decode('ascii')
    if kind=='module' and not value.lower().endswith('.dll'):raise ValueError('Fixed native module suffix refused')
    identifiers.append(dict(address=f'{address:08x}',kind=kind,identifier=value,sha256=hashlib.sha256(raw).hexdigest()))
at=pe.u32(0x3c);count=pe.u16(at+6);size=pe.u16(at+20);sections=[]
for i in range(count):
    s=at+24+size+i*40
    if pe.u32(s+36)&0x20000000:sections.append(dict(va=pe.base+pe.u32(s+12),raw=pe.u32(s+20),length=pe.u32(s+16)))
hits=[];counts={};retained={}
for target in (0x593ac,0x593b0,0x593b4,0x593b8):
    counts[target]=0;retained[target]=0
    needle=struct.pack('<I',target)
    for section in sections:
        code=pe.bytes(section['raw'],section['length']);start=0
        while True:
            n=code.find(needle,start)
            if n<0:break
            start=n+1
            counts[target]+=1
            if retained[target]>=32:continue
            retained[target]+=1
            lo=max(0,n-4);hi=min(len(code),n+12)
            hits.append(dict(displacement=f'{target:08x}',operandVa=f'{section["va"]+n:08x}',windowVa=f'{section["va"]+lo:08x}',numericWindowHex=code[lo:hi].hex()))
result=dict(status='PASS_FIXED_ENGINE_METADATA_ONLY',imageSha256=module['PIN'],identifiers=identifiers,configImageWord=dict(address='005b5d00',value=struct.unpack('<I',pe.va_bytes(0x5b5d00,4))[0]),rawHitCounts={f'{k:08x}':v for k,v in counts.items()},retainedWindows={f'{k:08x}':v for k,v in retained.items()},hits=hits,scope='Two fixed LoadLibrary/GetProcAddress engine identifiers and one raw imageDWORD,plus four fixed field-displacement appearances in executable sections only. No game text/assets/stringsbeyondAPIidentifiers,originalprocess/modules/callbacks/registry. Rawhits can be data/interior/other-owner falsepositives;not complete xref/alias/writer graph.32windowsperfield/128total host output cap,not engineconstant;all raw occurrences counted,truncated windows remainunassessed. Imageinitialword does not establish runtime current knownness.')
assert hashlib.sha256(module['IMAGE'].read_bytes()).hexdigest()==module['PIN']
with (OUT/'native-runtime-owner-metadata-B.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2);f.write('\n')
print(json.dumps(dict(status=result['status'],identifiers=identifiers,configImageWord=result['configImageWord'],rawHitCounts=result['rawHitCounts'],retainedWindows=result['retainedWindows'])))
