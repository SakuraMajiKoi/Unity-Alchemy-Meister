"""Numeric Gallery source/dataflow audit. Never reads image payloads."""
from pathlib import Path
import json,hashlib
import sys
detail=print
if '--verbose' not in sys.argv:print=lambda *args,**kwargs:None
r=Path.cwd();a=r/'Tools/Artifacts/Room693';a.mkdir(exist_ok=True)
p=r/'Tools/Artifacts/Room689/SourceB/CGMODE.BIN.json';d=json.loads(p.read_text(encoding='utf-8'))
loads=[i for i in d['instructions'] if i['op']==0x1F9]
for load in loads:
 at=load['at'];print('LOAD',hex(at),load['args'])
 for i in d['instructions']:
  if at-170<=i['at']<=at+120:print(hex(i['at']),hex(i['op']),i['args'])
out=dict(source=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),loads=loads,scope='Numeric metadata only, Type2 strings already redacted in matched689 source; no image payload resolution/decode, text, audio or render output.')
(a/'gallery-load-sites.json').write_text(json.dumps(out,indent=2)+'\n',encoding='utf-8')
init=json.loads((a/'InitB/init-catalog-assignments.json').read_text(encoding='utf-8'))
cg=next(s for s in init['scripts'] if s['name']=='CGINIT.BIN')
writes={i['cell']:i['value'] for i in cg['literalGlobalWrites']}
print('CGINIT',cg['sha256'],'writes',len(writes),'cells',hex(min(writes)),hex(max(writes)))
for base in [0xFEC76,0x1003E6,0x100F9E,0x101B56,1064574]:
 cells=[(hex(k),v) for k,v in sorted(writes.items()) if base<=k<base+15];print('BASE',hex(base),cells)
for n in [1043474,2995432,2961432,1064574]:
 providers=[]
 for script in init['scripts']:
  cells=[i for i in script['literalGlobalWrites'] if n<=i['cell']<n+20]
  if cells:providers.append(dict(name=script['name'],sha256=script['sha256'],cells=cells))
 print('PROVIDER',hex(n),providers)
shell=json.loads((a/'ShellB/gallery-numeric-shell.json').read_text(encoding='utf-8'))
textures={t['Id']:t['SourceId'] for t in shell['textures']}
protected_slots={l['TextureId'] for l in shell['layers'] if l['black']}
safe_slots={l['TextureId'] for l in shell['layers'] if not l['black']}
exclusive={textures[t] for t in protected_slots-safe_slots if t in textures}
full={v for k,v in writes.items() if 0xFEC76<k<0x1003E6 and (k-0xFEC76)%2==0 and v}
thumb={v for k,v in writes.items() if 0x103E7E<=k and v}
summary=dict(status='PASS_NUMERIC_PLAN_ONLY',fullSourceIds=sorted(full),thumbnailSourceIds=sorted(thumb),shellRequestedIds=shell['requestedImageDimensions'],shellProtectedExclusiveIds=sorted(exclusive),shellSafeIds=sorted(set(shell['requestedImageDimensions'])-exclusive),catalogSha256=cg['sha256'],scope='Actual CGINIT literal tables plus isolated direct CGMODE initial-shell bindings; not canonical runtime, image headers/pixels, input, native rendering or acceptance. Protected-ID plan must precede any image pixel resolution. Full-display/thumbnail table bounds require matched source checks before adoption.')
(a/'gallery-source-plan.json').write_text(json.dumps(summary,indent=2)+'\n',encoding='utf-8')
print('PLAN full',len(full),'thumbnail',len(thumb),'shell exclusive',sorted(exclusive),'safe',summary['shellSafeIds'])
detail('PLAN full',len(full),'thumbnail',len(thumb),'shell exclusive',len(exclusive),'safe',len(summary['shellSafeIds']))
for i in d['instructions']:
 if i['op']==0x108:
  detail('CGMODE RAW MOUSE',hex(i['at']),i['args'])
  for j in d['instructions']:
   if i['at']<j['at']<i['at']+160:detail(hex(j['at']),hex(j['op']),j['args'])
detail('THUMBNAIL ROW AND COLUMN FLOW')
for i in d['instructions']:
 if 0x741C<=i['at']<=0x75AC or any(x['type']==9 and x['value'] in (636,637) for x in i['args']):detail(hex(i['at']),hex(i['op']),i['args'])
