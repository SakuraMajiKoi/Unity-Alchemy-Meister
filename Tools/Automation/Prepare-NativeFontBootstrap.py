"""Known/synthetic font metadata only. Native executable remains immutable and never executes."""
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
reference=read(0x57d0d4);fmt=read(0x577200)
assert reference.hex().upper()=='826C827220835383568362834E' and fmt==b'@%s'
def literal(b):return '"'+''.join('\\x%02x'%v for v in b)+'"'
(out/'constants.h').write_text('static const char NATIVE_REFERENCE[]='+literal(reference)+';\nstatic const char NATIVE_VERTICAL_FORMAT[]='+literal(fmt)+';\n',encoding='ascii')
rng=random.Random(275);inputs=[];outputs=[]
faces=[b'Arial',reference,b'FontFixture',b'F'*30,b'@Arial',b'A',b'FontFixtureLongerThanReference',b'@'+reference]
for n in range(64):
 previous=bytes(rng.randrange(256) for _ in range(60));face=faces[n%len(faces)]
 assert 0<len(face)<=30
 inputs.append(previous+face+b'\0'*(32-len(face)))
 primary=bytearray(previous);primary[:28]=bytes(28);struct.pack_into('<2i',primary,0,-24,-12);primary[23]=1;primary[28:29+len(face)]=face+b'\0'
 secondary=bytearray(primary);struct.pack_into('<2i',secondary,0,-8,-4);secondary[28:29+len(reference)]=reference+b'\0'
 rotated=bytearray(primary);struct.pack_into('<2i',rotated,8,2700,2700);rotated[28:30+len(face)]=b'@'+face+b'\0'
 rotated_secondary=bytearray(secondary);struct.pack_into('<2i',rotated_secondary,8,2700,2700)
 outputs.append(primary+secondary+rotated+rotated_secondary+struct.pack('<8i',6,24,8,0xffffff,0,0,1,0))
(out/'input.bin').write_bytes(struct.pack('<I',64)+b''.join(inputs));(out/'oracle.bin').write_bytes(struct.pack('<I',64)+b''.join(outputs))
(out/'metadata.json').write_text(json.dumps(dict(cases=64,inputBytes=5892,outputBytes=17412,scope='58C10 exact raw records/scalars before52320; excludes GDI/vector/whole startup state'))+'\n',encoding='utf-8')
print('Prepared64 bounded native bootstrap cases; known/synthetic metadata only.')
