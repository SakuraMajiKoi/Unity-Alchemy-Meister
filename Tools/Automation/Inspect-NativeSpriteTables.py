"""Read only bounded numeric sprite/source tables from pinned native PE."""
import hashlib,json,struct,sys
from pathlib import Path
root=Path.cwd()
output=(root/sys.argv[1]).resolve()
output.relative_to(root)
if output.exists():raise SystemExit('Fresh numeric evidence required')
data=(root/'Original Translated Game/age.exe').read_bytes()
digest=hashlib.sha256(data).hexdigest().upper()
if digest!='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4':raise SystemExit('Native identity mismatch')
pe=struct.unpack_from('<I',data,60)[0]
count=struct.unpack_from('<H',data,pe+6)[0]
optional=struct.unpack_from('<H',data,pe+20)[0]
base=struct.unpack_from('<I',data,pe+52)[0]
def offset(address):
    rva=address-base
    for n in range(count):
        section=pe+24+optional+40*n
        size,virtual,rawsize,raw=struct.unpack_from('<4I',data,section+8)
        if virtual<=rva<virtual+min(size,rawsize):return raw+rva-virtual
    raise ValueError(hex(address))
tables={f'{address:08X}':[f'{v:08X}' for v in struct.unpack_from('<12I',data,offset(address))]
        for address in (0x586b08,0x57e420,0x5782b4)}
constants={f'{address:08X}':f'{struct.unpack_from("<I",data,offset(address))[0]:08X}'
           for address in (0x574694,0x574c38,0x585d28)}
doubleConstants={f'{address:08X}':f'{struct.unpack_from("<Q",data,offset(address))[0]:016X}' for address in (0x574620,)}
output.mkdir(parents=True)
(output/'tables.json').write_text(json.dumps({'nativeSha256':digest,'tables':tables,'constants':constants,'doubleConstants':doubleConstants},indent=2)+'\n',encoding='utf-8')
print(json.dumps({'status':'PASS','tables':tables,'constants':constants,'doubleConstants':doubleConstants}))
