"""Reuse fixed native contracts and retain all indirect/device/caller frontiers."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save777';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/f52e9bda2e214a2ab8405e3e922cda6f';p=base/'result.json';d=read(p);g=read(OUT/'before-SaveLoadRestorationGraph.json')
safety=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/b993faad83b04f30bda03afbee4a5a24/result.json';s=read(safety)
assert s['status']=='PASS' and s['tests']==20 and s['errors']==s['failures']==0
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['process']['total_owned_processes']==4 and d['acceptance']['repeat_equal'] and d['protected_input_sha256_after']==g['nativeImageSha256']
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];functions=[]
for f in d['acceptance']['functions']:
    q=base/'exports'/('function-'+f['address']+'.txt');assert sha(q)==f['disassembly_sha256'];rows=parse(q.read_text());assert len(rows)==f['instructions'];functions.append(dict(address=f['address'],path=q.relative_to(ROOT).as_posix(),sha256=sha(q),instructions=len(rows),calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
assert sum(x['instructions'] for x in functions)==629
assert not any(r['address']=='00541ee0' for r in g['roots'])
g['roots'].append(dict(address='00541ee0',role='FilterMapper registration helper from validated54217B/5421EECALLfragments;notautomaticnumbered-loadprerequisite',requirements=['R18','U03','U04'],provenance='776validatednumericCALLfragmentsandpinnedIFilterMapperIID/CLSID;777fullbody/virtualmethodsregistrationpurpose. Prefix/callers/actualsystemeffectsremainunknown.'))
g['sourceJobs'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)));g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g)
create('restoration-graph-Y.json',g)
create('native-review-A.json',dict(status='PASS_SCOPED_NORMAL_AUDIO_OWNER_COLLECTION',functions=functions,instructions=629,safetyChecks=20,ownedProcessesRetired=4,stats=g['indexStats'],safety=dict(path=safety.relative_to(ROOT).as_posix(),sha256=sha(safety)),scope='Eightfullnumericbodies/directCFGandcallinventoryonly. FilterMapperhelperinitialUnregisterFilter/conditionalRegisterFilter/pins/types/HRESULTnormalizationclassifiedwithprimarySDKinterfaces,notexecuted/nativecallerreachabilityproof. Audiochild/wrapper/DSbuffer/gain/write/virtual/decoder/FPU/error/lifetimefrontiersretained. No runtimechange/newUnity/gameplay/B7/adoptionorcompletegraphaudit.'))
print(json.dumps(dict(status='PASS_SCOPED_NATIVE_COLLECTION',instructions=629,stats=g['indexStats'],roots=len(g['roots']))))
