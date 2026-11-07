"""Pinned numeric vtable/branch metadata only; never decode strings or run image."""
from pathlib import Path
import json,hashlib,runpy,struct,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save780';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
for n in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):shutil.copyfile(ROOT/'Doc'/n,OUT/('before-'+n))
m=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));image=m['IMAGE'];data=image.read_bytes();assert sha(image)==m['PIN'];pe=m['Pe'](data)
v=[]
for base,role in [(0x583268,'RIFF decoder'),(0x57e9b4,'Ogg decoder'),(0x57e808,'AOGG decoder')]:
    at=base+4;raw=pe.va_bytes(at,4);v.append(dict(vtable=f'{base:08x}',slot=4,address=f'{at:08x}',target=f'{struct.unpack("<I",raw)[0]:08x}',bytesSha256=hashlib.sha256(raw).hexdigest(),role=role,provenance='779constructorvtablewritesand77648AF80decoderpreparevirtualslot4'))
# 48C294 LEAECX,[EAX+7787FFCE];CMP ECX,78;MOVZX table;JMP cells.
# Read the exact121 selector bytes and only their referenced four-byte cells.
selectors=pe.va_bytes(0x48c39c,0x79);indices=sorted(set(selectors));targets=[]
for i in indices:
    at=0x48c380+4*i;raw=pe.va_bytes(at,4);target=struct.unpack('<I',raw)[0]
    assert 0x400000<=target<0x574000
    targets.append(dict(index=i,cell=f'{at:08x}',target=f'{target:08x}',rawSha256=hashlib.sha256(raw).hexdigest(),hresults=[f'{(x-0x7787ffce)&0xffffffff:08x}' for x,b in enumerate(selectors) if b==i]))
create('fixed-metadata-A.json',dict(status='PINNED_NUMERIC_METADATA_ONLY',image=dict(path=image.relative_to(ROOT).as_posix(),sha256=m['PIN']),virtualBindings=v,formatterTable=dict(selectorAddress='0048c39c',selectorLength=len(selectors),selectorSha256=hashlib.sha256(selectors).hexdigest(),targets=targets),scope='Numericnativevtable/branchtablecellsfrompinnedcodeoperands;notcurrentruntimevtableidentity,fullnativefunctioncoverage/ABI/virtualeffectsorcallerproof. No text/resource/content/API/process execution.'))
print(json.dumps(dict(status='PINNED_METADATA780',virtualBindings=v,formatterTargets=[x['target'] for x in targets])))
