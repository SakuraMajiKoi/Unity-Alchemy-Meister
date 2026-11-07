"""Join the completed fixed helper listings; collection is not semantic closure."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
g=read(OUT/'before-SaveLoadRestorationGraph.json');base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/8b431d6264ce4ed0a31fc0f9e2dda846';d=read(base/'result.json');s=read(ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/9e1aec8d73714e4e9c56bb983e1a0500/result.json')
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['process']['total_owned_processes']==4 and d['acceptance']['repeat_equal'] and d['acceptance']['ghidra_version']=='12.1' and d['protected_input_sha256_after']==g['nativeImageSha256']
assert s['status']=='PASS' and s['tests']==20 and not s['errors'] and not s['failures']
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];functions=[]
for f in d['acceptance']['functions']:
    p=base/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];text=p.read_text();rows=parse(text);assert len(rows)==f['instructions'];c=coverage(text);assert not c['fallOff'] and not c['outsideConditionalBranches']
    functions.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),coverage=c,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
assert sum(f['instructions'] for f in functions)==512
g['sourceJobs'].append(dict(path=(base/'result.json').relative_to(ROOT).as_posix(),sha256=sha(base/'result.json')));g['scope']+=' 769fixedstartupshared-exit/errorpath/platformconfiguration4exports512numericinstructions;all20safetychecks/4ownedprocessesretired;semantic/alias/OS/lifecycle closure not inferred.'
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g);create('restoration-graph-R.json',g)
create('native-review-A.json',dict(status='PASS_SCOPED_COLLECTION_ONLY',functions=functions,instructions=512,safetyChecks=20,ownedProcessesRetired=4,stats=g['indexStats'],scope='Pins/repeateddecompilerhashes/normaldirectCFG inventory only;no fullsemantic/import/callback/error/alias/CRT/startuplifecycle or nativegraph closure. Runtime768Aunchanged,shippingload/write/adoptiondisabled.'))
print(json.dumps(dict(status='PASS_SCOPED_COLLECTION_ONLY',instructions=512,stats=g['indexStats'])))
