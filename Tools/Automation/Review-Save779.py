"""Review fixed numeric audio bodies; retain indirect table/ownership gaps."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save779';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/6c9a50bc2f7c44159ad5d2c6d9dc9c47';p=base/'result.json';d=read(p);g=read(OUT/'before-SaveLoadRestorationGraph.json')
safety=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/75870928a0b44270ac2e2b895718cc73/result.json';s=read(safety)
assert s['status']=='PASS' and s['tests']==20 and s['errors']==s['failures']==0
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['process']['total_owned_processes']==4 and d['acceptance']['repeat_equal'] and d['protected_input_sha256_after']==g['nativeImageSha256']
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];functions=[]
for f in d['acceptance']['functions']:
    q=base/'exports'/('function-'+f['address']+'.txt');assert sha(q)==f['disassembly_sha256'];rows=parse(q.read_text());assert len(rows)==f['instructions'];functions.append(dict(address=f['address'],path=q.relative_to(ROOT).as_posix(),sha256=sha(q),instructions=len(rows),coverage=coverage(q.read_text()),calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
assert sum(x['instructions'] for x in functions)==306
formatter=next(x for x in functions if x['address']=='0048c120');assert any(op=='JMP' and '0x48c380' in v for _,op,v in parse((ROOT/formatter['path']).read_text()))
g['sourceJobs'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)));g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g)
g.setdefault('unresolvedGlobalScratch',[]).append(dict(address='005c9ac0',producer='0048c120',requirements=['R19','R14','A17','R04','U04'],effect='SelectedHRESULTpathswriteopaquediagnosticbytesintoasharedprocessglobalbufferandreturnitsaddress;fallbackformatimportandindirectjumptableunclosed.',limits='Not the5C7BC0reporter. Mustestablishcallerconsumers/aliases/reentry/thread/lifetime/privatefailureisolation;notautomaticallysuccessfulB7prerequisite. No textbytes/APIexecuted.'))
create('restoration-graph-Z.json',g)
create('native-review-A.json',dict(status='PASS_SCOPED_AUDIO_RECEIVER_REVIEW779',functions=functions,instructions=306,safetyChecks=20,ownedProcessesRetired=4,stats=g['indexStats'],safety=dict(path=safety.relative_to(ROOT).as_posix(),sha256=sha(safety)),scope='Sevenboundednativebodies;48C120hasunresolvedindirecttable/nofullcasecoverageclaim. Constructor/release/gain/diagnosticwritefactsreviewed,notvirtual/API/decoder/heap/thread/failureclosure. NewR19scratchownerdiscoveryretained;no runtimechange/newUnity/B7/adoption/fullrestorationgraphcompletion.'))
print(json.dumps(dict(status='PASS_SCOPED_REVIEW779',instructions=306,stats=g['indexStats'])))
