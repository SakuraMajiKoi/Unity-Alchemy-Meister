"""Known native/synthetic font profiles and numeric characters; no imagery shown."""
from pathlib import Path
import json,random,struct,subprocess,sys
out=Path(sys.argv[1]);subprocess.run([sys.executable,'Tools/Automation/Prepare-NativeFontAspect.py',str(out)],check=True,timeout=60)
rng=random.Random(282);cases=[]
names=[b'Arial','ＭＳ 明朝'.encode('cp932'),'ＭＳ ゴシック'.encode('cp932'),bytes.fromhex('495041205096BE92A9')]
for n in range(128):
    size=[8,15,16,24,25,32,33,48][n%8];aspect=(n//8)%3;family=(n//24)%4;weight=700 if n&1 else 0
    character=[0x41,0x49,0x57,0x30,0x8c83,0x824f,0x82a0,0x41][n%8];flag=1 if n%7==0 else 0;fmt=[1,5,6][(n//3)%3]
    raw=bytearray(rng.randrange(256) for _ in range(60));struct.pack_into('<5i',raw,0,-size,-(size//2),0,0,weight);raw[20:28]=bytes([0,0,0,1,0,0,0,0]);face=names[family];raw[28:29+len(face)]=face+b'\0'
    previous=struct.pack('<4i2h',11,13,2,3,17,0);pitch=0 if family==0 else 1
    cases.append(raw+struct.pack('<9i',size,aspect,weight,family,pitch,12,flag,character,fmt)+previous)
assert len(cases)==128 and all(len(c)==116 for c in cases)
(out/'input.bin').write_bytes(struct.pack('<I',128)+b''.join(cases))
(out/'metadata.json').write_text(json.dumps(dict(cases=128,inputBytes=14852,scope='Direct35598=0 uncached or decorated-miss51B70/base GGO packets; actual cache residency/VM/save/factory excluded'))+'\n',encoding='utf-8')
print('Prepared128 native direct glyph query cases.')
