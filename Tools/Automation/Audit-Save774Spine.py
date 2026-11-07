"""Reuse the complete loader spine and resolve one conditional virtual receiver."""
from pathlib import Path
import json,hashlib,runpy,collections,re
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save774';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
g=read(OUT/'before-SaveLoadRestorationGraph.json');assert g['document_version']==14
native=read(ROOT/'Tools/Artifacts/Save747/caller-mode3-inventory-A.json');assert sha(ROOT/native['source']['path'])==native['source']['sha256']
lookup=read(OUT/'LookupA/result.json');assert lookup['checks']==600 and lookup['status'].startswith('PASS')
for pin in lookup['sources']:assert sha(ROOT/pin['path'])==pin['sha256']
vtable=read(OUT/'settings-vtable-A.json');assert vtable['slot4']=='0046fdc0' and vtable['imageSha256']==g['nativeImageSha256']
g['roots'].append(dict(address='0046fdc0',role='Settings getter:constructor57EF00slot4calledby40FAA0at40FAF8/40FB12',requirements=['A16','M13','R02','R04','U02','U03','U04'],provenance='Native413E50@414101/471270@4712ABandfixedPE57EF00+4;normalconstructedtypeonly,notruntimevtableimmutability.'))
g['virtualBindings'].append(dict(table='0057ef00',slotByteOffset=4,target='0046fdc0',evidence=dict(path='Tools/Artifacts/Save774/settings-vtable-A.json',sha256=sha(OUT/'settings-vtable-A.json')),scope='Constructornormaltypebinding;actualruntimevtablemutation/callerallocation/lifetimenotproved.'))
g.setdefault('conditionalNativeContracts',[]).append(dict(functions=['0046fdc0','00423f30','00401000'],callsites=['0040faf8','0040fb12'],requirements=['A16','M13','R02','R04'],contract='Validfound-keynormalpathonly:readonlymap/key/valueaccessandstackwrites;noAPI/allocator/clockcall.',evidence=dict(path='Tools/Artifacts/Save774/LookupA/result.json',sha256=sha(OUT/'LookupA/result.json')),unknown=['effectiveINI/registry/runtimekeyvalues','constructor/latermutations/validmapinvariants','missing-keydialog','full/corruptmaptermination','wholecallerpreservation']))
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g);create('restoration-graph-W.json',g)
nodes={n['address']:n for n in g['nodes']};calls=[]
for call in native['mode3']['calls']:
    c=dict(at=call['at'],operand=call['operand'],scope='Intraproceduralmode3possiblecall;notobserveddynamicexecutionorcalleeacceptance.')
    m=re.fullmatch('0x([0-9a-f]+)',call['operand'])
    if m:
        a=m[1].zfill(8);n=nodes[a];c.update(target=a,kind='direct',nativeListing=n.get('source'),semanticState=n['semanticState'])
    elif call['at'] in ('0040faf8','0040fb12'):
        c.update(kind='conditional-virtual-binding',target='0046fdc0',contract='Found-keyreadonlychainverifiedonlyonvalidconstructedsettingsreceiver;effectivevaluesandmiss/errorpathsremainunproved.')
    else:c.update(kind='import-or-other-boundary',contract='RetainednativeAPI/callcontractmustbereviewedwithABI/alias/lifetime/errorpreconditions.')
    calls.append(c)
create('normal-mode3-spine-A.json',dict(status='SCOPED_CALLSITE_AUDIT_NOT_EXECUTION_OR_COMPLETENESS',source=native['source'],calls=calls,counts=dict(calls=len(calls),kinds=dict(collections.Counter(c['kind'] for c in calls))),scope='Completeprevious607instructionmode3intraproceduralcallinventoryreused;normalsettingsvirtualtargetresolvedwithconditionalreadonlycontract. Allotherbranch/resource/audio/source/clock/alias/error/asyncoutcomesremainindependentgates;zeroselectedresourcetablesdoesnotremoveallvirtualcalls. ColdCRTclosureisnotautomaticallynormalB7prerequisite. No nativeexportcollection/runtime/adoption/fullgraphauditclaim.'))
create('mcp-verification-A.json',dict(server='kamidori-research',catalogSha256='1d3687d9da1ac897a0528d419c7bbee10865d6bf084ffaf386e226f2dbff49cc',imageSha256=g['nativeImageSha256'],functions=20,instructions=2739,verified='research_identity/list_functions20/get_function0040FAA0start20limit28;boundednumericprefixmatchesretainedsourcepin. Getter46FDC0/423F30/401000outsidecatalog;localacceptedexportsreused.',scope='Read-onlypinnedexports,notlive/completecallgraph/backend/hostrefreshpermission.'))
print(json.dumps(dict(status='SCOPED_SPINE_AUDIT',calls=len(calls),kinds=dict(collections.Counter(c['kind'] for c in calls)),lookupChecks=600,stats=g['indexStats'],roots=len(g['roots']))))
