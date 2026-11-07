"""Check retained graph conservation, CFG edge cases and domain-to-requirement gaps."""
from pathlib import Path
import collections,hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save760/ValidationA'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def canonical(d):return json.dumps(d,sort_keys=True,separators=(',',':'))
checks=0
def check(ok,why):
    global checks
    checks+=1
    if not ok:raise AssertionError(why)

def main():
    OUT.mkdir(exist_ok=False)
    module=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))
    walk=module['walk'];cases=[
        ('00000001',[('00000001','RET','')],{'00000001'},[]),
        ('00000001',[('00000001','IRETD','')],{'00000001'},[]),
        ('00000001',[('00000001','INT3','')],{'00000001'},[]),
        ('00000001',[('00000001','CALL','0x20'),('00000002','RET','')],{'00000001','00000002'},[]),
        ('00000001',[('00000001','JMP','0x10')],{'00000001'},[]),
        ('00000001',[('00000001','JZ','0x10'),('00000002','RET','')],{'00000001','00000002'},['00000010']),
        ('00000001',[('00000001','LOOP','0x1'),('00000002','RET','')],{'00000001','00000002'},[]),
        ('00000001',[('00000001','MOV','EAX,0x1')],{'00000001'},['00000001']),
        ('00000002',[('00000001','CALL','0x99'),('00000002','RET','')],{'00000002'},[]),
        ('00000001',[('00000001','JMP','EAX'),('00000002','RET','')],{'00000001'},[]),
    ]
    for entry,rows,want,outside in cases:
        got,gaps=walk(entry,rows);check(got==want and gaps==outside,'independent small CFG expectation')
    base=read(ROOT/'Tools/Artifacts/Save758/restoration-graph-C.json')
    g=read(ROOT/'Tools/Artifacts/Save760/restoration-graph-D.json')
    before=read(ROOT/'Tools/Artifacts/Save760/checklist-before.json')
    nodes={n['address']:n for n in g['nodes']};requirements={r['id']:r for r in before['requirements']}
    check(len(nodes)==len(g['nodes']),'unique nodes')
    check(set(n['address'] for n in base['nodes'])<=set(nodes),'all previous observed nodes retained')
    check(set(map(canonical,base['edges']))<=set(map(canonical,g['edges'])),'all previous observed edges retained')
    check(len(g['roots'])==35 and len(base['roots'])==18,'17 new domain seeds, no overwritten old roots')
    check(g['roots'][:18]==base['roots'],'previous roots/roles/requirements unchanged')
    check(len(requirements)==122 and sum(r['state']=='done' for r in requirements.values())==39,'current checklist69 scope retained')
    check(g['requirements_document_version']==69,'current requirements snapshot, not stale67')
    for e in g['rootEvidence']:check(sha(ROOT/e['path'])==e['sha256'],'provenance pin')
    for n in g['nodes']:
        check(n['semanticState'] in ('unassessed','requires-contract-review'),'no acceptance from static index')
        if 'source' in n:check(sha(ROOT/n['source']['path'])==n['source']['sha256'],'selected export pin')
    children=collections.defaultdict(set)
    for e in g['edges']:
        check(e['function'] in nodes,'known edge source')
        if e['kind'] in ('direct-call','tail-call'):
            check(e['target'] in nodes,'direct target retained even when missing')
            children[e['function']].add(e['target'])
    # Independent BFS exposes observed-root coverage and gaps, never semantic closure.
    root_reach={}
    for root in g['roots']:
        check(set(root['requirements'])<=set(requirements),'root references retained requirement IDs')
        todo=collections.deque([root['address']]);seen=set()
        while todo:
            at=todo.popleft()
            if at in seen:continue
            seen.add(at);todo.extend(children[at]-seen)
        check(root['address'] in seen and seen<=set(nodes),'bounded observed domain reachability')
        root_reach[root['address']]=seen
    matrix=[]
    for row in before['requirements']:
        roots=[r for r in g['roots'] if row['id'] in r['requirements']]
        reached=set().union(*(root_reach[r['address']] for r in roots)) if roots else set()
        matrix.append(dict(id=row['id'],group=row['group'],state=row['state'],target_level=row['target_level'],
            rootState='observed-seeds-only' if roots else 'no-explicit-root-association-yet',
            roots=[r['address'] for r in roots],observedReachableNodes=len(reached),
            missingExports=sorted(at for at in reached if nodes[at]['state']=='missing-native-export'),
            evidenceDocuments=row['evidence'],scope='Root association is an investigation index, never proof that this requirement or its roots are complete.'))
    check(len(matrix)==len(requirements),'all known requirements retained including root gaps')
    create(OUT/'requirement-domain-matrix.json',dict(status='LOWER_BOUND_WITH_EXPLICIT_GAPS',requirements=matrix,
        explicitlyAssociated=sum(bool(r['roots']) for r in matrix),notYetAssociated=sum(not r['roots'] for r in matrix),
        limitations='No native ABI/type/effect/alias/virtual/exception/resource/OS completeness proof. Unmapped requirements remain requirements; associated roots are not exhaustive.'))
    create(OUT/'result.json',dict(status='PASS_SCOPED_DOMAIN_GRAPH',checks=checks,syntheticCfgCases=len(cases),
        graphSha256=sha(ROOT/'Tools/Artifacts/Save760/restoration-graph-D.json'),
        matrixSha256=sha(OUT/'requirement-domain-matrix.json'),stats=g['indexStats'],
        scope='Graph conservation/pins/current requirement snapshot/independent CFG cases and explicit per-requirement root-association gaps. No native execution or runtime/requirement closure.'))
    print(json.dumps(dict(status='PASS_SCOPED_DOMAIN_GRAPH',checks=checks,syntheticCfgCases=len(cases),
                         associated=sum(bool(r['roots']) for r in matrix),unassociated=sum(not r['roots'] for r in matrix))))
if __name__=='__main__':main()
