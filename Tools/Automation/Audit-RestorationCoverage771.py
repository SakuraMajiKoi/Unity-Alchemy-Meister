"""Audit known root/requirement joins and rank missing numeric evidence; no promotion."""
from pathlib import Path
import json,hashlib,collections
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save771';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
g=json.loads((ROOT/'Doc/SaveLoadRestorationGraph.json').read_text());d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text())
assert g['document_version']==12 and d['document_version']==85 and sha(ROOT/'Doc/SaveLoadChecklist.json')==g['requirements_document_sha256']
nodes={n['address']:n for n in g['nodes']};requirements={r['id']:r for r in d['requirements']};adj=collections.defaultdict(set);incoming=collections.Counter()
for e in g['edges']:
    if e['kind'] in ('direct-call','tail-call'):adj[e['function']].add(e['target']);incoming[e['target']]+=1
directTags=collections.defaultdict(list);reached=collections.defaultdict(set);taggedBy=collections.defaultdict(set)
for root in g['roots']:
    assert root['address'] in nodes and set(root['requirements'])<=set(requirements)
    for req in root['requirements']:directTags[req].append(root['address'])
    work=[root['address']];seen=set()
    while work:
        at=work.pop()
        if at in seen:continue
        seen.add(at);reached[at].add(root['address']);taggedBy[at].update(root['requirements']);work.extend(adj[at]-seen)
rows=[]
for r in d['requirements']:
    roots=sorted(set(directTags[r['id']]))
    rows.append(dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],directTaggedRoots=roots,
        explicitRequirementDependencies=r['blocking_dependencies'],
        scope='Direct native root tags only;absence is a coverage question,not proof every requirement needs its own native entry. Tags/reachability are not semantic acceptance.'))
groups=[]
for group in dict.fromkeys(r['group'] for r in d['requirements']):
    rs=[r for r in rows if r['group']==group]
    groups.append(dict(group=group,known=len(rs),done=sum(r['state']=='done' for r in rs),outstanding=sum(r['state']!='done' for r in rs),directNativeTagged=sum(bool(r['directTaggedRoots']) for r in rs),untagged=[r['id'] for r in rs if not r['directTaggedRoots']]))
missing=[]
for at,n in nodes.items():
    if 'source' not in n:
        missing.append(dict(address=at,state=n['state'],directIncomingCalls=incoming[at],knownRootsReached=len(reached[at]),
            taggedRequirementSpan=len(taggedBy[at]),taggedRequirements=sorted(taggedBy[at]),
            note='Ranking aid only;direct-call reachability omits indirect/import/alias/error/async dependencies and does not prove this callee executes on current guarded route.'))
missing.sort(key=lambda n:(-n['taggedRequirementSpan'],-n['knownRootsReached'],-n['directIncomingCalls'],n['address']))
result=dict(status='SCOPED_COVERAGE_AUDIT_NOT_EXHAUSTIVE',checklistVersion=85,graphDocumentVersion=12,
    sources=[dict(path=p,sha256=sha(ROOT/p)) for p in ('Doc/SaveLoadChecklist.json','Doc/SaveLoadRestorationGraph.json')],
    groups=groups,requirements=rows,missingNativeListings=missing,frontierKinds=dict(collections.Counter(f['kind'] for f in g['frontiers'])),
    summary=dict(knownRequirements=len(rows),outstanding=sum(r['state']!='done' for r in rows),directNativeTaggedRequirements=sum(bool(r['directTaggedRoots']) for r in rows),
        untaggedRequirements=sum(not r['directTaggedRoots'] for r in rows),observedNativeRoots=len(g['roots']),observedNativeEntries=len(nodes),entriesWithoutListing=len(missing),frontierRecords=len(g['frontiers'])),
    completenessUnknown=['Whether all native startup/shared/read-text/configuration/slot/callback/source/audio/input/graphics/runtime/writer/adoption roots have been found.',
        'Native root tags vs managed/UI/policy requirements;unmapped tags require review,not automatic new exports.',
        'Indirect/vtable/import callbacks,aliases,partial mutations,error/unwind,asynchronous andretirement effects.',
        'Full canonical owner and independent outcome/adoption/gameplay/producer-persistence dependency joins.',
        'Known requirement count is not a denominator for the undiscovered restoration graph.'],
    scope='Read-only85/12snapshot classification/conservation/reachability only;no native collection/process or report/checklist mutation,no new requirements automatically inferred,no semantic/runtime completeness promotion. Current771fixedbatchalreadyadmitted by pinned769directcalls,not by ranking alone.')
with (OUT/'coverage-audit-A.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2);f.write('\n')
lines=['# Restoration coverage audit771','',result['scope'],'','| Checklist group | Known | Scoped DONE | Outstanding | Direct native root tagged | Untagged IDs |','|---|---:|---:|---:|---:|---|']
for x in groups:lines.append('|'+x['group']+'|'+str(x['known'])+'|'+str(x['done'])+'|'+str(x['outstanding'])+'|'+str(x['directNativeTagged'])+'|'+', '.join(x['untagged'])+'|')
lines+=['','Direct tags and missing-listing ranks are coverage questions, not accepted semantics or proof a native entry is required for each UI/control row.','', 'Completeness remains unestablished:']+['- '+x for x in result['completenessUnknown']]
with (OUT/'coverage-audit-A.md').open('x',encoding='utf-8') as f:f.write('\n'.join(lines)+'\n')
print(json.dumps(dict(status=result['status'],summary=result['summary'],frontierKinds=result['frontierKinds'],topMissing=[dict(address=x['address'],taggedRequirementSpan=x['taggedRequirementSpan'],knownRootsReached=x['knownRootsReached']) for x in missing[:8]])))
