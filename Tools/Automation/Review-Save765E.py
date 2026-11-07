"""Admit Data lifecycle evidence and retain its clock/mapping dependency roots."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save765';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
g=json.loads((OUT/'restoration-graph-L.json').read_text());base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/6e7c7b85d3fa47709fba471b426e1902';d=json.loads((base/'result.json').read_text());s=json.loads((base.parent/'a19e8e52a00a4b2583efddd92dac410c/result.json').read_text())
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['protected_input_sha256_after']==g['nativeImageSha256'] and s['status']=='PASS' and s['tests']==20
g['sourceJobs'].append(dict(path=(base/'result.json').relative_to(ROOT).as_posix(),sha256=sha(base/'result.json')))
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];functions=[]
for f in d['acceptance']['functions']:
    p=base/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256'];rows=parse(p.read_text());assert len(rows)==f['instructions'];c=coverage(p.read_text());assert not c['fallOff'] and not c['outsideConditionalBranches']
    functions.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),coverage=c,calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
for address,role in [('00431800','Data constructor'),('004304c0','Data normal reset'),('00431690','Data destructor')]:
    if not any(r['address']==address for r in g['roots']):g['roots'].append(dict(address=address,role='765 '+role,requirements=['R08','M09','M12','R04'],provenance='NativeLoadReceivers765.md;accepted413E50constructor and Darkshade bounded lifecycle hypotheses checked against native export'))
g['scope']+=' 765EData constructor/reset/destructor andnumberedwriter/clock plusnesteddeviceargumentadjuster446instructions. R08producerheader118->410/complete410->40C/freshtick408/writerelapsedexpressionpinned;canonicalrecording/lifecycle/replaystillunverified.'
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g);create('restoration-graph-M.json',g)
create('native-review-E.json',dict(status='PASS_SCOPED_DATA_LIFECYCLE',functions=functions,instructions=sum(f['instructions'] for f in functions),safetyChecks=20,ownedProcessesRetired=4,
    data='431800base4034C0;vtable578204;integer414constructor413C70/string464constructor431730;then4304C0. Reset zeros40C/410,observesfreshDWORDtickfloor/1000at408,zeros4B4/4B8;maps untouched byreset body.431690destroysstring464via431590/integer414via40E270thenbase4034D0. Externalmapallocator/unwind/lifetimecontracts remainopen.',
    clock='4309C0bothsuccessfulbranchesstageheader118intoData410;431090commits410to40Cbeforefreshquantizedtick408.430500writeremitsuncheckeduint(now/1000+40C-408)inheader118. NativeDWORDquantization-wrapbehavior differs from assumingunboundedStopwatchelapsed.814checks/90casesverifyreset/completionnormalinstructions+opaque preservation+ordering+headerprovenance,notlivecanonicalclock/journal/persistence/integration.',
    nestedSurface='490DD7reorderssevenargumentsandconstant3/0before490A22;actualdevicecapability/format/adjustedoutput/returncontract remainsopen.',scope='Five pinned numeric exports446instructions only;no realnativeCPU/OS/GPU/gameplay/adoption proof. All requirements remainat unchangedacceptance targets.'))
create('native-data-vtable-B.json',dict(status='FIXED_CONFIRMED_SINGLE_DESTRUCTOR_SLOT',address='00578204',slot0='00431700',previousArtifact='Tools/Artifacts/Save765/native-data-vtable-A.json',correction='Aread20bytes,butonlyfirstDWORDisconfirmedvtableentryfromconstructor;fouradjacentDWORDsareuninterpretednumericmetadata,notconfirmedcodepointersorvirtualslots. No use of thosefourforgraphbindings/exporttargets/ABIclaims.',scope='Only confirmedslot0pointer;destructorwrapper notyetexported.'))
print(json.dumps(dict(status='PASS_SCOPED_DATA_LIFECYCLE',instructions=sum(f['instructions'] for f in functions),roots=len(g['roots']),stats=g['indexStats'])))
