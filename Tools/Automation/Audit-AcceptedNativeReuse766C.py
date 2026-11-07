"""Read-only completed trusted-attempt inventory, distinct from graph membership."""
from pathlib import Path
import hashlib,json,re,collections
ROOT=Path(__file__).resolve().parents[2];AREA=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts';OUT=ROOT/'Tools/Artifacts/Save766';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
g=json.loads((OUT/'restoration-graph-P.json').read_text());current={j['path'] for j in g['sourceJobs']};missing={n['address'] for n in g['nodes'] if n['state']=='missing-native-export'}
# Node spelling is validated independently below; retain all unpinned entries.
missing|={n['address'] for n in g['nodes'] if n['state'] not in ('pinned-native-entry','pinned-native-interior') and 'source' not in n}
assert all(re.fullmatch('[0-9a-f]{8}',a) for a in missing)
jobs=[];unassessed=[];rejected=collections.Counter();matches={a:[] for a in sorted(missing)};functions=0
for p in sorted(AREA.glob('*/result.json')):
    if p.is_symlink() or p.stat().st_size>1024*1024:
        rejected['unadmitted_metadata_path_or_size']+=1;unassessed.append(dict(path=p.relative_to(ROOT).as_posix(),reason='symlink_or_oversize'));continue
    try:d=json.loads(p.read_text(encoding='utf-8-sig'))
    except (json.JSONDecodeError,UnicodeDecodeError) as error:
        assert p.relative_to(ROOT).as_posix() not in current
        rejected['unparseable_metadata']+=1;unassessed.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),reason=str(error)));continue
    if d.get('status')!='PASS' or not isinstance(d.get('acceptance'),dict):rejected['not_completed_native_acceptance']+=1;continue
    if d.get('process',{}).get('active_processes_after')!=0:rejected['not_proven_retired']+=1;continue
    if d.get('protected_input_sha256_after')!=g['nativeImageSha256']:rejected['other_or_unverified_image']+=1;continue
    a=d['acceptance']
    if a.get('ghidra_version')!='12.1' or not a.get('repeat_equal'):rejected['other_acceptance_profile']+=1;continue
    if not isinstance(a.get('functions'),list):
        rejected['native_acceptance_without_function_array']+=1;unassessed.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),acceptanceKeys=sorted(a)));continue
    admitted=[]
    for f in a['functions']:
        address=f['address'];assert re.fullmatch('[0-9a-f]{8}',address)
        q=p.parent/'exports'/('function-'+address+'.txt')
        if not q.is_file():rejected['missing_listing']+=1;continue
        assert not q.is_symlink() and q.stat().st_size<=1024*1024 and sha(q)==f['disassembly_sha256']
        text=q.read_text().split('\nDECOMPILATION',1)[0];rows=re.findall(r'^([0-9a-f]{8})  ',text,re.M);assert len(rows)==f['instructions']
        pin=dict(sourceJob=p.relative_to(ROOT).as_posix(),entry=address,path=q.relative_to(ROOT).as_posix(),sha256=sha(q),instructions=f['instructions']);admitted.append(pin);functions+=1
        for target in missing.intersection(set(rows)|{address}):matches[target].append(pin)
    jobs.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),alreadyInGraph=p.relative_to(ROOT).as_posix() in current,functions=admitted))
newMatches={a:rows for a,rows in matches.items() if rows and any(r['sourceJob'] not in current for r in rows)}
d=dict(status='SCOPED_COMPLETED_NATIVE_REUSE_INVENTORY',nativeImageSha256=g['nativeImageSha256'],graph=dict(path='Tools/Artifacts/Save766/restoration-graph-P.json',sha256=sha(OUT/'restoration-graph-P.json')),jobs=jobs,requestedMissing=sorted(missing),matches={a:r for a,r in matches.items() if r},newMatches=newMatches,rejected=dict(rejected),unassessedAcceptanceSchemas=unassessed,scope='Completed trustedattempts resultPASS/retired/sameimage/Ghidra12.1/repeateddecompiler/pinnednumericlisting inventory. Graphmembershipisnotacceptancecompleteness;existinglistingcaps/semantic/ABI/alias/profile/effectlimitsremain. No newnativeprocess/liveattemptread/metadatawrite/protectedcontent. ExternalGameSystemslegacyexportsnotinthisAttemptsrootremainunassessed.')
with (OUT/'all-accepted-native-reuse-C.json').open('x',encoding='utf-8') as f:json.dump(d,f,indent=2)
print(json.dumps(dict(status=d['status'],completedNativeJobs=len(jobs),indexedListings=functions,currentGraphJobs=len(current),jobsOutsideGraph=sum(not j['alreadyInGraph'] for j in jobs),requestedMissing=len(missing),matchedMissing=len(d['matches']),newMatchedMissing=len(newMatches),newMatchedAddresses=list(newMatches),rejected=dict(rejected))))
