"""Verify settled authored outcome from completed exact-binary evidence; encode unchanged owned pixels."""
from pathlib import Path
import json,hashlib,struct,zlib,binascii
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save830';RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad830PlayerA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
expected=read(ROOT/'Tools/Artifacts/Save829/independent-expected-save-A.json');actual=read(RUN/'execution.json')
assert expected['status']=='VERIFIED_INDEPENDENT_NUMERIC_SAVE_WITNESS'
assert actual['status']=='PASS_ACTUAL_RESTORED_TOWN_INPUT_AND_FRAME' and actual['ownedProcessRetired'] and not actual['changedPins']
a=actual['boundary']['action829'];first=actual['boundary']['frame828']
assert expected['expected']['mode']==3 and first['source']==a['source']=='TOWN.BIN'
assert int(a['before'])==expected['expected']['elapsedDays'] and int(a['after'])==expected['expected']['elapsedDays']+1
assert a['click']==a['settled']=='True' and a['opcode']=='C8' and int(a['byte'])==0xBAC
assert int(a['hit'])==0 and int(a['presents'])>0 and int(a['completePasses'])>0
headless=read(OUT/'VerifiedA/townAction829/restore-action829.json')
assert headless['Settled'] and headless['ClickComplete'] and headless['BeforeDays']==0 and headless['AfterDays']==1
p=RUN/'Reference/restore829.rgba';raw=p.read_bytes();w=int(first['width']);h=int(first['height'])
assert len(raw)==w*h*4 and sha(p)==a['sha256'] and a['sha256']!=first['sha256']
intent=read(RUN/'intent.json');assert all(sha(ROOT/x['path'])==x['sha256'] for x in intent['sources']+intent['protected'])
result=dict(status='PASS_SETTLED_SELECTED_ORIGINAL_SAVE_ACTION',expected=expected['expected'],actual=a,first=first,
    proof=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in (ROOT/'Tools/Artifacts/Save829/independent-expected-save-A.json',RUN/'execution.json',RUN/'Player.log',p,OUT/'VerifiedA/execution.json')],
    scope='Actual Title caller/private canonical Town05;ordinary input through authored hit/press/release;independent stored mode/day expectation;exact +1day;authored settledC8 plus fresh complete framebuffer. Visual inspection pending. No activeTitle/GameSession replacement,wholecorpus/native/persistence/writer/2s/33ms acceptance.')
create(OUT/'independent-settled-outcome-A.json',result)
def chunk(k,b):return struct.pack('>I',len(b))+k+b+struct.pack('>I',binascii.crc32(k+b)&0xffffffff)
scans=b''.join(b'\0'+raw[y*w*4:(y+1)*w*4] for y in range(h));packed=zlib.compress(scans)
assert zlib.decompress(packed)==scans
png=OUT/'actual-town-day1-frame830.png';encoded=b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',w,h,8,6,0,0,0))+chunk(b'IDAT',packed)+chunk(b'IEND',b'')
with png.open('xb') as f:f.write(encoded)
info=dict(png=png.relative_to(ROOT).as_posix(),pngSha256=sha(png),rgbaSha256=a['sha256'],source=p.relative_to(ROOT).as_posix(),width=w,height=h,
    provenance='Completed guarded Unity originalTown private action native backbuffer;unchanged RGBA rows/filter0/losslessPNG,no resize/edit/synthesis/desktop. Firstframehashsame828observationreused;inspect only newday1hashonce.')
create(OUT/'actual-town-day1-preview-A.json',info)
print(json.dumps(dict(status=result['status'],actual=a,preview=info)))
