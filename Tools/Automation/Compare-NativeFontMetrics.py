"""Synthetic raw ANSI font metrics/extent packets; no original text or imagery."""
import struct,sys,json,hashlib
from pathlib import Path
mode,folder=sys.argv[1:];p=Path(folder)
if mode=='prepare':
    p.mkdir(parents=True,exist_ok=False)
    source=Path('Tools/Artifacts/CombatC3Animated/NativeFont259Physical/x86/input.bin').read_bytes()
    rows=[]
    for n in range(12):rows.append(source[4+n*124:4+(n+1)*124]+struct.pack('<2I',0x20,0x8c83))
    (p/'input.bin').write_bytes(struct.pack('<I',12)+b''.join(rows))
else:
    a=(p/'repeat-0.bin').read_bytes();b=(p/'repeat-1.bin').read_bytes();assert a==b and len(a)==4+12*560
    at=4
    for n in range(12):
        tm=struct.unpack_from('<11i9B',a,at);assert tm[0]>0 and tm[1]>0;at+=56
        for ch in range(18):
            w,h,ox,oy,ax,ay,cx,cy=struct.unpack_from('<IIiihhii',a,at);at+=28
            assert w<4096 and h<4096 and cy==tm[0] and cx>=0
    (p/'oracle.json').write_text(json.dumps(dict(status='PASS',fonts=12,cases=216,metricBytes=12*56+216*28,sha256=hashlib.sha256(a).hexdigest().upper())),encoding='utf-8')
