"""Hash and losslessly encode completed safe game-owned Field frames only."""
from pathlib import Path
import binascii,csv,hashlib,json,math,struct,zlib
ROOT=Path(__file__).resolve().parents[2];RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad862FieldPlayerA';OUT=ROOT/'Tools/Artifacts/Save862/ViewA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
result=read(RUN/'execution.json');assert result['status']=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY'
assert result['ownedProcessRetired'] and not result['changedPins']
assert '--canonical-user-room-presentation700' not in read(RUN/'intent.json')['command']
assert result['outcome']['source']=='FIELD.BIN' and result['outcome']['before']==result['outcome']['after']=='1'
OUT.mkdir(exist_ok=False);frames=[]
for source,expected,name in [('restore855-first-field.rgba',result['outcome']['firstFieldSha256'],'first-field'),('restore834.rgba',result['outcome']['sha256'],'settled-field')]:
    path=RUN/'Reference'/source;raw=path.read_bytes();assert len(raw)==1024*576*4 and sha(path)==expected
    def chunk(kind,data):return struct.pack('>I',len(data))+kind+data+struct.pack('>I',binascii.crc32(kind+data)&0xffffffff)
    scans=b''.join(b'\0'+raw[y*4096:(y+1)*4096] for y in range(576));payload=zlib.compress(scans);assert zlib.decompress(payload)==scans
    encoded=b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',1024,576,8,6,0,0,0))+chunk(b'IDAT',payload)+chunk(b'IEND',b'')
    png=OUT/(name+'.png')
    with png.open('xb') as f:f.write(encoded)
    frames.append(dict(source=path.relative_to(ROOT).as_posix(),sourceSha256=expected,png=png.relative_to(ROOT).as_posix(),pngSha256=sha(png),width=1024,height=576))
with (OUT/'provenance.json').open('x',encoding='utf-8') as f:json.dump(dict(status='COMPLETED_GUARDED_SAFE_FRAMES_HASHED_BEFORE_VIEW',frames=frames,provenance='Exact completed guarded Unity Field first-before-replacement and settled-after-normal-minimap-input buffers, game-owned framebuffer only. Unmodified RGBA rows/filter0/lossless PNG; no edit/resize/synthesis. No protected/desktop capture or native visual golden.'),f,indent=2)
rows=[];partial=0
with (RUN/'Reference/restore834-frame-journal.tsv').open(encoding='utf-8-sig',newline='') as f:
    for row in csv.DictReader(f,delimiter='\t'):
        try:
            values=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
            if row.get('frameGate') is None or not all(math.isfinite(x) for x in values):raise ValueError()
        except (KeyError,ValueError,TypeError):partial+=1;continue
        rows.append(max(values[:2]))
print(json.dumps(dict(frames=frames,activeDiagnostic=dict(rows=len(rows),maximumMs=max(rows),above33=sum(x>=33 for x in rows),above1667=sum(x>16.67 for x in rows),partial=partial),scope='Precheck only; ledger publication and all three active runs still required.')))
