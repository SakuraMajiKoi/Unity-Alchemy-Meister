"""Bounded clock-derived GPU coverage selected from retained numeric evidence."""
import json, struct, hashlib, sys
from pathlib import Path
root=Path(sys.argv[1]);out=Path(sys.argv[2]);manifest=json.loads((root/'comparison.json').read_text(encoding='utf-8'))
assert manifest['status']=='PASS' and manifest['clockCases']==23008
for entry in manifest['files']:
    assert hashlib.sha256((root/entry['path']).read_bytes()).hexdigest().upper()==entry['sha256'].upper()
rows=list(struct.iter_unpack('<Iiiii',(root/'input-clocks.bin').read_bytes()))
results=list(struct.iter_unpack('<IIII',(root/'repeat-0/results-0.bin').read_bytes()))
selected={};covered=set()
for row,result in zip(rows,results):
    pending,bits,argb,_=result
    signature=(pending,bits==0,row[0]>=0x80000000,row[4],argb)
    if signature not in covered: selected[row]=None;covered.add(signature)
    if len(selected)>2048: raise ValueError('Clock GPU fixture bound exceeded')
for k in range(256): selected[(100+k,100,0,255,0)]=None
packet=b''.join(struct.pack('<Iiiii',*r) for r in selected)
(out/'selected-clocks.bin').write_bytes(packet)
(out/'selection.json').write_text(json.dumps({'status':'PASS','rows':len(selected),'pixelsPerRow':256,
 'scope':'Retained branch/force/sign/ARGB representatives plus255-duration clocks0..255; not authored timing reachability',
 'sha256':hashlib.sha256(packet).hexdigest()},indent=2),encoding='utf-8')
print('Prepared selected clock rows',len(selected))
