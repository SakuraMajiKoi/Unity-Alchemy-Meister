"""Review both root batches and fixed API/file-extension metadata, no file mutation."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save758';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts';JOBS=('4ef336233f254d8a88a7ff4200eeb948','f8fda8e12885408a8b16a5150ef2a573')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];facts=[]
for ident in JOBS:
    folder=ATT/ident;d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['protected_input_sha256_after']=='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4'
    for f in d['acceptance']['functions']:
        p=folder/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];rows=parse(p.read_text());assert len(rows)==f['instructions'];c=coverage(p.read_text());assert not c['fallOff'] and not c['outsideConditionalBranches'];facts.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),coverage=c,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
for ident in ('4ebe468fe16744f8b5c15048791bbd03','0fbcc8ccf9784766bdbae7a4f0d0e693'):assert read(ATT/ident/'result.json')['status']=='PASS' and read(ATT/ident/'result.json')['tests']==20
module=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));data=module['IMAGE'].read_bytes();assert hashlib.sha256(data).hexdigest()=='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4';pe=module['Pe'](data);imports={r['iat']:r for r in pe.imports()};assert imports['005740e4']['symbol']=='DeleteFileA' and imports['005740e8']['symbol']=='CopyFileA'
formats=[]
for a in (0x5770a8,0x5770bc):
    raw=pe.va_bytes(a,64).split(b'\0',1)[0];suffix=next((s for s in ('.dat','.sth') if raw.lower().endswith(s.encode('ascii'))),None)
    assert suffix is not None and all(b<128 for b in raw)
    formats.append(dict(address=f'{a:08x}',bytes=len(raw),sha256=hashlib.sha256(raw).hexdigest(),suffix=suffix,scope='Fixed path-format extension only;full literal not output.'))
create(OUT/'native-root-review-A.json',dict(status='PINNED_ROOT_AND_BRANCH_INVENTORY',functions=facts,instructions=sum(f['instructions'] for f in facts),safetyChecks=40,ownedProcessesRetired=8,imports=[imports[k] for k in ('005740e4','005740e8')],formats=formats,findings=dict(slotOperations='1AB428C50 invokesDeleteFileA twice DATthenSTH;firstfailure1/secondfailure2overrides;alwaysattemptsboth.1AC428D30invokesCopyFileA twice withbFailIfExists0,samepairedfailureprecedence. Notatomic;newexplicitW10 required,oldW06/W08retained.',roots='19E428610numberedwriter/19F4287A0data-onlyloader;1A0header/1A1resumeloader;1AEthumbnailcapture/1AFthumbnailread;AE416F10/return418360ordinarycontinuation. Numericcoverageisnotfullopcodeacceptance.',normalAndError='4034E0tail476650errorcallback;47B6B0conditionalimagesurfaceclear/deletingdestructor;48A200positive10SEreload;435B80surfaceinterfaceproducer. Exceptional/virtual/import/owner effectsremainexplicit.'),scope='Staticnativebranch/entryinventory andfixedimport/filenameextensionmetadata only. No originalprocess/API/filecopy/delete/thumbnailpixel/protectedcontent execution. Native/managed/integration/gameplayclosureseparate;757Aunchanged.'))
a=read(OUT/'restoration-graph-A.json');a['roots'] += [dict(address='00428610',role='19E numbered writer',requirements=['U02','W03','W06']),dict(address='004287a0',role='19F data-only numbered load',requirements=['U02','L02','L03']),dict(address='0040d1e0',role='Native save payload writer all modes',requirements=['U01','U02','W03','W06'])]
for root in a['roots']:
    if root['address'] in ('00428c50','00428d30'):root['requirements'].append('W10')
a['sourceJobs'] += [dict(path=(ATT/i/'result.json').relative_to(ROOT).as_posix(),sha256=sha(ATT/i/'result.json')) for i in JOBS]
create(OUT/'graph-input-C.json',a);print(json.dumps(dict(status='ROOT_BATCHES_REVIEWED',functions=len(facts),instructions=sum(f['instructions'] for f in facts),newRequirement='W10',safetyChecks=40)))
