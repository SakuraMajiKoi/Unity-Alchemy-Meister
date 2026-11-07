"""Consolidate both native batches and the newly versioned requirement graph."""
from pathlib import Path
import collections,hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save761';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage']
g=read(OUT/'restoration-graph-G.json');before=g;job=ATT/'dc2e51d0bb9d436f8b6a1a78cf6fe95a';d=read(job/'result.json')
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['protected_input_sha256_after']==g['nativeImageSha256']
assert read(ATT/'983280b87d36412caa72550a868303a4'/'result.json')['tests']==20
functions=read(OUT/'native-review-A.json')['functions'][:]
for f in d['acceptance']['functions']:
    p=job/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];rows=parse(p.read_text());assert len(rows)==f['instructions']
    c=coverage(p.read_text());assert not c['fallOff'] and not c['outsideConditionalBranches']
    functions.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),coverage=c,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
assert len(functions)==7 and sum(f['instructions'] for f in functions)==2263
g['sourceJobs'].append(dict(path=(job/'result.json').relative_to(ROOT).as_posix(),sha256=sha(job/'result.json')))
for address,role,requirements in [
    ('00424550','Shared-string lookup and lazy fallback initializer',['M09','R12','U03','U04']),
    ('00573290','Fixed registered shared-string fallback cleanup pointer',['R12','U03','U04']),
    ('0040cbb0','Shared current/backup reader and load-initiated backup refresh',['M09','M10','M12','L02','L07','U02']),
]:
    assert not any(r['address']==address for r in g['roots'])
    g['roots'].append(dict(address=address,role=role,requirements=requirements,provenance='Doc/SaveLoadStartup761.md'))
checklist=read(ROOT/'Doc/SaveLoadChecklist.json');assert checklist['document_version']==72 and len(checklist['requirements'])==124
g.update(version=8,requirements_document_version=72,requirements_document_sha256=sha(ROOT/'Doc/SaveLoadChecklist.json'))
g['requirements']=[dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],revealed_by=r['revealed_by'],blocking_dependencies=r['blocking_dependencies']) for r in checklist['requirements']]
g['callbackRegistrations']=[dict(function='00424550',pointerAt='00424595',target='00573290',registrationCallAt='004245b5',registrationFunction='00557eed',state='fixed-pointer-observed-not-complete-dispatch-proof')]
g['scope']+=' 761Hretains7freshfunctions2263instructions/40safetychecks/all8processesretired;explicit registeredcallback seed andR12/L07requirements. NativeCLR/OS/aliases/exception/virtual/runtime/adoption graph stillnotcomplete.'
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g)
create(OUT/'restoration-graph-H.json',g)
checks=0
def check(ok,why):
    global checks
    checks+=1
    if not ok:raise AssertionError(why)
canonical=lambda x:json.dumps(x,sort_keys=True)
check(set(map(canonical,before['edges']))<=set(map(canonical,g['edges'])),'all previousGedges retained')
nodes={n['address']:n for n in g['nodes']};ids={r['id'] for r in checklist['requirements']}
for n in g['nodes']:
    check(n['semanticState'] in ('unassessed','requires-contract-review'),'no semantic promotion')
    if 'source' in n:check(sha(ROOT/n['source']['path'])==n['source']['sha256'],'selected export pin')
for e in g['edges']:
    check(e['function'] in nodes,'known edge source')
    if 'target' in e:check(e['target'] in nodes,'direct target inventoried')
for r in g['roots']:check(set(r['requirements'])<=ids,'all root requirement IDs retained')
for folder in ('DefaultsB','FallbackA','SharedCallerA'):check(read(OUT/folder/'result.json')['status'].startswith('PASS'),'completed scoped fixture')
create(OUT/'native-review-B.json',dict(status='PASS_SCOPED_CONSOLIDATED_NATIVE_REVIEW',functions=functions,instructions=2263,safetyChecks=40,ownedProcessesRetired=8,
    observations='103integer/15stringconstructorregistrations;sharedlookupglobalfallback+registeredcleanup;sharedDATthenBAKonopen/decodefailure/primarysuccesscopy/RT.DAT-onlycaller. R12/L07new;fullnativecaller/alias/registration/config/source/runtime/transaction semantics remainunfinished.',
    scope='Twofresh fixed staticjobs andretainedsame-imagecaller evidence. No originalprocess/OS/fileAPI/runtimeC#/Unity/adoption/writing/performanceacceptance.'))
create(OUT/'graph-validation-A.json',dict(status='PASS_SCOPED_GRAPH_CONSERVATION',checks=checks,stats=g['indexStats'],roots=len(g['roots']),knownRequirements=len(ids),
    scope='Pins/edgeconservation/explicitR12callbackseed/124requirementIDs only. Dynamicdispatch/callfeasibility/ABI/effects/aliases/exception/async/OS/ownergraphcompleteness remainopen.'))
print(json.dumps(dict(status='PASS_SCOPED_CONSOLIDATED_NATIVE_REVIEW',checks=checks,instructions=2263,roots=len(g['roots']),stats=g['indexStats'])))
