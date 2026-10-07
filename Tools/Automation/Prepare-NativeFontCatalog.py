from pathlib import Path
import hashlib,json,struct,sys
root=Path.cwd();out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=True)
b=(root/'Original Translated Game/age.exe').read_bytes();assert hashlib.sha256(b).hexdigest().upper()=='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
pe=struct.unpack_from('<I',b,60)[0];section=pe+24+struct.unpack_from('<H',b,pe+20)[0]
def string(va):
    for n in range(struct.unpack_from('<H',b,pe+6)[0]):
        vs,rva,size,raw=struct.unpack_from('<4I',b,section+n*40+8)
        if rva<=va-0x400000<rva+max(vs,size):return b[raw+va-0x400000-rva:raw+va-0x400000-rva+32].split(b'\0',1)[0]
    raise ValueError('Native font metadata outside image')
special=[string(0x57d118),string(0x57d124)];assert [x.hex().upper() for x in special]==['495041205096BE92A9','4950412050835383568362834E'];assert string(0x57d14c)==b'@'
blocked=['ＭＳ ゴシック'.encode('cp932'),b'AbsentNativeFontFixture']
header=[]
for label,entries in [('special',special),('blocked',blocked)]:
    for n,e in enumerate(entries):header.append('static const unsigned char '+label+str(n)+'[]={'+','.join(str(x) for x in e+b'\0')+'};')
(out/'font_catalog_constants.h').write_text('\n'.join(header)+'\n',encoding='utf-8')
raw=bytearray(60);struct.pack_into('<5i',raw,0,-24,-12,0,0,0);raw[23]=1;raw[28:34]=b'Arial\0'
cases=[struct.pack('<3i',proportional,mask,glyph)+raw for proportional in range(2) for mask in range(4) for glyph in range(4)]
data=struct.pack('<I',32)+b''.join(cases);(out/'input.bin').write_bytes(data)
(out/'metadata.json').write_text(json.dumps(dict(cases=32,inputSha256=hashlib.sha256(data).hexdigest().upper(),specialFaceHex=[s.hex().upper() for s in special],scope='Native font metadata only; immutable originals, no unknown text/image display or original code execution'),indent=2)+'\n',encoding='utf-8')
print('Prepared32 native font catalog configurations; no family names displayed.')
