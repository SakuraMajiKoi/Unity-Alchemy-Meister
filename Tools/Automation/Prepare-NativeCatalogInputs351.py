"""Read-only native catalog inputs: S4IC checker entries and Windows font links."""
from pathlib import Path
import ctypes,struct,json,hashlib
root=Path(__file__).resolve().parents[2];out=root/'Tools/Artifacts/CombatC3Animated/NativeStartup351CatalogInputsFinal';assert not out.exists();out.mkdir()
def sha(d):return hashlib.sha256(d).hexdigest().upper()
ini=(root/'Ported Game/Original Game/SYS4INI.BIN').read_bytes();assert sha(ini)=='0F061F10505631B10DA734B090F6F424247FD95C96C4121AD823C837B7CBC652'
for off in range(8,min(0x400,len(ini)-11),4):
 a,b,c=struct.unpack_from('<III',ini,off)
 if a==b and 0<a<0x10000000 and 0<c<=len(ini)-off-12 and len(ini)-off-12-c<0x40:break
else:raise ValueError('compression triple')
data=ini[off+12:off+12+c];window=bytearray(4096);wc=4078;pos=0;flags=0;blob=bytearray()
while pos<len(data) and len(blob)<a:
 flags>>=1
 if flags&256==0:flags=data[pos]|0xff00;pos+=1
 if flags&1:byte=data[pos];pos+=1;blob.append(byte);window[wc]=byte;wc=(wc+1)%4096
 else:
  first,second=data[pos:pos+2];pos+=2;start=first|((second&0xf0)<<4)
  for i in range((second&15)+3):
   if len(blob)>=a:break
   byte=window[(start+i)%4096];blob.append(byte);window[wc]=byte;wc=(wc+1)%4096
assert len(blob)==a
pos=0
def word():
 global pos
 v=struct.unpack_from('<I',blob,pos)[0];pos+=4;return v
archives=word();pos+=archives*256
entries=word();pos+=entries*80
metadata=word();pos+=metadata
size=word();count=word();assert len(blob)-pos==size
checkers=[]
for n in range(count):
 end=blob.index(0,pos);key=bytes(blob[pos:end]);pos=end+1;end=blob.index(0,pos);value=bytes(blob[pos:end]);pos=end+1
 if key.upper()==b'VALIDFONTCHECKER':
  assert len(value) in (1,2),'native checker exceeds explicit bounded character contract'
  checkers.append(value)
assert pos==len(blob)
# Native470BC0 exact read-only32-bit HKLM FontLink key, no game preference/save keys.
reg=ctypes.WinDLL('advapi32',use_last_error=True);H=ctypes.c_void_p;D=ctypes.c_uint32
reg.RegOpenKeyExA.argtypes=[H,ctypes.c_char_p,D,D,ctypes.POINTER(H)];reg.RegOpenKeyExA.restype=ctypes.c_long
reg.RegEnumValueA.argtypes=[H,D,H,ctypes.POINTER(D),H,H,H,ctypes.POINTER(D)];reg.RegEnumValueA.restype=ctypes.c_long
reg.RegCloseKey.argtypes=[H];reg.RegCloseKey.restype=ctypes.c_long
key=H();path=b'SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\FontLink\\SystemLink';status=reg.RegOpenKeyExA(H(0xffffffff80000002),path,0,0x20019|0x200,ctypes.byref(key));names=[];endStatus=None
if status==0:
 try:
  for index in range(65536):
   name=ctypes.create_string_buffer(260);payload=ctypes.create_string_buffer(4096);length=D(256);bytes_=D(4096)
   result=reg.RegEnumValueA(key,index,name,ctypes.byref(length),None,None,payload,ctypes.byref(bytes_))
   if result!=0:endStatus=result;break
   names.append(bytes(name.raw[:length.value]))
  else:raise ValueError('unbounded font link list')
 finally:assert reg.RegCloseKey(key)==0
allowed=[b'Meiryo',b'Meiryo Bold',b'Meiryo UI',b'Meiryo UI Bold',b'MS Gothic',b'MS PGothic',b'MS PGothic MC',b'MS UI Gothic',b'MS Mincho',b'MS PMincho']
blocked=[n for n in names if n not in allowed];assert all(len(n)<=31 for n in blocked)
value={'status':'PASS_READONLY_NATIVE_FONT_INPUTS','catalogSha256':sha(ini),'fontLinkKey':path.decode('ascii'),'registryViewBits':32,'openStatus':status,'enumEndStatus':endStatus,'enumeratedNamesHex':[n.hex() for n in names],'blockedHex':[n.hex() for n in blocked],'checkerHex':[n.hex() for n in checkers],'requiredGlyphs':[int.from_bytes(n,'big') for n in checkers],'whitelistHex':[n.hex() for n in allowed],'scope':'Native settings+34 checker list imported VALIDFONTCHECKER values; +30 RegEnumValueA FontLink filter. System font metadata read-only, no installed game preferences/save access. Registry32 view selected to match native x86. No original executable/code execution.'}
(out/'catalog-inputs351.json').write_text(json.dumps(value,indent=2)+'\n',encoding='utf-8')
print(json.dumps({'status':value['status'],'checkerCount':len(checkers),'linkNames':len(names),'blockedCount':len(blocked),'openStatus':status,'enumEndStatus':endStatus}))
