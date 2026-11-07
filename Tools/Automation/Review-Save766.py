"""Retain Data lifecycle frontiers and the newly exposed raw-clock dependency."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save766';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
g=json.loads((OUT/'before-SaveLoadRestorationGraph.json').read_text());base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/de462d43f8d543c4beb9e7e225bf25f7';d=json.loads((base/'result.json').read_text());s=json.loads((base.parent/'2786d95bda0d4c0c9e6cf245e3ae22f2/result.json').read_text())
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['protected_input_sha256_after']==g['nativeImageSha256'] and s['status']=='PASS' and s['tests']==20
g['sourceJobs'].append(dict(path=(base/'result.json').relative_to(ROOT).as_posix(),sha256=sha(base/'result.json')))
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];functions=[]
for f in d['acceptance']['functions']:
    p=base/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];rows=parse(p.read_text());assert len(rows)==f['instructions'];c=coverage(p.read_text());assert not c['fallOff'] and not c['outsideConditionalBranches']
    functions.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),coverage=c,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
assert sum(f['instructions'] for f in functions)==693
g.update(version=11,session='20261027-766');g['scope']+=' 766eightData/surfacehelperexports693instructions;rawclockepochR15new. Numericfrontiersremainunclosed.'
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g);create('restoration-graph-N.json',g)
sources=[]
for name in ('ISys4RecordedHostClock.cs','WorkspaceHostClockJournal.cs','Sys4CanonicalDevelopmentTiming.cs','Sys4NativeTimingHost.cs','Sys4TimerState.cs','Sys4CanonicalBootstrapClient.cs'):
    source=ROOT/'Ported Game/Assets/Scripts'/name;dest=OUT/'Before/Ported Game/Assets/Scripts'/name;dest.parent.mkdir(parents=True,exist_ok=True);assert not dest.exists();shutil.copyfile(source,dest);sources.append(dict(path=dest.relative_to(ROOT).as_posix(),sha256=sha(dest)))
create('native-review-A.json',dict(status='PASS_SCOPED_DATA_MAP_SURFACE_INVENTORY',functions=functions,instructions=693,safetyChecks=20,ownedProcessesRetired=4,
    data='431730/413C70mapconstructors eachinitialize256entrycapacity,threshold75/192,doublevectors/currentandpreviousreferences;string/intvectorallocatorsdiffer. Initializerhelperbodies413B80/40AEB0anddestructoriteration/virtualfree stillunclosed.431700deletingwrapper usesflagbit0;431590/40E270mapretirementand431D30/409AE0vectorallocation/copyrecovered. Allocation/exception/error/reentrancy/aliaspreconditionsremainexplicit.',
    sourceClock='WorkspaceHostClockJournal.Clock.Observe returns virtualTime after rebasing,notrawrecordedDWORD. DevelopmentTiming.Sample uses synthetic/rebasedstamp evenafterlivehandoff,and StopRecordingForDevelopmentLive drops replayability. NativeTimingHost.Sample calls actualtimeGetTime. Datafloor(rawtick/1000)depends on fractional epoch,so neither virtualObserve nor developmentrawstamp can silently stand in for nativeData clock. New distinctprovider/journal/provenance requirementR15revealedbyR08/R02.',sources=sources,scope='Numeric export/CFG and explicitsourceownershipaudit only;notnativeCPU/OS/device/runtimeintegration/fullgraphclosure. Runtime764A/user709Cunchanged.'))
create('new-dependency-R15.json',dict(id='R15',revealedBy=['R08','R02'],target='integration',contract='Provide a separately identified, recorded native DWORD timeGetTime observation for Data initialization/completion/save, preserving raw uptime epoch and fractional-second/wrap behavior through journal replay/persistence. Distinguish normalized virtual observations and synthetic/rebased development clocks; refuse unavailable/unrecorded raw provenance. Do not infer absolute native tick from virtual time, seed sample or elapsed timestamp.',counterexample=dict(rawOrigin=1999,virtualOrigin=0,nextRawTick=2000,nativeSeconds=2,normalizedVirtualSeconds=0),scope='Counterexample shows rebasing is not safe for unsigned floor(tick/1000);not a currentnative-gameplayfailureorpermissiontoinventmissingclockvalues.'))
find=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'];create('accepted-export-admission-B.json',find(['00413b80','0040aeb0'],OUT/'restoration-graph-N.json'))
print(json.dumps(dict(status='PASS_SCOPED_DATA_MAP_SURFACE_INVENTORY',instructions=693,stats=g['indexStats'],newDependency='R15')))
