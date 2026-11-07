"""Join six reviewed numeric exports; preserve graph and requirement frontiers."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save763';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
g=read(OUT/'before-SaveLoadRestorationGraph.json');parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];facts=[]
for ident,safety,count in [('431502b3d6a147f58541ef5ed6cee07c','4c06e3395d3344c5b67d87fa66d7f0bb',20),('2e193ec4cf8e4960be3812d4e99ebcae','3fdda0791042423f864a464407318ea5',21)]:
    p=ATT/ident/'result.json';d=read(p);assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['protected_input_sha256_after']==g['nativeImageSha256']
    s=read(ATT/safety/'result.json');assert s['status']=='PASS' and s['tests']==count
    g['sourceJobs'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    for f in d['acceptance']['functions']:
        q=p.parent/'exports'/('function-'+f['address']+'.txt');assert sha(q)==f['disassembly_sha256'];rows=parse(q.read_text());assert len(rows)==f['instructions']
        facts.append(dict(address=f['address'],path=q.relative_to(ROOT).as_posix(),sha256=sha(q),instructions=len(rows),coverage=coverage(q.read_text()),calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
g.update(version=9,session='20261027-763');g['scope']+=' 763sixresourcecalleeexports;630000patchedfragment isnotfunction-entryproof,44EC27continuation remains explicit. Bothserializedresource tables pinned;no fullnativeeffect/renderer/adoption acceptance.'
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g)
assert {r['address'] for r in g['roots']}=={r['address'] for r in read(OUT/'before-SaveLoadRestorationGraph.json')['roots']}
create('restoration-graph-I.json',g)
meta=read(OUT/'MetadataA/Corpus/result.json');loops=read(OUT/'LoopB/result.json')
assert meta['checks']==727 and meta['slots']==331 and loops['checks']==21882 and loops['cases']==215
slot5=next(f for f in meta['facts'] if f['path']=='Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE05.DAT');assert not slot5['primary'] and not slot5['secondary']
create('native-resource-review-A.json',dict(status='PASS_SCOPED_RESOURCE_TABLE_AND_CALLEE_AUDIT',functions=facts,instructions=sum(f['instructions'] for f in facts),freshNativeSafetyChecks=41,preCorrectionDraftSafetyChecks=20,ownedProcessesRetired=8,
    writer='Pinned758B40D1E0@40DAA1..40DACD copies100*12 and1000*20byte tables to8E144/8E5F4. Payloadbase8E110 gives34/4E4/5304exactboundaries.',
    loader='Pinned40FAA0@410B08..410D76selectsflag==1/signedID>=0. Primary40A790(index,id,file,length);secondary47E4F0(id,file,index,parameter,0). Bothrelease stream onnormal success;failedreceiverreleasesbeforeerrorname/callback,whichremainseparatefrontier.',
    sources='44E650 enters per-streamcriticalsection,setsactiveflag,seeksretainedoffset,returnsrawhandle.44E710 capturescurrentoffset/clearsactiveflag/leavessection.44ED50invokes44E710ifactive,closeshandle/resetsrecord. OSreturn/error/lock semantics remainunexecuted.44DB20marks catalogusage andpossibly478590-derivedprogress;notjustfileI/O.',
    secondary='47E4F0calls47B700;successstoresID(or-1whenlastargnonzero),parameterandzeroat+728;failurestores-1.47B700retiresoldslot,allocatesimagehelper,branchesBMP/format1/2,compresseddecode/animation and surface-constructor/virtualupload paths. Existing40A790/437CF0/435E90/435B80/403680evidence reused;nonew full effectclosure.',
    patch='44EAB0localpath jumps630000,whichcopiesboundedfilenamebytes into processglobal630106..6302FF andtries630100path beforeoriginalpath. Numericcodeonly;no pathstringdecoded. Thisisactualpinnedtranslatedimage behavior,notgenericengineassumption.44EC27returncontinuation notincluded,explicitfrontier. Nativepatchglobal scratch mutations requirealias/failure review underexistingR04/X10/U03/U04.',
    corpus=dict(slots=331,uniquePrefixes=loops['uniqueCorpusPrefixes'],primarySelectedSlots=sum(bool(f['primary']) for f in meta['facts']),secondarySelectedSlots=sum(bool(f['secondary']) for f in meta['facts']),secondarySelectedEntries=sum(len(f['secondary']) for f in meta['facts']),slot5Primary=0,slot5Secondary=0),
    scope='727managedmetadata+21882independentnumericloopchecks;215cases(183uniquecorpus/30synthetic/2failedreceiverboundaries). All331prefixespinned;duplicateprefixesreuseexecutions. Noneofopen/handle/load/releasehooksisnativecalleeexecution. No resourcepayloadresolution,protectedtext/CG/voice/SC5300access,renderer or gameplayacceptance. No runtimeC#changes/Unitybuild;762Bremainsverifiedinternal,user709Cunchanged. Knownrequirements124/39DONE/85unfinished unchanged;dependencydetails refineX04/X10/R02/R04/U01-U06,notnewcompletionrows.'))
print(json.dumps(dict(status='PASS_SCOPED_RESOURCE_TABLE_AND_CALLEE_AUDIT',instructions=sum(f['instructions'] for f in facts),graph=g['indexStats'],nodes=len(g['nodes']),edges=len(g['edges']),frontiers=len(g['frontiers']))))
