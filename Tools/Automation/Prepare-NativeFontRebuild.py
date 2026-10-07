from pathlib import Path
import hashlib, json, struct, sys

out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=True)
def profile(height,width,weight,face,rotation=0):
    lf=bytearray(60);struct.pack_into('<5i',lf,0,height,width,rotation,rotation,weight);lf[23]=1
    name=face.encode('cp932');assert len(name)<32;lf[28:28+len(name)]=name;return lf
profiles=[]
for group in range(6):
    old=profile(-14-group,-((14+group)//2),0 if group%2==0 else 700,'Arial')
    oldRotated=profile(-36-group,-18,0,'@Arial',2700)
    oldReference=profile(-14-group,-7,0,'ＭＳ ゴシック')
    oldScaled=profile(-12-group,-6,0,'Arial')
    new=profile(-24-group,-12,700 if group%2==0 else 0,'Arial')
    newRotated=profile(-24-group,-12,0,'@Arial',2700)
    reference=profile(-24-group,-((24+group)//2),700 if group%2==0 else 0,'ＭＳ ゴシック')
    scaled=profile(-23-group,-((23+group)//2),700 if group%2==0 else 0,'Arial')
    for flags in range(16):profiles.append(struct.pack('<I',flags)+old+oldRotated+oldReference+oldScaled+new+newRotated+reference+scaled)
data=struct.pack('<I',len(profiles))+b''.join(profiles)
(out/'input.bin').write_bytes(data)
(out/'metadata.json').write_text(json.dumps(dict(cases=96,inputSha256=hashlib.sha256(data).hexdigest().upper(),scope='Explicit synthetic font metadata/current-owned GDI sequence; no original code, unknown text or imagery'),indent=2)+'\n',encoding='utf-8')
print('Prepared96 explicit native-font ownership inputs.')
