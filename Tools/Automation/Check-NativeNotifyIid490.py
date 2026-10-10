"""Read-only: confirm age.exe bytes at VA 0x59DF70 equal IID_IDirectSoundNotify used by the managed device."""
import hashlib,struct,sys,uuid
path,expected_sha=sys.argv[1],sys.argv[2].upper()
with open(path,'rb') as f:b=f.read()
assert hashlib.sha256(b).hexdigest().upper()==expected_sha,'age.exe identity differs from pin'
pe=struct.unpack_from('<I',b,0x3c)[0];n=struct.unpack_from('<H',b,pe+6)[0];opt=struct.unpack_from('<H',b,pe+20)[0];base=struct.unpack_from('<I',b,pe+24+28)[0]
rva=0x59DF70-base;off=None
for i in range(n):
 s=pe+24+opt+40*i;vs,va,rs,rp=struct.unpack_from('<IIII',b,s+8)
 if va<=rva<va+max(vs,rs):off=rva-va+rp
assert off is not None,'VA not mapped'
raw=b[off:off+16];iid=uuid.UUID('b0210783-89cd-11d0-af08-00a0c925cd16').bytes_le
assert raw==iid,'native notify IID differs:'+raw.hex()
print('PASS native IID 0059DF70',raw.hex().upper())
