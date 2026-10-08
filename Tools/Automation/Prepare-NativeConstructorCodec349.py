"""Independent owned System32 CRT oracle; immutable native evidence remains static."""
from pathlib import Path
import ctypes,hashlib,json,os,struct,sys
root=Path(__file__).resolve().parents[2]
out=(root/sys.argv[1]).resolve()
assert out.is_relative_to(root) and not out.exists()
out.mkdir(parents=True)
dll=Path(os.environ['SystemRoot'])/'System32/msvcrt.dll'
crt=ctypes.CDLL(str(dll));crt.srand.argtypes=[ctypes.c_uint];crt.srand.restype=None;crt.rand.argtypes=[];crt.rand.restype=ctypes.c_int
ticks=[0,1,99,100,999,1000,0x7fffffff,0x80000000,0xffffffff]
state=349
for _ in range(512):
    state=(state*1664525+1013904223)&0xffffffff;ticks.append(state)
cases=[]
for tick in ticks:
    crt.srand(tick//100);draws=0
    def pair():
        global draws
        draws+=2
        return (crt.rand()<<16)+crt.rand()
    key=pair()
    while key==0:key=pair()
    reseed=sum(pair() for _ in range(8))&0xffffffff
    cases.append(dict(tick=tick,key=key,encodedZero=((key<<21)|(key>>11))&0xffffffff,reseed=reseed,draws=draws))
value=dict(status='PASS_OWNED_SYSTEM32_CRT_CONSTRUCTOR_ORACLE',cases=cases,
    librarySha256=hashlib.sha256(dll.read_bytes()).hexdigest().upper(),
    scope='Owned Windows CRT calls, native558356/558368 arithmetic and413E50/4052E0 constructor recipe; no original executable/code execution or native timestamp inference.')
packet=struct.pack('<I',len(cases))+b''.join(struct.pack('<5I',c['tick'],c['key'],c['encodedZero'],c['reseed'],c['draws']) for c in cases)
(out/'constructor-codec349.bin').write_bytes(packet)
value['packetSha256']=hashlib.sha256(packet).hexdigest().upper()
(out/'constructor-codec349-oracle.json').write_text(json.dumps(value,indent=2)+'\n',encoding='utf-8')
print('PASS521 independent owned System32 CRT constructor codec cases.')
