"""Read-only numeric search for four fixed reporter addresses in executable PE sections."""
from pathlib import Path
import hashlib,json,runpy,struct
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save766'
ns=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));raw=ns['IMAGE'].read_bytes();assert hashlib.sha256(raw).hexdigest()==ns['PIN'];pe=ns['Pe'](raw)
at=pe.u32(0x3c);count=pe.u16(at+6);size=pe.u16(at+20);sections=[]
for i in range(count):
    s=at+24+size+i*40
    if pe.u32(s+36)&0x20000000:sections.append(dict(va=pe.base+pe.u32(s+12),raw=pe.u32(s+20),length=pe.u32(s+16)))
hits=[]
for target in (0x5c7bc0,0x5c7bc4,0x5c7fd0,0x5c7fe0):
    needle=struct.pack('<I',target)
    for section in sections:
        code=pe.bytes(section['raw'],section['length']);start=0
        while True:
            n=code.find(needle,start)
            if n<0:break
            start=n+1;assert len(hits)<64
            va=section['va']+n;lo=max(0,n-4);hi=min(len(code),n+16)
            hit=dict(target=f'{target:08x}',operandVa=f'{va:08x}',windowVa=f'{section["va"]+lo:08x}',numericWindowHex=code[lo:hi].hex())
            # Fixed x86 MOV ECX,imm32 / CALL rel32 encoding hypothesis only;
            # authentic instruction boundary/function identity still unproved.
            if n>=1 and n+9<=len(code) and code[n-1]==0xb9 and code[n+4]==0xe8:
                displacement=struct.unpack('<i',code[n+5:n+9])[0];hit['adjacentEncodingHypothesis']=dict(at=f'{va-1:08x}',callAt=f'{va+4:08x}',callTarget=f'{(va+9+displacement)&0xffffffff:08x}')
            hits.append(hit)
d=dict(status='FIXED_NUMERIC_EXECUTABLE_SECTION_SEARCH',imageSha256=ns['PIN'],targets=['005c7bc0','005c7bc4','005c7fd0','005c7fe0'],executableSectionCount=len(sections),hits=hits,scope='Raw fixed-address byte appearances in executable sections only;may include immediate/data/interior false positives. Not a complete xref/indirect/alias graph, decoded instruction/ABI/owner proof. No strings/assets/gameexecution/nativeprocesses.')
with (OUT/'native-reporter-references-A.json').open('x',encoding='utf-8') as f:json.dump(d,f,indent=2)
print(json.dumps(dict(status=d['status'],hits=hits)))
