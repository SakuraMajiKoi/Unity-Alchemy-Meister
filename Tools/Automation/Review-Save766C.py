"""Join reporter base/destructor and device-format helper frontiers."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save766';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
g=json.loads((OUT/'restoration-graph-O.json').read_text());base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/4461c793c72c490486a33458eab28938';d=json.loads((base/'result.json').read_text());s=json.loads((base.parent/'edea25ddf7034ff7aceee310c07b7456/result.json').read_text())
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['protected_input_sha256_after']==g['nativeImageSha256'] and s['status']=='PASS' and s['tests']==20
g['sourceJobs'].append(dict(path=(base/'result.json').relative_to(ROOT).as_posix(),sha256=sha(base/'result.json')))
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];functions=[]
for f in d['acceptance']['functions']:
    p=base/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];rows=parse(p.read_text());assert len(rows)==f['instructions'];c=coverage(p.read_text());assert not c['fallOff'] and not c['outsideConditionalBranches']
    functions.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),coverage=c,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
assert sum(f['instructions'] for f in functions)==142
g['scope']+=' 766Creporterbaseconstructor/destructorandtwoformathelpers142instructions;staticglobalinitializerandcallbackdefaultnormalpathnarrowed,butflag/callbackwriters/CRT/path/OS/errorisolationstillunclosed.'
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g);create('restoration-graph-P.json',g)
create('native-review-C.json',dict(status='PASS_SCOPED_REPORTER_BASE_FORMAT_HELPERS',functions=functions,instructions=142,safetyChecks=20,ownedProcessesRetired=4,
    reporter='431B60sets57824Cvtable/handleFFFFFFFFandreturnsreceiver;476600setsderived57F76Cvtableandcalls431B70basecleanup. Constructordoesnotinitializecallback410;flag420zeroauthenticallyguardsitsuse. GlobalCRTloader/callbackregistration/otherwritersandbasecleanupremainunverified.',
    format='49079Ascans36bytenumericformatrecords583458..global5B5AACend,default583430.49083Cbracketsselectionwith49616E(1)/(0),queriesvirtualdeviceinterfaces/caps/formatchecks,comparescandidateformatrankingvia4907C5,conditionallyreleasesqueriedinterface. Actualformat-tableidentity/device/globalguard/alias/error/returnsemanticsstillopen;no protectedpixelsorAPIexecution.',
    reporterFixture='ReporterAfailedexpected-byteoracleomittedfieldoffsetincomprehension;retained/registered. CorrectedfreshReporterB202checks/18cases/96instructions pass:fullbase-object-to-globalreporter normalchain,defaultinvalidhandle/flag0no message dereference,callback/log/flagordering/ABI andboundedwritesunderexplicitsynthetichooks. No realcallback/OS/throw/reentry/CRT/lifetime/fullR14closure.',scope='Four bounded numeric exports and scoped synthetic chain proof only;no canonicalruntime/load/gameplay acceptance.'))
find=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'];create('accepted-export-admission-E.json',find(['00431b70','004907c5','0049616e'],OUT/'restoration-graph-P.json'))
print(json.dumps(dict(status='PASS_SCOPED_REPORTER_BASE_FORMAT_HELPERS',instructions=142,stats=g['indexStats'])))
