"""Lossless encoding of completed guarded Unity minimap witnesses, never desktop output."""
from pathlib import Path
import binascii,hashlib,json,re,struct,zlib

ROOT=Path(__file__).resolve().parents[2]
RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad869FieldPixelsA'
OUT=ROOT/'Tools/Artifacts/Save869/ViewA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
result=read(RUN/'execution.json')
assert result['status']=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY'
assert result['ownedProcessRetired'] and not result['changedPins']
assert result['outcome']['pixelDiagnostic'] and result['outcome']['intermediatePixelsVerified']
intent=read(RUN/'intent.json')
assert '--canonical-minimap863-pixel-test' in intent['command']
assert '--canonical-user-room-presentation700' not in intent['command']
log=(RUN/'Player.log').read_text(encoding='utf-8-sig')
OUT.mkdir(exist_ok=False);frames=[]
for stage,hidden,count in [('before',False,5),('phase0',True,0),('phase1',False,5)]:
    line=next(x for x in log.splitlines() if x.startswith('CANONICAL_MINIMAP863 stage='+stage+' '))
    digest=re.search(r' sha256=([0-9a-f]{64}) ',line)[1]
    source=RUN/('Reference/minimap863-'+stage+'.rgba');raw=source.read_bytes()
    assert len(raw)==1024*576*4 and sha(source)==digest
    def chunk(kind,data):
        return struct.pack('>I',len(data))+kind+data+struct.pack('>I',binascii.crc32(kind+data)&0xffffffff)
    scans=b''.join(b'\0'+raw[y*4096:(y+1)*4096] for y in range(576))
    compressed=zlib.compress(scans);assert zlib.decompress(compressed)==scans
    png=OUT/(stage+'.png')
    with png.open('xb') as f:
        f.write(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',1024,576,8,6,0,0,0))+chunk(b'IDAT',compressed)+chunk(b'IEND',b''))
    frames.append(dict(stage=stage,source=source.relative_to(ROOT).as_posix(),sourceSha256=digest,
        png=png.relative_to(ROOT).as_posix(),pngSha256=sha(png),hidden=hidden,activeRecords=count))
with (OUT/'provenance.json').open('x',encoding='utf-8') as f:
    json.dump(dict(status='COMPLETED_GUARDED_SAFE_FIELD_HASHED_BEFORE_VIEW',frames=frames,
        scope='Exact completed869Unity guarded Title/production load/normalUpdate/action;game-owned framebuffer only. '
        'Unmodified1024x576RGBA losslessPNG;no protected content/desktop/resize/edit/native golden. '
        'Before,hidden,restored are separately witnessed,not inferred from the final two-click output.'),f,indent=2)
print(json.dumps(frames))
