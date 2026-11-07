"""Bounded numeric occurrences of MOV dword [register+420],1; alias remains unknown."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save766';ns=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));raw=ns['IMAGE'].read_bytes();assert hashlib.sha256(raw).hexdigest()==ns['PIN'];pe=ns['Pe'](raw)
at=pe.u32(0x3c);sections=[]
for i in range(pe.u16(at+6)):
    s=at+24+pe.u16(at+20)+i*40
    if pe.u32(s+36)&0x20000000:sections.append((pe.base+pe.u32(s+12),pe.u32(s+20),pe.u32(s+16)))
hits=[];needle=bytes.fromhex('2004000001000000')
for va,offset,length in sections:
    code=pe.bytes(offset,length);start=0
    while True:
        n=code.find(needle,start)
        if n<0:break
        start=n+1
        if n<2 or code[n-2]!=0xc7 or code[n-1]&0xf8!=0x80:continue
        assert len(hits)<32;lo=max(0,n-24);hi=min(len(code),n+24)
        hits.append(dict(at=f'{va+n-2:08x}',modrm=f'{code[n-1]:02x}',windowAt=f'{va+lo:08x}',numericWindowHex=code[lo:hi].hex()))
d=dict(status='FIXED_DISPLACEMENT_LITERAL_ENCODING_CANDIDATES',imageSha256=ns['PIN'],displacement='00000420',literal='00000001',hits=hits,scope='Only exact C7 /0 mod10 register+disp32 encoding candidates in executable sections; SIB/otherwriteforms excluded. Not complete xrefs, decoded boundaries, function identity or receiver alias proof. The same displacement can belong to unrelated objects. No strings/asset/nativeprocess execution.')
with (OUT/'native-reporter-flag-candidates-A.json').open('x',encoding='utf-8') as f:json.dump(d,f,indent=2)
print(json.dumps(d))
