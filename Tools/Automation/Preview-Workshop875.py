"""Encode only completed guarded safe Workshop/Town framebuffer witnesses, losslessly."""
from pathlib import Path
import binascii,hashlib,json,struct,zlib
ROOT=Path(__file__).resolve().parents[2];RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad875WorkshopPlayerA';OUT=ROOT/'Tools/Artifacts/Save875/ViewA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
e=read(RUN/'execution.json');assert e['status']=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY' and e['ownedProcessRetired'] and not e['changedPins']
assert '--canonical-user-room-presentation700' not in read(RUN/'intent.json')['command']
OUT.mkdir(exist_ok=False);frames=[]
for stage,name,digest in [('workshop','restore873-first-workshop.rgba',e['outcome']['firstWorkshopSha256']),('town','restore834.rgba',e['outcome']['sha256'])]:
    p=RUN/'Reference'/name;raw=p.read_bytes();assert len(raw)==1024*576*4 and sha(p)==digest
    def chunk(kind,data):return struct.pack('>I',len(data))+kind+data+struct.pack('>I',binascii.crc32(kind+data)&0xffffffff)
    scans=b''.join(b'\0'+raw[y*4096:(y+1)*4096] for y in range(576));packed=zlib.compress(scans);assert zlib.decompress(packed)==scans
    png=OUT/(stage+'.png')
    with png.open('xb') as f:f.write(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',1024,576,8,6,0,0,0))+chunk(b'IDAT',packed)+chunk(b'IEND',b''))
    frames.append(dict(stage=stage,source=p.relative_to(ROOT).as_posix(),sourceSha256=digest,png=png.relative_to(ROOT).as_posix(),pngSha256=sha(png)))
with (OUT/'provenance.json').open('x',encoding='utf-8') as f:json.dump(dict(status='COMPLETED_GUARDED_SAFE_FRAMES_HASHED_BEFORE_VIEW',frames=frames,scope='Exact completed875Unity originalWorkshop32/source-derived furniture/normalinput/Townreturn. Game-owned1024x576RGBA only,losslessPNG,no desktop/protected content/resize/edit/nativepixelgolden.'),f,indent=2)
print(json.dumps(frames))
