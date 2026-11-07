"""Correct the independent oracle's reporter-address indirection, retaining A."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Test-NativeMusicConstructor776.py').read_text()
s=s.replace('Save776/ConstructorA','Save776/ConstructorB').replace('owner=0x100000;reporter=0x450000','owner=0x100000;reporter=0x5c7bc0')
s=s.replace("'exact parent facade/child post-constructor write-set'","'exact parent facade/child post-constructor write-set: '+str({hex(a):(m.mem[a],v) for a,v in expected.items() if m.mem[a]!=v})")
with (ROOT/'Tools/Automation/Test-NativeMusicConstructor776B.py').open('x',encoding='utf-8') as f:f.write(s)
print('Fresh776 constructor B uses literal reporter address from4034C8;A retained.')
