"""Key-targeted external-document/source comparison; external leads are not native acceptance."""
from pathlib import Path
import hashlib,json,re
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769'
paths=['Doc/Darkshade/docs/Game_Files/kamidori-native-engine-analysis.md','Doc/Darkshade/docs/Game_Files/kamidori-save-collection-analysis.md','OpenMaidEngine/OpenMaidEngine-develop/engine/Age.Engine/Vm/VirtualMachine.cs','OpenMaidEngine/OpenMaidEngine-develop/engine/Age.Engine/Vm/VirtualMachine.Persistence.cs']
pattern=re.compile(r'593(?:ac|b0|b4|b8)|IsDebuggerPresent|4052e0|EncodeInteger|encodedZero|IntegerCodec|maskKey|Obfuscat',re.I);rows=[]
for rel in paths:
    p=ROOT/rel;size=p.stat().st_size
    if size>=1024*1024:raise ValueError('Bounded selected source changed to >=1MiB;needs separate targeted probe')
    raw=p.read_bytes();text=raw.decode('utf-8-sig');hits=[dict(line=i,text=line[:600]) for i,line in enumerate(text.splitlines(),1) if pattern.search(line)]
    rows.append(dict(path=rel,sha256=hashlib.sha256(raw).hexdigest(),bytes=size,totalMatches=len(hits),matches=hits[:16],truncated=max(0,len(hits)-16)))
d=dict(status='BOUNDED_SOURCE_LEAD_COMPARISON',files=rows,scope='Four selected small native/save engine docs/source files only;no Darkshade TEMP/Wiki,scene docs/content,foreign tool execution or source copied to runtime. Exact negative key search is not proof of no conceptual implementation. OpenMaiddifferentengine revision and Darkshade are leads;native evidence resolves.16line/600char host output bounds,not gameconstants.')
with (OUT/'external-source-comparison-A.json').open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
print(json.dumps(rows))
