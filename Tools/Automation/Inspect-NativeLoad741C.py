"""New fixed metadata question: cleanup import and renderer branch tables."""
from pathlib import Path
import hashlib,json,runpy,struct
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save741'
module=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'))
data=module['IMAGE'].read_bytes();assert hashlib.sha256(data).hexdigest()==module['PIN']
pe=module['Pe'](data);imports={row['iat']:row for row in pe.imports()}
tables=[]
for table,count,index,length in ((0x434f28,18,0x434f70,241),(0x435064,25,0x4350c8,163)):
    raw=pe.va_bytes(table,count*4);mapping=pe.va_bytes(index,length)
    targets=struct.unpack('<'+'I'*count,raw)
    assert all(0x4348f0<=n<0x434f28 for n in targets) and max(mapping)<count
    tables.append(dict(table=f'{table:08x}',entries=count,targets=[f'{n:08x}' for n in targets],tableSha256=hashlib.sha256(raw).hexdigest(),index=f'{index:08x}',indexBytes=length,indexSha256=hashlib.sha256(mapping).hexdigest(),maximumIndex=max(mapping)))
with (OUT/'native-fixed-pe-C.json').open('x',encoding='utf-8') as f:
    json.dump(dict(status='PASS_FIXED_METADATA_ONLY',imageSha256=module['PIN'],cleanupImport=imports['0057409c'],tables=tables,scope='Cleanup import name and fixed numeric code-pointer table/index bounds only;no arbitrary code/content,original process or memory.'),f,indent=2);f.write('\n')
print(json.dumps(dict(status='PASS',cleanupImport=imports['0057409c'],tables=[dict(entries=x['entries'],maximumIndex=x['maximumIndex']) for x in tables])))
