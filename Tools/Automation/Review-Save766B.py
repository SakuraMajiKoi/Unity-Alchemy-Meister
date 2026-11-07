"""Admit reporter lifecycle exports and explicit fixed single-slot/Data globals roots."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save766';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
g=json.loads((OUT/'restoration-graph-N.json').read_text());base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/d918a142ff6c4fc995a8bee8d87c60a2';d=json.loads((base/'result.json').read_text());s=json.loads((base.parent/'0af0d58867904491b2339f93fb29acb6/result.json').read_text())
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['protected_input_sha256_after']==g['nativeImageSha256'] and s['status']=='PASS' and s['tests']==20
g['sourceJobs'].append(dict(path=(base/'result.json').relative_to(ROOT).as_posix(),sha256=sha(base/'result.json')))
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];functions=[]
for f in d['acceptance']['functions']:
    p=base/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];rows=parse(p.read_text());assert len(rows)==f['instructions'];c=coverage(p.read_text());assert not c['fallOff'] and not c['outsideConditionalBranches']
    functions.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),coverage=c,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
for address,role,requirements in [('00431700','Data deleting destructor',['R08','M09','R04']),('005731e0','global reporter initializer',['R14','R04']),('00573280','global reporter atexit wrapper',['R14','R04']),('00431b90','global reporter logging enable receiver',['R14','R04'])]:
    if not any(r['address']==address for r in g['roots']):g['roots'].append(dict(address=address,role='766 '+role,requirements=requirements,provenance='766accepted native bodies/fixed confirmed578204slot0/rawfixedglobal5C7BC0numericreferences;fullCRT/caller/lifecycleadmissionnotproved'))
v=ROOT/'Tools/Artifacts/Save765/native-data-vtable-B.json';g['virtualBindings'].append(dict(table='00578204',slotByteOffset=0,target='00431700',evidence=dict(path=v.relative_to(ROOT).as_posix(),sha256=sha(v)),scope='Onlyconfirmedfirstslot;adjacentfourwordsnotbindings.'))
g['scope']+=' 766Breporterconstructor/log-enable/staticinit/atexitwrappers70instructions;431B60base/476600destructor/CRTregistration/path/OSerrorsremainopen.'
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g);create('restoration-graph-O.json',g)
create('native-review-B.json',dict(status='PASS_SCOPED_REPORTER_LIFECYCLE_PREFIX',functions=functions,instructions=sum(f['instructions'] for f in functions),safetyChecks=20,ownedProcessesRetired=4,
    reporter='5731E0calls4765A0atglobal5C7BC0thenregisters573280via557EED;573280tails476600atsameglobal.4765A0calls431B60,sets57F76Cvtable/420zero;otherfieldinitnotinthisbody.431B90ifarg0nonzerocalls40BBA0togetlogpathandCreateFileA(GENERIC_WRITE,shareREAD,CREATE_ALWAYS,normalflags),storesreturnedhandleat+4withoutclosingprevioushandleinthisbody. Zeroargdoesnotclose/disableexistinghandle. R14unclosed:base/destructor/callback410origin/flag420setters/CRTinitandactualOSpath/retirement/errorisolation.',
    clockProbe='ClockAfailedreflectionambiguousRequireConsumedoverload;correctedfocusedadapterClockBpassed74checks/12casesagainstsamefrozen764DLL. ClockBpost-testROOT[path]reporterfailed;fullrawlogs/read-onlypinsrevalidatedbyseparateexecution-report-repairwithoutrebuilding/retesting. Bothfailuresretained. RawNativeSamplevaluealreadyserialized/replayed;Data-specificnativeprovenance/purpose/lifecyclebindingstillunverified.',scope='Numericandmanagedexistingdependency scopedproofs,not reporterOSexecution/fullcallgraph or canonicalData/loadacceptance.'))
find=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'];create('accepted-export-admission-D.json',find(['00431b60','00476600','0049079a','0049083c'],OUT/'restoration-graph-O.json'))
print(json.dumps(dict(status='PASS_SCOPED_REPORTER_LIFECYCLE_PREFIX',instructions=sum(f['instructions'] for f in functions),roots=len(g['roots']),stats=g['indexStats'])))
