"""Review successful audio exports and bounded COM fragments without entry guesses."""
from pathlib import Path
import json,hashlib,runpy,collections
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save776';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/337f8c4f77324d898e826b6b986e5cd1';p=base/'result.json';d=read(p);g=read(OUT/'before-SaveLoadRestorationGraph.json');assert g['document_version']==16
assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['process']['total_owned_processes']==4 and d['protected_input_sha256_after']==g['nativeImageSha256'] and d['acceptance']['repeat_equal']
safety=[]
for attempt in ('3a5b90b3cbee445e9d6072f0ca3f3e72','e6bab36a00da41b28f291d74f32528e9'):
    q=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/attempt/'result.json';s=read(q);assert s['status']=='PASS' and s['tests']==21 and s['failures']==s['errors']==0;safety.append(dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q),checks=21))
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];walk=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['walk'];functions=[]
for f in d['acceptance']['functions']:
    q=base/'exports'/('function-'+f['address']+'.txt');assert sha(q)==f['disassembly_sha256'];rows=parse(q.read_text());assert len(rows)==f['instructions'];functions.append(dict(address=f['address'],path=q.relative_to(ROOT).as_posix(),sha256=sha(q),instructions=len(rows),calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
assert sum(f['instructions'] for f in functions)==350
module=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));raw=module['IMAGE'].read_bytes();assert hashlib.sha256(raw).hexdigest()==g['nativeImageSha256'];imports={r['iat']:r for r in module['Pe'](raw).imports()}
windows=[];union=set();export=base/'exports/save776b.json';assert sha(export)==d['export_sha256']
for w in d['acceptance']['windows']:
    assert w['length']==256 and len(w['instructions'])<=128
    start=f"{w['start']:08x}";rows=[(f"{i['address']:08x}",i['op'],i['operands']) for i in w['instructions']];assert rows[0][0]==start and rows[0][1]=='CALL'
    iat='00574414' if start in ('00542152','005421c3') else '00574424';assert rows[0][2]=='dword ptr [0x'+iat+']'
    reached,outside=walk(start,rows);union.update(a for a,_,_ in rows)
    facts=dict(start=start,listed=len(rows),reachable=len(reached),outside=outside,calls=[dict(at=a,operand=v,imported=imports.get(v[-9:-1]) if v.startswith('dword ptr [0x') else None) for a,op,v in rows if op=='CALL' and a in reached],scope='Forwardinstructionfragment,notfunctionentry/fullbody/callerproof;listedoverlapcanincludeunreachablefollowingcode.')
    windows.append(facts)
    g['supportingNativeWindows'].setdefault(start,[]).append(dict(path=export.relative_to(ROOT).as_posix(),sha256=sha(export),sourceJob=p.relative_to(ROOT).as_posix(),start=start,instructions=len(rows),reachable=len(reached),outside=outside,entryMatch=False,scope=facts['scope']))
assert sum(w['listed'] for w in windows)==107 and len(union)==59
for c in g['unresolvedExternalCallCandidates']:
    if c['candidate']['candidateCall'] in [w['start'] for w in windows]:
        c['validation']=dict(path=export.relative_to(ROOT).as_posix(),sha256=sha(export),state='validatedFF15CALL/forwardfragment;functionentry/prefix/callers/apartmentownershipunestablished')
g['sourceJobs'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
g.setdefault('unresolvedDataProducers',[]).append(dict(requirement='A08',revealedBy=['A08','A16','R02'],receiver='VM+A4C2C',fields=['418','41C'],nativeFact='469BE0normalconstructorbodydoesnotwritefadeprogress/step;laterwriters/lifetime/knownness/preservationremainrequired,notzero/defaultinference',evidence=dict(path=functions[1]['path'],sha256=functions[1]['sha256'])))
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g);create('restoration-graph-X.json',g)
create('native-review-A.json',dict(status='PASS_SCOPED_AUDIO_AND_COM_FRAGMENT_COLLECTION',functions=functions,nativeInstructions=350,windows=windows,windowListedRows=107,windowUniqueRows=59,safety=safety,safetyChecks=42,successfulOwnedProcessesRetired=4,failedAOwnedProcessesRetired=4,stats=g['indexStats'],scope='TwofullnumericbodiesplusfourboundedCOMCALLforwardfragments;no newnativeexecution/APIinvocation/semantic/caller/preservation/apartment/alias/B7/runtime/Unity/gameplayclosure. Native469BE0alias428/42C/430anduntouched418/41Cretained. Supportingwindowsneverfunctionentrypromotion.'))
create('fixed-api-identities-A.json',dict(nativeImageSha256=g['nativeImageSha256'],imports=[imports[a] for a in ('00574410','00574414','00574418','00574424','005740b4','005740b0')],scope='PinnedPEAPIidentityonly;noinvocationorcaller/apartment/registry/thread/ownershipcontractclosure.'))
print(json.dumps(dict(status='PASS_SCOPED_NATIVE_COLLECTION',instructions=350,windowRows=107,uniqueWindowRows=59,windowReachable=[w['reachable'] for w in windows],stats=g['indexStats'])))
