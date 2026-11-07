"""Fixed vtable-derived destructor/upload receivers and direct base constructor."""
from pathlib import Path
import hashlib,json,runpy,struct
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save765';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
job=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/91ed0f7238ff424698b42ca6582d52dd';d=json.loads((job/'result.json').read_text());assert d['status']=='PASS' and d['process']['active_processes_after']==0
pe=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));raw=pe['IMAGE'].read_bytes();assert hashlib.sha256(raw).hexdigest()==pe['PIN'];image=pe['Pe'](raw)
tables=[]
for address in (0x5782b4,0x57e420):
    b=image.va_bytes(address,32);tables.append(dict(address=f'{address:08x}',sha256=hashlib.sha256(b).hexdigest(),targets=[f'{x:08x}' for x in struct.unpack('<8I',b)]))
assert [tables[0]['targets'][i] for i in (0,7)]==['00433640','004321d0'] and [tables[1]['targets'][i] for i in (0,7)]==['0046cc20','0046b470']
create(OUT/'native-vtables-A.json',dict(status='PASS_FIXED_NUMERIC_METADATA',nativeImageSha256=pe['PIN'],tables=tables,imports=[x for x in image.imports() if x['iat']=='0057420c'],scope='Twofixed32bytevtablewindows andWriteFileimportidentity only;not virtualreceiver ABI/type/lifetime/nativeAPIexecution.'))
targets=['004034c0','00433640','0046cc20','004321d0','0046b470'];lookup=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'](targets);assert all(not lookup['addresses'][a] for a in targets)
for f in d['acceptance']['functions']:
    p=job/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];rows=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'](p.read_text());assert all(a not in {r[0] for r in rows} for a in targets)
create(OUT/'accepted-export-admission-B.json',dict(previousGraph=lookup,additionalAcceptedJob=dict(path=(job/'result.json').relative_to(ROOT).as_posix(),sha256=sha(job/'result.json')),scope='51graphacceptedjobs plusfresh765Aacceptedentry/interiorlisting checked;allfive targets missing. No unrelated vtableslots collected.'))
old='0x4334f0L,0x46af00L,0x431c00L';array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save765a.py','NativeSave765A.java','test_save765a.py'):
    s=(HERE/name).read_text().replace('765a','765b').replace('765A','765B')
    if not name.startswith('launcher_'):assert old in s;s=s.replace(old,array)
    s=s.replace('fixed secondary-surface constructors and error receiver','fixed secondary-surface base constructor, vtable destructors and upload receivers')
    with (HERE/name.replace('765a','765b').replace('765A','765B')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save765a.json').read_text());p['operation']='native-save765b';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save765b.py','owned_job.py','NativeSave765B.java')};create(HERE/'profile_save765b.json',p)
create(OUT/'native-operation-review-B.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,provenance='46AF00@46AF29direct4034C0baseconstructor;4334F0/46AF00set5782B4/57E420vtables. FixedPEslot0destructors433640/46CC20and47B700@47BA4Bslot1Cupload4321D0/46B470. NumericmetadatapinnedunderSave765;other slots deliberatelynotcollected.',
    delta='765A fixednames/targetarray/scope only;8192bytes/4096instructions/two30sdecompilehashes/25percentCPU/2GiBjob/1GiBheap/600s/freshproject/pins/processownership/numeric-output/quarantine unchanged.20safetychecks required. No arbitrarytarget/nativeexecution/assetpayload/semanticacceptance.',
    pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save765b.py','NativeSave765B.java','test_save765b.py','profile_save765b.json','owned_job.py')]))
p=HERE/'Save765.md';p.write_text(p.read_text()+'\n765Bfixes4034C0baseconstructor andslot0/slot1Ctargets433640/46CC20/4321D0/46B470fromtwofixedvtables afterfullacceptedentry/interioradmission. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. ReviewBunderSave765. No GameSystemsmetadata edits whilelive.\n',encoding='utf-8')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save765b`** baseconstructor/secondarysurfacevtable receivers under [Save765](Save765.md):4034C0/433640/46CC20/4321D0/46B470fromfixed765Acalls/PEtables. Fullacceptedentry/interioradmission first;reviewed765Anames/array/scope only,alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.\n',1),encoding='utf-8')
print('765B prepared:5fixed baseconstructor/destructor/uploadtargets;20safetychecks required.')
