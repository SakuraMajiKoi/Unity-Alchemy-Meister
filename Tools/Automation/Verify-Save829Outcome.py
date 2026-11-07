"""Join independent original-byte numeric expectation to actual ordinary input/state/native framebuffer evidence."""
from pathlib import Path
import json,hashlib,struct,zlib,binascii
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save829';RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad829PlayerA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
expected=read(OUT/'independent-expected-save-A.json');actual=read(RUN/'execution.json')
assert expected['status']=='VERIFIED_INDEPENDENT_NUMERIC_SAVE_WITNESS' and actual['status']=='PASS_ACTUAL_RESTORED_TOWN_INPUT_AND_FRAME'
assert actual['ownedProcessRetired'] and not actual['changedPins']
action=actual['boundary']['action829'];first=actual['boundary']['frame828']
assert first['source']==action['source']=='TOWN.BIN' and expected['expected']['mode']==3
assert int(action['before'])==expected['expected']['elapsedDays'] and int(action['after'])==expected['expected']['elapsedDays']+1
assert action['click']=='True' and int(action['hit'])==0 and int(action['presents'])>=1
p=RUN/'Reference/restore829.rgba';raw=p.read_bytes();w=int(first['width']);h=int(first['height'])
assert len(raw)==w*h*4 and sha(p)==action['sha256'] and action['sha256']!=first['sha256']
intent=read(RUN/'intent.json');assert all(sha(ROOT/pin['path'])==pin['sha256'] for pin in intent['sources']+intent['protected'])
result=dict(status='PASS_SELECTED_ORIGINAL_SAVE_ORDINARY_CONTINUATION',expected=expected['expected'],actual=action,first=first,
    proof=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (OUT/'independent-expected-save-A.json',RUN/'execution.json',RUN/'Player.log',RUN/'Reference/restore829.rgba')],
    scope='L2selectedprivateTown:independentoriginalDAT mode3/day0→actualTitleprivatecanonicalowner/authoredone-daymouseinput→day1/freshTownnativeframe/callerunchanged/retired. No activeTitle/GameSessionreplacement,wholecorpus/native/persistence/writers/2s/33ms acceptance.')
with (OUT/'independent-actual-outcome-A.json').open('x') as f:json.dump(result,f,indent=2);f.write('\n')
def chunk(kind,data):return struct.pack('>I',len(data))+kind+data+struct.pack('>I',binascii.crc32(kind+data)&0xffffffff)
scans=b''.join(b'\0'+raw[y*w*4:(y+1)*w*4] for y in range(h))
encoded=b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',w,h,8,6,0,0,0))+chunk(b'IDAT',zlib.compress(scans))+chunk(b'IEND',b'')
png=OUT/'actual-town-day1-frame829.png'
with png.open('xb') as f:f.write(encoded)
info=dict(png=png.relative_to(ROOT).as_posix(),pngSha256=hashlib.sha256(encoded).hexdigest(),rgbaSha256=action['sha256'],source=p.relative_to(ROOT).as_posix(),width=w,height=h,
    provenance='Completed guarded Unity originalTownprivateaction nativebackbuffer;unchangedRGBA rows/filter0/losslessPNG,no synthesis/resize/desktop. Firstframehashsame828observationreused;inspect only newday1hashonce.')
with (OUT/'actual-town-day1-preview-A.json').open('x') as f:json.dump(info,f,indent=2);f.write('\n')
print(json.dumps(dict(status=result['status'],expected=expected['expected'],actual=action,preview=info)))
