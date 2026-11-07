"""Resolve interior native targets from retained listings, preserving graph A."""
from pathlib import Path
import collections,hashlib,json,re,runpy,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save758'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
assert sys.argv[1:] in ([],['--batch-c'])
batch=bool(sys.argv[1:]);inputName='graph-input-C.json' if batch else 'restoration-graph-A.json';outputName='restoration-graph-C.json' if batch else 'restoration-graph-B.json'
a=read(OUT/inputName);parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage'];entries=collections.defaultdict(list);contains=collections.defaultdict(list);listings={}
for job in a['sourceJobs']:
    p=ROOT/job['path'];assert sha(p)==job['sha256'];d=read(p)
    for f in d['acceptance']['functions']:
        q=p.parent/'exports'/('function-'+f['address']+'.txt')
        # Same completed-job source/hash admission as A; do not re-admit rejected metadata.
        if not q.is_file() or sha(q)!=f['disassembly_sha256']:continue
        text=q.read_text();rows=parse(text);assert len(rows)==f['instructions'];pin=dict(address=f['address'],path=q.relative_to(ROOT).as_posix(),sha256=sha(q),instructions=len(rows));c=coverage(text);key=pin['path'];listings[key]=(pin,rows,c)
        entries[f['address']].append(key)
        for at,op,v in rows:contains[at].append(key)
imports={}
for e in a['edges']:
    if e['kind']=='import-contract-boundary':imports[e['iat']]=e['imported']
# Full fixed import-name map, not only imports encountered by the earlier graph.
module=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));data=module['IMAGE'].read_bytes();assert hashlib.sha256(data).hexdigest()==a['nativeImageSha256'];pe=module['Pe'](data);imports={e['iat']:e for e in pe.imports()}
queue=collections.deque(r['address'] for r in a['roots']);seen=set();nodes=[];edges=[];frontiers=[];interior=[]
while queue:
    entry=queue.popleft()
    if entry in seen:continue
    seen.add(entry);available=entries.get(entry) or contains.get(entry)
    if not available:
        nodes.append(dict(address=entry,state='missing-native-export',semanticState='unassessed'));frontiers.append(dict(function=entry,kind='missing-native-export'));continue
    def score(key):
        f,rows,c=listings[key];return(not c['fallOff'] and not c['outsideConditionalBranches'],len(rows),key)
    key=max(available,key=score);f,rows,c=listings[key];by={at:(op,v) for at,op,v in rows};following={at:rows[i+1][0] for i,(at,op,v) in enumerate(rows[:-1])};work=[entry];reached=set();outside=[]
    while work:
        at=work.pop()
        if at in reached:continue
        if at not in by:outside.append(at);continue
        reached.add(at);op,v=by[at]
        if op.startswith('RET') or op in ('INT3','UD2'):continue
        if op.startswith('J'):
            m=re.fullmatch('0x([0-9a-f]+)',v)
            if m:
                target=m[1].zfill(8)
                if target in by:work.append(target)
                elif op!='JMP':outside.append(target)
            if op=='JMP':continue
        if at in following:work.append(following[at])
        else:outside.append(at)
    kind='pinned-native-entry' if entry==f['address'] else 'listed-interior-target'
    if kind=='listed-interior-target':interior.append(dict(address=entry,container=f['address'],source=f))
    nodes.append(dict(address=entry,state=kind,semanticState='requires-contract-review',source=f,listed=len(rows),reachable=len(reached),outside=outside))
    if outside:frontiers.append(dict(function=entry,kind='direct-listing-frontier',targets=outside))
    for at in sorted(reached):
        op,v=by[at]
        if op!='CALL' and not(op=='JMP' and(not v.startswith('0x') or v[2:].zfill(8) not in by)):continue
        m=re.fullmatch('0x([0-9a-f]+)',v);iat=re.fullmatch(r'dword ptr \[0x([0-9a-f]+)\]',v)
        if m:
            target=m[1].zfill(8);edges.append(dict(function=entry,at=at,kind='direct-call' if op=='CALL' else 'tail-call',target=target));queue.append(target)
        elif iat and iat[1].zfill(8) in imports:
            target=iat[1].zfill(8);edges.append(dict(function=entry,at=at,kind='import-contract-boundary',iat=target,imported=imports[target]));frontiers.append(dict(function=entry,at=at,kind='import-contract-not-automatically-closed',iat=target))
        else:edges.append(dict(function=entry,at=at,kind='unresolved-indirect',operand=v));frontiers.append(dict(function=entry,at=at,kind='unresolved-indirect',operand=v))
    for at in sorted(reached):
        op,v=by[at]
        if op.startswith('J') and not re.fullmatch('0x[0-9a-f]+',v):frontiers.append(dict(function=entry,at=at,kind='indirect-branch-table-needs-pinned-targets',operand=v))
    if len(seen)>4096 or len(edges)>32768:raise ValueError('Bounded graph exhausted')
b=dict(a);b.update(version=3 if batch else 2,nodes=nodes,edges=edges,frontiers=frontiers,interiorTargets=interior,indexStats=dict(acceptedJobs=len(a['sourceJobs']),indexedExports=len(listings),reachableNodes=len(nodes),pinnedReachableEntries=sum(n['state']!='missing-native-export' for n in nodes),edges=len(edges),frontiers=len(frontiers)),scope=a['scope']+' B/C additionally resolveinstruction-boundaryinteriortargets fromsamepinnedexports andtraversetheir directCFG. They are notnewnativefunction-entryclaims. Unknownindirecttables/exceptions/aliases/contracts remainopen;graphAfalsemissingentry-onlyfrontiersretained andrefined,not semanticclosures.')
create(OUT/outputName,b);create(OUT/('interior-target-review-C.json' if batch else 'interior-target-review-A.json'),dict(status='PINNED_INTERIOR_TARGET_REFINEMENT',interiorTargets=interior,beforeStats=a['indexStats'],afterStats=b['indexStats']))
print(json.dumps(dict(status=b['status'],stats=b['indexStats'],interiorTargets=len(interior),missing=sum(n['state']=='missing-native-export' for n in nodes))))
