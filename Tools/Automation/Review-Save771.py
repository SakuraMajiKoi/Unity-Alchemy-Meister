"""Join fixed retirement/CRT evidence and classify API contract sites by identity."""
from pathlib import Path
import json,hashlib,runpy,re,collections
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save771';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/c6cf2eb9f7454823b16f110cd232607a';p=base/'result.json';d=read(p)
safety=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/a03981efc57b4c059017e0f60b461902/result.json';s=read(safety);g=read(OUT/'before-SaveLoadRestorationGraph.json')
assert s['status']=='PASS' and s['tests']==20 and s['errors']==s['failures']==0
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['process']['total_owned_processes']==4 and d['acceptance']['repeat_equal'] and d['acceptance']['ghidra_version']=='12.1' and d['protected_input_sha256_after']==g['nativeImageSha256']
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];functions=[]
for f in d['acceptance']['functions']:
    q=base/'exports'/('function-'+f['address']+'.txt');assert sha(q)==f['disassembly_sha256'];text=q.read_text();rows=parse(text);c=coverage(text)
    assert len(rows)==f['instructions'] and not c['fallOff'] and not c['outsideConditionalBranches']
    functions.append(dict(address=f['address'],path=q.relative_to(ROOT).as_posix(),sha256=sha(q),instructions=len(rows),coverage=c,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
assert sum(x['instructions'] for x in functions)==415
g['sourceJobs'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)));g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g)
create(OUT/'restoration-graph-U.json',g)
create(OUT/'native-review-A.json',dict(status='PASS_SCOPED_COLLECTION_ONLY',functions=functions,instructions=415,safetyChecks=20,ownedProcessesRetired=4,stats=g['indexStats'],safety=dict(path=safety.relative_to(ROOT).as_posix(),sha256=sha(safety)),scope='Numeric normal CFG/pins and API identities only;fullCRT/heap/lock/VMmember/virtual/unwind/alias/caller/gameplayclosureunestablished. Runtime770Bsource/player768Aunchanged.'))
module=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));raw=module['IMAGE'].read_bytes();assert hashlib.sha256(raw).hexdigest()==module['PIN'];imports={x['iat']:x for x in module['Pe'](raw).imports()}
sites=collections.defaultdict(list)
for edge in g['edges']:
    if edge['kind']=='import-contract-boundary':
        assert edge['iat'] in imports and edge['imported']==imports[edge['iat']]
        sites[edge['iat']].append(dict(function=edge['function'],at=edge['at']))
api=[dict(imported=imports[iat],sites=xs,siteCount=len(xs),contractState='unassessedhere;existingindependentcontractproofmaybereusedwithpins/scope') for iat,xs in sorted(sites.items())]
create(OUT/'api-contract-sites-A.json',dict(status='SCOPED_API_IDENTITY_AND_CALLSITE_INVENTORY',graph=dict(path='Tools/Artifacts/Save771/restoration-graph-U.json',sha256=sha(OUT/'restoration-graph-U.json')),nativeImageSha256=module['PIN'],distinctImportedTargets=len(api),sites=sum(x['siteCount'] for x in api),imports=api,scope='PE-importnamesandnumericcallsitesonly;notAPIeffect/ABI/exception/heap/lifetimeprooforautomaticcontractclosure. No importedfunction/originalprocess/contentexecution.'))
fixed=[imports[a] for a in ('0057407c','0057418c','005741b8','00574424','00574094')]
create(OUT/'fixed-api-identities-A.json',dict(status='PASS_FIXED_API_METADATA',imports=fixed,nativeImageSha256=module['PIN'],scope='ExactfixednewcallinstructionIATidentitiesonly;namesarenotinvocation/contractacceptance.'))
print(json.dumps(dict(status='PASS_SCOPED_COLLECTION_ONLY',instructions=415,stats=g['indexStats'],distinctImportedTargets=len(api),importSites=sum(x['siteCount'] for x in api),fixed=fixed)))
