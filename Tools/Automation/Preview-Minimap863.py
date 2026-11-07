"""Lossless encoding of completed guarded minimap reproduction buffers."""
from pathlib import Path
import binascii,hashlib,json,struct,zlib
ROOT=Path(__file__).resolve().parents[2];RUN=ROOT/'Tools/Artifacts/Save863/VerifiedA/field855';OUT=ROOT/'Tools/Artifacts/Save863/ViewHeadlessA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert read(RUN.parent/'execution.json')['status']=='CAPTURED_FIELD_REPRO_DIAGNOSTIC_ONLY'
phases=read(RUN/'minimap863-phases.json');assert len(phases)==3;OUT.mkdir(exist_ok=False);frames=[]
for stage,p in zip(('before','phase0','phase1'),phases):
    source=RUN/('minimap863-'+stage+'.rgba');raw=source.read_bytes();assert len(raw)==1024*576*4 and sha(source)==p['FullSha256']
    def chunk(kind,data):return struct.pack('>I',len(data))+kind+data+struct.pack('>I',binascii.crc32(kind+data)&0xffffffff)
    scans=b''.join(b'\0'+raw[y*4096:(y+1)*4096] for y in range(576));compressed=zlib.compress(scans);assert zlib.decompress(compressed)==scans
    png=OUT/(stage+'.png')
    with png.open('xb') as f:f.write(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',1024,576,8,6,0,0,0))+chunk(b'IDAT',compressed)+chunk(b'IEND',b''))
    frames.append(dict(stage=stage,source=source.relative_to(ROOT).as_posix(),sourceSha256=p['FullSha256'],png=png.relative_to(ROOT).as_posix(),pngSha256=sha(png),hidden=p['Hidden'],activeRecords=p['ActiveRecords']))
with (OUT/'provenance.json').open('x',encoding='utf-8') as f:json.dump(dict(status='COMPLETED_GUARDED_SAFE_FIELD_HASHED_BEFORE_VIEW',frames=frames,scope='Headless same-production862 renderer reproduction,game-owned buffer,currentFIELD/readiness/normal injected input. Original immutable save. Only safeField,no protected/desktop capture. Unmodified1024x576RGBA losslessPNG,no edit/resize/nativegolden.'),f,indent=2)
print(json.dumps(frames))
