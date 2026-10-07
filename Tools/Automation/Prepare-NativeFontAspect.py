"""Known font metadata/synthetic catalog flags; no text/image presentation."""
from pathlib import Path
import hashlib,json,random,struct,sys
out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=True)
binary=Path('Original Translated Game/age.exe').read_bytes()
assert hashlib.sha256(binary).hexdigest().upper()=='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
pe=struct.unpack_from('<I',binary,60)[0];sections=pe+24+struct.unpack_from('<H',binary,pe+20)[0]
def read(va):
 for i in range(struct.unpack_from('<H',binary,pe+6)[0]):
  vs,rva,size,raw=struct.unpack_from('<4I',binary,sections+i*40+8)
  if rva<=va-0x400000<rva+max(vs,size):return binary[raw+va-0x400000-rva:raw+va-0x400000-rva+32].split(b'\0',1)[0]
 raise ValueError('Native font metadata unmapped')
reference=read(0x57d0d4);ipa1=read(0x57d118);ipa2=read(0x57d124)
assert reference.hex().upper()=='826C827220835383568362834E' and ipa1.hex().upper()=='495041205096BE92A9' and ipa2.hex().upper()=='4950412050835383568362834E'
def literal(b):return '"'+''.join('\\x%02x'%v for v in b)+'"'
(out/'constants.h').write_text(''.join('static const char '+n+'[]='+literal(b)+';\n' for n,b in [('NATIVE_REFERENCE',reference),('NATIVE_IPA1',ipa1),('NATIVE_IPA2',ipa2)]),encoding='ascii')
rng=random.Random(276);cases=[];chars=[0x41,0x49,0x57,0x30,0x8c83,0x8140,0x824f,0x82a0]
for aspect in [1,2]:
 for family in range(4):
  for g,code in enumerate(chars):
   for output in [0,1]:
    face=[reference,b'Arial',ipa1,b'Arial'][family]
    if aspect==2 and family==1 and g>=4:face=reference
    index=-1 if family==3 else family;pitch=1 if family in [0,2] else 0
    if aspect==1 and index<0 and code<256:code=chars[4+g]
    size=[8,16,24,25,31,32,33,48][g];requested=24 if g%2 else size
    raw=bytearray(rng.randrange(256) for _ in range(60));struct.pack_into('<5i',raw,0,-29,-17,0,0,0);raw[20:28]=bytes([0,0,0,1,0,0,0,0]);raw[28:60]=face+b'\0'*(32-len(face))
    box=[0,2,6,12,24,32,64,128][g]
    geom=struct.pack('<4i2h',11,13,2,3,17,0);ref=struct.pack('<4i2h',15,19,3,4,23,0)
    cases.append(raw+struct.pack('<9i',size,requested,aspect,code,700 if g%2 else 0,index,pitch,box,output)+geom+ref)
assert len(cases)==128 and all(len(c)==136 for c in cases)
(out/'input.bin').write_bytes(struct.pack('<I',128)+b''.join(cases))
(out/'metadata.json').write_text(json.dumps(dict(cases=128,inputBytes=17412,outputBytes=43012,scope='51340/51910 raw/geometry/GDI branch snapshot for explicit captured catalog flags, PC24'))+'\n',encoding='utf-8')
print('Prepared128 native aspect cases; captured flags/known metadata only.')
