"""Independent exact-rational direct35598=0 advance oracle; no text exposed."""
from pathlib import Path
from fractions import Fraction
import json,random,struct,sys
out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=True);rng=random.Random(281)
cases=[];values=[]
for n in range(4096):
    aspect=n%3;effect=(n//3)%4;blank=(n//12)%2;config=[0,1,2,-1][(n//24)%4]
    character=[0x41,0x8140,0x20,0x8c83][(n//96)%4]
    glyph=([-32768,-7,-1,0,1,7,32767]+[rng.randint(-32768,32767)])[n%8]
    reference=([-32768,-7,-4,-3,-1,0,1,3,4,7,32767]+[rng.randint(-32768,32767)])[n%12]
    extent=rng.randint(-32768,32767)
    size=rng.randint(1,4096)
    cases.append(struct.pack('<9i',aspect,effect,character,blank,glyph,reference,config,extent,size))
    if blank:
        result=extent if config==1 and (effect==0 or aspect<=1) else int(Fraction(reference if effect==0 else size,2 if character<256 else 1))
    else:
        result=glyph if effect==0 or aspect==0 else int(Fraction(reference,2 if character<256 else 1)+Fraction(1,2))
    values.append(result)
(out/'input.bin').write_bytes(struct.pack('<I',4096)+b''.join(cases))
(out/'independent.bin').write_bytes(struct.pack('<I',4096)+struct.pack('<4096i',*values))
(out/'metadata.json').write_text(json.dumps(dict(cases=4096,scope='Direct35598=0 successful glyph and blank advances only; plain/decorated paths distinct; failed/scaled/ADV layout excluded'))+'\n',encoding='utf-8')
print('Prepared4096 independent direct advance cases.')
