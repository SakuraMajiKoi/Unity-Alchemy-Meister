"""Bounded known-font raw layouts and independent x86 calibration inputs."""
from pathlib import Path
import json,random,struct,subprocess,sys
out=Path(sys.argv[1]);subprocess.run([sys.executable,'Tools/Automation/Prepare-NativeFontAspect.py',str(out)],check=True,timeout=60)
rng=random.Random(279);cases=[];names=[b'MS Gothic',b'Arial','ＭＳ 明朝'.encode('cp932'),bytes.fromhex('495041205096BE92A9')]
for n in range(128):
 size=[8,15,16,24,25,32,33,48][n%8];family=(n//8)%4;weight=700 if n&1 else 0;aspect=(n//4)%3;source=(n//2)%2;display=(n//16)%2
 def record(face,rotated):
  r=bytearray(rng.randrange(256) for _ in range(60));struct.pack_into('<5i',r,0,-29,-17,2700 if rotated else 0,2700 if rotated else 0,0 if rotated else weight);r[20:28]=bytes([0,0,0,1,0,0,0,0]);r[28:29+len(face)]=face+b'\0';return r
 p=record(names[family],False);r=record(b'@'+names[family],True)
 index=-1 if n%17==0 else family;pitch=0 if family==1 else 1
 sx=[.5,1,1.25,2][n%4];sy=[.5,1,1.5,2][(n//4)%4]
 cases.append(p+r+struct.pack('<8i2f',size,n%2,source,display,aspect,weight,index,pitch,sx,sy))
assert len(cases)==128 and all(len(c)==160 for c in cases)
(out/'input.bin').write_bytes(struct.pack('<I',128)+b''.join(cases))
(out/'metadata.json').write_text(json.dumps(dict(cases=128,inputBytes=20484,outputBytes=45572,scope='52320 four raw profiles/native fields/storage/referenceTM/GM/currentGM, explicit0/1/2/aspect/scaling/catalog flags'))+'\n',encoding='utf-8')
print('Prepared128 complete font layout cases.')
