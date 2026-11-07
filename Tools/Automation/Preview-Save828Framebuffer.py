"""Lossless byte-preserving RGBA-to-PNG encoding of completed, hash-identified game-owned evidence."""
from pathlib import Path
import json,hashlib,struct,zlib,binascii
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save828'
d=json.loads((OUT/'actual-title-first-frame-revalidation-A.json').read_text());assert d['status']=='PASS_REVALIDATED_ACTUAL_TITLE_TOWN_FIRST_PRIVATE_FRAME'
p=ROOT/d['originalRun']/'Reference/restore828.rgba';raw=p.read_bytes();w=int(d['first']['width']);h=int(d['first']['height'])
assert len(raw)==w*h*4 and hashlib.sha256(raw).hexdigest()==d['first']['sha256']
def chunk(kind,data):return struct.pack('>I',len(data))+kind+data+struct.pack('>I',binascii.crc32(kind+data)&0xffffffff)
scans=b''.join(b'\0'+raw[y*w*4:(y+1)*w*4] for y in range(h))
encoded=b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',w,h,8,6,0,0,0))+chunk(b'IDAT',zlib.compress(scans))+chunk(b'IEND',b'')
assert zlib.decompress(zlib.compress(scans))==scans
png=OUT/'actual-town-first-frame828.png'
with png.open('xb') as f:f.write(encoded)
info=dict(source=p.relative_to(ROOT).as_posix(),sourceSha256=d['first']['sha256'],width=w,height=h,png=png.relative_to(ROOT).as_posix(),pngSha256=hashlib.sha256(encoded).hexdigest(),
    provenance='Completed guarded actual Unity Title/Townprivate native backbuffer; exact RGBA rows/filter0/lossless PNG, no resize/edit/synthesis/desktop capture. For one scoped visual inspection,not native golden/parity.')
with (OUT/'actual-town-first-frame828-preview-A.json').open('x') as f:json.dump(info,f,indent=2);f.write('\n')
print(json.dumps(info))
