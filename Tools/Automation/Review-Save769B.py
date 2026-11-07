"""Join fixed769B evidence and record fixed vtable/import metadata only."""
from pathlib import Path
import json,hashlib,runpy,struct
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/7ee012ac8b474a24b7b49fcc35a3c7ba';p=base/'result.json';d=read(p)
safety=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/ebeb8418e6e945df8bf4344c634a39f6/result.json';s=read(safety)
g=read(OUT/'restoration-graph-R.json')
assert s['status']=='PASS' and s['tests']==20 and s['errors']==s['failures']==0
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['process']['total_owned_processes']==4 and d['acceptance']['repeat_equal'] and d['acceptance']['ghidra_version']=='12.1' and d['protected_input_sha256_after']==g['nativeImageSha256']
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];functions=[]
for f in d['acceptance']['functions']:
    q=base/'exports'/('function-'+f['address']+'.txt');assert sha(q)==f['disassembly_sha256'];text=q.read_text();rows=parse(text);c=coverage(text)
    assert len(rows)==f['instructions'] and not c['fallOff'] and not c['outsideConditionalBranches']
    functions.append(dict(address=f['address'],path=q.relative_to(ROOT).as_posix(),sha256=sha(q),instructions=len(rows),coverage=c,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
assert sum(x['instructions'] for x in functions)==160
g['sourceJobs'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g)
create(OUT/'restoration-graph-S.json',g)
create(OUT/'native-review-B.json',dict(status='PASS_SCOPED_COLLECTION_ONLY',functions=functions,instructions=160,safetyChecks=20,ownedProcessesRetired=4,stats=g['indexStats'],safety=dict(path=safety.relative_to(ROOT).as_posix(),sha256=sha(safety)),scope='Numeric normal CFG/pins only;not nativeCRT/API/heap/exception/alias/caller/gameplayclosure.'))
mod=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));raw=mod['IMAGE'].read_bytes();assert hashlib.sha256(raw).hexdigest()==mod['PIN'];pe=mod['Pe'](raw)
imports=[x for x in pe.imports() if x['iat'] in ('005741d4','005741d8','005740c4')]
assert len(imports)==3
slot=struct.unpack('<I',pe.va_bytes(0x5761ec,4))[0]
assert 0x400000<=slot<0x574000
create(OUT/'fixed-runtime-metadata-C.json',dict(status='PASS_FIXED_NUMERIC_METADATA',imageSha256=mod['PIN'],imports=imports,vmVtable=dict(address='005761ec',slot=0,target=f'{slot:08x}',provenance='413E50constructor413E8Dstoresvtable5761EC;slot0only,notanassumeddestructorcontract.'),scope='ThreefixedIATAPIidentities/oneconstructor-provenvtablecodepointeronly;no arbitrarystringsorassets/nativeexecution/lifetimeacceptance.'))
print(json.dumps(dict(status='PASS_SCOPED_COLLECTION_ONLY',instructions=160,stats=g['indexStats'],imports=imports,vmVtableSlot0=f'{slot:08x}')))
